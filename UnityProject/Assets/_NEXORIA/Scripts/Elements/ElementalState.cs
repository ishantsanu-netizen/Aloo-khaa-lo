using UnityEngine;

namespace Nexoria.Elements
{
    /// <summary>
    /// Stores the single currently assigned element for a combatant.
    /// Incoming elements are evaluated separately; this component does not
    /// decide whether an application replaces, consumes, or stacks elements.
    /// </summary>
    public sealed class ElementalState : MonoBehaviour
    {
        [SerializeField]
        private ElementType? currentElement;

        public bool HasElement
        {
            get { return currentElement.HasValue; }
        }

        public ElementType? CurrentElement
        {
            get { return currentElement; }
        }

        /// <summary>
        /// Checks the incoming element against the stored element without
        /// changing either value. Returns None when no reaction is available.
        /// </summary>
        public ElementReactionType EvaluateIncoming(ElementType incomingElement)
        {
            if (!currentElement.HasValue)
                return ElementReactionType.None;

            return ElementReaction.Get(currentElement.Value, incomingElement);
        }

        /// <summary>
        /// Explicitly assigns the current element. Callers decide when this
        /// should happen after the game's application rules are finalized.
        /// </summary>
        public void SetCurrentElement(ElementType element)
        {
            currentElement = element;
        }

        public void ClearElement()
        {
            currentElement = null;
        }
    }
}
