// SPDX-License-Identifier: Apache-2.0
using System.Collections;
using ARRift.Core;
using ARRift.Creature;
using ARRift.Gameplay;
using ARRift.Portal;
using ARRift.Settings;
using ARRift.Simulation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ARRift.Tests.PlayMode
{
    public sealed class SimulationAndPortalPlayModeTests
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
        public IEnumerator SimulationProvider_PlacesUprightPortalAndCleansUpTenTimes()
        {
            _host = new GameObject("PlayModeTestHost");
            Camera cam = _host.AddComponent<Camera>();
            cam.transform.position = new Vector3(0f, 1.5f, 4f);
            cam.transform.LookAt(Vector3.zero);

            var builder = _host.AddComponent<SimulationEnvironmentBuilder>();
            var simCam = _host.AddComponent<SimulationCameraController>();
            var provider = _host.AddComponent<SimulationPlacementProvider>();
            provider.Configure(builder, simCam, cam, null);
            provider.InitializeProvider();

            var portal = _host.AddComponent<PortalController>();
            var portalConfig = ScriptableObject.CreateInstance<PortalConfigSO>();
            portalConfig.activationDuration = 0.25f;
            portalConfig.worldRevealDelay = 0.05f;
            portal.Initialize(portalConfig, false, null);

            var creature = _host.AddComponent<CreatureController>();
            var creatureConfig = ScriptableObject.CreateInstance<CreatureConfigSO>();
            creature.Initialize(creatureConfig, null);

            var cleanup = new SessionCleanupCoordinator(null, new AppEvents());

            for (int cycle = 0; cycle < 10; cycle++)
            {
                Assert.IsTrue(provider.TryGetPlacementPose(new Vector2(Screen.width * 0.5f, Screen.height * 0.45f), out PlacementPose pose));
                portal.PlaceOrReposition(pose);
                Assert.IsTrue(portal.IsPlaced);
                Assert.IsTrue(provider.TryCreateOrMoveAnchor(pose, portal.PortalTransform));
                Assert.IsTrue(provider.HasActiveAnchor);

                Assert.IsTrue(portal.BeginActivation());
                Assert.IsFalse(portal.BeginActivation(), "Duplicate activation must be rejected.");

                yield return new WaitForSeconds(0.35f);
                Assert.IsTrue(portal.IsActivated);

                Assert.IsTrue(creature.SpawnAndIntroduce(portal));
                Assert.IsFalse(creature.SpawnAndIntroduce(portal), "Duplicate creature spawn must be rejected.");

                cleanup.ExecuteCleanup(provider, portal, creature, null, shutdownProviderCompletely: false);
                Assert.IsFalse(portal.IsPlaced);
                Assert.IsFalse(creature.IsSpawned);
                Assert.IsFalse(provider.HasActiveAnchor);
            }
        }
    }
}
