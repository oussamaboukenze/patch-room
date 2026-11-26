using System.Collections.Generic;
using UnityEngine;

namespace PatchRoom.Core
{
    /// <summary>
    /// Change l'ambiance selon l'heure : ville de jour ou de nuit dans les fenêtres,
    /// lumière qui entre (blanche le jour, orange au coucher du soleil, bleue la nuit).
    /// </summary>
    public class HomeLighting : MonoBehaviour
    {
        [System.NonSerialized] public DayCycle day;
        [System.NonSerialized] public List<Renderer> windows = new List<Renderer>();
        [System.NonSerialized] public List<Light> windowLights = new List<Light>();

        Material dayMat, duskMat, nightMat;
        int lastPhase = -1;

        public void SetWindows(StudioRefs refs)
        {
            windows = refs.windows;
            windowLights = refs.windowLights;
            lastPhase = -1;
        }

        void Update()
        {
            if (day == null) return;
            if (dayMat == null)
            {
                dayMat = Materials.EmissiveTexture(SkyTextures.DayCity(), 1.1f);
                duskMat = Materials.EmissiveTexture(SkyTextures.DuskCity(), 1.2f);
                nightMat = Materials.EmissiveTexture(ProceduralTextures.NightCity(), 1.4f);
            }

            float h = day.Hour;
            int phase = h >= 7f && h < 17.5f ? 0 : h >= 17.5f && h < 20f ? 1 : 2;   // 0 jour, 1 coucher de soleil, 2 nuit
            if (phase == lastPhase) return;
            lastPhase = phase;

            var mat = phase == 0 ? dayMat : phase == 1 ? duskMat : nightMat;
            foreach (var w in windows) if (w != null) w.sharedMaterial = mat;
            foreach (var l in windowLights)
            {
                if (l == null) continue;
                l.color = phase == 0 ? new Color(1f, 0.96f, 0.88f) : phase == 1 ? new Color(1f, 0.6f, 0.35f) : new Color(0.45f, 0.55f, 1f);
                l.intensity = phase == 0 ? 4f : phase == 1 ? 3f : 2.2f;
            }
            float k = phase == 0 ? 1.3f : phase == 1 ? 1.1f : 1f;
            RenderSettings.ambientSkyColor = new Color(0.3f, 0.32f, 0.42f) * k;
            RenderSettings.ambientEquatorColor = new Color(0.27f, 0.24f, 0.22f) * k;
        }
    }

    /// <summary>Vue sur la ville de jour et au coucher du soleil (dessinées par le code).</summary>
    public static class SkyTextures
    {
        static Texture2D day, dusk;

        public static Texture2D DayCity() => day != null ? day : day = City(
            new Color(0.62f, 0.78f, 0.95f), new Color(0.32f, 0.55f, 0.9f), new Color(1f, 1f, 0.9f), 1.8f,
            new Color(0.75f, 0.72f, 0.68f), new Color(0.6f, 0.62f, 0.66f), new Color(0.35f, 0.42f, 0.5f), "day");

        public static Texture2D DuskCity() => dusk != null ? dusk : dusk = City(
            new Color(1f, 0.62f, 0.35f), new Color(0.35f, 0.22f, 0.45f), new Color(1f, 0.75f, 0.4f), 2.2f,
            new Color(0.3f, 0.22f, 0.28f), new Color(0.18f, 0.14f, 0.2f), new Color(1f, 0.8f, 0.45f), "dusk");

        static Texture2D City(Color skyLow, Color skyTop, Color sun, float sunPower, Color farBuildings, Color nearBuildings, Color windowColor, string name)
        {
            const int w = 512, h = 384;
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    var c = Color.Lerp(skyLow, skyTop, Mathf.Pow(y / (float)h, 0.8f));
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(120, 260));
                    if (d < 26) c = sun * sunPower;
                    else if (d < 80) c += sun * (1f - (d - 26) / 54f) * 0.25f;
                    px[y * w + x] = c;
                }
            Buildings(px, w, h, 11, 0.55f, farBuildings, windowColor, 0.25f);
            Buildings(px, w, h, 47, 0.38f, nearBuildings, windowColor, 0.15f);
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true) { name = name, wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels(px);
            tex.Apply(true, false);
            tex.hideFlags = HideFlags.HideAndDontSave;
            return tex;
        }

        static void Buildings(Color[] px, int w, int h, int seed, float maxHeight, Color color, Color windowColor, float lit)
        {
            var rng = new System.Random(seed);
            int x = 0;
            while (x < w)
            {
                int bw = 30 + rng.Next(60);
                int bh = (int)(h * (0.12f + (float)rng.NextDouble() * maxHeight));
                float shade = 0.85f + (float)rng.NextDouble() * 0.3f;
                for (int y = 0; y < bh; y++)
                    for (int xx = x; xx < Mathf.Min(w, x + bw); xx++)
                    {
                        int lx = xx - x;
                        bool win = lx % 8 >= 3 && lx % 8 <= 5 && y % 10 >= 3 && y % 10 <= 6 && lx > 3 && lx < bw - 3 && y < bh - 4;
                        px[y * w + xx] = win && ((xx / 8 * 31 + y / 10 * 17 + seed) % 100) / 100f < lit ? windowColor : color * shade;
                    }
                x += bw + rng.Next(6);
            }
        }
    }
}
