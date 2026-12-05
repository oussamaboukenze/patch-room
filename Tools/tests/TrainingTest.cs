using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using PatchRoom.Missions;
using PatchRoom.Terminal;
class T {
  static int Main() {
    var t = new LinuxTraining(0);
    int intros = 0; t.IntroCompleted += () => intros++;
    int mods = 0; t.ModuleCompleted += m => mods = m;
    t.Submit("pwd");
    t.Submit("examen");
    t.Submit("cat fichier-inexistant");
    if (intros != 0) return 1;
    t.Submit("cat logs/auth.log");
    if (intros != 1 || mods != 0) return 1;
    t.Submit("ls");
    if (!t.GuideText.Contains("EXERCICE 2/")) return 1;
    var resumed = new LinuxTraining(0, introDone: true);
    if (!resumed.GuideText.Contains("EXERCICE 2/")) return 1;
    resumed.Submit("pwd");
    resumed.Submit("rm logs/auth.log");
    resumed.Submit("recommencer");
    if (!resumed.GuideText.Contains("EXERCICE 2/")) return 1;
    resumed.Submit("cat logs/auth.log");
    if (!resumed.Lines.Any(line => line.Contains("Failed password"))) return 1;
    string[] sol = {
      "pwd","ls","cd documents","ls","cd ..","ls -a","cd /tmp","cd ~",
      "mkdir rapports","touch rapports/notes.txt","echo \"Premier rapport\" > rapports/notes.txt","cat rapports/notes.txt","cp rapports/notes.txt rapports/copie.txt","mv rapports/copie.txt rapports/archive.txt","rm rapports/archive.txt",
      "cat logs/auth.log","head -n 3 logs/auth.log","tail -n 2 logs/auth.log","grep Failed logs/auth.log","grep -c Failed logs/auth.log","reponse 7","cat logs/auth.log | grep Accepted","reponse karim","wc -l logs/access.log",
      "ps","top","reponse 1337","kill 1337","crontab -l","crontab -d 2","rm /tmp/jeu_gratuit.sh",
      "whoami","sudo whoami","ls -l secrets","reponse b","chmod 600 secrets/motsdepasse.txt","ls -l secrets",
      "netstat","reponse 23","ufw deny 23","last","ufw deny 203.0.113.66","ufw status" };
    foreach (var c in sol) { t.Submit(c); }
    Console.WriteLine("modules done: " + mods + "  all=" + t.AllModulesDone);
    if (!t.AllModulesDone || mods != 6 || intros != 1) { foreach (var l in t.Lines.Skip(Math.Max(0,t.Lines.Count-15))) Console.WriteLine(l); return 1; }
    t.Submit("examen");
    // lire les valeurs depuis le serveur d'examen, comme un joueur
    t.Submit("cd /var/log");
    t.Submit("grep -c Failed auth.log");
    string count = t.Lines[t.Lines.Count-1];
    t.Submit("grep Failed auth.log | head -n 1");
    string line = t.Lines[t.Lines.Count-1]; string ip = line.Split(' ').Last();
    t.Submit("reponse " + count); t.Submit("reponse " + ip); t.Submit("ufw deny " + ip);
    t.Submit("top"); string pid = t.Lines.First(l => l.Contains(".update-helper")).Trim().Split(' ')[0];
    t.Submit("kill " + pid); t.Submit("crontab -l"); t.Submit("crontab -d 2"); t.Submit("rm /tmp/.update-helper");
    t.Submit("mkdir ~/rapport"); t.Submit("echo \"incident clos\" > ~/rapport/resume.txt"); t.Submit("chmod 600 ~/cles.txt");
    bool passed=false; int score=-1; t.ExamFinished += (s,n,p)=>{score=s;passed=p;};
    t.Submit("terminer");
    Console.WriteLine($"exam score={score} passed={passed}");
    foreach (var l in t.Lines.Skip(Math.Max(0,t.Lines.Count-8))) Console.WriteLine(l);
    // quelques commandes en plus
    var u = new LinuxTraining(0); u.Submit("cat bienvenue.txt | wc -l"); u.Submit("grep -i failed logs/auth.log | sort | uniq | wc -l"); u.Submit("lss"); u.Submit("cd nimporte"); u.Submit("echo a >> x.txt"); u.Submit("echo b >> x.txt"); u.Submit("cat x.txt");
    Console.WriteLine(u.Complete("cat logs/au")); Console.WriteLine(u.Complete("cd doc"));
    foreach (var l in u.Lines.Skip(Math.Max(0,u.Lines.Count-12))) Console.WriteLine(l);
    return passed && score == 10 && TestFirstTicketResume() && TestGeneratedAccessComparison()
      && TestReportingInvestigation() && TestAccountInvestigation() ? 0 : 1;
  }

  static MissionData ReadMission(string id) {
    return JsonSerializer.Deserialize<MissionData>(
      File.ReadAllText($"Assets/_Project/Data/Resources/Missions/mission_{id}.json"),
      new JsonSerializerOptions { IncludeFields = true });
  }

  static bool TestFirstTicketResume() {
    var jsonOptions = new JsonSerializerOptions { IncludeFields = true };
    var data = ReadMission("001");
    var mission = new Mission(data);
    var shell = new TerminalShell(mission, showWelcome: false);
    shell.Submit("indice");
    shell.Submit("grep Accepted auth.log");
    shell.Submit("passwd karim");
    shell.Submit("Banane-Lune-42!");
    shell.Submit("Banane-Lune-42!");

    var resumed = new Mission(data);
    var resumedShell = new TerminalShell(resumed, showWelcome: false);
    resumed.Machine.Restore(JsonSerializer.Deserialize<VmSave>(
      JsonSerializer.Serialize(mission.Machine.Snapshot(), jsonOptions), jsonOptions));
    resumedShell.Guide.Restore(JsonSerializer.Deserialize<MissionGuideSave>(
      JsonSerializer.Serialize(shell.Guide.Snapshot(), jsonOptions), jsonOptions));
    if (!resumed.IsObjectiveDone("password") || resumed.IsComplete ||
        resumedShell.Guide.HintsUsed != 1 || resumedShell.Guide.CurrentStep != shell.Guide.CurrentStep) {
      Console.Error.WriteLine("Échec : le ticket repris a perdu sa progression.");
      return false;
    }

    int completions = 0;
    resumedShell.MissionCompleted += () => completions++;
    resumedShell.Submit("ufw deny 185.220.101.47");
    bool passed = resumed.IsComplete && completions == 1 &&
      resumedShell.Lines.Any(line => line.StartsWith("Vérification :"));
    Console.WriteLine("first ticket resumed and completed: " + passed);
    return passed;
  }

  static bool TestGeneratedAccessComparison() {
    var data = Enumerable.Range(10, 100).Select(MissionGenerator.Generate)
      .First(mission => mission.machine.files.Any(file => file.name == "bureau.log"));
    var mission = new Mission(data);
    var shell = new TerminalShell(mission, showWelcome: false);
    shell.Submit("ls");
    shell.Submit("grep Accepted auth.log");
    if (shell.Guide.CurrentStep != 1) return false;
    shell.Submit("cat bureau.log");
    bool passed = shell.Guide.CurrentStep == 3 && data.debrief.Length == 3 && data.quiz.Length == 3;
    Console.WriteLine("generated ticket compares both logs: " + passed);
    return passed;
  }

  static bool TestReportingInvestigation() {
    var mission = new Mission(ReadMission("011"));
    var shell = new TerminalShell(mission, showWelcome: false);
    shell.Submit("ufw deny 443");
    shell.Submit("ufw deny 5432");
    shell.Submit("chmod 600 /etc/reporting.conf");
    shell.Submit("cat changement.txt");
    shell.Submit("cat inventaire.txt");
    if (shell.HeaderDone != null) return false;
    shell.Submit("ufw allow 443");
    bool passed = shell.QuizActive && !mission.Machine.BlockedPorts.Contains(443);
    Console.WriteLine("reporting investigation preserves HTTPS: " + passed);
    return passed;
  }

  static bool TestAccountInvestigation() {
    var mission = new Mission(ReadMission("012"));
    var shell = new TerminalShell(mission, showWelcome: false);
    shell.Submit("userdel sauvegarde");
    shell.Submit("userdel partenaire");
    shell.Submit("chmod 600 /srv/passation.txt");
    shell.Submit("verifier");
    if (shell.HeaderDone != null || !shell.Lines.Any(line => line.Contains("Enquête à compléter"))) return false;
    shell.Submit("cat passation.txt");
    shell.Submit("cat auth.log");
    bool passed = shell.QuizActive && mission.Machine.UserExists("sauvegarde");
    Console.WriteLine("account investigation requires evidence and preserves backup account: " + passed);
    return passed;
  }
}
