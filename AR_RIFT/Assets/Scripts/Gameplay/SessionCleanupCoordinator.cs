// SPDX-License-Identifier: Apache-2.0
using ARRift.Core;
using ARRift.Creature;
using ARRift.Portal;

namespace ARRift.Gameplay
{
    /// <summary>
    /// Guarantees complete session teardown on restart, mode switch, or exit to Main Menu:
    /// destroys stale anchors, clears creature & portal, stops/releases audio, resets provider.
    /// </summary>
    public sealed class SessionCleanupCoordinator
    {
        private readonly IDiagnosticLogger _logger;
        private readonly AppEvents _events;

        public SessionCleanupCoordinator(IDiagnosticLogger logger, AppEvents events)
        {
            _logger = logger;
            _events = events;
        }

        public void ExecuteCleanup(
            IPlacementProvider activeProvider,
            PortalController portalController,
            CreatureController creatureController,
            IAudioService audioService,
            bool shutdownProviderCompletely)
        {
            creatureController?.ClearCreature();
            portalController?.ClearPortal();
            audioService?.StopAllAndRelease();

            if (activeProvider != null)
            {
                activeProvider.ReleaseAnchor();
                if (shutdownProviderCompletely)
                {
                    activeProvider.ShutdownProvider();
                }
                else
                {
                    activeProvider.ResetProvider();
                }
            }

            _logger?.Info("Cleanup", $"Session cleanup complete (fullShutdown={shutdownProviderCompletely}).");
            _events?.RaiseSessionCleanedUp();
        }
    }
}
