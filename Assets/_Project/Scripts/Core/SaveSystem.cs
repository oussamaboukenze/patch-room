using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using PatchRoom.Computer;
using PatchRoom.Life;
using PatchRoom.Player;

namespace PatchRoom.Core
{
    /// <summary>Tout ce qui est écrit dans le fichier de sauvegarde (format JSON).</summary>
    [Serializable]
    public class SaveData
    {
        public int version = 5;
        public string savedAt;

        public int money;
        public int reputation;
        public int rentDays = 7;

        public int day = 1;
        public float dayMinutes = 480f;
        public int homeTier;
        public int pendingHome = -1;
        public List<TicketSave> tickets = new List<TicketSave>();
        public int activeTicket;
        public int nextTicket = 1;
        public List<float> pendingArrivals = new List<float>();   // heures où les prochains clients écriront
        public List<string> transactions = new List<string>();
        public List<string> notes = new List<string>();
        public List<string> ownedTools = new List<string>();
        public List<string> upgradeLevels = new List<string>();   // "ecran:2", "pc:1"...
        public List<string> certsBought = new List<string>(), certs = new List<string>();
        public int lastExamDay;
        public bool trainingRequired, linuxCertified;   // anciennes sauvegardes : false = formation optionnelle
        public int trainingModule;
        public bool trainingIntroDone;

        public int missionIndex;
        public bool missionActive;
        public float missionTimeLeft;
        public bool missionLate;
        public float nextTicketIn;
        public int missionsCompleted;

        public float hunger, thirst, energy, hygiene;
        public Vector3 playerPosition;
        public float playerYaw;

        public List<Email> emails = new List<Email>();
        public List<string> fridge = new List<string>();
        public List<string> wardrobe = new List<string>();

        public bool soundOn = true;
        public bool expertMode;

        public Loan loan;                     // crédit en cours (vide = aucun)
        public bool hasLoan;
        public float kwhThisMonth;
        public bool bookRead;
        public int weekSolved, weekLate, weekExpired, weekPhishGood, weekPhishBad;   // évaluation de la semaine
        public bool outside;                                   // partie sauvegardée dans la rue / au supermarché
        public List<string> basketPaid = new List<string>();   // courses payées pas encore rentrées
        public bool pcOn;
        public List<string> lightsOff = new List<string>();   // interrupteurs éteints (id)
        public List<PhoneMessage> messages = new List<PhoneMessage>();
    }

    /// <summary>
    /// Sauvegarde automatique (chaque minute, après chaque mission et en quittant)
    /// dans un fichier save.json, et chargement au lancement du jeu.
    /// </summary>
    public class SaveSystem : MonoBehaviour
    {
        public float autosaveSeconds = 60f;

        [NonSerialized] public GameState state;
        [NonSerialized] public MissionManager missions;
        [NonSerialized] public NeedsSystem needs;
        [NonSerialized] public FirstPersonController player;
        [NonSerialized] public MailBox mail;
        [NonSerialized] public HomeManager home;
        [NonSerialized] public DayCycle day;
        [NonSerialized] public DeliveryService delivery;
        [NonSerialized] public World.OutsideWorld outside;
        [NonSerialized] public World.Basket basket;

        public static string FilePath => Path.Combine(Application.persistentDataPath, "save.json");
        static string BackupPath => FilePath + ".bak";
        public static bool HasSave => File.Exists(FilePath) || File.Exists(BackupPath);
        public string LastSaveTime { get; private set; } = "jamais";

        float timer;
        bool resetting;
        bool loadedBackup;

        void Update()
        {
            timer += Time.deltaTime;
            if (timer >= autosaveSeconds) Save();
        }

        void OnApplicationQuit()
        {
            if (!resetting) Save();
        }

        public void Save()
        {
            timer = 0f;
            try
            {
                var d = new SaveData
                {
                    savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    money = state.money,
                    reputation = state.reputation,
                    rentDays = state.rentDays,
                    day = day.Day,
                    dayMinutes = day.Minutes,
                    homeTier = (int)home.Tier,
                    pendingHome = home.PendingTier,
                    tickets = missions.SaveTickets(),
                    activeTicket = missions.ActiveNumber,
                    nextTicket = missions.NextNumber,
                    pendingArrivals = new List<float>(missions.Pending),
                    transactions = new List<string>(state.transactions),
                    notes = new List<string>(state.notes),
                    ownedTools = new List<string>(state.ownedTools),
                    upgradeLevels = state.upgradeLevels.Where(kv => kv.Value > 0).Select(kv => kv.Key + ":" + kv.Value).ToList(),
                    certsBought = new List<string>(state.certsBought),
                    certs = new List<string>(state.certs),
                    lastExamDay = state.lastExamDay,
                    trainingRequired = state.trainingRequired,
                    linuxCertified = state.linuxCertified,
                    trainingModule = state.trainingModule,
                    trainingIntroDone = state.trainingIntroDone,
                    missionsCompleted = missions.Completed,
                    hunger = needs.hunger,
                    thirst = needs.thirst,
                    energy = needs.energy,
                    hygiene = needs.hygiene,
                    playerPosition = player.transform.position,
                    playerYaw = player.transform.eulerAngles.y,
                    emails = new List<Email>(mail.Emails),
                    fridge = home.Refs.fridge.Snapshot(),
                    wardrobe = home.Refs.wardrobe.Snapshot(),
                    soundOn = Sfx.Enabled,
                    expertMode = state.expertMode,
                    hasLoan = state.loan != null,
                    loan = state.loan,
                    messages = new List<PhoneMessage>(state.messages),
                    kwhThisMonth = state.kwhThisMonth,
                    bookRead = state.bookRead,
                    weekSolved = state.weekSolved, weekLate = state.weekLate, weekExpired = state.weekExpired,
                    weekPhishGood = state.weekPhishGood, weekPhishBad = state.weekPhishBad,
                    outside = outside != null && outside.IsOutside,
                    basketPaid = basket != null ? basket.Paid.Select(f => f.id).ToList() : new List<string>(),
                    pcOn = Computer.ComputerTerminal.Current != null && Computer.ComputerTerminal.Current.Powered,
                    lightsOff = Interaction.PowerSwitch.All.Where(sw => !sw.IsOn).Select(sw => sw.id).ToList()
                };
                // Courses pas encore rangées : on les met directement dans le frigo
                foreach (var f in delivery.UndeliveredItems()) d.fridge.Add("food:" + f.id);

                string temporaryPath = FilePath + ".tmp";
                File.WriteAllText(temporaryPath, JsonUtility.ToJson(d, true));
                if (File.Exists(FilePath))
                    File.Replace(temporaryPath, FilePath, loadedBackup ? null : BackupPath);
                else
                    File.Move(temporaryPath, FilePath);
                loadedBackup = false;
                LastSaveTime = DateTime.Now.ToString("HH:mm");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[PatchRoom] Sauvegarde impossible : {e.Message}");
            }
        }

        /// <summary>Charge la sauvegarde si elle existe. Renvoie false sinon (nouvelle partie).</summary>
        public bool Load()
        {
            if (!HasSave) return false;
            var d = ReadSave(FilePath);
            loadedBackup = d == null;
            if (loadedBackup) d = ReadSave(BackupPath);
            if (d == null) return false;

            return ApplySave(d);
        }

        static SaveData ReadSave(string path)
        {
            if (!File.Exists(path)) return null;
            try
            {
                var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
                return data != null && !string.IsNullOrEmpty(data.savedAt) ? data : null;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[PatchRoom] Sauvegarde illisible ({Path.GetFileName(path)}) : {e.Message}");
                return null;
            }
        }

        bool ApplySave(SaveData d)
        {
            state.money = d.money;
            state.reputation = d.reputation;
            state.expertMode = d.expertMode;
            state.loan = d.hasLoan && d.loan != null && d.loan.remaining > 0 ? d.loan : null;
            state.messages.Clear();
            if (d.messages != null) state.messages.AddRange(d.messages);
            state.kwhThisMonth = d.kwhThisMonth;
            state.bookRead = d.bookRead;
            state.weekSolved = d.weekSolved; state.weekLate = d.weekLate; state.weekExpired = d.weekExpired;
            state.weekPhishGood = d.weekPhishGood; state.weekPhishBad = d.weekPhishBad;
            if (basket != null && d.basketPaid != null)
                foreach (var id in d.basketPaid)
                {
                    var f = ItemCatalog.Food(id);
                    if (f != null) basket.Paid.Add(f);
                }
            // anciennes sauvegardes : loyer hebdomadaire -> le prochain loyer devient mensuel
            if (state.rentDays > GameState.MonthDays) state.rentDays = GameState.MonthDays;
            state.rentDays = d.version >= 2 ? Mathf.Max(1, d.rentDays) : 7;
            Replace(state.transactions, d.transactions);
            Replace(state.notes, d.notes);
            Replace(state.ownedTools, d.ownedTools);
            // Niveaux des outils et améliorations (anciennes sauvegardes : liste vide, outils = niveau 1)
            state.upgradeLevels.Clear();
            if (d.upgradeLevels != null)
                foreach (var entry in d.upgradeLevels)
                {
                    int sep = entry.LastIndexOf(':');
                    int lvl;
                    if (sep > 0 && int.TryParse(entry.Substring(sep + 1), out lvl) && lvl > 0)
                        state.upgradeLevels[entry.Substring(0, sep)] = lvl;
                }
            Replace(state.certsBought, d.certsBought);
            Replace(state.certs, d.certs);
            state.lastExamDay = d.lastExamDay;
            // Les parties v0.7 qui ont déjà reçu un client gardent l'accès au Terminal.
            state.trainingRequired = d.trainingRequired && !(d.version == 3 && d.nextTicket > 1);
            state.linuxCertified = d.linuxCertified;
            state.trainingModule = d.trainingModule;
            state.trainingIntroDone = d.trainingIntroDone;

            // Le logement d'abord (le frigo, l'armoire et la position du joueur en dépendent)
            var tier = d.version >= 2 ? (HomeTier)Mathf.Clamp(d.homeTier, 0, 2) : HomeTier.Studio;
            if (tier != home.Tier) home.Build(tier, stockFridge: false);
            home.PendingTier = d.version >= 2 ? d.pendingHome : -1;
            if (d.version >= 2)
            {
                day.Day = Mathf.Max(1, d.day);
                day.Minutes = d.dayMinutes;
            }

            needs.hunger = d.hunger;
            needs.thirst = d.thirst;
            needs.energy = d.energy;
            needs.hygiene = d.hygiene;

            var controller = player.GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;
            player.transform.SetPositionAndRotation(d.playerPosition, Quaternion.Euler(0f, d.playerYaw, 0f));
            if (controller != null) controller.enabled = true;
            // Sauvegardé dans la rue : on remet la lumière du dehors (sinon : on était chez soi)
            if (outside != null && d.outside) outside.RestoreOutside();

            mail.Restore(d.emails);
            home.Refs.fridge.Restore(d.fridge);
            home.Refs.wardrobe.Restore(d.wardrobe);

            // Lumières et PC comme on les avait laissés
            foreach (var sw in Interaction.PowerSwitch.All.ToList())
                sw.Set(d.lightsOff == null || !d.lightsOff.Contains(sw.id));
            if (home.Refs.computer != null) home.Refs.computer.SetPower(d.pcOn, instant: true);
            Sfx.SetEnabled(d.soundOn);

            if (d.version >= 2)
            {
                missions.Restore(d.tickets, d.activeTicket, d.nextTicket, d.missionsCompleted, d.pendingArrivals);
            }
            else
            {
                // Ancienne sauvegarde (missions une par une) : on reprend au ticket suivant, avec des tickets du jour
                missions.Restore(null, 0, d.missionIndex + (d.missionActive ? 1 : 2), d.missionsCompleted);
                missions.StartDay(day.Day);
            }
            LastSaveTime = d.savedAt;
            return true;
        }

        /// <summary>Efface la sauvegarde et recommence le jeu depuis le début.</summary>
        public void NewGame()
        {
            resetting = true;
            File.Delete(FilePath);
            File.Delete(BackupPath);
            File.Delete(FilePath + ".tmp");
            new GameObject("Restarter").AddComponent<Restarter>().Begin(transform.root.gameObject);
        }

        /// <summary>Détruit le jeu actuel puis le reconstruit à la frame suivante.</summary>
        class Restarter : MonoBehaviour
        {
            public void Begin(GameObject oldGame)
            {
                Destroy(oldGame);
                StartCoroutine(Respawn());
            }

            System.Collections.IEnumerator Respawn()
            {
                yield return null;
                new GameObject("PatchRoom_MVP0").AddComponent<MVP0Game>();
                Destroy(gameObject);
            }
        }

        static void Replace(List<string> target, List<string> source)
        {
            target.Clear();
            if (source != null) target.AddRange(source);
        }
    }
}
