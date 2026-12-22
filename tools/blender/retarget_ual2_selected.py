#!/usr/bin/env python3
"""Retarget selected CC0 UAL2 mocap clips onto an MPFB2 survivor blend.

Selected clips: Hit_Knockback -> HitReact, Shield_Dash -> Dash, Yes -> Victory.
Keeps authored Idle_Gun/Run_Gun/Walk_Gun/Death for weapon locomotion.
Run:
  blender -b --factory-startup -P tools/blender/retarget_ual2_selected.py -- \
    --hero rook --source "/opt/data/tools/ual2/Universal Animation Library 2[Standard]/Unreal-Godot/UAL2_Standard.glb"
"""
from __future__ import annotations
import argparse
import sys
from pathlib import Path
import bpy

ROOT = Path(__file__).resolve().parents[2]
BONE_MAP = {
    "pelvis": "Hips", "spine_01": "Torso", "spine_02": "spine_02", "spine_03": "spine_03",
    "neck_01": "neck_01", "Head": "Head", "head": "Head",
    "clavicle_l": "clavicle_l", "clavicle_r": "clavicle_r",
    "upperarm_l": "UpperArm.L", "upperarm_r": "UpperArm.R",
    "lowerarm_l": "LowerArm.L", "lowerarm_r": "LowerArm.R",
    "hand_l": "hand_l", "hand_r": "hand_r",
    "thigh_l": "UpperLeg.L", "thigh_r": "UpperLeg.R",
    "calf_l": "LowerLeg.L", "calf_r": "LowerLeg.R",
    "foot_l": "Foot.L", "foot_r": "Foot.R",
}
PICK = {"Hit_Knockback": "HitReact", "Shield_Dash": "Dash", "Yes": "Victory"}


def main() -> None:
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--hero", default="rook")
    parser.add_argument("--source", required=True)
    args = parser.parse_args(argv)
    blend = ROOT / f"art_sources/characters_v2/survivor_{args.hero}.blend"
    bpy.ops.wm.open_mainfile(filepath=str(blend))
    rig = next((o for o in bpy.data.objects if o.type == "ARMATURE"), None)
    if rig is None:
        raise SystemExit("NO_V2_ARMATURE")
    if rig.animation_data is None:
        rig.animation_data_create()
    bone_names = {b.name for b in rig.data.bones}
    before_objects = set(bpy.data.objects.keys())
    before_actions = set(bpy.data.actions.keys())
    bpy.ops.import_scene.gltf(filepath=str(args.source))
    imported = [o for o in bpy.data.objects if o.name not in before_objects]
    source_actions = {a.name: a for a in bpy.data.actions if a.name not in before_actions}
    copied = []
    for source_name, target_name in PICK.items():
        action = source_actions.get(source_name)
        if action is None:
            print(f"UAL2_CLIP_MISSING {source_name}")
            continue
        clip = action.copy()
        for fc in list(clip.fcurves):
            path = fc.data_path
            if path.startswith('pose.bones["'):
                bone = path.split('"')[1]
                mapped = BONE_MAP.get(bone)
                if mapped is None:
                    if bone in bone_names:
                        mapped = bone
                    else:
                        clip.fcurves.remove(fc)
                        continue
                if mapped not in bone_names:
                    clip.fcurves.remove(fc)
                    continue
                if mapped != bone:
                    fc.data_path = path.replace('"' + bone + '"', '"' + mapped + '"', 1)
        if len(clip.fcurves) == 0:
            bpy.data.actions.remove(clip)
            print(f"UAL2_CLIP_EMPTY {source_name}")
            continue
        for existing in list(bpy.data.actions):
            if existing.name == target_name:
                bpy.data.actions.remove(existing)
        clip.name = target_name
        clip.use_fake_user = True
        for existing_track in list(rig.animation_data.nla_tracks):
            if existing_track.name == target_name:
                rig.animation_data.nla_tracks.remove(existing_track)
        track = rig.animation_data.nla_tracks.new()
        track.name = target_name
        strip = track.strips.new(target_name, 0, clip)
        strip.name = target_name
        copied.append(target_name)
    for obj in imported:
        bpy.data.objects.remove(obj, do_unlink=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(blend))
    print(f"UAL2_RETARGET_OK hero={args.hero} actions={len(copied)} names={','.join(copied)}")


if __name__ == "__main__":
    main()
