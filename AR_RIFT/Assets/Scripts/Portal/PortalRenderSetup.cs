// SPDX-License-Identifier: Apache-2.0
using ARRift.Core;
using ARRift.Settings;
using UnityEngine;

namespace ARRift.Portal
{
    /// <summary>
    /// Creates and validates the URP stencil-masked materials and shader IDs used by AR RIFT.
    /// Flags shader fallbacks clearly so Vulkan/OpenGL ES mismatches never fail silently.
    /// </summary>
    public sealed class PortalRenderSetup
    {
        public static readonly int StencilRefProp = Shader.PropertyToID("_StencilRef");
        public static readonly int ApertureOpenProp = Shader.PropertyToID("_ApertureOpen");
        public static readonly int PortalOriginProp = Shader.PropertyToID("_PortalOrigin");
        public static readonly int PortalNormalProp = Shader.PropertyToID("_PortalNormal");
        public static readonly int ClipBiasProp = Shader.PropertyToID("_ClipBias");
        public static readonly int EnergyIntensityProp = Shader.PropertyToID("_Intensity");
        public static readonly int EnergyPulseSpeedProp = Shader.PropertyToID("_PulseSpeed");
        public static readonly int ActivationProgressProp = Shader.PropertyToID("_ActivationProgress");
        public static readonly int ReducedFlashProp = Shader.PropertyToID("_ReducedFlash");

        public Material StencilMaskMaterial { get; private set; }
        public Material DepthResetMaterial { get; private set; }
        public Material WorldLitMaterial { get; private set; }
        public Material WorldAccentMaterial { get; private set; }
        public Material WorldSkyMaterial { get; private set; }
        public Material FrameMaterial { get; private set; }
        public Material FrameEnergyMaterial { get; private set; }
        public Material CreatureClipMaterial { get; private set; }

        public bool AllPortalShadersFound { get; private set; }

        public void BuildMaterials(PortalConfigSO config, IDiagnosticLogger logger = null)
        {
            int stencilRef = config != null ? config.stencilReferenceId : 1;
            int maskQueue = config != null ? config.maskRenderQueue : 1990;
            int worldQueue = config != null ? config.virtualWorldRenderQueue : 2010;

            Shader maskShader = Shader.Find("ARRift/Portal/StencilMask");
            Shader depthShader = Shader.Find("ARRift/Portal/DepthReset");
            Shader worldLitShader = Shader.Find("ARRift/Portal/WorldLit");
            Shader worldSkyShader = Shader.Find("ARRift/Portal/WorldUnlit");
            Shader energyShader = Shader.Find("ARRift/Portal/FrameEnergy");
            Shader creatureShader = Shader.Find("ARRift/Portal/CreatureEdgeClip");
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            AllPortalShadersFound = maskShader != null
                && depthShader != null
                && worldLitShader != null
                && worldSkyShader != null
                && energyShader != null
                && creatureShader != null;

            if (!AllPortalShadersFound)
            {
                logger?.Warning("PortalRender",
                    "One or more ARRift portal shaders were not found. Ensure shaders are included in Graphics > Always Included Shaders.");
            }
            else
            {
                logger?.Info("PortalRender",
                    $"All 6 URP stencil portal shaders found on API={SystemInfo.graphicsDeviceType}.");
            }

            StencilMaskMaterial = new Material(maskShader ?? urpLit) { name = "Mat_PortalStencilMask" };
            StencilMaskMaterial.SetInt(StencilRefProp, stencilRef);
            StencilMaskMaterial.SetFloat(ApertureOpenProp, 0f);
            StencilMaskMaterial.renderQueue = maskQueue;

            DepthResetMaterial = new Material(depthShader ?? urpLit) { name = "Mat_PortalDepthReset" };
            DepthResetMaterial.SetInt(StencilRefProp, stencilRef);
            DepthResetMaterial.renderQueue = maskQueue + 5;

            WorldLitMaterial = new Material(worldLitShader ?? urpLit) { name = "Mat_PortalWorldLit" };
            WorldLitMaterial.SetInt(StencilRefProp, stencilRef);
            WorldLitMaterial.SetColor("_BaseColor", new Color(0.11f, 0.22f, 0.34f, 1f));
            WorldLitMaterial.SetColor("_EmissionColor", new Color(0.02f, 0.08f, 0.14f, 1f));
            WorldLitMaterial.renderQueue = worldQueue;

            WorldAccentMaterial = new Material(worldLitShader ?? urpLit) { name = "Mat_PortalWorldCrystal" };
            WorldAccentMaterial.SetInt(StencilRefProp, stencilRef);
            WorldAccentMaterial.SetColor("_BaseColor", new Color(0.14f, 0.42f, 0.56f, 1f));
            WorldAccentMaterial.SetColor("_EmissionColor", new Color(0.12f, 0.72f, 0.86f, 1f));
            WorldAccentMaterial.SetColor("_RimColor", new Color(0.55f, 0.96f, 1.0f, 1f));
            WorldAccentMaterial.renderQueue = worldQueue + 2;

            WorldSkyMaterial = new Material(worldSkyShader ?? urpLit) { name = "Mat_PortalWorldSky" };
            WorldSkyMaterial.SetInt(StencilRefProp, stencilRef);
            WorldSkyMaterial.renderQueue = worldQueue + 5;

            FrameMaterial = new Material(urpLit) { name = "Mat_PortalFrame" };
            FrameMaterial.color = new Color(0.10f, 0.13f, 0.18f, 1f);

            FrameEnergyMaterial = new Material(energyShader ?? urpLit) { name = "Mat_PortalFrameEnergy" };
            FrameEnergyMaterial.SetFloat(ActivationProgressProp, 0f);

            CreatureClipMaterial = new Material(creatureShader ?? urpLit) { name = "Mat_CreatureEdgeClip" };
            CreatureClipMaterial.SetInt(StencilRefProp, stencilRef);
            CreatureClipMaterial.SetFloat(ClipBiasProp, config != null ? config.creatureClipBias : 0.02f);
            CreatureClipMaterial.renderQueue = worldQueue + 10;
        }

        public void DisposeMaterials()
        {
            DestroyMat(StencilMaskMaterial);
            DestroyMat(DepthResetMaterial);
            DestroyMat(WorldLitMaterial);
            DestroyMat(WorldAccentMaterial);
            DestroyMat(WorldSkyMaterial);
            DestroyMat(FrameMaterial);
            DestroyMat(FrameEnergyMaterial);
            DestroyMat(CreatureClipMaterial);
        }

        private static void DestroyMat(Material mat)
        {
            if (mat != null)
            {
                Object.Destroy(mat);
            }
        }
    }
}
