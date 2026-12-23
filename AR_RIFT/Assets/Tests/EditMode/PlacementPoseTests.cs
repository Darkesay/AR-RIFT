// SPDX-License-Identifier: Apache-2.0
using ARRift.Core;
using NUnit.Framework;
using UnityEngine;

namespace ARRift.Tests.EditMode
{
    public sealed class PlacementPoseTests
    {
        [Test]
        public void CreateUprightFacingViewer_AlwaysRemainsStrictlyVertical()
        {
            Vector3 floorPoint = new Vector3(1.2f, 0.0f, -0.5f);
            Vector3 viewerPos = new Vector3(0.4f, 1.65f, 2.8f);

            PlacementPose pose = PlacementPose.CreateUprightFacingViewer(floorPoint, viewerPos, "floor_1");

            Assert.IsTrue(pose.IsValid);
            Assert.AreEqual(floorPoint.y, pose.Position.y, 0.0001f);
            Vector3 up = pose.Rotation * Vector3.up;
            Assert.Greater(Vector3.Dot(up, Vector3.up), 0.9999f, "Portal must stand upright, never flat on the floor.");

            Vector3 forward = pose.Rotation * Vector3.forward;
            Assert.AreEqual(0f, forward.y, 0.001f, "Portal forward vector must lie on XZ plane.");
        }

        [Test]
        public void IsHorizontalFloorNormal_RejectsWallsAndCeilings()
        {
            Assert.IsTrue(PlacementPose.IsHorizontalFloorNormal(Vector3.up));
            Assert.IsFalse(PlacementPose.IsHorizontalFloorNormal(Vector3.forward));
            Assert.IsFalse(PlacementPose.IsHorizontalFloorNormal(Vector3.down));
            Assert.IsFalse(PlacementPose.IsHorizontalFloorNormal(Vector3.zero));
        }
    }
}
