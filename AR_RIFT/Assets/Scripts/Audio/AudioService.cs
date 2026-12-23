// SPDX-License-Identifier: Apache-2.0
using System.Collections.Generic;
using ARRift.Core;
using UnityEngine;
using UnityEngine.Audio;

namespace ARRift.Audio
{
    /// <summary>
    /// Audio service supporting separate Music, SFX, and UI mixer groups,
    /// spatial pooled AudioSources, pause/interruption handling, and full cleanup.
    /// </summary>
    public sealed class AudioService : MonoBehaviour, IAudioService
    {
        [Header("Mixer Groups (optional; falls back to direct gain scaling)")]
        [SerializeField] private AudioMixer mainMixer;
        [SerializeField] private AudioMixerGroup musicGroup;
        [SerializeField] private AudioMixerGroup sfxGroup;
        [SerializeField] private AudioMixerGroup uiGroup;

        [Header("Optional Authored AudioClips (procedural fallback generated if null)")]
        [SerializeField] private AudioClip uiClickClip;
        [SerializeField] private AudioClip portalActivationClip;
        [SerializeField] private AudioClip portalAmbienceClip;
        [SerializeField] private AudioClip creatureEmergenceClip;
        [SerializeField] private AudioClip creatureIdleClip;
        [SerializeField] private AudioClip creatureReactionClip;
        [SerializeField] private AudioClip creatureInteractionClip;
        [SerializeField] private AudioClip creatureFootstepClip;

        [SerializeField] private int spatialPoolSize = 6;

        private readonly List<AudioSource> _spatialPool = new List<AudioSource>();
        private AudioSource _ambienceSource;
        private AudioSource _uiSource;
        private int _nextPoolIndex;
        private float _musicVol = 0.65f;
        private float _sfxVol = 0.90f;
        private float _uiVol = 0.80f;
        private bool _isPaused;
        private bool _activationPlayedThisSession;

        private void Awake()
        {
            EnsureSources();
            EnsureFallbackClips();
        }

        public void ApplyVolumes(float music, float sfx, float ui)
        {
            _musicVol = Mathf.Clamp01(music);
            _sfxVol = Mathf.Clamp01(sfx);
            _uiVol = Mathf.Clamp01(ui);

            if (mainMixer != null)
            {
                mainMixer.SetFloat("MusicVolumeDb", LinearToDb(_musicVol));
                mainMixer.SetFloat("SfxVolumeDb", LinearToDb(_sfxVol));
                mainMixer.SetFloat("UiVolumeDb", LinearToDb(_uiVol));
            }

            if (_ambienceSource != null)
            {
                _ambienceSource.volume = _musicVol * 0.55f;
            }

            if (_uiSource != null)
            {
                _uiSource.volume = _uiVol;
            }
        }

        public void SetPaused(bool isPaused)
        {
            _isPaused = isPaused;
            if (_ambienceSource != null)
            {
                if (isPaused) _ambienceSource.Pause();
                else if (_ambienceSource.clip != null && _ambienceSource.time > 0f) _ambienceSource.UnPause();
            }

            foreach (AudioSource source in _spatialPool)
            {
                if (source == null) continue;
                if (isPaused) source.Pause();
                else if (source.clip != null && source.time > 0f) source.UnPause();
            }
        }

        public void PlayUiClick()
        {
            if (_uiSource == null || uiClickClip == null) return;
            _uiSource.PlayOneShot(uiClickClip, _uiVol);
        }

        public void PlayPortalActivation()
        {
            if (_activationPlayedThisSession || _isPaused)
            {
                return;
            }

            _activationPlayedThisSession = true;
            PlaySpatial(portalActivationClip, Vector3.zero, _sfxVol, false);
        }

        public void StartPortalAmbience(Vector3 worldPosition)
        {
            EnsureSources();
            if (_ambienceSource == null || portalAmbienceClip == null) return;
            _ambienceSource.transform.position = worldPosition;
            _ambienceSource.clip = portalAmbienceClip;
            _ambienceSource.loop = true;
            _ambienceSource.volume = _musicVol * 0.55f;
            if (!_ambienceSource.isPlaying && !_isPaused)
            {
                _ambienceSource.Play();
            }
        }

        public void StopPortalAmbience()
        {
            if (_ambienceSource != null)
            {
                _ambienceSource.Stop();
                _ambienceSource.clip = null;
            }
        }

        public void PlayCreatureEmergence(Vector3 worldPosition) => PlaySpatial(creatureEmergenceClip, worldPosition, _sfxVol, true);
        public void PlayCreatureIdle(Vector3 worldPosition) => PlaySpatial(creatureIdleClip, worldPosition, _sfxVol * 0.65f, true);
        public void PlayCreatureReaction(Vector3 worldPosition) => PlaySpatial(creatureReactionClip, worldPosition, _sfxVol * 0.85f, true);
        public void PlayCreatureInteraction(Vector3 worldPosition) => PlaySpatial(creatureInteractionClip, worldPosition, _sfxVol * 0.95f, true);
        public void PlayCreatureFootstep(Vector3 worldPosition) => PlaySpatial(creatureFootstepClip, worldPosition, _sfxVol * 0.45f, true);

        public void StopAllAndRelease()
        {
            _activationPlayedThisSession = false;
            StopPortalAmbience();

            foreach (AudioSource source in _spatialPool)
            {
                if (source == null) continue;
                source.Stop();
                source.clip = null;
            }

            if (_uiSource != null)
            {
                _uiSource.Stop();
            }
        }

        private void PlaySpatial(AudioClip clip, Vector3 position, float volume, bool spatialize)
        {
            if (clip == null || _isPaused) return;
            EnsureSources();
            if (_spatialPool.Count == 0) return;

            AudioSource source = _spatialPool[_nextPoolIndex];
            _nextPoolIndex = (_nextPoolIndex + 1) % _spatialPool.Count;
            source.Stop();
            source.transform.position = position;
            source.spatialBlend = spatialize ? 0.85f : 0f;
            source.clip = clip;
            source.volume = Mathf.Clamp01(volume);
            source.loop = false;
            source.Play();
        }

        private void EnsureSources()
        {
            if (_uiSource == null)
            {
                GameObject uiGo = new GameObject("UI_AudioSource");
                uiGo.transform.SetParent(transform, false);
                _uiSource = uiGo.AddComponent<AudioSource>();
                _uiSource.playOnAwake = false;
                _uiSource.spatialBlend = 0f;
                _uiSource.outputAudioMixerGroup = uiGroup;
            }

            if (_ambienceSource == null)
            {
                GameObject ambGo = new GameObject("PortalAmbience_AudioSource");
                ambGo.transform.SetParent(transform, false);
                _ambienceSource = ambGo.AddComponent<AudioSource>();
                _ambienceSource.playOnAwake = false;
                _ambienceSource.spatialBlend = 0.65f;
                _ambienceSource.minDistance = 1.0f;
                _ambienceSource.maxDistance = 12.0f;
                _ambienceSource.outputAudioMixerGroup = musicGroup;
            }

            while (_spatialPool.Count < Mathf.Max(2, spatialPoolSize))
            {
                GameObject sfxGo = new GameObject($"SpatialPool_{_spatialPool.Count}");
                sfxGo.transform.SetParent(transform, false);
                AudioSource src = sfxGo.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.rolloffMode = AudioRolloffMode.Logarithmic;
                src.minDistance = 0.8f;
                src.maxDistance = 14.0f;
                src.outputAudioMixerGroup = sfxGroup;
                _spatialPool.Add(src);
            }
        }

        private void EnsureFallbackClips()
        {
            if (uiClickClip == null) uiClickClip = ProceduralAudioSynth.CreateUiClick();
            if (portalActivationClip == null) portalActivationClip = ProceduralAudioSynth.CreatePortalActivation();
            if (portalAmbienceClip == null) portalAmbienceClip = ProceduralAudioSynth.CreatePortalAmbienceLoop();
            if (creatureEmergenceClip == null) creatureEmergenceClip = ProceduralAudioSynth.CreateCreatureChirp(180f, 520f, 0.85f);
            if (creatureIdleClip == null) creatureIdleClip = ProceduralAudioSynth.CreateCreatureChirp(320f, 290f, 0.42f);
            if (creatureReactionClip == null) creatureReactionClip = ProceduralAudioSynth.CreateCreatureChirp(420f, 760f, 0.36f);
            if (creatureInteractionClip == null) creatureInteractionClip = ProceduralAudioSynth.CreateCreatureChirp(360f, 640f, 0.55f);
            if (creatureFootstepClip == null) creatureFootstepClip = ProceduralAudioSynth.CreateFootstep();
        }

        private static float LinearToDb(float linear)
        {
            return linear <= 0.0001f ? -80f : Mathf.Log10(linear) * 20f;
        }
    }
}
