using UnityEngine;
using PatchRoom.Missions;
using PatchRoom.Terminal;

namespace PatchRoom.Computer
{
    /// <summary>
    /// Dessine le terminal dans une fenêtre du bureau (IMGUI) et envoie les touches au TerminalShell.
    /// En haut : objectifs + barre jaune "PROCHAINE ÉTAPE" pour les débutants.
    /// </summary>
    public class TerminalView : MonoBehaviour
    {
        public TerminalShell Shell { get; set; }
        public Mission Mission { get; set; }

        /// <summary>Texte affiché à droite de la barre des objectifs (ex. le chrono de la mission).</summary>
        public System.Func<string> StatusText { get; set; }

        float focusedSince;
        string input = "";
        int historyIndex = -1;
        int scrollOffset;
        TerminalShell lastShell;

        Font font;
        int fontSize;
        GUIStyle caretStyle, textStyle, titleStyle, titleLineStyle, okStyle, okLineStyle, guideStyle, alertStyle;
        Texture2D background, panel, guidePanel;

        /// <summary>Appelé quand la fenêtre du terminal reçoit le focus.</summary>
        public void Focus()
        {
            focusedSince = Time.unscaledTime;
        }

        int caret;   // position du curseur dans la ligne (0 = tout au début)

        void SetInput(string value)
        {
            input = value ?? "";
            caret = input.Length;
        }

        public void HandleKeyboard(Event e)
        {
            if (e.type != EventType.KeyDown || Shell == null) return;

            // Ignore la touche qui vient d'ouvrir la fenêtre
            if (Time.unscaledTime - focusedSince < 0.25f) { e.Use(); return; }
            caret = Mathf.Clamp(caret, 0, input.Length);

            // Ctrl+V : coller du texte à l'endroit du curseur
            if ((e.control || e.command) && e.keyCode == KeyCode.V)
            {
                string clip = (GUIUtility.systemCopyBuffer ?? "").Replace("\r", "").Replace("\n", " ");
                input = input.Insert(caret, clip);
                caret += clip.Length;
                e.Use();
                return;
            }
            // Ctrl+← / Ctrl+→ : sauter d'un mot
            if ((e.control || e.command) && (e.keyCode == KeyCode.LeftArrow || e.keyCode == KeyCode.RightArrow))
            {
                caret = e.keyCode == KeyCode.LeftArrow ? PreviousWord(caret) : NextWord(caret);
                e.Use();
                return;
            }
            // Ctrl+A / Ctrl+E : début / fin de ligne (comme dans un vrai terminal Linux)
            if ((e.control || e.command) && e.keyCode == KeyCode.A) { caret = 0; e.Use(); return; }
            if ((e.control || e.command) && e.keyCode == KeyCode.E) { caret = input.Length; e.Use(); return; }
            if (e.control || e.command) return;

            switch (e.keyCode)
            {
                case KeyCode.Return:
                case KeyCode.KeypadEnter:
                    Core.Sfx.Play("key", 0.7f);
                    Shell.Submit(input);
                    SetInput("");
                    historyIndex = -1;
                    scrollOffset = 0;
                    e.Use();
                    return;

                case KeyCode.Tab:
                    // L'autocomplétion travaille sur ce qui est avant le curseur
                    string before = input.Substring(0, caret), after = input.Substring(caret);
                    string done = Shell.Complete(before);
                    input = done + after;
                    caret = done.Length;
                    scrollOffset = 0;
                    e.Use();
                    return;

                case KeyCode.PageUp:
                    scrollOffset = Mathf.Min(Mathf.Max(0, Shell.Lines.Count - 1), scrollOffset + 8);
                    e.Use();
                    return;

                case KeyCode.PageDown:
                    scrollOffset = Mathf.Max(0, scrollOffset - 8);
                    e.Use();
                    return;

                case KeyCode.LeftArrow:
                    caret = Mathf.Max(0, caret - 1);
                    e.Use();
                    return;

                case KeyCode.RightArrow:
                    caret = Mathf.Min(input.Length, caret + 1);
                    e.Use();
                    return;

                case KeyCode.Home:
                    caret = 0;
                    e.Use();
                    return;

                case KeyCode.End:
                    caret = input.Length;
                    e.Use();
                    return;

                case KeyCode.Backspace:
                    // efface la lettre AVANT le curseur
                    if (caret > 0)
                    {
                        input = input.Remove(caret - 1, 1);
                        caret--;
                    }
                    Core.Sfx.Play("key", 0.4f);
                    e.Use();
                    return;

                case KeyCode.Delete:
                    // efface la lettre SOUS le curseur
                    if (caret < input.Length) input = input.Remove(caret, 1);
                    Core.Sfx.Play("key", 0.4f);
                    e.Use();
                    return;

                case KeyCode.UpArrow:
                    if (!Shell.IsSecretInput && Shell.History.Count > 0)
                    {
                        historyIndex = historyIndex < 0 ? Shell.History.Count - 1 : Mathf.Max(0, historyIndex - 1);
                        SetInput(Shell.History[historyIndex]);
                    }
                    e.Use();
                    return;

                case KeyCode.DownArrow:
                    if (!Shell.IsSecretInput && historyIndex >= 0)
                    {
                        historyIndex++;
                        if (historyIndex >= Shell.History.Count) { historyIndex = -1; SetInput(""); }
                        else SetInput(Shell.History[historyIndex]);
                    }
                    e.Use();
                    return;

                case KeyCode.Escape:
                    return; // Echap = quitter le PC (géré par PlayerInteraction)
            }

            char c = e.character;
            if (c != '\0' && !char.IsControl(c))
            {
                input = input.Insert(caret, c.ToString());
                caret++;
                Core.Sfx.Play("key", 0.45f);
                e.Use();
            }
        }

        /// <summary>Tape une commande comme si le joueur l'avait écrite (bouton "Vérifier"...).</summary>
        public void RunCommand(string command)
        {
            if (Shell == null) return;
            Shell.Submit(command);
            SetInput("");
            historyIndex = -1;
            scrollOffset = 0;
        }

        int PreviousWord(int from)
        {
            int i = from;
            while (i > 0 && input[i - 1] == ' ') i--;
            while (i > 0 && input[i - 1] != ' ') i--;
            return i;
        }

        int NextWord(int from)
        {
            int i = from;
            while (i < input.Length && input[i] == ' ') i++;
            while (i < input.Length && input[i] != ' ') i++;
            return i;
        }

        /// <summary>Dessine le terminal dans la zone donnée (la fenêtre du bureau).</summary>
        public void DrawIn(Rect area)
        {
            BuildStyles(area.height);
            float pad = 14f;
            float lineHeight = fontSize * 1.35f;

            GUI.DrawTexture(area, background);
            if (Shell == null || Mission == null)
            {
                GUI.Label(new Rect(area.x + pad, area.y + pad, area.width - 2 * pad, lineHeight * 3),
                    "Aucun ticket sélectionné.\nOuvre Mail et clique sur 'Travailler sur ce ticket'.", titleStyle);
                return;
            }

            // Objectifs
            float barY = area.y;
            GUI.DrawTexture(new Rect(area.x, barY, area.width, lineHeight + 8), panel);
            // Le chrono est dessiné à droite : on garde sa place pour ne pas cacher les objectifs
            string status = StatusText?.Invoke();
            float statusWidth = string.IsNullOrEmpty(status) ? 0f : titleStyle.CalcSize(new GUIContent(status)).x + 2 * pad + 12;
            GUI.BeginGroup(new Rect(area.x, barY, area.width - statusWidth, lineHeight + 8));
            float x = pad;
            barY -= barY;   // coordonnées locales dans le groupe
            x = DrawInline(x, barY + 4, lineHeight, $"OBJECTIFS #{Mission.Id} :", titleStyle);
            foreach (var objective in Mission.Objectives)
                x = DrawInline(x, barY + 4, lineHeight,
                    (objective.IsDone || Mission.Archived ? "[x] " : "[ ] ") + objective.Label,
                    objective.IsDone || Mission.Archived ? okStyle : textStyle);
            if (Mission.IsComplete)
                DrawInline(x, barY + 4, lineHeight, "MISSION RÉUSSIE", titleStyle);
            GUI.EndGroup();
            barY = area.y;

            if (!string.IsNullOrEmpty(status))
            {
                var st = status.StartsWith("EN RETARD") ? alertStyle : titleStyle;
                float sw = st.CalcSize(new GUIContent(status)).x;
                var sr = new Rect(area.xMax - sw - pad - 6, barY + 2, sw + 12, lineHeight + 4);
                GUI.DrawTexture(sr, panel);
                GUI.Label(new Rect(sr.x + 6, barY + 4, sw + 4, lineHeight), status, st);
            }

            // Guide pour débutants
            float top = barY + lineHeight + 8;
            var guide = Shell.Guide;
            if (guide.Enabled || Shell.QuizActive)
            {
                string stepLabel = Shell.QuizActive
                    ? $"RAPPORT AU CLIENT - question {Shell.QuizProgress} : tape la lettre de ta réponse (a, b ou c) puis Entrée."
                    : !guide.IsFinished && !Mission.IsComplete
                    ? $"PROCHAINE ÉTAPE {guide.CurrentStep + 1}/{guide.StepCount} - {guide.CurrentTitle} :  {guide.CurrentInstruction}     (bloqué ? tape  indice)"
                    : "TERMINÉ - Bravo ! Lis la fiche de cours. Tape  lexique  pour apprendre d'autres mots.";

                float guideWidth = area.width - 2 * pad;
                float guideHeight = guideStyle.CalcHeight(new GUIContent(stepLabel), guideWidth) + 12;
                GUI.DrawTexture(new Rect(area.x, top, area.width, guideHeight), guidePanel);
                GUI.Label(new Rect(area.x + pad, top + 6, guideWidth, guideHeight), stepLabel, guideStyle);
                top += guideHeight;
            }

            // Lignes du terminal (défilement à la molette + retour à la ligne)
            if (Shell != lastShell)
            {
                lastShell = Shell;
                scrollOffset = 0;
            }

            top += 8;
            float width = area.width - 2 * pad;
            var lines = Shell.Lines;
            var outputArea = new Rect(area.x, top, area.width, area.yMax - top - pad);
            if (Event.current.type == EventType.ScrollWheel && !Core.UIButton.Blocked && outputArea.Contains(Event.current.mousePosition))
            {
                int delta = Event.current.delta.y < 0 ? 3 : -3;
                scrollOffset = Mathf.Clamp(scrollOffset + delta, 0, Mathf.Max(0, lines.Count - 1));
                Event.current.Use();
            }

            scrollOffset = Mathf.Clamp(scrollOffset, 0, Mathf.Max(0, lines.Count - 1));

            bool cursorOn = Mathf.FloorToInt(Time.unscaledTime * 2f) % 2 == 0;
            caret = Mathf.Clamp(caret, 0, input.Length);
            string typed = Shell.IsSecretInput ? new string('*', input.Length) : input;
            string promptLine = Shell.Prompt + typed + " ";   // espace final : place du curseur en fin de ligne
            float promptHeight = Mathf.Max(lineHeight, textStyle.CalcHeight(new GUIContent(promptLine), width));
            float promptY = area.yMax - pad - promptHeight;
            var promptRect = new Rect(area.x + pad, promptY, width, promptHeight);
            GUI.Label(promptRect, promptLine, textStyle);

            // Curseur : un bloc vert qui clignote SUR la lettre où on écrit (flèches gauche / droite pour le déplacer)
            if (cursorOn && Event.current.type == EventType.Repaint)
            {
                var content = new GUIContent(promptLine);
                int index = Shell.Prompt.Length + caret;
                Vector2 p0 = textStyle.GetCursorPixelPosition(promptRect, content, index);
                Vector2 p1 = textStyle.GetCursorPixelPosition(promptRect, content, index + 1);
                float cw = (p1.y == p0.y && p1.x > p0.x) ? p1.x - p0.x : fontSize * 0.6f;
                var old = GUI.color;
                GUI.color = new Color(0.55f, 1f, 0.6f, 0.75f);
                GUI.DrawTexture(new Rect(p0.x, p0.y + 1, Mathf.Max(2f, cw), lineHeight - 3), Texture2D.whiteTexture);
                GUI.color = old;
                // la lettre sous le curseur reste lisible (en noir sur le bloc)
                if (index < promptLine.Length - 1)
                {
                    GUI.Label(new Rect(p0.x, p0.y, cw + 4, lineHeight), promptLine[index].ToString(), caretStyle);
                }
            }

            if (scrollOffset > 0)
            {
                string hint = $"▲ {scrollOffset} ligne(s) plus bas (molette ou PageDown pour descendre)";
                GUI.Label(new Rect(area.x + pad, promptY - lineHeight, width, lineHeight), hint, titleLineStyle);
                promptY -= lineHeight;
            }

            float curY = promptY - 2f;
            int end = lines.Count - 1 - scrollOffset;
            for (int i = end; i >= 0 && curY > top; i--)
            {
                var style = LineStyle(lines[i]);
                float h = Mathf.Max(lineHeight, style.CalcHeight(new GUIContent(lines[i]), width));
                float lineTop = curY - h;
                if (lineTop < top) break;
                GUI.Label(new Rect(area.x + pad, lineTop, width, h), lines[i], style);
                curY = lineTop;
            }
        }

        GUIStyle LineStyle(string line)
        {
            if (line.StartsWith("[OK]") || line.StartsWith(">>>")) return okLineStyle;
            if (line.StartsWith("INDICE")) return titleLineStyle;
            if (line.StartsWith("[ALERTE]") || line.StartsWith("[NON]") || line.StartsWith("ATTENTION") || line.StartsWith("Oups")) return alertStyle;
            return textStyle;
        }

        float DrawInline(float x, float y, float height, string text, GUIStyle style)
        {
            float w = style.CalcSize(new GUIContent(text)).x;
            GUI.Label(new Rect(x, y, w + 4, height), text, style);
            return x + w + 28f;
        }

        void BuildStyles(float areaHeight)
        {
            int wanted = Mathf.Clamp(Mathf.RoundToInt(areaHeight / 42f), 12, 20);
            if (textStyle != null && wanted == fontSize) return;
            fontSize = wanted;

            if (font == null)
            {
                font = Font.CreateDynamicFontFromOSFont(new[] { "Consolas", "Courier New", "Lucida Console" }, fontSize);
                font.hideFlags = HideFlags.HideAndDontSave;
            }

            textStyle = MakeStyle(new Color(0.55f, 1f, 0.6f), FontStyle.Normal, wrap: true);
            titleStyle = MakeStyle(new Color(1f, 0.85f, 0.3f), FontStyle.Bold, wrap: false);
            titleLineStyle = MakeStyle(new Color(1f, 0.85f, 0.3f), FontStyle.Bold, wrap: true);
            okStyle = MakeStyle(new Color(0.4f, 1f, 1f), FontStyle.Bold, wrap: false);
            okLineStyle = MakeStyle(new Color(0.4f, 1f, 1f), FontStyle.Bold, wrap: true);
            guideStyle = MakeStyle(new Color(0.1f, 0.08f, 0f), FontStyle.Bold, wrap: true);
            alertStyle = MakeStyle(new Color(1f, 0.4f, 0.35f), FontStyle.Bold, wrap: true);
            caretStyle = MakeStyle(new Color(0.02f, 0.04f, 0.03f), FontStyle.Normal, wrap: false);

            if (background == null) background = MakeTexture(new Color(0.02f, 0.04f, 0.03f, 1f));
            if (panel == null) panel = MakeTexture(new Color(0.08f, 0.12f, 0.1f, 1f));
            if (guidePanel == null) guidePanel = MakeTexture(new Color(1f, 0.82f, 0.25f, 1f));
        }

        GUIStyle MakeStyle(Color color, FontStyle fontStyle, bool wrap)
        {
            var style = new GUIStyle
            {
                font = font,
                fontSize = fontSize,
                fontStyle = fontStyle,
                wordWrap = wrap,
                richText = false,
                clipping = TextClipping.Clip
            };
            style.normal.textColor = color;
            return style;
        }

        static Texture2D MakeTexture(Color color)
        {
            var tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, color);
            tex.Apply();
            return tex;
        }
    }
}
