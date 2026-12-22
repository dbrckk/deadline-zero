# Authored character sources v2

Place human-authored sources here before running
`tools/blender/import_character_v2.py`:

- `survivor_rook.blend` → `godot/assets/generated/actors/dz_rook_v2.glb`
- `survivor_vesper.blend` → `dz_vesper_v2.glb`
- `survivor_anvil.blend` → `dz_anvil_v2.glb`
- `survivor_wraith.blend` → `dz_wraith_v2.glb`
- enemy/boss sources → `dz_enemy_v2_<kind>.glb` / `dz_boss_v2_<variant>.glb`

Required skeleton, triangles, materials and textures are specified in
`docs/CHARACTER_V2_CONTRACT.md`. Only CC0, project-owned or properly licensed
sources may be imported; record provenance and license next to each source.
The pipeline does not generate organic characters automatically and must not
be replaced with primitive stand-ins.
