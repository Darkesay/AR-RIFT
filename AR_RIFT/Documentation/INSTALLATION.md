# AR RIFT — Installation & Build Reproduction Guide

## Prerequisites
- **Unity 6.3 LTS (`6000.3.x`)** with **Android Build Support** (OpenJDK, Android SDK & NDK Tools)
- **Git** and **Git LFS** (`git lfs install`)
- Android test device with USB Debugging enabled (`adb`)

## Step 1: Open Project & Lock Packages
1. Open `AR_RIFT/` in Unity Hub using Unity 6.3 LTS (`6000.3.x`).
2. Allow Package Manager to resolve `Packages/manifest.json` and generate `Packages/packages-lock.json`.
3. If Unity 6 flags `com.unity.textmeshpro` as integrated into `com.unity.ugui`, remove that duplicate entry and commit `Packages/packages-lock.json`.

## Step 2: Apply Project Settings
Follow `ProjectSettings/Android_Config_Checklist.md` (notably: **ARCore = Optional**, **Initialize XR on Startup = FALSE**, **Active Input Handling = Input System Package (New)**, **IL2CPP + ARM64**).

## Step 3: Generate Configs, Shaders & All 4 Scenes
Inside Unity Editor:
1. Run menu **AR RIFT > Setup Complete Project (Configs + Shaders + All 4 Scenes)** — this generates `Assets/Settings/*`, registers all 6 shaders in `GraphicsSettings > Always Included Shaders`, creates `MainMenu.unity`, `ARGame.unity`, `SimulationGame.unity`, and `PortalTechSpike.unity`, and adds them to `EditorBuildSettings`.
2. Open **Window > General > Test Runner** and execute all **EditMode** (5 suites) and **PlayMode** (2 suites) tests.

## Step 4: Build & Install Signed Android APK
Export credentials securely in your shell (never commit them):
```bash
export ANDROID_KEYSTORE_PATH="/path/to/ar_rift_release.keystore"
export ANDROID_KEYSTORE_PASS="***"
export ANDROID_KEYALIAS_NAME="arrift"
export ANDROID_KEYALIAS_PASS="***"
UNITY_BIN="/path/to/Unity" ./AR_RIFT/Tools/build_android_ci.sh signed-apk
```
Install directly onto a connected Android device:
```bash
adb install -r AR_RIFT/Builds/AR_RIFT_release.apk
```
For debug testing without a release keystore:
```bash
UNITY_BIN="/path/to/Unity" ./AR_RIFT/Tools/build_android_ci.sh debug-apk
```
