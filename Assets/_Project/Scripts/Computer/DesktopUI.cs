using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using PatchRoom.Core;
using PatchRoom.Life;

namespace PatchRoom.Computer
{
    /// <summary>
    /// Le bureau du PC, comme Windows : icônes, fenêtres qu'on peut déplacer, réduire, agrandir (plein écran),
    /// redimensionner et fermer, et une barre des tâches.
    /// Applications : Terminal, Mail, PatchStore (outils), Banque, Immo.
    /// </summary>
    public partial class DesktopUI : MonoBehaviour
    {
        public TerminalView terminal;
        [NonSerialized] public MailBox mail;
        [NonSerialized] public GameState state;
        [NonSerialized] public NeedsSystem needs;
        [NonSerialized] public ShelfStorage wardrobe;
        [NonSerialized] public PhishingTrainer phishing;
        [NonSerialized] public MissionManager missions;
        [NonSerialized] public HomeManager home;
        /// <summary>Appelé par le bouton "Éteindre" de la barre des tâches.</summary>
        [NonSerialized] public Action shutdown;

        enum App { None, Terminal, Mail, Store, Bank, Immo, Academy, Training }

        /// <summary>Une fenêtre ouverte : sa position, et si elle est réduite ou en plein écran.</summary>
        class Window
        {
            public App app;
            public Rect rect;        // position quand elle n'est pas en plein écran
            public bool maximized;
            public bool minimized;
        }

        const float TaskbarH = 44f, TitleH = 34f, MinW = 560f, MinH = 360f;

        bool visible, shownOnce;
        // Ordre d'affichage : la dernière fenêtre de la liste est au-dessus (c'est la fenêtre active)
        readonly List<Window> windows = new List<Window>();

        // Déplacement / redimensionnement à la souris
        Window dragging, resizing;
        Vector2 dragOffset, dragStart;
        bool dragMoved;
        float lastTitleClick;
        Window lastTitleWindow;

        Email selectedMail;
        Vector2 mailListScroll, mailBodyScroll, storeScroll, upgradeScroll, bankScroll, immoScroll;
        bool storeUpgradesTab;   // PatchStore : false = Outils, true = Améliorations
        bool confirmDeleteRead;
        string toast;
        float toastUntil;

        GUIStyle iconLabel, titleBar, titleBarDim, winButton, closeButton, taskButton, taskButtonActive, taskText,
                 h1, h1Faded, h2, body, small, listItem, listItemSelected, buyButton, cashButton, dangerButton,
                 warning, verdictStyle, subjectStyle, hoverStyle, toolbarText, iconHit, storeTab, storeTabActive, whereButton;
        Texture2D wallpaper, windowBg, titleBg, titleBgDim, taskbarBg, white;

        public bool IsVisible => visible;

        Rect Desk => new Rect(0, 0, Screen.width, Screen.height - TaskbarH);

        App Active
        {
            get
            {
                for (int i = windows.Count - 1; i >= 0; i--)
                    if (!windows[i].minimized) return windows[i].app;
                return App.None;
            }
        }

        void Start()
        {
            if (mail != null) mail.Received += m => Notify(Loc.Raw("Nouvel email : ") + m.subject);
        }

        void Update()
        {
            if (!visible) return;
            UIButton.PollInput();
            HandleMouseWindows();
        }

        public void Show()
        {
            visible = true;
            if (!state.CanWork)
            {
                shownOnce = true;
                Open(App.Training);
                return;
            }
            if (!shownOnce)
            {
                shownOnce = true;
                Open(App.Mail);   // la première fois : on lit ses emails
            }
            if (Active == App.Terminal) terminal.Focus();
        }

        public void Hide()
        {
            visible = false;
            PointerUp();
        }

        public void Notify(string text)
        {
            toast = text;
            toastUntil = Time.time + 5f;
        }

        // ---------- Gestion des fenêtres ----------

        Window Find(App app) => windows.FirstOrDefault(w => w.app == app);

        void Open(App app)
        {
            if (app == App.Terminal && !state.CanWork)
            {
                Notify(Loc.Raw("Termine la formation Linux pour ouvrir le Terminal."));
                app = App.Training;
            }
            var w = Find(app);
            if (w == null)
            {
                // Nouvelle fenêtre : un peu décalée par rapport à la précédente (en cascade)
                int n = windows.Count;
                var desk = Desk;
                float ww = Mathf.Min(Mathf.Max(MinW, desk.width * 0.74f), desk.width - 20);
                float wh = Mathf.Min(Mathf.Max(MinH, desk.height * 0.82f), desk.height - 20);
                // Cascade, mais la nouvelle fenêtre reste toujours entière dans l'écran
                float x = Mathf.Min(130 + 34 * n, Mathf.Max(20f, desk.width - ww - 20f));
                float y = Mathf.Min(20 + 30 * n, Mathf.Max(10f, desk.height - wh - 10f));
                w = new Window { app = app, rect = new Rect(x, y, ww, wh) };
                windows.Add(w);
            }
            w.minimized = false;
            BringToFront(w);
            if (app == App.Mail && selectedMail == null && mail.Emails.Count > 0) Select(mail.Emails[0]);
        }

        void BringToFront(Window w)
        {
            windows.Remove(w);
            windows.Add(w);
            if (w.app == App.Terminal) terminal.Focus();
            if (w.app == App.Training) TrainingFocus();
        }

        void Close(Window w)
        {
            windows.Remove(w);
            if (dragging == w || resizing == w) PointerUp();
        }

        void Minimize(Window w)
        {
            w.minimized = true;
            // la fenêtre réduite passe derrière : la suivante devient active
            windows.Remove(w);
            windows.Insert(0, w);
        }

        void ToggleMaximize(Window w) => w.maximized = !w.maximized;

        /// <summary>Où est vraiment la fenêtre à l'écran (plein écran ou non, toujours dans l'écran).</summary>
        Rect Frame(Window w)
        {
            var desk = Desk;
            if (w.maximized) return desk;
            var r = w.rect;
            r.width = Mathf.Clamp(r.width, MinW, desk.width);
            r.height = Mathf.Clamp(r.height, MinH, desk.height);
            r.x = Mathf.Clamp(r.x, -r.width + 120, desk.width - 120);   // on garde toujours un bout visible
            r.y = Mathf.Clamp(r.y, 0, desk.height - TitleH);
            w.rect = r;
            return r;
        }

        static Rect TitleRect(Rect frame) => new Rect(frame.x, frame.y, frame.width, TitleH);
        static Rect ButtonsRect(Rect frame) => new Rect(frame.xMax - 126, frame.y, 126, TitleH);
        static Rect GripRect(Rect frame) => new Rect(frame.xMax - 18, frame.yMax - 18, 18, 18);

        /// <summary>Fenêtre visible tout en haut à cet endroit de l'écran (ou null).</summary>
        Window WindowAt(Vector2 p)
        {
            for (int i = windows.Count - 1; i >= 0; i--)
                if (!windows[i].minimized && Frame(windows[i]).Contains(p)) return windows[i];
            return null;
        }

        /// <summary>
        /// Clic sur une fenêtre de derrière = elle passe devant. Glisser la barre de titre = déplacer.
        /// Double-clic sur la barre de titre = plein écran. Coin en bas à droite = changer la taille.
        /// </summary>
        // D'où vient le déplacement en cours : 1 = Input System (Update), 2 = événements IMGUI (OnGUI).
        // Les deux existent car, selon l'éditeur ou le jeu exporté, l'un ou l'autre peut rater des mouvements.
        int dragSource;

        void HandleMouseWindows()
        {
            var mouse = Mouse.current;
            if (mouse == null) return;
            var sp = mouse.position.ReadValue();
            var p = new Vector2(sp.x, Screen.height - sp.y);   // coordonnées de l'interface (0 en haut)

            if (mouse.leftButton.wasPressedThisFrame && dragSource == 0) PointerDown(p, 1);
            if (dragSource != 1) return;
            if (!mouse.leftButton.isPressed) PointerUp();
            else PointerMove(p);
        }

        /// <summary>Événements souris de l'interface (secours si l'Input System ne suit pas la souris).</summary>
        void HandleMouseWindowsGui(Event e)
        {
            if (e.button != 0) return;
            if (e.type == EventType.MouseDown && e.clickCount >= 2)
            {
                // double-clic sur la barre de titre = plein écran / taille normale
                var w = WindowAt(e.mousePosition);
                if (w != null && TitleRect(Frame(w)).Contains(e.mousePosition) && !ButtonsRect(Frame(w)).Contains(e.mousePosition))
                {
                    PointerUp();
                    ToggleMaximize(w);
                    lastTitleClick = -10f;
                    lastPointerDown = Time.unscaledTime;
                    e.Use();
                    return;
                }
            }
            if (e.type == EventType.MouseDown && dragSource == 0) PointerDown(e.mousePosition, 2);
            else if (e.type == EventType.MouseDrag && dragSource == 2) PointerMove(e.mousePosition);
            else if (e.type == EventType.MouseUp && dragSource == 2) PointerUp();
        }

        float lastPointerDown = -10f;

        void PointerDown(Vector2 p, int source)
        {
            // le même clic peut arriver deux fois (Input System + IMGUI, parfois à une image d'écart) : on n'en garde qu'un
            if (Time.unscaledTime - lastPointerDown < 0.08f) return;
            // ce clic vient d'appuyer sur un bouton (ex. agrandir) : ce n'est pas le début d'un déplacement
            if (Time.unscaledTime - UIButton.LastAcceptTime < 0.3f) return;
            lastPointerDown = Time.unscaledTime;
            var w = WindowAt(p);
            if (w == null) return;
            if (windows[windows.Count - 1] != w) BringToFront(w);
            var frame = Frame(w);
            if (!w.maximized && GripRect(frame).Contains(p))
            {
                resizing = w;
                dragSource = source;
                UIButton.CancelPending();
            }
            else if (TitleRect(frame).Contains(p) && !ButtonsRect(frame).Contains(p))
            {
                if (lastTitleWindow == w && Time.unscaledTime - lastTitleClick < 0.35f)
                {
                    ToggleMaximize(w);   // double-clic sur la barre de titre
                    lastTitleClick = -10f;
                    return;
                }
                lastTitleClick = Time.unscaledTime;
                lastTitleWindow = w;
                dragging = w;
                dragSource = source;
                dragStart = p;
                dragOffset = p - w.rect.position;
            }
        }

        void PointerMove(Vector2 p)
        {
            if (dragging != null)
            {
                // On ne bouge la fenêtre qu'une fois que la souris s'est vraiment déplacée (un simple clic ne fait rien)
                if (!dragMoved && (p - dragStart).sqrMagnitude > 36f)
                {
                    dragMoved = true;
                    UIButton.CancelPending();
                    if (dragging.maximized)
                    {
                        // On tire une fenêtre en plein écran : elle reprend sa taille, sous la souris
                        dragging.maximized = false;
                        dragging.rect.x = p.x - dragging.rect.width / 2f;
                        dragging.rect.y = p.y - TitleH / 2f;
                        dragOffset = p - dragging.rect.position;
                    }
                }
                if (dragMoved) dragging.rect.position = p - dragOffset;
            }
            if (resizing != null)
            {
                resizing.rect.width = Mathf.Max(MinW, p.x - resizing.rect.x + 8);
                resizing.rect.height = Mathf.Max(MinH, p.y - resizing.rect.y + 8);
            }
        }

        void PointerUp()
        {
            // on lâche la fenêtre : ce relâchement n'est pas un clic sur un bouton
            if ((dragging != null && dragMoved) || resizing != null) UIButton.CancelPending();
            dragMoved = false;
            dragging = null;
            resizing = null;
            dragSource = 0;
        }

        void Select(Email email)
        {
            selectedMail = email;
            email.read = true;
            mailBodyScroll = Vector2.zero;
        }

        // ---------- Dessin ----------

        void OnGUI()
        {
            if (!visible) return;
            GUI.depth = 0;
            Loc.ApplyFont();
            BuildStyles();

            if (Active == App.Terminal && state.CanWork && !Outage.NoInternet) terminal.HandleKeyboard(Event.current);
            if (Active == App.Training) TrainingKeyboard(Event.current);
            HandleMouseWindowsGui(Event.current);

            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), wallpaper);
            GUI.Label(new Rect(0, Screen.height / 2f - 40, Screen.width, 80), "PatchOS", h1Faded);

            var mousePos = Event.current.mousePosition;

            // Icônes du bureau : bloquées si une fenêtre est par-dessus
            UIButton.Blocked = WindowAt(mousePos) != null;
            DrawIcons();

            // Fenêtres, de la plus au fond à celle du dessus (seule celle du dessus reçoit les clics)
            var top = windows.LastOrDefault(w => !w.minimized);
            foreach (var w in windows.ToArray())
            {
                if (w.minimized) continue;
                UIButton.Blocked = w != top;
                DrawWindow(w, w == top);
            }
            UIButton.Blocked = false;

            DrawTaskbar();
            DrawToast();
        }

        void DrawIcons()
        {
            float x = 22, y = 18, size = Mathf.Clamp((Screen.height - 80f) / 7f - 38f, 40f, 76f), gap = 10;
            // La formation Linux en premier (obligatoire au début d'une nouvelle partie)
            if (Icon(new Rect(x, y, size, size), "linux", "Formation")) Open(App.Training);
            y += size + 28 + gap;
            string mailName = mail.UnreadCount > 0 ? $"Mail ({mail.UnreadCount})" : "Mail";
            if (Icon(new Rect(x, y, size, size), "terminal", "Terminal", locked: !state.CanWork)) Open(App.Terminal);
            y += size + 28 + gap;
            if (Icon(new Rect(x, y, size, size), "mail", mailName)) Open(App.Mail);
            y += size + 28 + gap;
            if (Icon(new Rect(x, y, size, size), "store", "PatchStore")) Open(App.Store);
            y += size + 28 + gap;
            if (Icon(new Rect(x, y, size, size), "bank", Loc.T("Banque"))) Open(App.Bank);
            y += size + 28 + gap;
            if (Icon(new Rect(x, y, size, size), "immo", "Immo")) Open(App.Immo);
            y += size + 28 + gap;
            if (Icon(new Rect(x, y, size, size), "academy", "Academy")) Open(App.Academy);
        }

        bool Icon(Rect r, string iconId, string label, bool locked = false)
        {
            var e = Event.current;
            bool hover = !UIButton.Blocked && r.Contains(e.mousePosition);
            if (e.type == EventType.Repaint)
            {
                if (hover)
                {
                    GUI.color = new Color(1, 1, 1, 0.15f);
                    GUI.DrawTexture(new Rect(r.x - 8, r.y - 6, r.width + 16, r.height + 32), white);
                    GUI.color = Color.white;
                }
                if (locked) GUI.color = new Color(1, 1, 1, 0.55f);
                GUI.DrawTexture(r, IconFactory.App(iconId), ScaleMode.ScaleToFit);
                GUI.color = Color.white;
                if (locked)
                {
                    var badge = new Rect(r.xMax - 20, r.yMax - 20, 20, 20);
                    FillTrainingRect(badge, TrainingBackground);
                    FillTrainingRect(new Rect(badge.x + 7, badge.y + 4, 6, 8), TrainingAccent);
                    FillTrainingRect(new Rect(badge.x + 9, badge.y + 6, 2, 4), TrainingBackground);
                    FillTrainingRect(new Rect(badge.x + 5, badge.y + 9, 10, 6), TrainingAccent);
                }
            }
            GUI.Label(r, "", iconHit);   // zone cliquable en style "bouton" (sinon le clic n'est pas toujours détecté)
            bool clicked = UIButton.WasClicked(r);
            GUI.Label(new Rect(r.x - 24, r.yMax + 3, r.width + 48, 22), label, iconLabel);
            return clicked;
        }

        static string IconId(App app)
        {
            switch (app)
            {
                case App.Terminal: return "terminal";
                case App.Mail: return "mail";
                case App.Store: return "store";
                case App.Bank: return "bank";
                case App.Immo: return "immo";
                case App.Academy: return "academy";
                case App.Training: return "linux";
                default: return "";
            }
        }

        void DrawWindow(Window w, bool isTop)
        {
            var frame = Frame(w);

            // ombre douce + fond
            GUI.color = new Color(0, 0, 0, 0.35f);
            GUI.DrawTexture(new Rect(frame.x + 4, frame.y + 6, frame.width, frame.height), white);
            GUI.color = Color.white;
            GUI.DrawTexture(frame, windowBg);

            // Barre de titre : logo + titre + boutons réduire / agrandir / fermer
            var bar = TitleRect(frame);
            GUI.DrawTexture(bar, isTop ? titleBg : titleBgDim);
            GUI.DrawTexture(new Rect(bar.x + 8, bar.y + 6, 22, 22), IconFactory.App(IconId(w.app)), ScaleMode.ScaleToFit);
            GUI.Label(new Rect(bar.x + 38, bar.y, bar.width - 180, bar.height), Title(w.app), isTop ? titleBar : titleBarDim);

            var bMin = new Rect(bar.xMax - 126, bar.y + 3, 40, 28);
            var bMax = new Rect(bar.xMax - 84, bar.y + 3, 40, 28);
            var bClose = new Rect(bar.xMax - 42, bar.y + 3, 40, 28);
            if (UIButton.Draw(bMin, "", winButton)) Minimize(w);
            if (UIButton.Draw(bMax, "", winButton)) ToggleMaximize(w);
            if (UIButton.Draw(bClose, "", closeButton)) { Close(w); return; }
            DrawWindowGlyphs(bMin, bMax, bClose, w.maximized);

            var content = new Rect(frame.x, bar.yMax, frame.width, frame.height - bar.height);
            switch (w.app)
            {
                case App.Terminal: DrawTerminal(content); break;
                case App.Mail: DrawMail(content); break;
                case App.Store: DrawStore(content); break;
                case App.Bank: DrawBank(content); break;
                case App.Immo: DrawImmo(content); break;
                case App.Academy: DrawAcademy(content); break;
                case App.Training: DrawTraining(content); break;
            }

            // Poignée pour changer la taille (coin en bas à droite)
            if (!w.maximized && Event.current.type == EventType.Repaint)
            {
                var g = GripRect(frame);
                GUI.color = new Color(0.4f, 0.42f, 0.5f, 0.8f);
                for (int i = 0; i < 3; i++)
                    GUI.DrawTexture(new Rect(g.xMax - 5 - i * 5, g.yMax - 5, 3, 3), white);
                for (int i = 0; i < 2; i++)
                    GUI.DrawTexture(new Rect(g.xMax - 5, g.yMax - 10 - i * 5, 3, 3), white);
                GUI.DrawTexture(new Rect(g.xMax - 10, g.yMax - 10, 3, 3), white);
                GUI.color = Color.white;
            }

            // Fenêtre de derrière : un léger voile pour montrer qu'elle n'est pas active
            if (!isTop && Event.current.type == EventType.Repaint)
            {
                GUI.color = new Color(0, 0, 0, 0.12f);
                GUI.DrawTexture(content, white);
                GUI.color = Color.white;
            }
        }

        /// <summary>Petits dessins des boutons de fenêtre : _  □  ×</summary>
        void DrawWindowGlyphs(Rect bMin, Rect bMax, Rect bClose, bool maximized)
        {
            if (Event.current.type != EventType.Repaint) return;
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(bMin.center.x - 6, bMin.center.y + 4, 12, 2), white);
            if (!maximized) Outline(new Rect(bMax.center.x - 6, bMax.center.y - 6, 12, 11));
            else
            {
                Outline(new Rect(bMax.center.x - 3, bMax.center.y - 7, 10, 9));
                GUI.color = new Color(0.25f, 0.27f, 0.33f);
                GUI.DrawTexture(new Rect(bMax.center.x - 7, bMax.center.y - 3, 10, 9), white);
                GUI.color = Color.white;
                Outline(new Rect(bMax.center.x - 7, bMax.center.y - 3, 10, 9));
            }
            GUI.Label(bClose, "×", hoverStyle);
        }

        void Outline(Rect r)
        {
            GUI.DrawTexture(new Rect(r.x, r.y, r.width, 2), white);
            GUI.DrawTexture(new Rect(r.x, r.yMax - 1, r.width, 1), white);
            GUI.DrawTexture(new Rect(r.x, r.y, 1, r.height), white);
            GUI.DrawTexture(new Rect(r.xMax - 1, r.y, 1, r.height), white);
        }

        static string Title(App app)
        {
            switch (app)
            {
                case App.Terminal: return Loc.T("Terminal - connexion SSH");
                case App.Mail: return Loc.T("Mail - boîte de réception");
                case App.Store: return Loc.T("PatchStore - outils pour pros de la sécurité");
                case App.Bank: return Loc.T("Banque - ton compte");
                case App.Academy: return Loc.T("Academy - formations et certifications");
                case App.Training: return Loc.T("Formation Linux - les commandes de base");
                case App.Immo: return Loc.T("Immo Casa - trouver un logement");
                default: return "";
            }
        }

        // ---------- Terminal (+ bouton Vérifier) ----------

        void DrawTerminal(Rect r)
        {
            if (Outage.NoInternet) { DrawNoInternet(r); return; }
            var shell = missions?.Shell;
            var t = missions?.ActiveTicket;
            if (shell == null || t == null)
            {
                terminal.EmptyText = null;
                terminal.DrawIn(r);
                return;
            }

            // Petite barre d'outils au-dessus du terminal
            var tools = new Rect(r.x, r.y, r.width, 40);
            GUI.color = new Color(0.12f, 0.14f, 0.16f);
            GUI.DrawTexture(tools, white);
            GUI.color = Color.white;
            if (UIButton.Draw(new Rect(tools.x + 8, tools.y + 5, 250, 30), Loc.T("Vérifier / valider le ticket"), buyButton))
            {
                terminal.RunCommand("verifier");
                terminal.Focus();
            }
            string info = t.ToCash ? Loc.T("Validé : va dans Mail et clique sur 'Encaisser'.")
                        : t.done && t.personal ? Loc.T("Menace neutralisée : ton PC est protégé.")
                        : t.done ? Loc.T("Ticket réglé et payé.")
                        : Loc.F("Ticket #{0:000} · {1}", t.number, missions.TimerText);
            toolbarText.normal.textColor = t.ToCash ? new Color(0.5f, 1f, 0.6f) : new Color(0.8f, 0.85f, 0.9f);
            // Fenêtre étroite : pas assez de place entre les deux boutons, on n'écrit pas l'info (sinon elle est coupée)
            float infoW = tools.width - 490f;
            if (infoW >= 140f) GUI.Label(new Rect(tools.x + 270, tools.y, infoW, tools.height), info, toolbarText);
            if (t.ToCash && UIButton.Draw(new Rect(tools.xMax - 210, tools.y + 5, 200, 30), Loc.F("Encaisser {0} DH", t.reward), cashButton))
                CashIn(t);

            terminal.DrawIn(new Rect(r.x, tools.yMax, r.width, r.height - tools.height));
        }

        void CashIn(Ticket t)
        {
            missions.CashIn(t);
            Notify(Loc.R("+{0} DH ! Paiement du ticket #{1:000} reçu.", t.reward, t.number));
        }

        // ---------- Mail ----------

        void DrawMail(Rect r)
        {
            float listW = Mathf.Clamp(r.width * 0.36f, 240f, 380f);
            var list = new Rect(r.x, r.y, listW, r.height - 48);
            GUI.color = new Color(0, 0, 0, 0.06f);
            GUI.DrawTexture(new Rect(r.x, r.y, listW, r.height), white);
            GUI.color = Color.white;

            float itemH = 64;
            var emails = mail.Emails;
            float viewW = list.width - 12;
            UIScroll.Begin(list, ref mailListScroll, Mathf.Max(list.height, emails.Count * itemH));
            for (int i = 0; i < emails.Count; i++)
            {
                var m = emails[i];
                var row = new Rect(0, i * itemH, viewW, itemH - 2);
                string text = (m.read ? "" : "• ") + m.from + "   " + m.time + "\n" + Loc.Show(m.subject);
                if (UIButton.Draw(row, text, m == selectedMail ? listItemSelected : listItem)) Select(m);
                if (m.kept) GUI.DrawTexture(new Rect(row.xMax - 24, row.y + 6, 18, 18), IconFactory.App("star"), ScaleMode.ScaleToFit);
            }
            if (emails.Count == 0) GUI.Label(new Rect(10, 10, viewW - 20, 40), Loc.T("Boîte vide."), small);
            UIScroll.End();

            // En bas de la liste : supprimer d'un coup les emails déjà lus (sauf ceux qu'on garde)
            var bulk = new Rect(r.x + 8, r.yMax - 42, listW - 16, 34);
            int deletable = emails.Count(m => m.read && CanDelete(m) && !m.kept);
            if (!confirmDeleteRead)
            {
                GUI.enabled = deletable > 0;
                if (UIButton.Draw(bulk, Loc.F("Supprimer les lus ({0})", deletable), buyButton)) confirmDeleteRead = true;
                GUI.enabled = true;
            }
            else
            {
                if (UIButton.Draw(new Rect(bulk.x, bulk.y, bulk.width / 2 - 4, bulk.height), Loc.T("Annuler"), buyButton)) confirmDeleteRead = false;
                if (UIButton.Draw(new Rect(bulk.x + bulk.width / 2 + 4, bulk.y, bulk.width / 2 - 4, bulk.height), Loc.T("Oui, supprimer"), dangerButton))
                {
                    confirmDeleteRead = false;
                    int n = mail.RemoveAll(m => m.read && !m.kept && CanDelete(m));
                    if (selectedMail != null && !mail.Emails.Contains(selectedMail)) selectedMail = null;
                    Notify(Loc.R("{0} email(s) supprimé(s). Les emails gardés (étoile) sont toujours là.", n));
                }
            }

            var pane = new Rect(list.xMax + 20, r.y + 14, r.width - listW - 40, r.height - 28);
            if (selectedMail == null)
            {
                GUI.Label(pane, Loc.T("Choisis un email à gauche."), body);
                return;
            }

            // Boutons Garder / Supprimer en haut à droite
            float y = pane.y;
            var keepRect = new Rect(pane.xMax - 250, y, 120, 30);
            var delRect = new Rect(pane.xMax - 122, y, 122, 30);
            if (UIButton.Draw(keepRect, "     " + (selectedMail.kept ? Loc.T("Gardé") : Loc.T("Garder")), buyButton))
                selectedMail.kept = !selectedMail.kept;
            GUI.color = selectedMail.kept ? Color.white : new Color(1, 1, 1, 0.35f);
            GUI.DrawTexture(new Rect(keepRect.x + 8, keepRect.y + 5, 20, 20), IconFactory.App("star"), ScaleMode.ScaleToFit);
            GUI.color = Color.white;
            bool canDelete = CanDelete(selectedMail);
            GUI.enabled = canDelete;
            if (UIButton.Draw(delRect, Loc.T("Supprimer"), dangerButton))
            {
                int index = IndexOf(selectedMail);
                mail.Remove(selectedMail);
                selectedMail = null;
                if (mail.Emails.Count > 0) Select(mail.Emails[Mathf.Clamp(index, 0, mail.Emails.Count - 1)]);
                Notify(Loc.Raw("Email supprimé."));
                GUI.enabled = true;
                return;
            }
            GUI.enabled = true;
            if (!canDelete)
                GUI.Label(new Rect(pane.xMax - 250, y + 32, 250, 20), Loc.T("Ticket en cours : impossible à supprimer."), small);

            // Fenêtre étroite : le sujet passe sous les boutons (sinon il ne reste presque plus de place)
            float textW = pane.width - 262;
            if (textW < 240f) { y += canDelete ? 38f : 58f; textW = pane.width; }
            string subject = Loc.Para(selectedMail.subject, subjectStyle, textW);
            float subjectH = subjectStyle.CalcHeight(new GUIContent(subject), textW);
            GUI.Label(new Rect(pane.x, y, textW, subjectH), subject, subjectStyle); y += Mathf.Max(subjectH, 52) + 4;
            GUI.Label(new Rect(pane.x, y, pane.width, 22), Loc.T("De : ") + selectedMail.from + "     " + selectedMail.time, small); y += 30;

            // Email d'un client : statut du ticket + bouton pour travailler dessus
            if (selectedMail.ticket > 0 && missions != null)
            {
                var t = missions.Find(selectedMail.ticket);
                string status = t == null ? Loc.T("Ticket d'un autre jour (terminé ou annulé).")
                              : t.personal && t.done ? Loc.T("Menace neutralisée : ton PC est protégé.")
                              : t.personal && t.expired ? Loc.T("Alerte expirée : le pirate a eu le temps d'agir.")
                              : t.personal ? Loc.F("ALERTE PC : à régler avant {0}", DayCycle.Format(t.deadline))
                              : t.ToCash ? Loc.F("Ticket #{0:000} : RÉGLÉ ! Il ne reste plus qu'à te faire payer.", t.number)
                              : t.done ? Loc.F("Ticket #{0:000} : RÉGLÉ et PAYÉ ({1} DH). Merci !", t.number, t.reward)
                              : t.expired ? Loc.F("Ticket #{0:000} : annulé.", t.number)
                              : Loc.F("Ticket #{0:000} : {1} DH, avant {2}", t.number, t.pay, DayCycle.Format(t.deadline)) +
                                (t.late ? Loc.T("  (EN RETARD)") : "") +
                                (missions.ActiveTicket == t ? Loc.T("   -   c'est ton ticket en cours") : "");
                GUI.Label(new Rect(pane.x, y, pane.width, 22), status, small);
                y += 24;
                if (t != null && t.ToCash)
                {
                    if (UIButton.Draw(new Rect(pane.x, y, 260, 38), Loc.F("Encaisser {0} DH", t.reward), cashButton)) CashIn(t);
                    y += 48;
                }
                else if (t != null && t.Open && missions.ActiveTicket != t)
                {
                    if (UIButton.Draw(new Rect(pane.x, y, 260, 34), Loc.T("Travailler sur ce ticket"), buyButton))
                    {
                        missions.Select(t.number);
                        Open(App.Terminal);
                    }
                    y += 44;
                }
                else if (t != null && t.Open)
                {
                    if (UIButton.Draw(new Rect(pane.x, y, 220, 34), Loc.T("Ouvrir le Terminal"), buyButton)) Open(App.Terminal);
                    if (UIButton.Draw(new Rect(pane.x + 230, y, 250, 34), Loc.T("Vérifier / valider le ticket"), buyButton))
                    {
                        Open(App.Terminal);
                        terminal.RunCommand("verifier");
                    }
                    y += 44;
                }
            }

            // Email avec un lien : à toi de juger (expéditeur, lien, ton du message)
            if (!string.IsNullOrEmpty(selectedMail.link))
            {
                if (!selectedMail.decided)
                {
                    GUI.Label(new Rect(pane.x, y, pane.width, 22), Loc.T("Vrai email ou piège ? Regarde l'expéditeur, le lien et le ton du message."), small);
                    y += 26;
                    float bw = Mathf.Min(220f, pane.width / 2f - 8f);
                    if (UIButton.Draw(new Rect(pane.x, y, bw, 34), Loc.T("Signaler phishing"), buyButton)) phishing?.Decide(selectedMail, true);
                    if (UIButton.Draw(new Rect(pane.x + bw + 12, y, bw, 34), Loc.T("Ouvrir le lien"), buyButton)) phishing?.Decide(selectedMail, false);
                    y += 44;
                }
                else
                {
                    float vh = verdictStyle.CalcHeight(new GUIContent(selectedMail.verdict), pane.width - 20) + 14;
                    var box = new Rect(pane.x, y, pane.width, vh);
                    GUI.color = selectedMail.verdictGood ? new Color(0.85f, 1f, 0.87f) : new Color(1f, 0.85f, 0.85f);
                    GUI.DrawTexture(box, white);
                    GUI.color = Color.white;
                    GUI.Label(new Rect(box.x + 10, box.y + 7, box.width - 20, vh - 10), selectedMail.verdict, verdictStyle);
                    y += vh + 10;
                }
            }

            var bodyRect = new Rect(pane.x, y, pane.width, pane.yMax - y);
            string bodyText = Loc.IsArabic ? Loc.Para(selectedMail.body, body, bodyRect.width - 20) : selectedMail.body;
            float bodyHeight = body.CalcHeight(new GUIContent(bodyText), bodyRect.width - 20) + 20;
            UIScroll.Begin(bodyRect, ref mailBodyScroll, bodyHeight);
            GUI.Label(new Rect(0, 0, bodyRect.width - 20, bodyHeight), bodyText, body);
            UIScroll.End();
        }

        int IndexOf(Email e)
        {
            for (int i = 0; i < mail.Emails.Count; i++) if (mail.Emails[i] == e) return i;
            return 0;
        }

        /// <summary>On ne supprime pas l'email d'un ticket pas encore fini ou pas encore payé (sinon impossible d'y revenir).</summary>
        bool CanDelete(Email e)
        {
            if (e.ticket <= 0 || missions == null) return true;
            var t = missions.Find(e.ticket);
            return t == null || (!t.Open && !t.ToCash);
        }

        // ---------- PatchStore ----------

        const float StoreRowGap = 8f, StoreRightW = 194f;

        void DrawStore(Rect r)
        {
            float y = r.y + 14;
            GUI.Label(new Rect(r.x + 20, y, r.width - 40, 30), Loc.F("Ton solde : {0} DH", state.money), h2); y += 34;

            // Onglets : Outils (achat + niveaux) et Améliorations (PC, confort, logiciels).
            // Largeur calculée sur le texte : jamais coupé si la traduction est plus longue.
            string toolsLabel = Loc.T("Outils"), upgradesLabel = Loc.T("Améliorations");
            float toolsW = Mathf.Max(120f, storeTab.CalcSize(new GUIContent(toolsLabel)).x + 36f);
            float upgradesW = Mathf.Max(150f, storeTab.CalcSize(new GUIContent(upgradesLabel)).x + 36f);
            var tabTools = new Rect(r.x + 20, y, toolsW, 34);
            var tabUpgrades = new Rect(tabTools.xMax + 6, y, upgradesW, 34);
            if (UIButton.Draw(tabTools, toolsLabel, storeUpgradesTab ? storeTab : storeTabActive)) storeUpgradesTab = false;
            if (UIButton.Draw(tabUpgrades, upgradesLabel, storeUpgradesTab ? storeTabActive : storeTab)) storeUpgradesTab = true;
            y += 42;

            // Ligne des bonus actifs : hauteur calculée pour ne jamais être coupée
            string activeBonus = StoreBonusSummary();
            string bonusLine = string.IsNullOrEmpty(activeBonus)
                ? Loc.T("Les achats arrivent dans ton armoire (elle s'ouvre toute seule) et donnent des bonus permanents. Le livre se lit avec [E].")
                : Loc.T("Bonus actifs : ") + activeBonus;
            float bonusH = Mathf.Max(22f, small.CalcHeight(new GUIContent(bonusLine), r.width - 40));
            GUI.Label(new Rect(r.x + 20, y, r.width - 40, bonusH), bonusLine, small);
            y += bonusH + 8;

            var area = new Rect(r.x + 20, y, r.width - 40, r.yMax - y - 10);
            float viewW = area.width - 12;
            if (!storeUpgradesTab)
            {
                // Outils : hauteur de chaque ligne calculée sur son texte (aucun débordement en arabe / espagnol)
                float total = 0;
                foreach (var item in ItemCatalog.Tools)
                {
                    var def = Upgrades.Find(item.id);
                    if (def != null) total += StoreRowHeight(def, item, state.UpgradeLevel(item.id), viewW) + StoreRowGap;
                }
                UIScroll.Begin(area, ref storeScroll, total);
                float rowY = 0;
                foreach (var item in ItemCatalog.Tools)
                {
                    var def = Upgrades.Find(item.id);
                    if (def == null) continue;
                    int level = state.UpgradeLevel(item.id);
                    float h = StoreRowHeight(def, item, level, viewW);
                    DrawStoreRow(new Rect(0, rowY, viewW, h), def, item, level);
                    rowY += h + StoreRowGap;
                }
                UIScroll.End();
            }
            else
            {
                var list = Upgrades.NonTools;
                float total = 0;
                foreach (var def in list) total += StoreRowHeight(def, null, state.UpgradeLevel(def.id), viewW) + StoreRowGap;
                UIScroll.Begin(area, ref upgradeScroll, total);
                float rowY = 0;
                foreach (var def in list)
                {
                    int level = state.UpgradeLevel(def.id);
                    float h = StoreRowHeight(def, null, level, viewW);
                    DrawStoreRow(new Rect(0, rowY, viewW, h), def, null, level);
                    rowY += h + StoreRowGap;
                }
                UIScroll.End();
            }
        }

        /// <summary>Texte de gauche : description de l'outil pas encore acheté, sinon le bonus actuel.</summary>
        static string StoreLeftText(UpgradeDef def, StoreItem item, int level)
        {
            string current = def.EffectAt(level);
            return string.IsNullOrEmpty(current) && item != null
                ? Loc.T(item.description)
                : Loc.F("Bonus actuel : {0}", Loc.R(current));
        }

        /// <summary>Texte sous le bouton Améliorer (vide au niveau max).</summary>
        static string StoreNextText(UpgradeDef def, int level) =>
            level < def.maxLevel ? Loc.F("Bonus suivant : {0}", Loc.R(def.EffectAt(level + 1))) : "";

        /// <summary>Position du bouton "Où est-il ?" : toujours sous le texte de droite.</summary>
        static float StoreWhereY(float nextH) => Mathf.Max(80f, 42f + nextH + 4f);

        /// <summary>Hauteur d'une ligne du PatchStore : le plus bas des textes de gauche et de droite.</summary>
        float StoreRowHeight(UpgradeDef def, StoreItem item, int level, float width)
        {
            float leftW = Mathf.Max(130f, width - 320f);
            float leftH = small.CalcHeight(new GUIContent(StoreLeftText(def, item, level)), leftW);
            string next = StoreNextText(def, level);
            float nextH = string.IsNullOrEmpty(next) ? 0f : small.CalcHeight(new GUIContent(next), StoreRightW);
            float h = Mathf.Max(50f + leftH, 42f + nextH);
            if (item != null) h = Mathf.Max(h, StoreWhereY(nextH) + 26f);
            return h + 8f;
        }

        /// <summary>Une ligne du PatchStore : outil (item != null) ou amélioration (item == null).</summary>
        void DrawStoreRow(Rect row, UpgradeDef def, StoreItem item, int level)
        {
            float leftW = Mathf.Max(130f, row.width - 320f);
            float rightX = row.xMax - 206f;
            GUI.color = new Color(0, 0, 0, 0.05f);
            GUI.DrawTexture(row, white);
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(row.x + 8, row.y + 10, 64, 64), IconFactory.Tool(def.id), ScaleMode.ScaleToFit);

            GUI.Label(new Rect(row.x + 84, row.y + 6, leftW, 26), Loc.T(item != null ? item.name : def.name), h2);
            GUI.Label(new Rect(row.x + 84, row.y + 32, leftW, 18),
                item != null && level <= 0 ? Loc.T("Non acheté") : Loc.F("Niveau {0}/{1}", level, def.maxLevel), small);
            GUI.Label(new Rect(row.x + 84, row.y + 50, leftW, row.height - 58f), StoreLeftText(def, item, level), small);

            // Outil pas encore acheté : prix + bouton Acheter
            if (item != null && level <= 0)
            {
                GUI.Label(new Rect(rightX, row.y + 22, 80, 30), $"{def.PriceFor(0)} DH", h2);
                if (UIButton.Draw(new Rect(row.xMax - 112, row.y + 20, 102, 36), Loc.T("Acheter"), buyButton)) Buy(item);
                return;
            }

            string next = StoreNextText(def, level);
            float nextH = string.IsNullOrEmpty(next) ? 0f : small.CalcHeight(new GUIContent(next), StoreRightW);
            if (level < def.maxLevel)
            {
                if (UIButton.Draw(new Rect(rightX, row.y + 6, StoreRightW, 32), Loc.F("Améliorer ({0} DH)", def.PriceFor(level)), buyButton)) BuyUpgrade(def.id);
                GUI.Label(new Rect(rightX, row.y + 42, StoreRightW, nextH + 4f), next, small);
            }
            else
                GUI.Label(new Rect(rightX, row.y + 14, StoreRightW, 28), Loc.T("Niveau max"), h2);

            // Outils seulement : ouvre l'armoire et affiche une flèche jusqu'à l'objet
            if (item != null && UIButton.Draw(new Rect(rightX, row.y + StoreWhereY(nextH), StoreRightW, 26), Loc.T("Où est-il ?"), whereButton)) ShowWhere(item);
        }

        /// <summary>Achète le niveau suivant d'un outil ou d'une amélioration (débit + notification).</summary>
        void BuyUpgrade(string id)
        {
            var def = Upgrades.Find(id);
            if (def == null) return;
            int level = state.UpgradeLevel(id);
            if (level >= def.maxLevel) return;
            int price = def.PriceFor(level);
            if (!state.TrySpend(price, Loc.R("Amélioration : {0}", Loc.Raw(def.name))))
            {
                Notify(Loc.R("Solde insuffisant : il te faut {0} DH. Réussis des missions pour gagner de l'argent.", price));
                return;
            }
            state.Upgrade(id);
            Notify(Loc.R("Amélioré : {0} est maintenant niveau {1}. {2}", Loc.Raw(def.name), level + 1, Loc.R(def.EffectAt(level + 1))));
        }

        void Buy(StoreItem item)
        {
            if (!state.TrySpend(item.price, "PatchStore : " + Loc.Raw(item.name)))
            {
                Notify(Loc.R("Solde insuffisant : il te faut {0} DH. Réussis des missions pour gagner de l'argent.", item.price));
                return;
            }
            if (!wardrobe.AddTool(item))
            {
                state.Earn(item.price, Loc.Raw("Remboursement : armoire pleine"));
                Notify(Loc.Raw("Ton armoire est pleine, l'achat a été remboursé."));
                return;
            }
            state.ownedTools.Add(item.id);
            state.upgradeLevels[item.id] = 1;   // niveau 1 de l'outil (les niveaux 2 et 3 s'achètent dans l'onglet Outils)
            wardrobe.OpenDoors();
            if (wardrobe.LastAdded != null) Interaction.Waypoint.Set(wardrobe.LastAdded.transform, Loc.Raw(item.name));
            Notify(Loc.R("{0} acheté ! Il est dans ton armoire (elle est ouverte). Quitte le PC et suis la flèche jaune.", Loc.Raw(item.name)));
        }

        /// <summary>Montre où est un achat : ouvre l'armoire et active la flèche de guidage.</summary>
        void ShowWhere(StoreItem item)
        {
            var go = wardrobe != null ? wardrobe.FindTool(item.id) : null;
            if (go == null)
            {
                Notify(Loc.Raw("Introuvable dans l'armoire. Ses bonus restent actifs."));
                return;
            }
            wardrobe.OpenDoors();
            Interaction.Waypoint.Set(go.transform, Loc.Raw(item.name));
            Notify(Loc.R("Flèche activée : quitte le PC (Echap) et suis la flèche jaune jusqu'à {0}.", Loc.Raw(item.name)));
        }

        string StoreBonusSummary()
        {
            var parts = new List<string>();
            int payPct = Mathf.RoundToInt((state.MissionPayMultiplier - 1f) * 100f);
            if (payPct > 0) parts.Add(Loc.F("+{0}% paiement", payPct));
            if (state.MissionRepBonus > 0) parts.Add(Loc.F("+{0} rép./mission", state.MissionRepBonus));
            if (state.QuizBonusExtra > 0) parts.Add(Loc.F("+{0} DH/question", state.QuizBonusExtra));
            if (state.EnergyDrainMultiplier < 1f) parts.Add(Loc.F("-{0}% fatigue", Mathf.RoundToInt((1f - state.EnergyDrainMultiplier) * 100f)));
            if (state.HasTool("fido2")) parts.Add(Loc.F("protection phishing (+{0} DH/piège)", state.PhishingReportBonusExtra));
            if (state.TicketTimeMultiplier > 1f) parts.Add(Loc.F("temps tickets +{0}%", Mathf.RoundToInt((state.TicketTimeMultiplier - 1f) * 100f)));
            if (state.NapEnergyGain > 40f) parts.Add(Loc.F("lit : sieste +{0}%", Mathf.RoundToInt(state.NapEnergyGain)));
            if (state.InternetOutageChanceMultiplier < 1f) parts.Add(Loc.F("pannes internet -{0}%", Mathf.RoundToInt((1f - state.InternetOutageChanceMultiplier) * 100f)));
            if (state.HasTool("vpn")) parts.Add(Loc.T("attaques PC -50%"));
            if (state.HasTool("antivirus")) parts.Add(Loc.T("antivirus"));
            if (state.HasTool("sauvegarde")) parts.Add(Loc.T("sauvegarde cloud"));
            return string.Join(" | ", parts);
        }

        // ---------- Banque ----------

        void DrawBank(Rect r)
        {
            float y = r.y + 20;
            GUI.Label(new Rect(r.x + 24, y, r.width, 26), Loc.T("SOLDE DISPONIBLE"), small); y += 24;
            GUI.Label(new Rect(r.x + 24, y, r.width, 50), $"{state.money} DH", h1); y += 60;
            GUI.Label(new Rect(r.x + 24, y, r.width - 48, 24), Loc.T("Chaque mission réussie est payée par ton employeur. Les courses, les outils et le loyer sont débités ici."), small); y += 28;
            GUI.Label(new Rect(r.x + 24, y, r.width - 48, 44),
                Loc.F("Titre : {0}   -   Réputation : {1}", state.Title, state.reputation) +
                (state.NextTitleAt > 0 ? Loc.F(" (prochain titre à {0})", state.NextTitleAt) : "") +
                Loc.F("   -   Prochain loyer : {0} DH {1}", state.rentAmount, state.RentCountdown) +
                (Electricity.Instance != null ? Loc.F("   -   Électricité ce mois : {0:0.0} kWh = {1} DH", state.kwhThisMonth, Electricity.Instance.BillSoFar) : ""), body); y += 48;
            GUI.Label(new Rect(r.x + 24, y, r.width, 28), Loc.T("Dernières opérations"), h2); y += 34;

            var area = new Rect(r.x + 24, y, r.width - 48, r.yMax - y - 10);
            UIScroll.Begin(area, ref bankScroll, Mathf.Max(area.height, state.transactions.Count * 28));
            if (state.transactions.Count == 0) GUI.Label(new Rect(0, 0, area.width - 12, 26), Loc.T("Aucune opération pour l'instant."), body);
            for (int i = 0; i < state.transactions.Count; i++)
                GUI.Label(new Rect(0, i * 28, area.width - 12, 26), state.transactions[i], body);
            UIScroll.End();
        }

        // ---------- Immo : changer de logement ----------

        void DrawImmo(Rect r)
        {
            if (home == null) return;
            float y = r.y + 16;
            GUI.Label(new Rect(r.x + 24, y, r.width - 48, 50),
                Loc.F("Ton logement : {0} ({1}) - loyer {2} DH / mois, prochain {3}",
                    Loc.Raw(home.Info.name), home.Info.size, home.Info.rentPerMonth, state.RentCountdown), subjectStyle);
            y += 52;
            if (home.PendingTier >= 0)
            {
                GUI.Label(new Rect(r.x + 24, y, r.width - 48, 24),
                    Loc.F("Déménagement prévu demain matin vers : {0}. Va dormir !", Loc.Raw(RoomBuilder.Info((HomeTier)home.PendingTier).name)), warning);
                y += 28;
            }
            GUI.Label(new Rect(r.x + 24, y, r.width - 48, 24), Loc.T("Signer un bail : la caution est payée tout de suite, tu emménages le lendemain matin (après une nuit)."), small);
            y += 32;

            float cardH = 118;
            var area = new Rect(r.x + 24, y, r.width - 48, r.yMax - y - 10);
            UIScroll.Begin(area, ref immoScroll, RoomBuilder.Homes.Length * (cardH + 12));
            for (int i = 0; i < RoomBuilder.Homes.Length; i++)
            {
                var h = RoomBuilder.Homes[i];
                var card = new Rect(0, i * (cardH + 12), area.width - 12, cardH);
                GUI.color = h.tier == home.Tier ? new Color(0.85f, 0.95f, 0.85f) : new Color(0, 0, 0, 0.05f);
                GUI.DrawTexture(card, white);
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect(card.x + 10, card.y + 12, 56, 56), IconFactory.App("immo"), ScaleMode.ScaleToFit);
                GUI.Label(new Rect(card.x + 78, card.y + 8, card.width - 360, 28), $"{Loc.T(h.name)}   ({h.size})", h2);
                GUI.Label(new Rect(card.x + 78, card.y + 38, card.width - 360, 44), Loc.T(h.description), small);
                GUI.Label(new Rect(card.x + 78, card.y + 84, card.width - 360, 24),
                    Loc.F("Loyer : {0} DH / mois      Caution : {1} DH", h.rentPerMonth, h.deposit), body);

                var btn = new Rect(card.xMax - 270, card.y + 38, 250, 40);
                if (h.tier == home.Tier) GUI.Label(btn, Loc.T("C'est ton logement actuel"), body);
                else if (home.PendingTier == (int)h.tier) GUI.Label(btn, Loc.T("Emménagement demain matin"), body);
                else
                {
                    GUI.enabled = state.money >= h.deposit;
                    if (UIButton.Draw(btn, Loc.F("Signer (caution {0} DH)", h.deposit), buyButton) && state.TrySpend(h.deposit, Loc.Raw("Caution") + " " + Loc.Raw(h.name)))
                    {
                        home.PendingTier = (int)h.tier;
                        mail.Add("contact@immo-casa.ma", Loc.Raw("Bail signé : ") + Loc.Raw(h.name),
                            string.Format(Loc.Raw("Bonjour,\n\nVotre bail pour le logement '{0}' ({1}) est signé.\nCaution encaissée : {2} DH. Loyer : {3} DH par mois (+ électricité).\nLes déménageurs passent demain matin : dormez tranquille, on s'occupe de tout (frigo et armoire compris).\n\nL'agence Immo Casa"),
                                Loc.Raw(h.name), h.size, h.deposit, h.rentPerMonth));
                        Notify(Loc.R("Bail signé : {0}. Emménagement demain matin.", Loc.Raw(h.name)));
                    }
                    GUI.enabled = true;
                    if (state.money < h.deposit)
                        GUI.Label(new Rect(btn.x, btn.yMax + 2, btn.width, 22), Loc.F("Il te manque {0} DH", h.deposit - state.money), small);
                }
            }
            UIScroll.End();
        }

        // ---------- Barre des tâches et notifications ----------

        void DrawTaskbar()
        {
            var bar = new Rect(0, Screen.height - TaskbarH, Screen.width, TaskbarH);
            GUI.DrawTexture(bar, taskbarBg);
            // Bouton "Éteindre" (comme le menu Démarrer de Windows) : ferme les fenêtres et éteint le PC
            if (UIButton.Draw(new Rect(6, bar.y + 5, 98, 34), "   " + Loc.T("Éteindre"), dangerButton))
            {
                windows.Clear();
                PointerUp();
                shutdown?.Invoke();
                return;
            }
            DrawPowerGlyph(new Rect(12, bar.y + 13, 18, 18));

            // Un bouton par fenêtre ouverte, dans l'ordre d'ouverture (comme Windows)
            float x = 110;
            var active = windows.LastOrDefault(w => !w.minimized);
            foreach (var w in windows.OrderBy(w => (int)w.app).ToArray())
            {
                var r = new Rect(x, bar.y + 5, 150, 34);
                bool isActive = w == active;
                if (UIButton.Draw(r, "      " + ShortName(w.app), isActive ? taskButtonActive : taskButton))
                {
                    if (isActive) Minimize(w);                 // clic sur la fenêtre active = la réduire
                    else { w.minimized = false; BringToFront(w); }
                }
                GUI.DrawTexture(new Rect(r.x + 8, r.y + 6, 22, 22), IconFactory.App(IconId(w.app)), ScaleMode.ScaleToFit);
                if (w.minimized)
                {
                    GUI.color = new Color(1, 1, 1, 0.35f);
                    GUI.DrawTexture(new Rect(r.x + 20, r.yMax - 3, r.width - 40, 2), white);
                    GUI.color = Color.white;
                }
                x += 156;
            }

            string status = Loc.Show((needs != null ? Loc.R("Faim {0:0}%  Soif {1:0}%  Én. {2:0}%  Hyg. {3:0}%     ", needs.hunger, needs.thirst, needs.energy, needs.hygiene) : "") +
                            $"{state.money} DH     {DayCycle.Instance?.Header ?? DateTime.Now.ToString("HH:mm")}     " + Loc.Raw("[Echap] quitter le PC"));
            float sw = taskText.CalcSize(new GUIContent(status)).x;
            float statusX = Screen.width - sw - 16;
            if (statusX > x + 10)   // assez de place à droite des boutons (sinon on ne l'écrit pas, il serait coupé)
                GUI.Label(new Rect(statusX, bar.y, sw + 4, bar.height), status, taskText);
        }

        /// <summary>Petit symbole "marche / arrêt" (cercle ouvert + trait).</summary>
        void DrawPowerGlyph(Rect r)
        {
            if (Event.current.type != EventType.Repaint) return;
            GUI.DrawTexture(new Rect(r.center.x - 1, r.y, 2, r.height * 0.5f), white);
            GUI.DrawTexture(new Rect(r.x, r.y + r.height * 0.3f, 2, r.height * 0.6f), white);
            GUI.DrawTexture(new Rect(r.xMax - 2, r.y + r.height * 0.3f, 2, r.height * 0.6f), white);
            GUI.DrawTexture(new Rect(r.x, r.yMax - 2, r.width, 2), white);
        }

        static string ShortName(App app)
        {
            switch (app)
            {
                case App.Terminal: return "Terminal";
                case App.Mail: return "Mail";
                case App.Store: return "PatchStore";
                case App.Bank: return Loc.T("Banque");
                case App.Immo: return "Immo";
                case App.Academy: return "Academy";
                case App.Training: return "Formation";
                default: return "";
            }
        }

        void DrawToast()
        {
            if (toast == null || Time.time > toastUntil) return;
            string text = Loc.Show(toast);
            // Hauteur selon le texte : un message long (surtout en arabe) n'est plus coupé
            float h = Mathf.Max(76f, taskText.CalcHeight(new GUIContent(text), 420 - 28) + 20f);
            var r = new Rect(Screen.width - 440, Screen.height - TaskbarH - h - 14, 420, h);
            GUI.DrawTexture(r, titleBg);
            GUI.Label(new Rect(r.x + 14, r.y + 8, r.width - 28, r.height - 16), text, taskText);
        }

        // ---------- Styles ----------

        Lang stylesLang;

        void BuildStyles()
        {
            if (iconLabel != null && stylesLang == Loc.Current) return;
            stylesLang = Loc.Current;

            if (white == null)
            {
                white = Texture2D.whiteTexture;
                wallpaper = ProceduralWallpaper();
                windowBg = Tex(new Color(0.97f, 0.97f, 0.98f));
                titleBg = Tex(new Color(0.13f, 0.15f, 0.2f));
                titleBgDim = Tex(new Color(0.3f, 0.32f, 0.37f));
                taskbarBg = Tex(new Color(0.05f, 0.06f, 0.09f, 0.96f));
            }

            var left = Loc.Start(TextAnchor.MiddleLeft);
            var upperLeft = Loc.Start(TextAnchor.UpperLeft);

            iconHit = new GUIStyle(GUI.skin.button) { border = new RectOffset(0, 0, 0, 0) };
            iconHit.normal.background = iconHit.hover.background = iconHit.active.background = CachedTex(new Color(0, 0, 0, 0));
            iconLabel = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperCenter, fontSize = 14, fontStyle = FontStyle.Bold };
            iconLabel.normal.textColor = Color.white;

            h1Faded = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 64, fontStyle = FontStyle.Bold };
            h1Faded.normal.textColor = new Color(1, 1, 1, 0.08f);

            titleBar = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontSize = 15, fontStyle = FontStyle.Bold, clipping = TextClipping.Clip };
            titleBar.normal.textColor = Color.white;
            titleBarDim = new GUIStyle(titleBar);
            titleBarDim.normal.textColor = new Color(0.8f, 0.82f, 0.86f);

            winButton = new GUIStyle(GUI.skin.button) { fontSize = 14, border = new RectOffset(0, 0, 0, 0) };
            winButton.normal.background = CachedTex(new Color(1, 1, 1, 0f));
            winButton.hover.background = CachedTex(new Color(1, 1, 1, 0.18f));
            winButton.active.background = CachedTex(new Color(1, 1, 1, 0.3f));
            closeButton = new GUIStyle(winButton);
            closeButton.hover.background = CachedTex(new Color(0.9f, 0.17f, 0.15f));
            closeButton.active.background = CachedTex(new Color(0.7f, 0.1f, 0.1f));
            hoverStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 22 };
            hoverStyle.normal.textColor = Color.white;

            taskText = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontSize = 14, wordWrap = true };
            taskText.normal.textColor = Color.white;

            taskButton = new GUIStyle(GUI.skin.button) { fontSize = 14, alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };
            taskButton.normal.background = CachedTex(new Color(1, 1, 1, 0.06f));
            taskButton.hover.background = CachedTex(new Color(1, 1, 1, 0.16f));
            taskButton.normal.textColor = Color.white;
            taskButton.hover.textColor = Color.white;
            taskButtonActive = new GUIStyle(taskButton) { fontStyle = FontStyle.Bold };
            taskButtonActive.normal.background = CachedTex(new Color(0.25f, 0.45f, 0.8f));
            taskButtonActive.hover.background = CachedTex(new Color(0.3f, 0.52f, 0.88f));

            var dark = new Color(0.1f, 0.1f, 0.12f);
            h1 = new GUIStyle(GUI.skin.label) { fontSize = 40, fontStyle = FontStyle.Bold, alignment = upperLeft };
            h1.normal.textColor = new Color(0.1f, 0.45f, 0.25f);
            h2 = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, alignment = upperLeft, clipping = TextClipping.Clip };
            h2.normal.textColor = dark;
            subjectStyle = new GUIStyle(h2) { wordWrap = true };
            cashButton = ColoredButton(new Color(0.15f, 0.6f, 0.3f), 16);
            dangerButton = ColoredButton(new Color(0.78f, 0.2f, 0.18f), 14);
            body = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true, alignment = upperLeft };
            body.normal.textColor = dark;
            small = new GUIStyle(GUI.skin.label) { fontSize = 13, wordWrap = true, alignment = upperLeft };
            small.normal.textColor = new Color(0.35f, 0.35f, 0.4f);
            toolbarText = new GUIStyle(GUI.skin.label) { fontSize = 13, wordWrap = true, alignment = TextAnchor.MiddleLeft };
            warning = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true, fontStyle = FontStyle.Bold, alignment = upperLeft };
            warning.normal.textColor = new Color(0.7f, 0.05f, 0.05f);
            verdictStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true };
            verdictStyle.normal.textColor = new Color(0.1f, 0.1f, 0.12f);

            listItem = new GUIStyle(GUI.skin.button) { alignment = left, fontSize = 14, wordWrap = true, padding = new RectOffset(12, 8, 6, 6) };
            listItem.normal.background = CachedTex(new Color(1f, 1f, 1f));
            listItem.hover.background = CachedTex(new Color(0.9f, 0.94f, 1f));
            listItem.normal.textColor = dark;
            listItem.hover.textColor = dark;
            listItemSelected = new GUIStyle(listItem);
            listItemSelected.normal.background = CachedTex(new Color(0.8f, 0.88f, 1f));
            listItemSelected.hover.background = listItemSelected.normal.background;

            buyButton = new GUIStyle(GUI.skin.button) { fontSize = 15, fontStyle = FontStyle.Bold };

            // Onglets du PatchStore : gris clair pour l'onglet inactif, bleu pour l'actif
            storeTab = ColoredButton(new Color(0.86f, 0.88f, 0.92f), 15);
            storeTab.alignment = TextAnchor.MiddleCenter;
            storeTab.normal.textColor = storeTab.hover.textColor = storeTab.active.textColor = dark;
            storeTabActive = new GUIStyle(storeTab);
            storeTabActive.normal.background = CachedTex(new Color(0.2f, 0.45f, 0.85f));
            storeTabActive.hover.background = CachedTex(new Color(0.25f, 0.52f, 0.92f));
            storeTabActive.active.background = CachedTex(new Color(0.16f, 0.38f, 0.75f));
            storeTabActive.normal.textColor = storeTabActive.hover.textColor = storeTabActive.active.textColor = Color.white;
            whereButton = ColoredButton(new Color(0.15f, 0.6f, 0.3f), 13);   // petit bouton vert de 26 px de haut
        }

        readonly Dictionary<Color32, Texture2D> colorTexCache = new Dictionary<Color32, Texture2D>();

        Texture2D CachedTex(Color c)
        {
            Color32 key = c;
            if (colorTexCache.TryGetValue(key, out var existing) && existing != null) return existing;
            return colorTexCache[key] = Tex(c);
        }

        GUIStyle ColoredButton(Color c, int size)
        {
            var s = new GUIStyle(GUI.skin.button) { fontSize = size, fontStyle = FontStyle.Bold };
            s.normal.background = CachedTex(c);
            s.hover.background = CachedTex(c * 1.15f);
            s.active.background = CachedTex(c * 0.85f);
            s.normal.textColor = s.hover.textColor = s.active.textColor = Color.white;
            return s;
        }

        /// <summary>Fond d'écran : dégradé bleu nuit avec un léger halo.</summary>
        static Texture2D ProceduralWallpaper()
        {
            const int w = 64, h = 64;
            var t = new Texture2D(w, h) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float fy = (float)y / h, fx = (float)x / w;
                    var c = Color.Lerp(new Color(0.04f, 0.09f, 0.18f), new Color(0.09f, 0.22f, 0.38f), fy);
                    float glow = Mathf.Clamp01(1f - Vector2.Distance(new Vector2(fx, fy), new Vector2(0.7f, 0.65f)) * 1.6f);
                    t.SetPixel(x, y, c + new Color(0.05f, 0.08f, 0.12f) * glow);
                }
            t.Apply();
            return t;
        }

        static Texture2D Tex(Color c)
        {
            var t = new Texture2D(1, 1);
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }
    }
}
