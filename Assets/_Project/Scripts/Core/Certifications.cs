using System.Collections.Generic;
using System.Linq;

namespace PatchRoom.Core
{
    /// <summary>Une question d'examen : 3 réponses, une seule est juste.</summary>
    public class ExamQuestion
    {
        public string question;
        public string[] choices;
        public int answer;
        public string explanation;
    }

    /// <summary>
    /// Une certification : on achète la formation (app "Academy" du PC), on révise, puis on passe l'examen
    /// (5 questions, il en faut 4 justes ; un essai par jour). Réussie = paiement des missions plus élevé,
    /// plus de clients chaque jour, et réputation.
    /// </summary>
    public class Certification
    {
        public string id, name, shortName;
        public int price, minReputation;
        public float payBonus;          // ex. 0.10 = +10 % sur chaque mission
        public int repBonus;            // réputation en plus par mission
        public string[] course;         // fiche de révision
        public ExamQuestion[] questions;
    }

    public static class Certifications
    {
        public const int ExamSize = 5, PassMark = 4;

        static ExamQuestion Q(string q, string ok, string bad1, string bad2, string why) =>
            new ExamQuestion { question = q, choices = new[] { ok, bad1, bad2 }, answer = 0, explanation = why };

        public static readonly Certification[] All =
        {
            new Certification
            {
                id = "soc1", name = "SOC-1 : Analyste SOC", shortName = "SOC-1",
                price = 600, minReputation = 15, payBonus = 0.10f, repBonus = 0,
                course = new[]
                {
                    "Un SOC (Security Operations Center) surveille les systèmes et réagit aux alertes.",
                    "Les journaux (logs) racontent ce qui s'est passé : auth.log pour les connexions, access.log pour le site web.",
                    "Brute force = beaucoup d'essais de mot de passe depuis la même IP. On bloque l'IP et on change le mot de passe.",
                    "Un mot de passe fort : long, plusieurs mots, chiffres et symboles (ex. Soleil-Bleu-42!).",
                    "Phishing : faux email qui pousse à cliquer ou à donner ses codes. Vérifier l'expéditeur et le lien.",
                    "Toujours vérifier AVANT de bloquer : bloquer un vrai client ou un service essentiel coûte cher.",
                },
                questions = new[]
                {
                    Q("Dans auth.log, 200 'Failed password' depuis la même IP en 2 minutes, c'est :", "une attaque par force brute", "une mise à jour normale", "une panne de disque", "Beaucoup d'essais rapides depuis une seule IP = force brute."),
                    Q("Quelle est la première chose à faire contre une IP qui attaque en SSH ?", "la bloquer (ufw deny IP)", "redémarrer le serveur", "supprimer auth.log", "Bloquer stoppe l'attaque ; supprimer les journaux efface les preuves."),
                    Q("Lequel est le mot de passe le plus solide ?", "Tajine-Vert-2025!", "azerty123", "Mohamed1990", "Long, plusieurs mots, chiffres et symboles."),
                    Q("Un email 'Votre compte bancaire est bloqué, cliquez ici' venant de banque-secure-login.xyz est :", "du phishing", "un vrai message de la banque", "un spam sans danger", "Une adresse bizarre + urgence + lien = phishing."),
                    Q("À quoi sert un SOC ?", "surveiller et réagir aux incidents", "vendre des ordinateurs", "écrire des sites web", "Security Operations Center = surveillance et réaction."),
                    Q("Pourquoi lire les journaux avant de bloquer une IP ?", "pour ne pas bloquer un vrai client", "pour faire joli", "ce n'est pas utile", "Une erreur de blocage coupe un client ou un service."),
                    Q("Que contient access.log sur un serveur web ?", "les visites et requêtes du site", "les mots de passe", "les emails reçus", "Chaque requête HTTP y est notée (IP, page, code)."),
                    Q("La 2FA (double authentification), c'est :", "un code en plus du mot de passe", "deux mots de passe identiques", "un antivirus", "Même si le mot de passe fuit, il manque le 2e facteur."),
                },
            },
            new Certification
            {
                id = "ir2", name = "IR-2 : Réponse aux incidents", shortName = "IR-2",
                price = 1500, minReputation = 50, payBonus = 0.15f, repBonus = 1,
                course = new[]
                {
                    "Réponse à incident : 1) contenir (arrêter les dégâts), 2) éradiquer (supprimer la cause), 3) récupérer, 4) apprendre.",
                    "Persistance : le pirate laisse de quoi revenir (tâche cron, clé SSH, compte caché, service).",
                    "Un programme tué revient souvent tout seul : chercher la relance (crontab -l) et le fichier.",
                    "Ransomware : arrêter le chiffrement tout de suite, ne pas payer, restaurer depuis une sauvegarde hors ligne.",
                    "Garder les preuves (journaux, scripts) avant de nettoyer : elles servent pour comprendre et pour la justice.",
                    "Moindre privilège : chacun n'a que les accès dont il a besoin ; on supprime les comptes des personnes parties.",
                },
                questions = new[]
                {
                    Q("Dans quel ordre réagir à un incident ?", "contenir, éradiquer, récupérer", "récupérer, contenir, éradiquer", "éradiquer, puis attendre", "D'abord arrêter les dégâts, ensuite enlever la cause, puis remettre en marche."),
                    Q("Un mineur tué revient 5 minutes plus tard. Pourquoi ?", "une tâche cron le relance", "le processeur est trop lent", "kill ne marche jamais", "La persistance passe souvent par cron."),
                    Q("Face à un ransomware qui chiffre encore, on commence par :", "arrêter le programme", "payer la rançon", "éteindre l'écran", "Chaque seconde, d'autres fichiers sont chiffrés."),
                    Q("Pourquoi une sauvegarde doit-elle être hors ligne ?", "le ransomware ne peut pas la chiffrer", "elle est plus rapide", "elle prend moins de place", "Une sauvegarde branchée peut être chiffrée elle aussi."),
                    Q("Changer tous les mots de passe ne chasse pas le pirate. Pourquoi ?", "il a ajouté sa clé SSH", "les mots de passe sont trop longs", "le pare-feu est éteint", "Une clé SSH autorisée permet d'entrer sans mot de passe."),
                    Q("Un employé a quitté l'entreprise il y a 2 semaines. Son compte :", "doit être supprimé le jour du départ", "peut rester actif", "doit avoir plus de droits", "Un compte oublié est une porte ouverte."),
                    Q("Avant de supprimer le script d'un pirate, il faut :", "lire et garder la preuve", "le copier chez soi", "le lancer pour voir", "Les preuves aident à comprendre et à porter plainte."),
                    Q("Le 'moindre privilège', c'est :", "donner seulement les accès nécessaires", "donner root à tout le monde", "ne jamais donner d'accès", "Moins d'accès = moins de dégâts en cas de problème."),
                },
            },
            new Certification
            {
                id = "pt3", name = "PT-3 : Test d'intrusion", shortName = "PT-3",
                price = 3000, minReputation = 100, payBonus = 0.20f, repBonus = 2,
                course = new[]
                {
                    "Un test d'intrusion (pentest) attaque un système AVEC l'accord écrit du client, pour trouver les failles avant les pirates.",
                    "Injection SQL : le site colle ce que tape le visiteur dans sa requête. Correction : requêtes préparées.",
                    "Services exposés : une base de données ou telnet ouverts sur Internet sont des cibles faciles. Fermer les ports inutiles.",
                    "Fichiers sensibles : .env, config.php, sauvegardes .sql ne doivent jamais être lisibles par tous (chmod 600) ni téléchargeables.",
                    "Objets connectés : changer les mots de passe d'usine (admin/admin) et faire les mises à jour.",
                    "Le rapport final explique chaque faille, son risque et comment la corriger, avec des mots simples.",
                },
                questions = new[]
                {
                    Q("Qu'est-ce qui rend un test d'intrusion légal ?", "l'accord écrit du client", "un bon ordinateur", "le travailler la nuit", "Sans autorisation, c'est du piratage."),
                    Q("Quelle est la vraie correction d'une injection SQL ?", "les requêtes préparées", "changer de navigateur", "cacher la page", "Le texte du visiteur ne peut plus devenir du code SQL."),
                    Q("Un port 3306 (MySQL) ouvert à tout Internet :", "doit être fermé ou limité", "est normal", "accélère le site", "Une base exposée est attaquée en permanence."),
                    Q("Quels droits pour un fichier .env avec des mots de passe ?", "600 (seul le propriétaire)", "777 (tout le monde)", "644 (tout le monde lit)", "600 = lecture/écriture pour le propriétaire seulement."),
                    Q("Un boîtier caméra avec admin/admin sur telnet :", "changer le mot de passe et fermer telnet", "le débrancher pour toujours", "ne rien faire, c'est une caméra", "Les botnets testent ces mots de passe d'usine automatiquement."),
                    Q("Dans access.log, 'UNION SELECT' dans une adresse indique :", "une tentative d'injection SQL", "une visite normale", "une image trop grande", "UNION SELECT colle une requête du pirate."),
                    Q("Un bon rapport de pentest doit :", "expliquer chaque faille et sa correction", "être le plus technique possible", "rester secret pour le client", "Le client doit pouvoir comprendre et corriger."),
                    Q("Pourquoi remplacer FTP par SFTP ?", "SFTP chiffre la connexion", "FTP est payant", "SFTP est plus coloré", "FTP envoie le mot de passe en clair."),
                },
            },
        };

        public static Certification Get(string id) => All.FirstOrDefault(c => c.id == id);

        /// <summary>Tire 5 questions au hasard et mélange les réponses (la bonne n'est pas toujours la première).</summary>
        public static List<ExamQuestion> MakeExam(Certification c, System.Random rng)
        {
            var pool = c.questions.OrderBy(_ => rng.Next()).Take(ExamSize).ToList();
            var exam = new List<ExamQuestion>();
            foreach (var q in pool)
            {
                var order = Enumerable.Range(0, q.choices.Length).OrderBy(_ => rng.Next()).ToArray();
                exam.Add(new ExamQuestion
                {
                    question = q.question,
                    choices = order.Select(i => q.choices[i]).ToArray(),
                    answer = System.Array.IndexOf(order, q.answer),
                    explanation = q.explanation,
                });
            }
            return exam;
        }
    }
}
