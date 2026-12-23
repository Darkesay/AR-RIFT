// SPDX-License-Identifier: Apache-2.0
using UnityEngine;

namespace ARRift.Portal
{
    /// <summary>
    /// Coordinates doorway activation shockwave rings and subtle energy pulses,
    /// automatically damping visual flashes when ReducedFlashEnabled is active.
    /// </summary>
    public sealed class PortalActivationVFX : MonoBehaviour
    {
        private PortalParticlePool _pool;
        private Transform _portalRingTransform;
        private Material _ringMat;
        private bool _reducedFlash;
        private float _ringTimer;
        private bool _ringAnimating;

        public bool IsRingAnimating => _ringAnimating;

        public void Initialize(PortalParticlePool pool, bool reducedFlash)
        {
            _pool = pool;
            _reducedFlash = reducedFlash;
            EnsureRing();
        }

        public void SetReducedFlash(bool enabled)
        {
            _reducedFlash = enabled;
        }

        public void TriggerActivationPulse(Vector3 portalCenter, Quaternion portalRotation)
        {
            EnsureRing();
            if (_portalRingTransform != null)
            {
                _portalRingTransform.SetPositionAndRotation(portalCenter, portalRotation);
                _portalRingTransform.localScale = Vector3.one * 0.25f;
                _portalRingTransform.gameObject.SetActive(true);
                _ringTimer = 0f;
                _ringAnimating = true;
            }

            int burstCount = _reducedFlash ? 8 : 20;
            float speed = _reducedFlash ? 0.55f : 1.15f;
            _pool?.SpawnBurst(portalCenter, burstCount, speed, 1.05f);
        }

        public void TriggerInteractionBurst(Vector3 creatureWorldPosition)
        {
            int burstCount = _reducedFlash ? 5 : 12;
            _pool?.SpawnBurst(creatureWorldPosition + Vector3.up * 0.45f, burstCount, 0.72f, 0.75f);
        }

        public void ResetVfx()
        {
            _ringAnimating = false;
            if (_portalRingTransform != null)
            {
                _portalRingTransform.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (!_ringAnimating || _portalRingTransform == null)
            {
                return;
            }

            float duration = _reducedFlash ? 1.4f : 0.85f;
            _ringTimer += Time.deltaTime;
            float t = Mathf.Clamp01(_ringTimer / duration);
            float scale = Mathf.Lerp(0.25f, _reducedFlash ? 2.4f : 3.4f, 1f - (1f - t) * (1f - t));
            _portalRingTransform.localScale = new Vector3(scale, scale, 0.04f);

            if (_ringMat != null)
            {
                float maxAlpha = _reducedFlash ? 0.35f : 0.85f;
                _ringMat.color = new Color(0.22f, 0.92f, 1.0f, (1f - t) * maxAlpha);
            }

            if (t >= 1f)
            {
                _ringAnimating = false;
                _portalRingTransform.gameObject.SetActive(false);
            }
        }

        private void EnsureRing()
        {
            if (_portalRingTransform != null)
            {
                return;
            }

            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "PortalActivation_ShockwaveRing";
            ring.transform.SetParent(transform, false);
            ring.transform.localScale = new Vector3(0.5f, 0.02f, 0.5f);
            Collider c = ring.GetComponent<Collider>();
            if (c != null) Destroy(c);

            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Standard");
            _ringMat = new Material(unlit) { name = "Mat_ActivationRing" };
            _ringMat.color = new Color(0.22f, 0.92f, 1.0f, 0.7f);
            Renderer r = ring.GetComponent<Renderer>();
            if (r != null)
            {
                r.sharedMaterial = _ringMat;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            ring.SetActive(false);
            _portalRingTransform = ring.transform;
        }

        private void OnDestroy()
        {
            if (_ringMat != null) Destroy(_ringMat);
            if (_portalRingTransform != null) Destroy(_portalRingTransform.gameObject);
        }
    }
}
