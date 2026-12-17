using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using PatchRoom.Core;
using PatchRoom.Interaction;
using PatchRoom.Life;

namespace PatchRoom.Phone
{
    /// <summary>
    /// Le téléphone du joueur (touche T) : Notes, Market (courses livrées à la porte) et Banque.
    /// </summary>
    public class PhoneUI : MonoBehaviour
    {
        [NonSerialized] public GameState state;
        [NonSerialized] public DeliveryService delivery;
        [NonSerialized] public PlayerInteraction player;
        [NonSerialized] public SaveSystem save;
        [NonSerialized] public MissionManager missions;

        enum PhoneScreen { Home, Notes, Market, Bank, Settings, Credit, Agenda, Messages, Health, Deals }

        // Crédit : montant et durée choisis
        int loanAmount = 1000, loanDays = 14;
        // Rappels "ticket bientôt en retard" déjà envoyés (n° de ticket)
        readonly HashSet<int> reminded = new HashSet<int>();

        bool open;
        PhoneScreen screen = PhoneScreen.Home;
        readonly Dictionary<FoodItem, int> cart = new Dictionary<FoodItem, int>();
        string newNote = "";
        bool confirmNewGame;
        Vector2 scroll;

        GUIStyle badgeStyle, title2, warnText, appButton, appLabel, selectedButton, title, text, small, row, smallButton, bigButton, priceStyle;
        Texture2D phoneBg, screenBg, headerBg, white;

        public bool IsOpen => open;
        public bool debugClicks = false;

        void Start()
        {
            if (state != null)
                state.SmsReceived += m =>
                {
                    Sfx.Play("notify", 0.5f);
                    if (!open && player != null) player.ShowMessage(Loc.R("SMS de {0} : {1}", m.from, m.text), 5f);
                };
        }

        void Update()
        {
            UIButton.PollInput();   // clics de souris pour le téléphone et le bureau du PC
            RemindDeadlines();

            // Dans l'éditeur, un clic peut re-verrouiller le curseur : on le libère tant que le téléphone est ouvert
            if (open && Cursor.lockState != CursorLockMode.None)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            if (PauseMenu.IsPaused) return;

            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            bool typing = GUIUtility.keyboardControl != 0;   // en train d'écrire une note

            if (open && keyboard.escapeKey.wasPressedThisFrame)
            {
                // Échap = retour : d'abord quitter le clavier, puis revenir à l'accueil, puis ranger le téléphone
                if (typing) GUIUtility.keyboardControl = 0;
                else if (screen != PhoneScreen.Home) { screen = PhoneScreen.Home; scroll = Vector2.zero; }
                else SetOpen(false);
            }
            else if (!typing && keyboard.tKey.wasPressedThisFrame)
            {
                if (open) SetOpen(false);
                else if (!player.InComputer && !player.Busy) SetOpen(true);
            }
        }

        public void Close() { if (open) SetOpen(false); }

        void SetOpen(bool value)
        {
            open = value;
            player.player.InputEnabled = !value;
            Cursor.lockState = value ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = value;
            GUIUtility.keyboardControl = 0;
            if (value) { screen = PhoneScreen.Home; scroll = Vector2.zero; }
            confirmNewGame = false;
        }

        // ---------- Dessin ----------

        void OnGUI()
        {
            if (!open) return;
            GUI.depth = -5;
            Loc.ApplyFont();
            BuildStyles();
            if (debugClicks && Event.current.type == EventType.MouseDown)
                player.ShowMessage($"[debug] clic {Event.current.mousePosition} écran={screen}");

            float w = 380, h = Mathf.Min(720, UnityEngine.Screen.height - 60);
            var phone = new Rect(UnityEngine.Screen.width - w - 40, (UnityEngine.Screen.height - h) / 2f, w, h);
            GUI.DrawTexture(phone, phoneBg);
            var display = new Rect(phone.x + 12, phone.y + 40, phone.width - 24, phone.height - 90);
            GUI.DrawTexture(display, screenBg);

            // Barre d'état
            GUI.Label(new Rect(phone.x + 24, phone.y + 10, 200, 24), (DayCycle.Instance != null ? Loc.F("J{0}  {1}", DayCycle.Instance.Day, DayCycle.Instance.Clock) : DateTime.Now.ToString("HH:mm")), small);
            GUI.Label(new Rect(phone.xMax - 140, phone.y + 10, 120, 24), $"{state.money} DH", small);

            switch (screen)
            {
                case PhoneScreen.Home: DrawHome(display); break;
                case PhoneScreen.Notes: DrawNotes(display); break;
                case PhoneScreen.Market: DrawMarket(display); break;
                case PhoneScreen.Bank: DrawBank(display); break;
                case PhoneScreen.Settings: DrawSettings(display); break;
                case PhoneScreen.Credit: DrawCredit(display); break;
                case PhoneScreen.Agenda: DrawAgenda(display); break;
                case PhoneScreen.Messages: DrawMessages(display); break;
                case PhoneScreen.Health: DrawHealth(display); break;
                case PhoneScreen.Deals: DrawDeals(display); break;
            }

            // Bouton "accueil"
            if (UIButton.Draw(new Rect(phone.center.x - 50, phone.yMax - 42, 100, 30), screen == PhoneScreen.Home ? Loc.T("Ranger (T)") : Loc.T("Accueil"), smallButton))
            {
                if (screen == PhoneScreen.Home) SetOpen(false);
                else { screen = PhoneScreen.Home; scroll = Vector2.zero; GUIUtility.keyboardControl = 0; }
            }
        }

        void Header(Rect d, string name)
        {
            var bar = new Rect(d.x, d.y, d.width, 46);
            GUI.DrawTexture(bar, headerBg);
            GUI.Label(new Rect(bar.x + 14, bar.y, bar.width - 28, bar.height), Loc.T(name), title);
        }

        void DrawHome(Rect d)
        {
            Header(d, "Bonjour !");
            // 9 applications sur une grille de 3 colonnes
            float size = 70, gapX = 34, rowH = size + 40;
            float x0 = d.x + (d.width - (size * 3 + gapX * 2)) / 2f, y0 = d.y + 62;
            var apps = new (string icon, string label, PhoneScreen target)[]
            {
                ("notes", "Notes", PhoneScreen.Notes), ("market", "Market", PhoneScreen.Market), ("bank", "Banque", PhoneScreen.Bank),
                ("credit", "Crédit", PhoneScreen.Credit), ("agenda", "Agenda", PhoneScreen.Agenda), ("messages", "Messages", PhoneScreen.Messages),
                ("deals", "Promos", PhoneScreen.Deals), ("health", "Santé", PhoneScreen.Health), ("settings", "Réglages", PhoneScreen.Settings),
            };
            for (int i = 0; i < apps.Length; i++)
            {
                var r = new Rect(x0 + (i % 3) * (size + gapX), y0 + (i / 3) * rowH, size, size);
                if (AppIcon(r, apps[i].icon, apps[i].label))
                {
                    screen = apps[i].target;
                    scroll = Vector2.zero;
                    if (screen == PhoneScreen.Messages) foreach (var m in state.messages) m.read = true;
                }
                if (apps[i].target == PhoneScreen.Messages && state.UnreadSms > 0) Badge(r, state.UnreadSms);
            }

            float y = y0 + 3 * rowH + 4;
            GUI.Label(new Rect(d.x + 20, y, d.width - 40, 22), Loc.F("{0}  -  réputation {1}", state.Title, state.reputation), row); y += 26;
            GUI.Label(new Rect(d.x + 20, y, d.width - 40, 22), Loc.F("Loyer ({0} DH) {1}", state.rentAmount, state.RentCountdown), row); y += 30;
            if (delivery.PendingCount > 0)
                GUI.Label(new Rect(d.x + 20, y, d.width - 40, 60),
                    Loc.F("Livraison en cours : arrivée dans {0:0} s, devant la porte.", delivery.SecondsUntilNext), text);
        }

        /// <summary>Pastille rouge avec un nombre (SMS non lus).</summary>
        void Badge(Rect icon, int count)
        {
            var b = new Rect(icon.xMax - 16, icon.y - 6, 24, 22);
            GUI.color = new Color(0.9f, 0.15f, 0.15f);
            GUI.DrawTexture(b, white);
            GUI.color = Color.white;
            GUI.Label(b, count > 9 ? "9+" : count.ToString(), badgeStyle);
        }

        /// <summary>Logo d'application (dessiné par IconFactory) avec son nom dessous.</summary>
        bool AppIcon(Rect r, string iconId, string label)
        {
            var e = Event.current;
            if (e.type == EventType.Repaint && r.Contains(e.mousePosition))
            {
                GUI.color = new Color(0, 0, 0, 0.06f);
                GUI.DrawTexture(new Rect(r.x - 8, r.y - 6, r.width + 16, r.height + 32), white);
                GUI.color = Color.white;
            }
            GUI.DrawTexture(r, IconFactory.App(iconId), ScaleMode.ScaleToFit);
            GUI.Label(new Rect(r.x - 20, r.yMax + 4, r.width + 40, 22), Loc.T(label), appLabel);
            // Zone cliquable invisible en style "bouton" (avec un style "label", le clic n'est pas toujours détecté)
            var hit = new Rect(r.x, r.y, r.width, r.height + 24);
            GUI.Label(hit, "", appButton);
            return UIButton.WasClicked(hit);
        }

        // ---------- Notes ----------

        void DrawNotes(Rect d)
        {
            Header(d, "Notes");
            float y = d.y + 56;

            GUI.Label(new Rect(d.x + 14, y, d.width - 28, 22), Loc.T("Nouvelle note :"), small); y += 22;
            newNote = GUI.TextArea(new Rect(d.x + 14, y, d.width - 28, 70), newNote, 300); y += 76;
            if (UIButton.Draw(new Rect(d.x + 14, y, d.width - 28, 32), Loc.T("Ajouter la note"), bigButton) && newNote.Trim().Length > 0)
            {
                state.notes.Insert(0, newNote.Trim());
                newNote = "";
                GUIUtility.keyboardControl = 0;
            }
            y += 42;

            var area = new Rect(d.x + 10, y, d.width - 20, d.yMax - y - 8);
            float w = area.width - 20;
            // Hauteur de chaque note selon la longueur du texte : une note longue n'est plus coupée
            float total = 0;
            var heights = new List<float>(state.notes.Count);
            foreach (var note in state.notes)
            {
                float nh = Mathf.Max(44f, text.CalcHeight(new GUIContent(note), w - 50) + 12f);
                heights.Add(nh);
                total += nh + 6f;
            }
            UIScroll.Begin(area, ref scroll, Mathf.Max(area.height, total));
            float yy = 0;
            for (int i = 0; i < state.notes.Count; i++)
            {
                var r = new Rect(0, yy, w, heights[i]);
                GUI.color = new Color(1f, 0.97f, 0.8f);
                GUI.DrawTexture(r, white);
                GUI.color = Color.white;
                GUI.Label(new Rect(r.x + 8, r.y + 4, r.width - 50, r.height - 8), state.notes[i], text);
                if (UIButton.Draw(new Rect(r.xMax - 36, r.y + 8, 30, 26), "X", smallButton))
                {
                    state.notes.RemoveAt(i);
                    break;
                }
                yy += heights[i] + 6f;
            }
            UIScroll.End();
        }

        // ---------- Market ----------

        void DrawMarket(Rect d)
        {
            Header(d, "Market - livré chez toi");
            float y = d.y + 52;
            GUI.Label(new Rect(d.x + 14, y, d.width - 28, 20), Loc.F("Livraison en {0:0} s, devant ta porte (+{1} DH). Moins cher : le supermarché d'en face.", delivery.deliverySeconds, DeliveryFee), small);
            y += 24;

            float footer = 96;
            var area = new Rect(d.x + 6, y, d.width - 12, d.yMax - y - footer);
            float itemH = 56;
            var foods = ItemCatalog.Foods;
            var view = new Rect(0, 0, area.width - 20, foods.Length * itemH);
            UIScroll.Begin(area, ref scroll, view.height);
            for (int i = 0; i < foods.Length; i++)
            {
                var f = foods[i];
                var r = new Rect(0, i * itemH, view.width, itemH - 4);
                GUI.color = new Color(0, 0, 0, 0.04f);
                GUI.DrawTexture(r, white);
                GUI.color = Color.white;   // sinon toute la liste reste transparente
                GUI.DrawTexture(new Rect(r.x + 4, r.y + 3, 46, 46), IconFactory.Food(f.id), ScaleMode.ScaleToFit);

                // Ligne 1 : nom (assez large pour les longs noms) + prix à droite
                GUI.Label(new Rect(r.x + 58, r.y + 4, r.width - 138, 22), Loc.T(f.shortName), row);
                GUI.Label(new Rect(r.xMax - 72, r.y + 4, 64, 22), $"{f.price} DH", priceStyle);
                // Ligne 2 : effets + quantité (- nombre +) à droite
                GUI.Label(new Rect(r.x + 58, r.y + 27, r.width - 146, 18), Effects(f), small);
                cart.TryGetValue(f, out int qty);
                if (UIButton.Draw(new Rect(r.xMax - 80, r.y + 24, 24, 24), "-", smallButton) && qty > 0) SetQty(f, qty - 1);
                GUI.Label(new Rect(r.xMax - 56, r.y + 26, 22, 22), qty.ToString(), row);
                if (UIButton.Draw(new Rect(r.xMax - 32, r.y + 24, 24, 24), "+", smallButton)) SetQty(f, qty + 1);
            }
            UIScroll.End();

            int total = cart.Sum(c => c.Key.price * c.Value);
            int count = cart.Sum(c => c.Value);
            float fy = d.yMax - footer + 8;
            if (count > 0) total += DeliveryFee;   // frais de livraison
            GUI.Label(new Rect(d.x + 14, fy, d.width - 28, 24), Loc.F("Panier : {0} article(s)   Total : {1} DH", count, total), row);
            GUI.enabled = count > 0;
            if (UIButton.Draw(new Rect(d.x + 14, fy + 30, d.width - 110, 40), Loc.F("Commander ({0} DH)", total), bigButton)) Checkout(total);
            if (UIButton.Draw(new Rect(d.xMax - 88, fy + 30, 74, 40), Loc.T("Vider"), smallButton)) cart.Clear();
            GUI.enabled = true;
        }

        static string Effects(FoodItem f)
        {
            var parts = new List<string>();
            if (f.hunger > 0) parts.Add(Loc.Raw("Faim") + $" +{f.hunger:0}");
            if (f.thirst > 0) parts.Add(Loc.Raw("Soif") + $" +{f.thirst:0}");
            if (f.energy > 0) parts.Add(Loc.Raw("Énergie") + $" +{f.energy:0}");
            return Loc.Show(string.Join("  ", parts));
        }

        void SetQty(FoodItem f, int qty)
        {
            if (qty <= 0) cart.Remove(f);
            else cart[f] = Mathf.Min(qty, 10);
        }

        /// <summary>Frais de livraison : faire ses courses au supermarché d'en face est moins cher.</summary>
        public const int DeliveryFee = 15;

        void Checkout(int total)
        {
            if (!state.TrySpend(total, Loc.Raw("Market : courses")))
            {
                player.ShowMessage(Loc.R("Solde insuffisant ({0} DH). Réussis des missions pour gagner de l'argent.", state.money));
                return;
            }

            var items = new List<FoodItem>();
            foreach (var pair in cart)
                for (int i = 0; i < pair.Value; i++) items.Add(pair.Key);
            delivery.Order(items);
            cart.Clear();
            player.ShowMessage(Loc.R("Commande payée ({0} DH). Livraison dans {1:0} secondes !", total, delivery.deliverySeconds));
            screen = PhoneScreen.Home;
        }

        // ---------- Banque ----------

        void DrawBank(Rect d)
        {
            Header(d, "Banque");
            float y = d.y + 66;
            GUI.DrawTexture(new Rect(d.xMax - 74, y - 4, 54, 54), IconFactory.App("bank"), ScaleMode.ScaleToFit);
            GUI.Label(new Rect(d.x + 20, y, d.width - 40, 22), Loc.T("Solde"), small); y += 22;
            GUI.Label(new Rect(d.x + 20, y, d.width - 40, 44), $"{state.money} DH", title); y += 54;
            GUI.Label(new Rect(d.x + 20, y, d.width - 40, 22), Loc.F("Prochain loyer : {0} DH {1}", state.rentAmount, state.RentCountdown), text); y += 24;
            if (Electricity.Instance != null)
            {
                GUI.Label(new Rect(d.x + 20, y, d.width - 40, 40), Loc.F("Électricité ce mois : {0:0.0} kWh = {1} DH (payée avec le loyer)", state.kwhThisMonth, Electricity.Instance.BillSoFar), text);
                y += 40;
            }
            GUI.Label(new Rect(d.x + 20, y, d.width - 40, 22), Loc.T("Dernières opérations :"), row); y += 28;

            var area = new Rect(d.x + 14, y, d.width - 28, d.yMax - y - 8);
            var view = new Rect(0, 0, area.width - 20, Mathf.Max(area.height, state.transactions.Count * 26));
            UIScroll.Begin(area, ref scroll, view.height);
            if (state.transactions.Count == 0) GUI.Label(new Rect(0, 0, view.width, 24), Loc.T("Aucune opération."), text);
            for (int i = 0; i < state.transactions.Count; i++)
                GUI.Label(new Rect(0, i * 26, view.width, 24), state.transactions[i], text);
            UIScroll.End();
        }

        // ---------- Crédit (PatchBank) ----------

        void DrawCredit(Rect d)
        {
            Header(d, "Crédit - PatchBank");
            float x = d.x + 16, w = d.width - 32, y = d.y + 58;
            var loan = state.loan;

            if (loan != null)
            {
                GUI.Label(new Rect(x, y, w, 22), Loc.T("TON CRÉDIT EN COURS"), row); y += 26;
                GUI.Label(new Rect(x, y, w, 40), Loc.F("Emprunté : {0} DH   -   À rendre : {1} DH\n(intérêts : {2} DH)", loan.principal, loan.total, loan.Interest), text); y += 44;
                GUI.Label(new Rect(x, y, w, 36), $"{loan.remaining} DH", title2); y += 38;
                GUI.Label(new Rect(x, y, w, 40), Loc.F("Reste à payer, en {0} jour(s).\nProchain prélèvement demain matin : {1} DH.", loan.daysLeft, loan.NextInstallment), text); y += 46;
                if (loan.missed > 0)
                {
                    GUI.Label(new Rect(x, y, w, 40), Loc.F("Échéances ratées : {0} (pénalités ajoutées). Garde assez d'argent le matin !", loan.missed), warnText);
                    y += 44;
                }
                // barre de progression
                float done = 1f - loan.remaining / (float)Mathf.Max(1, loan.total + 1);
                GUI.color = new Color(0, 0, 0, 0.1f); GUI.DrawTexture(new Rect(x, y, w, 12), white);
                GUI.color = new Color(0.2f, 0.65f, 0.4f); GUI.DrawTexture(new Rect(x, y, w * Mathf.Clamp01(done), 12), white);
                GUI.color = Color.white;
                y += 26;

                int payoff = loan.EarlyPayoff;
                GUI.Label(new Rect(x, y, w, 40), Loc.F("Tout rembourser maintenant : {0} DH (tu économises {1} DH d'intérêts).", payoff, loan.remaining - payoff), small); y += 40;
                GUI.enabled = state.money >= payoff;
                if (UIButton.Draw(new Rect(x, y, w, 40), Loc.F("Rembourser tout ({0} DH)", payoff), bigButton))
                    if (state.RepayEarly()) player.ShowMessage("Crédit remboursé. Bravo !");
                GUI.enabled = true;
                return;
            }

            GUI.Label(new Rect(x, y, w, 40), Loc.F("Ton plafond : {0} DH (il monte avec ta réputation, maximum {1} DH).", state.LoanLimit, LoanOffers.MaxLoan), small); y += 40;

            GUI.Label(new Rect(x, y, w, 22), Loc.T("1. Combien ?"), row); y += 24;
            float bw = (w - 16) / 3f;
            for (int i = 0; i < LoanOffers.Amounts.Length; i++)
            {
                int a = LoanOffers.Amounts[i];
                var r = new Rect(x + (i % 3) * (bw + 8), y + (i / 3) * 40, bw, 34);
                GUI.enabled = a <= state.LoanLimit;
                if (UIButton.Draw(r, $"{a} DH", a == loanAmount ? selectedButton : bigButton)) loanAmount = a;
                GUI.enabled = true;
            }
            if (loanAmount > state.LoanLimit) loanAmount = LoanOffers.Amounts[0];
            y += 86;

            GUI.Label(new Rect(x, y, w, 22), Loc.T("2. Sur combien de jours ?"), row); y += 24;
            for (int i = 0; i < LoanOffers.Durations.Length; i++)
            {
                int days = LoanOffers.Durations[i];
                var r = new Rect(x + i * (bw + 8), y, bw, 40);
                string label = Loc.F("{0} j  (+{1}%)", days, Mathf.RoundToInt(LoanOffers.Rate(days) * 100));
                if (UIButton.Draw(r, label, days == loanDays ? selectedButton : bigButton)) loanDays = days;
            }
            y += 50;

            int total = LoanOffers.Total(loanAmount, loanDays);
            int perDay = Mathf.CeilToInt(total / (float)loanDays);
            GUI.Label(new Rect(x, y, w, 60), Loc.F("Tu reçois {0} DH maintenant.\nTu rends {1} DH (intérêts : {2} DH),\nsoit environ {3} DH prélevés chaque matin.", loanAmount, total, total - loanAmount, perDay), text);
            y += 64;
            GUI.Label(new Rect(x, y, w, 40), Loc.T("Échéance ratée (compte trop bas) = +10 % de pénalité et -2 de réputation. Un seul crédit à la fois."), small);
            y += 40;
            if (UIButton.Draw(new Rect(x, y, w, 42), Loc.F("Emprunter {0} DH", loanAmount), bigButton) && state.TakeLoan(loanAmount, loanDays))
                player.ShowMessage(Loc.R("+{0} DH sur ton compte. Pense aux échéances !", loanAmount));
        }

        // ---------- Agenda : tickets du jour, loyer, crédit ----------

        // ---------- Promos du supermarché ----------

        void DrawDeals(Rect d)
        {
            Header(d, "Promos du jour");
            float y = d.y + 52;
            bool open = World.OutsideWorld.StoreOpen;
            string intro = Loc.F("Au supermarché d'en face, aujourd'hui seulement. Ouvert de 09:00 à 22:00 : {0}.",
                Loc.Raw(open ? "ouvert maintenant" : "fermé maintenant"));
            float introH = small.CalcHeight(new GUIContent(intro), d.width - 28);   // hauteur selon le texte
            GUI.Label(new Rect(d.x + 14, y, d.width - 28, introH), intro, small);
            y += introH + 6;

            // Les promos (en grand)
            var deals = Deals.Today;
            foreach (var deal in deals)
            {
                var f = deal.food;
                var r = new Rect(d.x + 8, y, d.width - 16, 58);
                GUI.color = new Color(1f, 0.85f, 0.2f, 0.25f);
                GUI.DrawTexture(r, white);
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect(r.x + 4, r.y + 5, 48, 48), IconFactory.Food(f.id), ScaleMode.ScaleToFit);
                GUI.Label(new Rect(r.x + 58, r.y + 6, 170, 22), Loc.T(f.shortName), row);
                string detail = deal.threeForTwo
                    ? Loc.F("3 pour {0} DH au lieu de {1} DH", Deals.LineTotal(f, 3), f.price * 3)
                    : Loc.F("{0} DH au lieu de {1} DH", Deals.UnitPrice(f), f.price);
                GUI.Label(new Rect(r.x + 58, r.y + 30, 200, 20), detail, small);
                var b = new Rect(r.xMax - 76, r.y + 14, 68, 28);
                GUI.color = new Color(0.9f, 0.15f, 0.12f);
                GUI.DrawTexture(b, white);
                GUI.color = Color.white;
                GUI.Label(b, Loc.Show(deal.Badge), badgeStyle);
                y += 62;
            }
            GUI.Label(new Rect(d.x + 14, y, d.width - 28, 20), Loc.T("Nouvelles promos chaque matin (SMS)."), small);
            y += 26;

            // Tous les prix du magasin (pour préparer sa liste)
            GUI.Label(new Rect(d.x + 14, y, d.width - 28, 20), Loc.T("Prix en magasin (sans livraison) :"), row);
            y += 24;
            float footer = 58;
            var area = new Rect(d.x + 6, y, d.width - 12, d.yMax - y - footer);
            var foods = ItemCatalog.Foods;
            float itemH = 30;
            UIScroll.Begin(area, ref scroll, foods.Length * itemH);
            for (int i = 0; i < foods.Length; i++)
            {
                var f = foods[i];
                var r = new Rect(0, i * itemH, area.width - 20, itemH - 2);
                GUI.DrawTexture(new Rect(r.x + 4, r.y + 2, 24, 24), IconFactory.Food(f.id), ScaleMode.ScaleToFit);
                GUI.Label(new Rect(r.x + 34, r.y + 4, 170, 22), Loc.T(f.shortName), small);
                var deal = Deals.For(f);
                string price = deal == null || deal.threeForTwo ? $"{f.price} DH" : $"{Deals.UnitPrice(f)} DH";
                if (deal != null) GUI.Label(new Rect(r.xMax - 140, r.y + 4, 60, 22), Loc.Show(deal.Badge), small);
                GUI.Label(new Rect(r.xMax - 80, r.y + 4, 74, 22), price, priceStyle);
            }
            UIScroll.End();

            // Y aller
            if (UIButton.Draw(new Rect(d.x + 14, d.yMax - footer + 8, d.width - 28, 40), Loc.T("Y aller (itinéraire)"), bigButton))
            {
                var world = World.OutsideWorld.Instance;
                if (world != null && world.IsOutside && world.StoreEntrance != null)
                {
                    Interaction.Waypoint.Set(world.StoreEntrance, Loc.Raw("Supermarché"));
                    SetOpen(false);
                }
                else player.ShowMessage("Sors par la porte d'entrée de chez toi : le supermarché est juste en face, de l'autre côté de la rue.", 6f);
            }
        }

        void DrawAgenda(Rect d)
        {
            Header(d, "Agenda");
            var area = new Rect(d.x + 6, d.y + 50, d.width - 12, d.yMax - d.y - 50 - 6);
            float w = area.width - 16;
            // Une seule fonction mesure et dessine : l'agenda défile s'il dépasse l'écran (tickets + rappels)
            float total = AgendaBody(w, 0, false);
            UIScroll.Begin(area, ref scroll, total);
            AgendaBody(w, 0, true);
            UIScroll.End();
        }

        /// <summary>
        /// Corps de l'Agenda. draw = false : mesure seulement (retourne la hauteur totale).
        /// draw = true : dessine à partir de y. Les deux passes utilisent les mêmes calculs de hauteur.
        /// </summary>
        float AgendaBody(float w, float y, bool draw)
        {
            const float x = 8f;
            float innerW = w - x;
            var day = DayCycle.Instance;
            if (day != null)
            {
                float h = row.CalcHeight(new GUIContent(Loc.Show(day.Header)), innerW);
                if (draw) GUI.Label(new Rect(x, y, innerW, h), Loc.Show(day.Header), row);
                y += h + 6f;
            }

            if (draw) GUI.Label(new Rect(x, y, innerW, 22), Loc.T("TICKETS DU JOUR"), row);
            y += 24f;
            if (missions == null || missions.Today.Count == 0)
            {
                if (draw) GUI.Label(new Rect(x, y, innerW, 22), Loc.T("Pas de ticket aujourd'hui."), text);
                y += 26f;
            }
            else
            {
                foreach (var t in missions.Today.OrderBy(t => t.deadline))
                {
                    string status = t.ToCash ? Loc.Raw("à encaisser")
                                  : t.done ? Loc.Raw("payé")
                                  : t.expired ? Loc.Raw("annulé")
                                  : t.late ? Loc.Raw("EN RETARD")
                                  : missions.ActiveTicket == t ? Loc.Raw("en cours") : Loc.Raw("à faire");
                    if (draw)
                    {
                        var r = new Rect(x, y, innerW, 46);
                        GUI.color = t.Open ? (t.late ? new Color(1f, 0.85f, 0.85f) : new Color(1f, 0.97f, 0.85f)) : new Color(0.88f, 0.96f, 0.88f);
                        GUI.DrawTexture(r, white);
                        GUI.color = Color.white;
                        GUI.Label(new Rect(r.x + 8, r.y + 3, r.width - 16, 20),
                            Loc.Show($"#{t.number:000}   {DayCycle.Format(t.deadline)}   {t.pay} DH   -   {status}"), row);
                        GUI.Label(new Rect(r.x + 8, r.y + 23, r.width - 16, 20), t.Subject, small);
                    }
                    y += 50f;
                }
            }

            y += 8f;
            if (draw) GUI.Label(new Rect(x, y, innerW, 22), Loc.T("À NE PAS OUBLIER"), row);
            y += 24f;

            y = AgendaLine(x, y, innerW, Loc.F("Loyer : {0} DH {1}", state.rentAmount, state.RentCountdown), text, draw);
            if (state.loan != null)
                y = AgendaLine(x, y, innerW, Loc.F("Crédit : {0} DH prélevés demain matin", state.loan.NextInstallment), text, draw);
            if (Electricity.Instance != null)
                y = AgendaLine(x, y, innerW, Loc.F("Électricité : {0} DH pour l'instant (en ce moment : {1:0} W)", Electricity.Instance.BillSoFar, Electricity.Instance.CurrentWatts), text, draw);
            if (missions != null && missions.MoreToCome)
                y = AgendaLine(x, y, innerW, Loc.T("D'autres clients peuvent encore écrire aujourd'hui (jusqu'à 18:00). Tu recevras un SMS."), small, draw);
            y = AgendaLine(x, y, innerW, Loc.T("Journée de travail : 8:00 - 18:00. Dodo possible dès 18:00. À 2:00, tu t'endors sur place."), small, draw);
            y = AgendaLine(x, y, innerW, Loc.T("Supermarché d'en face : ouvert de 09:00 à 22:00 (sors par la porte d'entrée)."), small, draw);
            if (RandomEvents.Instance != null && RandomEvents.Instance.StatusText != "")
                y = AgendaLine(x, y, innerW, Loc.Show(RandomEvents.Instance.StatusText), warnText, draw);
            y = AgendaLine(x, y, innerW, Loc.F("Cette semaine : {0} ticket(s) réglé(s), {1} perdu(s). Évaluation du chef lundi matin (note A à F, prime).",
                state.weekSolved, state.weekExpired), small, draw);
            return y + 6f;
        }

        /// <summary>Une ligne de texte de l'Agenda : hauteur calculée sur le texte (mesure et dessin identiques).</summary>
        float AgendaLine(float x, float y, float w, string content, GUIStyle style, bool draw)
        {
            float h = style.CalcHeight(new GUIContent(content), w);
            if (draw) GUI.Label(new Rect(x, y, w, h), content, style);
            return y + h + 4f;
        }

        /// <summary>SMS d'alerte 1 h (de jeu) avant l'heure limite d'un ticket pas encore réglé.</summary>
        void RemindDeadlines()
        {
            var day = DayCycle.Instance;
            if (missions == null || day == null || state == null) return;
            foreach (var t in missions.Today)
            {
                if (!t.Open || t.late || reminded.Contains(t.number)) continue;
                float left = t.deadline - day.Minutes;
                if (left > 0f && left <= 60f)
                {
                    reminded.Add(t.number);
                    state.Sms(t.Client, Loc.R("Ticket #{0:000} : il reste moins d'1 heure (avant {1}) ! Après, ton paiement baisse de 40 %.", t.number, DayCycle.Format(t.deadline)));
                }
            }
        }

        // ---------- Messages (SMS) ----------

        void DrawMessages(Rect d)
        {
            Header(d, "Messages");
            float y = d.y + 54;
            var area = new Rect(d.x + 8, y, d.width - 16, d.yMax - y - 50);
            float w = area.width - 16;

            // hauteur de chaque bulle selon la longueur du texte
            float total = 0;
            var heights = new List<float>();
            foreach (var m in state.messages)
            {
                float h = text.CalcHeight(new GUIContent(Loc.Para(m.text, text, w - 20)), w - 20) + 34;
                heights.Add(h);
                total += h + 8;
            }

            UIScroll.Begin(area, ref scroll, Mathf.Max(area.height, total));
            if (state.messages.Count == 0) GUI.Label(new Rect(8, 8, w, 24), Loc.T("Aucun message."), text);
            float yy = 0;
            for (int i = 0; i < state.messages.Count; i++)
            {
                var m = state.messages[i];
                var r = new Rect(0, yy, w, heights[i]);
                GUI.color = new Color(0.86f, 0.92f, 1f);
                GUI.DrawTexture(r, white);
                GUI.color = Color.white;
                GUI.Label(new Rect(r.x + 10, r.y + 5, r.width - 20, 20), Loc.Show(m.from + "   " + m.time), row);
                GUI.Label(new Rect(r.x + 10, r.y + 26, r.width - 20, r.height - 28), Loc.Para(m.text, text, r.width - 20), text);
                yy += heights[i] + 8;
            }
            UIScroll.End();

            GUI.enabled = state.messages.Count > 0;
            if (UIButton.Draw(new Rect(d.x + 14, d.yMax - 44, d.width - 28, 36), Loc.T("Tout effacer"), bigButton)) state.messages.Clear();
            GUI.enabled = true;
        }

        // ---------- Santé : besoins et temps restant ----------

        void DrawHealth(Rect d)
        {
            Header(d, "Santé");
            var needs = player.Needs;
            float x = d.x + 16, w = d.width - 32, y = d.y + 62;
            float energyHours = needs.energyHours / Mathf.Max(0.1f, state.EnergyDrainMultiplier);
            HealthRow(x, ref y, w, "Faim", needs.hunger, needs.hungerHours, "Mange quelque chose (frigo ou Market).");
            HealthRow(x, ref y, w, "Soif", needs.thirst, needs.thirstHours, "Une bouteille d'eau 0,5 L remet la soif à 100.");
            HealthRow(x, ref y, w, "Énergie", needs.energy, energyHours, "Dors dans le lit (à partir de 18:00) ou fais une sieste.");
            HealthRow(x, ref y, w, "Hygiène", needs.hygiene, needs.hygieneHours, "Prends une douche.");
            y += 6;
            GUI.Label(new Rect(x, y, w, 60), Loc.T("À 0 % il y a des conséquences : malaise (faim + soif), tu t'endors (énergie), les clients sentent... (hygiène)."), small);
        }

        void HealthRow(float x, ref float y, float w, string label, float value, float fullHours, string tip)
        {
            float hoursLeft = value / 100f * fullHours;
            GUI.Label(new Rect(x, y, w, 22), Loc.T(label), row);
            GUI.Label(new Rect(x, y, w, 22), Loc.F("{0:0}%  -  vide dans ~{1:0.0} h", value, hoursLeft), priceStyle);
            y += 24;
            GUI.color = new Color(0, 0, 0, 0.1f); GUI.DrawTexture(new Rect(x, y, w, 12), white);
            GUI.color = value > 50f ? new Color(0.3f, 0.75f, 0.4f) : value > 25f ? new Color(1f, 0.65f, 0.2f) : new Color(0.9f, 0.25f, 0.25f);
            GUI.DrawTexture(new Rect(x, y, w * value / 100f, 12), white);
            GUI.color = Color.white;
            y += 16;
            GUI.Label(new Rect(x, y, w, 36), Loc.T(tip), small);
            y += 44;
        }

        // ---------- Réglages : sauvegarde, son, nouvelle partie ----------

        void DrawSettings(Rect d)
        {
            Header(d, "Réglages");
            float y = d.y + 70, x = d.x + 20, w = d.width - 40;

            float y0 = d.y + 56;
            y = y0;
            GUI.Label(new Rect(x, y, w, 22), Loc.T("LANGUE"), row); y += 24;
            // Quatre boutons : la langue choisie est en bleu
            float lw = (w - 12) / 2f;
            for (int i = 0; i < Loc.All.Length; i++)
            {
                var lang = Loc.All[i];
                var lr = new Rect(x + (i % 2) * (lw + 12), y + (i / 2) * 42, lw, 36);
                if (UIButton.Draw(lr, Loc.NativeName(lang), lang == Loc.Current ? selectedButton : bigButton)) Loc.Set(lang);
            }
            y += 92;

            GUI.Label(new Rect(x, y, w, 22), Loc.T("SAUVEGARDE"), row); y += 24;
            GUI.Label(new Rect(x, y, w, 40), Loc.F("Automatique chaque minute et après chaque mission.\nDernière : {0}", save?.LastSaveTime), small); y += 44;
            if (UIButton.Draw(new Rect(x, y, w, 38), Loc.T("Sauvegarder maintenant"), bigButton) && save != null)
            {
                save.Save();
                player.ShowMessage("Partie sauvegardée.");
            }
            y += 50;

            GUI.Label(new Rect(x, y, w, 22), Loc.T("SON"), row); y += 24;
            if (UIButton.Draw(new Rect(x, y, w, 38), Sfx.Enabled ? Loc.T("Son : activé (cliquer pour couper)") : Loc.T("Son : coupé (cliquer pour activer)"), bigButton))
                Sfx.SetEnabled(!Sfx.Enabled);
            y += 50;

            GUI.Label(new Rect(x, y, w, 22), Loc.T("NOUVELLE PARTIE"), row); y += 24;
            GUI.Label(new Rect(x, y, w, 36), Loc.T("Efface la sauvegarde et recommence au ticket #001."), small); y += 36;
            if (!confirmNewGame)
            {
                if (UIButton.Draw(new Rect(x, y, w, 38), Loc.T("Nouvelle partie"), bigButton)) confirmNewGame = true;
                return;
            }

            // Confirmation : deux boutons à des endroits différents pour éviter un double-clic par erreur
            GUI.Label(new Rect(x, y, w, 22), Loc.T("Tout effacer ? (argent, missions, frigo...)"), row); y += 28;
            if (UIButton.Draw(new Rect(x, y, w / 2 - 6, 38), Loc.T("Annuler"), bigButton)) confirmNewGame = false;
            if (UIButton.Draw(new Rect(x + w / 2 + 6, y, w / 2 - 6, 38), Loc.T("Oui, effacer"), bigButton) && save != null)
            {
                confirmNewGame = false;
                SetOpen(false);
                Core.PauseMenu.SkipNextTitle = true;
                save.NewGame();
            }
        }

        // ---------- Styles ----------

        void BuildStyles()
        {
            if (appButton != null) return;
            white = Texture2D.whiteTexture;
            phoneBg = Tex(new Color(0.08f, 0.08f, 0.1f));
            screenBg = Tex(new Color(0.96f, 0.96f, 0.97f));
            headerBg = Tex(new Color(0.2f, 0.25f, 0.4f));

            var dark = new Color(0.1f, 0.1f, 0.12f);
            // Style "bouton" (et pas "label") : sinon le clic n'est pas détecté
            appButton = new GUIStyle(GUI.skin.button) { alignment = TextAnchor.LowerCenter, fontSize = 15, fontStyle = FontStyle.Bold, padding = new RectOffset(0, 0, 0, 10), border = new RectOffset(0, 0, 0, 0) };
            appButton.normal.background = Tex(new Color(0, 0, 0, 0));
            appButton.hover.background = Tex(new Color(1, 1, 1, 0f));
            appButton.active.background = Tex(new Color(0, 0, 0, 0.2f));
            appButton.normal.textColor = Color.white;
            appButton.hover.textColor = Color.white;
            appButton.active.textColor = Color.white;

            title = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontSize = 20, fontStyle = FontStyle.Bold };
            title.normal.textColor = Color.white;
            text = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true };
            text.normal.textColor = dark;
            small = new GUIStyle(GUI.skin.label) { fontSize = 12, wordWrap = true };
            small.normal.textColor = new Color(0.45f, 0.45f, 0.5f);
            row = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold };
            row.normal.textColor = dark;
            priceStyle = new GUIStyle(row) { alignment = TextAnchor.MiddleRight };
            smallButton = new GUIStyle(GUI.skin.button) { fontSize = 13, fontStyle = FontStyle.Bold };
            bigButton = new GUIStyle(GUI.skin.button) { fontSize = 15, fontStyle = FontStyle.Bold };
            selectedButton = new GUIStyle(bigButton);
            selectedButton.normal.background = Tex(new Color(0.2f, 0.45f, 0.85f));
            selectedButton.hover.background = Tex(new Color(0.25f, 0.52f, 0.92f));
            selectedButton.normal.textColor = selectedButton.hover.textColor = Color.white;
            badgeStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 12, fontStyle = FontStyle.Bold };
            badgeStyle.normal.textColor = Color.white;
            title2 = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold };
            title2.normal.textColor = new Color(0.75f, 0.2f, 0.15f);
            warnText = new GUIStyle(GUI.skin.label) { fontSize = 13, wordWrap = true, fontStyle = FontStyle.Bold };
            warnText.normal.textColor = new Color(0.75f, 0.1f, 0.1f);
            appLabel = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperCenter, fontSize = 13, fontStyle = FontStyle.Bold };
            appLabel.normal.textColor = new Color(0.15f, 0.15f, 0.2f);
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
