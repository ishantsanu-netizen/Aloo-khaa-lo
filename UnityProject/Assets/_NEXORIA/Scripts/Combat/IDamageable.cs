namespace Nexoria.Combat
{
    /// <summary>
    /// Contract for objects that can receive combat damage.
    /// Keeps attack logic independent from a specific health implementation.
    /// </summary>
    public interface IDamageable
    {
        float ReceiveDamage(DamageInfo damage);
    }
}
