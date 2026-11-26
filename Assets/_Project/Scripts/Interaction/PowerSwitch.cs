using System.Collections.Generic;
using UnityEngine;

namespace PatchRoom.Interaction
{
    /// <summary>
    /// Un interrupteur (ou une lampe) : [E] = allumer / éteindre.
    /// Il commande une ou plusieurs lumières et consomme de l'électricité quand il est allumé.
    /// </summary>
    public class PowerSwitch : Interactable
    {
        /// <summary>Tous les interrupteurs du logement (pour le compteur électrique et la sauvegarde).</summary>
        public static readonly List<PowerSwitch> All = new List<PowerSwitch>();

        public string id;                 // nom unique dans le logement (sauvegarde)
        public string label = "la lumière";
        public float watts = 40f;         // consommation quand c'est allumé
        public Light[] lights = new Light[0];
        public Renderer[] glows = new Renderer[0];   // objets qui brillent (plafonnier, ampoule)
        public Material onMaterial, offMaterial;
        public Transform rocker;          // la petite touche de l'interrupteur (bouge quand on appuie)

        public bool IsOn { get; private set; } = true;
        public float CurrentWatts => IsOn ? watts : 0f;

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        public override string Prompt => Core.Loc.Raw(IsOn ? "Éteindre " : "Allumer ") + Core.Loc.Raw(label);

        bool wasOnBeforeCut;

        /// <summary>Coupure de courant : tout s'éteint (on se souvient de ce qui était allumé).</summary>
        public void ForceOff()
        {
            wasOnBeforeCut = IsOn;
            Set(false);
        }

        /// <summary>Le courant revient : ce qui était allumé se rallume.</summary>
        public void RestoreAfterCut()
        {
            if (wasOnBeforeCut) Set(true);
            wasOnBeforeCut = false;
        }

        public override void Interact(PlayerInteraction player)
        {
            if (Core.Outage.PowerCut && !IsOn)
            {
                player.ShowMessage("Coupure de courant : rien ne s'allume pour l'instant.", 3f);
                return;
            }
            Set(!IsOn);
            Core.Sfx.Play("click", 0.6f);
        }

        public void Set(bool on)
        {
            IsOn = on;
            foreach (var l in lights) if (l != null) l.enabled = on;
            foreach (var g in glows)
                if (g != null && onMaterial != null && offMaterial != null) g.sharedMaterial = on ? onMaterial : offMaterial;
            if (rocker != null) rocker.localRotation = Quaternion.Euler(on ? -12f : 12f, 0f, 0f);
        }
    }

    /// <summary>Le bouton d'alimentation sur la tour du PC : [E] = allumer / éteindre le PC.</summary>
    public class PcPowerButton : Interactable
    {
        public Computer.ComputerTerminal computer;

        public override string Prompt => Core.Loc.Raw(computer != null && computer.Powered ? "Éteindre le PC" : "Allumer le PC");

        public override void Interact(PlayerInteraction player)
        {
            if (computer == null) return;
            if (computer.Powered)
            {
                computer.SetPower(false);
                player.ShowMessage("PC éteint. Il ne consomme plus d'électricité.");
            }
            else if (Core.Outage.PowerCut)
            {
                player.ShowMessage("Coupure de courant : le PC ne peut pas s'allumer.", 3f);
                return;
            }
            else
            {
                computer.SetPower(true);
                player.ShowMessage("Le PC démarre...");
            }
            Core.Sfx.Play("click", 0.7f);
        }
    }
}
