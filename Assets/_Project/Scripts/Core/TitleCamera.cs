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
        System.Action restoreStreet;
        Camera playerCamera;
        bool playerCameraWasEnabled;

        public static void FrameMarket(Camera view)
        {
            view.fieldOfView = 61f;
            view.transform.position = World.OutsideWorld.Origin + new Vector3(8.4f, 1.85f, -5.4f);
            view.transform.LookAt(World.OutsideWorld.Origin + new Vector3(25.2f, 3.4f, -13.5f));
        }

        public static TitleCamera Begin()
        {
            var street = World.OutsideWorld.Instance;
            if (street && street.cam)
            {
                var rig = new GameObject("Marché Médina - title").AddComponent<TitleCamera>();
                rig.cam = rig.gameObject.AddComponent<Camera>();
                rig.cam.depth = 50;
                rig.cam.nearClipPlane = .08f;
                Visuals.SetupCamera(rig.cam);
                FrameMarket(rig.cam);
                rig.restoreStreet = street.ShowStreetTitle(rig.cam);
                rig.playerCamera = street.cam;
                rig.playerCameraWasEnabled = rig.playerCamera.enabled;
                rig.playerCamera.enabled = false;
                return rig;
            }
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
            t.cam.fieldOfView = 55f;
            t.cam.nearClipPlane = 0.05f;
            Visuals.SetupCamera(t.cam);
            t.Place();
            return t;
        }

        public void End()
        {
            cam.enabled = false;
            restoreStreet?.Invoke();
            restoreStreet = null;
            if (playerCamera) playerCamera.enabled = playerCameraWasEnabled;
            Destroy(gameObject);
        }

        void LateUpdate() => Place();

        void Place()
        {
            if (desk == null) return;
            float t = Time.unscaledTime;
            float swing = Mathf.Sin(t * 0.11f) * 9f;
            Vector3 dir = Quaternion.Euler(0f, swing, 0f) * front;
            Vector3 right = Vector3.Cross(Vector3.up, -front);
            float aspect = Mathf.Max(0.6f, cam.aspect);
            Vector3 target = desk.position + Vector3.up * 1.33f - front * 0.1f - right * Mathf.Clamp(aspect * 0.36f, 0.32f, 0.75f);
            Vector3 pos = desk.position + dir * 2.08f + right * 0.35f + Vector3.up * 1.68f;
            transform.position = pos;
            transform.rotation = Quaternion.LookRotation(target - pos, Vector3.up);
        }
    }
}
