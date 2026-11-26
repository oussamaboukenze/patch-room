using UnityEngine;

namespace PatchRoom.Interaction
{
    /// <summary>
    /// Tout objet avec lequel le joueur peut interagir avec [E].
    /// Le texte Prompt s'affiche quand le joueur le vise.
    /// </summary>
    public abstract class Interactable : MonoBehaviour
    {
        public abstract string Prompt { get; }
        public abstract void Interact(PlayerInteraction player);
    }
}
