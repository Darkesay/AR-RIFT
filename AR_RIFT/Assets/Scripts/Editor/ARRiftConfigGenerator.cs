// SPDX-License-Identifier: Apache-2.0
using System.IO;
using ARRift.Core;
using ARRift.Settings;
using UnityEditor;
using UnityEngine;

namespace ARRift.Editor
{
    public static class ARRiftConfigGenerator
    {
        private const string ConfigRoot = "Assets/Settings";

        [MenuItem("AR RIFT/Generate Default ScriptableObject Configs")]
        public static void GenerateAllConfigs()
        {
            Directory.CreateDirectory(ConfigRoot);
            CreateOrKeep<PortalConfigSO>($"{ConfigRoot}/PortalConfig_Default.asset");
            CreateOrKeep<CreatureConfigSO>($"{ConfigRoot}/CreatureConfig_Provisional.asset");

            CreateQualityTier($"{ConfigRoot}/QualityTier_Low.asset", GraphicsQualityTier.Low);
            CreateQualityTier($"{ConfigRoot}/QualityTier_Medium.asset", GraphicsQualityTier.Medium);
            CreateQualityTier($"{ConfigRoot}/QualityTier_High.asset", GraphicsQualityTier.High);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[AR_RIFT.Editor] Generated default ScriptableObject configs under Assets/Settings/.");
        }

        private static void CreateOrKeep<T>(string path) where T : ScriptableObject
        {
            if (AssetDatabase.LoadAssetAtPath<T>(path) != null) return;
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<T>(), path);
        }

        private static void CreateQualityTier(string path, GraphicsQualityTier tier)
        {
            if (AssetDatabase.LoadAssetAtPath<QualityTierSO>(path) != null) return;
            QualityTierSO asset = QualityTierSO.CreateRuntimeDefault(tier);
            AssetDatabase.CreateAsset(asset, path);
        }
    }
}
