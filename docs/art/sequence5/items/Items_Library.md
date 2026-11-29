# Sequence 5: Weapons & Equipment Library (complete)

All art in this library is drawn in Aseprite through the AI Artist MCP on Palette v2 (`docs/art/sequence2/EternalEchoes_Palette_v2.gpl`, `16×16`, top-left key light, 1px `#120c1c` outline, Center pivot, 16 PPU, Point filter, Uncompressed). Under DEC-004, each batch was shown to the human as a 4× preview sheet before reaching `Assets/Art/Sprites/Items/`.

## Batch 1 — Weapons (Approved & Applied 2026-11-30)

Preview sheet: [Weapons_preview.png](Weapons_preview.png)

| Asset | Frames / Tag | Notes | Game File |
|---|---|---|---|
| `Weapon_IronSword` | 1f | Worn steel broadsword, antique gold crossguard/pommel (matches `Weapon_IronSword.asset`) | `Assets/Art/Sprites/Items/Weapon_IronSword.aseprite` |
| `Weapon_EchoBlade` | 4f (`Idle`, 240/140/240/140 ms) | Player-faction spectral cyan + antique gold runeblade (matches `Weapon_EchoBlade.asset`) | `Assets/Art/Sprites/Items/Weapon_EchoBlade.aseprite` |
| `Weapon_Greatsword` | 1f | Heavy notched gothic claymore, iron crossguard, crimson grip | `Assets/Art/Sprites/Items/Weapon_Greatsword.aseprite` |
| `Weapon_ShadowDaggers` | 1f | Paired curved dark-steel daggers, cool lavender edge, crimson wraps | `Assets/Art/Sprites/Items/Weapon_ShadowDaggers.aseprite` |
| `Weapon_VoidStaff` | 4f (`Idle`, 240/140/240/140 ms) | Dark wood & antique gold staff cradling a pulsing spectral cyan orb | `Assets/Art/Sprites/Items/Weapon_VoidStaff.aseprite` |
| `Weapon_SoulScythe` | 4f (`Idle`, 240/140/240/140 ms) | Crescent reaper blade with boss-relic violet/lavender edge and blood-red socket gem | `Assets/Art/Sprites/Items/Weapon_SoulScythe.aseprite` |

## Batch 2 — Armor, Relic & Consumable (Approved & Applied 2026-11-30)

Preview sheet: [Equipment_preview.png](Equipment_preview.png)

| Asset | Frames / Tag | Notes | Game File |
|---|---|---|---|
| `Armor_KnightHelm` | 1f | Visored gothic steel helm with antique gold crest, brow trim, and gorget | `Assets/Art/Sprites/Items/Armor_KnightHelm.aseprite` |
| `Armor_KiteShield` | 1f | Iron-rimmed royal purple & muted crimson heraldic shield with antique gold cross | `Assets/Art/Sprites/Items/Armor_KiteShield.aseprite` |
| `Relic_EchoAmulet` | 4f (`Idle`, 240/140/240/140 ms) | Antique gold chain & bezel cradling a breathing spectral cyan memory crystal | `Assets/Art/Sprites/Items/Relic_EchoAmulet.aseprite` |
| `Item_CrimsonFlask` | 1f | Gothic glass vitality flask with cork, gold collar, crimson elixir, and top-left glint | `Assets/Art/Sprites/Items/Item_CrimsonFlask.aseprite` |

## Verification

- **Aseprite MCP `validate`:** All 10 `.aseprite` files passed `Clean.` (0 off-palette, 0 stray pixels, 0 outline gaps, 0 soft alpha).
- **Preview sources:** Preserved in `ArtSource/Items/*_preview.aseprite`.
- **Unity `6000.5.4f1` EditMode:** `96/96` passed (including new `ArtPipelineTests.ItemsAseprite_ImportAtSpec` verifying frame count, 16 PPU, Point filter, Uncompressed Android setting, Center pivot, and `Idle` AnimationClips).

## Optional follow-ups (code / outside M10.10 art-only scope)

- Add a `Sprite _icon` field to `EquipmentItemSO` (or icon lookup table) and bind these icons into hub blacksmith / equipment / inventory UI when requested.
