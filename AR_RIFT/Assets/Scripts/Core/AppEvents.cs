// SPDX-License-Identifier: Apache-2.0
using System;

namespace ARRift.Core
{
    /// <summary>
    /// Strongly typed gameplay events shared by AR and Simulation modes.
    /// </summary>
    public sealed class AppEvents
    {
        public event Action<ExperienceMode> ModeSelected;
        public event Action<PlacementPose> PortalPlaced;
        public event Action<PlacementPose> PortalRepositioned;
        public event Action PortalActivationStarted;
        public event Action PortalActivated;
        public event Action CreatureIntroduced;
        public event Action CreatureEmerged;
        public event Action<string> CreatureInteracted;
        public event Action<string> CaptionRequested;
        public event Action<string> FatalErrorOccurred;
        public event Action SessionCleanedUp;

        public void RaiseModeSelected(ExperienceMode mode) => ModeSelected?.Invoke(mode);
        public void RaisePortalPlaced(PlacementPose pose) => PortalPlaced?.Invoke(pose);
        public void RaisePortalRepositioned(PlacementPose pose) => PortalRepositioned?.Invoke(pose);
        public void RaisePortalActivationStarted() => PortalActivationStarted?.Invoke();
        public void RaisePortalActivated() => PortalActivated?.Invoke();
        public void RaiseCreatureIntroduced() => CreatureIntroduced?.Invoke();
        public void RaiseCreatureEmerged() => CreatureEmerged?.Invoke();
        public void RaiseCreatureInteracted(string reactionId) => CreatureInteracted?.Invoke(reactionId);
        public void RaiseCaption(string text) => CaptionRequested?.Invoke(text);
        public void RaiseFatalError(string message) => FatalErrorOccurred?.Invoke(message);
        public void RaiseSessionCleanedUp() => SessionCleanedUp?.Invoke();

        public void ClearAllSubscribers()
        {
            ModeSelected = null;
            PortalPlaced = null;
            PortalRepositioned = null;
            PortalActivationStarted = null;
            PortalActivated = null;
            CreatureIntroduced = null;
            CreatureEmerged = null;
            CreatureInteracted = null;
            CaptionRequested = null;
            FatalErrorOccurred = null;
            SessionCleanedUp = null;
        }
    }
}
