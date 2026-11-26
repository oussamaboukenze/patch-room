using UnityEngine;
using PatchRoom.Core;

namespace PatchRoom.Life
{
    /// <summary>
    /// Construit de jolis modèles 3D pour la nourriture et les boissons (bouteille avec bouchon et étiquette,
    /// canette, brique de jus, pizza, tajine...). Tout est fait de formes simples assemblées.
    /// Le point (0,0,0) du modèle est posé sur l'étagère. Un seul collider (une boîte) sur l'objet principal.
    /// </summary>
    public static class FoodModels
    {
        public static GameObject Build(FoodItem food)
        {
            var root = new GameObject(food.shortName);
            switch (food.id)
            {
                case "eau": Bottle(root.transform, Materials.Glass(new Color(0.85f, 0.95f, 1f), 0.35f), Materials.Glass(new Color(0.55f, 0.8f, 1f), 0.45f), C(0x2E86DE), C(0xFFFFFF), C(0x1F5FA8)); break;
                case "lben": Bottle(root.transform, Mat(C(0xFAFAF7), 0.5f), null, C(0x2EAD5B), C(0xFFFFFF), C(0x1E8044)); break;
                case "the": Bottle(root.transform, Materials.Glass(new Color(0.75f, 0.45f, 0.2f), 0.55f), Materials.Glass(new Color(0.55f, 0.28f, 0.08f), 0.8f), C(0xF2C230), C(0x7A3E12), C(0x2B7A3D)); break;
                case "soda": Can(root.transform, C(0xD42020), C(0xFFFFFF)); break;
                case "energy": Can(root.transform, C(0x2648D8), C(0xFFD21F)); break;
                case "orange": Carton(root.transform, C(0xFF9A1F), C(0xFF7A00)); break;
                case "pomme_jus": Carton(root.transform, C(0x8BCB3A), C(0xD7262B)); break;
                case "sandwich": Sandwich(root.transform); break;
                case "tajine": Tajine(root.transform); break;
                case "pizza": Pizza(root.transform); break;
                case "msemen": Msemen(root.transform); break;
                case "salade": Salad(root.transform); break;
                case "yaourt": Yogurt(root.transform); break;
                case "pomme": Apple(root.transform); break;
                default: Box(root.transform, new Vector3(0, 0.04f, 0), new Vector3(0.08f, 0.08f, 0.08f), Mat(food.color, 0.4f)); break;
            }
            FitCollider(root);
            return root;
        }

        // ---------- Boissons ----------

        /// <summary>Bouteille 0,5 L : corps, liquide, étiquette, épaule, goulot et bouchon.</summary>
        static void Bottle(Transform p, Material body, Material liquid, Color label, Color stripe, Color cap)
        {
            const float r = 0.033f;
            Cyl(p, 0f, 0.15f, r, body);
            if (liquid != null) Cyl(p, 0.004f, 0.135f, r * 0.88f, liquid);
            Cyl(p, 0.045f, 0.06f, r * 1.02f, LabelMat(label, cap, 0));               // étiquette imprimée (logo, code-barres)
            Cyl(p, 0.103f, 0.004f, r * 1.03f, Mat(stripe, 0.3f));
            Sphere(p, new Vector3(0, 0.15f, 0), new Vector3(2 * r, 0.05f, 2 * r), body); // épaule arrondie
            Cyl(p, 0.16f, 0.033f, 0.013f, body);                                       // goulot
            Cyl(p, 0.188f, 0.02f, 0.016f, Mat(cap, 0.35f));                            // bouchon
            Cyl(p, 0.186f, 0.004f, 0.018f, Mat(cap, 0.35f));                           // bague
        }

        /// <summary>Canette 33 cl : corps coloré, bords métalliques, languette, bande décorative.</summary>
        static void Can(Transform p, Color body, Color accent)
        {
            const float r = 0.032f;
            var metal = Mat(new Color(0.78f, 0.8f, 0.84f), 0.85f);
            Cyl(p, 0f, 0.008f, r * 0.9f, metal);
            Cyl(p, 0.006f, 0.104f, r, LabelMat(body, accent, 2, 0.7f));
            Cyl(p, 0.108f, 0.008f, r * 0.92f, metal);
            Box(p, new Vector3(0.008f, 0.1175f, 0), new Vector3(0.018f, 0.002f, 0.01f), metal); // languette
        }

        /// <summary>Brique de jus : boîte, toit en pointe, bouchon et un fruit dessiné devant et derrière.</summary>
        static void Carton(Transform p, Color body, Color fruit)
        {
            const float w = 0.068f, h = 0.16f;
            Box(p, new Vector3(0, h / 2f - 0.006f, 0), new Vector3(w, h - 0.012f, w), LabelMat(body, fruit, 1));
            Box(p, new Vector3(0, h - 0.012f, 0), new Vector3(w * 1.01f, 0.024f, w * 1.01f), Mat(Color.white, 0.25f));
            var roof = Box(p, new Vector3(0, h, 0), new Vector3(w * 0.99f, 0.048f, 0.048f), Mat(Color.white, 0.25f));
            roof.localRotation = Quaternion.Euler(45f, 0f, 0f);                         // toit en pointe
            Cyl(p, h + 0.02f, 0.012f, 0.009f, Mat(C(0x2E86DE), 0.4f)).localPosition += new Vector3(0.02f, 0, 0);
            foreach (float side in new[] { -1f, 1f })
            {
                Sphere(p, new Vector3(0, 0.075f, side * (w / 2f + 0.002f)), new Vector3(0.036f, 0.036f, 0.008f), Mat(fruit, 0.4f));
                Sphere(p, new Vector3(0.012f, 0.1f, side * (w / 2f + 0.003f)), new Vector3(0.016f, 0.008f, 0.004f), Mat(C(0x3C9F3C), 0.3f));
            }
        }

        // ---------- Plats ----------

        static void Sandwich(Transform p)
        {
            var bread = Mat(C(0xE8B872), 0.15f);
            var crust = Mat(C(0xC98A45), 0.15f);
            Box(p, new Vector3(0, 0.012f, 0), new Vector3(0.12f, 0.022f, 0.1f), crust);
            Box(p, new Vector3(0, 0.0135f, 0), new Vector3(0.112f, 0.023f, 0.092f), bread);
            Box(p, new Vector3(0, 0.027f, 0), new Vector3(0.13f, 0.006f, 0.108f), Mat(C(0x6CC24A), 0.35f)).localRotation = Quaternion.Euler(0, 6, 0);   // salade
            Box(p, new Vector3(0, 0.032f, 0), new Vector3(0.116f, 0.006f, 0.096f), Mat(C(0xE84A3C), 0.5f));                                              // tomate
            Box(p, new Vector3(0, 0.0365f, 0), new Vector3(0.095f, 0.004f, 0.095f), Mat(C(0xFFD23F), 0.4f)).localRotation = Quaternion.Euler(0, 45, 0);   // fromage (coins qui dépassent)
            Box(p, new Vector3(0, 0.05f, 0), new Vector3(0.12f, 0.022f, 0.1f), crust);
            Box(p, new Vector3(0, 0.0515f, 0), new Vector3(0.112f, 0.023f, 0.092f), bread);
        }

        static void Tajine(Transform p)
        {
            var clay = Mat(C(0xC2622B), 0.25f);
            var dark = Mat(C(0x9C4A1E), 0.25f);
            Cyl(p, 0f, 0.014f, 0.088f, dark);                                           // plat
            Cyl(p, 0.012f, 0.012f, 0.078f, clay);                                       // rebord
            float y = 0.022f;
            float[] radii = { 0.072f, 0.058f, 0.045f, 0.032f, 0.02f, 0.012f };       // couvercle en cône
            foreach (float r in radii) { Cyl(p, y, 0.022f, r, clay); y += 0.02f; }
            Cyl(p, 0.035f, 0.005f, 0.0735f, Mat(C(0xF2D16B), 0.4f));                    // motif jaune
            Cyl(p, 0.075f, 0.004f, 0.047f, Mat(C(0xF2D16B), 0.4f));
            Sphere(p, new Vector3(0, y + 0.008f, 0), Vector3.one * 0.03f, dark);          // bouton du couvercle
        }

        static void Pizza(Transform p)
        {
            Box(p, new Vector3(0, 0.005f, 0), new Vector3(0.19f, 0.01f, 0.19f), Mat(C(0xC9A06A), 0.1f));   // carton
            Cyl(p, 0.01f, 0.012f, 0.085f, Mat(C(0xD99A4E), 0.2f));                         // pâte
            Cyl(p, 0.012f, 0.012f, 0.076f, Mat(C(0xD8392A), 0.5f));                        // sauce
            Cyl(p, 0.014f, 0.012f, 0.071f, Mat(C(0xFFD45C), 0.45f));                       // fromage
            var pep = Mat(C(0xA8202A), 0.5f);
            Vector2[] spots = { new Vector2(0.03f, 0.03f), new Vector2(-0.035f, 0.02f), new Vector2(0.0f, -0.04f), new Vector2(0.04f, -0.025f), new Vector2(-0.03f, -0.035f), new Vector2(-0.005f, 0.045f), new Vector2(0.0f, 0.0f) };
            foreach (var s in spots) Cyl(p, 0.025f, 0.003f, 0.012f, pep).localPosition += new Vector3(s.x, 0, s.y);
            foreach (var s in new[] { new Vector2(0.018f, -0.012f), new Vector2(-0.02f, 0.005f) })
                Sphere(p, new Vector3(s.x, 0.028f, s.y), new Vector3(0.014f, 0.003f, 0.009f), Mat(C(0x3C8F3A), 0.4f));
        }

        static void Msemen(Transform p)
        {
            Cyl(p, 0f, 0.008f, 0.075f, Mat(Color.white, 0.7f));                          // assiette
            var gold = new[] { C(0xB57A2E), C(0xD9A04A), C(0xEDBE63) };
            float[] angles = { 12f, -8f, 4f };
            for (int i = 0; i < 3; i++)
                Box(p, new Vector3(0, 0.012f + i * 0.008f, 0), new Vector3(0.095f, 0.007f, 0.095f), Mat(gold[i], 0.3f)).localRotation = Quaternion.Euler(0, angles[i], 0);
            Box(p, new Vector3(0.02f, 0.034f, -0.015f), new Vector3(0.022f, 0.008f, 0.014f), Mat(C(0xFFE8A0), 0.5f));   // beurre
        }

        static void Salad(Transform p)
        {
            var bowl = Mat(C(0xF7F7F7), 0.75f);
            Cyl(p, 0f, 0.012f, 0.04f, bowl);
            Cyl(p, 0.01f, 0.016f, 0.055f, bowl);
            Cyl(p, 0.024f, 0.018f, 0.066f, bowl);
            Cyl(p, 0.04f, 0.003f, 0.067f, Mat(C(0x5DA9E9), 0.6f));                        // liseré bleu
            Color[] greens = { C(0x4FA83A), C(0x6CC24A), C(0x3E9130), C(0x7BD15A) };
            Vector3[] leaves = { new Vector3(0.02f, 0.045f, 0.015f), new Vector3(-0.025f, 0.046f, 0.01f), new Vector3(0.0f, 0.05f, -0.025f), new Vector3(-0.01f, 0.048f, 0.03f), new Vector3(0.03f, 0.044f, -0.02f) };
            for (int i = 0; i < leaves.Length; i++)
                Sphere(p, leaves[i], new Vector3(0.045f, 0.022f, 0.04f), Mat(greens[i % greens.Length], 0.4f));
            foreach (var t in new[] { new Vector3(0.015f, 0.058f, -0.005f), new Vector3(-0.02f, 0.056f, -0.015f), new Vector3(-0.005f, 0.057f, 0.02f) })
                Sphere(p, t, Vector3.one * 0.016f, Mat(C(0xE8402E), 0.7f));                // tomates cerises
        }

        static void Yogurt(Transform p)
        {
            var cup = Mat(Color.white, 0.5f);
            Cyl(p, 0f, 0.012f, 0.024f, cup);
            Cyl(p, 0.01f, 0.04f, 0.028f, cup);
            Cyl(p, 0.014f, 0.03f, 0.0285f, LabelMat(C(0xFFFFFF), C(0xFF8FB1), 0));     // étiquette rose
            Cyl(p, 0.05f, 0.004f, 0.031f, cup);                                           // rebord
            Cyl(p, 0.054f, 0.002f, 0.03f, Mat(new Color(0.85f, 0.85f, 0.9f), 0.9f));      // opercule
        }

        static void Apple(Transform p)
        {
            Sphere(p, new Vector3(0, 0.036f, 0), new Vector3(0.076f, 0.07f, 0.076f), Mat(C(0xC9252A), 0.65f));
            Cyl(p, 0.068f, 0.016f, 0.003f, Mat(C(0x6B4423), 0.2f)).localRotation = Quaternion.Euler(0, 0, 12);   // queue
            var leaf = Sphere(p, new Vector3(0.012f, 0.078f, 0), new Vector3(0.024f, 0.004f, 0.012f), Mat(C(0x4CAF50), 0.4f));
            leaf.localRotation = Quaternion.Euler(0, 30, 20);
        }

        // ---------- Briques de base ----------

        static Color C(int rgb) => new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);

        static Material Mat(Color c, float smooth) => Materials.Lit(c, smooth);

        /// <summary>Étiquette imprimée (texture générée) : couleur principale + couleur d'accent.</summary>
        static Material LabelMat(Color main, Color accent, int style, float smooth = 0.35f) =>
            Materials.Textured(ProceduralTextures.Label(main, accent, style), Vector2.one, Color.white, smooth);

        /// <summary>Cylindre posé à la hauteur y (en bas), de hauteur h et de rayon r.</summary>
        static Transform Cyl(Transform p, float y, float h, float r, Material m)
        {
            // Le cylindre de Unity fait 2 unités de haut et 1 de diamètre
            return Part(p, PrimitiveType.Cylinder, new Vector3(0, y + h / 2f, 0), new Vector3(2 * r, h / 2f, 2 * r), m);
        }

        static Transform Box(Transform p, Vector3 center, Vector3 size, Material m) =>
            Part(p, PrimitiveType.Cube, center, size, m);

        static Transform Sphere(Transform p, Vector3 center, Vector3 size, Material m) =>
            Part(p, PrimitiveType.Sphere, center, size, m);

        static Transform Part(Transform p, PrimitiveType type, Vector3 pos, Vector3 scale, Material m)
        {
            var go = GameObject.CreatePrimitive(type);
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(p, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = m;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;   // petits objets : pas besoin d'ombre
            return go.transform;
        }

        /// <summary>Une boîte de collision qui entoure tout le modèle (pour pouvoir le viser et le prendre).</summary>
        static void FitCollider(GameObject root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;
            var b = renderers[0].bounds;   // le modèle est encore à l'origine : monde = local
            foreach (var r in renderers) b.Encapsulate(r.bounds);
            var box = root.AddComponent<BoxCollider>();
            box.center = b.center;
            box.size = b.size + Vector3.one * 0.01f;
        }
    }
}
