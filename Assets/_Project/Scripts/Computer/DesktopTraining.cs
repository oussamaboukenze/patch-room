using UnityEngine;
using PatchRoom.Core;
using PatchRoom.Terminal;

namespace PatchRoom.Computer
{
    /// <summary>
    /// Appli "Formation" du PC : la formation Linux (6 modules + examen) dans un terminal d'entraînement.
    /// Les modules et l'examen débloquent le Terminal et les clients.
    /// </summary>
    public partial class DesktopUI
    {
        LinuxTraining training;
        TerminalView trainingView;
        GUIStyle trainingTitle, trainingStatus;
        static readonly Color TrainingBackground = new Color32(16, 25, 36, 255);
        static readonly Color TrainingAccent = new Color32(97, 212, 178, 255);
        static readonly Color TrainingTrack = new Color32(48, 63, 82, 255);

        void EnsureTraining()
        {
            if (training != null) return;
            training = new LinuxTraining(state.trainingModule, state.trainingIntroDone);
            training.IntroCompleted += () =>
            {
                state.trainingIntroDone = true;
                GetComponentInParent<SaveSystem>()?.Save();
            };
            training.ModuleCompleted += m =>
            {
                state.trainingModule = Mathf.Max(state.trainingModule, m);
                Sfx.Play("success", 0.5f);
                GetComponentInParent<SaveSystem>()?.Save();
            };
            training.ExamFinished += OnLinuxExam;
            trainingView = gameObject.AddComponent<TerminalView>();
            trainingView.Shell = training;
            trainingView.ShowObjectives = false;
        }

        void TrainingFocus()
        {
            EnsureTraining();
            trainingView.Focus();
        }

        void TrainingKeyboard(Event e)
        {
            EnsureTraining();
            trainingView.HandleKeyboard(e);
        }

        void DrawTraining(Rect r)
        {
            EnsureTraining();
            if (trainingTitle == null)
            {
                trainingTitle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 19, fontStyle = FontStyle.Bold, clipping = TextClipping.Clip
                };
                trainingTitle.normal.textColor = new Color32(235, 243, 251, 255);
                trainingStatus = new GUIStyle(trainingTitle) { fontSize = 13, fontStyle = FontStyle.Normal };
                trainingStatus.normal.textColor = new Color32(179, 197, 219, 255);
            }

            const float pad = 16;
            const float header = 82;
            const float toolbar = 47;
            var score = training.ExamScore;
            string title = training.InExam ? Loc.T("Examen final")
                : state.linuxCertified ? Loc.T("Certification Linux")
                : training.AllModulesDone ? Loc.T("Examen final") : training.ModuleTitle;
            string status = training.InExam ? Loc.F("{0}/{1} tâches validées · seuil {2}/{1}",
                    training.ExamTasksDone, training.ExamTaskCount, LinuxTraining.PassingScore)
                : score.HasValue ? Loc.F("Résultat de l'examen : {0}/{1}", score.Value, training.ExamTaskCount)
                : state.linuxCertified ? Loc.T("Certification obtenue · Terminal disponible")
                : training.AllModulesDone ? Loc.T("Tous les modules sont terminés. L'examen est disponible.")
                : Loc.F("Module {0}/{1}", training.ModuleIndex + 1, training.ModuleCount);

            FillTrainingRect(new Rect(r.x, r.y, r.width, header), TrainingBackground);
            GUI.Label(new Rect(r.x + pad, r.y + 9, r.width - pad * 2, 28), title, trainingTitle);
            GUI.Label(new Rect(r.x + pad, r.y + 39, r.width - pad * 2, 22), status, trainingStatus);

            int count = training.InExam ? training.ExamTaskCount : training.ModuleCount;
            int complete = training.InExam ? training.ExamTasksDone : training.ModuleIndex;
            const float gap = 4;
            float segment = (r.width - pad * 2 - (count - 1) * gap) / count;
            for (int i = 0; i < count; i++)
                FillTrainingRect(new Rect(r.x + pad + i * (segment + gap), r.y + 65, segment, 4),
                    i < complete ? TrainingAccent : TrainingTrack);

            trainingView.DrawIn(new Rect(r.x, r.y + header, r.width, r.height - header - toolbar));
            var buttons = new Rect(r.x, r.yMax - toolbar, r.width, toolbar);
            FillTrainingRect(buttons, TrainingBackground);
            DrawTrainingActions(buttons);
        }

        void DrawTrainingActions(Rect row)
        {
            const float gap = 8, pad = 16;
            float width = Mathf.Min(236, (row.width - pad * 2 - gap) / 2);
            var primary = new Rect(row.x + pad, row.y + 8, width, 30);
            var secondary = new Rect(primary.xMax + gap, primary.y, width, primary.height);

            if (training.InExam)
            {
                TrainingAction(primary, "Voir les tâches", "examen");
                TrainingAction(secondary, "Rendre l'examen", "terminer");
            }
            else if (state.linuxCertified)
            {
                if (UIButton.Draw(primary, Loc.T("Aller aux tickets"), buyButton))
                {
                    Open(App.Mail);
                    var ticket = FirstOpenTicketEmail();
                    if (ticket != null) Select(ticket);
                }
            }
            else if (training.AllModulesDone)
            {
                TrainingAction(primary, training.ExamScore.HasValue ? "Retenter l'examen" : "Commencer l'examen", "examen");
            }
            else
            {
                TrainingAction(primary, "Revoir le cours", "cours");
                TrainingAction(secondary, "Demander un indice", "indice");
            }
        }

        Email FirstOpenTicketEmail()
        {
            foreach (var email in mail.Emails)
                if (email.ticket > 0 && missions.Find(email.ticket)?.Open == true) return email;
            return null;
        }

        void TrainingAction(Rect rect, string label, string command)
        {
            if (!UIButton.Draw(rect, Loc.T(label), buyButton)) return;
            trainingView.RunCommand(command, preserveInput: command == "cours" || command == "indice" || training.InExam && command == "examen");
            trainingView.Focus();
        }

        static void FillTrainingRect(Rect rect, Color tint)
        {
            var previous = GUI.color;
            GUI.color = tint;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }

        void OnLinuxExam(int score, int total, bool passed)
        {
            if (!passed) { Sfx.Play("error", 0.6f); return; }
            bool first = !state.linuxCertified;
            bool unlock = !state.CanWork;
            state.linuxCertified = true;
            state.trainingModule = 6;
            Sfx.Play("success");
            if (!first) return;   // examen repassé pour le plaisir

            state.reputation += 5;
            mail.Add("chef@patchroom.ma", Loc.Raw("Certification Linux"),
                Loc.R("Bravo ! Examen Linux réussi avec {0}/{1}. Réputation +5.", score, total));
            if (unlock)
            {
                missions.StartAfterTraining();
                Notify(Loc.Raw("Formation validée ! Le Terminal est débloqué. Consulte Mail pour ton premier ticket."));
            }
            GetComponentInParent<SaveSystem>()?.Save();
        }
    }
}
