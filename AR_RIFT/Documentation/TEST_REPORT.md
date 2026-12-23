# AR RIFT — Test Report

> **Strict Truthfulness Policy:** Static code checks are NOT Unity compilation. Simulation Mode tests are NOT real AR tests. An APK build is NOT proof of successful device install.

## 1. Executed in This Authoring Container
Run command: `node AR_RIFT/Tools/verify_static_integrity.mjs` (exit code `0`) — inspected **53 C# files, 6 URP HLSL shaders, 13 `.asmdef` files, 3 art assets**.

| Test ID | Scope | Tool Executed | Result | Evidence |
|---|---|---|---|---|
| STATIC-01 | `Packages/manifest.json` JSON + required Unity 6.3 packages | `verify_static_integrity.mjs` | **PASS** | Required deps verified (`universal`, `arfoundation`, `arcore`, `arkit`, `inputsystem`, `test-framework`) |
| STATIC-02 | `.asmdef` JSON validity & dangling reference check | `verify_static_integrity.mjs` | **PASS** | 13 `.asmdef` files parsed; zero dangling `AR_RIFT.*` refs |
| STATIC-03 | Assembly dependency graph acyclicity (DFS cycle detector) | `verify_static_integrity.mjs` | **PASS** | Zero circular dependencies detected |
| STATIC-04 | C# brace balance & hardcoded secret scan | `verify_static_integrity.mjs` | **PASS** | 53/53 C# files balanced; zero leaked keys/keystore passwords |
| STATIC-05 | 6/6 URP HLSL portal shaders contain `UniversalPipeline` + `HLSLPROGRAM` | `verify_static_integrity.mjs` | **PASS** | 6/6 shaders verified |
| STATIC-06 | `AndroidManifest.xml` marks ARCore `required="false"` & `optional` | `verify_static_integrity.mjs` | **PASS** | Optional ARCore flags confirmed |
| STATIC-07 | All 14 `AppState` values & all 6 `CreatureAnimationClipId` values present | `verify_static_integrity.mjs` | **PASS** | 14/14 states & 6/6 animation slots confirmed |
| STATIC-08 | Scene builder covers all 4 scenes & `m_AlwaysIncludedShaders` | `verify_static_integrity.mjs` | **PASS** | `MainMenu`, `ARGame`, `SimulationGame`, `PortalTechSpike` |
| STATIC-09 | Branding icon, key art, and creature turnaround present | `verify_static_integrity.mjs` | **PASS** | 3/3 art assets verified in `Assets/Art/` |

## 2. Automated Unity Test Framework Suites (Authored — NOT YET EXECUTED)
Blocked on missing **Unity 6.3 LTS (`6000.3.x`)** and **.NET/Mono** in container:
- `UT-EDIT-01`: `GameStateMachineTests` (boot lock, full loop, overlay resume, rejection event) — **NOT RUN**
- `UT-EDIT-02`: `PlacementPoseTests` (upright doorway verticality, horizontal floor filter) — **NOT RUN**
- `UT-EDIT-03`: `SettingsPersistenceTests` (atomic save/load, corrupted JSON fallback) — **NOT RUN**
- `UT-EDIT-04`: `InputGuardAndCreatureEnumTests` (UI-before-world, drag/debounce, 6 anim slots) — **NOT RUN**
- `UT-EDIT-05`: `ErrorRecoveryAndBudgetTests` (AR fallback, tracking lost/restored, tri/bone/tex budgets, pool cap, reaction captions) — **NOT RUN**
- `UT-PLAY-01`: `SimulationAndPortalPlayModeTests` (10 consecutive Simulation placement, duplicate guard, activation, cleanup cycles) — **NOT RUN**
- `UT-PLAY-02`: `PortalPoolAndReticlePlayModeTests` (zero-GC mote recycling cap, upright reticle visibility) — **NOT RUN**

## 3. Manual & Physical Device Tests (NOT YET EXECUTED)
Blocked on missing **Android SDK/APK** and **physical test phones**:
- `MAN-01` Complete game loop (10 consecutive cycles on device) — **PENDING**
- `MAN-02` Camera permission rationale, denial, permanent denial, Settings return recheck — **PENDING**
- `MAN-03` Infinix Smart 7 Simulation Mode fallback & low-end perf — **PENDING**
- `MAN-04` Mid-range ARCore phone floor detection, upright portal anchor, tracking loss recovery — **PENDING**
- `MAN-05` Newer ARCore phone Vulkan vs OpenGL ES 3 stencil verification — **PENDING**
- `MAN-06` 15-minute sustained thermal, FPS, battery, and background/resume soak test — **PENDING**
