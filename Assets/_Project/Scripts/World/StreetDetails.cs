using System.Collections.Generic;
using PatchRoom.Core;
using UnityEngine;

namespace PatchRoom.World
{
    public static class StreetDetails
    {
        public static Material Wear(bool paint)
        {
            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float u = (x + .5f) / size, v = (y + .5f) / size;
                    float grain = Mathf.PerlinNoise(u * 52f, v * 36f);
                    float stain = Mathf.PerlinNoise(u * 5f, v * 7f);
                    float radius = new Vector2(u * 2f - 1f, v * 2f - 1f).magnitude;
                    float alpha = paint ? Mathf.Clamp01((grain + stain * .3f - .30f) * 2.6f)
                        : Mathf.Clamp01((1f - radius + stain - .48f) * 1.7f) * (.17f + grain * .23f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            tex.SetPixels32(pixels);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply(true, true);
            var mat = new Material(Materials.Glass(paint ? new Color(.82f,.78f,.66f) : new Color(.10f,.085f,.06f), 1f));
            mat.SetFloat("_Smoothness", paint ? .19f : .38f);
            mat.SetTexture("_BaseMap", tex);
            return mat;
        }

        public static void PalmCrown(Transform palm, float height, int seed)
        {
            var vertices = new List<Vector3>();
            var indices = new List<int>();
            for (int frond = 0; frond < 21; frond++)
            {
                float azimuth = frond * 2.39996f + seed;
                var along = new Vector3(Mathf.Cos(azimuth), 0, Mathf.Sin(azimuth));
                var across = Vector3.Cross(along, Vector3.up);
                float span = 2.1f + (frond % 4) * .24f;
                float rise = frond % 3 == 0 ? 2.5f : 1.44f;
                Vector3 Spine(float t) => along * (t * span) + Vector3.up * (height + rise*t - 2.3f*t*t);
                for (int leaf = 0; leaf < 24; leaf++)
                {
                    float t = leaf / 24f;
                    var mid = Spine(t);
                    var next = Spine((leaf + 1) / 24f);
                    Blade(mid - across*.025f, mid + across*.025f, next);
                    float length = .08f + .47f * Mathf.Sin(Mathf.PI * t);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        var tip = mid + across*(side*length) + along*.22f - Vector3.up*(.08f + length*.35f);
                        Blade(mid, next, tip);
                    }
                }
            }
            var mesh = new Mesh { name = "Date palm leaflets" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();
            var crown = new GameObject("Date palm canopy");
            crown.transform.SetParent(palm,false);
            crown.AddComponent<MeshFilter>().sharedMesh = mesh;
            var material = new Material(Materials.Lit(new Color(.27f,.37f,.16f), .27f));
            material.SetFloat("_Cull", 0f);
            crown.AddComponent<MeshRenderer>().sharedMaterial = material;

            void Blade(Vector3 a, Vector3 b, Vector3 c)
            {
                if (Vector3.Cross(b-a,c-a).y < 0f) (a,b) = (b,a);
                int i = vertices.Count;
                vertices.Add(a); vertices.Add(b); vertices.Add(c);
                indices.Add(i); indices.Add(i+1); indices.Add(i+2);
            }
        }
    }
}
