// SPDX-License-Identifier: Apache-2.0
using System;
using System.Collections;
using ARRift.Core;
using ARRift.Portal;
using ARRift.Settings;
using UnityEngine;

namespace ARRift.Creature
{
    /// <summary>
    /// Manages the single active creature instance: enforces duplicate-spawn prevention,
    /// walks through the doorway clipping plane from pocket world -> real floor, handles
    /// player interaction with cooldowns, and supports graceful retreat/cleanup.
    /// </summary>
    public sealed class CreatureController : MonoBehaviour
    {
        [SerializeField] private CreatureConfigSO config;

        private GameObject _creatureInstance;
        private CreatureAnimatorBridge _animatorBridge;
        private CreatureInteractionDirector _interactionDirector;
        private Transform _portalTransform;
        private IAudioService _audio;
        private Coroutine _behaviorRoutine;
        private float _lastInteractionTime = -999f;
        private float _idleSoundTimer;
        private bool _hasEmergedOnce;

        public CreatureState CurrentState { get; private set; } = CreatureState.Hidden;
        public bool IsSpawned => _creatureInstance != null;
        public bool CanInteract => CurrentState == CreatureState.Idle &&
                                   (Time.time - _lastInteractionTime) >= (config != null ? config.interactionCooldownSeconds : 1.25f);
        public CreatureConfigSO Config => config;
        public GameObject CreatureGameObject => _creatureInstance;

        public event Action<CreatureState> StateChanged;
        public event Action EmergenceCompleted;
        public event Action<string> InteractionTriggered;

        public void Initialize(CreatureConfigSO creatureConfig, IAudioService audioService)
        {
            config = creatureConfig != null ? creatureConfig : ScriptableObject.CreateInstance<CreatureConfigSO>();
            _audio = audioService;
        }

        public bool SpawnAndIntroduce(PortalController portal)
        {
            // Strict duplicate-spawn guard
            if (_creatureInstance != null || portal == null || !portal.IsActivated)
            {
                return false;
            }

            _portalTransform = portal.PortalTransform;
            _creatureInstance = ProceduralCreatureBuilder.BuildProvisionalCreature(
                portal.CreatureClipMaterial,
                config.targetHeightMeters,
                out Transform headPivot,
                out Transform tailPivot,
                out Transform[] legPivots);

            _creatureInstance.transform.SetParent(_portalTransform, false);
            _creatureInstance.transform.localPosition = new Vector3(0f, 0f, config.spawnDepthInsidePortal);
            _creatureInstance.transform.localRotation = Quaternion.identity;

            _animatorBridge = _creatureInstance.AddComponent<CreatureAnimatorBridge>();
            _animatorBridge.Bind(null, headPivot, tailPivot, legPivots);

            _interactionDirector = _creatureInstance.AddComponent<CreatureInteractionDirector>();
            _interactionDirector.Bind(_creatureInstance.transform);

            _hasEmergedOnce = false;
            _idleSoundTimer = config.idleSoundIntervalSeconds;
            SetState(CreatureState.Approaching);
            _behaviorRoutine = StartCoroutine(RunEmergenceSequence());
            return true;
        }

        public bool TriggerInteraction(Vector3 viewerWorldPosition)
        {
            if (!IsSpawned || !CanInteract)
            {
                return false;
            }

            _lastInteractionTime = Time.time;
            if (_behaviorRoutine != null)
            {
                StopCoroutine(_behaviorRoutine);
            }

            string reaction = _interactionDirector != null
                ? _interactionDirector.NextReactionId()
                : (_hasEmergedOnce ? "playful_hop" : "curious_tilt");
            _hasEmergedOnce = true;
            _behaviorRoutine = StartCoroutine(RunInteractionSequence(viewerWorldPosition, reaction));
            return true;
        }

        public void TriggerRetreat()
        {
            if (!IsSpawned || CurrentState == CreatureState.Retreating)
            {
                return;
            }

            if (_behaviorRoutine != null)
            {
                StopCoroutine(_behaviorRoutine);
            }

            _behaviorRoutine = StartCoroutine(RunRetreatSequence());
        }

        public void ClearCreature()
        {
            if (_behaviorRoutine != null)
            {
                StopCoroutine(_behaviorRoutine);
                _behaviorRoutine = null;
            }

            if (_creatureInstance != null)
            {
                Destroy(_creatureInstance);
                _creatureInstance = null;
            }

            _interactionDirector?.ResetDirector();
            _interactionDirector = null;
            _animatorBridge = null;
            _portalTransform = null;
            SetState(CreatureState.Hidden);
        }

        private IEnumerator RunEmergenceSequence()
        {
            _animatorBridge.PlayAnimation(CreatureAnimationClipId.Movement);

            float startZ = config.spawnDepthInsidePortal;
            float thresholdZ = -0.35f;
            float endZ = config.emergeStopDistanceOutside;
            float stepTimer = 0f;

            // Phase 1: Approach doorway inside pocket world
            while (_creatureInstance != null && _creatureInstance.transform.localPosition.z < thresholdZ)
            {
                MoveLocalZ(config.movementSpeed);
                stepTimer += Time.deltaTime;
                if (stepTimer > 0.42f)
                {
                    stepTimer = 0f;
                    _audio?.PlayCreatureFootstep(_creatureInstance.transform.position);
                }

                yield return null;
            }

            // Phase 2: Cross through upright doorway clipping plane
            SetState(CreatureState.Emerging);
            _animatorBridge.PlayAnimation(CreatureAnimationClipId.Emergence);
            _audio?.PlayCreatureEmergence(_creatureInstance.transform.position);

            while (_creatureInstance != null && _creatureInstance.transform.localPosition.z < endZ)
            {
                MoveLocalZ(config.movementSpeed * 0.85f);
                yield return null;
            }

            SetState(CreatureState.Reacting);
            _animatorBridge.PlayAnimation(CreatureAnimationClipId.Reaction);
            _audio?.PlayCreatureReaction(_creatureInstance.transform.position);
            yield return new WaitForSeconds(config.reactionDurationSeconds);

            SetState(CreatureState.Idle);
            _animatorBridge.PlayAnimation(CreatureAnimationClipId.Idle);
            _behaviorRoutine = null;
            EmergenceCompleted?.Invoke();
        }

        private IEnumerator RunInteractionSequence(Vector3 viewerWorldPos, string reactionId)
        {
            SetState(CreatureState.Interacting);
            _animatorBridge.PlayAnimation(CreatureAnimationClipId.Interaction);
            _audio?.PlayCreatureInteraction(_creatureInstance.transform.position);
            InteractionTriggered?.Invoke(reactionId);

            // Turn gently toward viewer on horizontal XZ plane
            Vector3 lookTarget = new Vector3(viewerWorldPos.x, _creatureInstance.transform.position.y, viewerWorldPos.z);
            float baseY = _creatureInstance.transform.localPosition.y;
            float elapsed = 0f;
            float duration = Mathf.Max(0.8f, config.interactionDurationSeconds);

            while (elapsed < duration && _creatureInstance != null)
            {
                elapsed += Time.deltaTime;
                float hop = Mathf.Abs(Mathf.Sin(elapsed * 5.2f)) * 0.14f;
                Vector3 pos = _creatureInstance.transform.localPosition;
                pos.y = baseY + hop;
                _creatureInstance.transform.localPosition = pos;
                _creatureInstance.transform.LookAt(lookTarget);
                yield return null;
            }

            if (_creatureInstance != null)
            {
                Vector3 pos = _creatureInstance.transform.localPosition;
                pos.y = baseY;
                _creatureInstance.transform.localPosition = pos;
            }

            SetState(CreatureState.Idle);
            _animatorBridge.PlayAnimation(CreatureAnimationClipId.Idle);
            _behaviorRoutine = null;
        }

        private IEnumerator RunRetreatSequence()
        {
            SetState(CreatureState.Retreating);
            _animatorBridge.PlayAnimation(CreatureAnimationClipId.Retreat);

            while (_creatureInstance != null && _creatureInstance.transform.localPosition.z > config.spawnDepthInsidePortal)
            {
                MoveLocalZ(-config.retreatSpeed);
                yield return null;
            }

            ClearCreature();
        }

        private void MoveLocalZ(float speed)
        {
            Vector3 p = _creatureInstance.transform.localPosition;
            p.z += speed * Time.deltaTime;
            _creatureInstance.transform.localPosition = p;
        }

        private void Update()
        {
            if (CurrentState != CreatureState.Idle || _creatureInstance == null)
            {
                return;
            }

            _idleSoundTimer -= Time.deltaTime;
            if (_idleSoundTimer <= 0f)
            {
                _idleSoundTimer = config.idleSoundIntervalSeconds;
                _audio?.PlayCreatureIdle(_creatureInstance.transform.position);
            }
        }

        private void SetState(CreatureState next)
        {
            if (CurrentState == next) return;
            CurrentState = next;
            StateChanged?.Invoke(next);
        }
    }
}
