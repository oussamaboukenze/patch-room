using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PatchRoom.Core
{
    /// <summary>
    /// Réglages visuels créés au lancement : post-processing (couleurs "cinéma", bloom, vignette),
    /// anti-aliasing de la caméra et sonde de reflets pour les surfaces brillantes.
    /// </summary>
    public static class Visuals
    {
        /// <summary>Active le post-processing et l'anti-aliasing sur la caméra du joueur.</summary>
        public static void SetupCamera(Camera camera)
        {
            camera.allowHDR = true;
            var data = camera.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality = AntialiasingQuality.High;
            data.renderShadows = true;
            data.volumeLayerMask |= 1 << 2;
        }

        /// <summary>Volume global : c'est ici qu'on règle "l'ambiance" de l'image.</summary>
        public static void CreatePostProcessing(Transform parent)
        {
            var go = new GameObject("PostFX");
            go.transform.SetParent(parent, false);
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 10; // passe devant le volume de la scène d'exemple

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "PatchRoomProfile";
            volume.sharedProfile = profile;

            // ACES : rendu type film, les lumières fortes ne "brûlent" plus en blanc plat
            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);

            var color = profile.Add<ColorAdjustments>(true);
            color.postExposure.Override(0.9f);
            color.contrast.Override(12f);
            color.saturation.Override(8f);

            var white = profile.Add<WhiteBalance>(true);
            white.temperature.Override(6f); // légèrement chaud : ambiance appartement le soir

            // Bloom : les écrans, LED et lampes "brillent"
            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1.0f);
            bloom.intensity.Override(0.7f);
            bloom.scatter.Override(0.65f);

            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.24f);
            vignette.smoothness.Override(0.45f);

            var grain = profile.Add<FilmGrain>(true);
            grain.type.Override(FilmGrainLookup.Thin1);
            grain.intensity.Override(0.12f);
        }

        /// <summary>Sonde de reflets : le carrelage, le métal et les vitres reflètent la pièce.</summary>
        public static void CreateReflectionProbe(Transform parent, Vector3 center, Vector3 size)
        {
            var go = new GameObject("ReflectionProbe");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = center;
            var probe = go.AddComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
            probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.NoTimeSlicing;
            probe.size = size;
            probe.boxProjection = true;
            probe.resolution = 256;
            probe.hdr = true;
            probe.intensity = 0.8f;
            probe.RenderProbe();
        }

        public static void CreateStreetGrade(Transform street)
        {
            var go = new GameObject("Marché Médina daylight grade");
            go.transform.SetParent(street, false);
            go.transform.localPosition = new Vector3(0f, 7f, -10f);
            go.layer = 2;
            var bounds = go.AddComponent<BoxCollider>();
            bounds.isTrigger = true;
            bounds.size = new Vector3(210f, 50f, 74f);
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = false;
            volume.priority = 20f;
            volume.blendDistance = 2f;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            volume.sharedProfile = profile;
            var color = profile.Add<ColorAdjustments>();
            color.postExposure.Override(0.12f);
            color.contrast.Override(7f);
            color.saturation.Override(3f);
            profile.Add<WhiteBalance>().temperature.Override(3f);
            var bloom = profile.Add<Bloom>();
            bloom.threshold.Override(1.25f);
            bloom.intensity.Override(.16f);
            profile.Add<Vignette>().intensity.Override(.09f);
            profile.Add<FilmGrain>().intensity.Override(0f);
        }
    }
}
