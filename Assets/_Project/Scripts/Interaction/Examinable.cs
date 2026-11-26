namespace PatchRoom.Interaction
{
    /// <summary>
    /// Un objet qu'on peut regarder de près (outils dans l'armoire, etc.).
    /// Plus tard, certains serviront dans les missions.
    /// </summary>
    public class Examinable : Interactable
    {
        public string title = "Objet";
        public string description = "";

        public override string Prompt => Core.Loc.Raw("Regarder : ") + Core.Loc.Raw(title);

        public override void Interact(PlayerInteraction player)
        {
            player.ShowMessage(Core.Loc.Raw(title).ToUpperInvariant() + " - " + Core.Loc.Raw(description), 7f);
        }
    }
}
