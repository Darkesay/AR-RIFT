// SPDX-License-Identifier: Apache-2.0
using ARRift.AR;
using ARRift.Audio;
using ARRift.Core;
using ARRift.Creature;
using ARRift.Diagnostics;
using ARRift.Portal;
using ARRift.Settings;
using ARRift.Simulation;
using UnityEngine;

namespace ARRift.Gameplay
{
    /// <summary>
    /// Application composition root. Boots services cleanly, handles OS pause/resume interruptions,
    /// and prevents duplicate bootstraps across scene reloads.
    /// </summary>
    public sealed class AppBootstrap : MonoBehaviour
    {
        [Header("Configurable ScriptableObjects")]
        [SerializeField] private PortalConfigSO portalConfig;
        [SerializeField] private CreatureConfigSO creatureConfig;
        [SerializeField] private ExperienceMode autoStartMode = ExperienceMode.None;

        [Header("Scene References")]
        [SerializeField] private Camera mainCamera;
        [SerializeField] private AudioService audioService;
        [SerializeField] private PerformanceMonitor performanceMonitor;
        [SerializeField] private ARCompatibilityService compatibilityService;
        [SerializeField] private AndroidPermissionService permissionService;
        [SerializeField] private ARPlacementProvider arPlacementProvider;
        [SerializeField] private SimulationPlacementProvider simulationPlacementProvider;
        [SerializeField] private PortalController portalController;
        [SerializeField] private CreatureController creatureController;
        [SerializeField] private InputRouter inputRouter;
        [SerializeField] private GameSessionController sessionController;

        public GameStateMachine StateMachine { get; private set; }
        public AppEvents Events { get; private set; }
        public IDiagnosticLogger Logger { get; private set; }
        public ISettingsService Settings { get; private set; }
        public ErrorRecoveryController Recovery { get; private set; }

        private void Awake()
        {
            Logger = new DiagnosticLogger(true);
            Events = new AppEvents();
            StateMachine = new GameStateMachine(AppState.Booting);
            Settings = new SettingsService(null, Logger);
            Settings.Load();
            Recovery = new ErrorRecoveryController(StateMachine, Logger, Events);

            if (portalConfig == null) portalConfig = ScriptableObject.CreateInstance<PortalConfigSO>();
            if (creatureConfig == null) creatureConfig = ScriptableObject.CreateInstance<CreatureConfigSO>();

            ServiceLocator.Clear();
            ServiceLocator.Register(StateMachine);
            ServiceLocator.Register(Events);
            ServiceLocator.Register(Logger);
            ServiceLocator.Register(Settings);
            ServiceLocator.Register(Recovery);

            if (performanceMonitor != null)
            {
                performanceMonitor.Initialize(Logger, Settings.QualityTier);
                ServiceLocator.Register<IQualityService>(performanceMonitor);
            }

            if (audioService != null)
            {
                audioService.ApplyVolumes(Settings.MusicVolume, Settings.SfxVolume, Settings.UiVolume);
                ServiceLocator.Register<IAudioService>(audioService);
            }

            if (compatibilityService != null)
            {
                compatibilityService.Initialize(Logger);
                ServiceLocator.Register<IDeviceCompatibilityService>(compatibilityService);
            }

            if (permissionService != null)
            {
                permissionService.Initialize(Logger);
                ServiceLocator.Register<IPermissionService>(permissionService);
            }

            if (portalController != null)
            {
                portalController.Initialize(portalConfig, Settings.ReducedFlashEnabled, Logger);
            }

            if (creatureController != null)
            {
                creatureController.Initialize(creatureConfig, audioService);
            }

            if (sessionController != null)
            {
                sessionController.Initialize(
                    StateMachine,
                    Events,
                    compatibilityService,
                    permissionService,
                    Settings,
                    audioService,
                    performanceMonitor,
                    Logger,
                    Recovery,
                    arPlacementProvider,
                    simulationPlacementProvider,
                    portalController,
                    creatureController,
                    inputRouter,
                    mainCamera);
            }

            Logger.Info("Bootstrap", "AR RIFT bootstrap complete.");
            StateMachine.TryTransitionTo(AppState.MainMenu, "boot_complete");
        }

        private void Start()
        {
            if (sessionController == null)
            {
                return;
            }

            if (autoStartMode == ExperienceMode.AR)
            {
                sessionController.RequestStartARMode();
            }
            else if (autoStartMode == ExperienceMode.Simulation)
            {
                sessionController.RequestStartSimulationMode();
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (StateMachine == null) return;

            if (pauseStatus)
            {
                audioService?.SetPaused(true);
                if (StateMachine.CurrentState != AppState.MainMenu && !GameStateMachine.IsOverlayState(StateMachine.CurrentState))
                {
                    StateMachine.TryTransitionTo(AppState.Interrupted, "app_backgrounded");
                }
            }
            else
            {
                permissionService?.CheckCameraPermission();
                audioService?.SetPaused(false);
                if (StateMachine.CurrentState == AppState.Interrupted)
                {
                    StateMachine.ResumeFromOverlay("app_resumed");
                }
            }
        }

        private void OnDestroy()
        {
            Events?.ClearAllSubscribers();
            ServiceLocator.Clear();
        }
    }
}
