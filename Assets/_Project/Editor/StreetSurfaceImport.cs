using UnityEditor;
using UnityEngine;

namespace PatchRoom.EditorTools
{
    public sealed class StreetSurfaceImport : AssetPostprocessor
    {
        const string Folder = "Assets/_Project/Resources/StreetSurfaces/";

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Folder)) return;
            var importer = (TextureImporter)assetImporter;
            importer.anisoLevel = 8;
            importer.maxTextureSize = 1024;
            if (assetPath.EndsWith("_nor_gl.jpg")) importer.textureType = TextureImporterType.NormalMap;
            if (assetPath.EndsWith("_mask.png")) importer.sRGBTexture = false;
        }

        internal static void Prepare()
        {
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
    }
}
