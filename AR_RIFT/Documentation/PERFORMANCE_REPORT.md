# AR RIFT — Performance & Quality Report

**Measurement Status:** **NOT YET MEASURED.** No Unity Profiler capture or Android hardware run has occurred because Unity 6.3 LTS and physical Android test devices are absent from this container.

## Initial Target Budgets (To Validate on Reference Devices)
| Metric | Target | Measurement Method | Current Status |
|---|---|---|---|
| Sustained Frame Rate | >= 30 FPS for 10 min continuous | Unity Profiler + `PerformanceMonitor` log export | UNMEASURED |
| Total Reserved Memory | < 700 MB | Unity Memory Profiler (`Profiler.GetTotalReservedMemoryLong`) | UNMEASURED |
| Android APK Size | < 200 MB | `ls -lh Builds/AR_RIFT_release.apk` after IL2CPP ARM64 build | UNMEASURED |
| Thermal / Battery | No thermal throttle / crash over 15 min | Android Battery Historian / device temp log | UNMEASURED |

## Configured Quality Tiers (`QualityTierSO.cs`)
| Setting | Low (e.g., Infinix Smart 7) | Medium (Default) | High (Flagship ARCore) |
|---|---|---|---|
| FPS Cap | 30 | 30 | 60 |
| Render Scale | 0.70 | 0.85 | 1.00 |
| Anti-Aliasing | Off (0x) | Off (0x) | 2x MSAA |
| **Bloom** | **DISABLED** | **DISABLED** | Enabled |
| Dynamic Shadows | Disabled | Disabled | Hard Only |
| Max Portal Particles | 24 | 48 | 90 |
| Max Creature Texture | 1024 | 1024 | 2048 |
| Global Mipmap Limit | Half-Res (1) | Full (0) | Full (0) |
