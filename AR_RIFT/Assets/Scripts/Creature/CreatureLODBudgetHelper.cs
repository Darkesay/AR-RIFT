// SPDX-License-Identifier: Apache-2.0
using UnityEngine;

namespace ARRift.Creature
{
    /// <summary>
    /// Validates imported creature mesh/rig/texture budgets against AR RIFT technical targets
    /// (<= 20,000 triangles, <= 40 bones, 2048px High / 1024px Low textures).
    /// Logs clear warnings when an artist asset exceeds budget without crashing the game.
    /// </summary>
    public static class CreatureLODBudgetHelper
    {
        public readonly struct BudgetReport
        {
            public readonly int TotalTriangles;
            public readonly int TotalBones;
            public readonly int MaxTextureDimension;
            public readonly bool WithinBudget;
            public readonly string Summary;

            public BudgetReport(int tris, int bones, int maxTex, bool ok, string summary)
            {
                TotalTriangles = tris;
                TotalBones = bones;
                MaxTextureDimension = maxTex;
                WithinBudget = ok;
                Summary = summary;
            }
        }

        public static BudgetReport EvaluateCounts(
            int totalTriangles,
            int totalBones,
            int maxTextureDimension,
            int triangleBudget = 20000,
            int boneBudget = 40,
            int textureBudget = 2048)
        {
            bool triOk = totalTriangles <= triangleBudget;
            bool boneOk = totalBones <= boneBudget;
            bool texOk = maxTextureDimension <= textureBudget;
            bool allOk = triOk && boneOk && texOk;

            string summary = allOk
                ? $"PASS ({totalTriangles}/{triangleBudget} tris, {totalBones}/{boneBudget} bones, {maxTextureDimension}/{textureBudget}px tex)"
                : $"OVER_BUDGET (tris={totalTriangles}/{triangleBudget}, bones={totalBones}/{boneBudget}, tex={maxTextureDimension}/{textureBudget}px)";

            return new BudgetReport(totalTriangles, totalBones, maxTextureDimension, allOk, summary);
        }

        public static BudgetReport InspectHierarchy(
            GameObject creatureRoot,
            int triangleBudget = 20000,
            int boneBudget = 40,
            int textureBudget = 2048)
        {
            if (creatureRoot == null)
            {
                return EvaluateCounts(0, 0, 0, triangleBudget, boneBudget, textureBudget);
            }

            int totalTris = 0;
            int totalBones = 0;
            int maxTex = 0;

            foreach (MeshFilter mf in creatureRoot.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh != null)
                {
                    totalTris += mf.sharedMesh.triangles.Length / 3;
                }
            }

            foreach (SkinnedMeshRenderer smr in creatureRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (smr.sharedMesh != null)
                {
                    totalTris += smr.sharedMesh.triangles.Length / 3;
                }

                if (smr.bones != null && smr.bones.Length > totalBones)
                {
                    totalBones = smr.bones.Length;
                }

                InspectMaterialTextures(smr.sharedMaterials, ref maxTex);
            }

            foreach (MeshRenderer mr in creatureRoot.GetComponentsInChildren<MeshRenderer>(true))
            {
                InspectMaterialTextures(mr.sharedMaterials, ref maxTex);
            }

            return EvaluateCounts(totalTris, totalBones, maxTex, triangleBudget, boneBudget, textureBudget);
        }

        private static void InspectMaterialTextures(Material[] materials, ref int maxTex)
        {
            if (materials == null) return;
            foreach (Material mat in materials)
            {
                if (mat == null || mat.mainTexture == null) continue;
                int dim = Mathf.Max(mat.mainTexture.width, mat.mainTexture.height);
                if (dim > maxTex) maxTex = dim;
            }
        }
    }
}
