using System;
using UnityEngine;
using UnityEngine.InputSystem;
using PatchRoom.Interaction;
using PatchRoom.Phone;
using PatchRoom.Player;

namespace PatchRoom.Core
{
    /// <summary>
    /// Menu pause (touche Echap quand on se promène dans le studio) :
    /// le temps s'arrête (besoins, chrono, loyer). Reprendre, sauvegarder, son, aide, nouvelle partie, quitter.
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        public static bool IsPaused { get; private set; }

        [NonSerialized] public PlayerInteraction interaction;
        [NonSerialized] public PhoneUI phone;
        [NonSerialized] public FirstPersonController player;
        [NonSerialized] public SaveSystem save;
        [NonSerialized] public GameState state;

        bool blockedLastFrame;
        bool showHelp, showSettings;
        bool titleMode, hasSave;
        TitleCamera titleCam;
        Texture2D sidePanel;
        Texture2D logo;

        /// <summary>Après "Nouvelle partie", le jeu redémarre : on ne remontre pas l'écran titre.</summary>
        public static bool SkipNextTitle;

        const string SensKey = "patchroom.sensitivity", VolumeKey = "patchroom.volume", SpeedKey = "patchroom.timespeed";

        void Start()
        {
            // Réglages gardés d'une partie à l'autre
            AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
            if (player != null) player.mouseSensitivity = PlayerPrefs.GetFloat(SensKey, player.mouseSensitivity);
            if (DayCycle.Instance != null)
                DayCycle.Instance.minutesPerSecond = DayCycle.SpeedPresets[Mathf.Clamp(PlayerPrefs.GetInt(SpeedKey, 1), 0, DayCycle.SpeedPresets.Length - 1)];
        }

        /// <summary>Écran titre au lancement du jeu : Continuer / Jouer, Nouvelle partie, Langue, Réglages, Quitter.</summary>
        public void ShowTitle(bool saveExists)
        {
            if (SkipNextTitle) { SkipNextTitle = false; return; }
            hasSave = saveExists;
            titleMode = true;
            SetPaused(true);
        }
        bool confirmNewGame;
        bool inputWasEnabled;
        GUIStyle title, button, text, key, small, bigTitle, subtitle;
        Texture2D dim, panel, titleBg;

        void OnDestroy()
        {
            if (IsPaused) SetPaused(false);
        }

        void Update()
        {
            if (IsPaused)
            {
                UIButton.PollInput();
                if (Cursor.lockState != CursorLockMode.None) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            }

            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            // Echap ferme d'abord le téléphone ou le PC : on n'ouvre la pause qu'à l'image suivante
            bool blocked = interaction.InComputer || interaction.Busy || (phone != null && phone.IsOpen) || PlayerOverlays.ModalOpen;
            if (keyboard.escapeKey.wasPressedThisFrame && !blocked && !blockedLastFrame && !titleMode)
            {
                if (IsPaused && (showHelp || showSettings)) { showHelp = showSettings = false; }   // Echap = retour
                else SetPaused(!IsPaused);
            }
            blockedLastFrame = blocked;
        }

        void SetPaused(bool value)
        {
            IsPaused = value;
            Time.timeScale = value ? 0f : 1f;
            AudioListener.pause = value;
            showHelp = false;
            showSettings = false;
            confirmNewGame = false;
            if (!value) titleMode = false;
            if (!titleMode && titleCam != null) { titleCam.End(); titleCam = null; ShowHud(true); }

            if (player != null)
            {
                if (value) { inputWasEnabled = player.InputEnabled; player.InputEnabled = false; }
                else player.InputEnabled = inputWasEnabled;
            }
            Cursor.lockState = value ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = value;
        }

        void OnGUI()
        {
            if (!IsPaused) return;
            GUI.depth = -20;   // au-dessus de tout
            Loc.ApplyFont();
            BuildStyles();

            if (titleMode && !showHelp && !showSettings) { DrawTitle(); return; }

            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), titleMode ? titleBg : dim);
            float w = 440, h = showHelp ? 520 : showSettings ? 560 : 626;
            var r = new Rect((Screen.width - w) / 2f, (Screen.height - h) / 2f, w, h);
            GUI.DrawTexture(r, panel);

            float x = r.x + 30, y = r.y + 24, bw = w - 60, bh = 44, gap = 12;
            GUI.Label(new Rect(x, y, bw, 40), showHelp ? Loc.T("AIDE") : showSettings ? Loc.T("RÉGLAGES") : Loc.T("PAUSE"), title); y += 56;

            if (showSettings)
            {
                DrawSettings(x, ref y, bw, bh, gap);
                if (UIButton.Draw(new Rect(x, r.yMax - bh - 24, bw, bh), Loc.T("Retour"), button)) showSettings = false;
                return;
            }

            if (showHelp)
            {
                DrawHelp(x, ref y, bw);
                if (UIButton.Draw(new Rect(x, r.yMax - bh - 24, bw, bh), Loc.T("Retour"), button)) showHelp = false;
                return;
            }

            if (UIButton.Draw(new Rect(x, y, bw, bh), Loc.T("Reprendre"), button)) SetPaused(false);
            y += bh + gap;
            if (UIButton.Draw(new Rect(x, y, bw, bh), Loc.T("Sauvegarder"), button) && save != null)
            {
                save.Save();
                interaction.ShowMessage("Partie sauvegardée.");
            }
            y += bh + gap;
            // Langue : chaque clic passe à la suivante (English -> Français -> Español -> العربية)
            if (UIButton.Draw(new Rect(x, y, bw, bh), Loc.T("Langue") + " : " + Loc.NativeName(Loc.Current), button))
                Loc.Next();
            y += bh + gap;
            if (UIButton.Draw(new Rect(x, y, bw, bh), Loc.T("Réglages : son, souris"), button)) showSettings = true;
            y += bh + gap;
            if (UIButton.Draw(new Rect(x, y, bw, bh), Loc.T("Aide : les touches"), button)) showHelp = true;
            y += bh + gap;
            if (state != null)
            {
                if (UIButton.Draw(new Rect(x, y, bw, bh), state.expertMode ? Loc.T("Mode expert : ACTIVÉ") : Loc.T("Mode expert : désactivé"), button))
                    state.expertMode = !state.expertMode;
                GUI.Label(new Rect(x, y + bh + 2, bw, 44), Loc.Para("Expert = pas de barre jaune dès le prochain ticket, mais +30 % de paiement et +3 réputation.", small, bw), small);
                y += bh + 46;
            }

            if (!confirmNewGame)
            {
                if (UIButton.Draw(new Rect(x, y, bw, bh), Loc.T("Nouvelle partie"), button)) confirmNewGame = true;
            }
            else
            {
                if (UIButton.Draw(new Rect(x, y, bw / 2 - 6, bh), Loc.T("Annuler"), button)) confirmNewGame = false;
                if (UIButton.Draw(new Rect(x + bw / 2 + 6, y, bw / 2 - 6, bh), Loc.T("Oui, tout effacer"), button) && save != null)
                {
                    SkipNextTitle = true;
                    SetPaused(false);
                    save.NewGame();
                    return;
                }
            }
            y += bh + gap;

            if (UIButton.Draw(new Rect(x, y, bw, bh), Loc.T("Sauvegarder et quitter"), button))
            {
                if (save != null) save.Save();
                SetPaused(false);
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
        }

        /// <summary>Son, volume et sensibilité de la souris (gardés dans PlayerPrefs).</summary>
        void DrawSettings(float x, ref float y, float w, float bh, float gap)
        {
            if (UIButton.Draw(new Rect(x, y, w, bh), Sfx.Enabled ? Loc.T("Son : activé") : Loc.T("Son : coupé"), button))
                Sfx.SetEnabled(!Sfx.Enabled);
            y += bh + gap + 6;

            float vol = AudioListener.volume;
            if (Stepper(x, ref y, w, Loc.T("Volume"), $"{Mathf.RoundToInt(vol * 100)} %", out int dv))
            {
                AudioListener.volume = Mathf.Clamp01(Mathf.Round((vol + dv * 0.1f) * 10f) / 10f);
                PlayerPrefs.SetFloat(VolumeKey, AudioListener.volume);
            }

            if (player != null)
            {
                float sens = player.mouseSensitivity;
                if (Stepper(x, ref y, w, Loc.T("Sensibilité de la souris"), $"{sens * 100f:0}", out int ds))
                {
                    player.mouseSensitivity = Mathf.Clamp(sens + ds * 0.02f, 0.02f, 0.5f);
                    PlayerPrefs.SetFloat(SensKey, player.mouseSensitivity);
                }
            }
            // Vitesse du temps : lente / normale / rapide / très rapide
            int speed = Mathf.Clamp(PlayerPrefs.GetInt(SpeedKey, 1), 0, DayCycle.SpeedPresets.Length - 1);
            string[] names = { Loc.Raw("Lente"), Loc.Raw("Normale"), Loc.Raw("Rapide"), Loc.Raw("Très rapide") };
            float hourSeconds = 60f / DayCycle.SpeedPresets[speed];
            if (Stepper(x, ref y, w, Loc.T("Vitesse du temps"), Loc.F("{0} (1 h = {1:0} s)", names[speed], hourSeconds), out int dsp))
            {
                speed = Mathf.Clamp(speed + dsp, 0, DayCycle.SpeedPresets.Length - 1);
                PlayerPrefs.SetInt(SpeedKey, speed);
                if (DayCycle.Instance != null) DayCycle.Instance.minutesPerSecond = DayCycle.SpeedPresets[speed];
            }
            PlayerPrefs.Save();
            y += 6;
            GUI.Label(new Rect(x, y, w, 40), Loc.Para("Ces réglages sont gardés pour les prochaines parties.", small, w), small);
        }

        /// <summary>Une ligne "Nom   [-]  valeur  [+]". Renvoie vrai si on a cliqué (-1 ou +1 dans delta).</summary>
        bool Stepper(float x, ref float y, float w, string label, string value, out int delta)
        {
            delta = 0;
            GUI.Label(new Rect(x, y, w, 24), label, text);
            y += 28;
            if (UIButton.Draw(new Rect(x, y, 60, 40), "-", button)) delta = -1;
            GUI.Label(new Rect(x + 60, y, w - 120, 40), value, title);
            if (UIButton.Draw(new Rect(x + w - 60, y, 60, 40), "+", button)) delta = 1;
            y += 52;
            return delta != 0;
        }

        void ShowHud(bool on)
        {
            if (interaction == null) return;
            if (interaction.needs != null) interaction.needs.ShowHud = on;
            if (interaction.day != null) interaction.day.ShowHud = on;
        }

        void DrawTitle()
        {
            // Derrière le menu : la pièce, filmée par une caméra qui se balance devant le bureau
            if (titleCam == null && Event.current.type == EventType.Layout)
            {
                titleCam = TitleCamera.Begin();
                if (titleCam != null) ShowHud(false);
            }
            if (titleCam != null)
            {
                if (sidePanel == null)
                {
                    sidePanel = new Texture2D(256, 1) { wrapMode = TextureWrapMode.Clamp };
                    for (int i = 0; i < 256; i++)
                    {
                        float k = i / 255f;
                        sidePanel.SetPixel(i, 0, new Color(0.01f, 0.03f, 0.07f, Mathf.Lerp(0.94f, 0f, Mathf.SmoothStep(0.35f, 1f, k))));
                    }
                    sidePanel.Apply();
                }
                GUI.DrawTexture(new Rect(0, 0, Screen.width * 0.62f, Screen.height), sidePanel);
            }
            else GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), titleBg);

            float bw = 340, bh = 48, gap = 14;
            float cx = titleCam != null ? Mathf.Max(bw / 2f + 40f, Screen.width * 0.22f) : Screen.width / 2f;
            float y = Screen.height * 0.10f;
            // Le logo du jeu (bouclier + terminal) ; l'icône dessinée par code si l'image manque
            if (logo == null) logo = Resources.Load<Texture2D>("Branding/PatchRoom_Icon");
            float ls = Mathf.Clamp(Screen.height * 0.2f, 110f, 180f);
            GUI.DrawTexture(new Rect(cx - ls / 2f, y, ls, ls), logo != null ? logo : IconFactory.App("terminal"), ScaleMode.ScaleToFit);
            y += ls + 10;
            GUI.Label(new Rect(cx - 320, y, 640, 70), "PATCH ROOM", bigTitle); y += 70;
            GUI.Label(new Rect(cx - 320, y, 640, 30), Loc.T("Simulateur d'analyste en cybersécurité"), subtitle); y += 56;

            float x = cx - bw / 2f;
            if (UIButton.Draw(new Rect(x, y, bw, bh), hasSave ? Loc.T("Continuer") : Loc.T("Jouer"), button)) SetPaused(false);
            y += bh + gap;
            if (hasSave)
            {
                if (!confirmNewGame)
                {
                    if (UIButton.Draw(new Rect(x, y, bw, bh), Loc.T("Nouvelle partie"), button)) confirmNewGame = true;
                }
                else
                {
                    if (UIButton.Draw(new Rect(x, y, bw / 2 - 6, bh), Loc.T("Annuler"), button)) confirmNewGame = false;
                    if (UIButton.Draw(new Rect(x + bw / 2 + 6, y, bw / 2 - 6, bh), Loc.T("Oui, tout effacer"), button) && save != null)
                    {
                        SkipNextTitle = true;
                        SetPaused(false);
                        save.NewGame();
                        return;
                    }
                }
                y += bh + gap;
            }
            if (UIButton.Draw(new Rect(x, y, bw, bh), Loc.T("Langue") + " : " + Loc.NativeName(Loc.Current), button)) Loc.Next();
            y += bh + gap;
            if (UIButton.Draw(new Rect(x, y, bw, bh), Loc.T("Réglages : son, souris"), button)) showSettings = true;
            y += bh + gap;
            if (UIButton.Draw(new Rect(x, y, bw, bh), Loc.T("Quitter"), button))
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
            GUI.Label(new Rect(cx - 160, Screen.height - 34, 320, 24), "v0.5", subtitle);
        }

        void DrawHelp(float x, ref float y, float w)
        {
            void Row(ref float yy, string k, string action)
            {
                GUI.Label(new Rect(x, yy, 110, 26), Loc.T(k), key);
                GUI.Label(new Rect(x + 110, yy, w - 110, 26), Loc.T(action), text);
                yy += 28;
            }
            Row(ref y, "Z Q S D", "se déplacer (W A S D en QWERTY)");
            Row(ref y, "Souris", "regarder autour de toi");
            Row(ref y, "Maj / Espace", "courir / sauter (ça fatigue vite)");
            Row(ref y, "E", "utiliser, ouvrir, manger, dormir...");
            Row(ref y, "T", "téléphone : notes, courses, banque");
            Row(ref y, "Echap", "pause / quitter le PC / ranger le tél.");
            Row(ref y, "F2", "rapport de bug (capture + état du jeu)");
            y += 10;
            GUI.Label(new Rect(x, y, w, 140), Loc.Para(
                "Au PC : les clients écrivent dans Mail, tu répares dans le Terminal.\nBloqué ? tape  indice . Un mot inconnu ? tape  lexique .\nMange, bois, dors et douche-toi : à 0 %, il y a des conséquences !", text, w), text);
        }

        void BuildStyles()
        {
            if (title != null) return;
            dim = Tex(new Color(0f, 0f, 0f, 0.55f));
            panel = Tex(new Color(0.06f, 0.07f, 0.1f, 0.96f));
            title = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            title.normal.textColor = new Color(1f, 0.85f, 0.3f);
            button = new GUIStyle(GUI.skin.button) { fontSize = 17, fontStyle = FontStyle.Bold };
            text = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true };
            text.normal.textColor = Color.white;
            small = new GUIStyle(GUI.skin.label) { fontSize = 13, wordWrap = true };
            small.normal.textColor = new Color(0.8f, 0.82f, 0.88f);
            key = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold };
            key.normal.textColor = new Color(0.5f, 1f, 0.6f);
            bigTitle = new GUIStyle(GUI.skin.label) { fontSize = 56, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            bigTitle.normal.textColor = new Color(0.45f, 1f, 0.55f);
            subtitle = new GUIStyle(GUI.skin.label) { fontSize = 18, alignment = TextAnchor.MiddleCenter };
            subtitle.normal.textColor = new Color(0.75f, 0.8f, 0.88f);
            // fond de l'écran titre : bleu nuit presque opaque
            titleBg = new Texture2D(1, 2) { wrapMode = TextureWrapMode.Clamp };
            titleBg.SetPixel(0, 0, new Color(0.02f, 0.05f, 0.1f, 0.97f));
            titleBg.SetPixel(0, 1, new Color(0.05f, 0.12f, 0.2f, 0.93f));
            titleBg.Apply();
        }

        static Texture2D Tex(Color c)
        {
            var t = new Texture2D(1, 1);
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }
    }
}
