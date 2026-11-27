using System;
using System.Linq;
using PatchRoom.Terminal;
class T {
  static void Main() {
    var t = new LinuxTraining(0);
    int mods = 0; t.ModuleCompleted += m => mods = m;
    string[] sol = {
      "pwd","ls","cd documents","ls","cd ..","ls -a","cd /tmp","cd ~",
      "mkdir rapports","touch rapports/notes.txt","echo \"Premier rapport\" > rapports/notes.txt","cat rapports/notes.txt","cp rapports/notes.txt rapports/copie.txt","mv rapports/copie.txt rapports/archive.txt","rm rapports/archive.txt",
      "cat logs/auth.log","head -n 3 logs/auth.log","tail -n 2 logs/auth.log","grep Failed logs/auth.log","grep -c Failed logs/auth.log","reponse 7","cat logs/auth.log | grep Accepted","reponse karim","wc -l logs/access.log",
      "ps","top","reponse 1337","kill 1337","crontab -l","crontab -d 2","rm /tmp/jeu_gratuit.sh",
      "whoami","sudo whoami","ls -l secrets","reponse b","chmod 600 secrets/motsdepasse.txt","ls -l secrets",
      "netstat","reponse 23","ufw deny 23","last","ufw deny 203.0.113.66","ufw status" };
    foreach (var c in sol) { t.Submit(c); }
    Console.WriteLine("modules done: " + mods + "  all=" + t.AllModulesDone);
    if (!t.AllModulesDone) { foreach (var l in t.Lines.Skip(Math.Max(0,t.Lines.Count-15))) Console.WriteLine(l); return; }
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
  }
}
