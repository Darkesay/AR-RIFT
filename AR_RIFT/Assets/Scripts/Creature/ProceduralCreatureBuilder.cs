// SPDX-License-Identifier: Apache-2.0
using UnityEngine;

namespace ARRift.Creature
{
    /// <summary>
    /// Builds the PROVISIONAL articulated spike creature ("Aetheris / Veyl-Pup") used to validate
    /// doorway plane clipping, scale, sightlines, and animation hooks before final model sign-off.
    /// </summary>
    public static class ProceduralCreatureBuilder
    {
        public static GameObject BuildProvisionalCreature(
            Material clipMaterial,
            float targetHeightMeters,
            out Transform headPivot,
            out Transform tailPivot,
            out Transform[] legPivots)
        {
            GameObject root = new GameObject("Creature_Aetheris_PROVISIONAL");
            root.tag = "CreatureRoot";

            // Collider for tap interaction in both AR and Simulation modes
            CapsuleCollider hitCollider = root.AddComponent<CapsuleCollider>();
            hitCollider.center = new Vector3(0f, targetHeightMeters * 0.5f, 0f);
            hitCollider.radius = 0.34f;
            hitCollider.height = targetHeightMeters;

            // Body torso
            GameObject body = CreatePart("Body", PrimitiveType.Capsule, root.transform,
                new Vector3(0f, 0.56f, 0f), new Vector3(0.42f, 0.44f, 0.58f), clipMaterial);
            body.transform.localRotation = Quaternion.Euler(78f, 0f, 0f);

            // Head pivot + crest + luminous eyes
            GameObject headGo = new GameObject("HeadPivot");
            headGo.transform.SetParent(root.transform, false);
            headGo.transform.localPosition = new Vector3(0f, 0.78f, 0.30f);
            headPivot = headGo.transform;

            CreatePart("Head", PrimitiveType.Sphere, headPivot,
                new Vector3(0f, 0.04f, 0.12f), new Vector3(0.32f, 0.28f, 0.34f), clipMaterial);
            CreatePart("CrestLeft", PrimitiveType.Cube, headPivot,
                new Vector3(-0.11f, 0.20f, -0.02f), new Vector3(0.05f, 0.24f, 0.08f), clipMaterial)
                .transform.localRotation = Quaternion.Euler(-25f, 0f, 18f);
            CreatePart("CrestRight", PrimitiveType.Cube, headPivot,
                new Vector3(0.11f, 0.20f, -0.02f), new Vector3(0.05f, 0.24f, 0.08f), clipMaterial)
                .transform.localRotation = Quaternion.Euler(-25f, 0f, -18f);

            // Four articulated legs for emergence walk cycle
            legPivots = new Transform[4];
            Vector3[] legPositions =
            {
                new Vector3(-0.18f, 0.40f, 0.20f),
                new Vector3(0.18f, 0.40f, 0.20f),
                new Vector3(-0.18f, 0.40f, -0.20f),
                new Vector3(0.18f, 0.40f, -0.20f)
            };

            for (int i = 0; i < 4; i++)
            {
                GameObject legPivot = new GameObject($"LegPivot_{i}");
                legPivot.transform.SetParent(root.transform, false);
                legPivot.transform.localPosition = legPositions[i];
                CreatePart($"Leg_{i}", PrimitiveType.Capsule, legPivot.transform,
                    new Vector3(0f, -0.20f, 0f), new Vector3(0.11f, 0.21f, 0.11f), clipMaterial);
                legPivots[i] = legPivot.transform;
            }

            // Articulated tail pivot
            GameObject tailGo = new GameObject("TailPivot");
            tailGo.transform.SetParent(root.transform, false);
            tailGo.transform.localPosition = new Vector3(0f, 0.56f, -0.32f);
            tailPivot = tailGo.transform;
            CreatePart("Tail", PrimitiveType.Capsule, tailPivot,
                new Vector3(0f, 0.06f, -0.22f), new Vector3(0.10f, 0.28f, 0.10f), clipMaterial)
                .transform.localRotation = Quaternion.Euler(72f, 0f, 0f);

            float scaleFactor = Mathf.Clamp(targetHeightMeters / 1.05f, 0.5f, 1.8f);
            root.transform.localScale = Vector3.one * scaleFactor;
            return root;
        }

        private static GameObject CreatePart(
            string name,
            PrimitiveType type,
            Transform parent,
            Vector3 localPos,
            Vector3 localScale,
            Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            Object.Destroy(go.GetComponent<Collider>());
            if (material != null)
            {
                go.GetComponent<Renderer>().sharedMaterial = material;
            }

            return go;
        }
    }
}
