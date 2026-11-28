using System;
using System.IO;
using System.Reflection;
using PatchRoom.Core;
using PatchRoom.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PatchRoom.EditorTools
{
    public static class StreetReview
    {
        public static void BuildAndCapture()
        {
            StreetSurfaceImport.Prepare();
            const string folder = "Assets/_Project/Resources/StreetSky/";
            var importer = (TextureImporter)AssetImporter.GetAtPath(folder + "Daylight.hdr");
            if (importer.textureShape != TextureImporterShape.TextureCube)
            {
                importer.textureShape = TextureImporterShape.TextureCube;
                importer.generateCubemap = TextureImporterGenerateCubemap.Cylindrical;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.cubemapConvolution = TextureImporterCubemapConvolution.Specular;
                importer.SetTextureSettings(settings);
                importer.maxTextureSize = 1024;
                importer.SaveAndReimport();
            }
            if (!AssetDatabase.LoadAssetAtPath<Material>(folder + "Sunny.mat"))
            {
                var sky = new Material(Shader.Find("Skybox/Cubemap"));
                sky.SetTexture("_Tex", AssetDatabase.LoadAssetAtPath<Cubemap>(folder + "Daylight.hdr"));
                sky.SetFloat("_Exposure", 0.75f);
                AssetDatabase.CreateAsset(sky, folder + "Sunny.mat");
                AssetDatabase.SaveAssets();
            }
            BuildGame.BuildWindows();
            if (!File.ReadAllText("Builds/build_log.txt").Contains("Succeeded"))
                throw new InvalidOperationException("Windows build failed. See Builds/build_log.txt.");
            Capture();
        }
        // The same lens, sun time and viewpoint keep the art comparisons reproducible.
        public static void Capture()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
            foreach (var light in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                light.enabled = false;
            var host = new GameObject("Street review");
            var world = host.AddComponent<OutsideWorld>();
            var camera = new GameObject("Review camera").AddComponent<Camera>();
            camera.enabled = false;
            world.cam = camera;
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            typeof(OutsideWorld).GetMethod("Awake", flags).Invoke(world, null);
            camera.transform.position = OutsideWorld.Origin + new Vector3(22.2f, 1.72f, -4.6f);
            camera.transform.LookAt(OutsideWorld.Origin + new Vector3(18.2f, 2.5f, -17.5f));
            camera.fieldOfView = 60;
            TitleCamera.FrameMarket(camera);
            camera.aspect = 16f / 9f;
            Visuals.SetupCamera(camera);
            Visuals.CreatePostProcessing(host.transform);
            world.RestoreOutside();
            ShaderUtil.allowAsyncCompilation = false;
            // Flush procedural meshes and materials before reading the first off-screen frame.
            var target = RenderTexture.GetTemporary(1600, 900, 24);
            var request = new UniversalRenderPipeline.SingleCameraRequest { destination = target };
            for (int frame = 0; frame < 3; frame++)
                RenderPipeline.SubmitRenderRequest(camera, request);
            var previous = RenderTexture.active;
            RenderTexture.active = target;
            var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            image.Apply();
            Directory.CreateDirectory("Screenshots");
            var args = Environment.GetCommandLineArgs();
            var index = Array.IndexOf(args, "-reviewName");
            var name = index >= 0 ? args[index + 1] : "before";
            File.WriteAllBytes(Path.Combine("Screenshots", name + ".png"), image.EncodeToPNG());
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
        }
    }
}
