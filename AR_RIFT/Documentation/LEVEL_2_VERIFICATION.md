# AR RIFT — Level 2 Independent Verification (`1.0.0-alpha.2`)

**Verification Date:** 2026-12-23  
**Method:** Direct source review, bug reproduction by inspection, surgical fixes, and `node AR_RIFT/Tools/verify_static_integrity.mjs` (`14/14 PASS`).

## 1. Real Bugs Found & Fixed During This Independent Audit
Previous completion reports claimed Level 2 was "complete" while missing critical wiring issues discovered during this audit:
1. **BUG-L2-01 (Critical — Fixed):** `ARRiftSceneBuilder.cs` used legacy `StandaloneInputModule` instead of **`InputSystemUIInputModule`** (breaks UI taps when Active Input Handling = Input System Package). Fixed and verified in `verify_static_integrity.mjs`.
2. **BUG-L2-02 (Critical — Fixed):** `GenerateARGameScene()` omitted **`XROrigin`**, **`ARCameraManager`**, **`ARCameraBackground`**, and **`TrackedPoseDriver`**. Without them, no camera feed or XR tracking renders. Fixed in `ARRiftSceneBuilder.cs`.
3. **BUG-L2-03 (Critical — Fixed):** `GenerateARGameScene()` and `GenerateSimulationGameScene()` did not persist component references via `SerializedObject` or wire persistent `Button.onClick` listeners. Fixed with `SerializedObject` + `UnityEventTools.AddPersistentListener`.
4. **BUG-L2-04 (Critical — Fixed):** Neither `AppBootstrap` nor `UIRootController` initialized the UI HUD or entered `AR`/`Simulation` mode when loading `ARGame`/`SimulationGame` scenes directly. Fixed with `UIRootController.Start()` `ServiceLocator` auto-bind and `AppBootstrap.autoStartMode`.
5. **BUG-L2-05 (High — Fixed):** `MainMenu` lacked a scene navigator script to load `ARGame`/`SimulationGame`, and `ReturnToMainMenu()` did not reload `MainMenu` scene or avoid duplicate `DontDestroyOnLoad` bootstraps. Fixed with `MainMenuNavigator.cs`, removing `DontDestroyOnLoad`, and loading `MainMenu` on exit.
6. **BUG-L2-06 (Medium — Fixed):** `PortalEdgeClipCreature.shader` lacked a zero-length normal guard before normalizing `_PortalNormal.xyz`. Added `max(length(_PortalNormal.xyz), 0.0001)`.
7. **BUG-L2-07 (High — Fixed):** `Packages/manifest.json` was missing `"com.unity.modules.xr": "1.0.0"`, and `ARPlacementProvider.cs` used raw `AddComponent<ARAnchor>()` instead of AR Foundation 6.x `AttachAnchor`/`TryAddAnchorAsync`/`TryRemoveAnchor`. Fixed from `arfoundation-samples`.

## 2. Completed and Verified (Static Evidence Only)
- Branding & concept art exist on disk:
  - `AR_RIFT/Assets/Art/Branding/ar_rift_icon.jpg`
  - `AR_RIFT/Assets/Art/Branding/ar_rift_keyart.jpg`
  - `AR_RIFT/Assets/Art/ConceptBriefs/aetheris_concept_ref.jpg`
- Level 2 C# components exist on disk and pass brace/reference/secret checks:
  - `PortalAnchorReticle.cs`, `PortalParticlePool.cs`, `PortalActivationVFX.cs`, `CreatureInteractionDirector.cs`, `CreatureLODBudgetHelper.cs`, `MainMenuNavigator.cs`.
- Upgraded static verifier (`Tools/verify_static_integrity.mjs`): **14/14 PASS** across `54 C#`, `6 shaders`, `13 asmdefs`, `3 art assets`.

## 3. Implemented in Source, But Unverified
- C# compilation in Unity 6.3 (`AR_RIFT.Editor` now references `Unity.InputSystem` and `Unity.XR.CoreUtils` — must be verified by Unity compiler).
- `PortalAnchorReticle`, `PortalParticlePool`, `PortalActivationVFX`, and `CreatureInteractionDirector` runtime behavior and visual appearance.
- All 5 EditMode and 2 PlayMode NUnit test suites.

## 4. Incomplete / Still Missing
- **0 `.unity` scene files on disk** (only the Editor builder script `ARRiftSceneBuilder.cs` exists — see `SCENE_VERIFICATION.md`).
- **0 `.prefab` and 0 `.mat` files on disk.**
- **Final creature 3D FBX/rig/animations** — `ProceduralCreatureBuilder.cs` uses temporary Unity primitives; `Aetheris` awaits human design approval.
- **Final authored audio** — `ProceduralAudioSynth.cs` generates temporary spike waveforms.
- **Android `.apk` / `.aab`** — unbuilt (`Builds/` contains only `README.md`).

## 5. Blocked by Missing External Tools / Hardware
- Unity 6.3 LTS, Android SDK/NDK, OpenJDK, Gradle, signing credentials, Infinix Smart 7, and ARCore devices.
