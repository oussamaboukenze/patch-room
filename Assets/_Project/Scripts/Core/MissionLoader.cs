using UnityEngine;
using PatchRoom.Missions;

namespace PatchRoom.Core
{
    /// <summary>
    /// Charge une mission depuis Assets/_Project/Data/Resources/Missions/&lt;nom&gt;.json
    /// </summary>
    public static class MissionLoader
    {
        public static Mission Load(string name)
        {
            var asset = Resources.Load<TextAsset>("Missions/" + name);
            if (asset == null)
            {
                Debug.LogError($"[PatchRoom] Mission introuvable : Resources/Missions/{name}.json");
                return null;
            }

            var data = JsonUtility.FromJson<MissionData>(asset.text);
            if (data == null || data.machine == null || data.objectives == null || data.objectives.Length == 0)
            {
                Debug.LogError($"[PatchRoom] Le JSON de la mission '{name}' est incomplet (machine ou objectives manquant).");
                return null;
            }

            return new Mission(data);
        }
    }
}
