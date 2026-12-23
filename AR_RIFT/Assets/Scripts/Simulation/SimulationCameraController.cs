// SPDX-License-Identifier: Apache-2.0
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace ARRift.Simulation
{
    /// <summary>
    /// Touch-drag camera orbit/look controller for Simulation Mode.
    /// Gyroscope support is strictly OPTIONAL and enabled only when supported AND toggled on by the user.
    /// </summary>
    public sealed class SimulationCameraController : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private Vector3 focusPoint = new Vector3(0f, 1.0f, 0f);
        [SerializeField] private float distance = 4.2f;
        [SerializeField] private float minDistance = 1.6f;
        [SerializeField] private float maxDistance = 7.5f;
        [SerializeField] private float dragSensitivity = 0.22f;

        private float _yaw = 180f;
        private float _pitch = 14f;
        private bool _gyroEnabled;
        private bool _controlsActive;

        public void Initialize(Camera cameraRef)
        {
            targetCamera = cameraRef;
            ApplyCameraTransform();
        }

        public void SetControlsActive(bool active)
        {
            _controlsActive = active;
            if (active && !EnhancedTouchSupport.enabled)
            {
                EnhancedTouchSupport.Enable();
            }
        }

        public void SetGyroscopeEnabled(bool enabled)
        {
            _gyroEnabled = enabled && SystemInfo.supportsGyroscope;
            if (_gyroEnabled)
            {
                Input.gyro.enabled = true;
            }
        }

        public void ResetView()
        {
            _yaw = 180f;
            _pitch = 14f;
            distance = 4.2f;
            ApplyCameraTransform();
        }

        private void LateUpdate()
        {
            if (!_controlsActive || targetCamera == null)
            {
                return;
            }

            if (Touch.activeTouches.Count == 1)
            {
                Touch touch = Touch.activeTouches[0];
                if (touch.phase == UnityEngine.InputSystem.TouchPhase.Moved && touch.delta.sqrMagnitude > 2f)
                {
                    _yaw += touch.delta.x * dragSensitivity;
                    _pitch = Mathf.Clamp(_pitch - touch.delta.y * dragSensitivity, 4f, 55f);
                }
            }
            else if (Touch.activeTouches.Count == 2)
            {
                Touch t0 = Touch.activeTouches[0];
                Touch t1 = Touch.activeTouches[1];
                Vector2 prev0 = t0.screenPosition - t0.delta;
                Vector2 prev1 = t1.screenPosition - t1.delta;
                float prevDist = Vector2.Distance(prev0, prev1);
                float currDist = Vector2.Distance(t0.screenPosition, t1.screenPosition);
                distance = Mathf.Clamp(distance - (currDist - prevDist) * 0.01f, minDistance, maxDistance);
            }
            else if (Mouse.current != null && Mouse.current.rightButton.isPressed)
            {
                Vector2 delta = Mouse.current.delta.ReadValue();
                _yaw += delta.x * dragSensitivity;
                _pitch = Mathf.Clamp(_pitch - delta.y * dragSensitivity, 4f, 55f);
            }
            else if (_gyroEnabled && SystemInfo.supportsGyroscope)
            {
                Vector3 rot = Input.gyro.rotationRateUnbiased;
                _yaw -= rot.y * 1.8f;
                _pitch = Mathf.Clamp(_pitch - rot.x * 1.2f, 4f, 55f);
            }

            ApplyCameraTransform();
        }

        private void ApplyCameraTransform()
        {
            if (targetCamera == null) return;
            Quaternion orbit = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 offset = orbit * new Vector3(0f, 0f, -distance);
            targetCamera.transform.position = focusPoint + offset;
            targetCamera.transform.LookAt(focusPoint);
        }
    }
}
