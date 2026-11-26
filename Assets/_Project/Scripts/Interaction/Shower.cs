namespace PatchRoom.Interaction
{
    /// <summary>La douche : remet l'hygiène à 100 %.</summary>
    public class Shower : Interactable
    {
        public override string Prompt => Core.Loc.Raw("Prendre une douche");

        public override void Interact(PlayerInteraction player)
        {
            if (player.Needs.hygiene > 90f)
            {
                player.ShowMessage("Tu es déjà tout propre.");
                return;
            }
            player.TakeShower();
        }
    }
}
