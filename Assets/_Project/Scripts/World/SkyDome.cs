using UnityEngine;
using UnityEngine.Rendering;
using PatchRoom.Core;

namespace PatchRoom.World
{
    /// <summary>
    /// Le ciel de la rue : une grande sphère (vue de l'intérieur) qui suit la caméra, avec des nuages,
    /// un dégradé qui change avec l'heure (jour bleu, coucher de soleil orange et rose, nuit étoilée),
    /// un soleil et une lune. Elle est dessinée AVANT tout le reste : les immeubles passent devant.
    /// </summary>
    public class SkyDome : MonoBehaviour
    {
        const float Radius = 20f;   // moins que le début du brouillard : le ciel n'est pas "embrumé"

        Color[] dayPx, goldPx, nightPx, mix;
        Texture2D tex;
        Material skyMat, sunMat, moonMat;
        Transform sun, moon, dome;
        float lastDay = -1f, lastGold = -1f, nextUpdate;

        /// <summary>Couleur du ciel juste au-dessus de l'horizon (pour le brouillard : les immeubles lointains s'y fondent).</summary>
        public Color Horizon { get; private set; } = new Color(0.68f, 0.8f, 0.94f);

        public static SkyDome Create(Transform parent)
        {
            var go = new GameObject("SkyDome");
            go.transform.SetParent(parent, false);
            var s = go.AddComponent<SkyDome>();
            s.Build();
            return s;
        }

        void Build()
        {
            dayPx = ProceduralTextures.SkyPixels(0);
            goldPx = ProceduralTextures.SkyPixels(1);
            nightPx = ProceduralTextures.SkyPixels(2);
            mix = new Color[dayPx.Length];
            tex = new Texture2D(ProceduralTextures.SkyW, ProceduralTextures.SkyH, TextureFormat.RGBA32, false)
                  { name = "SkyLive", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
            tex.wrapModeV = TextureWrapMode.Clamp;

            skyMat = Background(Color.black, tex, Color.white * 1.25f, 1000);
            dome = Sphere("Sky", Vector3.zero, Vector3.one * Radius * 2f, skyMat);

            // Soleil et lune : des disques lumineux, dessinés juste après le ciel (toujours derrière les immeubles)
            sunMat = Background(Color.black, null, new Color(4f, 3.4f, 2.6f), 1001);
            moonMat = Background(Color.black, null, new Color(1.3f, 1.35f, 1.5f), 1001);
            sun = Sphere("Sun", Vector3.zero, Vector3.one * 1.6f, sunMat);
            moon = Sphere("Moon", Vector3.zero, Vector3.one * 0.9f, moonMat);
        }

        /// <summary>Matériau "fond" : seulement de la lumière émise, pas d'ombres, n'écrit pas la profondeur.</summary>
        static Material Background(Color baseColor, Texture2D emissionMap, Color emission, int queue)
        {
            var m = new Material(Materials.Lit(Color.black, 0f));
            m.SetColor("_BaseColor", baseColor);
            m.EnableKeyword("_EMISSION");
            if (emissionMap != null) m.SetTexture("_EmissionMap", emissionMap);
            m.SetColor("_EmissionColor", emission);
            m.SetFloat("_Cull", (float)CullMode.Front);   // on voit la sphère de l'intérieur
            m.SetFloat("_ZWrite", 0f);
            m.SetFloat("_ReceiveShadows", 0f);
            m.EnableKeyword("_RECEIVE_SHADOWS_OFF");
            m.SetFloat("_EnvironmentReflections", 0f);
            m.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            m.SetFloat("_SpecularHighlights", 0f);
            m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            m.renderQueue = queue;
            return m;
        }

        Transform Sphere(string name, Vector3 pos, Vector3 scale, Material m)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(transform, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = m;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go.transform;
        }

        /// <summary>
        /// À chaque image (quand on est dehors) : le ciel suit la caméra, le soleil et la lune se placent,
        /// et les couleurs changent avec l'heure (day : 0 nuit → 1 jour, gold : coucher/lever de soleil).
        /// </summary>
        public void Follow(Transform cam, float day, float gold, Vector3 sunDirection)
        {
            if (cam == null) return;
            transform.position = cam.position;

            // le soleil (et la lune à l'opposé) sur la sphère
            Vector3 toSun = -sunDirection.normalized;
            sun.localPosition = toSun * (Radius * 0.92f);
            sun.gameObject.SetActive(day > 0.05f && toSun.y > -0.05f);
            moon.localPosition = new Vector3(-toSun.x, Mathf.Abs(toSun.y) + 0.35f, -toSun.z).normalized * (Radius * 0.92f);
            moon.gameObject.SetActive(day < 0.35f);
            sunMat.SetColor("_EmissionColor", Color.Lerp(new Color(4f, 1.6f, 0.6f), new Color(4f, 3.4f, 2.6f), Mathf.Clamp01(day - gold * 0.6f)));

            // On ne recalcule la texture que si l'ambiance a vraiment changé (et pas plus de 4 fois par seconde)
            if (Time.unscaledTime < nextUpdate) return;
            if (Mathf.Abs(day - lastDay) < 0.015f && Mathf.Abs(gold - lastGold) < 0.015f) return;
            nextUpdate = Time.unscaledTime + 0.25f;
            lastDay = day;
            lastGold = gold;
            for (int i = 0; i < mix.Length; i++)
                mix[i] = Color.Lerp(Color.Lerp(nightPx[i], dayPx[i], day), goldPx[i], gold);
            tex.SetPixels(mix);
            tex.Apply(false, false);
            Horizon = mix[(ProceduralTextures.SkyH / 2 + 6) * ProceduralTextures.SkyW + 40];
        }
    }
}
