#!/usr/bin/env python3
"""Import an authored character source, validate skeleton/budget and export GLB.

Usage:
  blender -b --factory-startup -P tools/blender/import_character_v2.py -- \
    --source art_sources/characters_v2/survivor_rook.blend \
    --output godot/assets/generated/actors/dz_rook_v2.glb \
    --role survivor
"""
from __future__ import annotations
import argparse
import sys
from pathlib import Path
import bpy

ROOT = Path(__file__).resolve().parents[2]
REQUIRED_BONES = ["Hips", "Torso", "Head", "UpperArm.L", "UpperArm.R",
                  "LowerArm.L", "LowerArm.R", "UpperLeg.L", "UpperLeg.R",
                  "LowerLeg.L", "LowerLeg.R", "Foot.L", "Foot.R"]
BUDGETS = {"survivor": 22000, "enemy": 9000, "elite": 14000, "boss": 30000}


def parse_args():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--source", required=True)
    parser.add_argument("--output", required=True)
    parser.add_argument("--role", choices=sorted(BUDGETS.keys()), required=True)
    return parser.parse_args(argv)


def count_tris(objs):
    total = 0
    for obj in objs:
        if obj.type != "MESH" or obj.data is None:
            continue
        mesh = obj.data
        mesh.calc_loop_triangles()
        total += len(mesh.loop_triangles)
    return total


def main():
    args = parse_args()
    source = Path(args.source)
    if not source.is_absolute():
        source = (ROOT / source).resolve()
    output = Path(args.output)
    if not output.is_absolute():
        output = (ROOT / output).resolve()
    if not source.exists():
        raise SystemExit(f"SOURCE_MISSING {source}")
    output.parent.mkdir(parents=True, exist_ok=True)

    if source.suffix.lower() == ".blend":
        bpy.ops.wm.open_mainfile(filepath=str(source))
    elif source.suffix.lower() in (".gltf", ".glb"):
        bpy.ops.wm.read_factory_settings(use_empty=True)
        bpy.ops.import_scene.gltf(filepath=str(source))
    else:
        raise SystemExit(f"UNSUPPORTED_SOURCE {source.suffix}")

    arm = next((o for o in bpy.data.objects if o.type == "ARMATURE"), None)
    if arm is None:
        raise SystemExit("NO_ARMATURE")
    bones = {b.name for b in arm.data.bones}
    missing = [name for name in REQUIRED_BONES if name not in bones and name.replace(".", "_") not in bones]
    if missing:
        raise SystemExit("MISSING_BONES " + ",".join(missing))

    meshes = [o for o in bpy.data.objects if o.type == "MESH"]
    tris = count_tris(meshes)
    budget = BUDGETS[args.role]
    if tris <= 0 or tris > budget:
        raise SystemExit(f"TRI_BUDGET_EXCEEDED role={args.role} tris={tris} budget={budget}")

    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.export_scene.gltf(
        filepath=str(output), export_format="GLB", use_selection=False,
        export_apply=True, export_animations=True, export_skins=True,
    )
    if not output.exists() or output.stat().st_size == 0:
        raise SystemExit("EXPORT_FAILED")
    print(f"CHARACTER_V2_OK role={args.role} tris={tris} bones={len(REQUIRED_BONES)} output={output}")


if __name__ == "__main__":
    main()
