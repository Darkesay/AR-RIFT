// SPDX-License-Identifier: Apache-2.0
using System;
using ARRift.Core;

namespace ARRift.Diagnostics
{
    /// <summary>
    /// Deterministic recovery controller ensuring the player is never trapped by tracking loss,
    /// camera permission denial, AR session failure, or OS interruptions.
    /// </summary>
    public sealed class ErrorRecoveryController
    {
        private readonly GameStateMachine _stateMachine;
        private readonly IDiagnosticLogger _logger;
        private readonly AppEvents _events;

        public string LastErrorMessage { get; private set; } = string.Empty;
        public bool ShouldSuggestSimulationFallback { get; private set; }

        public event Action<string, bool> RecoveryPromptRequested;

        public ErrorRecoveryController(GameStateMachine stateMachine, IDiagnosticLogger logger, AppEvents events)
        {
            _stateMachine = stateMachine;
            _logger = logger;
            _events = events;
        }

        public void HandleARInitializationFailure(string reason)
        {
            LastErrorMessage = string.IsNullOrWhiteSpace(reason)
                ? "AR tracking could not start on this device."
                : reason;
            ShouldSuggestSimulationFallback = true;
            _logger?.Error("Recovery", $"AR init failed: {LastErrorMessage}");
            _events?.RaiseCaption("AR unavailable — you can switch to Simulation Mode.");
            RecoveryPromptRequested?.Invoke(LastErrorMessage, true);
        }

        public void HandlePermissionDenied(bool permanentlyDenied)
        {
            LastErrorMessage = permanentlyDenied
                ? "Camera permission is disabled in Android settings. Open Settings to enable AR Mode, or play in Simulation Mode."
                : "Camera permission is required for AR Mode. You can retry or continue in Simulation Mode.";
            ShouldSuggestSimulationFallback = true;
            _logger?.Warning("Recovery", $"Camera permission denied (permanent={permanentlyDenied}).");
            RecoveryPromptRequested?.Invoke(LastErrorMessage, true);
        }

        public void HandleTrackingLost()
        {
            _logger?.Warning("Recovery", "Tracking lost — pausing interactive placement.");
            _events?.RaiseCaption("Tracking lost — move slowly to regain your view.");
            _stateMachine.TryTransitionTo(AppState.TrackingLost, "tracking_lost");
        }

        public void HandleTrackingRestored()
        {
            if (_stateMachine.CurrentState != AppState.TrackingLost)
            {
                return;
            }

            _logger?.Info("Recovery", "Tracking restored — resuming previous state.");
            _events?.RaiseCaption("Tracking restored.");
            _stateMachine.ResumeFromOverlay("tracking_restored");
        }

        public void ClearLastError()
        {
            LastErrorMessage = string.Empty;
            ShouldSuggestSimulationFallback = false;
        }
    }
}
