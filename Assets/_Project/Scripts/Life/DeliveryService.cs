using System.Collections.Generic;
using UnityEngine;
using PatchRoom.Interaction;

namespace PatchRoom.Life
{
    /// <summary>
    /// Livraison des commandes du Market (téléphone) : après un délai,
    /// un carton apparaît devant la porte du studio.
    /// </summary>
    public class DeliveryService : MonoBehaviour
    {
        public float deliverySeconds = 30f;
        public Transform dropPoint;      // devant la porte
        public ShelfStorage fridge;
        [System.NonSerialized] public PlayerInteraction player;
        [System.NonSerialized] public Core.GameState state;

        class PendingOrder
        {
            public List<FoodItem> items;
            public float arrival;
        }

        readonly List<PendingOrder> pending = new List<PendingOrder>();

        public int PendingCount => pending.Count;

        public float SecondsUntilNext
        {
            get
            {
                float best = float.MaxValue;
                foreach (var o in pending) best = Mathf.Min(best, o.arrival - Time.time);
                return pending.Count == 0 ? 0f : Mathf.Max(0f, best);
            }
        }

        /// <summary>Tout ce qui a été commandé mais pas encore rangé (pour la sauvegarde).</summary>
        public List<FoodItem> UndeliveredItems()
        {
            var all = new List<FoodItem>();
            foreach (var o in pending) all.AddRange(o.items);
            foreach (var box in FindObjectsByType<DeliveryBox>())
                if (box.items != null) all.AddRange(box.items);
            return all;
        }

        public void Order(List<FoodItem> items)
        {
            pending.Add(new PendingOrder { items = new List<FoodItem>(items), arrival = Time.time + deliverySeconds });
        }

        void Update()
        {
            for (int i = pending.Count - 1; i >= 0; i--)
            {
                if (Time.time < pending[i].arrival) continue;
                Deliver(pending[i]);
                pending.RemoveAt(i);
            }
        }

        void Deliver(PendingOrder order)
        {
            DropAtDoor(order.items, true);
        }

        /// <summary>
        /// Pose un carton (livraison) ou un sac (courses du supermarché) près de la porte, côté intérieur.
        /// [E] dessus = tout ranger dans le frigo.
        /// </summary>
        public void DropAtDoor(List<FoodItem> items, bool isDelivery)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = "DeliveryBox";
            box.transform.SetParent(dropPoint, false);
            box.transform.localPosition = new Vector3(Random.Range(-0.2f, 0.2f), 0.15f, Random.Range(-0.1f, 0.1f));
            box.transform.localScale = new Vector3(0.45f, 0.3f, 0.35f);
            box.GetComponent<Renderer>().sharedMaterial = Core.Materials.Lit(new Color(0.72f, 0.55f, 0.35f));

            var delivery = box.AddComponent<DeliveryBox>();
            delivery.items = items;
            delivery.fridge = fridge;
            if (!isDelivery)
            {
                // sac de courses : plus petit, blanc
                box.name = "ShoppingBag";
                box.transform.localScale = new Vector3(0.35f, 0.4f, 0.22f);
                box.transform.localPosition = new Vector3(Random.Range(-0.2f, 0.2f), 0.2f, Random.Range(-0.1f, 0.1f));
                box.GetComponent<Renderer>().sharedMaterial = Core.Materials.Lit(new Color(0.95f, 0.95f, 0.92f), 0.3f);
                return;
            }

            Core.Sfx.Play("doorbell", 0.8f);
            if (player != null)
                player.ShowMessage("Ding dong ! Ta commande est arrivée devant la porte.", 6f);
            state?.Sms("Market", Core.Loc.Raw("Ta commande est arrivée devant la porte. Pense à la ranger dans le frigo !"));
        }
    }
}
