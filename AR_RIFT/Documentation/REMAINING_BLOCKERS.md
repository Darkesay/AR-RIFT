# AR RIFT — Remaining Blockers & Incomplete Items

**Verification Date:** 2026-12-23  
**Level 3 Gate:** **NOT AUTHORIZED** until the blockers below are resolved or explicitly waived by the project owner.

## 1. External Toolchain & Hardware Blockers (Cannot Be Resolved in This Container)
| ID | Blocker | Why It Blocks Completion | Required Next Action |
|---|---|---|---|
| EXT-01 | **Unity 6.3 LTS (`6000.3.x`) not installed** | Cannot generate `Packages/packages-lock.json`, `.meta` files, `.unity` scenes, compile C#/HLSL, or run EditMode/PlayMode NUnit tests. | Open `AR_RIFT/` in Unity 6.3 LTS with Android Build Support on a developer workstation. |
| EXT-02 | **No `.NET` / `Mono` / `csc` compiler** | Cannot run standalone C# compilation (`CATEGORY B`). | Installed automatically with Unity or .NET SDK. |
| EXT-03 | **No Android SDK / NDK / OpenJDK / Gradle** | Cannot compile or sign `.apk` / `.aab` (`CATEGORY F`). | Install via Unity Hub Android Build Support. |
| EXT-04 | **No physical Android devices** | Cannot verify Infinix Smart 7 Simulation performance, ARCore floor tracking, stencil parity on Vulkan vs OpenGL ES 3, thermal behavior, or APK install (`CATEGORY G`). | Human owner tests on Infinix Smart 7 + mid-range ARCore + newer ARCore phone. |
| EXT-05 | **No signing keystore or approved company ID** | Release APK signing cannot proceed. | Provide via `ANDROID_KEYSTORE_*` env vars to `Tools/build_android_ci.sh`. |
| EXT-06 | **No macOS / Xcode** | iOS build unverified (`com.unity.xr.arkit` is architecture-ready only). | Out of scope until Android milestone passes. |

## 2. Project-Level Incomplete Items (Not Yet Finalized)
| ID | Item | Current State |
|---|---|---|
| INC-01 | Physical `.unity` scene files | **0 on disk** — `ARRiftSceneBuilder.cs` must be run inside Unity 6.3 to produce `MainMenu.unity`, `ARGame.unity`, `SimulationGame.unity`, `PortalTechSpike.unity`. |
| INC-02 | Full HUD / Overlay / Settings UI prefabs | `MainMenu` `SettingsPanel` and `ARGame`/`SimulationGame` secondary overlays (`pausePanel`, `trackingLostPanel`, `errorFallbackPanel`, `safetyWarningPanel`, `permissionPanel`, `captionOverlay`, `settingsUi`) need full UI prefab authoring & Inspector binding in Unity Editor. |
| INC-03 | Final creature 3D model, rig, textures & animations | Procedural spike primitives only; **Aetheris (Veyl-Pup)** concept art awaits human sign-off before final modeling. |
| INC-04 | Final portal frame & pocket world 3D art | Procedural Unity primitives & simple octahedron mesh; replace after stencil spike passes on hardware. |
| INC-05 | Final authored audio (music, SFX, creature vocals) | `ProceduralAudioSynth.cs` temporary waveforms only. |
| INC-06 | `Tongzhou-Yu/ar-portal-arfoundation` & `Bharath-serman/AR_Portal` licensing | Neither repo contains a license file; **zero code was copied** from them. Use only our Apache-2.0 source and licensed `arfoundation-samples` patterns unless written permission is obtained. |
| INC-07 | Original AR RIFT Master Engineering Spec & Readiness Audit PDFs/docs | Not present in initial workspace; audit coverage was based on the 11 findings listed in the mission prompt. |
