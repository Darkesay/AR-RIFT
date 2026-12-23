# Builds Directory

No compiled Android `.apk` or `.aab` binaries are present in this directory.

## Why
This authoring container does not have:
- Unity 6.3 LTS Editor (`6000.3.x`)
- Android SDK / NDK / Build Tools
- OpenJDK / Gradle
- Signing keystore credentials

## How to Produce a Signed APK
Once opened on a machine with Unity 6.3 LTS + Android Build Support, follow `../Documentation/INSTALLATION.md` or run `../Tools/build_android_ci.sh`.

Expected output artifacts:
- `Builds/AR_RIFT_debug.apk` (unsigned/debug build for local testing)
- `Builds/AR_RIFT_release.apk` (signed APK for direct installation on Android test devices)
- `Builds/AR_RIFT_release.aab` (Android App Bundle — only if Play Store distribution is approved)
