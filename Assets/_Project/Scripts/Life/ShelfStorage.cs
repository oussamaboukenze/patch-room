using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using PatchRoom.Interaction;

namespace PatchRoom.Life
{
    /// <summary>
    /// Des emplacements sur des étagères (frigo, armoire). Sait s'il reste de la place
    /// et pose de nouveaux objets (courses livrées, outils achetés).
    /// </summary>
    public class ShelfStorage : MonoBehaviour
    {
        // Positions locales du "sol" de chaque emplacement (l'objet est posé dessus)
        readonly List<Vector3> slots = new List<Vector3>();
        readonly List<GameObject> items = new List<GameObject>();
        readonly List<string> ids = new List<string>();   // "food:eau", "tool:usb128" (pour la sauvegarde)

        public void AddSlots(float[] levels, float[] xs, float[] zs)
        {
            foreach (var y in levels)
                foreach (var z in zs)
                    foreach (var x in xs)
                    {
                        slots.Add(new Vector3(x, y, z));
                        items.Add(null);
                        ids.Add(null);
                    }
        }

        public int FreeSlots
        {
            get
            {
                int n = 0;
                for (int i = 0; i < items.Count; i++) if (items[i] == null) n++;
                return n;
            }
        }

        public bool AddFood(FoodItem food)
        {
            int slot = FindFreeSlot();
            if (slot < 0) return false;
            items[slot] = ItemFactory.SpawnFood(food, transform, slots[slot]);
            ids[slot] = "food:" + food.id;
            return true;
        }

        /// <summary>Portes du meuble (armoire) : on les ouvre quand un achat arrive.</summary>
        public OpenableDoors doors;

        /// <summary>Le dernier objet rangé (pour montrer où il est).</summary>
        public GameObject LastAdded { get; private set; }

        public bool AddTool(StoreItem tool)
        {
            int slot = FindFreeSlot();
            if (slot < 0) return false;
            items[slot] = ItemFactory.SpawnTool(tool, transform, slots[slot]);
            ids[slot] = "tool:" + tool.id;
            LastAdded = items[slot];
            return true;
        }

        /// <summary>Retrouve un outil rangé ici (null s'il n'y est pas).</summary>
        public GameObject FindTool(string id)
        {
            for (int i = 0; i < items.Count; i++)
                if (items[i] != null && ids[i] == "tool:" + id) return items[i];
            return null;
        }

        public void OpenDoors()
        {
            if (doors != null) doors.SetOpen(true);
        }

        /// <summary>Liste de ce qui est encore sur les étagères (les objets mangés ont disparu).</summary>
        public List<string> Snapshot()
        {
            var result = new List<string>();
            for (int i = 0; i < items.Count; i++)
                if (items[i] != null && ids[i] != null) result.Add(ids[i]);
            return result;
        }

        /// <summary>Vide les étagères puis remet les objets sauvegardés.</summary>
        public void Restore(List<string> saved)
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i] != null) Destroy(items[i]);
                items[i] = null;
                ids[i] = null;
            }
            if (saved == null) return;
            foreach (var entry in saved)
            {
                if (entry.StartsWith("food:"))
                {
                    var food = ItemCatalog.Food(entry.Substring(5));
                    if (food != null) AddFood(food);
                }
                else if (entry.StartsWith("tool:"))
                {
                    var tool = ItemCatalog.Tools.FirstOrDefault(t => t.id == entry.Substring(5));
                    if (tool != null) AddTool(tool);
                }
            }
        }

        int FindFreeSlot()
        {
            for (int i = 0; i < items.Count; i++)
                if (items[i] == null) return i;   // objet mangé/détruit = emplacement libre
            return -1;
        }
    }

    /// <summary>Fabrique les objets 3D à partir du catalogue.</summary>
    public static class ItemFactory
    {
        public static GameObject SpawnFood(FoodItem food, Transform parent, Vector3 floor)
        {
            var go = FoodModels.Build(food);   // modèle 3D détaillé (bouteille, canette, pizza...)
            go.transform.SetParent(parent, false);
            go.transform.localPosition = floor + Vector3.up * 0.003f;
            go.transform.localRotation = Quaternion.Euler(0f, Random.Range(-20f, 20f), 0f);

            var c = go.AddComponent<Consumable>();
            c.displayName = food.name;
            c.verb = food.verb;
            c.hunger = food.hunger;
            c.thirst = food.thirst;
            c.energy = food.energy;
            return go;
        }

        public static GameObject SpawnTool(StoreItem tool, Transform parent, Vector3 floor)
        {
            var go = ToolModels.Build(tool);   // livre, clé USB, casque... en 3D
            go.transform.SetParent(parent, false);
            go.transform.localPosition = floor + Vector3.up * 0.004f;
            // le livre est posé en travers pour tenir dans la case
            go.transform.localRotation = Quaternion.Euler(0f, tool.id == "livre" ? 90f : Random.Range(-10f, 10f), 0f);
            return go;
        }
    }
}
