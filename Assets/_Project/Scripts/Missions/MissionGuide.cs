using System;
using System.Collections.Generic;
using System.Linq;

namespace PatchRoom.Missions
{
    [Serializable]
    public class MissionGuideSave
    {
        public string[] commandsRun, filesRead, grepLines;
        public int announcedStep, hintStep, hintLevel, hintsUsed;
        public bool captured, enabled, wasEverEnabled;
    }

    /// <summary>
    /// Guide pas à pas pour débutants, lu depuis les "steps" du JSON de la mission.
    /// Dit quoi faire ensuite, explique chaque étape réussie, donne des indices sur 3 niveaux.
    /// </summary>
    public class MissionGuide
    {
        readonly Mission mission;
        readonly StepData[] steps;

        // Ce que le joueur a fait (rempli par le terminal)
        readonly HashSet<string> commandsRun = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        readonly HashSet<string> filesRead = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        readonly List<string> grepLines = new List<string>();   // "fichier|ligne"

        int announcedStep;
        int hintStep = -1;
        int hintLevel;

        bool enabled = true;
        public bool Enabled
        {
            get => enabled;
            set { enabled = value; if (value) WasEverEnabled = true; }
        }

        /// <summary>Le guide a été affiché à un moment de la mission (perte du bonus expert).</summary>
        public bool WasEverEnabled { get; private set; }
        public int HintsUsed { get; private set; }
        public int StepCount => steps.Length;

        /// <summary>Démarre la mission sans guide (mode expert).</summary>
        public void StartExpert()
        {
            enabled = false;
            WasEverEnabled = false;
        }

        public MissionGuide(Mission mission)
        {
            this.mission = mission;
            steps = mission.Data.steps ?? new StepData[0];
            WasEverEnabled = true;   // remis à false si la mission commence en mode expert
        }

        public MissionGuideSave Snapshot() => new MissionGuideSave
        {
            commandsRun = commandsRun.ToArray(), filesRead = filesRead.ToArray(), grepLines = grepLines.ToArray(),
            announcedStep = announcedStep, hintStep = hintStep, hintLevel = hintLevel, hintsUsed = HintsUsed,
            captured = true, enabled = enabled, wasEverEnabled = WasEverEnabled
        };

        public void Restore(MissionGuideSave saved)
        {
            commandsRun.UnionWith(saved.commandsRun);
            filesRead.UnionWith(saved.filesRead);
            grepLines.AddRange(saved.grepLines);
            announcedStep = saved.announcedStep;
            hintStep = saved.hintStep;
            hintLevel = saved.hintLevel;
            HintsUsed = saved.hintsUsed;
            enabled = saved.enabled;
            WasEverEnabled = saved.wasEverEnabled;
        }

        // ---------- Ce que le terminal nous signale ----------

        public void OnCommand(string command) => commandsRun.Add(command);
        public void OnFileRead(string file) => filesRead.Add(file);

        public void OnGrepResult(string file, IEnumerable<string> matches)
        {
            filesRead.Add(file);
            foreach (var line in matches) grepLines.Add(file + "|" + line);
        }

        // ---------- Étapes ----------

        bool ConditionMet(ConditionData c)
        {
            if (c == null) return false;
            switch (c.type)
            {
                case "commandRun": return commandsRun.Contains(c.command);
                case "fileRead": return filesRead.Contains(c.file);
                case "grepFound":
                    return grepLines.Any(entry =>
                        entry.StartsWith(c.file + "|", StringComparison.OrdinalIgnoreCase) &&
                        c.mustContain.All(word => entry.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0));
                case "objective": return mission.IsObjectiveDone(c.objective);
                default: throw new InvalidOperationException($"Condition inconnue : {c.type}");
            }
        }

        /// <summary>Index de la première étape pas encore faite (= StepCount si tout est fait).</summary>
        public int CurrentStep
        {
            get
            {
                var done = new bool[steps.Length];
                bool laterDone = false;
                for (int i = steps.Length - 1; i >= 0; i--)
                {
                    done[i] = ConditionMet(steps[i].doneWhen) || (steps[i].impliedByLater && laterDone);
                    laterDone |= done[i];
                }
                for (int i = 0; i < steps.Length; i++)
                    if (!done[i]) return i;
                return steps.Length;
            }
        }

        public bool IsFinished => CurrentStep >= steps.Length;
        public string CurrentTitle => IsFinished ? "Mission terminée" : steps[CurrentStep].title;
        public string CurrentInstruction => IsFinished
            ? "Bravo ! Lis la fiche de cours. Tape  lexique  pour apprendre d'autres mots."
            : steps[CurrentStep].instruction;

        /// <summary>Explications des étapes réussies depuis la dernière commande.</summary>
        public List<string> CollectNewExplanations()
        {
            var result = new List<string>();
            int step = CurrentStep;
            while (announcedStep < step)
            {
                var explanation = steps[announcedStep].explanation;
                if (Enabled && explanation != null && explanation.Length > 0)
                    result.Add(string.Join("\n", explanation));
                announcedStep++;
            }
            if (Enabled && step < steps.Length && result.Count > 0)
                result.Add($">>> Étape suivante ({step + 1}/{steps.Length}) : {steps[step].instruction}");
            return result;
        }

        public string NextHint()
        {
            int step = CurrentStep;
            if (step >= steps.Length) return "La mission est terminée, il n'y a plus rien à faire.";

            if (step != hintStep)
            {
                hintStep = step;
                hintLevel = 0;
            }

            var hints = steps[step].hints;
            if (hints == null || hints.Length == 0) return "Aucun indice pour cette étape.";
            int level = Math.Min(hintLevel, hints.Length - 1);
            if (hintLevel < hints.Length - 1) hintLevel++;
            HintsUsed++;

            string more = level < hints.Length - 1 ? "\n(Tape encore  indice  pour un indice plus précis.)" : "";
            return $"INDICE {level + 1}/{hints.Length} - Étape {step + 1} : {hints[level]}{more}";
        }
    }
}
