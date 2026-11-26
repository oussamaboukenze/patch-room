using System.Collections.Generic;
using UnityEngine;
using PatchRoom.Core;

namespace PatchRoom.Computer
{
    /// <summary>
    /// Appli "Academy" du PC : acheter une formation, réviser la fiche, passer l'examen (5 questions, 4 justes pour réussir,
    /// un essai par jour). Et l'écran "pas d'internet" du Terminal pendant une panne.
    /// </summary>
    public partial class DesktopUI
    {
        enum AcademyView { List, Course, Exam, Result }

        AcademyView academyView = AcademyView.List;
        Certification academyCert;
        List<ExamQuestion> exam;
        int examIndex, examCorrect, examPicked = -1;
        Vector2 academyScroll;
        readonly System.Random examRng = new System.Random();

        int Today => DayCycle.Instance != null ? DayCycle.Instance.Day : 1;

        void DrawAcademy(Rect r)
        {
            switch (academyView)
            {
                case AcademyView.Course: DrawCourse(r); break;
                case AcademyView.Exam: DrawExam(r); break;
                case AcademyView.Result: DrawExamResult(r); break;
                default: DrawCertList(r); break;
            }
        }

        void DrawCertList(Rect r)
        {
            float y = r.y + 14;
            GUI.Label(new Rect(r.x + 20, y, r.width - 40, 30), Loc.T("Certifications"), h2); y += 32;
            GUI.Label(new Rect(r.x + 20, y, r.width - 40, 40),
                Loc.T("Chaque certification augmente le paiement de tes missions et attire plus de clients. Achète la formation, révise, puis passe l'examen (4 bonnes réponses sur 5, un essai par jour)."), small);
            y += 46;

            float rowH = 112;
            var area = new Rect(r.x + 20, y, r.width - 40, r.yMax - y - 10);
            float viewW = area.width - 12;
            var all = Certifications.All;
            UIScroll.Begin(area, ref academyScroll, all.Length * rowH);
            for (int i = 0; i < all.Length; i++)
            {
                var c = all[i];
                var row = new Rect(0, i * rowH, viewW, rowH - 10);
                bool have = state.HasCert(c.id), bought = state.certsBought.Contains(c.id);
                bool locked = state.reputation < c.minReputation;
                GUI.color = have ? new Color(0.2f, 0.7f, 0.35f, 0.12f) : new Color(0, 0, 0, 0.05f);
                GUI.DrawTexture(row, white);
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect(row.x + 8, row.y + 10, 64, 64), IconFactory.App("academy"), ScaleMode.ScaleToFit);

                GUI.Label(new Rect(row.x + 84, row.y + 6, row.width - 300, 26), Loc.T(c.name), h2);
                string bonus = Loc.F("Paiement des missions +{0} %", Mathf.RoundToInt(c.payBonus * 100)) +
                               (c.repBonus > 0 ? "   " + Loc.F("Réputation +{0} par mission", c.repBonus) : "") +
                               "   " + Loc.T("+1 client par jour");
                GUI.Label(new Rect(row.x + 84, row.y + 34, row.width - 300, 22), bonus, small);
                string status = have ? Loc.T("OBTENUE") :
                                locked ? Loc.F("Il faut {0} de réputation (tu as {1})", c.minReputation, state.reputation) :
                                bought ? Loc.T("Formation achetée : révise puis passe l'examen") :
                                Loc.F("Formation + examen : {0} DH", c.price);
                GUI.Label(new Rect(row.x + 84, row.y + 58, row.width - 300, 22), status, have ? subjectStyle : small);

                var b1 = new Rect(row.xMax - 200, row.y + 12, 190, 34);
                var b2 = new Rect(row.xMax - 200, row.y + 52, 190, 34);
                if (have)
                {
                    if (UIButton.Draw(b1, Loc.T("Relire la fiche"), cashButton)) OpenCourse(c);
                }
                else if (!bought)
                {
                    GUI.enabled = !locked;
                    if (UIButton.Draw(b1, Loc.F("Acheter ({0} DH)", c.price), buyButton)) BuyCourse(c);
                    GUI.enabled = true;
                }
                else
                {
                    if (UIButton.Draw(b1, Loc.T("Réviser"), cashButton)) OpenCourse(c);
                    bool triedToday = state.lastExamDay == Today;
                    GUI.enabled = !triedToday;
                    if (UIButton.Draw(b2, triedToday ? Loc.T("Examen : demain") : Loc.T("Passer l'examen"), buyButton)) StartExam(c);
                    GUI.enabled = true;
                }
            }
            UIScroll.End();
        }

        void BuyCourse(Certification c)
        {
            if (!state.TrySpend(c.price, Loc.Raw("Academy : ") + Loc.Raw(c.shortName)))
            {
                Notify(Loc.R("Solde insuffisant : il te faut {0} DH.", c.price));
                return;
            }
            state.certsBought.Add(c.id);
            Notify(Loc.R("Formation {0} achetée ! Lis la fiche, puis passe l'examen.", c.shortName));
            OpenCourse(c);
        }

        void OpenCourse(Certification c)
        {
            academyCert = c;
            academyView = AcademyView.Course;
            academyScroll = Vector2.zero;
        }

        void DrawCourse(Rect r)
        {
            var c = academyCert;
            float y = r.y + 14;
            GUI.Label(new Rect(r.x + 24, y, r.width - 48, 30), Loc.F("Fiche de révision : {0}", Loc.Raw(c.name)), h2); y += 40;
            foreach (var line in c.course)
            {
                float h = body.CalcHeight(new GUIContent("• " + line), r.width - 48);
                GUI.Label(new Rect(r.x + 24, y, r.width - 48, h), "• " + line, body);
                y += h + 8;
            }
            y += 6;
            GUI.Label(new Rect(r.x + 24, y, r.width - 48, 40), Loc.T("Astuce : les missions déjà faites (et leurs fiches de cours) sont la meilleure révision."), small);

            float by = r.yMax - 52;
            if (UIButton.Draw(new Rect(r.x + 24, by, 160, 38), Loc.T("Retour"), cashButton)) academyView = AcademyView.List;
            bool canExam = !state.HasCert(c.id) && state.lastExamDay != Today;
            if (canExam && UIButton.Draw(new Rect(r.x + 200, by, 220, 38), Loc.T("Passer l'examen"), buyButton)) StartExam(c);
        }

        void StartExam(Certification c)
        {
            academyCert = c;
            exam = Certifications.MakeExam(c, examRng);
            examIndex = examCorrect = 0;
            examPicked = -1;
            state.lastExamDay = Today;   // l'essai du jour est utilisé dès qu'on commence
            academyView = AcademyView.Exam;
        }

        void DrawExam(Rect r)
        {
            var q = exam[examIndex];
            float y = r.y + 14;
            GUI.Label(new Rect(r.x + 24, y, r.width - 48, 26), Loc.F("Examen {0} - question {1} / {2}", academyCert.shortName, examIndex + 1, exam.Count), small); y += 28;
            float qh = h2.CalcHeight(new GUIContent(q.question), r.width - 48);
            GUI.Label(new Rect(r.x + 24, y, r.width - 48, qh), q.question, h2); y += qh + 16;

            for (int i = 0; i < q.choices.Length; i++)
            {
                var b = new Rect(r.x + 24, y, r.width - 48, 44);
                GUIStyle style = buyButton;
                if (examPicked >= 0)
                    style = i == q.answer ? cashButton : i == examPicked ? dangerButton : buyButton;
                GUI.enabled = examPicked < 0 || i == q.answer || i == examPicked;
                if (UIButton.Draw(b, $"{(char)('A' + i)}.  {q.choices[i]}", style) && examPicked < 0)
                {
                    examPicked = i;
                    if (i == q.answer) { examCorrect++; Sfx.Play("success", 0.4f); }
                    else Sfx.Play("error", 0.5f);
                }
                GUI.enabled = true;
                y += 52;
            }

            if (examPicked >= 0)
            {
                y += 6;
                string verdict = examPicked == q.answer ? Loc.T("Juste !") : Loc.T("Faux.");
                GUI.Label(new Rect(r.x + 24, y, r.width - 48, 50), verdict + " " + q.explanation, body);
                if (UIButton.Draw(new Rect(r.xMax - 224, r.yMax - 52, 200, 38),
                        examIndex + 1 < exam.Count ? Loc.T("Question suivante") : Loc.T("Voir le résultat"), buyButton))
                {
                    examIndex++;
                    examPicked = -1;
                    if (examIndex >= exam.Count) FinishExam();
                }
            }
        }

        void FinishExam()
        {
            academyView = AcademyView.Result;
            var c = academyCert;
            if (examCorrect >= Certifications.PassMark)
            {
                if (!state.certs.Contains(c.id)) state.certs.Add(c.id);
                state.reputation += 5;
                Sfx.Play("success");
                mail.Add("diplomes@patchroom-academy.ma", Loc.R("Félicitations : certification {0} obtenue !", c.shortName),
                    Loc.R("Bonjour,\n\nTu as réussi l'examen {0} avec {1}/{2}.\n\nTes nouveaux avantages :\n- paiement des missions +{3} %\n- un client de plus chaque jour\n- réputation +5\n\nAffiche ton diplôme avec fierté !\n\nPatch Room Academy",
                        Loc.Raw(c.name), examCorrect, exam.Count, Mathf.RoundToInt(c.payBonus * 100)));
                state.Sms("Academy", Loc.R("Bravo ! Certification {0} obtenue ({1}/{2}).", c.shortName, examCorrect, exam.Count));
            }
            else Sfx.Play("error", 0.6f);
        }

        void DrawExamResult(Rect r)
        {
            var c = academyCert;
            bool ok = examCorrect >= Certifications.PassMark;
            float y = r.y + 40;
            GUI.Label(new Rect(r.x + 24, y, r.width - 48, 50), ok ? Loc.T("RÉUSSI !") : Loc.T("Pas encore..."), h1); y += 60;
            GUI.Label(new Rect(r.x + 24, y, r.width - 48, 30), Loc.F("Score : {0} / {1} (il faut {2})", examCorrect, exam.Count, Certifications.PassMark), h2); y += 40;
            GUI.Label(new Rect(r.x + 24, y, r.width - 48, 60), ok
                ? Loc.F("Tu es certifié {0}. Tes missions paient {1} % de plus, et plus de clients vont t'écrire. Un email de l'Academy t'attend.", c.shortName, Mathf.RoundToInt(c.payBonus * 100))
                : Loc.T("Relis la fiche de révision et réessaie demain. Tu ne repaies pas la formation."), body);
            if (UIButton.Draw(new Rect(r.x + 24, r.yMax - 52, 200, 38), Loc.T("Retour"), cashButton)) academyView = AcademyView.List;
        }

        // ---------- Panne d'internet ----------

        void DrawNoInternet(Rect r)
        {
            GUI.color = new Color(0.08f, 0.09f, 0.11f);
            GUI.DrawTexture(r, white);
            GUI.color = Color.white;
            float y = r.y + r.height * 0.22f;
            GUI.Label(new Rect(r.x + 30, y, r.width - 60, 40), Loc.T("Pas de connexion internet"), h1); y += 56;
            var ev = RandomEvents.Instance;
            string when = ev != null ? ev.StatusText : "";
            GUI.Label(new Rect(r.x + 30, y, r.width - 60, 60),
                Loc.T("Le Terminal ne peut pas joindre les serveurs des clients. Les nouveaux emails arriveront quand la connexion reviendra.") +
                (string.IsNullOrEmpty(when) ? "" : "\n" + when), body);
            y += 76;
            if (UIButton.Draw(new Rect(r.x + 30, y, 380, 44), Loc.F("Partage de connexion du téléphone ({0} DH)", RandomEvents.HotspotPrice), buyButton))
            {
                if (ev != null && ev.UseHotspot()) Notify(Loc.Raw("Connexion partagée depuis ton téléphone : tu peux retravailler."));
                else Notify(Loc.R("Solde insuffisant : il te faut {0} DH.", RandomEvents.HotspotPrice));
            }
        }
    }
}
