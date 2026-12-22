#!/usr/bin/env python3
"""Generate a free CC0-asset human base with MPFB2 (MakeHuman) in Blender.

Prerequisites (one-time, free):
  1. Build/install MPFB2 into Blender 4.5:
       blender --command extension build --source-dir /opt/data/tools/mpfb2/src/mpfb \
         --output-dir /opt/data/cache/scratch
       blender --command extension install-file -r user_default -e \
         /opt/data/cache/scratch/mpfb-2.0.18.zip
  2. Run this script without --factory-startup so the extension is enabled:
       blender -b -P tools/blender/generate_mpfb_character.py
  3. Validate/export with import_character_v2.py.

Outputs art_sources/characters_v2/survivor_rook.blend with the 13 required
Quaternius-compatible bone names (MPFB game_engine rig renamed) and the mesh
decimated to <= 22000 triangles.
"""
from __future__ import annotations
import argparse
import importlib
import os
import sys
from pathlib import Path
import bpy

ROOT = Path(__file__).resolve().parents[2]
PRESETS = {
    "rook": {"gender": 1.0, "muscle": 0.62, "weight": 0.50, "height": 0.56, "proportions": 0.66},
    "vesper": {"gender": 0.0, "muscle": 0.46, "weight": 0.40, "height": 0.50, "proportions": 0.36},
    "anvil": {"gender": 1.0, "muscle": 0.84, "weight": 0.78, "height": 0.68, "proportions": 0.82},
    "wraith": {"gender": 0.0, "muscle": 0.56, "weight": 0.38, "height": 0.72, "proportions": 0.48},
}
# Dedicated face sculpt targets (nose/chin/cheek/head), loaded per hero so
# the authored head base has a distinct face even under the v2 helmet.
FACE_TARGETS = {
    "rook": [("head/head-square.target.gz", 0.65), ("chin/chin-prominent-incr.target.gz", 0.55),
             ("cheek/l-cheek-bones-incr.target.gz", 0.45), ("cheek/r-cheek-bones-incr.target.gz", 0.45),
             ("nose/nose-hump-incr.target.gz", 0.35), ("forehead/forehead-temple-incr.target.gz", 0.35)],
    "vesper": [("head/head-oval.target.gz", 0.65), ("chin/chin-width-decr.target.gz", 0.55),
               ("chin/chin-cleft-incr.target.gz", 0.25), ("cheek/l-cheek-volume-incr.target.gz", 0.35),
               ("cheek/r-cheek-volume-incr.target.gz", 0.35), ("nose/nose-scale-vert-incr.target.gz", 0.35)],
    "anvil": [("head/head-rectangular.target.gz", 0.70), ("chin/chin-width-incr.target.gz", 0.60),
              ("chin/chin-jaw-drop-incr.target.gz", 0.45), ("cheek/l-cheek-bones-incr.target.gz", 0.50),
              ("cheek/r-cheek-bones-incr.target.gz", 0.50), ("nose/nose-width1-incr.target.gz", 0.35)],
    "wraith": [("head/head-diamond.target.gz", 0.65), ("chin/chin-triangle.target.gz", 0.55),
               ("cheek/l-cheek-bones-incr.target.gz", 0.50), ("cheek/r-cheek-bones-incr.target.gz", 0.50),
               ("nose/nose-point-down.target.gz", 0.35), ("nose/nose-scale-depth-incr.target.gz", 0.30)],
}
BONE_MAP = {
    "pelvis": "Hips",
    "spine_01": "Torso",
    "head": "Head",
    "upperarm_l": "UpperArm.L",
    "upperarm_r": "UpperArm.R",
    "lowerarm_l": "LowerArm.L",
    "lowerarm_r": "LowerArm.R",
    "thigh_l": "UpperLeg.L",
    "thigh_r": "UpperLeg.R",
    "calf_l": "LowerLeg.L",
    "calf_r": "LowerLeg.R",
    "foot_l": "Foot.L",
    "foot_r": "Foot.R",
}


def _service(name: str, key: str):
    for amod in list(sys.modules):
        if amod.endswith(name):
            return getattr(importlib.import_module(amod), key)
    raise SystemExit("MPFB2 extension not loaded; install with blender --command extension install-file")


def tri_count(mesh) -> int:
    mesh.calc_loop_triangles()
    return len(mesh.loop_triangles)



def _assign_skin_fabric_surfaces(mesh_obj) -> None:
    """Split surfaces into M_Hero_Skin (head/hands/neck) and M_Hero_Fabric."""
    mesh = mesh_obj.data
    skin_mat = bpy.data.materials.get("M_Hero_Skin") or bpy.data.materials.new("M_Hero_Skin")
    fabric_mat = bpy.data.materials.get("M_Hero_Fabric") or bpy.data.materials.new("M_Hero_Fabric")
    mesh.materials.clear()
    mesh.materials.append(skin_mat)
    mesh.materials.append(fabric_mat)
    skin_groups = set()
    for vg in mesh_obj.vertex_groups:
        low = vg.name.lower()
        if (low == "head" or low.startswith("hand") or low.startswith("neck")
                or low.startswith("index") or low.startswith("middle")
                or low.startswith("ring") or low.startswith("pinky") or low.startswith("thumb")):
            skin_groups.add(vg.index)
    weights = {}
    for v in mesh.vertices:
        total = 0.0
        for g in v.groups:
            if g.group in skin_groups:
                total += g.weight
        weights[v.index] = total
    for poly in mesh.polygons:
        avg = sum(weights.get(vi, 0.0) for vi in poly.vertices) / float(max(len(poly.vertices), 1))
        poly.material_index = 0 if avg >= 0.45 else 1


def main() -> None:
    if "bl_ext.user_default.mpfb" not in bpy.context.preferences.addons:
        try:
            bpy.ops.preferences.addon_enable(module="bl_ext.user_default.mpfb")
        except Exception as exc:
            raise SystemExit(f"MPFB2_UNAVAILABLE {exc}")
    HumanService = _service("mpfb.services.humanservice", "HumanService")
    bpy.ops.wm.read_factory_settings(use_empty=True)
    # factory reset can unload the extension module; re-enable and re-import.
    if "bl_ext.user_default.mpfb" not in bpy.context.preferences.addons:
        bpy.ops.preferences.addon_enable(module="bl_ext.user_default.mpfb")
    HumanService = _service("mpfb.services.humanservice", "HumanService")
    HumanObjectProperties = _service("mpfb.entities.objectproperties", "HumanObjectProperties")
    TargetService = _service("mpfb.services.targetservice", "TargetService")
    LocationService = _service("mpfb.services.locationservice", "LocationService")

    parser = argparse.ArgumentParser()
    parser.add_argument("--hero", choices=sorted(PRESETS.keys()), default="rook")
    args = parser.parse_args(sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else [])
    preset = PRESETS[args.hero]
    out_blend = ROOT / f"art_sources/characters_v2/survivor_{args.hero}.blend"

    human = HumanService.create_human()
    for key, value in preset.items():
        HumanObjectProperties.set_value(key, float(value), entity_reference=human)
    TargetService.reapply_macro_details(human)
    targets_root = LocationService.get_mpfb_data("targets")
    for target_path, weight in FACE_TARGETS[args.hero]:
        full = os.path.join(targets_root, target_path)
        if os.path.exists(full):
            TargetService.load_target(human, full, weight=weight)
    extra_targets = {
        "rook": [("eyebrows/eyebrows-trans-forward.target.gz", 0.45), ("eyes/l-eye-scale-incr.target.gz", 0.40), ("mouth/mouth-upperlip-height-incr.target.gz", 0.35)],
        "vesper": [("eyebrows/eyebrows-angle-up.target.gz", 0.35), ("eyes/r-eye-scale-incr.target.gz", 0.45), ("mouth/mouth-lowerlip-volume-incr.target.gz", 0.40)],
        "anvil": [("eyebrows/eyebrows-trans-down.target.gz", 0.45), ("eyes/l-eye-height1-incr.target.gz", 0.35), ("mouth/mouth-upperlip-volume-incr.target.gz", 0.35)],
        "wraith": [("eyebrows/eyebrows-angle-down.target.gz", 0.40), ("eyes/r-eye-height2-incr.target.gz", 0.40), ("mouth/mouth-lowerlip-width-incr.target.gz", 0.35)],
    }[args.hero]
    for target_path, weight in extra_targets:
        full = os.path.join(targets_root, target_path)
        if os.path.exists(full):
            TargetService.load_target(human, full, weight=weight)
    rig = HumanService.add_builtin_rig(human, "game_engine")

    # Bake MPFB shape keys, then decimate while preserving vertex groups/weights.
    if human.data.shape_keys is not None:
        bpy.context.view_layer.objects.active = human
        human.select_set(True)
        bpy.ops.object.shape_key_remove(all=True, apply_mix=True)
    tris = tri_count(human.data)
    budget = 22000
    if tris > budget:
        mod = human.modifiers.new(name="DZ_Decimate", type="DECIMATE")
        mod.decimate_type = "COLLAPSE"
        mod.ratio = max(0.05, min(0.95, (budget * 0.96) / float(tris)))
        bpy.context.view_layer.objects.active = human
        human.select_set(True)
        bpy.ops.object.modifier_apply(modifier=mod.name)
    for old, new in BONE_MAP.items():
        bone = rig.data.bones.get(old)
        if bone is not None and rig.data.bones.get(new) is None:
            bone.name = new
    _assign_skin_fabric_surfaces(human)
    for obj in bpy.data.objects:
        obj.select_set(False)
    out_blend.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(out_blend))
    print(f"MPFB_CHARACTER_OK hero={args.hero} source={out_blend} tris={tri_count(human.data)} bones={len(rig.data.bones)}")


if __name__ == "__main__":
    main()
