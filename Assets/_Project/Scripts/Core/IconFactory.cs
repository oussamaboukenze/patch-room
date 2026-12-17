using System.Collections.Generic;
using UnityEngine;

namespace PatchRoom.Core
{
    /// <summary>
    /// Dessine les logos des applications (PC, téléphone) et les icônes des articles (nourriture, outils)
    /// directement en code : formes lissées (cercles, rectangles arrondis, traits, polygones).
    /// Chaque icône est créée une seule fois puis gardée en mémoire.
    /// </summary>
    public static class IconFactory
    {
        const int Size = 128;
        static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();

        /// <summary>Logo d'application : terminal, mail, store, bank, immo, notes, market, settings.</summary>
        public static Texture2D App(string id) => Get("app:" + id, () => DrawApp(id));

        /// <summary>Icône d'un aliment du catalogue (id = "eau", "pizza"...).</summary>
        public static Texture2D Food(string id) => Get("food:" + id, () => DrawFood(id));

        /// <summary>Icône d'un outil du PatchStore (id = "usb128", "fido2"...).</summary>
        public static Texture2D Tool(string id) => Get("tool:" + id, () => DrawTool(id));

        static Texture2D Get(string key, System.Func<Canvas> draw)
        {
            if (cache.TryGetValue(key, out var t) && t != null) return t;
            t = draw().ToTexture(key);
            cache[key] = t;
            return t;
        }

        // ================= Logos des applications =================

        static Canvas DrawApp(string id)
        {
            var c = new Canvas(Size);
            var W = Color.white;
            switch (id)
            {
                case "terminal":
                    c.AppTile(Hex(0x2B2F36), Hex(0x111317));
                    c.RoundRect(0.18f, 0.24f, 0.82f, 0.30f, 0.03f, Hex(0x3A3F48));          // barre de titre
                    c.Circle(0.24f, 0.27f, 0.018f, Hex(0xFF5F56));
                    c.Circle(0.30f, 0.27f, 0.018f, Hex(0xFFBD2E));
                    c.Circle(0.36f, 0.27f, 0.018f, Hex(0x27C93F));
                    c.Line(0.28f, 0.42f, 0.44f, 0.55f, 0.045f, Hex(0x5CFF7A));               // >
                    c.Line(0.44f, 0.55f, 0.28f, 0.68f, 0.045f, Hex(0x5CFF7A));
                    c.RoundRect(0.50f, 0.64f, 0.72f, 0.71f, 0.02f, Hex(0x5CFF7A));           // _
                    break;

                case "mail":
                    c.AppTile(Hex(0x4FA3FF), Hex(0x1C5FD6));
                    c.RoundRect(0.20f, 0.30f, 0.80f, 0.72f, 0.05f, W);
                    c.Line(0.23f, 0.34f, 0.50f, 0.54f, 0.035f, Hex(0x1C5FD6));
                    c.Line(0.50f, 0.54f, 0.77f, 0.34f, 0.035f, Hex(0x1C5FD6));
                    c.Circle(0.76f, 0.30f, 0.07f, Hex(0xFF4D4D));                         // pastille
                    break;

                case "store":
                    c.AppTile(Hex(0xFFA43A), Hex(0xE0560E));
                    c.Ring(0.50f, 0.38f, 0.12f, 0.03f, W, onlyTop: true);                   // anse du sac
                    c.Polygon(W, 0.22f, 0.36f, 0.78f, 0.36f, 0.74f, 0.80f, 0.26f, 0.80f);
                    c.Circle(0.50f, 0.58f, 0.09f, Hex(0xE0560E));
                    c.Line(0.46f, 0.58f, 0.49f, 0.62f, 0.02f, W);
                    c.Line(0.49f, 0.62f, 0.55f, 0.54f, 0.02f, W);
                    break;

                case "bank":
                    c.AppTile(Hex(0x34C77B), Hex(0x13804A));
                    c.Polygon(W, 0.50f, 0.18f, 0.82f, 0.38f, 0.18f, 0.38f);                 // toit
                    for (int i = 0; i < 4; i++)
                    {
                        float x = 0.27f + i * 0.155f;
                        c.RoundRect(x - 0.035f, 0.43f, x + 0.035f, 0.70f, 0.01f, W);        // colonnes
                    }
                    c.RoundRect(0.18f, 0.73f, 0.82f, 0.81f, 0.02f, W);
                    c.Circle(0.50f, 0.30f, 0.035f, Hex(0x13804A));
                    break;

                case "immo":
                    c.AppTile(Hex(0xB07CE8), Hex(0x6A35B0));
                    c.Polygon(W, 0.50f, 0.16f, 0.86f, 0.48f, 0.14f, 0.48f);
                    c.RoundRect(0.24f, 0.44f, 0.76f, 0.82f, 0.03f, W);
                    c.RoundRect(0.43f, 0.58f, 0.57f, 0.82f, 0.02f, Hex(0x6A35B0));        // porte
                    c.RoundRect(0.29f, 0.52f, 0.38f, 0.61f, 0.01f, Hex(0x8FD3FF));        // fenêtre
                    c.RoundRect(0.62f, 0.52f, 0.71f, 0.61f, 0.01f, Hex(0x8FD3FF));
                    c.RoundRect(0.66f, 0.20f, 0.74f, 0.36f, 0.01f, W);                     // cheminée
                    break;

                case "notes":
                    c.AppTile(Hex(0xFFE066), Hex(0xF5B700));
                    c.RoundRect(0.22f, 0.18f, 0.78f, 0.84f, 0.05f, W);
                    c.RoundRect(0.22f, 0.18f, 0.78f, 0.30f, 0.05f, Hex(0xFF8A3D));
                    for (int i = 0; i < 4; i++)
                        c.RoundRect(0.30f, 0.40f + i * 0.11f, i == 3 ? 0.56f : 0.70f, 0.43f + i * 0.11f, 0.012f, Hex(0xB8B8C0));
                    break;

                case "market":
                    c.AppTile(Hex(0xFF6B5B), Hex(0xC6281A));
                    c.Ring(0.50f, 0.42f, 0.17f, 0.03f, W, onlyTop: true);
                    c.Circle(0.38f, 0.42f, 0.09f, Hex(0x7CD957));                         // fruits qui dépassent
                    c.Circle(0.56f, 0.40f, 0.08f, Hex(0xFFB020));
                    c.Polygon(W, 0.18f, 0.46f, 0.82f, 0.46f, 0.72f, 0.82f, 0.28f, 0.82f);   // panier
                    for (int i = 0; i < 3; i++)
                        c.Line(0.36f + i * 0.14f, 0.53f, 0.36f + i * 0.14f, 0.75f, 0.018f, Hex(0xC6281A));
                    break;

                case "linux":     // un manchot (la mascotte de Linux, dessinée simplement) devant un écran
                    c.AppTile(Hex(0x2B3A4A), Hex(0x101820));
                    c.Circle(0.50f, 0.58f, 0.25f, Hex(0x111111));            // corps
                    c.Circle(0.50f, 0.64f, 0.17f, W);                        // ventre
                    c.Circle(0.50f, 0.33f, 0.15f, Hex(0x111111));            // tête
                    c.Circle(0.45f, 0.31f, 0.035f, W);
                    c.Circle(0.55f, 0.31f, 0.035f, W);
                    c.Circle(0.455f, 0.315f, 0.015f, Hex(0x111111));
                    c.Circle(0.545f, 0.315f, 0.015f, Hex(0x111111));
                    c.Polygon(Hex(0xF5B700), 0.44f, 0.38f, 0.56f, 0.38f, 0.50f, 0.45f);   // bec
                    c.Circle(0.40f, 0.84f, 0.07f, Hex(0xF5B700));            // pieds
                    c.Circle(0.60f, 0.84f, 0.07f, Hex(0xF5B700));
                    break;

                case "academy":   // chapeau de diplômé
                    c.AppTile(Hex(0x5B6CFF), Hex(0x2B2F9E));
                    c.Polygon(W, 0.50f, 0.24f, 0.88f, 0.42f, 0.50f, 0.60f, 0.12f, 0.42f);
                    c.Polygon(Hex(0xDDE0FF), 0.30f, 0.50f, 0.70f, 0.50f, 0.70f, 0.70f, 0.50f, 0.78f, 0.30f, 0.70f);
                    c.Line(0.80f, 0.46f, 0.80f, 0.70f, 0.025f, Hex(0xFFD21F));
                    c.Circle(0.80f, 0.72f, 0.04f, Hex(0xFFD21F));
                    break;

                case "deals":   // étiquette de prix avec un "%"
                    c.AppTile(Hex(0xFFC93C), Hex(0xE8590C));
                    c.Polygon(W, 0.22f, 0.40f, 0.42f, 0.20f, 0.80f, 0.20f, 0.80f, 0.80f, 0.42f, 0.80f, 0.22f, 0.60f);
                    c.Circle(0.36f, 0.50f, 0.05f, Hex(0xE8590C));
                    c.Ring(0.55f, 0.36f, 0.065f, 0.035f, Hex(0xD6336C));
                    c.Ring(0.69f, 0.64f, 0.065f, 0.035f, Hex(0xD6336C));
                    c.Line(0.72f, 0.30f, 0.52f, 0.70f, 0.04f, Hex(0xD6336C));
                    break;

                case "settings":
                    c.AppTile(Hex(0x9AA0AE), Hex(0x555B69));
                    for (int i = 0; i < 8; i++)
                    {
                        float a = i * Mathf.PI / 4f;
                        float dx = Mathf.Cos(a), dy = Mathf.Sin(a);
                        c.Line(0.5f + dx * 0.18f, 0.5f + dy * 0.18f, 0.5f + dx * 0.29f, 0.5f + dy * 0.29f, 0.06f, W);
                    }
                    c.Circle(0.50f, 0.50f, 0.22f, W);
                    c.Circle(0.50f, 0.50f, 0.09f, Hex(0x555B69));
                    break;

                case "language":
                    c.AppTile(Hex(0x46C9E5), Hex(0x1679A8));
                    c.Ring(0.50f, 0.50f, 0.27f, 0.025f, W);
                    c.Ellipse(0.50f, 0.50f, 0.11f, 0.27f, W, ring: 0.022f);
                    c.Line(0.23f, 0.50f, 0.77f, 0.50f, 0.022f, W);
                    c.Line(0.28f, 0.37f, 0.72f, 0.37f, 0.02f, W);
                    c.Line(0.28f, 0.63f, 0.72f, 0.63f, 0.02f, W);
                    break;

                case "credit":   // carte bancaire + pièces
                    c.AppTile(Hex(0x5B8CFF), Hex(0x2A3FB8));
                    c.RotRect(0.46f, 0.44f, 0.27f, 0.17f, -10f, 0.04f, W);
                    c.RotRect(0.46f, 0.38f, 0.27f, 0.04f, -10f, 0.0f, Hex(0x2A3FB8));     // bande magnétique
                    c.RotRect(0.36f, 0.50f, 0.06f, 0.045f, -10f, 0.01f, Hex(0xF2C230));   // puce
                    c.Circle(0.68f, 0.70f, 0.13f, Hex(0xF2C230));
                    c.Circle(0.68f, 0.70f, 0.095f, Hex(0xFFD95A));
                    c.Circle(0.56f, 0.76f, 0.11f, Hex(0xE5A91E));
                    c.Circle(0.56f, 0.76f, 0.08f, Hex(0xFFCF40));
                    break;

                case "agenda":   // calendrier
                    c.AppTile(Hex(0xFFFFFF), Hex(0xE4E6EC));
                    c.RoundRect(0.18f, 0.22f, 0.82f, 0.84f, 0.06f, Hex(0xFFFFFF));
                    c.RoundRect(0.18f, 0.22f, 0.82f, 0.40f, 0.06f, Hex(0xE8453C));
                    c.RoundRect(0.18f, 0.33f, 0.82f, 0.40f, 0.0f, Hex(0xE8453C));
                    c.RoundRect(0.32f, 0.15f, 0.37f, 0.28f, 0.02f, Hex(0x555B69));        // anneaux
                    c.RoundRect(0.63f, 0.15f, 0.68f, 0.28f, 0.02f, Hex(0x555B69));
                    for (int i = 0; i < 3; i++)
                        for (int j = 0; j < 4; j++)
                            c.RoundRect(0.25f + j * 0.14f, 0.47f + i * 0.11f, 0.33f + j * 0.14f, 0.54f + i * 0.11f, 0.01f,
                                i == 1 && j == 2 ? Hex(0xE8453C) : Hex(0xC9CED6));
                    break;

                case "messages":   // bulle de discussion
                    c.AppTile(Hex(0x5FE07A), Hex(0x1FA347));
                    c.Ellipse(0.50f, 0.46f, 0.30f, 0.23f, W);
                    c.Polygon(W, 0.30f, 0.58f, 0.42f, 0.66f, 0.24f, 0.78f);                  // queue de la bulle
                    c.Circle(0.38f, 0.46f, 0.04f, Hex(0x1FA347));
                    c.Circle(0.50f, 0.46f, 0.04f, Hex(0x1FA347));
                    c.Circle(0.62f, 0.46f, 0.04f, Hex(0x1FA347));
                    break;

                case "health":   // coeur + rythme
                    c.AppTile(Hex(0xFF8FA8), Hex(0xE0365A));
                    c.Circle(0.38f, 0.42f, 0.15f, W);
                    c.Circle(0.62f, 0.42f, 0.15f, W);
                    c.Polygon(W, 0.235f, 0.46f, 0.765f, 0.46f, 0.50f, 0.80f);
                    c.Line(0.26f, 0.52f, 0.40f, 0.52f, 0.035f, Hex(0xE0365A));
                    c.Line(0.40f, 0.52f, 0.46f, 0.40f, 0.035f, Hex(0xE0365A));
                    c.Line(0.46f, 0.40f, 0.54f, 0.64f, 0.035f, Hex(0xE0365A));
                    c.Line(0.54f, 0.64f, 0.60f, 0.52f, 0.035f, Hex(0xE0365A));
                    c.Line(0.60f, 0.52f, 0.74f, 0.52f, 0.035f, Hex(0xE0365A));
                    break;

                case "arrow":   // pas de fond : flèche jaune vers le haut, bord sombre (guidage)
                    c.Polygon(new Color(0.1f, 0.08f, 0.02f, 0.85f), 0.50f, 0.04f, 0.94f, 0.56f, 0.68f, 0.56f, 0.68f, 0.96f, 0.32f, 0.96f, 0.32f, 0.56f, 0.06f, 0.56f);
                    c.Polygon(Hex(0xFFD21F), 0.50f, 0.11f, 0.84f, 0.51f, 0.62f, 0.51f, 0.62f, 0.90f, 0.38f, 0.90f, 0.38f, 0.51f, 0.16f, 0.51f);
                    break;

                case "star":   // pas de fond : petite étoile jaune (emails gardés)
                {
                    var pts = new float[20];
                    for (int i = 0; i < 10; i++)
                    {
                        float a = -Mathf.PI / 2f + i * Mathf.PI / 5f, rad = i % 2 == 0 ? 0.46f : 0.19f;
                        pts[2 * i] = 0.5f + Mathf.Cos(a) * rad;
                        pts[2 * i + 1] = 0.53f + Mathf.Sin(a) * rad;
                    }
                    c.Polygon(Hex(0xFFC21A), pts);
                    break;
                }

                default:
                    c.AppTile(Hex(0x8899AA), Hex(0x445566));
                    break;
            }
            return c;
        }

        // ================= Nourriture =================

        static Canvas DrawFood(string id)
        {
            var c = new Canvas(Size);
            c.Tile(Hex(0xF4F1EA));
            switch (id)
            {
                case "eau": Bottle(c, new Color(0.75f, 0.9f, 1f, 0.9f), Hex(0x2E86DE), Hex(0x1F5FA8), Hex(0xFFFFFF)); break;
                case "lben": Bottle(c, Hex(0xFAFAF7), Hex(0x2EAD5B), Hex(0x1E8044), Hex(0xFFFFFF)); break;
                case "the": Bottle(c, Hex(0xB86B2A), Hex(0xF2C230), Hex(0x2B7A3D), Hex(0x7A3E12)); break;
                case "soda": Can(c, Hex(0xD42020), Hex(0xFFFFFF), false); break;
                case "energy": Can(c, Hex(0x2648D8), Hex(0xFFD21F), true); break;
                case "orange": Carton(c, Hex(0xFF9A1F), Hex(0xFF7A00)); break;
                case "pomme_jus": Carton(c, Hex(0x8BCB3A), Hex(0xD7262B)); break;

                case "sandwich":
                    c.Polygon(Hex(0xD9A25F), 0.16f, 0.72f, 0.84f, 0.72f, 0.50f, 0.26f);           // pain du dessous
                    c.Polygon(Hex(0x6CC24A), 0.13f, 0.66f, 0.87f, 0.66f, 0.50f, 0.22f);           // salade
                    c.Polygon(Hex(0xE84A3C), 0.17f, 0.62f, 0.83f, 0.62f, 0.50f, 0.20f);           // tomate
                    c.Polygon(Hex(0xFFD23F), 0.15f, 0.58f, 0.85f, 0.58f, 0.50f, 0.17f);           // fromage
                    c.Polygon(Hex(0xF2C88B), 0.16f, 0.54f, 0.84f, 0.54f, 0.50f, 0.14f);           // pain du dessus
                    c.Line(0.17f, 0.55f, 0.83f, 0.55f, 0.02f, Hex(0xC88A45));                      // croûte
                    break;

                case "tajine":
                    c.Ellipse(0.50f, 0.74f, 0.38f, 0.09f, Hex(0x9C4A1E));                         // plat
                    c.Ellipse(0.50f, 0.71f, 0.34f, 0.07f, Hex(0xC2622B));
                    c.Polygon(Hex(0xD9733A), 0.20f, 0.70f, 0.80f, 0.70f, 0.56f, 0.30f, 0.44f, 0.30f); // couvercle
                    c.Line(0.30f, 0.62f, 0.70f, 0.62f, 0.02f, Hex(0xF2D16B));                      // motif
                    c.Line(0.36f, 0.52f, 0.64f, 0.52f, 0.018f, Hex(0xF2D16B));
                    c.Circle(0.50f, 0.27f, 0.06f, Hex(0xB85A27));                                  // bouton
                    break;

                case "pizza":
                    c.Circle(0.50f, 0.52f, 0.36f, Hex(0xD99A4E));                                  // croûte
                    c.Circle(0.50f, 0.52f, 0.30f, Hex(0xE5402C));                                  // sauce
                    c.Circle(0.50f, 0.52f, 0.28f, Hex(0xFFD45C));                                  // fromage
                    foreach (var p in new[] { new Vector2(0.40f, 0.40f), new Vector2(0.62f, 0.44f), new Vector2(0.45f, 0.63f), new Vector2(0.64f, 0.64f), new Vector2(0.33f, 0.53f) })
                        c.Circle(p.x, p.y, 0.05f, Hex(0xB8262A));                                  // pepperoni
                    c.Circle(0.53f, 0.53f, 0.025f, Hex(0x3C8F3A));                                 // basilic
                    c.Line(0.50f, 0.52f, 0.50f, 0.17f, 0.012f, Hex(0xC07F38));
                    c.Line(0.50f, 0.52f, 0.80f, 0.70f, 0.012f, Hex(0xC07F38));
                    c.Line(0.50f, 0.52f, 0.20f, 0.70f, 0.012f, Hex(0xC07F38));
                    break;

                case "msemen":
                    c.RotRect(0.52f, 0.60f, 0.27f, 0.27f, 12f, 0.04f, Hex(0xB57A2E));
                    c.RotRect(0.50f, 0.54f, 0.27f, 0.27f, -6f, 0.04f, Hex(0xD9A04A));
                    c.RotRect(0.50f, 0.48f, 0.27f, 0.27f, 4f, 0.04f, Hex(0xEDBE63));
                    c.Line(0.34f, 0.42f, 0.66f, 0.54f, 0.012f, Hex(0xC98B35));
                    c.Line(0.36f, 0.56f, 0.62f, 0.40f, 0.012f, Hex(0xC98B35));
                    c.Ellipse(0.62f, 0.38f, 0.06f, 0.03f, Hex(0xFFE8A0));                          // beurre
                    break;

                case "salade":
                    c.Circle(0.36f, 0.48f, 0.13f, Hex(0x4FA83A));
                    c.Circle(0.56f, 0.44f, 0.14f, Hex(0x6CC24A));
                    c.Circle(0.66f, 0.52f, 0.10f, Hex(0x3E9130));
                    c.Circle(0.46f, 0.42f, 0.06f, Hex(0xE8402E));                                  // tomates
                    c.Circle(0.62f, 0.46f, 0.05f, Hex(0xE8402E));
                    c.Circle(0.40f, 0.52f, 0.035f, Hex(0xFFFFFF));                                 // fromage frais
                    c.HalfDisc(0.50f, 0.54f, 0.36f, Hex(0xFFFFFF));                                // bol
                    c.Line(0.17f, 0.56f, 0.83f, 0.56f, 0.018f, Hex(0x5DA9E9));
                    break;

                case "yaourt":
                    c.Polygon(Hex(0xFFFFFF), 0.28f, 0.32f, 0.72f, 0.32f, 0.66f, 0.82f, 0.34f, 0.82f);
                    c.Polygon(Hex(0xFF8FB1), 0.29f, 0.45f, 0.71f, 0.45f, 0.69f, 0.62f, 0.31f, 0.62f); // étiquette
                    c.Circle(0.50f, 0.53f, 0.05f, Hex(0xE0305F));                                  // fraise
                    c.Ellipse(0.50f, 0.31f, 0.25f, 0.06f, Hex(0xD9D9E0));                          // opercule
                    c.Ellipse(0.50f, 0.30f, 0.23f, 0.045f, Hex(0xF0F0F5));
                    break;

                case "pomme":
                    c.Circle(0.42f, 0.56f, 0.24f, Hex(0xD42A2A));
                    c.Circle(0.58f, 0.56f, 0.24f, Hex(0xD42A2A));
                    c.Circle(0.40f, 0.48f, 0.06f, Hex(0xFF7A7A));                                  // reflet
                    c.Line(0.50f, 0.36f, 0.53f, 0.22f, 0.025f, Hex(0x6B4423));                     // queue
                    c.Ellipse(0.62f, 0.25f, 0.09f, 0.045f, Hex(0x4CAF50));                         // feuille
                    break;

                default:
                    c.Circle(0.5f, 0.5f, 0.3f, Hex(0xAAAAAA));
                    break;
            }
            return c;
        }

        static void Bottle(Canvas c, Color liquid, Color label, Color cap, Color labelText)
        {
            c.RoundRect(0.35f, 0.34f, 0.65f, 0.88f, 0.08f, liquid);              // corps
            c.Polygon(liquid, 0.35f, 0.36f, 0.65f, 0.36f, 0.56f, 0.22f, 0.44f, 0.22f); // épaule
            c.RoundRect(0.44f, 0.16f, 0.56f, 0.24f, 0.01f, liquid);              // goulot
            c.RoundRect(0.42f, 0.09f, 0.58f, 0.17f, 0.02f, cap);                 // bouchon
            c.RoundRect(0.35f, 0.50f, 0.65f, 0.70f, 0.0f, label);                // étiquette
            c.Line(0.41f, 0.60f, 0.59f, 0.60f, 0.018f, labelText);
            c.RoundRect(0.39f, 0.38f, 0.43f, 0.84f, 0.02f, new Color(1, 1, 1, 0.35f)); // reflet
        }

        static void Can(Canvas c, Color body, Color accent, bool bolt)
        {
            c.RoundRect(0.32f, 0.20f, 0.68f, 0.86f, 0.05f, body);
            c.RoundRect(0.33f, 0.16f, 0.67f, 0.24f, 0.03f, Hex(0xC9CED6));       // dessus
            c.RoundRect(0.33f, 0.82f, 0.67f, 0.89f, 0.03f, Hex(0xA9AEB6));       // dessous
            if (bolt) c.Polygon(accent, 0.54f, 0.32f, 0.40f, 0.56f, 0.50f, 0.56f, 0.45f, 0.76f, 0.61f, 0.48f, 0.51f, 0.48f);
            else
            {
                c.Line(0.34f, 0.58f, 0.66f, 0.48f, 0.035f, accent);              // vague
                c.Circle(0.50f, 0.38f, 0.05f, accent);
            }
            c.RoundRect(0.36f, 0.26f, 0.40f, 0.80f, 0.02f, new Color(1, 1, 1, 0.3f));
        }

        static void Carton(Canvas c, Color body, Color fruit)
        {
            c.RoundRect(0.30f, 0.32f, 0.70f, 0.88f, 0.02f, body);
            c.Polygon(Hex(0xFFFFFF), 0.30f, 0.33f, 0.70f, 0.33f, 0.60f, 0.20f, 0.40f, 0.20f); // haut
            c.RoundRect(0.40f, 0.14f, 0.60f, 0.21f, 0.01f, Hex(0xEDEDED));
            c.RoundRect(0.55f, 0.20f, 0.63f, 0.26f, 0.015f, Hex(0x2E86DE));                     // bouchon
            c.Circle(0.50f, 0.60f, 0.12f, fruit);
            c.Ellipse(0.55f, 0.47f, 0.05f, 0.025f, Hex(0x3C9F3C));
            c.RoundRect(0.34f, 0.78f, 0.66f, 0.83f, 0.01f, Hex(0xFFFFFF));
        }

        // ================= Outils du PatchStore =================

        static Canvas DrawTool(string id)
        {
            var c = new Canvas(Size);
            c.Tile(Hex(0xEEF1F6));
            switch (id)
            {
                case "usb128":
                    c.RotRect(0.50f, 0.56f, 0.15f, 0.27f, -35f, 0.04f, Hex(0x1F5FD6));
                    c.RotRect(0.66f, 0.33f, 0.10f, 0.10f, -35f, 0.01f, Hex(0xC9CED6));
                    c.Circle(0.43f, 0.66f, 0.03f, Hex(0x8FB8FF));
                    break;

                case "fido2":
                    c.Ring(0.36f, 0.42f, 0.14f, 0.05f, Hex(0xE5B91E));
                    c.Line(0.46f, 0.52f, 0.78f, 0.80f, 0.05f, Hex(0xE5B91E));
                    c.Line(0.66f, 0.70f, 0.72f, 0.64f, 0.04f, Hex(0xE5B91E));
                    c.Line(0.73f, 0.76f, 0.79f, 0.70f, 0.04f, Hex(0xE5B91E));
                    c.Circle(0.36f, 0.42f, 0.04f, Hex(0x3BB36A));                                // voyant
                    break;

                case "livre":
                    c.RoundRect(0.26f, 0.18f, 0.76f, 0.84f, 0.03f, Hex(0x2E8B57));
                    c.RoundRect(0.26f, 0.18f, 0.34f, 0.84f, 0.02f, Hex(0x1E6B40));
                    c.RoundRect(0.70f, 0.22f, 0.76f, 0.80f, 0.0f, Hex(0xF7F3E6));                  // pages
                    c.RoundRect(0.42f, 0.32f, 0.66f, 0.40f, 0.01f, Hex(0xFFFFFF));
                    c.Polygon(Hex(0xF2C230), 0.54f, 0.48f, 0.62f, 0.54f, 0.62f, 0.66f, 0.54f, 0.72f, 0.46f, 0.66f, 0.46f, 0.54f); // bouclier
                    break;

                case "casque":
                    c.Ring(0.50f, 0.52f, 0.27f, 0.05f, Hex(0x2B2F36), onlyTop: true);
                    c.RoundRect(0.17f, 0.48f, 0.33f, 0.78f, 0.07f, Hex(0x2B2F36));
                    c.RoundRect(0.67f, 0.48f, 0.83f, 0.78f, 0.07f, Hex(0x2B2F36));
                    c.RoundRect(0.21f, 0.53f, 0.29f, 0.73f, 0.04f, Hex(0xFF6B35));
                    c.RoundRect(0.71f, 0.53f, 0.79f, 0.73f, 0.04f, Hex(0xFF6B35));
                    break;

                case "rpi5":
                    c.RoundRect(0.16f, 0.26f, 0.84f, 0.78f, 0.04f, Hex(0x1E8A4C));
                    c.RoundRect(0.40f, 0.40f, 0.60f, 0.60f, 0.01f, Hex(0xB9BEC6));                 // processeur
                    c.RoundRect(0.22f, 0.32f, 0.34f, 0.44f, 0.01f, Hex(0x1A1A1A));
                    c.RoundRect(0.66f, 0.56f, 0.84f, 0.72f, 0.01f, Hex(0xC9CED6));                 // ports USB
                    for (int i = 0; i < 9; i++)
                        c.Circle(0.24f + i * 0.065f, 0.30f, 0.015f, Hex(0xF2C230));                 // broches
                    c.Circle(0.22f, 0.72f, 0.025f, Hex(0xD7262B));
                    break;

                case "ecran":
                    c.RoundRect(0.14f, 0.20f, 0.86f, 0.66f, 0.03f, Hex(0x1A1C20));
                    c.RoundRect(0.17f, 0.23f, 0.83f, 0.63f, 0.01f, Hex(0x2D6CDF));
                    c.Line(0.22f, 0.32f, 0.50f, 0.32f, 0.015f, Hex(0x9EF0A8));
                    c.Line(0.22f, 0.40f, 0.62f, 0.40f, 0.015f, Hex(0xFFFFFF));
                    c.Line(0.22f, 0.48f, 0.44f, 0.48f, 0.015f, Hex(0xFFFFFF));
                    c.RoundRect(0.46f, 0.66f, 0.54f, 0.78f, 0.0f, Hex(0x3A3D44));
                    c.RoundRect(0.32f, 0.78f, 0.68f, 0.83f, 0.02f, Hex(0x3A3D44));
                    break;

                // ---------- Améliorations (PC, confort, logiciels) ----------
                case "pc":
                    c.RoundRect(0.32f, 0.14f, 0.68f, 0.86f, 0.05f, Hex(0x23262C));   // tour
                    c.RoundRect(0.36f, 0.20f, 0.64f, 0.44f, 0.02f, Hex(0x3A3F48));
                    c.Circle(0.50f, 0.32f, 0.05f, Hex(0x5CFF7A));                    // voyant
                    c.Line(0.38f, 0.54f, 0.62f, 0.54f, 0.02f, Hex(0x5CFF7A));
                    c.Line(0.38f, 0.62f, 0.62f, 0.62f, 0.02f, Hex(0x4FA3FF));
                    c.Line(0.38f, 0.70f, 0.54f, 0.70f, 0.02f, Hex(0x9AA3B2));
                    c.RoundRect(0.38f, 0.78f, 0.62f, 0.83f, 0.01f, Hex(0x111317));
                    break;

                case "lit":
                    c.RoundRect(0.10f, 0.28f, 0.20f, 0.80f, 0.03f, Hex(0x6B4226));   // tête de lit
                    c.RoundRect(0.18f, 0.56f, 0.90f, 0.72f, 0.03f, Hex(0xF2F2F2));   // matelas
                    c.RoundRect(0.22f, 0.42f, 0.40f, 0.58f, 0.04f, Hex(0xFFFFFF));   // oreiller
                    c.RoundRect(0.42f, 0.46f, 0.90f, 0.74f, 0.04f, Hex(0x2D6CDF));   // couverture
                    c.RoundRect(0.16f, 0.72f, 0.24f, 0.82f, 0.02f, Hex(0x6B4226));
                    c.RoundRect(0.84f, 0.72f, 0.90f, 0.82f, 0.02f, Hex(0x6B4226));
                    break;

                case "fibre":
                    c.RoundRect(0.22f, 0.56f, 0.78f, 0.80f, 0.05f, Hex(0x2B2F36));   // box
                    c.Circle(0.34f, 0.68f, 0.035f, Hex(0x5CFF7A));
                    c.Circle(0.44f, 0.68f, 0.035f, Hex(0xFFBD2E));
                    c.Line(0.62f, 0.56f, 0.62f, 0.34f, 0.035f, Hex(0x2B2F36));       // antenne
                    c.Ring(0.62f, 0.30f, 0.14f, 0.03f, Hex(0x2D6CDF), onlyTop: true);
                    c.Ring(0.62f, 0.30f, 0.24f, 0.03f, Hex(0x2D6CDF), onlyTop: true);
                    break;

                case "vpn":
                    c.Polygon(Hex(0x2E8B57), 0.50f, 0.14f, 0.80f, 0.24f, 0.80f, 0.52f, 0.50f, 0.86f, 0.20f, 0.52f, 0.20f, 0.24f); // bouclier
                    c.RoundRect(0.38f, 0.46f, 0.62f, 0.66f, 0.02f, Hex(0xFFFFFF));  // cadenas
                    c.Ring(0.50f, 0.44f, 0.09f, 0.035f, Hex(0xFFFFFF), onlyTop: true);
                    c.Circle(0.50f, 0.56f, 0.03f, Hex(0x2E8B57));
                    break;

                case "antivirus":
                    c.Polygon(Hex(0x2D6CDF), 0.50f, 0.14f, 0.80f, 0.24f, 0.80f, 0.52f, 0.50f, 0.86f, 0.20f, 0.52f, 0.20f, 0.24f); // bouclier
                    c.Line(0.50f, 0.36f, 0.50f, 0.62f, 0.05f, Hex(0xFFFFFF));
                    c.Line(0.37f, 0.49f, 0.63f, 0.49f, 0.05f, Hex(0xFFFFFF));
                    break;

                case "sauvegarde":
                    c.Circle(0.38f, 0.48f, 0.16f, Hex(0x9AA3B2));                   // nuage
                    c.Circle(0.58f, 0.40f, 0.20f, Hex(0x9AA3B2));
                    c.Circle(0.70f, 0.52f, 0.13f, Hex(0x9AA3B2));
                    c.RoundRect(0.24f, 0.50f, 0.80f, 0.66f, 0.06f, Hex(0x9AA3B2));
                    c.Line(0.50f, 0.60f, 0.50f, 0.82f, 0.04f, Hex(0x2D6CDF));        // flèche vers le bas
                    c.Line(0.42f, 0.74f, 0.50f, 0.84f, 0.04f, Hex(0x2D6CDF));
                    c.Line(0.58f, 0.74f, 0.50f, 0.84f, 0.04f, Hex(0x2D6CDF));
                    break;

                default:
                    c.RoundRect(0.25f, 0.25f, 0.75f, 0.75f, 0.06f, Hex(0x778899));
                    break;
            }
            return c;
        }

        static Color Hex(int rgb) => new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1f);

        // ================= Petit moteur de dessin =================

        /// <summary>
        /// Une image en mémoire. Coordonnées de 0 à 1, (0,0) en haut à gauche.
        /// Chaque forme est dessinée avec un bord lissé (anti-crénelage) grâce à une "distance au bord".
        /// </summary>
        class Canvas
        {
            readonly int n;
            readonly Color[] px;

            public Canvas(int size)
            {
                n = size;
                px = new Color[size * size];
            }

            public Texture2D ToTexture(string name)
            {
                var tex = new Texture2D(n, n, TextureFormat.RGBA32, true)
                {
                    name = name,
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Trilinear,
                    hideFlags = HideFlags.DontSave
                };
                var flipped = new Color[px.Length];
                for (int y = 0; y < n; y++)
                    System.Array.Copy(px, y * n, flipped, (n - 1 - y) * n, n);   // Unity : ligne 0 = en bas
                tex.SetPixels(flipped);
                tex.Apply(true, false);
                return tex;
            }

            // Mélange "par-dessus" avec la couverture (0..1) du pixel
            void Blend(int x, int y, Color c, float coverage)
            {
                float a = c.a * Mathf.Clamp01(coverage);
                if (a <= 0f) return;
                int i = y * n + x;
                var d = px[i];
                float outA = a + d.a * (1f - a);
                if (outA <= 0f) return;
                px[i] = new Color(
                    (c.r * a + d.r * d.a * (1f - a)) / outA,
                    (c.g * a + d.g * d.a * (1f - a)) / outA,
                    (c.b * a + d.b * d.a * (1f - a)) / outA,
                    outA);
            }

            // Parcourt les pixels d'une zone et applique une fonction "distance au bord" (en unités 0..1)
            void Fill(float x0, float y0, float x1, float y1, System.Func<float, float, float> sdf, Color c)
            {
                int ix0 = Mathf.Clamp(Mathf.FloorToInt(x0 * n) - 2, 0, n - 1), ix1 = Mathf.Clamp(Mathf.CeilToInt(x1 * n) + 2, 0, n - 1);
                int iy0 = Mathf.Clamp(Mathf.FloorToInt(y0 * n) - 2, 0, n - 1), iy1 = Mathf.Clamp(Mathf.CeilToInt(y1 * n) + 2, 0, n - 1);
                for (int y = iy0; y <= iy1; y++)
                    for (int x = ix0; x <= ix1; x++)
                    {
                        float u = (x + 0.5f) / n, v = (y + 0.5f) / n;
                        float d = sdf(u, v) * n;            // distance en pixels
                        Blend(x, y, c, 0.5f - d);
                    }
            }

            /// <summary>Carré arrondi de fond avec un dégradé (logo d'application).</summary>
            public void AppTile(Color top, Color bottom)
            {
                for (int y = 0; y < n; y++)
                {
                    float t = (float)y / (n - 1);
                    var col = Color.Lerp(top, bottom, t);
                    for (int x = 0; x < n; x++)
                    {
                        float u = (x + 0.5f) / n, v = (y + 0.5f) / n;
                        float d = RoundBox(u, v, 0.03f, 0.03f, 0.97f, 0.97f, 0.2f) * n;
                        Blend(x, y, col, 0.5f - d);
                    }
                }
                // reflet doux en haut
                Fill(0.03f, 0.03f, 0.97f, 0.5f, (u, v) => RoundBox(u, v, 0.06f, 0.05f, 0.94f, 0.45f, 0.17f), new Color(1, 1, 1, 0.08f));
            }

            /// <summary>Fond clair et arrondi pour les icônes d'articles.</summary>
            public void Tile(Color color)
            {
                Fill(0, 0, 1, 1, (u, v) => RoundBox(u, v, 0.02f, 0.02f, 0.98f, 0.98f, 0.16f), color);
            }

            public void Circle(float cx, float cy, float r, Color c) =>
                Fill(cx - r, cy - r, cx + r, cy + r, (u, v) => Mathf.Sqrt((u - cx) * (u - cx) + (v - cy) * (v - cy)) - r, c);

            /// <summary>Demi-disque (le bas) : un bol.</summary>
            public void HalfDisc(float cx, float cy, float r, Color c) =>
                Fill(cx - r, cy, cx + r, cy + r, (u, v) =>
                    Mathf.Max(Mathf.Sqrt((u - cx) * (u - cx) + (v - cy) * (v - cy)) - r, cy - v), c);

            public void Ring(float cx, float cy, float r, float thickness, Color c, bool onlyTop = false) =>
                Fill(cx - r - thickness, cy - r - thickness, cx + r + thickness, onlyTop ? cy : cy + r + thickness, (u, v) =>
                {
                    float d = Mathf.Abs(Mathf.Sqrt((u - cx) * (u - cx) + (v - cy) * (v - cy)) - r) - thickness / 2f;
                    return onlyTop ? Mathf.Max(d, v - cy) : d;
                }, c);

            public void Ellipse(float cx, float cy, float rx, float ry, Color c, float ring = 0f) =>
                Fill(cx - rx - ring, cy - ry - ring, cx + rx + ring, cy + ry + ring, (u, v) =>
                {
                    float dx = (u - cx) / rx, dy = (v - cy) / ry;
                    float d = (Mathf.Sqrt(dx * dx + dy * dy) - 1f) * Mathf.Min(rx, ry);   // approximation suffisante
                    return ring > 0f ? Mathf.Abs(d) - ring / 2f : d;
                }, c);

            public void RoundRect(float x0, float y0, float x1, float y1, float radius, Color c) =>
                Fill(x0, y0, x1, y1, (u, v) => RoundBox(u, v, x0, y0, x1, y1, radius), c);

            /// <summary>Rectangle arrondi tourné (centre, demi-largeur, demi-hauteur, angle en degrés).</summary>
            public void RotRect(float cx, float cy, float hw, float hh, float angle, float radius, Color c)
            {
                float a = -angle * Mathf.Deg2Rad, cs = Mathf.Cos(a), sn = Mathf.Sin(a);
                float ext = Mathf.Sqrt(hw * hw + hh * hh);
                Fill(cx - ext, cy - ext, cx + ext, cy + ext, (u, v) =>
                {
                    float x = (u - cx) * cs - (v - cy) * sn, y = (u - cx) * sn + (v - cy) * cs;
                    return RoundBox(x, y, -hw, -hh, hw, hh, radius);
                }, c);
            }

            /// <summary>Trait épais aux bouts arrondis.</summary>
            public void Line(float ax, float ay, float bx, float by, float width, Color c)
            {
                float r = width / 2f;
                Fill(Mathf.Min(ax, bx) - r, Mathf.Min(ay, by) - r, Mathf.Max(ax, bx) + r, Mathf.Max(ay, by) + r, (u, v) =>
                {
                    float pax = u - ax, pay = v - ay, bax = bx - ax, bay = by - ay;
                    float h = Mathf.Clamp01((pax * bax + pay * bay) / Mathf.Max(1e-6f, bax * bax + bay * bay));
                    float dx = pax - bax * h, dy = pay - bay * h;
                    return Mathf.Sqrt(dx * dx + dy * dy) - r;
                }, c);
            }

            /// <summary>Polygone plein : x0, y0, x1, y1, ...</summary>
            public void Polygon(Color c, params float[] p)
            {
                int count = p.Length / 2;
                float minX = 1, minY = 1, maxX = 0, maxY = 0;
                for (int i = 0; i < count; i++)
                {
                    minX = Mathf.Min(minX, p[2 * i]); maxX = Mathf.Max(maxX, p[2 * i]);
                    minY = Mathf.Min(minY, p[2 * i + 1]); maxY = Mathf.Max(maxY, p[2 * i + 1]);
                }
                Fill(minX, minY, maxX, maxY, (u, v) =>
                {
                    // distance signée à un polygone (méthode d'Inigo Quilez)
                    float d = (u - p[0]) * (u - p[0]) + (v - p[1]) * (v - p[1]);
                    float s = 1f;
                    for (int i = 0, j = count - 1; i < count; j = i, i++)
                    {
                        float ex = p[2 * j] - p[2 * i], ey = p[2 * j + 1] - p[2 * i + 1];
                        float wx = u - p[2 * i], wy = v - p[2 * i + 1];
                        float h = Mathf.Clamp01((wx * ex + wy * ey) / Mathf.Max(1e-6f, ex * ex + ey * ey));
                        float bx = wx - ex * h, by = wy - ey * h;
                        d = Mathf.Min(d, bx * bx + by * by);
                        bool c1 = v >= p[2 * i + 1], c2 = v < p[2 * j + 1], c3 = ex * wy > ey * wx;
                        if ((c1 && c2 && c3) || (!c1 && !c2 && !c3)) s = -s;
                    }
                    return s * Mathf.Sqrt(d);
                }, c);
            }

            static float RoundBox(float u, float v, float x0, float y0, float x1, float y1, float r)
            {
                float cx = (x0 + x1) / 2f, cy = (y0 + y1) / 2f;
                float hx = (x1 - x0) / 2f - r, hy = (y1 - y0) / 2f - r;
                float qx = Mathf.Abs(u - cx) - hx, qy = Mathf.Abs(v - cy) - hy;
                float outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
                return outside + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
            }
        }
    }
}
