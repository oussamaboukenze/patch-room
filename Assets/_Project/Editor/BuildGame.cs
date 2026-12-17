using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace PatchRoom.EditorTools
{
    /// <summary>
    /// Fabrique le jeu Windows (PatchRoom.exe) dans le dossier Builds/Windows du projet.
    /// Menu : PatchRoom > Build Windows (.exe)
    /// Astuce : créer un fichier "Builds/build.request" lance le build au prochain rechargement des scripts.
    /// </summary>
    [InitializeOnLoad]
    public static class BuildGame
    {
        const string OutputDir = "Builds/PatchRoom";
        const string RequestFile = "Builds/build.request";
        const string LogFile = "Builds/build_log.txt";

        static BuildGame()
        {
            if (File.Exists(RequestFile))
                EditorApplication.update += WaitThenBuild;
        }

        static double readySince = -1;

        /// <summary>Attend que Unity ait fini de compiler / importer avant de lancer le build.</summary>
        static void WaitThenBuild()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                readySince = -1;
                return;
            }
            if (readySince < 0) { readySince = EditorApplication.timeSinceStartup; return; }
            if (EditorApplication.timeSinceStartup - readySince < 2.0) return;   // 2 s de calme

            EditorApplication.update -= WaitThenBuild;
            if (!File.Exists(RequestFile)) return;
            File.Delete(RequestFile);
            BuildWindows();
        }

        const string IconPath = "Assets/_Project/Resources/Branding/PatchRoom_Icon.png";

        /// <summary>L'icône du jeu (fichier .exe, barre des tâches) = le bouclier Patch Room.</summary>
        static void SetGameIcon()
        {
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            if (icon == null) { Debug.LogWarning("[PatchRoom] Icône introuvable : " + IconPath); return; }
            PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
        }

        [MenuItem("PatchRoom/Build Windows (.exe)")]
        public static void BuildWindows()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("[PatchRoom] Arrête le mode Play avant de faire le build.");
                return;
            }

            ShaderRefs.EnsureMaterials();   // shaders URP inclus dans le build
            SetGameIcon();
            Directory.CreateDirectory(OutputDir);
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/SampleScene.unity" },
                locationPathName = Path.Combine(OutputDir, "PatchRoom.exe"),
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            var s = report.summary;
            string text = $"Résultat : {s.result}\nTaille : {s.totalSize / (1024 * 1024)} Mo\nDurée : {s.totalTime}\nErreurs : {s.totalErrors}\n" +
                          $"Fichier : {Path.GetFullPath(options.locationPathName)}\n";
            foreach (var step in report.steps)
                foreach (var m in step.messages)
                    if (m.type == LogType.Error || m.type == LogType.Exception)
                        text += "ERREUR : " + m.content + "\n";
            File.WriteAllText(LogFile, text);
            Debug.Log("[PatchRoom] Build terminé :\n" + text);
        }
    }
}
