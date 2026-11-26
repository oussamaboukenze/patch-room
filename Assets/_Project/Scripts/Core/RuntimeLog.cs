using System.IO;
using UnityEngine;

namespace PatchRoom.Core
{
    /// <summary>
    /// Dans le jeu exporté (.exe), écrit les messages et les erreurs dans "patchroom_log.txt",
    /// à côté de PatchRoom.exe. Pratique pour comprendre un écran noir ou un bug.
    /// </summary>
    public static class RuntimeLog
    {
        static string path;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Init()
        {
            if (Application.isEditor) return;
            try
            {
                path = Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? ".", "patchroom_log.txt");
                File.WriteAllText(path, $"PatchRoom {Application.version} - {System.DateTime.Now}\n");
                Application.logMessageReceived += (msg, stack, type) =>
                {
                    string line = $"[{type}] {msg}\n";
                    if (type == LogType.Error || type == LogType.Exception) line += stack + "\n";
                    try { File.AppendAllText(path, line); } catch { }
                };
            }
            catch { }
        }
    }
}
