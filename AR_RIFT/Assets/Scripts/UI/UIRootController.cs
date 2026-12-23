// SPDX-License-Identifier: Apache-2.0
using ARRift.Core;
using ARRift.Diagnostics;
using ARRift.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace ARRift.UI
{
    /// <summary>
    /// Root UI presenter switching panels strictly from <see cref="GameStateMachine"/> state changes.
    /// Ensures AR Mode and Simulation Mode are clearly distinguished and safety warnings are shown.
    /// </summary>
    public sealed class UIRootController : MonoBehaviour
    {
        [Header("Screen Panels")]
        [SerializeField] private GameObject bootPanel;
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject compatibilityPanel;
        [SerializeField] private GameObject safetyWarningPanel;
        [SerializeField] private GameObject permissionPanel;
        [SerializeField] private GameObject gameplayHudPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject trackingLostPanel;
        [SerializeField] private GameObject errorFallbackPanel;

        [Header("HUD Elements")]
        [SerializeField] private Text modeBadgeText;
        [SerializeField] private Text statusInstructionText;
        [SerializeField] private Text errorBodyText;
        [SerializeField] private Button activatePortalButton;
        [SerializeField] private SettingsUIController settingsUi;
        [SerializeField] private CaptionOverlay captionOverlay;

        private GameStateMachine _stateMachine;
        private GameSessionController _session;
        private ISettingsService _settings;
        private ErrorRecoveryController _recovery;

        public void Initialize(
            GameStateMachine stateMachine,
            GameSessionController session,
            ISettingsService settings,
            IDiagnosticLogger logger,
            IDeviceCompatibilityService compat,
            AppEvents events,
            ErrorRecoveryController recovery)
        {
            _stateMachine = stateMachine;
            _session = session;
            _settings = settings;
            _recovery = recovery;

            if (settingsUi != null)
            {
                settingsUi.Initialize(settings, logger, compat != null && compat.IsGyroscopeSupported);
            }

            if (captionOverlay != null)
            {
                captionOverlay.Initialize(settings, events);
            }

            _stateMachine.StateChanged += OnStateChanged;
            if (_recovery != null)
            {
                _recovery.RecoveryPromptRequested += OnRecoveryPrompt;
            }

            ApplyStateVisuals(_stateMachine.CurrentState);
        }

        private void Start()
        {
            if (_stateMachine != null)
            {
                return;
            }

            if (ServiceLocator.TryResolve(out GameStateMachine sm)
                && ServiceLocator.TryResolve(out ISettingsService settings))
            {
                ServiceLocator.TryResolve(out IDiagnosticLogger logger);
                ServiceLocator.TryResolve(out IDeviceCompatibilityService compat);
                ServiceLocator.TryResolve(out AppEvents events);
                ServiceLocator.TryResolve(out ErrorRecoveryController recovery);
                GameSessionController session = FindFirstObjectByType<GameSessionController>();
                Initialize(sm, session, settings, logger, compat, events, recovery);
            }
        }

        public void OnClickStartAR()
        {
            if (_settings != null && !_settings.HasAcceptedARSafetyWarning)
            {
                if (safetyWarningPanel != null) safetyWarningPanel.SetActive(true);
                return;
            }

            _session?.RequestStartARMode();
        }

        public void OnAcceptARSafetyWarning()
        {
            if (_settings != null)
            {
                _settings.HasAcceptedARSafetyWarning = true;
                _settings.Save();
            }

            if (safetyWarningPanel != null) safetyWarningPanel.SetActive(false);
            _session?.RequestStartARMode();
        }

        public void OnClickStartSimulation() => _session?.RequestStartSimulationMode();
        public void OnClickActivatePortal() => _session?.ConfirmActivatePortal();
        public void OnClickRestart() => _session?.RestartSession();
        public void OnClickPause() => _session?.TogglePause(true);
        public void OnClickResume() => _session?.TogglePause(false);
        public void OnClickMainMenu() => _session?.ReturnToMainMenu();
        public void OnClickOpenSettings() => settingsUi?.SetOpen(true);
        public void OnClickRetryPermission() => _session?.RetryARPermissionAndStart();

        private void OnStateChanged(AppState previous, AppState current, string reason)
        {
            ApplyStateVisuals(current);
        }

        private void OnRecoveryPrompt(string message, bool suggestSimulation)
        {
            if (errorBodyText != null) errorBodyText.text = message;
            if (errorFallbackPanel != null) errorFallbackPanel.SetActive(true);
        }

        private void ApplyStateVisuals(AppState state)
        {
            SetActive(bootPanel, state == AppState.Booting);
            SetActive(mainMenuPanel, state == AppState.MainMenu);
            SetActive(compatibilityPanel, state == AppState.CompatibilityCheck);
            SetActive(permissionPanel, state == AppState.PermissionRequest);
            SetActive(pausePanel, state == AppState.Paused);
            SetActive(trackingLostPanel, state == AppState.TrackingLost);

            bool inGameplay = state == AppState.Scanning
                || state == AppState.PortalPlacement
                || state == AppState.PortalActivation
                || state == AppState.WorldPresentation
                || state == AppState.CreatureIntroduction
                || state == AppState.CreatureInteraction;
            SetActive(gameplayHudPanel, inGameplay);

            if (state == AppState.MainMenu)
            {
                SetActive(errorFallbackPanel, false);
                SetActive(safetyWarningPanel, false);
            }

            if (activatePortalButton != null)
            {
                activatePortalButton.gameObject.SetActive(state == AppState.PortalPlacement);
            }

            if (modeBadgeText != null && _session != null)
            {
                modeBadgeText.text = _session.ActiveMode == ExperienceMode.Simulation
                    ? "SIMULATION MODE (NOT REAL AR)"
                    : "AR MODE";
            }

            if (statusInstructionText != null)
            {
                statusInstructionText.text = state switch
                {
                    AppState.Scanning => "Scan floor & tap to place upright portal",
                    AppState.PortalPlacement => "Tap floor to adjust, then Activate Rift",
                    AppState.PortalActivation => "Opening dimensional rift...",
                    AppState.WorldPresentation => "Look inside the portal for genuine 3D depth",
                    AppState.CreatureIntroduction => "Creature approaching doorway...",
                    AppState.CreatureInteraction => "Tap the creature to interact",
                    _ => string.Empty
                };
            }
        }

        private static void SetActive(GameObject go, bool active)
        {
            if (go != null) go.SetActive(active);
        }

        private void OnDestroy()
        {
            if (_stateMachine != null) _stateMachine.StateChanged -= OnStateChanged;
            if (_recovery != null) _recovery.RecoveryPromptRequested -= OnRecoveryPrompt;
        }
    }
}
