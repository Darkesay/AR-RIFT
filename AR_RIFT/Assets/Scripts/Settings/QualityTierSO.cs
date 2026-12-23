// SPDX-License-Identifier: Apache-2.0
using ARRift.Core;
using UnityEngine;

namespace ARRift.Settings
{
    [CreateAssetMenu(fileName = "QualityTier", menuName = "AR RIFT/Quality Tier")]
    public sealed class QualityTierSO : ScriptableObject
    {
        public GraphicsQualityTier tier = GraphicsQualityTier.Medium;

        [Header("Target Frame & Resolution")]
        [Range(30, 60)] public int targetFrameRate = 30;
        [Range(0.55f, 1.0f)] public float renderScale = 0.85f;
        public int antiAliasingSamples = 0;

        [Header("Post-Processing (Bloom disabled on Low & Medium)")]
        public bool bloomEnabled = false;
        public bool dynamicShadowsEnabled = false;
        [Range(12, 120)] public int maxPortalParticles = 40;

        [Header("Texture & Memory Budgets")]
        public int maxCreatureTextureSize = 1024;
        public int globalTextureMipmapLimit = 1;
        public int targetMemoryBudgetMB = 700;

        public static QualityTierSO CreateRuntimeDefault(GraphicsQualityTier tier)
        {
            QualityTierSO asset = CreateInstance<QualityTierSO>();
            asset.tier = tier;
            switch (tier)
            {
                case GraphicsQualityTier.Low:
                    asset.targetFrameRate = 30;
                    asset.renderScale = 0.70f;
                    asset.antiAliasingSamples = 0;
                    asset.bloomEnabled = false;
                    asset.dynamicShadowsEnabled = false;
                    asset.maxPortalParticles = 24;
                    asset.maxCreatureTextureSize = 1024;
                    asset.globalTextureMipmapLimit = 1;
                    asset.targetMemoryBudgetMB = 550;
                    break;
                case GraphicsQualityTier.High:
                    asset.targetFrameRate = 60;
                    asset.renderScale = 1.0f;
                    asset.antiAliasingSamples = 2;
                    asset.bloomEnabled = true;
                    asset.dynamicShadowsEnabled = true;
                    asset.maxPortalParticles = 90;
                    asset.maxCreatureTextureSize = 2048;
                    asset.globalTextureMipmapLimit = 0;
                    asset.targetMemoryBudgetMB = 700;
                    break;
                default:
                    asset.targetFrameRate = 30;
                    asset.renderScale = 0.85f;
                    asset.antiAliasingSamples = 0;
                    asset.bloomEnabled = false;
                    asset.dynamicShadowsEnabled = false;
                    asset.maxPortalParticles = 48;
                    asset.maxCreatureTextureSize = 1024;
                    asset.globalTextureMipmapLimit = 0;
                    asset.targetMemoryBudgetMB = 650;
                    break;
            }

            return asset;
        }
    }
}
