// SPDX-License-Identifier: Apache-2.0
using System;
using System.Collections.Generic;

namespace ARRift.Core
{
    /// <summary>
    /// Strict finite state machine enforcing legal transitions across AR RIFT.
    /// Prevents duplicate activation, skipping permission/compatibility checks,
    /// or getting trapped in TrackingLost/Interrupted states.
    /// </summary>
    public sealed class GameStateMachine
    {
        private static readonly Dictionary<AppState, HashSet<AppState>> AllowedTransitions =
            new Dictionary<AppState, HashSet<AppState>>
            {
                [AppState.Booting] = new HashSet<AppState>
                {
                    AppState.MainMenu
                },
                [AppState.MainMenu] = new HashSet<AppState>
                {
                    AppState.CompatibilityCheck,
                    AppState.Scanning,
                    AppState.Exiting
                },
                [AppState.CompatibilityCheck] = new HashSet<AppState>
                {
                    AppState.MainMenu,
                    AppState.PermissionRequest,
                    AppState.Scanning,
                    AppState.Exiting
                },
                [AppState.PermissionRequest] = new HashSet<AppState>
                {
                    AppState.MainMenu,
                    AppState.Scanning,
                    AppState.Interrupted,
                    AppState.Exiting
                },
                [AppState.Scanning] = new HashSet<AppState>
                {
                    AppState.PortalPlacement,
                    AppState.Paused,
                    AppState.TrackingLost,
                    AppState.Interrupted,
                    AppState.Exiting,
                    AppState.MainMenu
                },
                [AppState.PortalPlacement] = new HashSet<AppState>
                {
                    AppState.Scanning,
                    AppState.PortalActivation,
                    AppState.Paused,
                    AppState.TrackingLost,
                    AppState.Interrupted,
                    AppState.Exiting,
                    AppState.MainMenu
                },
                [AppState.PortalActivation] = new HashSet<AppState>
                {
                    AppState.WorldPresentation,
                    AppState.Paused,
                    AppState.TrackingLost,
                    AppState.Interrupted,
                    AppState.Exiting,
                    AppState.MainMenu
                },
                [AppState.WorldPresentation] = new HashSet<AppState>
                {
                    AppState.CreatureIntroduction,
                    AppState.Paused,
                    AppState.TrackingLost,
                    AppState.Interrupted,
                    AppState.Exiting,
                    AppState.MainMenu
                },
                [AppState.CreatureIntroduction] = new HashSet<AppState>
                {
                    AppState.CreatureInteraction,
                    AppState.Paused,
                    AppState.TrackingLost,
                    AppState.Interrupted,
                    AppState.Exiting,
                    AppState.MainMenu
                },
                [AppState.CreatureInteraction] = new HashSet<AppState>
                {
                    AppState.PortalPlacement,
                    AppState.Scanning,
                    AppState.Paused,
                    AppState.TrackingLost,
                    AppState.Interrupted,
                    AppState.Exiting,
                    AppState.MainMenu
                },
                [AppState.Paused] = new HashSet<AppState>
                {
                    AppState.Scanning,
                    AppState.PortalPlacement,
                    AppState.PortalActivation,
                    AppState.WorldPresentation,
                    AppState.CreatureIntroduction,
                    AppState.CreatureInteraction,
                    AppState.TrackingLost,
                    AppState.Interrupted,
                    AppState.Exiting,
                    AppState.MainMenu
                },
                [AppState.TrackingLost] = new HashSet<AppState>
                {
                    AppState.Scanning,
                    AppState.PortalPlacement,
                    AppState.PortalActivation,
                    AppState.WorldPresentation,
                    AppState.CreatureIntroduction,
                    AppState.CreatureInteraction,
                    AppState.Paused,
                    AppState.Interrupted,
                    AppState.Exiting,
                    AppState.MainMenu
                },
                [AppState.Interrupted] = new HashSet<AppState>
                {
                    AppState.MainMenu,
                    AppState.PermissionRequest,
                    AppState.Scanning,
                    AppState.PortalPlacement,
                    AppState.PortalActivation,
                    AppState.WorldPresentation,
                    AppState.CreatureIntroduction,
                    AppState.CreatureInteraction,
                    AppState.TrackingLost,
                    AppState.Paused,
                    AppState.Exiting
                },
                [AppState.Exiting] = new HashSet<AppState>
                {
                    AppState.MainMenu
                }
            };

        public AppState CurrentState { get; private set; }
        public AppState PreviousState { get; private set; }
        public AppState StateBeforeOverlay { get; private set; }

        public event Action<AppState, AppState, string> StateChanged;
        public event Action<AppState, AppState, string> TransitionRejected;

        public GameStateMachine(AppState initialState = AppState.Booting)
        {
            CurrentState = initialState;
            PreviousState = initialState;
            StateBeforeOverlay = initialState;
        }

        public bool CanTransitionTo(AppState targetState)
        {
            if (targetState == CurrentState)
            {
                return false;
            }

            return AllowedTransitions.TryGetValue(CurrentState, out HashSet<AppState> allowed)
                && allowed.Contains(targetState);
        }

        public bool TryTransitionTo(AppState targetState, string reason = "")
        {
            if (!CanTransitionTo(targetState))
            {
                TransitionRejected?.Invoke(CurrentState, targetState, reason);
                return false;
            }

            if (IsOverlayState(targetState) && !IsOverlayState(CurrentState))
            {
                StateBeforeOverlay = CurrentState;
            }

            PreviousState = CurrentState;
            CurrentState = targetState;
            StateChanged?.Invoke(PreviousState, CurrentState, reason);
            return true;
        }

        public bool ResumeFromOverlay(string reason = "resumed")
        {
            if (!IsOverlayState(CurrentState))
            {
                return false;
            }

            AppState restoreTarget = IsOverlayState(StateBeforeOverlay)
                ? AppState.MainMenu
                : StateBeforeOverlay;

            return TryTransitionTo(restoreTarget, reason);
        }

        public void ForceResetToMainMenu(string reason = "force_reset")
        {
            if (CurrentState == AppState.MainMenu)
            {
                return;
            }

            PreviousState = CurrentState;
            CurrentState = AppState.MainMenu;
            StateBeforeOverlay = AppState.MainMenu;
            StateChanged?.Invoke(PreviousState, CurrentState, reason);
        }

        public static bool IsOverlayState(AppState state)
        {
            return state == AppState.Paused
                || state == AppState.TrackingLost
                || state == AppState.Interrupted;
        }
    }
}
