// SPDX-License-Identifier: Apache-2.0
using System;
using System.IO;
using ARRift.Core;
using ARRift.Settings;
using NUnit.Framework;

namespace ARRift.Tests.EditMode
{
    public sealed class SettingsPersistenceTests
    {
        private string _tempDir;

        [SetUp]
        public void SetUp()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "ar_rift_settings_test_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, true);
            }
        }

        [Test]
        public void AtomicSaveAndLoad_PreservesAllValues()
        {
            var writer = new SettingsService(_tempDir);
            writer.MusicVolume = 0.25f;
            writer.SfxVolume = 0.77f;
            writer.UiVolume = 0.44f;
            writer.ReducedFlashEnabled = true;
            writer.CaptionsEnabled = false;
            writer.QualityTier = GraphicsQualityTier.Low;
            Assert.IsTrue(writer.Save());

            var reader = new SettingsService(_tempDir);
            reader.Load();

            Assert.AreEqual(SettingsData.CurrentSchemaVersion, reader.SchemaVersion);
            Assert.AreEqual(0.25f, reader.MusicVolume, 0.001f);
            Assert.AreEqual(0.77f, reader.SfxVolume, 0.001f);
            Assert.AreEqual(0.44f, reader.UiVolume, 0.001f);
            Assert.IsTrue(reader.ReducedFlashEnabled);
            Assert.IsFalse(reader.CaptionsEnabled);
            Assert.AreEqual(GraphicsQualityTier.Low, reader.QualityTier);
        }

        [Test]
        public void CorruptedJson_FallsBackSafelyToDefaults()
        {
            File.WriteAllText(Path.Combine(_tempDir, "ar_rift_settings.json"), "{corrupted-json");
            var service = new SettingsService(_tempDir);
            service.Load();

            Assert.AreEqual(SettingsData.CurrentSchemaVersion, service.SchemaVersion);
            Assert.AreEqual(GraphicsQualityTier.Medium, service.QualityTier);
            Assert.IsTrue(service.CaptionsEnabled);
        }
    }
}
