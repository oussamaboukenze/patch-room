using System.Collections.Generic;
using UnityEngine;

namespace PatchRoom.Core
{
    /// <summary>
    /// Textures dessinées par le code au lancement (aucune image à importer) :
    /// parquet, plâtre, carrelage, tissu, tapis berbère, bois, ville de nuit, posters.
    /// Chaque texture "albedo" est presque blanche/grise : la couleur finale vient du matériau.
    /// Les "normal maps" donnent du relief (joints, fibres) sans ajouter de géométrie.
    /// </summary>
    public static partial class ProceduralTextures
    {
        static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();

        // ---------- Parquet ----------

        public static Texture2D Planks() => Get("planks", () =>
        {
            const int size = 512, rows = 8;
            var pixels = new Color[size * size];
            int rowH = size / rows;
            for (int y = 0; y < size; y++)
            {
                int row = y / rowH;
                int offset = (row * 197) % size; // joints décalés d'une rangée à l'autre
                for (int x = 0; x < size; x++)
                {
                    int px = (x + offset) % size;
                    int plank = px / (size / 2);
                    float tone = 0.78f + 0.22f * Hash(row * 13 + plank * 7);
                    float grain = Mathf.PerlinNoise(px * 0.012f + row * 3.1f, y * 0.35f + plank * 9f);
                    float fine = Mathf.PerlinNoise(px * 0.08f, y * 1.7f + row);
                    float v = tone * (0.82f + 0.18f * grain) * (0.94f + 0.06f * fine);

                    bool seam = y % rowH < 1 || px % (size / 2) < 1;
                    if (seam) v *= 0.6f;
                    pixels[y * size + x] = new Color(v, v * 0.93f, v * 0.86f);
                }
            }
            return Build(size, pixels);
        });

        public static Texture2D PlanksNormal() => Get("planks_n", () => NormalFrom(Planks(), 2.5f));

        // ---------- Plâtre (murs, plafond) ----------

        public static Texture2D Plaster() => Get("plaster", () =>
        {
            const int size = 256;
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float n = TileableNoise(x, y, size, 0.03f) * 0.6f + TileableNoise(x, y, size, 0.15f) * 0.4f;
                    float v = 0.93f + 0.07f * n;
                    pixels[y * size + x] = new Color(v, v, v);
                }
            return Build(size, pixels);
        });

        public static Texture2D PlasterNormal() => Get("plaster_n", () => NormalFrom(Plaster(), 1.2f));

        // ---------- Carrelage (douche, cuisine) ----------

        public static Texture2D Tiles() => Get("tiles", () =>
        {
            const int size = 256, count = 4;
            int cell = size / count;
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    bool grout = x % cell < 3 || y % cell < 3;
                    float tone = 0.92f + 0.08f * Hash((x / cell) * 31 + (y / cell) * 17);
                    float v = grout ? 0.55f : tone;
                    pixels[y * size + x] = new Color(v, v, v);
                }
            return Build(size, pixels);
        });

        public static Texture2D TilesNormal() => Get("tiles_n", () => NormalFrom(Tiles(), 3f));

        // ---------- Tissu (lit, chaise, rideaux) ----------

        public static Texture2D Fabric() => Get("fabric", () =>
        {
            const int size = 128;
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float weave = ((x + y) % 4 < 2 ? 1f : 0.9f) * ((x % 2 == 0) ? 1f : 0.96f);
                    float n = TileableNoise(x, y, size, 0.1f);
                    float v = weave * (0.88f + 0.12f * n);
                    pixels[y * size + x] = new Color(v, v, v);
                }
            return Build(size, pixels);
        });

        public static Texture2D FabricNormal() => Get("fabric_n", () => NormalFrom(Fabric(), 1.5f));

        // ---------- Bois des meubles ----------

        public static Texture2D WoodGrain() => Get("wood", () =>
        {
            const int size = 256;
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float warp = TileableNoise(x, y, size, 0.02f) * 6f;
                    float rings = Mathf.Sin((y + warp * 8f) * 0.25f) * 0.5f + 0.5f;
                    float n = TileableNoise(x, y, size, 0.2f);
                    float v = 0.8f + 0.12f * rings + 0.08f * n;
                    pixels[y * size + x] = new Color(v, v * 0.94f, v * 0.88f);
                }
            return Build(size, pixels);
        });

        // ---------- Tapis berbère (losanges) ----------

        public static Texture2D BerberRug() => Get("rug", () =>
        {
            const int w = 512, h = 352;
            var cream = new Color(0.93f, 0.88f, 0.78f);
            var red = new Color(0.62f, 0.16f, 0.12f);
            var dark = new Color(0.16f, 0.12f, 0.1f);
            var orange = new Color(0.85f, 0.45f, 0.15f);
            var pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c = cream;
                    int border = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y));
                    if (border < 14) c = red;
                    else if (border < 20) c = dark;
                    else if (border < 26) c = cream;
                    else
                    {
                        // Grille de losanges
                        float cx = (x - 26) % 80 - 40, cy = (y - 26) % 75 - 37.5f;
                        float d = Mathf.Abs(cx) / 40f + Mathf.Abs(cy) / 37.5f;
                        if (d > 0.92f && d < 1.0f) c = dark;
                        else if (d < 0.22f) c = orange;
                        else if (d > 0.42f && d < 0.5f) c = red;
                    }
                    float fibre = 0.88f + 0.12f * Mathf.PerlinNoise(x * 0.4f, y * 0.4f);
                    pixels[y * w + x] = c * fibre;
                }
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            tex.SetPixels(pixels);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Trilinear;
            tex.anisoLevel = 4;
            tex.Apply(true, false);
            return tex;
        });

        // ---------- Ville de nuit (vue par la fenêtre) ----------

        public static Texture2D NightCity() => Get("city", () =>
        {
            const int w = 512, h = 384;
            var pixels = new Color[w * h];
            var skyTop = new Color(0.02f, 0.03f, 0.09f);
            var skyLow = new Color(0.22f, 0.12f, 0.28f);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    pixels[y * w + x] = Color.Lerp(skyLow, skyTop, Mathf.Pow(y / (float)h, 0.7f));

            // Étoiles et lune
            for (int i = 0; i < 90; i++)
            {
                int sx = (int)(Hash(i * 3) * w), sy = h / 2 + (int)(Hash(i * 5 + 1) * h / 2);
                pixels[Mathf.Clamp(sy, 0, h - 1) * w + sx] += Color.white * (0.4f + Hash(i) * 0.6f);
            }
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(400, 310));
                    if (d < 22) pixels[y * w + x] = new Color(1f, 0.97f, 0.85f) * 1.5f;
                    else if (d < 60) pixels[y * w + x] += new Color(0.25f, 0.22f, 0.3f) * (1 - (d - 22) / 38f) * 0.5f;
                }

            // Immeubles (deux plans) avec fenêtres allumées
            DrawBuildings(pixels, w, h, seed: 11, maxHeight: 0.55f, color: new Color(0.06f, 0.05f, 0.1f), lit: 0.18f);
            DrawBuildings(pixels, w, h, seed: 47, maxHeight: 0.38f, color: new Color(0.02f, 0.02f, 0.04f), lit: 0.3f);

            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            tex.SetPixels(pixels);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply(true, false);
            return tex;
        });

        static void DrawBuildings(Color[] px, int w, int h, int seed, float maxHeight, Color color, float lit)
        {
            int x = 0, i = seed;
            while (x < w)
            {
                int bw = 30 + (int)(Hash(i++) * 60);
                int bh = (int)(h * (0.12f + Hash(i++) * maxHeight));
                for (int y = 0; y < bh; y++)
                    for (int xx = x; xx < Mathf.Min(w, x + bw); xx++)
                    {
                        Color c = color;
                        int lx = xx - x, ly = y;
                        bool windowCell = lx % 8 >= 3 && lx % 8 <= 5 && ly % 10 >= 3 && ly % 10 <= 6 && lx > 3 && lx < bw - 3 && ly < bh - 4;
                        if (windowCell && Hash(xx / 8 * 101 + ly / 10 * 37 + seed) < lit)
                            c = Color.Lerp(new Color(1f, 0.75f, 0.35f), new Color(0.6f, 0.8f, 1f), Hash(xx / 8 + ly / 10 * 7)) * 1.6f;
                        px[y * w + xx] = c;
                    }
                x += bw + (int)(Hash(i++) * 6);
            }
        }

        // ---------- Posters ----------

        /// <summary>Poster "cyber" : bouclier + cadenas sur grille.</summary>
        public static Texture2D PosterShield() => Get("poster_shield", () =>
        {
            const int w = 256, h = 360;
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c = Color.Lerp(new Color(0.03f, 0.06f, 0.1f), new Color(0.05f, 0.15f, 0.2f), y / (float)h);
                    if (x % 16 == 0 || y % 16 == 0) c += new Color(0f, 0.12f, 0.1f);
                    // Bouclier
                    float u = (x - w / 2f) / 70f, v = (y - h * 0.55f) / 90f;
                    float shield = v > 0 ? Mathf.Abs(u) : Mathf.Abs(u) + v * v * 0.9f - v * 0.2f;
                    if (v < 0.8f && v > -1.1f && shield < 1f) c = shield > 0.88f ? new Color(0.2f, 1f, 0.6f) : new Color(0.05f, 0.35f, 0.25f);
                    // Cadenas
                    float lx = x - w / 2f, ly = y - h * 0.5f;
                    if (Mathf.Abs(lx) < 22 && ly > -30 && ly < 5) c = new Color(0.9f, 0.95f, 0.9f);
                    float r = new Vector2(lx, ly - 5).magnitude;
                    if (ly > 5 && r > 12 && r < 19) c = new Color(0.9f, 0.95f, 0.9f);
                    // Bande de titre
                    if (y < 50 && y > 30 && x > 40 && x < w - 40) c = new Color(0.2f, 1f, 0.6f) * (((x / 6) % 2 == 0) ? 1f : 0.6f);
                    px[y * w + x] = c;
                }
            return BuildClamp(w, h, px);
        });

        /// <summary>Poster rétro : coucher de soleil synthwave.</summary>
        public static Texture2D PosterSunset() => Get("poster_sunset", () =>
        {
            const int w = 256, h = 360;
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float t = y / (float)h;
                    Color c = Color.Lerp(new Color(0.95f, 0.45f, 0.3f), new Color(0.25f, 0.08f, 0.35f), t);
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(w / 2f, h * 0.45f));
                    if (d < 70 && y > h * 0.45f && (y / 7) % 3 != 0) c = Color.Lerp(new Color(1f, 0.85f, 0.3f), new Color(1f, 0.3f, 0.5f), (y - h * 0.45f) / 70f);
                    if (y < h * 0.45f)
                    {
                        c = new Color(0.08f, 0.02f, 0.12f);
                        float gy = h * 0.45f - y;
                        if ((int)(Mathf.Pow(gy, 0.6f) * 3) % 4 == 0 || Mathf.Abs((x - w / 2f) / (gy + 8f) % 1f) < 0.06f)
                            c = new Color(1f, 0.25f, 0.8f);
                    }
                    px[y * w + x] = c;
                }
            return BuildClamp(w, h, px);
        });

        // ---------- Outils ----------

        static Texture2D Get(string key, System.Func<Texture2D> make)
        {
            if (cache.TryGetValue(key, out var t) && t != null) return t;
            t = make();
            t.name = key;
            t.hideFlags = HideFlags.HideAndDontSave;
            cache[key] = t;
            return t;
        }

        static Texture2D Build(int size, Color[] pixels)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            tex.SetPixels(pixels);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Trilinear;
            tex.anisoLevel = 8;
            tex.Apply(true, false);
            return tex;
        }

        static Texture2D BuildClamp(int w, int h, Color[] pixels)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            tex.SetPixels(pixels);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Trilinear;
            tex.Apply(true, false);
            return tex;
        }

        /// <summary>Calcule une normal map à partir de la luminosité (sombre = creux).</summary>
        static Texture2D NormalFrom(Texture2D source, float strength)
        {
            int w = source.width, h = source.height;
            var src = source.GetPixels();
            var px = new Color[w * h];
            float L(int x, int y) => src[((y + h) % h) * w + (x + w) % w].grayscale;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float dx = (L(x + 1, y) - L(x - 1, y)) * strength;
                    float dy = (L(x, y + 1) - L(x, y - 1)) * strength;
                    var n = new Vector3(-dx, -dy, 1f).normalized;
                    px[y * w + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
                }
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, true); // linéaire : pas de correction gamma
            tex.SetPixels(px);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Trilinear;
            tex.anisoLevel = 8;
            tex.Apply(true, false);
            return tex;
        }

        /// <summary>Bruit qui se répète sans couture (pour les textures en mosaïque).</summary>
        static float TileableNoise(int x, int y, int size, float freq)
        {
            float u = x / (float)size, v = y / (float)size;
            float period = Mathf.Max(1, Mathf.Round(size * freq));
            float a = Mathf.PerlinNoise(u * period, v * period);
            float b = Mathf.PerlinNoise((u - 1) * period, v * period);
            float c = Mathf.PerlinNoise(u * period, (v - 1) * period);
            float d = Mathf.PerlinNoise((u - 1) * period, (v - 1) * period);
            return Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);
        }

        static float Hash(int n)
        {
            n = (n << 13) ^ n;
            return ((n * (n * n * 15731 + 789221) + 1376312589) & 0x7fffffff) / 2147483647f;
        }
    }
}
