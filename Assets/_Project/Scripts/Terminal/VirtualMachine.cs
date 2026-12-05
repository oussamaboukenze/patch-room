using System;
using System.Collections.Generic;
using System.Linq;

namespace PatchRoom.Terminal
{
    /// <summary>Un programme qui tourne sur la machine (affiché par ps).</summary>
    [Serializable]
    public class VmProcess
    {
        public int pid;
        public string user;
        public float cpu;
        public string command;
        public bool essential;
        public string respawnCron;
        public string respawnFile;
    }

    /// <summary>Un port réseau ouvert (affiché par netstat).</summary>
    public class VmPort
    {
        public int port;
        public string service;
        public string address;
    }

    [Serializable]
    public class VmSave
    {
        [Serializable]
        public struct Entry
        {
            public string key, value;
        }

        public Entry[] files, modes, owners, passwords;
        public string[] blockedIps, cron;
        public int[] blockedPorts;
        public VmProcess[] processes, killedProcesses;
        public int nextPid, commandsSinceKill;
    }

    /// <summary>
    /// Machine cible simulée. Ce n'est pas un vrai OS : juste des données
    /// (fichiers, utilisateurs, processus, firewall...) que le terminal lit et modifie.
    /// Le jeu vérifie l'état de ces données pour valider une mission.
    /// </summary>
    public class VirtualMachine
    {
        public string Hostname { get; }
        public string CurrentUser { get; } = "root";

        // nom du fichier -> contenu (majuscules/minuscules ignorées : AUTH.LOG = auth.log)
        public readonly Dictionary<string, string> Files =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // nom du fichier -> droits ("644") et propriétaire
        public readonly Dictionary<string, string> Modes =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public readonly Dictionary<string, string> Owners =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // utilisateur -> mot de passe (en clair ici, car c'est une simulation)
        public readonly Dictionary<string, string> Passwords =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public readonly HashSet<string> BlockedIps = new HashSet<string>();
        public readonly HashSet<int> BlockedPorts = new HashSet<int>();
        public readonly List<VmProcess> Processes = new List<VmProcess>();
        public readonly List<VmProcess> KilledProcesses = new List<VmProcess>();
        public readonly List<string> Cron = new List<string>();
        public readonly List<VmPort> Ports = new List<VmPort>();
        public readonly List<string> Logins = new List<string>();

        int nextPid = 4100;
        int commandsSinceKill;

        public VirtualMachine(string hostname)
        {
            Hostname = hostname;
        }

        public VmSave Snapshot() => new VmSave
        {
            files = Entries(Files), modes = Entries(Modes), owners = Entries(Owners), passwords = Entries(Passwords),
            blockedIps = BlockedIps.ToArray(), blockedPorts = BlockedPorts.ToArray(),
            cron = Cron.ToArray(), processes = Processes.ToArray(), killedProcesses = KilledProcesses.ToArray(),
            nextPid = nextPid, commandsSinceKill = commandsSinceKill
        };

        public void Restore(VmSave saved)
        {
            Replace(Files, saved.files);
            Replace(Modes, saved.modes);
            Replace(Owners, saved.owners);
            Replace(Passwords, saved.passwords);
            BlockedIps.Clear();
            BlockedIps.UnionWith(saved.blockedIps);
            BlockedPorts.Clear();
            BlockedPorts.UnionWith(saved.blockedPorts);
            Cron.Clear();
            Cron.AddRange(saved.cron);
            Processes.Clear();
            Processes.AddRange(saved.processes);
            KilledProcesses.Clear();
            KilledProcesses.AddRange(saved.killedProcesses);
            nextPid = saved.nextPid;
            commandsSinceKill = saved.commandsSinceKill;
        }

        static VmSave.Entry[] Entries(Dictionary<string, string> source) =>
            source.Select(pair => new VmSave.Entry { key = pair.Key, value = pair.Value }).ToArray();

        static void Replace(Dictionary<string, string> destination, VmSave.Entry[] entries)
        {
            destination.Clear();
            foreach (var entry in entries) destination[entry.key] = entry.value;
        }

        public bool UserExists(string user) => Passwords.ContainsKey(user);

        /// <summary>Supprime un utilisateur (et sa ligne dans /etc/passwd s'il existe).</summary>
        public void DeleteUser(string user)
        {
            Passwords.Remove(user);
            if (!TryReadFile("/etc/passwd", out string realName, out string content)) return;
            string prefix = user + ":";
            var kept = content.Split('\n')
                .Where(l => !l.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
            Files[realName] = string.Join("\n", kept);
        }

        /// <summary>Lit un fichier et renvoie son vrai nom (ex. "AUTH.LOG" -> "auth.log").</summary>
        public bool TryReadFile(string name, out string realName, out string content)
        {
            if (name != null && name.StartsWith("./")) name = name.Substring(2);
            foreach (var pair in Files)
            {
                if (string.Equals(pair.Key, name, StringComparison.OrdinalIgnoreCase))
                {
                    realName = pair.Key;
                    content = pair.Value;
                    return true;
                }
            }
            realName = null;
            content = null;
            return false;
        }

        public string ModeOf(string file) => Modes.TryGetValue(file, out var m) ? m : "644";
        public string OwnerOf(string file) => Owners.TryGetValue(file, out var o) ? o : "root";

        public bool IsProcessRunning(string commandPart) =>
            Processes.Any(p => p.command.IndexOf(commandPart, StringComparison.OrdinalIgnoreCase) >= 0);

        public void Kill(VmProcess p)
        {
            Processes.Remove(p);
            KilledProcesses.Add(p);
            commandsSinceKill = 0;
        }

        /// <summary>
        /// Appelé après chaque commande. Un malware "persistant" revient tout seul
        /// si sa tâche cron existe encore et que son fichier n'a pas été supprimé.
        /// Renvoie un message à afficher (ou null).
        /// </summary>
        public string Tick()
        {
            commandsSinceKill++;
            if (commandsSinceKill < 2) return null;

            foreach (var dead in KilledProcesses.ToList())
            {
                if (string.IsNullOrEmpty(dead.respawnCron)) continue;
                bool cronStillThere = Cron.Any(l => l.IndexOf(dead.respawnCron, StringComparison.OrdinalIgnoreCase) >= 0);
                bool fileStillThere = string.IsNullOrEmpty(dead.respawnFile) || Files.ContainsKey(dead.respawnFile);
                if (!cronStillThere || !fileStillThere) continue;

                KilledProcesses.Remove(dead);
                dead.pid = nextPid++;
                Processes.Add(dead);
                return $"[ALERTE] Le programme '{dead.command}' tourne de nouveau (nouveau PID {dead.pid}) !\n" +
                       "Quelque chose le relance automatiquement... (regarde les tâches planifiées :  crontab -l)";
            }
            return null;
        }
    }
}
