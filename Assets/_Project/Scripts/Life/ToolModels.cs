using UnityEngine;
using PatchRoom.Core;
using PatchRoom.Interaction;

namespace PatchRoom.Life
{
    /// <summary>
    /// Modèles 3D des achats du PatchStore (livre, clé USB, clé FIDO2, casque, Raspberry Pi, écran en carton).
    /// Le point (0,0,0) est posé sur l'étagère. Le livre se lit avec [E] ; les autres se regardent.
    /// </summary>
    public static class ToolModels
    {
        public static GameObject Build(StoreItem tool)
        {
            var root = new GameObject(tool.id);
            var t = root.transform;
            switch (tool.id)
            {
                case "livre": Book(t); break;
                case "usb128": Usb(t); break;
                case "fido2": Fido(t); break;
                case "casque": Headphones(t); break;
                case "rpi5": Raspberry(t); break;
                case "ecran": MonitorBox(t); break;
                default: Box(t, new Vector3(0, 0.04f, 0), new Vector3(0.16f, 0.08f, 0.12f), Mat(tool.color, 0.4f)); break;
            }
            FitCollider(root);

            if (tool.id == "livre")
            {
                root.AddComponent<ReadableBook>().title = tool.name;
            }
            else
            {
                var e = root.AddComponent<Examinable>();
                e.title = tool.name;
                e.description = tool.description;
            }
            return root;
        }

        static void Book(Transform p)
        {
            var cover = Mat(new Color(0.16f, 0.45f, 0.28f), 0.35f);
            Box(p, new Vector3(0, 0.003f, 0), new Vector3(0.17f, 0.006f, 0.23f), cover);                       // couverture bas
            Box(p, new Vector3(0.004f, 0.02f, 0), new Vector3(0.162f, 0.028f, 0.22f), Mat(new Color(0.97f, 0.95f, 0.88f), 0.1f)); // pages
            Box(p, new Vector3(0, 0.037f, 0), new Vector3(0.17f, 0.006f, 0.23f), cover);                       // couverture haut
            Box(p, new Vector3(-0.084f, 0.02f, 0), new Vector3(0.008f, 0.04f, 0.23f), Mat(new Color(0.1f, 0.32f, 0.2f), 0.35f)); // dos
            Box(p, new Vector3(0.01f, 0.0405f, -0.05f), new Vector3(0.11f, 0.002f, 0.03f), Mat(new Color(0.95f, 0.78f, 0.25f), 0.6f)); // titre doré
            Box(p, new Vector3(0.01f, 0.0405f, 0.03f), new Vector3(0.05f, 0.002f, 0.06f), Mat(new Color(0.95f, 0.78f, 0.25f), 0.6f));  // bouclier
            Box(p, new Vector3(0.03f, 0.03f, 0.112f), new Vector3(0.012f, 0.05f, 0.004f), Mat(new Color(0.8f, 0.15f, 0.15f), 0.3f)); // marque-page
        }

        static void Usb(Transform p)
        {
            Box(p, new Vector3(0, 0.007f, 0), new Vector3(0.065f, 0.014f, 0.024f), Mat(new Color(0.12f, 0.35f, 0.85f), 0.5f));
            Box(p, new Vector3(0.042f, 0.007f, 0), new Vector3(0.022f, 0.008f, 0.014f), Mat(new Color(0.8f, 0.82f, 0.86f), 0.9f));
            Cyl(p, 0f, 0.015f, 0.007f, Mat(new Color(0.2f, 0.2f, 0.22f), 0.4f)).localPosition += new Vector3(-0.032f, 0, 0);
            Box(p, new Vector3(-0.005f, 0.0145f, 0), new Vector3(0.03f, 0.001f, 0.012f), Mat(Color.white, 0.4f));  // étiquette
        }

        static void Fido(Transform p)
        {
            var gold = Mat(new Color(0.9f, 0.72f, 0.2f), 0.85f);
            Box(p, new Vector3(0, 0.004f, 0), new Vector3(0.05f, 0.008f, 0.02f), Mat(new Color(0.08f, 0.08f, 0.09f), 0.5f));
            Cyl(p, 0f, 0.008f, 0.012f, gold).localPosition += new Vector3(-0.03f, 0, 0);                    // anneau
            Cyl(p, 0f, 0.009f, 0.006f, Mat(new Color(0.08f, 0.08f, 0.09f), 0.5f)).localPosition += new Vector3(-0.03f, 0, 0);
            Box(p, new Vector3(0.032f, 0.004f, 0), new Vector3(0.016f, 0.004f, 0.014f), gold);              // contacts
            Cyl(p, 0.008f, 0.001f, 0.004f, Mat(Color.black, 0.5f, new Color(0.2f, 1f, 0.4f) * 3f));         // voyant vert
        }

        static void Headphones(Transform p)
        {
            var black = Mat(new Color(0.1f, 0.1f, 0.11f), 0.45f);
            var accent = Mat(new Color(1f, 0.42f, 0.2f), 0.4f);
            // arceau en arc de cercle (petits morceaux)
            const int parts = 9;
            for (int i = 0; i <= parts; i++)
            {
                float a = Mathf.PI * i / parts;
                var piece = Box(p, new Vector3(Mathf.Cos(a) * 0.075f, 0.09f + Mathf.Sin(a) * 0.075f, 0), new Vector3(0.028f, 0.012f, 0.03f), black);
                piece.localRotation = Quaternion.Euler(0, 0, a * Mathf.Rad2Deg - 90f + 90f);
            }
            foreach (float side in new[] { -1f, 1f })
            {
                var cup = Cyl(p, 0f, 0.03f, 0.035f, black);
                cup.localRotation = Quaternion.Euler(0, 0, 90f);
                cup.localPosition = new Vector3(side * 0.075f, 0.06f, 0);
                var pad = Cyl(p, 0f, 0.006f, 0.026f, accent);
                pad.localRotation = Quaternion.Euler(0, 0, 90f);
                pad.localPosition = new Vector3(side * 0.058f, 0.06f, 0);
            }
        }

        static void Raspberry(Transform p)
        {
            Box(p, new Vector3(0, 0.012f, 0), new Vector3(0.1f, 0.024f, 0.07f), Mat(new Color(0.82f, 0.12f, 0.2f), 0.5f));  // boîtier rouge
            Box(p, new Vector3(0, 0.027f, 0), new Vector3(0.1f, 0.006f, 0.07f), Mat(new Color(0.95f, 0.95f, 0.95f), 0.5f)); // couvercle blanc
            Cyl(p, 0.03f, 0.002f, 0.018f, Mat(new Color(0.2f, 0.2f, 0.22f), 0.4f));                                         // ventilateur
            var metal = Mat(new Color(0.75f, 0.77f, 0.8f), 0.85f);
            Box(p, new Vector3(0.051f, 0.012f, -0.018f), new Vector3(0.004f, 0.014f, 0.016f), metal);                        // ports USB
            Box(p, new Vector3(0.051f, 0.012f, 0.018f), new Vector3(0.004f, 0.014f, 0.016f), metal);
            Box(p, new Vector3(0.051f, 0.01f, 0f), new Vector3(0.004f, 0.012f, 0.012f), Mat(new Color(0.2f, 0.4f, 0.9f), 0.6f)); // USB 3 bleu
        }

        static void MonitorBox(Transform p)
        {
            // L'écran est encore dans son carton (avec le dessin de l'écran dessus)
            Box(p, new Vector3(0, 0.1f, 0), new Vector3(0.2f, 0.2f, 0.07f), Mat(new Color(0.72f, 0.56f, 0.36f), 0.1f));
            foreach (float side in new[] { -1f, 1f })
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Object.Destroy(q.GetComponent<Collider>());
                q.transform.SetParent(p, false);
                q.transform.localPosition = new Vector3(0, 0.1f, side * 0.0355f);
                q.transform.localRotation = Quaternion.Euler(0, side > 0 ? 180f : 0f, 0);
                q.transform.localScale = new Vector3(0.15f, 0.15f, 1f);
                q.GetComponent<Renderer>().sharedMaterial = Materials.Textured(IconFactory.Tool("ecran"), Vector2.one, Color.white, 0.1f);
            }
            Box(p, new Vector3(0, 0.201f, 0), new Vector3(0.2f, 0.002f, 0.02f), Mat(new Color(0.85f, 0.75f, 0.55f), 0.3f)); // scotch
        }

        // ---------- Briques ----------

        static Material Mat(Color c, float smooth, Color? emission = null) => Materials.Lit(c, smooth, emission);

        static Transform Cyl(Transform p, float y, float h, float r, Material m) =>
            Part(p, PrimitiveType.Cylinder, new Vector3(0, y + h / 2f, 0), new Vector3(2 * r, h / 2f, 2 * r), m);

        static Transform Box(Transform p, Vector3 center, Vector3 size, Material m) =>
            Part(p, PrimitiveType.Cube, center, size, m);

        static Transform Part(Transform p, PrimitiveType type, Vector3 pos, Vector3 scale, Material m)
        {
            var go = GameObject.CreatePrimitive(type);
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(p, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = m;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go.transform;
        }

        static void FitCollider(GameObject root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;
            var b = renderers[0].bounds;
            foreach (var r in renderers) b.Encapsulate(r.bounds);
            var box = root.AddComponent<BoxCollider>();
            box.center = b.center;
            // un peu plus grand que l'objet : plus facile à viser
            box.size = Vector3.Max(b.size + Vector3.one * 0.02f, new Vector3(0.08f, 0.05f, 0.08f));
        }
    }
}
