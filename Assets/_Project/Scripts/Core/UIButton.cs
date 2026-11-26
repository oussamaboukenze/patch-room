using UnityEngine;
using UnityEngine.InputSystem;

namespace PatchRoom.Core
{
    /// <summary>
    /// Bouton IMGUI simple : réagit au clic (MouseDown) sur la zone.
    /// Utilisé à la place de GUI.Button, qui ne détectait pas toujours le clic
    /// dans notre interface (plusieurs scripts OnGUI superposés).
    /// </summary>
    public static class UIButton
    {
        public static bool Draw(Rect r, string text, GUIStyle style)
        {
            var e = Event.current;
            bool hover = GUI.enabled && !Blocked && r.Contains(e.mousePosition);

            if (e.type == EventType.Repaint)
            {
                // Bouton désactivé : on le dessine "actif" mais transparent, sinon Unity cache son texte
                bool enabled = GUI.enabled;
                var old = GUI.color;
                if (!enabled) GUI.color = new Color(old.r, old.g, old.b, old.a * 0.5f);
                GUI.enabled = true;
                style.Draw(r, new GUIContent(text), hover && enabled, false, false, false);
                GUI.enabled = enabled;
                GUI.color = old;
            }

            return GUI.enabled && WasClicked(r);
        }

        static int clickedFrame = -1;
        static int lastPollFrame = -1;
        static bool pendingClick;
        static float pendingTime;
        static float lastAcceptTime = -10f;

        /// <summary>Moment (temps réel) du dernier clic accepté sur un bouton.</summary>
        public static float LastAcceptTime => lastAcceptTime;

        // Un même clic peut arriver deux fois (IMGUI + Input System) : on ignore le doublon
        static bool TooSoon => Time.unscaledTime - lastAcceptTime < 0.25f;

        /// <summary>
        /// À appeler une fois par image (dans un Update) : note les clics vus par le Input System.
        /// Dans l'éditeur, l'événement IMGUI MouseDown n'arrive pas toujours dans la Game view.
        /// </summary>
        public static void PollInput()
        {
            if (lastPollFrame == Time.frameCount) return;
            lastPollFrame = Time.frameCount;

            var mouse = Mouse.current;
            if (mouse != null && (mouse.leftButton.wasPressedThisFrame || mouse.leftButton.wasReleasedThisFrame) && !TooSoon)
            {
                pendingClick = true;
                pendingTime = Time.unscaledTime;
                if (Debug) UnityEngine.Debug.Log($"[UIButton] pending f={Time.frameCount} down={mouse.leftButton.wasPressedThisFrame} pos={mouse.position.ReadValue()}");
            }
            // Clic trop ancien : on l'oublie (on ne teste pas si la souris a bougé :
            // dans l'éditeur, la position peut arriver une image après le clic)
            if (pendingClick && Time.unscaledTime - pendingTime > 0.3f)
                pendingClick = false;
        }

        /// <summary>
        /// Vrai pendant qu'on dessine quelque chose qui est caché sous une autre fenêtre :
        /// ses boutons ne réagissent pas (le clic est pour la fenêtre du dessus).
        /// </summary>
        public static bool Blocked;

        /// <summary>Vrai si on vient de cliquer dans la zone (un seul clic accepté par image).</summary>
        public static bool WasClicked(Rect r)
        {
            var e = Event.current;
            if (Blocked || clickedFrame == Time.frameCount || TooSoon) return false;
            if (Debug && (e.type == EventType.MouseDown || e.type == EventType.MouseUp))
                UnityEngine.Debug.Log($"[UIButton] imgui {e.type} at {e.mousePosition} rect={r}");

            if ((e.type == EventType.MouseDown || e.type == EventType.MouseUp) && e.button == 0 && r.Contains(e.mousePosition))
            {
                Accept();
                e.Use();
                return true;
            }

            // Clic vu par le Input System : on utilise la position IMGUI (celle du survol)
            if (pendingClick && e.type == EventType.Repaint && r.Contains(e.mousePosition))
            {
                Accept();
                return true;
            }
            return false;
        }

        /// <summary>Oublie le clic en cours (ex. : on vient de lâcher une fenêtre qu'on déplaçait).</summary>
        public static void CancelPending()
        {
            pendingClick = false;
            lastAcceptTime = Time.unscaledTime;
        }

        public static bool Debug = false;   // true = affiche les clics dans la Console

        static void Accept()
        {
            if (Debug) UnityEngine.Debug.Log($"[UIButton] ACCEPT f={Time.frameCount} ev={Event.current?.type} pos={Event.current?.mousePosition}");
            Sfx.Play("click", 0.35f);
            clickedFrame = Time.frameCount;
            lastAcceptTime = Time.unscaledTime;
            pendingClick = false;
        }
    }
}

namespace PatchRoom.Core
{
    /// <summary>
    /// Zone qui défile à la molette, sans GUI.BeginScrollView
    /// (qui "mangeait" les clics des boutons à l'intérieur).
    /// </summary>
    public static class UIScroll
    {
        public static void Begin(Rect area, ref Vector2 scroll, float contentHeight)
        {
            var e = Event.current;
            float max = Mathf.Max(0f, contentHeight - area.height);
            if (e.type == EventType.ScrollWheel && !UIButton.Blocked && area.Contains(e.mousePosition))
            {
                scroll.y += e.delta.y * 20f;
                e.Use();
            }
            scroll.y = Mathf.Clamp(scroll.y, 0f, max);

            // Petite barre qui montre où on est dans la liste
            if (max > 0f && e.type == EventType.Repaint)
            {
                float h = Mathf.Max(20f, area.height * area.height / contentHeight);
                float y = area.y + (area.height - h) * (scroll.y / max);
                var old = GUI.color;
                GUI.color = new Color(0f, 0f, 0f, 0.3f);
                GUI.DrawTexture(new Rect(area.xMax - 6, y, 4, h), Texture2D.whiteTexture);
                GUI.color = old;
            }

            GUI.BeginGroup(area);
            GUI.BeginGroup(new Rect(0, -scroll.y, area.width, contentHeight + area.height));
        }

        public static void End()
        {
            GUI.EndGroup();
            GUI.EndGroup();
        }
    }
}
