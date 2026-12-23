// SPDX-License-Identifier: Apache-2.0
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ARRift.Editor
{
    /// <summary>
    /// Batchmode Android APK / AAB build pipeline.
    /// Reads all signing credentials strictly from environment variables — NEVER hardcoded.
    /// </summary>
    public static class AndroidBuildPipeline
    {
        public static void BuildSignedApkFromCli()
        {
            BuildAndroid(isAppBundle: false, outputFileName: "AR_RIFT_release.apk");
        }

        public static void BuildDebugApkFromCli()
        {
            BuildAndroid(isAppBundle: false, outputFileName: "AR_RIFT_debug.apk", forceDebug: true);
        }

        public static void BuildSignedAabFromCli()
        {
            BuildAndroid(isAppBundle: true, outputFileName: "AR_RIFT_release.aab");
        }

        private static void BuildAndroid(bool isAppBundle, string outputFileName, bool forceDebug = false)
        {
            string outputDir = Path.GetFullPath("Builds");
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, outputFileName);

            string[] scenes = EditorBuildSettings.scenes.Length > 0
                ? Array.ConvertAll(EditorBuildSettings.scenes, s => s.path)
                : new[] { "Assets/Scenes/PortalTechSpike.unity" };

            EditorUserBuildSettings.buildAppBundle = isAppBundle;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            if (!forceDebug)
            {
                string keystorePath = Environment.GetEnvironmentVariable("ANDROID_KEYSTORE_PATH");
                string keystorePass = Environment.GetEnvironmentVariable("ANDROID_KEYSTORE_PASS");
                string keyaliasName = Environment.GetEnvironmentVariable("ANDROID_KEYALIAS_NAME");
                string keyaliasPass = Environment.GetEnvironmentVariable("ANDROID_KEYALIAS_PASS");

                if (!string.IsNullOrEmpty(keystorePath) && File.Exists(keystorePath))
                {
                    PlayerSettings.Android.useCustomKeystore = true;
                    PlayerSettings.Android.keystoreName = keystorePath;
                    PlayerSettings.Android.keystorePass = keystorePass ?? string.Empty;
                    PlayerSettings.Android.keyaliasName = keyaliasName ?? string.Empty;
                    PlayerSettings.Android.keyaliasPass = keyaliasPass ?? string.Empty;
                }
                else
                {
                    throw new InvalidOperationException(
                        "ANDROID_KEYSTORE_PATH is missing or does not exist. Refusing to pretend a signed build succeeded.");
                }
            }

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = forceDebug ? BuildOptions.Development : BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new Exception($"Android build failed: {report.summary.result} (errors={report.summary.totalErrors})");
            }

            Debug.Log($"[AR_RIFT.Editor] Build succeeded: {outputPath} ({report.summary.totalSize / (1024 * 1024)} MB)");
        }
    }
}
