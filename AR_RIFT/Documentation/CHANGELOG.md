# AR RIFT — Changelog

## 1.0.0-alpha.2 (2026-12-23)
- Generated visual identity assets: app icon (`Assets/Art/Branding/ar_rift_icon.jpg`) and cinematic launch/menu key art (`Assets/Art/Branding/ar_rift_keyart.jpg`).
- Implemented `PortalAnchorReticle.cs` (live upright doorway footprint preview snapped vertically along `+Y` facing the viewer).
- Implemented zero-GC `PortalParticlePool.cs` enforcing `QualityTierSO` particle ceilings and `PortalActivationVFX.cs` (shockwave ring + burst synced with `ReducedFlashEnabled`).
- Implemented `CreatureInteractionDirector.cs` (autonomous breathing + 4 varied tap reactions + captions) and `CreatureLODBudgetHelper.cs` (triangle, bone, and texture budget inspector).
- Expanded `ARRiftSceneBuilder.cs` to generate all 4 scenes (`MainMenu.unity`, `ARGame.unity`, `SimulationGame.unity`, `PortalTechSpike.unity`), register them in `EditorBuildSettings`, and lock all 6 portal shaders into `GraphicsSettings > Always Included Shaders`.
- Added `ErrorRecoveryAndBudgetTests.cs` (EditMode) and `PortalPoolAndReticlePlayModeTests.cs` (PlayMode).
- Upgraded `Tools/verify_static_integrity.mjs` with DFS circular `.asmdef` cycle detection, 4-scene builder checks, and art asset checks — **11/11 PASS** across 53 C# files, 6 shaders, 13 asmdefs, and 3 art assets.

## 1.0.0-alpha.1 (2026-12-23)
- Completed Phase 0 discovery and recorded missing Unity/Android/hardware toolchain transparently.
- Scaffolded native Unity 6.3 LTS project under `AR_RIFT/` with Git LFS rules, verified `manifest.json` package pins, `TagManager.asset`, and optional-ARCore `AndroidManifest.xml`.
- Authored 6 URP 17 HLSL stencil-mask portal shaders including reversed-Z depth reset, dual-pass doorway-clipped creature shader, and reduced-flash energy rim.
- Implemented Core, Settings, Diagnostics, Audio, Portal, Creature, AR, Simulation, Gameplay, UI, and Editor C# assemblies.
- Added EditMode/PlayMode test suites and generated **Aetheris (Veyl-Pup)** concept turnaround sheet.
