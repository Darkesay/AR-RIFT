// SPDX-License-Identifier: Apache-2.0
using UnityEngine;

namespace ARRift.Creature
{
    /// <summary>
    /// Bridges all six required creature animations to a Unity Animator when rigged art is imported,
    /// and drives smooth procedural articulated motion on the provisional spike creature otherwise.
    /// </summary>
    public sealed class CreatureAnimatorBridge : MonoBehaviour
    {
        private static readonly int AnimStateHash = Animator.StringToHash("AnimState");

        private Animator _animator;
        private Transform _headPivot;
        private Transform _tailPivot;
        private Transform[] _legPivots;
        private CreatureAnimationClipId _currentClip = CreatureAnimationClipId.Idle;
        private float _stateTime;

        public CreatureAnimationClipId CurrentClip => _currentClip;

        public void Bind(Animator animator, Transform headPivot, Transform tailPivot, Transform[] legPivots)
        {
            _animator = animator;
            _headPivot = headPivot;
            _tailPivot = tailPivot;
            _legPivots = legPivots;
        }

        public void PlayAnimation(CreatureAnimationClipId clipId)
        {
            if (_currentClip == clipId)
            {
                return;
            }

            _currentClip = clipId;
            _stateTime = 0f;
            if (_animator != null)
            {
                _animator.SetInteger(AnimStateHash, (int)clipId);
            }
        }

        private void Update()
        {
            _stateTime += Time.deltaTime;
            float t = _stateTime;

            if (_headPivot != null)
            {
                float nod = _currentClip switch
                {
                    CreatureAnimationClipId.Reaction => Mathf.Sin(t * 14f) * 18f,
                    CreatureAnimationClipId.Interaction => Mathf.Sin(t * 9f) * 14f,
                    CreatureAnimationClipId.Emergence => Mathf.Sin(t * 4f) * 8f,
                    _ => Mathf.Sin(t * 2f) * 4f
                };
                float tilt = _currentClip == CreatureAnimationClipId.Interaction
                    ? Mathf.Sin(t * 5f) * 16f
                    : Mathf.Sin(t * 1.1f) * 5f;
                _headPivot.localRotation = Quaternion.Euler(nod, 0f, tilt);
            }

            if (_tailPivot != null)
            {
                float wagSpeed = _currentClip == CreatureAnimationClipId.Interaction ? 11f : 3.2f;
                float wagAmp = _currentClip == CreatureAnimationClipId.Interaction ? 28f : 12f;
                _tailPivot.localRotation = Quaternion.Euler(0f, Mathf.Sin(t * wagSpeed) * wagAmp, 0f);
            }

            if (_legPivots != null && _legPivots.Length == 4)
            {
                bool walking = _currentClip == CreatureAnimationClipId.Emergence
                    || _currentClip == CreatureAnimationClipId.Movement
                    || _currentClip == CreatureAnimationClipId.Retreat;
                float strideAmp = walking ? 24f : 0f;
                float strideSpeed = _currentClip == CreatureAnimationClipId.Retreat ? 9f : 6f;

                for (int i = 0; i < 4; i++)
                {
                    if (_legPivots[i] == null) continue;
                    float phase = (i == 0 || i == 3) ? 0f : Mathf.PI;
                    float angle = Mathf.Sin(t * strideSpeed + phase) * strideAmp;
                    _legPivots[i].localRotation = Quaternion.Euler(angle, 0f, 0f);
                }
            }
        }
    }
}
