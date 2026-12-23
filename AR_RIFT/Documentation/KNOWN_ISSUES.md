# AR RIFT — Known Issues & Blockers

| ID | Severity | Issue / Blocker | Impact | Mitigation / Next Step |
|---|---|---|---|---|
| BLK-01 | **Blocker** | Unity 6.3 LTS (`6000.3.x`), .NET/Mono, Android SDK/NDK, OpenJDK, and Gradle are not installed in this container. | Cannot compile C# in Unity, generate `packages-lock.json`, run NUnit suites, or build signed APK/AAB here. | Open `AR_RIFT/` on a workstation with Unity 6.3 LTS + Android Build Support. |
| BLK-02 | **Blocker** | Physical test phones (Infinix Smart 7, mid-range ARCore, newer ARCore) are unavailable. | Cannot verify real AR plane tracking, stencil behavior on mobile GPUs, thermal throttle, or APK install. | Human owner to provision test devices and execute `Documentation/TEST_REPORT.md` matrix. |
| BLK-03 | **Blocker** | Android signing keystore & legal company identifier pending human owner approval. | Release APK cannot be signed here. | Supply keystore via `ANDROID_KEYSTORE_*` env vars when running `Tools/build_android_ci.sh`. |
| KI-01 | **High** | Creature 3D model, rig, and authored animations are provisional spike primitives. | Not final release visual quality. | Obtain human approval on `Documentation/CREATURE_DESIGN_BRIEF.md` concept, then commission/model final FBX within budget. |
| KI-02 | **Medium** | `Packages/manifest.json` includes `com.unity.textmeshpro` for backwards familiarity; Unity 6 merges TMP into `com.unity.ugui`. | Package Manager may prompt removal/consolidation on first open. | Remove redundant entry if flagged by Unity 6.3 Package Manager and commit generated `packages-lock.json`. |
| KI-03 | **Medium** | Final authored audio (music/SFX/creature vocals) not yet imported. | Spike uses `ProceduralAudioSynth` waveforms. | Replace clips on `AudioService` prefab while preserving Music/SFX/UI mixer groups. |
| KI-04 | **Low** | No macOS/Xcode environment available. | iOS build unverified (`com.unity.xr.arkit` included only as architectural readiness). | Build on macOS once Android milestone passes. |
