using System.Linq;
using UnityEngine;
using PatchRoom.Computer;
using PatchRoom.Interaction;
using PatchRoom.Life;
using PatchRoom.Missions;
using PatchRoom.Phone;
using PatchRoom.Player;
using PatchRoom.Terminal;

namespace PatchRoom.Core
{
    /// <summary>
    /// Point d'entrée du jeu : quand tu appuies sur Play, ce script construit le studio,
    /// le joueur, le PC (bureau + terminal + mails), le téléphone, les missions,
    /// puis charge la sauvegarde si elle existe.
    /// Aucune configuration de scène n'est nécessaire.
    /// </summary>
    public class MVP0Game : MonoBehaviour
    {
        // Mettre à false le jour où on aura de vraies scènes construites à la main.
        public static bool AutoStart = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (!AutoStart) return;
            if (FindAnyObjectByType<MVP0Game>() != null) return;
            new GameObject("PatchRoom_MVP0").AddComponent<MVP0Game>();
        }

        void Awake()
        {
            Loc.Load();   // langue choisie (anglais par défaut)
            DisableSceneCamerasAndLights();

            var state = gameObject.AddComponent<GameState>();
            var day = gameObject.AddComponent<DayCycle>();
            gameObject.AddComponent<Electricity>().state = state;   // compteur électrique

            // Terminal (le ticket affiché est choisi par le MissionManager plus bas)
            var terminalView = gameObject.AddComponent<TerminalView>();

            // Joueur
            var player = new GameObject("Player");
            player.transform.SetParent(transform, false);
            player.layer = 2; // "Ignore Raycast" : le rayon de visée ne doit pas toucher le joueur lui-même
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.3f;
            controller.center = new Vector3(0f, 0.9f, 0f);

            var cameraGo = new GameObject("PlayerCamera");
            cameraGo.tag = "MainCamera";
            cameraGo.transform.SetParent(player.transform, false);
            cameraGo.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            var camera = cameraGo.AddComponent<Camera>();
            camera.nearClipPlane = 0.03f;
            camera.fieldOfView = 65f;
            Visuals.SetupCamera(camera);
            Visuals.CreatePostProcessing(transform);
            cameraGo.AddComponent<AudioListener>();

            var fps = player.AddComponent<FirstPersonController>();
            fps.cameraPivot = cameraGo.transform;
            var needs = player.AddComponent<NeedsSystem>();
            needs.state = state;

            // Logement : on commence toujours dans la chambre
            var home = gameObject.AddComponent<HomeManager>();
            home.player = fps;
            var lighting = gameObject.AddComponent<HomeLighting>();
            lighting.day = day;

            // Mails + tickets
            var mail = new MailBox();
            var missions = gameObject.AddComponent<MissionManager>();
            missions.state = state;
            missions.mail = mail;
            missions.view = terminalView;
            missions.needs = needs;
            missions.day = day;
            terminalView.StatusText = () => missions.TimerText;

            // Bureau du PC
            var desktop = gameObject.AddComponent<DesktopUI>();
            desktop.terminal = terminalView;
            desktop.mail = mail;
            desktop.state = state;
            desktop.needs = needs;
            desktop.missions = missions;
            desktop.home = home;

            // Interactions (E)
            var interaction = cameraGo.AddComponent<PlayerInteraction>();
            desktop.shutdown = interaction.ShutdownComputer;
            var overlays = cameraGo.AddComponent<PlayerOverlays>();   // flèche de guidage, livre, bilan du jour
            var basket = player.AddComponent<World.Basket>();           // sac de courses (poids)
            var picker = cameraGo.AddComponent<World.ShopPicker>();     // "combien en prendre ?" au supermarché
            picker.player = fps;
            picker.interaction = interaction;

            // Imprévus : coupure de courant, panne d'internet, attaque contre ton PC
            var events = gameObject.AddComponent<RandomEvents>();
            events.state = state;
            events.missions = missions;
            events.day = day;
            events.interaction = interaction;
            interaction.playerCamera = camera;
            interaction.player = fps;
            interaction.desktop = desktop;
            overlays.cam = camera;
            overlays.player = fps;
            overlays.interaction = interaction;
            overlays.state = state;
            interaction.missions = missions;
            interaction.needs = needs;
            interaction.day = day;

            // Livraison + téléphone (T)
            var delivery = gameObject.AddComponent<DeliveryService>();
            delivery.player = interaction;
            home.delivery = delivery;

            // Quand le logement est (re)construit, tout le monde récupère les nouvelles références
            home.Rebuilt += refs =>
            {
                desktop.wardrobe = refs.wardrobe;
                delivery.dropPoint = refs.deliveryPoint;
                delivery.fridge = refs.fridge;
                lighting.SetWindows(refs);
                state.homeName = RoomBuilder.Info(home.Tier).name;
                state.rentAmount = RoomBuilder.Info(home.Tier).rentPerMonth;
            };
            home.Build(HomeTier.Chambre, stockFridge: true);
            home.TeleportPlayerToSpawn();

            var phone = gameObject.AddComponent<PhoneUI>();
            phone.state = state;
            phone.delivery = delivery;
            phone.missions = missions;
            delivery.state = state;
            phone.player = interaction;
            interaction.phone = phone;

            // Le quartier dehors : la rue et le supermarché d'en face
            var outside = gameObject.AddComponent<World.OutsideWorld>();
            outside.player = fps;
            outside.interaction = interaction;
            outside.cam = camera;
            outside.state = state;
            outside.delivery = delivery;
            outside.basket = basket;

            // Sauvegarde : on charge la partie précédente, sinon nouvelle partie
            var save = gameObject.AddComponent<SaveSystem>();
            save.outside = outside;
            save.basket = basket;
            save.state = state;
            save.missions = missions;
            save.needs = needs;
            save.player = fps;
            save.mail = mail;
            save.home = home;
            save.day = day;
            save.delivery = delivery;
            phone.save = save;

            bool loaded = save.Load();
            if (!loaded)
            {
                AddStartingEmails(mail);
                // Nouvelle partie : la formation Linux d'abord (le chef l'explique dans le dernier email)
                mail.Add("chef@patchroom.ma", Loc.Raw("Avant tout : ta formation Linux"), Loc.Raw(TrainingMailFr));
                missions.StartDay(day.Day);
            }
            else
            {
                interaction.HideWelcome();
                interaction.ShowMessage(Loc.R("Partie chargée : {0}. Bon retour !  (Echap = pause)", day.Header), 5f);
            }

            // Emails pièges réguliers
            var trainer = gameObject.AddComponent<PhishingTrainer>();
            trainer.mail = mail;
            trainer.state = state;
            desktop.phishing = trainer;

            // Menu pause (Echap)
            var pause = gameObject.AddComponent<PauseMenu>();
            pause.interaction = interaction;
            pause.phone = phone;
            pause.player = fps;
            pause.save = save;
            pause.state = state;
            state.StartDayStats();   // point de départ du bilan de la journée

            // F2 = rapport de bug (capture + état du jeu)
            var bug = gameObject.AddComponent<BugReport>();
            bug.state = state;
            bug.missions = missions;
            bug.needs = needs;
            bug.interaction = interaction;
            bug.home = home;
            pause.ShowTitle(SaveSystem.HasSave);   // écran titre au lancement

            // Conséquences des besoins à 0
            needs.Fainted += interaction.Faint;
            needs.Collapsed += () => interaction.Collapse(state);

            // Nouveau jour : déménagement éventuel, loyer, nouveaux tickets, sauvegarde
            day.ForcedSleep += interaction.PassOutAtNight;
            day.NewDay += d =>
            {
                // La nuit tombe alors qu'on est dehors : on se réveille chez soi
                if (outside.IsOutside) outside.GoHomeByFrontDoor(silent: true);

                // Bilan de la journée qui vient de finir (avant le loyer et les nouveaux tickets)
                var t = missions.Today;
                overlays.ShowSummary(new DaySummary
                {
                    day = d - 1,
                    total = t.Count,
                    solved = t.Count(x => x.done || x.ToCash),
                    late = t.Count(x => (x.done || x.ToCash) && x.late),
                    expired = t.Count(x => x.Open),
                    earned = state.dayEarned,
                    spent = state.daySpent,
                    repDelta = state.reputation - state.dayRepStart,
                    kwh = state.kwhThisMonth - state.dayKwhStart,
                });
                state.StartDayStats();


                if (home.PendingTier >= 0)
                {
                    var tier = (HomeTier)home.PendingTier;
                    home.PendingTier = -1;
                    home.MoveTo(tier);
                    mail.Add("contact@immo-casa.ma", Loc.R("Bienvenue dans ton {0} !", Loc.Raw(RoomBuilder.Info(tier).name)),
                        Loc.R("Bonjour,\n\nLe déménagement est terminé : tes courses sont dans le frigo et tes outils dans l'armoire.\nLoyer : {0} DH par mois (+ électricité selon ta consommation).\n\nL'agence Immo Casa", state.rentAmount));
                }
                state.OnNewDay();
                missions.StartDay(d);   // (compte aussi les tickets perdus d'hier)
                state.Sms(Loc.Raw("Supermarché"), Life.Deals.SmsText());   // les promos du jour

                // Lundi matin (jour 8, 15, 22...) : évaluation de la semaine qui vient de finir
                if (d > 1 && (d - 1) % 7 == 0) WeeklyReview.Send(state, mail, (d - 1) / 7);
                save.Save();
            };

            // Événements : sons, paiements, loyer
            mail.Received += _ => Sfx.Play("notify", 0.6f);
            missions.MissionCompleted += _ =>
            {
                desktop.Notify(Loc.Raw("Mission réglée ! Va dans Mail et clique 'Encaisser' pour être payé."));
                save.Save();
            };
            missions.CashedIn += _ => save.Save();
            missions.TicketArrived += t =>
            {
                // Un client vient d'écrire : SMS sur le téléphone + petit message à l'écran
                state.Sms(t.Client, Loc.R("Nouveau ticket #{0:000} : {1} DH, à régler avant {2}. Détails dans Mail, au PC.",
                    t.number, t.pay, DayCycle.Format(t.deadline)));
                desktop.Notify(Loc.R("Nouveau ticket #{0:000} de {1} ({2} DH, avant {3})", t.number, t.Client, t.pay, DayCycle.Format(t.deadline)));
            };
            state.RentCharged += paid =>
            {
                if (paid)
                    mail.Add("proprietaire@immo-casa.ma", Loc.Raw("Loyer prélevé"),
                        Loc.R("Bonjour,\n\nLe loyer du mois ({0} : {1} DH) a bien été prélevé.\nProchain prélèvement dans 30 jours.\n\nVotre propriétaire, M. Bennani",
                            Loc.Raw(state.homeName), state.rentAmount));
                else
                {
                    Sfx.Play("error");
                    state.reputation = Mathf.Max(0, state.reputation - 5);
                    mail.Add("proprietaire@immo-casa.ma", Loc.Raw("RETARD DE LOYER !"),
                        Loc.R("Bonjour,\n\nLe loyer ({0} DH) a été prélevé mais votre compte est à DÉCOUVERT ({1} DH).\nMerci de régulariser vite : travaillez sur des tickets pour être payé.\nTant que le compte est négatif, vous ne pouvez plus rien acheter.\n\nM. Bennani",
                            state.rentAmount, state.money));
                }
            };

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        static void AddStartingEmails(MailBox mail)
        {
            // Ajoutés du plus ancien au plus récent (le plus récent s'affiche en haut)
            mail.AddWithLink("cadeau@promo-gagnant.xyz", Loc.Raw("FÉLICITATIONS ! Vous avez gagné un iPhone 17 !!!"),
                Loc.Raw("Cher client,\n\nVous êtes notre 1 000 000e visiteur ! Pour recevoir votre iPhone 17 GRATUIT, connectez-vous avec votre email et votre mot de passe.\n\nOffre valable 10 minutes seulement !!!"),
                "http://iphone-gratuit-cadeau.xyz/login", true, MailBox.IphoneClues);

            mail.Add("rh@patchroom.ma", Loc.Raw("Bienvenue dans l'équipe Patch Room !"), Loc.Raw(WelcomeBodyFr));
        }

        /// <summary>Email du chef au début d'une nouvelle partie : la formation Linux d'abord.</summary>
        public const string TrainingMailFr =
                "Bonjour et bienvenue !\n\nAvant de te confier des clients, tu dois connaître les commandes Linux.\n\n" +
                "Sur le bureau du PC, ouvre l'icône FORMATION (en haut à gauche) :\n" +
                "- 6 petits modules : se repérer, fichiers, logs, programmes, droits, réseau ;\n" +
                "- dans chaque module, un cours puis des exercices dans un terminal d'entraînement ;\n" +
                "- à la fin, un examen pratique : 8 tâches réussies sur 10.\n\n" +
                "Ensuite seulement, les clients pourront t'écrire. Tu as toute la journée, prends ton temps.\n\n" +
                "Ton chef, M. Chraibi";

        /// <summary>Texte d'origine (français) de l'email de bienvenue : la traduction est dans LocTable.</summary>
        public const string WelcomeBodyFr =
                "Salut et bienvenue !\n\n" +
                "Tu travailles maintenant comme analyste en cybersécurité, depuis ton studio.\n\n" +
                "COMMENT ÇA MARCHE :\n" +
                "1. Les clients t'envoient leurs problèmes par email (ici, dans Mail).\n" +
                "2. Tu ouvres le TERMINAL (icône >_ sur le bureau) pour te connecter à leur serveur et réparer.\n" +
                "3. Quand c'est réglé, tu es payé : regarde l'application Banque.\n" +
                "4. Avec ton argent, tu achètes des outils dans le PatchStore, ou des courses avec ton téléphone (touche T).\n\n" +
                "N'oublie pas de manger, boire, dormir et te doucher : un analyste fatigué fait des erreurs !\n\n" +
                "Attention aussi aux emails avec des liens : c'est à TOI de repérer les pièges.\n" +
                "Pour chaque email avec un lien : 'Signaler phishing' (bonus si c'est un piège) ou 'Ouvrir le lien'.\n\n" +
                "Tu te sens à l'aise ? Active le MODE EXPERT dans le menu pause (Echap) : pas de guide, mais +30 % de paiement.\n\n" +
                "TA JOURNÉE DE TRAVAIL : de 8:00 à 18:00. Les clients écrivent à n'importe quel moment (tu reçois un SMS) :\n" +
                "parfois 3 dans la même heure, parfois rien pendant 2 heures. Chaque ticket a son PAIEMENT et son HEURE LIMITE.\n" +
                "Dans Mail, clique 'Travailler sur ce ticket', puis ouvre le Terminal. À partir de 18:00, va dormir pour passer au jour suivant.\n" +
                "Tu commences dans une petite chambre (loyer 1200 DH / mois). Avec l'app Immo, tu pourras déménager dans un studio, puis un appartement.\n" +
                "L'électricité se paie chaque mois avec le loyer : éteins les lumières (interrupteurs près des portes) et le PC quand tu ne t'en sers pas.\n" +
                "Ta progression est sauvegardée automatiquement (téléphone > Réglages).\n\n" +
                "L'équipe RH";

        static void DisableSceneCamerasAndLights()
        {
            foreach (var cam in Camera.allCameras)
                cam.gameObject.SetActive(false);

            foreach (var light in FindObjectsByType<Light>())
                light.enabled = false;
        }
    }
}
