using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using PatchRoom.Core;
using PatchRoom.Life;
using PatchRoom.Missions;
using PatchRoom.Terminal;
using UnityEngine;

namespace PatchRoom.EditorTools.Tests
{
    public class PatchRoomTests
    {
        static Mission MakeMission(MissionData data) => new Mission(data);

        [Test]
        public void Grep_HandlesFlagsAndRelativePrefix()
        {
            var data = MissionGenerator.Generate(4); // seed déterministe
            // Force un fichier auth.log simple pour tester grep -i et ./
            data.machine.files = new[]
            {
                new FileData { name = "auth.log", lines = new[] { "Failed password for ali", "Accepted password for ali" } }
            };
            var shell = new TerminalShell(MakeMission(data), showWelcome: false);

            shell.Submit("grep -i failed ./auth.log");

            Assert.IsTrue(shell.Lines.Any(l => l.Contains("Failed password for ali")));
            Assert.IsTrue(shell.Lines.Any(l => l.Contains("1 ligne(s) trouvée(s)")));
        }

        [Test]
        public void Grep_SupportsCountInvertLineNumbersAndPipes()
        {
            var data = MissionGenerator.Generate(4);
            data.machine.files = new[]
            {
                new FileData
                {
                    name = "auth.log",
                    lines = new[]
                    {
                        "Failed password for ali",
                        "Accepted password for root",
                        "Failed password for ali"
                    }
                }
            };
            var shell = new TerminalShell(MakeMission(data), showWelcome: false);

            shell.Submit("grep -c Failed auth.log");
            Assert.IsTrue(shell.Lines.Contains("2"));

            shell.Submit("clear");
            shell.Submit("grep -v Failed auth.log");
            Assert.IsTrue(shell.Lines.Any(l => l.Contains("Accepted password for root")));
            Assert.IsFalse(shell.Lines.Any(l => l.Contains("Failed password")));

            shell.Submit("clear");
            shell.Submit("grep -n Accepted auth.log");
            Assert.IsTrue(shell.Lines.Any(l => l == "2:Accepted password for root"));

            shell.Submit("clear");
            shell.Submit("cat auth.log | grep Failed | wc -l");
            Assert.IsTrue(shell.Lines.Contains("2"));

            shell.Submit("clear");
            shell.Submit("cat auth.log | grep Failed | sort | uniq");
            Assert.AreEqual(1, shell.Lines.Count(l => l == "Failed password for ali"));
        }

        [Test]
        public void ExpertMode_RequireInvestigation_InformsAndVerifiesClearly()
        {
            var data = new MissionData
            {
                id = "t_inv",
                title = "Enquête",
                requireInvestigation = true,
                ticket = new TicketData { from = "client@test.ma", priority = "HAUTE", body = new[] { "help" } },
                role = new[] { "role" },
                machine = new MachineData
                {
                    hostname = "srv-inv",
                    files = new[] { new FileData { name = "inventaire.txt", lines = new[] { "port 5432 ouvert" } } },
                    ports = new[] { new PortData { port = 5432, service = "postgres", address = "0.0.0.0" } }
                },
                objectives = new[]
                {
                    new ObjectiveData { id = "db", label = "Bloquer 5432", type = "portBlocked", port = 5432 }
                },
                steps = new[]
                {
                    new StepData
                    {
                        title = "Lire inventaire",
                        instruction = "Lis inventaire.txt avec cat.",
                        doneWhen = new ConditionData { type = "fileRead", file = "inventaire.txt" }
                    },
                    new StepData
                    {
                        title = "Bloquer",
                        instruction = "Bloque 5432",
                        doneWhen = new ConditionData { type = "objective", objective = "db" }
                    }
                }
            };
            var mission = MakeMission(data);
            var shell = new TerminalShell(mission, showWelcome: false, expert: true);
            bool completed = false;
            shell.MissionCompleted += () => completed = true;

            shell.Submit("ufw deny 5432");
            Assert.IsTrue(mission.IsComplete);
            Assert.IsFalse(completed);
            Assert.IsNull(shell.HeaderDone);
            Assert.IsTrue(shell.Lines.Any(l => l.Contains("[INFO]")));

            shell.Submit("verifier");
            Assert.IsTrue(shell.Lines.Any(l => l.Contains("Lis inventaire.txt")));

            shell.Submit("cat inventaire.txt");
            Assert.IsTrue(completed);
            Assert.AreEqual("MISSION RÉUSSIE", shell.HeaderDone);
        }

        [Test]
        public void Quiz_CanBeResumedAfterSaveSnapshot()
        {
            var data = new MissionData
            {
                id = "t_quiz",
                title = "Quiz",
                ticket = new TicketData { from = "client@test.ma", priority = "HAUTE", body = new[] { "help" } },
                role = new[] { "role" },
                machine = new MachineData
                {
                    hostname = "srv-quiz",
                    ports = new[] { new PortData { port = 23, service = "telnet", address = "0.0.0.0" } }
                },
                objectives = new[]
                {
                    new ObjectiveData { id = "p", label = "Fermer 23", type = "portBlocked", port = 23 }
                },
                quiz = new[]
                {
                    new QuizData { question = "Q1", choices = new[] { "a", "b", "c" }, answer = 0, explanation = "ok" },
                    new QuizData { question = "Q2", choices = new[] { "a", "b", "c" }, answer = 1, explanation = "ok" }
                }
            };

            var shell1 = new TerminalShell(MakeMission(data), showWelcome: false);
            shell1.Submit("ufw deny 23");
            Assert.IsTrue(shell1.QuizActive);
            Assert.AreEqual(0, shell1.QuizIndex);

            shell1.Submit("a");
            Assert.IsTrue(shell1.QuizActive);
            Assert.AreEqual(1, shell1.QuizIndex);
            Assert.AreEqual(1, shell1.QuizCorrect);

            // Simulation d'un rechargement de partie en plein quiz
            var shell2 = new TerminalShell(MakeMission(data), showWelcome: false);
            int finalCorrect = -1, finalTotal = -1;
            shell2.QuizFinished += (c, n) => { finalCorrect = c; finalTotal = n; };
            shell2.ResumeQuiz(shell1.QuizIndex, shell1.QuizCorrect);
            shell2.Submit("b");

            Assert.IsFalse(shell2.QuizActive);
            Assert.AreEqual(2, finalCorrect);
            Assert.AreEqual(2, finalTotal);
        }

        [Test]
        public void LinuxTraining_SupportsPipelinesAndProtectsHome()
        {
            var training = new LinuxTraining(startModule: 2, introDone: true);
            training.Submit("cat auth.log | grep Failed | wc -l");
            Assert.IsTrue(training.Lines.Any(l => int.TryParse(l.Trim(), out int n) && n > 0));

            training.Submit("rm -r /home/stagiaire");
            Assert.IsTrue(training.Lines.Any(l => l.Contains("refusé")));
        }

        [Test]
        public void Localization_CoversCriticalMailsAndArabicNumbers()
        {
            Assert.IsTrue(LocTable.Entries.ContainsKey(MVP0Game.TrainingMailFr));
            Assert.IsTrue(LocTable.Entries.ContainsKey(MVP0Game.WelcomeBodyFr));

            string shaped = ArabicText.Fix("تذكرة #004: 300 DH");
            Assert.IsTrue(shaped.Contains("#004"));
            Assert.IsTrue(shaped.Contains("300 DH"));
        }

        [Test]
        public void AllMissionJsons_AreValidAndConsistent()
        {
            var dir = Path.Combine("Assets", "_Project", "Data", "Resources", "Missions");
            var files = Directory.GetFiles(dir, "*.json");
            Assert.GreaterOrEqual(files.Length, 14);

            foreach (var path in files)
            {
                var data = JsonUtility.FromJson<MissionData>(File.ReadAllText(path));
                Assert.IsNotNull(data, path);
                Assert.IsNotEmpty(data.id, path);
                Assert.IsNotEmpty(data.title, path);
                Assert.IsNotNull(data.machine, path);
                Assert.IsNotEmpty(data.machine.hostname, path);
                Assert.IsNotNull(data.objectives, path);
                Assert.IsNotEmpty(data.objectives, path);

                var objIds = data.objectives.Select(o => o.id).ToHashSet();
                var fileNames = (data.machine.files ?? new FileData[0]).Select(f => f.name).ToHashSet(StringComparer.OrdinalIgnoreCase);
                foreach (var step in data.steps ?? new StepData[0])
                {
                    if (step.doneWhen == null) continue;
                    if (step.doneWhen.type == "objective")
                        Assert.IsTrue(objIds.Contains(step.doneWhen.objective), $"{path}: missing objective {step.doneWhen.objective}");
                    if (step.doneWhen.type == "fileRead" || step.doneWhen.type == "grepFound")
                        Assert.IsTrue(fileNames.Contains(step.doneWhen.file), $"{path}: missing file {step.doneWhen.file}");
                }
            }
        }

        [Test]
        public void HeadAndTail_RespectLineCountFlag()
        {
            var data = MissionGenerator.Generate(5);
            data.machine.files = new[]
            {
                new FileData { name = "nums.txt", lines = Enumerable.Range(1, 20).Select(i => $"line-{i}").ToArray() }
            };
            var shell = new TerminalShell(MakeMission(data), showWelcome: false);

            shell.Submit("head -n 2 nums.txt");
            Assert.IsTrue(shell.Lines.Contains("line-1"));
            Assert.IsTrue(shell.Lines.Contains("line-2"));
            Assert.IsFalse(shell.Lines.Contains("line-3"));

            shell.Submit("clear");
            shell.Submit("tail -n 2 nums.txt");
            Assert.IsTrue(shell.Lines.Contains("line-19"));
            Assert.IsTrue(shell.Lines.Contains("line-20"));
            Assert.IsFalse(shell.Lines.Contains("line-18"));
        }

        [Test]
        public void TabCompletion_CompletesCommandsFilesAndUsers()
        {
            var data = MissionGenerator.Generate(4);
            data.machine.files = new[] { new FileData { name = "auth.log", lines = new[] { "ok" } } };
            data.machine.users = new[]
            {
                new UserData { name = "root", password = "Rt#12345!aB" },
                new UserData { name = "karim", password = "karim2024" }
            };
            var shell = new TerminalShell(MakeMission(data), showWelcome: false);

            Assert.AreEqual("passwd ", shell.Complete("pass"));
            Assert.AreEqual("cat auth.log", shell.Complete("cat au"));
            Assert.AreEqual("passwd karim", shell.Complete("passwd ka"));
        }

        [Test]
        public void Userdel_RemovesFromPasswordsAndEtcPasswd()
        {
            var data = new MissionData
            {
                id = "t1",
                title = "Backdoor",
                ticket = new TicketData { from = "client@test.ma", priority = "HAUTE", body = new[] { "help" } },
                role = new[] { "role" },
                machine = new MachineData
                {
                    hostname = "srv-test",
                    users = new[]
                    {
                        new UserData { name = "root", password = "Rt#12345!aB" },
                        new UserData { name = "ghost", password = "bad" }
                    },
                    files = new[]
                    {
                        new FileData
                        {
                            name = "/etc/passwd",
                            lines = new[] { "root:x:0:0:root:/root:/bin/bash", "ghost:x:0:0::/home/ghost:/bin/bash" }
                        }
                    }
                },
                objectives = new[]
                {
                    new ObjectiveData { id = "bd", label = "suppr", type = "userDeleted", user = "ghost" }
                }
            };
            var mission = MakeMission(data);
            var shell = new TerminalShell(mission, showWelcome: false);

            shell.Submit("userdel ghost");

            Assert.IsTrue(mission.IsComplete);
            Assert.IsFalse(mission.Machine.UserExists("ghost"));
            Assert.IsFalse(mission.Machine.Files["/etc/passwd"].Contains("ghost:"));
        }

        [Test]
        public void PersistentMalware_RespawnsUntilCronOrFileRemoved()
        {
            var data = new MissionData
            {
                id = "t2",
                title = "Miner",
                ticket = new TicketData { from = "client@test.ma", priority = "HAUTE", body = new[] { "help" } },
                role = new[] { "role" },
                machine = new MachineData
                {
                    hostname = "srv-miner",
                    users = new[] { new UserData { name = "root", password = "Rt#12345!aB" } },
                    files = new[] { new FileData { name = "/tmp/.miner", lines = new[] { "bin" } } },
                    cron = new[] { "* * * * * /tmp/.miner" },
                    processes = new[]
                    {
                        new ProcessData
                        {
                            pid = 4242, user = "www-data", cpu = 95f, command = "/tmp/.miner",
                            respawnCron = ".miner", respawnFile = "/tmp/.miner"
                        }
                    }
                },
                objectives = new[]
                {
                    new ObjectiveData { id = "k", label = "kill", type = "processKilled", process = ".miner" },
                    new ObjectiveData { id = "c", label = "cron", type = "cronRemoved", contains = ".miner" },
                    new ObjectiveData { id = "f", label = "file", type = "fileDeleted", file = "/tmp/.miner" }
                }
            };
            var mission = MakeMission(data);
            var shell = new TerminalShell(mission, showWelcome: false);

            shell.Submit("kill 4242");
            Assert.IsFalse(mission.Machine.IsProcessRunning(".miner"));

            // Après 2 commandes supplémentaires, le malware redémarre via cron
            shell.Submit("whoami");
            shell.Submit("hostname");
            Assert.IsTrue(mission.Machine.IsProcessRunning(".miner"));

            // Nettoyage complet : cron + fichier + kill
            int newPid = mission.Machine.Processes.First(p => p.command.Contains(".miner")).pid;
            shell.Submit("crontab -d 1");
            shell.Submit("rm /tmp/.miner");
            shell.Submit($"kill {newPid}");

            Assert.IsTrue(mission.IsComplete);
        }

        [Test]
        public void MissionGenerator_CoversAllArchetypesDeterministically()
        {
            var first = MissionGenerator.Generate(10);
            var repeat = MissionGenerator.Generate(10);

            Assert.AreEqual(first.title, repeat.title);
            Assert.AreEqual(first.machine.hostname, repeat.machine.hostname);

            for (int i = 4; i < 20; i++)
            {
                var d = MissionGenerator.Generate(i);
                Assert.IsNotNull(d.machine);
                Assert.IsNotEmpty(d.objectives);
                Assert.IsNotEmpty(d.steps);
                Assert.AreEqual(3, d.quiz.Length);
            }
        }

        [Test]
        public void GameState_ToolBonusesAndDebitWork()
        {
            var go = new GameObject("TestState");
            try
            {
                var state = go.AddComponent<GameState>();
                state.money = 100;
                state.Debit(250, "Test découvert");
                Assert.AreEqual(-150, state.money);
                Assert.IsFalse(state.TrySpend(10, "Bloqué"));

                state.ownedTools.Add("usb128");
                state.ownedTools.Add("rpi5");
                state.ownedTools.Add("ecran");
                state.ownedTools.Add("casque");
                state.ownedTools.Add("fido2");
                state.ownedTools.Add("livre");

                Assert.AreEqual(1.30f, state.MissionPayMultiplier, 0.001f);
                Assert.AreEqual(0.8f, state.EnergyDrainMultiplier, 0.001f);
                Assert.AreEqual(0.5f, state.PhishingLossMultiplier, 0.001f);
                Assert.AreEqual(10, state.PhishingReportBonusExtra);
                Assert.AreEqual(15, state.QuizBonusExtra);
                Assert.AreEqual(1, state.MissionRepBonus);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void GameState_ToolUpgradeLevelsChangeBonuses()
        {
            var go = new GameObject("TestToolLevels");
            try
            {
                var state = go.AddComponent<GameState>();
                Assert.AreEqual(0, state.UpgradeLevel("usb128"));
                Assert.AreEqual(1f, state.TicketTimeMultiplier, 0.001f);

                // Ancienne sauvegarde : outil présent dans ownedTools seulement -> niveau 1
                state.ownedTools.Add("usb128");
                Assert.AreEqual(1, state.UpgradeLevel("usb128"));

                // Niveaux 2 et 3
                state.upgradeLevels["usb128"] = 3;
                state.upgradeLevels["rpi5"] = 2;
                state.upgradeLevels["ecran"] = 3;
                state.upgradeLevels["casque"] = 3;
                state.upgradeLevels["fido2"] = 2;
                state.upgradeLevels["livre"] = 3;
                Assert.AreEqual(1.57f, state.MissionPayMultiplier, 0.001f);   // 1 + 0,12 + 0,15 + 0,30
                Assert.AreEqual(0.60f, state.EnergyDrainMultiplier, 0.001f);
                Assert.AreEqual(0.35f, state.PhishingLossMultiplier, 0.001f);
                Assert.AreEqual(15, state.PhishingReportBonusExtra);
                Assert.AreEqual(25, state.QuizBonusExtra);
                Assert.AreEqual(3, state.MissionRepBonus);

                // Niveau max : Upgrade refuse ; sinon il monte d'un niveau
                Assert.IsFalse(state.Upgrade("ecran"));
                Assert.IsTrue(state.Upgrade("rpi5"));
                Assert.AreEqual(3, state.UpgradeLevel("rpi5"));

                // Prix : niveau 2 = 1,5 x, niveau 3 = 2,5 x le prix de base
                Assert.AreEqual(1800, Upgrades.Find("ecran").PriceFor(1));
                Assert.AreEqual(3000, Upgrades.Find("ecran").PriceFor(2));
                Assert.AreEqual(0, Upgrades.Find("ecran").PriceFor(3));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void GameState_PcBedFibreSoftwareUpgradesWork()
        {
            var go = new GameObject("TestUpgrades");
            try
            {
                var state = go.AddComponent<GameState>();

                // Phase 2 : PC (0 à 3)
                Assert.AreEqual(1f, state.TicketTimeMultiplier, 0.001f);
                state.upgradeLevels["pc"] = 1;
                Assert.AreEqual(1.10f, state.TicketTimeMultiplier, 0.001f);
                state.upgradeLevels["pc"] = 3;
                Assert.AreEqual(1.30f, state.TicketTimeMultiplier, 0.001f);
                Assert.AreEqual(1500, Upgrades.Find("pc").PriceFor(0));
                Assert.AreEqual(5500, Upgrades.Find("pc").PriceFor(2));

                // Phase 3 : lit
                state.upgradeLevels["lit"] = 1;
                Assert.AreEqual(15f, state.SleepHungerLoss, 0.001f);
                Assert.AreEqual(70f, state.PassOutWakeEnergy, 0.001f);
                Assert.AreEqual(50f, state.NapEnergyGain, 0.001f);
                state.upgradeLevels["lit"] = 3;
                Assert.AreEqual(5f, state.SleepHungerLoss, 0.001f);
                Assert.AreEqual(90f, state.PassOutWakeEnergy, 0.001f);
                Assert.AreEqual(70f, state.NapEnergyGain, 0.001f);

                // Phase 3 : box fibre
                state.upgradeLevels["fibre"] = 1;
                Assert.AreEqual(0.6f, state.InternetOutageChanceMultiplier, 0.001f);
                Assert.AreEqual(0.8f, state.InternetOutageDurationMultiplier, 0.001f);
                state.upgradeLevels["fibre"] = 3;
                Assert.AreEqual(0.2f, state.InternetOutageChanceMultiplier, 0.001f);
                Assert.AreEqual(0.4f, state.InternetOutageDurationMultiplier, 0.001f);

                // Phase 4 : logiciels (achat unique, niveau 1)
                Assert.AreEqual(1f, state.PersonalAttackChanceMultiplier, 0.001f);
                Assert.AreEqual(0f, state.PersonalFixTimeBonus, 0.001f);
                Assert.AreEqual(1f, state.PersonalTheftMultiplier, 0.001f);
                state.upgradeLevels["vpn"] = 1;
                state.upgradeLevels["antivirus"] = 1;
                state.upgradeLevels["sauvegarde"] = 1;
                Assert.AreEqual(0.5f, state.PersonalAttackChanceMultiplier, 0.001f);
                Assert.AreEqual(60f, state.PersonalFixTimeBonus, 0.001f);
                Assert.AreEqual(0.5f, state.PersonalTheftMultiplier, 0.001f);
                Assert.AreEqual(0.75f, state.PhishingLossMultiplier, 0.001f);
                state.upgradeLevels["fido2"] = 1;
                Assert.AreEqual(0.375f, state.PhishingLossMultiplier, 0.001f);   // 0,5 x 0,75
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void Upgrades_ToolPricesMatchStoreAndLevelFormula()
        {
            foreach (var item in ItemCatalog.Tools)
            {
                var def = Upgrades.Find(item.id);
                Assert.IsNotNull(def, "UpgradeDef manquant pour " + item.id);
                Assert.AreEqual(item.price, def.PriceFor(0));
                Assert.AreEqual(Mathf.RoundToInt(item.price * 1.5f), def.PriceFor(1));
                Assert.AreEqual(Mathf.RoundToInt(item.price * 2.5f), def.PriceFor(2));
                Assert.AreEqual(3, def.maxLevel);
                Assert.AreEqual(def.maxLevel + 1, def.effects.Length);
                Assert.AreEqual(def.maxLevel, def.prices.Length);
            }
            Assert.AreEqual(400, Upgrades.Find("vpn").PriceFor(0));
            Assert.AreEqual(300, Upgrades.Find("sauvegarde").PriceFor(0));
        }
    }
}
