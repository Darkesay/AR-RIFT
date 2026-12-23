// SPDX-License-Identifier: Apache-2.0
using System;
using System.Collections;
using ARRift.Core;
using ARRift.Settings;
using UnityEngine;

namespace ARRift.Portal
{
    /// <summary>
    /// Controls the single active upright portal lifecycle:
    /// placement -> optional repositioning -> activation timeline -> world reveal -> cleanup.
    /// Continuously updates creature doorway clipping plane uniforms so emergence never leaks.
    /// </summary>
    public sealed class PortalController : MonoBehaviour
    {
        [SerializeField] private PortalConfigSO config;

        private PortalRenderSetup _renderSetup;
        private VirtualWorldController _worldController;
        private PortalParticlePool _particlePool;
        private PortalActivationVFX _activationVfx;
        private PortalAnchorReticle _anchorReticle;
        private GameObject _portalRoot;
        private Renderer _stencilRenderer;
        private Renderer _energyRenderer;
        private ParticleSystem _portalParticles;
        private Coroutine _activationRoutine;
        private bool _reducedFlash;

        public bool IsPlaced { get; private set; }
        public bool IsActivating { get; private set; }
        public bool IsActivated { get; private set; }
        public Transform PortalTransform => _portalRoot != null ? _portalRoot.transform : null;
        public Vector3 PortalWorldOrigin => _portalRoot != null ? _portalRoot.transform.position : Vector3.zero;
        public Vector3 PortalWorldForward => _portalRoot != null ? _portalRoot.transform.forward : Vector3.forward;
        public Material CreatureClipMaterial => _renderSetup?.CreatureClipMaterial;
        public PortalConfigSO Config => config;

        public event Action ActivationStarted;
        public event Action WorldRevealed;
        public event Action ActivationCompleted;

        public void Initialize(PortalConfigSO portalConfig, bool reducedFlash, IDiagnosticLogger logger = null)
        {
            config = portalConfig != null ? portalConfig : ScriptableObject.CreateInstance<PortalConfigSO>();
            _reducedFlash = reducedFlash;

            if (_renderSetup == null)
            {
                _renderSetup = new PortalRenderSetup();
                _renderSetup.BuildMaterials(config, logger);
            }

            if (_worldController == null)
            {
                _worldController = gameObject.AddComponent<VirtualWorldController>();
            }

            if (_particlePool == null)
            {
                _particlePool = gameObject.AddComponent<PortalParticlePool>();
                _particlePool.Initialize(reducedFlash ? 24 : 48);
            }

            if (_activationVfx == null)
            {
                _activationVfx = gameObject.AddComponent<PortalActivationVFX>();
                _activationVfx.Initialize(_particlePool, reducedFlash);
            }

            if (_anchorReticle == null)
            {
                _anchorReticle = gameObject.AddComponent<PortalAnchorReticle>();
                _anchorReticle.Initialize(config);
            }
        }

        public void UpdatePlacementReticle(PlacementPose pose)
        {
            if (IsActivated || IsActivating)
            {
                _anchorReticle?.SetVisible(false);
                return;
            }

            _anchorReticle?.UpdatePose(pose);
        }

        public void HidePlacementReticle()
        {
            _anchorReticle?.SetVisible(false);
        }

        public void TriggerCreatureInteractionBurst(Vector3 creatureWorldPosition)
        {
            _activationVfx?.TriggerInteractionBurst(creatureWorldPosition);
        }

        public void SetReducedFlash(bool enabled)
        {
            _reducedFlash = enabled;
            _activationVfx?.SetReducedFlash(enabled);
            if (_renderSetup?.FrameEnergyMaterial != null)
            {
                _renderSetup.FrameEnergyMaterial.SetFloat(PortalRenderSetup.ReducedFlashProp, enabled ? 1f : 0f);
                float intensity = enabled ? config.reducedFlashEnergyIntensity : config.normalEnergyIntensity;
                float speed = enabled ? config.reducedFlashPulseSpeed : config.normalPulseSpeed;
                _renderSetup.FrameEnergyMaterial.SetFloat(PortalRenderSetup.EnergyIntensityProp, intensity);
                _renderSetup.FrameEnergyMaterial.SetFloat(PortalRenderSetup.EnergyPulseSpeedProp, speed);
            }
        }

        public void PlaceOrReposition(PlacementPose pose)
        {
            if (IsActivated || IsActivating || !pose.IsValid)
            {
                return;
            }

            EnsureRigBuilt();
            _portalRoot.transform.SetPositionAndRotation(pose.Position, pose.Rotation);
            _portalRoot.SetActive(true);
            IsPlaced = true;
            PushPortalPlaneUniforms();
        }

        public bool BeginActivation()
        {
            if (!IsPlaced || IsActivating || IsActivated)
            {
                return false;
            }

            IsActivating = true;
            _anchorReticle?.SetVisible(false);
            SetReducedFlash(_reducedFlash);
            if (_portalRoot != null)
            {
                Vector3 center = _portalRoot.transform.position + Vector3.up * (config.apertureHeight * 0.5f);
                _activationVfx?.TriggerActivationPulse(center, _portalRoot.transform.rotation);
            }
            _activationRoutine = StartCoroutine(RunActivationSequence());
            return true;
        }

        public void ApplyParticleBudget(int maxParticles)
        {
            if (_portalParticles == null) return;
            var main = _portalParticles.main;
            main.maxParticles = Mathf.Clamp(maxParticles, 8, 120);
        }

        public void ClearPortal()
        {
            if (_activationRoutine != null)
            {
                StopCoroutine(_activationRoutine);
                _activationRoutine = null;
            }

            _worldController?.ClearWorld();
            _activationVfx?.ResetVfx();
            _anchorReticle?.SetVisible(false);
            if (_portalParticles != null)
            {
                _portalParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            if (_portalRoot != null)
            {
                Destroy(_portalRoot);
                _portalRoot = null;
            }

            IsPlaced = false;
            IsActivating = false;
            IsActivated = false;
        }

        private void EnsureRigBuilt()
        {
            if (_portalRoot != null)
            {
                return;
            }

            _portalRoot = ProceduralPortalMeshFactory.CreatePortalRig(
                config,
                _renderSetup.FrameMaterial,
                _renderSetup.StencilMaskMaterial,
                _renderSetup.DepthResetMaterial,
                _renderSetup.FrameEnergyMaterial,
                out _stencilRenderer,
                out _energyRenderer,
                out _portalParticles);

            _worldController.BuildWorld(_portalRoot.transform, config, _renderSetup);
            _worldController.SetVisible(false);
        }

        private IEnumerator RunActivationSequence()
        {
            ActivationStarted?.Invoke();
            if (_portalParticles != null)
            {
                _portalParticles.Play();
            }

            float duration = Mathf.Max(0.4f, config.activationDuration);
            float elapsed = 0f;
            bool worldAnnounced = false;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = t * t * (3f - 2f * t);

                _renderSetup.StencilMaskMaterial.SetFloat(PortalRenderSetup.ApertureOpenProp, eased);
                _renderSetup.FrameEnergyMaterial.SetFloat(PortalRenderSetup.ActivationProgressProp, eased);
                PushPortalPlaneUniforms();

                if (!worldAnnounced && elapsed >= config.worldRevealDelay)
                {
                    worldAnnounced = true;
                    _worldController.SetVisible(true);
                    WorldRevealed?.Invoke();
                }

                yield return null;
            }

            _renderSetup.StencilMaskMaterial.SetFloat(PortalRenderSetup.ApertureOpenProp, 1f);
            _renderSetup.FrameEnergyMaterial.SetFloat(PortalRenderSetup.ActivationProgressProp, 1f);
            if (!worldAnnounced)
            {
                _worldController.SetVisible(true);
                WorldRevealed?.Invoke();
            }

            IsActivating = false;
            IsActivated = true;
            _activationRoutine = null;
            ActivationCompleted?.Invoke();
        }

        private void LateUpdate()
        {
            if (IsPlaced)
            {
                PushPortalPlaneUniforms();
            }
        }

        private void PushPortalPlaneUniforms()
        {
            if (_portalRoot == null || _renderSetup?.CreatureClipMaterial == null)
            {
                return;
            }

            Transform t = _portalRoot.transform;
            _renderSetup.CreatureClipMaterial.SetVector(PortalRenderSetup.PortalOriginProp, t.position);
            _renderSetup.CreatureClipMaterial.SetVector(PortalRenderSetup.PortalNormalProp, t.forward);
        }

        private void OnDestroy()
        {
            ClearPortal();
            _renderSetup?.DisposeMaterials();
        }
    }
}
