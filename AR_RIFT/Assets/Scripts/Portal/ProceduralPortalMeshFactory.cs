// SPDX-License-Identifier: Apache-2.0
using ARRift.Settings;
using UnityEngine;

namespace ARRift.Portal
{
    /// <summary>
    /// Constructs the upright doorway portal geometry procedurally for the technical spike:
    /// - Sculpted arch frame (left/right pillars, lintel, base threshold sitting cleanly on Y=0)
    /// - Inner stencil mask quad (faces +Z toward viewer so rear views are culled)
    /// - Optional depth reset quad
    /// - Swirling energy ring strip lining the doorway inner edge
    /// </summary>
    public static class ProceduralPortalMeshFactory
    {
        public static GameObject CreatePortalRig(
            PortalConfigSO config,
            Material frameMaterial,
            Material stencilMaskMaterial,
            Material depthResetMaterial,
            Material energyMaterial,
            out Renderer stencilRenderer,
            out Renderer energyRenderer,
            out ParticleSystem portalParticles)
        {
            float w = config != null ? config.apertureWidth : 1.35f;
            float h = config != null ? config.apertureHeight : 2.15f;
            float t = config != null ? config.frameThickness : 0.16f;
            float d = config != null ? config.frameDepth : 0.24f;

            GameObject root = new GameObject("AR_RIFT_UprightPortal");
            root.tag = "PortalRoot";

            // Base threshold sits flush on floor (Y = 0)
            CreateBoxPart("BaseThreshold", root.transform,
                new Vector3(0f, t * 0.35f, 0f),
                new Vector3(w + t * 2.35f, t * 0.7f, d * 1.45f),
                frameMaterial);

            // Left & Right upright pillars
            CreateBoxPart("LeftPillar", root.transform,
                new Vector3(-(w * 0.5f + t * 0.5f), h * 0.5f, 0f),
                new Vector3(t, h, d),
                frameMaterial);

            CreateBoxPart("RightPillar", root.transform,
                new Vector3(w * 0.5f + t * 0.5f, h * 0.5f, 0f),
                new Vector3(t, h, d),
                frameMaterial);

            // Beveled top lintel + crown crest
            CreateBoxPart("TopLintel", root.transform,
                new Vector3(0f, h + t * 0.5f, 0f),
                new Vector3(w + t * 2.2f, t * 1.15f, d * 1.1f),
                frameMaterial);

            CreateBoxPart("CrownKeystone", root.transform,
                new Vector3(0f, h + t * 1.25f, 0.02f),
                new Vector3(t * 1.9f, t * 0.85f, d * 1.25f),
                frameMaterial);

            // Stencil mask quad strictly inside the upright doorway opening.
            // Unity's default Quad faces -Z; rotate 180 deg around Y so front face points along +Z (toward player).
            GameObject maskQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            maskQuad.name = "PortalStencilMaskQuad";
            maskQuad.tag = "PortalAperture";
            maskQuad.transform.SetParent(root.transform, false);
            maskQuad.transform.localPosition = new Vector3(0f, h * 0.5f, 0f);
            maskQuad.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            maskQuad.transform.localScale = new Vector3(w, h, 1f);
            Object.Destroy(maskQuad.GetComponent<Collider>());
            stencilRenderer = maskQuad.GetComponent<Renderer>();
            stencilRenderer.sharedMaterial = stencilMaskMaterial;
            stencilRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            stencilRenderer.receiveShadows = false;

            // Optional depth-reset quad just behind stencil mask
            if (depthResetMaterial != null)
            {
                GameObject depthQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                depthQuad.name = "PortalDepthResetQuad";
                depthQuad.transform.SetParent(root.transform, false);
                depthQuad.transform.localPosition = new Vector3(0f, h * 0.5f, -0.002f);
                depthQuad.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                depthQuad.transform.localScale = new Vector3(w, h, 1f);
                Object.Destroy(depthQuad.GetComponent<Collider>());
                Renderer depthRenderer = depthQuad.GetComponent<Renderer>();
                depthRenderer.sharedMaterial = depthResetMaterial;
                depthRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                depthRenderer.receiveShadows = false;
            }

            // Inner glowing energy halo slightly in front of aperture edge
            GameObject energyQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            energyQuad.name = "PortalEnergyRim";
            energyQuad.transform.SetParent(root.transform, false);
            energyQuad.transform.localPosition = new Vector3(0f, h * 0.5f, 0.03f);
            energyQuad.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            energyQuad.transform.localScale = new Vector3(w * 1.12f, h * 1.06f, 1f);
            Object.Destroy(energyQuad.GetComponent<Collider>());
            energyRenderer = energyQuad.GetComponent<Renderer>();
            energyRenderer.sharedMaterial = energyMaterial;
            energyRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            energyRenderer.receiveShadows = false;

            // Energy drift particles positioned along the doorway perimeter
            GameObject particlesGo = new GameObject("PortalParticles");
            particlesGo.transform.SetParent(root.transform, false);
            particlesGo.transform.localPosition = new Vector3(0f, h * 0.5f, 0.08f);
            portalParticles = particlesGo.AddComponent<ParticleSystem>();
            ConfigureParticles(portalParticles, w, h);

            return root;
        }

        private static GameObject CreateBoxPart(
            string name,
            Transform parent,
            Vector3 localPos,
            Vector3 localScale,
            Material material)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = localPos;
            box.transform.localScale = localScale;
            Renderer r = box.GetComponent<Renderer>();
            if (material != null)
            {
                r.sharedMaterial = material;
            }

            return box;
        }

        private static void ConfigureParticles(ParticleSystem ps, float width, float height)
        {
            var main = ps.main;
            main.loop = true;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.4f, 2.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.08f, 0.28f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.08f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(0.18f, 0.90f, 0.98f, 0.85f),
                new Color(0.62f, 0.36f, 0.98f, 0.75f));
            main.maxParticles = 48;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;

            var emission = ps.emission;
            emission.rateOverTime = 18f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(width * 1.05f, height * 0.98f, 0.08f);
        }
    }
}
