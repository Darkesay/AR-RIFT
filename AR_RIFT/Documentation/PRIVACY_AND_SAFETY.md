# AR RIFT — Privacy, Permissions & Safety

- **Camera Usage:** Requested strictly at runtime when the player enters **AR Mode**. Camera frames are processed locally by ARCore/ARKit strictly for surface tracking and rendering; AR RIFT never records, uploads, or stores camera imagery.
- **Simulation Mode:** Requires **zero** camera permission and works fully offline.
- **Telemetry & Crash Reporting:** **None in v1.0.** Local diagnostic logs (`DiagnosticLogger.cs`) stay on device and are exported only when manually triggered inside Settings.
- **AR Safety Warning:** Displayed before first AR Mode entry reminding players to stay aware of physical surroundings, avoid stairs/traffic/hazards, and supervise younger players.
- **Accessibility:** Includes **Reduced Flash** mode (clamps portal energy intensity & pulse speed), **Captions** overlay for audio cues, and readable touch targets (`>= 48dp` recommendation in UI prefabs).
