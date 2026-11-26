using UnityEngine;
using PatchRoom.Computer;

namespace PatchRoom.Core
{
    /// <summary>
    /// Chaque lundi matin, le chef envoie l'évaluation de la semaine : une note de A à F,
    /// calculée avec les tickets réglés, en retard, annulés et les pièges de phishing.
    /// Bonne note = prime et réputation ; mauvaise note = avertissement.
    /// </summary>
    public static class WeeklyReview
    {
        public struct Result
        {
            public char grade;
            public int bonus, rep;
            public float ratio;
        }

        public static Result Compute(GameState s)
        {
            int handled = s.weekSolved + s.weekExpired;
            float ratio = handled == 0 ? 1f : s.weekSolved / (float)handled;
            // chaque piège évité aide un peu, chaque piège tombé fait mal
            float score = ratio - s.weekLate * 0.03f + s.weekPhishGood * 0.01f - s.weekPhishBad * 0.06f;
            char g = handled == 0 ? 'C' : score >= 0.92f ? 'A' : score >= 0.78f ? 'B' : score >= 0.6f ? 'C' : score >= 0.4f ? 'D' : 'F';
            var r = new Result { grade = g, ratio = ratio };
            switch (g)
            {
                case 'A': r.bonus = 1000; r.rep = 10; break;
                case 'B': r.bonus = 500; r.rep = 5; break;
                case 'C': r.bonus = 150; r.rep = 0; break;
                case 'D': r.bonus = 0; r.rep = -3; break;
                default: r.bonus = 0; r.rep = -10; break;
            }
            return r;
        }

        /// <summary>Envoie l'email du chef, verse la prime et remet les compteurs à zéro.</summary>
        public static void Send(GameState s, MailBox mail, int weekNumber)
        {
            var r = Compute(s);
            if (r.bonus > 0) s.Earn(r.bonus, Loc.R("Prime de la semaine {0} (note {1})", weekNumber, r.grade));
            s.reputation = Mathf.Max(0, s.reputation + r.rep);

            string comment;
            switch (r.grade)
            {
                case 'A': comment = Loc.Raw("Excellent travail ! Les clients ne parlent que de toi. Continue comme ça."); break;
                case 'B': comment = Loc.Raw("Très bonne semaine. Encore un peu plus de rapidité et c'est parfait."); break;
                case 'C': comment = Loc.Raw("Semaine correcte. Essaie de régler les tickets avant l'heure limite."); break;
                case 'D': comment = Loc.Raw("Semaine difficile. Trop de clients attendent : commence par les plus urgents (app Agenda)."); break;
                default: comment = Loc.Raw("AVERTISSEMENT : beaucoup de tickets perdus. Si ça continue, on ne pourra plus te confier de clients."); break;
            }

            string body = Loc.R("Bonjour,\n\nVoici ton évaluation de la semaine {0} :\n\n" +
                                "Tickets réglés : {1}\nDont en retard : {2}\nTickets perdus : {3}\n" +
                                "Pièges de phishing évités : {4}\nPièges tombés : {5}\n\nNOTE : {6}\n\n{7}\n\n", weekNumber,
                                s.weekSolved, s.weekLate, s.weekExpired, s.weekPhishGood, s.weekPhishBad, r.grade, comment) +
                          (r.bonus > 0 ? Loc.R("Prime versée sur ton compte : +{0} DH.", r.bonus) : "") +
                          (r.rep != 0 ? "\n" + Loc.R("Réputation : {0}{1}", r.rep > 0 ? "+" : "", r.rep) : "") +
                          "\n\n" + Loc.Raw("Ton chef, M. Chraibi");
            mail.Add("chef@patchroom.ma", Loc.R("Évaluation de la semaine {0} : note {1}", weekNumber, r.grade), body);
            s.Sms("PatchRoom", Loc.R("Ton évaluation de la semaine est arrivée : note {0}. Détails dans Mail.", r.grade));
            s.ResetWeek();
        }
    }
}
