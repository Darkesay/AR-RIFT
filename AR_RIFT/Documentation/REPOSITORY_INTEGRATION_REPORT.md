# AR RIFT — Repository Integration Report (Independent Verification)

**Verification Date:** 2026-12-23  
**Method:** Actual shallow `git clone --depth 1` into `/tmp/ar_rift_repos/` (kept outside `/AR_RIFT/`) and direct source/license/manifest inspection.

> **Honest Prior-Status Correction:** Prior to this independent verification turn, **none** of the three repositories below had been cloned or inspected. They were cloned and inspected during this verification pass.

---

## 1. `Unity-Technologies/arfoundation-samples`
- **URL:** `https://github.com/Unity-Technologies/arfoundation-samples`
- **Commit Inspected:** `16489599d11baf15548b1d8b632bc455c65e07ca`
- **Cloned & Inspected?** **YES** (`/tmp/ar_rift_repos/arfoundation-samples`)
- **Upstream Unity Version:** `6000.5.0b2` (`AR Foundation 6.5.0`, `ARCore 6.5.0`, `ARKit 6.5.0`, `URP 17.5.0`, `Input System 1.19.0`)
- **License Check:** `LICENSE.md` — **Unity Companion License** (permitted for Unity-dependent projects).
- **Selected Patterns & Fixes Actually Integrated into `AR_RIFT/`:**
  1. `Packages/manifest.json` — Added missing **`"com.unity.modules.xr": "1.0.0"`** (discovered by diffing against `arfoundation-samples/Packages/manifest.json`).
  2. `Assets/Scripts/AR/ARPlacementProvider.cs` — Adapted AR Foundation 6.x anchor lifecycle from `Assets/Scripts/Runtime/Anchors/ARPlaceAnchor.cs`: descriptor check (`supportsTrackableAttachments`), `AttachAnchor(plane, pose)` with `TryAddAnchorAsync(pose)` fallback, `anchorManager.trackablesChanged` removal tracking, and `TryRemoveAnchor(_activeAnchor)`.
  3. `Assets/Scripts/AR/ARCompatibilityService.cs` — Adapted `ARSession.Install()` flow from `Assets/Scripts/Runtime/SupportChecker.cs` via `RequestARCoreInstall(...)`.
- **Outdated APIs Corrected:** Replaced raw `anchorGo.AddComponent<ARAnchor>()` and direct `Destroy(_activeAnchor.gameObject)` with AR Foundation 6.x manager-owned lifecycle (`AttachAnchor` / `TryAddAnchorAsync` / `TryRemoveAnchor`).
- **Dependency Reconciliation:** Kept `AR_RIFT` pinned to **Unity 6.3 LTS** (`AR Foundation/Core/Kit 6.3.5`, `URP 17.3.0`) rather than blindly adopting beta `6000.5.0b2` / `6.5.0` versions.
- **Tested?** **Static checks only.** C# compilation & runtime anchor testing are **BLOCKED** (Unity 6.3 & physical ARCore device unavailable).

## 2. `Tongzhou-Yu/ar-portal-arfoundation`
- **URL:** `https://github.com/Tongzhou-Yu/ar-portal-arfoundation`
- **Commit Inspected:** `9c22abc4722458b83eb0a3327abba3ef03157fe8`
- **Cloned & Inspected?** **YES** (`/tmp/ar_rift_repos/ar-portal-arfoundation`)
- **Upstream Unity Version:** `2020.3.27f1c1` (`AR Foundation 4.1.7`, `ARKit 4.1.7`, **no ARCore plugin**, Built-in RP `CGPROGRAM`).
- **License Check:** **NO LICENSE file present** (only `README.md`; header in `StencilMask.shader` states `(c) 2020 Tongzhou Yu`). Legally treated as **All Rights Reserved**.
- **Files Integrated into `AR_RIFT/`:** **NONE (0 files copied).**
- **Technical Findings from Inspection:**
  - Its `Assets/Shaders/StencilMask.shader` uses legacy Built-in RP `CGPROGRAM` / `UnityCG.cginc` and **`Cull off`** — which leaks the portal world when viewed from behind.
  - Our independently authored URP 17 HLSL `Assets/Shaders/PortalStencilMask.shader` intentionally uses **`Cull Back`**, `UniversalPipeline`, and an `_ApertureOpen` iris clip.
  - Its scripts (`PlaceOnPlane.cs`, `DoorController.cs`, `PortalManager.cs`) target obsolete AR Foundation 4.1.7 / Built-in RP and were **not** merged.

## 3. `Bharath-serman/AR_Portal`
- **URL:** `https://github.com/Bharath-serman/AR_Portal`
- **Commit Inspected:** `f649791e1a34e209df123e50f47dea6d7c14eff9`
- **Cloned & Inspected?** **YES** (`/tmp/ar_rift_repos/AR_Portal`)
- **Upstream Unity Version:** `2022.3.1f1` (`AR Foundation 5.2.0`, `URP 14.0.8`, `XRI 3.1.2`, `Input System 1.13.1`).
- **License Check:** **NO LICENSE file present** (only `README.md`). Legally treated as **All Rights Reserved**.
- **Files Integrated into `AR_RIFT/`:** **NONE (0 files copied).**
- **Technical Findings from Inspection:**
  - Custom code outside Unity's Mobile AR Template / XRI Starter Assets / TMP consists only of `DisplayFPS.cs` and `LightFlicker.cs` (`Assets/_ARPortal/Source Files/Scripts/`).
  - Our `PerformanceMonitor.cs` and `PortalFrameEnergy.shader` already cover FPS profiling and energy flicker natively under Apache-2.0.
  - No assets or scripts were copied from this unlicensed repository.

---

## Summary Status
| Repository | Cloned | Inspected | License | Code Integrated | Compile/Runtime Tested |
|---|---|---|---|---|---|
| `Unity-Technologies/arfoundation-samples` | YES | YES | Unity Companion License | Adapted patterns (`manifest.json`, `ARPlacementProvider.cs`, `ARCompatibilityService.cs`) | NO (Unity 6.3 unavailable) |
| `Tongzhou-Yu/ar-portal-arfoundation` | YES | YES | NONE (All Rights Reserved) | **NONE** (rejected: unlicensed + obsolete 2020.3/BiRP + `Cull off` leak) | N/A |
| `Bharath-serman/AR_Portal` | YES | YES | NONE (All Rights Reserved) | **NONE** (rejected: unlicensed + mostly template/starter assets) | N/A |
