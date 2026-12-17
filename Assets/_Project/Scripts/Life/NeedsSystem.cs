using System;
using UnityEngine;

namespace PatchRoom.Life
{
    /// <summary>
    /// Besoins du personnage : faim, soif, énergie, hygiène (0 = vide, 100 = plein).
    /// Ils baissent avec le TEMPS DU JEU (l'horloge en haut à droite), même quand tu travailles sur le PC :
    /// la faim se vide en 10 h de jeu, la soif en 8 h, l'énergie en 18 h, l'hygiène en 24 h.
    /// Manger, boire et dormir les remontent.
    /// </summary>
    public class NeedsSystem : MonoBehaviour
    {
        [Range(0, 100)] public float hunger = 70f;
        [Range(0, 100)] public float thirst = 60f;
        [Range(0, 100)] public float energy = 80f;
        [Range(0, 100)] public float hygiene = 70f;

        // Heures DE JEU pour passer de 100 à 0 (comme dans la vraie vie, en un peu plus rapide)
        public float hungerHours = 10f;
        public float thirstHours = 8f;
        public float energyHours = 18f;
        public float hygieneHours = 24f;

        /// <summary>Minutes de jeu écoulées pendant cette image (suit la vitesse de l'horloge).</summary>
        static float GameMinutesThisFrame =>
            Time.deltaTime * (Core.DayCycle.Instance != null ? Core.DayCycle.Instance.minutesPerSecond : 0.3f);

        public const float LowThreshold = 25f;

        public bool ShowHud { get; set; } = true;
        [NonSerialized] public Core.GameState state;

        public bool IsHungry => hunger < LowThreshold;
        public bool IsThirsty => thirst < LowThreshold;
        public bool IsTired => energy < LowThreshold;
        public bool IsDirty => hygiene < LowThreshold;

        /// <summary>Sans énergie on marche deux fois moins vite ; affamé ou assoiffé, on est ralenti.</summary>
        public float SpeedMultiplier =>
            energy <= 0f ? 0.5f : (hunger <= 0f || thirst <= 0f) ? 0.7f : 1f;

        // ---------- Conséquences quand un besoin tombe à 0 ----------

        /// <summary>Énergie à 0 trop longtemps : le personnage s'endort là où il est.</summary>
        public event Action Fainted;
        /// <summary>Faim ET soif à 0 trop longtemps : malaise, les secours viennent (ça coûte de l'argent).</summary>
        public event Action Collapsed;

        public float faintAfter = 30f;      // secondes à 0 % d'énergie avant de s'endormir
        public float collapseAfter = 45f;   // secondes à 0 % de faim et de soif avant le malaise

        float zeroEnergyTime, starvingTime;
        Texture2D vignette;
        GUIStyle labelStyle, warnStyle;
        Texture2D white;

        void Update()
        {
            float energyMult = state != null ? state.EnergyDrainMultiplier : 1f;
            float minutes = GameMinutesThisFrame;
            hunger = Mathf.Max(0f, hunger - 100f / (hungerHours * 60f) * minutes);
            thirst = Mathf.Max(0f, thirst - 100f / (thirstHours * 60f) * minutes);
            energy = Mathf.Max(0f, energy - 100f / (energyHours * 60f) * energyMult * minutes);
            hygiene = Mathf.Max(0f, hygiene - 100f / (hygieneHours * 60f) * minutes);

            zeroEnergyTime = energy <= 0f ? zeroEnergyTime + Time.deltaTime : 0f;
            if (zeroEnergyTime >= faintAfter)
            {
                zeroEnergyTime = 0f;
                Fainted?.Invoke();
            }

            starvingTime = hunger <= 0f && thirst <= 0f ? starvingTime + Time.deltaTime : 0f;
            if (starvingTime >= collapseAfter)
            {
                starvingTime = 0f;
                Collapsed?.Invoke();
            }
        }

        /// <summary>Secondes restantes avant de s'endormir / avant le malaise (-1 = pas de danger).</summary>
        public float FaintCountdown => energy <= 0f ? Mathf.Max(0f, faintAfter - zeroEnergyTime) : -1f;
        public float CollapseCountdown => hunger <= 0f && thirst <= 0f ? Mathf.Max(0f, collapseAfter - starvingTime) : -1f;

        /// <summary>Vrai si l'objet servirait à quelque chose (on ne mange pas quand on n'a pas faim).</summary>
        public bool WouldBenefit(float addHunger, float addThirst, float addEnergy)
        {
            const float full = 95f;
            return (addHunger > 0 && hunger < full)
                || (addThirst > 0 && thirst < full)
                || (addEnergy > 0 && energy < full);
        }

        public void Apply(float addHunger, float addThirst, float addEnergy)
        {
            hunger = Mathf.Clamp(hunger + addHunger, 0f, 100f);
            thirst = Mathf.Clamp(thirst + addThirst, 0f, 100f);
            energy = Mathf.Clamp(energy + addEnergy, 0f, 100f);
        }

        /// <summary>Une nuit de sommeil : énergie pleine, mais on se réveille avec faim et soif.</summary>
        public void Sleep()
        {
            energy = 100f;
            // Lit ergonomique : on a moins faim et moins soif au réveil
            float loss = state != null ? state.SleepHungerLoss : 20f;
            hunger = Mathf.Max(0f, hunger - loss);
            thirst = Mathf.Max(0f, thirst - loss);
        }

        /// <summary>Une douche : propre à 100 %, et un petit coup de fraîcheur.</summary>
        public void Shower()
        {
            hygiene = 100f;
            energy = Mathf.Min(100f, energy + 5f);
        }

        public string ShortStatus => $"Faim {hunger:0}%   Soif {thirst:0}%   Énergie {energy:0}%   Hygiène {hygiene:0}%";

        // ---------- Barres à l'écran ----------

        void OnGUI()
        {
            if (!ShowHud) return;
            Core.Loc.ApplyFont();
            BuildStyles();
            DrawDangerEffects();

            float x = 20f, barW = 200f, barH = 16f, rowH = 24f;
            float y = Screen.height - 20f - rowH * 4;

            var panel = new Rect(x - 10, y - 10, 80 + barW + 70, rowH * 4 + 14);
            GUI.color = new Color(0, 0, 0, 0.6f);
            GUI.DrawTexture(panel, white);
            GUI.color = Color.white;

            DrawBar(x, ref y, barW, barH, rowH, Core.Loc.T("Faim"), hunger);
            DrawBar(x, ref y, barW, barH, rowH, Core.Loc.T("Soif"), thirst);
            DrawBar(x, ref y, barW, barH, rowH, Core.Loc.T("Énergie"), energy);
            DrawBar(x, ref y, barW, barH, rowH, Core.Loc.T("Hygiène"), hygiene);

            // Conseil quand un besoin est bas
            float collapse = CollapseCountdown, faint = FaintCountdown;
            string warning = collapse >= 0f ? Core.Loc.F("MALAISE dans {0:0} s ! Mange et bois tout de suite !", collapse)
                           : faint >= 0f ? Core.Loc.F("Tu t'endors debout... dodo forcé dans {0:0} s. Va au lit !", faint)
                           : IsThirsty ? Core.Loc.T("Tu as soif ! Bois de l'eau (frigo ou robinet).")
                           : IsHungry ? Core.Loc.T("Tu as faim ! Va manger quelque chose au frigo.")
                           : IsTired ? Core.Loc.T("Tu es fatigué ! Va dormir dans le lit.")
                           : IsDirty ? Core.Loc.T("Tu sens mauvais ! Va prendre une douche.")
                           : null;
            if (warning != null)
                GUI.Label(new Rect(x, panel.y - 30, 600, 26), warning, warnStyle);
        }

        /// <summary>Bords rouges qui battent (faim/soif à 0) et paupières lourdes (énergie à 0).</summary>
        void DrawDangerEffects()
        {
            if (Event.current.type != EventType.Repaint) return;
            var full = new Rect(0, 0, Screen.width, Screen.height);

            if (hunger <= 0f || thirst <= 0f)
            {
                float pulse = 0.35f + 0.25f * Mathf.Sin(Time.unscaledTime * 4f);
                GUI.color = new Color(0.8f, 0f, 0f, pulse);
                GUI.DrawTexture(full, vignette);
            }
            if (energy < 10f)
            {
                // les yeux se ferment de temps en temps
                float blink = Mathf.Clamp01(Mathf.Sin(Time.unscaledTime * 0.9f) * 3f - 2f) * (1f - energy / 10f);
                GUI.color = new Color(0f, 0f, 0f, 0.5f + 0.4f * (1f - energy / 10f));
                GUI.DrawTexture(full, vignette);
                GUI.color = new Color(0f, 0f, 0f, blink * 0.9f);
                float lid = Screen.height * 0.5f * blink;
                GUI.DrawTexture(new Rect(0, 0, Screen.width, lid), white);
                GUI.DrawTexture(new Rect(0, Screen.height - lid, Screen.width, lid), white);
            }
            GUI.color = Color.white;
        }

        void DrawBar(float x, ref float y, float w, float h, float rowH, string label, float value)
        {
            GUI.Label(new Rect(x, y - 3, 78, rowH), label, labelStyle);

            var back = new Rect(x + 80, y, w, h);
            GUI.color = new Color(1, 1, 1, 0.15f);
            GUI.DrawTexture(back, white);

            GUI.color = value > 50f ? new Color(0.3f, 0.85f, 0.4f)
                      : value > LowThreshold ? new Color(1f, 0.7f, 0.2f)
                      : new Color(0.95f, 0.25f, 0.25f);
            GUI.DrawTexture(new Rect(back.x, back.y, w * value / 100f, h), white);
            GUI.color = Color.white;

            GUI.Label(new Rect(x + 80 + w + 8, y - 3, 60, rowH), $"{value:0}%", labelStyle);
            y += rowH;
        }

        void BuildStyles()
        {
            if (labelStyle != null) return;
            labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold };
            labelStyle.normal.textColor = Color.white;
            warnStyle = new GUIStyle(labelStyle) { fontSize = 17 };
            warnStyle.normal.textColor = new Color(1f, 0.45f, 0.35f);
            white = Texture2D.whiteTexture;

            // Vignette : transparente au centre, opaque sur les bords
            const int size = 128;
            vignette = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) / size * 2f - 1f, dy = (y + 0.5f) / size * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    vignette.SetPixel(x, y, new Color(1, 1, 1, Mathf.SmoothStep(0f, 1f, (d - 0.55f) / 0.6f)));
                }
            vignette.Apply();
        }
    }
}
