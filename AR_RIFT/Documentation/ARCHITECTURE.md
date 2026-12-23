# AR RIFT — Architecture Specification

## Core Architectural Principle
One shared gameplay loop (`GameSessionController`) operates through clean interfaces (`IPlacementProvider`, `IDeviceCompatibilityService`, `IPermissionService`, `ISettingsService`, `IAudioService`, `IQualityService`, `IDiagnosticLogger`) registered in `AppBootstrap`.

## Assembly Dependency Graph (Strictly Acyclic)
```
AR_RIFT.Core            (no dependencies)
  ├── AR_RIFT.Settings
  │     └── AR_RIFT.Diagnostics
  ├── AR_RIFT.Audio
  ├── AR_RIFT.Portal    (Core, Settings)
  │     └── AR_RIFT.Creature (Core, Settings, Portal)
  ├── AR_RIFT.AR        (Core, Settings, Diagnostics, ARFoundation, ARSubsystems, XRManagement)
  ├── AR_RIFT.Simulation (Core, Settings, InputSystem)
  └── AR_RIFT.Gameplay  (all runtime assemblies + InputSystem + UGUI)
        └── AR_RIFT.UI  (Core, Settings, Diagnostics, Gameplay, UGUI)
```
Editor-only automation sits in `AR_RIFT.Editor` (`includePlatforms: ["Editor"]`). Tests live in isolated `AR_RIFT.Tests.EditMode` and `AR_RIFT.Tests.PlayMode` assemblies.

## Portal Rendering Architecture (URP 17 Stencil Mask)
1. **Pass A — `PortalStencilMask.shader` (Queue `1990`):** Writes Stencil `Ref 1`, `ColorMask 0`, `ZWrite Off`, `Cull Back`. Uses `_ApertureOpen` iris radius clip during activation.
2. **Pass B — `PortalDepthReset.shader` (Queue `1995`):** Clears depth to far plane strictly inside `Stencil == 1`, handling both `UNITY_REVERSED_Z` (Vulkan/Metal) and standard-Z (OpenGL ES 3).
3. **Pass C — `PortalWorldLit.shader` & `PortalWorldUnlit.shader` (Queue `2010–2015`):** Renders the genuine 3D pocket world behind local `Z = 0` ONLY where `Stencil == 1`. Includes lighting, rim glow, and depth fog for strong perspective cues.
4. **Pass D — `PortalEdgeClipCreature.shader` (Queue `2020`):** Dual-pass doorway-plane clipping synchronized every `LateUpdate` with `_PortalOrigin` and `_PortalNormal`:
   - *Inside pass:* `clip(_ClipBias - signedDist)` + `Stencil Comp Equal 1` (hides tail/legs outside frame behind portal).
   - *Outside pass:* `clip(signedDist + _ClipBias)` + no stencil check (creature stands seamlessly in front of doorway in the player's room).
5. **Pass E — `PortalFrameEnergy.shader` (Queue `Transparent+20`):** Swirling additive energy rim clamped automatically when `_ReducedFlash == 1`.

## State Machine (14 States)
`Booting`, `MainMenu`, `CompatibilityCheck`, `PermissionRequest`, `Scanning`, `PortalPlacement`, `PortalActivation`, `WorldPresentation`, `CreatureIntroduction`, `CreatureInteraction`, `Paused`, `TrackingLost`, `Interrupted`, `Exiting`.
Overlay states (`Paused`, `TrackingLost`, `Interrupted`) preserve `StateBeforeOverlay` and restore safely via `ResumeFromOverlay()`.

## Privacy & Persistence
- `SettingsService` writes versioned JSON atomically (`temp -> flush -> File.Replace`) inside `Application.persistentDataPath`.
- `DiagnosticLogger` keeps a 500-entry local ring buffer with manual user-initiated export; **zero remote analytics or crash SDKs**.
