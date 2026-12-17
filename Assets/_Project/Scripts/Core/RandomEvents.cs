using System;
using UnityEngine;
using PatchRoom.Computer;
using PatchRoom.Interaction;

namespace PatchRoom.Core
{
    /// <summary>Ce qui est en panne en ce moment (lu par les lumières, le PC, le Terminal, les emails).</summary>
    public static class Outage
    {
        public static bool PowerCut;
        public static bool InternetDown;
        /// <summary>Le joueur a activé le partage de connexion du téléphone (internet revient, mais ça coûte).</summary>
        public static bool Hotspot;

        public static bool NoInternet => InternetDown && !Hotspot;
    }

    /// <summary>
    /// Les imprévus de la journée de travail : coupure de courant, panne d'internet, ou attaque contre ton propre PC.
    /// Au plus un imprévu par jour (pas les 2 premiers jours), entre 9:00 et 17:00.
    /// </summary>
    public class RandomEvents : MonoBehaviour
    {
        public static RandomEvents Instance { get; private set; }

        [NonSerialized] public GameState state;
        [NonSerialized] public MissionManager missions;
        [NonSerialized] public DayCycle day;
        [NonSerialized] public PlayerInteraction interaction;

        public const int HotspotPrice = 20;   // forfait internet mobile

        enum Kind { None, PowerCut, InternetDown, Attack }

        int plannedDay = -1;
        Kind planned = Kind.None;
        float plannedAt, endsAt = -1f;
        Kind running = Kind.None;
        readonly System.Random rng = new System.Random();

        /// <summary>Texte pour le téléphone / le PC : ce qui ne marche pas en ce moment.</summary>
        public string StatusText =>
            Outage.PowerCut ? Loc.R("Coupure de courant jusqu'à environ {0}", DayCycle.Format(endsAt)) :
            Outage.InternetDown ? Loc.R("Pas d'internet jusqu'à environ {0}", DayCycle.Format(endsAt)) : "";

        void Awake() => Instance = this;

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            Outage.PowerCut = Outage.InternetDown = Outage.Hotspot = false;
        }

        void Update()
        {
            if (day == null || state == null) return;
            if (day.Day != plannedDay) Plan(day.Day);

            float now = day.Minutes;
            if (running == Kind.None && planned != Kind.None && now >= plannedAt && now < plannedAt + 60f)
            {
                Begin(planned);
                planned = Kind.None;
            }
            if (running != Kind.None && endsAt >= 0f && now >= endsAt) Stop();
        }

        /// <summary>Chaque jour : 40 % de chances d'avoir un imprévu (pas les 2 premiers jours).</summary>
        void Plan(int d)
        {
            if (running != Kind.None) Stop();   // nouvelle journée : tout revient
            plannedDay = d;
            planned = Kind.None;
            if (d <= 2 || !state.CanWork || rng.NextDouble() > 0.4) return;   // pas d'imprévu pendant la formation
            double r = rng.NextDouble();
            Kind kind = r < 0.35 ? Kind.PowerCut : r < 0.7 ? Kind.InternetDown : Kind.Attack;
            // Box fibre : la panne d'internet est parfois évitée
            if (kind == Kind.InternetDown && rng.NextDouble() > state.InternetOutageChanceMultiplier) kind = Kind.None;
            // VPN : l'attaque contre ton PC devient plus rare
            if (kind == Kind.Attack && rng.NextDouble() > state.PersonalAttackChanceMultiplier) kind = Kind.None;
            planned = kind;
            if (planned == Kind.None) return;
            plannedAt = Mathf.Lerp(9f * 60f, 17f * 60f, (float)rng.NextDouble());
            Debug.Log($"[PatchRoom] Imprévu prévu jour {d} : {planned} à {DayCycle.Format(plannedAt)}");
        }

        void Begin(Kind k)
        {
            running = k;
            float duration;
            switch (k)
            {
                case Kind.PowerCut:
                    duration = 40f + rng.Next(50);
                    endsAt = day.Minutes + duration;
                    Outage.PowerCut = true;
                    // le PC s'éteint d'un coup (et on se lève s'il était utilisé), les lumières aussi
                    if (interaction != null && interaction.InComputer) interaction.ShutdownComputer();
                    else ComputerTerminal.Current?.SetPower(false, true);
                    foreach (var s in PowerSwitch.All) s.ForceOff();
                    missions?.ExtendDeadlines(duration + 30f);
                    Sfx.Play("error", 0.7f);
                    interaction?.ShowMessage(Loc.R("Coupure de courant ! Tout s'éteint. Retour prévu vers {0}. Les clients sont prévenus : heures limites repoussées.", DayCycle.Format(endsAt)), 7f);
                    state.Sms(Loc.Raw("Électricité"), Loc.R("Coupure de courant dans ton quartier (travaux). Retour prévu vers {0}.", DayCycle.Format(endsAt)));
                    break;

                case Kind.InternetDown:
                    // Box fibre : les pannes sont plus courtes
                    duration = Mathf.Max(10f, (30f + rng.Next(60)) * state.InternetOutageDurationMultiplier);
                    endsAt = day.Minutes + duration;
                    Outage.InternetDown = true;
                    Outage.Hotspot = false;
                    Sfx.Play("error", 0.6f);
                    interaction?.ShowMessage(Loc.R("Plus d'internet ! Le Terminal ne peut plus se connecter aux clients. Retour vers {0} (ou partage de connexion du téléphone : {1} DH).", DayCycle.Format(endsAt), HotspotPrice), 7f);
                    state.Sms(Loc.Raw("Fournisseur internet"), Loc.R("Panne sur ta ligne. Rétablissement estimé vers {0}. Nous nous excusons.", DayCycle.Format(endsAt)));
                    break;

                case Kind.Attack:
                    endsAt = -1f;
                    var t = missions?.InjectPersonal(rng.Next(2), 120f);
                    running = Kind.None;   // c'est un ticket : il se gère tout seul
                    if (t != null)
                    {
                        Sfx.Play("error", 0.8f);
                        interaction?.ShowMessage(Loc.R("ALERTE : TON PC est attaqué ! Règle-le avant {0}, sinon le pirate pourrait vider ton compte.", DayCycle.Format(t.deadline)), 8f);
                        state.Sms(Loc.Raw("Antivirus"), Loc.R("Menace détectée sur ton PC ! Ouvre Mail sur le PC. À régler avant {0}.", DayCycle.Format(t.deadline)));
                    }
                    break;
            }
        }

        void Stop()
        {
            switch (running)
            {
                case Kind.PowerCut:
                    Outage.PowerCut = false;
                    foreach (var s in PowerSwitch.All) s.RestoreAfterCut();
                    interaction?.ShowMessage("Le courant est revenu. Rallume le PC si tu en as besoin.", 5f);
                    state.Sms(Loc.Raw("Électricité"), Loc.Raw("Le courant est rétabli. Merci de votre patience."));
                    break;
                case Kind.InternetDown:
                    Outage.InternetDown = false;
                    Outage.Hotspot = false;
                    interaction?.ShowMessage("Internet est revenu !", 4f);
                    break;
            }
            running = Kind.None;
            endsAt = -1f;
        }

        /// <summary>Partage de connexion du téléphone pendant une panne d'internet (forfait mobile payant).</summary>
        public bool UseHotspot()
        {
            if (!Outage.InternetDown || Outage.Hotspot) return false;
            if (!state.TrySpend(HotspotPrice, Loc.Raw("Forfait internet mobile (partage de connexion)"))) return false;
            Outage.Hotspot = true;
            Sfx.Play("success", 0.5f);
            return true;
        }
    }
}
