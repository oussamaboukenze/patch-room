using System.Collections.Generic;
using UnityEngine;

namespace PatchRoom.Core
{
    /// <summary>Crée (et réutilise) des matériaux URP simples à partir d'une couleur.</summary>
    public static class Materials
    {
        static Shader litShader;
        static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();

        public static Material StreetSurface(string id, Vector2 metres, float tileWidth, Color tint)
        {
            var key = $"street|{id}|{metres}|{tint}";
            if (cache.TryGetValue(key, out var cached) && cached) return cached;
            var mat = new Material(Resources.Load<Material>("StreetSurfaces/" + id));
            mat.SetTextureScale("_BaseMap", metres / tileWidth);
            mat.SetColor("_BaseColor", tint);
            return cache[key] = mat;
        }

        public static Material Metal(Color tint, float smoothness, float metallic)
        {
            var key = $"metal|{tint}|{smoothness}|{metallic}";
            if (cache.TryGetValue(key, out var cached) && cached) return cached;
            var mat = new Material(Lit(tint, smoothness));
            mat.SetFloat("_Metallic", metallic);
            return cache[key] = mat;
        }

        public static Material Lit(Color color, float smoothness = 0.2f, Color? emission = null)
        {
            string key = $"{color}|{smoothness}|{emission}";
            if (cache.TryGetValue(key, out var cached) && cached != null) return cached;

            if (litShader == null)
            {
                // Dans le jeu exporté, Shader.Find ne trouve que les shaders utilisés par un matériau du projet :
                // on passe donc par les matériaux de référence de Resources/ShaderRefs (créés par l'éditeur).
                var reference = Resources.Load<Material>("ShaderRefs/Lit_Base");
                if (reference != null) litShader = reference.shader;
            }
            if (litShader == null) litShader = Shader.Find("Universal Render Pipeline/Lit");
            if (litShader == null) Debug.LogError("[PatchRoom] Shader URP/Lit introuvable : les objets seront invisibles.");

            var mat = new Material(litShader);
            mat.SetColor("_BaseColor", color);
            mat.SetColor("_Color", color);
            mat.SetFloat("_Smoothness", smoothness);
            if (emission.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission.Value);
            }
            cache[key] = mat;
            return mat;
        }

        /// <summary>
        /// Matériau avec texture. tiling = nombre de répétitions sur l'objet
        /// (ex : sol de 8 m avec tiling 4 = une texture tous les 2 m).
        /// </summary>
        public static Material Textured(Texture2D albedo, Vector2 tiling, Color tint, float smoothness = 0.2f,
            Texture2D normal = null, float normalScale = 1f, float metallic = 0f)
        {
            string key = $"tex|{albedo.name}|{tiling}|{tint}|{smoothness}|{(normal ? normal.name : "-")}|{normalScale}|{metallic}";
            if (cache.TryGetValue(key, out var cached) && cached != null) return cached;

            var mat = Lit(tint, smoothness);
            mat = new Material(mat);
            mat.SetTexture("_BaseMap", albedo);
            mat.SetTexture("_MainTex", albedo);
            mat.SetTextureScale("_BaseMap", tiling);
            mat.SetFloat("_Metallic", metallic);
            if (normal != null)
            {
                mat.EnableKeyword("_NORMALMAP");
                mat.SetTexture("_BumpMap", normal);
                mat.SetFloat("_BumpScale", normalScale);
            }
            cache[key] = mat;
            return mat;
        }

        /// <summary>Surface qui émet sa propre lumière à partir d'une image (fenêtre, poster éclairé).</summary>
        public static Material EmissiveTexture(Texture2D texture, float intensity)
        {
            string key = $"emit|{texture.name}|{intensity}";
            if (cache.TryGetValue(key, out var cached) && cached != null) return cached;

            var mat = new Material(Lit(Color.black, 0.9f));
            mat.SetTexture("_BaseMap", texture);
            mat.SetColor("_BaseColor", Color.white * 0.1f);
            mat.EnableKeyword("_EMISSION");
            mat.SetTexture("_EmissionMap", texture);
            mat.SetColor("_EmissionColor", Color.white * intensity);
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            cache[key] = mat;
            return mat;
        }

        /// <summary>Verre transparent (parois de douche, vitres).</summary>
        public static Material Glass(Color tint, float alpha)
        {
            string key = $"glass|{tint}|{alpha}";
            if (cache.TryGetValue(key, out var cached) && cached != null) return cached;

            var mat = new Material(Lit(tint, 0.95f));
            mat.SetFloat("_Surface", 1f); // Transparent
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            mat.SetColor("_BaseColor", new Color(tint.r, tint.g, tint.b, alpha));
            cache[key] = mat;
            return mat;
        }
    }
}
