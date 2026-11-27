using UnityEngine;
using PatchRoom.Core;
using PatchRoom.Terminal;

namespace PatchRoom.Computer
{
    /// <summary>
    /// Appli "Formation" du PC : la formation Linux (6 modules + examen) dans un terminal d'entraînement.
    /// Tant qu'elle n'est pas validée (nouvelle partie), aucun client n'écrit.
    /// </summary>
    public partial class DesktopUI
    {
        LinuxTraining training;
        TerminalView trainingView;

        void EnsureTraining()
        {
            if (training != null) return;
            training = new LinuxTraining(state.trainingModule);
            training.ModuleCompleted += m =>
            {
                state.trainingModule = Mathf.Max(state.trainingModule, m);
                Sfx.Play("success", 0.5f);
            };
            training.ExamFinished += OnLinuxExam;
            trainingView = gameObject.AddComponent<TerminalView>();
            trainingView.Shell = training;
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
            trainingView.DrawIn(r);
        }

        void OnLinuxExam(int score, int total, bool passed)
        {
            if (!passed) { Sfx.Play("error", 0.6f); return; }
            bool first = !state.linuxCertified;
            state.linuxCertified = true;
            state.trainingModule = 6;
            Sfx.Play("success");
            if (!first) return;   // examen repassé pour le plaisir

            state.reputation += 5;
            bool clientsToday = missions != null && missions.StartAfterTraining();
            mail.Add("chef@patchroom.ma", Loc.R("Formation Linux validée ({0}/{1}) : au travail !", score, total),
                Loc.R("Bravo !\n\nTu as réussi l'examen Linux avec {0}/{1}. Tu es maintenant prêt pour les vrais clients.\n\n", score, total) +
                (clientsToday ? Loc.Raw("Les premiers clients vont t'écrire aujourd'hui : surveille ton téléphone et Mail.\n")
                              : Loc.Raw("Il est tard : les premiers clients t'écriront demain matin, à partir de 8:00.\n")) +
                Loc.Raw("Chaque client explique son problème avec ses mots. À toi de trouver ce qui se passe, dans le Terminal.\n\n" +
                        "Réputation +5.\n\nTon chef, M. Chraibi"));
            state.Sms("PatchRoom", clientsToday ? Loc.Raw("Formation validée ! Les premiers clients arrivent aujourd'hui.")
                                                : Loc.Raw("Formation validée ! Les premiers clients arrivent demain à 8:00."));
        }

        /// <summary>Texte du Terminal tant que la formation n'est pas validée.</summary>
        string TerminalEmptyText => state != null && !state.CanWork
            ? Loc.T("Pas encore de client : termine d'abord la FORMATION LINUX (icône Formation, en haut à gauche du bureau).")
            : null;
    }
}
