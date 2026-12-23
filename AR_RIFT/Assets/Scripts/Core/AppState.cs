// SPDX-License-Identifier: Apache-2.0
namespace ARRift.Core
{
    /// <summary>
    /// Explicit application and gameplay states for AR RIFT.
    /// Every transition must be validated through <see cref="GameStateMachine"/>.
    /// </summary>
    public enum AppState
    {
        Booting = 0,
        MainMenu = 1,
        CompatibilityCheck = 2,
        PermissionRequest = 3,
        Scanning = 4,
        PortalPlacement = 5,
        PortalActivation = 6,
        WorldPresentation = 7,
        CreatureIntroduction = 8,
        CreatureInteraction = 9,
        Paused = 10,
        TrackingLost = 11,
        Interrupted = 12,
        Exiting = 13
    }

    public enum ExperienceMode
    {
        None = 0,
        AR = 1,
        Simulation = 2
    }

    public enum GraphicsQualityTier
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    public enum CompatibilityStatus
    {
        Unknown = 0,
        Supported = 1,
        NeedsARCoreInstall = 2,
        UnsupportedFallbackToSimulation = 3,
        Checking = 4
    }

    public enum PermissionStatus
    {
        Unknown = 0,
        Granted = 1,
        Denied = 2,
        DeniedPermanently = 3,
        NotRequired = 4
    }
}
