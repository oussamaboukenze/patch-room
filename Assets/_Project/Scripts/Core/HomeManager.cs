using System;
using System.Collections.Generic;
using UnityEngine;
using PatchRoom.Interaction;
using PatchRoom.Life;
using PatchRoom.Player;

namespace PatchRoom.Core
{
    /// <summary>
    /// Le logement du joueur : construit la chambre / le studio / l'appartement,
    /// et gère le déménagement (il a lieu le matin, après une nuit de sommeil).
    /// </summary>
    public class HomeManager : MonoBehaviour
    {
        public HomeTier Tier { get; private set; }
        public StudioRefs Refs { get; private set; }

        /// <summary>Logement signé dans l'app Immo, on y emménage demain matin (-1 = aucun).</summary>
        public int PendingTier { get; set; } = -1;

        [NonSerialized] public FirstPersonController player;
        [NonSerialized] public DeliveryService delivery;

        /// <summary>Le logement vient d'être (re)construit : les autres systèmes mettent à jour leurs références.</summary>
        public event Action<StudioRefs> Rebuilt;

        Transform homeRoot;
        AudioSource fan;

        public HomeInfo Info => RoomBuilder.Info(Tier);

        public StudioRefs Build(HomeTier tier, bool stockFridge)
        {
            if (homeRoot != null)
            {
                homeRoot.gameObject.SetActive(false);   // disparaît tout de suite (Destroy n'agit qu'en fin d'image)
                Destroy(homeRoot.gameObject);
            }
            homeRoot = new GameObject("Home").transform;
            homeRoot.SetParent(transform, false);

            Tier = tier;
            Refs = RoomBuilder.Build(homeRoot, tier, stockFridge);

            if (Refs.serverRack != null) fan = Sfx.Loop3D("fan", Refs.serverRack, new Vector3(0, 0.8f, 0), 0.35f, 6f);
            Rebuilt?.Invoke(Refs);
            return Refs;
        }

        /// <summary>Déménage maintenant : les courses et les outils achetés suivent le joueur.</summary>
        public void MoveTo(HomeTier tier)
        {
            var fridgeItems = Refs.fridge.Snapshot();
            var wardrobeItems = Refs.wardrobe.Snapshot();
            // Les cartons de courses posés devant la porte suivent aussi (directement dans le frigo)
            foreach (var box in FindObjectsByType<DeliveryBox>())
                if (box.items != null)
                    foreach (var f in box.items) fridgeItems.Add("food:" + f.id);

            Build(tier, stockFridge: false);
            Refs.fridge.Restore(fridgeItems);
            Refs.wardrobe.Restore(wardrobeItems);
            TeleportPlayerToSpawn();
        }

        public void TeleportPlayerToSpawn()
        {
            if (player == null) return;
            var controller = player.GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;
            player.transform.SetPositionAndRotation(Refs.spawnPosition, Quaternion.Euler(0, Refs.spawnYaw, 0));
            if (controller != null) controller.enabled = true;
        }
    }
}
