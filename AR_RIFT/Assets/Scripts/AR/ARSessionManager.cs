// SPDX-License-Identifier: Apache-2.0
using System;
using System.Collections;
using ARRift.Core;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Management;

namespace ARRift.AR
{
    /// <summary>
    /// Manages ARSession lifecycle dynamically (Initialize XR on Startup is FALSE in ProjectSettings
    /// so non-ARCore devices never fail on launch). Handles tracking loss, interruptions, and resets.
    /// </summary>
    public sealed class ARSessionManager : MonoBehaviour
    {
        [SerializeField] private ARSession arSession;

        private IDiagnosticLogger _logger;
        private bool _xrInitialized;

        public bool IsSessionActive { get; private set; }
        public bool IsTracking { get; private set; }

        public event Action<bool> TrackingChanged;
        public event Action<string> SessionError;

        public void Initialize(ARSession session, IDiagnosticLogger logger)
        {
            arSession = session;
            _logger = logger;
        }

        public void StartARSession()
        {
            StartCoroutine(StartSessionRoutine());
        }

        public void ResetARSession()
        {
            if (arSession != null)
            {
                arSession.Reset();
                _logger?.Info("ARSession", "ARSession reset completed.");
            }
        }

        public void StopAndDeinitializeAR()
        {
            ARSession.stateChanged -= OnARSessionStateChanged;

            if (arSession != null)
            {
                arSession.Reset();
                arSession.enabled = false;
            }

            if (_xrInitialized && XRGeneralSettings.Instance != null && XRGeneralSettings.Instance.Manager != null)
            {
                XRGeneralSettings.Instance.Manager.StopSubsystems();
                XRGeneralSettings.Instance.Manager.DeinitializeLoader();
                _xrInitialized = false;
            }

            IsSessionActive = false;
            IsTracking = false;
            _logger?.Info("ARSession", "AR subsystems stopped and deinitialized cleanly.");
        }

        private IEnumerator StartSessionRoutine()
        {
            if (XRGeneralSettings.Instance == null || XRGeneralSettings.Instance.Manager == null)
            {
                SessionError?.Invoke("XRGeneralSettings is not configured in ProjectSettings.");
                yield break;
            }

            if (!_xrInitialized)
            {
                yield return XRGeneralSettings.Instance.Manager.InitializeLoader();
                if (XRGeneralSettings.Instance.Manager.activeLoader == null)
                {
                    SessionError?.Invoke("Failed to initialize ARCore/ARKit XR loader.");
                    yield break;
                }

                XRGeneralSettings.Instance.Manager.StartSubsystems();
                _xrInitialized = true;
            }

            if (arSession != null)
            {
                arSession.enabled = true;
            }

            ARSession.stateChanged -= OnARSessionStateChanged;
            ARSession.stateChanged += OnARSessionStateChanged;
            IsSessionActive = true;
            _logger?.Info("ARSession", "ARSession active.");
        }

        private void OnARSessionStateChanged(ARSessionStateChangedEventArgs args)
        {
            bool tracking = args.state == ARSessionState.SessionTracking;
            if (tracking != IsTracking)
            {
                IsTracking = tracking;
                _logger?.Info("ARSession", $"ARSession state={args.state}, tracking={tracking}");
                TrackingChanged?.Invoke(tracking);
            }
        }

        private void OnDestroy()
        {
            StopAndDeinitializeAR();
        }
    }
}
