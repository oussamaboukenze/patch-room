using System.Collections.Generic;
using System.Linq;
using PatchRoom.Life;

namespace PatchRoom.Interaction
{
    /// <summary>
    /// Le carton du livreur, posé devant la porte.
    /// [E] = ranger les courses dans le frigo.
    /// </summary>
    public class DeliveryBox : Interactable
    {
        [System.NonSerialized] public List<FoodItem> items = new List<FoodItem>();
        public ShelfStorage fridge;

        public override string Prompt => Core.Loc.R("Ranger la commande dans le frigo ({0} article(s))", items.Count);

        public override void Interact(PlayerInteraction player)
        {
            var leftover = new List<FoodItem>();
            foreach (var item in items)
                if (!fridge.AddFood(item)) leftover.Add(item);

            int stored = items.Count - leftover.Count;
            items = leftover;

            if (items.Count == 0)
            {
                player.ShowMessage(Core.Loc.R("{0} article(s) rangé(s) dans le frigo.", stored));
                Destroy(gameObject);
            }
            else
            {
                player.ShowMessage(Core.Loc.R("Frigo plein ! {0} rangé(s), il reste : {1}. Mange quelque chose d'abord.",
                                   stored, string.Join(", ", items.Select(i => Core.Loc.Raw(i.shortName)))));
            }
        }
    }
}
