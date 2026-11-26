namespace PatchRoom.Interaction
{
    /// <summary>
    /// Le lit : après la journée de travail (à partir de 18h), on dort jusqu'au lendemain matin (nouveau jour).
    /// Avant 18h, on peut faire une sieste de 2 heures quand on veut (sauf si on est en pleine forme).
    /// </summary>
    public class Bed : Interactable
    {
        public const float NightFromHour = 18f;

        public override string Prompt
        {
            get
            {
                var day = Core.DayCycle.Instance;
                if (day != null && CanSleepNight(day)) return Core.Loc.Raw("Dormir jusqu'à demain");
                return Core.Loc.Raw("Faire une sieste (2 h)");
            }
        }

        static bool CanSleepNight(Core.DayCycle day) => day.Minutes >= NightFromHour * 60f;

        public override void Interact(PlayerInteraction player)
        {
            var day = Core.DayCycle.Instance;
            if (day != null && CanSleepNight(day))
            {
                player.SleepNight();
                return;
            }
            if (player.Needs.energy >= 95f)
            {
                player.ShowMessage("Tu es en pleine forme, pas besoin de sieste. Dodo pour la nuit à partir de 18:00.");
                return;
            }
            player.Nap();
        }
    }
}
