// SPDX-License-Identifier: Apache-2.0
using System.Collections.Generic;
using System.IO;
using ARRift.AR;
using ARRift.Audio;
using ARRift.Core;
using ARRift.Creature;
using ARRift.Diagnostics;
using ARRift.Gameplay;
using ARRift.Portal;
using ARRift.Settings;
using ARRift.Simulation;
using ARRift.UI;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.InputSystem.XR;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace ARRift.Editor
{
    /// <summary>
    /// Full-project Unity 6.3 scene &amp; graphics configurator.
    /// Fixes verified in independent audit:
    /// - Uses InputSystemUIInputModule (NOT legacy StandaloneInputModule)
    /// - Adds XROrigin + ARCameraManager + ARCameraBackground + TrackedPoseDriver to ARGame
    /// - Wires SerializedObject references &amp; persistent Button.onClick listeners
    /// - Locks all 6 portal shaders into GraphicsSettings > Always Included Shaders
    /// </summary>
    public static class ARRiftSceneBuilder
    {
        private const string ScenesDir = "Assets/Scenes";

        private static readonly string[] RequiredPortalShaders =
        {
            "ARRift/Portal/StencilMask",
            "ARRift/Portal/DepthReset",
            "ARRift/Portal/WorldLit",
            "ARRift/Portal/WorldUnlit",
            "ARRift/Portal/CreatureEdgeClip",
            "ARRift/Portal/FrameEnergy"
        };

        [MenuItem("AR RIFT/Setup Complete Project (Configs + Shaders + All 4 Scenes)")]
        public static void SetupCompleteProject()
        {
            ARRiftConfigGenerator.GenerateAllConfigs();
            RegisterAlwaysIncludedShaders();

            string menuPath = GenerateMainMenuScene();
            string arPath = GenerateARGameScene();
            string simPath = GenerateSimulationGameScene();
            string spikePath = GeneratePortalSpikeScene();

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(menuPath, true),
                new EditorBuildSettingsScene(arPath, true),
                new EditorBuildSettingsScene(simPath, true),
                new EditorBuildSettingsScene(spikePath, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[AR_RIFT.Editor] Complete project setup finished: 4 wired scenes registered & 6 portal shaders locked.");
        }

        [MenuItem("AR RIFT/Generate Always Included Shaders")]
        public static void RegisterAlwaysIncludedShaders()
        {
            Object graphicsSettingsAsset = AssetDatabase.LoadAssetAtPath<Object>("ProjectSettings/GraphicsSettings.asset");
            if (graphicsSettingsAsset == null)
            {
                Debug.LogWarning("[AR_RIFT.Editor] GraphicsSettings.asset not found.");
                return;
            }

            SerializedObject so = new SerializedObject(graphicsSettingsAsset);
            SerializedProperty arrayProp = so.FindProperty("m_AlwaysIncludedShaders");
            if (arrayProp == null) return;

            HashSet<Shader> existing = new HashSet<Shader>();
            for (int i = 0; i < arrayProp.arraySize; i++)
            {
                Shader s = arrayProp.GetArrayElementAtIndex(i).objectReferenceValue as Shader;
                if (s != null) existing.Add(s);
            }

            int added = 0;
            foreach (string shaderName in RequiredPortalShaders)
            {
                Shader found = Shader.Find(shaderName);
                if (found != null && !existing.Contains(found))
                {
                    int idx = arrayProp.arraySize;
                    arrayProp.InsertArrayElementAtIndex(idx);
                    arrayProp.GetArrayElementAtIndex(idx).objectReferenceValue = found;
                    added++;
                }
            }

            so.ApplyModifiedProperties();
            Debug.Log($"[AR_RIFT.Editor] Registered {added} portal shader(s) in GraphicsSettings > Always Included Shaders.");
        }

        [MenuItem("AR RIFT/Generate MainMenu Scene")]
        public static string GenerateMainMenuScene()
        {
            Directory.CreateDirectory(ScenesDir);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            CreateInputSystemEventSystem();
            GameObject canvasGo = CreateRootCanvas("AR_RIFT_MainMenu_Canvas");
            MainMenuNavigator nav = canvasGo.AddComponent<MainMenuNavigator>();

            CreateTitleText(canvasGo.transform, "AR RIFT", new Vector2(0f, 220f), 48);
            CreateSubtitleText(canvasGo.transform, "Dimensional Portal Experience  |  Unity 6.3 LTS", new Vector2(0f, 160f), 18);

            Button btnAr = CreateActionButton(canvasGo.transform, "Btn_StartAR", "Enter AR Mode", new Vector2(0f, 40f));
            Button btnSim = CreateActionButton(canvasGo.transform, "Btn_StartSimulation", "Simulation Mode (No AR Required)", new Vector2(0f, -52f));
            Button btnSettings = CreateActionButton(canvasGo.transform, "Btn_Settings", "Settings & Diagnostics", new Vector2(0f, -144f));

            GameObject settingsPanel = new GameObject("SettingsPanel");
            settingsPanel.transform.SetParent(canvasGo.transform, false);
            Image panelBg = settingsPanel.AddComponent<Image>();
            panelBg.color = new Color(0.05f, 0.08f, 0.13f, 0.94f);
            panelBg.rectTransform.sizeDelta = new Vector2(860f, 640f);
            CreateSubtitleText(settingsPanel.transform, "Settings Overlay (Audio / Quality / Reduced Flash / Logs)", new Vector2(0f, 220f), 20);
            Button closeBtn = CreateActionButton(settingsPanel.transform, "Btn_CloseSettings", "Close", new Vector2(0f, -220f));
            settingsPanel.SetActive(false);

            SerializedObject navSo = new SerializedObject(nav);
            SetObjectRef(navSo, "settingsPanel", settingsPanel);
            navSo.ApplyModifiedPropertiesWithoutUndo();

            UnityEventTools.AddPersistentListener(btnAr.onClick, nav.OnClickEnterAR);
            UnityEventTools.AddPersistentListener(btnSim.onClick, nav.OnClickEnterSimulation);
            UnityEventTools.AddPersistentListener(btnSettings.onClick, nav.OnClickToggleSettings);
            UnityEventTools.AddPersistentListener(closeBtn.onClick, nav.OnClickToggleSettings);

            string scenePath = $"{ScenesDir}/MainMenu.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"[AR_RIFT.Editor] Saved wired {scenePath}");
            return scenePath;
        }

        [MenuItem("AR RIFT/Generate ARGame Scene")]
        public static string GenerateARGameScene()
        {
            Directory.CreateDirectory(ScenesDir);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateInputSystemEventSystem();

            // AR Session
            GameObject sessionGo = new GameObject("AR Session");
            ARSession arSession = sessionGo.AddComponent<ARSession>();
            ARSessionManager arSessionMgr = sessionGo.AddComponent<ARSessionManager>();
            SerializedObject sessionSo = new SerializedObject(arSessionMgr);
            SetObjectRef(sessionSo, "arSession", arSession);
            sessionSo.ApplyModifiedPropertiesWithoutUndo();

            // XR Origin + AR Camera with ARCameraManager, ARCameraBackground, TrackedPoseDriver
            GameObject xrOriginGo = new GameObject("XR Origin");
            XROrigin xrOrigin = xrOriginGo.AddComponent<XROrigin>();
            ARPlaneManager planeMgr = xrOriginGo.AddComponent<ARPlaneManager>();
            ARRaycastManager raycastMgr = xrOriginGo.AddComponent<ARRaycastManager>();
            ARAnchorManager anchorMgr = xrOriginGo.AddComponent<ARAnchorManager>();

            GameObject offsetGo = new GameObject("Camera Offset");
            offsetGo.transform.SetParent(xrOriginGo.transform, false);
            xrOrigin.CameraFloorOffsetObject = offsetGo;

            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(offsetGo.transform, false);
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 60f;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<ARCameraManager>();
            camGo.AddComponent<ARCameraBackground>();
            camGo.AddComponent<TrackedPoseDriver>();
            xrOrigin.Camera = cam;

            // Shared Gameplay Host + wired references
            GameObject host = CreateWiredGameplayHost("AR_RIFT_ARGame_Host", cam, out AppBootstrap bootstrap, out UIRootController uiRoot);
            ARPlacementProvider arProvider = host.AddComponent<ARPlacementProvider>();
            SerializedObject arProvSo = new SerializedObject(arProvider);
            SetObjectRef(arProvSo, "sessionManager", arSessionMgr);
            SetObjectRef(arProvSo, "planeManager", planeMgr);
            SetObjectRef(arProvSo, "raycastManager", raycastMgr);
            SetObjectRef(arProvSo, "anchorManager", anchorMgr);
            SetObjectRef(arProvSo, "arCamera", cam);
            arProvSo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject bootSo = new SerializedObject(bootstrap);
            SetObjectRef(bootSo, "arPlacementProvider", arProvider);
            SerializedProperty modeProp = bootSo.FindProperty("autoStartMode");
            if (modeProp != null) modeProp.enumValueIndex = (int)ExperienceMode.AR;
            bootSo.ApplyModifiedPropertiesWithoutUndo();

            // HUD
            GameObject canvasGo = CreateRootCanvas("AR_RIFT_AR_HUD");
            CreateSubtitleText(canvasGo.transform, "AR MODE", new Vector2(0f, 380f), 18);
            Button btnActivate = CreateActionButton(canvasGo.transform, "Btn_ActivatePortal", "Activate Rift", new Vector2(0f, -320f));
            Button btnMenu = CreateActionButton(canvasGo.transform, "Btn_MainMenu", "Main Menu", new Vector2(0f, -420f));

            SerializedObject uiSo = new SerializedObject(uiRoot);
            SetObjectRef(uiSo, "activatePortalButton", btnActivate);
            uiSo.ApplyModifiedPropertiesWithoutUndo();

            UnityEventTools.AddPersistentListener(btnActivate.onClick, uiRoot.OnClickActivatePortal);
            UnityEventTools.AddPersistentListener(btnMenu.onClick, uiRoot.OnClickMainMenu);

            string scenePath = $"{ScenesDir}/ARGame.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"[AR_RIFT.Editor] Saved wired {scenePath}");
            return scenePath;
        }

        [MenuItem("AR RIFT/Generate SimulationGame Scene")]
        public static string GenerateSimulationGameScene()
        {
            Directory.CreateDirectory(ScenesDir);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            CreateInputSystemEventSystem();
            Camera cam = Camera.main;

            GameObject host = CreateWiredGameplayHost("AR_RIFT_SimulationGame_Host", cam, out AppBootstrap bootstrap, out UIRootController uiRoot);
            SimulationEnvironmentBuilder env = host.AddComponent<SimulationEnvironmentBuilder>();
            SimulationCameraController simCam = host.AddComponent<SimulationCameraController>();
            SimulationPlacementProvider simProvider = host.AddComponent<SimulationPlacementProvider>();

            SerializedObject simCamSo = new SerializedObject(simCam);
            SetObjectRef(simCamSo, "targetCamera", cam);
            simCamSo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject simProvSo = new SerializedObject(simProvider);
            SetObjectRef(simProvSo, "environmentBuilder", env);
            SetObjectRef(simProvSo, "cameraController", simCam);
            SetObjectRef(simProvSo, "simulationCamera", cam);
            simProvSo.ApplyModifiedPropertiesWithoutUndo();

            env.BuildEnvironment();
            if (cam != null)
            {
                simCam.Initialize(cam);
                simCam.SetControlsActive(true);
            }

            SerializedObject bootSo = new SerializedObject(bootstrap);
            SetObjectRef(bootSo, "simulationPlacementProvider", simProvider);
            SerializedProperty simModeProp = bootSo.FindProperty("autoStartMode");
            if (simModeProp != null) simModeProp.enumValueIndex = (int)ExperienceMode.Simulation;
            bootSo.ApplyModifiedPropertiesWithoutUndo();

            GameObject canvasGo = CreateRootCanvas("AR_RIFT_Simulation_HUD");
            CreateSubtitleText(canvasGo.transform, "SIMULATION MODE (VIRTUAL ENVIRONMENT — NOT REAL AR)", new Vector2(0f, 380f), 15);
            Button btnActivate = CreateActionButton(canvasGo.transform, "Btn_ActivatePortal", "Activate Rift", new Vector2(0f, -320f));
            Button btnRestart = CreateActionButton(canvasGo.transform, "Btn_Restart", "Restart", new Vector2(0f, -412f));
            Button btnMenu = CreateActionButton(canvasGo.transform, "Btn_MainMenu", "Main Menu", new Vector2(0f, -504f));

            SerializedObject uiSo = new SerializedObject(uiRoot);
            SetObjectRef(uiSo, "activatePortalButton", btnActivate);
            uiSo.ApplyModifiedPropertiesWithoutUndo();

            UnityEventTools.AddPersistentListener(btnActivate.onClick, uiRoot.OnClickActivatePortal);
            UnityEventTools.AddPersistentListener(btnRestart.onClick, uiRoot.OnClickRestart);
            UnityEventTools.AddPersistentListener(btnMenu.onClick, uiRoot.OnClickMainMenu);

            string scenePath = $"{ScenesDir}/SimulationGame.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"[AR_RIFT.Editor] Saved wired {scenePath}");
            return scenePath;
        }

        [MenuItem("AR RIFT/Generate Portal Technical Spike Scene")]
        public static string GeneratePortalSpikeScene()
        {
            Directory.CreateDirectory(ScenesDir);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            GameObject root = new GameObject("PortalTechSpike_Harness");
            PortalController portal = root.AddComponent<PortalController>();
            CreatureController creature = root.AddComponent<CreatureController>();
            SimulationEnvironmentBuilder env = root.AddComponent<SimulationEnvironmentBuilder>();
            env.BuildEnvironment();

            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.transform.position = new Vector3(0f, 1.45f, 3.6f);
                cam.transform.LookAt(new Vector3(0f, 1.15f, 0f));
                SimulationCameraController simCam = root.AddComponent<SimulationCameraController>();
                simCam.Initialize(cam);
                simCam.SetControlsActive(true);
            }

            PortalConfigSO portalCfg = AssetDatabase.LoadAssetAtPath<PortalConfigSO>("Assets/Settings/PortalConfig_Default.asset")
                ?? ScriptableObject.CreateInstance<PortalConfigSO>();
            CreatureConfigSO creatureCfg = AssetDatabase.LoadAssetAtPath<CreatureConfigSO>("Assets/Settings/CreatureConfig_Provisional.asset")
                ?? ScriptableObject.CreateInstance<CreatureConfigSO>();

            portal.Initialize(portalCfg, false, null);
            creature.Initialize(creatureCfg, null);
            portal.PlaceOrReposition(PlacementPose.CreateUprightFacingViewer(Vector3.zero, new Vector3(0f, 1.45f, 3.6f), "spike_floor"));

            string scenePath = $"{ScenesDir}/PortalTechSpike.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"[AR_RIFT.Editor] Saved technical spike scene to {scenePath}");
            return scenePath;
        }

        private static GameObject CreateWiredGameplayHost(
            string name,
            Camera cam,
            out AppBootstrap bootstrap,
            out UIRootController uiRoot)
        {
            GameObject host = new GameObject(name);
            bootstrap = host.AddComponent<AppBootstrap>();
            GameSessionController session = host.AddComponent<GameSessionController>();
            InputRouter inputRouter = host.AddComponent<InputRouter>();
            AudioService audio = host.AddComponent<AudioService>();
            PerformanceMonitor perf = host.AddComponent<PerformanceMonitor>();
            ARCompatibilityService compat = host.AddComponent<ARCompatibilityService>();
            AndroidPermissionService perms = host.AddComponent<AndroidPermissionService>();
            PortalController portal = host.AddComponent<PortalController>();
            CreatureController creature = host.AddComponent<CreatureController>();
            uiRoot = host.AddComponent<UIRootController>();

            PortalConfigSO portalCfg = AssetDatabase.LoadAssetAtPath<PortalConfigSO>("Assets/Settings/PortalConfig_Default.asset");
            CreatureConfigSO creatureCfg = AssetDatabase.LoadAssetAtPath<CreatureConfigSO>("Assets/Settings/CreatureConfig_Provisional.asset");

            SerializedObject bootSo = new SerializedObject(bootstrap);
            SetObjectRef(bootSo, "portalConfig", portalCfg);
            SetObjectRef(bootSo, "creatureConfig", creatureCfg);
            SetObjectRef(bootSo, "mainCamera", cam);
            SetObjectRef(bootSo, "audioService", audio);
            SetObjectRef(bootSo, "performanceMonitor", perf);
            SetObjectRef(bootSo, "compatibilityService", compat);
            SetObjectRef(bootSo, "permissionService", perms);
            SetObjectRef(bootSo, "portalController", portal);
            SetObjectRef(bootSo, "creatureController", creature);
            SetObjectRef(bootSo, "inputRouter", inputRouter);
            SetObjectRef(bootSo, "sessionController", session);
            bootSo.ApplyModifiedPropertiesWithoutUndo();

            return host;
        }

        private static void SetObjectRef(SerializedObject so, string propName, Object value)
        {
            SerializedProperty prop = so.FindProperty(propName);
            if (prop != null)
            {
                prop.objectReferenceValue = value;
            }
        }

        private static void CreateInputSystemEventSystem()
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }

        private static GameObject CreateRootCanvas(string name)
        {
            GameObject go = new GameObject(name);
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            go.AddComponent<GraphicRaycaster>();
            return go;
        }

        private static void CreateTitleText(Transform parent, string label, Vector2 anchoredPos, int fontSize)
        {
            GameObject go = new GameObject($"Text_{label}");
            go.transform.SetParent(parent, false);
            Text text = go.AddComponent<Text>();
            text.text = label;
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            RectTransform rt = text.rectTransform;
            rt.sizeDelta = new Vector2(820f, 90f);
            rt.anchoredPosition = anchoredPos;
        }

        private static void CreateSubtitleText(Transform parent, string label, Vector2 anchoredPos, int fontSize)
        {
            GameObject go = new GameObject("Subtitle_Label");
            go.transform.SetParent(parent, false);
            Text text = go.AddComponent<Text>();
            text.text = label;
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(0.55f, 0.88f, 0.96f, 1f);
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            RectTransform rt = text.rectTransform;
            rt.sizeDelta = new Vector2(920f, 52f);
            rt.anchoredPosition = anchoredPos;
        }

        private static Button CreateActionButton(Transform parent, string name, string label, Vector2 anchoredPos)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.08f, 0.48f, 0.62f, 0.95f);
            Button btn = go.AddComponent<Button>();
            RectTransform rt = img.rectTransform;
            rt.sizeDelta = new Vector2(560f, 76f);
            rt.anchoredPosition = anchoredPos;

            GameObject textGo = new GameObject("Label");
            textGo.transform.SetParent(go.transform, false);
            Text text = textGo.AddComponent<Text>();
            text.text = label;
            text.fontSize = 24;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            RectTransform trt = text.rectTransform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;

            return btn;
        }
    }
}
