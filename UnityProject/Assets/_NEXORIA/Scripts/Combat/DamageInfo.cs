using Nexoria.Elements;

namespace Nexoria.Combat
{
    /// <summary>
    /// Describes one incoming damage event. This is data only;
    /// damage balance and hit detection are handled by other systems.
    /// </summary>
    public struct DamageInfo
    {
        public float Amount { get; private set; }
        public ElementType? Element { get; private set; }

        public DamageInfo(float amount, ElementType? element = null)
        {
            Amount = amount < 0f ? 0f : amount;
            Element = element;
        }
    }
}
