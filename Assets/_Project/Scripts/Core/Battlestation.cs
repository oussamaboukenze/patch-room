using UnityEngine;
using UnityEngine.Rendering;
using PatchRoom.Computer;

namespace PatchRoom.Core
{
    /// <summary>
    /// Le "setup" de l'analyste autour du PC : écran vertical avec des logs qui défilent, barre lumineuse,
    /// clavier mécanique avec éclairage RGB, tapis de bureau, enceintes, casque sur son support, tasse, petite plante,
    /// chaise gamer et enseigne lumineuse "Patch Room" au mur. Les LED changent doucement de couleur.
    /// Coordonnées : celles du bureau (l'écran regarde vers -Z, le mur est vers +Z).
    /// </summary>
    public static class Battlestation
    {
        static Material Mat(Color c, float smooth = 0.3f, Color? emission = null) => Materials.Lit(c, smooth, emission);

        static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 size, Material m, bool collider = false, float yaw = 0f, float pitch = 0f)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            if (!collider) Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
            go.transform.localScale = size;
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = m;
            if (size.x < 0.15f && size.y < 0.15f && size.z < 0.15f) r.shadowCastingMode = ShadowCastingMode.Off;   // petits objets
            return go;
        }

        static GameObject Cyl(string name, Transform parent, Vector3 pos, float radius, float height, Material m, float pitch = 0f)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            go.transform.localScale = new Vector3(radius * 2f, height / 2f, radius * 2f);
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go;
        }

        static GameObject Ball(string name, Transform parent, Vector3 pos, Vector3 size, Material m)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = m;
            go.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            return go;
        }

        /// <summary>Ajoute tout le setup autour du bureau. rgb = matériau des LED (sa couleur change toute seule).</summary>
        public static void Build(Transform desk, Transform room, ComputerTerminal terminal, Material rgb, Light ledGlow)
        {
            var dark = Mat(new Color(0.07f, 0.07f, 0.08f), 0.55f);
            var black = Mat(new Color(0.03f, 0.03f, 0.035f), 0.7f);
            var off = Mat(new Color(0.02f, 0.02f, 0.025f), 0.95f);

            // --- Tapis de bureau et clavier mécanique (touches + éclairage dessous)
            Box("DeskMat", desk, new Vector3(0.02f, 0.777f, -0.1f), new Vector3(1.05f, 0.004f, 0.42f),
                Materials.Textured(ProceduralTextures.Fabric(), new Vector2(6f, 3f), new Color(0.09f, 0.09f, 0.11f), 0.1f));
            Box("KeyboardGlow", desk, new Vector3(0f, 0.781f, -0.12f), new Vector3(0.47f, 0.004f, 0.17f), rgb);
            terminal.ledRenderers = Append(terminal.ledRenderers, desk.Find("KeyboardGlow").GetComponent<Renderer>());

            // --- Écran vertical à droite : les logs de sécurité défilent quand le PC est allumé
            var side = new GameObject("SideMonitor").transform;
            side.SetParent(desk, false);
            side.localPosition = new Vector3(0.56f, 0f, 0.12f);
            side.localRotation = Quaternion.Euler(0f, 24f, 0f);
            Box("Base", side, new Vector3(0, 0.785f, 0.02f), new Vector3(0.16f, 0.015f, 0.12f), dark);
            Box("Pole", side, new Vector3(0, 0.9f, 0.05f), new Vector3(0.035f, 0.22f, 0.035f), dark);
            Box("Panel", side, new Vector3(0, 1.1f, 0f), new Vector3(0.3f, 0.5f, 0.03f), black);
            var logs = new Material(Materials.EmissiveTexture(ProceduralTextures.LogScreen(), 1.3f)) { name = "LogsLive" };
            var logScreen = Box("LogScreen", side, new Vector3(0, 1.1f, -0.0165f), new Vector3(0.275f, 0.47f, 0.003f), off).GetComponent<Renderer>();
            logScreen.gameObject.AddComponent<ScreenScroll>().material = logs;

            // --- Barre lumineuse au-dessus de l'écran principal
            Box("LightBar", desk, new Vector3(0, 1.29f, 0.19f), new Vector3(0.36f, 0.025f, 0.05f), black);
            var barLight = Mat(Color.white, 0.5f, new Color(1f, 0.9f, 0.75f) * 3f);
            var bar = Box("LightBarGlow", desk, new Vector3(0, 1.276f, 0.175f), new Vector3(0.34f, 0.004f, 0.02f), off).GetComponent<Renderer>();

            terminal.extraScreens = new[] { logScreen, bar };
            terminal.extraOn = new[] { logs, barLight };
            terminal.extraOff = off;

            // --- Enceintes de chaque côté
            foreach (float x in new[] { -0.4f, 0.37f })
            {
                Box("Speaker", desk, new Vector3(x, 0.865f, 0.3f), new Vector3(0.1f, 0.17f, 0.1f), dark, false, x < 0 ? 12f : -12f);
                var cone = Cyl("Cone", desk, new Vector3(x + (x < 0 ? 0.01f : -0.01f), 0.84f, 0.248f), 0.035f, 0.01f, Mat(new Color(0.2f, 0.2f, 0.22f), 0.3f), 90f);
                cone.transform.localRotation = Quaternion.Euler(90f, x < 0 ? 12f : -12f, 0f);
            }

            // --- Casque sur son support (devant à gauche)
            var stand = new GameObject("HeadphoneStand").transform;
            stand.SetParent(desk, false);
            stand.localPosition = new Vector3(-0.5f, 0.777f, -0.17f);
            Cyl("StandBase", stand, new Vector3(0, 0.008f, 0), 0.06f, 0.016f, dark);
            Cyl("StandPole", stand, new Vector3(0, 0.15f, 0), 0.012f, 0.28f, dark);
            var band = Mat(new Color(0.12f, 0.12f, 0.14f), 0.4f);
            for (int i = 0; i <= 6; i++)   // arceau en arc de cercle
            {
                float a = Mathf.Lerp(-70f, 70f, i / 6f) * Mathf.Deg2Rad;
                Box("Band", stand, new Vector3(Mathf.Sin(a) * 0.09f, 0.3f + Mathf.Cos(a) * 0.03f, 0), new Vector3(0.03f, 0.015f, 0.035f), band, false, 0f, 0f)
                    .transform.localRotation = Quaternion.Euler(0, 0, -Mathf.Rad2Deg * a * 0.6f);
            }
            foreach (float x in new[] { -0.095f, 0.095f })
            {
                var cup = Cyl("EarCup", stand, new Vector3(x, 0.22f, 0), 0.045f, 0.035f, dark);
                cup.transform.localRotation = Quaternion.Euler(0, 0, 90f);
                var ring = Cyl("CupLight", stand, new Vector3(x * 1.2f, 0.22f, 0), 0.03f, 0.004f, rgb);
                ring.transform.localRotation = Quaternion.Euler(0, 0, 90f);
            }

            // --- Tasse (avec anse) et petite plante grasse
            var mug = Mat(new Color(0.92f, 0.92f, 0.9f), 0.6f);
            Cyl("Mug", desk, new Vector3(0.44f, 0.827f, -0.17f), 0.038f, 0.1f, mug);
            Box("MugHandle", desk, new Vector3(0.485f, 0.83f, -0.17f), new Vector3(0.012f, 0.06f, 0.025f), mug);
            Cyl("Coffee", desk, new Vector3(0.44f, 0.873f, -0.17f), 0.033f, 0.004f, Mat(new Color(0.2f, 0.1f, 0.05f), 0.9f));
            Cyl("PlantPot", desk, new Vector3(0.7f, 0.81f, -0.28f), 0.045f, 0.07f, Mat(new Color(0.85f, 0.82f, 0.75f), 0.3f));
            var leaf = Mat(new Color(0.28f, 0.55f, 0.32f), 0.35f);
            for (int i = 0; i < 6; i++)
            {
                float a = i * 60f * Mathf.Deg2Rad;
                Ball("Leaf", desk, new Vector3(0.7f + Mathf.Cos(a) * 0.025f, 0.865f + (i % 2) * 0.012f, -0.28f + Mathf.Sin(a) * 0.025f), new Vector3(0.03f, 0.05f, 0.03f), leaf);
            }

            // --- Enseigne lumineuse au mur (le logo du jeu) + sa lueur
            var logo = Resources.Load<Texture2D>("Branding/PatchRoom_Icon");
            if (logo != null)
            {
                var sign = GameObject.CreatePrimitive(PrimitiveType.Quad);
                sign.name = "NeonSign";
                Object.Destroy(sign.GetComponent<Collider>());
                sign.transform.SetParent(desk, false);
                sign.transform.localPosition = new Vector3(0f, 1.95f, 0.975f);
                sign.transform.localRotation = Quaternion.Euler(0, 180f, 0);   // face à la pièce
                sign.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
                sign.GetComponent<Renderer>().sharedMaterial = Materials.EmissiveTexture(logo, 1.6f);
                Box("SignFrame", desk, new Vector3(0f, 1.95f, 0.985f), new Vector3(0.64f, 0.64f, 0.015f), black);
                var glow = new GameObject("SignGlow").AddComponent<Light>();
                glow.transform.SetParent(desk, false);
                glow.transform.localPosition = new Vector3(0f, 1.9f, 0.7f);
                glow.type = LightType.Point;
                glow.color = new Color(0.25f, 0.85f, 0.85f);
                glow.intensity = 0.7f;
                glow.range = 2.4f;
                glow.shadows = LightShadows.None;
            }

            // --- Les LED (bande, clavier, casque) changent doucement de couleur
            var cycle = desk.gameObject.AddComponent<RgbCycle>();
            cycle.material = rgb;
            cycle.lights = ledGlow != null ? new[] { ledGlow } : new Light[0];

            BuildChair(room, desk);
        }

        /// <summary>Chaise gamer : pied étoile à roulettes, vérin, assise avec bords colorés, grand dossier incliné, appui-tête, accoudoirs.</summary>
        static void BuildChair(Transform room, Transform desk)
        {
            var chair = new GameObject("Chair").transform;
            chair.SetParent(desk, false);
            chair.localPosition = new Vector3(0f, 0f, -0.85f);
            var black = Mat(new Color(0.05f, 0.05f, 0.06f), 0.6f);
            var seat = Materials.Textured(ProceduralTextures.Fabric(), new Vector2(3f, 3f), new Color(0.09f, 0.09f, 0.11f), 0.1f, ProceduralTextures.FabricNormal(), 0.5f);
            var accent = Materials.Textured(ProceduralTextures.Fabric(), new Vector2(3f, 3f), new Color(0.45f, 0.18f, 0.85f), 0.15f, ProceduralTextures.FabricNormal(), 0.5f);

            for (int i = 0; i < 5; i++)
            {
                float a = i * 72f;
                var leg = Box("Leg", chair, Vector3.zero, new Vector3(0.05f, 0.035f, 0.3f), black, false, a);
                leg.transform.localPosition = Quaternion.Euler(0, a, 0) * new Vector3(0, 0.075f, 0.15f);
                Ball("Caster", chair, Quaternion.Euler(0, a, 0) * new Vector3(0, 0.03f, 0.3f), Vector3.one * 0.055f, black);
            }
            Cyl("Lift", chair, new Vector3(0, 0.26f, 0), 0.028f, 0.34f, Mat(new Color(0.55f, 0.56f, 0.6f), 0.8f));
            Box("Seat", chair, new Vector3(0, 0.47f, 0), new Vector3(0.5f, 0.09f, 0.5f), seat, true);
            foreach (float x in new[] { -0.245f, 0.245f })
                Box("Bolster", chair, new Vector3(x, 0.52f, 0), new Vector3(0.07f, 0.07f, 0.48f), accent);

            var back = new GameObject("Backrest").transform;
            back.SetParent(chair, false);
            back.localPosition = new Vector3(0, 0.52f, -0.23f);
            back.localRotation = Quaternion.Euler(-10f, 0, 0);
            Box("Back", back, new Vector3(0, 0.42f, 0), new Vector3(0.5f, 0.82f, 0.09f), seat, true);
            foreach (float x in new[] { -0.17f, 0.17f })
                Box("Stripe", back, new Vector3(x, 0.4f, 0.005f), new Vector3(0.06f, 0.74f, 0.092f), accent);
            foreach (float x in new[] { -0.27f, 0.27f })
                Box("Wing", back, new Vector3(x, 0.3f, 0.03f), new Vector3(0.07f, 0.46f, 0.1f), seat);
            Box("Headrest", back, new Vector3(0, 0.74f, 0.06f), new Vector3(0.26f, 0.12f, 0.06f), accent);
            Box("Lumbar", back, new Vector3(0, 0.12f, 0.06f), new Vector3(0.28f, 0.1f, 0.05f), accent);

            foreach (float x in new[] { -0.3f, 0.3f })
            {
                Box("ArmPost", chair, new Vector3(x, 0.6f, -0.02f), new Vector3(0.04f, 0.2f, 0.04f), black);
                Box("ArmPad", chair, new Vector3(x, 0.71f, 0.02f), new Vector3(0.08f, 0.03f, 0.26f), black);
            }
        }

        static Renderer[] Append(Renderer[] list, Renderer r)
        {
            var copy = new Renderer[list.Length + 1];
            list.CopyTo(copy, 0);
            copy[list.Length] = r;
            return copy;
        }
    }

    /// <summary>Fait défiler la texture d'un écran (logs qui montent), même pendant la pause du menu.</summary>
    public class ScreenScroll : MonoBehaviour
    {
        public Material material;
        public float speed = 0.04f;
        float offset;

        void Update()
        {
            if (material == null) return;
            offset = Mathf.Repeat(offset - speed * Time.unscaledDeltaTime, 1f);
            material.SetTextureOffset("_BaseMap", new Vector2(0f, offset));
        }
    }

    /// <summary>LED RGB : la couleur fait lentement le tour de l'arc-en-ciel (matériau + lumières).</summary>
    public class RgbCycle : MonoBehaviour
    {
        public Material material;
        public Light[] lights = new Light[0];
        public float period = 24f;      // secondes pour un tour complet
        public float intensity = 5f;

        void Update()
        {
            if (material == null) return;
            float hue = Mathf.Repeat(Time.unscaledTime / period + 0.75f, 1f);   // commence sur le violet
            var c = Color.HSVToRGB(hue, 0.8f, 1f);
            material.SetColor("_EmissionColor", c * intensity);
            foreach (var l in lights) if (l != null) l.color = c;
        }
    }
}
