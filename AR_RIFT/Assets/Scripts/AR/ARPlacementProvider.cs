// SPDX-License-Identifier: Apache-2.0
// Anchor lifecycle adapted from Unity-Technologies/arfoundation-samples (ARPlaceAnchor.cs,
// commit 16489599d11baf15548b1d8b632bc455c65e07ca, Unity Companion License).
using System;
using System.Collections.Generic;
using ARRift.Core;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARRift.AR
{
    /// <summary>
    /// Real-world AR Foundation 6.x implementation of <see cref="IPlacementProvider"/>.
    /// Uses descriptor-checked AttachAnchor(plane, pose) or TryAddAnchorAsync(pose),
    /// tracks externally removed anchors via trackablesChanged, and cleanly removes anchors via TryRemoveAnchor.
    /// </summary>
    public sealed class ARPlacementProvider : MonoBehaviour, IPlacementProvider
    {
        [SerializeField] private ARSessionManager sessionManager;
        [SerializeField] private ARPlaneManager planeManager;
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private ARAnchorManager anchorManager;
        [SerializeField] private Camera arCamera;

        private readonly List<ARRaycastHit> _raycastHits = new List<ARRaycastHit>();
        private ARAnchor _activeAnchor;
        private ARPlane _lastHitPlane;
        private TrackableId _activeAnchorId;
        private IDiagnosticLogger _logger;
        private bool _hasDetectedPlane;
        private bool _anchorCreateInFlight;

        public ExperienceMode Mode => ExperienceMode.AR;
        public bool IsInitialized { get; private set; }
        public bool IsTrackingStable => sessionManager != null && sessionManager.IsTracking;
        public bool HasDetectedSurface => _hasDetectedPlane;
        public bool HasActiveAnchor => _activeAnchor != null;
        public string ModeLabel => "AR Mode (ARCore/ARKit)";

        public event Action<bool> TrackingStabilityChanged;
        public event Action<bool> SurfaceDetectionChanged;
        public event Action<string> ProviderError;

        public void Configure(
            ARSessionManager session,
            ARPlaneManager planes,
            ARRaycastManager raycast,
            ARAnchorManager anchors,
            Camera cameraRef,
            IDiagnosticLogger logger)
        {
            sessionManager = session;
            planeManager = planes;
            raycastManager = raycast;
            anchorManager = anchors;
            arCamera = cameraRef;
            _logger = logger;
        }

        public void InitializeProvider()
        {
            if (IsInitialized) return;

            if (sessionManager != null)
            {
                sessionManager.TrackingChanged += OnTrackingChanged;
                sessionManager.SessionError += OnSessionError;
                sessionManager.StartARSession();
            }

            if (planeManager != null)
            {
                planeManager.requestedDetectionMode = PlaneDetectionMode.Horizontal;
                planeManager.trackablesChanged.AddListener(OnPlanesChanged);
            }

            if (anchorManager != null)
            {
                anchorManager.trackablesChanged.AddListener(OnAnchorsChanged);
            }

            IsInitialized = true;
            _logger?.Info("ARPlacement", "ARPlacementProvider initialized (AR Foundation 6.x AttachAnchor/TryAddAnchorAsync).");
        }

        public bool TryGetPlacementPose(Vector2 screenPosition, out PlacementPose pose)
        {
            pose = PlacementPose.Invalid;
            if (!IsInitialized || raycastManager == null || arCamera == null)
            {
                return false;
            }

            _raycastHits.Clear();
            if (!raycastManager.Raycast(screenPosition, _raycastHits, TrackableType.PlaneWithinPolygon))
            {
                return false;
            }

            ARRaycastHit hit = _raycastHits[0];
            Vector3 up = hit.pose.rotation * Vector3.up;
            if (!PlacementPose.IsHorizontalFloorNormal(up, 22f))
            {
                return false;
            }

            _lastHitPlane = hit.trackable as ARPlane;
            pose = PlacementPose.CreateUprightFacingViewer(
                hit.pose.position,
                arCamera.transform.position,
                hit.trackableId.ToString());
            return true;
        }

        public bool TryCreateOrMoveAnchor(PlacementPose pose, Transform targetToAnchor)
        {
            if (!pose.IsValid || targetToAnchor == null || _anchorCreateInFlight)
            {
                return false;
            }

            ReleaseAnchor();
            Pose unityPose = new Pose(pose.Position, pose.Rotation);

            if (anchorManager != null && anchorManager.descriptor != null)
            {
                if (anchorManager.descriptor.supportsTrackableAttachments && _lastHitPlane != null)
                {
                    ARAnchor attached = anchorManager.AttachAnchor(_lastHitPlane, unityPose);
                    if (attached != null)
                    {
                        BindAnchor(attached, unityPose, targetToAnchor);
                        return true;
                    }
                }

                CreateAnchorAsync(unityPose, targetToAnchor);
                return true;
            }

            targetToAnchor.SetPositionAndRotation(pose.Position, pose.Rotation);
            return true;
        }

        private async void CreateAnchorAsync(Pose unityPose, Transform targetToAnchor)
        {
            _anchorCreateInFlight = true;
            try
            {
                var result = await anchorManager.TryAddAnchorAsync(unityPose);
                if (this == null || targetToAnchor == null)
                {
                    return;
                }

                if (result.status.IsSuccess() && result.value != null)
                {
                    BindAnchor(result.value, unityPose, targetToAnchor);
                }
                else
                {
                    targetToAnchor.SetPositionAndRotation(unityPose.position, unityPose.rotation);
                    _logger?.Warning("ARPlacement", $"TryAddAnchorAsync did not succeed ({result.status}); placed using world pose.");
                }
            }
            catch (Exception ex)
            {
                _logger?.Error("ARPlacement", $"TryAddAnchorAsync exception: {ex.Message}");
                ProviderError?.Invoke(ex.Message);
            }
            finally
            {
                _anchorCreateInFlight = false;
            }
        }

        private void BindAnchor(ARAnchor anchor, Pose unityPose, Transform targetToAnchor)
        {
            _activeAnchor = anchor;
            _activeAnchorId = anchor.trackableId;
            targetToAnchor.SetParent(_activeAnchor.transform, true);
            targetToAnchor.SetPositionAndRotation(unityPose.position, unityPose.rotation);
            _logger?.Info("ARPlacement", $"Bound ARAnchor {_activeAnchorId} at {unityPose.position}.");
        }

        public void ReleaseAnchor()
        {
            if (_activeAnchor == null)
            {
                return;
            }

            for (int i = _activeAnchor.transform.childCount - 1; i >= 0; i--)
            {
                _activeAnchor.transform.GetChild(i).SetParent(null, true);
            }

            bool removedByManager = anchorManager != null && anchorManager.TryRemoveAnchor(_activeAnchor);
            if (!removedByManager && _activeAnchor != null)
            {
                Destroy(_activeAnchor.gameObject);
            }

            _activeAnchor = null;
            _activeAnchorId = TrackableId.invalidId;
            _logger?.Info("ARPlacement", "Released active ARAnchor.");
        }

        public void ResetProvider()
        {
            ReleaseAnchor();
            _lastHitPlane = null;
            _hasDetectedPlane = false;
            SurfaceDetectionChanged?.Invoke(false);
            sessionManager?.ResetARSession();
        }

        public void ShutdownProvider()
        {
            ReleaseAnchor();

            if (planeManager != null)
            {
                planeManager.trackablesChanged.RemoveListener(OnPlanesChanged);
            }

            if (anchorManager != null)
            {
                anchorManager.trackablesChanged.RemoveListener(OnAnchorsChanged);
            }

            if (sessionManager != null)
            {
                sessionManager.TrackingChanged -= OnTrackingChanged;
                sessionManager.SessionError -= OnSessionError;
                sessionManager.StopAndDeinitializeAR();
            }

            _lastHitPlane = null;
            _hasDetectedPlane = false;
            IsInitialized = false;
        }

        private void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
        {
            bool hasPlanes = planeManager != null && planeManager.trackables.count > 0;
            if (hasPlanes != _hasDetectedPlane)
            {
                _hasDetectedPlane = hasPlanes;
                SurfaceDetectionChanged?.Invoke(hasPlanes);
            }
        }

        private void OnAnchorsChanged(ARTrackablesChangedEventArgs<ARAnchor> args)
        {
            if (_activeAnchor == null) return;
            foreach (var removed in args.removed)
            {
                if (removed.Key == _activeAnchorId)
                {
                    _activeAnchor = null;
                    _activeAnchorId = TrackableId.invalidId;
                    _logger?.Warning("ARPlacement", "Active ARAnchor removed externally by AR session.");
                }
            }
        }

        private void OnTrackingChanged(bool tracking) => TrackingStabilityChanged?.Invoke(tracking);
        private void OnSessionError(string error) => ProviderError?.Invoke(error);

        private void OnDestroy()
        {
            if (IsInitialized)
            {
                ShutdownProvider();
            }
        }
    }
}
