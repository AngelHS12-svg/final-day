using System.Collections.Generic;
using UnityEngine;

namespace FinalDay
{
    // Original synthesized effects; no external audio assets are required.
    public static class DemoAudio
    {
        static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        public static void Play(string kind, Vector3 position, float volume = .45f)
        {
            if (!clips.TryGetValue(kind, out var clip) || clip == null)
            {
                const int rate = 22050;
                var duration = kind == "growl" ? .65f : kind == "pickup" ? .16f : .25f;
                var samples = new float[(int)(rate * duration)];
                var random = new System.Random(kind.Length * 91);
                for (var i = 0; i < samples.Length; i++)
                {
                    var t = (float)i / rate;
                    var envelope = Mathf.Pow(1 - (float)i / samples.Length, 2);
                    var noise = (float)random.NextDouble() * 2 - 1;
                    var frequency = kind == "pickup" ? 680 + t * 2600 : kind == "growl" ? 58 : kind == "glass" ? 1800 : 130;
                    samples[i] = (Mathf.Sin(t * frequency * Mathf.PI * 2) * .5f + noise * (kind == "shot" ? .8f : .2f)) * envelope * .5f;
                }
                clip = AudioClip.Create("FinalDay_" + kind, samples.Length, 1, rate, false);
                clip.SetData(samples, 0);
                clips[kind] = clip;
            }
            if (GameAudio.Instance != null) GameAudio.Instance.PlayEffect(clip, position, volume);
            else AudioSource.PlayClipAtPoint(clip, position, volume);
        }
    }
}
