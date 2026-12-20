# NEXORIA — Ability System Foundation

## Implemented source layer

- `AbilityDefinition` is a ScriptableObject asset for an ability's stable ID, display name, associated element, and cooldown duration.
- `AbilityExecutionContext` carries the ability, caster, and optional target references for one execution attempt.
- `IAbilityExecutor` defines validation and execution contracts for future concrete ability behaviours.
- `AbilityCooldowns` tracks cooldowns per ability ID for one GameObject.
- Cooldown time currently uses scaled Unity game time. A zero-second cooldown means no cooldown is tracked.

## Intentionally not implemented

No actual player abilities have been authored. This layer does not decide:
- Ability names, descriptions, input bindings, or unlock requirements.
- Damage values, costs, ranges, area shapes, hit detection, or targeting rules.
- Whether an ability requires a target.
- Animation, VFX, audio, camera effects, or network behaviour.
- Whether cooldown begins on input, execution start, successful completion, or interruption. The current API is documented to be called after successful execution.
- Whether cooldowns pause, persist through scene changes, or reset on defeat.
- Any per-element ability count or character-specific restrictions.

## Suggested editor asset checks

1. Create one test asset using Assets > Create > NEXORIA > Ability.
2. Give it a unique non-empty ID and display name.
3. Confirm the element and cooldown fields are editable.
4. Confirm negative cooldown values are clamped to zero when read.
5. Confirm invalid assets are rejected by the cooldown tracker.
6. Confirm two assets with different IDs track independent cooldowns.
7. Confirm clearing one cooldown does not clear another.

## Current validation status

The source files are committed to the working branch but have not been compiled or executed in Unity. These checks remain pending until a compatible Unity Editor environment is available.
