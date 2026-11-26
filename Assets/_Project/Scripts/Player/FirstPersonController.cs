using UnityEngine;
using UnityEngine.InputSystem;

namespace PatchRoom.Player
{
    /// <summary>
    /// Déplacement FPS simple : ZQSD/WASD (touches physiques, marche en AZERTY et QWERTY)
    /// + souris pour regarder. Maj = courir, Espace = sauter (ça fatigue : voir Exertion).
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        public Transform cameraPivot;
        public float moveSpeed = 3.5f;
        public float mouseSensitivity = 0.12f;
        public float gravity = -15f;
        public float sprintMultiplier = 1.8f;
        public float jumpHeight = 0.9f;

        /// <summary>Réglé par PlayerInteraction : assez d'énergie, sac pas trop lourd...</summary>
        public bool CanSprint { get; set; } = true;
        public bool CanJump { get; set; } = true;

        public bool IsSprinting { get; private set; }
        public bool IsMoving { get; private set; }

        /// <summary>Effort accumulé (secondes de course + sauts). PlayerInteraction le "consomme" en énergie.</summary>
        float exertion;
        public float TakeExertion() { float e = exertion; exertion = 0f; return e; }

        /// <summary>Le joueur a essayé de courir / sauter sans pouvoir (pour afficher un message).</summary>
        public event System.Action<string> Refused;

        float bobPhase;
        float baseFov = -1f;
        Camera cam;
        Vector3 pivotBase;
        bool pivotCaptured;

        public bool InputEnabled { get; set; } = true;

        /// <summary>1 = vitesse normale, 0.5 = fatigué (réglé par les besoins).</summary>
        public float SpeedMultiplier { get; set; } = 1f;

        CharacterController controller;
        float pitch;
        float verticalVelocity;
        int framesSinceStart;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        void Update()
        {
            if (!InputEnabled) return;

            // Hauteur normale des yeux : lue la 1re fois ici (dans Awake, la caméra n'est pas encore placée à 1,65 m)
            if (!pivotCaptured && cameraPivot != null)
            {
                pivotBase = cameraPivot.localPosition;
                pivotCaptured = true;
            }

            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            if (keyboard == null || mouse == null) return;

            // Regarder
            // Ignore les gros sauts de souris (verrouillage du curseur, clic dans l'éditeur)
            Vector2 rawDelta = mouse.delta.ReadValue();
            framesSinceStart++;
            bool ignore = framesSinceStart < 60 || rawDelta.sqrMagnitude > 150f * 150f;
            Vector2 look = ignore ? Vector2.zero : rawDelta * mouseSensitivity;
            transform.Rotate(0f, look.x, 0f);
            pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);

            // Se déplacer (wKey = touche physique Z sur un clavier AZERTY)
            Vector2 input = Vector2.zero;
            if (keyboard.wKey.isPressed) input.y += 1f;
            if (keyboard.sKey.isPressed) input.y -= 1f;
            if (keyboard.aKey.isPressed) input.x -= 1f;
            if (keyboard.dKey.isPressed) input.x += 1f;

            Vector3 move = transform.right * input.x + transform.forward * input.y;
            if (move.sqrMagnitude > 1f) move.Normalize();
            IsMoving = move.sqrMagnitude > 0.01f;

            // Courir (Maj) : seulement en avançant, et si on n'est pas épuisé ou trop chargé
            bool wantSprint = keyboard.leftShiftKey.isPressed && input.y > 0f;
            if (wantSprint && !CanSprint && keyboard.leftShiftKey.wasPressedThisFrame) Refused?.Invoke("sprint");
            IsSprinting = wantSprint && CanSprint && IsMoving;
            float speed = moveSpeed * SpeedMultiplier * (IsSprinting ? sprintMultiplier : 1f);
            if (IsSprinting) exertion += Time.deltaTime;

            // Gravité et saut (Espace)
            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            if (keyboard.spaceKey.wasPressedThisFrame && controller.isGrounded)
            {
                if (CanJump)
                {
                    verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                    exertion += 1.5f;   // un saut ~ 1,5 s de course
                    Core.Sfx.Play("jump", 0.35f);
                }
                else Refused?.Invoke("jump");
            }
            verticalVelocity += gravity * Time.deltaTime;

            controller.Move((move * speed + Vector3.up * verticalVelocity) * Time.deltaTime);

            // Balancement de la tête en marchant (plus fort en courant) + champ de vision élargi en courant
            if (cameraPivot != null)
            {
                bool grounded = controller.isGrounded;
                float freq = IsSprinting ? 13f : 8.5f, amp = IsSprinting ? 0.045f : 0.022f;
                float prev = bobPhase;
                if (IsMoving && grounded) bobPhase += Time.deltaTime * freq * Mathf.Max(0.5f, SpeedMultiplier);
                else bobPhase = Mathf.Lerp(bobPhase, Mathf.Round(bobPhase / Mathf.PI) * Mathf.PI, Time.deltaTime * 6f);
                cameraPivot.localPosition = pivotBase + new Vector3(Mathf.Cos(bobPhase * 0.5f) * amp * 0.6f, -Mathf.Abs(Mathf.Sin(bobPhase)) * amp, 0f);
                // un bruit de pas à chaque fois que le pied touche le sol
                if (IsMoving && grounded && Mathf.Floor(prev / Mathf.PI) != Mathf.Floor(bobPhase / Mathf.PI))
                    Core.Sfx.Play("step", IsSprinting ? 0.22f : 0.12f);

                if (cam == null) cam = cameraPivot.GetComponentInChildren<Camera>();
                if (cam != null)
                {
                    if (baseFov < 0f) baseFov = cam.fieldOfView;
                    float target = baseFov + (IsSprinting ? 7f : 0f);
                    cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, target, Time.deltaTime * 6f);
                }
            }
        }
    }
}
