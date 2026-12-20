using Nexoria.Elements;
using UnityEngine;

namespace Nexoria.Abilities
{
    /// <summary>
    /// Data asset describing an ability without embedding its gameplay effect.
    /// Create individual assets through Assets > Create > NEXORIA > Ability.
    /// </summary>
    [CreateAssetMenu(
        fileName = "NewAbility",
        menuName = "NEXORIA/Ability",
        order = 10)]
    public sealed class AbilityDefinition : ScriptableObject
    {
        [SerializeField]
        private string abilityId;

        [SerializeField]
        private string displayName;

        [SerializeField]
        private ElementType element;

        [SerializeField, Min(0f)]
        private float cooldownSeconds;

        public string AbilityId { get { return abilityId; } }
        public string DisplayName { get { return displayName; } }
        public ElementType Element { get { return element; } }
        public float CooldownSeconds { get { return Mathf.Max(0f, cooldownSeconds); } }

        public bool IsValid
        {
            get
            {
                return !string.IsNullOrWhiteSpace(abilityId)
                    && !string.IsNullOrWhiteSpace(displayName);
            }
        }
    }
}
