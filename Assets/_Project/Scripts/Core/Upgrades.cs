namespace PatchRoom.Core
{
    /// <summary>
    /// Une amélioration achetable au PatchStore (outil, matériel, confort ou logiciel).
    /// Les textes (name, effects) sont écrits en français : ce sont les clés de traduction.
    /// </summary>
    public class UpgradeDef
    {
        public string id;
        public bool isTool;       // true = outil de l'onglet Outils : niveau 1 = achat, objet 3D dans l'armoire
        public string name;
        public int maxLevel;
        public int[] prices;      // prices[niveau actuel] = prix pour passer au niveau suivant
        public string[] effects;  // effects[niveau] = bonus à ce niveau (index = niveau)

        /// <summary>Prix pour passer du niveau donné au niveau suivant (0 = niveau max).</summary>
        public int PriceFor(int level) => level >= 0 && level < prices.Length ? prices[level] : 0;

        /// <summary>Texte français du bonus à ce niveau.</summary>
        public string EffectAt(int level) => level >= 0 && level < effects.Length ? effects[level] : "";
    }

    /// <summary>
    /// Catalogue des améliorations. Les outils sont aussi listés ici pour leurs prix de niveau
    /// (niveau 2 = 1,5 × prix de base, niveau 3 = 2,5 × prix de base) et leurs bonus par niveau.
    /// </summary>
    public static class Upgrades
    {
        public static readonly UpgradeDef[] All =
        {
            // ---------- Outils (achetés dans l'onglet Outils) ----------
            new UpgradeDef
            {
                id = "usb128", isTool = true, name = "Clé USB 128 Go", maxLevel = 3,
                prices = new[] { 80, 120, 200 },
                effects = new[] { "", "+5 % paiement missions", "+8 % paiement missions", "+12 % paiement missions" },
            },
            new UpgradeDef
            {
                id = "fido2", isTool = true, name = "Clé de sécurité FIDO2", maxLevel = 3,
                prices = new[] { 250, 375, 625 },
                effects = new[]
                {
                    "", "Phishing : pertes -50 %, +10 DH par piège",
                    "Phishing : pertes -65 %, +15 DH par piège",
                    "Phishing : pertes -75 %, +20 DH par piège",
                },
            },
            new UpgradeDef
            {
                id = "livre", isTool = true, name = "Livre : Bases de la cybersécurité", maxLevel = 3,
                prices = new[] { 150, 225, 375 },
                effects = new[]
                {
                    "", "+1 rép./mission, +15 DH par bonne réponse",
                    "+2 rép./mission, +20 DH par bonne réponse",
                    "+3 rép./mission, +25 DH par bonne réponse",
                },
            },
            new UpgradeDef
            {
                id = "casque", isTool = true, name = "Casque anti-bruit", maxLevel = 3,
                prices = new[] { 400, 600, 1000 },
                effects = new[] { "", "Fatigue -20 %", "Fatigue -30 %", "Fatigue -40 %" },
            },
            new UpgradeDef
            {
                id = "rpi5", isTool = true, name = "Raspberry Pi 5", maxLevel = 3,
                prices = new[] { 900, 1350, 2250 },
                effects = new[] { "", "+10 % paiement missions", "+15 % paiement missions", "+20 % paiement missions" },
            },
            new UpgradeDef
            {
                id = "ecran", isTool = true, name = "Second écran", maxLevel = 3,
                prices = new[] { 1200, 1800, 3000 },
                effects = new[] { "", "+15 % paiement missions", "+22 % paiement missions", "+30 % paiement missions" },
            },

            // ---------- Matériel (onglet Améliorations) ----------
            new UpgradeDef
            {
                id = "pc", isTool = false, name = "Tour d'atelier", maxLevel = 3,
                prices = new[] { 1500, 3000, 5500 },
                effects = new[]
                {
                    "Temps normal sur les tickets", "Temps des tickets +10 %",
                    "Temps des tickets +20 %", "Temps des tickets +30 %",
                },
            },

            // ---------- Confort du logement ----------
            new UpgradeDef
            {
                id = "lit", isTool = false, name = "Lit ergonomique", maxLevel = 3,
                prices = new[] { 800, 1600, 3000 },
                effects = new[]
                {
                    "Réveil normal : faim/soif -20 %, sieste +40 %",
                    "Réveil à 2h : énergie 70 %, faim/soif -15 %, sieste +50 %",
                    "Réveil à 2h : énergie 80 %, faim/soif -10 %, sieste +60 %",
                    "Réveil à 2h : énergie 90 %, faim/soif -5 %, sieste +70 %",
                },
            },
            new UpgradeDef
            {
                id = "fibre", isTool = false, name = "Box fibre", maxLevel = 3,
                prices = new[] { 1000, 2000, 3800 },
                effects = new[]
                {
                    "Pannes internet normales",
                    "Pannes internet : chance -40 %, durée -20 %",
                    "Pannes internet : chance -60 %, durée -40 %",
                    "Pannes internet : chance -80 %, durée -60 %",
                },
            },

            // ---------- Logiciels (achat unique) ----------
            new UpgradeDef
            {
                id = "vpn", isTool = false, name = "VPN", maxLevel = 1,
                prices = new[] { 400 },
                effects = new[] { "Aucune protection", "Attaques contre ton PC -50 %" },
            },
            new UpgradeDef
            {
                id = "antivirus", isTool = false, name = "Antivirus Pro", maxLevel = 1,
                prices = new[] { 1000 },
                effects = new[] { "Aucune protection", "+60 min pour régler une attaque, pertes phishing -25 %" },
            },
            new UpgradeDef
            {
                id = "sauvegarde", isTool = false, name = "Sauvegarde cloud", maxLevel = 1,
                prices = new[] { 300 },
                effects = new[] { "Aucune sauvegarde", "Argent volé divisé par 2" },
            },
        };

        /// <summary>Améliorations hors outils (onglet Améliorations), calculée une seule fois.</summary>
        public static readonly UpgradeDef[] NonTools = System.Array.FindAll(All, u => !u.isTool);

        /// <summary>Retrouve une amélioration par son id (null si inconnue).</summary>
        public static UpgradeDef Find(string id)
        {
            foreach (var u in All) if (u.id == id) return u;
            return null;
        }
    }
}
