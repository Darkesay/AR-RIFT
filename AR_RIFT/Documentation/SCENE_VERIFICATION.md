# AR RIFT — Scene Verification Report

**Verification Date:** 2026-12-23  
**Physical `.unity` Scene File Count on Disk:** **`0`** (`find AR_RIFT -name '*.unity'` returned empty).

## Critical Transparency Statement
**NONE of the four scenes physically exist as `.unity` files yet.**  
They exist **only as C# generator methods** inside `AR_RIFT/Assets/Scripts/Editor/ARRiftSceneBuilder.cs`. Unity 6.3 Editor is required to execute `ARRiftSceneBuilder.SetupCompleteProject()` and serialize valid `.unity` files with real GUID/fileID references.

## Scene Builder Audit & Fixes Applied
| Scene Name | `.unity` File Exists? | Generator Method | Issues Found & Fixed in Audit | Verified Run in Unity? |
|---|---|---|---|---|
| `MainMenu` | **NO (0 files)** | `GenerateMainMenuScene()` | Added `MainMenuNavigator.cs`, `SettingsPanel`, `InputSystemUIInputModule`, and persistent `Button.onClick` listeners (`Enter AR`, `Simulation Mode`, `Settings`, `Close`). | **NO** |
| `ARGame` | **NO (0 files)** | `GenerateARGameScene()` | Added missing **`XROrigin`**, **`ARCameraManager`**, **`ARCameraBackground`**, **`TrackedPoseDriver`**, `SerializedObject` field persistence (`arSession`, `ARPlacementProvider`, `AppBootstrap.autoStartMode = AR`), `InputSystemUIInputModule`, and persistent HUD button listeners. | **NO** |
| `SimulationGame` | **NO (0 files)** | `GenerateSimulationGameScene()` | Added `SerializedObject` field persistence (`targetCamera`, `SimulationPlacementProvider`, `AppBootstrap.autoStartMode = Simulation`), `InputSystemUIInputModule`, and persistent HUD button listeners (`Activate Rift`, `Restart`, `Main Menu`). | **NO** |
| `PortalTechSpike` | **NO (0 files)** | `GeneratePortalSpikeScene()` | Already sets upright portal at origin facing viewer with `SimulationEnvironmentBuilder` and `SimulationCameraController`. | **NO** |

## Still Incomplete in Generated Scenes
Even after Unity runs `SetupCompleteProject()`:
- `ARGame` and `SimulationGame` HUD panels do **not** yet wire all optional overlay GameObjects (`pausePanel`, `trackingLostPanel`, `errorFallbackPanel`, `safetyWarningPanel`, `permissionPanel`, `captionOverlay`, `settingsUi`) on `UIRootController` — those serialized fields still need prefab/UI authoring inside Unity Editor.
- `MainMenu`'s `SettingsPanel` currently displays a placeholder label and Close button — binding sliders/toggles to `SettingsUIController` inside Unity Editor remains required for final release UI.
