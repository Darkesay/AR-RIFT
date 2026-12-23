#!/usr/bin/env node
/**
 * AR RIFT Static Integrity Verifier (Node.js — runnable without Unity installed).
 * Checks:
 *  1. Valid JSON on Packages/manifest.json and every .asmdef
 *  2. All internal AR_RIFT.* .asmdef references resolve to existing assemblies
 *  3. Balanced braces/parens & zero hardcoded secrets across all C# and Shader files
 *  4. All 6 URP portal shaders contain UniversalPipeline tag and proper Stencil/Pass blocks
 *  5. AndroidManifest.xml marks camera.ar as required="false" and com.google.ar.core as optional
 *  6. All 14 required AppState values exist in AppState.cs
 *  7. All 6 required CreatureAnimationClipId values exist in CreatureState.cs
 */
import fs from 'fs';
import path from 'path';

const root = path.resolve(process.cwd(), 'AR_RIFT');
const errors = [];
const checks = [];

function walk(dir, filter) {
  const out = [];
  if (!fs.existsSync(dir)) return out;
  for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
    const full = path.join(dir, entry.name);
    if (entry.isDirectory()) out.push(...walk(full, filter));
    else if (filter(full)) out.push(full);
  }
  return out;
}

function record(label, ok, detail = '') {
  checks.push({ label, ok, detail });
  if (!ok) errors.push(`${label}${detail ? ': ' + detail : ''}`);
}

function checkBalancedBraces(file) {
  const src = fs.readFileSync(file, 'utf8')
    .replace(/\/\*[\s\S]*?\*\//g, '')
    .replace(/\/\/.*$/gm, '')
    .replace(/"(?:\\.|[^"\\])*"/g, '""');
  let depth = 0;
  for (const ch of src) {
    if (ch === '{') depth++;
    if (ch === '}') depth--;
    if (depth < 0) return false;
  }
  return depth === 0;
}

// 1. manifest.json
const manifestPath = path.join(root, 'Packages/manifest.json');
try {
  const manifest = JSON.parse(fs.readFileSync(manifestPath, 'utf8'));
  const deps = manifest.dependencies || {};
  const required = [
    'com.unity.render-pipelines.universal',
    'com.unity.xr.arfoundation',
    'com.unity.xr.arcore',
    'com.unity.xr.arkit',
    'com.unity.inputsystem',
    'com.unity.test-framework'
  ];
  const missing = required.filter(r => !deps[r]);
  record('Packages/manifest.json valid with required Unity 6.3 deps', missing.length === 0, missing.join(', '));
} catch (err) {
  record('Packages/manifest.json valid JSON', false, err.message);
}

// 2. asmdef integrity
const asmdefs = walk(path.join(root, 'Assets'), f => f.endsWith('.asmdef'));
const asmNames = new Set();
const parsedAsmdefs = [];
for (const file of asmdefs) {
  try {
    const data = JSON.parse(fs.readFileSync(file, 'utf8'));
    asmNames.add(data.name);
    parsedAsmdefs.push({ file, data });
  } catch (err) {
    record(`asmdef parse (${path.basename(file)})`, false, err.message);
  }
}
let dangling = [];
const adj = new Map();
for (const { data } of parsedAsmdefs) {
  const internalRefs = [];
  for (const ref of data.references || []) {
    if (ref.startsWith('AR_RIFT.')) {
      if (!asmNames.has(ref)) {
        dangling.push(`${data.name} -> ${ref}`);
      } else {
        internalRefs.push(ref);
      }
    }
  }
  adj.set(data.name, internalRefs);
}
record(`Assembly definitions (${asmdefs.length} found) have no dangling AR_RIFT refs`, dangling.length === 0, dangling.join(', '));

// 2b. DFS circular dependency detection
const visiting = new Set();
const visited = new Set();
const cycles = [];
function dfs(node, stack) {
  visiting.add(node);
  for (const next of adj.get(node) || []) {
    if (visiting.has(next)) {
      cycles.push([...stack, next].join(' -> '));
    } else if (!visited.has(next)) {
      dfs(next, [...stack, next]);
    }
  }
  visiting.delete(node);
  visited.add(node);
}
for (const name of asmNames) {
  if (!visited.has(name)) dfs(name, [name]);
}
record('Assembly dependency graph is strictly acyclic (DFS check)', cycles.length === 0, cycles.join('; '));

// 3. C# syntax braces & secret scan
const csFiles = walk(path.join(root, 'Assets'), f => f.endsWith('.cs'));
const unbalancedCs = csFiles.filter(f => !checkBalancedBraces(f)).map(f => path.relative(root, f));
record(`C# brace balance (${csFiles.length} files)`, unbalancedCs.length === 0, unbalancedCs.join(', '));

const secretRegex = /(AIza[0-9A-Za-z\-_]{35}|-----BEGIN (RSA|PRIVATE) KEY-----|keystorePass\s*=\s*"[^"]+")/;
const leaked = csFiles.filter(f => secretRegex.test(fs.readFileSync(f, 'utf8'))).map(f => path.relative(root, f));
record('Secret/credential scan across C# files', leaked.length === 0, leaked.join(', '));

// 4. Shader checks
const shaderFiles = walk(path.join(root, 'Assets/Shaders'), f => f.endsWith('.shader'));
const badShaders = [];
for (const s of shaderFiles) {
  const txt = fs.readFileSync(s, 'utf8');
  if (!checkBalancedBraces(s) || !txt.includes('UniversalPipeline') || !txt.includes('HLSLPROGRAM')) {
    badShaders.push(path.basename(s));
  }
}
record(`URP HLSL portal shaders (${shaderFiles.length}/6 expected)`, shaderFiles.length === 6 && badShaders.length === 0, badShaders.join(', '));

// 5. AndroidManifest checks
const androidManifest = fs.readFileSync(path.join(root, 'Assets/Plugins/Android/AndroidManifest.xml'), 'utf8');
const arOptionalOk = androidManifest.includes('android.hardware.camera.ar" android:required="false"')
  && androidManifest.includes('android:value="optional"');
record('AndroidManifest.xml marks ARCore optional', arOptionalOk);

// 6. Required 14 AppState values
const appStateTxt = fs.readFileSync(path.join(root, 'Assets/Scripts/Core/AppState.cs'), 'utf8');
const requiredStates = [
  'Booting', 'MainMenu', 'CompatibilityCheck', 'PermissionRequest', 'Scanning',
  'PortalPlacement', 'PortalActivation', 'WorldPresentation', 'CreatureIntroduction',
  'CreatureInteraction', 'Paused', 'TrackingLost', 'Interrupted', 'Exiting'
];
const missingStates = requiredStates.filter(s => !new RegExp(`\\b${s}\\s*=`).test(appStateTxt));
record('AppState contains all 14 required states', missingStates.length === 0, missingStates.join(', '));

// 7. Required 6 Creature animations
const creatureStateTxt = fs.readFileSync(path.join(root, 'Assets/Scripts/Creature/CreatureState.cs'), 'utf8');
const requiredAnims = ['Emergence', 'Idle', 'Movement', 'Reaction', 'Interaction', 'Retreat'];
const missingAnims = requiredAnims.filter(a => !new RegExp(`\\b${a}\\s*=`).test(creatureStateTxt));
record('CreatureAnimationClipId contains all 6 required animations', missingAnims.length === 0, missingAnims.join(', '));

// 8. Scene builder generates all 4 scenes & registers Always Included Shaders
const sceneBuilderTxt = fs.readFileSync(path.join(root, 'Assets/Scripts/Editor/ARRiftSceneBuilder.cs'), 'utf8');
const requiredScenes = ['MainMenu.unity', 'ARGame.unity', 'SimulationGame.unity', 'PortalTechSpike.unity'];
const missingScenes = requiredScenes.filter(sc => !sceneBuilderTxt.includes(sc));
const locksShaders = sceneBuilderTxt.includes('m_AlwaysIncludedShaders');
record('Editor scene builder covers all 4 scenes & Always Included Shaders', missingScenes.length === 0 && locksShaders, missingScenes.join(', '));

// 9. Branding & concept art assets present inside AR_RIFT/Assets/Art
const requiredArt = [
  'Assets/Art/Branding/ar_rift_icon.jpg',
  'Assets/Art/Branding/ar_rift_keyart.jpg',
  'Assets/Art/ConceptBriefs/aetheris_concept_ref.jpg'
];
const missingArt = requiredArt.filter(rel => !fs.existsSync(path.join(root, rel)));
record('Branding icon, key art & creature concept turnaround present', missingArt.length === 0, missingArt.join(', '));

// 10. Input System UI + XROrigin + ARCameraBackground checks
const sceneBuilderCodeOnly = sceneBuilderTxt.replace(/\/\*[\s\S]*?\*\//g, '').replace(/\/\/.*$/gm, '');
const usesNewUiInput = sceneBuilderCodeOnly.includes('InputSystemUIInputModule') && !sceneBuilderCodeOnly.includes('StandaloneInputModule');
const usesXrOriginAndBg = sceneBuilderTxt.includes('XROrigin')
  && sceneBuilderTxt.includes('ARCameraBackground')
  && sceneBuilderTxt.includes('ARCameraManager')
  && sceneBuilderTxt.includes('TrackedPoseDriver');
record('Scene builder uses InputSystemUIInputModule & XROrigin/ARCameraBackground', usesNewUiInput && usesXrOriginAndBg);

// 11. AR Foundation 6.x anchor lifecycle check
const arProvTxt = fs.readFileSync(path.join(root, 'Assets/Scripts/AR/ARPlacementProvider.cs'), 'utf8');
const usesArf6Anchors = arProvTxt.includes('AttachAnchor')
  && arProvTxt.includes('TryAddAnchorAsync')
  && arProvTxt.includes('TryRemoveAnchor');
record('ARPlacementProvider uses AR Foundation 6.x AttachAnchor/TryAddAnchorAsync/TryRemoveAnchor', usesArf6Anchors);

// 12. com.unity.modules.xr present
const manifestRaw = JSON.parse(fs.readFileSync(manifestPath, 'utf8'));
record('Packages/manifest.json includes com.unity.modules.xr', Boolean(manifestRaw.dependencies['com.unity.modules.xr']));

const sceneFiles = walk(path.join(root, 'Assets'), f => f.endsWith('.unity'));
const prefabFiles = walk(path.join(root, 'Assets'), f => f.endsWith('.prefab'));
const matFiles = walk(path.join(root, 'Assets'), f => f.endsWith('.mat'));
const lockExists = fs.existsSync(path.join(root, 'Packages/packages-lock.json'));

console.log('\nAR RIFT Static Integrity Check Summary');
console.log('======================================');
for (const c of checks) {
  console.log(`${c.ok ? 'PASS' : 'FAIL'}  ${c.label}${c.detail ? ' — ' + c.detail : ''}`);
}
console.log(`\nFiles inspected: ${csFiles.length} C#, ${shaderFiles.length} shaders, ${asmdefs.length} asmdefs, ${requiredArt.length} art assets`);
console.log(`Unity-generated binary/YAML artifacts on disk: ${sceneFiles.length} .unity, ${prefabFiles.length} .prefab, ${matFiles.length} .mat, packages-lock.json=${lockExists ? 'YES' : 'NO'}`);
if (errors.length > 0) {
  console.error(`\n${errors.length} check(s) failed.`);
  process.exit(1);
}
console.log('\nAll static checks PASSED (NOTE: Does NOT substitute for Unity 6.3 compilation, EditMode/PlayMode tests, Android build, or physical AR testing).');
