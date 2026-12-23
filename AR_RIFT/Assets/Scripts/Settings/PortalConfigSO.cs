// SPDX-License-Identifier: Apache-2.0
using UnityEngine;

namespace ARRift.Settings
{
    [CreateAssetMenu(fileName = "PortalConfig", menuName = "AR RIFT/Portal Config")]
    public sealed class PortalConfigSO : ScriptableObject
    {
        [Header("Upright Doorway Dimensions (meters)")]
        [Min(0.8f)] public float apertureWidth = 1.35f;
        [Min(1.4f)] public float apertureHeight = 2.15f;
        [Min(0.08f)] public float frameThickness = 0.16f;
        [Min(0.10f)] public float frameDepth = 0.24f;
        public float floorYOffset = 0.0f;

        [Header("Stencil & Depth Settings")]
        [Range(1, 255)] public int stencilReferenceId = 1;
        public int maskRenderQueue = 1990;
        public int virtualWorldRenderQueue = 2010;
        public float creatureClipBias = 0.02f;

        [Header("Activation Timeline (seconds)")]
        [Min(0.2f)] public float activationDuration = 2.4f;
        [Min(0.2f)] public float worldRevealDelay = 0.55f;
        [Min(0.5f)] public float creatureIntroDelay = 1.8f;

        [Header("Reduced Flash Accessibility")]
        [Range(0.1f, 1.0f)] public float normalEnergyIntensity = 1.0f;
        [Range(0.1f, 0.6f)] public float reducedFlashEnergyIntensity = 0.42f;
        public float normalPulseSpeed = 2.2f;
        public float reducedFlashPulseSpeed = 0.45f;

        [Header("Virtual Pocket World Bounds")]
        public float virtualWorldDepth = 14.0f;
        public float virtualWorldRadius = 10.0f;
    }
}
