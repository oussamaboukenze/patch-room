namespace PatchRoom.Interaction
{
    /// <summary>
    /// Quelque chose qu'on mange ou qu'on boit. Remonte la faim, la soif ou l'énergie.
    /// infinite = true pour le robinet ou la machine à café (ne disparaît pas).
    /// </summary>
    public class Consumable : Interactable
    {
        public string displayName = "une pomme";
        public string verb = "Manger";
        public float hunger;
        public float thirst;
        public float energy;
        public bool infinite;

        public override string Prompt => Core.Loc.Raw(verb) + " " + Core.Loc.Raw(displayName);

        public override void Interact(PlayerInteraction player)
        {
            var needs = player.Needs;
            if (!needs.WouldBenefit(hunger, thirst, energy))
            {
                player.ShowMessage("Tu n'en as pas besoin pour l'instant.");
                return;
            }

            needs.Apply(hunger, thirst, energy);
            Core.Sfx.Play(verb == "Boire" ? "drink" : "eat", 0.7f);
            player.ShowMessage(Core.Loc.R("Tu as pris {0}.", Core.Loc.Raw(displayName)) + "  " + Effects());

            if (!infinite) Destroy(gameObject);
        }

        string Effects()
        {
            string s = "";
            if (hunger != 0) s += Core.Loc.Raw("Faim") + $" {(hunger > 0 ? "+" : "")}{hunger:0}   ";
            if (thirst != 0) s += Core.Loc.Raw("Soif") + $" {(thirst > 0 ? "+" : "")}{thirst:0}   ";
            if (energy != 0) s += Core.Loc.Raw("Énergie") + $" {(energy > 0 ? "+" : "")}{energy:0}";
            return s.Trim();
        }
    }
}
