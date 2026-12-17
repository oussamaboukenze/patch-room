using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace PatchRoom.Core
{
    public enum Lang { EN, FR, ES, AR }

    /// <summary>
    /// Traductions de l'interface. Le texte du code est écrit en français : c'est la "clé".
    ///   Loc.T("Reprendre")                 -> "Resume" si le jeu est en anglais
    ///   Loc.F("Ton solde : {0} DH", 300)   -> "Your balance: 300 DH"
    /// Anglais par défaut. Le choix est gardé (PlayerPrefs) d'une partie à l'autre.
    /// Pour l'arabe, le texte est mis en forme (lettres liées, sens de lecture droite -> gauche).
    /// </summary>
    public static class Loc
    {
        public static Lang Current { get; private set; } = Lang.EN;
        public static event Action Changed;
        public static bool IsArabic => Current == Lang.AR;

        public static readonly Lang[] All = { Lang.EN, Lang.FR, Lang.ES, Lang.AR };

        static bool loaded;
        static Font arabicFont;

        /// <summary>Nom de la langue, écrit dans cette langue (pour le bouton de choix).</summary>
        public static string NativeName(Lang lang)
        {
            switch (lang)
            {
                case Lang.FR: return "Français";
                case Lang.ES: return "Español";
                case Lang.AR: return ArabicText.Fix("العربية");
                default: return "English";
            }
        }

        public static void Load()
        {
            if (loaded) return;
            loaded = true;
            Current = (Lang)Mathf.Clamp(PlayerPrefs.GetInt("patchroom.lang", (int)Lang.EN), 0, 3);
        }

        public static void Set(Lang lang)
        {
            Current = lang;
            PlayerPrefs.SetInt("patchroom.lang", (int)lang);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        /// <summary>Langue suivante (bouton "Langue : English" qui fait le tour des langues).</summary>
        public static void Next() => Set(All[((int)Current + 1) % All.Length]);

        /// <summary>Texte traduit (sans mise en forme) : utile pour construire des phrases.</summary>
        public static string Raw(string fr)
        {
            Load();
            if (string.IsNullOrEmpty(fr) || Current == Lang.FR) return fr;
            if (LocTable.Entries.TryGetValue(fr, out var t))
            {
                string s = Current == Lang.EN ? t[0] : Current == Lang.ES ? t[1] : t[2];
                if (!string.IsNullOrEmpty(s)) return s;
            }
            return fr;   // pas encore traduit : on garde le français
        }


        /// <summary>Texte traduit avec des valeurs, SANS mise en forme (il sera affiché plus tard avec Show).</summary>
        public static string R(string frFormat, params object[] args)
        {
            try { return string.Format(Raw(frFormat), args); }
            catch (FormatException) { return string.Format(frFormat, args); }
        }

        /// <summary>Texte traduit, prêt à être affiché.</summary>
        public static string T(string fr) => Show(Raw(fr));

        /// <summary>Texte traduit avec des valeurs ({0}, {1}...), prêt à être affiché.</summary>
        public static string F(string frFormat, params object[] args)
        {
            string format = Raw(frFormat);
            try { return Show(string.Format(format, args)); }
            catch (FormatException) { return Show(string.Format(frFormat, args)); }
        }

        /// <summary>Prépare un texte déjà dans la bonne langue pour l'affichage (arabe : mise en forme).</summary>
        public static string Show(string text) => IsArabic ? ArabicText.Fix(text) : text;

        /// <summary>
        /// Long texte qui passe à la ligne : en arabe, on coupe nous-mêmes les lignes AVANT de les retourner,
        /// sinon Unity afficherait la fin de la phrase en premier.
        /// </summary>
        public static string Para(string fr, GUIStyle style, float width, params object[] args)
        {
            string raw;
            if (args != null && args.Length > 0)
            {
                try { raw = string.Format(Raw(fr), args); }
                catch (FormatException) { raw = string.Format(fr, args); }
            }
            else raw = Raw(fr);
            if (!IsArabic || string.IsNullOrEmpty(raw)) return raw;
            // le découpage coûte cher : on le garde en mémoire (l'interface est redessinée plusieurs fois par image)
            string key = raw + "|" + (int)width + "|" + style.fontSize;
            if (paraCache.TryGetValue(key, out var cached)) return cached;
            if (paraCache.Count > 300) paraCache.Clear();
            return paraCache[key] = WrapArabic(raw, style, width);
        }

        static readonly Dictionary<string, string> paraCache = new Dictionary<string, string>();

        static string WrapArabic(string raw, GUIStyle style, float width)
        {
            var output = new StringBuilder();
            foreach (var paragraph in raw.Split('\n'))
            {
                var line = new StringBuilder();
                foreach (var word in paragraph.Split(' '))
                {
                    string test = line.Length == 0 ? word : line + " " + word;
                    if (line.Length > 0 && style.CalcSize(new GUIContent(ArabicText.Fix(test))).x > width - 8)
                    {
                        output.Append(ArabicText.Fix(line.ToString())).Append('\n');
                        line.Clear().Append(word);
                    }
                    else
                    {
                        line.Clear().Append(test);
                    }
                }
                output.Append(ArabicText.Fix(line.ToString())).Append('\n');
            }
            return output.ToString().TrimEnd('\n');
        }

        /// <summary>
        /// À appeler au début de chaque OnGUI : en arabe, on utilise une police Windows qui contient les lettres arabes.
        /// </summary>
        public static void ApplyFont()
        {
            if (!IsArabic)
            {
                if (GUI.skin.font == arabicFont && arabicFont != null) GUI.skin.font = null;
                return;
            }
            if (arabicFont == null)
            {
                arabicFont = Font.CreateDynamicFontFromOSFont(new[] { "Tahoma", "Segoe UI", "Arial" }, 16);
                arabicFont.hideFlags = HideFlags.HideAndDontSave;
            }
            GUI.skin.font = arabicFont;
        }

        /// <summary>Alignement "début de ligne" : à droite en arabe.</summary>
        public static TextAnchor Start(TextAnchor leftAnchor)
        {
            if (!IsArabic) return leftAnchor;
            switch (leftAnchor)
            {
                case TextAnchor.UpperLeft: return TextAnchor.UpperRight;
                case TextAnchor.MiddleLeft: return TextAnchor.MiddleRight;
                case TextAnchor.LowerLeft: return TextAnchor.LowerRight;
                default: return leftAnchor;
            }
        }
    }

    /// <summary>
    /// Unity (IMGUI) n'écrit pas l'arabe correctement : les lettres ne sont pas liées et le texte est à l'envers.
    /// Ici : 1) on remplace chaque lettre par sa forme (isolée, début, milieu, fin) ;
    ///       2) on retourne la ligne (lecture de droite à gauche) en gardant les nombres et le texte latin à l'endroit.
    /// </summary>
    public static class ArabicText
    {
        // Formes : isolée, finale, initiale, médiane (0 = n'existe pas : la lettre ne se lie pas à la suivante)
        static readonly Dictionary<char, char[]> Forms = new Dictionary<char, char[]>
        {
            ['ء'] = F(0xFE80, 0, 0, 0),
            ['آ'] = F(0xFE81, 0xFE82, 0, 0),
            ['أ'] = F(0xFE83, 0xFE84, 0, 0),
            ['ؤ'] = F(0xFE85, 0xFE86, 0, 0),
            ['إ'] = F(0xFE87, 0xFE88, 0, 0),
            ['ئ'] = F(0xFE89, 0xFE8A, 0xFE8B, 0xFE8C),
            ['ا'] = F(0xFE8D, 0xFE8E, 0, 0),
            ['ب'] = F(0xFE8F, 0xFE90, 0xFE91, 0xFE92),
            ['ة'] = F(0xFE93, 0xFE94, 0, 0),
            ['ت'] = F(0xFE95, 0xFE96, 0xFE97, 0xFE98),
            ['ث'] = F(0xFE99, 0xFE9A, 0xFE9B, 0xFE9C),
            ['ج'] = F(0xFE9D, 0xFE9E, 0xFE9F, 0xFEA0),
            ['ح'] = F(0xFEA1, 0xFEA2, 0xFEA3, 0xFEA4),
            ['خ'] = F(0xFEA5, 0xFEA6, 0xFEA7, 0xFEA8),
            ['د'] = F(0xFEA9, 0xFEAA, 0, 0),
            ['ذ'] = F(0xFEAB, 0xFEAC, 0, 0),
            ['ر'] = F(0xFEAD, 0xFEAE, 0, 0),
            ['ز'] = F(0xFEAF, 0xFEB0, 0, 0),
            ['س'] = F(0xFEB1, 0xFEB2, 0xFEB3, 0xFEB4),
            ['ش'] = F(0xFEB5, 0xFEB6, 0xFEB7, 0xFEB8),
            ['ص'] = F(0xFEB9, 0xFEBA, 0xFEBB, 0xFEBC),
            ['ض'] = F(0xFEBD, 0xFEBE, 0xFEBF, 0xFEC0),
            ['ط'] = F(0xFEC1, 0xFEC2, 0xFEC3, 0xFEC4),
            ['ظ'] = F(0xFEC5, 0xFEC6, 0xFEC7, 0xFEC8),
            ['ع'] = F(0xFEC9, 0xFECA, 0xFECB, 0xFECC),
            ['غ'] = F(0xFECD, 0xFECE, 0xFECF, 0xFED0),
            ['ف'] = F(0xFED1, 0xFED2, 0xFED3, 0xFED4),
            ['ق'] = F(0xFED5, 0xFED6, 0xFED7, 0xFED8),
            ['ك'] = F(0xFED9, 0xFEDA, 0xFEDB, 0xFEDC),
            ['ل'] = F(0xFEDD, 0xFEDE, 0xFEDF, 0xFEE0),
            ['م'] = F(0xFEE1, 0xFEE2, 0xFEE3, 0xFEE4),
            ['ن'] = F(0xFEE5, 0xFEE6, 0xFEE7, 0xFEE8),
            ['ه'] = F(0xFEE9, 0xFEEA, 0xFEEB, 0xFEEC),
            ['و'] = F(0xFEED, 0xFEEE, 0, 0),
            ['ى'] = F(0xFEEF, 0xFEF0, 0, 0),
            ['ي'] = F(0xFEF1, 0xFEF2, 0xFEF3, 0xFEF4),
        };

        static char[] F(int iso, int fin, int ini, int med) => new[] { (char)iso, (char)fin, (char)ini, (char)med };

        // Lam + alef = une seule lettre (ligature) : forme isolée, forme finale
        static readonly Dictionary<char, char[]> LamAlef = new Dictionary<char, char[]>
        {
            ['آ'] = new[] { 'ﻵ', 'ﻶ' },
            ['أ'] = new[] { 'ﻷ', 'ﻸ' },
            ['إ'] = new[] { 'ﻹ', 'ﻺ' },
            ['ا'] = new[] { 'ﻻ', 'ﻼ' },
        };

        const char Tatweel = 'ـ';

        static bool IsArabicLetter(char c) => Forms.ContainsKey(c) || c == Tatweel;
        static bool IsHaraka(char c) => c >= 'ً' && c <= 'ْ';
        static bool JoinsNext(char c) => c == Tatweel || (Forms.TryGetValue(c, out var f) && f[2] != 0);
        static bool IsArabicPresentation(char c) => (c >= 'ﹰ' && c <= '﻿') || (c >= '؀' && c <= 'ۿ');

        public static string Fix(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            bool hasArabic = false;
            foreach (char ch in text) if (ch >= '؀' && ch <= 'ۿ') { hasArabic = true; break; }
            if (!hasArabic) return text;

            var lines = text.Replace("\r", "").Split('\n');
            for (int i = 0; i < lines.Length; i++) lines[i] = Reorder(Shape(lines[i]));
            return string.Join("\n", lines);
        }

        /// <summary>Étape 1 : chaque lettre prend sa forme selon ses voisines.</summary>
        static string Shape(string line)
        {
            var chars = new List<char>();
            foreach (char ch in line) if (!IsHaraka(ch)) chars.Add(ch);

            var sb = new StringBuilder(chars.Count);
            for (int i = 0; i < chars.Count; i++)
            {
                char c = chars[i];
                if (!Forms.TryGetValue(c, out var forms)) { sb.Append(c); continue; }

                char prev = i > 0 ? chars[i - 1] : '\0';
                bool joinPrev = prev != '\0' && IsArabicLetter(prev) && JoinsNext(prev);

                // Lam + alef
                if (c == 'ل' && i + 1 < chars.Count && LamAlef.TryGetValue(chars[i + 1], out var lig))
                {
                    sb.Append(joinPrev ? lig[1] : lig[0]);
                    i++;
                    continue;
                }

                char next = i + 1 < chars.Count ? chars[i + 1] : '\0';
                bool joinNext = next != '\0' && IsArabicLetter(next) && JoinsNext(c);

                char shaped;
                if (joinPrev && joinNext) shaped = forms[3] != 0 ? forms[3] : forms[1];
                else if (joinPrev) shaped = forms[1] != 0 ? forms[1] : forms[0];
                else if (joinNext) shaped = forms[2] != 0 ? forms[2] : forms[0];
                else shaped = forms[0];
                sb.Append(shaped);
            }
            return sb.ToString();
        }

        // Lettres latines, chiffres, et les signes collés aux nombres (#004, 30%, +50)
        static bool IsLtrStrong(char c) => (char.IsLetterOrDigit(c) && !IsArabicPresentation(c)) || c == '#' || c == '%' || c == '+';

        static char Mirror(char c)
        {
            switch (c)
            {
                case '(': return ')';
                case ')': return '(';
                case '[': return ']';
                case ']': return '[';
                case '<': return '>';
                case '>': return '<';
                case '«': return '»';
                case '»': return '«';
                default: return c;
            }
        }

        /// <summary>
        /// Étape 2 : ordre d'affichage de droite à gauche. On retourne toute la ligne,
        /// puis on remet à l'endroit les morceaux en écriture latine ou les nombres ("300 DH", "Wi-Fi").
        /// </summary>
        static string Reorder(string line)
        {
            var c = line.ToCharArray();
            Array.Reverse(c);
            for (int i = 0; i < c.Length; i++) c[i] = Mirror(c[i]);

            int k = 0;
            while (k < c.Length)
            {
                if (!IsLtrStrong(c[k])) { k++; continue; }
                // cherche la fin du morceau latin : lettres/chiffres et la ponctuation entre eux
                int end = k, j = k;
                while (j < c.Length && !IsArabicPresentation(c[j]))
                {
                    if (IsLtrStrong(c[j])) end = j;
                    j++;
                }
                // remet le morceau à l'endroit (et annule le miroir des parenthèses dedans)
                Array.Reverse(c, k, end - k + 1);
                for (int m = k; m <= end; m++) if (!IsLtrStrong(c[m])) c[m] = Mirror(c[m]);
                k = end + 1;
            }
            return new string(c);
        }
    }
}
