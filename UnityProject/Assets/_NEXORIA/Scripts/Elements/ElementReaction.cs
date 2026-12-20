using System;

namespace Nexoria.Elements
{
    public enum ElementReactionType
    {
        None = 0,
        SteamBurst = 1,
        Overheat = 2,
        ThermalShock = 3,
        ElectroSurge = 4,
        Freeze = 5,
        CryoDischarge = 6
    }

    /// <summary>
    /// Central lookup for the six established two-element reactions.
    /// This class has no UnityEngine dependency and can be unit-tested separately.
    /// </summary>
    public static class ElementReaction
    {
        public static ElementReactionType Get(ElementType first, ElementType second)
        {
            if (first == second)
                return ElementReactionType.None;

            // Pair order does not matter.
            if (Matches(first, second, ElementType.Thermal, ElementType.Aqua))
                return ElementReactionType.SteamBurst;

            if (Matches(first, second, ElementType.Thermal, ElementType.Volt))
                return ElementReactionType.Overheat;

            if (Matches(first, second, ElementType.Thermal, ElementType.Cryo))
                return ElementReactionType.ThermalShock;

            if (Matches(first, second, ElementType.Aqua, ElementType.Volt))
                return ElementReactionType.ElectroSurge;

            if (Matches(first, second, ElementType.Aqua, ElementType.Cryo))
                return ElementReactionType.Freeze;

            if (Matches(first, second, ElementType.Volt, ElementType.Cryo))
                return ElementReactionType.CryoDischarge;

            return ElementReactionType.None;
        }

        private static bool Matches(
            ElementType first,
            ElementType second,
            ElementType expectedA,
            ElementType expectedB)
        {
            return (first == expectedA && second == expectedB)
                || (first == expectedB && second == expectedA);
        }
    }
}
