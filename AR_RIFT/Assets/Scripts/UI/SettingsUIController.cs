// SPDX-License-Identifier: Apache-2.0
using ARRift.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ARRift.UI
{
    /// <summary>
    /// Manages volume sliders (Music/SFX/UI), Quality Tier selector (Low/Medium/High),
    /// Reduced Flash, Captions, Optional Simulation Gyro, and manual diagnostic log export.
    /// </summary>
    public sealed class SettingsUIController : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Slider uiSlider;
        [SerializeField] private Toggle reducedFlashToggle;
        [SerializeField] private Toggle captionsToggle;
        [SerializeField] private Toggle gyroToggle;
        [SerializeField] private Dropdown qualityDropdown;
        [SerializeField] private Text exportStatusText;

        private ISettingsService _settings;
        private IDiagnosticLogger _logger;

        public void Initialize(ISettingsService settings, IDiagnosticLogger logger, bool gyroSupported)
        {
            _settings = settings;
            _logger = logger;

            if (gyroToggle != null)
            {
                gyroToggle.interactable = gyroSupported;
            }

            SyncUiFromSettings();
            WireListeners();
        }

        public void SetOpen(bool isOpen)
        {
            if (panelRoot != null) panelRoot.SetActive(isOpen);
            if (isOpen) SyncUiFromSettings();
        }

        public void OnSaveAndClose()
        {
            _settings?.Save();
            SetOpen(false);
        }

        public void OnResetDefaults()
        {
            _settings?.ResetToDefaults();
            SyncUiFromSettings();
        }

        public void OnExportDiagnosticLogs()
        {
            if (_logger == null) return;
            string path = _logger.ExportLogsToFile();
            if (exportStatusText != null)
            {
                exportStatusText.text = $"Saved local log: {path}";
            }
        }

        private void SyncUiFromSettings()
        {
            if (_settings == null) return;
            if (musicSlider != null) musicSlider.SetValueWithoutNotify(_settings.MusicVolume);
            if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(_settings.SfxVolume);
            if (uiSlider != null) uiSlider.SetValueWithoutNotify(_settings.UiVolume);
            if (reducedFlashToggle != null) reducedFlashToggle.SetIsOnWithoutNotify(_settings.ReducedFlashEnabled);
            if (captionsToggle != null) captionsToggle.SetIsOnWithoutNotify(_settings.CaptionsEnabled);
            if (gyroToggle != null) gyroToggle.SetIsOnWithoutNotify(_settings.GyroscopeInSimulationEnabled);
            if (qualityDropdown != null) qualityDropdown.SetValueWithoutNotify((int)_settings.QualityTier);
        }

        private void WireListeners()
        {
            if (musicSlider != null) musicSlider.onValueChanged.AddListener(v => { _settings.MusicVolume = v; _settings.Save(); });
            if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(v => { _settings.SfxVolume = v; _settings.Save(); });
            if (uiSlider != null) uiSlider.onValueChanged.AddListener(v => { _settings.UiVolume = v; _settings.Save(); });
            if (reducedFlashToggle != null) reducedFlashToggle.onValueChanged.AddListener(v => { _settings.ReducedFlashEnabled = v; _settings.Save(); });
            if (captionsToggle != null) captionsToggle.onValueChanged.AddListener(v => { _settings.CaptionsEnabled = v; _settings.Save(); });
            if (gyroToggle != null) gyroToggle.onValueChanged.AddListener(v => { _settings.GyroscopeInSimulationEnabled = v; _settings.Save(); });
            if (qualityDropdown != null) qualityDropdown.onValueChanged.AddListener(i => { _settings.QualityTier = (GraphicsQualityTier)i; _settings.Save(); });
        }
    }
}
