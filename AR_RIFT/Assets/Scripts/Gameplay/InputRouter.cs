// SPDX-License-Identifier: Apache-2.0
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace ARRift.Gameplay
{
    /// <summary>
    /// Centralized Input System + Enhanced Touch router.
    /// Enforces UI-before-world filtering and tap debouncing to prevent accidental double placement.
    /// </summary>
    public sealed class InputRouter : MonoBehaviour
    {
        [SerializeField] private float tapDebounceSeconds = 0.28f;
        [SerializeField] private float maxTapDragPixels = 28f;

        private float _lastAcceptedTapTime = -999f;
        private Vector2 _touchStartPos;
        private bool _touchIsCandidateTap;
        private bool _touchStartedOverUi;

        public event Action<Vector2> WorldTapReceived;

        private void OnEnable()
        {
            if (!EnhancedTouchSupport.enabled)
            {
                EnhancedTouchSupport.Enable();
            }
        }

        private void Update()
        {
            HandleTouchInput();
            HandleMouseFallback();
        }

        /// <summary>
        /// Pure validation helper exposed for automated EditMode tests.
        /// </summary>
        public static bool ShouldAcceptWorldTap(
            bool pointerOverUi,
            float dragDistancePixels,
            float maxDragPixels,
            float elapsedSinceLastTap,
            float debounceSeconds)
        {
            if (pointerOverUi) return false;
            if (dragDistancePixels > maxDragPixels) return false;
            return elapsedSinceLastTap >= debounceSeconds;
        }

        private void HandleTouchInput()
        {
            if (Touch.activeTouches.Count != 1)
            {
                _touchIsCandidateTap = false;
                return;
            }

            Touch touch = Touch.activeTouches[0];
            if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
            {
                _touchStartPos = touch.screenPosition;
                _touchStartedOverUi = IsPointerOverUi(touch.touchId);
                _touchIsCandidateTap = !_touchStartedOverUi;
            }
            else if (touch.phase == UnityEngine.InputSystem.TouchPhase.Ended && _touchIsCandidateTap)
            {
                _touchIsCandidateTap = false;
                float drag = Vector2.Distance(_touchStartPos, touch.screenPosition);
                bool overUiNow = IsPointerOverUi(touch.touchId);
                TryDispatchWorldTap(touch.screenPosition, overUiNow, drag);
            }
        }

        private void HandleMouseFallback()
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            if (Touch.activeTouches.Count > 0 || Mouse.current == null)
            {
                return;
            }

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Vector2 pos = Mouse.current.position.ReadValue();
                bool overUi = IsPointerOverUi(-1);
                TryDispatchWorldTap(pos, overUi, 0f);
            }
#endif
        }

        private void TryDispatchWorldTap(Vector2 screenPos, bool overUi, float dragPixels)
        {
            float elapsed = Time.unscaledTime - _lastAcceptedTapTime;
            if (!ShouldAcceptWorldTap(overUi, dragPixels, maxTapDragPixels, elapsed, tapDebounceSeconds))
            {
                return;
            }

            _lastAcceptedTapTime = Time.unscaledTime;
            WorldTapReceived?.Invoke(screenPos);
        }

        private static bool IsPointerOverUi(int pointerId)
        {
            if (EventSystem.current == null)
            {
                return false;
            }

            return EventSystem.current.IsPointerOverGameObject(pointerId);
        }
    }
}
