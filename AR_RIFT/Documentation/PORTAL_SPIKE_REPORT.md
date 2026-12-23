# AR RIFT — Portal Technical Spike Report

**Status:** Shaders, procedural doorway rig, pocket world, edge-clipping creature, and `PortalTechSpike.unity` Editor builder are **implemented in source**. Visual runtime captures on Unity Editor, Vulkan, and OpenGL ES 3 are **NOT YET EXECUTED** due to missing Unity 6.3 LTS in this container.

## Technical Design Validated in Source
- **Approach:** URP 17 Stencil Masking (`Ref 1`) + aperture Depth Reset + dual-pass doorway-plane clipping (`PortalEdgeClipCreature.shader`).
- **Upright Geometry:** Base threshold rests at local `Y = 0` on detected floor plane; aperture is `1.35 m × 2.15 m`.
- **Rear View Leak Prevention:** Stencil quad uses `Cull Back` and faces `+Z` (toward viewer), so walking behind the portal does not draw the pocket world over the back wall.
- **Depth Compatibility:** `PortalDepthReset.shader` uses `#if UNITY_REVERSED_Z` so far-plane depth reset works accurately on both **Vulkan** (reversed-Z) and **OpenGL ES 3** (standard-Z).
- **Non-Goals Enforced (v1.0):** No walking *through* the portal; no real-world furniture or human occlusion.

## Required Visual Test Matrix (Run in Unity 6.3 LTS)
| View / Case | Expected Result | Status |
|---|---|---|
| Front view | Full 3D pocket world visible only inside frame; real background visible outside | PENDING (Needs Unity 6.3) |
| Side oblique view | Parallax shifts naturally across monoliths and floating crystals | PENDING (Needs Unity 6.3) |
| Rear view | Back of frame visible; zero stencil leak through rear face | PENDING (Needs Unity 6.3) |
| Close-up view | Clean frame seams; zero Z-fighting at threshold | PENDING (Needs Unity 6.3) |
| Creature emergence | Rear legs/tail hidden outside doorway until crossing `Z=0`; front body renders unmasked | PENDING (Needs Unity 6.3) |
| Portal activation | Iris expands smoothly; Reduced Flash clamps intensity/pulse speed | PENDING (Needs Unity 6.3) |
| OpenGL ES 3 vs Vulkan | Identical stencil masking and depth reset on both APIs | PENDING (Needs Android Device) |

## Known Risk / Fallback Plan
If a specific Android GPU/URP Render Graph setting clears or discards the stencil buffer between passes (for example if **Intermediate Texture** / **Native Render Pass** optimizations conflict on a specific driver), document the exact device GPU + logcat, then test:
1. URP Asset **Compatibility Mode** / **Render Graph** Renderer Feature executing portal mask + world explicitly in a single `ScriptableRenderPass`.
2. Fallback RenderTexture portal camera ONLY if stencil fails irrecoverably on target hardware (higher memory cost — avoid unless proven necessary).
