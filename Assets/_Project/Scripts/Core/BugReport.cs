using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using PatchRoom.Interaction;
using PatchRoom.Life;

namespace PatchRoom.Core
{
    /// <summary>
    /// Touche F2 = rapport de bug : une capture d'écran + l'état du jeu (heure, argent, tickets, besoins, derniers messages)
    /// dans le dossier "BugReports", à côté du jeu. Le développeur peut le lire sans toucher à ton PC.
    /// </summary>
    public class BugReport : MonoBehaviour
    {
        [NonSerialized] public GameState state;
        [NonSerialized] public MissionManager missions;
        [NonSerialized] public NeedsSystem needs;
        [NonSerialized] public PlayerInteraction interaction;
        [NonSerialized] public HomeManager home;

        // Les 60 derniers messages du jeu (erreurs comprises)
        static readonly Queue<string> recent = new Queue<string>();
        static bool hooked;

        public static string Folder
        {
            get
            {
                // Jeu exporté : à côté de PatchRoom.exe. Dans Unity : dans le dossier Builds du projet.
                string root = Path.GetDirectoryName(Application.dataPath) ?? ".";
                return Application.isEditor ? Path.Combine(root, "Builds", "BugReports") : Path.Combine(root, "BugReports");
            }
        }

        void Awake()
        {
            if (hooked) return;
            hooked = true;
            Application.logMessageReceived += (msg, stack, type) =>
            {
                string line = $"{DateTime.Now:HH:mm:ss} [{type}] {msg}";
                if (type == LogType.Exception || type == LogType.Error) line += "\n" + stack;
                lock (recent)
                {
                    recent.Enqueue(line);
                    while (recent.Count > 60) recent.Dequeue();
                }
            };
        }

        void Update()
        {
            var k = Keyboard.current;
            if (k == null || !k.f2Key.wasPressedThisFrame) return;
            try { Write(); }
            catch (Exception e) { Debug.LogWarning("Rapport de bug impossible : " + e.Message); }
        }

        void Write()
        {
            Directory.CreateDirectory(Folder);
            string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string baseName = Path.Combine(Folder, "bug_" + stamp);
            ScreenCapture.CaptureScreenshot(baseName + ".png");

            var sb = new StringBuilder();
            var day = DayCycle.Instance;
            sb.AppendLine($"RAPPORT DE BUG - {DateTime.Now}  (version {Application.version}, {Screen.width}x{Screen.height}, langue {Loc.Current})");
            if (day != null) sb.AppendLine($"Jeu : jour {day.Day}, {day.Clock}, vitesse {day.minutesPerSecond} min/s");
            if (state != null)
            {
                sb.AppendLine($"Argent {state.money} DH, réputation {state.reputation}, logement {state.homeName}, loyer dans {state.rentDays} j, " +
                              $"électricité {state.kwhThisMonth:0.0} kWh, crédit {(state.loan != null ? state.loan.remaining + " DH" : "aucun")}");
                sb.AppendLine("Outils : " + string.Join(", ", state.ownedTools));
            }
            if (needs != null) sb.AppendLine($"Besoins : faim {needs.hunger:0} soif {needs.thirst:0} énergie {needs.energy:0} hygiène {needs.hygiene:0}");
            if (interaction != null)
                sb.AppendLine($"Joueur : position {interaction.transform.position}, au PC {interaction.InComputer}, occupé {interaction.Busy}, " +
                              $"pause {PauseMenu.IsPaused}, panneau {PlayerOverlays.ModalOpen}, curseur {Cursor.lockState}");
            var pc = Computer.ComputerTerminal.Current;
            sb.AppendLine($"PC : {(pc == null ? "absent" : pc.Powered ? (pc.Ready ? "allumé" : "démarre") : "éteint")}, " +
                          $"lumières éteintes : {string.Join(", ", PowerSwitch.All.Where(s => !s.IsOn).Select(s => s.id))}");
            if (missions != null)
            {
                sb.AppendLine($"Ticket actif : {missions.ActiveNumber}, prochain n° {missions.NextNumber}, " +
                              $"clients à venir : {string.Join(", ", missions.Pending.Select(DayCycle.Format))}");
                foreach (var t in missions.Today)
                    sb.AppendLine($"  #{t.number:000} {t.pay} DH avant {DayCycle.Format(t.deadline)} - fait {t.done} payé {t.paid} " +
                                  $"à encaisser {t.ToCash} retard {t.late} annulé {t.expired}");
            }
            if (home?.Refs?.fridge != null) sb.AppendLine("Frigo : " + string.Join(", ", home.Refs.fridge.Snapshot()));
            if (home?.Refs?.wardrobe != null) sb.AppendLine("Armoire : " + string.Join(", ", home.Refs.wardrobe.Snapshot()));
            sb.AppendLine();
            sb.AppendLine("DERNIERS MESSAGES DU JEU :");
            lock (recent) foreach (var line in recent) sb.AppendLine(line);

            File.WriteAllText(baseName + ".txt", sb.ToString());
            interaction?.ShowMessage(Loc.R("Rapport de bug enregistré (capture + état du jeu) : {0}", Folder), 6f);
            Sfx.Play("click", 0.8f);
        }
    }
}
