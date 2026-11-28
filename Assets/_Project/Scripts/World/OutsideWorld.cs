using System.Collections.Generic;
using UnityEngine;
using PatchRoom.Core;
using PatchRoom.Interaction;
using PatchRoom.Life;
using PatchRoom.Player;

namespace PatchRoom.World
{
    /// <summary>
    /// Le quartier dehors : la rue devant l'immeuble, les voitures garées, les lampadaires,
    /// et le supermarché d'en face (rayons, caisse). Construit une fois, loin du logement.
    /// On sort par la porte d'entrée de chez soi, on rentre par la porte de l'immeuble.
    /// La lumière change avec l'heure (jour, coucher du soleil, nuit).
    /// </summary>
    public class OutsideWorld : MonoBehaviour
    {
        public static OutsideWorld Instance { get; private set; }

        /// <summary>Le quartier est construit ici, loin du logement (on ne le voit pas depuis l'intérieur).</summary>
        public static readonly Vector3 Origin = new Vector3(500f, 0f, 0f);

        // Le supermarché (coordonnées locales du quartier)
        const float StoreX0 = 12f, StoreX1 = 28f, StoreZ0 = -30f, StoreZ1 = -16f;
        public const float OpenHour = 8f, CloseHour = 21f;

        [System.NonSerialized] public FirstPersonController player;
        [System.NonSerialized] public PlayerInteraction interaction;
        [System.NonSerialized] public Camera cam;
        [System.NonSerialized] public GameState state;
        [System.NonSerialized] public DeliveryService delivery;
        [System.NonSerialized] public Basket basket;

        public bool IsOutside { get; private set; }

        /// <summary>Les portes du supermarché (pour l'itinéraire de l'appli Promos).</summary>
        public Transform StoreEntrance { get; private set; }

        Transform root;
        Light sun;
        readonly List<Light> streetLights = new List<Light>();
        readonly List<Light> storeLights = new List<Light>();
        bool wasInStore;

        // ce qu'on remet en place en rentrant
        Color savedSky, savedEquator, savedGround, savedBackground;
        CameraClearFlags savedClear;
        bool savedFog;

        Material sunnySky, indoorSky;
        UnityEngine.Rendering.AmbientMode indoorAmbient;
        UnityEngine.Rendering.DefaultReflectionMode indoorReflection;
        Texture indoorCube;
        bool daylightSky;

        void RememberEnvironment()
        {
            indoorSky = RenderSettings.skybox;
            indoorAmbient = RenderSettings.ambientMode;
            indoorReflection = RenderSettings.defaultReflectionMode;
            indoorCube = RenderSettings.customReflectionTexture;
        }

        void RestoreEnvironment()
        {
            daylightSky = false;
            RenderSettings.skybox = indoorSky;
            RenderSettings.ambientMode = indoorAmbient;
            RenderSettings.defaultReflectionMode = indoorReflection;
            RenderSettings.customReflectionTexture = indoorCube;
            DynamicGI.UpdateEnvironment();
        }

        public static bool StoreOpen
        {
            get
            {
                var d = DayCycle.Instance;
                if (d == null) return true;
                float h = d.Minutes / 60f;
                return h >= OpenHour && h < CloseHour;
            }
        }

        void Awake()
        {
            Instance = this;
            Build();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        // =====================================================================
        //  ENTRER / SORTIR
        // =====================================================================

        /// <summary>On passe la porte de chez soi : on arrive sur le trottoir, devant l'immeuble.</summary>
        public void GoOutside()
        {
            if (IsOutside) return;
            RememberEnvironment();
            savedSky = RenderSettings.ambientSkyColor;
            savedEquator = RenderSettings.ambientEquatorColor;
            savedGround = RenderSettings.ambientGroundColor;
            savedFog = RenderSettings.fog;
            if (cam != null) { savedClear = cam.clearFlags; savedBackground = cam.backgroundColor; }

            IsOutside = true;
            sun.enabled = true;
            if (sky != null) sky.gameObject.SetActive(true);
            Teleport(Origin + new Vector3(0f, 0.05f, -1.4f), 180f);   // dos à l'immeuble, face à la rue
            UpdateLighting();
            Sfx.Play("door", 0.7f);
            interaction?.ShowMessage("Te voilà dans la rue. Le supermarché est en face (ouvert de 8:00 à 21:00).", 6f);
        }

        /// <summary>On rentre chez soi. Les courses payées sont posées près de la porte (à ranger dans le frigo).</summary>
        public void GoHome(Vector3 insidePosition, float insideYaw, bool silent = false)
        {
            if (!IsOutside) return;
            IsOutside = false;
            RestoreEnvironment();
            sun.enabled = false;
            if (sky != null) sky.gameObject.SetActive(false);
            RenderSettings.ambientSkyColor = savedSky;
            RenderSettings.ambientEquatorColor = savedEquator;
            RenderSettings.ambientGroundColor = savedGround;
            RenderSettings.fog = savedFog;
            if (cam != null) { cam.clearFlags = savedClear; cam.backgroundColor = savedBackground; }

            if (basket != null)
            {
                basket.ReturnUnpaid();
                var bought = basket.TakePaid();
                if (bought.Count > 0 && delivery != null)
                {
                    delivery.DropAtDoor(bought, false);
                    if (!silent) interaction?.ShowMessage("Tu poses ton sac de courses près de la porte : [E] pour tout ranger dans le frigo.", 6f);
                }
            }
            Teleport(insidePosition, insideYaw);
            Sfx.Play("door", 0.7f);
        }

        /// <summary>Rentrer en passant par la porte d'entrée du logement actuel.</summary>
        public void GoHomeByFrontDoor(bool silent = false)
        {
            var door = HomeExitDoor.Current;
            if (door != null) GoHome(door.InsidePosition, door.InsideYaw, silent);
            else GoHome(new Vector3(0f, 0.05f, 0f), 0f, silent);
        }

        void Teleport(Vector3 position, float yaw)
        {
            if (player == null) return;
            var cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            player.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            if (cc != null) cc.enabled = true;
        }

        /// <summary>Après un chargement : la partie a été sauvegardée dehors.</summary>
        public void RestoreOutside()
        {
            if (IsOutside) return;
            RememberEnvironment();
            savedSky = RenderSettings.ambientSkyColor;
            savedEquator = RenderSettings.ambientEquatorColor;
            savedGround = RenderSettings.ambientGroundColor;
            savedFog = RenderSettings.fog;
            if (cam != null) { savedClear = cam.clearFlags; savedBackground = cam.backgroundColor; }
            IsOutside = true;
            sun.enabled = true;
            if (sky != null) sky.gameObject.SetActive(true);
            UpdateLighting();
        }

        void Update()
        {
            UpdateTrafficLights();
            RefreshPriceTags();
            if (!IsOutside) return;
            UpdateLighting();

            // On quitte le magasin avec des articles pas payés : ils retournent en rayon
            bool inStore = InStore(player != null ? player.transform.position : Vector3.zero);
            if (wasInStore && !inStore && basket != null && basket.Unpaid.Count > 0)
            {
                int n = basket.ReturnUnpaid();
                interaction?.ShowMessage(Loc.R("Tu sors sans payer : {0} article(s) remis en rayon. Passe à la caisse avant de sortir !", n), 6f);
                Sfx.Play("error", 0.6f);
            }
            wasInStore = inStore;
        }

        public static bool InStore(Vector3 world)
        {
            var p = world - Origin;
            return p.x > StoreX0 && p.x < StoreX1 && p.z > StoreZ0 && p.z < StoreZ1 + 0.3f;
        }

        // =====================================================================
        //  LUMIÈRE SELON L'HEURE
        // =====================================================================

        void UpdateLighting()
        {
            float h = DayCycle.Instance != null ? DayCycle.Instance.Minutes / 60f % 24f : 12f;
            // 0 = nuit, 1 = plein jour (lever 6h-8h, coucher 18h-20h30)
            float day = h < 6f || h > 20.5f ? 0f
                      : h < 8f ? Mathf.InverseLerp(6f, 8f, h)
                      : h < 18f ? 1f
                      : 1f - Mathf.InverseLerp(18f, 20.5f, h);
            float dusk = h > 16.5f && h < 21f ? 1f - Mathf.Abs(h - 18.8f) / 2.2f : 0f;
            dusk = Mathf.Clamp01(dusk);

            sun.intensity = Mathf.Lerp(0.08f, 1.25f, day);
            sun.color = Color.Lerp(Color.Lerp(new Color(0.55f, 0.62f, 0.9f), new Color(1f, 0.96f, 0.88f), day), new Color(1f, 0.6f, 0.35f), dusk * 0.7f);
            float sunAngle = Mathf.Lerp(8f, 55f, day);
            sun.transform.rotation = Quaternion.Euler(sunAngle, -35f + (h - 12f) * 8f, 0f);

            var skyDay = new Color(0.52f, 0.72f, 0.95f);
            var skyNight = new Color(0.02f, 0.03f, 0.08f);
            var skyDusk = new Color(0.95f, 0.52f, 0.32f);
            var skyColor = Color.Lerp(Color.Lerp(skyNight, skyDay, day), skyDusk, dusk * 0.6f);
            if (sky != null && cam != null)
            {
                sky.Follow(cam.transform, day, dusk * 0.85f, sun.transform.forward);
                skyColor = sky.Horizon;   // le brouillard prend la couleur du bas du ciel
            }
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = skyColor;
            }
            RenderSettings.ambientSkyColor = Color.Lerp(new Color(0.08f, 0.09f, 0.14f), new Color(0.55f, 0.6f, 0.7f), day);
            RenderSettings.ambientEquatorColor = Color.Lerp(new Color(0.06f, 0.06f, 0.08f), new Color(0.45f, 0.45f, 0.45f), day);
            RenderSettings.ambientGroundColor = Color.Lerp(new Color(0.03f, 0.03f, 0.04f), new Color(0.25f, 0.23f, 0.2f), day);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 28f;
            RenderSettings.fogEndDistance = 110f;
            RenderSettings.fogColor = skyColor;
            sunnySky ??= Resources.Load<Material>("StreetSky/Sunny");
            bool clearDay = sunnySky && day > 0.96f && dusk < 0.25f;
            if (clearDay != daylightSky)
            {
                if (clearDay)
                {
                    daylightSky = true;
                    RenderSettings.skybox = sunnySky;
                    RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
                    RenderSettings.customReflectionTexture = sunnySky.GetTexture("_Tex");
                    RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Custom;
                    DynamicGI.UpdateEnvironment();
                }
                else RestoreEnvironment();
                sky.gameObject.SetActive(!clearDay);
            }
            if (clearDay)
            {
                if (cam) cam.clearFlags = CameraClearFlags.Skybox;
                sun.transform.rotation = Quaternion.Euler(40f, -35f + (h - 12f) * 8f, 0f);
                sun.color = Mathf.CorrelatedColorTemperatureToRGB(5500);
                sun.intensity = 1.32f;
                RenderSettings.fogStartDistance = 42f;
                RenderSettings.fogEndDistance = 170f;
                RenderSettings.fogColor = new Color(0.70f, 0.77f, 0.84f);
            }

            bool lampsOn = day < 0.6f;
            foreach (var l in streetLights) l.enabled = lampsOn;
            bool open = StoreOpen;
            foreach (var l in storeLights) l.enabled = open;

            // Fenêtres allumées le soir, lampadaires qui brillent, dalles du magasin, voyant ouvert/fermé
            float night = 1f - day;
            var windowGlow = Color.white * Mathf.Clamp01(night * 1.4f - 0.1f) * 1.3f;
            foreach (var m in facadeMats) m.SetColor("_EmissionColor", windowGlow);
            if (lampGlow != null) lampGlow.SetColor("_EmissionColor", lampsOn ? new Color(3f, 2.4f, 1.6f) : Color.black);
            foreach (var r in storePanels) r.sharedMaterial = open ? storePanelOn : storePanelOff;
            if (openSign != null)
            {
                openSign.SetColor("_BaseColor", open ? new Color(0.1f, 0.9f, 0.3f) : new Color(0.9f, 0.1f, 0.1f));
                openSign.SetColor("_EmissionColor", open ? new Color(0.2f, 2f, 0.5f) : new Color(2f, 0.15f, 0.1f));
            }
        }

        /// <summary>Cycle des feux : 14 s vert, 3 s orange, 8 s rouge (les piétons traversent).</summary>
        void UpdateTrafficLights()
        {
            float t = Mathf.Repeat(Time.time, 25f);
            int phase = t < 14f ? 0 : t < 17f ? 1 : 2;
            if (phase == TrafficPhase && trafficOn != null && trafficLamps[0].Count > 0 && trafficLamps[0][0].sharedMaterial == (phase == 0 ? trafficOn[0] : trafficOff[0])) return;
            TrafficPhase = phase;
            if (trafficOn == null) return;
            for (int i = 0; i < 3; i++)
                foreach (var r in trafficLamps[i]) r.sharedMaterial = i == phase ? trafficOn[i] : trafficOff[i];
        }

        // =====================================================================
        //  CONSTRUCTION DU QUARTIER
        // =====================================================================

        // Matériaux qui changent avec l'heure (fenêtres allumées, lampes, feux de circulation)
        readonly List<Material> facadeMats = new List<Material>();
        Material lampGlow, storePanelOn, storePanelOff, openSign;
        readonly List<Renderer> storePanels = new List<Renderer>();
        Renderer openSignRenderer;
        readonly List<Renderer>[] trafficLamps = { new List<Renderer>(), new List<Renderer>(), new List<Renderer>() };
        Material[] trafficOn, trafficOff;
        [System.NonSerialized] public Npc cashier;
        SkyDome sky;

        /// <summary>Une étiquette de prix en rayon (change avec les promos du jour).</summary>
        class PriceTagView { public FoodItem food; public Renderer tag; public GameObject flag; }
        readonly List<PriceTagView> priceTags = new List<PriceTagView>();
        int tagsDay = -1;

        void RefreshPriceTags()
        {
            int day = DayCycle.Instance != null ? DayCycle.Instance.Day : 1;
            if (day == tagsDay) return;
            tagsDay = day;
            foreach (var t in priceTags)
            {
                var deal = Deals.For(t.food);
                t.tag.sharedMaterial = Materials.Textured(ProceduralTextures.PriceTag(Deals.UnitPrice(t.food), deal != null), Vector2.one, Color.white, 0.3f);
                t.flag.SetActive(deal != null);
                if (deal != null)
                    t.flag.GetComponent<Renderer>().sharedMaterial = Materials.EmissiveTexture(
                        ProceduralTextures.PromoPoster(new Color(0.88f, 0.12f, 0.1f), deal.threeForTwo ? "3/2" : deal.percent.ToString()), 0.8f);
            }
        }

        /// <summary>Feu pour les voitures : 0 = vert, 1 = orange, 2 = rouge (piétons : vert quand c'est rouge).</summary>
        public int TrafficPhase { get; private set; }
        const float CrossX0 = 17.2f, CrossX1 = 22.8f;   // passage piéton

        void Build()
        {
            root = new GameObject("Outside").transform;
            root.position = Origin;

            var sunGo = new GameObject("Sun");
            sunGo.transform.SetParent(root, false);
            sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            sun.enabled = false;

            sky = SkyDome.Create(root);   // vrai ciel : nuages, coucher de soleil, étoiles
            sky.gameObject.SetActive(IsOutside);

            lampGlow = new Material(Mat(new Color(1f, 0.95f, 0.85f), 0.8f, Color.black));
            lampGlow.EnableKeyword("_EMISSION");

            BuildGround();
            BuildNorthSide();
            BuildSouthSide();
            BuildStreetLife();

            // Murs invisibles : on ne sort pas du quartier
            Wall(new Vector3(-40f, 2f, -8f), new Vector3(0.5f, 4f, 16f));
            Wall(new Vector3(40f, 2f, -8f), new Vector3(0.5f, 4f, 16f));

            BuildStore();
        }

        // ---------------------------------------------------------------------
        //  SOL : trottoirs pavés, route en asphalte, marquages, bordures
        // ---------------------------------------------------------------------

        void BuildGround()
        {
            var asphalt = Materials.Textured(ProceduralTextures.Asphalt(), new Vector2(24f, 2.4f), new Color(0.3f, 0.3f, 0.32f), 0.2f,
                ProceduralTextures.AsphaltNormal(), 0.8f);
            var pavers = Materials.Textured(ProceduralTextures.Pavers(), new Vector2(60f, 3f), new Color(0.78f, 0.72f, 0.64f), 0.25f,
                ProceduralTextures.PaversNormal(), 0.9f);
            var white = Mat(new Color(0.93f, 0.93f, 0.9f), 0.35f);
            var curb = Mat(new Color(0.62f, 0.6f, 0.58f), 0.2f);
            var curbRed = Mat(new Color(0.75f, 0.12f, 0.1f), 0.3f);
            var metal = Mat(new Color(0.12f, 0.12f, 0.13f), 0.5f);

            // La rue continue au-delà de la zone où l'on peut marcher (elle se perd dans la brume)
            var asphaltLong = Materials.Textured(ProceduralTextures.Asphalt(), new Vector2(48f, 2.4f), new Color(0.3f, 0.3f, 0.32f), 0.2f,
                ProceduralTextures.AsphaltNormal(), 0.8f);
            var paversLong = Materials.Textured(ProceduralTextures.Pavers(), new Vector2(120f, 3f), new Color(0.78f, 0.72f, 0.64f), 0.25f,
                ProceduralTextures.PaversNormal(), 0.9f);
            Box("SidewalkNear", new Vector3(0, -0.05f, -2f), new Vector3(160, 0.1f, 4), paversLong);
            Box("Road", new Vector3(0, -0.12f, -8f), new Vector3(160, 0.1f, 8), asphaltLong);
            Box("SidewalkFar", new Vector3(0, -0.05f, -14f), new Vector3(160, 0.1f, 4), paversLong);

            // Bordures : grises, rouge et blanc près du passage piéton (interdit de stationner)
            Box("Curb", new Vector3(0, -0.02f, -4.05f), new Vector3(160, 0.15f, 0.18f), curb, true);
            Box("Curb", new Vector3(0, -0.02f, -11.95f), new Vector3(160, 0.15f, 0.18f), curb, true);
            for (float x = CrossX0 - 6f; x < CrossX1 + 5f; x += 1f)
            {
                var m = Mathf.RoundToInt(x) % 2 == 0 ? curbRed : white;
                Box("CurbPaint", new Vector3(x + 0.5f, -0.02f, -4.05f), new Vector3(1f, 0.16f, 0.19f), m, false);
                Box("CurbPaint", new Vector3(x + 0.5f, -0.02f, -11.95f), new Vector3(1f, 0.16f, 0.19f), m, false);
            }

            // Marquages : ligne centrale discontinue, lignes de stop, passage piéton
            for (float x = -78f; x < 78f; x += 5f)
                if (x + 1.25f < CrossX0 - 1f || x - 1.25f > CrossX1 + 1f)
                    Box("Line", new Vector3(x, -0.066f, -8f), new Vector3(2.5f, 0.01f, 0.14f), white, false);
            for (int i = 0; i < 7; i++)
                Box("Zebra", new Vector3(CrossX0 + 0.3f + i * 0.85f, -0.066f, -8f), new Vector3(0.5f, 0.01f, 7.4f), white, false);
            Box("StopLine", new Vector3(CrossX0 - 1.2f, -0.066f, -6f), new Vector3(0.3f, 0.01f, 3.8f), white, false);
            Box("StopLine", new Vector3(CrossX1 + 1.2f, -0.066f, -10f), new Vector3(0.3f, 0.01f, 3.8f), white, false);

            // Plaques d'égout et grilles d'eau de pluie
            foreach (var x in new[] { -30f, -6f, 10f, 31f })
                Cyl("Manhole", new Vector3(x, -0.065f, x % 2 == 0 ? -7f : -9.3f), 0.35f, 0.012f, metal, null, false);
            for (float x = -36f; x < 40f; x += 12f)
            {
                Box("Drain", new Vector3(x, -0.066f, -4.45f), new Vector3(0.8f, 0.01f, 0.35f), metal, false);
                Box("Drain", new Vector3(x + 6f, -0.066f, -11.55f), new Vector3(0.8f, 0.01f, 0.35f), metal, false);
            }
        }

        // ---------------------------------------------------------------------
        //  IMMEUBLES
        // ---------------------------------------------------------------------

        /// <summary>
        /// Un immeuble de la rue : rez-de-chaussée (boutique, café, entrée...) + étages avec fenêtres.
        /// side = +1 : côté nord (façade vers -z, à z = front), side = -1 : côté sud (façade vers +z).
        /// </summary>
        void Block(float x0, float x1, float front, int side, int floors, Color wall, Color shutters, int style, int seed, string ground)
        {
            float w = x1 - x0, cx = (x0 + x1) / 2f;
            const float groundH = 3.6f, floorH = 3f;
            float top = groundH + floors * floorH;
            float zc = front + side * 0.3f;   // centre du mur (épaisseur 0.6)
            var plaster = Materials.Textured(ProceduralTextures.Plaster(), new Vector2(w / 4f, 1f), wall * 0.92f, 0.15f, ProceduralTextures.PlasterNormal(), 0.6f);

            // Étages : la texture contient 4 x 4 fenêtres de 3 m
            var mat = new Material(Materials.Textured(ProceduralTextures.Facade(style, wall, shutters, seed), new Vector2(w / 12f, floors / 4f), Color.white, 0.18f));
            mat.EnableKeyword("_EMISSION");
            mat.SetTexture("_EmissionMap", ProceduralTextures.FacadeLights(style, seed));
            mat.SetColor("_EmissionColor", Color.black);
            facadeMats.Add(mat);
            Box("Facade", new Vector3(cx, groundH + floors * floorH / 2f, zc), new Vector3(w, floors * floorH, 0.6f), mat);
            if (ground != "store") Box("GroundFloor", new Vector3(cx, groundH / 2f, zc + side * 0.15f), new Vector3(w, groundH, 0.3f), plaster);
            // Corniche, acrotère et séparation entre immeubles
            var trim = Mat(wall * 0.78f, 0.2f);
            Box("Cornice", new Vector3(cx, groundH, front - side * 0.12f), new Vector3(w, 0.25f, 0.25f), trim, false);
            Box("Parapet", new Vector3(cx, top + 0.45f, zc), new Vector3(w, 0.9f, 0.7f), trim);
            Box("Pilaster", new Vector3(x0 + 0.15f, top / 2f, front - side * 0.08f), new Vector3(0.3f, top, 0.16f), trim, false);

            // Balcons (un sur deux) avec garde-corps en fer
            var iron = Mat(new Color(0.1f, 0.1f, 0.1f), 0.5f);
            var slab = Mat(wall * 0.85f, 0.2f);
            int cols = Mathf.RoundToInt(w / 3f);
            for (int f = 1; f < floors; f++)
                for (int c = 0; c < cols; c++)
                {
                    if (Hash01(seed * 17 + c * 5 + f * 3) > 0.35f) continue;
                    float bx = x0 + c * 3f + 1.5f, by = groundH + f * floorH + 0.08f, bz = front - side * 0.45f;
                    Box("Balcony", new Vector3(bx, by, bz), new Vector3(2.2f, 0.12f, 0.9f), slab, false);
                    Box("Rail", new Vector3(bx, by + 0.95f, bz - side * 0.43f), new Vector3(2.2f, 0.05f, 0.05f), iron, false);
                    for (int k = 0; k <= 8; k++)
                        Box("Bar", new Vector3(bx - 1.08f + k * 0.27f, by + 0.5f, bz - side * 0.43f), new Vector3(0.025f, 0.9f, 0.025f), iron, false);
                    // linge ou plante sur certains balcons
                    if (Hash01(seed + c * 9 + f) > 0.6f)
                        Box("Laundry", new Vector3(bx + 0.4f, by + 0.7f, bz - side * 0.38f), new Vector3(0.6f, 0.5f, 0.02f), Mat(Hash01(c + f) > 0.5f ? new Color(0.9f, 0.4f, 0.3f) : new Color(0.3f, 0.5f, 0.8f), 0.1f), false);
                    else
                        Cyl("Plant", new Vector3(bx - 0.7f, by + 0.25f, bz), 0.2f, 0.4f, Mat(new Color(0.25f, 0.5f, 0.2f), 0.2f), null, false);
                }

            // Climatiseurs et paraboles (typique !)
            var acMat = Mat(new Color(0.9f, 0.9f, 0.88f), 0.3f);
            for (int k = 0; k < cols / 2; k++)
            {
                float ax = x0 + 1.5f + Hash01(seed * 3 + k) * (w - 3f);
                float ay = groundH + 1f + (int)(Hash01(seed + k * 7) * floors) * floorH;
                Box("AC", new Vector3(ax, ay, front - side * 0.25f), new Vector3(0.8f, 0.55f, 0.3f), acMat, false);
                Cyl("ACFan", new Vector3(ax + 0.12f, ay, front - side * 0.405f), 0.2f, 0.01f, Mat(new Color(0.3f, 0.3f, 0.3f), 0.3f), null, false).transform.localRotation = Quaternion.Euler(90f, 0, 0);
            }
            for (int k = 0; k < 2; k++)
            {
                var dish = Cyl("Dish", new Vector3(x0 + 2f + k * (w - 4f), top + 1.3f, front - side * 0.2f), 0.4f, 0.06f, Mat(new Color(0.85f, 0.85f, 0.85f), 0.4f), null, false);
                dish.transform.localRotation = Quaternion.Euler(side * 70f, k * 30f - 15f, 0);
            }

            if (ground != "store") BuildGroundFloor(ground, x0, x1, front, side, wall);
        }

        void BuildGroundFloor(string kind, float x0, float x1, float front, int side, Color wall)
        {
            float cx = (x0 + x1) / 2f, z = front - side * 0.02f;
            var frame = Mat(new Color(0.15f, 0.15f, 0.16f), 0.5f);
            var glass = Materials.Glass(new Color(0.55f, 0.65f, 0.7f), 0.45f);
            switch (kind)
            {
                case "cafe":
                {
                    Box("CafeWindow", new Vector3(cx, 1.5f, z), new Vector3(x1 - x0 - 3f, 2.4f, 0.08f), glass, false);
                    Box("CafeInside", new Vector3(cx, 1.5f, z + side * 0.1f), new Vector3(x1 - x0 - 3f, 2.4f, 0.05f), Mat(new Color(0.35f, 0.22f, 0.14f), 0.2f, new Color(0.4f, 0.25f, 0.1f)), false);
                    Awning(cx, x1 - x0 - 2f, front, side, ProceduralTextures.Stripes(new Color(0.1f, 0.45f, 0.3f), new Color(0.95f, 0.93f, 0.85f)));
                    // terrasse : tables rondes et chaises
                    for (int i = 0; i < 4; i++)
                    {
                        float tx = x0 + 3f + i * ((x1 - x0 - 6f) / 3f), tz = front - side * 2.3f;
                        CafeTable(new Vector3(tx, 0, tz));
                        if (i == 1) Person(root, new Vector3(tx - 0.65f, 0, tz), 90f, new Color(0.85f, 0.85f, 0.8f), new Color(0.2f, 0.2f, 0.25f), new Color(0.62f, 0.45f, 0.33f), false, new Color(0.15f, 0.12f, 0.1f), true);
                        if (i == 2) Person(root, new Vector3(tx + 0.65f, 0, tz), -90f, new Color(0.4f, 0.25f, 0.2f), new Color(0.3f, 0.3f, 0.35f), new Color(0.7f, 0.52f, 0.4f), false, new Color(0.5f, 0.5f, 0.5f), true);
                    }
                    break;
                }
                case "pharmacy":
                {
                    Box("PharmaWindow", new Vector3(cx, 1.4f, z), new Vector3(x1 - x0 - 4f, 2.2f, 0.08f), glass, false);
                    Box("PharmaInside", new Vector3(cx, 1.4f, z + side * 0.1f), new Vector3(x1 - x0 - 4f, 2.2f, 0.05f), Mat(new Color(0.85f, 0.95f, 0.9f), 0.3f, new Color(0.3f, 0.4f, 0.35f)), false);
                    var green = Mat(new Color(0.1f, 0.8f, 0.3f), 0.5f, new Color(0.1f, 1.6f, 0.4f));
                    float sx = x0 + 1.2f, sz = front - side * 0.5f;
                    Box("CrossH", new Vector3(sx, 3.0f, sz), new Vector3(0.08f, 0.25f, 0.7f), green, false);
                    Box("CrossV", new Vector3(sx, 3.0f, sz), new Vector3(0.08f, 0.7f, 0.25f), green, false);
                    Box("CrossArm", new Vector3(sx, 3.0f, front - side * 0.12f), new Vector3(0.05f, 0.05f, 0.3f), frame, false);
                    break;
                }
                case "bakery":
                {
                    Box("BakeryWindow", new Vector3(cx, 1.4f, z), new Vector3(x1 - x0 - 4f, 2.2f, 0.08f), glass, false);
                    Box("BakeryInside", new Vector3(cx, 1.4f, z + side * 0.1f), new Vector3(x1 - x0 - 4f, 2.2f, 0.05f), Mat(new Color(0.95f, 0.85f, 0.6f), 0.3f, new Color(0.45f, 0.35f, 0.2f)), false);
                    // pains dans la vitrine
                    for (int i = 0; i < 6; i++)
                        Cyl("Bread", new Vector3(x0 + 2.8f + i * 0.5f, 0.95f, z + side * 0.06f), 0.16f, 0.08f, Mat(new Color(0.8f, 0.55f, 0.25f), 0.3f), null, false);
                    Awning(cx, x1 - x0 - 2f, front, side, ProceduralTextures.Stripes(new Color(0.75f, 0.2f, 0.15f), new Color(0.95f, 0.93f, 0.85f)));
                    break;
                }
                case "shutter":
                {
                    var sh = Materials.Textured(ProceduralTextures.Shutter(), new Vector2(1f, 6f), new Color(0.6f, 0.62f, 0.65f), 0.5f, null, 1f, 0.6f);
                    Box("Shutter", new Vector3(cx, 1.4f, z), new Vector3(Mathf.Min(6f, x1 - x0 - 4f), 2.6f, 0.08f), sh, false);
                    Box("ShutterBox", new Vector3(cx, 2.8f, z - side * 0.1f), new Vector3(Mathf.Min(6f, x1 - x0 - 4f) + 0.2f, 0.3f, 0.25f), frame, false);
                    break;
                }
            }
        }

        void Awning(float cx, float width, float front, int side, Texture2D stripes)
        {
            var m = Materials.Textured(stripes, new Vector2(width / 1.2f, 1f), Color.white, 0.2f);
            var a = Box("Awning", new Vector3(cx, 3.0f, front - side * 0.8f), new Vector3(width, 0.05f, 1.7f), m, false);
            a.transform.localRotation = Quaternion.Euler(side * -18f, 0, 0);
            Box("AwningValance", new Vector3(cx, 2.68f, front - side * 1.6f), new Vector3(width, 0.25f, 0.03f), m, false);
        }

        void CafeTable(Vector3 p)
        {
            var metal = Mat(new Color(0.2f, 0.2f, 0.22f), 0.6f);
            var top = Mat(new Color(0.85f, 0.85f, 0.82f), 0.5f);
            Cyl("TableTop", p + new Vector3(0, 0.74f, 0), 0.35f, 0.03f, top);
            Cyl("TableLeg", p + new Vector3(0, 0.37f, 0), 0.03f, 0.74f, metal, null, false);
            Cyl("TableFoot", p + new Vector3(0, 0.01f, 0), 0.22f, 0.02f, metal, null, false);
            // deux verres de thé
            var tea = Materials.Glass(new Color(0.7f, 0.4f, 0.15f), 0.7f);
            Cyl("Tea", p + new Vector3(0.12f, 0.8f, 0.05f), 0.03f, 0.08f, tea, null, false);
            Cyl("Tea", p + new Vector3(-0.1f, 0.8f, -0.08f), 0.03f, 0.08f, tea, null, false);
            foreach (float dx in new[] { -0.65f, 0.65f }) Chair(p + new Vector3(dx, 0, 0), dx < 0 ? 90f : -90f);
        }

        void Chair(Vector3 p, float yaw)
        {
            var g = new GameObject("Chair").transform;
            g.SetParent(root, false);
            g.localPosition = p;
            g.localRotation = Quaternion.Euler(0, yaw, 0);
            var wood = Mat(new Color(0.45f, 0.3f, 0.18f), 0.3f);
            var metal = Mat(new Color(0.2f, 0.2f, 0.22f), 0.6f);
            Box("Seat", new Vector3(0, 0.45f, 0), new Vector3(0.42f, 0.04f, 0.42f), wood, true, g);
            Box("Back", new Vector3(0, 0.75f, -0.2f), new Vector3(0.42f, 0.4f, 0.03f), wood, false, g);
            foreach (float x in new[] { -0.18f, 0.18f })
                foreach (float z in new[] { -0.18f, 0.18f })
                    Box("Leg", new Vector3(x, 0.22f, z), new Vector3(0.03f, 0.45f, 0.03f), metal, false, g);
        }

        void BuildNorthSide()
        {
            // Notre rue : immeubles de hauteurs et couleurs différentes (ocre, blanc, saumon, beige)
            Block(-40f, -22f, 0f, 1, 4, new Color(0.92f, 0.8f, 0.62f), new Color(0.2f, 0.45f, 0.35f), 0, 11, "cafe");
            Block(-22f, 9f, 0f, 1, 3, new Color(0.95f, 0.93f, 0.88f), new Color(0.15f, 0.35f, 0.6f), 1, 23, "none");
            Block(9f, 25f, 0f, 1, 5, new Color(0.9f, 0.68f, 0.58f), new Color(0.45f, 0.3f, 0.2f), 2, 37, "pharmacy");
            Block(25f, 40f, 0f, 1, 4, new Color(0.88f, 0.84f, 0.72f), new Color(0.6f, 0.2f, 0.15f), 0, 41, "shutter");

            // Entrée de notre immeuble : porte en bois et fer forgé, marquise, interphone, plantes
            var wood = Mat(new Color(0.32f, 0.2f, 0.12f), 0.45f);
            var iron = Mat(new Color(0.1f, 0.1f, 0.1f), 0.5f);
            var stone = Mat(new Color(0.7f, 0.66f, 0.6f), 0.25f);
            var door = Box("BuildingDoor", new Vector3(0, 1.2f, -0.04f), new Vector3(1.6f, 2.4f, 0.12f), wood);
            door.AddComponent<BuildingEntrance>();
            Box("DoorGlass", new Vector3(0, 1.55f, -0.11f), new Vector3(1.2f, 1.1f, 0.02f), Materials.Glass(new Color(0.3f, 0.35f, 0.4f), 0.7f), false);
            for (int k = 0; k < 5; k++) Box("DoorBar", new Vector3(-0.5f + k * 0.25f, 1.55f, -0.13f), new Vector3(0.03f, 1.1f, 0.03f), iron, false);
            Box("DoorFrameTop", new Vector3(0, 2.5f, -0.1f), new Vector3(2.1f, 0.25f, 0.2f), stone, false);
            Box("DoorFrameL", new Vector3(-0.95f, 1.25f, -0.1f), new Vector3(0.25f, 2.5f, 0.2f), stone, false);
            Box("DoorFrameR", new Vector3(0.95f, 1.25f, -0.1f), new Vector3(0.25f, 2.5f, 0.2f), stone, false);
            Box("Canopy", new Vector3(0, 2.85f, -0.6f), new Vector3(2.6f, 0.08f, 1.2f), Materials.Glass(new Color(0.6f, 0.7f, 0.75f), 0.5f), false);
            Box("CanopyBar", new Vector3(0, 2.83f, -1.2f), new Vector3(2.6f, 0.05f, 0.05f), iron, false);
            Box("Intercom", new Vector3(1.35f, 1.35f, -0.03f), new Vector3(0.18f, 0.32f, 0.04f), Mat(new Color(0.7f, 0.7f, 0.72f), 0.7f), false);
            for (int k = 0; k < 4; k++) Box("Btn", new Vector3(1.35f, 1.25f + k * 0.06f, -0.055f), new Vector3(0.1f, 0.035f, 0.01f), Mat(new Color(0.2f, 0.2f, 0.2f), 0.5f), false);
            Box("DoorStep", new Vector3(0, 0.03f, -0.45f), new Vector3(2.2f, 0.06f, 0.9f), stone, false);
            foreach (float x in new[] { -1.6f, 1.9f })
            {
                Cyl("Pot", new Vector3(x, 0.3f, -0.45f), 0.28f, 0.6f, Mat(new Color(0.65f, 0.35f, 0.22f), 0.3f));
                Sphere("Bush", new Vector3(x, 0.85f, -0.45f), new Vector3(0.6f, 0.6f, 0.6f), Mat(new Color(0.2f, 0.42f, 0.18f), 0.15f));
            }
            AddLight("DoorLamp", new Vector3(0, 2.6f, -0.7f), new Color(1f, 0.82f, 0.6f), 1.2f, 5f, streetLights);

            // La rue continue au loin (on ne peut pas y aller, mais on la voit)
            Block(-80f, -60f, 0f, 1, 5, new Color(0.85f, 0.78f, 0.68f), new Color(0.3f, 0.4f, 0.3f), 0, 51, "shutter");
            Block(-60f, -40f, 0f, 1, 3, new Color(0.93f, 0.9f, 0.84f), new Color(0.2f, 0.35f, 0.55f), 1, 52, "shutter");
            Block(40f, 58f, 0f, 1, 4, new Color(0.9f, 0.88f, 0.82f), new Color(0.5f, 0.3f, 0.2f), 2, 53, "bakery");
            Block(58f, 80f, 0f, 1, 5, new Color(0.88f, 0.7f, 0.6f), new Color(0.3f, 0.3f, 0.3f), 0, 54, "shutter");
            // Tout au bout : un immeuble en travers (la rue tourne)
            foreach (float x in new[] { -84f, 84f })
            {
                var m = new Material(Materials.Textured(ProceduralTextures.Facade(0, new Color(0.9f, 0.85f, 0.75f), new Color(0.3f, 0.4f, 0.3f), 91), new Vector2(2f, 1.25f), Color.white, 0.18f));
                m.EnableKeyword("_EMISSION");
                m.SetTexture("_EmissionMap", ProceduralTextures.FacadeLights(0, 91));
                m.SetColor("_EmissionColor", Color.black);
                facadeMats.Add(m);
                Box("StreetEnd", new Vector3(x, 7.5f, -8f), new Vector3(0.6f, 15f, 24f), m, false);
            }
        }

        void BuildSouthSide()
        {
            Block(-40f, -24f, -16f, -1, 4, new Color(0.95f, 0.9f, 0.8f), new Color(0.2f, 0.4f, 0.55f), 1, 61, "bakery");
            Block(-24f, -6f, -16f, -1, 3, new Color(0.85f, 0.72f, 0.55f), new Color(0.25f, 0.45f, 0.3f), 0, 67, "shutter");
            Block(-6f, 12f, -16f, -1, 5, new Color(0.93f, 0.93f, 0.9f), new Color(0.6f, 0.25f, 0.2f), 2, 71, "none");
            Block(28f, 40f, -16f, -1, 4, new Color(0.9f, 0.75f, 0.65f), new Color(0.3f, 0.3f, 0.5f), 0, 79, "cafe");
            Block(-80f, -58f, -16f, -1, 4, new Color(0.9f, 0.82f, 0.7f), new Color(0.25f, 0.4f, 0.3f), 2, 85, "shutter");
            Block(-58f, -40f, -16f, -1, 5, new Color(0.82f, 0.85f, 0.88f), new Color(0.5f, 0.25f, 0.2f), 0, 86, "pharmacy");
            Block(40f, 60f, -16f, -1, 3, new Color(0.95f, 0.88f, 0.75f), new Color(0.2f, 0.3f, 0.5f), 1, 87, "shutter");
            Block(60f, 80f, -16f, -1, 4, new Color(0.86f, 0.74f, 0.6f), new Color(0.35f, 0.25f, 0.2f), 0, 88, "none");
            // au-dessus du supermarché : 2 étages de bureaux
            Block(12f, 28f, -16f, -1, 2, new Color(0.82f, 0.84f, 0.86f), new Color(0.3f, 0.3f, 0.3f), 2, 83, "store");
        }

        // ---------------------------------------------------------------------
        //  MOBILIER URBAIN, ARBRES, VOITURES
        // ---------------------------------------------------------------------

        void BuildStreetLife()
        {
            // Lampadaires (des deux côtés, en quinconce)
            for (int i = -2; i <= 2; i++) StreetLamp(new Vector3(i * 15f + 7.5f, 0, -3.6f), 1);
            for (int i = -2; i <= 2; i++) if (i != 1) StreetLamp(new Vector3(i * 15f, 0, -12.4f), -1);

            // Palmiers sur notre trottoir, orangers (bigaradiers) en face
            foreach (var x in new[] { -31f, -12f, 12f, 30f }) Palm(new Vector3(x, 0, -3.2f), (int)x);
            foreach (var x in new[] { -35f, -26f, -11f, 4f, 26f }) OrangeTree(new Vector3(x, 0, -12.8f), (int)x);

            // Bancs, poubelles, arrêt de bus
            Bench(new Vector3(-18.5f, 0, -3.3f), 180f);
            Bench(new Vector3(6f, 0, -12.7f), 0f);
            foreach (var x in new[] { -20.8f, 3.5f, 26f }) Bin(new Vector3(x, 0, -3.5f));
            foreach (var x in new[] { -20f, 9f }) Bin(new Vector3(x, 0, -12.5f));
            BusStop(new Vector3(-6f, 0, -13.2f));

            // Feux tricolores au passage piéton
            trafficOn = new[] { Mat(new Color(0.1f, 1f, 0.3f), 0.8f, new Color(0.2f, 3f, 0.6f)), Mat(new Color(1f, 0.7f, 0.1f), 0.8f, new Color(3f, 2f, 0.2f)), Mat(new Color(1f, 0.1f, 0.1f), 0.8f, new Color(3f, 0.2f, 0.2f)) };
            trafficOff = new[] { Mat(new Color(0.05f, 0.15f, 0.07f), 0.8f), Mat(new Color(0.18f, 0.12f, 0.03f), 0.8f), Mat(new Color(0.18f, 0.04f, 0.04f), 0.8f) };
            TrafficLight(new Vector3(CrossX0 - 1f, 0, -3.7f), -90f);   // pour les voitures qui vont vers l'est
            TrafficLight(new Vector3(CrossX1 + 1f, 0, -12.3f), 90f);   // pour celles qui vont vers l'ouest

            // Voitures garées (loin du passage piéton) et voitures qui roulent
            Car(new Vector3(-30f, 0, -5.1f), new Color(0.75f, 0.1f, 0.1f), 0f, root);
            Car(new Vector3(-13.5f, 0, -5.1f), new Color(0.85f, 0.85f, 0.88f), 0f, root);
            Car(new Vector3(5f, 0, -5.1f), new Color(0.15f, 0.25f, 0.55f), 0f, root);
            Car(new Vector3(33f, 0, -10.9f), new Color(0.2f, 0.2f, 0.22f), 180f, root);
            Car(new Vector3(-33f, 0, -10.9f), new Color(0.85f, 0.75f, 0.2f), 180f, root);
            Car(new Vector3(-1f, 0, -10.9f), new Color(0.45f, 0.5f, 0.45f), 180f, root);

            MovingCar(-30f, -7f, 1, new Color(0.8f, 0.1f, 0.08f), true);      // petit taxi rouge
            MovingCar(20f, -9f, -1, new Color(0.9f, 0.9f, 0.92f), false);
            MovingCar(-5f, -9f, -1, new Color(0.25f, 0.28f, 0.32f), false);
        }

        void StreetLamp(Vector3 p, int side)
        {
            var metal = Mat(new Color(0.16f, 0.18f, 0.2f), 0.6f);
            Cyl("LampBase", p + new Vector3(0, 0.3f, 0), 0.16f, 0.6f, metal);
            Cyl("LampPole", p + new Vector3(0, 2.6f, 0), 0.07f, 5.2f, metal, null, false);
            var arm = Box("LampArm", p + new Vector3(0, 5.15f, -side * 0.6f), new Vector3(0.08f, 0.08f, 1.3f), metal, false);
            arm.transform.localRotation = Quaternion.Euler(side * 8f, 0, 0);
            Box("LampHead", p + new Vector3(0, 5.15f, -side * 1.25f), new Vector3(0.32f, 0.12f, 0.6f), metal, false);
            Box("LampGlass", p + new Vector3(0, 5.08f, -side * 1.25f), new Vector3(0.26f, 0.02f, 0.5f), lampGlow, false);
            AddLight("StreetLight", p + new Vector3(0, 4.9f, -side * 1.25f), new Color(1f, 0.8f, 0.55f), 2.8f, 14f, streetLights);
        }

        void Palm(Vector3 p, int seed)
        {
            var bark = Materials.Textured(ProceduralTextures.Bark(), new Vector2(1f, 3f), new Color(0.62f, 0.5f, 0.38f), 0.1f);
            var frond = Mat(new Color(0.2f, 0.42f, 0.15f), 0.25f);
            var frond2 = Mat(new Color(0.28f, 0.5f, 0.18f), 0.25f);
            Box("Grate", p + new Vector3(0, -0.04f, 0), new Vector3(1.2f, 0.02f, 1.2f), Mat(new Color(0.12f, 0.12f, 0.12f), 0.5f), false);
            var tree = new GameObject("Palm").transform;
            tree.SetParent(root, false);
            tree.localPosition = p;
            tree.localRotation = Quaternion.Euler(Hash01(seed) * 4f - 2f, Hash01(seed + 1) * 360f, Hash01(seed + 2) * 4f - 2f);
            float y = 0f, r = 0.22f;
            for (int i = 0; i < 8; i++)
            {
                var seg = Cyl("Trunk", new Vector3(0, y + 0.4f, 0), r, 0.8f, bark, tree, i == 0);
                y += 0.78f; r *= 0.95f;
            }
            Sphere("Crown", new Vector3(0, y, 0), new Vector3(0.5f, 0.5f, 0.5f), Mat(new Color(0.4f, 0.32f, 0.2f), 0.1f), tree);
            for (int k = 0; k < 12; k++)
            {
                var pivot = new GameObject("Frond").transform;
                pivot.SetParent(tree, false);
                pivot.localPosition = new Vector3(0, y, 0);
                pivot.localRotation = Quaternion.Euler(0, k * 30f + Hash01(seed + k) * 15f, 0);
                float pitch = -25f + (k % 3) * 18f;   // feuilles hautes et tombantes
                var segParent = pivot;
                Vector3 pos = Vector3.zero;
                for (int s = 0; s < 4; s++)
                {
                    float a = pitch + s * 14f;
                    var seg = Box("Leaf", Vector3.zero, new Vector3(0.75f - s * 0.12f, 0.02f, 0.75f), k % 2 == 0 ? frond : frond2, false, pivot);
                    Vector3 dir = Quaternion.Euler(a, 0, 0) * Vector3.forward;
                    seg.transform.localPosition = pos + dir * 0.36f;
                    seg.transform.localRotation = Quaternion.Euler(a, 0, 0);
                    pos += dir * 0.72f;
                }
            }
            // régime de dattes
            for (int k = 0; k < 3; k++)
                Sphere("Dates", new Vector3(Mathf.Cos(k * 2.1f) * 0.25f, y - 0.35f, Mathf.Sin(k * 2.1f) * 0.25f), new Vector3(0.22f, 0.35f, 0.22f), Mat(new Color(0.75f, 0.45f, 0.1f), 0.3f), tree);
        }

        void OrangeTree(Vector3 p, int seed)
        {
            Box("Grate", p + new Vector3(0, -0.04f, 0), new Vector3(1.1f, 0.02f, 1.1f), Mat(new Color(0.12f, 0.12f, 0.12f), 0.5f), false);
            Cyl("Trunk", p + new Vector3(0, 1f, 0), 0.1f, 2f, Mat(new Color(0.38f, 0.3f, 0.22f), 0.15f));
            var leaves = Mat(new Color(0.13f, 0.33f, 0.12f), 0.35f);
            var leaves2 = Mat(new Color(0.18f, 0.4f, 0.15f), 0.35f);
            var orange = Mat(new Color(1f, 0.55f, 0.05f), 0.5f);
            Vector3 c = p + new Vector3(0, 2.6f, 0);
            for (int k = 0; k < 8; k++)
            {
                float a = k * 0.8f + seed;
                var off = new Vector3(Mathf.Cos(a) * 0.55f, Hash01(seed + k) * 0.6f - 0.2f, Mathf.Sin(a) * 0.55f);
                if (k == 0) off = new Vector3(0, 0.5f, 0);
                float sz = 1.0f + Hash01(seed * 3 + k) * 0.4f;
                Sphere("Leaves", c + off, new Vector3(sz, sz * 0.85f, sz), k % 2 == 0 ? leaves : leaves2);
            }
            for (int k = 0; k < 16; k++)
            {
                float a = k * 2.399f, h = Hash01(seed * 7 + k) * 1.1f - 0.4f;
                float rr = 0.95f - Mathf.Abs(h) * 0.3f;
                Sphere("Orange", c + new Vector3(Mathf.Cos(a) * rr, h, Mathf.Sin(a) * rr), Vector3.one * 0.09f, orange);
            }
        }

        void Bench(Vector3 p, float yaw)
        {
            var g = new GameObject("Bench").transform;
            g.SetParent(root, false);
            g.localPosition = p;
            g.localRotation = Quaternion.Euler(0, yaw, 0);
            var wood = Mat(new Color(0.5f, 0.32f, 0.18f), 0.3f);
            var metal = Mat(new Color(0.15f, 0.15f, 0.16f), 0.6f);
            for (int i = 0; i < 3; i++) Box("Slat", new Vector3(0, 0.45f, -0.15f + i * 0.15f), new Vector3(1.8f, 0.04f, 0.12f), wood, i == 1, g);
            for (int i = 0; i < 2; i++) Box("BackSlat", new Vector3(0, 0.7f + i * 0.17f, 0.25f), new Vector3(1.8f, 0.12f, 0.04f), wood, false, g);
            foreach (float x in new[] { -0.75f, 0.75f })
            {
                Box("Leg", new Vector3(x, 0.22f, 0), new Vector3(0.06f, 0.45f, 0.45f), metal, false, g);
                Box("BackLeg", new Vector3(x, 0.65f, 0.27f), new Vector3(0.06f, 0.5f, 0.05f), metal, false, g);
            }
        }

        void Bin(Vector3 p)
        {
            var green = Mat(new Color(0.15f, 0.4f, 0.25f), 0.4f);
            Cyl("Bin", p + new Vector3(0, 0.45f, 0), 0.25f, 0.9f, green);
            Cyl("BinLid", p + new Vector3(0, 0.93f, 0), 0.27f, 0.06f, Mat(new Color(0.12f, 0.12f, 0.12f), 0.5f), null, false);
        }

        void BusStop(Vector3 p)
        {
            var metal = Mat(new Color(0.75f, 0.77f, 0.8f), 0.7f);
            var glass = Materials.Glass(new Color(0.7f, 0.8f, 0.85f), 0.3f);
            Box("ShelterRoof", p + new Vector3(0, 2.5f, -0.3f), new Vector3(3.6f, 0.1f, 1.5f), metal, false);
            Box("ShelterBack", p + new Vector3(0, 1.3f, -0.95f), new Vector3(3.4f, 2.3f, 0.05f), glass);
            foreach (float x in new[] { -1.75f, 1.75f }) Box("ShelterPost", p + new Vector3(x, 1.25f, -0.95f), new Vector3(0.08f, 2.5f, 0.08f), metal, false);
            Box("ShelterSeat", p + new Vector3(0, 0.48f, -0.75f), new Vector3(2.2f, 0.05f, 0.35f), metal);
            var ad = Box("ShelterAd", p + new Vector3(1.7f, 1.3f, -0.4f), new Vector3(0.08f, 1.6f, 1.0f), Materials.EmissiveTexture(ProceduralTextures.PromoPoster(new Color(0.15f, 0.35f, 0.75f), 30), 0.9f), false);
            Box("BusSign", p + new Vector3(-2.1f, 2.4f, 0.2f), new Vector3(0.05f, 0.5f, 0.5f), Mat(new Color(0.1f, 0.3f, 0.7f), 0.4f), false);
            Cyl("BusSignPole", p + new Vector3(-2.1f, 1.2f, 0.2f), 0.04f, 2.4f, metal, null, false);
        }

        void TrafficLight(Vector3 p, float yaw)
        {
            var g = new GameObject("TrafficLight").transform;
            g.SetParent(root, false);
            g.localPosition = p;
            g.localRotation = Quaternion.Euler(0, yaw, 0);
            var metal = Mat(new Color(0.12f, 0.12f, 0.13f), 0.5f);
            Cyl("Pole", new Vector3(0, 1.6f, 0), 0.06f, 3.2f, metal, g);
            Box("Head", new Vector3(0, 2.75f, 0.12f), new Vector3(0.3f, 0.9f, 0.22f), metal, false, g);
            // vert en bas, rouge en haut ; face vers les voitures (+z local)
            for (int i = 0; i < 3; i++)
            {
                var lamp = Cyl("Lamp", new Vector3(0, 2.47f + i * 0.28f, 0.235f), 0.09f, 0.02f, trafficOff[i], g, false);
                lamp.transform.localRotation = Quaternion.Euler(90f, 0, 0);
                trafficLamps[i].Add(lamp.GetComponent<Renderer>());
            }
            // feu piéton (petit), face au trottoir
            Box("PedHead", new Vector3(0, 2.0f, -0.1f), new Vector3(0.22f, 0.4f, 0.16f), metal, false, g);
        }

        /// <summary>Une voiture de tourisme : carrosserie, capot, coffre, vitres inclinées, pare-chocs, phares, roues avec jantes.</summary>
        Transform Car(Vector3 p, Color color, float yaw, Transform parent, bool taxi = false)
        {
            var g = new GameObject("Car").transform;
            g.SetParent(parent, false);
            g.localPosition = p;
            g.localRotation = Quaternion.Euler(0, yaw, 0);
            var paint = Mat(color, 0.82f);
            var dark = Mat(new Color(0.06f, 0.06f, 0.07f), 0.3f);
            var plastic = Mat(new Color(0.12f, 0.12f, 0.13f), 0.35f);
            var glass = Materials.Glass(new Color(0.12f, 0.16f, 0.2f), 0.85f);
            var chrome = Mat(new Color(0.75f, 0.76f, 0.78f), 0.9f);
            Box("Body", new Vector3(0, 0.6f, 0), new Vector3(4.2f, 0.6f, 1.76f), paint, true, g);
            Box("Hood", new Vector3(1.45f, 0.93f, 0), new Vector3(1.25f, 0.08f, 1.68f), paint, false, g);
            Box("Trunk", new Vector3(-1.62f, 0.95f, 0), new Vector3(0.9f, 0.1f, 1.68f), paint, false, g);
            Box("Cabin", new Vector3(-0.2f, 1.18f, 0), new Vector3(1.75f, 0.5f, 1.56f), glass, true, g);
            Box("Roof", new Vector3(-0.2f, 1.45f, 0), new Vector3(1.7f, 0.06f, 1.5f), paint, false, g);
            var ws = Box("Windshield", new Vector3(0.88f, 1.17f, 0), new Vector3(0.04f, 0.62f, 1.52f), glass, false, g);
            ws.transform.localRotation = Quaternion.Euler(0, 0, 38f);
            var rw = Box("RearWindow", new Vector3(-1.27f, 1.17f, 0), new Vector3(0.04f, 0.6f, 1.52f), glass, false, g);
            rw.transform.localRotation = Quaternion.Euler(0, 0, -40f);
            foreach (float z in new[] { -0.77f, 0.77f })
            {
                Box("Pillar", new Vector3(-0.2f, 1.18f, z), new Vector3(0.08f, 0.5f, 0.04f), paint, false, g);
                Box("Mirror", new Vector3(0.75f, 1.0f, z * 1.2f), new Vector3(0.12f, 0.1f, 0.12f), paint, false, g);
                Box("Handle", new Vector3(0.2f, 0.78f, z * 1.15f), new Vector3(0.16f, 0.03f, 0.02f), chrome, false, g);
                Box("Handle", new Vector3(-0.75f, 0.78f, z * 1.15f), new Vector3(0.16f, 0.03f, 0.02f), chrome, false, g);
                Box("SideLine", new Vector3(0, 0.55f, z * 1.15f), new Vector3(3.2f, 0.04f, 0.01f), plastic, false, g);
            }
            Box("BumperF", new Vector3(2.12f, 0.42f, 0), new Vector3(0.12f, 0.24f, 1.8f), plastic, false, g);
            Box("BumperR", new Vector3(-2.12f, 0.42f, 0), new Vector3(0.12f, 0.24f, 1.8f), plastic, false, g);
            Box("Grille", new Vector3(2.11f, 0.7f, 0), new Vector3(0.02f, 0.16f, 0.7f), dark, false, g);
            var head = Mat(new Color(1f, 0.97f, 0.9f), 0.9f, new Color(1.2f, 1.15f, 1f));
            var tail = Mat(new Color(0.8f, 0.05f, 0.05f), 0.8f, new Color(0.9f, 0.05f, 0.05f));
            foreach (float z in new[] { -0.62f, 0.62f })
            {
                Box("HeadLight", new Vector3(2.11f, 0.74f, z), new Vector3(0.03f, 0.14f, 0.36f), head, false, g);
                Box("TailLight", new Vector3(-2.11f, 0.78f, z), new Vector3(0.03f, 0.16f, 0.32f), tail, false, g);
            }
            var plate = Mat(new Color(0.95f, 0.95f, 0.95f), 0.4f);
            Box("PlateF", new Vector3(2.19f, 0.42f, 0), new Vector3(0.02f, 0.12f, 0.5f), plate, false, g);
            Box("PlateR", new Vector3(-2.19f, 0.45f, 0), new Vector3(0.02f, 0.12f, 0.5f), plate, false, g);
            foreach (float x in new[] { -1.32f, 1.32f })
                foreach (float z in new[] { -0.82f, 0.82f })
                {
                    Box("Arch", new Vector3(x, 0.55f, z * 1.07f), new Vector3(0.85f, 0.42f, 0.02f), dark, false, g);
                    var wheel = Cyl("Wheel", new Vector3(x, 0.32f, z), 0.32f, 0.22f, dark, g, false);
                    wheel.transform.localRotation = Quaternion.Euler(90f, 0, 0);
                    var rim = Cyl("Rim", new Vector3(x, 0.32f, z * 1.14f), 0.18f, 0.02f, chrome, g, false);
                    rim.transform.localRotation = Quaternion.Euler(90f, 0, 0);
                }
            if (taxi)
            {
                Box("TaxiSign", new Vector3(-0.2f, 1.58f, 0), new Vector3(0.5f, 0.2f, 0.25f), Mat(new Color(1f, 0.9f, 0.3f), 0.5f, new Color(1.2f, 1f, 0.3f)), false, g);
                Box("TaxiRack", new Vector3(-0.2f, 1.49f, 0), new Vector3(0.9f, 0.04f, 1.2f), dark, false, g);
            }
            return g;
        }

        void MovingCar(float x, float z, int dir, Color color, bool taxi)
        {
            var t = Car(new Vector3(x, 0, z), color, dir > 0 ? 0f : 180f, root, taxi);
            var mc = t.gameObject.AddComponent<TrafficCar>();
            mc.world = this;
            mc.dir = dir;
            mc.cruise = 6.5f + Hash01((int)(x * 10)) * 2.5f;
        }

        /// <summary>Une voiture doit-elle s'arrêter ? (feu rouge ou piéton devant elle)</summary>
        public bool MustStop(Vector3 localPos, int dir, out bool honk)
        {
            honk = false;
            // feu : on s'arrête avant la ligne de stop
            float stopLine = dir > 0 ? CrossX0 - 1.2f : CrossX1 + 1.2f;
            float toLine = (stopLine - localPos.x) * dir;
            if (TrafficPhase != 0 && toLine > 2.0f && toLine < 6.5f) return true;
            // piéton devant
            if (player != null && IsOutside)
            {
                var pp = player.transform.position - Origin;
                float ahead = (pp.x - localPos.x) * dir;
                if (ahead > 0f && ahead < 7.5f && Mathf.Abs(pp.z - localPos.z) < 1.6f)
                {
                    honk = pp.x < CrossX0 || pp.x > CrossX1;   // en dehors du passage piéton : on klaxonne
                    return true;
                }
            }
            return false;
        }

        // ---------------------------------------------------------------------
        //  PERSONNAGES
        // ---------------------------------------------------------------------

        /// <summary>
        /// Un personnage simple (jambes, bassin, buste, bras, cou, tête, yeux, nez, cheveux ou foulard).
        /// sitting = assis (cuisses à l'horizontale). Il regarde le joueur quand il est proche.
        /// </summary>
        Npc Person(Transform parent, Vector3 pos, float yaw, Color top, Color bottom, Color skin, bool scarf, Color hair, bool sitting, bool apron = false)
        {
            var g = new GameObject("Person").transform;
            g.SetParent(parent, false);
            g.localPosition = pos;
            g.localRotation = Quaternion.Euler(0, yaw, 0);
            var mTop = Mat(top, 0.25f);
            var mBottom = Mat(bottom, 0.2f);
            var mSkin = Mat(skin, 0.35f);
            var mHair = Mat(hair, 0.3f);
            var shoe = Mat(new Color(0.08f, 0.07f, 0.07f), 0.5f);
            float hipY = sitting ? 0.48f : 0.92f;
            foreach (float x in new[] { -0.1f, 0.1f })
            {
                if (sitting)
                {
                    Box("Thigh", new Vector3(x, hipY, 0.2f), new Vector3(0.15f, 0.15f, 0.45f), mBottom, false, g);
                    Box("Shin", new Vector3(x, 0.24f, 0.42f), new Vector3(0.13f, 0.48f, 0.13f), mBottom, false, g);
                    Box("Shoe", new Vector3(x, 0.04f, 0.47f), new Vector3(0.12f, 0.08f, 0.26f), shoe, false, g);
                }
                else
                {
                    Box("Leg", new Vector3(x, 0.47f, 0), new Vector3(0.15f, 0.86f, 0.16f), mBottom, false, g);
                    Box("Shoe", new Vector3(x, 0.04f, 0.04f), new Vector3(0.13f, 0.08f, 0.27f), shoe, false, g);
                }
            }
            Box("Hips", new Vector3(0, hipY + 0.05f, 0), new Vector3(0.36f, 0.2f, 0.22f), mBottom, false, g);
            var torso = Box("Torso", new Vector3(0, hipY + 0.42f, 0), new Vector3(0.4f, 0.56f, 0.23f), mTop, true, g);
            if (apron)
            {
                Box("Apron", new Vector3(0, hipY + 0.32f, 0.12f), new Vector3(0.34f, 0.6f, 0.02f), Mat(new Color(0.85f, 0.15f, 0.12f), 0.2f), false, g);
                Box("NameTag", new Vector3(0.1f, hipY + 0.58f, 0.135f), new Vector3(0.08f, 0.03f, 0.01f), Mat(Color.white, 0.5f), false, g);
            }
            Sphere("ShoulderL", new Vector3(-0.21f, hipY + 0.66f, 0), new Vector3(0.16f, 0.14f, 0.2f), mTop, g);
            Sphere("ShoulderR", new Vector3(0.21f, hipY + 0.66f, 0), new Vector3(0.16f, 0.14f, 0.2f), mTop, g);

            var npc = g.gameObject.AddComponent<Npc>();
            npc.world = this;
            // bras : pivot à l'épaule, pour pouvoir les animer
            for (int i = 0; i < 2; i++)
            {
                float sx = i == 0 ? -0.25f : 0.25f;
                var pivot = new GameObject(i == 0 ? "ArmL" : "ArmR").transform;
                pivot.SetParent(g, false);
                pivot.localPosition = new Vector3(sx, hipY + 0.66f, 0);
                var upper = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                Object.Destroy(upper.GetComponent<Collider>());
                upper.transform.SetParent(pivot, false);
                upper.transform.localPosition = new Vector3(0, -0.28f, 0);
                upper.transform.localScale = new Vector3(0.11f, 0.3f, 0.11f);
                upper.GetComponent<Renderer>().sharedMaterial = mTop;
                Sphere("Hand", new Vector3(0, -0.6f, 0), new Vector3(0.09f, 0.1f, 0.07f), mSkin, pivot);
                if (i == 0) npc.armL = pivot; else npc.armR = pivot;
                pivot.localRotation = sitting ? Quaternion.Euler(-35f, 0, 0) : Quaternion.Euler(0, 0, sx > 0 ? 4f : -4f);
            }
            npc.armRest = sitting ? -35f : 0f;

            Cyl("Neck", new Vector3(0, hipY + 0.74f, 0), 0.055f, 0.1f, mSkin, g, false);
            var headPivot = new GameObject("Head").transform;
            headPivot.SetParent(g, false);
            headPivot.localPosition = new Vector3(0, hipY + 0.78f, 0);
            Sphere("Face", new Vector3(0, 0.13f, 0), new Vector3(0.2f, 0.25f, 0.22f), mSkin, headPivot);
            var eyeMat = Mat(new Color(0.05f, 0.04f, 0.04f), 0.8f);
            var white = Mat(new Color(0.95f, 0.95f, 0.95f), 0.6f);
            var eyes = new List<Transform>();
            foreach (float x in new[] { -0.045f, 0.045f })
            {
                Sphere("EyeWhite", new Vector3(x, 0.15f, 0.093f), new Vector3(0.04f, 0.028f, 0.02f), white, headPivot);
                eyes.Add(Sphere("Eye", new Vector3(x, 0.15f, 0.102f), new Vector3(0.022f, 0.024f, 0.01f), eyeMat, headPivot).transform);
                Box("Brow", new Vector3(x, 0.185f, 0.1f), new Vector3(0.045f, 0.01f, 0.01f), Mat(hair * 0.8f, 0.2f), false, headPivot);
            }
            npc.eyes = eyes.ToArray();
            Sphere("Nose", new Vector3(0, 0.115f, 0.11f), new Vector3(0.03f, 0.045f, 0.03f), mSkin, headPivot);
            Box("Mouth", new Vector3(0, 0.07f, 0.1f), new Vector3(0.05f, 0.01f, 0.01f), Mat(skin * 0.65f, 0.4f), false, headPivot);
            Sphere("EarL", new Vector3(-0.1f, 0.13f, 0), new Vector3(0.03f, 0.06f, 0.04f), mSkin, headPivot);
            Sphere("EarR", new Vector3(0.1f, 0.13f, 0), new Vector3(0.03f, 0.06f, 0.04f), mSkin, headPivot);
            if (scarf)
            {
                Sphere("Scarf", new Vector3(0, 0.15f, -0.035f), new Vector3(0.25f, 0.3f, 0.25f), mHair, headPivot);
                Cyl("ScarfNeck", new Vector3(0, -0.04f, -0.01f), 0.13f, 0.12f, mHair, headPivot, false);
            }
            else
                Sphere("Hair", new Vector3(0, 0.2f, -0.02f), new Vector3(0.22f, 0.2f, 0.23f), mHair, headPivot);
            npc.head = headPivot;
            npc.sitting = sitting;
            return npc;
        }

        static float Hash01(int n)
        {
            n = (n << 13) ^ n;
            return ((n * (n * n * 15731 + 789221) + 1376312589) & 0x7fffffff) / 2147483647f;
        }

        // ---------------------------------------------------------------------
        //  LE SUPERMARCHÉ
        // ---------------------------------------------------------------------

        void BuildStore()
        {
            var store = new GameObject("Supermarket").transform;
            store.SetParent(root, false);
            float cx = (StoreX0 + StoreX1) / 2f, cz = (StoreZ0 + StoreZ1) / 2f, w = StoreX1 - StoreX0, d = StoreZ1 - StoreZ0;
            const float H = 3.6f;
            const float doorX = 20f;
            var wall = Materials.Textured(ProceduralTextures.Plaster(), new Vector2(4f, 1f), new Color(0.96f, 0.96f, 0.94f), 0.3f);
            var floor = Materials.Textured(ProceduralTextures.Tiles(), new Vector2(8f, 7f), new Color(0.88f, 0.88f, 0.86f), 0.75f,
                ProceduralTextures.TilesNormal(), 0.5f);
            var glass = Materials.Glass(new Color(0.7f, 0.85f, 0.9f), 0.25f);
            var red = Mat(new Color(0.85f, 0.12f, 0.1f), 0.4f);
            var frame = Mat(new Color(0.2f, 0.2f, 0.22f), 0.6f);

            Box("StoreFloor", new Vector3(cx, -0.04f, cz), new Vector3(w, 0.1f, d), floor, true, store);
            Box("StoreCeiling", new Vector3(cx, H + 0.05f, cz), new Vector3(w, 0.1f, d), Mat(new Color(0.92f, 0.92f, 0.9f), 0.2f), true, store);
            Box("StoreBack", new Vector3(cx, H / 2f, StoreZ0 - 0.1f), new Vector3(w, H, 0.2f), wall, true, store);
            Box("StoreLeft", new Vector3(StoreX0 - 0.1f, H / 2f, cz), new Vector3(0.2f, H, d), wall, true, store);
            Box("StoreRight", new Vector3(StoreX1 + 0.1f, H / 2f, cz), new Vector3(0.2f, H, d), wall, true, store);
            // bande rouge décorative sur les murs, plinthes
            Box("StripeBack", new Vector3(cx, 2.6f, StoreZ0 + 0.01f), new Vector3(w, 0.3f, 0.02f), red, false, store);
            Box("StripeL", new Vector3(StoreX0 + 0.01f, 2.6f, cz), new Vector3(0.02f, 0.3f, d), red, false, store);
            Box("StripeR", new Vector3(StoreX1 - 0.01f, 2.6f, cz), new Vector3(0.02f, 0.3f, d), red, false, store);

            // Façade vitrée, montants en métal, porte automatique coulissante au milieu
            Box("StoreFrontL", new Vector3((StoreX0 + doorX - 1.5f) / 2f, H / 2f, StoreZ1), new Vector3(doorX - 1.5f - StoreX0, H, 0.08f), glass, true, store);
            Box("StoreFrontR", new Vector3((doorX + 1.5f + StoreX1) / 2f, H / 2f, StoreZ1), new Vector3(StoreX1 - doorX - 1.5f, H, 0.08f), glass, true, store);
            for (float x = StoreX0; x <= StoreX1 + 0.01f; x += 2f)
                if (Mathf.Abs(x - doorX) > 1.4f) Box("Mullion", new Vector3(x, H / 2f, StoreZ1), new Vector3(0.1f, H, 0.14f), frame, false, store);
            Box("DoorPostL", new Vector3(doorX - 1.55f, H / 2f, StoreZ1), new Vector3(0.12f, H, 0.16f), frame, false, store);
            Box("DoorPostR", new Vector3(doorX + 1.55f, H / 2f, StoreZ1), new Vector3(0.12f, H, 0.16f), frame, false, store);
            Box("DoorHeader", new Vector3(doorX, 2.45f, StoreZ1), new Vector3(3.2f, 0.3f, 0.2f), frame, false, store);
            Box("StoreFrontTop", new Vector3(cx, H + 0.6f, StoreZ1 + 0.12f), new Vector3(w + 0.4f, 1.3f, 0.4f), red, true, store);
            Box("Kick", new Vector3(cx, 0.1f, StoreZ1 + 0.06f), new Vector3(w, 0.2f, 0.05f), frame, false, store);
            // Enseigne lumineuse (logo) et petite marquise au-dessus de l'entrée
            var sign = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(sign.GetComponent<Collider>());
            sign.transform.SetParent(store, false);
            sign.transform.localPosition = new Vector3(doorX, H + 0.6f, StoreZ1 + 0.36f);
            sign.transform.localRotation = Quaternion.Euler(0, 180f, 0);
            sign.transform.localScale = new Vector3(1.2f, 1.2f, 1f);
            sign.GetComponent<Renderer>().sharedMaterial = Materials.EmissiveTexture(IconFactory.App("market"), 1.5f);
            foreach (float side in new[] { -1f, 1f })
                for (int k = 0; k < 3; k++)
                    Box("SignBar", new Vector3(doorX + side * (1.6f + k * 1.4f), H + 0.6f, StoreZ1 + 0.34f), new Vector3(1.0f, 0.18f, 0.02f), Mat(Color.white, 0.5f, new Color(1.2f, 1.2f, 1.2f)), false, store);
            Box("EntranceCanopy", new Vector3(doorX, 2.9f, StoreZ1 + 0.8f), new Vector3(4.2f, 0.12f, 1.5f), frame, false, store);
            // voyant OUVERT (vert) / FERMÉ (rouge) à côté de la porte
            openSign = new Material(Mat(new Color(0.1f, 0.9f, 0.3f), 0.6f, new Color(0.2f, 2f, 0.5f)));
            openSignRenderer = Box("OpenSign", new Vector3(doorX + 2.1f, 2.0f, StoreZ1 + 0.06f), new Vector3(0.6f, 0.22f, 0.04f), openSign, false, store).GetComponent<Renderer>();
            // affiches promo collées sur la vitrine
            Box("PromoA", new Vector3(14.5f, 1.4f, StoreZ1 + 0.05f), new Vector3(0.9f, 1.3f, 0.01f), Materials.EmissiveTexture(ProceduralTextures.PromoPoster(new Color(0.85f, 0.15f, 0.12f), 20), 0.7f), false, store);
            Box("PromoB", new Vector3(25.5f, 1.4f, StoreZ1 + 0.05f), new Vector3(0.9f, 1.3f, 0.01f), Materials.EmissiveTexture(ProceduralTextures.PromoPoster(new Color(0.1f, 0.5f, 0.25f), 50), 0.7f), false, store);
            // tapis d'entrée
            Box("Mat", new Vector3(doorX, -0.005f, StoreZ1 - 0.8f), new Vector3(2.8f, 0.02f, 1.4f), Mat(new Color(0.15f, 0.15f, 0.17f), 0.05f), false, store);

            // Portes automatiques (elles s'ouvrent quand on approche, si le magasin est ouvert)
            var doorGlass = Materials.Glass(new Color(0.75f, 0.88f, 0.92f), 0.3f);
            var doors = new GameObject("AutoDoors").AddComponent<SlidingDoors>();
            doors.transform.SetParent(store, false);
            doors.transform.localPosition = new Vector3(doorX, 0, StoreZ1 - 0.12f);
            doors.world = this;
            StoreEntrance = doors.transform;
            doors.left = Box("DoorL", new Vector3(-0.75f, 1.15f, 0), new Vector3(1.5f, 2.3f, 0.06f), doorGlass, true, doors.transform).transform;
            doors.right = Box("DoorR", new Vector3(0.75f, 1.15f, 0), new Vector3(1.5f, 2.3f, 0.06f), doorGlass, true, doors.transform).transform;
            foreach (var t in new[] { doors.left, doors.right })
            {
                t.gameObject.AddComponent<StoreDoor>();
                foreach (float y in new[] { -0.49f, 0.49f })   // cadre de la porte
                {
                    var bar = Box("DoorFrame", Vector3.zero, Vector3.one, frame, false, t);
                    bar.transform.localPosition = new Vector3(0, y, 0);
                    bar.transform.localScale = new Vector3(1f, 0.03f, 1.6f);
                }
                var handle = Box("DoorEdge", Vector3.zero, Vector3.one, frame, false, t);
                handle.transform.localPosition = new Vector3(t == doors.left ? 0.48f : -0.48f, 0, 0);
                handle.transform.localScale = new Vector3(0.04f, 1f, 1.6f);
            }

            // Plafond : dalles lumineuses (allumées quand c'est ouvert) + vraies lumières
            storePanelOn = Mat(new Color(1f, 1f, 0.97f), 0.5f, new Color(1.6f, 1.6f, 1.5f));
            storePanelOff = Mat(new Color(0.6f, 0.6f, 0.6f), 0.5f);
            for (float x = StoreX0 + 2f; x < StoreX1 - 1f; x += 3f)
                for (float z = StoreZ0 + 2f; z < StoreZ1 - 1f; z += 3f)
                    storePanels.Add(Box("LightPanel", new Vector3(x, H - 0.01f, z), new Vector3(1.2f, 0.03f, 0.6f), storePanelOn, false, store).GetComponent<Renderer>());
            for (int i = 0; i < 3; i++)
                AddLight("StoreLight", new Vector3(StoreX0 + 3f + i * 5f, H - 0.3f, cz), new Color(1f, 0.98f, 0.94f), 2.2f, 10f, storeLights, store);
            AddLight("StoreLightBack", new Vector3(cx, H - 0.3f, StoreZ0 + 1.5f), new Color(1f, 0.98f, 0.94f), 1.6f, 8f, storeLights, store);

            // Rayons : nourriture (devant) et boissons au frais (derrière)
            var foods = new List<FoodItem>();
            var drinks = new List<FoodItem>();
            foreach (var f in ItemCatalog.Foods) (f.isDrink ? drinks : foods).Add(f);
            Shelf(store, new Vector3(cx, 0, -21f), foods, false);
            Shelf(store, new Vector3(cx, 0, -25.5f), drinks, true);
            AisleSign(store, new Vector3(cx, 3.0f, -21f), IconFactory.Food("tajine"), new Color(0.85f, 0.15f, 0.12f));
            AisleSign(store, new Vector3(cx, 3.0f, -25.5f), IconFactory.Food("eau"), new Color(0.15f, 0.45f, 0.85f));

            // Étagères décoratives le long des murs (épicerie : boîtes, paquets, huile...)
            WallShelf(store, new Vector3(cx, 0, StoreZ0 + 0.35f), 0f, w - 1.4f, 7);
            WallShelf(store, new Vector3(StoreX0 + 0.35f, 0, -24.2f), 90f, 8f, 13);
            // Fruits et légumes près de l'entrée
            FruitStand(store, new Vector3(14.8f, 0, -18.1f));
            // Paniers, portiques antivol
            for (int i = 0; i < 5; i++)
                Basket3D(store, new Vector3(17.3f, 0.02f + i * 0.09f, -17.0f));
            foreach (float x in new[] { 18.2f, 21.8f })
            {
                Box("Gate", new Vector3(x, 0.8f, -16.9f), new Vector3(0.08f, 1.6f, 0.6f), Materials.Glass(new Color(0.85f, 0.9f, 0.95f), 0.5f), true, store);
                Box("GateBase", new Vector3(x, 0.05f, -16.9f), new Vector3(0.14f, 0.1f, 0.65f), frame, false, store);
            }

            // Caisse : comptoir, tapis roulant, scanner, écran client, terminal de paiement, bonbons
            BuildCheckout(store);

            // Vigile près de l'entrée (il salue de la tête)
            Person(store, new Vector3(22.6f, 0, -17.2f), -120f, new Color(0.12f, 0.13f, 0.18f), new Color(0.1f, 0.1f, 0.12f), new Color(0.55f, 0.4f, 0.3f), false, new Color(0.08f, 0.06f, 0.05f), false);
        }

        void BuildCheckout(Transform store)
        {
            var body = Mat(new Color(0.85f, 0.85f, 0.83f), 0.5f);
            var dark = Mat(new Color(0.12f, 0.12f, 0.13f), 0.4f);
            var steel = Mat(new Color(0.7f, 0.72f, 0.75f), 0.85f);
            var counter = Box("Checkout", new Vector3(25.4f, 0.45f, -18.6f), new Vector3(2.6f, 0.9f, 0.8f), body, true, store);
            counter.AddComponent<CheckoutCounter>();
            Box("CounterTop", new Vector3(25.4f, 0.91f, -18.6f), new Vector3(2.65f, 0.03f, 0.85f), steel, false, store);
            Box("CounterFront", new Vector3(25.4f, 0.45f, -19.01f), new Vector3(2.6f, 0.86f, 0.02f), Mat(new Color(0.85f, 0.15f, 0.12f), 0.4f), false, store);
            var belt = Materials.Textured(ProceduralTextures.Shutter(), new Vector2(1f, 10f), new Color(0.15f, 0.15f, 0.16f), 0.2f);
            var beltGo = Box("Belt", new Vector3(24.75f, 0.935f, -18.6f), new Vector3(1.4f, 0.02f, 0.55f), belt, false, store);
            beltGo.transform.localRotation = Quaternion.Euler(0, 90f, 0);
            beltGo.transform.localScale = new Vector3(0.55f, 0.02f, 1.4f);
            Box("BeltRailL", new Vector3(24.75f, 0.97f, -18.9f), new Vector3(1.4f, 0.06f, 0.03f), steel, false, store);
            Box("BeltRailR", new Vector3(24.75f, 0.97f, -18.3f), new Vector3(1.4f, 0.06f, 0.03f), steel, false, store);
            Box("Divider", new Vector3(24.4f, 0.97f, -18.6f), new Vector3(0.04f, 0.04f, 0.45f), Mat(new Color(0.9f, 0.2f, 0.15f), 0.4f), false, store);
            Box("Scanner", new Vector3(25.75f, 0.935f, -18.6f), new Vector3(0.35f, 0.02f, 0.3f), Materials.Glass(new Color(0.1f, 0.1f, 0.1f), 0.9f), false, store);
            Box("ScannerLine", new Vector3(25.75f, 0.947f, -18.6f), new Vector3(0.28f, 0.003f, 0.01f), Mat(Color.red, 0.5f, new Color(2.5f, 0.1f, 0.1f)), false, store);
            Box("ScannerTower", new Vector3(25.75f, 1.08f, -18.35f), new Vector3(0.35f, 0.28f, 0.06f), dark, false, store);
            Box("Bagging", new Vector3(26.45f, 0.935f, -18.6f), new Vector3(0.5f, 0.02f, 0.7f), steel, false, store);
            // écran tourné vers le client, terminal de paiement
            Cyl("ScreenPole", new Vector3(26.2f, 1.15f, -18.85f), 0.02f, 0.45f, dark, store, false);
            var screen = Box("Screen", new Vector3(26.2f, 1.42f, -18.86f), new Vector3(0.36f, 0.24f, 0.03f), dark, false, store);
            Box("ScreenGlow", new Vector3(26.2f, 1.42f, -18.878f), new Vector3(0.32f, 0.2f, 0.005f), Mat(new Color(0.2f, 0.5f, 0.9f), 0.8f, new Color(0.3f, 0.8f, 1.4f)), false, store);
            var pos = Box("CardTerminal", new Vector3(25.95f, 1.0f, -18.98f), new Vector3(0.09f, 0.04f, 0.17f), dark, false, store);
            pos.transform.localRotation = Quaternion.Euler(-30f, 0, 0);
            Box("TerminalKeys", new Vector3(25.95f, 1.025f, -19.0f), new Vector3(0.07f, 0.005f, 0.07f), Mat(new Color(0.6f, 0.6f, 0.6f), 0.4f), false, store);
            // présentoir à bonbons côté client
            Box("CandyRack", new Vector3(24.3f, 0.65f, -19.25f), new Vector3(0.9f, 1.3f, 0.3f), dark, false, store);
            Color[] candy = { new Color(0.9f, 0.2f, 0.3f), new Color(0.95f, 0.8f, 0.1f), new Color(0.3f, 0.6f, 0.95f), new Color(0.4f, 0.8f, 0.3f), new Color(0.6f, 0.3f, 0.15f) };
            for (int r = 0; r < 4; r++)
                for (int k = 0; k < 6; k++)
                    Box("Candy", new Vector3(23.95f + k * 0.14f, 0.2f + r * 0.3f, -19.4f), new Vector3(0.11f, 0.16f, 0.04f),
                        Materials.Textured(ProceduralTextures.Label(candy[(k + r) % 5], Color.white, (k + r) % 3), Vector2.one, Color.white, 0.5f), false, store);
            // la caissière (avec foulard, tablier rouge) sur un tabouret
            Cyl("Stool", new Vector3(25.5f, 0.3f, -17.55f), 0.2f, 0.6f, dark, store);
            cashier = Person(store, new Vector3(25.5f, 0.14f, -17.6f), 180f, new Color(0.95f, 0.95f, 0.95f), new Color(0.15f, 0.15f, 0.2f),
                new Color(0.76f, 0.58f, 0.45f), true, new Color(0.25f, 0.3f, 0.5f), true, true);
            cashier.isCashier = true;
        }

        /// <summary>Panneau suspendu au-dessus d'un rayon, avec l'icône du rayon des deux côtés.</summary>
        void AisleSign(Transform store, Vector3 p, Texture2D icon, Color color)
        {
            Box("SignWire", p + new Vector3(-1f, 0.35f, 0), new Vector3(0.01f, 0.5f, 0.01f), Mat(Color.gray, 0.5f), false, store);
            Box("SignWire", p + new Vector3(1f, 0.35f, 0), new Vector3(0.01f, 0.5f, 0.01f), Mat(Color.gray, 0.5f), false, store);
            Box("SignBoard", p, new Vector3(2.6f, 0.5f, 0.05f), Mat(color, 0.4f), false, store);
            foreach (float side in new[] { -1f, 1f })
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Object.Destroy(q.GetComponent<Collider>());
                q.transform.SetParent(store, false);
                q.transform.localPosition = p + new Vector3(0, 0, side * 0.03f);
                q.transform.localRotation = Quaternion.Euler(0, side > 0 ? 180f : 0f, 0);
                q.transform.localScale = new Vector3(0.45f, 0.45f, 1f);
                q.GetComponent<Renderer>().sharedMaterial = Materials.EmissiveTexture(icon, 1.1f);
            }
        }

        /// <summary>
        /// Un rayon de 10 m avec 3 étagères, bien rempli (plusieurs produits par case).
        /// Le produit "à prendre" ([E]) est au milieu, devant. cold = rayon frais pour les boissons (lumineux, bleu).
        /// </summary>
        void Shelf(Transform store, Vector3 center, List<FoodItem> items, bool cold)
        {
            var metal = Mat(new Color(0.88f, 0.89f, 0.9f), 0.5f);
            var backColor = cold ? new Color(0.85f, 0.92f, 1f) : new Color(0.2f, 0.45f, 0.3f);
            var back = cold ? Mat(backColor, 0.4f, new Color(0.35f, 0.42f, 0.5f)) : Mat(backColor, 0.3f);
            float length = 10f;
            float topH = cold ? 2.0f : 1.9f;
            Box("ShelfBase", center + new Vector3(0, 0.08f, 0), new Vector3(length, 0.16f, 0.75f), Mat(new Color(0.25f, 0.25f, 0.27f), 0.4f), true, store);
            // l'entrée du magasin est du côté +z : le fond du rayon est côté -z, les produits face à l'entrée
            Box("ShelfBack", center + new Vector3(0, topH / 2f, -0.34f), new Vector3(length, topH, 0.05f), back, true, store);
            Box("ShelfBackRear", center + new Vector3(0, topH / 2f, -0.4f), new Vector3(length, topH, 0.05f), Mat(new Color(0.2f, 0.45f, 0.3f), 0.3f), true, store);
            foreach (float x in new[] { -length / 2f, length / 2f })
            {
                Box("ShelfSide", center + new Vector3(x, topH / 2f, 0), new Vector3(0.05f, topH, 0.75f), metal, true, store);
                // affiche promo en bout de rayon
                Box("EndPromo", center + new Vector3(x + Mathf.Sign(x) * 0.03f, 1.2f, 0), new Vector3(0.01f, 0.8f, 0.55f),
                    Materials.EmissiveTexture(ProceduralTextures.PromoPoster(cold ? new Color(0.15f, 0.4f, 0.85f) : new Color(0.85f, 0.4f, 0.1f), cold ? 15 : 25), 0.6f), false, store);
            }
            var header = Box("ShelfHeader", center + new Vector3(0, topH + 0.15f, -0.1f), new Vector3(length, 0.3f, 0.5f),
                cold ? Mat(new Color(0.15f, 0.45f, 0.85f), 0.4f) : Mat(new Color(0.85f, 0.15f, 0.12f), 0.4f), false, store);
            if (cold)
            {
                Box("LightStrip", center + new Vector3(0, topH - 0.02f, 0.1f), new Vector3(length, 0.02f, 0.05f), Mat(Color.white, 0.5f, new Color(2f, 2.2f, 2.4f)), false, store);
                Box("ColdRail", center + new Vector3(0, 0.55f, 0.36f), new Vector3(length, 0.08f, 0.04f), Materials.Glass(new Color(0.8f, 0.9f, 1f), 0.5f), false, store);
            }
            float[] levels = { 0.16f, 0.75f, 1.35f };
            for (int i = 1; i < levels.Length; i++)
            {
                Box("ShelfBoard", center + new Vector3(0, levels[i] - 0.02f, 0), new Vector3(length, 0.04f, 0.72f), metal, false, store);
                Box("PriceRail", center + new Vector3(0, levels[i] - 0.05f, 0.36f), new Vector3(length, 0.06f, 0.015f), Mat(cold ? new Color(0.2f, 0.4f, 0.8f) : new Color(0.9f, 0.9f, 0.9f), 0.4f), false, store);
            }

            float step = length / Mathf.Max(1, items.Count);
            for (int i = 0; i < items.Count; i++)
            {
                float x = center.x - length / 2f + step * (i + 0.5f);
                for (int level = 0; level < levels.Length; level++)
                {
                    // plusieurs produits par case : 3 de large, 2 de profondeur
                    for (int col = -1; col <= 1; col++)
                        for (int row = 0; row < 2; row++)
                        {
                            bool pick = level == 1 && col == 0 && row == 0;
                            var model = FoodModels.Build(items[i]);
                            model.transform.SetParent(store, false);
                            var size = model.GetComponent<BoxCollider>() != null ? model.GetComponent<BoxCollider>().size : Vector3.one * 0.1f;
                            float sx = Mathf.Min(step / 3.2f, Mathf.Max(size.x, 0.07f) + 0.02f);
                            float sz = Mathf.Max(size.z, 0.07f) + 0.03f;
                            model.transform.localPosition = new Vector3(x + col * sx, levels[level] + 0.005f, center.z + 0.12f - row * sz);
                            model.transform.localRotation = Quaternion.Euler(0, Hash01(i * 31 + level * 7 + col * 3 + row) * 10f - 5f, 0);
                            if (pick) model.AddComponent<ShopItem>().food = items[i];   // celui qu'on prend
                            else Object.Destroy(model.GetComponent<Collider>());          // décor
                        }
                }
                // étiquette de prix lisible (le prix en gros) sous l'article à prendre
                var tag = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Object.Destroy(tag.GetComponent<Collider>());
                tag.transform.SetParent(store, false);
                tag.transform.localPosition = new Vector3(x, levels[1] - 0.05f, center.z + 0.37f);
                tag.transform.localRotation = Quaternion.Euler(0, 180f, 0);
                tag.transform.localScale = new Vector3(0.16f, 0.08f, 1f);
                // petite affiche "PROMO" qui dépasse du rayon (visible seulement les jours de promo)
                var flag = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Object.Destroy(flag.GetComponent<Collider>());
                flag.transform.SetParent(store, false);
                flag.transform.localPosition = new Vector3(x + 0.16f, levels[1] + 0.33f, center.z + 0.4f);
                flag.transform.localRotation = Quaternion.Euler(0, 180f, 0);
                flag.transform.localScale = new Vector3(0.16f, 0.24f, 1f);
                priceTags.Add(new PriceTagView { food = items[i], tag = tag.GetComponent<Renderer>(), flag = flag });
            }
        }

        /// <summary>Étagère murale décorative (épicerie) : boîtes de céréales, paquets, bouteilles d'huile, conserves.</summary>
        void WallShelf(Transform store, Vector3 c, float yaw, float length, int seed)
        {
            var g = new GameObject("WallShelf").transform;
            g.SetParent(store, false);
            g.localPosition = c;
            g.localRotation = Quaternion.Euler(0, yaw, 0);
            var metal = Mat(new Color(0.88f, 0.89f, 0.9f), 0.5f);
            Box("Back", new Vector3(0, 1.1f, -0.25f), new Vector3(length, 2.2f, 0.04f), Mat(new Color(0.95f, 0.93f, 0.88f), 0.3f), true, g);
            Box("Base", new Vector3(0, 0.08f, 0), new Vector3(length, 0.16f, 0.5f), Mat(new Color(0.25f, 0.25f, 0.27f), 0.4f), true, g);
            Color[] palette = { new Color(0.9f, 0.75f, 0.1f), new Color(0.85f, 0.2f, 0.15f), new Color(0.2f, 0.45f, 0.8f), new Color(0.25f, 0.65f, 0.3f),
                                new Color(0.95f, 0.95f, 0.92f), new Color(0.55f, 0.3f, 0.15f), new Color(0.6f, 0.2f, 0.6f) };
            float[] levels = { 0.16f, 0.62f, 1.08f, 1.54f };
            for (int l = 0; l < levels.Length; l++)
            {
                if (l > 0) Box("Board", new Vector3(0, levels[l] - 0.02f, 0), new Vector3(length, 0.03f, 0.48f), metal, false, g);
                float x = -length / 2f + 0.1f;
                int k = 0;
                while (x < length / 2f - 0.2f)
                {
                    int kind = (int)(Hash01(seed * 13 + l * 7 + k / 6) * 4f);   // groupes de 6 produits identiques
                    Color main = palette[(int)(Hash01(seed + l * 5 + k / 6) * palette.Length) % palette.Length];
                    Color acc = palette[(int)(Hash01(seed * 3 + l + k / 6) * palette.Length + 2) % palette.Length];
                    var lab = Materials.Textured(ProceduralTextures.Label(main, acc, (k / 6) % 3), Vector2.one, Color.white, 0.4f);
                    float wdt;
                    switch (kind)
                    {
                        case 0:   // boîte de céréales / biscuits
                            wdt = 0.2f;
                            Box("Box", new Vector3(x + wdt / 2f, levels[l] + 0.15f, 0.02f), new Vector3(0.19f, 0.3f, 0.07f), lab, false, g);
                            break;
                        case 1:   // bouteille d'huile
                            wdt = 0.1f;
                            Cyl("Oil", new Vector3(x + wdt / 2f, levels[l] + 0.13f, 0.05f), 0.04f, 0.26f, Materials.Glass(new Color(0.95f, 0.8f, 0.2f), 0.75f), g, false);
                            Cyl("OilLabel", new Vector3(x + wdt / 2f, levels[l] + 0.1f, 0.05f), 0.042f, 0.08f, lab, g, false);
                            Cyl("OilCap", new Vector3(x + wdt / 2f, levels[l] + 0.29f, 0.05f), 0.018f, 0.04f, Mat(acc, 0.4f), g, false);
                            break;
                        case 2:   // conserves empilées
                            wdt = 0.1f;
                            for (int s = 0; s < 3; s++)
                                Cyl("Can", new Vector3(x + wdt / 2f, levels[l] + 0.05f + s * 0.1f, 0.05f), 0.04f, 0.1f, lab, g, false);
                            break;
                        default:  // paquet (sucre, farine, pâtes)
                            wdt = 0.16f;
                            Box("Pack", new Vector3(x + wdt / 2f, levels[l] + 0.12f, 0.03f), new Vector3(0.14f, 0.24f, 0.09f), lab, false, g);
                            break;
                    }
                    x += wdt + 0.01f;
                    k++;
                }
            }
        }

        void FruitStand(Transform store, Vector3 c)
        {
            var wood = Mat(new Color(0.65f, 0.45f, 0.25f), 0.2f);
            Box("StandLegs", c + new Vector3(0, 0.35f, 0), new Vector3(3.4f, 0.7f, 1f), Mat(new Color(0.3f, 0.3f, 0.32f), 0.4f), true, store);
            var fruits = new[]
            {
                (new Color(0.8f, 0.1f, 0.1f), 0.075f),   // pommes
                (new Color(1f, 0.55f, 0.05f), 0.08f),    // oranges
                (new Color(0.9f, 0.15f, 0.08f), 0.065f), // tomates
                (new Color(0.95f, 0.85f, 0.2f), 0.06f),  // citrons
                (new Color(0.35f, 0.65f, 0.2f), 0.07f),  // poivrons
                (new Color(0.5f, 0.2f, 0.4f), 0.07f),    // aubergines / oignons rouges
            };
            for (int i = 0; i < fruits.Length; i++)
            {
                int col = i % 3, row = i / 3;
                var p = c + new Vector3(-1.1f + col * 1.1f, 0.78f, -0.23f + row * 0.46f);
                // cagette en bois inclinée vers le client
                var crate = new GameObject("Crate").transform;
                crate.SetParent(store, false);
                crate.localPosition = p;
                crate.localRotation = Quaternion.Euler(-10f, 0, 0);
                Box("CrateBottom", new Vector3(0, 0, 0), new Vector3(1f, 0.03f, 0.42f), wood, false, crate);
                Box("CrateSide", new Vector3(0, 0.07f, 0.2f), new Vector3(1f, 0.14f, 0.02f), wood, false, crate);
                Box("CrateSide", new Vector3(0, 0.07f, -0.2f), new Vector3(1f, 0.14f, 0.02f), wood, false, crate);
                Box("CrateEnd", new Vector3(0.49f, 0.07f, 0), new Vector3(0.02f, 0.14f, 0.42f), wood, false, crate);
                Box("CrateEnd", new Vector3(-0.49f, 0.07f, 0), new Vector3(0.02f, 0.14f, 0.42f), wood, false, crate);
                var m = Mat(fruits[i].Item1, 0.55f);
                float r = fruits[i].Item2;
                int n = 0;
                for (float fx = -0.42f; fx < 0.43f; fx += r * 1.9f)
                    for (float fz = -0.15f; fz < 0.16f; fz += r * 1.9f)
                    {
                        float jitter = Hash01(i * 97 + n++) * 0.02f;
                        var f = Sphere("Fruit", new Vector3(fx + jitter, 0.015f + r * 0.9f + jitter, fz), Vector3.one * r * 2f, m, crate);
                        f.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    }
                // petite ardoise avec le prix
                Box("Chalk", new Vector3(0, 0.2f, -0.24f), new Vector3(0.22f, 0.14f, 0.01f), Mat(new Color(0.1f, 0.1f, 0.1f), 0.2f), false, crate);
            }
        }

        void Basket3D(Transform store, Vector3 p)
        {
            var red = Mat(new Color(0.8f, 0.12f, 0.1f), 0.4f);
            Box("BasketBottom", p, new Vector3(0.45f, 0.02f, 0.32f), red, false, store);
            Box("BasketSide", p + new Vector3(0, 0.06f, 0.16f), new Vector3(0.48f, 0.12f, 0.015f), red, false, store);
            Box("BasketSide", p + new Vector3(0, 0.06f, -0.16f), new Vector3(0.48f, 0.12f, 0.015f), red, false, store);
            Box("BasketEnd", p + new Vector3(0.24f, 0.06f, 0), new Vector3(0.015f, 0.12f, 0.32f), red, false, store);
            Box("BasketEnd", p + new Vector3(-0.24f, 0.06f, 0), new Vector3(0.015f, 0.12f, 0.32f), red, false, store);
        }

        // ---------- Briques ----------

        static Material Mat(Color c, float smooth, Color? emission = null) => Materials.Lit(c, smooth, emission);

        /// <summary>Façade d'immeuble : mur coloré avec des fenêtres (texture répétée).</summary>
        static Material FacadeMaterial(Color wall)
        {
            const int n = 64;
            var t = new Texture2D(n, n) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
            var glass = new Color(0.22f, 0.3f, 0.42f);
            var frame = wall * 0.75f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    bool win = x > 14 && x < 50 && y > 18 && y < 54;
                    bool edge = win && (x < 17 || x > 47 || y < 21 || y > 51);
                    var c = win ? (edge ? frame : glass) : wall;
                    if (!win && y < 6) c = wall * 0.9f;   // petite corniche
                    t.SetPixel(x, y, c);
                }
            t.Apply();
            // une fenêtre tous les 3 m
            return Materials.Textured(t, new Vector2(80f / 3f, 4f), Color.white, 0.25f);
        }

        GameObject Box(string name, Vector3 pos, Vector3 size, Material m, bool collider = true, Transform parent = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            if (!collider) Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent != null ? parent : root, false);
            go.transform.localPosition = pos;   // coordonnées locales du parent (quartier, magasin ou voiture)
            go.transform.localScale = size;
            if (m != null) go.GetComponent<Renderer>().sharedMaterial = m;
            return go;
        }

        GameObject Sphere(string name, Vector3 pos, Vector3 size, Material m, Transform parent = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent != null ? parent : root, false);
            go.transform.localPosition = pos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go;
        }

        GameObject Cyl(string name, Vector3 pos, float radius, float height, Material m, Transform parent = null, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            if (!collider) Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent != null ? parent : root, false);
            go.transform.localPosition = pos;
            go.transform.localScale = new Vector3(radius * 2f, height / 2f, radius * 2f);
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go;
        }

        void Wall(Vector3 pos, Vector3 size)
        {
            var go = new GameObject("InvisibleWall");
            go.transform.SetParent(root, false);
            go.transform.localPosition = pos;
            go.AddComponent<BoxCollider>().size = size;
        }

        void AddLight(string name, Vector3 pos, Color color, float intensity, float range, List<Light> list, Transform parent = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent != null ? parent : root, false);
            go.transform.localPosition = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.shadows = LightShadows.None;
            list.Add(l);
        }
    }

    // =====================================================================
    //  OBJETS AVEC LESQUELS ON INTERAGIT DEHORS
    // =====================================================================

    /// <summary>La porte de l'immeuble, dans la rue : [E] = rentrer chez soi.</summary>
    public class BuildingEntrance : Interactable
    {
        public override string Prompt => Loc.Raw("Rentrer chez toi");
        public override void Interact(PlayerInteraction player) => OutsideWorld.Instance?.GoHomeByFrontDoor();
    }

    /// <summary>La porte d'entrée du logement : [E] = sortir dans la rue.</summary>
    public class HomeExitDoor : Interactable
    {
        public static HomeExitDoor Current { get; private set; }

        /// <summary>Où le joueur réapparaît en rentrant (juste derrière la porte, côté intérieur).</summary>
        public Vector3 InsidePosition => transform.position + transform.parent.forward * 0.9f + Vector3.up * 0.05f - Vector3.up * transform.position.y;
        public float InsideYaw => Quaternion.LookRotation(transform.parent.forward).eulerAngles.y;

        void OnEnable() => Current = this;

        void OnDestroy()
        {
            if (Current == this) Current = null;
        }

        public override string Prompt => Loc.Raw("Sortir dans la rue (supermarché)");
        public override void Interact(PlayerInteraction player) => OutsideWorld.Instance?.GoOutside();
    }

    /// <summary>Un produit en rayon : [E] = le mettre dans le panier.</summary>
    public class ShopItem : Interactable
    {
        public FoodItem food;

        public override string Prompt
        {
            get
            {
                if (!OutsideWorld.StoreOpen) return Loc.Raw("Fermé (ouvert de 8:00 à 21:00)");
                var deal = Deals.For(food);
                if (deal == null) return Loc.R("Choisir : {0} ({1} DH)", Loc.Raw(food.shortName), food.price);
                if (deal.threeForTwo) return Loc.R("Choisir : {0} ({1} DH) - PROMO 3 pour 2", Loc.Raw(food.shortName), food.price);
                return Loc.R("Choisir : {0} - PROMO {1} DH au lieu de {2} DH", Loc.Raw(food.shortName), Deals.UnitPrice(food), food.price);
            }
        }

        public override void Interact(PlayerInteraction player)
        {
            if (!OutsideWorld.StoreOpen)
            {
                player.ShowMessage("Le supermarché est fermé (ouvert de 8:00 à 21:00).");
                return;
            }
            if (Time.unscaledTime - ShopPicker.LastClosed < 0.4f) return;
            ShopPicker.Instance?.Open(food);   // choisir la quantité
        }
    }

    /// <summary>La caisse : [E] = payer le panier.</summary>
    public class CheckoutCounter : Interactable
    {
        public override string Prompt
        {
            get
            {
                var b = Basket.Instance;
                if (b == null || b.Unpaid.Count == 0) return Loc.Raw("Caisse (ton panier est vide)");
                return Loc.R("Payer {0} article(s) : {1} DH", b.Unpaid.Count, b.UnpaidTotal);
            }
        }

        public override void Interact(PlayerInteraction player)
        {
            var b = Basket.Instance;
            var world = OutsideWorld.Instance;
            if (b == null || world == null || world.state == null) return;
            if (!OutsideWorld.StoreOpen)
            {
                player.ShowMessage("Le supermarché est fermé (ouvert de 8:00 à 21:00).");
                return;
            }
            int count = b.Unpaid.Count, paidBefore = b.Paid.Count;
            player.ShowMessage(b.Checkout(world.state), 6f);
            int paid = b.Paid.Count - paidBefore;
            if (count > 0) Sfx.Play("success", 0.5f);
            if (paid > 0) world.cashier?.Scan(paid);
        }
    }
}
