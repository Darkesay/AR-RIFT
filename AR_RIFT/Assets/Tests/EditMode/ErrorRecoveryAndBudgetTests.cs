// SPDX-License-Identifier: Apache-2.0
using ARRift.Core;
using ARRift.Creature;
using ARRift.Diagnostics;
using ARRift.Portal;
using NUnit.Framework;

namespace ARRift.Tests.EditMode
{
    public sealed class ErrorRecoveryAndBudgetTests
    {
        [Test]
        public void ErrorRecovery_ARFailureSuggestsSimulationFallback()
        {
            var sm = new GameStateMachine(AppState.CompatibilityCheck);
            var events = new AppEvents();
            var recovery = new ErrorRecoveryController(sm, null, events);

            bool prompted = false;
            bool suggestedSim = false;
            recovery.RecoveryPromptRequested += (_, fallback) =>
            {
                prompted = true;
                suggestedSim = fallback;
            };

            recovery.HandleARInitializationFailure("ARCore not installed");
            Assert.IsTrue(prompted);
            Assert.IsTrue(suggestedSim);
            Assert.IsTrue(recovery.ShouldSuggestSimulationFallback);

            recovery.ClearLastError();
            Assert.IsFalse(recovery.ShouldSuggestSimulationFallback);
        }

        [Test]
        public void ErrorRecovery_TrackingLostAndRestored_NeverTrapsPlayer()
        {
            var sm = new GameStateMachine(AppState.PortalPlacement);
            var recovery = new ErrorRecoveryController(sm, null, new AppEvents());

            recovery.HandleTrackingLost();
            Assert.AreEqual(AppState.TrackingLost, sm.CurrentState);

            recovery.HandleTrackingRestored();
            Assert.AreEqual(AppState.PortalPlacement, sm.CurrentState);
        }

        [Test]
        public void CreatureBudgetHelper_FlagsOverBudgetAssets()
        {
            var pass = CreatureLODBudgetHelper.EvaluateCounts(18500, 38, 2048);
            Assert.IsTrue(pass.WithinBudget);

            var overTris = CreatureLODBudgetHelper.EvaluateCounts(24000, 32, 2048);
            Assert.IsFalse(overTris.WithinBudget);

            var overBones = CreatureLODBudgetHelper.EvaluateCounts(14000, 48, 1024);
            Assert.IsFalse(overBones.WithinBudget);

            var overLowTex = CreatureLODBudgetHelper.EvaluateCounts(14000, 32, 2048, textureBudget: 1024);
            Assert.IsFalse(overLowTex.WithinBudget);
        }

        [Test]
        public void ParticlePool_ClampsSpawnToAvailableAndBudget()
        {
            Assert.AreEqual(0, PortalParticlePool.ClampSpawnCount(0, 10, 24));
            Assert.AreEqual(0, PortalParticlePool.ClampSpawnCount(12, 0, 24));
            Assert.AreEqual(7, PortalParticlePool.ClampSpawnCount(12, 7, 24));
            Assert.AreEqual(12, PortalParticlePool.ClampSpawnCount(12, 30, 24));
            Assert.AreEqual(18, PortalParticlePool.ClampSpawnCount(50, 30, 18));
        }

        [Test]
        public void CreatureDirector_ReturnsNonEmptyCaptionsForEveryReaction()
        {
            string[] ids = { "curious_head_tilt", "playful_hop", "luminous_tail_flourish", "friendly_greeting_step", "unknown" };
            foreach (string id in ids)
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(CreatureInteractionDirector.GetCaptionForReaction(id)));
            }
        }
    }
}
