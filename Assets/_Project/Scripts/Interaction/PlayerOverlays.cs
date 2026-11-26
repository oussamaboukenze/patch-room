using UnityEngine;
using UnityEngine.InputSystem;
using PatchRoom.Core;
using PatchRoom.Player;

namespace PatchRoom.Interaction
{
    /// <summary>Une flèche jaune qui guide le joueur vers un objet (ex. : un achat rangé dans l'armoire).</summary>
    public static class Waypoint
    {
        public static Transform Target { get; private set; }
        public static string Label { get; private set; }

        public static void Set(Transform target, string label)
        {
            Target = target;
            Label = label;
        }

        public static void Clear() => Target = null;
    }

    /// <summary>Le bilan d'une journée (affiché au réveil).</summary>
    public class DaySummary
    {
        public int day, solved, total, late, expired, earned, spent, repDelta;
        public float kwh;
    }

    /// <summary>Le livre "Bases de la cybersécurité" : [E] = l'ouvrir et le lire.</summary>
    public class ReadableBook : Interactable
    {
        public string title = "Livre : Bases de la cybersécurité";
        public override string Prompt => Loc.Raw("Lire : ") + Loc.Raw(title);
        public override void Interact(PlayerInteraction player) => PlayerOverlays.Instance?.OpenBook();
    }

    /// <summary>
    /// Ce qui s'affiche par-dessus le jeu quand on se promène :
    /// la flèche de guidage, le livre ouvert, le résumé de la journée.
    /// </summary>
    public class PlayerOverlays : MonoBehaviour
    {
        public static PlayerOverlays Instance { get; private set; }

        /// <summary>Vrai quand un panneau (livre, résumé) bloque le jeu.</summary>
        public static bool ModalOpen => (Instance != null && (Instance.bookOpen || Instance.summary != null)) || World.ShopPicker.IsOpen;

        [System.NonSerialized] public Camera cam;
        [System.NonSerialized] public FirstPersonController player;
        [System.NonSerialized] public PlayerInteraction interaction;
        [System.NonSerialized] public GameState state;

        DaySummary summary;
        float summarySince;
        bool bookOpen;
        int page;
        float bookSince;

        GUIStyle titleStyle, textStyle, smallStyle, labelStyle, button, pageTitle;
        Texture2D panel, paper, dim;

        // Pages du livre (texte français = clé de traduction)
        static readonly string[] PageTitles =
        {
            "1. Les mots de passe",
            "2. Reconnaître le phishing",
            "3. Mises à jour et sauvegardes",
            "4. Les commandes Linux du métier",
            "5. Réagir à une attaque",
            "6. Le moindre privilège",
        };

        static readonly string[] PageTexts =
        {
            "Un bon mot de passe est LONG : une phrase de 4 ou 5 mots vaut mieux que 'P@ssw0rd'.\nNe réutilise jamais le même mot de passe sur deux sites : si l'un fuit, tout tombe.\nUtilise un gestionnaire de mots de passe et active la double authentification (2FA), par exemple avec une clé FIDO2.",
            "Un email de phishing veut te faire cliquer VITE : urgence, menace, cadeau trop beau.\nRegarde l'adresse de l'expéditeur (attijari-wafa-bank.co n'est pas la vraie banque) et le vrai lien.\nUne banque ou un service ne te demande JAMAIS ton mot de passe par email. Dans le doute : signale.",
            "La plupart des attaques utilisent des failles déjà corrigées : fais les mises à jour.\nRègle 3-2-1 des sauvegardes : 3 copies, sur 2 supports différents, dont 1 hors ligne (clé USB débranchée).\nUne sauvegarde hors ligne est la meilleure défense contre un ransomware.",
            "ps / top : voir les programmes (le plus gourmand en premier).   kill PID : arrêter un programme.\ncrontab -l : voir les tâches planifiées (un pirate s'en sert pour revenir).\nnetstat / ss : voir les connexions et les ports ouverts.   last : qui s'est connecté.\nufw deny : bloquer une adresse IP ou un port.   chmod : changer les droits d'un fichier.",
            "1. Comprendre : lis les logs (qui, quand, depuis quelle IP).\n2. Contenir : bloque l'IP de l'attaquant, arrête le programme malveillant.\n3. Nettoyer : supprime les fichiers du pirate ET sa persistance (tâche cron, compte caché).\n4. Protéger : change les mots de passe, ferme les ports inutiles.\n5. Expliquer : un rapport clair au client, pour qu'il ne recommence pas.",
            "Donne à chaque compte et à chaque fichier le MINIMUM de droits nécessaires.\nUn fichier de mots de passe : chmod 600 (lisible seulement par son propriétaire).\nN'expose pas une base de données ou un panneau d'administration sur Internet : ferme le port.\nMoins il y a de portes ouvertes, moins il y a d'entrées pour un pirate.",
        };

        void Awake() => Instance = this;

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        // ---------- Livre ----------

        public void OpenBook()
        {
            if (bookOpen) return;
            bookOpen = true;
            bookSince = Time.unscaledTime;
            page = 0;
            Lock(true);
            Sfx.Play("click", 0.6f);
        }

        void CloseBook()
        {
            bookOpen = false;
            Lock(false);
            // Récompense la première fois qu'on lit tout le livre
            if (state != null && !state.bookRead && page >= PageTitles.Length - 1)
            {
                state.bookRead = true;
                state.reputation += 5;
                interaction?.ShowMessage("Tu as lu tout le livre : +5 réputation !");
            }
        }

        // ---------- Résumé de la journée ----------

        public void ShowSummary(DaySummary s)
        {
            summary = s;
            summarySince = Time.unscaledTime;
            Lock(true);
        }

        void CloseSummary()
        {
            summary = null;
            Lock(false);
        }

        /// <summary>Bloque / débloque le joueur et affiche / cache la souris.</summary>
        void Lock(bool on)
        {
            if (player != null) player.InputEnabled = !on && !interaction.InComputer;
            Cursor.lockState = on ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = on;
        }

        void Update()
        {
            UpdateWaypoint();
            if (!ModalOpen) return;
            UIButton.PollInput();
            if (player != null) player.InputEnabled = false;   // (le réveil après la nuit ne doit pas débloquer le joueur)
            if (Cursor.lockState != CursorLockMode.None) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }

            var k = Keyboard.current;
            if (k == null) return;
            if (bookOpen && Time.unscaledTime - bookSince > 0.3f)
            {
                if (k.escapeKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame) CloseBook();
                else if (k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame) page = Mathf.Min(PageTitles.Length - 1, page + 1);
                else if (k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame || k.qKey.wasPressedThisFrame) page = Mathf.Max(0, page - 1);
            }
            else if (summary != null && Time.unscaledTime - summarySince > 1f)
            {
                if (k.eKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame || k.escapeKey.wasPressedThisFrame)
                    CloseSummary();
            }
        }

        /// <summary>La flèche disparaît quand on est arrivé à côté de l'objet (ou s'il n'existe plus).</summary>
        void UpdateWaypoint()
        {
            if (Waypoint.Target == null || cam == null) return;
            // distance "au sol" (l'objet peut être tout en bas de l'armoire alors que les yeux sont à 1,6 m)
            var flat = cam.transform.position - Waypoint.Target.position;
            flat.y = 0f;
            if (flat.magnitude < 1.3f && !interaction.InComputer)
            {
                interaction.ShowMessage(Loc.R("C'est ici : {0}. Vise-le et appuie sur [E].", Waypoint.Label), 5f);
                Waypoint.Clear();
            }
        }

        // ---------- Dessin ----------

        void OnGUI()
        {
            GUI.depth = -12;   // au-dessus du jeu, du PC et du fondu noir
            Loc.ApplyFont();
            BuildStyles();

            if (bookOpen) DrawBook();
            else if (summary != null) DrawSummary();
            else if (!interaction.InComputer && (interaction.phone == null || !interaction.phone.IsOpen) && !PauseMenu.IsPaused)
                DrawWaypoint();
        }

        void DrawWaypoint()
        {
            var target = Waypoint.Target;
            if (target == null || cam == null) return;

            Vector3 world = target.position + Vector3.up * 0.25f;
            Vector3 sp = cam.WorldToScreenPoint(world);
            bool behind = sp.z < 0f;
            var p = new Vector2(sp.x, Screen.height - sp.y);
            if (behind) p = new Vector2(Screen.width - p.x, Screen.height - p.y);
            float distance = Vector3.Distance(cam.transform.position, target.position);
            string text = Loc.F("{0}  ({1:0} m)", Waypoint.Label, distance);

            const float m = 70f;
            bool onScreen = !behind && p.x > m && p.x < Screen.width - m && p.y > m && p.y < Screen.height - m;
            float bob = Mathf.Sin(Time.unscaledTime * 5f) * 6f;
            var arrow = IconFactory.App("arrow");

            if (onScreen)
            {
                // flèche vers le bas, au-dessus de l'objet
                DrawArrow(arrow, new Vector2(p.x, p.y - 40 + bob), 180f);
                DrawLabel(text, new Vector2(p.x, p.y - 90 + bob));
                return;
            }

            // Hors de l'écran : flèche au bord, qui montre la direction
            var c = new Vector2(Screen.width / 2f, Screen.height / 2f);
            var dir = p - c;
            if (dir.sqrMagnitude < 1f) dir = Vector2.down;
            dir.Normalize();
            float t = Mathf.Min((Screen.width / 2f - m) / Mathf.Max(0.001f, Mathf.Abs(dir.x)),
                                (Screen.height / 2f - m) / Mathf.Max(0.001f, Mathf.Abs(dir.y)));
            var pos = c + dir * t;
            float angle = Mathf.Atan2(dir.x, -dir.y) * Mathf.Rad2Deg;
            DrawArrow(arrow, pos + dir * bob * 0.5f, angle);
            DrawLabel(text, pos - dir * 60f);
        }

        void DrawArrow(Texture2D tex, Vector2 center, float angle)
        {
            var old = GUI.matrix;
            GUIUtility.RotateAroundPivot(angle, center);
            GUI.DrawTexture(new Rect(center.x - 22, center.y - 22, 44, 44), tex);
            GUI.matrix = old;
        }

        void DrawLabel(string text, Vector2 center)
        {
            var size = labelStyle.CalcSize(new GUIContent(text));
            var r = new Rect(center.x - size.x / 2f - 10, center.y - 14, size.x + 20, 28);
            GUI.DrawTexture(r, dim);
            GUI.Label(r, text, labelStyle);
        }

        void DrawBook()
        {
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), dim);
            float w = Mathf.Min(760, Screen.width - 60), h = Mathf.Min(520, Screen.height - 60);
            var r = new Rect((Screen.width - w) / 2f, (Screen.height - h) / 2f, w, h);
            GUI.DrawTexture(r, paper);
            GUI.color = new Color(0.16f, 0.45f, 0.28f);
            GUI.DrawTexture(new Rect(r.x, r.y, r.width, 8), Texture2D.whiteTexture);
            GUI.color = Color.white;

            float x = r.x + 40, tw = r.width - 80, y = r.y + 28;
            GUI.Label(new Rect(x, y, tw, 26), Loc.T("BASES DE LA CYBERSÉCURITÉ"), smallStyle); y += 30;
            GUI.Label(new Rect(x, y, tw, 36), Loc.T(PageTitles[page]), pageTitle); y += 50;
            GUI.Label(new Rect(x, y, tw, r.yMax - y - 80), Loc.Para(PageTexts[page], bookText, tw), bookText);

            float by = r.yMax - 60;
            GUI.enabled = page > 0;
            if (UIButton.Draw(new Rect(x, by, 150, 40), "<  " + Loc.T("Page précédente"), button)) page--;
            GUI.enabled = page < PageTitles.Length - 1;
            if (UIButton.Draw(new Rect(r.xMax - 40 - 150, by, 150, 40), Loc.T("Page suivante") + "  >", button)) page++;
            GUI.enabled = true;
            GUI.Label(new Rect(r.x, by, r.width, 40), $"{page + 1} / {PageTitles.Length}", smallStyle);
            if (UIButton.Draw(new Rect(r.center.x - 90, by - 50, 180, 36), Loc.T("Fermer le livre"), button)) CloseBook();
            GUI.Label(new Rect(r.x, r.yMax - 18, r.width, 18), Loc.T("Flèches gauche / droite pour tourner les pages  -  E ou Echap pour fermer"), smallStyle);
        }

        void DrawSummary()
        {
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), dim);
            float w = 520, h = 440;
            var r = new Rect((Screen.width - w) / 2f, (Screen.height - h) / 2f, w, h);
            GUI.DrawTexture(r, panel);
            float x = r.x + 36, tw = w - 72, y = r.y + 26;
            GUI.Label(new Rect(x, y, tw, 34), Loc.F("BILAN DU JOUR {0}", summary.day), titleStyle); y += 52;

            Row(ref y, x, tw, Loc.T("Tickets réglés"), $"{summary.solved} / {summary.total}");
            if (summary.late > 0) Row(ref y, x, tw, Loc.T("Dont en retard"), summary.late.ToString());
            if (summary.expired > 0) Row(ref y, x, tw, Loc.T("Tickets annulés"), summary.expired.ToString());
            Row(ref y, x, tw, Loc.T("Argent gagné"), $"+{summary.earned} DH");
            Row(ref y, x, tw, Loc.T("Argent dépensé"), $"-{summary.spent} DH");
            Row(ref y, x, tw, Loc.T("Réputation"), (summary.repDelta >= 0 ? "+" : "") + summary.repDelta);
            Row(ref y, x, tw, Loc.T("Électricité utilisée"), Loc.F("{0:0.0} kWh", summary.kwh));
            y += 10;

            string verdict = summary.total == 0 ? Loc.T("Journée calme.")
                           : summary.solved == summary.total && summary.late == 0 ? Loc.T("Journée parfaite : tous les clients sont contents !")
                           : summary.solved >= summary.total / 2f ? Loc.T("Bonne journée. Essaie de finir avant les heures limites.")
                           : Loc.T("Journée difficile : commence par les tickets les plus urgents (app Agenda).");
            GUI.Label(new Rect(x, y, tw, 50), verdict, textStyle);

            if (UIButton.Draw(new Rect(r.center.x - 110, r.yMax - 64, 220, 42), Loc.T("Commencer la journée"), button) && Time.unscaledTime - summarySince > 0.5f)
                CloseSummary();
        }

        void Row(ref float y, float x, float w, string label, string value)
        {
            GUI.Label(new Rect(x, y, w, 26), label, textStyle);
            GUI.Label(new Rect(x, y, w, 26), value, labelStyleRight);
            y += 32;
        }

        GUIStyle labelStyleRight, bookText;
        Lang stylesLang;

        void BuildStyles()
        {
            if (titleStyle != null && stylesLang == Loc.Current) return;
            stylesLang = Loc.Current;
            panel = Tex(new Color(0.08f, 0.1f, 0.14f, 0.97f));
            paper = Tex(new Color(0.98f, 0.96f, 0.9f));
            dim = Tex(new Color(0, 0, 0, 0.55f));

            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            titleStyle.normal.textColor = new Color(1f, 0.85f, 0.3f);
            textStyle = new GUIStyle(GUI.skin.label) { fontSize = 17, wordWrap = true, alignment = Loc.Start(TextAnchor.UpperLeft) };
            textStyle.normal.textColor = new Color(0.9f, 0.92f, 0.95f);
            bookText = new GUIStyle(textStyle) { fontSize = 18 };
            bookText.normal.textColor = new Color(0.12f, 0.12f, 0.14f);   // texte sombre sur le papier
            labelStyleRight = new GUIStyle(textStyle) { alignment = TextAnchor.UpperRight, fontStyle = FontStyle.Bold };
            labelStyleRight.normal.textColor = Color.white;
            smallStyle = new GUIStyle(GUI.skin.label) { fontSize = 13, alignment = TextAnchor.MiddleCenter };
            smallStyle.normal.textColor = new Color(0.45f, 0.45f, 0.5f);
            pageTitle = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold, alignment = Loc.Start(TextAnchor.UpperLeft) };
            pageTitle.normal.textColor = new Color(0.12f, 0.38f, 0.24f);
            labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            labelStyle.normal.textColor = new Color(1f, 0.86f, 0.25f);
            button = new GUIStyle(GUI.skin.button) { fontSize = 15, fontStyle = FontStyle.Bold };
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
