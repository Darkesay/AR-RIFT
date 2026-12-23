// SPDX-License-Identifier: Apache-2.0
using System;
using ARRift.Core;
using UnityEngine;

namespace ARRift.Settings
{
    /// <summary>
    /// Versioned settings payload serialized to JSON on device.
    /// Zero credentials or PII are stored here.
    /// </summary>
    [Serializable]
    public sealed class SettingsData
    {
        public const int CurrentSchemaVersion = 1;

        public int schemaVersion = CurrentSchemaVersion;
        public float musicVolume = 0.65f;
        public float sfxVolume = 0.90f;
        public float uiVolume = 0.80f;
        public bool reducedFlashEnabled = false;
        public bool captionsEnabled = true;
        public bool hasAcceptedARSafetyWarning = false;
        public bool gyroscopeInSimulationEnabled = false;
        public int qualityTier = (int)GraphicsQualityTier.Medium;

        public static SettingsData CreateDefaults()
        {
            return new SettingsData
            {
                schemaVersion = CurrentSchemaVersion,
                musicVolume = 0.65f,
                sfxVolume = 0.90f,
                uiVolume = 0.80f,
                reducedFlashEnabled = false,
                captionsEnabled = true,
                hasAcceptedARSafetyWarning = false,
                gyroscopeInSimulationEnabled = false,
                qualityTier = (int)GraphicsQualityTier.Medium
            };
        }

        public void SanitizeAndMigrate()
        {
            if (schemaVersion < CurrentSchemaVersion)
            {
                // Future schema migrations go here.
                schemaVersion = CurrentSchemaVersion;
            }

            musicVolume = Mathf.Clamp01(float.IsNaN(musicVolume) ? 0.65f : musicVolume);
            sfxVolume = Mathf.Clamp01(float.IsNaN(sfxVolume) ? 0.90f : sfxVolume);
            uiVolume = Mathf.Clamp01(float.IsNaN(uiVolume) ? 0.80f : uiVolume);

            if (qualityTier < (int)GraphicsQualityTier.Low || qualityTier > (int)GraphicsQualityTier.High)
            {
                qualityTier = (int)GraphicsQualityTier.Medium;
            }
        }
    }
}
