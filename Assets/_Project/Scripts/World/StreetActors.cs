using System.Collections.Generic;
using UnityEngine;
using PatchRoom.Core;
using PatchRoom.Interaction;

namespace PatchRoom.World
{
    /// <summary>
    /// Un personnage de la rue ou du magasin : il cligne des yeux, tourne la tête vers le joueur
    /// quand il est proche, et (pour la caissière) passe les articles au scanner avec un bip.
    /// </summary>
    public class Npc : MonoBehaviour
    {
        [System.NonSerialized] public OutsideWorld world;
        public Transform head, armL, armR;
        public Transform[] eyes;
        public float armRest;
        public bool sitting, isCashier;

        float headYaw, headPitch, nextBlink, blinkUntil, idleTimer, idleYaw;
        int toScan;
        float scanTimer;

        void Start()
        {
            nextBlink = Time.time + Random.Range(1f, 4f);
            idleTimer = Random.Range(2f, 6f);
        }

        /// <summary>La caissière scanne n articles (un bip par article).</summary>
        public void Scan(int n)
        {
            toScan = Mathf.Clamp(n, 1, 20);
            scanTimer = 0.2f;
        }

        void Update()
        {
            if (world == null || !world.IsOutside || head == null) return;
            float dt = Time.deltaTime;

            // Regarder le joueur s'il est proche, sinon regarder un peu autour de soi
            float targetYaw = idleYaw, targetPitch = 0f;
            var player = world.player != null ? world.player.transform : null;
            if (player != null)
            {
                Vector3 eye = player.position + Vector3.up * 1.6f;
                Vector3 local = transform.InverseTransformPoint(eye) - head.localPosition;
                float dist = local.magnitude;
                if (dist < 5.5f)
                {
                    float yaw = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
                    if (Mathf.Abs(yaw) < 100f)
                    {
                        targetYaw = Mathf.Clamp(yaw, -70f, 70f);
                        targetPitch = Mathf.Clamp(-Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg, -25f, 25f);
                    }
                }
            }
            idleTimer -= dt;
            if (idleTimer <= 0f) { idleTimer = Random.Range(3f, 8f); idleYaw = Random.Range(-35f, 35f); }
            headYaw = Mathf.Lerp(headYaw, targetYaw, dt * 3f);
            headPitch = Mathf.Lerp(headPitch, targetPitch, dt * 3f);
            head.localRotation = Quaternion.Euler(headPitch, headYaw, 0f);

            // Clignement des yeux
            if (Time.time > nextBlink) { blinkUntil = Time.time + 0.12f; nextBlink = Time.time + Random.Range(2.5f, 5.5f); }
            float eyeY = Time.time < blinkUntil ? 0.15f : 1f;
            if (eyes != null) foreach (var e in eyes) { var sc = e.localScale; e.localScale = new Vector3(sc.x, 0.024f * eyeY, sc.z); }

            // Bras
            if (isCashier)
            {
                float pitchR = -25f, yawR = 0f, pitchL = -25f;
                if (toScan > 0)
                {
                    scanTimer -= dt;
                    float phase = Mathf.Clamp01(1f - scanTimer / 0.55f);
                    pitchR = -55f + Mathf.Sin(phase * Mathf.PI) * 15f;
                    yawR = Mathf.Lerp(30f, -25f, phase);   // prend sur le tapis, passe devant le scanner
                    pitchL = -40f;
                    if (scanTimer <= 0f)
                    {
                        Sfx.Play("beep", 0.35f);
                        toScan--;
                        scanTimer = 0.55f;
                    }
                }
                Rotate(armR, Quaternion.Euler(pitchR, yawR, 0f), dt);
                Rotate(armL, Quaternion.Euler(pitchL, 0f, 0f), dt);
            }
            else
            {
                // petit balancement (respiration) ; assis : de temps en temps il boit son thé
                float breathe = Mathf.Sin(Time.time * 1.4f + transform.position.x) * 2f;
                float drink = sitting && Mathf.Repeat(Time.time + transform.position.x * 3f, 9f) < 1.6f ? -55f : 0f;
                Rotate(armR, Quaternion.Euler(armRest + breathe + drink, 0f, sitting ? 0f : 4f), dt);
                Rotate(armL, Quaternion.Euler(armRest - breathe, 0f, sitting ? 0f : -4f), dt);
            }
        }

        static void Rotate(Transform t, Quaternion target, float dt)
        {
            if (t != null) t.localRotation = Quaternion.Slerp(t.localRotation, target, dt * 8f);
        }
    }

    /// <summary>
    /// Une voiture qui roule dans la rue : elle s'arrête au feu rouge, freine devant un piéton
    /// (et klaxonne si on traverse hors du passage piéton), garde ses distances avec la voiture de devant.
    /// </summary>
    public class TrafficCar : MonoBehaviour
    {
        static readonly List<TrafficCar> all = new List<TrafficCar>();

        [System.NonSerialized] public OutsideWorld world;
        public int dir = 1;
        public float cruise = 7f;
        float speed, waited;
        bool honked;

        void OnEnable() => all.Add(this);
        void OnDisable() => all.Remove(this);

        void Start() => speed = cruise;

        void Update()
        {
            if (world == null) return;
            float dt = Time.deltaTime;
            var p = transform.localPosition;
            bool stop = world.MustStop(p, dir, out bool honk);

            // pas trop près de la voiture de devant (même voie)
            foreach (var other in all)
            {
                if (other == this || other.dir != dir) continue;
                float ahead = (other.transform.localPosition.x - p.x) * dir;
                if (ahead > 0f && ahead < 7f) { stop = true; break; }
            }

            speed = Mathf.MoveTowards(speed, stop ? 0f : cruise, (stop ? 10f : 3f) * dt);
            p.x += dir * speed * dt;
            if (p.x * dir > 78f) p.x = -78f * dir;   // tout au bout de la rue (dans la brume), elle repart de l'autre côté
            transform.localPosition = p;

            if (speed < 0.1f)
            {
                waited += dt;
                if (honk && !honked && waited > 1.2f && world.IsOutside)
                {
                    Sfx.Play("horn", 0.35f);
                    honked = true;
                }
            }
            else { waited = 0f; honked = false; }
        }
    }

    /// <summary>
    /// Les portes automatiques du supermarché : elles s'ouvrent quand on s'approche,
    /// seulement si le magasin est ouvert (ou si on est encore dedans à la fermeture).
    /// </summary>
    public class SlidingDoors : MonoBehaviour
    {
        [System.NonSerialized] public OutsideWorld world;
        public Transform left, right;
        float open;
        bool wantedOpen;

        void Update()
        {
            if (world == null || world.player == null || left == null) return;
            Vector3 pp = world.player.transform.position;
            Vector3 flat = pp - transform.position; flat.y = 0f;
            bool near = world.IsOutside && flat.magnitude < 3.2f;
            bool allowed = OutsideWorld.StoreOpen || OutsideWorld.InStore(pp);
            bool want = near && allowed;
            if (want && !wantedOpen && open < 0.2f) Sfx.Play("slide", 0.4f);
            wantedOpen = want;
            open = Mathf.MoveTowards(open, want ? 1f : 0f, Time.deltaTime * 1.8f);
            float e = open * open * (3f - 2f * open);   // démarrage et arrêt en douceur
            left.localPosition = new Vector3(-0.75f - e * 1.45f, 1.15f, 0f);
            right.localPosition = new Vector3(0.75f + e * 1.45f, 1.15f, 0f);
        }
    }

    /// <summary>Viser la porte du magasin affiche les horaires.</summary>
    public class StoreDoor : Interactable
    {
        public override string Prompt => OutsideWorld.StoreOpen
            ? Loc.Raw("Supermarché : ouvert jusqu'à 21:00")
            : Loc.Raw("Fermé : le supermarché ouvre à 8:00");

        public override void Interact(PlayerInteraction player) =>
            player.ShowMessage(OutsideWorld.StoreOpen ? "Approche-toi : la porte s'ouvre toute seule." : "Le supermarché est fermé (ouvert de 09:00 à 22:00).", 3f);
    }
}
