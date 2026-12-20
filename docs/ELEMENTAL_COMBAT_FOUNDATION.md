# NEXORIA — Elemental Combat Foundation

## Implemented source layer

- The four Trial V1 elements remain Thermal, Aqua, Volt, and Cryo.
- `ElementalState` stores one optional current element on a combatant.
- `ElementalState.EvaluateIncoming` checks an incoming element against the stored element without changing state.
- `ElementReactionResolver` returns a structured result for a pair of elements.
- `ElementReaction` remains the single source of truth for the six established pairings.

## Established reaction table

| Existing + incoming element | Reaction |
| --- | --- |
| Thermal + Aqua | Steam Burst |
| Thermal + Volt | Overheat |
| Thermal + Cryo | Thermal Shock |
| Aqua + Volt | Electro Surge |
| Aqua + Cryo | Freeze |
| Volt + Cryo | Cryo Discharge |

Pair order does not affect the result. Matching an element with itself produces no reaction.

## Deliberately not decided in code

The current layer does not assume:
- Whether a reaction consumes either or both applied elements.
- Whether the incoming element replaces the existing element when no reaction occurs.
- Element duration, decay, or refresh rules.
- Damage, multipliers, crowd-control, or status effects for reactions.
- Whether multiple reactions can happen in one attack or frame.
- Immunity, resistance, boss rules, or environmental application rules.
- Visual effects, audio, camera response, or ability-specific overrides.

These are gameplay design decisions and should be approved before implementation.

## Verification scenarios for a Unity test pass

1. Each of the six unique pairs resolves to its established reaction.
2. Reversing either pair produces the same reaction.
3. Same-element pairs produce `None`.
4. An empty `ElementalState` evaluates an incoming element as `None`.
5. Evaluating an incoming element does not mutate the stored element.
6. `SetCurrentElement` assigns the selected element.
7. `ClearElement` returns the state to empty.

## Current validation status

Source files are committed to the working branch. They have not been compiled or run in Unity. The verification scenarios above remain pending until a compatible Unity Editor environment is available.
