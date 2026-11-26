using System.Collections.Generic;
using UnityEngine;

namespace PatchRoom.Core
{
    /// <summary>
    /// Sons du jeu, fabriqués par le code (aucun fichier audio) : touches du clavier, clics,
    /// notification de mail, sonnette, ventilateur du serveur, douche, succès, erreur.
    /// Utilisation :  Sfx.Play("notify");
    /// </summary>
    public static class Sfx
    {
        const int Rate = 44100;

        public static bool Enabled = true;

        static AudioSource source;
        static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        static readonly List<AudioSource> loops = new List<AudioSource>();
        static System.Random rng = new System.Random(7);

        public static void Play(string name, float volume = 1f)
        {
            if (!Enabled) return;
            var clip = Get(name);
            if (clip == null) return;
            var s = Source();
            s.pitch = name == "key" ? 0.9f + (float)rng.NextDouble() * 0.25f : 1f;
            s.PlayOneShot(clip, volume);
        }

        /// <summary>Son en boucle placé dans le monde 3D (on l'entend plus fort en s'approchant).</summary>
        public static AudioSource Loop3D(string name, Transform parent, Vector3 localPosition, float volume, float maxDistance)
        {
            var go = new GameObject("Sound_" + name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            var s = go.AddComponent<AudioSource>();
            s.clip = Get(name);
            s.loop = true;
            s.volume = volume;
            s.spatialBlend = 1f;
            s.rolloffMode = AudioRolloffMode.Linear;
            s.minDistance = 0.5f;
            s.maxDistance = maxDistance;
            s.mute = !Enabled;
            s.Play();
            loops.Add(s);
            return s;
        }

        public static void SetEnabled(bool on)
        {
            Enabled = on;
            loops.RemoveAll(l => l == null);
            foreach (var l in loops) l.mute = !on;
        }

        static AudioSource Source()
        {
            if (source != null) return source;
            var go = new GameObject("Sfx");
            source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }

        static AudioClip Get(string name)
        {
            if (clips.TryGetValue(name, out var c) && c != null) return c;
            float[] data;
            switch (name)
            {
                case "key": data = Key(); break;
                case "click": data = Tone(0.03f, t => Sine(t, 1700f) * Decay(t, 120f) * 0.5f); break;
                case "notify": data = Notes(new[] { 880f, 1318.5f }, 0.13f, 18f, 0.45f); break;
                case "success": data = Notes(new[] { 523.3f, 659.3f, 784f, 1046.5f }, 0.12f, 10f, 0.4f); break;
                case "doorbell": data = Doorbell(); break;
                case "error": data = Tone(0.35f, t => Square(t, 140f) * Decay(t, 9f) * 0.25f); break;
                case "water": data = Water(3.2f); break;
                case "fan": data = Fan(2f); break;
                case "eat": data = Tone(0.18f, t => Noise() * Decay(t, 25f) * 0.35f * (Mathf.Sin(t * 90f) > 0 ? 1f : 0.3f)); break;
                case "drink": data = Tone(0.35f, t => Sine(t, 180f + 120f * Mathf.Sin(t * 40f)) * Decay(t, 7f) * 0.35f); break;
                case "step": data = Tone(0.07f, t => Noise() * Decay(t, 60f) * 0.5f + Sine(t, 70f) * Decay(t, 40f) * 0.4f); break;
                case "jump": data = Tone(0.12f, t => Noise() * Decay(t, 30f) * 0.4f); break;
                case "beep": data = Tone(0.09f, t => Sine(t, 2400f) * 0.35f); break;
                case "horn": data = Tone(0.45f, t => (Square(t, 392f) * 0.5f + Square(t, 494f) * 0.5f) * 0.18f * Mathf.Clamp01((0.45f - t) * 20f)); break;
                case "slide": data = Tone(0.6f, t => Noise() * 0.12f * Mathf.Sin(t / 0.6f * Mathf.PI)); break;
                case "door": data = Tone(0.25f, t => (Noise() * 0.3f + Sine(t, 90f) * 0.5f) * Decay(t, 18f) * 0.6f); break;
                default: Debug.LogWarning($"[PatchRoom] Son inconnu : {name}"); return null;
            }
            var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            clips[name] = clip;
            return clip;
        }

        // ---------- Générateurs ----------

        static float[] Tone(float seconds, System.Func<float, float> f)
        {
            int n = Mathf.CeilToInt(seconds * Rate);
            var d = new float[n];
            for (int i = 0; i < n; i++) d[i] = f(i / (float)Rate);
            return d;
        }

        static float Sine(float t, float freq) => Mathf.Sin(2f * Mathf.PI * freq * t);
        static float Square(float t, float freq) => Sine(t, freq) >= 0f ? 1f : -1f;
        static float Decay(float t, float speed) => Mathf.Exp(-t * speed);
        static float Noise() => (float)(rng.NextDouble() * 2.0 - 1.0);

        static float[] Key()
        {
            // petit "tac" : bruit très court + un clic grave
            return Tone(0.045f, t => (Noise() * 0.6f + Sine(t, 420f) * 0.4f) * Decay(t, 160f) * 0.6f);
        }

        static float[] Notes(float[] freqs, float each, float decay, float volume)
        {
            int per = Mathf.CeilToInt(each * Rate);
            int tail = Mathf.CeilToInt(0.3f * Rate);
            var d = new float[per * freqs.Length + tail];
            for (int k = 0; k < freqs.Length; k++)
                for (int i = 0; i < per + tail && k * per + i < d.Length; i++)
                {
                    float t = i / (float)Rate;
                    float v = (Sine(t, freqs[k]) + 0.3f * Sine(t, freqs[k] * 2f)) * Decay(t, decay) * volume;
                    d[k * per + i] += v * Mathf.Min(1f, t * 400f);
                }
            return d;
        }

        static float[] Doorbell()
        {
            // "Ding... dong" : deux notes de cloche avec harmoniques
            var d = new float[Mathf.CeilToInt(1.6f * Rate)];
            AddBell(d, 0f, 659.3f);
            AddBell(d, 0.55f, 523.3f);
            return d;
        }

        static void AddBell(float[] d, float start, float f)
        {
            int s0 = Mathf.RoundToInt(start * Rate);
            for (int i = s0; i < d.Length; i++)
            {
                float t = (i - s0) / (float)Rate;
                d[i] += (Sine(t, f) + 0.5f * Sine(t, f * 2.76f) + 0.25f * Sine(t, f * 5.4f)) * Decay(t, 3.5f) * 0.3f * Mathf.Min(1f, t * 300f);
            }
        }

        static float[] Water(float seconds)
        {
            // bruit filtré (doux) avec de petites variations, fondu au début et à la fin
            int n = Mathf.CeilToInt(seconds * Rate);
            var d = new float[n];
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                lp += (Noise() - lp) * 0.35f;
                float env = Mathf.Min(1f, t * 3f) * Mathf.Min(1f, (seconds - t) * 2f);
                d[i] = lp * env * (0.35f + 0.1f * Mathf.Sin(t * 13f));
            }
            return d;
        }

        static float[] Fan(float seconds)
        {
            // souffle grave + ronronnement, se répète sans coupure
            int n = Mathf.CeilToInt(seconds * Rate);
            var d = new float[n];
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                lp += (Noise() - lp) * 0.04f;
                d[i] = lp * 0.9f + Sine(t, 120f) * 0.05f + Sine(t, 240f) * 0.02f;
            }
            // raccord de la boucle : petit fondu enchaîné
            int fade = Rate / 20;
            for (int i = 0; i < fade; i++)
            {
                float k = i / (float)fade;
                d[i] = d[i] * k + d[n - fade + i] * (1f - k);
            }
            System.Array.Resize(ref d, n - fade);
            return d;
        }
    }
}
