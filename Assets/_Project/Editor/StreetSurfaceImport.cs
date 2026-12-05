using UnityEditor;
using UnityEngine;

namespace PatchRoom.EditorTools
{
    public sealed class StreetSurfaceImport : AssetPostprocessor
    {
        const string Folder = "Assets/_Project/Resources/StreetSurfaces/";

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Folder) && !assetPath.StartsWith("Assets/_Project/Art/StreetFurniture/")) return;
            var importer = (TextureImporter)assetImporter;
            importer.anisoLevel = 8;
            importer.maxTextureSize = 1024;
            if (assetPath.EndsWith("_nor_gl.jpg")) importer.textureType = TextureImporterType.NormalMap;
            if (assetPath.EndsWith("_mask.png")) importer.sRGBTexture = false;
        }

        internal static void Prepare()
        {
            Furniture("FireHydrant", "fire_hydrant", .85f);
            Furniture("Bench", "painted_wooden_bench", .92f);
            foreach (var id in new[] { "asphalt_04", "concrete_pavement", "plastered_wall_04" })
            {
                var path = Folder + id;
                if (AssetDatabase.LoadAssetAtPath<Material>(path + ".mat")) continue;
                var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(path + "_Diffuse.jpg"));
                material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(path + "_nor_gl.jpg"));
                material.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(path + "_mask.png"));
                material.SetFloat("_Smoothness", 1f);
                material.EnableKeyword("_NORMALMAP");
                material.EnableKeyword("_METALLICSPECGLOSSMAP");
                AssetDatabase.CreateAsset(material, path + ".mat");
            }
        }

        static void Furniture(string slot, string id, float height)
        {
            string path = "Assets/_Project/Art/StreetFurniture/" + id;
            string output = "Assets/_Project/Resources/StreetModels/" + slot + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(output)) return;
            var wrapper = new GameObject(slot);
            var model = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path + "_1k.fbx"), wrapper.transform);
            var renderers = model.GetComponentsInChildren<MeshRenderer>();
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(path + "_diff_1k.jpg"));
            material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(path + "_nor_gl.jpg"));
            material.SetFloat("_Smoothness", .29f);
            material.EnableKeyword("_NORMALMAP");
            AssetDatabase.CreateAsset(material, path + ".mat");
            Bounds bounds = renderers[0].bounds;
            foreach (var renderer in renderers)
            {
                bounds.Encapsulate(renderer.bounds);
                var slots = renderer.sharedMaterials;
                for (int i = 0; i < slots.Length; i++) slots[i] = material;
                renderer.sharedMaterials = slots;
            }
            float scale = height / bounds.size.y;
            model.transform.localScale *= scale;
            model.transform.localPosition -= new Vector3(bounds.center.x, bounds.min.y, bounds.center.z) * scale;
            PrefabUtility.SaveAsPrefabAsset(wrapper, output);
            Object.DestroyImmediate(wrapper);
        }
    }
}
