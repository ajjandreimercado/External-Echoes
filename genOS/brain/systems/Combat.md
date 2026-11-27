# Combat

## Purpose
Damage, hit detection, cooldowns, knockback, skills, and combat feedback shared by player and enemies.

## Status
`in_progress`

## Responsibilities
- Health and stamina/energy
- Melee attack and skill abilities
- Hitboxes/hurtboxes, cooldowns, knockback
- Damage feedback
- Death handling

## Dependencies
- [[Movement]]

## Runtime References
- Assembly: `Assets/Scripts/Combat/EternalEchoes.Combat.asmdef`
- Contracts & Components: `IDamageable.cs`, `HealthComponent.cs`, `StaminaComponent.cs`, `DamageFlashFeedback.cs`, `CombatAbilitySO.cs`, `PlayerCombat.cs`, `DodgeConfigSO.cs`, `PlayerDodge.cs`, `KnockbackReceiver.cs`
- Ability Assets: `Assets/ScriptableObjects/Abilities/BasicSlash.asset`, `EchoBurst.asset`, `PlayerDodgeConfig.asset`
- ScriptableObject Channels: `Assets/ScriptableObjects/Variables/PlayerCurrentHealth.asset`, `PlayerMaxHealth.asset`, `PlayerCurrentStamina.asset`, `PlayerMaxStamina.asset`, `Assets/ScriptableObjects/Events/PlayerDiedEvent.asset`
- Wired on `Assets/Prefabs/Player/Player.prefab`

## Invariants
- Health/stamina state changes sync to `FloatVariable` SOs so HUD never couples directly to `Player`
- `HealthComponent.IsInvulnerable` gates incoming damage cleanly for i-frames (M2.6)

## Notes
- Category: gameplay

## Future Changes
- _TBD_
