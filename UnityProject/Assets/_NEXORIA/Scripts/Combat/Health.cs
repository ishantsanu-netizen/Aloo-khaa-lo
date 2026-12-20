using System;
using UnityEngine;

namespace Nexoria.Combat
{
    /// <summary>
    /// Reusable health component for player characters and combat-capable NPCs.
    /// Attach to a GameObject that represents a damageable combatant.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Health : MonoBehaviour
    {
        [SerializeField, Min(1f)]
        private float maximumHealth = 100f;

        [SerializeField]
        private bool startAtFullHealth = true;

        [SerializeField]
        private bool isInvulnerable;

        private float currentHealth;
        private bool isDefeated;

        public float MaximumHealth => maximumHealth;
        public float CurrentHealth => currentHealth;
        public bool IsDefeated => isDefeated;
        public bool IsInvulnerable
        {
            get => isInvulnerable;
            set => isInvulnerable = value;
        }

        public event Action<float, float> HealthChanged;
        public event Action Defeated;

        private void Awake()
        {
            maximumHealth = Mathf.Max(1f, maximumHealth);
            currentHealth = startAtFullHealth ? maximumHealth : Mathf.Clamp(currentHealth, 0f, maximumHealth);
            isDefeated = currentHealth <= 0f;
        }

        /// <summary>
        /// Applies non-negative damage. Returns the amount actually applied.
        /// </summary>
        public float ApplyDamage(DamageInfo damage)
        {
            if (isDefeated || isInvulnerable || damage.Amount <= 0f)
                return 0f;

            float previousHealth = currentHealth;
            currentHealth = Mathf.Max(0f, currentHealth - damage.Amount);
            float applied = previousHealth - currentHealth;

            if (applied <= 0f)
                return 0f;

            HealthChanged?.Invoke(currentHealth, maximumHealth);

            if (currentHealth <= 0f)
            {
                isDefeated = true;
                Defeated?.Invoke();
            }

            return applied;
        }

        /// <summary>
        /// Restores non-negative health. Returns the amount actually restored.
        /// </summary>
        public float Heal(float amount)
        {
            if (isDefeated || amount <= 0f)
                return 0f;

            float previousHealth = currentHealth;
            currentHealth = Mathf.Min(maximumHealth, currentHealth + amount);
            float restored = currentHealth - previousHealth;

            if (restored > 0f)
                HealthChanged?.Invoke(currentHealth, maximumHealth);

            return restored;
        }

        /// <summary>
        /// Restores this combatant to full health and clears its defeated state.
        /// Intended for controlled respawn or encounter reset flows.
        /// </summary>
        public void ResetHealth()
        {
            currentHealth = maximumHealth;
            isDefeated = false;
            HealthChanged?.Invoke(currentHealth, maximumHealth);
        }
    }
}
