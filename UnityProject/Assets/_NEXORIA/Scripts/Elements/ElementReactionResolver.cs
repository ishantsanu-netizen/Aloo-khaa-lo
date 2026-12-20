namespace Nexoria.Elements
{
    /// <summary>
    /// Immutable result of checking two elemental types.
    /// No damage, status duration, VFX, or state consumption is implied.
    /// </summary>
    public struct ElementReactionResult
    {
        public bool HasReaction { get; private set; }
        public ElementType ExistingElement { get; private set; }
        public ElementType IncomingElement { get; private set; }
        public ElementReactionType Reaction { get; private set; }

        public ElementReactionResult(
            ElementType existingElement,
            ElementType incomingElement,
            ElementReactionType reaction)
        {
            ExistingElement = existingElement;
            IncomingElement = incomingElement;
            Reaction = reaction;
            HasReaction = reaction != ElementReactionType.None;
        }
    }

    /// <summary>
    /// Pure resolver for an existing element and a newly incoming element.
    /// It never mutates ElementalState.
    /// </summary>
    public static class ElementReactionResolver
    {
        public static ElementReactionResult Resolve(
            ElementType existingElement,
            ElementType incomingElement)
        {
            ElementReactionType reaction = ElementReaction.Get(
                existingElement,
                incomingElement);

            return new ElementReactionResult(
                existingElement,
                incomingElement,
                reaction);
        }
    }
}
