using System;
using System.Collections.Generic;
using System.Linq;

namespace PatchRoom.Computer
{
    [Serializable]
    public class Email
    {
        public string from;
        public string subject;
        public string body;
        public string time;
        public bool read;
        public bool suspicious;   // ancien format (sauvegardes) : remplacé par phishing + link

        // Emails avec un lien : le joueur décide lui-même (signaler ou ouvrir)
        public string link;
        public bool phishing;
        public string clues;      // ce qu'il fallait remarquer
        public bool decided;
        public bool verdictGood;
        public string verdict;

        public int ticket;        // n° du ticket client (0 = email normal)
        public bool kept;         // "Garder" : protégé quand on supprime les emails lus
    }

    /// <summary>La boîte mail du PC. Les tickets des clients et les paiements arrivent ici.</summary>
    public class MailBox
    {
        readonly List<Email> emails = new List<Email>();

        public IReadOnlyList<Email> Emails => emails;
        public int UnreadCount => emails.Count(e => !e.read);
        public event Action<Email> Received;

        /// <summary>Remplace tous les emails (chargement d'une sauvegarde, sans notification).</summary>
        public void Restore(List<Email> saved)
        {
            emails.Clear();
            if (saved == null) return;
            foreach (var e in saved)
            {
                // Ancien format : l'email "iPhone gratuit" était juste marqué suspicious
                if (e.suspicious && string.IsNullOrEmpty(e.link))
                {
                    e.link = "http://iphone-gratuit-cadeau.xyz/login";
                    e.phishing = true;
                    e.clues = IphoneClues;
                }
                emails.Add(e);
            }
        }

        /// <summary>Supprime un email de la boîte.</summary>
        public void Remove(Email e) => emails.Remove(e);

        /// <summary>Supprime tous les emails qui correspondent ; renvoie combien ont été supprimés.</summary>
        public int RemoveAll(Predicate<Email> match) => emails.RemoveAll(match);

        public const string IphoneClues = "expéditeur inconnu (.xyz) ; cadeau trop beau ; urgence (10 minutes) ; demande ton email ET ton mot de passe.";

        /// <summary>Email avec un lien : vrai ou piège, c'est au joueur de décider.</summary>
        public Email AddWithLink(string from, string subject, string body, string link, bool phishing, string clues)
        {
            var mail = new Email
            {
                from = from, subject = subject, body = body + "\n\nLien : " + link,
                time = Core.DayCycle.NowText, link = link, phishing = phishing, clues = clues
            };
            emails.Insert(0, mail);
            Received?.Invoke(mail);
            return mail;
        }

        public Email Add(string from, string subject, string body, bool suspicious = false)
        {
            var mail = new Email
            {
                from = from,
                subject = subject,
                body = body,
                time = Core.DayCycle.NowText,
                suspicious = suspicious
            };
            emails.Insert(0, mail);   // le plus récent en haut
            Received?.Invoke(mail);
            return mail;
        }
    }
}
