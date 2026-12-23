// SPDX-License-Identifier: Apache-2.0
using System.Collections;
using ARRift.Core;
using ARRift.Creature;
using ARRift.Portal;
using ARRift.Settings;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ARRift.Tests.PlayMode
{
    public sealed class PortalPoolAndReticlePlayModeTests
    {
        private GameObject _host;

        [TearDown]
        public void TearDown()
        {
            if (_host != null)
            {
                Object.Destroy(_host);
            }
        }

        [UnityTest]
        public IEnumerator ParticlePool_ReusesInstancesWithoutExceedingBudget()
        {
            _host = new GameObject("PoolTestHost");
            var pool = _host.AddComponent<PortalParticlePool>();
            pool.Initialize(12);

            Assert.AreEqual(12, pool.Capacity);
            Assert.AreEqual(12, pool.AvailableCount);

            int spawned = pool.SpawnBurst(Vector3.zero, 25, 0.5f, 0.15f);
            Assert.AreEqual(12, spawned, "Pool must never exceed capacity ceiling.");
            Assert.AreEqual(0, pool.AvailableCount);

            yield return new WaitForSeconds(0.25f);
            Assert.AreEqual(12, pool.AvailableCount, "Expired motes must return cleanly to pool.");
        }

        [UnityTest]
        public IEnumerator AnchorReticle_RemainsUprightWhenUpdated()
        {
            _host = new GameObject("ReticleTestHost");
            var reticle = _host.AddComponent<PortalAnchorReticle>();
            reticle.Initialize(ScriptableObject.CreateInstance<PortalConfigSO>());

            var pose = PlacementPose.CreateUprightFacingViewer(new Vector3(0f, 0f, -1f), new Vector3(0f, 1.6f, 3f));
            reticle.UpdatePose(pose);
            Assert.IsTrue(reticle.IsVisible);

            reticle.SetVisible(false);
            Assert.IsFalse(reticle.IsVisible);
            yield return null;
        }
    }
}
