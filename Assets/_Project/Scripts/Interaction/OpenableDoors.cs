using UnityEngine;

namespace PatchRoom.Interaction
{
    /// <summary>
    /// Une ou plusieurs portes (armoire, frigo) qui s'ouvrent ensemble avec [E].
    /// Chaque porte tourne autour de sa charnière (pivot).
    /// </summary>
    public class OpenableDoors : Interactable
    {
        public string objectName = "l'armoire";
        public Transform[] pivots;
        public float[] openAngles;     // en degrés, un par porte
        public float speed = 6f;

        bool isOpen;

        public bool IsOpen => isOpen;
        public override string Prompt => Core.Loc.Raw(isOpen ? "Fermer " : "Ouvrir ") + Core.Loc.Raw(objectName);

        public override void Interact(PlayerInteraction player)
        {
            isOpen = !isOpen;
        }

        public void SetOpen(bool open) => isOpen = open;

        void Update()
        {
            for (int i = 0; i < pivots.Length; i++)
            {
                var target = Quaternion.Euler(0f, isOpen ? openAngles[i] : 0f, 0f);
                pivots[i].localRotation = Quaternion.Slerp(pivots[i].localRotation, target, speed * Time.deltaTime);
            }
        }
    }
}
