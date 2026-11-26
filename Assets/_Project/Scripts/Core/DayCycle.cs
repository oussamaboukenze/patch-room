using System;
using UnityEngine;

namespace PatchRoom.Core
{
    /// <summary>
    /// L'horloge du jeu : 1 seconde réelle = 1 minute de jeu (réglable).
    /// Une journée commence le matin ; on passe au jour suivant en allant dormir.
    /// Si on reste debout jusqu'à 2h du matin, on s'endort tout seul.
    /// </summary>
    public class DayCycle : MonoBehaviour
    {
        public static DayCycle Instance { get; private set; }

        // 1 heure de jeu = 3 min 20 s réelles : une journée de 8h à minuit dure ~53 minutes
        public float minutesPerSecond = 0.5f;   // 1 heure de jeu = 2 minutes réelles (réglable : Réglages > Vitesse du temps)

        /// <summary>Vitesses proposées dans les réglages : lente, normale, rapide, très rapide.</summary>
        public static readonly float[] SpeedPresets = { 0.3f, 0.5f, 0.8f, 1.2f };
        public float wakeUpHour = 8f;
        public float forcedSleepHour = 26f;   // 2h du matin (le lendemain)

        /// <summary>Numéro du jour (1 = premier jour).</summary>
        public int Day { get; set; } = 1;

        /// <summary>Minutes depuis minuit du jour en cours (peut dépasser 24h après minuit).</summary>
        public float Minutes { get; set; }

        /// <summary>Nouveau jour (après une nuit de sommeil).</summary>
        public event Action<int> NewDay;
        /// <summary>Il est 2h du matin : le joueur s'endort de force.</summary>
        public event Action ForcedSleep;

        bool forcedSent;

        static readonly string[] DayNames = { "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi", "Samedi", "Dimanche" };

        void Awake()
        {
            Instance = this;
            Minutes = wakeUpHour * 60f;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Update()
        {
            Minutes += Time.deltaTime * minutesPerSecond;
#if UNITY_EDITOR
            // Raccourci de test (éditeur seulement) : F8 = avancer d'une heure
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.f8Key.wasPressedThisFrame) Minutes += 60f;
#endif
            if (!forcedSent && Minutes >= forcedSleepHour * 60f)
            {
                forcedSent = true;
                ForcedSleep?.Invoke();
            }
        }

        /// <summary>Passe au matin du jour suivant.</summary>
        public void StartNextDay(float wakeHour = -1f)
        {
            // la nuit compte aussi pour le compteur électrique (frigo, lumières restées allumées)
            float wake = (wakeHour > 0f ? wakeHour : wakeUpHour) * 60f;
            Electricity.Instance?.AddHours((24f * 60f - Minutes + wake) / 60f);
            Day++;
            Minutes = (wakeHour > 0f ? wakeHour : wakeUpHour) * 60f;
            forcedSent = false;
            NewDay?.Invoke(Day);
        }

        /// <summary>Avance l'horloge (sieste...).</summary>
        public void Advance(float minutes)
        {
            Electricity.Instance?.AddHours(minutes / 60f);
            Minutes += minutes;
        }

        public float Hour => (Minutes / 60f) % 24f;
        public bool IsNightTime => Minutes >= 20f * 60f || Minutes < 6f * 60f;
        public string DayName => Loc.Raw(DayNames[(Day - 1) % 7]);
        public string Clock => Format(Minutes);
        /// <summary>"Jour 3 - Mercredi 14:20" (traduit, pas encore mis en forme pour l'arabe).</summary>
        public string Header => Loc.R("Jour {0} - {1} {2}", Day, DayName, Clock);

        public static string Format(float minutes)
        {
            int m = Mathf.FloorToInt(minutes) % (24 * 60);
            if (m < 0) m += 24 * 60;
            return $"{m / 60:00}:{m % 60:00}";
        }

        /// <summary>Heure du jeu (ou l'heure réelle si l'horloge n'existe pas encore).</summary>
        public static string NowText => Instance != null ? Instance.Clock : DateTime.Now.ToString("HH:mm");

        // ---------- Affichage en haut à droite ----------

        GUIStyle style;
        Texture2D bg;
        public bool ShowHud { get; set; } = true;

        void OnGUI()
        {
            if (!ShowHud || PauseMenu.IsPaused) return;
            Loc.ApplyFont();
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label) { fontSize = 17, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                style.normal.textColor = Color.white;
                bg = new Texture2D(1, 1);
                bg.SetPixel(0, 0, new Color(0, 0, 0, 0.6f));
                bg.Apply();
            }
            string text = Loc.Show(Header + (Minutes >= 23f * 60f ? "   " + Loc.Raw("(il est tard, va dormir !)") : ""));
            float w = style.CalcSize(new GUIContent(text)).x + 30;
            var r = new Rect(Screen.width - w - 20, 20, w, 36);
            GUI.DrawTexture(r, bg);
            if (Minutes >= 23f * 60f) style.normal.textColor = new Color(1f, 0.6f, 0.4f);
            else style.normal.textColor = Color.white;
            GUI.Label(r, text, style);
        }
    }
}
