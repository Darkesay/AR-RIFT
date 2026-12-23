// SPDX-License-Identifier: Apache-2.0
using System.Collections.Generic;
using UnityEngine;

namespace ARRift.Portal
{
    /// <summary>
    /// Zero-GC object pool for lightweight dimensional energy motes & interaction burst shards.
    /// Enforces a hard capacity ceiling matching the active QualityTierSO particle budget.
    /// </summary>
    public sealed class PortalParticlePool : MonoBehaviour
    {
        private readonly struct ActiveMote
        {
            public readonly Transform Transform;
            public readonly Vector3 Velocity;
            public readonly float RemainingLife;
            public readonly float MaxLife;

            public ActiveMote(Transform t, Vector3 v, float remaining, float maxLife)
            {
                Transform = t;
                Velocity = v;
                RemainingLife = remaining;
                MaxLife = maxLife;
            }
        }

        private readonly Queue<Transform> _available = new Queue<Transform>();
        private readonly List<ActiveMote> _active = new List<ActiveMote>();
        private Material _moteMaterial;
        private int _capacity = 24;

        public int Capacity => _capacity;
        public int AvailableCount => _available.Count;
        public int ActiveCount => _active.Count;

        public void Initialize(int maxParticles)
        {
            ClearAll();
            _capacity = Mathf.Clamp(maxParticles, 8, 90);

            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Standard");
            _moteMaterial = new Material(unlit) { name = "Mat_PooledEnergyMote" };
            _moteMaterial.color = new Color(0.28f, 0.94f, 1.0f, 1.0f);

            for (int i = 0; i < _capacity; i++)
            {
                GameObject mote = GameObject.CreatePrimitive(PrimitiveType.Cube);
                mote.name = $"PooledMote_{i}";
                mote.transform.SetParent(transform, false);
                mote.transform.localScale = Vector3.one * 0.045f;
                Collider c = mote.GetComponent<Collider>();
                if (c != null) Destroy(c);
                Renderer r = mote.GetComponent<Renderer>();
                if (r != null)
                {
                    r.sharedMaterial = _moteMaterial;
                    r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    r.receiveShadows = false;
                }

                mote.SetActive(false);
                _available.Enqueue(mote.transform);
            }
        }

        /// <summary>
        /// Pure static helper used by unit tests to verify capacity clamping rules.
        /// </summary>
        public static int ClampSpawnCount(int requested, int available, int maxBudget)
        {
            if (requested <= 0 || available <= 0 || maxBudget <= 0)
            {
                return 0;
            }

            return Mathf.Min(requested, Mathf.Min(available, maxBudget));
        }

        public int SpawnBurst(Vector3 worldOrigin, int requestedCount, float speed = 0.85f, float lifeSeconds = 0.9f)
        {
            int count = ClampSpawnCount(requestedCount, _available.Count, _capacity);
            for (int i = 0; i < count; i++)
            {
                Transform mote = _available.Dequeue();
                mote.position = worldOrigin;
                mote.rotation = Random.rotation;
                mote.localScale = Vector3.one * 0.055f;
                mote.gameObject.SetActive(true);

                Vector3 dir = Random.onUnitSphere;
                dir.y = Mathf.Abs(dir.y) * 0.8f + 0.25f;
                _active.Add(new ActiveMote(mote, dir.normalized * speed, lifeSeconds, lifeSeconds));
            }

            return count;
        }

        private void Update()
        {
            if (_active.Count == 0)
            {
                return;
            }

            float dt = Time.deltaTime;
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                ActiveMote mote = _active[i];
                float remaining = mote.RemainingLife - dt;
                if (remaining <= 0f || mote.Transform == null)
                {
                    if (mote.Transform != null)
                    {
                        mote.Transform.gameObject.SetActive(false);
                        _available.Enqueue(mote.Transform);
                    }
                    _active.RemoveAt(i);
                    continue;
                }

                float norm = remaining / Mathf.Max(0.01f, mote.MaxLife);
                mote.Transform.position += mote.Velocity * dt;
                mote.Transform.Rotate(Vector3.one, 120f * dt, Space.Self);
                mote.Transform.localScale = Vector3.one * (0.055f * norm);
                _active[i] = new ActiveMote(mote.Transform, mote.Velocity * 0.97f, remaining, mote.MaxLife);
            }
        }

        public void ClearAll()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (_active[i].Transform != null) Destroy(_active[i].Transform.gameObject);
            }
            _active.Clear();

            while (_available.Count > 0)
            {
                Transform t = _available.Dequeue();
                if (t != null) Destroy(t.gameObject);
            }

            if (_moteMaterial != null)
            {
                Destroy(_moteMaterial);
                _moteMaterial = null;
            }
        }

        private void OnDestroy()
        {
            ClearAll();
        }
    }
}
