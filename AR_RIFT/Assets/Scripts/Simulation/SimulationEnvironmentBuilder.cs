// SPDX-License-Identifier: Apache-2.0
using UnityEngine;

namespace ARRift.Simulation
{
    /// <summary>
    /// Builds the virtual studio room floor for Simulation Mode (used on Infinix Smart 7
    /// and any device without ARCore/ARKit). Always clearly labeled as SIMULATION MODE — never real AR.
    /// </summary>
    public sealed class SimulationEnvironmentBuilder : MonoBehaviour
    {
        private GameObject _environmentRoot;
        private GameObject _floorObject;

        public GameObject FloorObject => _floorObject;

        public void BuildEnvironment()
        {
            ClearEnvironment();

            _environmentRoot = new GameObject("Simulation_VirtualRoom");

            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            // Virtual horizontal floor (layer: SimulationFloor)
            _floorObject = GameObject.CreatePrimitive(PrimitiveType.Plane);
            _floorObject.name = "SimulationFloor_Collider";
            _floorObject.tag = "SimulationFloor";
            int simLayer = LayerMask.NameToLayer("SimulationFloor");
            if (simLayer >= 0)
            {
                _floorObject.layer = simLayer;
            }

            _floorObject.transform.SetParent(_environmentRoot.transform, false);
            _floorObject.transform.localPosition = Vector3.zero;
            _floorObject.transform.localScale = new Vector3(1.6f, 1f, 1.6f);

            Material floorMat = new Material(urpLit) { name = "Mat_SimFloor" };
            floorMat.color = new Color(0.22f, 0.25f, 0.30f, 1f);
            floorMat.mainTexture = CreateGridTexture(256);
            floorMat.mainTextureScale = new Vector2(8f, 8f);
            _floorObject.GetComponent<Renderer>().sharedMaterial = floorMat;

            // Subtle reference pedestal pillars around outer perimeter for spatial scale
            Material markerMat = new Material(urpLit) { name = "Mat_SimMarker" };
            markerMat.color = new Color(0.16f, 0.20f, 0.26f, 1f);

            Vector3[] posts =
            {
                new Vector3(-4.2f, 0.6f, 4.2f),
                new Vector3(4.2f, 0.6f, 4.2f),
                new Vector3(-4.2f, 0.6f, -4.2f),
                new Vector3(4.2f, 0.6f, -4.2f)
            };

            for (int i = 0; i < posts.Length; i++)
            {
                GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                post.name = $"RoomScaleMarker_{i}";
                post.transform.SetParent(_environmentRoot.transform, false);
                post.transform.localPosition = posts[i];
                post.transform.localScale = new Vector3(0.18f, 0.6f, 0.18f);
                Destroy(post.GetComponent<Collider>());
                post.GetComponent<Renderer>().sharedMaterial = markerMat;
            }

            // Soft studio directional light
            GameObject lightGo = new GameObject("SimulationKeyLight");
            lightGo.transform.SetParent(_environmentRoot.transform, false);
            lightGo.transform.rotation = Quaternion.Euler(46f, -32f, 0f);
            Light light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            light.color = new Color(0.95f, 0.97f, 1.0f);
        }

        public void ClearEnvironment()
        {
            if (_environmentRoot != null)
            {
                Destroy(_environmentRoot);
                _environmentRoot = null;
                _floorObject = null;
            }
        }

        private static Texture2D CreateGridTexture(int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear
            };

            Color bg = new Color(0.19f, 0.22f, 0.27f, 1f);
            Color line = new Color(0.30f, 0.42f, 0.52f, 1f);
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool isLine = x < 3 || y < 3;
                    pixels[y * size + x] = isLine ? line : bg;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }
    }
}
