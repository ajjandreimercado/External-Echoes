# Sequence 5: UI Library (complete)

All art in this library is drawn in Aseprite through the AI Artist MCP on Palette v2 (`docs/art/sequence2/EternalEchoes_Palette_v2.gpl`, top-left key light, 1px `#120c1c` outline, Center pivot, 16 PPU, Point filter, Uncompressed). Under DEC-004, each batch was shown to the human as a 4× preview sheet before reaching `Assets/Art/Sprites/UI/`. Existing HUD, touch control, dialogue, upgrade card, and NPC portrait sprites were left untouched.

## Batch 1 — Status & Currency Icons (Approved & Applied 2026-11-30)

Preview sheet: [UI_Icons_preview.png](UI_Icons_preview.png)

| Asset | Size / Frames | Notes | Game File |
|---|---|---|---|
| `Icon_Heart` | 16×16, 1f | Crimson heart gem in antique gold bezel (HP) | `Assets/Art/Sprites/UI/Icon_Heart.aseprite` |
| `Icon_Stamina` | 16×16, 1f | Spectral cyan lightning bolt with antique gold rim (Stamina/Energy) | `Assets/Art/Sprites/UI/Icon_Stamina.aseprite` |
| `Icon_EchoShard` | 16×16, 1f | Faceted spectral cyan crystal in antique gold cradle (`RunCurrency`) | `Assets/Art/Sprites/UI/Icon_EchoShard.aseprite` |
| `Icon_Memory` | 16×16, 1f | Luminous lavender/spectral memory orb on antique gold stand | `Assets/Art/Sprites/UI/Icon_Memory.aseprite` |
| `Icon_Quest` | 16×16, 1f | Rolled parchment quest scroll with antique gold rollers and crimson `!` | `Assets/Art/Sprites/UI/Icon_Quest.aseprite` |
| `Icon_Skull` | 16×16, 1f | Bone skull with glowing violet eyes (Boss / Danger) | `Assets/Art/Sprites/UI/Icon_Skull.aseprite` |

## Batch 2 — Gothic Menu Chrome & Slots (Approved & Applied 2026-11-30)

Preview sheet: [UI_Chrome_preview.png](UI_Chrome_preview.png)

| Asset | Size / Frames | Notes | Game File |
|---|---|---|---|
| `Panel_GothicFrame` | 32×32, 1f | 9-sliceable (`center: 7,7,18,18`) dark-indigo stone + antique gold menu panel | `Assets/Art/Sprites/UI/Panel_GothicFrame.aseprite` |
| `Slot_Inventory` | 24×24, 1f | Recessed dark-indigo slot with 16×16 interior for `M10.10` equipment icons | `Assets/Art/Sprites/UI/Slot_Inventory.aseprite` |
| `Slot_InventorySelected` | 24×24, 4f (`Idle`, 240/140/240/140 ms) | Selected slot with breathing antique gold + spectral cyan highlight | `Assets/Art/Sprites/UI/Slot_InventorySelected.aseprite` |
| `Icon_Settings` | 16×16, 1f | Symmetric 8-tooth gothic iron & antique gold gear icon | `Assets/Art/Sprites/UI/Icon_Settings.aseprite` |

## Verification

- **Aseprite MCP `validate`:** All 10 `.aseprite` files passed `Clean.` (0 off-palette, 0 stray pixels, 0 outline gaps, 0 soft alpha).
- **Preview sources:** Preserved in `ArtSource/UI/*_preview.aseprite`.
- **Unity `6000.5.4f1` EditMode:** `97/97` passed (including new `ArtPipelineTests.UILibraryAseprite_ImportAtSpec` verifying frame counts, 16 PPU, Point filter, Uncompressed Android setting, Center pivot, and `Idle` AnimationClip).

## Optional follow-ups (code / outside M10.11 art-only scope)

- Wire `Panel_GothicFrame`, `Slot_Inventory`, `Slot_InventorySelected`, and status icons into Pause Menu, Hub Upgrade/Equipment views, and `TASK-004` Dialogue/Upgrade views when UI integration is requested.
