// SPDX-License-Identifier: Apache-2.0
using System.Collections.Generic;
using ARRift.Settings;
using UnityEngine;

namespace ARRift.Portal
{
    /// <summary>
    /// Builds a genuine 3D pocket realm behind the upright portal opening (local -Z space).
    /// All geometry uses Stencil Comp Equal materials so it is visible strictly inside the portal aperture
    /// with true perspective, parallax, and depth cues.
    /// </summary>
    public sealed class VirtualWorldController : MonoBehaviour
    {
        private readonly List<Transform> _floatingCrystals = new List<Transform>();
        private readonly List<Mesh> _generatedMeshes = new List<Mesh>();
        private GameObject _worldRoot;

        public bool IsWorldVisible => _worldRoot != null && _worldRoot.activeSelf;

        public void BuildWorld(Transform portalParent, PortalConfigSO config, PortalRenderSetup renderSetup)
        {
            ClearWorld();

            float depth = config != null ? config.virtualWorldDepth : 14f;
            float radius = config != null ? config.virtualWorldRadius : 10f;

            _worldRoot = new GameObject("PocketWorld_3D_Environment");
            _worldRoot.tag = "VirtualWorld";
            _worldRoot.transform.SetParent(portalParent, false);
            _worldRoot.transform.localPosition = Vector3.zero;

            // Enclosed sky dome centered behind the portal doorway
            GameObject skyDome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            skyDome.name = "PocketWorld_SkyDome";
            skyDome.transform.SetParent(_worldRoot.transform, false);
            skyDome.transform.localPosition = new Vector3(0f, 1.5f, -depth * 0.45f);
            skyDome.transform.localScale = Vector3.one * (depth * 1.45f);
            Destroy(skyDome.GetComponent<Collider>());
            skyDome.GetComponent<Renderer>().sharedMaterial = renderSetup.WorldSkyMaterial;

            // Ground terrain plane inside the pocket world (strictly Z <= 0 so it never pokes into the player's room)
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "PocketWorld_Terrain";
            ground.transform.SetParent(_worldRoot.transform, false);
            ground.transform.localPosition = new Vector3(0f, -0.25f, -depth * 0.5f);
            ground.transform.localScale = new Vector3(radius * 1.8f, 0.5f, depth);
            Destroy(ground.GetComponent<Collider>());
            ground.GetComponent<Renderer>().sharedMaterial = renderSetup.WorldLitMaterial;

            // Illuminated stone walkway leading into the realm
            for (int i = 0; i < 6; i++)
            {
                GameObject stone = GameObject.CreatePrimitive(PrimitiveType.Cube);
                stone.name = $"SteppingStone_{i}";
                stone.transform.SetParent(_worldRoot.transform, false);
                stone.transform.localPosition = new Vector3(Mathf.Sin(i * 0.7f) * 0.14f, 0.03f, -0.75f - i * 1.25f);
                stone.transform.localScale = new Vector3(0.95f - i * 0.04f, 0.07f, 0.65f);
                Destroy(stone.GetComponent<Collider>());
                stone.GetComponent<Renderer>().sharedMaterial = i % 2 == 0
                    ? renderSetup.WorldAccentMaterial
                    : renderSetup.WorldLitMaterial;
            }

            // Flanking alien monolith pillars giving strong depth parallax when moving side-to-side
            Vector3[] pillarCoords =
            {
                new Vector3(-2.1f, 1.6f, -3.2f),
                new Vector3(2.2f, 1.9f, -3.6f),
                new Vector3(-3.6f, 2.7f, -6.4f),
                new Vector3(3.4f, 3.1f, -6.9f),
                new Vector3(-1.8f, 2.2f, -9.2f),
                new Vector3(1.9f, 2.5f, -9.6f)
            };

            for (int i = 0; i < pillarCoords.Length; i++)
            {
                Vector3 p = pillarCoords[i];
                GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pillar.name = $"Monolith_{i}";
                pillar.transform.SetParent(_worldRoot.transform, false);
                pillar.transform.localPosition = p;
                pillar.transform.localRotation = Quaternion.Euler(0f, i * 24f, (i % 2 == 0 ? 1 : -1) * 4f);
                pillar.transform.localScale = new Vector3(0.75f, p.y * 2f, 0.75f);
                Destroy(pillar.GetComponent<Collider>());
                pillar.GetComponent<Renderer>().sharedMaterial = renderSetup.WorldLitMaterial;
            }

            // Floating resonant crystals animated gently in Update
            Vector3[] crystalCoords =
            {
                new Vector3(-1.15f, 1.65f, -2.9f),
                new Vector3(1.25f, 1.95f, -4.1f),
                new Vector3(0.0f, 2.35f, -5.8f)
            };

            for (int i = 0; i < crystalCoords.Length; i++)
            {
                GameObject crystal = CreateCrystalMeshObject($"FloatingCrystal_{i}", renderSetup.WorldAccentMaterial);
                crystal.transform.SetParent(_worldRoot.transform, false);
                crystal.transform.localPosition = crystalCoords[i];
                crystal.transform.localRotation = Quaternion.Euler(0f, i * 40f, 12f);
                crystal.transform.localScale = new Vector3(0.32f, 0.56f, 0.32f);
                _floatingCrystals.Add(crystal.transform);
            }
        }

        private static GameObject CreateCrystalMeshObject(string name, Material material)
        {
            GameObject go = new GameObject(name);
            MeshFilter mf = go.AddComponent<MeshFilter>();
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = material;

            Mesh mesh = new Mesh { name = "ProceduralOctahedronCrystal" };
            mesh.vertices = new[]
            {
                new Vector3(0f, 1f, 0f),
                new Vector3(1f, 0f, 0f),
                new Vector3(0f, 0f, 1f),
                new Vector3(-1f, 0f, 0f),
                new Vector3(0f, 0f, -1f),
                new Vector3(0f, -1f, 0f)
            };
            mesh.triangles = new[]
            {
                0, 2, 1,  0, 3, 2,  0, 4, 3,  0, 1, 4,
                5, 1, 2,  5, 2, 3,  5, 3, 4,  5, 4, 1
            };
            mesh.RecalculateNormals();
            mf.sharedMesh = mesh;
            _generatedMeshes.Add(mesh);
            return go;
        }

        public void SetVisible(bool visible)
        {
            if (_worldRoot != null)
            {
                _worldRoot.SetActive(visible);
            }
        }

        public void ClearWorld()
        {
            _floatingCrystals.Clear();
            for (int i = 0; i < _generatedMeshes.Count; i++)
            {
                if (_generatedMeshes[i] != null)
                {
                    Destroy(_generatedMeshes[i]);
                }
            }
            _generatedMeshes.Clear();

            if (_worldRoot != null)
            {
                Destroy(_worldRoot);
                _worldRoot = null;
            }
        }

        private void Update()
        {
            if (_floatingCrystals.Count == 0 || !IsWorldVisible)
            {
                return;
            }

            float t = Time.time;
            for (int i = 0; i < _floatingCrystals.Count; i++)
            {
                Transform c = _floatingCrystals[i];
                if (c == null) continue;
                Vector3 pos = c.localPosition;
                pos.y += Mathf.Sin(t * 1.4f + i * 2.1f) * 0.0009f;
                c.localPosition = pos;
                c.Rotate(Vector3.up, 18f * Time.deltaTime, Space.Self);
            }
        }
    }
}
