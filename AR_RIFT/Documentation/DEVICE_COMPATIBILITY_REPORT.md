# AR RIFT — Device Compatibility Report

> **Important:** Simulation Mode results NEVER prove real-world ARCore compatibility.

| Device Tier | Example Model | Expected Mode | ARCore Policy | Test Status |
|---|---|---|---|---|
| Low-End Non-AR Target | **Infinix Smart 7** (`X6515` / `X6517`) | **Simulation Mode** (unless exact SKU is independently verified for ARCore) | Optional — app installs cleanly without Google Play Services for AR | **NOT YET TESTED ON HARDWARE** |
| Mid-Range ARCore Target | Pending selection by human owner (e.g., Samsung Galaxy A-series / Pixel a-series) | **AR Mode** + Simulation Mode available | Runtime `ARSession.CheckAvailability()` | **DEVICE PENDING** |
| Newer ARCore Target | Pending selection by human owner (Android 14/15 flagship) | **AR Mode** (Vulkan & OpenGL ES 3 validation) | Runtime `ARSession.CheckAvailability()` | **DEVICE PENDING** |
| iOS (Future Target) | iPhone (ARKit) | Architecture prepared (`com.unity.xr.arkit: 6.3.5`) | Not built — requires macOS + Xcode | **OUT OF SCOPE / UNBUILT** |
