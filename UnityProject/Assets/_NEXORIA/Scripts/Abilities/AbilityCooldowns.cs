using System.Collections.Generic;
using UnityEngine;

namespace Nexoria.Abilities
{
    /// <summary>
    /// Tracks cooldown end-times by stable ability ID for one GameObject.
    /// Uses scaled Unity game time; pause/time-scale behaviour can be revisited
    /// when the game's pause and combat rules are finalized.
    /// </summary>
    public sealed class AbilityCooldowns : MonoBehaviour
    {
        private readonly Dictionary<string, float> cooldownEnds =
            new Dictionary<string, float>();

        public bool IsOnCooldown(AbilityDefinition ability)
        {
            if (ability == null || !ability.IsValid)
                return false;

            float endTime;
            if (!cooldownEnds.TryGetValue(ability.AbilityId, out endTime))
                return false;

            return Time.time < endTime;
        }

        public float GetRemainingSeconds(AbilityDefinition ability)
        {
            if (ability == null || !ability.IsValid)
                return 0f;

            float endTime;
            if (!cooldownEnds.TryGetValue(ability.AbilityId, out endTime))
                return 0f;

            return Mathf.Max(0f, endTime - Time.time);
        }

        /// <summary>
        /// Starts the configured cooldown if one is not already active.
        /// Call only after the ability has successfully executed.
        /// </summary>
        public bool TryStartCooldown(AbilityDefinition ability)
        {
            if (ability == null || !ability.IsValid || IsOnCooldown(ability))
                return false;

            float duration = ability.CooldownSeconds;
            if (duration <= 0f)
            {
                cooldownEnds.Remove(ability.AbilityId);
                return true;
            }

            cooldownEnds[ability.AbilityId] = Time.time + duration;
            return true;
        }

        public void ClearCooldown(AbilityDefinition ability)
        {
            if (ability == null || !ability.IsValid)
                return;

            cooldownEnds.Remove(ability.AbilityId);
        }

        public void ClearAllCooldowns()
        {
            cooldownEnds.Clear();
        }
    }
}
