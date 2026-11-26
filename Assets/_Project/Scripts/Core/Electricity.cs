using UnityEngine;
using PatchRoom.Computer;
using PatchRoom.Interaction;

namespace PatchRoom.Core
{
    /// <summary>
    /// Le compteur électrique du logement. Il additionne ce que consomment les lumières allumées,
    /// le PC (s'il est allumé) et le frigo (toujours branché), selon l'heure du jeu.
    /// La facture est payée chaque mois, en même temps que le loyer.
    /// </summary>
    public class Electricity : MonoBehaviour
    {
        public static Electricity Instance { get; private set; }

        public const float PricePerKwh = 1.2f;   // DH par kWh (ordre de grandeur d'un tarif marocain)
        public const float FridgeWatts = 50f;    // le frigo tourne tout le temps

        [System.NonSerialized] public GameState state;

        /// <summary>Puissance consommée en ce moment (en watts).</summary>
        public float CurrentWatts
        {
            get
            {
                float w = FridgeWatts;
                foreach (var s in PowerSwitch.All) w += s.CurrentWatts;
                if (ComputerTerminal.Current != null) w += ComputerTerminal.Current.CurrentWatts;
                return w;
            }
        }

        /// <summary>Montant de la facture si on la payait maintenant.</summary>
        public int BillSoFar => state != null ? Mathf.RoundToInt(state.kwhThisMonth * PricePerKwh) : 0;

        void Awake() => Instance = this;

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Update()
        {
            if (state == null || DayCycle.Instance == null) return;
            // heures de jeu écoulées pendant cette image
            float hours = Time.deltaTime * DayCycle.Instance.minutesPerSecond / 60f;
            state.kwhThisMonth += CurrentWatts / 1000f * hours;
        }

        /// <summary>Temps passé sans être compté (nuit, sieste) : le frigo et ce qui est resté allumé consomment aussi.</summary>
        public void AddHours(float hours)
        {
            if (state != null && hours > 0f) state.kwhThisMonth += CurrentWatts / 1000f * hours;
        }
    }
}
