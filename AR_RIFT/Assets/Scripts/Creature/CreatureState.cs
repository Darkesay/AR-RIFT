// SPDX-License-Identifier: Apache-2.0
namespace ARRift.Creature
{
    public enum CreatureState
    {
        Hidden = 0,
        Approaching = 1,
        Emerging = 2,
        Idle = 3,
        Moving = 4,
        Reacting = 5,
        Interacting = 6,
        Retreating = 7
    }

    /// <summary>
    /// All six mandatory animation slots required for final creature delivery.
    /// </summary>
    public enum CreatureAnimationClipId
    {
        Emergence = 0,
        Idle = 1,
        Movement = 2,
        Reaction = 3,
        Interaction = 4,
        Retreat = 5
    }
}
