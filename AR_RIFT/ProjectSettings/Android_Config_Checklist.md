# Android Project Settings Checklist (Unity 6.3 LTS)

Apply and verify these settings inside **Edit > Project Settings > Player > Android** when opening `AR_RIFT/` in Unity 6.3 LTS:

1. **Identification**
   - Company Name: `ARRiftStudio` (replace with legal entity before release)
   - Product Name: `AR RIFT`
   - Package Name: `com.arrift.mobile`
   - Version: `1.0.0-alpha.1`
   - Bundle Version Code: `1`

2. **Minimum & Target API**
   - Minimum API Level: **Android 7.0 (API 24)** (baseline for Simulation Mode + ARCore Optional)
   - Target API Level: **Automatic (highest installed)** — must meet current Google Play requirement (API 35+ for store submission)

3. **Scripting & Architecture**
   - Scripting Backend: **IL2CPP**
   - Target Architectures: **ARM64** (required for Play & modern Android; add ARMv7 only if testing legacy 32-bit Infinix Smart 7 variants)
   - Active Input Handling: **Input System Package (New)**

4. **Graphics APIs**
   - Uncheck **Auto Graphics API** during the Portal Technical Spike to test explicitly:
     - **Pass 1:** `OpenGLES3` first, `Vulkan` second (maximum compatibility on Unisoc/PowerVR/Mali low-end GPUs such as Infinix Smart 7)
     - **Pass 2:** `Vulkan` first, `OpenGLES3` second (verify stencil read/write parity in `PortalStencilMask.shader` and `PortalWorldLit.shader`)
   - Disable **Multithreaded Rendering** only if a specific device exhibits stencil flicker during testing.

5. **XR Plug-in Management (Android)**
   - Enable **Google ARCore** provider.
   - Set **Requirement** to **Optional** (CRITICAL: allows installation on Infinix Smart 7 and other non-ARCore devices).
   - Enable **Initialize XR on Startup** = **FALSE** (so Simulation Mode never triggers an ARCore error popup on unsupported hardware; `ARSessionManager` initializes XR dynamically only when the user selects AR Mode and compatibility passes).

6. **Publishing Settings**
   - Check **Custom Main Manifest** (points to `Assets/Plugins/Android/AndroidManifest.xml`).
   - Do **NOT** store keystore passwords in `ProjectSettings.asset`. Use environment variables (`ANDROID_KEYSTORE_PATH`, `ANDROID_KEYSTORE_PASS`, `ANDROID_KEYALIAS_NAME`, `ANDROID_KEYALIAS_PASS`) with `Tools/build_android_ci.sh`.
