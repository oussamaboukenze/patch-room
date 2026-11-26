using System.IO;
using UnityEditor;
using UnityEngine;

namespace PatchRoom.EditorTools
{
    /// <summary>
    /// Le jeu crée ses matériaux par code. Dans un build, Unity n'inclut que les shaders (et leurs variantes)
    /// utilisés par des matériaux du projet. Ce script crée donc des matériaux "de référence" dans
    /// Resources/ShaderRefs pour que URP/Lit et ses variantes (émission, normal map, transparent) soient exportés.
    /// </summary>
    [InitializeOnLoad]
    public static class ShaderRefs
    {
        const string Folder = "Assets/_Project/Resources/ShaderRefs";

        static ShaderRefs()
        {
            EditorApplication.delayCall += EnsureMaterials;
        }

        [MenuItem("PatchRoom/Recréer les matériaux de référence")]
        public static void EnsureMaterials()
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) return;
            Directory.CreateDirectory(Folder);

            Make("Lit_Base", shader, m => { });
            Make("Lit_Emission", shader, m => { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.white); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; });
            Make("Lit_Normal", shader, m => { m.EnableKeyword("_NORMALMAP"); m.SetTexture("_BumpMap", Texture2D.normalTexture); });
            Make("Lit_NormalEmission", shader, m => { m.EnableKeyword("_NORMALMAP"); m.SetTexture("_BumpMap", Texture2D.normalTexture); m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.white); });
            Make("Lit_Transparent", shader, m =>
            {
                m.SetFloat("_Surface", 1f);
                m.SetFloat("_Blend", 0f);
                m.SetFloat("_ZWrite", 0f);
                m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.SetOverrideTag("RenderType", "Transparent");
                m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            });
            AssetDatabase.SaveAssets();
        }

        static void Make(string name, Shader shader, System.Action<Material> setup)
        {
            string path = $"{Folder}/{name}.mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) return;
            var m = new Material(shader);
            setup(m);
            AssetDatabase.CreateAsset(m, path);
        }
    }
}
