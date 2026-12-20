# NEXORIA — Combat Core Specification

Status: Initial source scaffold prepared; Unity compilation and gameplay tests pending.

## Scope

The first combat foundation provides a reusable health component and a small damage contract. It does not yet implement hit detection, attacks, animation, enemy AI, elemental status effects, or combat UI.

## Source files

- `DamageInfo.cs`: immutable-by-interface data describing an incoming damage amount and optional element.
- `Health.cs`: tracks maximum/current health, applies damage, heals, supports invulnerability, and emits health/defeat events.
- `IDamageable.cs`: interface that keeps attack sources independent from a specific health implementation.
- `HealthDamageable.cs`: adapter connecting the interface to the Health component.

## Intended use in Unity

1. Add `Health` to a combatant GameObject.
2. Add `HealthDamageable` to the same GameObject.
3. Subscribe UI or encounter logic to `HealthChanged` and `Defeated`.
4. Have a future attack/ability system locate an `IDamageable` target and pass a `DamageInfo`.
5. Use `Heal` for recovery and `ResetHealth` only in controlled respawn or encounter-reset logic.

## Current rules

- Negative damage and healing values are treated as zero.
- Damage cannot reduce health below zero.
- Healing cannot exceed maximum health.
- Invulnerable or defeated targets do not receive further damage.
- Defeat is raised once when health reaches zero.
- ResetHealth restores full health and clears the defeated state.
- Element is carried as metadata only; reaction and resistance rules are not applied by Health.

## Not included yet

- Attack hitboxes, projectile behavior, or targeting.
- Elemental reaction effects and status durations.
- Damage resistance, shields, armor, or critical hits.
- Player defeat flow, enemy defeat animations, rewards, or respawn policy.
- HUD, health bars, sound, VFX, or camera feedback.

## Verification checklist

- [ ] Compile in the selected Unity Editor version.
- [ ] Confirm a new combatant starts at configured maximum health.
- [ ] Confirm damage reduces health and clamps at zero.
- [ ] Confirm healing clamps at maximum health.
- [ ] Confirm invulnerability blocks damage.
- [ ] Confirm defeat event fires once.
- [ ] Confirm ResetHealth restores full health.
- [ ] Confirm health UI can subscribe and unsubscribe safely.
- [ ] Test multiple combatants in a small isolated arena.

All code remains source-only until imported and compiled in Unity.
