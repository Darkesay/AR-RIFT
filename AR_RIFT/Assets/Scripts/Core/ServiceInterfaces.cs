// SPDX-License-Identifier: Apache-2.0
using System;
using UnityEngine;

namespace ARRift.Core
{
    /// <summary>
    /// Shared placement and tracking abstraction implemented by both ARPlacementProvider (ARCore/ARKit)
    /// and SimulationPlacementProvider (virtual floor fallback). Gameplay systems depend ONLY on this interface.
    /// </summary>
    public interface IPlacementProvider
    {
        ExperienceMode Mode { get; }
        bool IsInitialized { get; }
        bool IsTrackingStable { get; }
        bool HasDetectedSurface { get; }
        bool HasActiveAnchor { get; }
        string ModeLabel { get; }

        event Action<bool> TrackingStabilityChanged;
        event Action<bool> SurfaceDetectionChanged;
        event Action<string> ProviderError;

        void InitializeProvider();
        void ShutdownProvider();
        void ResetProvider();

        bool TryGetPlacementPose(Vector2 screenPosition, out PlacementPose pose);
        bool TryCreateOrMoveAnchor(PlacementPose pose, Transform targetToAnchor);
        void ReleaseAnchor();
    }

    public interface IDeviceCompatibilityService
    {
        CompatibilityStatus CurrentStatus { get; }
        bool IsARSupported { get; }
        bool IsGyroscopeSupported { get; }
        string DeviceModel { get; }
        string DiagnosticReason { get; }

        event Action<CompatibilityStatus, string> StatusChanged;
        void EvaluateCompatibility(Action<CompatibilityStatus> onComplete = null);
    }

    public interface IPermissionService
    {
        PermissionStatus CameraPermissionStatus { get; }
        event Action<PermissionStatus> PermissionStatusChanged;

        PermissionStatus CheckCameraPermission();
        void RequestCameraPermission(Action<PermissionStatus> onResult);
        void OpenAppSettings();
    }

    public interface ISettingsService
    {
        int SchemaVersion { get; }
        float MusicVolume { get; set; }
        float SfxVolume { get; set; }
        float UiVolume { get; set; }
        bool ReducedFlashEnabled { get; set; }
        bool CaptionsEnabled { get; set; }
        bool HasAcceptedARSafetyWarning { get; set; }
        bool GyroscopeInSimulationEnabled { get; set; }
        GraphicsQualityTier QualityTier { get; set; }

        event Action SettingsChanged;
        void Load();
        bool Save();
        void ResetToDefaults();
    }

    public interface IDiagnosticLogger
    {
        void Info(string category, string message);
        void Warning(string category, string message);
        void Error(string category, string message);
        string ExportLogsToFile();
        string GetRecentLogsText(int maxEntries = 100);
    }

    public interface IAudioService
    {
        void ApplyVolumes(float music, float sfx, float ui);
        void SetPaused(bool isPaused);
        void PlayUiClick();
        void PlayPortalActivation();
        void StartPortalAmbience(Vector3 worldPosition);
        void StopPortalAmbience();
        void PlayCreatureEmergence(Vector3 worldPosition);
        void PlayCreatureIdle(Vector3 worldPosition);
        void PlayCreatureReaction(Vector3 worldPosition);
        void PlayCreatureInteraction(Vector3 worldPosition);
        void PlayCreatureFootstep(Vector3 worldPosition);
        void StopAllAndRelease();
    }

    public interface IQualityService
    {
        GraphicsQualityTier ActiveTier { get; }
        bool BloomEnabled { get; }
        int MaxCreatureTextureSize { get; }
        int TargetFrameRate { get; }
        float RenderScale { get; }

        event Action<GraphicsQualityTier> QualityChanged;
        void ApplyQualityTier(GraphicsQualityTier tier);
    }
}
