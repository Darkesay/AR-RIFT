// SPDX-License-Identifier: Apache-2.0
using System;
using ARRift.Creature;
using ARRift.Gameplay;
using NUnit.Framework;

namespace ARRift.Tests.EditMode
{
    public sealed class InputGuardAndCreatureEnumTests
    {
        [Test]
        public void InputRouter_BlocksUiTapsDragsAndDoubleTaps()
        {
            Assert.IsFalse(InputRouter.ShouldAcceptWorldTap(true, 0f, 28f, 1.0f, 0.28f), "UI tap must never place portal.");
            Assert.IsFalse(InputRouter.ShouldAcceptWorldTap(false, 45f, 28f, 1.0f, 0.28f), "Camera drag must never place portal.");
            Assert.IsFalse(InputRouter.ShouldAcceptWorldTap(false, 4f, 28f, 0.12f, 0.28f), "Debounce must block double tap.");
            Assert.IsTrue(InputRouter.ShouldAcceptWorldTap(false, 4f, 28f, 0.35f, 0.28f));
        }

        [Test]
        public void Creature_ExposesAllSixRequiredAnimations()
        {
            string[] names = Enum.GetNames(typeof(CreatureAnimationClipId));
            Assert.AreEqual(6, names.Length);
            CollectionAssert.AreEquivalent(
                new[] { "Emergence", "Idle", "Movement", "Reaction", "Interaction", "Retreat" },
                names);
        }
    }
}
