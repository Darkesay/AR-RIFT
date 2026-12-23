// SPDX-License-Identifier: Apache-2.0
using System;
using ARRift.Core;
using UnityEngine;

namespace ARRift.Simulation
{
    /// <summary>
    /// Virtual-floor implementation of <see cref="IPlacementProvider"/> for Simulation Mode.
    /// Shares the exact same PlacementPose contract and gameplay loop as ARPlacementProvider.
    /// </summary>
    public sealed class SimulationPlacementProvider : MonoBehaviour, IPlacementProvider
    {
        [SerializeField] private SimulationEnvironmentBuilder environmentBuilder;
        [SerializeField] private SimulationCameraController cameraController;
        [SerializeField] private Camera simulationCamera;

        private Transform _virtualAnchor;
        private IDiagnosticLogger _logger;

        public ExperienceMode Mode => ExperienceMode.Simulation;
        public bool IsInitialized { get; private set; }
        public bool IsTrackingStable => IsInitialized;
        public bool HasDetectedSurface => IsInitialized;
        public bool HasActiveAnchor => _virtualAnchor != null;
        public string ModeLabel => "Simulation Mode (Virtual Environment — Not Real AR)";

        public event Action<bool> TrackingStabilityChanged;
        public event Action<bool> SurfaceDetectionChanged;
        public event Action<string> ProviderError;

        public void Configure(
            SimulationEnvironmentBuilder builder,
            SimulationCameraController camCtrl,
            Camera cameraRef,
            IDiagnosticLogger logger)
        {
            environmentBuilder = builder;
            cameraController = camCtrl;
            simulationCamera = cameraRef;
            _logger = logger;
        }

        public void InitializeProvider()
        {
            if (IsInitialized) return;

            if (environmentBuilder != null)
            {
                environmentBuilder.BuildEnvironment();
            }

            if (cameraController != null)
            {
                cameraController.Initialize(simulationCamera);
                cameraController.SetControlsActive(true);
            }

            IsInitialized = true;
            SurfaceDetectionChanged?.Invoke(true);
            TrackingStabilityChanged?.Invoke(true);
            _logger?.Info("Simulation", "SimulationPlacementProvider active on virtual floor.");
        }

        public bool TryGetPlacementPose(Vector2 screenPosition, out PlacementPose pose)
        {
            pose = PlacementPose.Invalid;
            if (!IsInitialized || simulationCamera == null)
            {
                return false;
            }

            Ray ray = simulationCamera.ScreenPointToRay(screenPosition);
            Plane virtualFloor = new Plane(Vector3.up, Vector3.zero);

            if (virtualFloor.Raycast(ray, out float enter) && enter > 0.25f && enter < 14f)
            {
                Vector3 hitPoint = ray.GetPoint(enter);
                hitPoint.x = Mathf.Clamp(hitPoint.x, -3.5f, 3.5f);
                hitPoint.z = Mathf.Clamp(hitPoint.z, -3.5f, 3.5f);
                pose = PlacementPose.CreateUprightFacingViewer(hitPoint, simulationCamera.transform.position, "sim_floor");
                return true;
            }

            return false;
        }

        public bool TryCreateOrMoveAnchor(PlacementPose pose, Transform targetToAnchor)
        {
            if (!pose.IsValid || targetToAnchor == null)
            {
                return false;
            }

            if (_virtualAnchor == null)
            {
                _virtualAnchor = new GameObject("Simulation_PortalAnchor").transform;
            }

            _virtualAnchor.SetPositionAndRotation(pose.Position, pose.Rotation);
            targetToAnchor.SetParent(_virtualAnchor, true);
            targetToAnchor.SetPositionAndRotation(pose.Position, pose.Rotation);
            return true;
        }

        public void ReleaseAnchor()
        {
            if (_virtualAnchor != null)
            {
                for (int i = _virtualAnchor.childCount - 1; i >= 0; i--)
                {
                    _virtualAnchor.GetChild(i).SetParent(null, true);
                }

                Destroy(_virtualAnchor.gameObject);
                _virtualAnchor = null;
            }
        }

        public void ResetProvider()
        {
            ReleaseAnchor();
            cameraController?.ResetView();
            SurfaceDetectionChanged?.Invoke(IsInitialized);
        }

        public void ShutdownProvider()
        {
            ReleaseAnchor();
            cameraController?.SetControlsActive(false);
            environmentBuilder?.ClearEnvironment();
            IsInitialized = false;
            SurfaceDetectionChanged?.Invoke(false);
        }
    }
}
