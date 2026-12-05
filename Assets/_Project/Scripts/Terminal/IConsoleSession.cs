using System.Collections.Generic;

namespace PatchRoom.Terminal
{
    /// <summary>
    /// Ce que la fenêtre du Terminal (TerminalView) sait afficher : une mission (TerminalShell)
    /// ou la formation Linux (LinuxTraining). Lignes, invite, historique, barre d'objectifs et barre jaune.
    /// </summary>
    public interface IConsoleSession
    {
        IReadOnlyList<string> Lines { get; }
        IReadOnlyList<string> History { get; }
        bool IsSecretInput { get; }
        string Prompt { get; }
        void Submit(string input);
        string Complete(string before);

        /// <summary>Titre de la barre du haut (ex. "OBJECTIFS #001 :").</summary>
        string HeaderTitle { get; }
        /// <summary>Les objectifs : texte + fait / pas fait.</summary>
        IReadOnlyList<KeyValuePair<string, bool>> HeaderItems { get; }
        /// <summary>Texte de réussite à la fin de la barre (null s'il n'y en a pas).</summary>
        string HeaderDone { get; }
        /// <summary>Texte de la barre jaune (null = pas de barre).</summary>
        string GuideText { get; }
    }
}
