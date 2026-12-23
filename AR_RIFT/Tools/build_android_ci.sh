#!/usr/bin/env bash
set -euo pipefail

# AR RIFT Batchmode Android Build Script (Requires Unity 6.3 LTS + Android Build Support)
# Signing credentials MUST be supplied via environment variables; never commit secrets.

UNITY_BIN="${UNITY_BIN:-unity-editor}"
PROJECT_PATH="$(cd "$(dirname "$0")/.." && pwd)"
MODE="${1:-debug-apk}" # debug-apk | signed-apk | signed-aab

if ! command -v "$UNITY_BIN" >/dev/null 2>&1; then
  echo "ERROR: Unity Editor binary '$UNITY_BIN' not found. Install Unity 6.3 LTS (6000.3.x) first." >&2
  exit 1
fi

case "$MODE" in
  debug-apk)
    METHOD="ARRift.Editor.AndroidBuildPipeline.BuildDebugApkFromCli"
    ;;
  signed-apk)
    : "${ANDROID_KEYSTORE_PATH:?Set ANDROID_KEYSTORE_PATH}"
    : "${ANDROID_KEYSTORE_PASS:?Set ANDROID_KEYSTORE_PASS}"
    : "${ANDROID_KEYALIAS_NAME:?Set ANDROID_KEYALIAS_NAME}"
    : "${ANDROID_KEYALIAS_PASS:?Set ANDROID_KEYALIAS_PASS}"
    METHOD="ARRift.Editor.AndroidBuildPipeline.BuildSignedApkFromCli"
    ;;
  signed-aab)
    : "${ANDROID_KEYSTORE_PATH:?Set ANDROID_KEYSTORE_PATH}"
    : "${ANDROID_KEYSTORE_PASS:?Set ANDROID_KEYSTORE_PASS}"
    : "${ANDROID_KEYALIAS_NAME:?Set ANDROID_KEYALIAS_NAME}"
    : "${ANDROID_KEYALIAS_PASS:?Set ANDROID_KEYALIAS_PASS}"
    METHOD="ARRift.Editor.AndroidBuildPipeline.BuildSignedAabFromCli"
    ;;
  *)
    echo "Usage: $0 [debug-apk|signed-apk|signed-aab]" >&2
    exit 2
    ;;
esac

echo "Building AR RIFT ($MODE) from $PROJECT_PATH..."
"$UNITY_BIN" -batchmode -nographics -quit \
  -projectPath "$PROJECT_PATH" \
  -buildTarget Android \
  -executeMethod "$METHOD" \
  -logFile "$PROJECT_PATH/Builds/unity_build_${MODE}.log"

echo "Build finished. Inspect $PROJECT_PATH/Builds/unity_build_${MODE}.log"
