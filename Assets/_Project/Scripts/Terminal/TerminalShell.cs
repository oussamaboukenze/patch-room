using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using PatchRoom.Missions;

namespace PatchRoom.Terminal
{
    /// <summary>
    /// Logique du terminal : lit une commande, l'exécute sur la VirtualMachine
    /// et écrit le résultat. Aucune dépendance à Unity : facile à tester.
    /// Pensé pour les débutants : aide détaillée, lexique, indices, guide pas à pas,
    /// et suggestion quand une commande est mal tapée.
    /// </summary>
    public class TerminalShell : IConsoleSession
    {
        const int MaxLines = 500;

        readonly List<string> lines = new List<string>();
        readonly List<string> history = new List<string>();
        readonly Mission mission;
        bool completionAnnounced;

        // Changement de mot de passe en 2 étapes (comme le vrai passwd)
        enum PasswdStep { None, NewPassword, Confirm }
        PasswdStep passwdStep = PasswdStep.None;
        string passwdUser;
        string pendingPassword;

        VirtualMachine Vm => mission.Machine;

        public MissionGuide Guide { get; }
        public IReadOnlyList<string> Lines => lines;
        public IReadOnlyList<string> History => history;
        public bool IsSecretInput => passwdStep != PasswdStep.None;

        public string Prompt
        {
            get
            {
                switch (passwdStep)
                {
                    case PasswdStep.NewPassword: return "Nouveau mot de passe : ";
                    case PasswdStep.Confirm: return "Retape le même mot de passe : ";
                    case PasswdStep.None when quizIndex >= 0: return "Ta réponse (a, b ou c) : ";
                    default: return $"{Vm.CurrentUser}@{Vm.Hostname}:~# ";
                }
            }
        }

        public event Action MissionCompleted;

        // ---------- Affichage (barre des objectifs et barre jaune) ----------

        public string HeaderTitle => $"OBJECTIFS #{mission.Id} :";

        public IReadOnlyList<KeyValuePair<string, bool>> HeaderItems =>
            mission.Objectives.Select(o => new KeyValuePair<string, bool>(o.Label, o.IsDone || mission.Archived)).ToList();

        bool InvestigationDone => mission.Archived || !mission.Data.requireInvestigation || Guide.IsFinished;
        bool ReadyToComplete => mission.IsComplete && InvestigationDone;
        public string HeaderDone => ReadyToComplete ? "MISSION RÉUSSIE" : null;

        public string GuideText
        {
            get
            {
                if (!Guide.Enabled && !QuizActive) return null;
                if (QuizActive) return $"RAPPORT AU CLIENT - question {QuizProgress} : tape la lettre de ta réponse (a, b ou c) puis Entrée.";
                return !Guide.IsFinished && !ReadyToComplete
                    ? $"PROCHAINE ÉTAPE {Guide.CurrentStep + 1}/{Guide.StepCount} - {Guide.CurrentTitle} :  {Guide.CurrentInstruction}     (bloqué ? tape  indice)"
                    : "TERMINÉ - Bravo ! Lis la fiche de cours. Tape  lexique  pour apprendre d'autres mots.";
            }
        }

        /// <summary>Fin du rapport : (bonnes réponses, nombre de questions).</summary>
        public event Action<int, int> QuizFinished;

        // Rapport au client : questions a/b/c posées après la mission
        int quizIndex = -1;
        int quizCorrect;
        public bool QuizActive => quizIndex >= 0;
        public int QuizIndex => quizIndex;
        public int QuizCorrect => quizCorrect;
        public string QuizProgress => QuizActive ? $"{quizIndex + 1}/{mission.Data.quiz.Length}" : "";

        /// <summary>Reprend un rapport (quiz) sauvegardé en cours.</summary>
        public void ResumeQuiz(int index, int correct)
        {
            var quiz = mission.Data.quiz;
            if (quiz == null || index < 0 || index >= quiz.Length) return;
            completionAnnounced = true;
            quizIndex = index;
            quizCorrect = Math.Max(0, correct);
            Print("Reprise du rapport au client (tape a, b ou c) :");
            AskQuestion();
        }

        static readonly string[] KnownCommands =
        {
            "help", "aide", "mission", "verifier", "indice", "lexique", "guide", "ls", "cat", "grep",
            "passwd", "ufw", "whoami", "hostname", "clear", "exit",
            "ps", "top", "kill", "rm", "crontab", "netstat", "ss", "chmod", "userdel",
            "last", "tail", "head", "find", "wc", "sort", "uniq", "cours"
        };

        public TerminalShell(Mission mission, bool showWelcome = true, bool expert = false)
        {
            this.mission = mission;
            Guide = new MissionGuide(mission);
            if (expert) Guide.StartExpert();

            if (!showWelcome)
            {
                Print($"PatchRoom OS 0.2 - nouvelle connexion au serveur {mission.Machine.Hostname}");
                Print(Guide.Enabled
                    ? "Rappel : barre jaune = prochaine étape,  indice  si tu bloques,  help  pour les commandes."
                    : "Rappel :  indice  si tu bloques,  help  pour les commandes,  guide on  pour la barre jaune.");
                Print("==================================================================");
                Print("");
                Print(mission.Brief);
                Print("");
                return;
            }

            Print($"PatchRoom OS 0.1 - connecté au serveur {mission.Machine.Hostname}");
            Print("==================================================================");
            Print("BIENVENUE ! Ceci est un TERMINAL : on donne des ordres à l'ordinateur");
            Print("en écrivant une COMMANDE, puis en appuyant sur la touche Entrée.");
            Print("");
            Print("Tu débutes ? Aucun problème :");
            Print("  - suis la barre jaune 'PROCHAINE ÉTAPE' en haut de l'écran ;");
            Print("  - bloqué ? tape  indice  ;");
            Print("  - un mot inconnu (IP, log, root...) ? tape  lexique  ;");
            Print("  - toutes les commandes : tape  help .");
            Print("==================================================================");
            Print("");
            Print(mission.Brief);
            Print("");
        }

        public void Submit(string rawInput)
        {
            if (passwdStep != PasswdStep.None)
            {
                Print(Prompt + new string('*', rawInput.Length));
                HandlePasswd(rawInput);
                AfterCommand();
                return;
            }

            if (QuizActive)
            {
                Print(Prompt + rawInput);
                HandleQuizAnswer(rawInput.Trim());
                return;
            }

            Print(Prompt + rawInput);
            string input = rawInput.Trim();
            if (input.Length == 0) return;

            history.Add(input);
            ExecutePipeline(input);

            AfterCommand();
        }

        void ExecutePipeline(string input)
        {
            var tokens = Tokenize(input);
            if (tokens.Count == 0) return;

            var stages = new List<List<string>> { new List<string>() };
            foreach (var tok in tokens)
            {
                if (tok == "|") stages.Add(new List<string>());
                else stages[stages.Count - 1].Add(tok);
            }

            if (stages.Any(s => s.Count == 0))
            {
                Print("Syntaxe de pipe invalide. Exemple :  cat auth.log | grep Failed | wc -l");
                return;
            }

            List<string> pipeData = null;
            for (int i = 0; i < stages.Count; i++)
            {
                bool isLast = i == stages.Count - 1;
                string cmd = stages[i][0].ToLowerInvariant();
                string[] args = stages[i].Skip(1).ToArray();

                Guide.OnCommand(cmd);
                if (cmd == "top") Guide.OnCommand("ps");
                if (cmd == "ss") Guide.OnCommand("netstat");

                var outLines = isLast ? null : new List<string>();
                Action<string> emit = isLast ? (Action<string>)Print : text =>
                {
                    foreach (var l in text.Replace("\r", "").Split('\n')) outLines.Add(l);
                };

                bool ok = RunStage(cmd, args, pipeData, emit);
                if (!ok && !isLast)
                {
                    foreach (var l in outLines) Print(l);
                    return;
                }
                pipeData = outLines;
            }
        }

        static List<string> Tokenize(string s)
        {
            var list = new List<string>();
            var cur = new System.Text.StringBuilder();
            char quote = '\0';
            bool hasToken = false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (quote != '\0')
                {
                    if (c == quote) quote = '\0';
                    else cur.Append(c);
                    continue;
                }
                if (c == '"' || c == '\'') { quote = c; hasToken = true; continue; }
                if (char.IsWhiteSpace(c))
                {
                    if (hasToken || cur.Length > 0) { list.Add(cur.ToString()); cur.Clear(); hasToken = false; }
                    continue;
                }
                if (c == '|')
                {
                    if (hasToken || cur.Length > 0) { list.Add(cur.ToString()); cur.Clear(); hasToken = false; }
                    list.Add("|");
                    continue;
                }
                cur.Append(c);
            }
            if (hasToken || cur.Length > 0) list.Add(cur.ToString());
            return list;
        }

        bool RunStage(string cmd, string[] args, List<string> pipeInput, Action<string> emit)
        {
            switch (cmd)
            {
                case "help":
                case "aide": Help(args); return true;
                case "mission": ShowMission(); return true;
                case "cours": Print(mission.Lesson); return true;
                case "verifier":
                case "vérifier":
                case "check":
                case "status":
                case "terminer": Verify(); return true;
                case "indice": Print(Guide.NextHint()); return true;
                case "lexique": Lexique(args); return true;
                case "guide": GuideCommand(args); return true;
                case "clear": lines.Clear(); return true;
                case "whoami": emit(Vm.CurrentUser + "   (root = super-administrateur : tu as tous les droits)"); return true;
                case "hostname": emit(Vm.Hostname + "   (le nom du serveur sur lequel tu es connecté)"); return true;
                case "ls": ListFiles(args, emit); return true;
                case "ps":
                case "top": Ps(cmd == "top", emit); return true;
                case "kill": Kill(args); return true;
                case "rm": Rm(args); return true;
                case "crontab": Crontab(args); return true;
                case "netstat":
                case "ss": Netstat(emit); return true;
                case "chmod": Chmod(args); return true;
                case "userdel": Userdel(args); return true;
                case "last": Last(emit); return true;
                case "tail": return HeadTail(args, tail: true, pipeInput, emit);
                case "head": return HeadTail(args, tail: false, pipeInput, emit);
                case "find": Find(args, emit); return true;
                case "cat": return Cat(args, pipeInput, emit);
                case "grep": return Grep(args, pipeInput, emit);
                case "wc": return Wc(args, pipeInput, emit);
                case "sort": return TransformLines(args, pipeInput, emit, "sort", l => l.OrderBy(x => x, StringComparer.Ordinal).ToList());
                case "uniq": return TransformLines(args, pipeInput, emit, "uniq", l => l.Where((x, idx) => idx == 0 || x != l[idx - 1]).ToList());
                case "passwd": StartPasswd(args); return true;
                case "ufw": Ufw(args); return true;
                case "exit":
                case "logout": Print("Pour quitter le PC, appuie sur la touche Echap."); return true;
                default: UnknownCommand(cmd); return false;
            }
        }

        // ---------- Aide pour débutants ----------

        static readonly Dictionary<string, string> CommandHelp = new Dictionary<string, string>
        {
            ["cat"] = "cat  -  affiche tout le contenu d'un fichier.\n  Exemple :  cat notes.txt",
            ["grep"] = "grep  -  cherche un mot dans un fichier et n'affiche QUE les lignes qui le contiennent.\n" +
                       "  Options :  -i (majuscules ignorées)  -c (compter)  -v (inverser)  -n (n° de ligne)\n  Exemple :  grep Failed auth.log",
            ["wc"] = "wc  -  compte les lignes et les mots (utile après un pipe |).\n  Exemple :  grep Failed auth.log | wc -l",
            ["sort"] = "sort  -  trie les lignes par ordre alphabétique.\n  Exemple :  cat auth.log | sort",
            ["uniq"] = "uniq  -  supprime les lignes identiques consécutives.\n  Exemple :  cat auth.log | sort | uniq",
            ["passwd"] = "passwd  -  change le mot de passe d'un utilisateur.\n  Exemple :  passwd karim\n" +
                         "  Le mot de passe que tu tapes est caché par des *, c'est normal (personne ne doit le voir).",
            ["ufw"] = "ufw  -  le pare-feu (firewall) : il bloque ou autorise des adresses IP.\n" +
                      "  Exemples :  ufw deny 1.2.3.4   (bloquer)\n" +
                      "              ufw allow 1.2.3.4  (débloquer)\n" +
                      "              ufw status         (voir la liste des IP bloquées)",
            ["mission"] = "mission  -  réaffiche le ticket du client et les objectifs.",
            ["cours"] = "cours  -  affiche la fiche de cours de la mission.",
            ["verifier"] = "verifier  -  vérifie ton travail : ce qui est réglé [x] et ce qui manque encore [ ].\n" +
                           "  Quand tout est réglé, le ticket est validé et tu peux encaisser dans Mail.",
            ["indice"] = "indice  -  donne un indice pour l'étape en cours. Retape-le pour un indice plus précis (3 niveaux).",
            ["lexique"] = "lexique  -  explique les mots techniques.\n  Exemples :  lexique   (liste)    lexique ip",
            ["guide"] = "guide  -  active ou désactive la barre 'PROCHAINE ÉTAPE'.\n  Exemples :  guide off    guide on",
            ["clear"] = "clear  -  efface l'écran du terminal.",
            ["whoami"] = "whoami  -  affiche avec quel utilisateur tu es connecté.",
            ["hostname"] = "hostname  -  affiche le nom du serveur.",
            ["ps"] = "ps  -  liste les PROGRAMMES en cours (processus), avec leur numéro (PID) et le % de processeur (CPU).\n" +
                     "  top  = pareil, trié du plus gourmand au moins gourmand.\n  Exemple :  top",
            ["top"] = "top  -  comme ps, mais trié par CPU : le programme qui consomme le plus est en haut.",
            ["kill"] = "kill  -  arrête un programme grâce à son PID (le numéro donné par ps).\n  Exemple :  kill 4242",
            ["rm"] = "rm  -  supprime un fichier. ATTENTION : pas de corbeille, c'est définitif !\n  Exemple :  rm /tmp/virus",
            ["crontab"] = "crontab  -  les TÂCHES PLANIFIÉES (programmes lancés automatiquement à heure fixe).\n" +
                          "  crontab -l       liste les tâches, numérotées\n" +
                          "  crontab -d 2     supprime la tâche n°2   (simplification du jeu ; en vrai : crontab -e)",
            ["netstat"] = "netstat  -  liste les PORTS ouverts : les 'portes' par lesquelles on peut joindre le serveur.\n" +
                          "  0.0.0.0 = ouvert à tout Internet.  127.0.0.1 = seulement depuis le serveur lui-même.\n  (ss fait la même chose)",
            ["chmod"] = "chmod  -  change les DROITS d'un fichier (qui peut le lire / le modifier).\n" +
                        "  600 = seul le propriétaire lit et écrit.   644 = tout le monde peut lire.\n  Exemple :  chmod 600 secret.txt",
            ["userdel"] = "userdel  -  supprime un compte utilisateur du serveur.\n  Exemple :  userdel bob",
            ["last"] = "last  -  historique des connexions : qui s'est connecté, quand, et depuis quelle IP.",
            ["tail"] = "tail  -  affiche les 10 DERNIÈRES lignes d'un fichier (les plus récentes dans un log).\n  Exemple :  tail access.log",
            ["head"] = "head  -  affiche les 10 PREMIÈRES lignes d'un fichier.\n  Exemple :  head access.log",
            ["find"] = "find  -  cherche des fichiers dont le NOM contient un mot.\n  Exemple :  find tmp",
            ["ls"] = "ls  -  affiche la liste des fichiers du serveur.\n  ls -l  = avec les droits (qui peut lire/écrire) et le propriétaire.\n  Exemple :  ls -l"
        };

        void Help(string[] args)
        {
            if (args.Length > 0)
            {
                string name = args[0].ToLowerInvariant();
                if (CommandHelp.TryGetValue(name, out string text)) Print(text);
                else Print($"Pas d'aide pour '{args[0]}'. Tape  help  pour voir toutes les commandes.");
                return;
            }

            Print("POUR APPRENDRE");
            Print("  indice              un indice pour l'étape en cours");
            Print("  lexique             explique les mots techniques (IP, log, root...)");
            Print("  mission             revoir le ticket du client");
            Print("  verifier            ce qui est réglé / ce qui manque (valider le ticket)");
            Print("  help <commande>     explication + exemple, ex :  help grep");
            Print("");
            Print("POUR ENQUÊTER");
            Print("  ls                  voir les fichiers");
            Print("  cat <fichier>       lire un fichier");
            Print("  grep <mot> <fich.>  chercher un mot dans un fichier");
            Print("");
            Print("  ls -l               fichiers + droits         find <mot>   chercher un fichier");
            Print("  tail / head <fich.> fin / début d'un fichier  last         historique des connexions");
            Print("  ps  ou  top         programmes en cours       netstat      ports ouverts");
            Print("  crontab -l          tâches planifiées         wc / sort / uniq  (avec pipe |)");
            Print("");
            Print("POUR RÉPARER");
            Print("  passwd <utilisateur>   changer un mot de passe");
            Print("  ufw deny <IP|port>     bloquer une IP ou un port   (ufw allow / ufw status)");
            Print("  kill <PID>             arrêter un programme");
            Print("  rm <fichier>           supprimer un fichier (définitif !)");
            Print("  crontab -d <n°>        supprimer une tâche planifiée");
            Print("  chmod <droits> <fich.> changer les droits, ex : chmod 600 .env");
            Print("  userdel <utilisateur>  supprimer un compte");
            Print("");
            Print("AUTRES : whoami, hostname, clear, guide on/off");
        }

        static readonly Dictionary<string, string> Glossary = new Dictionary<string, string>
        {
            ["terminal"] = "TERMINAL : une fenêtre où l'on donne des ordres à un ordinateur en écrivant du texte,\nau lieu de cliquer avec la souris.",
            ["serveur"] = "SERVEUR : un ordinateur qui rend un service à d'autres (site web, fichiers, comptes...).\nIci, srv-rh est le serveur du service RH.",
            ["root"] = "ROOT : le super-administrateur sous Linux. Il a tous les droits. Ici, c'est toi.",
            ["log"] = "LOG (journal) : un fichier où le système écrit ce qui se passe, avec la date et l'heure.\nauth.log = le journal des connexions (qui a essayé d'entrer, et si ça a marché).",
            ["ip"] = "ADRESSE IP : l'adresse d'un appareil sur un réseau, comme une adresse postale.\nExemple : 185.220.101.47. Elle permet de savoir d'où vient une connexion.",
            ["ssh"] = "SSH : un moyen de se connecter à distance à un serveur, avec un nom et un mot de passe.\nDans auth.log, 'sshd' est le programme qui gère ces connexions.",
            ["bruteforce"] = "FORCE BRUTE : une attaque où un programme essaie des milliers de mots de passe très vite,\njusqu'à tomber sur le bon. Signe typique : beaucoup d'échecs en peu de temps.",
            ["parefeu"] = "PARE-FEU (firewall) : un filtre entre le serveur et Internet. Il peut bloquer une adresse IP.\nIci, la commande du pare-feu s'appelle ufw.",
            ["motdepasse"] = "MOT DE PASSE FORT : long (10 caractères ou plus), avec majuscules, minuscules, chiffres\net symboles, et sans info personnelle (prénom, date de naissance...).\nAstuce : enchaîne 3 mots + un chiffre + un symbole, ex : Soleil-Bleu-42!",
            ["mfa"] = "MFA (double authentification) : en plus du mot de passe, il faut un code reçu sur le téléphone.\nMême si le mot de passe est volé, l'attaquant reste bloqué.",
            ["failed"] = "FAILED / ACCEPTED : dans auth.log, 'Failed password' = mot de passe faux (raté),\n'Accepted password' = mot de passe correct (la personne est entrée).",
            ["processus"] = "PROCESSUS : un programme en train de tourner. Chacun a un numéro unique, le PID.\nCommande ps pour les voir, kill <PID> pour en arrêter un.",
            ["cpu"] = "CPU (processeur) : le 'cerveau' de l'ordinateur. Un programme à 95 % CPU l'occupe presque entièrement :\ntout le reste devient lent.",
            ["cryptominer"] = "CRYPTOMINER : un malware qui utilise TON processeur pour fabriquer de la cryptomonnaie\npour le pirate. Signe : serveur très lent, un programme inconnu à presque 100 % CPU.",
            ["cron"] = "CRON : le 'réveil' de Linux. Il lance des programmes automatiquement (chaque minute, chaque nuit...).\nLes pirates s'en servent pour relancer leur malware : c'est la PERSISTANCE.",
            ["persistance"] = "PERSISTANCE : une technique du pirate pour revenir même après qu'on l'a chassé\n(tâche cron, compte caché, programme au démarrage...). Il faut TOUT nettoyer.",
            ["port"] = "PORT : une 'porte' numérotée du serveur. 22 = SSH, 80/443 = site web, 3306 = base de données MySQL.\nUne porte inutile ouverte sur Internet = une porte pour les pirates.",
            ["droits"] = "DROITS (permissions) : qui peut lire ou modifier un fichier. Dans ls -l : r = lire, w = écrire.\n-rw-r--r-- (644) = tout le monde lit.   -rw------- (600) = seulement le propriétaire.",
            ["backdoor"] = "BACKDOOR (porte dérobée) : un accès secret laissé par un pirate, par exemple un compte\nadministrateur créé en douce, pour revenir quand il veut.",
            ["tmp"] = "/tmp : un dossier temporaire où TOUT LE MONDE peut écrire. Les pirates y cachent souvent leurs fichiers,\nsouvent avec un nom qui commence par un point (.) pour qu'il soit caché."
        };

        static readonly Dictionary<string, string> GlossaryAliases = new Dictionary<string, string>
        {
            ["journal"] = "log", ["logs"] = "log", ["authlog"] = "log",
            ["adresseip"] = "ip", ["adresse"] = "ip",
            ["force"] = "bruteforce", ["forcebrute"] = "bruteforce", ["brute"] = "bruteforce",
            ["firewall"] = "parefeu", ["ufw"] = "parefeu",
            ["mdp"] = "motdepasse", ["password"] = "motdepasse", ["passwd"] = "motdepasse",
            ["2fa"] = "mfa", ["accepted"] = "failed", ["admin"] = "root", ["sshd"] = "ssh",
            ["process"] = "processus", ["pid"] = "processus", ["processeur"] = "cpu", ["miner"] = "cryptominer",
            ["crontab"] = "cron", ["tache"] = "cron", ["ports"] = "port", ["permission"] = "droits",
            ["permissions"] = "droits", ["chmod"] = "droits", ["portederobee"] = "backdoor"
        };

        void Lexique(string[] args)
        {
            if (args.Length == 0)
            {
                Print("LEXIQUE - tape  lexique <mot>  pour une explication. Mots disponibles :");
                Print("  terminal, serveur, root, log, ip, ssh, force brute, pare-feu,");
                Print("  mot de passe, mfa, failed, processus, cpu, cryptominer, cron,");
                Print("  persistance, port, droits, backdoor, tmp");
                return;
            }

            string key = Normalize(string.Join("", args));
            if (GlossaryAliases.TryGetValue(key, out string alias)) key = alias;

            if (Glossary.TryGetValue(key, out string text)) Print(text);
            else Print($"Je ne connais pas encore ce mot. Tape  lexique  pour voir la liste.");
        }

        static string Normalize(string s)
        {
            s = s.ToLowerInvariant().Replace(" ", "").Replace("-", "").Replace("'", "");
            return s.Replace("é", "e").Replace("è", "e").Replace("ê", "e").Replace("à", "a").Replace("â", "a").Replace("ô", "o");
        }

        void GuideCommand(string[] args)
        {
            string arg = args.Length > 0 ? args[0].ToLowerInvariant() : "";
            if (arg == "off") { Guide.Enabled = false; Print("Guide désactivé. Tape  guide on  pour le remettre."); }
            else if (arg == "on")
            {
                bool expert = !Guide.WasEverEnabled;
                Guide.Enabled = true;
                Print("Guide activé." + (expert ? "  (Mode expert : tu perds le bonus +30 % pour cette mission.)" : ""));
            }
            else Print("usage :  guide on   ou   guide off");
        }

        void UnknownCommand(string cmd)
        {
            string closest = null;
            int best = int.MaxValue;
            foreach (var known in KnownCommands)
            {
                int d = Distance(cmd, known);
                if (d < best) { best = d; closest = known; }
            }

            if (best <= 2) Print($"'{cmd}' : commande inconnue. Tu voulais dire  {closest}  ?");
            else Print($"'{cmd}' : commande inconnue. Tape  help  pour voir les commandes.");
        }

        // Distance de Levenshtein : nombre de lettres à changer pour passer d'un mot à l'autre
        static int Distance(string a, string b)
        {
            var d = new int[a.Length + 1, b.Length + 1];
            for (int i = 0; i <= a.Length; i++) d[i, 0] = i;
            for (int j = 0; j <= b.Length; j++) d[0, j] = j;
            for (int i = 1; i <= a.Length; i++)
                for (int j = 1; j <= b.Length; j++)
                {
                    int cost = a[i - 1] == b[j - 1] ? 0 : 1;
                    d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
                }
            return d[a.Length, b.Length];
        }

        // ---------- Commandes d'enquête ----------

        void ListFiles(string[] args, Action<string> emit)
        {
            bool detailed = args.Any(a => a.StartsWith("-") && a.Contains("l"));
            if (!detailed)
            {
                emit(string.Join("   ", Vm.Files.Keys.OrderBy(k => k)));
                return;
            }
            emit("DROITS      PROPRIO   TAILLE  NOM");
            foreach (var name in Vm.Files.Keys.OrderBy(k => k))
                emit($"{ModeString(Vm.ModeOf(name))}  {Vm.OwnerOf(name),-8} {Vm.Files[name].Length,6}  {name}");
            emit("(r = lire, w = écrire. 1er groupe = propriétaire, 2e = son groupe, 3e = TOUT LE MONDE)");
        }

        static string ModeString(string mode)
        {
            if (mode == null || mode.Length != 3) return "-?????????";
            string result = "-";
            foreach (char c in mode)
            {
                int v = c - '0';
                result += ((v & 4) != 0 ? "r" : "-") + ((v & 2) != 0 ? "w" : "-") + ((v & 1) != 0 ? "x" : "-");
            }
            return result;
        }

        bool HeadTail(string[] args, bool tail, List<string> pipeInput, Action<string> emit)
        {
            int count = 10;
            string name = null;
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "-n" && i + 1 < args.Length && int.TryParse(args[i + 1], out int n))
                {
                    count = Math.Max(1, Math.Min(n, 200));
                    i++;
                }
                else if (args[i].StartsWith("-") && args[i].Length > 1 && int.TryParse(args[i].Substring(1), out int shortN))
                {
                    count = Math.Max(1, Math.Min(shortN, 200));
                }
                else if (!args[i].StartsWith("-"))
                {
                    name = args[i];
                }
            }
            IEnumerable<string> all;
            if (name == null)
            {
                if (pipeInput == null) { emit($"Il manque le nom du fichier. Exemple :  {(tail ? "tail" : "head")} access.log"); return false; }
                all = pipeInput;
            }
            else
            {
                if (!Vm.TryReadFile(name, out string realName, out string content))
                {
                    emit($"{(tail ? "tail" : "head")}: {name}: fichier introuvable. Tape  ls  pour voir les fichiers.");
                    return false;
                }
                all = content.Split('\n');
                Guide.OnFileRead(realName);
            }
            var list = all as IList<string> ?? all.ToList();
            var part = tail ? list.Skip(Math.Max(0, list.Count - count)) : list.Take(count);
            foreach (var l in part) emit(l);
            return true;
        }

        void Find(string[] args, Action<string> emit)
        {
            if (args.Length == 0) { emit("Il manque un mot. Exemple :  find tmp"); return; }
            string word = args.Last().Trim('*', '"', '\'');
            var found = Vm.Files.Keys.Where(k => k.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0).OrderBy(k => k).ToList();
            foreach (var f in found) emit(f);
            emit($"({found.Count} fichier(s) trouvé(s) avec '{word}' dans le nom)");
        }

        // ---------- Processus, cron, réseau, comptes ----------

        void Ps(bool sortByCpu, Action<string> emit)
        {
            var list = sortByCpu ? Vm.Processes.OrderByDescending(p => p.cpu).ToList() : Vm.Processes.OrderBy(p => p.pid).ToList();
            emit("  PID  UTILISATEUR  %CPU  COMMANDE");
            foreach (var p in list)
                emit($"{p.pid,5}  {p.user,-11} {p.cpu,5:0.0}  {p.command}");
            emit($"({list.Count} programmes en cours. Pour en arrêter un :  kill <PID>)");
        }

        void Kill(string[] args)
        {
            string arg = args.LastOrDefault(a => !a.StartsWith("-"));
            if (arg == null || !int.TryParse(arg, out int pid))
            {
                Print("Il faut le numéro du programme (PID). Regarde avec  ps , puis par exemple :  kill 4242");
                return;
            }
            var p = Vm.Processes.FirstOrDefault(x => x.pid == pid);
            if (p == null) { Print($"kill: ({pid}) - aucun programme avec ce PID. Vérifie avec  ps ."); return; }

            if (p.essential)
            {
                Print($"Programme {pid} ({p.command}) arrêté...");
                foreach (var w in mission.Warnings("processKilled", p.command)) Print(w);
                Print($"[systemd] Service important redémarré automatiquement : {p.command}");
                return;
            }

            Vm.Kill(p);
            Print($"Programme {pid} ({p.command}) arrêté.");
            foreach (var w in mission.Warnings("processKilled", p.command)) Print(w);
        }

        void Rm(string[] args)
        {
            string name = args.LastOrDefault(a => !a.StartsWith("-"));
            if (name == null) { Print("Il manque le nom du fichier. Exemple :  rm /tmp/virus"); return; }
            if (!Vm.TryReadFile(name, out string realName, out _))
            {
                Print($"rm: {name}: fichier introuvable. Tape  ls  (ou  find <mot> ) pour le trouver.");
                return;
            }
            var warnings = mission.Warnings("fileDeleted", realName).ToList();
            Vm.Files.Remove(realName);
            Print($"Fichier supprimé : {realName}");
            foreach (var w in warnings) Print(w);
        }

        void Crontab(string[] args)
        {
            string opt = args.Length > 0 ? args[0].ToLowerInvariant() : "";
            if (opt == "-l")
            {
                if (Vm.Cron.Count == 0) { Print("Aucune tâche planifiée."); return; }
                Print("N°  QUAND (min heure jour mois jour-sem.)   COMMANDE");
                for (int i = 0; i < Vm.Cron.Count; i++) Print($"{i + 1,2}  {Vm.Cron[i]}");
                Print("(* * * * * = chaque minute.  0 3 * * * = chaque nuit à 3h00.)");
                Print("Pour supprimer une tâche :  crontab -d <n°>");
                return;
            }
            if (opt == "-d" || opt == "-r")
            {
                if (args.Length < 2 || !int.TryParse(args[1], out int n) || n < 1 || n > Vm.Cron.Count)
                {
                    Print($"Donne le numéro de la tâche (de 1 à {Vm.Cron.Count}). Exemple :  crontab -d 2");
                    return;
                }
                string removed = Vm.Cron[n - 1];
                Vm.Cron.RemoveAt(n - 1);
                Print($"Tâche n°{n} supprimée : {removed}");
                return;
            }
            if (opt == "-e") { Print("Dans ce jeu, on modifie les tâches avec  crontab -l  (voir) et  crontab -d <n°>  (supprimer)."); return; }
            Print("usage :  crontab -l   (voir les tâches)    crontab -d <n°>   (supprimer une tâche)");
        }

        void Netstat(Action<string> emit)
        {
            if (Vm.Ports.Count == 0) { emit("Aucun port ouvert."); return; }
            emit("PORT    ADRESSE      SERVICE            ACCÈS");
            foreach (var p in Vm.Ports.OrderBy(x => x.port))
            {
                string access = Vm.BlockedPorts.Contains(p.port) ? "BLOQUÉ par le pare-feu"
                    : p.address == "0.0.0.0" ? "ouvert à TOUT Internet" : "local uniquement";
                emit($"{p.port,-7} {p.address,-12} {p.service,-18} {access}");
            }
            emit("(Pour fermer un port au public :  ufw deny <port>)");
        }

        void Chmod(string[] args)
        {
            if (args.Length < 2) { Print("Il faut les droits ET le fichier. Exemple :  chmod 600 .env"); return; }
            string mode = args[0];
            if (mode.Length != 3 || mode.Any(c => c < '0' || c > '7'))
            {
                Print($"'{mode}' : droits invalides. Utilise 3 chiffres, ex : 600 (privé) ou 644 (lisible par tous).");
                return;
            }
            if (!Vm.TryReadFile(args[1], out string realName, out _)) { Print($"chmod: {args[1]}: fichier introuvable."); return; }
            Vm.Modes[realName] = mode;
            Print($"Droits de {realName} : {ModeString(mode)} ({mode})");
        }

        void Userdel(string[] args)
        {
            string user = args.LastOrDefault(a => !a.StartsWith("-"));
            if (user == null) { Print("Il manque le nom de l'utilisateur. Exemple :  userdel bob"); return; }
            if (user.Equals("root", StringComparison.OrdinalIgnoreCase)) { Print("userdel: impossible de supprimer root (et heureusement !)."); return; }
            if (mission.IsProtectedAccount(user)) { Print($"userdel: le compte '{user}' est réservé à un service essentiel."); return; }
            if (!Vm.UserExists(user)) { Print($"userdel: l'utilisateur '{user}' n'existe pas."); return; }
            var warnings = mission.Warnings("userDeleted", user).ToList();
            Vm.DeleteUser(user);
            Print($"Utilisateur '{user}' supprimé.");
            foreach (var w in warnings) Print(w);
        }

        void Last(Action<string> emit)
        {
            if (Vm.Logins.Count == 0) { emit("Aucune connexion enregistrée."); return; }
            emit("UTILISATEUR  DEPUIS (IP)        QUAND");
            foreach (var l in Vm.Logins) emit(l);
        }

        bool Cat(string[] args, List<string> pipeInput, Action<string> emit)
        {
            if (args.Length == 0)
            {
                if (pipeInput != null) { foreach (var l in pipeInput) emit(l); return true; }
                emit("Il manque le nom du fichier. Exemple :  cat notes.txt");
                return false;
            }

            if (Vm.TryReadFile(args[0], out string realName, out string content))
            {
                emit(content);
                Guide.OnFileRead(realName);
                return true;
            }

            emit($"cat: {args[0]}: fichier introuvable. Tape  ls  pour voir les fichiers.");
            return false;
        }

        bool Grep(string[] args, List<string> pipeInput, Action<string> emit)
        {
            bool countOnly = HasFlag(args, 'c');
            bool invert = HasFlag(args, 'v');
            bool lineNumbers = HasFlag(args, 'n');
            var filtered = args.Where(a => !IsGrepFlag(a)).ToArray();

            string pattern;
            string[] linesToSearch;
            string realName = null;

            if (pipeInput != null && filtered.Length >= 1)
            {
                pattern = string.Join(" ", filtered).Trim('"', '\'');
                linesToSearch = pipeInput.ToArray();
            }
            else
            {
                if (filtered.Length < 2)
                {
                    emit("Il faut un mot ET un fichier. Exemple :  grep Failed auth.log");
                    return false;
                }
                string file = filtered[filtered.Length - 1];
                pattern = string.Join(" ", filtered.Take(filtered.Length - 1)).Trim('"', '\'');

                if (!Vm.TryReadFile(file, out realName, out string content))
                {
                    emit($"grep: {file}: fichier introuvable. Le fichier doit être en dernier, ex :  grep Failed auth.log");
                    return false;
                }
                linesToSearch = content.Split('\n');
            }

            var matches = new List<string>();
            var numbered = new List<string>();
            for (int i = 0; i < linesToSearch.Length; i++)
            {
                bool hit = linesToSearch[i].IndexOf(pattern, StringComparison.OrdinalIgnoreCase) >= 0;
                if (hit == invert) continue;
                matches.Add(linesToSearch[i]);
                numbered.Add(lineNumbers ? $"{i + 1}:{linesToSearch[i]}" : linesToSearch[i]);
            }

            if (countOnly)
            {
                emit(matches.Count.ToString());
            }
            else
            {
                foreach (var m in numbered) emit(m);
                if (realName != null && pipeInput == null)
                    emit($"({matches.Count} ligne(s) trouvée(s) avec '{pattern}')");
            }

            if (realName != null) Guide.OnGrepResult(realName, matches);
            return true;
        }

        static bool HasFlag(string[] args, char flag) =>
            args.Any(a => IsGrepFlag(a) && a.IndexOf(flag, 1) >= 0);

        static bool IsGrepFlag(string arg) =>
            arg.Length >= 2 && arg[0] == '-' && arg.Skip(1).All(c => "invcefrlhHEF".IndexOf(c) >= 0);

        bool Wc(string[] args, List<string> pipeInput, Action<string> emit)
        {
            if (!TryGetSourceLines(args, pipeInput, emit, "wc", out var data)) return false;
            bool linesOnly = args.Any(a => a.StartsWith("-") && a.Contains("l"));
            int words = data.Sum(l => l.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length);
            emit(linesOnly ? data.Count.ToString() : $"{data.Count} lignes, {words} mots");
            return true;
        }

        bool TransformLines(string[] args, List<string> pipeInput, Action<string> emit, string cmd, Func<List<string>, List<string>> transform)
        {
            if (!TryGetSourceLines(args, pipeInput, emit, cmd, out var data)) return false;
            foreach (var l in transform(data)) emit(l);
            return true;
        }

        bool TryGetSourceLines(string[] args, List<string> pipeInput, Action<string> emit, string cmd, out List<string> data)
        {
            string file = args.LastOrDefault(a => !a.StartsWith("-"));
            if (file == null)
            {
                if (pipeInput != null) { data = pipeInput; return true; }
                emit($"{cmd} : donne un fichier (ou utilise un pipe : cat auth.log | {cmd}).");
                data = null;
                return false;
            }
            if (!Vm.TryReadFile(file, out string realName, out string content))
            {
                emit($"{cmd}: {file}: fichier introuvable. Tape  ls  pour voir les fichiers.");
                data = null;
                return false;
            }
            Guide.OnFileRead(realName);
            data = content.Split('\n').ToList();
            return true;
        }

        /// <summary>Complétion par Tab : complète une commande ou un nom de fichier/utilisateur.</summary>
        public string Complete(string rawInput)
        {
            if (IsSecretInput || QuizActive || rawInput == null) return rawInput;
            int lastSpace = rawInput.LastIndexOf(' ');
            if (lastSpace < 0)
            {
                string prefix = rawInput;
                var matches = KnownCommands.Where(c => c.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).OrderBy(c => c).ToList();
                return ApplyCompletion("", prefix, matches, appendSpaceOnUnique: true) ?? rawInput;
            }

            string head = rawInput.Substring(0, lastSpace + 1);
            string token = rawInput.Substring(lastSpace + 1);
            string cmd = rawInput.TrimStart().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.ToLowerInvariant() ?? "";
            IEnumerable<string> pool = (cmd == "passwd" || cmd == "userdel")
                ? Vm.Passwords.Keys
                : Vm.Files.Keys;

            var argMatches = pool.Where(k => k.StartsWith(token, StringComparison.OrdinalIgnoreCase)).OrderBy(k => k).ToList();
            return ApplyCompletion(head, token, argMatches, appendSpaceOnUnique: false) ?? rawInput;
        }

        string ApplyCompletion(string head, string prefix, List<string> matches, bool appendSpaceOnUnique)
        {
            if (matches.Count == 0) return null;
            if (matches.Count == 1) return head + matches[0] + (appendSpaceOnUnique ? " " : "");

            string common = matches[0];
            for (int i = 1; i < matches.Count; i++)
            {
                int len = 0;
                while (len < common.Length && len < matches[i].Length &&
                       char.ToLowerInvariant(common[len]) == char.ToLowerInvariant(matches[i][len]))
                    len++;
                common = common.Substring(0, len);
            }
            if (common.Length > prefix.Length) return head + common;

            Print(string.Join("   ", matches));
            return null;
        }

        // ---------- Commandes de réparation ----------

        void StartPasswd(string[] args)
        {
            if (args.Length == 0) { Print("Il manque le nom de l'utilisateur. Exemple :  passwd karim"); return; }
            if (!Vm.UserExists(args[0])) { Print($"passwd: l'utilisateur '{args[0]}' n'existe pas sur ce serveur."); return; }
            if (mission.IsProtectedAccount(args[0])) { Print($"passwd: le compte '{args[0]}' est réservé à un service essentiel."); return; }

            passwdUser = args[0];
            passwdStep = PasswdStep.NewPassword;
            Print($"Changement du mot de passe de {passwdUser}.");
            Print("(Ce que tu tapes sera caché par des *, c'est normal.)");
        }

        void HandlePasswd(string input)
        {
            if (passwdStep == PasswdStep.NewPassword)
            {
                if (input == Vm.Passwords[passwdUser])
                {
                    Print("passwd: c'est le même mot de passe qu'avant. Rien n'a changé.");
                    passwdStep = PasswdStep.None;
                    return;
                }

                List<string> problems = CheckStrength(input, passwdUser);
                if (problems.Count > 0)
                {
                    Print("passwd: mot de passe trop faible, un attaquant le trouverait vite. Il manque :");
                    foreach (var p in problems) Print("  - " + p);
                    Print("Rien n'a changé. Relance  passwd " + passwdUser + "  (astuce : 3 mots + chiffre + symbole, ex : Soleil-Bleu-42!)");
                    passwdStep = PasswdStep.None;
                    return;
                }

                pendingPassword = input;
                passwdStep = PasswdStep.Confirm;
                return;
            }

            if (passwdStep == PasswdStep.Confirm)
            {
                if (input == pendingPassword)
                {
                    Vm.Passwords[passwdUser] = input;
                    Print("passwd: mot de passe mis à jour avec succès.");
                }
                else
                {
                    Print("passwd: les deux mots de passe sont différents. Rien n'a changé, recommence.");
                }
                pendingPassword = null;
                passwdStep = PasswdStep.None;
            }
        }

        static List<string> CheckStrength(string pwd, string user)
        {
            var problems = new List<string>();
            if (pwd.Length < 10) problems.Add("au moins 10 caractères");
            if (!pwd.Any(char.IsUpper)) problems.Add("une majuscule (A-Z)");
            if (!pwd.Any(char.IsLower)) problems.Add("une minuscule (a-z)");
            if (!pwd.Any(char.IsDigit)) problems.Add("un chiffre (0-9)");
            if (pwd.All(char.IsLetterOrDigit)) problems.Add("un symbole (! @ # $ % - ...)");
            if (pwd.IndexOf(user, StringComparison.OrdinalIgnoreCase) >= 0)
                problems.Add("ne pas contenir le nom de l'utilisateur");
            return problems;
        }

        void Ufw(string[] args)
        {
            if (args.Length == 0) { Print("Exemples :  ufw deny 1.2.3.4   ufw allow 1.2.3.4   ufw status"); return; }

            string sub = args[0].ToLowerInvariant();
            if (sub == "status")
            {
                Print("Pare-feu : actif");
                if (Vm.BlockedIps.Count == 0 && Vm.BlockedPorts.Count == 0) Print("Aucune règle pour l'instant.");
                foreach (var ip in Vm.BlockedIps) Print($"BLOQUÉE   IP {ip}");
                foreach (var p in Vm.BlockedPorts) Print($"BLOQUÉ    port {p} (depuis Internet)");
                return;
            }

            // accepte "ufw deny 1.2.3.4" et "ufw deny from 1.2.3.4"
            string target = args.Skip(1).FirstOrDefault(a => a.ToLowerInvariant() != "from");
            if (target == null)
            {
                Print($"Il manque l'adresse IP. Exemple :  ufw {sub} 1.2.3.4");
                return;
            }
            string portText = target.Split('/')[0];
            if (int.TryParse(portText, out int port) && !target.Contains("."))
            {
                UfwPort(sub, port);
                return;
            }
            if (!IPAddress.TryParse(target, out _))
            {
                Print($"'{target}' n'est pas une adresse IP valide. Une IP ressemble à : 185.220.101.47");
                return;
            }

            if (sub == "deny")
            {
                if (!Vm.BlockedIps.Add(target)) { Print("Cette IP est déjà bloquée."); return; }
                Print($"Règle ajoutée : l'IP {target} est maintenant bloquée.");

                foreach (var warning in mission.Warnings("ipBlocked", target))
                    Print(warning);
            }
            else if (sub == "allow")
            {
                if (Vm.BlockedIps.Remove(target)) Print($"Règle supprimée : {target} n'est plus bloquée.");
                else Print($"{target} n'était pas bloquée.");
            }
            else
            {
                Print($"ufw: '{sub}' inconnu. Utilise  deny ,  allow  ou  status .");
            }
        }

        void UfwPort(string sub, int port)
        {
            if (sub == "deny")
            {
                if (!Vm.BlockedPorts.Add(port)) { Print("Ce port est déjà bloqué."); return; }
                Print($"Règle ajoutée : le port {port} est fermé pour Internet.");
                foreach (var w in mission.Warnings("portBlocked", port.ToString())) Print(w);
            }
            else if (sub == "allow")
            {
                if (Vm.BlockedPorts.Remove(port)) Print($"Règle supprimée : le port {port} est de nouveau ouvert.");
                else Print($"Le port {port} n'était pas bloqué.");
            }
            else Print($"ufw: '{sub}' inconnu. Utilise  deny ,  allow  ou  status .");
        }

        /// <summary>Le joueur pense avoir fini : on lui dit exactement ce qui est fait et ce qui manque.</summary>
        public void Verify()
        {
            Print($"VÉRIFICATION DU TICKET #{mission.Id}");
            int missing = 0;
            foreach (var o in mission.Objectives)
            {
                bool ok = o.IsDone || mission.Archived;
                if (!ok) missing++;
                Print((ok ? "  [x] " : "  [ ] ") + o.Label);
            }
            if (!InvestigationDone)
            {
                missing++;
                Print("  [ ] Enquête à compléter : " + (Guide.Enabled ? Guide.CurrentTitle : Guide.CurrentInstruction));
            }
            if (missing == 0)
            {
                Print(completionAnnounced
                    ? "[OK] Ticket déjà validé. Va dans Mail et clique sur 'Encaisser' pour être payé."
                    : "[OK] Tout est réglé ! Le ticket est validé.");
                return;
            }
            Print($"ATTENTION : il reste {missing} chose(s) à faire avant de valider." + (Guide.Enabled ? " Bloqué ? tape  indice" : ""));
        }

        void ShowMission()
        {
            Print(mission.Brief);
            Print("");
            Print("OBJECTIFS :");
            foreach (var o in mission.Objectives)
                Print((o.IsDone ? "  [x] " : "  [ ] ") + o.Label);
        }

        // ---------- Après chaque commande ----------

        void AfterCommand()
        {
            string alert = Vm.Tick();
            if (alert != null) { Print(""); Print(alert); }

            foreach (var text in Guide.CollectNewExplanations())
            {
                Print("");
                Print(text);
            }

            if (completionAnnounced || mission.Archived) return;
            if (!ReadyToComplete)
            {
                if (mission.IsComplete && !InvestigationDone && !Guide.Enabled)
                    Print("[INFO] Correctifs appliqués, mais l'enquête du ticket est incomplète (tape  verifier  pour voir ce qu'il faut consulter).");
                return;
            }
            completionAnnounced = true;

            Print("");
            Print("==================================================================");
            Print($"                  MISSION RÉUSSIE  -  Ticket #{mission.Id}");
            Print("==================================================================");
            if (mission.Data.debrief != null && mission.Data.debrief.Length > 0)
            {
                Print(string.Join("\n", mission.Data.debrief));
                Print("Tape  cours  pour revoir la fiche de cours.");
            }
            else Print(mission.Lesson);
            Print("");
            Print(Guide.HintsUsed == 0
                ? "Score : sans aucun indice. Excellent !"
                : $"Indices utilisés : {Guide.HintsUsed}. Rejoue sans indice pour faire mieux !");
            Print(">>> Pour être payé : ouvre Mail, l'email du client, et clique sur 'Encaisser'.");
            Print("");
            MissionCompleted?.Invoke();
            StartQuiz();
        }

        // ---------- Rapport au client (quiz) ----------

        void StartQuiz()
        {
            var quiz = mission.Data.quiz;
            if (quiz == null || quiz.Length == 0) return;
            quizIndex = 0;
            quizCorrect = 0;
            Print("==================================================================");
            Print($"RAPPORT AU CLIENT : {quiz.Length} questions pour vérifier que tu as compris.");
            Print("Chaque bonne réponse = +50 DH de bonus et +2 de réputation. Tape a, b ou c.");
            Print("==================================================================");
            AskQuestion();
        }

        void AskQuestion()
        {
            var q = mission.Data.quiz[quizIndex];
            Print("");
            Print($"QUESTION {quizIndex + 1}/{mission.Data.quiz.Length} : {q.question}");
            for (int i = 0; i < q.choices.Length; i++)
                Print($"   {(char)('a' + i)})  {q.choices[i]}");
        }

        void HandleQuizAnswer(string answer)
        {
            var q = mission.Data.quiz[quizIndex];
            string a = answer.ToLowerInvariant().TrimEnd(')', '.');
            if (a.Length != 1 || a[0] < 'a' || a[0] >= 'a' + q.choices.Length)
            {
                Print($"Réponds juste avec une lettre : a, b{(q.choices.Length > 2 ? " ou c" : "")}.");
                return;
            }

            int chosen = a[0] - 'a';
            if (chosen == q.answer)
            {
                quizCorrect++;
                Print("[OK] Bonne réponse ! " + (q.explanation ?? ""));
            }
            else
            {
                Print($"[NON] La bonne réponse était {(char)('a' + q.answer)}) {q.choices[q.answer]}");
                if (!string.IsNullOrEmpty(q.explanation)) Print("     " + q.explanation);
            }

            quizIndex++;
            if (quizIndex < mission.Data.quiz.Length)
            {
                AskQuestion();
                return;
            }

            int total = mission.Data.quiz.Length;
            quizIndex = -1;
            Print("");
            Print($"Rapport envoyé au client : {quizCorrect}/{total} bonnes réponses.");
            Print(quizCorrect == total ? "Parfait ! Tu expliques aussi bien que tu répares." : "Relis la fiche de cours pour la prochaine fois.");
            QuizFinished?.Invoke(quizCorrect, total);
        }

        void Print(string text)
        {
            foreach (var line in text.Replace("\r", "").Split('\n')) lines.Add(line);
            if (lines.Count > MaxLines) lines.RemoveRange(0, lines.Count - MaxLines);
        }
    }
}
