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
        private bool hasCurrentElement;

        [SerializeField]
        private ElementType currentElement;

        public bool HasElement
        {
            get { return hasCurrentElement; }
        }

        public ElementType? CurrentElement
        {
            get { return hasCurrentElement ? (ElementType?)currentElement : null; }
        }

        /// <summary>
        /// Checks the incoming element against the stored element without
        /// changing either value. Returns None when no reaction is available.
        /// </summary>
        public ElementReactionType EvaluateIncoming(ElementType incomingElement)
        {
            if (!hasCurrentElement)
                return ElementReactionType.None;

            return ElementReaction.Get(currentElement, incomingElement);
        }

        /// <summary>
        /// Explicitly assigns the current element. Callers decide when this
        /// should happen after the game's application rules are finalized.
        /// </summary>
        public void SetCurrentElement(ElementType element)
        {
            currentElement = element;
            hasCurrentElement = true;
        }

        public void ClearElement()
        {
            hasCurrentElement = false;
        }
    }
}
