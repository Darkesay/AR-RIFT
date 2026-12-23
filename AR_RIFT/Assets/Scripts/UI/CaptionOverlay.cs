// SPDX-License-Identifier: Apache-2.0
using System.Collections;
using ARRift.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ARRift.UI
{
    /// <summary>
    /// Accessible subtitle/caption banner for portal and creature audio cues.
    /// Automatically respects the user's Captions toggle in Settings.
    /// </summary>
    public sealed class CaptionOverlay : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Text captionText;
        [SerializeField] private float displayDurationSeconds = 4.2f;

        private Coroutine _hideRoutine;
        private ISettingsService _settings;

        public void Initialize(ISettingsService settings, AppEvents events)
        {
            _settings = settings;
            if (events != null)
            {
                events.CaptionRequested += ShowCaption;
            }
            HideImmediate();
        }

        public void ShowCaption(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;
            if (_settings != null && !_settings.CaptionsEnabled)
            {
                HideImmediate();
                return;
            }

            if (captionText != null) captionText.text = message;
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.blocksRaycasts = false;
            }

            if (_hideRoutine != null) StopCoroutine(_hideRoutine);
            _hideRoutine = StartCoroutine(AutoHide());
        }

        private IEnumerator AutoHide()
        {
            yield return new WaitForSeconds(displayDurationSeconds);
            HideImmediate();
            _hideRoutine = null;
        }

        private void HideImmediate()
        {
            if (canvasGroup != null) canvasGroup.alpha = 0f;
        }
    }
}
