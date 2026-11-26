using UnityEngine;

namespace PatchRoom.Core
{
    /// <summary>
    /// Textures du "setup" (écran du PC vu de la pièce, logs qui défilent, clavier mécanique)
    /// et du ciel extérieur (jour, coucher de soleil, nuit étoilée).
    /// </summary>
    public static partial class ProceduralTextures
    {
        static void Rect(Color[] px, int w, int h, int x0, int y0, int x1, int y1, Color c)
        {
            for (int y = Mathf.Max(0, y0); y < Mathf.Min(h, y1); y++)
                for (int x = Mathf.Max(0, x0); x < Mathf.Min(w, x1); x++)
                    px[y * w + x] = c;
        }

        /// <summary>Le bureau du PC vu de loin : fond bleu nuit, fenêtres (terminal vert, graphiques), barre des tâches.</summary>
        public static Texture2D DesktopScreen() => Get("desktopScreen", () =>
        {
            const int w = 256, h = 160;
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float t = y / (float)h;
                    px[y * w + x] = Color.Lerp(new Color(0.03f, 0.06f, 0.14f), new Color(0.08f, 0.22f, 0.38f), t + 0.15f * Mathf.Sin(x * 0.02f));
                }
            Rect(px, w, h, 0, 0, w, 10, new Color(0.06f, 0.07f, 0.1f));                       // barre des tâches
            for (int i = 0; i < 6; i++) Rect(px, w, h, 6 + i * 12, 2, 14 + i * 12, 8, new Color(0.3f + i * 0.1f, 0.6f, 0.9f - i * 0.1f));
            // Terminal (fenêtre noire, lignes vertes)
            Rect(px, w, h, 14, 30, 140, 140, new Color(0.02f, 0.03f, 0.03f));
            Rect(px, w, h, 14, 132, 140, 140, new Color(0.22f, 0.25f, 0.32f));
            for (int l = 0; l < 11; l++)
            {
                int len = 20 + (int)(Hash(l * 31) * 90);
                var c = l % 4 == 3 ? new Color(1f, 0.8f, 0.2f) : new Color(0.25f, 1f, 0.45f);
                Rect(px, w, h, 20, 122 - l * 8, 20 + len, 125 - l * 8, c);
            }
            // Tableau de bord (courbes et barres)
            Rect(px, w, h, 150, 60, 246, 140, new Color(0.9f, 0.92f, 0.95f));
            Rect(px, w, h, 150, 132, 246, 140, new Color(0.22f, 0.25f, 0.32f));
            for (int b = 0; b < 8; b++)
            {
                int bh = 10 + (int)(Hash(b * 7 + 3) * 50);
                Rect(px, w, h, 158 + b * 11, 68, 165 + b * 11, 68 + bh, b == 5 ? new Color(0.9f, 0.2f, 0.25f) : new Color(0.2f, 0.55f, 0.95f));
            }
            Rect(px, w, h, 150, 20, 246, 54, new Color(0.12f, 0.14f, 0.2f));
            for (int x = 154; x < 242; x++)
            {
                int y = 36 + (int)(Mathf.Sin(x * 0.15f) * 8f + Mathf.Sin(x * 0.05f) * 5f);
                Rect(px, w, h, x, y, x + 1, y + 2, new Color(0.3f, 1f, 0.6f));
            }
            return BuildClamp(w, h, px);
        });

        /// <summary>Logs de sécurité qui défilent (texture qui se répète verticalement).</summary>
        public static Texture2D LogScreen() => Get("logScreen", () =>
        {
            const int w = 128, h = 256;
            var px = new Color[w * h];
            for (int i = 0; i < px.Length; i++) px[i] = new Color(0.015f, 0.02f, 0.03f);
            Color[] colors = { new Color(0.3f, 1f, 0.5f), new Color(0.85f, 0.88f, 0.92f), new Color(1f, 0.3f, 0.3f), new Color(1f, 0.8f, 0.2f), new Color(0.35f, 0.7f, 1f) };
            for (int line = 0; line < h / 6; line++)
            {
                int y = line * 6 + 1;
                Rect(px, w, h, 4, y, 22, y + 3, new Color(0.45f, 0.5f, 0.6f));           // heure
                int x = 26;
                int words = 2 + (int)(Hash(line * 13 + 1) * 4);
                for (int k = 0; k < words && x < w - 6; k++)
                {
                    int len = 6 + (int)(Hash(line * 97 + k * 7) * 22);
                    var c = colors[(int)(Hash(line * 5 + k) * colors.Length) % colors.Length];
                    if (k > 0 && c == colors[2] && Hash(line) > 0.3f) c = colors[1];   // le rouge reste rare
                    Rect(px, w, h, x, y, Mathf.Min(w - 4, x + len), y + 3, c);
                    x += len + 4;
                }
            }
            var t = new Texture2D(w, h, TextureFormat.RGBA32, true) { name = "logScreen", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
            t.SetPixels(px);
            t.Apply(true, false);
            return t;
        });

        /// <summary>Clavier mécanique vu de dessus : touches sombres, touches de couleur (Échap, Entrée).</summary>
        public static Texture2D Keycaps() => Get("keycaps", () =>
        {
            const int w = 256, h = 80;
            var px = new Color[w * h];
            for (int i = 0; i < px.Length; i++) px[i] = new Color(0.05f, 0.05f, 0.06f);
            int rows = 5, cols = 15;
            float kw = (w - 8) / (float)cols, kh = (h - 8) / (float)rows;
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    int x0 = 4 + (int)(c * kw) + 1, y0 = 4 + (int)(r * kh) + 1;
                    var col = new Color(0.17f, 0.18f, 0.21f);
                    if (r == 4 && c == 0) col = new Color(0.9f, 0.3f, 0.25f);   // Échap
                    if (r == 2 && c == 14) col = new Color(0.25f, 0.7f, 0.95f); // Entrée
                    if (r == 0 && c > 4 && c < 11) col = new Color(0.22f, 0.23f, 0.27f); // barre espace
                    Rect(px, w, h, x0, y0, x0 + (int)kw - 2, y0 + (int)kh - 2, col);
                    Rect(px, w, h, x0 + 1, y0 + (int)kh - 4, x0 + (int)kw - 3, y0 + (int)kh - 3, col * 1.35f);   // reflet du bord
                }
            return BuildClamp(w, h, px);
        });

        // ---------- Ciel ----------

        public const int SkyW = 512, SkyH = 256;

        /// <summary>Nuages (bruit doux, répété autour de l'horizon).</summary>
        static float Clouds(int x, int y)
        {
            float n = TileableNoise(x, y * 2, SkyW, 0.012f) * 0.55f + TileableNoise(x, y * 2, SkyW, 0.03f) * 0.3f + TileableNoise(x, y * 2, SkyW, 0.08f) * 0.15f;
            return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f, 0.75f, n));
        }

        /// <summary>
        /// Pixels du ciel (largeur 512 = tour complet, hauteur 256 : bas = sous l'horizon, milieu = horizon, haut = zénith).
        /// kind : 0 = jour, 1 = coucher de soleil, 2 = nuit.
        /// </summary>
        public static Color[] SkyPixels(int kind)
        {
            var px = new Color[SkyW * SkyH];
            Color zenith, horizon, below, cloudLight, cloudDark;
            switch (kind)
            {
                case 0: zenith = new Color(0.16f, 0.38f, 0.82f); horizon = new Color(0.68f, 0.8f, 0.94f); below = new Color(0.6f, 0.66f, 0.72f);
                        cloudLight = new Color(1f, 1f, 1f); cloudDark = new Color(0.68f, 0.72f, 0.8f); break;
                case 1: zenith = new Color(0.18f, 0.22f, 0.48f); horizon = new Color(1f, 0.55f, 0.28f); below = new Color(0.45f, 0.3f, 0.3f);
                        cloudLight = new Color(1f, 0.72f, 0.5f); cloudDark = new Color(0.45f, 0.3f, 0.45f); break;
                default: zenith = new Color(0.008f, 0.012f, 0.035f); horizon = new Color(0.07f, 0.07f, 0.13f); below = new Color(0.05f, 0.05f, 0.07f);
                        cloudLight = new Color(0.12f, 0.13f, 0.2f); cloudDark = new Color(0.04f, 0.045f, 0.07f); break;
            }
            for (int y = 0; y < SkyH; y++)
            {
                float e = (y / (float)(SkyH - 1) - 0.5f) * 2f;   // -1 (bas) .. 0 (horizon) .. 1 (zénith)
                for (int x = 0; x < SkyW; x++)
                {
                    Color c;
                    if (e < 0f) c = Color.Lerp(horizon, below, Mathf.Clamp01(-e * 6f));
                    else
                    {
                        c = Color.Lerp(horizon, zenith, Mathf.Pow(e, 0.55f));
                        if (kind == 1)   // bande rose entre l'orange de l'horizon et le bleu du haut
                            c = Color.Lerp(c, new Color(0.85f, 0.42f, 0.5f), Mathf.Clamp01(1f - Mathf.Abs(e - 0.18f) * 6f) * 0.6f);
                        if (kind == 2)
                        {
                            c += new Color(0.12f, 0.07f, 0.05f) * Mathf.Clamp01(1f - e * 8f);   // lueur orange de la ville
                            float s = Hash(x * 7919 + y * 3571);
                            if (s > 0.9965f && e > 0.08f) c += Color.white * (0.5f + 0.5f * Hash(x + y * 17)) * Mathf.Clamp01(e * 4f);   // étoiles
                        }
                        // nuages : plus nombreux vers le milieu du ciel, absents près de l'horizon
                        float cl = Clouds(x, y) * Mathf.Clamp01(e * 7f) * Mathf.Clamp01((1f - e) * 1.6f);
                        if (cl > 0f)
                        {
                            float shade = Mathf.Clamp01(TileableNoise(x + 3, y * 2 + 5, SkyW, 0.05f) * 1.2f);
                            c = Color.Lerp(c, Color.Lerp(cloudDark, cloudLight, shade), cl * (kind == 2 ? 0.7f : 0.92f));
                        }
                    }
                    px[y * SkyW + x] = c;
                }
            }
            return px;
        }
    }
}
