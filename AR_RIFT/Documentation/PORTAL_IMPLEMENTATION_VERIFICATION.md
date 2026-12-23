# AR RIFT — Portal Implementation Verification

**Verification Date:** 2026-12-23  
**Scope:** Static source & shader audit of `AR_RIFT/Assets/Shaders/*.shader` and `AR_RIFT/Assets/Scripts/Portal/*.cs` + `AR_RIFT/Assets/Scripts/Creature/CreatureController.cs`.

| Requirement | Implementation File(s) | Status | Honest Notes / Placeholder Gaps |
|---|---|---|---|
| Upright positioning | `Assets/Scripts/Core/PlacementPose.cs`, `ProceduralPortalMeshFactory.cs` | **Implemented (Unverified at runtime)** | Projects viewer direction onto XZ plane and locks `+Y` up. Base sits at local `Y = 0`. |
| Floor placement | `ARPlacementProvider.cs`, `SimulationPlacementProvider.cs`, `PortalAnchorReticle.cs` | **Implemented (Unverified at runtime)** | Filters normals via `IsHorizontalFloorNormal(up, 22f)`. Reticle renders upright footprint guide. |
| Anchor stability | `ARPlacementProvider.cs` | **Implemented — Upgraded (Unverified at runtime)** | Fixed during audit to use AR Foundation 6.x `AttachAnchor(plane, pose)` / `TryAddAnchorAsync(pose)` / `trackablesChanged` removal tracking / `TryRemoveAnchor`. |
| Stencil masking | `Assets/Shaders/PortalStencilMask.shader` | **Implemented (Unverified on GPU)** | Writes `Ref 1`, `ColorMask 0`, `ZWrite Off`, **`Cull Back`** (avoids rear-view leak found in `Tongzhou-Yu/ar-portal-arfoundation`), Queue `Geometry-10` (`1990`). |
| Depth handling | `Assets/Shaders/PortalDepthReset.shader` | **Implemented (Unverified on GPU)** | Uses `#if UNITY_REVERSED_Z` for Vulkan vs OpenGL ES 3 far-plane depth reset inside `Stencil == 1`, Queue `Geometry-5` (`1995`). |
| Virtual-world rendering | `PortalWorldLit.shader`, `PortalWorldUnlit.shader`, `VirtualWorldController.cs` | **Implemented — Provisional Geometry** | Genuine 3D parallax pocket world (sky dome, ground, stepping stones, monoliths, procedural octahedron crystals) masked by `Stencil Comp Equal 1`. **Art is primitive spike geometry, NOT final authored 3D art.** |
| Camera background compatibility | `ARRiftSceneBuilder.cs` (`ARCameraBackground` + `ARCameraManager`), `PortalStencilMask.shader` | **Fixed in Builder (Unverified on Device)** | `ARCameraBackground` was missing before this audit and has now been added. Real depth interaction with `ARCameraBackground` + URP 17 Render Graph must be verified on Android hardware. |
| Creature clipping | `Assets/Shaders/PortalEdgeClipCreature.shader`, `PortalController.cs` (`LateUpdate`) | **Implemented — Hardened (Unverified on GPU)** | Dual-pass world-space plane clipping (`UniversalForward` stencil-masked behind portal; `SRPDefaultUnlit` unmasked in front). Zero-normal guard added during this audit. |
| Creature emergence | `CreatureController.cs`, `CreatureAnimatorBridge.cs`, `ProceduralCreatureBuilder.cs` | **Implemented — Provisional Rig** | Single-spawn guard, crosses local `Z` from `-2.8 m` to `+1.15 m`, triggers all 6 animation IDs. **3D creature mesh is primitive spike geometry awaiting Aetheris FBX.** |
| Reduced Flash / VFX | `PortalFrameEnergy.shader`, `PortalActivationVFX.cs`, `PortalParticlePool.cs` | **Implemented (Unverified at runtime)** | Clamps energy intensity/pulse speed and ring/mote burst size when `ReducedFlashEnabled == true`. |

## Unverified Assumptions Requiring Unity 6.3 + Device Testing
1. Whether URP 17's **Render Graph** / **Intermediate Texture** path preserves the stencil buffer across `Queue 1990` -> `1995` -> `2010` -> `2020` on both **Vulkan** and **OpenGL ES 3**.
2. Whether `PortalEdgeClipCreature.shader` executing Pass 1 (`UniversalForward`) and Pass 2 (`SRPDefaultUnlit`) produces seamless zero-gap rendering at `signedDist = 0` on mobile GPUs (Mali / Adreno / PowerVR).
3. Whether `ARCameraBackground` depth write settings interfere with `PortalDepthReset.shader` when ARCore occlusion is off vs accidentally enabled.
