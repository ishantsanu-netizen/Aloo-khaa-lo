using UnityEngine;

namespace Nexoria.Combat
{
    /// <summary>
    /// Adapts the Health component to the IDamageable contract.
    /// Place on the same GameObject as Health.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Health))]
    public sealed class HealthDamageable : MonoBehaviour, IDamageable
    {
        private Health health;

        private void Awake()
        {
            health = GetComponent<Health>();
        }

        public float ReceiveDamage(DamageInfo damage)
        {
            return health.ApplyDamage(damage);
        }
    }
}
