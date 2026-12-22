# Deadline: Zero — Art & tech pipeline v2

## Engine decision
- Runtime: **Godot 4.7.2** (Mobile renderer), GDScript, Android portrait 720×1280.
- **Unreal Engine 5**: technically possible for Android portrait, but rejected for
  the current target (full C++/Blueprint rewrite, mobile renderer constraints, no
  Lumen/Nanite on mid-range phones, much larger AAB/CI builds, and no local GPU
  or UE installation). Re-evaluate only with a funded vertical slice on PC,
  console or high-end Android; see `docs/UNREAL_EVALUATION.md` criteria in the
  plan history.

## Toolchain
- **DCC**: Blender 4.5.18 LTS headless, scripts under `tools/blender/` and
  `dz_hard_surface.py`; glTF 2.0 / GLB exports with `dz_bone` extras and
  `M_<Finish>` materials.
- **Character v2 ingress**: `tools/blender/import_character_v2.py` validates the
  13 required bones and per-role triangle budget before exporting GLB; see
  `docs/CHARACTER_V2_CONTRACT.md`.
- **Runtime fallback**: `DZAssetLibrary.survivor_v2` / `enemy_v2` use a v2 GLB
  when present and fall back to the current Quaternius GLTF assets otherwise.
- **Textures**: CC0 PBR (Poly Haven / ambientCG); 1K accessories, 2K hero/boss.
- **Shaders**: existing floor/post/projectile/trail shaders plus
  `godot/shaders/character_finish.gdshader` (PBR + controlled rim, no extra light).
- **Audio**: Python + NumPy DSP (`tools/audio/generate_deadline_zero_audio.py`)
  + GeneralUser GS stems, 48 kHz / 16-bit WAV, −16 LUFS music / ≤ −1 dBFS SFX.
- **Validation**: Godot headless tests, scratch probes, 720×1280 captures,
  `tools/assets/validate_asset_stack.py`, `asset_manifest.json` mobile budgets.

## Baseline (2026-12-22, `565d757a`)
- Local CI: `TOTAL 64 PASS 64 FAIL 0`.
- Asset stack: `ASSET_STACK_OK sources=16 mobile_roles=8`.
- Asset ingress: `import_character_v2.py` tested against the Quaternius player
  reference GLTF; v2 runtime hooks fall back cleanly while no v2 character GLB
  exists.

## Open production blockers
- No human-authored v2 character source `.blend` exists yet under
  `art_sources/characters_v2/`; the pipeline and fallback are ready, the visual
  replacement is pending source art (no unlicensed or primitive substitute).
- Physical Android QA, Play signing secrets and Play Console actions remain
  owner-side gates.
