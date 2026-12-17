using System.Collections.Generic;
using UnityEngine;
using PatchRoom.Computer;
using PatchRoom.Interaction;
using PatchRoom.Life;

namespace PatchRoom.Core
{
    /// <summary>Les 3 logements possibles. On commence toujours dans la chambre.</summary>
    public enum HomeTier { Chambre = 0, Studio = 1, Appartement = 2 }

    /// <summary>Prix et description d'un logement (affichés dans l'application Immo).</summary>
    public class HomeInfo
    {
        public HomeTier tier;
        public string name, description;
        public int rentPerMonth;  // prélevé tous les 30 jours de jeu (avec l'électricité)
        public int deposit;       // caution payée une fois en emménageant
        public string size;
    }

    /// <summary>Les objets du logement dont le reste du jeu a besoin.</summary>
    public class StudioRefs
    {
        public ComputerTerminal computer;
        public ShelfStorage fridge;
        public ShelfStorage wardrobe;
        public Transform deliveryPoint;
        public Transform serverRack;
        public Vector3 spawnPosition;
        public float spawnYaw;
        public readonly List<Renderer> windows = new List<Renderer>();   // vitres (ville de jour / de nuit)
        public readonly List<Light> windowLights = new List<Light>();
    }

    /// <summary>
    /// Construit le logement du joueur avec des formes simples (aucun asset externe).
    /// Chaque coin (bureau, lit, cuisine, douche...) est une "zone" construite une fois,
    /// puis posée contre le bon mur selon le logement : chambre, studio ou appartement.
    /// </summary>
    public static class RoomBuilder
    {
        const float Height = 3f, Wall = 0.2f, Inner = 0.12f;

        public static readonly HomeInfo[] Homes =
        {
            new HomeInfo { tier = HomeTier.Chambre, name = "Chambre", size = "5,6 x 5 m",
                description = "Une seule pièce : lit, bureau, coin cuisine et douche. Petit mais suffisant pour débuter.",
                rentPerMonth = 1200, deposit = 0 },
            new HomeInfo { tier = HomeTier.Studio, name = "Studio", size = "8 x 8 m",
                description = "Grand espace ouvert, vraie cuisine, petit serveur dans le coin bureau, fenêtre sur la ville.",
                rentPerMonth = 3600, deposit = 3600 },
            new HomeInfo { tier = HomeTier.Appartement, name = "Appartement", size = "12 x 10 m",
                description = "Chambre, bureau, cuisine, salle de bain et salon séparés. Le confort d'un analyste senior.",
                rentPerMonth = 8000, deposit = 8000 },
        };

        public static HomeInfo Info(HomeTier tier) => Homes[(int)tier];

        public static StudioRefs Build(Transform root, HomeTier tier, bool stockFridge)
        {
            var refs = new StudioRefs();
            currentRoot = root;
            switch (tier)
            {
                case HomeTier.Chambre: BuildChambre(root, refs); break;
                case HomeTier.Studio: BuildStudio(root, refs); break;
                default: BuildAppartement(root, refs); break;
            }
            if (stockFridge)
                foreach (var id in new[] { "eau", "eau", "soda", "orange", "lben", "the", "energy",
                                           "sandwich", "tajine", "yaourt", "msemen", "pomme", "pomme" })
                    refs.fridge.AddFood(ItemCatalog.Food(id));
            return refs;
        }

        // =====================================================================
        //  LOGEMENTS
        // =====================================================================

        static void BuildChambre(Transform root, StudioRefs refs)
        {
            const float w = 5.6f, d = 5f;
            Shell(root, w, d, accentNorth: true);
            FrontDoor(Zone(root, "FrontDoor"), new Vector3(1.6f, 0, -d / 2), Vector3.forward);

            refs.computer = Place(DeskZone(Zone(root, "Desk"), whiteboard: false), DeskAnchor, Vector3.back, new Vector3(-0.9f, 0, d / 2), Vector3.back);
            Place(WindowZone(Zone(root, "Window"), refs), WindowAnchor, Vector3.back, new Vector3(1.35f, 0, d / 2), Vector3.back);
            Place(BedZone(Zone(root, "BedZone")), BedAnchor, Vector3.forward, new Vector3(-2.05f, 0, -d / 2), Vector3.forward);
            Place(ShowerZone(Zone(root, "ShowerZone")), ShowerAnchor, Vector3.forward, new Vector3(0.1f, 0, -d / 2), Vector3.forward);
            refs.fridge = Place(KitchenZone(Zone(root, "Kitchen")), KitchenAnchor, Vector3.left, new Vector3(w / 2, 0, -0.75f), Vector3.left);
            refs.wardrobe = Place(WardrobeZone(Zone(root, "WardrobeZone")), WardrobeAnchor, Vector3.right, new Vector3(-w / 2, 0, 1.6f), Vector3.right);
            Place(ShelfZone(Zone(root, "ShelfZone")), ShelfAnchor, Vector3.right, new Vector3(-w / 2, 0, 0.1f), Vector3.right);
            Place(Poster(Zone(root, "Poster1"), ProceduralTextures.PosterShield()), Vector3.zero, Vector3.back, new Vector3(w / 2, 0, 1.6f), Vector3.left);
            Rug(root, new Vector3(0, 0, 0.1f), 0f, 0.8f);

            var main = CeilingLight(root, new Vector3(0, Height, 0), 2.6f, 8f, LightShadows.Soft);
            WallSwitch(root, "main", "la lumière", new Vector3(0.85f, 0, -d / 2), Vector3.forward, 40f + 2 * 15f,
                new[] { main.light, FindLight(root, "KitchenLight"), FindLight(root, "ShowerLight") }, new[] { main.fixture });
            Ambient(0.95f);
            Visuals.CreateReflectionProbe(root, new Vector3(0, Height / 2, 0), new Vector3(w, Height, d));

            refs.deliveryPoint = Group("DeliveryPoint", root, new Vector3(1.6f, 0, -d / 2 + 0.45f));
            refs.spawnPosition = new Vector3(0.3f, 0.05f, -0.8f);
            refs.spawnYaw = 0f;
        }

        static void BuildStudio(Transform root, StudioRefs refs)
        {
            const float w = 8f, d = 8f;
            Shell(root, w, d, accentNorth: true);
            FrontDoor(Zone(root, "FrontDoor"), new Vector3(2.2f, 0, -d / 2), Vector3.forward);

            // Dans le studio, chaque zone est à sa place "d'origine"
            refs.computer = Place(DeskZone(Zone(root, "Desk"), whiteboard: true), DeskAnchor, Vector3.back, DeskAnchor, Vector3.back);
            Place(WindowZone(Zone(root, "Window"), refs), WindowAnchor, Vector3.back, WindowAnchor, Vector3.back);
            refs.serverRack = Place(RackZone(Zone(root, "RackZone")), RackAnchor, Vector3.back, RackAnchor, Vector3.back);
            Place(BedZone(Zone(root, "BedZone")), BedAnchor, Vector3.forward, BedAnchor, Vector3.forward);
            Place(ShowerZone(Zone(root, "ShowerZone")), ShowerAnchor, Vector3.forward, ShowerAnchor, Vector3.forward);
            refs.fridge = Place(KitchenZone(Zone(root, "Kitchen")), KitchenAnchor, Vector3.left, KitchenAnchor, Vector3.left);
            refs.wardrobe = Place(WardrobeZone(Zone(root, "WardrobeZone")), WardrobeAnchor, Vector3.right, WardrobeAnchor, Vector3.right);
            Place(ShelfZone(Zone(root, "ShelfZone")), ShelfAnchor, Vector3.right, ShelfAnchor, Vector3.right);
            Place(Poster(Zone(root, "Poster1"), ProceduralTextures.PosterShield()), Vector3.zero, Vector3.back, new Vector3(-w / 2, 0, -1.1f), Vector3.right);
            Place(Poster(Zone(root, "Poster2"), ProceduralTextures.PosterSunset()), Vector3.zero, Vector3.back, new Vector3(0.5f, 0, -d / 2), Vector3.forward);
            Rug(root, Vector3.zero, 0f, 1f);

            var main = CeilingLight(root, new Vector3(0, Height, 0.5f), 3.2f, 10f, LightShadows.Soft);
            WallSwitch(root, "main", "la lumière", new Vector3(1.45f, 0, -d / 2), Vector3.forward, 50f + 2 * 15f,
                new[] { main.light, FindLight(root, "KitchenLight"), FindLight(root, "ShowerLight") }, new[] { main.fixture });
            Ambient(1f);
            Visuals.CreateReflectionProbe(root, new Vector3(0, Height / 2, 0), new Vector3(w, Height, d));

            refs.deliveryPoint = Group("DeliveryPoint", root, new Vector3(2.2f, 0, -3.4f));
            refs.spawnPosition = new Vector3(0.5f, 0.05f, -1.8f);
            refs.spawnYaw = 0f;
        }

        static void BuildAppartement(Transform root, StudioRefs refs)
        {
            const float w = 12f, d = 10f;
            Shell(root, w, d, accentNorth: false);
            var innerMat = WallMat(new Color(0.88f, 0.85f, 0.8f));

            // Murs intérieurs (avec des passages de porte)
            InnerWallZ(root, 0f, -w / 2, w / 2, new[] { -1.5f, 1.5f }, 1.0f, innerMat);   // nord (chambre, bureau) / sud
            InnerWallX(root, 0f, 0f, d / 2, new float[0], 1f, innerMat);                   // chambre | bureau
            InnerWallX(root, -2.5f, -d / 2, 0f, new[] { -1.2f }, 1.0f, innerMat);          // salle de bain | salon
            InnerWallX(root, 2.5f, -d / 2, 0f, new[] { -1.2f }, 1.6f, innerMat);           // salon | cuisine

            // Carrelage au sol : salle de bain et cuisine
            var tileFloor = Materials.Textured(ProceduralTextures.Tiles(), new Vector2(4f, 5f), new Color(0.85f, 0.86f, 0.88f), 0.7f, ProceduralTextures.TilesNormal(), 0.8f);
            Box("BathFloor", root, new Vector3(-4.25f, 0.002f, -2.5f), new Vector3(3.5f, 0.004f, 5f), tileFloor, false);
            Box("KitchenFloor", root, new Vector3(4.25f, 0.002f, -2.5f), new Vector3(3.5f, 0.004f, 5f),
                Materials.Textured(ProceduralTextures.Tiles(), new Vector2(4f, 5f), new Color(0.95f, 0.9f, 0.82f), 0.7f, ProceduralTextures.TilesNormal(), 0.8f), false);

            // Mur "accent" bleu nuit derrière le bureau
            Box("OfficeAccent", root, new Vector3(3f, Height / 2, d / 2 - 0.005f), new Vector3(5.88f, Height, 0.01f), WallMat(new Color(0.2f, 0.27f, 0.33f)), false);

            // ----- Salon (entrée) -----
            FrontDoor(Zone(root, "FrontDoor"), new Vector3(0f, 0, -d / 2), Vector3.forward);
            Rug(root, new Vector3(0, 0, -2.7f), 90f, 1f);
            Sofa(root, new Vector3(2.5f - Inner / 2, 0, -3.6f), Vector3.left);
            Tv(root, new Vector3(-2.5f + Inner / 2, 0, -3.6f), Vector3.right);
            Place(Poster(Zone(root, "PosterSalon"), ProceduralTextures.PosterSunset()), Vector3.zero, Vector3.back, new Vector3(0f, 0, -Inner / 2), Vector3.back);
            var salon = CeilingLight(root, new Vector3(0, Height, -2.5f), 2.6f, 8f, LightShadows.Soft);
            WallSwitch(root, "salon", "la lumière du salon", new Vector3(-0.85f, 0, -d / 2), Vector3.forward, 40f, new[] { salon.light }, new[] { salon.fixture });

            // ----- Bureau (nord-est) -----
            refs.computer = Place(DeskZone(Zone(root, "Desk"), whiteboard: true), DeskAnchor, Vector3.back, new Vector3(3.2f, 0, d / 2), Vector3.back);
            refs.serverRack = Place(RackZone(Zone(root, "RackZone")), RackAnchor, Vector3.back, new Vector3(5.4f, 0, d / 2), Vector3.back);
            Place(WindowZone(Zone(root, "OfficeWindow"), refs), WindowAnchor, Vector3.back, new Vector3(w / 2, 0, 2.6f), Vector3.left);
            Place(ShelfZone(Zone(root, "ShelfZone")), ShelfAnchor, Vector3.right, new Vector3(Inner / 2, 0, 2.5f), Vector3.right);
            var office = CeilingLight(root, new Vector3(3f, Height, 2.5f), 2.2f, 7f, LightShadows.None);
            WallSwitch(root, "bureau", "la lumière du bureau", new Vector3(2.3f, 0, Inner / 2), Vector3.forward, 40f, new[] { office.light }, new[] { office.fixture });

            // ----- Chambre (nord-ouest) -----
            Place(BedZone(Zone(root, "BedZone")), BedAnchor, Vector3.forward, new Vector3(-4.6f, 0, d / 2), Vector3.back);
            refs.wardrobe = Place(WardrobeZone(Zone(root, "WardrobeZone")), WardrobeAnchor, Vector3.right, new Vector3(-w / 2, 0, 1.3f), Vector3.right);
            Place(WindowZone(Zone(root, "BedroomWindow"), refs), WindowAnchor, Vector3.back, new Vector3(-1.8f, 0, d / 2), Vector3.back);
            Place(Poster(Zone(root, "PosterChambre"), ProceduralTextures.PosterShield()), Vector3.zero, Vector3.back, new Vector3(-Inner / 2, 0, 2.5f), Vector3.left);
            var bedroom = CeilingLight(root, new Vector3(-3f, Height, 2.5f), 2f, 7f, LightShadows.None);
            WallSwitch(root, "chambre", "la lumière de la chambre", new Vector3(-2.3f, 0, Inner / 2), Vector3.forward, 40f, new[] { bedroom.light }, new[] { bedroom.fixture });

            // ----- Salle de bain (sud-ouest) -----
            Place(ShowerZone(Zone(root, "ShowerZone")), ShowerAnchor, Vector3.forward, new Vector3(-5.2f, 0, -d / 2), Vector3.forward);
            BathSink(root, new Vector3(-w / 2, 0, -2.2f), Vector3.right);
            var bath = CeilingLight(root, new Vector3(-4.2f, Height, -2.5f), 1.6f, 5f, LightShadows.None, new Color(0.9f, 0.95f, 1f));
            WallSwitch(root, "sdb", "la lumière de la salle de bain", new Vector3(-2.5f - Inner / 2, 0, -0.3f), Vector3.left, 40f + 15f,
                new[] { bath.light, FindLight(root, "ShowerLight") }, new[] { bath.fixture });

            // ----- Cuisine (sud-est) -----
            refs.fridge = Place(KitchenZone(Zone(root, "Kitchen")), KitchenAnchor, Vector3.left, new Vector3(w / 2, 0, -2.6f), Vector3.left);
            DiningTable(root, new Vector3(3.6f, 0, -3.4f));
            var kitchen = CeilingLight(root, new Vector3(4.2f, Height, -2.5f), 1.8f, 6f, LightShadows.None);
            WallSwitch(root, "cuisine", "la lumière de la cuisine", new Vector3(2.5f + Inner / 2, 0, -0.2f), Vector3.right, 40f + 15f,
                new[] { kitchen.light, FindLight(root, "KitchenLight") }, new[] { kitchen.fixture });

            Ambient(1.05f);
            Visuals.CreateReflectionProbe(root, new Vector3(0, Height / 2, 0), new Vector3(w, Height, d));

            refs.deliveryPoint = Group("DeliveryPoint", root, new Vector3(0.9f, 0, -d / 2 + 0.5f));
            refs.spawnPosition = new Vector3(0f, 0.05f, -3f);
            refs.spawnYaw = 0f;
        }

        // =====================================================================
        //  ZONES (coordonnées "studio d'origine", puis posées avec Place)
        // =====================================================================

        static readonly Vector3 DeskAnchor = new Vector3(0, 0, 4f);
        static readonly Vector3 WindowAnchor = new Vector3(1.95f, 0, 4f);
        static readonly Vector3 RackAnchor = new Vector3(3.4f, 0, 4f);
        static readonly Vector3 BedAnchor = new Vector3(-3.25f, 0, -4f);
        static readonly Vector3 ShowerAnchor = new Vector3(-0.9f, 0, -4f);
        static readonly Vector3 KitchenAnchor = new Vector3(4f, 0, -2.2f);
        static readonly Vector3 WardrobeAnchor = new Vector3(-4f, 0, 2.5f);
        static readonly Vector3 ShelfAnchor = new Vector3(-4f, 0, 0.4f);

        static Transform Zone(Transform root, string name) => Group(name, root, Vector3.zero);

        /// <summary>
        /// Pose une zone : son point d'ancrage (sur son mur d'origine) va sur "target",
        /// et la direction "vers la pièce" de la zone s'aligne avec celle du nouveau mur.
        /// </summary>
        static Transform currentRoot;

        static T Place<T>(T result, Vector3 anchor, Vector3 anchorInward, Vector3 target, Vector3 targetInward) where T : class
        {
            Transform zone = result is Component c ? c.transform : (Transform)(object)result;
            while (zone.parent != null && zone.parent != currentRoot) zone = zone.parent;
            float yaw = Vector3.SignedAngle(anchorInward, targetInward, Vector3.up);
            var rot = Quaternion.Euler(0, yaw, 0);
            zone.localRotation = rot;
            zone.localPosition = target - rot * anchor;
            return result;
        }

        static ComputerTerminal DeskZone(Transform root, bool whiteboard)
        {
            var wood = Wood(new Color(0.66f, 0.48f, 0.33f), 0.32f);
            var dark = Mat(new Color(0.08f, 0.08f, 0.09f), 0.5f);
            var metal = Materials.Lit(new Color(0.12f, 0.15f, 0.17f), 0.45f);
            var screen = Materials.EmissiveTexture(ProceduralTextures.DesktopScreen(), 1.25f);   // le bureau du PC, vu de la pièce
            var rgb = new Material(Mat(Color.black, 0.5f, new Color(0.55f, 0.2f, 1f) * 5f)) { name = "RgbLeds" };   // LED dont la couleur change

            var desk = Group("Desk", root, new Vector3(0, 0, 3f));
            Box("Top", desk, new Vector3(0, 0.754f, 0), new Vector3(1.64f, 0.042f, 0.8f), wood);
            Box("DeskApron", desk, new Vector3(0, 0.705f, 0.02f), new Vector3(1.43f, 0.06f, 0.61f), metal, false);
            foreach (var x in new[] { -0.73f, 0.73f })
            {
                foreach (var z in new[] { -0.32f, 0.32f })
                    Box("Leg", desk, new Vector3(x, 0.375f, z), new Vector3(0.045f, 0.75f, 0.045f), metal);
                Box("DeskFrame", desk, new Vector3(x, 0.055f, 0f), new Vector3(0.045f, 0.04f, 0.64f), metal, false);
            }

            Box("MonitorBase", desk, new Vector3(0, 0.785f, 0.2f), new Vector3(0.25f, 0.02f, 0.18f), dark);
            Box("MonitorStand", desk, new Vector3(0, 0.86f, 0.2f), new Vector3(0.06f, 0.15f, 0.06f), dark);
            Box("Monitor", desk, new Vector3(0, 1.08f, 0.2f), new Vector3(0.62f, 0.38f, 0.04f), dark);
            var screenObj = Box("Screen", desk, new Vector3(0, 1.08f, 0.177f), new Vector3(0.58f, 0.34f, 0.005f), screen, false);
            Box("Keyboard", desk, new Vector3(0, 0.79f, -0.12f), new Vector3(0.44f, 0.022f, 0.14f), Materials.Textured(ProceduralTextures.Keycaps(), Vector2.one, Color.white, 0.35f));
            Box("Mouse", desk, new Vector3(0.32f, 0.785f, -0.12f), new Vector3(0.06f, 0.02f, 0.1f), dark);
            var tower = Box("Tower", desk, new Vector3(0.6f, 0.25f, 0.1f), new Vector3(0.2f, 0.45f, 0.45f), dark);
            var powerLed = Box("PowerLed", desk, new Vector3(0.6f, 0.42f, -0.126f), new Vector3(0.03f, 0.03f, 0.005f), Mat(Color.black, 0.5f, new Color(0.55f, 0.2f, 1f) * 5f), false);


            // Tout le bureau est cliquable (écran, clavier, table...)
            var terminal = desk.gameObject.AddComponent<ComputerTerminal>();
            var viewPoint = new GameObject("ViewPoint").transform;
            viewPoint.SetParent(desk, false);
            viewPoint.localPosition = new Vector3(0, 1.08f, -0.38f);
            terminal.viewPoint = viewPoint;
            terminal.screen = screenObj.GetComponent<Renderer>();
            terminal.screenOn = screen;
            terminal.screenOff = Mat(new Color(0.02f, 0.02f, 0.025f), 0.95f);
            terminal.ledRenderers = new[] { powerLed.GetComponent<Renderer>() };
            terminal.ledOn = rgb;   // même couleur que la bande LED (elle change doucement)
            terminal.ledOff = Mat(new Color(0.05f, 0.05f, 0.06f), 0.5f);
            tower.AddComponent<PcPowerButton>().computer = terminal;   // [E] sur la tour = allumer / éteindre

            // Lampe de bureau (bras + abat-jour qui éclaire le clavier)
            var deskLamp = Group("DeskLamp", root, new Vector3(-0.6f, 0.775f, 3.25f));
            var lampMetal = Mat(new Color(0.12f, 0.12f, 0.13f), 0.7f);
            Box("Base", deskLamp, new Vector3(0, 0.01f, 0), new Vector3(0.16f, 0.02f, 0.16f), lampMetal, false);
            var arm1 = Box("Arm1", deskLamp, new Vector3(0, 0.2f, 0.03f), new Vector3(0.02f, 0.4f, 0.02f), lampMetal, false);
            arm1.transform.localRotation = Quaternion.Euler(-10f, 0, 0);
            var arm2 = Box("Arm2", deskLamp, new Vector3(0, 0.42f, -0.1f), new Vector3(0.02f, 0.02f, 0.3f), lampMetal, false);
            arm2.transform.localRotation = Quaternion.Euler(-15f, 0, 0);
            Box("Shade", deskLamp, new Vector3(0, 0.36f, -0.25f), new Vector3(0.14f, 0.07f, 0.12f), lampMetal, false);
            Box("Bulb", deskLamp, new Vector3(0, 0.322f, -0.25f), new Vector3(0.1f, 0.005f, 0.08f), Mat(Color.white, 0.5f, new Color(1f, 0.85f, 0.6f) * 6f), false);
            var spot = new GameObject("DeskLampLight").AddComponent<Light>();
            spot.transform.SetParent(deskLamp, false);
            spot.transform.localPosition = new Vector3(0, 0.3f, -0.25f);
            spot.transform.localRotation = Quaternion.Euler(75f, 160f, 0);
            spot.type = LightType.Spot;
            spot.spotAngle = 80f;
            spot.innerSpotAngle = 30f;
            spot.range = 3f;
            spot.intensity = 4f;
            spot.color = new Color(1f, 0.82f, 0.6f);
            spot.shadows = LightShadows.Soft;

            // La lampe de bureau s'allume / s'éteint avec [E]
            var lampHit = deskLamp.gameObject.AddComponent<BoxCollider>();
            lampHit.center = new Vector3(0, 0.2f, -0.1f);
            lampHit.size = new Vector3(0.2f, 0.42f, 0.4f);
            var lampSwitch = deskLamp.gameObject.AddComponent<PowerSwitch>();
            lampSwitch.id = "desklamp";
            lampSwitch.label = "la lampe de bureau";
            lampSwitch.watts = 15f;
            lampSwitch.lights = new Light[] { spot };
            lampSwitch.glows = new[] { deskLamp.Find("Bulb").GetComponent<Renderer>() };
            lampSwitch.onMaterial = Mat(Color.white, 0.5f, new Color(1f, 0.85f, 0.6f) * 6f);
            lampSwitch.offMaterial = Mat(new Color(0.85f, 0.85f, 0.8f), 0.5f);

            // Bande LED violette derrière le bureau + lueur de l'écran
            Box("LedStrip", root, new Vector3(0, 0.78f, 3.988f), new Vector3(1.55f, 0.015f, 0.01f), rgb, false);
            var ledGlow = AddLight("LedGlow", root, new Vector3(0, 0.9f, 3.85f), new Color(0.55f, 0.25f, 1f), 0.9f, 2f, LightShadows.None);
            var screenGlow = AddLight("ScreenGlow", root, new Vector3(0, 1.1f, 2.75f), new Color(0.3f, 1f, 0.55f), 0.5f, 2.2f, LightShadows.None);
            terminal.glows = new[] { ledGlow, screenGlow };
            terminal.ledRenderers = new[] { terminal.ledRenderers[0], root.Find("LedStrip").GetComponent<Renderer>() };
            Battlestation.Build(desk, root, terminal, rgb, ledGlow);   // écran des logs, clavier RGB, chaise gamer, enseigne...
            if (root.gameObject.scene.name == "StreetArtPreview")
                Battlestation.BuildStudioPreview(desk, tower, terminal, rgb);
            terminal.SetPower(false, instant: true);   // au départ, le PC est éteint

            // Multiprise et câble sous le bureau
            Box("PowerStrip", root, new Vector3(0.3f, 0.02f, 3.7f), new Vector3(0.35f, 0.04f, 0.07f), Mat(new Color(0.92f, 0.92f, 0.9f), 0.4f), false);
            Box("Cable1", root, new Vector3(0.45f, 0.006f, 3.5f), new Vector3(0.012f, 0.012f, 0.35f), Mat(new Color(0.05f, 0.05f, 0.05f)), false);

            if (whiteboard)
                Box("Whiteboard", root, new Vector3(-1.9f, 1.55f, 3.98f), new Vector3(1.4f, 0.9f, 0.02f), Mat(Color.white, 0.8f), false);
            return terminal;
        }

        static Transform WindowZone(Transform root, StudioRefs refs)
        {
            var window = Group("Window", root, new Vector3(1.95f, 1.6f, 3.99f));
            var frame = Mat(new Color(0.1f, 0.1f, 0.11f), 0.5f);
            var glass = Quad("City", window, new Vector3(0, 0, 0.005f), new Vector2(1.2f, 1.1f), 0f, Materials.EmissiveTexture(ProceduralTextures.NightCity(), 1.4f));
            refs.windows.Add(glass);
            Box("FrameTop", window, new Vector3(0, 0.575f, -0.03f), new Vector3(1.3f, 0.05f, 0.07f), frame, false);
            Box("FrameBottom", window, new Vector3(0, -0.575f, -0.03f), new Vector3(1.3f, 0.05f, 0.07f), frame, false);
            Box("FrameLeft", window, new Vector3(-0.625f, 0, -0.03f), new Vector3(0.05f, 1.2f, 0.07f), frame, false);
            Box("FrameRight", window, new Vector3(0.625f, 0, -0.03f), new Vector3(0.05f, 1.2f, 0.07f), frame, false);
            Box("FrameMiddle", window, new Vector3(0, 0, -0.03f), new Vector3(0.03f, 1.1f, 0.05f), frame, false);
            Box("Sill", window, new Vector3(0, -0.62f, -0.09f), new Vector3(1.45f, 0.04f, 0.2f), Mat(new Color(0.9f, 0.88f, 0.84f), 0.5f));
            var curtain = Cloth(new Color(0.55f, 0.6f, 0.62f));
            Box("CurtainLeft", window, new Vector3(-0.85f, -0.15f, -0.08f), new Vector3(0.35f, 2.1f, 0.04f), curtain, false);
            Box("CurtainRight", window, new Vector3(0.85f, -0.15f, -0.08f), new Vector3(0.35f, 2.1f, 0.04f), curtain, false);
            Box("CurtainRod", window, new Vector3(0, 0.95f, -0.1f), new Vector3(2.2f, 0.025f, 0.025f), Mat(new Color(0.15f, 0.15f, 0.15f), 0.7f), false);

            // Lumière qui entre par la fenêtre (couleur réglée selon l'heure par HomeLighting)
            var light = new GameObject("WindowLight").AddComponent<Light>();
            light.transform.SetParent(window, false);
            light.transform.localPosition = new Vector3(0, 0.3f, -0.2f);
            light.transform.localRotation = Quaternion.Euler(35f, 180f, 0);
            light.type = LightType.Spot;
            light.spotAngle = 110f;
            light.innerSpotAngle = 40f;
            light.range = 6f;
            light.intensity = 2.2f;
            light.color = new Color(0.45f, 0.55f, 1f);
            refs.windowLights.Add(light);

            // Plante sous la fenêtre
            var plant = Group("Plant", root, new Vector3(2.75f, 0, 3.65f));
            var pot = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pot.name = "Pot";
            pot.transform.SetParent(plant, false);
            pot.transform.localPosition = new Vector3(0, 0.2f, 0);
            pot.transform.localScale = new Vector3(0.32f, 0.2f, 0.32f);
            pot.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.72f, 0.38f, 0.24f), 0.3f);
            var leafMat = Mat(new Color(0.18f, 0.42f, 0.18f), 0.45f);
            for (int i = 0; i < 9; i++)
            {
                float a = i * 40f;
                var leaf = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                leaf.name = "Leaf";
                leaf.transform.SetParent(plant, false);
                leaf.transform.localPosition = new Vector3(Mathf.Sin(a * Mathf.Deg2Rad) * 0.12f, 0.6f + (i % 3) * 0.15f, Mathf.Cos(a * Mathf.Deg2Rad) * 0.12f);
                leaf.transform.localRotation = Quaternion.Euler(30f + (i % 3) * 10f, a, 0);
                leaf.transform.localScale = new Vector3(0.12f, 0.45f, 0.04f);
                leaf.GetComponent<Renderer>().sharedMaterial = leafMat;
                Object.Destroy(leaf.GetComponent<Collider>());
            }
            return root;
        }

        static Transform RackZone(Transform root)
        {
            var dark = Mat(new Color(0.08f, 0.08f, 0.09f), 0.5f);
            var ledGreen = Mat(Color.black, 0.5f, new Color(0.1f, 1f, 0.2f) * 3f);
            var ledRed = Mat(Color.black, 0.5f, new Color(1f, 0.1f, 0.1f) * 3f);
            var rack = Group("ServerRack", root, new Vector3(3.4f, 0, 3.2f));
            Box("Body", rack, new Vector3(0, 0.8f, 0), new Vector3(0.6f, 1.6f, 0.8f), dark);
            for (int i = 0; i < 5; i++)
            {
                Box("LedA", rack, new Vector3(-0.305f, 0.4f + i * 0.25f, -0.25f), new Vector3(0.01f, 0.02f, 0.03f), ledGreen, false);
                Box("LedB", rack, new Vector3(-0.305f, 0.4f + i * 0.25f, -0.18f), new Vector3(0.01f, 0.02f, 0.03f), i == 3 ? ledRed : ledGreen, false);
            }
            return rack;
        }

        static Transform BedZone(Transform root)
        {
            var bed = Group("Bed", root, new Vector3(-3.25f, 0, -2.9f));
            Box("Frame", bed, new Vector3(0, 0.18f, 0), new Vector3(1.4f, 0.3f, 2.1f), Wood(new Color(0.42f, 0.29f, 0.18f), 0.35f));
            Box("Mattress", bed, new Vector3(0, 0.4f, 0), new Vector3(1.3f, 0.16f, 2.0f), Cloth(new Color(0.92f, 0.92f, 0.9f)));
            Box("Blanket", bed, new Vector3(0, 0.49f, 0.25f), new Vector3(1.34f, 0.04f, 1.4f), Cloth(new Color(0.75f, 0.42f, 0.22f)));
            Box("BlanketFold", bed, new Vector3(0, 0.515f, -0.38f), new Vector3(1.34f, 0.03f, 0.18f), Cloth(new Color(0.92f, 0.9f, 0.85f)), false);
            Box("Pillow", bed, new Vector3(-0.3f, 0.55f, -0.75f), new Vector3(0.55f, 0.12f, 0.35f), Cloth(Color.white));
            Box("Pillow2", bed, new Vector3(0.3f, 0.55f, -0.75f), new Vector3(0.55f, 0.12f, 0.35f), Cloth(new Color(0.9f, 0.9f, 0.88f)), false);
            Box("Headboard", bed, new Vector3(0, 0.6f, -1.02f), new Vector3(1.4f, 0.9f, 0.06f), Wood(new Color(0.42f, 0.29f, 0.18f), 0.35f));
            bed.gameObject.AddComponent<Bed>();

            // Table de nuit
            Box("Nightstand", root, new Vector3(-2.2f, 0.25f, -3.6f), new Vector3(0.45f, 0.5f, 0.4f), Wood(new Color(0.55f, 0.38f, 0.24f), 0.45f));
            var lamp = Box("Lamp", root, new Vector3(-2.2f, 0.62f, -3.6f), new Vector3(0.12f, 0.25f, 0.12f), Mat(Color.white, 0.5f, new Color(1f, 0.8f, 0.5f) * 1.5f), true);
            var bedLight = AddLight("BedLamp", root, new Vector3(-2.2f, 0.85f, -3.5f), new Color(1f, 0.65f, 0.35f), 1.2f, 3f, LightShadows.None);
            var bedSwitch = lamp.AddComponent<PowerSwitch>();
            bedSwitch.id = "bedlamp";
            bedSwitch.label = "la lampe de chevet";
            bedSwitch.watts = 10f;
            bedSwitch.lights = new[] { bedLight };
            bedSwitch.glows = new[] { lamp.GetComponent<Renderer>() };
            bedSwitch.onMaterial = Mat(Color.white, 0.5f, new Color(1f, 0.8f, 0.5f) * 1.5f);
            bedSwitch.offMaterial = Mat(new Color(0.9f, 0.88f, 0.84f), 0.5f);
            return root;
        }

        static Transform ShowerZone(Transform root)
        {
            var tile = Materials.Textured(ProceduralTextures.Tiles(), new Vector2(1.5f, 3f), new Color(0.72f, 0.84f, 0.88f), 0.85f,
                ProceduralTextures.TilesNormal(), 1f);
            var white = Mat(new Color(0.95f, 0.95f, 0.95f), 0.8f);
            var glass = Materials.Glass(new Color(0.75f, 0.9f, 0.95f), 0.22f);
            var metal = Mat(new Color(0.75f, 0.76f, 0.8f), 0.9f);

            var shower = Group("Shower", root, new Vector3(-0.9f, 0, -3.45f));
            Box("Tiles", shower, new Vector3(0, 1.1f, -0.53f), new Vector3(1.1f, 2.2f, 0.02f), tile, false);
            Box("Tray", shower, new Vector3(0, 0.04f, 0), new Vector3(1.0f, 0.08f, 1.0f), white);
            Box("Drain", shower, new Vector3(0, 0.081f, 0), new Vector3(0.1f, 0.002f, 0.1f), metal, false);
            Box("PanelLeft", shower, new Vector3(-0.5f, 1.05f, 0), new Vector3(0.03f, 2.0f, 1.0f), glass);
            Box("PanelRight", shower, new Vector3(0.5f, 1.05f, -0.25f), new Vector3(0.03f, 2.0f, 0.5f), glass);
            Box("Pipe", shower, new Vector3(0, 1.45f, -0.5f), new Vector3(0.03f, 0.9f, 0.03f), metal);
            Box("Arm", shower, new Vector3(0, 1.9f, -0.38f), new Vector3(0.03f, 0.03f, 0.25f), metal);
            var head = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            head.name = "Head";
            head.transform.SetParent(shower, false);
            head.transform.localPosition = new Vector3(0, 1.88f, -0.26f);
            head.transform.localScale = new Vector3(0.18f, 0.015f, 0.18f);
            head.GetComponent<Renderer>().sharedMaterial = metal;
            Box("Towel", shower, new Vector3(0.53f, 1.2f, -0.2f), new Vector3(0.03f, 0.5f, 0.35f), Cloth(new Color(0.9f, 0.45f, 0.3f)), false);
            // Carrelage aussi sur le mur à gauche de la douche
            Box("TilesSide", shower, new Vector3(-0.53f, 1.1f, -0.25f), new Vector3(0.02f, 2.2f, 0.55f), tile, false);
            shower.gameObject.AddComponent<Shower>();
            AddLight("ShowerLight", root, new Vector3(-0.9f, 2.6f, -3.4f), new Color(0.85f, 0.93f, 1f), 1.1f, 2.6f, LightShadows.None);
            return root;
        }

        static ShelfStorage KitchenZone(Transform root)
        {
            var counterMat = Mat(new Color(0.85f, 0.85f, 0.82f));
            var topMat = Mat(new Color(0.2f, 0.2f, 0.22f), 0.6f);
            var metal = Mat(new Color(0.7f, 0.72f, 0.75f), 0.8f);

            // Plan de travail le long du mur est
            Box("Counter", root, new Vector3(3.6f, 0.44f, -1.6f), new Vector3(0.75f, 0.88f, 2.0f), counterMat);
            Box("CounterTop", root, new Vector3(3.6f, 0.9f, -1.6f), new Vector3(0.8f, 0.04f, 2.05f), topMat);

            // Crédence carrelée + placards hauts
            Box("Backsplash", root, new Vector3(3.985f, 1.25f, -1.6f), new Vector3(0.02f, 0.66f, 2.05f),
                Materials.Textured(ProceduralTextures.Tiles(), new Vector2(3f, 1f), new Color(0.95f, 0.95f, 0.93f), 0.85f,
                    ProceduralTextures.TilesNormal(), 1f), false);
            var cabinetWood = Wood(new Color(0.55f, 0.38f, 0.24f), 0.45f);
            Box("UpperCabinet", root, new Vector3(3.8f, 1.95f, -1.6f), new Vector3(0.38f, 0.7f, 2.05f), cabinetWood);
            const float doorW = 2.05f / 3f;
            for (int i = 0; i < 3; i++)
            {
                float z0 = -2.625f + doorW * i;
                if (i > 0) Box("CabinetGap", root, new Vector3(3.608f, 1.95f, z0), new Vector3(0.006f, 0.68f, 0.008f), Mat(new Color(0.1f, 0.07f, 0.05f)), false);
                Box("CabinetHandle", root, new Vector3(3.595f, 1.66f, z0 + doorW / 2), new Vector3(0.02f, 0.02f, 0.16f), metal, false);
            }
            Box("UnderCabinetLed", root, new Vector3(3.72f, 1.595f, -1.6f), new Vector3(0.03f, 0.01f, 1.9f), Mat(Color.black, 0.5f, new Color(1f, 0.85f, 0.6f) * 4f), false);

            // Évier : boire au robinet (infini)
            var sink = Group("Sink", root, new Vector3(3.6f, 0, -1.1f));
            Box("Basin", sink, new Vector3(0, 0.925f, 0), new Vector3(0.45f, 0.01f, 0.4f), metal);
            Box("Tap", sink, new Vector3(0.25f, 1.05f, 0), new Vector3(0.04f, 0.25f, 0.04f), metal);
            Box("TapSpout", sink, new Vector3(0.17f, 1.16f, 0), new Vector3(0.18f, 0.03f, 0.03f), metal);
            var water = sink.gameObject.AddComponent<Consumable>();
            water.displayName = "de l'eau du robinet"; water.verb = "Boire"; water.thirst = 20; water.infinite = true;

            // Machine à café (infini) : un peu d'énergie
            var coffee = Box("CoffeeMachine", root, new Vector3(3.7f, 1.07f, -2.2f), new Vector3(0.25f, 0.3f, 0.25f), Mat(new Color(0.1f, 0.1f, 0.1f), 0.6f));
            Box("CoffeeLight", root, new Vector3(3.57f, 1.15f, -2.2f), new Vector3(0.01f, 0.03f, 0.03f), Mat(Color.black, 0.5f, new Color(1f, 0.2f, 0.1f) * 3f), false);
            var cafe = coffee.AddComponent<Consumable>();
            cafe.displayName = "un café"; cafe.verb = "Boire"; cafe.thirst = 10; cafe.energy = 20; cafe.infinite = true;

            // Frigo : porte qui s'ouvre, 4 niveaux x 8 emplacements
            var white = Mat(new Color(0.95f, 0.95f, 0.95f), 0.6f);
            var shelves = new[] { 0.48f, 0.95f, 1.42f };
            var fridgeRoot = Cabinet("Fridge", root, new Vector3(3.6f, 0, -3.45f), -90f, 0.8f, 1.9f, 0.7f,
                white, Mat(new Color(0.88f, 0.93f, 0.97f)), white, shelves, false, "le frigo");

            var storage = fridgeRoot.Find("Contents").gameObject.AddComponent<ShelfStorage>();
            storage.AddSlots(new[] { 1.43f, 0.96f, 0.49f, 0.03f },
                             new[] { -0.28f, -0.1f, 0.1f, 0.28f },
                             new[] { 0.12f, -0.12f });



            AddLight("KitchenLight", root, new Vector3(3.55f, 1.5f, -1.6f), new Color(1f, 0.82f, 0.6f), 0.9f, 3.5f, LightShadows.None);
            return storage;
        }

        static ShelfStorage WardrobeZone(Transform root)
        {
            var wood = Wood(new Color(0.6f, 0.44f, 0.28f), 0.4f);
            var wardrobe = Cabinet("Wardrobe", root, new Vector3(-3.65f, 0, 2.5f), 90f, 1.2f, 2.0f, 0.6f,
                wood, Mat(new Color(0.75f, 0.62f, 0.45f)), wood, new[] { 0.5f, 1.0f }, true, "l'armoire");
            var inside = wardrobe.Find("Contents");

            // Vêtements suspendus (décor)
            Box("Rod", inside, new Vector3(0, 1.85f, 0), new Vector3(1.1f, 0.02f, 0.02f), Mat(new Color(0.6f, 0.6f, 0.6f), 0.8f), false);
            var shirtColors = new[] { new Color(0.2f, 0.3f, 0.6f), Color.white, new Color(0.15f, 0.15f, 0.15f), new Color(0.6f, 0.2f, 0.2f), new Color(0.3f, 0.5f, 0.3f) };
            for (int i = 0; i < shirtColors.Length; i++)
                Box("Shirt", inside, new Vector3(-0.4f + i * 0.2f, 1.5f, 0), new Vector3(0.04f, 0.6f, 0.4f), Mat(shirtColors[i]), false);

            // Outils de travail (étagère du haut)
            Tool(inside, "Toolbox", "Boîte à outils",
                "Tournevis, pince, testeur de câble. Pour ouvrir et réparer un ordinateur.",
                new Vector3(-0.35f, 1.1f, 0), new Vector3(0.35f, 0.18f, 0.2f), new Color(0.8f, 0.15f, 0.1f));
            Tool(inside, "RaspberryPi", "Raspberry Pi",
                "Un mini-ordinateur. Tu veux en faire un 'honeypot' : un faux serveur qui sert de piège à attaquants.",
                new Vector3(0.05f, 1.03f, 0), new Vector3(0.12f, 0.04f, 0.09f), new Color(0.1f, 0.5f, 0.2f));
            Tool(inside, "UsbKey", "Clé USB de sauvegarde",
                "Tes sauvegardes chiffrées. Une sauvegarde hors ligne protège contre les ransomwares.",
                new Vector3(0.32f, 1.02f, 0), new Vector3(0.1f, 0.03f, 0.04f), new Color(0.1f, 0.3f, 0.8f));

            // Outils de travail (étagère du bas)
            Tool(inside, "Cable", "Câble réseau RJ45",
                "Pour brancher un ordinateur directement au réseau, sans Wi-Fi.",
                new Vector3(-0.3f, 0.53f, 0), new Vector3(0.22f, 0.03f, 0.22f), new Color(0.2f, 0.4f, 0.9f), PrimitiveType.Cylinder);
            Tool(inside, "Notebook", "Carnet de notes",
                "Tes notes de cours : 'Ne jamais écrire un mot de passe en clair. Toujours lire les logs.'",
                new Vector3(0.05f, 0.52f, 0), new Vector3(0.15f, 0.03f, 0.21f), new Color(0.95f, 0.8f, 0.2f));
            Tool(inside, "Headphones", "Casque audio",
                "Pour te concentrer pendant les longues nuits d'enquête.",
                new Vector3(0.35f, 0.58f, 0), new Vector3(0.18f, 0.15f, 0.08f), new Color(0.1f, 0.1f, 0.1f));

            // Le bas de l'armoire reçoit les achats du PatchStore
            var storage = inside.gameObject.AddComponent<ShelfStorage>();
            storage.AddSlots(new[] { 0.03f }, new[] { -0.36f, -0.12f, 0.12f, 0.36f }, new[] { 0.1f, -0.12f });
            storage.doors = wardrobe.GetComponentInChildren<OpenableDoors>();
            return storage;
        }

        static Transform ShelfZone(Transform root)
        {
            var wood = Wood(new Color(0.55f, 0.38f, 0.24f), 0.45f);
            Box("Shelf", root, new Vector3(-3.78f, 1.4f, 0.4f), new Vector3(0.4f, 0.04f, 1.6f), wood);
            for (int i = 0; i < 7; i++)
                Box("Book", root, new Vector3(-3.78f, 1.54f, -0.25f + i * 0.2f), new Vector3(0.25f, 0.24f, 0.06f),
                    Mat(Color.HSVToRGB(i / 7f, 0.5f, 0.6f)), false);
            return root;
        }

        /// <summary>Poster encadré. Zone d'origine : collé au mur z = 0, face à -Z.</summary>
        static Transform Poster(Transform root, Texture2D image)
        {
            var g = Group("Poster", root, new Vector3(0, 1.7f, -0.012f));
            g.localRotation = Quaternion.Euler(0, 180f, 0);
            Box("Frame", g, Vector3.zero, new Vector3(0.62f, 0.86f, 0.02f), Mat(new Color(0.08f, 0.08f, 0.08f), 0.6f), false);
            Quad("Image", g, new Vector3(0, 0, 0.0105f), new Vector2(0.56f, 0.8f), 180f, Materials.Textured(image, Vector2.one, Color.white, 0.6f));
            return root;
        }

        /// <summary>Porte d'entrée (décor) avec son cadre, posée contre un mur extérieur.</summary>
        static void FrontDoor(Transform root, Vector3 target, Vector3 inward)
        {
            var doorFrame = Mat(new Color(0.9f, 0.88f, 0.84f), 0.4f);
            // La porte d'entrée : [E] = sortir dans la rue (aller au supermarché)
            var door = Box("Door", root, new Vector3(0, 1.05f, 0.03f), new Vector3(1f, 2.1f, 0.05f), Mat(new Color(0.45f, 0.3f, 0.18f), 0.4f), true);
            door.AddComponent<World.HomeExitDoor>();
            Box("DoorFrameL", root, new Vector3(-0.54f, 1.08f, 0.04f), new Vector3(0.08f, 2.16f, 0.06f), doorFrame, false);
            Box("DoorFrameR", root, new Vector3(0.54f, 1.08f, 0.04f), new Vector3(0.08f, 2.16f, 0.06f), doorFrame, false);
            Box("DoorFrameT", root, new Vector3(0, 2.14f, 0.04f), new Vector3(1.16f, 0.08f, 0.06f), doorFrame, false);
            Box("DoorKnob", root, new Vector3(0.4f, 1.0f, 0.08f), new Vector3(0.12f, 0.03f, 0.05f), Mat(new Color(0.75f, 0.65f, 0.4f), 0.85f), false);
            Place(root, Vector3.zero, Vector3.forward, target, inward);
        }

        // =====================================================================
        //  MEUBLES EN PLUS (appartement)
        // =====================================================================

        static void Rug(Transform root, Vector3 position, float yaw, float scale)
        {
            var rug = Box("Rug", root, position + new Vector3(0, 0.006f, 0), new Vector3(2.6f * scale, 0.012f, 1.8f * scale),
                Materials.Textured(ProceduralTextures.BerberRug(), Vector2.one, Color.white, 0.05f, ProceduralTextures.FabricNormal(), 0.5f), false);
            rug.transform.localRotation = Quaternion.Euler(0, yaw, 0);
        }

        /// <summary>Canapé contre un mur ; "inward" = direction vers la pièce (où on s'assoit).</summary>
        static void Sofa(Transform root, Vector3 wallPoint, Vector3 inward)
        {
            var z = Group("Sofa", root, Vector3.zero);
            var fabric = Cloth(new Color(0.25f, 0.32f, 0.4f));
            var cushion = Cloth(new Color(0.85f, 0.6f, 0.3f));
            Box("Base", z, new Vector3(0, 0.22f, 0.45f), new Vector3(2.0f, 0.44f, 0.85f), fabric);
            Box("Back", z, new Vector3(0, 0.6f, 0.12f), new Vector3(2.0f, 0.7f, 0.22f), fabric);
            Box("ArmL", z, new Vector3(-0.95f, 0.38f, 0.45f), new Vector3(0.18f, 0.5f, 0.85f), fabric);
            Box("ArmR", z, new Vector3(0.95f, 0.38f, 0.45f), new Vector3(0.18f, 0.5f, 0.85f), fabric);
            Box("Cushion1", z, new Vector3(-0.5f, 0.6f, 0.32f), new Vector3(0.4f, 0.35f, 0.12f), cushion, false).transform.localRotation = Quaternion.Euler(-15f, 0, 0);
            Box("Cushion2", z, new Vector3(0.5f, 0.6f, 0.32f), new Vector3(0.4f, 0.35f, 0.12f), Cloth(new Color(0.8f, 0.8f, 0.75f)), false).transform.localRotation = Quaternion.Euler(-15f, 0, 0);
            Box("CoffeeTable", z, new Vector3(0, 0.22f, 1.5f), new Vector3(1.0f, 0.06f, 0.55f), Wood(new Color(0.5f, 0.34f, 0.2f), 0.5f));
            Box("TableLeg", z, new Vector3(0, 0.1f, 1.5f), new Vector3(0.8f, 0.2f, 0.4f), Wood(new Color(0.4f, 0.27f, 0.16f), 0.4f));
            Box("Mug", z, new Vector3(0.25f, 0.3f, 1.45f), new Vector3(0.08f, 0.1f, 0.08f), Mat(new Color(0.2f, 0.5f, 0.7f)), false);
            Place(z, Vector3.zero, Vector3.forward, wallPoint, inward);
        }

        /// <summary>Télé sur un meuble bas, contre un mur.</summary>
        static void Tv(Transform root, Vector3 wallPoint, Vector3 inward)
        {
            var z = Group("TV", root, Vector3.zero);
            var dark = Mat(new Color(0.06f, 0.06f, 0.07f), 0.6f);
            Box("Stand", z, new Vector3(0, 0.25f, 0.25f), new Vector3(1.6f, 0.5f, 0.45f), Wood(new Color(0.35f, 0.24f, 0.15f), 0.45f));
            Box("Screen", z, new Vector3(0, 1.15f, 0.06f), new Vector3(1.3f, 0.75f, 0.05f), dark);
            Box("Image", z, new Vector3(0, 1.15f, 0.087f), new Vector3(1.24f, 0.69f, 0.004f), Mat(Color.black, 0.9f, new Color(0.1f, 0.2f, 0.5f) * 0.8f), false);
            Box("Speaker", z, new Vector3(0.6f, 0.58f, 0.3f), new Vector3(0.15f, 0.15f, 0.15f), dark, false);
            Place(z, Vector3.zero, Vector3.forward, wallPoint, inward);
        }

        /// <summary>Lavabo + miroir de la salle de bain (on peut y boire).</summary>
        static void BathSink(Transform root, Vector3 wallPoint, Vector3 inward)
        {
            var z = Group("BathSink", root, Vector3.zero);
            var white = Mat(new Color(0.96f, 0.96f, 0.96f), 0.85f);
            var metal = Mat(new Color(0.75f, 0.76f, 0.8f), 0.9f);
            Box("Cabinet", z, new Vector3(0, 0.4f, 0.25f), new Vector3(0.8f, 0.8f, 0.45f), Wood(new Color(0.85f, 0.82f, 0.76f), 0.5f));
            var basin = Box("Basin", z, new Vector3(0, 0.84f, 0.25f), new Vector3(0.6f, 0.08f, 0.4f), white);
            Box("Tap", z, new Vector3(0, 0.95f, 0.08f), new Vector3(0.04f, 0.16f, 0.04f), metal, false);
            Box("Mirror", z, new Vector3(0, 1.55f, 0.012f), new Vector3(0.7f, 0.8f, 0.01f), Mat(new Color(0.75f, 0.8f, 0.85f), 0.98f), false);
            var water = basin.AddComponent<Consumable>();
            water.displayName = "de l'eau du lavabo"; water.verb = "Boire"; water.thirst = 15; water.infinite = true;
            Place(z, Vector3.zero, Vector3.forward, wallPoint, inward);
        }

        static void DiningTable(Transform root, Vector3 position)
        {
            var z = Group("DiningTable", root, position);
            var wood = Wood(new Color(0.55f, 0.38f, 0.24f), 0.5f);
            Box("Top", z, new Vector3(0, 0.74f, 0), new Vector3(1.0f, 0.05f, 0.8f), wood);
            Box("Foot", z, new Vector3(0, 0.37f, 0), new Vector3(0.12f, 0.72f, 0.12f), Mat(new Color(0.1f, 0.1f, 0.1f), 0.6f));
            foreach (var sx in new[] { -0.75f, 0.75f })
            {
                Box("Stool", z, new Vector3(sx, 0.45f, 0), new Vector3(0.38f, 0.05f, 0.38f), Cloth(new Color(0.75f, 0.3f, 0.2f)));
                Box("StoolLeg", z, new Vector3(sx, 0.22f, 0), new Vector3(0.05f, 0.44f, 0.05f), Mat(new Color(0.1f, 0.1f, 0.1f), 0.6f));
            }
            Box("Fruits", z, new Vector3(0.1f, 0.8f, 0.05f), new Vector3(0.22f, 0.06f, 0.22f), Mat(new Color(0.9f, 0.5f, 0.1f)), false);
        }

        // =====================================================================
        //  MURS, SOL, PLAFOND, LUMIÈRES
        // =====================================================================

        static Material WallMat(Color tint) =>
            Materials.Textured(ProceduralTextures.Plaster(), new Vector2(3f, 1.2f), tint, 0.1f, ProceduralTextures.PlasterNormal(), 0.6f);

        static void Shell(Transform root, float w, float d, bool accentNorth)
        {
            var plaster = ProceduralTextures.Plaster();
            var plasterN = ProceduralTextures.PlasterNormal();
            var wallMat = WallMat(new Color(0.86f, 0.83f, 0.78f));
            var accentMat = WallMat(new Color(0.2f, 0.27f, 0.33f));
            var floorMat = Materials.Textured(ProceduralTextures.Planks(), new Vector2(w * 3f / 8f, d * 3f / 8f), new Color(0.78f, 0.56f, 0.36f), 0.5f,
                ProceduralTextures.PlanksNormal(), 0.8f);
            Box("Floor", root, new Vector3(0, -0.05f, 0), new Vector3(w, 0.1f, d), floorMat);
            Box("Ceiling", root, new Vector3(0, Height + 0.05f, 0), new Vector3(w, 0.1f, d),
                Materials.Textured(plaster, new Vector2(w * 3f / 8f, d * 3f / 8f), new Color(0.95f, 0.94f, 0.92f), 0.05f, plasterN, 0.4f));
            Box("Wall_North", root, new Vector3(0, Height / 2, d / 2 + Wall / 2), new Vector3(w + 2 * Wall, Height, Wall), accentNorth ? accentMat : wallMat);
            Box("Wall_South", root, new Vector3(0, Height / 2, -d / 2 - Wall / 2), new Vector3(w + 2 * Wall, Height, Wall), wallMat);
            Box("Wall_East", root, new Vector3(w / 2 + Wall / 2, Height / 2, 0), new Vector3(Wall, Height, d), wallMat);
            Box("Wall_West", root, new Vector3(-w / 2 - Wall / 2, Height / 2, 0), new Vector3(Wall, Height, d), wallMat);

            // Plinthes
            var trim = Mat(new Color(0.9f, 0.88f, 0.84f), 0.4f);
            Box("Baseboard_N", root, new Vector3(0, 0.05f, d / 2 - 0.008f), new Vector3(w, 0.1f, 0.016f), accentNorth ? Mat(new Color(0.12f, 0.15f, 0.18f), 0.4f) : trim, false);
            Box("Baseboard_S", root, new Vector3(0, 0.05f, -d / 2 + 0.008f), new Vector3(w, 0.1f, 0.016f), trim, false);
            Box("Baseboard_E", root, new Vector3(w / 2 - 0.008f, 0.05f, 0), new Vector3(0.016f, 0.1f, d), trim, false);
            Box("Baseboard_W", root, new Vector3(-w / 2 + 0.008f, 0.05f, 0), new Vector3(0.016f, 0.1f, d), trim, false);
        }

        /// <summary>Mur intérieur parallèle à X (à la position z), de x0 à x1, avec des passages de porte.</summary>
        static void InnerWallZ(Transform root, float z, float x0, float x1, float[] doors, float doorWidth, Material mat)
        {
            var cuts = new List<float> { x0 };
            foreach (var c in doors) { cuts.Add(c - doorWidth / 2); cuts.Add(c + doorWidth / 2); }
            cuts.Add(x1);
            for (int i = 0; i + 1 < cuts.Count; i += 2)
                if (cuts[i + 1] - cuts[i] > 0.01f)
                    Box("InnerWall", root, new Vector3((cuts[i] + cuts[i + 1]) / 2, Height / 2, z), new Vector3(cuts[i + 1] - cuts[i], Height, Inner), mat);
            foreach (var c in doors)
            {
                Box("Lintel", root, new Vector3(c, (Height + 2.2f) / 2, z), new Vector3(doorWidth, Height - 2.2f, Inner), mat);
                DoorTrim(root, new Vector3(c, 0, z), Quaternion.identity, doorWidth);
            }
        }

        /// <summary>Mur intérieur parallèle à Z (à la position x), de z0 à z1, avec des passages de porte.</summary>
        static void InnerWallX(Transform root, float x, float z0, float z1, float[] doors, float doorWidth, Material mat)
        {
            var cuts = new List<float> { z0 };
            foreach (var c in doors) { cuts.Add(c - doorWidth / 2); cuts.Add(c + doorWidth / 2); }
            cuts.Add(z1);
            for (int i = 0; i + 1 < cuts.Count; i += 2)
                if (cuts[i + 1] - cuts[i] > 0.01f)
                    Box("InnerWall", root, new Vector3(x, Height / 2, (cuts[i] + cuts[i + 1]) / 2), new Vector3(Inner, Height, cuts[i + 1] - cuts[i]), mat);
            foreach (var c in doors)
            {
                Box("Lintel", root, new Vector3(x, (Height + 2.2f) / 2, c), new Vector3(Inner, Height - 2.2f, doorWidth), mat);
                DoorTrim(root, new Vector3(x, 0, c), Quaternion.Euler(0, 90f, 0), doorWidth);
            }
        }

        static void DoorTrim(Transform root, Vector3 center, Quaternion rot, float width)
        {
            var g = Group("DoorTrim", root, center);
            g.localRotation = rot;
            var trim = Mat(new Color(0.92f, 0.9f, 0.86f), 0.4f);
            Box("L", g, new Vector3(-width / 2 - 0.03f, 1.1f, 0), new Vector3(0.06f, 2.2f, Inner + 0.04f), trim, false);
            Box("R", g, new Vector3(width / 2 + 0.03f, 1.1f, 0), new Vector3(0.06f, 2.2f, Inner + 0.04f), trim, false);
            Box("T", g, new Vector3(0, 2.23f, 0), new Vector3(width + 0.12f, 0.06f, Inner + 0.04f), trim, false);
        }

        /// <summary>Plafonnier rond + lumière ponctuelle.</summary>
        static (Light light, Renderer fixture) CeilingLight(Transform root, Vector3 ceilingPoint, float intensity, float range, LightShadows shadows, Color? color = null)
        {
            var lamp = Mat(Color.white, 0.5f, new Color(1f, 0.9f, 0.75f) * 1.2f);
            var fixture = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            fixture.name = "CeilingFixture";
            fixture.transform.SetParent(root, false);
            fixture.transform.localPosition = ceilingPoint + new Vector3(0, -0.04f, 0);
            fixture.transform.localScale = new Vector3(0.6f, 0.03f, 0.6f);
            fixture.GetComponent<Renderer>().sharedMaterial = lamp;
            Object.Destroy(fixture.GetComponent<Collider>());
            var light = AddLight("CeilingLight", root, ceilingPoint + new Vector3(0, -0.25f, 0), color ?? new Color(1f, 0.88f, 0.72f), intensity, range, shadows);
            return (light, fixture.GetComponent<Renderer>());
        }

        // Matériaux "allumé" / "éteint" des plafonniers
        static Material FixtureOn => Mat(Color.white, 0.5f, new Color(1f, 0.9f, 0.75f) * 1.2f);
        static Material FixtureOff => Mat(new Color(0.82f, 0.82f, 0.8f), 0.5f);

        /// <summary>
        /// Interrupteur mural (plaque blanche + touche). "normal" = direction vers la pièce.
        /// Il allume / éteint les lumières données et compte leur consommation.
        /// </summary>
        static PowerSwitch WallSwitch(Transform root, string id, string label, Vector3 wallPoint, Vector3 normal, float watts,
            Light[] lights, Renderer[] glows)
        {
            var g = new GameObject("LightSwitch_" + id).transform;
            g.SetParent(root, false);
            g.localPosition = wallPoint + normal * 0.012f + Vector3.up * 1.25f;
            g.localRotation = Quaternion.LookRotation(normal, Vector3.up);
            var plate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plate.name = "Plate";
            plate.transform.SetParent(g, false);
            plate.transform.localScale = new Vector3(0.09f, 0.13f, 0.015f);
            plate.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.96f, 0.96f, 0.94f), 0.5f);
            var rocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rocker.name = "Rocker";
            Object.Destroy(rocker.GetComponent<Collider>());
            rocker.transform.SetParent(g, false);
            rocker.transform.localPosition = new Vector3(0, 0, 0.01f);
            rocker.transform.localScale = new Vector3(0.05f, 0.07f, 0.012f);
            rocker.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.9f, 0.9f, 0.88f), 0.6f);
            // grande zone de visée (l'interrupteur est petit)
            var hit = g.gameObject.AddComponent<BoxCollider>();
            hit.size = new Vector3(0.2f, 0.25f, 0.06f);

            var sw = g.gameObject.AddComponent<PowerSwitch>();
            sw.id = id;
            sw.label = label;
            sw.watts = watts;
            sw.lights = lights;
            sw.glows = glows;
            sw.onMaterial = FixtureOn;
            sw.offMaterial = FixtureOff;
            sw.rocker = rocker.transform;
            sw.Set(true);
            return sw;
        }

        /// <summary>Trouve une lumière créée par une zone (cuisine, douche) d'après son nom.</summary>
        static Light FindLight(Transform root, string name)
        {
            foreach (var l in root.GetComponentsInChildren<Light>(true))
                if (l.name == name) return l;
            return null;
        }

        static void Ambient(float k)
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.3f, 0.32f, 0.42f) * k;
            RenderSettings.ambientEquatorColor = new Color(0.27f, 0.24f, 0.22f) * k;
            RenderSettings.ambientGroundColor = new Color(0.13f, 0.11f, 0.09f) * k;
        }

        // =====================================================================
        //  BRIQUES DE BASE
        // =====================================================================

        static void Tool(Transform parent, string name, string title, string description,
            Vector3 position, Vector3 scale, Color color, PrimitiveType shape = PrimitiveType.Cube)
        {
            var go = GameObject.CreatePrimitive(shape);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = Mat(color, 0.4f);

            var e = go.AddComponent<Examinable>();
            e.title = title;
            e.description = description;
        }

        /// <summary>
        /// Meuble creux (frigo, armoire) avec étagères et porte(s) qui s'ouvrent.
        /// Construit face à +Z puis tourné de yRotation. Les objets vont dans l'enfant "Contents".
        /// </summary>
        static Transform Cabinet(string name, Transform parent, Vector3 position, float yRotation,
            float w, float h, float d, Material body, Material inner, Material doorMat,
            float[] shelves, bool doubleDoor, string displayName)
        {
            const float t = 0.03f;
            var root = Group(name, parent, position);
            root.localRotation = Quaternion.Euler(0, yRotation, 0);

            Box("Back", root, new Vector3(0, h / 2, -d / 2 + t / 2), new Vector3(w, h, t), body);
            Box("Left", root, new Vector3(-w / 2 + t / 2, h / 2, 0), new Vector3(t, h, d), body);
            Box("Right", root, new Vector3(w / 2 - t / 2, h / 2, 0), new Vector3(t, h, d), body);
            Box("Top", root, new Vector3(0, h - t / 2, 0), new Vector3(w, t, d), body);
            Box("Bottom", root, new Vector3(0, t / 2, 0), new Vector3(w, t, d), body);
            Box("InnerBack", root, new Vector3(0, h / 2, -d / 2 + t + 0.002f), new Vector3(w - 2 * t, h - 2 * t, 0.002f), inner, false);
            foreach (var y in shelves)
                Box("Shelf", root, new Vector3(0, y, 0), new Vector3(w - 2 * t, 0.02f, d - t), inner);

            Group("Contents", root, Vector3.zero);

            var doorsGroup = Group("Doors", root, Vector3.zero);
            var handleMat = Mat(new Color(0.6f, 0.6f, 0.62f), 0.8f);
            var doors = doorsGroup.gameObject.AddComponent<OpenableDoors>();
            doors.objectName = displayName;

            if (!doubleDoor)
            {
                // Charnière à gauche : la porte s'ouvre vers le mur et ne cache pas l'intérieur
                var pivot = Group("Hinge", doorsGroup, new Vector3(-w / 2, 0, d / 2));
                Box("Door", pivot, new Vector3(w / 2, h / 2, t / 2), new Vector3(w, h, t), doorMat);
                Box("Handle", pivot, new Vector3(w - 0.06f, h * 0.6f, t + 0.02f), new Vector3(0.03f, 0.35f, 0.03f), handleMat);
                doors.pivots = new[] { pivot };
                doors.openAngles = new[] { -105f };
            }
            else
            {
                var left = Group("HingeLeft", doorsGroup, new Vector3(-w / 2, 0, d / 2));
                Box("DoorLeft", left, new Vector3(w / 4, h / 2, t / 2), new Vector3(w / 2 - 0.005f, h, t), doorMat);
                Box("Handle", left, new Vector3(w / 2 - 0.06f, h * 0.5f, t + 0.02f), new Vector3(0.03f, 0.2f, 0.03f), handleMat);
                var right = Group("HingeRight", doorsGroup, new Vector3(w / 2, 0, d / 2));
                Box("DoorRight", right, new Vector3(-w / 4, h / 2, t / 2), new Vector3(w / 2 - 0.005f, h, t), doorMat);
                Box("Handle", right, new Vector3(-w / 2 + 0.06f, h * 0.5f, t + 0.02f), new Vector3(0.03f, 0.2f, 0.03f), handleMat);
                doors.pivots = new[] { left, right };
                doors.openAngles = new[] { -105f, 105f };
            }

            return root;
        }

        /// <summary>Surface plate pour une image (l'image est à l'endroit, contrairement aux faces d'un cube).</summary>
        static Renderer Quad(string name, Transform parent, Vector3 position, Vector2 size, float yRotation, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localRotation = Quaternion.Euler(0, yRotation, 0);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            Object.Destroy(go.GetComponent<Collider>());
            return r;
        }

        static Transform Group(string name, Transform parent, Vector3 position)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = position;
            return t;
        }

        static GameObject Box(string name, Transform parent, Vector3 position, Vector3 size, Material mat, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!collider) Object.Destroy(go.GetComponent<Collider>());
            return go;
        }

        static Light AddLight(string name, Transform parent, Vector3 position, Color color, float intensity, float range, LightShadows shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = shadows;
            return light;
        }

        static Material Mat(Color color, float smoothness = 0.2f, Color? emission = null) =>
            Materials.Lit(color, smoothness, emission);

        static Material Wood(Color color, float smoothness) =>
            Materials.Textured(ProceduralTextures.WoodGrain(), new Vector2(1f, 2f), color, smoothness);

        static Material Cloth(Color color) =>
            Materials.Textured(ProceduralTextures.Fabric(), new Vector2(4f, 4f), color, 0.05f, ProceduralTextures.FabricNormal(), 0.4f);
    }
}
