// SPDX-License-Identifier: Apache-2.0
using System;
using System.IO;
using System.Text;
using ARRift.Core;
using UnityEngine;

namespace ARRift.Settings
{
    /// <summary>
    /// Atomic JSON settings persistence (write temp -> flush -> replace target)
    /// so app kills or power loss never corrupt user preferences.
    /// </summary>
    public sealed class SettingsService : ISettingsService
    {
        private const string FileName = "ar_rift_settings.json";
        private readonly string _filePath;
        private readonly IDiagnosticLogger _logger;
        private SettingsData _data;

        public event Action SettingsChanged;

        public int SchemaVersion => _data.schemaVersion;

        public float MusicVolume
        {
            get => _data.musicVolume;
            set => SetFloat(ref _data.musicVolume, value);
        }

        public float SfxVolume
        {
            get => _data.sfxVolume;
            set => SetFloat(ref _data.sfxVolume, value);
        }

        public float UiVolume
        {
            get => _data.uiVolume;
            set => SetFloat(ref _data.uiVolume, value);
        }

        public bool ReducedFlashEnabled
        {
            get => _data.reducedFlashEnabled;
            set => SetBool(ref _data.reducedFlashEnabled, value);
        }

        public bool CaptionsEnabled
        {
            get => _data.captionsEnabled;
            set => SetBool(ref _data.captionsEnabled, value);
        }

        public bool HasAcceptedARSafetyWarning
        {
            get => _data.hasAcceptedARSafetyWarning;
            set => SetBool(ref _data.hasAcceptedARSafetyWarning, value);
        }

        public bool GyroscopeInSimulationEnabled
        {
            get => _data.gyroscopeInSimulationEnabled;
            set => SetBool(ref _data.gyroscopeInSimulationEnabled, value);
        }

        public GraphicsQualityTier QualityTier
        {
            get => (GraphicsQualityTier)_data.qualityTier;
            set
            {
                int next = (int)value;
                if (_data.qualityTier == next)
                {
                    return;
                }

                _data.qualityTier = next;
                _data.SanitizeAndMigrate();
                SettingsChanged?.Invoke();
            }
        }

        public SettingsService(string customDirectory = null, IDiagnosticLogger logger = null)
        {
            string dir = string.IsNullOrWhiteSpace(customDirectory)
                ? Application.persistentDataPath
                : customDirectory;
            _filePath = Path.Combine(dir, FileName);
            _logger = logger;
            _data = SettingsData.CreateDefaults();
        }

        public void Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    _data = SettingsData.CreateDefaults();
                    _logger?.Info("Settings", "No settings file found; using safe defaults.");
                    SettingsChanged?.Invoke();
                    return;
                }

                string json = File.ReadAllText(_filePath, Encoding.UTF8);
                SettingsData parsed = JsonUtility.FromJson<SettingsData>(json);
                if (parsed == null)
                {
                    throw new InvalidDataException("Parsed SettingsData was null.");
                }

                parsed.SanitizeAndMigrate();
                _data = parsed;
                _logger?.Info("Settings", $"Loaded settings schema v{_data.schemaVersion}.");
            }
            catch (Exception ex)
            {
                _data = SettingsData.CreateDefaults();
                _logger?.Warning("Settings", $"Failed to load settings, reverting to defaults: {ex.Message}");
            }

            SettingsChanged?.Invoke();
        }

        public bool Save()
        {
            string directory = Path.GetDirectoryName(_filePath);
            string tempPath = _filePath + ".tmp";

            try
            {
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                _data.SanitizeAndMigrate();
                string json = JsonUtility.ToJson(_data, true);

                using (var fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(fs, new UTF8Encoding(false)))
                {
                    writer.Write(json);
                    writer.Flush();
                    fs.Flush(true);
                }

                if (File.Exists(_filePath))
                {
                    string backupPath = _filePath + ".bak";
                    File.Replace(tempPath, _filePath, backupPath, true);
                    if (File.Exists(backupPath))
                    {
                        File.Delete(backupPath);
                    }
                }
                else
                {
                    File.Move(tempPath, _filePath);
                }

                _logger?.Info("Settings", "Settings saved atomically.");
                return true;
            }
            catch (Exception ex)
            {
                _logger?.Error("Settings", $"Atomic save failed: {ex.Message}");
                TryDelete(tempPath);
                return false;
            }
        }

        public void ResetToDefaults()
        {
            _data = SettingsData.CreateDefaults();
            Save();
            SettingsChanged?.Invoke();
        }

        private void SetFloat(ref float field, float value)
        {
            float clamped = Mathf.Clamp01(float.IsNaN(value) ? field : value);
            if (Mathf.Approximately(field, clamped))
            {
                return;
            }

            field = clamped;
            SettingsChanged?.Invoke();
        }

        private void SetBool(ref bool field, bool value)
        {
            if (field == value)
            {
                return;
            }

            field = value;
            SettingsChanged?.Invoke();
        }

        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {
                // Intentionally suppressed during cleanup.
            }
        }
    }
}
