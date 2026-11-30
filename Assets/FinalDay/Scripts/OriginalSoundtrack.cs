using UnityEngine;

namespace FinalDay
{
    // Original, deterministic ambient composition: four sustained minor chords
    // and a restrained repeating pulse. No recordings or downloaded samples.
    public static class OriginalSoundtrack
    {
        public const int SampleRate = 22050;
        public const int Seconds = 24;

        public static float[] Compose()
        {
            var samples = new float[SampleRate * Seconds];
            var roots = new[] { 110f, 87.307f, 130.813f, 97.999f };
            for (var i = 0; i < samples.Length; i++)
            {
                var t = (float)i / SampleRate;
                var chord = Mathf.Min(3, (int)(t / 6));
                var local = t - chord * 6;
                var envelope = Mathf.SmoothStep(0, 1, Mathf.Min(local, 6 - local) / .8f);
                var root = roots[chord];
                var pad = Mathf.Sin(2 * Mathf.PI * root * t)
                    + .45f * Mathf.Sin(2 * Mathf.PI * root * 1.189207f * t)
                    + .32f * Mathf.Sin(2 * Mathf.PI * root * 1.498307f * t);
                var beat = t % 1.5f;
                var pulse = Mathf.Sin(2 * Mathf.PI * root * 2 * t) * Mathf.Exp(-beat * 5);
                samples[i] = (pad * .12f + pulse * .045f) * envelope;
            }
            return samples;
        }
    }
}
