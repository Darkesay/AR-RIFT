// SPDX-License-Identifier: Apache-2.0
using ARRift.Core;
using ARRift.Creature;
using ARRift.Diagnostics;
using ARRift.Portal;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ARRift.Gameplay
{
    /// <summary>
    /// Shared gameplay orchestrator executing the complete AR RIFT experience identically
    /// across both AR Mode and Simulation Mode via <see cref="IPlacementProvider"/>.
    /// </summary>
    public sealed class GameSessionController : MonoBehaviour
    {
        private GameStateMachine _stateMachine;
        private AppEvents _events;
        private IDeviceCompatibilityService _compat;
        private IPermissionService _permissions;
        private ISettingsService _settings;
        private IAudioService _audio;
        private IQualityService _quality;
        private IDiagnosticLogger _logger;
        private ErrorRecoveryController _recovery;
        private SessionCleanupCoordinator _cleanup;

        private IPlacementProvider _arProvider;
        private IPlacementProvider _simulationProvider;
        private IPlacementProvider _activeProvider;
        private PortalController _portal;
        private CreatureController _creature;
        private InputRouter _inputRouter;
        private Camera _activeCamera;

        private bool _isStartingMode;
        private ExperienceMode _requestedMode = ExperienceMode.None;

        public ExperienceMode ActiveMode => _activeProvider != null ? _activeProvider.Mode : ExperienceMode.None;
        public string ActiveModeLabel => _activeProvider != null ? _activeProvider.ModeLabel : "Not Active";
        public bool HasPlacedPortal => _portal != null && _portal.IsPlaced;
        public bool IsPortalActivated => _portal != null && _portal.IsActivated;

        public void Initialize(
            GameStateMachine stateMachine,
            AppEvents events,
            IDeviceCompatibilityService compat,
            IPermissionService permissions,
            ISettingsService settings,
            IAudioService audio,
            IQualityService quality,
            IDiagnosticLogger logger,
            ErrorRecoveryController recovery,
            IPlacementProvider arProvider,
            IPlacementProvider simulationProvider,
            PortalController portal,
            CreatureController creature,
            InputRouter inputRouter,
            Camera activeCamera)
        {
            _stateMachine = stateMachine;
            _events = events;
            _compat = compat;
            _permissions = permissions;
            _settings = settings;
            _audio = audio;
            _quality = quality;
            _logger = logger;
            _recovery = recovery;
            _arProvider = arProvider;
            _simulationProvider = simulationProvider;
            _portal = portal;
            _creature = creature;
            _inputRouter = inputRouter;
            _activeCamera = activeCamera;
            _cleanup = new SessionCleanupCoordinator(logger, events);

            WireEvents();
        }

        public void RequestStartARMode()
        {
            if (_isStartingMode) return;
            _isStartingMode = true;
            _requestedMode = ExperienceMode.AR;
            _audio?.PlayUiClick();
            _stateMachine.TryTransitionTo(AppState.CompatibilityCheck, "user_selected_ar");

            _compat.EvaluateCompatibility(status =>
            {
                _isStartingMode = false;
                if (status == CompatibilityStatus.Supported)
                {
                    ProceedToARPermissions();
                }
                else
                {
                    _recovery.HandleARInitializationFailure(_compat.DiagnosticReason);
                }
            });
        }

        public void RequestStartSimulationMode()
        {
            _isStartingMode = false;
            _requestedMode = ExperienceMode.Simulation;
            _audio?.PlayUiClick();
            _recovery?.ClearLastError();

            SwitchActiveProvider(_simulationProvider);
            _events.RaiseModeSelected(ExperienceMode.Simulation);
            _stateMachine.TryTransitionTo(AppState.Scanning, "enter_simulation_mode");
            _events.RaiseCaption("Simulation Mode active (virtual environment — not real AR). Tap the floor to place the portal.");
        }

        public void RetryARPermissionAndStart()
        {
            if (_requestedMode != ExperienceMode.AR)
            {
                return;
            }

            ProceedToARPermissions();
        }

        public void ConfirmActivatePortal()
        {
            if (_stateMachine.CurrentState != AppState.PortalPlacement || _portal == null || !_portal.IsPlaced)
            {
                return;
            }

            _audio?.PlayUiClick();
            _stateMachine.TryTransitionTo(AppState.PortalActivation, "player_confirmed_activation");
            _portal.SetReducedFlash(_settings.ReducedFlashEnabled);
            _audio?.PlayPortalActivation();
            _events.RaisePortalActivationStarted();
            _events.RaiseCaption("The rift tears open...");
            _portal.BeginActivation();
        }

        public void RestartSession()
        {
            _audio?.PlayUiClick();
            _cleanup.ExecuteCleanup(_activeProvider, _portal, _creature, _audio, shutdownProviderCompletely: false);
            _audio?.SetPaused(false);
            _stateMachine.TryTransitionTo(AppState.Scanning, "session_restart");
            _events.RaiseCaption(ActiveMode == ExperienceMode.Simulation
                ? "Simulation reset. Tap the virtual floor to place a new portal."
                : "Session reset. Scan a horizontal floor surface to place a new portal.");
        }

        public void ReturnToMainMenu()
        {
            _audio?.PlayUiClick();
            _stateMachine.TryTransitionTo(AppState.Exiting, "return_to_menu");
            _cleanup.ExecuteCleanup(_activeProvider, _portal, _creature, _audio, shutdownProviderCompletely: true);
            DetachActiveProviderEvents();
            _activeProvider = null;
            _requestedMode = ExperienceMode.None;
            _stateMachine.TryTransitionTo(AppState.MainMenu, "exit_complete");

            string activeScene = SceneManager.GetActiveScene().name;
            if (!string.Equals(activeScene, "MainMenu", System.StringComparison.Ordinal))
            {
                SceneManager.LoadScene("MainMenu");
            }
        }

        public void TogglePause(bool pause)
        {
            if (pause && !GameStateMachine.IsOverlayState(_stateMachine.CurrentState)
                && _stateMachine.CurrentState != AppState.MainMenu)
            {
                _audio?.SetPaused(true);
                _stateMachine.TryTransitionTo(AppState.Paused, "user_paused");
            }
            else if (!pause && _stateMachine.CurrentState == AppState.Paused)
            {
                _audio?.SetPaused(false);
                _stateMachine.ResumeFromOverlay("user_resumed");
            }
        }

        private void ProceedToARPermissions()
        {
            PermissionStatus current = _permissions.CheckCameraPermission();
            if (current == PermissionStatus.Granted || current == PermissionStatus.NotRequired)
            {
                EnterARScanning();
                return;
            }

            _stateMachine.TryTransitionTo(AppState.PermissionRequest, "camera_permission_needed");
            _permissions.RequestCameraPermission(result =>
            {
                if (result == PermissionStatus.Granted || result == PermissionStatus.NotRequired)
                {
                    EnterARScanning();
                }
                else
                {
                    _recovery.HandlePermissionDenied(result == PermissionStatus.DeniedPermanently);
                }
            });
        }

        private void EnterARScanning()
        {
            _recovery?.ClearLastError();
            SwitchActiveProvider(_arProvider);
            _events.RaiseModeSelected(ExperienceMode.AR);
            _stateMachine.TryTransitionTo(AppState.Scanning, "ar_ready");
            _events.RaiseCaption("Move your phone slowly to scan a flat floor surface.");
        }

        private void SwitchActiveProvider(IPlacementProvider nextProvider)
        {
            if (_activeProvider != null && _activeProvider != nextProvider)
            {
                DetachActiveProviderEvents();
                _activeProvider.ShutdownProvider();
            }

            _activeProvider = nextProvider;
            if (_activeProvider == null) return;

            _activeProvider.TrackingStabilityChanged += OnTrackingStabilityChanged;
            _activeProvider.SurfaceDetectionChanged += OnSurfaceDetectionChanged;
            _activeProvider.ProviderError += OnProviderError;
            _activeProvider.InitializeProvider();
        }

        private void DetachActiveProviderEvents()
        {
            if (_activeProvider == null) return;
            _activeProvider.TrackingStabilityChanged -= OnTrackingStabilityChanged;
            _activeProvider.SurfaceDetectionChanged -= OnSurfaceDetectionChanged;
            _activeProvider.ProviderError -= OnProviderError;
        }

        private void OnWorldTap(Vector2 screenPosition)
        {
            AppState state = _stateMachine.CurrentState;
            if (state == AppState.Scanning || state == AppState.PortalPlacement)
            {
                if (_activeProvider != null && _activeProvider.TryGetPlacementPose(screenPosition, out PlacementPose pose))
                {
                    bool firstPlacement = !_portal.IsPlaced;
                    _portal.PlaceOrReposition(pose);
                    _activeProvider.TryCreateOrMoveAnchor(pose, _portal.PortalTransform);

                    if (firstPlacement)
                    {
                        _stateMachine.TryTransitionTo(AppState.PortalPlacement, "portal_placed");
                        _events.RaisePortalPlaced(pose);
                        _events.RaiseCaption("Portal positioned. Tap again to reposition, or press Activate Rift.");
                    }
                    else
                    {
                        _events.RaisePortalRepositioned(pose);
                        _events.RaiseCaption("Portal repositioned. Press Activate Rift when ready.");
                    }
                    _portal.HidePlacementReticle();
                }
            }
            else if (state == AppState.CreatureInteraction && _creature != null && _activeCamera != null)
            {
                Ray ray = _activeCamera.ScreenPointToRay(screenPosition);
                if (Physics.Raycast(ray, out RaycastHit hit, 12f))
                {
                    if (hit.collider != null && hit.collider.CompareTag("CreatureRoot"))
                    {
                        if (_creature.TriggerInteraction(_activeCamera.transform.position))
                        {
                            _portal?.TriggerCreatureInteractionBurst(_creature.CreatureGameObject.transform.position);
                            string reactionCaption = CreatureInteractionDirector.GetCaptionForReaction("luminous_tail_flourish");
                            var director = _creature.CreatureGameObject.GetComponent<CreatureInteractionDirector>();
                            if (director != null)
                            {
                                reactionCaption = CreatureInteractionDirector.GetCaptionForReaction(director.LastReactionId);
                                _events.RaiseCreatureInteracted(director.LastReactionId);
                            }
                            else
                            {
                                _events.RaiseCreatureInteracted("player_tap");
                            }
                            _events.RaiseCaption(reactionCaption);
                        }
                    }
                }
            }
        }

        private void Update()
        {
            if (_stateMachine == null || _portal == null || _activeProvider == null)
            {
                return;
            }

            if (_stateMachine.CurrentState == AppState.Scanning && !_portal.IsPlaced)
            {
                Vector2 centerScreen = new Vector2(Screen.width * 0.5f, Screen.height * 0.45f);
                if (_activeProvider.TryGetPlacementPose(centerScreen, out PlacementPose previewPose))
                {
                    _portal.UpdatePlacementReticle(previewPose);
                }
                else
                {
                    _portal.HidePlacementReticle();
                }
            }
            else if (_stateMachine.CurrentState != AppState.PortalPlacement)
            {
                _portal.HidePlacementReticle();
            }
        }

        private void OnPortalWorldRevealed()
        {
            _audio?.StartPortalAmbience(_portal.PortalWorldOrigin);
            _stateMachine.TryTransitionTo(AppState.WorldPresentation, "world_revealed");
            _events.RaiseCaption("Another realm opens beyond the doorway...");
        }

        private void OnPortalActivationCompleted()
        {
            _events.RaisePortalActivated();
            _stateMachine.TryTransitionTo(AppState.CreatureIntroduction, "creature_intro");
            _events.RaiseCreatureIntroduced();
            _events.RaiseCaption("Something is approaching from inside the rift...");
            _creature.SpawnAndIntroduce(_portal);
        }

        private void OnCreatureEmergenceCompleted()
        {
            _events.RaiseCreatureEmerged();
            _stateMachine.TryTransitionTo(AppState.CreatureInteraction, "creature_emerged");
            _events.RaiseCaption("Tap the creature to interact!");
        }

        private void OnSurfaceDetectionChanged(bool detected)
        {
            if (detected && _stateMachine.CurrentState == AppState.Scanning && ActiveMode == ExperienceMode.AR)
            {
                _events.RaiseCaption("Surface detected! Tap the floor to place the upright portal.");
            }
        }

        private void OnTrackingStabilityChanged(bool stable)
        {
            if (ActiveMode != ExperienceMode.AR) return;
            if (!stable) _recovery.HandleTrackingLost();
            else _recovery.HandleTrackingRestored();
        }

        private void OnProviderError(string error)
        {
            _recovery.HandleARInitializationFailure(error);
        }

        private void WireEvents()
        {
            if (_inputRouter != null) _inputRouter.WorldTapReceived += OnWorldTap;
            if (_portal != null)
            {
                _portal.WorldRevealed += OnPortalWorldRevealed;
                _portal.ActivationCompleted += OnPortalActivationCompleted;
            }
            if (_creature != null)
            {
                _creature.EmergenceCompleted += OnCreatureEmergenceCompleted;
            }
            if (_settings != null)
            {
                _settings.SettingsChanged += OnSettingsChanged;
            }
        }

        private void OnSettingsChanged()
        {
            _audio?.ApplyVolumes(_settings.MusicVolume, _settings.SfxVolume, _settings.UiVolume);
            _portal?.SetReducedFlash(_settings.ReducedFlashEnabled);
            _quality?.ApplyQualityTier(_settings.QualityTier);
        }

        private void OnDestroy()
        {
            DetachActiveProviderEvents();
            if (_inputRouter != null) _inputRouter.WorldTapReceived -= OnWorldTap;
            if (_portal != null)
            {
                _portal.WorldRevealed -= OnPortalWorldRevealed;
                _portal.ActivationCompleted -= OnPortalActivationCompleted;
            }
            if (_creature != null)
            {
                _creature.EmergenceCompleted -= OnCreatureEmergenceCompleted;
            }
            if (_settings != null)
            {
                _settings.SettingsChanged -= OnSettingsChanged;
            }
        }
    }
}
