using UnityEngine;

namespace Nexoria.Abilities
{
    /// <summary>
    /// Runtime references supplied to an ability executor.
    /// The context carries data only and performs no gameplay actions.
    /// </summary>
    public struct AbilityExecutionContext
    {
        public AbilityDefinition Ability { get; private set; }
        public GameObject Caster { get; private set; }
        public GameObject Target { get; private set; }

        public AbilityExecutionContext(
            AbilityDefinition ability,
            GameObject caster,
            GameObject target)
        {
            Ability = ability;
            Caster = caster;
            Target = target;
        }
    }

    /// <summary>
    /// Contract for concrete ability behaviours.
    /// Implementations define validation and effects; this interface does not
    /// prescribe damage, movement, targeting, animation, or visual effects.
    /// </summary>
    public interface IAbilityExecutor
    {
        bool CanExecute(AbilityExecutionContext context);
        void Execute(AbilityExecutionContext context);
    }
}
