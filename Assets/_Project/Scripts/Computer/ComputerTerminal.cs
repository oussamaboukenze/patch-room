using UnityEngine;

namespace PatchRoom.Computer
{
    /// <summary>
    /// Marque un objet 3D comme "PC utilisable".
    /// viewPoint = où la caméra se place quand le joueur s'assoit devant l'écran.
    /// Le PC peut être allumé ou éteint : éteint, l'écran est noir et il ne consomme rien.
    /// </summary>
    public class ComputerTerminal : MonoBehaviour
    {
        /// <summary>Le PC du logement actuel (pour la sauvegarde et le compteur électrique).</summary>
        public static ComputerTerminal Current { get; private set; }

        public Transform viewPoint;
        public Renderer screen;
        public Light[] glows = new Light[0];      // lueur de l'écran, bande LED
        public Renderer[] ledRenderers = new Renderer[0];
        public Material screenOn, screenOff, ledOn, ledOff;
        public float watts = 200f;                // PC + écran

        // Autres écrans / lumières du setup qui s'allument avec le PC (écran des logs, barre lumineuse)
        public Renderer[] extraScreens = new Renderer[0];
        public Material[] extraOn = new Material[0];
        public Material extraOff;

        public bool Powered { get; private set; }
        float bootUntil;

        /// <summary>Vrai quand le PC a fini de démarrer (quelques secondes après l'allumage).</summary>
        public bool Ready => Powered && Time.time >= bootUntil;
        public float CurrentWatts => Powered ? watts : 0f;

        void OnEnable() => Current = this;

        void OnDestroy()
        {
            if (Current == this) Current = null;
        }

        public void SetPower(bool on, bool instant = false)
        {
            Powered = on;
            bootUntil = on && !instant ? Time.time + 3f : 0f;
            if (screen != null && screenOn != null && screenOff != null) screen.sharedMaterial = on ? screenOn : screenOff;
            foreach (var l in glows) if (l != null) l.enabled = on;
            foreach (var r in ledRenderers)
                if (r != null && ledOn != null && ledOff != null) r.sharedMaterial = on ? ledOn : ledOff;
            for (int i = 0; i < extraScreens.Length; i++)
                if (extraScreens[i] != null && i < extraOn.Length && extraOff != null)
                    extraScreens[i].sharedMaterial = on ? extraOn[i] : extraOff;
        }
    }
}
