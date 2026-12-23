// SPDX-License-Identifier: Apache-2.0
using ARRift.Core;
using NUnit.Framework;

namespace ARRift.Tests.EditMode
{
    public sealed class GameStateMachineTests
    {
        [Test]
        public void Booting_OnlyTransitionsToMainMenu()
        {
            var sm = new GameStateMachine(AppState.Booting);
            Assert.IsFalse(sm.TryTransitionTo(AppState.Scanning));
            Assert.IsFalse(sm.TryTransitionTo(AppState.PortalActivation));
            Assert.IsTrue(sm.TryTransitionTo(AppState.MainMenu, "boot_done"));
            Assert.AreEqual(AppState.MainMenu, sm.CurrentState);
        }

        [Test]
        public void FullGameplayLoop_LegalTransitionsSucceed()
        {
            var sm = new GameStateMachine(AppState.Booting);
            Assert.IsTrue(sm.TryTransitionTo(AppState.MainMenu));
            Assert.IsTrue(sm.TryTransitionTo(AppState.CompatibilityCheck));
            Assert.IsTrue(sm.TryTransitionTo(AppState.PermissionRequest));
            Assert.IsTrue(sm.TryTransitionTo(AppState.Scanning));
            Assert.IsTrue(sm.TryTransitionTo(AppState.PortalPlacement));
            Assert.IsTrue(sm.TryTransitionTo(AppState.PortalActivation));
            Assert.IsTrue(sm.TryTransitionTo(AppState.WorldPresentation));
            Assert.IsTrue(sm.TryTransitionTo(AppState.CreatureIntroduction));
            Assert.IsTrue(sm.TryTransitionTo(AppState.CreatureInteraction));
            Assert.IsTrue(sm.TryTransitionTo(AppState.Exiting));
            Assert.IsTrue(sm.TryTransitionTo(AppState.MainMenu));
        }

        [Test]
        public void OverlayTrackingLost_ResumesPreviousActiveState()
        {
            var sm = new GameStateMachine(AppState.PortalPlacement);
            Assert.IsTrue(sm.TryTransitionTo(AppState.TrackingLost));
            Assert.AreEqual(AppState.TrackingLost, sm.CurrentState);
            Assert.IsTrue(sm.ResumeFromOverlay("tracking_restored"));
            Assert.AreEqual(AppState.PortalPlacement, sm.CurrentState);
        }

        [Test]
        public void RejectedTransition_RaisesEventAndKeepsState()
        {
            var sm = new GameStateMachine(AppState.Scanning);
            bool rejected = false;
            sm.TransitionRejected += (_, __, ___) => rejected = true;

            Assert.IsFalse(sm.TryTransitionTo(AppState.CreatureInteraction));
            Assert.IsTrue(rejected);
            Assert.AreEqual(AppState.Scanning, sm.CurrentState);
        }
    }
}
