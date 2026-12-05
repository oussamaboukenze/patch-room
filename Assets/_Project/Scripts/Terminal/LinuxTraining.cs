using System;
using System.Collections.Generic;
using System.Linq;

namespace PatchRoom.Terminal
{
    /// <summary>
    /// Formation Linux obligatoire au début du jeu : un petit Linux d'entraînement (vrais dossiers, cd, pwd, mkdir,
    /// pipes |, redirections >...), 6 modules (cours + exercices pratiques vérifiés automatiquement),
    /// puis un examen pratique de 10 tâches (8 réussies = formation validée).
    /// Aucune dépendance à Unity.
    /// </summary>
    public partial class LinuxTraining : IConsoleSession
    {
        // ================================================================
        //  Petit système de fichiers
        // ================================================================

        class Node
        {
            public bool dir;
            public List<string> lines = new List<string>();
            public string owner = "stagiaire";
            public string mode = "644";
        }

        class Proc { public int pid; public string user; public float cpu; public string cmd; }

        const string Home = "/home/stagiaire";
        const int MaxLines = 600;

        readonly Dictionary<string, Node> fs = new Dictionary<string, Node>();
        readonly List<Proc> procs = new List<Proc>();
        readonly List<string> cron = new List<string>();
        readonly List<(int port, string service)> ports = new List<(int, string)>();
        readonly HashSet<string> blocked = new HashSet<string>();
        readonly List<string> logins = new List<string>();
        string cwd = Home;
        string hostname = "academy";
        readonly Random rng = new Random();

        // ---------- Ce que le joueur vient de faire (pour vérifier les exercices) ----------
        string lastCmd = "";
        List<string> lastArgs = new List<string>();
        bool lastSudo;
        readonly List<string> answers = new List<string>();

        void ResetMachine(string name)
        {
            answers.Clear();
            killed.Clear();
            removed.Clear();
            visited.Clear();
            fs.Clear();
            procs.Clear();
            cron.Clear();
            ports.Clear();
            blocked.Clear();
            logins.Clear();
            hostname = name;
            cwd = Home;
        }

        // ---------- Affichage ----------
        readonly List<string> lines = new List<string>();
        readonly List<string> history = new List<string>();
        public IReadOnlyList<string> Lines => lines;
        public IReadOnlyList<string> History => history;
        public bool IsSecretInput => false;
        public string Prompt => $"stagiaire@{hostname}:{ShortPath(cwd)}$ ";

        /// <summary>Module terminé (numéro du module suivant, 0 à 6). 6 = tous faits : l'examen est disponible.</summary>
        public event Action<int> ModuleCompleted;
        public event Action IntroCompleted;
        /// <summary>Examen terminé : (tâches réussies, nombre de tâches, réussi ?).</summary>
        public event Action<int, int, bool> ExamFinished;

        void Print(string s)
        {
            foreach (var l in (s ?? "").Split('\n')) lines.Add(l);
            while (lines.Count > MaxLines) lines.RemoveAt(0);
        }

        static string ShortPath(string p) => p == Home ? "~" : p.StartsWith(Home + "/") ? "~" + p.Substring(Home.Length) : p;

        string Resolve(string path)
        {
            if (string.IsNullOrEmpty(path) || path == "~") return Home;
            if (path.StartsWith("~/")) path = Home + path.Substring(1);
            string full = path.StartsWith("/") ? path : (cwd == "/" ? "/" : cwd + "/") + path;
            var parts = new List<string>();
            foreach (var p in full.Split('/'))
            {
                if (p == "" || p == ".") continue;
                if (p == "..") { if (parts.Count > 0) parts.RemoveAt(parts.Count - 1); continue; }
                parts.Add(p);
            }
            return "/" + string.Join("/", parts);
        }

        static string Parent(string p) { int i = p.LastIndexOf('/'); return i <= 0 ? "/" : p.Substring(0, i); }
        static string NameOf(string p) => p == "/" ? "/" : p.Substring(p.LastIndexOf('/') + 1);

        bool IsDir(string p) => fs.TryGetValue(p, out var n) && n.dir;
        bool IsFile(string p) => fs.TryGetValue(p, out var n) && !n.dir;

        IEnumerable<string> Children(string dir) =>
            fs.Keys.Where(k => k != dir && Parent(k) == dir).OrderBy(k => NameOf(k).TrimStart('.'));

        void Dir(string p)
        {
            foreach (var d in Ancestors(p)) if (!fs.ContainsKey(d)) fs[d] = new Node { dir = true, mode = "755" };
            if (!fs.ContainsKey(p)) fs[p] = new Node { dir = true, mode = "755" };
        }

        static IEnumerable<string> Ancestors(string p)
        {
            var list = new List<string>();
            string cur = Parent(p);
            while (true) { list.Add(cur); if (cur == "/") break; cur = Parent(cur); }
            list.Reverse();
            return list;
        }

        void File(string p, params string[] content)
        {
            Dir(Parent(p));
            fs[p] = new Node { lines = content.ToList() };
        }

        // ================================================================
        //  Saisie d'une commande : pipes |, redirections > et >>, sudo
        // ================================================================

        public void Submit(string rawInput)
        {
            Print(Prompt + rawInput);
            string input = (rawInput ?? "").Trim();
            if (input.Length == 0) return;
            history.Add(input);

            var tokens = Tokenize(input);
            if (tokens.Count == 0) return;

            // redirection finale : commande > fichier   ou   commande >> fichier
            string redirectFile = null;
            bool append = false;
            int ri = tokens.FindLastIndex(t => t == ">" || t == ">>");
            if (ri >= 0)
            {
                if (ri == tokens.Count - 1) { Print("Erreur : il manque le nom du fichier après " + tokens[ri]); return; }
                append = tokens[ri] == ">>";
                redirectFile = tokens[ri + 1];
                tokens = tokens.Take(ri).ToList();
            }

            // pipes : la sortie d'une commande devient l'entrée de la suivante
            var segments = new List<List<string>> { new List<string>() };
            foreach (var t in tokens)
            {
                if (t == "|") segments.Add(new List<string>());
                else segments[segments.Count - 1].Add(t);
            }
            if (segments.Any(s => s.Count == 0)) { Print("Erreur : une commande est vide autour du |"); return; }

            List<string> data = null;
            lastOk = true;
            for (int i = 0; i < segments.Count; i++)
            {
                var seg = segments[i];
                bool sudo = false;
                if (seg[0] == "sudo" && seg.Count > 1) { sudo = true; seg = seg.Skip(1).ToList(); }
                var output = new List<string>();
                bool ok = Run(seg[0].ToLowerInvariant(), seg.Skip(1).ToList(), data, output, sudo);
                data = output;
                lastCmd = seg[0].ToLowerInvariant();
                lastArgs = seg.Skip(1).ToList();
                lastSudo = sudo;
                if (!ok) { foreach (var l in output) Print(l); data = null; lastOk = false; break; }
            }
            pipedFrom = segments.Count > 1 ? segments[0][0] : null;

            if (data != null)
            {
                if (redirectFile != null)
                {
                    string p = Resolve(redirectFile);
                    if (!IsDir(Parent(p))) Print($"Erreur : le dossier {Parent(p)} n'existe pas.");
                    else if (IsDir(p)) Print($"Erreur : {redirectFile} est un dossier.");
                    else
                    {
                        if (!fs.ContainsKey(p) || !append) fs[p] = new Node { lines = new List<string>() };
                        fs[p].lines.AddRange(data);
                        Print(append ? $"(ajouté à la fin de {redirectFile})" : $"(écrit dans {redirectFile})");
                    }
                }
                else foreach (var l in data) Print(l);
            }
            AfterCommand();
        }

        /// <summary>Le premier mot d'un pipe (ex. "cat" dans  cat x | grep y).</summary>
        string pipedFrom;
        bool lastOk;

        static List<string> Tokenize(string s)
        {
            var list = new List<string>();
            var cur = new System.Text.StringBuilder();
            char quote = '\0';
            bool has = false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (quote != '\0')
                {
                    if (c == quote) quote = '\0';
                    else cur.Append(c);
                    continue;
                }
                if (c == '"' || c == '\'') { quote = c; has = true; continue; }
                if (c == ' ') { if (has || cur.Length > 0) { list.Add(cur.ToString()); cur.Clear(); has = false; } continue; }
                if (c == '|') { if (has || cur.Length > 0) { list.Add(cur.ToString()); cur.Clear(); has = false; } list.Add("|"); continue; }
                if (c == '>')
                {
                    if (has || cur.Length > 0) { list.Add(cur.ToString()); cur.Clear(); has = false; }
                    if (i + 1 < s.Length && s[i + 1] == '>') { list.Add(">>"); i++; } else list.Add(">");
                    continue;
                }
                cur.Append(c);
            }
            if (has || cur.Length > 0) list.Add(cur.ToString());
            return list;
        }

        // ================================================================
        //  Les commandes
        // ================================================================

        static readonly string[] Known =
        {
            "help", "aide", "man", "pwd", "ls", "cd", "mkdir", "touch", "cat", "head", "tail", "grep", "wc", "sort", "uniq",
            "echo", "cp", "mv", "rm", "chmod", "whoami", "hostname", "ps", "top", "kill", "crontab", "netstat", "ss",
            "ufw", "last", "history", "clear", "reponse", "cours", "exercice", "indice", "recommencer", "examen", "terminer", "sudo"
        };

        bool Run(string cmd, List<string> a, List<string> input, List<string> o, bool sudo)
        {
            switch (cmd)
            {
                case "help": case "aide": case "man": Help(a, o); return true;
                case "clear": lines.Clear(); return true;
                case "pwd": o.Add(cwd); return true;
                case "whoami": o.Add(sudo ? "root" : "stagiaire"); return true;
                case "hostname": o.Add(hostname); return true;
                case "history": for (int i = 0; i < history.Count; i++) o.Add($"{i + 1,4}  {history[i]}"); return true;
                case "ls": return Ls(a, o);
                case "cd": return Cd(a, o);
                case "mkdir": return Mkdir(a, o);
                case "touch": return Touch(a, o);
                case "cat": return Cat(a, input, o);
                case "head": case "tail": return HeadTail(cmd == "tail", a, input, o);
                case "grep": return Grep(a, input, o);
                case "wc": return Wc(a, input, o);
                case "sort": return Filter(a, input, o, l => l.OrderBy(x => x, StringComparer.Ordinal).ToList());
                case "uniq": return Filter(a, input, o, l => l.Where((x, i) => i == 0 || x != l[i - 1]).ToList());
                case "echo": o.Add(string.Join(" ", a)); return true;
                case "cp": return CpMv(a, o, move: false);
                case "mv": return CpMv(a, o, move: true);
                case "rm": return Rm(a, o);
                case "chmod": return Chmod(a, o);
                case "ps": case "top": Ps(cmd == "top", o); return true;
                case "kill": return Kill(a, o);
                case "crontab": return Crontab(a, o);
                case "netstat": case "ss": Netstat(o); return true;
                case "ufw": return Ufw(a, o);
                case "last": foreach (var l in logins) o.Add(l); return true;
                case "reponse": case "réponse": return Answer(a, o);
                case "cours": PrintLesson(); return true;
                case "exercice": PrintExercise(); return true;
                case "indice": o.Add(Hint()); return true;
                case "recommencer": RestartModule(); return true;
                case "examen": StartExam(); return true;
                case "terminer": FinishExam(); return true;
                default:
                    o.Add($"{cmd} : commande inconnue." + Suggest(cmd));
                    return false;
            }
        }

        static string Suggest(string cmd)
        {
            string best = null; int bestD = 3;
            foreach (var k in Known)
            {
                int d = Distance(cmd, k);
                if (d < bestD) { bestD = d; best = k; }
            }
            return best != null ? $"  Tu voulais dire  {best}  ?" : "  Tape  help  pour la liste.";
        }

        static int Distance(string a, string b)
        {
            var d = new int[a.Length + 1, b.Length + 1];
            for (int i = 0; i <= a.Length; i++) d[i, 0] = i;
            for (int j = 0; j <= b.Length; j++) d[0, j] = j;
            for (int i = 1; i <= a.Length; i++)
                for (int j = 1; j <= b.Length; j++)
                    d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
            return d[a.Length, b.Length];
        }

        static List<string> Flags(List<string> a) => a.Where(x => x.StartsWith("-") && x.Length > 1).ToList();
        static List<string> Plain(List<string> a) => a.Where(x => !(x.StartsWith("-") && x.Length > 1)).ToList();
        static bool HasFlag(List<string> a, char f) => a.Any(x => x.StartsWith("-") && !x.StartsWith("--") && x.IndexOf(f) > 0);

        bool Ls(List<string> a, List<string> o)
        {
            bool all = HasFlag(a, 'a'), longFmt = HasFlag(a, 'l');
            var targets = Plain(a);
            string target = targets.Count > 0 ? Resolve(targets[0]) : cwd;
            if (IsFile(target)) { o.Add(LsLine(target, longFmt)); return true; }
            if (!IsDir(target)) { o.Add($"ls : {targets[0]} : aucun fichier ou dossier de ce nom."); return false; }
            var kids = Children(target).Where(k => all || !NameOf(k).StartsWith(".")).ToList();
            if (all) { o.Add(longFmt ? "drwxr-xr-x  stagiaire  ." : "."); o.Add(longFmt ? "drwxr-xr-x  root       .." : ".."); }
            if (kids.Count == 0 && !all) { o.Add("(dossier vide)"); return true; }
            if (longFmt) foreach (var k in kids) o.Add(LsLine(k, true));
            else o.Add(string.Join("   ", kids.Select(k => NameOf(k) + (IsDir(k) ? "/" : ""))));
            return true;
        }

        string LsLine(string p, bool longFmt)
        {
            var n = fs[p];
            if (!longFmt) return NameOf(p) + (n.dir ? "/" : "");
            return $"{(n.dir ? "d" : "-")}{Rwx(n.mode)}  {n.owner,-10} {(n.dir ? 4096 : n.lines.Sum(l => l.Length + 1)),6}  {NameOf(p)}{(n.dir ? "/" : "")}";
        }

        static string Rwx(string mode)
        {
            var s = new System.Text.StringBuilder();
            foreach (char c in mode.PadLeft(3, '0').Substring(0, 3))
            {
                int v = c - '0';
                s.Append((v & 4) != 0 ? 'r' : '-').Append((v & 2) != 0 ? 'w' : '-').Append((v & 1) != 0 ? 'x' : '-');
            }
            return s.ToString();
        }

        bool Cd(List<string> a, List<string> o)
        {
            string target = a.Count == 0 ? Home : Resolve(a[0]);
            if (IsFile(target)) { o.Add($"cd : {a[0]} est un fichier, pas un dossier."); return false; }
            if (!IsDir(target)) { o.Add($"cd : {a[0]} : ce dossier n'existe pas. (Tape  ls  pour voir les dossiers ici.)"); return false; }
            cwd = target;
            visited.Add(target);
            return true;
        }

        readonly HashSet<string> visited = new HashSet<string>();

        bool Mkdir(List<string> a, List<string> o)
        {
            var names = Plain(a);
            if (names.Count == 0) { o.Add("mkdir : donne le nom du dossier. Exemple :  mkdir rapports"); return false; }
            foreach (var n in names)
            {
                string p = Resolve(n);
                if (fs.ContainsKey(p)) { o.Add($"mkdir : {n} existe déjà."); return false; }
                if (!IsDir(Parent(p)) && !HasFlag(a, 'p')) { o.Add($"mkdir : le dossier {ShortPath(Parent(p))} n'existe pas (astuce : mkdir -p crée aussi les dossiers parents)."); return false; }
                Dir(p);
            }
            return true;
        }

        bool Touch(List<string> a, List<string> o)
        {
            if (a.Count == 0) { o.Add("touch : donne le nom du fichier. Exemple :  touch notes.txt"); return false; }
            foreach (var n in a)
            {
                string p = Resolve(n);
                if (!IsDir(Parent(p))) { o.Add($"touch : le dossier {ShortPath(Parent(p))} n'existe pas."); return false; }
                if (!fs.ContainsKey(p)) fs[p] = new Node();
            }
            return true;
        }

        bool ReadFile(string name, List<string> o, out List<string> content, string cmd)
        {
            content = null;
            string p = Resolve(name);
            if (IsDir(p)) { o.Add($"{cmd} : {name} est un dossier. (Utilise  ls {name}  pour voir dedans.)"); return false; }
            if (!IsFile(p)) { o.Add($"{cmd} : {name} : aucun fichier de ce nom ici. (Tape  ls  pour voir les fichiers.)"); return false; }
            content = fs[p].lines;
            return true;
        }

        bool Cat(List<string> a, List<string> input, List<string> o)
        {
            var files = Plain(a);
            if (files.Count == 0)
            {
                if (input != null) { o.AddRange(input); return true; }
                o.Add("cat : donne le nom du fichier. Exemple :  cat notes.txt"); return false;
            }
            foreach (var f in files)
            {
                if (!ReadFile(f, o, out var c, "cat")) return false;
                if (c.Count == 0) o.Add("(fichier vide)");
                o.AddRange(c);
            }
            return true;
        }

        bool Source(List<string> files, List<string> input, List<string> o, string cmd, out List<string> data)
        {
            data = null;
            if (files.Count == 0)
            {
                if (input != null) { data = input; return true; }
                o.Add($"{cmd} : donne un fichier (ou utilise un pipe : cat fichier | {cmd} ...)."); return false;
            }
            return ReadFile(files[0], o, out data, cmd);
        }

        bool HeadTail(bool tail, List<string> a, List<string> input, List<string> o)
        {
            int n = 10;
            var rest = new List<string>();
            for (int i = 0; i < a.Count; i++)
            {
                if (a[i] == "-n" && i + 1 < a.Count && int.TryParse(a[i + 1], out int v)) { n = v; i++; }
                else if (a[i].StartsWith("-") && int.TryParse(a[i].Substring(1), out int v2)) n = v2;
                else rest.Add(a[i]);
            }
            if (!Source(rest, input, o, tail ? "tail" : "head", out var data)) return false;
            o.AddRange(tail ? data.Skip(Math.Max(0, data.Count - n)) : data.Take(n));
            return true;
        }

        bool Grep(List<string> a, List<string> input, List<string> o)
        {
            var plain = Plain(a);
            if (plain.Count == 0) { o.Add("grep : donne le mot à chercher. Exemple :  grep Failed auth.log"); return false; }
            string word = plain[0];
            if (!Source(plain.Skip(1).ToList(), input, o, "grep", out var data)) return false;
            bool ignore = HasFlag(a, 'i'), invert = HasFlag(a, 'v'), count = HasFlag(a, 'c');
            var cmp = ignore ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            var found = data.Where(l => (l.IndexOf(word, cmp) >= 0) != invert).ToList();
            if (count) o.Add(found.Count.ToString());
            else if (found.Count == 0) o.Add($"(aucune ligne ne contient \"{word}\")");
            else o.AddRange(found);
            return true;
        }

        bool Wc(List<string> a, List<string> input, List<string> o)
        {
            if (!Source(Plain(a), input, o, "wc", out var data)) return false;
            int words = data.Sum(l => l.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length);
            if (HasFlag(a, 'l')) o.Add($"{data.Count}");
            else o.Add($"{data.Count} lignes, {words} mots");
            return true;
        }

        bool Filter(List<string> a, List<string> input, List<string> o, Func<List<string>, List<string>> f)
        {
            if (!Source(Plain(a), input, o, "sort", out var data)) return false;
            o.AddRange(f(data));
            return true;
        }

        bool CpMv(List<string> a, List<string> o, bool move)
        {
            string c = move ? "mv" : "cp";
            var p = Plain(a);
            if (p.Count < 2) { o.Add($"{c} : il faut une source et une destination. Exemple :  {c} notes.txt copie.txt"); return false; }
            string src = Resolve(p[0]), dst = Resolve(p[1]);
            if (!fs.ContainsKey(src)) { o.Add($"{c} : {p[0]} n'existe pas."); return false; }
            if (IsDir(src) && !move) { o.Add("cp : pour copier un dossier il faut  cp -r  (pas utile dans cette formation)."); return false; }
            if (IsDir(dst)) dst = dst + "/" + NameOf(src);
            if (!IsDir(Parent(dst))) { o.Add($"{c} : le dossier {ShortPath(Parent(dst))} n'existe pas."); return false; }
            if (move)
            {
                foreach (var k in fs.Keys.Where(k => k == src || k.StartsWith(src + "/")).ToList())
                {
                    fs[dst + k.Substring(src.Length)] = fs[k];
                    fs.Remove(k);
                }
            }
            else fs[dst] = new Node { lines = new List<string>(fs[src].lines), mode = fs[src].mode };
            return true;
        }

        bool Rm(List<string> a, List<string> o)
        {
            var p = Plain(a);
            if (p.Count == 0) { o.Add("rm : donne le fichier à supprimer. ATTENTION : pas de corbeille !"); return false; }
            foreach (var n in p)
            {
                string path = Resolve(n);
                if (!fs.ContainsKey(path)) { o.Add($"rm : {n} n'existe pas."); return false; }
                if (IsDir(path) && !HasFlag(a, 'r')) { o.Add($"rm : {n} est un dossier (il faut  rm -r  pour un dossier : attention !)."); return false; }
                if (path == Home || path == "/" || Ancestors(Home).Contains(path)) { o.Add("rm : refusé ! Tu allais effacer tout ton dossier. (Heureusement, c'est une formation.)"); return false; }
                foreach (var k in fs.Keys.Where(k => k == path || k.StartsWith(path + "/")).ToList()) fs.Remove(k);
                removed.Add(path);
                if (cwd == path || cwd.StartsWith(path + "/")) cwd = Parent(path);
            }
            return true;
        }

        readonly HashSet<string> removed = new HashSet<string>();

        bool Chmod(List<string> a, List<string> o)
        {
            if (a.Count < 2 || a[0].Length != 3 || !a[0].All(ch => ch >= '0' && ch <= '7'))
            { o.Add("chmod : exemple :  chmod 600 fichier   (6 = lire+écrire, 4 = lire, 0 = rien ; pour : toi, ton groupe, les autres)"); return false; }
            string p = Resolve(a[1]);
            if (!fs.ContainsKey(p)) { o.Add($"chmod : {a[1]} n'existe pas."); return false; }
            fs[p].mode = a[0];
            return true;
        }

        void Ps(bool top, List<string> o)
        {
            o.Add("  PID  UTILISATEUR   %CPU  COMMANDE");
            foreach (var p in top ? procs.OrderByDescending(x => x.cpu) : procs.OrderBy(x => x.pid))
                o.Add($"{p.pid,5}  {p.user,-12} {p.cpu,5:0.0}  {p.cmd}");
        }

        readonly HashSet<string> killed = new HashSet<string>();

        bool Kill(List<string> a, List<string> o)
        {
            if (a.Count == 0 || !int.TryParse(a.Last(), out int pid)) { o.Add("kill : donne le numéro (PID) du programme. Exemple :  kill 1337"); return false; }
            var p = procs.FirstOrDefault(x => x.pid == pid);
            if (p == null) { o.Add($"kill : aucun programme avec le PID {pid}. (Regarde avec  ps .)"); return false; }
            procs.Remove(p);
            killed.Add(p.cmd);
            o.Add($"Programme {pid} ({p.cmd}) arrêté.");
            return true;
        }

        bool Crontab(List<string> a, List<string> o)
        {
            if (a.Count >= 1 && a[0] == "-l")
            {
                if (cron.Count == 0) o.Add("(aucune tâche planifiée)");
                for (int i = 0; i < cron.Count; i++) o.Add($"{i + 1}  {cron[i]}");
                return true;
            }
            if (a.Count >= 2 && a[0] == "-d" && int.TryParse(a[1], out int n))
            {
                if (n < 1 || n > cron.Count) { o.Add($"crontab : pas de ligne {n}. (Regarde avec  crontab -l .)"); return false; }
                o.Add($"Tâche n°{n} supprimée : {cron[n - 1]}");
                cron.RemoveAt(n - 1);
                return true;
            }
            o.Add("crontab -l  = voir les tâches planifiées,   crontab -d 2  = supprimer la tâche n°2");
            return false;
        }

        void Netstat(List<string> o)
        {
            o.Add("PORT   ÉTAT      SERVICE");
            foreach (var (port, service) in ports)
                o.Add($"{port,-6} {(blocked.Contains(port.ToString()) ? "BLOQUÉ " : "OUVERT "),-9} {service}");
        }

        bool Ufw(List<string> a, List<string> o)
        {
            if (a.Count == 1 && a[0] == "status")
            {
                o.Add("Pare-feu : actif");
                if (blocked.Count == 0) o.Add("(rien n'est bloqué)");
                foreach (var b in blocked) o.Add($"  BLOQUÉ : {b}");
                return true;
            }
            if (a.Count == 2 && (a[0] == "deny" || a[0] == "allow"))
            {
                if (a[0] == "deny") { blocked.Add(a[1]); o.Add($"Règle ajoutée : {a[1]} est bloqué."); }
                else { blocked.Remove(a[1]); o.Add($"Règle ajoutée : {a[1]} est autorisé."); }
                return true;
            }
            o.Add("ufw deny 1.2.3.4  = bloquer une IP,  ufw deny 23  = fermer un port,  ufw status  = voir les règles");
            return false;
        }

        bool Answer(List<string> a, List<string> o)
        {
            if (a.Count == 0) { o.Add("reponse : écris ta réponse après le mot reponse. Exemple :  reponse 7"); return false; }
            answers.Add(string.Join(" ", a).Trim().ToLowerInvariant());
            o.Add("Réponse notée : " + string.Join(" ", a));
            return true;
        }

        public string Complete(string before)
        {
            if (string.IsNullOrEmpty(before)) return before;
            int sp = before.LastIndexOf(' ');
            string word = before.Substring(sp + 1);
            if (sp < 0)
            {
                var m = Known.Where(k => k.StartsWith(word)).ToList();
                return m.Count == 1 ? m[0] + " " : before;
            }
            // complète un nom de fichier / dossier
            string dirPart = word.Contains("/") ? word.Substring(0, word.LastIndexOf('/') + 1) : "";
            string start = word.Substring(dirPart.Length);
            string dir = Resolve(dirPart.Length > 0 ? dirPart : ".");
            if (!IsDir(dir)) return before;
            var names = Children(dir).Select(NameOf).Where(n => n.StartsWith(start)).ToList();
            if (names.Count != 1) return before;
            string full = dir == "/" ? "/" + names[0] : dir + "/" + names[0];
            return before.Substring(0, sp + 1) + dirPart + names[0] + (IsDir(full) ? "/" : " ");
        }

        static readonly Dictionary<string, string> Manual = new Dictionary<string, string>
        {
            ["pwd"] = "pwd  -  affiche le dossier où tu es (Print Working Directory).",
            ["ls"] = "ls  -  liste les fichiers.  ls -a = aussi les fichiers cachés (qui commencent par un point),  ls -l = détails (droits, propriétaire).",
            ["cd"] = "cd  -  change de dossier.  cd documents,  cd ..  (remonter),  cd ~  ou  cd  (ton dossier),  cd /tmp  (chemin complet).",
            ["mkdir"] = "mkdir  -  crée un dossier.  mkdir rapports",
            ["touch"] = "touch  -  crée un fichier vide.  touch notes.txt",
            ["cat"] = "cat  -  affiche tout un fichier.  cat notes.txt",
            ["head"] = "head  -  les premières lignes.  head -n 3 fichier",
            ["tail"] = "tail  -  les dernières lignes (les plus récentes dans un log).  tail -n 3 fichier",
            ["grep"] = "grep  -  garde les lignes qui contiennent un mot.  grep Failed auth.log   -c = compter,  -i = majuscules ou pas,  -v = l'inverse",
            ["wc"] = "wc  -  compte.  wc -l fichier = nombre de lignes",
            ["sort"] = "sort  -  trie les lignes.   uniq  -  enlève les lignes répétées qui se suivent.",
            ["echo"] = "echo  -  affiche un texte.  echo \"bonjour\" > fichier  écrit dans un fichier (>> ajoute à la fin).",
            ["cp"] = "cp  -  copie.  cp source destination",
            ["mv"] = "mv  -  déplace ou renomme.  mv ancien nouveau",
            ["rm"] = "rm  -  supprime (DÉFINITIF, pas de corbeille).  rm fichier,  rm -r dossier",
            ["chmod"] = "chmod  -  change les droits.  chmod 600 fichier = seulement toi peux lire/écrire.",
            ["whoami"] = "whoami  -  avec quel utilisateur tu es connecté.  sudo whoami = en tant que root (super-admin).",
            ["ps"] = "ps / top  -  les programmes en cours (PID, %CPU). top = triés par CPU.",
            ["kill"] = "kill  -  arrête un programme avec son PID.  kill 1337",
            ["crontab"] = "crontab -l  -  les tâches planifiées.  crontab -d 2  supprime la n°2.",
            ["netstat"] = "netstat / ss  -  les ports ouverts (les 'portes' du serveur).",
            ["ufw"] = "ufw  -  le pare-feu.  ufw deny IP,  ufw deny PORT,  ufw allow ...,  ufw status",
            ["last"] = "last  -  l'historique des connexions (qui, quand, d'où).",
            ["sudo"] = "sudo  -  lance une commande en tant que root (super-administrateur). À utiliser avec prudence !",
            ["history"] = "history  -  les commandes que tu as tapées. (Flèche du haut = la précédente.)",
            ["|"] = "|  (pipe)  -  envoie le résultat d'une commande à la suivante :  cat auth.log | grep Failed | wc -l",
        };

        void Help(List<string> a, List<string> o)
        {
            if (a.Count > 0)
            {
                o.Add(Manual.TryGetValue(a[0].ToLowerInvariant(), out var m) ? m : $"Pas d'aide pour {a[0]}. Tape  help  pour la liste.");
                return;
            }
            o.Add("COMMANDES (tape  man <commande>  pour le détail) :");
            o.Add("  Se repérer      : pwd  ls  ls -a  ls -l  cd");
            o.Add("  Fichiers        : mkdir  touch  cat  cp  mv  rm  echo ... > fichier");
            o.Add("  Lire / chercher : head  tail  grep  wc  sort  uniq   |  (pipe)");
            o.Add("  Programmes      : ps  top  kill  crontab -l  crontab -d N");
            o.Add("  Droits          : whoami  sudo  chmod");
            o.Add("  Réseau          : netstat  ufw  last");
            o.Add("  Formation       : cours  exercice  indice  recommencer  examen  terminer");
            o.Add("  Terminal        : reponse ...  clear  history");
        }
    }
}
