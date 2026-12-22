#!/usr/bin/env python3
"""Author procedural MPFB2-native clips (no Quaternius retarget needed).

Creates Idle_Gun, Run_Gun, HitReact, Death plus Idle/Walk/Run NLA tracks on the
v2 survivor rig. Inputs are Blender pose-bone euler rotations in radians.
Run with:
  blender -b -P tools/blender/animate_v2_character.py -- --hero rook
"""
from __future__ import annotations
import argparse
import math
import sys
from pathlib import Path
import bpy

ROOT = Path(__file__).resolve().parents[2]
HEROES = ["rook", "vesper", "anvil", "wraith"]
D = math.radians


def r(x=0.0, y=0.0, z=0.0):
    return (D(x), D(y), D(z))


def clips() -> dict:
    return {
        "Idle_Gun": {
            "range": (1, 60),
            "frames": [
                (1, {"Torso": r(2, 0, 0), "Head": r(0, 0, 0), "UpperArm.L": r(20, 0, -6), "UpperArm.R": r(20, 0, 6), "LowerArm.L": r(18, 0, 0), "LowerArm.R": r(18, 0, 0)}),
                (30, {"Torso": r(-1, 0, 0), "Head": r(1, 0, 2), "UpperArm.L": r(22, 0, -6), "UpperArm.R": r(18, 0, 6), "LowerArm.L": r(20, 0, 0), "LowerArm.R": r(16, 0, 0)}),
                (60, {"Torso": r(2, 0, 0), "Head": r(0, 0, 0), "UpperArm.L": r(20, 0, -6), "UpperArm.R": r(20, 0, 6), "LowerArm.L": r(18, 0, 0), "LowerArm.R": r(18, 0, 0)}),
            ],
        },
        "Run_Gun": {
            "range": (1, 20),
            "frames": [
                (1, {"Torso": r(7, 4, 0), "Head": r(-5, 0, 0), "UpperLeg.L": r(34, 0, 0), "UpperLeg.R": r(-28, 0, 0), "LowerLeg.L": r(-10, 0, 0), "LowerLeg.R": r(42, 0, 0), "UpperArm.L": r(14, 0, -8), "UpperArm.R": r(12, 0, 8), "LowerArm.L": r(22, 0, 0), "LowerArm.R": r(18, 0, 0)}),
                (10, {"Torso": r(9, -4, 0), "Head": r(-5, 0, 0), "UpperLeg.L": r(-28, 0, 0), "UpperLeg.R": r(34, 0, 0), "LowerLeg.L": r(42, 0, 0), "LowerLeg.R": r(-10, 0, 0), "UpperArm.L": r(12, 0, -8), "UpperArm.R": r(14, 0, 8), "LowerArm.L": r(18, 0, 0), "LowerArm.R": r(22, 0, 0)}),
                (20, {"Torso": r(7, 4, 0), "Head": r(-5, 0, 0), "UpperLeg.L": r(34, 0, 0), "UpperLeg.R": r(-28, 0, 0), "LowerLeg.L": r(-10, 0, 0), "LowerLeg.R": r(42, 0, 0), "UpperArm.L": r(14, 0, -8), "UpperArm.R": r(12, 0, 8), "LowerArm.L": r(22, 0, 0), "LowerArm.R": r(18, 0, 0)}),
            ],
        },
        "HitReact": {
            "range": (1, 9),
            "frames": [
                (1, {"Torso": r(0, 0, 0), "Head": r(0, 0, 0), "UpperArm.L": r(16, 0, -6), "UpperArm.R": r(16, 0, 6)}),
                (3, {"Torso": r(-18, 5, -4), "Head": r(-12, 0, 4), "UpperArm.L": r(30, 0, -18), "UpperArm.R": r(26, 0, 12), "UpperLeg.L": r(-8, 0, 0), "UpperLeg.R": r(6, 0, 0)}),
                (6, {"Torso": r(-9, 2, -2), "Head": r(-5, 0, 2), "UpperArm.L": r(22, 0, -10), "UpperArm.R": r(20, 0, 8)}),
                (9, {"Torso": r(0, 0, 0), "Head": r(0, 0, 0), "UpperArm.L": r(16, 0, -6), "UpperArm.R": r(16, 0, 6)}),
            ],
        },
        "Death": {
            "range": (1, 30),
            "frames": [
                (1, {"Hips": r(0, 0, 0), "Torso": r(0, 0, 0), "Head": r(0, 0, 0), "UpperArm.L": r(16, 0, -6), "UpperArm.R": r(16, 0, 6)}),
                (10, {"Hips": r(-25, 0, 8), "Torso": r(-18, 0, 0), "Head": r(-10, 0, 0), "UpperArm.L": r(42, 0, -22), "UpperArm.R": r(36, 0, 18), "UpperLeg.L": r(20, 0, 0), "UpperLeg.R": r(-12, 0, 0)}),
                (20, {"Hips": r(-72, 0, 12), "Torso": r(-16, 0, 0), "Head": r(-6, 0, 0), "UpperArm.L": r(55, 0, -25), "UpperArm.R": r(48, 0, 22), "UpperLeg.L": r(32, 0, 0), "UpperLeg.R": r(-22, 0, 0)}),
                (30, {"Hips": r(-88, 0, 14), "Torso": r(-8, 0, 0), "Head": r(4, 0, 0), "UpperArm.L": r(45, 0, -28), "UpperArm.R": r(40, 0, 24), "UpperLeg.L": r(26, 0, 0), "UpperLeg.R": r(-18, 0, 0)}),
            ],
        },
        "Idle": {
            "range": (1, 60),
            "frames": [
                (1, {"Torso": r(1, 0, 0), "Head": r(0, 0, 0), "UpperArm.L": r(8, 0, -3), "UpperArm.R": r(8, 0, 3)}),
                (30, {"Torso": r(-1, 0, 0), "Head": r(1, 0, 1), "UpperArm.L": r(10, 0, -3), "UpperArm.R": r(7, 0, 3)}),
                (60, {"Torso": r(1, 0, 0), "Head": r(0, 0, 0), "UpperArm.L": r(8, 0, -3), "UpperArm.R": r(8, 0, 3)}),
            ],
        },
        "Walk_Gun": {
            "range": (1, 30),
            "frames": [
                (1, {"Torso": r(3, 3, 0), "Head": r(-3, 0, 0), "UpperLeg.L": r(22, 0, 0), "UpperLeg.R": r(-18, 0, 0), "LowerLeg.L": r(0, 0, 0), "LowerLeg.R": r(26, 0, 0), "UpperArm.L": r(16, 0, -6), "UpperArm.R": r(16, 0, 6)}),
                (15, {"Torso": r(3, -3, 0), "Head": r(-3, 0, 0), "UpperLeg.L": r(-18, 0, 0), "UpperLeg.R": r(22, 0, 0), "LowerLeg.L": r(26, 0, 0), "LowerLeg.R": r(0, 0, 0), "UpperArm.L": r(16, 0, -6), "UpperArm.R": r(16, 0, 6)}),
                (30, {"Torso": r(3, 3, 0), "Head": r(-3, 0, 0), "UpperLeg.L": r(22, 0, 0), "UpperLeg.R": r(-18, 0, 0), "LowerLeg.L": r(0, 0, 0), "LowerLeg.R": r(26, 0, 0), "UpperArm.L": r(16, 0, -6), "UpperArm.R": r(16, 0, 6)}),
            ],
        },
        "Run": {
            "range": (1, 20),
            "frames": [
                (1, {"Torso": r(8, 4, 0), "Head": r(-5, 0, 0), "UpperLeg.L": r(38, 0, 0), "UpperLeg.R": r(-32, 0, 0), "LowerLeg.L": r(-12, 0, 0), "LowerLeg.R": r(46, 0, 0), "UpperArm.L": r(-24, 0, -8), "UpperArm.R": r(26, 0, 8)}),
                (10, {"Torso": r(10, -4, 0), "Head": r(-5, 0, 0), "UpperLeg.L": r(-32, 0, 0), "UpperLeg.R": r(38, 0, 0), "LowerLeg.L": r(46, 0, 0), "LowerLeg.R": r(-12, 0, 0), "UpperArm.L": r(26, 0, -8), "UpperArm.R": r(-24, 0, 8)}),
                (20, {"Torso": r(8, 4, 0), "Head": r(-5, 0, 0), "UpperLeg.L": r(38, 0, 0), "UpperLeg.R": r(-32, 0, 0), "LowerLeg.L": r(-12, 0, 0), "LowerLeg.R": r(46, 0, 0), "UpperArm.L": r(-24, 0, -8), "UpperArm.R": r(26, 0, 8)}),
            ],
        },
    }


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--hero", choices=HEROES, default="rook")
    args = parser.parse_args(sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else [])
    blend = ROOT / f"art_sources/characters_v2/survivor_{args.hero}.blend"
    bpy.ops.wm.open_mainfile(filepath=str(blend))
    rig = next((o for o in bpy.data.objects if o.type == "ARMATURE"), None)
    if rig is None:
        raise SystemExit("NO_V2_ARMATURE")
    if rig.animation_data is None:
        rig.animation_data_create()
    for track in list(rig.animation_data.nla_tracks):
        rig.animation_data.nla_tracks.remove(track)
    rig.animation_data.action = None
    for act in list(bpy.data.actions):
        bpy.data.actions.remove(act)
    for bone in rig.pose.bones:
        bone.rotation_mode = "XYZ"
    built = []
    for name, spec in clips().items():
        action = bpy.data.actions.new(name)
        action.use_fake_user = True
        rig.animation_data.action = action
        for frame, poses in spec["frames"]:
            bpy.context.scene.frame_set(frame)
            for bone in rig.pose.bones:
                bone.rotation_euler = (0.0, 0.0, 0.0)
                bone.location = (0.0, 0.0, 0.0)
            for bone_name, rot in poses.items():
                pb = rig.pose.bones.get(bone_name)
                if pb is None:
                    continue
                pb.rotation_mode = "XYZ"
                pb.rotation_euler = rot
                pb.keyframe_insert(data_path="rotation_euler", frame=frame)
        track = rig.animation_data.nla_tracks.new()
        track.name = name
        strip = track.strips.new(name, int(spec["range"][0]), action)
        strip.name = name
        strip.action_frame_start = float(spec["range"][0])
        strip.action_frame_end = float(spec["range"][1])
        built.append(name)
    rig.animation_data.action = None
    bpy.ops.wm.save_as_mainfile(filepath=str(blend))
    print(f"V2_NATIVE_ANIMATIONS_OK hero={args.hero} clips={len(built)} names={','.join(built)}")


if __name__ == "__main__":
    main()
