using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using PatchRoom.Computer;
using PatchRoom.Missions;
using PatchRoom.Terminal;

namespace PatchRoom.Core
{
    /// <summary>Un ticket de la journée : un client, un problème, un paiement et une heure limite.</summary>
    public class Ticket
    {
        public int number;            // n° du ticket = n° de mission (1, 2, 3...)
        public int pay;               // en DH
        public float deadline;        // minutes depuis minuit (ex. 16h = 960)
        public bool done, expired, late;
        public bool paid;             // le joueur a cliqué "Encaisser"
        public bool personal;         // attaque contre TON PC (événement imprévu) : pas payé, mais grave si pas réglé
        public int reward, rep;       // calculés quand la mission est réglée
        public string notes = "";     // détails (retard, mode expert...)
        public Mission mission;
        public string missionFile;
        public TerminalShell shell;   // créé quand on commence à travailler dessus
        public MissionGuideSave savedGuide;
        public bool quizPending;
        public int quizIndex, quizCorrect;

        public bool Open => !done && !expired;
        public bool ToCash => done && !paid;
        public string Client => mission.Data.ticket.from;
        public string Subject => string.IsNullOrEmpty(mission.Data.ticket.subject) ? mission.Data.title : mission.Data.ticket.subject;
    }

    /// <summary>Format de sauvegarde d'un ticket.</summary>
    [Serializable]
    public class TicketSave
    {
        public int number, pay;
        public float deadline;
        public bool done, expired, late;
        public bool paid;
        public int reward, rep;
        public string notes;
        public bool personal;
        public string missionFile;
        public VmSave machine;
        public MissionGuideSave guide;
        public bool quizPending;
        public int quizIndex, quizCorrect;
    }

    /// <summary>
    /// Les tickets de la journée : chaque matin, 2 à 5 clients écrivent (chacun avec son paiement et son heure limite).
    /// Dans Mail, "Travailler sur ce ticket" choisit celui qui s'affiche dans le Terminal.
    /// En retard = paiement réduit. Pas fini le soir = ticket expiré (réputation en baisse).
    /// Les missions écrites à la main (JSON) précèdent les missions générées (MissionGenerator).
    /// </summary>
    public class MissionManager : MonoBehaviour
    {
        public string[] missionFiles = { "mission_001", "mission_002", "mission_003", "mission_004", "mission_005", "mission_006",
                                         "mission_007", "mission_008", "mission_009", "mission_010", "mission_011", "mission_012" };
        public float latePenalty = 0.4f;          // -40 % de paiement si en retard
        public int quizBonusPerAnswer = 50;
        public int expiredPenalty = 5;            // réputation perdue par ticket non traité

        [NonSerialized] public GameState state;
        [NonSerialized] public MailBox mail;
        [NonSerialized] public TerminalView view;
        [NonSerialized] public Life.NeedsSystem needs;
        [NonSerialized] public DayCycle day;

        public readonly List<Ticket> Today = new List<Ticket>();
        public Ticket ActiveTicket { get; private set; }
        public int NextNumber { get; private set; } = 1;
        public int Completed { get; private set; }

        public Mission Current => ActiveTicket?.mission;
        public TerminalShell Shell => ActiveTicket?.shell;
        public bool Active => ActiveTicket != null && ActiveTicket.Open;

        public event Action<Mission> MissionCompleted;
        /// <summary>Un client vient d'écrire (nouveau ticket dans Mail).</summary>
        public event Action<Ticket> TicketArrived;

        /// <summary>Journée de travail : les clients écrivent entre 8:00 et 18:00.</summary>
        public const float WorkStart = 8f * 60f, WorkEnd = 18f * 60f;

        /// <summary>Heures (en minutes) où les prochains clients vont écrire aujourd'hui.</summary>
        public readonly List<float> Pending = new List<float>();

        /// <summary>Vrai s'il reste des clients qui peuvent encore écrire aujourd'hui.</summary>
        public bool MoreToCome => Pending.Count > 0;

        readonly System.Random rng = new System.Random();

        /// <summary>Les tickets "ton PC est attaqué" ont des numéros à partir de 900 (ils ne comptent pas dans la suite des missions).</summary>
        public const int PersonalBase = 900;
        public string[] personalFiles = { "mission_perso_001", "mission_perso_002" };

        Mission LoadMission(int number, string missionFile = null)
        {
            if (number >= PersonalBase) return MissionLoader.Load(personalFiles[(number - PersonalBase) % personalFiles.Length]);
            if (!string.IsNullOrEmpty(missionFile)) return MissionLoader.Load(missionFile);
            return new Mission(MissionGenerator.Generate(number - 1));
        }

        // ---------- Journée ----------

        /// <summary>Un nouveau jour commence : les tickets d'hier non faits expirent, de nouveaux clients écrivent.</summary>
        public void StartDay(int dayNumber)
        {
            foreach (var t in Today.Where(x => x.ToCash).ToList()) CashIn(t, automatic: true);

            var expired = Today.Where(t => t.Open && !t.personal).ToList();
            foreach (var t in expired)
            {
                t.expired = true;
                state.weekExpired++;
                state.reputation = Mathf.Max(0, state.reputation - expiredPenalty);
                mail.Add(t.Client, $"Ticket #{t.number:000} annulé",
                    $"Bonjour,\n\nPersonne n'a réglé notre problème hier. Nous avons fait appel à quelqu'un d'autre.\n" +
                    $"Très déçu(e)...\n\n{Signature(t.mission)}\n\n(Réputation -{expiredPenalty})");
            }

            Today.Clear();
            ActiveTicket = null;
            // Plus ta réputation monte, plus il y a de clients (3 à 7 par jour ; 3 le premier jour).
            // Le week-end (samedi, dimanche) : seulement 1 ou 2 urgences.
            bool weekend = (dayNumber - 1) % 7 >= 5;
            int count = dayNumber == 1 ? 3
                      : weekend ? 1 + rng.Next(2)
                      : Mathf.Clamp(3 + state.reputation / 30 + rng.Next(3) + state.certs.Count, 3, 8);   // chaque certification attire des clients
            if (!state.CanWork) { Pending.Clear(); return; }   // pas de client avant la formation Linux
            ScheduleArrivals(count, dayNumber);
            CheckArrivals();   // ceux qui écrivent dès 8:00
        }

        /// <summary>
        /// La certification débloque le ticket d'introduction pendant les heures de travail.
        /// </summary>
        public void StartAfterTraining()
        {
            if (!state.CanWork || day == null || day.Minutes < WorkStart || day.Minutes >= WorkEnd || NextNumber != 1) return;
            Pending.Clear();
            float now = day.Minutes;
            Pending.Add(now);
            if (now <= WorkEnd - 90f)
            {
                Pending.Add(Mathf.Lerp(now + 40f, WorkEnd - 30f, 0.35f + (float)rng.NextDouble() * 0.2f));
                Pending.Add(Mathf.Lerp(now + 60f, WorkEnd - 15f, 0.7f + (float)rng.NextDouble() * 0.3f));
            }
            Pending.Sort();
            CheckArrivals();
        }

        /// <summary>
        /// Choisit à quelles heures les clients vont écrire, comme dans la vraie vie :
        /// au hasard entre 8:00 et 18:00, avec 1 ou 2 "coups de rush" où plusieurs clients écrivent dans la même heure,
        /// et parfois 2 heures sans rien.
        /// </summary>
        void ScheduleArrivals(int count, int dayNumber)
        {
            Pending.Clear();
            var times = new List<float>();
            if (dayNumber == 1) times.Add(WorkStart + 2f);   // premier jour : le 1er client écrit tout de suite

            int rushCount = rng.Next(1, 3);
            var rushes = new List<float>();
            for (int i = 0; i < rushCount; i++) rushes.Add(Mathf.Lerp(9.5f, 16f, (float)rng.NextDouble()) * 60f);

            while (times.Count < count)
            {
                float t = rng.NextDouble() < 0.5
                    ? rushes[rng.Next(rushes.Count)] + (float)(rng.NextDouble() * 70.0 - 35.0)   // pendant un rush
                    : Mathf.Lerp(WorkStart + 10f, WorkEnd - 20f, (float)rng.NextDouble());       // n'importe quand
                times.Add(Mathf.Clamp(t, WorkStart + 5f, WorkEnd - 15f));
            }
            times.Sort();
            Pending.AddRange(times);
        }

        /// <summary>Les clients dont l'heure est arrivée écrivent maintenant.</summary>
        void CheckArrivals()
        {
            if (day == null || !state.CanWork) return;
            if (Outage.NoInternet) return;   // pas d'internet : les emails arriveront quand la connexion revient
            while (Pending.Count > 0 && day.Minutes >= Pending[0])
            {
                float arrival = Pending[0];
                Pending.RemoveAt(0);
                var t = CreateTicket(NextNumber++, arrival);
                if (t == null) continue;
                Today.Add(t);
                // On passe au nouveau ticket seulement si on ne travaille sur rien (et pas pendant le rapport/quiz)
                bool busyWithQuiz = Shell != null && Shell.QuizActive;
                if (!busyWithQuiz && (ActiveTicket == null || !ActiveTicket.Open)) Select(t.number);
                TicketArrived?.Invoke(t);
            }
        }

        Ticket CreateTicket(int number, float arrival)
        {
            string missionFile = number <= missionFiles.Length ? missionFiles[number - 1] : null;
            var m = LoadMission(number, missionFile);
            if (m == null) return null;

            // Heure limite : entre 2 h 30 et 4 h 30 après l'email (le 1er ticket du jeu laisse toute la journée)
            float now = Mathf.Max(arrival, day != null ? day.Minutes : arrival);
            float deadline = number == 1 ? 20f * 60f
                : Mathf.Min(21.5f * 60f, now + 150f + (float)rng.NextDouble() * 120f);
            // PC plus puissant (tour d'atelier) : plus de temps avant l'heure limite
            float timeMult = state != null ? state.TicketTimeMultiplier : 1f;
            if (number != 1 && timeMult > 1f)
                deadline = Mathf.Min(21.5f * 60f, now + (deadline - now) * timeMult);
            var t = new Ticket
            {
                number = number,
                mission = m,
                missionFile = missionFile,
                pay = m.Data.reward > 0 ? m.Data.reward : 500,
                deadline = Mathf.Max(now + 120f, Mathf.Round(deadline / 30f) * 30f)
            };
            SendTicketEmail(t);
            return t;
        }

        void SendTicketEmail(Ticket t)
        {
            var m = t.mission;
            var e = mail.Add(m.Data.ticket.from, $"Ticket #{t.number:000} : {t.Subject}  -  {t.pay} DH, avant {DayCycle.Format(t.deadline)}",
                string.Join("\n", m.Data.ticket.body) + "\n\n" + Signature(m) + "\n\n" +
                "------------------------------------------\n" +
                $"PAIEMENT : {t.pay} DH      À RÉGLER AVANT : {DayCycle.Format(t.deadline)} (aujourd'hui)\n" +
                $"En retard = -{Mathf.RoundToInt(latePenalty * 100)} %. Pas réglé ce soir = ticket perdu.\n\n" +
                "Clique sur 'Travailler sur ce ticket', puis ouvre le Terminal (>_).");
            e.ticket = t.number;
        }

        /// <summary>Choisit le ticket affiché dans le Terminal.</summary>
        public void Select(int number)
        {
            var t = Today.FirstOrDefault(x => x.number == number);
            if (t == null) return;
            if (t.shell == null)
            {
                t.shell = new TerminalShell(t.mission, showWelcome: t.number == 1 && t.savedGuide == null,
                    expert: state.expertMode && t.number != 1);
                if (t.savedGuide != null)
                {
                    t.shell.Guide.Restore(t.savedGuide);
                    t.savedGuide = null;
                }
                var captured = t;
                if (!t.done)   // ticket déjà réglé (partie chargée) : on ne repaie pas
                {
                    t.shell.MissionCompleted += () => OnMissionCompleted(captured);
                    t.shell.QuizFinished += (c, n) => OnQuizFinished(captured, c, n);
                }
                else if (t.quizPending)
                {
                    t.shell.QuizFinished += (c, n) => OnQuizFinished(captured, c, n);
                    t.shell.ResumeQuiz(t.quizIndex, t.quizCorrect);
                    t.quizPending = false;
                }
            }
            ActiveTicket = t;
            view.Shell = t.shell;
            view.Mission = t.mission;
        }

        public Ticket Find(int number) => Today.FirstOrDefault(t => t.number == number);

        void Update()
        {
            if (day == null) return;
            CheckArrivals();
            foreach (var t in Today)
            {
                if (!t.Open || t.late || day.Minutes <= t.deadline) continue;
                t.late = true;
                if (t.personal) { PersonalFailed(t); continue; }
                if (t == ActiveTicket) Sfx.Play("error");
                mail.Add(t.Client, $"RE: Ticket #{t.number:000} - toujours rien ?!",
                    $"Bonjour,\n\nIl est {day.Clock} et le problème n'est toujours pas réglé.\n" +
                    $"Je paierai {Mathf.RoundToInt(latePenalty * 100)} % de moins, et seulement si c'est fait AUJOURD'HUI.\n\n{Signature(t.mission)}");
            }
        }

        // ---------- Fin d'une mission ----------

        void OnMissionCompleted(Ticket t)
        {
            var m = t.mission;
            t.done = true;
            if (t.personal) { PersonalSolved(t); return; }
            Completed++;

            int reward = t.pay;
            int rep = t.shell.Guide.HintsUsed == 0 ? 15 : 10;
            if (t.late)
            {
                reward = Mathf.RoundToInt(reward * (1f - latePenalty));
                rep = 3;
            }

            bool expert = !t.shell.Guide.WasEverEnabled;
            if (expert) { reward = Mathf.RoundToInt(reward * 1.3f); rep += 3; }

            float toolPayMult = state != null ? state.MissionPayMultiplier : 1f;
            int toolRep = state != null ? state.MissionRepBonus : 0;
            if (toolPayMult > 1f) reward = Mathf.RoundToInt(reward * toolPayMult);
            rep += toolRep;

            bool smelly = needs != null && needs.hygiene < 5f;
            if (smelly) rep = Mathf.Max(0, rep - 3);

            t.reward = reward;
            t.rep = rep;
            state.weekSolved++;
            if (t.late) state.weekLate++;
            t.notes = "";
            if (t.late) t.notes += $"\nAttention : tu as dépassé l'heure limite, le client paie {Mathf.RoundToInt(latePenalty * 100)} % de moins.\n";
            if (expert) t.notes += "\nMODE EXPERT : mission réussie sans le guide. Paiement +30 %, réputation +3 !\n";
            if (toolPayMult > 1f || toolRep > 0)
            {
                int pct = Mathf.RoundToInt((toolPayMult - 1f) * 100f);
                t.notes += $"\nMATÉRIEL (PatchStore) : {(pct > 0 ? $"paiement +{pct} % " : "")}{(toolRep > 0 ? $"réputation +{toolRep}" : "")}\n";
            }
            if (smelly) t.notes += "\nPS : pendant la visio, le client a trouvé que tu avais l'air... négligé. Réputation -3. Pense à la douche !\n";
            Sfx.Play("success");

            Debug.Log($"[PatchRoom] Ticket #{t.number:000} réglé : {reward} DH à encaisser");
            MissionCompleted?.Invoke(m);
        }

        /// <summary>Le joueur clique "Encaisser" : le client paie, la réputation monte.</summary>
        public void CashIn(Ticket t, bool automatic = false)
        {
            if (t == null || !t.ToCash) return;
            t.paid = true;

            string oldTitle = state.Title;
            state.reputation += t.rep;
            state.Earn(t.reward, $"Paiement ticket #{t.number:000}");
            Sfx.Play("success");

            string body = $"Bonjour,\n\nLe client a bien reçu ta facture et a payé. Bravo !\n" +
                          $"{t.reward} DH ont été versés sur ton compte (voir l'application Banque).\n" + t.notes;
            if (automatic) body += "\n(Facture envoyée automatiquement : tu avais oublié d'encaisser hier.)\n";
            var m = t.mission;
            if (!automatic && m.Data.quiz != null && m.Data.quiz.Length > 0 && t.shell != null && t.shell.QuizActive)
                body += $"\nN'oublie pas le RAPPORT dans le Terminal : +{quizBonusPerAnswer + state.QuizBonusExtra} DH par bonne réponse.\n";
            body += $"\nRéputation : +{t.rep} (total {state.reputation}). Ton titre : {state.Title}.\n";
            if (state.Title != oldTitle) body += $"PROMOTION ! Tu passes {state.Title} !\n";
            int left = Today.Count(x => x.Open);
            if (!automatic)
                body += left > 0 ? $"\nIl te reste {left} ticket(s) aujourd'hui : regarde tes emails.\n"
                                 : "\nTous les tickets du jour sont réglés ! Repose-toi : de nouveaux clients écriront demain matin.\n";
            body += "\nLa comptabilité de Patch Room";
            mail.Add("compta@patchroom.ma", $"Paiement reçu - ticket #{t.number:000} (+{t.reward} DH)", body);
            CashedIn?.Invoke(t);
        }

        public event Action<Ticket> CashedIn;

        void OnQuizFinished(Ticket t, int correct, int total)
        {
            if (correct > 0)
            {
                int bonus = correct * (quizBonusPerAnswer + state.QuizBonusExtra);
                state.reputation += correct * 2;
                state.Earn(bonus, $"Bonus rapport #{t.number:000} ({correct}/{total})");
                Sfx.Play("success", 0.6f);
                mail.Add("compta@patchroom.ma", $"Bonus rapport - ticket #{t.number:000}",
                    $"Le client a adoré ton rapport ({correct}/{total} bonnes réponses).\n" +
                    $"Bonus versé : {bonus} DH. Réputation +{correct * 2}.\n\nLa comptabilité de Patch Room");
            }
        }

        // ---------- Attaque contre ton propre PC (événement imprévu) ----------

        /// <summary>
        /// Ton PC est attaqué : un ticket urgent (non payé) arrive. Pas réglé avant l'heure limite =
        /// le pirate vole de l'argent sur ton compte. Renvoie le ticket créé (null s'il y en a déjà un aujourd'hui).
        /// </summary>
        public Ticket InjectPersonal(int variant, float minutesToFix)
        {
            if (day == null || Today.Any(x => x.personal)) return null;
            int number = PersonalBase + Mathf.Abs(variant) % personalFiles.Length;
            var m = LoadMission(number);
            if (m == null) return null;
            // Antivirus Pro (+60 min) et PC plus puissant (multiplicateur de temps)
            float fixTime = minutesToFix + (state != null ? state.PersonalFixTimeBonus : 0f);
            float fixMult = state != null ? state.TicketTimeMultiplier : 1f;
            var t = new Ticket { number = number, mission = m, pay = 0, personal = true, deadline = day.Minutes + fixTime * fixMult };
            var e = mail.Add(m.Data.ticket.from, $"URGENT : {t.Subject}  -  à régler avant {DayCycle.Format(t.deadline)}",
                string.Join("\n", m.Data.ticket.body) + "\n\n------------------------------------------\n" +
                $"C'EST TON PROPRE PC : pas de paiement, mais si ce n'est pas réglé avant {DayCycle.Format(t.deadline)},\n" +
                "le pirate peut voler de l'argent sur ton compte.\n\nClique sur 'Travailler sur ce ticket', puis ouvre le Terminal (>_).");
            e.ticket = t.number;
            Today.Add(t);
            bool busyWithQuiz = Shell != null && Shell.QuizActive;
            if (!busyWithQuiz && (ActiveTicket == null || !ActiveTicket.Open)) Select(t.number);
            TicketArrived?.Invoke(t);
            return t;
        }

        void PersonalSolved(Ticket t)
        {
            t.paid = true;   // rien à encaisser
            t.reward = 0;
            t.rep = 5;
            state.reputation += t.rep;
            Sfx.Play("success");
            mail.Add("alerte@antivirus-pc.local", "Ton PC est protégé",
                "Bravo ! La menace est supprimée et ton PC est de nouveau sûr.\n\n" +
                "Un analyste qui protège bien ses propres machines inspire confiance : réputation +5.\n\nTon antivirus");
            MissionCompleted?.Invoke(t.mission);
        }

        void PersonalFailed(Ticket t)
        {
            t.expired = true;
            int stolen = Mathf.Min(state.money, 300 + rng.Next(5) * 100);
            // Sauvegarde cloud : la moitié de l'argent volé est récupérée
            if (state.PersonalTheftMultiplier < 1f) stolen = Mathf.RoundToInt(stolen * state.PersonalTheftMultiplier);
            if (stolen > 0) state.Debit(stolen, Loc.Raw("Virement frauduleux (PC piraté)"));
            state.reputation = Mathf.Max(0, state.reputation - 5);
            Sfx.Play("error");
            mail.Add("alerte@antivirus-pc.local", "TROP TARD : ton PC a été utilisé par le pirate",
                $"Le pirate a eu le temps d'utiliser ton PC.\n\n" +
                (stolen > 0 ? $"Un virement frauduleux de {stolen} DH est parti de ton compte.\n" : "") +
                "Réputation -5.\n\nLa prochaine fois, règle les alertes sur ton propre PC en priorité !\n\nTon antivirus");
            state.Sms(Loc.Raw("Banque"), Loc.R("Virement de {0} DH effectué depuis ton compte. Ce n'est pas toi ? Ton PC a été piraté.", stolen));
        }

        /// <summary>Coupure de courant : les clients comprennent, l'heure limite des tickets ouverts est repoussée.</summary>
        public void ExtendDeadlines(float minutes)
        {
            foreach (var t in Today)
                if (t.Open && !t.late) t.deadline = Mathf.Min(23.5f * 60f, t.deadline + minutes);
        }

        static string Signature(Mission m) => string.IsNullOrEmpty(m.Data.signature) ? "Le client" : m.Data.signature;

        // ---------- Textes affichés ----------

        /// <summary>Texte à droite de la barre des objectifs du Terminal.</summary>
        public string TimerText
        {
            get
            {
                var t = ActiveTicket;
                if (t == null || !t.Open) return "";
                if (t.late) return $"EN RETARD (avant {DayCycle.Format(t.deadline)})";
                return $"{t.pay} DH - avant {DayCycle.Format(t.deadline)}";
            }
        }

        /// <summary>Rappel en haut de l'écran quand on se promène dans le logement.</summary>
        public string ReminderText
        {
            get
            {
                int open = Today.Count(t => t.Open), done = Today.Count(t => t.done);
                var toCash = Today.FirstOrDefault(t => t.ToCash);
                // Textes traduits (Loc.R) : ils sont mis en forme au moment de l'affichage
                if (!state.CanWork)
                    return Loc.R("Formation Linux : module {0}/6. Au PC, ouvre l'icône Formation (pas de clients avant l'examen).", Mathf.Min(6, state.trainingModule + 1));
                if (toCash != null) return Loc.R("Ticket #{0:000} réglé ! Au PC : Mail > 'Encaisser {1} DH'", toCash.number, toCash.reward);
                if (Shell != null && Shell.QuizActive) return Loc.R("Ticket #{0:000} réglé ! Finis le RAPPORT au PC (bonus)", ActiveTicket.number);
                if (open == 0 && MoreToCome)
                    return Loc.R("Tickets du jour : {0}/{1} réglés. D'autres clients peuvent écrire jusqu'à 18:00 : surveille ton téléphone.", done, Today.Count);
                if (open == 0)
                    return Today.Count == 0 ? Loc.Raw("Pas de ticket aujourd'hui.") : Loc.R("Tickets du jour : {0}/{1} réglés. Va dormir pour passer à demain !", done, Today.Count);
                var next = Today.Where(t => t.Open).OrderBy(t => t.deadline).First();
                return Loc.R("Tickets du jour : {0}/{1} réglés - prochain : #{2:000} avant {3}", done, Today.Count, next.number, DayCycle.Format(next.deadline)) +
                       (next.late ? Loc.Raw("  (EN RETARD)") : "");
            }
        }

        // ---------- Sauvegarde ----------

        public List<TicketSave> SaveTickets() => Today.Select(t => new TicketSave
        {
            number = t.number, pay = t.pay, deadline = t.deadline, done = t.done, expired = t.expired, late = t.late,
            paid = t.paid, reward = t.reward, rep = t.rep, notes = t.notes, personal = t.personal, missionFile = t.missionFile,
            machine = t.Open ? t.mission.Machine.Snapshot() : null,
            guide = t.Open ? t.shell?.Guide.Snapshot() ?? t.savedGuide : null,
            quizPending = t.done && (t.shell != null ? t.shell.QuizActive : t.quizPending),
            quizIndex = t.shell != null && t.shell.QuizActive ? t.shell.QuizIndex : t.quizIndex,
            quizCorrect = t.shell != null && t.shell.QuizActive ? t.shell.QuizCorrect : t.quizCorrect
        }).ToList();

        public int ActiveNumber => ActiveTicket?.number ?? 0;

        /// <summary>Recharge les tickets, leurs machines et la progression du guide.</summary>
        public void Restore(List<TicketSave> saved, int activeNumber, int nextNumber, int completed, List<float> pending = null)
        {
            Today.Clear();
            Pending.Clear();
            if (pending != null) Pending.AddRange(pending.OrderBy(x => x));
            NextNumber = Mathf.Max(1, nextNumber);
            Completed = completed;
            foreach (var s in saved ?? new List<TicketSave>())
            {
                if (s.number < 1) continue;
                // Avant l'enregistrement du fichier source, seuls les tickets 001 à 010 étaient écrits à la main.
                string missionFile = s.missionFile;
                if (string.IsNullOrEmpty(missionFile) && s.number <= 10 && s.number <= missionFiles.Length)
                    missionFile = missionFiles[s.number - 1];
                var m = LoadMission(s.number, missionFile);
                if (m == null) continue;
                m.Archived = s.done;
                if (s.machine != null && s.machine.nextPid > 0) m.Machine.Restore(s.machine);
                // Anciennes sauvegardes : un ticket "done" sans montant était déjà payé
                bool paid = s.paid || (s.done && s.reward <= 0);
                Today.Add(new Ticket { number = s.number, mission = m, pay = s.pay, deadline = s.deadline, done = s.done, expired = s.expired, late = s.late,
                                       paid = paid, reward = s.reward, rep = s.rep, notes = s.notes ?? "", personal = s.personal || s.number >= PersonalBase,
                                       missionFile = missionFile, savedGuide = s.guide != null && s.guide.captured ? s.guide : null,
                                       quizPending = s.done && s.quizPending, quizIndex = s.quizIndex, quizCorrect = s.quizCorrect });
            }
            var active = Today.FirstOrDefault(t => t.number == activeNumber && (t.Open || t.quizPending))
                      ?? Today.FirstOrDefault(t => t.Open || t.quizPending)
                      ?? Today.LastOrDefault();
            if (active != null) Select(active.number);
        }
    }
}
