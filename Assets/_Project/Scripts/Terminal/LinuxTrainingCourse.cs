using System;
using System.Collections.Generic;
using System.Linq;

namespace PatchRoom.Terminal
{
    /// <summary>Contenu de la formation : les 6 modules (cours + exercices) et l'examen final.</summary>
    public partial class LinuxTraining
    {
        class Exercise
        {
            public string instruction, hint, explanation;
            public Func<bool> done;
        }

        class Module
        {
            public string title;
            public string[] lesson;
            public List<Exercise> exercises;
        }

        List<Module> modules;
        int moduleIndex, exerciseIndex;
        bool examMode;
        List<ExamTask> exam;
        int examMistakes;
        bool examFinished;

        public int ModuleCount => modules.Count;
        public int ModuleIndex => moduleIndex;
        public string ModuleTitle => AllModulesDone ? "" : modules[moduleIndex].title;
        public bool AllModulesDone => moduleIndex >= modules.Count;
        public bool InExam => examMode && !examFinished;
        public int ExamTasksDone => exam?.Count(task => task.done) ?? 0;
        public int ExamTaskCount => exam?.Count ?? 0;
        public int? ExamScore { get; private set; }
        public const int PassingScore = 8;

        /// <summary>Démarre la formation au module donné (progression sauvegardée).</summary>
        public LinuxTraining(int startModule, bool introDone = false)
        {
            BuildTrainingWorld();
            if (startModule == 0 && introDone) exerciseIndex = 1;
            modules = BuildModules();
            moduleIndex = Math.Max(0, Math.Min(startModule, modules.Count));
            Print("PatchRoom Academy - FORMATION LINUX");
            Print("==================================================================");
            Print("Fais les exercices dans l'ordre indiqué. Les six modules puis l'examen débloquent le Terminal.");
            Print("Chaque module : un petit cours, puis des exercices dans ce terminal.");
            Print("Suis la consigne affichée au-dessus du terminal. Cours et Indice restent accessibles pendant les exercices.");
            Print("==================================================================");
            Print("");
            if (AllModulesDone) { Print("Tous les modules sont faits ! Tape  examen  pour passer l'examen final."); return; }
            PrintLesson();
            PrintExercise();
        }

        // ---------- Barres du haut ----------

        public string HeaderTitle => examMode ? "EXAMEN LINUX :" : AllModulesDone ? "FORMATION LINUX :" : $"MODULE {moduleIndex + 1}/{modules.Count} - {modules[moduleIndex].title} :";

        public IReadOnlyList<KeyValuePair<string, bool>> HeaderItems
        {
            get
            {
                if (examMode) return exam.Select((t, i) => new KeyValuePair<string, bool>((i + 1).ToString(), t.done)).ToList();
                if (AllModulesDone) return new List<KeyValuePair<string, bool>> { new KeyValuePair<string, bool>("6 modules", true) };
                var ex = modules[moduleIndex].exercises;
                return ex.Select((e, i) => new KeyValuePair<string, bool>($"ex.{i + 1}", i < exerciseIndex)).ToList();
            }
        }

        public string HeaderDone => examMode ? $"{exam.Count(t => t.done)}/{exam.Count}" : null;

        public string GuideText
        {
            get
            {
                if (InExam) return "Résous les tâches dans l'ordre de ton choix, puis rends l'examen.";
                if (AllModulesDone) return null;
                var e = modules[moduleIndex].exercises[exerciseIndex];
                return $"EXERCICE {exerciseIndex + 1}/{modules[moduleIndex].exercises.Count} :  {e.instruction}     (bloqué ? tape  indice)";
            }
        }

        // ---------- Cours ----------

        void PrintLesson()
        {
            if (AllModulesDone) { Print("Tous les modules sont terminés. Tape  examen ."); return; }
            var m = modules[moduleIndex];
            Print($"---------- MODULE {moduleIndex + 1}/{modules.Count} : {m.title.ToUpperInvariant()} ----------");
            foreach (var l in m.lesson) Print(l);
            Print("");
        }

        void PrintExercise()
        {
            if (examMode) { PrintExamTasks(); return; }
            if (AllModulesDone) return;
            var e = modules[moduleIndex].exercises[exerciseIndex];
            Print($">> EXERCICE {exerciseIndex + 1} : {e.instruction}");
        }

        void RestartModule()
        {
            if (AllModulesDone)
            {
                Print("Les modules sont terminés. Tape examen pour commencer une nouvelle tentative.");
                return;
            }

            bool introDone = moduleIndex == 0 && exerciseIndex > 0;
            ResetMachine("academy");
            BuildTrainingWorld();
            exerciseIndex = introDone ? 1 : 0;
            hintLevel = 0;
            lines.Clear();
            Print("Module recommencé. Les modules déjà terminés sont conservés.");
            PrintLesson();
            PrintExercise();
        }

        int hintLevel;

        string Hint()
        {
            if (examMode) return "Pendant l'examen, pas d'indice ! Mais tu peux utiliser  help  et  man <commande> .";
            if (AllModulesDone) return "Tape  examen  pour commencer l'examen final.";
            hintLevel++;
            var e = modules[moduleIndex].exercises[exerciseIndex];
            return hintLevel == 1 ? "INDICE : " + e.hint : "SOLUTION : " + e.instruction;
        }

        /// <summary>Après chaque commande : l'exercice en cours est-il réussi ?</summary>
        void AfterCommand()
        {
            if (examMode) { CheckExamProgress(); return; }
            if (AllModulesDone) return;
            var m = modules[moduleIndex];
            var e = m.exercises[exerciseIndex];
            bool ok;
            try { ok = e.done(); } catch { ok = false; }
            if (!ok) return;

            Print("[OK] " + e.explanation);
            Print("");
            hintLevel = 0;
            exerciseIndex++;
            if (moduleIndex == 0 && exerciseIndex == 1) IntroCompleted?.Invoke();
            if (exerciseIndex < m.exercises.Count) { PrintExercise(); return; }

            // module terminé
            moduleIndex++;
            exerciseIndex = 0;
            Print($"==== MODULE {moduleIndex}/{modules.Count} TERMINÉ : {m.title} ====");
            Print("");
            ModuleCompleted?.Invoke(moduleIndex);
            if (AllModulesDone)
            {
                Print("Tu as fini tous les modules. Quand tu es prêt, tape  examen  (10 tâches, sans indice, 8 réussies pour valider).");
                return;
            }
            PrintLesson();
            PrintExercise();
        }

        // Petites aides pour écrire les exercices
        bool Did(string cmd) => lastOk && lastCmd == cmd;
        bool DidWith(string cmd, string arg) => Did(cmd) && lastArgs.Any(x => x == arg || (arg.StartsWith("-") && x.StartsWith("-") && !x.StartsWith("--") && x.IndexOf(arg[1]) > 0));
        bool Answered(params string[] ok) => (Did("reponse") || Did("réponse")) && answers.Count > 0 && ok.Contains(answers.Last());
        string H(string rel) => Home + "/" + rel;

        // ---------- Le "monde" d'entraînement ----------

        void BuildTrainingWorld()
        {
            fs.Clear(); procs.Clear(); cron.Clear(); ports.Clear(); blocked.Clear(); logins.Clear();
            hostname = "academy";
            cwd = Home;
            Dir("/etc"); Dir("/var/log"); Dir("/tmp");
            File("/etc/hostname", "academy");
            File(H("bienvenue.txt"), "Bienvenue à la PatchRoom Academy !", "Ici, tout est un entraînement : tu ne peux rien casser.");
            File(H(".config_secret"), "Les fichiers qui commencent par un point sont CACHÉS.", "Les pirates adorent cacher leurs fichiers comme ça.");
            File(H("documents/cv.txt"), "CV - Analyste SOC junior", "Compétences : Linux, réseaux, curiosité");
            File(H("documents/notes.txt"), "Penser à apprendre grep.", "Penser à apprendre les pipes |");
            File(H("logs/auth.log"),
                "26/Nov 08:01:12 sshd: Accepted password for stagiaire from 192.168.1.20",
                "26/Nov 09:14:02 sshd: Failed password for karim from 203.0.113.66",
                "26/Nov 09:14:03 sshd: Failed password for karim from 203.0.113.66",
                "26/Nov 09:14:05 sshd: Failed password for karim from 203.0.113.66",
                "26/Nov 09:14:06 sshd: Failed password for admin from 203.0.113.66",
                "26/Nov 09:14:08 sshd: Failed password for admin from 203.0.113.66",
                "26/Nov 09:14:09 sshd: Failed password for root from 203.0.113.66",
                "26/Nov 09:14:11 sshd: Failed password for karim from 203.0.113.66",
                "26/Nov 09:14:15 sshd: Accepted password for karim from 203.0.113.66",
                "26/Nov 10:02:40 sshd: Accepted password for nadia from 192.168.1.31");
            File(H("logs/access.log"),
                "192.168.1.31 GET /index.html 200",
                "192.168.1.31 GET /contact.html 200",
                "198.51.100.7 GET /admin 403",
                "198.51.100.7 GET /admin 403",
                "198.51.100.7 GET /wp-login.php 404",
                "192.168.1.20 GET /index.html 200",
                "198.51.100.7 GET /.env 404",
                "192.168.1.31 GET /produits.html 200");
            File(H("secrets/motsdepasse.txt"), "wifi : Cafe-Noir-2024!", "routeur : Tajine-Bleu-77#");
            File("/tmp/jeu_gratuit.sh", "#!/bin/bash", "# un 'jeu gratuit' qui mine de la cryptomonnaie en cachette...");
            File("/var/log/syslog", "26/Nov 08:00:00 systemd: démarrage", "26/Nov 09:30:12 kernel: CPU à 96 %");
            procs.Add(new Proc { pid = 1, user = "root", cpu = 0.1f, cmd = "/sbin/init" });
            procs.Add(new Proc { pid = 210, user = "root", cpu = 0.2f, cmd = "sshd" });
            procs.Add(new Proc { pid = 455, user = "stagiaire", cpu = 0.4f, cmd = "bash" });
            procs.Add(new Proc { pid = 1337, user = "stagiaire", cpu = 96.3f, cmd = "/tmp/jeu_gratuit.sh" });
            cron.Add("0 3 * * *    /usr/bin/backup.sh   (sauvegarde chaque nuit à 3h)");
            cron.Add("*/5 * * * *  /tmp/jeu_gratuit.sh  (relance toutes les 5 minutes)");
            ports.Add((22, "ssh (connexion à distance, chiffrée)"));
            ports.Add((23, "telnet (ANCIEN, rien n'est chiffré)"));
            ports.Add((80, "http (site web)"));
            logins.Add("karim      203.0.113.66   26/Nov 09:14   (à l'étranger !)");
            logins.Add("nadia      192.168.1.31   26/Nov 10:02   (bureau)");
            logins.Add("stagiaire  192.168.1.20   26/Nov 08:01   (bureau)");
        }

        List<Module> BuildModules() => new List<Module>
        {
            new Module
            {
                title = "Se repérer",
                lesson = new[]
                {
                    "Linux range tout dans des DOSSIERS, comme un arbre. Le tout premier dossier s'appelle  /  (la racine).",
                    "Ton dossier personnel est /home/stagiaire. On l'écrit aussi  ~  (tilde).",
                    "L'invite  stagiaire@academy:~$  te dit : qui tu es @ sur quelle machine : dans quel dossier.",
                    "  pwd        affiche le dossier où tu es",
                    "  ls         liste ce qu'il y a dans le dossier (les dossiers finissent par /)",
                    "  ls -a      montre AUSSI les fichiers cachés (leur nom commence par un point)",
                    "  cd nom     entre dans un dossier ;  cd ..  remonte d'un cran ;  cd ~  revient chez toi",
                    "  cd /tmp    va directement à un chemin complet (qui commence par /)",
                    "Astuce : la touche Tab complète les noms, la flèche du haut redonne la commande précédente.",
                },
                exercises = new List<Exercise>
                {
                    new Exercise { instruction = "Lis le journal : cat logs/auth.log", hint = "Tape cat logs/auth.log pour afficher les connexions.", done = () => Did("cat") && lastArgs.Any(x => Resolve(x) == H("logs/auth.log")),
                                   explanation = "Un journal de connexions indique quand et comment un compte a été utilisé." },
                    new Exercise { instruction = "pwd", hint = "La commande qui affiche le dossier actuel a 3 lettres.", done = () => Did("pwd"),
                                   explanation = "/home/stagiaire, c'est ton dossier personnel (~)." },
                    new Exercise { instruction = "ls", hint = "Liste ce qu'il y a ici : 2 lettres.", done = () => Did("ls") && cwd == Home,
                                   explanation = "Tu vois des fichiers (bienvenue.txt) et des dossiers (documents/, logs/, secrets/)." },
                    new Exercise { instruction = "cd documents", hint = "cd + le nom du dossier.", done = () => Did("cd") && cwd == H("documents"),
                                   explanation = "Regarde l'invite : elle affiche maintenant ~/documents." },
                    new Exercise { instruction = "ls", hint = "Liste le contenu de documents.", done = () => Did("ls") && cwd == H("documents"),
                                   explanation = "Deux fichiers : cv.txt et notes.txt." },
                    new Exercise { instruction = "cd ..", hint = "Deux points = le dossier du dessus.", done = () => Did("cd") && cwd == Home,
                                   explanation = "Tu es remonté dans ~." },
                    new Exercise { instruction = "ls -a", hint = "ls avec l'option -a (all = tout).", done = () => DidWith("ls", "-a"),
                                   explanation = ".config_secret était caché ! Sur un serveur piraté, cherche toujours les fichiers cachés." },
                    new Exercise { instruction = "cd /tmp", hint = "Un chemin qui commence par / part de la racine.", done = () => Did("cd") && cwd == "/tmp",
                                   explanation = "/tmp est le dossier temporaire : tout le monde peut y écrire... les pirates aussi." },
                    new Exercise { instruction = "cd ~", hint = "Le tilde ~ = ton dossier personnel.", done = () => Did("cd") && cwd == Home && visited.Contains("/tmp"),
                                   explanation = "Retour à la maison. Tu sais te déplacer dans Linux !" },
                },
            },
            new Module
            {
                title = "Fichiers et dossiers",
                lesson = new[]
                {
                    "  mkdir rapports              crée un dossier",
                    "  touch notes.txt             crée un fichier vide",
                    "  echo \"texte\" > fichier      écrit un texte dans un fichier (le remplace !)",
                    "  echo \"texte\" >> fichier     AJOUTE le texte à la fin",
                    "  cat fichier                 affiche le fichier",
                    "  cp source copie             copie un fichier",
                    "  mv ancien nouveau           déplace ou RENOMME",
                    "  rm fichier                  supprime. ATTENTION : pas de corbeille sous Linux !",
                    "Un chemin peut traverser des dossiers : rapports/notes.txt = le fichier notes.txt DANS le dossier rapports.",
                },
                exercises = new List<Exercise>
                {
                    new Exercise { instruction = "mkdir rapports", hint = "mkdir + nom du dossier.", done = () => Did("mkdir") && IsDir(H("rapports")),
                                   explanation = "Le dossier rapports existe (vérifie avec ls)." },
                    new Exercise { instruction = "touch rapports/notes.txt", hint = "touch + chemin du fichier.", done = () => Did("touch") && IsFile(H("rapports/notes.txt")),
                                   explanation = "Fichier vide créé dans rapports." },
                    new Exercise { instruction = "echo \"Premier rapport\" > rapports/notes.txt", hint = "echo, le texte entre guillemets, le signe >, puis le fichier.",
                                   done = () => Did("echo") && IsFile(H("rapports/notes.txt")) && fs[H("rapports/notes.txt")].lines.Any(l => l.ToLowerInvariant().Contains("premier rapport")),
                                   explanation = "> envoie le résultat d'une commande dans un fichier au lieu de l'écran." },
                    new Exercise { instruction = "cat rapports/notes.txt", hint = "cat + chemin du fichier.", done = () => Did("cat") && lastArgs.Any(x => Resolve(x) == H("rapports/notes.txt")),
                                   explanation = "Ton texte est bien dans le fichier." },
                    new Exercise { instruction = "cp rapports/notes.txt rapports/copie.txt", hint = "cp source destination.", done = () => Did("cp") && IsFile(H("rapports/copie.txt")),
                                   explanation = "Une copie : pratique avant de modifier un fichier important." },
                    new Exercise { instruction = "mv rapports/copie.txt rapports/archive.txt", hint = "mv sert aussi à renommer.", done = () => Did("mv") && IsFile(H("rapports/archive.txt")) && !IsFile(H("rapports/copie.txt")),
                                   explanation = "copie.txt s'appelle maintenant archive.txt." },
                    new Exercise { instruction = "rm rapports/archive.txt", hint = "rm + chemin. Réfléchis toujours avant !", done = () => Did("rm") && !IsFile(H("rapports/archive.txt")) && removed.Contains(H("rapports/archive.txt")),
                                   explanation = "Supprimé pour de bon. Sur un serveur client : supprime seulement ce qui est malveillant." },
                },
            },
            new Module
            {
                title = "Lire et chercher dans les logs",
                lesson = new[]
                {
                    "Les LOGS (journaux) racontent ce qui s'est passé. Un analyste passe sa vie dedans.",
                    "  head -n 3 fichier       les 3 premières lignes",
                    "  tail -n 3 fichier       les 3 dernières (les plus récentes)",
                    "  grep Failed fichier     seulement les lignes qui contiennent Failed",
                    "  grep -c Failed fichier  COMPTE ces lignes",
                    "  wc -l fichier           compte toutes les lignes",
                    "Le PIPE  |  envoie le résultat d'une commande à la suivante :",
                    "  cat logs/auth.log | grep Accepted     =  afficher le log, puis garder les connexions réussies",
                    "Dans auth.log : 'Failed password' = mot de passe raté, 'Accepted password' = la personne est entrée.",
                },
                exercises = new List<Exercise>
                {
                    new Exercise { instruction = "cat logs/auth.log", hint = "cat + chemin du log.", done = () => Did("cat") && lastArgs.Any(x => Resolve(x) == H("logs/auth.log")),
                                   explanation = "Beaucoup de 'Failed' depuis la même IP en quelques secondes : ça ressemble à une attaque." },
                    new Exercise { instruction = "head -n 3 logs/auth.log", hint = "head, l'option -n 3, puis le fichier.", done = () => Did("head"),
                                   explanation = "Le début du fichier = les événements les plus anciens." },
                    new Exercise { instruction = "tail -n 2 logs/auth.log", hint = "Comme head, mais pour la fin.", done = () => Did("tail"),
                                   explanation = "La fin = le plus récent. Sur un serveur actif, c'est souvent là qu'on regarde d'abord." },
                    new Exercise { instruction = "grep Failed logs/auth.log", hint = "grep, le mot, puis le fichier.", done = () => Did("grep") && lastArgs.Contains("Failed"),
                                   explanation = "grep filtre : on ne voit plus que les échecs." },
                    new Exercise { instruction = "grep -c Failed logs/auth.log", hint = "Ajoute l'option -c (count) à grep.", done = () => DidWith("grep", "-c"),
                                   explanation = "grep -c donne directement le nombre de lignes trouvées." },
                    new Exercise { instruction = "reponse 7   (combien d'échecs de connexion ?)", hint = "Le nombre affiché par grep -c.", done = () => Answered("7"),
                                   explanation = "7 essais ratés en 9 secondes : une machine essaie des mots de passe (force brute)." },
                    new Exercise { instruction = "cat logs/auth.log | grep Accepted", hint = "La commande cat, puis le signe |, puis grep Accepted.", done = () => Did("grep") && pipedFrom == "cat" && lastArgs.Contains("Accepted"),
                                   explanation = "Le pipe enchaîne les commandes. Regarde : une connexion RÉUSSIE vient de l'IP de l'attaquant !" },
                    new Exercise { instruction = "reponse karim   (quel compte l'attaquant a-t-il réussi à utiliser ?)", hint = "La ligne Accepted avec l'IP 203.0.113.66.", done = () => Answered("karim"),
                                   explanation = "Le pirate est entré avec le compte karim : il faudra changer son mot de passe et bloquer l'IP." },
                    new Exercise { instruction = "wc -l logs/access.log", hint = "wc avec l'option -l (lignes).", done = () => DidWith("wc", "-l"),
                                   explanation = "8 lignes. Dans access.log, l'IP 198.51.100.7 cherche /admin et /.env : un scan de site web." },
                },
            },
            new Module
            {
                title = "Programmes et tâches planifiées",
                lesson = new[]
                {
                    "Un PROGRAMME qui tourne s'appelle un processus. Chacun a un numéro : le PID.",
                    "  ps              liste les programmes (PID, utilisateur, %CPU)",
                    "  top             pareil, mais triés : celui qui consomme le plus est en haut",
                    "  kill 1337       arrête le programme n°1337",
                    "Les pirates relancent leurs programmes automatiquement avec CRON (les tâches planifiées) :",
                    "  crontab -l      voir les tâches planifiées (numérotées)",
                    "  crontab -d 2    supprimer la tâche n°2",
                    "Bon ordre : 1) arrêter le programme  2) supprimer sa relance  3) supprimer son fichier.",
                },
                exercises = new List<Exercise>
                {
                    new Exercise { instruction = "ps", hint = "2 lettres.", done = () => Did("ps"), explanation = "Chaque ligne = un programme qui tourne." },
                    new Exercise { instruction = "top", hint = "3 lettres, trié par CPU.", done = () => Did("top"), explanation = "Un programme utilise 96 % du processeur : tout le reste rame." },
                    new Exercise { instruction = "reponse 1337   (le PID du programme qui consomme le plus)", hint = "Le premier de la liste de top.", done = () => Answered("1337"),
                                   explanation = "/tmp/jeu_gratuit.sh, PID 1337 : un 'jeu gratuit' qui mine de la cryptomonnaie." },
                    new Exercise { instruction = "kill 1337", hint = "kill + le PID.", done = () => DidWith("kill", "1337") && killed.Contains("/tmp/jeu_gratuit.sh"), explanation = "Programme arrêté... mais il pourrait revenir." },
                    new Exercise { instruction = "crontab -l", hint = "crontab avec l'option -l (list).", done = () => DidWith("crontab", "-l"),
                                   explanation = "La tâche n°2 relance jeu_gratuit.sh toutes les 5 minutes : c'est la PERSISTANCE. La n°1 est une vraie sauvegarde." },
                    new Exercise { instruction = "crontab -d 2", hint = "Supprime seulement la ligne du jeu (n°2).", done = () => DidWith("crontab", "-d") && !cron.Any(c => c.Contains("jeu_gratuit")),
                                   explanation = "Plus de relance automatique." },
                    new Exercise { instruction = "rm /tmp/jeu_gratuit.sh", hint = "rm + le chemin complet du fichier.", done = () => DidWith("rm", "/tmp/jeu_gratuit.sh") && !IsFile("/tmp/jeu_gratuit.sh"),
                                   explanation = "Nettoyage complet : programme, relance et fichier. C'est exactement ce que tu feras chez les clients." },
                },
            },
            new Module
            {
                title = "Utilisateurs et droits",
                lesson = new[]
                {
                    "  whoami          avec quel utilisateur tu es connecté",
                    "  sudo commande   lance la commande en tant que ROOT (le super-administrateur, tous les droits)",
                    "  ls -l           montre les DROITS : -rw-r--r--  =  toi (rw) / ton groupe (r) / les autres (r)",
                    "                  r = lire (4),  w = écrire (2),  x = exécuter (1)",
                    "  chmod 600 f     6 = lire+écrire pour TOI, 0 pour le groupe, 0 pour les autres",
                    "  chmod 644 f     toi : lire+écrire, les autres : lire seulement",
                    "Règle d'or : un fichier avec des mots de passe doit être en 600.",
                },
                exercises = new List<Exercise>
                {
                    new Exercise { instruction = "whoami", hint = "Qui suis-je ? en anglais, collé.", done = () => Did("whoami") && !lastSudo, explanation = "Tu es 'stagiaire', un utilisateur normal." },
                    new Exercise { instruction = "sudo whoami", hint = "Mets sudo devant la commande.", done = () => Did("whoami") && lastSudo,
                                   explanation = "Avec sudo, tu deviens root. Sur les serveurs clients, tu seras souvent root : prudence !" },
                    new Exercise { instruction = "ls -l secrets", hint = "ls avec -l, puis le dossier secrets.", done = () => DidWith("ls", "-l"),
                                   explanation = "motsdepasse.txt est en -rw-r--r-- (644) : TOUT LE MONDE peut le lire !" },
                    new Exercise { instruction = "reponse b   (en 644, qui peut lire ?  a = seulement toi,  b = tout le monde)", hint = "Le dernier r de -rw-r--r-- est pour 'les autres'.", done = () => Answered("b"),
                                   explanation = "Exact : r-- pour les autres = tout le monde lit." },
                    new Exercise { instruction = "chmod 600 secrets/motsdepasse.txt", hint = "chmod, le nombre, puis le fichier.", done = () => DidWith("chmod", "600") && IsFile(H("secrets/motsdepasse.txt")) && fs[H("secrets/motsdepasse.txt")].mode == "600",
                                   explanation = "Maintenant, seul toi peux le lire et le modifier." },
                    new Exercise { instruction = "ls -l secrets", hint = "Vérifie le changement.", done = () => DidWith("ls", "-l") && fs[H("secrets/motsdepasse.txt")].mode == "600",
                                   explanation = "-rw------- : parfait." },
                },
            },
            new Module
            {
                title = "Réseau et pare-feu",
                lesson = new[]
                {
                    "Un serveur a des PORTS : des portes numérotées. 22 = SSH, 23 = telnet, 80 = site web, 3306 = base MySQL.",
                    "Chaque port ouvert inutile = une porte de plus pour les pirates.",
                    "  netstat           (ou  ss)  liste les ports ouverts",
                    "  ufw deny 23       ferme le port 23",
                    "  ufw deny 1.2.3.4  bloque une adresse IP",
                    "  ufw status        voir les règles du pare-feu",
                    "  last              l'historique des connexions (qui, quand, d'où)",
                    "Avant de bloquer : vérifie que ce n'est pas un client ou un service dont on a besoin !",
                },
                exercises = new List<Exercise>
                {
                    new Exercise { instruction = "netstat", hint = "7 lettres, commence par net.", done = () => Did("netstat") || Did("ss"), explanation = "3 ports ouverts : 22, 23 et 80." },
                    new Exercise { instruction = "reponse 23   (quel port utilise un ancien protocole NON chiffré ?)", hint = "Regarde la colonne SERVICE.", done = () => Answered("23"),
                                   explanation = "telnet envoie tout en clair, même les mots de passe. On le ferme." },
                    new Exercise { instruction = "ufw deny 23", hint = "ufw deny + le port.", done = () => DidWith("ufw", "23") && blocked.Contains("23"), explanation = "Port 23 fermé." },
                    new Exercise { instruction = "last", hint = "4 lettres.", done = () => Did("last"), explanation = "karim s'est connecté depuis l'étranger (203.0.113.66) : c'est l'attaquant." },
                    new Exercise { instruction = "ufw deny 203.0.113.66", hint = "ufw deny + l'IP de l'attaquant.", done = () => DidWith("ufw", "203.0.113.66") && blocked.Contains("203.0.113.66"),
                                   explanation = "L'attaquant est bloqué." },
                    new Exercise { instruction = "ufw status", hint = "ufw + status.", done = () => DidWith("ufw", "status"),
                                   explanation = "Tes 2 règles sont actives. Tu connais maintenant toutes les commandes utilisées chez les clients !" },
                },
            },
        };

        // ================================================================
        //  EXAMEN
        // ================================================================

        class ExamTask
        {
            public string text;
            public Func<bool> check;
            public bool done;
        }

        string exAttacker, exLegit;
        int exFailCount, exMinerPid;

        void StartExam()
        {
            if (!AllModulesDone) { Print("L'examen se débloque quand les 6 modules sont terminés. Continue la formation !"); return; }
            if (examMode && !examFinished) { PrintExamTasks(); return; }

            // Nouvel examen : un nouveau "serveur" avec des valeurs au hasard (on ne peut pas apprendre par cœur)
            examMode = true;
            examFinished = false;
            ExamScore = null;
            examMistakes = 0;
            ResetMachine("examen");
            exAttacker = $"{rng.Next(45, 196)}.{rng.Next(1, 255)}.{rng.Next(1, 255)}.{rng.Next(2, 254)}";
            exLegit = $"192.168.1.{rng.Next(10, 60)}";
            exFailCount = rng.Next(6, 15);
            exMinerPid = rng.Next(2000, 9000);

            Dir(Home); Dir("/var/log"); Dir("/tmp"); Dir("/etc");
            var auth = new List<string> { $"27/Nov 08:02:10 sshd: Accepted password for nadia from {exLegit}" };
            for (int i = 0; i < exFailCount; i++) auth.Add($"27/Nov 03:{10 + i:00}:0{i % 10} sshd: Failed password for admin from {exAttacker}");
            auth.Add($"27/Nov 08:30:44 sshd: Accepted password for nadia from {exLegit}");
            fs["/var/log/auth.log"] = new Node { lines = auth, owner = "root", mode = "640" };
            File("/var/log/syslog", "27/Nov 03:40:00 kernel: CPU à 98 %");
            File("/tmp/.update-helper", "#!/bin/bash", "# mineur de cryptomonnaie");
            File(H("cles.txt"), "clé API du client : sk-live-REDACTED");
            File(H("lisez-moi.txt"), "Serveur d'examen. Bonne chance !");
            procs.Add(new Proc { pid = 1, user = "root", cpu = 0.1f, cmd = "/sbin/init" });
            procs.Add(new Proc { pid = 300, user = "www-data", cpu = 2.1f, cmd = "apache2 (site web du client)" });
            procs.Add(new Proc { pid = exMinerPid, user = "root", cpu = 97.2f, cmd = "/tmp/.update-helper" });
            cron.Add("0 2 * * *    /usr/bin/backup.sh");
            cron.Add("*/3 * * * *  /tmp/.update-helper");
            ports.Add((22, "ssh"));
            ports.Add((80, "http (site web du client)"));
            logins.Add($"nadia   {exLegit}   27/Nov 08:30");

            exam = new List<ExamTask>
            {
                new ExamTask { text = "Va dans le dossier /var/log.", check = () => visited.Contains("/var/log") },
                new ExamTask { text = "Combien d'échecs de connexion (Failed) dans auth.log ?  reponse <nombre>", check = () => answers.Contains(exFailCount.ToString()) },
                new ExamTask { text = "Quelle est l'IP de l'attaquant ?  reponse <IP>", check = () => answers.Contains(exAttacker) },
                new ExamTask { text = "Bloque l'attaquant avec le pare-feu.", check = () => blocked.Contains(exAttacker) },
                new ExamTask { text = "Arrête le programme qui utilise presque tout le processeur.", check = () => killed.Contains("/tmp/.update-helper") },
                new ExamTask { text = "Supprime la tâche planifiée qui le relance.", check = () => !cron.Any(c => c.Contains(".update-helper")) && cron.Any(c => c.Contains("backup")) },
                new ExamTask { text = "Supprime le fichier de ce programme.", check = () => !fs.ContainsKey("/tmp/.update-helper") },
                new ExamTask { text = "Crée le dossier /home/stagiaire/rapport.", check = () => IsDir(H("rapport")) },
                new ExamTask { text = "Écris le texte  incident clos  dans /home/stagiaire/rapport/resume.txt.", check = () => IsFile(H("rapport/resume.txt")) && fs[H("rapport/resume.txt")].lines.Any(l => l.ToLowerInvariant().Contains("incident clos")) },
                new ExamTask { text = "Protège /home/stagiaire/cles.txt : seulement toi peux le lire et le modifier.", check = () => IsFile(H("cles.txt")) && fs[H("cles.txt")].mode == "600" },
            };
            lines.Clear();
            Print("==================== EXAMEN FINAL - LINUX ====================");
            Print("Tu es connecté au serveur 'examen'. Un pirate l'a attaqué cette nuit.");
            Print("Fais les 10 tâches dans l'ordre que tu veux. Pas d'indice, mais  help  et  man <commande>  marchent.");
            Print("Attention aux erreurs : arrêter le site web du client ou supprimer la sauvegarde = -1 point.");
            Print("Quand tu as fini, tape  terminer . Il faut 8 tâches réussies sur 10.");
            Print("");
            PrintExamTasks();
        }

        void PrintExamTasks()
        {
            Print("TÂCHES DE L'EXAMEN :");
            for (int i = 0; i < exam.Count; i++) Print($"  [{(exam[i].done ? "x" : " ")}] {i + 1}. {exam[i].text}");
            Print("");
        }

        void CheckExamProgress()
        {
            if (examFinished || exam == null) return;
            foreach (var t in exam)
            {
                bool ok;
                try { ok = t.check(); } catch { ok = false; }
                // une tâche réussie reste réussie (ex. "va dans /var/log" même si on en sort ensuite)
                if (ok && !t.done) { t.done = true; Print($"[OK] Tâche réussie : {t.text}"); }
            }
            // Les erreurs graves : arrêter le site du client, supprimer la sauvegarde
            int mistakes = (killed.Any(k => k.StartsWith("apache2")) ? 1 : 0) + (!cron.Any(c => c.Contains("backup")) ? 1 : 0);
            if (mistakes > examMistakes)
            {
                examMistakes = mistakes;
                Print("[ERREUR] Attention : tu as cassé quelque chose d'important pour le client (-1 point).");
            }
        }

        void FinishExam()
        {
            if (!examMode || examFinished) { Print("Il n'y a pas d'examen en cours. (Tape  examen  pour le commencer.)"); return; }
            CheckExamProgress();
            examFinished = true;
            int score = Math.Max(0, exam.Count(t => t.done) - examMistakes);
            ExamScore = score;
            bool passed = score >= PassingScore;
            Print("==================== RÉSULTAT ====================");
            Print($"Tâches réussies : {exam.Count(t => t.done)}/{exam.Count}   Erreurs : {examMistakes}   SCORE : {score}/10");
            for (int i = 0; i < exam.Count; i++) if (!exam[i].done) Print($"  Manqué : {i + 1}. {exam[i].text}");
            if (passed)
            {
                Print("CERTIFICATION LINUX VALIDÉE ! Ton chef t'a écrit dans Mail.");
            }
            else
            {
                Print("Pas encore... Relis les modules si besoin (tape  cours ), puis retente :  examen  (nouveau serveur).");
            }
            ExamFinished?.Invoke(score, exam.Count, passed);
        }
    }
}
