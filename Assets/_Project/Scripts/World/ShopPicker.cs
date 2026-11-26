using UnityEngine;
using UnityEngine.InputSystem;
using PatchRoom.Core;
using PatchRoom.Interaction;
using PatchRoom.Life;
using PatchRoom.Player;

namespace PatchRoom.World
{
    /// <summary>
    /// Fenêtre "combien en prendre ?" quand on vise un produit en rayon et qu'on appuie sur [E].
    /// On choisit la quantité (boutons - / +, flèches, molette), on voit le prix avec la promo,
    /// le poids du sac, puis on met dans le panier. 0 = tout remettre en rayon.
    /// </summary>
    public class ShopPicker : MonoBehaviour
    {
        public static ShopPicker Instance { get; private set; }
        public static bool IsOpen => Instance != null && Instance.food != null;

        [System.NonSerialized] public FirstPersonController player;
        [System.NonSerialized] public PlayerInteraction interaction;

        FoodItem food;
        int qty, already, maxQty;
        float openedAt;
        GUIStyle title, text, small, big, button, badge, strike;
        Texture2D dim, panel;

        void Awake() => Instance = this;

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Open(FoodItem f)
        {
            var basket = Basket.Instance;
            if (basket == null || f == null) return;
            food = f;
            already = basket.UnpaidCount(f);
            maxQty = already + basket.CanCarryMore(f);
            qty = Mathf.Min(Mathf.Max(1, already), Mathf.Max(maxQty, 0));
            if (already == 0 && maxQty == 0) qty = 0;
            openedAt = Time.unscaledTime;
            if (player != null) player.InputEnabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            UIButton.CancelPending();
            Sfx.Play("click", 0.5f);
        }

        /// <summary>Moment de la fermeture : le [E] qui valide ne doit pas rouvrir la fenêtre tout de suite.</summary>
        public static float LastClosed { get; private set; } = -10f;

        void Close()
        {
            food = null;
            LastClosed = Time.unscaledTime;
            if (player != null && interaction != null) player.InputEnabled = !interaction.InComputer;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Confirm()
        {
            var basket = Basket.Instance;
            if (basket == null || food == null) { Close(); return; }
            if (qty == already) { Close(); return; }   // rien n'a changé
            bool ok = basket.SetUnpaidQuantity(food, qty, out string message);
            interaction?.ShowMessage(message, 4f);
            Sfx.Play(ok ? "click" : "error", 0.6f);
            if (ok) Close();
        }

        void Update()
        {
            if (food == null) return;
            if (player != null) player.InputEnabled = false;
            if (Cursor.lockState != CursorLockMode.None) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            if (Time.unscaledTime - openedAt < 0.25f) return;   // le [E] qui a ouvert la fenêtre ne doit pas la valider

            var k = Keyboard.current;
            if (k != null)
            {
                if (k.escapeKey.wasPressedThisFrame) { Close(); return; }
                if (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame) { Confirm(); return; }
                if (k.rightArrowKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame || k.numpadPlusKey.wasPressedThisFrame) Change(+1);
                if (k.leftArrowKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame || k.qKey.wasPressedThisFrame || k.numpadMinusKey.wasPressedThisFrame) Change(-1);
                for (int i = 1; i <= 9; i++)   // taper directement un chiffre
                    if (k[(Key)((int)Key.Digit1 + i - 1)].wasPressedThisFrame) qty = Mathf.Min(i, maxQty);
            }
            var m = Mouse.current;
            if (m != null)
            {
                float wheel = m.scroll.ReadValue().y;
                if (wheel > 0.1f) Change(+1);
                else if (wheel < -0.1f) Change(-1);
            }
        }

        void Change(int delta)
        {
            int before = qty;
            qty = Mathf.Clamp(qty + delta, 0, maxQty);
            if (qty != before) Sfx.Play("click", 0.3f);
            else if (delta > 0) interaction?.ShowMessage(Loc.R("Trop lourd ! Tu peux en porter {0} au maximum (sac : {1:0.0} / {2:0} kg).", maxQty, Basket.Instance.Kg, Basket.MaxKg), 3f);
        }

        void OnGUI()
        {
            if (food == null) return;
            GUI.depth = -12;
            Loc.ApplyFont();
            Styles();

            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), dim);
            float w = 440, h = 400;
            var r = new Rect((Screen.width - w) / 2f, (Screen.height - h) / 2f, w, h);
            GUI.DrawTexture(r, panel);
            var deal = Deals.For(food);
            var basket = Basket.Instance;

            float x = r.x + 24, y = r.y + 20, tw = r.width - 48;
            GUI.DrawTexture(new Rect(x, y, 84, 84), IconFactory.Food(food.id), ScaleMode.ScaleToFit);
            GUI.Label(new Rect(x + 100, y + 2, tw - 100, 30), Loc.T(food.shortName), title);
            GUI.Label(new Rect(x + 100, y + 34, tw - 100, 22), Effects(food), small);
            // prix : barré + prix promo, ou prix normal
            if (deal != null && !deal.threeForTwo)
            {
                GUI.Label(new Rect(x + 100, y + 58, 80, 26), $"{food.price} DH", strike);
                GUI.color = new Color(0.85f, 0.15f, 0.12f);
                GUI.DrawTexture(new Rect(x + 100, y + 71, 62, 2), Texture2D.whiteTexture);
                GUI.color = Color.white;
                GUI.Label(new Rect(x + 175, y + 56, 90, 28), $"{Deals.UnitPrice(food)} DH", big);
            }
            else GUI.Label(new Rect(x + 100, y + 56, 120, 28), Loc.F("{0} DH / pièce", food.price), big);
            if (deal != null)
            {
                var b = new Rect(r.xMax - 110, r.y + 20, 86, 30);
                GUI.color = new Color(0.9f, 0.15f, 0.12f);
                GUI.DrawTexture(b, Texture2D.whiteTexture);
                GUI.color = Color.white;
                GUI.Label(b, Loc.Show(deal.Badge), badge);
            }
            y += 104;

            // quantité
            GUI.Label(new Rect(x, y, tw, 24), Loc.T("Combien en prendre ?"), text); y += 30;
            if (UIButton.Draw(new Rect(x + 60, y, 60, 52), "-", button)) Change(-1);
            GUI.Label(new Rect(x + 130, y, 120, 52), qty.ToString(), title.fontSize > 0 ? Big(title) : title);
            if (UIButton.Draw(new Rect(x + 260, y, 60, 52), "+", button)) Change(+1);
            y += 62;

            int line = Deals.LineTotal(food, qty);
            float kgAfter = basket.Kg + (qty - already) * Basket.WeightOf(food);
            GUI.Label(new Rect(x, y, tw, 24), Loc.F("Prix : {0} DH", line) +
                (deal != null && qty > 0 && food.price * qty > line ? "   " + Loc.F("(tu économises {0} DH)", food.price * qty - line) : ""), text); y += 26;
            if (deal != null && deal.threeForTwo)
            { GUI.Label(new Rect(x, y, tw, 22), Loc.T("Promo : prends-en 3, tu n'en paies que 2."), small); y += 22; }
            GUI.Label(new Rect(x, y, tw, 22), Loc.F("Sac : {0:0.0} / {1:0} kg  (max. {2} pièces de cet article)", kgAfter, Basket.MaxKg, maxQty), small); y += 22;
            if (already > 0) { GUI.Label(new Rect(x, y, tw, 22), Loc.F("Déjà dans ton panier : {0}  (0 = tout remettre en rayon)", already), small); }

            // boutons
            float by = r.yMax - 62;
            string ok = qty == 0 && already > 0 ? Loc.T("Remettre en rayon") : Loc.T("Mettre dans le panier");
            if (UIButton.Draw(new Rect(x, by, tw - 130, 44), ok + "  [E]", button)) Confirm();
            if (UIButton.Draw(new Rect(r.xMax - 24 - 120, by, 120, 44), Loc.T("Annuler") + " [Echap]", button)) Close();
        }

        GUIStyle bigQty;
        GUIStyle Big(GUIStyle s)
        {
            if (bigQty == null) bigQty = new GUIStyle(s) { fontSize = 36, alignment = TextAnchor.MiddleCenter };
            return bigQty;
        }

        static string Effects(FoodItem f)
        {
            var parts = new System.Collections.Generic.List<string>();
            if (f.hunger > 0) parts.Add(Loc.Raw("Faim") + $" +{f.hunger:0}");
            if (f.thirst > 0) parts.Add(Loc.Raw("Soif") + $" +{f.thirst:0}");
            if (f.energy > 0) parts.Add(Loc.Raw("Énergie") + $" +{f.energy:0}");
            parts.Add($"{Basket.WeightOf(f):0.##} kg");
            return Loc.Show(string.Join("   ", parts));
        }

        void Styles()
        {
            if (title != null) return;
            dim = Tex(new Color(0, 0, 0, 0.45f));
            panel = Tex(new Color(0.97f, 0.96f, 0.93f, 0.98f));
            title = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold };
            title.normal.textColor = new Color(0.12f, 0.12f, 0.14f);
            text = new GUIStyle(GUI.skin.label) { fontSize = 17 };
            text.normal.textColor = new Color(0.15f, 0.15f, 0.18f);
            small = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true };
            small.normal.textColor = new Color(0.35f, 0.35f, 0.4f);
            big = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
            big.normal.textColor = new Color(0.8f, 0.12f, 0.1f);
            strike = new GUIStyle(GUI.skin.label) { fontSize = 17 };
            strike.normal.textColor = new Color(0.45f, 0.45f, 0.5f);
            badge = new GUIStyle(GUI.skin.label) { fontSize = 17, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            badge.normal.textColor = Color.white;
            button = new GUIStyle(GUI.skin.button) { fontSize = 17, fontStyle = FontStyle.Bold };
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
