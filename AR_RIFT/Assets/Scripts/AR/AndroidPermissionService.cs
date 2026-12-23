// SPDX-License-Identifier: Apache-2.0
using System;
using ARRift.Core;
using UnityEngine;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

namespace ARRift.AR
{
    /// <summary>
    /// Android camera permission manager handling rationale, denial, permanent denial,
    /// and automatic rechecking when the application resumes from Android Settings.
    /// </summary>
    public sealed class AndroidPermissionService : MonoBehaviour, IPermissionService
    {
        private IDiagnosticLogger _logger;
        private Action<PermissionStatus> _pendingCallback;
        private bool _wasRequestedOnce;

        public PermissionStatus CameraPermissionStatus { get; private set; } = PermissionStatus.Unknown;
        public event Action<PermissionStatus> PermissionStatusChanged;

        public void Initialize(IDiagnosticLogger logger)
        {
            _logger = logger;
            CheckCameraPermission();
        }

        public PermissionStatus CheckCameraPermission()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (Permission.HasUserAuthorizedPermission(Permission.Camera))
            {
                SetStatus(PermissionStatus.Granted);
            }
            else if (_wasRequestedOnce)
            {
                SetStatus(PermissionStatus.Denied);
            }
            else
            {
                SetStatus(PermissionStatus.Unknown);
            }
#else
            SetStatus(PermissionStatus.NotRequired);
#endif
            return CameraPermissionStatus;
        }

        public void RequestCameraPermission(Action<PermissionStatus> onResult)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (Permission.HasUserAuthorizedPermission(Permission.Camera))
            {
                SetStatus(PermissionStatus.Granted);
                onResult?.Invoke(PermissionStatus.Granted);
                return;
            }

            _wasRequestedOnce = true;
            _pendingCallback = onResult;

            PermissionCallbacks callbacks = new PermissionCallbacks();
            callbacks.PermissionGranted += _ => CompleteRequest(PermissionStatus.Granted);
            callbacks.PermissionDenied += _ => CompleteRequest(PermissionStatus.Denied);
            callbacks.PermissionDeniedAndDontAskAgain += _ => CompleteRequest(PermissionStatus.DeniedPermanently);
            Permission.RequestUserPermission(Permission.Camera, callbacks);
#else
            SetStatus(PermissionStatus.NotRequired);
            onResult?.Invoke(PermissionStatus.NotRequired);
#endif
        }

        public void OpenAppSettings()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                using AndroidJavaObject intent = new AndroidJavaObject(
                    "android.content.Intent",
                    "android.settings.APPLICATION_DETAILS_SETTINGS");
                using AndroidJavaClass uriClass = new AndroidJavaClass("android.net.Uri");
                using AndroidJavaObject uri = uriClass.CallStatic<AndroidJavaObject>("fromParts", "package", activity.Call<string>("getPackageName"), null);
                intent.Call<AndroidJavaObject>("setData", uri);
                activity.Call("startActivity", intent);
            }
            catch (Exception ex)
            {
                _logger?.Error("Permission", $"Failed to open Android app settings: {ex.Message}");
            }
#else
            _logger?.Info("Permission", "OpenAppSettings ignored outside Android device runtime.");
#endif
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (!pauseStatus)
            {
                // Recheck camera permission every time the user returns from OS Settings.
                CheckCameraPermission();
            }
        }

        private void CompleteRequest(PermissionStatus status)
        {
            SetStatus(status);
            Action<PermissionStatus> callback = _pendingCallback;
            _pendingCallback = null;
            callback?.Invoke(status);
        }

        private void SetStatus(PermissionStatus status)
        {
            if (CameraPermissionStatus == status) return;
            CameraPermissionStatus = status;
            _logger?.Info("Permission", $"Camera permission status -> {status}");
            PermissionStatusChanged?.Invoke(status);
        }
    }
}
