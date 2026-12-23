# AR RIFT — Native Unity 6.3 LTS Project

AR RIFT is a native 3D mobile augmented-reality game built on **Unity 6.3 LTS (`6000.3.x`)**, **URP 17**, **AR Foundation 6.3**, **ARCore XR Plugin 6.3**, **ARKit XR Plugin 6.3**, and the **Unity Input System**.

> **Honesty Notice on This Delivery Environment:** This workspace container is Linux/Debian Node.js without Unity 6.3 LTS, .NET/Mono, Android SDK/NDK, Gradle, or physical Android devices. The complete native C# architecture, URP stencil shaders, ScriptableObject configs, Editor scene/build pipelines, EditMode/PlayMode test suites, concept art, and documentation have been authored here and verified statically via `Tools/verify_static_integrity.mjs`. Unity Editor compilation, NUnit execution, APK signing, and physical AR device testing remain **NOT YET EXECUTED** and require a developer workstation with Unity 6.3 LTS + Android Build Support.

## Project Structure

- `Assets/Art/ConceptBriefs/` — Creature concept turnaround reference (`aetheris_concept_ref.jpg`)
- `Assets/Plugins/Android/` — `AndroidManifest.xml` with ARCore & camera marked optional
- `Assets/Shaders/` — 6 URP HLSL stencil-mask portal, depth-reset, pocket world, edge-clip creature, and reduced-flash energy shaders
- `Assets/Scripts/Core/` — 14-state `GameStateMachine`, `PlacementPose`, `IPlacementProvider`, service interfaces, `ServiceLocator`, `AppEvents`
- `Assets/Scripts/Settings/` — Atomic versioned `SettingsService` + `PortalConfigSO`, `CreatureConfigSO`, `QualityTierSO`
- `Assets/Scripts/Diagnostics/` — Privacy-first local `DiagnosticLogger`, `PerformanceMonitor`, `ErrorRecoveryController`
- `Assets/Scripts/Audio/` — Pooled spatial `AudioService` (Music/SFX/UI) + `ProceduralAudioSynth` spike clips
- `Assets/Scripts/Portal/` — `PortalController`, `PortalRenderSetup`, `VirtualWorldController`, `ProceduralPortalMeshFactory`
- `Assets/Scripts/Creature/` — `CreatureController`, `CreatureAnimatorBridge` (6 mandatory anims), `ProceduralCreatureBuilder`
- `Assets/Scripts/AR/` — `ARCompatibilityService`, `AndroidPermissionService`, `ARSessionManager`, `ARPlacementProvider`
- `Assets/Scripts/Simulation/` — `SimulationEnvironmentBuilder`, `SimulationCameraController`, `SimulationPlacementProvider`
- `Assets/Scripts/Gameplay/` — `AppBootstrap`, `InputRouter`, `GameSessionController`, `SessionCleanupCoordinator`
- `Assets/Scripts/UI/` — `UIRootController`, `SettingsUIController`, `CaptionOverlay`
- `Assets/Scripts/Editor/` — Menu commands for configs, `PortalTechSpike.unity`, and env-var-signed Android builds
- `Assets/Tests/EditMode/` & `Assets/Tests/PlayMode/` — Unity Test Framework NUnit suites
- `Packages/` — Pinned Unity 6.3 LTS `manifest.json` + `PACKAGES_LOCK_NOTE.md`
- `ProjectSettings/` — `ProjectVersion.txt`, `TagManager.asset`, `Android_Config_Checklist.md`
- `Tools/` — `verify_static_integrity.mjs` (runnable now) & `build_android_ci.sh`
- `Documentation/` — Full engineering audit resolution, architecture, portal spike, creature brief, test/perf/device reports
