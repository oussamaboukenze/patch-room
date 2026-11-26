using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using PatchRoom.Core;
using PatchRoom.Life;

namespace PatchRoom.World
{
    /// <summary>
    /// Le panier / sac de courses que le joueur porte.
    /// Chaque article a un poids : au-delà de 12 kg, on ne peut plus rien prendre,
    /// et plus le sac est lourd, plus on marche lentement.
    /// </summary>
    public class Basket : MonoBehaviour
    {
        public static Basket Instance { get; private set; }

        public const float MaxKg = 12f;

        /// <summary>Articles pris en rayon mais pas encore payés.</summary>
        public readonly List<FoodItem> Unpaid = new List<FoodItem>();
        /// <summary>Articles payés, à ramener à la maison.</summary>
        public readonly List<FoodItem> Paid = new List<FoodItem>();

        static readonly Dictionary<string, float> Weights = new Dictionary<string, float>
        {
            ["eau"] = 0.5f, ["soda"] = 0.35f, ["orange"] = 1.0f, ["pomme_jus"] = 1.0f, ["lben"] = 0.5f,
            ["the"] = 0.5f, ["energy"] = 0.25f, ["sandwich"] = 0.25f, ["tajine"] = 1.2f, ["pizza"] = 0.6f,
            ["msemen"] = 0.2f, ["salade"] = 0.35f, ["yaourt"] = 0.12f, ["pomme"] = 0.2f,
        };

        public static float WeightOf(FoodItem f) => Weights.TryGetValue(f.id, out var w) ? w : 0.5f;

        public int Count => Unpaid.Count + Paid.Count;
        public float Kg => Unpaid.Sum(WeightOf) + Paid.Sum(WeightOf);
        /// <summary>Total à payer, avec les promos du jour (réductions et "3 pour 2").</summary>
        public int UnpaidTotal => Unpaid.GroupBy(f => f).Sum(g => Deals.LineTotal(g.Key, g.Count()));

        /// <summary>Prix sans les promos (pour afficher l'économie).</summary>
        public int UnpaidFullPrice => Unpaid.Sum(f => f.price);

        public int UnpaidCount(FoodItem f) => Unpaid.Count(x => x == f);

        /// <summary>Combien d'exemplaires de cet article on peut encore porter (en plus de ce qu'on a déjà).</summary>
        public int CanCarryMore(FoodItem f) => Mathf.Max(0, Mathf.FloorToInt((MaxKg - Kg + 0.0001f) / WeightOf(f)));

        /// <summary>Vitesse de marche : 100 % avec un sac vide, 55 % à 12 kg.</summary>
        public float SpeedFactor => Mathf.Lerp(1f, 0.55f, Mathf.Clamp01(Kg / MaxKg));

        void Awake() => Instance = this;

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <summary>Prendre un article en rayon. Renvoie un message (déjà traduit) pour le joueur.</summary>
        public bool TryAdd(FoodItem f, out string message)
        {
            float after = Kg + WeightOf(f);
            if (after > MaxKg)
            {
                message = Loc.R("Trop lourd ! Ton sac pèse déjà {0:0.0} kg (maximum {1:0} kg). Paie et ramène tes courses, puis reviens.", Kg, MaxKg);
                return false;
            }
            Unpaid.Add(f);
            message = Loc.R("{0} dans le panier ({1} DH). Sac : {2:0.0} / {3:0} kg.", Loc.Raw(f.shortName), f.price, after, MaxKg) +
                      (after > MaxKg * 0.7f ? " " + Loc.Raw("Ça commence à peser : tu marches plus lentement.") : "");
            return true;
        }

        /// <summary>
        /// Choisit combien d'exemplaires de cet article sont dans le panier (0 = tout remettre en rayon).
        /// Renvoie un message pour le joueur.
        /// </summary>
        public bool SetUnpaidQuantity(FoodItem f, int qty, out string message)
        {
            int have = UnpaidCount(f);
            int max = have + CanCarryMore(f);
            if (qty > max)
            {
                message = Loc.R("Trop lourd ! Tu peux en porter {0} au maximum (sac : {1:0.0} / {2:0} kg).", max, Kg, MaxKg);
                return false;
            }
            Unpaid.RemoveAll(x => x == f);
            for (int i = 0; i < qty; i++) Unpaid.Add(f);
            float kg = Kg;
            if (qty == 0) message = Loc.R("{0} : remis en rayon.", Loc.Raw(f.shortName));
            else message = Loc.R("{0} x {1} dans le panier ({2} DH). Sac : {3:0.0} / {4:0} kg.", qty, Loc.Raw(f.shortName), Deals.LineTotal(f, qty), kg, MaxKg) +
                           (kg > MaxKg * 0.7f ? " " + Loc.Raw("Ça commence à peser : tu marches plus lentement.") : "");
            return true;
        }

        /// <summary>
        /// Passage en caisse. Si l'argent ne suffit pas, la caissière met de côté les articles les plus chers
        /// jusqu'à ce que ça passe. Renvoie le message à afficher.
        /// </summary>
        public string Checkout(GameState state)
        {
            if (Unpaid.Count == 0) return Loc.Raw("Ton panier est vide : prends des articles dans les rayons.");
            var removed = new List<string>();
            while (Unpaid.Count > 0 && UnpaidTotal > state.money)
            {
                var expensive = Unpaid.OrderByDescending(f => Deals.UnitPrice(f)).First();
                Unpaid.Remove(expensive);
                removed.Add(Loc.Raw(expensive.shortName));
            }
            if (Unpaid.Count == 0)
                return Loc.R("Pas assez d'argent ({0} DH) : la caissière remet tout en rayon.", state.money);

            int total = UnpaidTotal;
            int saved = UnpaidFullPrice - total;
            int n = Unpaid.Count;
            state.Debit(total, Loc.R("Supermarché ({0} article(s))", n));
            Paid.AddRange(Unpaid);
            Unpaid.Clear();
            string msg = Loc.R("Payé : {0} DH pour {1} article(s). Rentre chez toi pour les ranger dans le frigo.", total, n);
            if (saved > 0) msg += " " + Loc.R("Promos : tu as économisé {0} DH !", saved);
            if (removed.Count > 0) msg += " " + Loc.R("(Pas assez d'argent pour : {0})", string.Join(", ", removed));
            return msg;
        }

        /// <summary>On sort du magasin sans payer : les articles non payés retournent en rayon.</summary>
        public int ReturnUnpaid()
        {
            int n = Unpaid.Count;
            Unpaid.Clear();
            return n;
        }

        /// <summary>Arrivé à la maison : on vide le sac (les articles payés).</summary>
        public List<FoodItem> TakePaid()
        {
            var list = new List<FoodItem>(Paid);
            Paid.Clear();
            return list;
        }

        // ---------- Petit panneau en bas à droite ----------

        GUIStyle style;
        Texture2D bg;

        void OnGUI()
        {
            if (Count == 0 || PauseMenu.IsPaused) return;
            GUI.depth = -9;
            Loc.ApplyFont();
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, wordWrap = true };
                style.normal.textColor = Color.white;
                bg = new Texture2D(1, 1);
                bg.SetPixel(0, 0, new Color(0, 0, 0, 0.6f));
                bg.Apply();
            }
            if (ShopPicker.IsOpen) return;   // le panneau de choix montre déjà le panier
            var r = new Rect(Screen.width - 330, Screen.height - 150, 310, 110);
            GUI.DrawTexture(r, bg);
            float kg = Kg;
            string text = Loc.F("Sac de courses : {0} article(s)\nPoids : {1:0.0} / {2:0} kg", Count, kg, MaxKg);
            if (Unpaid.Count > 0) text += "\n" + Loc.F("Pas encore payé : {0} article(s), {1} DH (caisse)", Unpaid.Count, UnpaidTotal);
            GUI.Label(new Rect(r.x + 12, r.y + 8, r.width - 24, 74), text, style);

            // barre de poids : verte, orange puis rouge
            var bar = new Rect(r.x + 12, r.yMax - 20, r.width - 24, 10);
            GUI.color = new Color(1, 1, 1, 0.2f);
            GUI.DrawTexture(bar, Texture2D.whiteTexture);
            float k = Mathf.Clamp01(kg / MaxKg);
            GUI.color = k < 0.5f ? new Color(0.3f, 0.85f, 0.4f) : k < 0.8f ? new Color(1f, 0.65f, 0.2f) : new Color(0.95f, 0.25f, 0.25f);
            GUI.DrawTexture(new Rect(bar.x, bar.y, bar.width * k, bar.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
    }
}
