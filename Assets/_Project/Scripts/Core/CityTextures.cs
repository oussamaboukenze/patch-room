using UnityEngine;

namespace PatchRoom.Core
{
    /// <summary>
    /// Textures de la ville et du supermarché : asphalte, pavés, façades (fenêtres, volets, balcons),
    /// stores rayés, écorce, étiquettes de produits et étiquettes de prix avec des chiffres.
    /// </summary>
    public static partial class ProceduralTextures
    {
        // ---------- Route ----------

        public static Texture2D Asphalt() => Get("asphalt", () =>
        {
            const int size = 256;
            var px = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float n = TileableNoise(x, y, size, 0.02f) * 0.5f + TileableNoise(x, y, size, 0.25f) * 0.5f;
                    float grit = Hash(x * 7919 + y * 104729) > 0.93f ? 0.12f : 0f;     // petits cailloux clairs
                    float patch = TileableNoise(x, y, size, 0.008f) > 0.62f ? -0.06f : 0f; // rapiéçages plus sombres
                    float v = 0.78f + 0.16f * n + grit + patch;
                    px[y * size + x] = new Color(v, v, v * 1.02f);
                }
            return Build(size, px);
        });

        public static Texture2D AsphaltNormal() => Get("asphalt_n", () => NormalFrom(Asphalt(), 1.5f));

        /// <summary>Pavés rectangulaires du trottoir (chaque pavé un peu différent).</summary>
        public static Texture2D Pavers() => Get("pavers", () =>
        {
            const int size = 256, rows = 8;
            int rowH = size / rows, brickW = size / 4;
            var px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                int row = y / rowH;
                int off = (row % 2) * brickW / 2;
                for (int x = 0; x < size; x++)
                {
                    int bx = ((x + off) % size) / brickW;
                    float tone = 0.8f + 0.2f * Hash(row * 31 + bx * 17);
                    float n = TileableNoise(x, y, size, 0.2f);
                    float v = tone * (0.9f + 0.1f * n);
                    bool joint = y % rowH < 2 || ((x + off) % brickW) < 2;
                    if (joint) v *= 0.55f;
                    px[y * size + x] = new Color(v, v * 0.97f, v * 0.93f);
                }
            }
            return Build(size, px);
        });

        public static Texture2D PaversNormal() => Get("pavers_n", () => NormalFrom(Pavers(), 3f));

        public static Texture2D Bark() => Get("bark", () =>
        {
            const int size = 128;
            var px = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float ridges = Mathf.PerlinNoise(x * 0.25f, y * 0.03f);
                    float rings = (y % 16) < 2 ? 0.75f : 1f;   // anneaux du palmier
                    float v = (0.6f + 0.4f * ridges) * rings;
                    px[y * size + x] = new Color(v, v * 0.85f, v * 0.7f);
                }
            return Build(size, px);
        });

        // ---------- Façades ----------

        const int Cell = 64, Grid = 4;   // 4 x 4 fenêtres par texture (une fenêtre = 3 m x 3 m)

        static bool WindowLit(int i, int j, int seed) => Hash(seed * 977 + i * 131 + j * 71) > 0.62f;

        /// <summary>
        /// 4 x 4 étages/fenêtres de façade : mur enduit un peu sale, fenêtres avec cadre blanc,
        /// volets (ouverts ou fermés), rideaux de couleur, appuis, bandeaux entre les étages.
        /// style : 0 = volets en bois, 1 = fenêtre en arc + fer forgé, 2 = grande baie vitrée.
        /// </summary>
        public static Texture2D Facade(int style, Color wall, Color shutters, int seed) => Get($"facade{style}_{seed}_{wall}{shutters}", () =>
        {
            const int size = Cell * Grid;
            var px = new Color[size * size];
            var frame = new Color(0.93f, 0.92f, 0.9f);
            Color[] curtains = { new Color(0.9f, 0.85f, 0.7f), new Color(0.75f, 0.3f, 0.25f), new Color(0.35f, 0.5f, 0.7f), new Color(0.95f, 0.95f, 0.95f) };
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    int i = x / Cell, j = y / Cell, lx = x % Cell, ly = y % Cell;
                    float n = TileableNoise(x, y, size, 0.04f) * 0.08f + Hash(x * 7 + y * 13) * 0.03f;
                    Color c = wall * (0.93f + n);
                    int wx0 = style == 2 ? 12 : 22, wx1 = style == 2 ? 52 : 42, wy0 = 17, wy1 = style == 1 ? 54 : 50;
                    // traînées de saleté sous l'appui
                    if (lx > wx0 && lx < wx1 && ly < wy0 - 3) c *= 1f - 0.07f * Mathf.PerlinNoise(x * 0.4f, j) * (ly / (float)wy0);
                    bool arch = style == 1 && ly > 46 && ((lx - 32f) * (lx - 32f) / 100f + (ly - 46f) * (ly - 46f) / 64f) > 1f;
                    bool inWin = lx >= wx0 && lx < wx1 && ly >= wy0 && ly < wy1 && !arch;
                    float h = Hash(seed * 31 + i * 7 + j * 13);
                    bool closed = style == 0 && h < 0.3f;
                    if (inWin)
                    {
                        bool edge = lx < wx0 + 2 || lx >= wx1 - 2 || ly < wy0 + 2 || ly >= wy1 - 2 || Mathf.Abs(lx - (wx0 + wx1) / 2) < 1;
                        bool bar = style == 1 && (lx - wx0) % 5 < 1 && ly < wy0 + 14;   // fer forgé en bas
                        float t = (ly - wy0) / (float)(wy1 - wy0);
                        Color glass = Color.Lerp(new Color(0.14f, 0.18f, 0.25f), new Color(0.45f, 0.55f, 0.65f), t * 0.7f);   // reflet du ciel
                        bool curtain = h > 0.45f && (lx < wx0 + 7 || lx >= wx1 - 7);
                        c = edge ? frame : bar ? new Color(0.1f, 0.1f, 0.1f) : curtain ? curtains[(int)(h * 40) % 4] * 0.8f : glass;
                        if (closed) c = shutters * (ly % 4 < 1 ? 0.65f : 0.95f);   // volets fermés
                    }
                    // volets ouverts de chaque côté
                    if (style == 0 && !closed && ly >= wy0 && ly < wy1 && ((lx >= 12 && lx < 21) || (lx >= 43 && lx < 52)))
                        c = shutters * ((ly % 4 < 1) ? 0.65f : 0.95f);
                    if (ly >= wy0 - 3 && ly < wy0 && lx >= wx0 - 3 && lx < wx1 + 3) c = frame * 0.8f;   // appui
                    if (ly < 3) c = wall * 0.8f;                                                        // bandeau
                    px[y * size + x] = c;
                }
            return Build(size, px);
        });

        /// <summary>Émission : les fenêtres allumées (même grille que Facade, même seed).</summary>
        public static Texture2D FacadeLights(int style, int seed) => Get($"facadeL{style}_{seed}", () =>
        {
            const int size = Cell * Grid;
            var px = new Color[size * size];
            int wx0 = style == 2 ? 14 : 24, wx1 = style == 2 ? 50 : 40;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    int i = x / Cell, j = y / Cell, lx = x % Cell, ly = y % Cell;
                    bool closed = style == 0 && Hash(seed * 31 + i * 7 + j * 13) < 0.3f;
                    bool inWin = !closed && lx >= wx0 && lx < wx1 && ly >= 19 && ly < 48 && WindowLit(i, j, seed);
                    float warm = Hash(seed + i * 3 + j * 5);
                    px[y * size + x] = inWin ? Color.Lerp(new Color(1f, 0.72f, 0.4f), new Color(0.75f, 0.85f, 1f), warm < 0.2f ? 1f : 0f) * 0.9f : Color.black;
                }
            return Build(size, px);
        });

        /// <summary>Store (auvent) rayé.</summary>
        public static Texture2D Stripes(Color a, Color b) => Get($"stripes{a}{b}", () =>
        {
            const int size = 64;
            var px = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    px[y * size + x] = (x / 8) % 2 == 0 ? a : b;
            return Build(size, px);
        });

        /// <summary>Rideau de fer d'une boutique fermée (lamelles horizontales).</summary>
        public static Texture2D Shutter() => Get("shutter", () =>
        {
            const int size = 64;
            var px = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float v = 0.7f + 0.25f * Mathf.Sin((y % 8) / 8f * Mathf.PI);
                    px[y * size + x] = new Color(v, v, v);
                }
            return Build(size, px);
        });

        // ---------- Produits ----------

        /// <summary>
        /// Étiquette de produit : fond de couleur, bandeau, "logo" rond, vague décorative,
        /// faux texte (barres) et code-barres. style change la mise en page.
        /// </summary>
        public static Texture2D Label(Color main, Color accent, int style) => Get($"label{main}{accent}{style}", () =>
        {
            const int w = 128, h = 64;
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w, v = y / (float)h;
                    Color c = main;
                    float wave = 0.32f + 0.08f * Mathf.Sin(u * Mathf.PI * 4f + style);
                    if (style != 1 && v < wave) c = Color.Lerp(main, accent, 0.85f);              // vague en bas
                    if (style == 1 && v > 0.38f && v < 0.62f) c = Color.white;                       // bandeau blanc
                    // logo rond (répété 2 fois : on voit toujours un logo de face)
                    for (int k = 0; k < 2; k++)
                    {
                        float cx = 0.25f + k * 0.5f, cy = 0.55f;
                        float d = Mathf.Sqrt((u - cx) * (u - cx) * 4f + (v - cy) * (v - cy));
                        if (d < 0.2f) c = d < 0.15f ? Color.white : accent;
                        if (d < 0.1f) c = accent * 0.9f;
                        // "nom" du produit : deux barres blanches sous le logo
                        if (Mathf.Abs(u - cx) < 0.12f && v > 0.18f && v < 0.24f) c = Color.white;
                        if (Mathf.Abs(u - cx) < 0.07f && v > 0.1f && v < 0.14f) c = Color.white * 0.9f;
                    }
                    // code-barres sur le côté
                    if (u > 0.465f && u < 0.535f && v > 0.2f && v < 0.8f)
                        c = v < 0.25f ? Color.white : (Hash(x * 13) > 0.45f ? Color.black : Color.white);
                    px[y * w + x] = c;
                }
            var t = new Texture2D(w, h, TextureFormat.RGBA32, true);
            t.SetPixels(px);
            t.wrapMode = TextureWrapMode.Repeat;
            t.filterMode = FilterMode.Bilinear;
            t.Apply(true, false);
            return t;
        });

        static readonly string[] Digits =
        {
            "111101101101111", "010110010010111", "111001111100111", "111001111001111", "101101111001001",
            "111100111001111", "111100111101111", "111001010010010", "111101111101111", "111101111001111",
        };
        static readonly string LetterD = "110101101101110", LetterH = "101101111101101";

        /// <summary>Étiquette de prix jaune et blanc avec le prix écrit en gros (ex : "12 DH").</summary>
        public static Texture2D PriceTag(int price, bool promo = false) => Get($"price{price}_{promo}", () =>
        {
            const int w = 64, h = 32;
            var px = new Color[w * h];
            var bg = promo ? new Color(0.88f, 0.12f, 0.1f) : Color.white;
            var ink = promo ? Color.white : Color.black;
            var unit = promo ? new Color(1f, 0.85f, 0.1f) : new Color(0.8f, 0.1f, 0.1f);
            for (int i = 0; i < px.Length; i++) px[i] = bg;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    if (y > h - 8) px[y * w + x] = promo ? new Color(1f, 0.85f, 0.1f) : new Color(0.2f, 0.45f, 0.3f);   // bandeau
            string text = price.ToString();
            int scale = 3, cx = 3;
            void Glyph(string g, int s, int ox, int oy, Color col)
            {
                for (int gy = 0; gy < 5; gy++)
                    for (int gx = 0; gx < 3; gx++)
                        if (g[gy * 3 + gx] == '1')
                            for (int yy = 0; yy < s; yy++)
                                for (int xx = 0; xx < s; xx++)
                                {
                                    int X = ox + gx * s + xx, Y = oy + (4 - gy) * s + yy;
                                    if (X >= 0 && X < w && Y >= 0 && Y < h) px[Y * w + X] = col;
                                }
            }
            foreach (char ch in text) { Glyph(Digits[ch - '0'], scale, cx, 5, ink); cx += 4 * scale; }
            cx += 2;
            Glyph(LetterD, 2, cx, 5, unit); cx += 8;
            Glyph(LetterH, 2, cx, 5, unit);
            return BuildClamp(w, h, px);
        });

        /// <summary>Petite affiche promo (fond coloré, gros pourcentage stylisé, cadre).</summary>
        public static Texture2D PromoPoster(Color bg, int pct) => PromoPoster(bg, pct.ToString());

        /// <summary>Affiche promo avec un texte de chiffres ; "/" dessine une barre (ex. "3/2" = 3 pour 2).</summary>
        public static Texture2D PromoPoster(Color bg, string label) => Get($"promo{bg}{label}", () =>
        {
            const int w = 64, h = 96;
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c = bg;
                    if (x < 3 || x >= w - 3 || y < 3 || y >= h - 3) c = Color.white;
                    float d = Mathf.Sqrt((x - 32f) * (x - 32f) + (y - 60f) * (y - 60f));
                    if (d < 22f) c = new Color(1f, 0.85f, 0.1f);                     // pastille jaune
                    if (y > 14 && y < 20 && x > 12 && x < 52) c = Color.white;         // "texte"
                    if (y > 24 && y < 28 && x > 18 && x < 46) c = Color.white * 0.9f;
                    px[y * w + x] = c;
                }
            // "-NN %" dans la pastille
            string s = label;
            int cx = 32 - s.Length * 6;
            foreach (char ch in s)
            {
                string g = ch == '/' ? "001001010100100" : Digits[ch - '0'];
                for (int gy = 0; gy < 5; gy++)
                    for (int gx = 0; gx < 3; gx++)
                        if (g[gy * 3 + gx] == '1')
                            for (int yy = 0; yy < 3; yy++)
                                for (int xx = 0; xx < 3; xx++)
                                    px[(52 + (4 - gy) * 3 + yy) * w + cx + gx * 3 + xx] = new Color(0.8f, 0.1f, 0.1f);
                cx += 12;
            }
            return BuildClamp(w, h, px);
        });
    }
}
