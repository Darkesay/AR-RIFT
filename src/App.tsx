/**
 * @license
 * SPDX-License-Identifier: Apache-2.0
 */

import React, { useState } from 'react';
import {
  AlertTriangle,
  CheckCircle2,
  Clock,
  Cpu,
  FileCode2,
  FolderGit2,
  Layers,
  ShieldCheck,
  Smartphone,
  Sparkles,
} from 'lucide-react';

type TabId = 'overview' | 'audit' | 'architecture' | 'creature' | 'blockers';

const AUDIT_ITEMS = [
  { id: 'AUD-01', severity: 'Critical', finding: 'Infinix Smart 7 cannot be assumed to support ARCore.', status: 'Code Ready / HW Pending', file: 'ARCompatibilityService.cs' },
  { id: 'AUD-02', severity: 'Critical', finding: 'Portal must stand upright, not flat on the floor.', status: 'Code Ready / Test Authored', file: 'PlacementPose.cs' },
  { id: 'AUD-03', severity: 'Critical', finding: 'Portal rendering must use a technically validated approach.', status: '6 URP HLSL Shaders Ready', file: 'Assets/Shaders/*.shader' },
  { id: 'AUD-04', severity: 'Critical', finding: 'ARCore and ARKit must be optional, not mandatory.', status: 'Verified in Manifest', file: 'AndroidManifest.xml' },
  { id: 'AUD-05', severity: 'High', finding: 'Simulation Mode must be a real in-app fallback.', status: 'Code Ready / PlayMode Test Authored', file: 'Assets/Scripts/Simulation/' },
  { id: 'AUD-06', severity: 'High', finding: 'Creature specs must precede final modeling.', status: 'Brief & Concept Art Ready', file: 'CREATURE_DESIGN_BRIEF.md' },
  { id: 'AUD-07', severity: 'High', finding: 'Human owner required for device QA, signing, approvals.', status: 'Env-Var Signing Enforced', file: 'AndroidBuildPipeline.cs' },
  { id: 'AUD-08', severity: 'High', finding: 'AR and Simulation must share gameplay systems.', status: 'IPlacementProvider Abstraction', file: 'GameSessionController.cs' },
  { id: 'AUD-09', severity: 'High', finding: 'State machine, cleanup, and input guards must be explicit.', status: '14 States / Cleanup Coordinator', file: 'GameStateMachine.cs' },
  { id: 'AUD-10', severity: 'Medium', finding: 'Performance budgets & quality tiers must exist.', status: 'Targets Set / Unmeasured', file: 'QualityTierSO.cs' },
  { id: 'AUD-11', severity: 'Medium', finding: 'Distinguish automated checks from real device testing.', status: 'Separated Across All Docs', file: 'TEST_REPORT.md' },
];

const STATIC_CHECKS = [
  'Packages/manifest.json valid with Unity 6.3 LTS deps + com.unity.modules.xr: 1.0.0',
  'Assembly definitions (13 .asmdef files) parsed with zero dangling AR_RIFT.* references',
  'DFS circular dependency check confirmed assembly graph is strictly acyclic',
  'C# brace balance verified across all 54 source, Editor & test files',
  'Secret & credential scan passed (zero hardcoded API keys or keystore passwords)',
  '6/6 URP HLSL portal shaders contain UniversalPipeline tag & HLSLPROGRAM blocks (+ zero-normal guard)',
  'AndroidManifest.xml marks android.hardware.camera.ar required="false" & com.google.ar.core="optional"',
  'AppState.cs defines all 14 mandatory application/gameplay states',
  'CreatureState.cs defines all 6 mandatory animation slots (Emergence, Idle, Movement, Reaction, Interaction, Retreat)',
  'ARRiftSceneBuilder.cs covers all 4 scenes, locks Always Included Shaders, and persists SerializedObject refs',
  'Scene builder uses InputSystemUIInputModule (no legacy StandaloneInputModule) & XROrigin/ARCameraBackground/TrackedPoseDriver',
  'ARPlacementProvider uses AR Foundation 6.x AttachAnchor / TryAddAnchorAsync / TryRemoveAnchor (adapted from arfoundation-samples)',
  'Branding icon, key art banner, and creature concept turnaround verified inside AR_RIFT/Assets/Art/',
  '3 GitHub repos cloned & inspected (arfoundation-samples adapted; 2 unlicensed repos rejected with 0 files copied)',
];

const BLOCKERS = [
  { id: 'BLK-01', title: 'Unity 6.3 LTS & Android SDK Not Installed', detail: 'This container is Linux/Debian Node.js without Unity Editor, .NET/Mono, OpenJDK, Gradle, or Android NDK. Opening AR_RIFT/ in Unity 6.3 LTS is required to generate packages-lock.json, compile C#, and run NUnit tests.' },
  { id: 'BLK-02', title: 'Physical Android Test Phones Unavailable', detail: 'Infinix Smart 7 (Simulation Mode target), a mid-range ARCore phone, and a newer ARCore phone are required to verify real surface tracking, Vulkan vs OpenGL ES 3 stencil parity, thermals, and APK install.' },
  { id: 'BLK-03', title: 'Signing Keystore & Legal Entity Pending', detail: 'Release APK signing reads ANDROID_KEYSTORE_PATH, ANDROID_KEYSTORE_PASS, ANDROID_KEYALIAS_NAME, and ANDROID_KEYALIAS_PASS from environment variables when run by the human owner.' },
  { id: 'KI-01', title: 'Creature 3D Rig Provisional', detail: 'Concept turnaround art for Aetheris (Veyl-Pup) is ready for human approval; runtime currently uses ProceduralCreatureBuilder spike geometry.' },
];

const ASSEMBLIES = [
  { name: 'AR_RIFT.Core', role: '14-state machine, PlacementPose upright math, IPlacementProvider, ServiceLocator, AppEvents' },
  { name: 'AR_RIFT.Settings', role: 'Atomic versioned SettingsService + PortalConfigSO, CreatureConfigSO, QualityTierSO' },
  { name: 'AR_RIFT.Diagnostics', role: 'Privacy-first local DiagnosticLogger, PerformanceMonitor, ErrorRecoveryController' },
  { name: 'AR_RIFT.Audio', role: 'Pooled spatial AudioService (Music/SFX/UI) + ProceduralAudioSynth spike clips' },
  { name: 'AR_RIFT.Portal', role: 'Upright doorway rig, stencil material setup, 3D parallax pocket world, iris activation' },
  { name: 'AR_RIFT.Creature', role: 'Single-spawn guard, doorway emergence clipping sync, 6 anim slots, tap interaction' },
  { name: 'AR_RIFT.AR', role: 'Runtime ARCore/ARKit check (Infinix Smart 7 guard), Android camera permission, ARAnchor provider' },
  { name: 'AR_RIFT.Simulation', role: 'Virtual floor room, touch orbit/pinch + optional gyro, shared IPlacementProvider' },
  { name: 'AR_RIFT.Gameplay', role: 'AppBootstrap, InputRouter (UI-before-world), GameSessionController, SessionCleanupCoordinator' },
  { name: 'AR_RIFT.UI', role: 'Screens, AR safety warning, mode badge, settings UI, accessible CaptionOverlay' },
  { name: 'AR_RIFT.Editor', role: 'Config generator, PortalTechSpike.unity builder, env-var-signed Android APK/AAB pipeline' },
  { name: 'AR_RIFT.Tests.*', role: 'EditMode (4 suites) + PlayMode (10-cycle Simulation/Portal/Cleanup integration suite)' },
];

export default function App() {
  const [tab, setTab] = useState<TabId>('overview');

  return (
    <div className="min-h-screen bg-slate-950 text-slate-100">
      <header className="border-b border-slate-800 bg-slate-950/95">
        <div className="mx-auto max-w-6xl px-6 py-5 flex flex-col gap-3 md:flex-row md:items-center md:justify-between">
          <div>
            <div className="flex items-center gap-3">
              <img
                src="/src/assets/images/ar_rift_icon_1798032949192.jpg"
                alt="AR RIFT icon"
                className="h-10 w-10 rounded-lg border border-cyan-400/30 object-cover"
              />
              <div>
                <h1 className="text-xl font-semibold tracking-tight text-white">AR RIFT — Delivery Manifest <span className="text-xs font-mono font-normal text-cyan-300 ml-1.5">1.0.0-alpha.2</span></h1>
                <p className="text-xs text-slate-400">Native Unity 6.3 LTS Project in <code className="text-cyan-300">/AR_RIFT/</code></p>
              </div>
            </div>
          </div>
          <div className="rounded-md border border-amber-500/40 bg-amber-500/10 px-3 py-1.5 text-xs text-amber-200 max-w-md">
            This viewer is a <strong>documentation &amp; audit manifest</strong> — NOT a browser-based replacement for the native Unity AR game.
          </div>
        </div>
        <nav className="mx-auto max-w-6xl px-6 flex gap-1 overflow-x-auto">
          {[
            { id: 'overview', label: 'Overview & Checks', icon: ShieldCheck },
            { id: 'audit', label: 'Audit Resolution (11)', icon: CheckCircle2 },
            { id: 'architecture', label: 'Architecture (13 asmdefs)', icon: Layers },
            { id: 'creature', label: 'Creature Brief', icon: Sparkles },
            { id: 'blockers', label: 'Blockers & Next Steps', icon: AlertTriangle },
          ].map(({ id, label, icon: Icon }) => (
            <button
              key={id}
              onClick={() => setTab(id as TabId)}
              className={`flex items-center gap-2 whitespace-nowrap px-4 py-3 text-sm font-medium border-b-2 transition-colors cursor-pointer ${
                tab === id
                  ? 'border-cyan-400 text-cyan-300'
                  : 'border-transparent text-slate-400 hover:text-slate-200'
              }`}
            >
              <Icon className="h-4 w-4" />
              {label}
            </button>
          ))}
        </nav>
      </header>

      <main className="mx-auto max-w-6xl px-6 py-8">
        {tab === 'overview' && (
          <div className="space-y-6">
            <div className="rounded-xl border border-slate-800 bg-slate-900/60 overflow-hidden relative">
              <img
                src="/src/assets/images/ar_rift_keyart_1798032948858.jpg"
                alt="AR RIFT cinematic key art showing upright glowing doorway portal"
                className="w-full h-56 sm:h-72 object-cover object-right block"
              />
              <div className="absolute inset-0 bg-gradient-to-r from-slate-950/95 via-slate-950/60 to-transparent flex items-center p-6 sm:p-8">
                <div className="max-w-md space-y-2">
                  <div className="text-xs font-mono text-amber-300 uppercase tracking-wider">Independent Audit Completed — Level 3 Paused</div>
                  <h2 className="text-2xl font-semibold text-white">7 Real Bugs Fixed &amp; 3 GitHub Repos Inspected</h2>
                  <p className="text-xs text-slate-300 leading-relaxed">
                    Honest verification found 0 physical <code>.unity</code>/<code>.prefab</code>/<code>.mat</code>/<code>packages-lock.json</code> files on disk, fixed InputSystem/XROrigin/anchor/wiring bugs, and documented all 6 verification reports under <code>AR_RIFT/Documentation/</code>.
                  </p>
                </div>
              </div>
            </div>

            <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
              <div className="rounded-xl border border-slate-800 bg-slate-900/70 p-4">
                <div className="flex items-center gap-2 text-xs text-slate-400"><FileCode2 className="h-4 w-4 text-cyan-400" /> C# Source &amp; Tests</div>
                <div className="mt-2 text-2xl font-semibold text-white">54 files</div>
                <div className="mt-1 text-xs text-emerald-400">Brace-balanced (uncompiled)</div>
              </div>
              <div className="rounded-xl border border-slate-800 bg-slate-900/70 p-4">
                <div className="flex items-center gap-2 text-xs text-slate-400"><Cpu className="h-4 w-4 text-amber-400" /> Unity Binary/YAML</div>
                <div className="mt-2 text-2xl font-semibold text-amber-300">0 on disk</div>
                <div className="mt-1 text-xs text-slate-400">0 .unity / .prefab / .mat / lock</div>
              </div>
              <div className="rounded-xl border border-slate-800 bg-slate-900/70 p-4">
                <div className="flex items-center gap-2 text-xs text-slate-400"><FolderGit2 className="h-4 w-4 text-cyan-400" /> GitHub Repos Audited</div>
                <div className="mt-2 text-2xl font-semibold text-white">3 / 3 cloned</div>
                <div className="mt-1 text-xs text-emerald-400">1 licensed adapted, 2 rejected</div>
              </div>
              <div className="rounded-xl border border-slate-800 bg-slate-900/70 p-4">
                <div className="flex items-center gap-2 text-xs text-slate-400"><Smartphone className="h-4 w-4 text-cyan-400" /> Static Checks</div>
                <div className="mt-2 text-2xl font-semibold text-emerald-300">14 / 14 PASS</div>
                <div className="mt-1 text-xs text-slate-400">Categories B–G NOT RUN</div>
              </div>
            </div>

            <div className="rounded-xl border border-slate-800 bg-slate-900/60 p-6">
              <div className="flex items-center justify-between gap-4 mb-4">
                <h2 className="text-base font-semibold text-white">Static Integrity Verification (Actually Executed)</h2>
                <code className="text-xs text-emerald-300 bg-emerald-500/10 border border-emerald-500/30 px-2.5 py-1 rounded">
                  node AR_RIFT/Tools/verify_static_integrity.mjs — EXIT 0
                </code>
              </div>
              <ul className="space-y-2.5">
                {STATIC_CHECKS.map((line) => (
                  <li key={line} className="flex items-start gap-2.5 text-sm text-slate-300">
                    <CheckCircle2 className="h-4 w-4 text-emerald-400 shrink-0 mt-0.5" />
                    <span>{line}</span>
                  </li>
                ))}
              </ul>
              <p className="mt-4 text-xs text-slate-400 border-t border-slate-800 pt-3">
                Honesty boundary: Static checks verify file integrity, dependencies, shaders, and policy constraints — they do <strong>NOT</strong> substitute for Unity 6.3 compilation, NUnit execution, APK signing, or physical ARCore device testing.
              </p>
            </div>
          </div>
        )}

        {tab === 'audit' && (
          <div className="rounded-xl border border-slate-800 bg-slate-900/60 overflow-hidden">
            <div className="px-6 py-4 border-b border-slate-800">
              <h2 className="text-base font-semibold text-white">Engineering Audit Resolution Matrix</h2>
              <p className="text-xs text-slate-400 mt-1">Full markdown report at <code>AR_RIFT/Documentation/ENGINEERING_AUDIT_RESOLUTION.md</code></p>
            </div>
            <div className="overflow-x-auto">
              <table className="w-full text-left text-sm">
                <thead className="bg-slate-900 text-xs uppercase tracking-wider text-slate-400 border-b border-slate-800">
                  <tr>
                    <th className="px-5 py-3">ID</th>
                    <th className="px-5 py-3">Severity</th>
                    <th className="px-5 py-3">Audit Finding</th>
                    <th className="px-5 py-3">Primary File</th>
                    <th className="px-5 py-3">Status</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-800/80">
                  {AUDIT_ITEMS.map((item) => (
                    <tr key={item.id} className="hover:bg-slate-800/30">
                      <td className="px-5 py-3 font-mono text-xs text-cyan-300">{item.id}</td>
                      <td className="px-5 py-3">
                        <span className={`text-xs font-medium px-2 py-0.5 rounded ${
                          item.severity === 'Critical'
                            ? 'bg-rose-500/15 text-rose-300 border border-rose-500/30'
                            : item.severity === 'High'
                            ? 'bg-amber-500/15 text-amber-300 border border-amber-500/30'
                            : 'bg-sky-500/15 text-sky-300 border border-sky-500/30'
                        }`}>
                          {item.severity}
                        </span>
                      </td>
                      <td className="px-5 py-3 text-slate-200">{item.finding}</td>
                      <td className="px-5 py-3 font-mono text-xs text-slate-400">{item.file}</td>
                      <td className="px-5 py-3 text-xs text-emerald-300">{item.status}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {tab === 'architecture' && (
          <div className="space-y-6">
            <div className="grid gap-3 md:grid-cols-2">
              {ASSEMBLIES.map((asm) => (
                <div key={asm.name} className="rounded-lg border border-slate-800 bg-slate-900/60 p-4">
                  <div className="font-mono text-sm font-medium text-cyan-300">{asm.name}</div>
                  <p className="text-xs text-slate-300 mt-1.5 leading-relaxed">{asm.role}</p>
                </div>
              ))}
            </div>
            <div className="rounded-xl border border-slate-800 bg-slate-900/60 p-5 text-sm text-slate-300">
              <h3 className="font-semibold text-white mb-2">Pinned Unity 6.3 LTS Packages (<code className="text-cyan-300">AR_RIFT/Packages/manifest.json</code>)</h3>
              <p className="text-xs text-slate-400 mb-3">Note: <code>packages-lock.json</code> must be generated by Unity 6.3 Package Manager upon first open (never fabricated).</p>
              <div className="grid sm:grid-cols-2 gap-2 font-mono text-xs text-slate-300">
                <div>com.unity.render-pipelines.universal: <span className="text-cyan-300">17.3.0</span></div>
                <div>com.unity.xr.arfoundation: <span className="text-cyan-300">6.3.5</span></div>
                <div>com.unity.xr.arcore: <span className="text-cyan-300">6.3.5</span></div>
                <div>com.unity.xr.arkit: <span className="text-cyan-300">6.3.5</span></div>
                <div>com.unity.inputsystem: <span className="text-cyan-300">1.20.1</span></div>
                <div>com.unity.test-framework: <span className="text-cyan-300">1.6.0</span></div>
              </div>
            </div>
          </div>
        )}

        {tab === 'creature' && (
          <div className="space-y-6">
            <div className="rounded-xl border border-slate-800 bg-slate-900/60 overflow-hidden">
              <div className="p-5 border-b border-slate-800 flex flex-wrap items-center justify-between gap-2">
                <div>
                  <h2 className="text-base font-semibold text-white">Recommended Concept: Aetheris (Veyl-Pup)</h2>
                  <p className="text-xs text-slate-400 mt-0.5">Provisional turnaround reference — awaiting human design sign-off before final 3D modeling</p>
                </div>
                <span className="text-xs px-2.5 py-1 rounded border border-amber-500/30 bg-amber-500/10 text-amber-200">Provisional — Pending Approval</span>
              </div>
              <img
                src="/src/assets/images/aetheris_concept_ref_1798028505068.jpg"
                alt="Aetheris Veyl-Pup creature concept turnaround sheet showing front, side, back, and three-quarter silhouettes"
                className="w-full h-auto block bg-slate-950"
              />
              <div className="p-5 grid gap-4 sm:grid-cols-4 text-xs">
                <div><div className="text-slate-400">Height Target</div><div className="text-white font-medium mt-1">~1.05 m</div></div>
                <div><div className="text-slate-400">Poly Budget</div><div className="text-white font-medium mt-1">&le; 20,000 tris</div></div>
                <div><div className="text-slate-400">Rig / Bones</div><div className="text-white font-medium mt-1">&le; 40 bones</div></div>
                <div><div className="text-slate-400">Texture Set</div><div className="text-white font-medium mt-1">2048 (1024 Low)</div></div>
              </div>
            </div>
            <div className="rounded-xl border border-slate-800 bg-slate-900/60 p-5 text-xs text-slate-300 space-y-2">
              <div className="text-sm font-semibold text-white">6 Mandatory Animation Slots (<code className="text-cyan-300">CreatureAnimationClipId</code>)</div>
              <p>Emergence &middot; Idle &middot; Movement &middot; Reaction &middot; Interaction &middot; Retreat — documented with alternative concepts (Sporeling Sentinel, Prism Drake) in <code>AR_RIFT/Documentation/CREATURE_DESIGN_BRIEF.md</code>.</p>
            </div>
          </div>
        )}

        {tab === 'blockers' && (
          <div className="space-y-4">
            {BLOCKERS.map((b) => (
              <div key={b.id} className="rounded-xl border border-amber-500/30 bg-amber-500/5 p-5 flex gap-3">
                <Clock className="h-5 w-5 text-amber-300 shrink-0 mt-0.5" />
                <div>
                  <div className="text-sm font-semibold text-amber-200">{b.id} — {b.title}</div>
                  <p className="text-sm text-slate-300 mt-1 leading-relaxed">{b.detail}</p>
                </div>
              </div>
            ))}
            <div className="rounded-xl border border-slate-800 bg-slate-900/60 p-5 text-sm text-slate-300">
              <h3 className="font-semibold text-white mb-2">Next Steps on Developer Workstation</h3>
              <ol className="list-decimal list-inside space-y-1.5 text-slate-300">
                <li>Open <code>AR_RIFT/</code> in <strong>Unity 6.3 LTS (6000.3.x)</strong> with Android Build Support &amp; commit generated <code>packages-lock.json</code>.</li>
                <li>Apply <code>ProjectSettings/Android_Config_Checklist.md</code> (ARCore Optional, XR on Startup OFF, IL2CPP + ARM64).</li>
                <li>Run <strong>AR RIFT &rarr; Generate Default ScriptableObject Configs</strong> and <strong>Generate Portal Technical Spike Scene</strong>.</li>
                <li>Execute EditMode &amp; PlayMode suites in Unity Test Runner, verify Vulkan + OpenGL ES 3 stencil rendering.</li>
                <li>Supply signing env vars and run <code>./AR_RIFT/Tools/build_android_ci.sh signed-apk</code>, then test on Infinix Smart 7 &amp; ARCore phones.</li>
              </ol>
            </div>
          </div>
        )}
      </main>
    </div>
  );
}
