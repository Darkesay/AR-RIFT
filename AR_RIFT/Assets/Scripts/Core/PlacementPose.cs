// SPDX-License-Identifier: Apache-2.0
using UnityEngine;

namespace ARRift.Core
{
    /// <summary>
    /// Computes an upright doorway pose positioned cleanly on a horizontal floor plane,
    /// with its forward vector facing the player horizontally (never tilted flat on the floor).
    /// </summary>
    public readonly struct PlacementPose
    {
        public Vector3 Position { get; }
        public Quaternion Rotation { get; }
        public bool IsValid { get; }
        public string SurfaceId { get; }

        public PlacementPose(Vector3 position, Quaternion rotation, bool isValid, string surfaceId = "")
        {
            Position = position;
            Rotation = rotation;
            IsValid = isValid;
            SurfaceId = surfaceId ?? string.Empty;
        }

        public static PlacementPose Invalid => new PlacementPose(Vector3.zero, Quaternion.identity, false, string.Empty);

        /// <summary>
        /// Projects the viewer-to-hit direction onto the world XZ plane so the portal ALWAYS
        /// stands strictly upright along world +Y and faces the player.
        /// </summary>
        public static PlacementPose CreateUprightFacingViewer(
            Vector3 floorPoint,
            Vector3 viewerWorldPosition,
            string surfaceId = "",
            float floorYOffset = 0f)
        {
            Vector3 uprightPosition = new Vector3(floorPoint.x, floorPoint.y + floorYOffset, floorPoint.z);
            Vector3 toViewer = viewerWorldPosition - uprightPosition;
            toViewer.y = 0f;

            if (toViewer.sqrMagnitude < 0.0001f)
            {
                toViewer = Vector3.back;
            }
            else
            {
                toViewer.Normalize();
            }

            Quaternion uprightRotation = Quaternion.LookRotation(toViewer, Vector3.up);
            return new PlacementPose(uprightPosition, uprightRotation, true, surfaceId);
        }

        /// <summary>
        /// Validates that a surface normal is approximately horizontal (upward-facing floor).
        /// </summary>
        public static bool IsHorizontalFloorNormal(Vector3 normal, float maxTiltDegrees = 20f)
        {
            if (normal.sqrMagnitude < 0.0001f)
            {
                return false;
            }

            float angle = Vector3.Angle(normal.normalized, Vector3.up);
            return angle <= maxTiltDegrees;
        }
    }
}
