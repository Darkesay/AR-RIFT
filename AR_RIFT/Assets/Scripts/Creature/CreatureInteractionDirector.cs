// SPDX-License-Identifier: Apache-2.0
using UnityEngine;

namespace ARRift.Creature
{
    /// <summary>
    /// Adds expressive autonomous idle gaze, gentle breathing scale, and varied tap reactions
    /// so the creature feels alive after emerging from the portal.
    /// </summary>
    public sealed class CreatureInteractionDirector : MonoBehaviour
    {
        private static readonly string[] ReactionCycle =
        {
            "curious_head_tilt",
            "playful_hop",
            "luminous_tail_flourish",
            "friendly_greeting_step"
        };

        private int _interactionIndex;
        private Vector3 _baseScale = Vector3.one;
        private Transform _creatureTransform;
        private float _breathTime;

        public int TotalInteractions { get; private set; }
        public string LastReactionId { get; private set; } = string.Empty;

        public void Bind(Transform creatureTransform)
        {
            _creatureTransform = creatureTransform;
            _baseScale = creatureTransform != null ? creatureTransform.localScale : Vector3.one;
            _breathTime = 0f;
        }

        public string NextReactionId()
        {
            string id = ReactionCycle[_interactionIndex % ReactionCycle.Length];
            _interactionIndex++;
            TotalInteractions++;
            LastReactionId = id;
            return id;
        }

        public static string GetCaptionForReaction(string reactionId)
        {
            return reactionId switch
            {
                "curious_head_tilt" => "Aetheris tilts its crest curiously toward you.",
                "playful_hop" => "Aetheris gives a playful hop!",
                "luminous_tail_flourish" => "Its glowing tail shimmers with rift energy.",
                "friendly_greeting_step" => "Aetheris chimes warmly in greeting.",
                _ => "Aetheris reacts to your touch!"
            };
        }

        public void ResetDirector()
        {
            _interactionIndex = 0;
            TotalInteractions = 0;
            LastReactionId = string.Empty;
            if (_creatureTransform != null)
            {
                _creatureTransform.localScale = _baseScale;
            }
        }

        private void Update()
        {
            if (_creatureTransform == null)
            {
                return;
            }

            _breathTime += Time.deltaTime;
            float breath = 1f + Mathf.Sin(_breathTime * 2.1f) * 0.018f;
            _creatureTransform.localScale = new Vector3(_baseScale.x, _baseScale.y * breath, _baseScale.z);
        }
    }
}
