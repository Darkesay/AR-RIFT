// SPDX-License-Identifier: Apache-2.0
using UnityEngine;

namespace ARRift.Settings
{
    [CreateAssetMenu(fileName = "CreatureConfig", menuName = "AR RIFT/Creature Config")]
    public sealed class CreatureConfigSO : ScriptableObject
    {
        [Header("Identity (Provisional until human design sign-off)")]
        public string creatureName = "Aetheris (Veyl-Pup Spike Prototype)";
        public bool isProvisionalSpikeModel = true;

        [Header("Technical Budget Targets")]
        public int maxTrianglesBudget = 20000;
        public int maxBonesBudget = 40;
        public int highTextureSize = 2048;
        public int lowTextureSize = 1024;

        [Header("Scale & Positioning (meters)")]
        public float targetHeightMeters = 1.05f;
        public float spawnDepthInsidePortal = -2.8f;
        public float emergeStopDistanceOutside = 1.15f;
        public float movementSpeed = 0.92f;
        public float retreatSpeed = 1.1f;

        [Header("Interaction Rules")]
        [Min(0.3f)] public float interactionCooldownSeconds = 1.25f;
        [Min(2.0f)] public float idleSoundIntervalSeconds = 7.5f;
        public float reactionDurationSeconds = 1.35f;
        public float interactionDurationSeconds = 1.85f;
    }
}
