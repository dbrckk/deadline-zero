# Character v2 contract

Authored replacement characters must keep the existing Quaternius skeleton
naming so current animations, bone attachments (`dz_bone` / `BoneAttachment3D`)
and armor overlays continue to work without gameplay changes.

## Required bones (13)
`Hips`, `Torso`, `Head`, `UpperArm.L`, `UpperArm.R`, `LowerArm.L`, `LowerArm.R`,
`UpperLeg.L`, `UpperLeg.R`, `LowerLeg.L`, `LowerLeg.R`, `Foot.L`, `Foot.R`.
An underscore variant (`UpperArm_L`) is accepted by the import validator only as
a naming check; authored sources should use the dotted names.

## Budgets
| Role | Triangles | Materials | Textures |
| --- | ---: | ---: | --- |
| Survivor | ≤ 22 000 | ≤ 4 `M_*` | 2K max |
| Enemy standard | ≤ 9 000 | ≤ 3 | 1K accessories / 2K max |
| Elite | ≤ 14 000 | ≤ 3 | 2K max |
| Boss | ≤ 30 000 | ≤ 4 | 2K max |

- Origin at ground, forward -Z, height ≈ 1.8 Blender units for survivors.
- No separate material per runtime instance; use shared `M_<Finish>` materials.
- No raw primitive silhouettes; bevels, hard-surface authored armor, authored
  hands/head/neck/undersuit coverage.
- Export: GLB via `tools/blender/import_character_v2.py`; the validator refuses
  missing bones and over-budget triangle counts (`TRI_BUDGET_EXCEEDED`).

## Runtime paths
- `rook`: `res://assets/generated/actors/dz_rook_v2.glb`
- `vesper`: `res://assets/generated/actors/dz_vesper_v2.glb`
- `anvil`: `res://assets/generated/actors/dz_anvil_v2.glb`
- `wraith`: `res://assets/generated/actors/dz_wraith_v2.glb`
- Enemies: `res://assets/generated/enemies/dz_enemy_v2_<kind>.glb`
- Boss variants: `res://assets/generated/enemies/dz_boss_v2_<variant>.glb`

If a path is absent, `DZAssetLibrary.survivor_v2` / `enemy_v2` returns the
current Quaternius fallback instance; the game never becomes dependent on an
unfinished v2 asset.
