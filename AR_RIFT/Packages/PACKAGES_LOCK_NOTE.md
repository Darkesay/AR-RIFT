# Package Lock File Note

`Packages/packages-lock.json` is intentionally NOT fabricated in this workspace.

## Why
Unity 6.3 LTS (`6000.3.x`) is not installed in the authoring container. Unity Package Manager must resolve the exact dependency hashes and transitive core package versions against the official Unity Registry when this project is first opened on a workstation with Unity 6.3 LTS installed.

## Action Required on Developer Workstation
1. Install **Unity 6.3 LTS (`6000.3.x`)** via Unity Hub with Android Build Support (OpenJDK, Android SDK & NDK Tools).
2. Open `AR_RIFT/` in Unity Hub.
3. Wait for Package Manager to resolve `Packages/manifest.json` and generate `Packages/packages-lock.json`.
4. Verify in **Window > Package Manager** that:
   - `com.unity.render-pipelines.universal` aligns with the installed `6000.3` core stream (`17.3.x`).
   - `com.unity.xr.arfoundation`, `com.unity.xr.arcore`, and `com.unity.xr.arkit` all resolve on matching `6.3.x` versions.
   - `com.unity.inputsystem` resolves on `1.20.x`.
5. Note: If Unity 6.3 reports `com.unity.ugui` includes TextMeshPro built-in (standard in Unity 6), remove the standalone `com.unity.textmeshpro` entry during first resolution.
6. Commit the generated `Packages/packages-lock.json` to Git immediately.
