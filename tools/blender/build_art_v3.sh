#!/usr/bin/env bash
# Deterministic Deadline: Zero art v3 pipeline (Blender headless, no external services).
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
BIN="${BLENDER_BIN:-/opt/blender-4.5.18-linux-x64/blender}"
if [ ! -x "$BIN" ]; then
  echo "BLENDER_NOT_FOUND: set BLENDER_BIN to a Blender 4.5.18 binary" >&2
  exit 2
fi
cd "$ROOT"
python3 tools/textures/generate_gear_textures.py
python3 tools/textures/generate_fx_textures.py
for script in build_v2_armor.py build_v2_headgear.py build_weapons.py build_enemy_armor.py build_enemy_signatures.py build_pickups.py; do
  "$BIN" -b --factory-startup --python-exit-code 1 -P "tools/blender/$script"
done
for hero in rook vesper anvil wraith; do
  "$BIN" -b --factory-startup --python-exit-code 1 -P tools/blender/animate_v2_character.py -- --hero "$hero"
  "$BIN" -b --factory-startup --python-exit-code 1 -P tools/blender/import_character_v2.py -- \
    --source "art_sources/characters_v2/survivor_${hero}.blend" \
    --output "godot/assets/generated/actors/dz_${hero}_v2.glb" --role survivor
done
git checkout -- art_sources/characters_v2
python3 tools/assets/audit_art_v3.py --json build/art-audit/v3.json
echo "ART_V3_PIPELINE_DONE"
