using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using PatchRoom.Computer;
using PatchRoom.Life;
using PatchRoom.Missions;
using PatchRoom.Phone;
using PatchRoom.Player;

namespace PatchRoom.Interaction
{
    /// <summary>
    /// Tout ce que le joueur fait avec [E] : utiliser le PC, ouvrir l'armoire ou le frigo,
    /// manger, boire, dormir, se doucher, ranger les courses...
    /// Affiche aussi les messages et l'aide à l'écran.
    /// </summary>
    public class PlayerInteraction : MonoBehaviour
    {
        public Camera playerCamera;
        public FirstPersonController player;
        public DesktopUI desktop;
        public float reach = 3f;
        public float aimAssistRadius = 0.06f;   // aide à viser les petits objets
        public float transitionTime = 0.6f;
        public bool debugRaycast = false;       // true = affiche ce que vise le joueur (pour déboguer)

        [System.NonSerialized] public Core.MissionManager missions;
        [System.NonSerialized] public Core.DayCycle day;
        [System.NonSerialized] public NeedsSystem needs;
        [System.NonSerialized] public PhoneUI phone;

        public NeedsSystem Needs => needs;
        public bool InComputer { get; private set; }
        public bool Busy { get; private set; }

        ComputerTerminal targetComputer;
        Interactable targetObject;
        bool hasUsedComputer;

        /// <summary>Cache le panneau "Bienvenue" (partie chargée : le joueur connaît déjà les touches).</summary>
        public void HideWelcome() => hasUsedComputer = true;
        Vector3 savedLocalPos;
        Quaternion savedLocalRot;
        string lastHit;

        string message;
        float messageUntil;
        float fade;            // 0 = transparent, 1 = écran noir
        string fadeText = "";

        GUIStyle promptStyle, panelTitle, panelText, keyStyle, messageStyle;
        Texture2D panelTexture;

        /// <summary>Énergie perdue par seconde de course (1 minute de course = -15 %).</summary>
        public const float SprintEnergyPerSecond = 0.25f;
        bool refusedHooked;

        void OnRefused(string what)
        {
            float load = World.Basket.Instance != null ? World.Basket.Instance.SpeedFactor : 1f;
            if (load <= 0.7f) ShowMessage("Ton sac est trop lourd pour courir ou sauter.", 3f);
            else ShowMessage(what == "jump" ? "Tu es trop fatigué pour sauter. Mange ou dors un peu." : "Tu es trop fatigué pour courir. Mange ou dors un peu.", 3f);
        }

        void Update()
        {
            if (!refusedHooked && player != null) { player.Refused += OnRefused; refusedHooked = true; }
            // fatigue / faim, et poids du sac de courses
            float load = World.Basket.Instance != null ? World.Basket.Instance.SpeedFactor : 1f;
            player.SpeedMultiplier = (needs != null ? needs.SpeedMultiplier : 1f) * load;

            // Courir et sauter fatiguent : l'effort est retiré de l'énergie (et donne un peu soif)
            if (needs != null)
            {
                player.CanSprint = needs.energy > 10f && load > 0.7f;
                player.CanJump = needs.energy > 4f && load > 0.6f;
                float effort = player.TakeExertion();
                if (effort > 0f)
                {
                    needs.energy = Mathf.Max(0f, needs.energy - effort * SprintEnergyPerSecond);
                    needs.thirst = Mathf.Max(0f, needs.thirst - effort * SprintEnergyPerSecond * 0.4f);
                }
            }

            // Dans l'éditeur, un clic peut re-verrouiller le curseur : on le libère tant qu'on est au PC
            if (InComputer && Cursor.lockState != CursorLockMode.None)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            if (Core.PauseMenu.IsPaused || PlayerOverlays.ModalOpen) return;

            // On se promène dans le logement : la souris doit être cachée et capturée (sinon le curseur reste à l'écran,
            // par exemple après être revenu dans la fenêtre du jeu)
            if (!InComputer && !Busy && (phone == null || !phone.IsOpen) && Application.isFocused
                && Cursor.lockState != CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            var keyboard = Keyboard.current;
            if (keyboard == null || Busy) return;

            if (InComputer)
            {
                if (keyboard.escapeKey.wasPressedThisFrame) StartCoroutine(ExitComputer());
                return;
            }

            if (phone != null && phone.IsOpen) return;

            FindTarget();

            if (!keyboard.eKey.wasPressedThisFrame) return;
            if (targetComputer != null)
            {
                // PC éteint : [E] l'allume ; il faut attendre qu'il ait démarré pour s'en servir
                if (!targetComputer.Powered && Core.Outage.PowerCut)
                    ShowMessage("Coupure de courant : le PC ne peut pas s'allumer.", 3f);
                else if (!targetComputer.Powered)
                {
                    targetComputer.SetPower(true);
                    Core.Sfx.Play("click", 0.7f);
                    ShowMessage("Le PC démarre...");
                }
                else if (!targetComputer.Ready) ShowMessage("Le PC démarre...");
                else StartCoroutine(EnterComputer(targetComputer));
            }
            else if (targetObject != null) targetObject.Interact(this);
            else if (debugRaycast) ShowMessage("[debug] vise : " + (lastHit ?? "rien"));
        }

        void FindTarget()
        {
            targetComputer = null;
            targetObject = null;
            lastHit = null;
            var cam = playerCamera.transform;

            // 1) Ce qui est exactement au centre de l'écran
            float maxDistance = reach;
            if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, reach))
            {
                maxDistance = hit.distance + 0.1f;   // pas d'objet caché derrière un mur
                lastHit = $"{hit.collider.name} {hit.distance:0.00}m";
                // Un objet à part sur le bureau (bouton de la tour, lampe) passe avant "utiliser le PC"
                var direct = hit.collider.GetComponent<Interactable>();
                if (direct != null)
                {
                    targetObject = direct;
                    return;
                }
                targetComputer = hit.collider.GetComponentInParent<ComputerTerminal>();
                if (targetComputer == null) targetObject = hit.collider.GetComponentInParent<Interactable>();
                if (targetComputer != null || targetObject != null) return;
            }

            // 2) Sinon, un petit objet juste à côté du centre (bouteille, clé USB...)
            float best = float.MaxValue;
            foreach (var h in Physics.SphereCastAll(cam.position, aimAssistRadius, cam.forward, reach))
            {
                var interactable = h.collider.GetComponentInParent<Interactable>();
                if (interactable != null && h.distance < best && h.distance <= maxDistance)
                {
                    best = h.distance;
                    targetObject = interactable;
                }
            }
        }

        public void ShowMessage(string text, float seconds = 4f)
        {
            message = Core.Loc.Raw(text);   // traduit si c'est une phrase connue
            messageUntil = Time.time + seconds;
        }

        // ---------- PC ----------

        ComputerTerminal usedComputer;

        /// <summary>"Éteindre" dans PatchOS : on se lève et le PC s'éteint.</summary>
        public void ShutdownComputer()
        {
            if (InComputer && !Busy) StartCoroutine(ExitComputer());
            if (usedComputer != null) usedComputer.SetPower(false);
            ShowMessage("PC éteint. Il ne consomme plus d'électricité.");
        }

        IEnumerator EnterComputer(ComputerTerminal computer)
        {
            usedComputer = computer;
            Busy = true;
            InComputer = true;
            hasUsedComputer = true;
            player.InputEnabled = false;
            if (needs != null) needs.ShowHud = false;
            if (day != null) day.ShowHud = false;

            Transform cam = playerCamera.transform;
            savedLocalPos = cam.localPosition;
            savedLocalRot = cam.localRotation;

            yield return MoveCamera(cam, cam.position, cam.rotation,
                computer.viewPoint.position, computer.viewPoint.rotation);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            desktop.Show();
            Busy = false;
        }

        IEnumerator ExitComputer()
        {
            Busy = true;
            desktop.Hide();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            Transform cam = playerCamera.transform;
            Transform body = cam.parent;
            yield return MoveCamera(cam, cam.position, cam.rotation,
                body.TransformPoint(savedLocalPos), body.rotation * savedLocalRot);

            cam.localPosition = savedLocalPos;
            cam.localRotation = savedLocalRot;
            InComputer = false;
            player.InputEnabled = true;
            if (needs != null) needs.ShowHud = true;
            if (day != null) day.ShowHud = true;
            Busy = false;
        }

        IEnumerator MoveCamera(Transform cam, Vector3 p0, Quaternion r0, Vector3 p1, Quaternion r1)
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / transitionTime;
                float k = Mathf.SmoothStep(0f, 1f, t);
                cam.SetPositionAndRotation(Vector3.Lerp(p0, p1, k), Quaternion.Slerp(r0, r1, k));
                yield return null;
            }
        }

        // ---------- Dormir et se doucher (écran qui s'assombrit) ----------

        public void Sleep() => StartCoroutine(FadeAction("Zzz...", 1.5f, () => needs.Sleep(),
            "Tu as bien dormi. Énergie 100 %, mais tu as un peu faim et soif."));

        /// <summary>Dormir le soir : on se réveille le lendemain matin (nouveau jour, nouveaux tickets).</summary>
        public void SleepNight()
        {
            if (Busy) return;
            StartCoroutine(FadeAction("Bonne nuit... Zzz", 2f, () =>
            {
                needs.Sleep();
                day.StartNextDay();
            }, "Bonjour ! Nouveau jour. Tes nouveaux tickets t'attendent dans Mail (au PC)."));
        }

        /// <summary>Petite sieste de 2 heures dans la journée.</summary>
        public void Nap()
        {
            if (Busy) return;
            float gain = needs != null && needs.state != null ? needs.state.NapEnergyGain : 40f;   // lit ergonomique
            StartCoroutine(FadeAction("Petite sieste...", 1.5f, () =>
            {
                needs.energy = Mathf.Min(100f, needs.energy + gain);
                needs.hunger = Mathf.Max(0f, needs.hunger - 8f);
                needs.thirst = Mathf.Max(0f, needs.thirst - 8f);
                day.Advance(120f);
            }, Core.Loc.R("2 heures de sieste : énergie +{0} %. Attention aux heures limites des tickets !", Mathf.RoundToInt(gain))));
        }

        /// <summary>2h du matin et toujours debout : on s'endort là où on est.</summary>
        public void PassOutAtNight()
        {
            if (InComputer) StartCoroutine(ExitComputer());
            if (phone != null && phone.IsOpen) phone.Close();
            StartCoroutine(FadeAction("Il est 2h du matin... tu t'endors sur place.", 2f, () =>
            {
                needs.Sleep();
                needs.energy = needs.state != null ? needs.state.PassOutWakeEnergy : 60f;   // lit ergonomique
                day.StartNextDay(9.5f);
            }, Core.Loc.R("Réveil à 9h30, courbaturé (énergie {0} %). Couche-toi plus tôt : les clients n'attendent pas !", Mathf.RoundToInt(needs.energy))));
        }

        public void TakeShower()
        {
            Core.Sfx.Play("water", 0.8f);
            StartCoroutine(FadeAction("Sous la douche...", 1.0f, () => needs.Shower(),
            "Ahh, ça fait du bien ! Hygiène 100 %."));
        }

        /// <summary>Énergie à 0 trop longtemps : on s'endort sur place (et on perd du temps).</summary>
        public void Faint()
        {
            if (Busy) return;
            if (InComputer) StartCoroutine(ExitComputer());
            if (phone != null && phone.IsOpen) phone.Close();
            StartCoroutine(FadeAction("Tu t'es endormi d'épuisement...", 2.5f, () =>
            {
                needs.energy = 45f;   // une mauvaise nuit par terre : on récupère moins que dans un lit
                needs.hunger = Mathf.Max(0f, needs.hunger - 15f);
                needs.thirst = Mathf.Max(0f, needs.thirst - 15f);
            }, "Tu t'es réveillé par terre, courbaturé. Énergie 45 %. La prochaine fois, va au lit !"));
        }

        /// <summary>Faim et soif à 0 trop longtemps : malaise, intervention des secours (payante).</summary>
        public void Collapse(Core.GameState state)
        {
            if (Busy) return;
            if (InComputer) StartCoroutine(ExitComputer());
            if (phone != null && phone.IsOpen) phone.Close();
            const int cost = 200;
            StartCoroutine(FadeAction("Malaise... les secours arrivent.", 3f, () =>
            {
                needs.hunger = 40f;
                needs.thirst = 50f;
                state.Debit(cost, Core.Loc.Raw("Intervention des secours (malaise)"));
            }, Core.Loc.R("Les secours t'ont soigné (-{0} DH). Mange et bois régulièrement : surveille tes barres !", cost)));
        }

        IEnumerator FadeAction(string text, float hold, System.Action action, string after)
        {
            Busy = true;
            player.InputEnabled = false;
            fadeText = Core.Loc.Raw(text);

            for (fade = 0f; fade < 1f; fade += Time.deltaTime / 1f) yield return null;
            fade = 1f;
            action();
            yield return new WaitForSeconds(hold);
            for (; fade > 0f; fade -= Time.deltaTime / 1f) yield return null;
            fade = 0f;

            ShowMessage(after);
            player.InputEnabled = true;
            Busy = false;
        }

        // ---------- Interface à l'écran ----------

        void OnGUI()
        {
            GUI.depth = -10;   // au-dessus du bureau du PC et du téléphone
            Core.Loc.ApplyFont();
            BuildStyles();

            if (fade > 0f)
            {
                GUI.color = new Color(0, 0, 0, fade);
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
                if (fade > 0.9f)
                    GUI.Label(new Rect(0, Screen.height / 2f - 20, Screen.width, 40), Core.Loc.Show(fadeText), promptStyle);
                return;
            }

            DrawMessage();
            if (InComputer || (phone != null && phone.IsOpen)) return;

            float cx = Screen.width / 2f, cy = Screen.height / 2f;
            GUI.Label(new Rect(cx - 10, cy - 12, 20, 24), "+", promptStyle);

            if (!Busy)
            {
                string prompt = targetComputer != null
                                  ? Core.Loc.Raw(!targetComputer.Powered ? "Allumer le PC" : !targetComputer.Ready ? "Le PC démarre..." : "Utiliser le PC")
                              : targetObject != null ? targetObject.Prompt   // déjà traduit par l'objet
                              : null;
                if (prompt != null)
                    GUI.Label(new Rect(cx - 300, cy + 40, 600, 40), Core.Loc.Show("[E] " + prompt), promptStyle);
            }

            if (!hasUsedComputer) DrawWelcomePanel();
            else DrawObjectiveReminder();
        }

        void DrawMessage()
        {
            if (message == null || Time.time >= messageUntil) return;
            float cx = Screen.width / 2f;
            var rect = new Rect(cx - 380, Screen.height - 190, 760, 70);
            GUI.DrawTexture(rect, panelTexture);
            GUI.Label(new Rect(rect.x + 16, rect.y + 10, rect.width - 32, rect.height - 20), Core.Loc.Para(message, messageStyle, rect.width - 32), messageStyle);
        }

        void DrawWelcomePanel()
        {
            float w = Mathf.Min(480f, Screen.width - 40f);
            var rect = new Rect(20, 20, w, 436);
            GUI.DrawTexture(rect, panelTexture);

            float x = rect.x + 18, y = rect.y + 14, lh = 26;
            GUI.Label(new Rect(x, y, w, lh), Core.Loc.T("BIENVENUE CHEZ TOI"), panelTitle); y += lh + 4;
            GUI.Label(new Rect(x, y, w - 36, lh * 2), Core.Loc.Para("Tu es analyste en cybersécurité et tu travailles de chez toi. Un client t'attend sur le PC.", panelText, w - 36), panelText); y += lh * 2 + 6;

            GUI.Label(new Rect(x, y, w, lh), Core.Loc.T("COMMENT JOUER"), panelTitle); y += lh;
            DrawKey(x, ref y, lh, "Z Q S D", "se déplacer (W A S D en QWERTY)");
            DrawKey(x, ref y, lh, Core.Loc.T("Souris"), "regarder autour de toi");
            DrawKey(x, ref y, lh, "Maj / Espace", "courir / sauter (ça fatigue vite)");
            DrawKey(x, ref y, lh, "E", "utiliser, ouvrir, manger, boire, dormir");
            DrawKey(x, ref y, lh, "T", "sortir le téléphone (notes, courses, banque)");
            DrawKey(x, ref y, lh, Core.Loc.T("Echap"), "pause / se lever du PC / ranger le tél.");
            y += 6;
            GUI.Label(new Rect(x, y, w - 36, lh * 2), Core.Loc.Para("Surveille tes barres en bas à gauche : mange, bois, dors et prends ta douche.", panelText, w - 36), panelText); y += lh * 2 + 4;
            GUI.Label(new Rect(x, y, w - 36, lh), Core.Loc.T("OBJECTIF : va au bureau et utilise le PC."), panelTitle);
        }

        void DrawKey(float x, ref float y, float lh, string key, string action)
        {
            GUI.Label(new Rect(x, y, 110, lh), Core.Loc.T(key), keyStyle);
            GUI.Label(new Rect(x + 110, y, 340, lh), Core.Loc.T(action), panelText);
            y += lh;
        }

        void DrawObjectiveReminder()
        {
            string text = Core.Loc.Show((missions != null ? missions.ReminderText : "") + "   " + Core.Loc.Raw("[T] téléphone"));
            var size = panelTitle.CalcSize(new GUIContent(text));
            var rect = new Rect(20, 20, size.x + 36, size.y + 20);
            GUI.DrawTexture(rect, panelTexture);
            GUI.Label(new Rect(rect.x + 18, rect.y + 10, size.x + 4, size.y), text, panelTitle);
        }

        void BuildStyles()
        {
            if (promptStyle != null) return;

            promptStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 22, fontStyle = FontStyle.Bold };
            promptStyle.normal.textColor = Color.white;

            panelTitle = new GUIStyle(GUI.skin.label) { fontSize = 17, fontStyle = FontStyle.Bold };
            panelTitle.normal.textColor = new Color(1f, 0.85f, 0.3f);

            panelText = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true };
            panelText.normal.textColor = Color.white;

            keyStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
            keyStyle.normal.textColor = new Color(0.5f, 1f, 0.6f);

            messageStyle = new GUIStyle(panelText) { fontSize = 18, alignment = TextAnchor.MiddleCenter };

            panelTexture = new Texture2D(1, 1);
            panelTexture.SetPixel(0, 0, new Color(0f, 0f, 0f, 0.78f));
            panelTexture.Apply();
        }
    }
}
