using System;

namespace PatchRoom.Missions
{
    // Format d'une mission dans un fichier JSON (Data/Resources/Missions/mission_XXX.json).
    // Ajouter une mission = écrire un nouveau JSON, sans toucher au code.
    // Les textes longs sont des tableaux de lignes (string[]) pour rester lisibles dans le JSON.

    [Serializable]
    public class MissionData
    {
        public string id;              // "001"
        public string title;           // "Compte de Karim"
        public TicketData ticket;
        public string[] role;          // "TON RÔLE / TON BUT"
        public MachineData machine;
        public ObjectiveData[] objectives;
        public WarningData[] warnings;
        public StepData[] steps;       // guide pas à pas pour débutants
        public string[] lesson;        // fiche de cours affichée à la fin
        public string[] debrief;       // résumé : incident, correction, vérification
        public bool requireInvestigation;  // exige aussi les étapes d'enquête avant de valider

        public int reward = 500;             // paiement en DH
        public float timeLimitMinutes;       // 0 = pas de chrono
        public string signature;             // prénom du client en bas de l'email
        public QuizData[] quiz;              // questions du rapport, posées après la mission
    }

    /// <summary>Question à choix multiple du rapport (answer = index de la bonne réponse, 0 = a).</summary>
    [Serializable]
    public class QuizData
    {
        public string question;
        public string[] choices;
        public int answer;
        public string explanation;
    }

    [Serializable]
    public class TicketData
    {
        public string from;
        public string priority;
        public string subject;          // objet de l'email (sinon : le titre)
        public string[] body;
    }

    [Serializable]
    public class MachineData
    {
        public string hostname;
        public UserData[] users;
        public FileData[] files;
        public ProcessData[] processes;     // programmes en cours (commande ps)
        public string[] cron;               // tâches planifiées (commande crontab -l)
        public PortData[] ports;            // ports ouverts (commande netstat)
        public FilePermData[] permissions;  // droits des fichiers (ls -l, chmod)
        public string[] logins;             // historique des connexions (commande last)
    }

    [Serializable]
    public class ProcessData
    {
        public int pid;
        public string user;
        public float cpu;
        public string command;
        public bool essential;        // service légitime : le tuer est une erreur
        public string respawnCron;    // relancé tant qu'une ligne cron contient ce texte...
        public string respawnFile;    // ...et que ce fichier existe encore
    }

    [Serializable]
    public class PortData
    {
        public int port;
        public string service;
        public string address;        // 0.0.0.0 = ouvert à tout Internet, 127.0.0.1 = local
    }

    [Serializable]
    public class FilePermData
    {
        public string file;
        public string mode;           // "644", "600"...
        public string owner;
    }

    [Serializable]
    public class UserData
    {
        public string name;
        public string password;
        public bool essential;
    }

    [Serializable]
    public class FileData
    {
        public string name;
        public string[] lines;
    }

    /// <summary>
    /// type = "passwordChanged" (user), "ipBlocked" (ip), "processKilled" (process : texte de la commande),
    ///        "fileDeleted" (file), "cronRemoved" (contains), "portBlocked" (port),
    ///        "fileMode" (file + mode), "userDeleted" (user), "portAllowed" (port).
    /// </summary>
    [Serializable]
    public class ObjectiveData
    {
        public string id;
        public string label;
        public string type;
        public string user;
        public string ip;
        public string process;
        public string file;
        public string contains;
        public int port;
        public string mode;
    }

    /// <summary>
    /// Avertissement pédagogique quand le joueur fait une erreur.
    /// when = "ipBlocked" : déclenché si le joueur bloque l'IP "value".
    /// when = "processKilled" : le joueur tue un processus dont la commande contient "value".
    /// when = "fileDeleted" : le joueur supprime le fichier "value".
    /// when = "userDeleted" : le joueur supprime l'utilisateur "value".
    /// </summary>
    [Serializable]
    public class WarningData
    {
        public string when;
        public string value;
        public string[] message;
    }

    [Serializable]
    public class StepData
    {
        public string title;
        public string instruction;
        public string[] explanation;   // affichée quand l'étape est réussie
        public string[] hints;         // 3 indices, du plus vague au plus précis
        public ConditionData doneWhen;
        public bool impliedByLater;    // true = considérée faite si une étape suivante est faite
    }

    /// <summary>
    /// type = "commandRun" (command), "fileRead" (file),
    ///        "grepFound" (file + mustContain : une ligne trouvée doit contenir tous ces mots),
    ///        "objective" (objective = id d'un objectif).
    /// </summary>
    [Serializable]
    public class ConditionData
    {
        public string type;
        public string command;
        public string file;
        public string[] mustContain;
        public string objective;
    }
}
