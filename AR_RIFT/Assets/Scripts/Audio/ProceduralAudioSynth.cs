// SPDX-License-Identifier: Apache-2.0
using UnityEngine;

namespace ARRift.Audio
{
    /// <summary>
    /// Generates clean temporary procedural AudioClips for technical spike verification
    /// when final authored sound assets are not yet imported.
    /// Zero external downloads or unverified third-party audio licenses required.
    /// </summary>
    public static class ProceduralAudioSynth
    {
        private const int SampleRate = 22050;

        public static AudioClip CreateUiClick()
        {
            return BuildTone("spike_ui_click", 0.06f, t =>
            {
                float env = Mathf.Exp(-t * 55f);
                return Mathf.Sin(2f * Mathf.PI * 680f * t) * env * 0.45f;
            });
        }

        public static AudioClip CreatePortalActivation()
        {
            return BuildTone("spike_portal_activation", 2.1f, t =>
            {
                float norm = t / 2.1f;
                float env = Mathf.Sin(Mathf.PI * norm) * 0.55f;
                float freq = Mathf.Lerp(92f, 240f, norm * norm);
                float baseWave = Mathf.Sin(2f * Mathf.PI * freq * t);
                float shimmer = Mathf.Sin(2f * Mathf.PI * (freq * 2.5f) * t) * 0.35f;
                float sub = Mathf.Sin(2f * Mathf.PI * 52f * t) * 0.3f;
                return Mathf.Clamp((baseWave + shimmer + sub) * env, -0.95f, 0.95f);
            });
        }

        public static AudioClip CreatePortalAmbienceLoop()
        {
            return BuildTone("spike_portal_ambience", 3.0f, t =>
            {
                float drone1 = Mathf.Sin(2f * Mathf.PI * 66f * t);
                float drone2 = Mathf.Sin(2f * Mathf.PI * 99f * t) * 0.4f;
                float mod = 0.7f + 0.3f * Mathf.Sin(2f * Mathf.PI * 0.6667f * t);
                return (drone1 + drone2) * 0.22f * mod;
            });
        }

        public static AudioClip CreateCreatureChirp(float startHz, float endHz, float duration)
        {
            return BuildTone($"spike_creature_{Mathf.RoundToInt(startHz)}", duration, t =>
            {
                float norm = t / duration;
                float env = Mathf.Sin(Mathf.PI * norm);
                float freq = Mathf.Lerp(startHz, endHz, norm);
                float trill = Mathf.Sin(2f * Mathf.PI * 16f * t) * 18f;
                return Mathf.Sin(2f * Mathf.PI * (freq + trill) * t) * env * 0.4f;
            });
        }

        public static AudioClip CreateFootstep()
        {
            return BuildTone("spike_creature_step", 0.11f, t =>
            {
                float env = Mathf.Exp(-t * 32f);
                return Mathf.Sin(2f * Mathf.PI * (140f - t * 400f) * t) * env * 0.35f;
            });
        }

        private static AudioClip BuildTone(string name, float durationSeconds, System.Func<float, float> generator)
        {
            int samples = Mathf.Max(256, Mathf.RoundToInt(SampleRate * durationSeconds));
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                data[i] = Mathf.Clamp(generator(i / (float)SampleRate), -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
