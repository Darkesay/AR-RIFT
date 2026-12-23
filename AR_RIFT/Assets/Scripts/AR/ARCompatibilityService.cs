// SPDX-License-Identifier: Apache-2.0
using System;
using System.Collections;
using ARRift.Core;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace ARRift.AR
{
    /// <summary>
    /// Runtime device compatibility evaluator for ARCore (Android) and ARKit (iOS).
    /// Treats Infinix Smart 7 explicitly as Simulation-only unless its exact hardware
    /// variant is independently verified to support ARCore depth/tracking.
    /// </summary>
    public sealed class ARCompatibilityService : MonoBehaviour, IDeviceCompatibilityService
    {
        private IDiagnosticLogger _logger;
        private Coroutine _checkRoutine;

        public CompatibilityStatus CurrentStatus { get; private set; } = CompatibilityStatus.Unknown;
        public bool IsARSupported => CurrentStatus == CompatibilityStatus.Supported;
        public bool IsGyroscopeSupported => SystemInfo.supportsGyroscope;
        public string DeviceModel => SystemInfo.deviceModel;
        public string DiagnosticReason { get; private set; } = "Compatibility check has not run yet.";

        public event Action<CompatibilityStatus, string> StatusChanged;

        public void Initialize(IDiagnosticLogger logger)
        {
            _logger = logger;
        }

        public void EvaluateCompatibility(Action<CompatibilityStatus> onComplete = null)
        {
            if (_checkRoutine != null)
            {
                StopCoroutine(_checkRoutine);
            }

            _checkRoutine = StartCoroutine(EvaluateRoutine(onComplete));
        }

        private IEnumerator EvaluateRoutine(Action<CompatibilityStatus> onComplete)
        {
            SetStatus(CompatibilityStatus.Checking, "Checking hardware and AR service availability...");

#if UNITY_EDITOR
            SetStatus(
                CompatibilityStatus.UnsupportedFallbackToSimulation,
                "Running in Unity Editor — use Simulation Mode or AR Device Simulator for local testing.");
            onComplete?.Invoke(CurrentStatus);
            yield break;
#elif UNITY_ANDROID || UNITY_IOS
            string modelLower = (SystemInfo.deviceModel ?? string.Empty).ToLowerInvariant();
            if (modelLower.Contains("infinix smart 7") || modelLower.Contains("x6515") || modelLower.Contains("x6517"))
            {
                SetStatus(
                    CompatibilityStatus.UnsupportedFallbackToSimulation,
                    "Infinix Smart 7 is classified as a low-end Simulation Mode target unless ARCore support is independently verified on this exact SKU.");
                onComplete?.Invoke(CurrentStatus);
                yield break;
            }

            yield return ARSession.CheckAvailability();

            switch (ARSession.state)
            {
                case ARSessionState.Ready:
                case ARSessionState.SessionInitializing:
                case ARSessionState.SessionTracking:
                    SetStatus(CompatibilityStatus.Supported, "AR tracking is supported and ready.");
                    break;
                case ARSessionState.NeedsInstall:
                    SetStatus(
                        CompatibilityStatus.NeedsARCoreInstall,
                        "Google Play Services for AR needs to be installed or updated. You can also use Simulation Mode.");
                    break;
                case ARSessionState.Unsupported:
                    SetStatus(
                        CompatibilityStatus.UnsupportedFallbackToSimulation,
                        "This device does not support ARCore/ARKit tracking. Simulation Mode is available.");
                    break;
                default:
                    SetStatus(
                        CompatibilityStatus.UnsupportedFallbackToSimulation,
                        $"AR availability returned '{ARSession.state}'. Falling back safely to Simulation Mode.");
                    break;
            }

            onComplete?.Invoke(CurrentStatus);
#else
            yield return null;
            SetStatus(
                CompatibilityStatus.UnsupportedFallbackToSimulation,
                $"Platform '{Application.platform}' does not provide native mobile AR. Use Simulation Mode.");
            onComplete?.Invoke(CurrentStatus);
#endif
        }

        public void RequestARCoreInstall(Action<CompatibilityStatus> onComplete = null)
        {
            if (_checkRoutine != null)
            {
                StopCoroutine(_checkRoutine);
            }

            _checkRoutine = StartCoroutine(InstallRoutine(onComplete));
        }

        private IEnumerator InstallRoutine(Action<CompatibilityStatus> onComplete)
        {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            if (ARSession.state == ARSessionState.NeedsInstall)
            {
                yield return ARSession.Install();
            }

            yield return EvaluateRoutine(onComplete);
#else
            yield return EvaluateRoutine(onComplete);
#endif
        }

        private void SetStatus(CompatibilityStatus status, string reason)
        {
            CurrentStatus = status;
            DiagnosticReason = reason;
            _logger?.Info("Compat", $"[{status}] {reason} (device={DeviceModel}, gyro={IsGyroscopeSupported})");
            StatusChanged?.Invoke(status, reason);
        }
    }
}
