using UnityEngine;
using PatchRoom.Computer;

namespace PatchRoom.Core
{
    /// <summary>
    /// Caméra de l'écran titre : elle se balance lentement devant le bureau (écrans, LED, enseigne lumineuse),
    /// comme dans un film. Elle s'arrête dès qu'on clique sur "Jouer" / "Continuer".
    /// </summary>
    public class TitleCamera : MonoBehaviour
    {
        Camera cam;
        Transform desk;
        Vector3 front;

        public static TitleCamera Begin()
        {
            var computer = ComputerTerminal.Current;
            if (computer == null || computer.viewPoint == null) return null;
            var go = new GameObject("TitleCamera");
            var t = go.AddComponent<TitleCamera>();
            t.desk = computer.transform;
            var f = computer.viewPoint.position - t.desk.position;
            f.y = 0f;
            t.front = f.sqrMagnitude > 0.001f ? f.normalized : -t.desk.forward;
            t.cam = go.AddComponent<Camera>();
            t.cam.depth = 50;            // passe devant la caméra du joueur
            t.cam.fieldOfView = 52f;
            t.cam.nearClipPlane = 0.05f;
            Visuals.SetupCamera(t.cam);
            t.Place();
            return t;
        }

        public void End() => Destroy(gameObject);

        void LateUpdate() => Place();

        void Place()
        {
            if (desk == null) return;
            float t = Time.unscaledTime;
            float swing = Mathf.Sin(t * 0.11f) * 24f;                 // va-et-vient gauche / droite
            Vector3 dir = Quaternion.Euler(0f, swing, 0f) * front;
            Vector3 target = desk.position + Vector3.up * (1.3f + Mathf.Sin(t * 0.07f) * 0.08f) - front * 0.1f;
            Vector3 pos = desk.position + dir * (1.75f + Mathf.Sin(t * 0.05f) * 0.15f) + Vector3.up * 1.75f;   // au-dessus du dossier de la chaise
            transform.position = pos;
            transform.rotation = Quaternion.LookRotation(target - pos, Vector3.up);
        }
    }
}
