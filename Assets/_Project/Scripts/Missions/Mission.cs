using System;
using System.Collections.Generic;
using System.Linq;
using PatchRoom.Terminal;

namespace PatchRoom.Missions
{
    /// <summary>
    /// Une mission en cours de jeu, construite à partir d'un MissionData (JSON).
    /// Contient la machine simulée et sait si les objectifs sont atteints.
    /// </summary>
    public class Mission
    {
        public MissionData Data { get; }
        public VirtualMachine Machine { get; }
        public IReadOnlyList<Objective> Objectives => objectives;
        public bool IsComplete => Archived || objectives.All(o => o.IsDone);

        /// <summary>Mission terminée dans une partie précédente (chargée depuis une sauvegarde).</summary>
        public bool Archived { get; set; }

        readonly List<Objective> objectives = new List<Objective>();

        public string Id => Data.id;
        public string Brief { get; }
        public string Lesson => string.Join("\n", Data.lesson ?? new string[0]);

        public Mission(MissionData data)
        {
            Data = data;
            var m = data.machine;
            Machine = new VirtualMachine(m.hostname);

            foreach (var user in m.users ?? new UserData[0])
                Machine.Passwords[user.name] = user.password;
            foreach (var file in m.files ?? new FileData[0])
                Machine.Files[file.name] = string.Join("\n", file.lines);
            foreach (var p in m.permissions ?? new FilePermData[0])
            {
                Machine.Modes[p.file] = p.mode;
                if (!string.IsNullOrEmpty(p.owner)) Machine.Owners[p.file] = p.owner;
            }
            foreach (var p in m.processes ?? new ProcessData[0])
                Machine.Processes.Add(new VmProcess
                {
                    pid = p.pid, user = p.user, cpu = p.cpu, command = p.command,
                    essential = p.essential, respawnCron = p.respawnCron, respawnFile = p.respawnFile
                });
            if (m.cron != null) Machine.Cron.AddRange(m.cron);
            foreach (var p in m.ports ?? new PortData[0])
                Machine.Ports.Add(new VmPort { port = p.port, service = p.service, address = p.address });
            if (m.logins != null) Machine.Logins.AddRange(m.logins);

            foreach (var o in data.objectives)
                objectives.Add(new Objective(o, Machine));

            var t = data.ticket;
            Brief = $"TICKET #{data.id}   De : {t.from}   Priorité : {t.priority}\n" +
                    string.Join("\n", t.body) + "\n\n" +
                    string.Join("\n", data.role);
        }

        public bool IsObjectiveDone(string id) =>
            objectives.Any(o => o.Data.id == id && o.IsDone);

        public bool IsProtectedAccount(string user) =>
            Data.machine.users?.Any(u => u.essential && string.Equals(u.name, user, StringComparison.OrdinalIgnoreCase)) == true;

        /// <summary>Messages pédagogiques quand le joueur fait une action (when = ipBlocked, processKilled...).</summary>
        public IEnumerable<string> Warnings(string when, string value)
        {
            if (Data.warnings == null) yield break;
            foreach (var w in Data.warnings)
            {
                if (w.when != when) continue;
                bool match = when == "processKilled"
                    ? value.IndexOf(w.value, StringComparison.OrdinalIgnoreCase) >= 0
                    : string.Equals(w.value, value, StringComparison.OrdinalIgnoreCase);
                if (match)
                    foreach (var line in w.message) yield return line;
            }
        }

        public IEnumerable<string> WarningsForBlockedIp(string ip) => Warnings("ipBlocked", ip);
    }

    public class Objective
    {
        public ObjectiveData Data { get; }
        readonly VirtualMachine machine;
        readonly string initialPassword;

        public Objective(ObjectiveData data, VirtualMachine machine)
        {
            Data = data;
            this.machine = machine;
            if (data.type == "passwordChanged")
                machine.Passwords.TryGetValue(data.user, out initialPassword);
        }

        public string Label => Data.label;

        public bool IsDone
        {
            get
            {
                switch (Data.type)
                {
                    case "passwordChanged":
                        // changé... ou compte supprimé (l'attaquant ne peut plus l'utiliser non plus)
                        return !machine.Passwords.TryGetValue(Data.user, out var pwd) || pwd != initialPassword;
                    case "ipBlocked":
                        return machine.BlockedIps.Contains(Data.ip);
                    case "processKilled":
                        return !machine.IsProcessRunning(Data.process);
                    case "fileDeleted":
                        return !machine.Files.ContainsKey(Data.file);
                    case "cronRemoved":
                        return !machine.Cron.Any(l => l.IndexOf(Data.contains, StringComparison.OrdinalIgnoreCase) >= 0);
                    case "portBlocked":
                        return machine.BlockedPorts.Contains(Data.port);
                    case "portAllowed":
                        return machine.Ports.Any(p => p.port == Data.port) && !machine.BlockedPorts.Contains(Data.port);
                    case "fileMode":
                        return machine.Files.ContainsKey(Data.file) && machine.ModeOf(Data.file) == Data.mode;
                    case "userDeleted":
                        return !machine.UserExists(Data.user);
                    default:
                        throw new InvalidOperationException($"Type d'objectif inconnu : {Data.type}");
                }
            }
        }
    }
}
