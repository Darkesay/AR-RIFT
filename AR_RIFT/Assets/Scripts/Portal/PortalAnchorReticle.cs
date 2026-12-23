// SPDX-License-Identifier: Apache-2.0
using ARRift.Core;
using ARRift.Settings;
using UnityEngine;

namespace ARRift.Portal
{
    /// <summary>
    /// Live upright placement preview reticle shown during Scanning / PortalPlacement
    /// before the player commits to activating the rift. Always snaps vertically along +Y
    /// facing the viewer so players immediately understand the doorway footprint and orientation.
    /// </summary>
    public sealed class PortalAnchorReticle : MonoBehaviour
    {
        private GameObject _reticleRoot;
        private Material _ringMaterial;
        private Material _ghostMaterial;
        private bool _isVisible;
        private float _pulseTime;

        public bool IsVisible => _isVisible;

        public void Initialize(PortalConfigSO config)
        {
            if (_reticleRoot != null)
            {
                return;
            }

            float w = config != null ? config.apertureWidth : 1.35f;
            float h = config != null ? config.apertureHeight : 2.15f;

            _reticleRoot = new GameObject("AR_RIFT_PlacementReticle");
            _reticleRoot.transform.SetParent(transform, false);

            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Standard");
            _ringMaterial = new Material(unlit) { name = "Mat_ReticleRing" };
            _ringMaterial.color = new Color(0.18f, 0.90f, 0.98f, 0.85f);

            _ghostMaterial = new Material(unlit) { name = "Mat_ReticleGhost" };
            _ghostMaterial.color = new Color(0.24f, 0.84f, 0.96f, 0.25f);

            // Floor footprint bar indicating doorway base width
            GameObject baseBar = CreateVisualPart("Reticle_FloorFootprint", PrimitiveType.Cube,
                new Vector3(0f, 0.015f, 0f), new Vector3(w + 0.25f, 0.02f, 0.34f), _ringMaterial);

            // Upright corner guides indicating vertical doorway height before placement
            CreateVisualPart("Reticle_LeftGuide", PrimitiveType.Cube,
                new Vector3(-(w * 0.5f + 0.08f), h * 0.5f, 0f), new Vector3(0.03f, h, 0.03f), _ghostMaterial);
            CreateVisualPart("Reticle_RightGuide", PrimitiveType.Cube,
                new Vector3(w * 0.5f + 0.08f, h * 0.5f, 0f), new Vector3(0.03f, h, 0.03f), _ghostMaterial);
            CreateVisualPart("Reticle_TopGuide", PrimitiveType.Cube,
                new Vector3(0f, h + 0.06f, 0f), new Vector3(w + 0.20f, 0.03f, 0.03f), _ghostMaterial);

            // Forward arrow tick showing which side the creature emerges toward
            CreateVisualPart("Reticle_ForwardIndicator", PrimitiveType.Cube,
                new Vector3(0f, 0.02f, 0.38f), new Vector3(0.18f, 0.02f, 0.26f), _ringMaterial);

            _ = baseBar;
            SetVisible(false);
        }

        public void UpdatePose(PlacementPose pose)
        {
            if (_reticleRoot == null)
            {
                return;
            }

            if (!pose.IsValid)
            {
                SetVisible(false);
                return;
            }

            _reticleRoot.transform.SetPositionAndRotation(pose.Position, pose.Rotation);
            SetVisible(true);
        }

        public void SetVisible(bool visible)
        {
            _isVisible = visible;
            if (_reticleRoot != null && _reticleRoot.activeSelf != visible)
            {
                _reticleRoot.SetActive(visible);
            }
        }

        private void Update()
        {
            if (!_isVisible || _ringMaterial == null)
            {
                return;
            }

            _pulseTime += Time.deltaTime;
            float pulse = 0.72f + 0.28f * Mathf.Sin(_pulseTime * 3.2f);
            _ringMaterial.color = new Color(0.18f * pulse, 0.92f * pulse, 1.0f, 0.85f);
        }

        private GameObject CreateVisualPart(string name, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(_reticleRoot.transform, false);
            part.transform.localPosition = pos;
            part.transform.localScale = scale;
            Collider c = part.GetComponent<Collider>();
            if (c != null) Destroy(c);
            Renderer r = part.GetComponent<Renderer>();
            if (r != null)
            {
                r.sharedMaterial = mat;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
            }

            return part;
        }

        private void OnDestroy()
        {
            if (_ringMaterial != null) Destroy(_ringMaterial);
            if (_ghostMaterial != null) Destroy(_ghostMaterial);
            if (_reticleRoot != null) Destroy(_reticleRoot);
        }
    }
}
