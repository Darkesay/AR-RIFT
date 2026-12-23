// SPDX-License-Identifier: Apache-2.0
using System;
using ARRift.Core;
using ARRift.Settings;
using UnityEngine;
using UnityEngine.Profiling;

namespace ARRift.Diagnostics
{
    /// <summary>
    /// Tracks real-time FPS, frame time, reserved memory, and manages Low/Medium/High quality tiers.
    /// Does NOT fabricate measurements; logs actual Unity Profiler runtime readings when running on device.
    /// </summary>
    public sealed class PerformanceMonitor : MonoBehaviour, IQualityService
    {
        [SerializeField] private QualityTierSO lowTier;
        [SerializeField] private QualityTierSO mediumTier;
        [SerializeField] private QualityTierSO highTier;
        [SerializeField] private float sampleWindowSeconds = 1.0f;

        private float _elapsed;
        private int _frames;
        private GraphicsQualityTier _activeTier = GraphicsQualityTier.Medium;
        private QualityTierSO _activeConfig;
        private IDiagnosticLogger _logger;

        public float CurrentFps { get; private set; }
        public float AverageFrameTimeMs { get; private set; }
        public long TotalAllocatedMemoryMB { get; private set; }
        public long TotalReservedMemoryMB { get; private set; }

        public GraphicsQualityTier ActiveTier => _activeTier;
        public bool BloomEnabled => _activeConfig != null && _activeConfig.bloomEnabled;
        public int MaxCreatureTextureSize => _activeConfig != null ? _activeConfig.maxCreatureTextureSize : 1024;
        public int TargetFrameRate => _activeConfig != null ? _activeConfig.targetFrameRate : 30;
        public float RenderScale => _activeConfig != null ? _activeConfig.renderScale : 0.85f;

        public event Action<GraphicsQualityTier> QualityChanged;
        public event Action<float, long> SampleRecorded;

        public void Initialize(IDiagnosticLogger logger, GraphicsQualityTier initialTier)
        {
            _logger = logger;
            EnsureDefaultTierAssets();
            ApplyQualityTier(initialTier);
        }

        public void ApplyQualityTier(GraphicsQualityTier tier)
        {
            EnsureDefaultTierAssets();
            _activeTier = tier;
            _activeConfig = tier switch
            {
                GraphicsQualityTier.Low => lowTier,
                GraphicsQualityTier.High => highTier,
                _ => mediumTier
            };

            Application.targetFrameRate = _activeConfig.targetFrameRate;
            QualitySettings.antiAliasing = _activeConfig.antiAliasingSamples;
            QualitySettings.globalTextureMipmapLimit = _activeConfig.globalTextureMipmapLimit;
            QualitySettings.shadows = _activeConfig.dynamicShadowsEnabled
                ? ShadowQuality.HardOnly
                : ShadowQuality.Disable;

            _logger?.Info("Quality",
                $"Applied tier={tier} fpsCap={_activeConfig.targetFrameRate} renderScale={_activeConfig.renderScale:F2} bloom={_activeConfig.bloomEnabled}");
            QualityChanged?.Invoke(tier);
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            _frames++;

            if (_elapsed < sampleWindowSeconds)
            {
                return;
            }

            CurrentFps = _frames / _elapsed;
            AverageFrameTimeMs = (_elapsed / Mathf.Max(1, _frames)) * 1000f;
            TotalAllocatedMemoryMB = Profiler.GetTotalAllocatedMemoryLong() / (1024 * 1024);
            TotalReservedMemoryMB = Profiler.GetTotalReservedMemoryLong() / (1024 * 1024);

            SampleRecorded?.Invoke(CurrentFps, TotalReservedMemoryMB);
            _elapsed = 0f;
            _frames = 0;
        }

        private void EnsureDefaultTierAssets()
        {
            if (lowTier == null)
            {
                lowTier = QualityTierSO.CreateRuntimeDefault(GraphicsQualityTier.Low);
            }

            if (mediumTier == null)
            {
                mediumTier = QualityTierSO.CreateRuntimeDefault(GraphicsQualityTier.Medium);
            }

            if (highTier == null)
            {
                highTier = QualityTierSO.CreateRuntimeDefault(GraphicsQualityTier.High);
            }
        }
    }
}
