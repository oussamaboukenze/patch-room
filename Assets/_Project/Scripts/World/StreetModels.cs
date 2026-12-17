using System.Collections.Generic;
using UnityEngine;

namespace PatchRoom.World
{
    public static class StreetModels
    {
        static readonly Dictionary<string, GameObject> slots = new();

        public static GameObject Place(string slot, Transform parent, Vector3 position, Quaternion rotation)
        {
            if (!slots.TryGetValue(slot, out var prefab))
                slots[slot] = prefab = Resources.Load<GameObject>("StreetModels/" + slot);
            if (!prefab) return null;
            var model = Object.Instantiate(prefab, parent, false);
            model.transform.SetLocalPositionAndRotation(position, rotation);
            foreach (var collider in model.GetComponentsInChildren<Collider>(true)) collider.enabled = false;
            return model;
        }
    }
}
