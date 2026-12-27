#!/usr/bin/env python3
"""Author dense, loop-clean hero clips on the MPFB2 v2 survivor rig.

Replaces the sparse 3-4 key pose stubs with procedural per-frame clips covering all
13 gameplay bones (Hips, Torso, Head, arms, legs, feet).
Run with:
  blender -b --factory-startup -P tools/blender/animate_v2_character.py -- --hero rook
"""
from __future__ import annotations

import argparse
import math
import sys
from pathlib import Path

import bpy

ROOT = Path(__file__).resolve().parents[2]
HEROES = ["rook", "vesper", "anvil", "wraith"]
FPS = 24
GAME_BONES = ["Hips", "Torso", "Head", "UpperArm.L", "UpperArm.R", "LowerArm.L", "LowerArm.R",
              "UpperLeg.L", "UpperLeg.R", "LowerLeg.L", "LowerLeg.R", "Foot.L", "Foot.R"]


def sin01(t, phase=0.0, k=1.0):
    return math.sin(math.tau * (t * k + phase))


def ease(u):
    u = max(0.0, min(1.0, u))
    return u * u * (3.0 - 2.0 * u)


def pulse(u):
    u = max(0.0, min(1.0, u))
    return math.sin(math.pi * u)


def deg3(x=0.0, y=0.0, z=0.0):
    return (math.radians(x), math.radians(y), math.radians(z))


def gait(t, stride, lift, lean, twist, bob, arm_base, arm_swing, arm_bend, gun=False):
    """Shared biped cycle, t in [0,1]. Sign conventions match the legacy clips."""
    s = sin01(t)
    c = math.cos(math.tau * t)
    l_knee = lift * max(0.0, -sin01(t, -0.08))
    r_knee = lift * max(0.0, sin01(t, -0.08))
    if gun:
        # v14: asymmetric two-hand weapon carry — support arm (L) leads higher, trigger arm
        # (R) tucks closer, both damped vs the free arm swing, plus heel/toe roll on feet.
        arms = {
            "UpperArm.L": deg3(arm_base + 4.0 - arm_swing * 0.45 * s, 0.0, -9.5 - 2.0 * s),
            "UpperArm.R": deg3(arm_base - 3.0 + arm_swing * 0.40 * s, 0.0, 7.5 + 2.5 * s),
            "LowerArm.L": deg3(arm_bend + 12.0 + 5.0 * s, 0.0, -3.0),
            "LowerArm.R": deg3(arm_bend + 4.0 - 4.0 * s, 0.0, 2.5),
        }
        foot_l = deg3(16.0 * sin01(t, 0.05) + 5.0 * max(0.0, sin01(t, 0.28)), 0.0, 0.0)
        foot_r = deg3(-16.0 * sin01(t, 0.05) - 5.0 * max(0.0, -sin01(t, 0.28)), 0.0, 0.0)
    else:
        arms = {
            "UpperArm.L": deg3(arm_base - arm_swing * s, 0.0, -7.0 - 2.0 * s),
            "UpperArm.R": deg3(arm_base + arm_swing * s, 0.0, 7.0 + 2.0 * s),
            "LowerArm.L": deg3(arm_bend + 8.0 * s, 0.0, 0.0),
            "LowerArm.R": deg3(arm_bend - 8.0 * s, 0.0, 0.0),
        }
        foot_l = deg3(14.0 * sin01(t, 0.08), 0.0, 0.0)
        foot_r = deg3(-14.0 * sin01(t, 0.08), 0.0, 0.0)
    result = {
        "Hips": deg3(lean * 0.45 + bob * sin01(t, 0.0, 2.0), twist * 0.35 * s, 4.0 * c),
        "Torso": deg3(lean + 1.5 * sin01(t, 0.0, 2.0), twist * s, -3.0 * c),
        "Head": deg3(-lean * 0.7, -twist * 0.8 * s, 2.0 * c),
        "UpperLeg.L": deg3(stride * s, 0.0, 0.0),
        "UpperLeg.R": deg3(-stride * s, 0.0, 0.0),
        "LowerLeg.L": deg3(l_knee, 0.0, 0.0),
        "LowerLeg.R": deg3(r_knee, 0.0, 0.0),
        "Foot.L": foot_l,
        "Foot.R": foot_r,
    }
    result.update(arms)
    return result


def idle(t):
    br = sin01(t)
    br2 = sin01(t, 0.0, 2.0)
    sway = sin01(t, 0.18)
    return {
        "Hips": deg3(1.2 * br, 1.0 * sway, 4.0 * sin01(t, 0.40)),
        "Torso": deg3(2.0 + 3.0 * br, 3.2 * sway, 1.8 * sin01(t, 0.30, 2.0)),
        "Head": deg3(-1.5 - 1.8 * br, 7.0 * sway, 2.0 * sin01(t, 0.55)),
        "UpperArm.L": deg3(8.0 + 4.5 * br, 0.0, -6.0 - 3.0 * br2),
        "UpperArm.R": deg3(8.0 + 4.5 * br, 0.0, 6.0 + 3.0 * br2),
        "LowerArm.L": deg3(14.0 + 8.0 * br, 0.0, 0.0),
        "LowerArm.R": deg3(14.0 + 8.0 * br, 0.0, 0.0),
        "UpperLeg.L": deg3(2.4 + 7.0 * sin01(t, 0.10), 0.0, -1.6),
        "UpperLeg.R": deg3(2.4 - 7.0 * sin01(t, 0.10), 0.0, 1.6),
        "LowerLeg.L": deg3(6.0 + 7.0 * max(0.0, sin01(t, 0.10)), 0.0, 0.0),
        "LowerLeg.R": deg3(6.0 + 7.0 * max(0.0, -sin01(t, 0.10)), 0.0, 0.0),
        "Foot.L": deg3(6.0 * sin01(t, 0.20), 0.0, 0.0),
        "Foot.R": deg3(-6.0 * sin01(t, 0.20), 0.0, 0.0),
    }


def idle_gun(t):
    br = sin01(t)
    br2 = sin01(t, 0.0, 2.0)
    scan = sin01(t, 0.18)
    return {
        "Hips": deg3(1.2 * br, 1.2 * scan, 4.0 * sin01(t, 0.40)),
        "Torso": deg3(2.2 + 3.0 * br, 3.5 * scan, 1.8 * sin01(t, 0.30, 2.0)),
        "Head": deg3(-1.5 - 1.8 * br, 8.0 * scan, 2.0 * sin01(t, 0.55)),
        "UpperArm.L": deg3(20.0 + 5.0 * br, 0.0, -7.0 - 3.0 * br2),
        "UpperArm.R": deg3(20.0 + 5.0 * br, 0.0, 7.0 + 3.0 * br2),
        "LowerArm.L": deg3(18.0 + 9.0 * br, 0.0, 0.0),
        "LowerArm.R": deg3(18.0 + 9.0 * br, 0.0, 0.0),
        "UpperLeg.L": deg3(2.4 + 7.0 * sin01(t, 0.10), 0.0, -1.6),
        "UpperLeg.R": deg3(2.4 - 7.0 * sin01(t, 0.10), 0.0, 1.6),
        "LowerLeg.L": deg3(6.0 + 7.0 * max(0.0, sin01(t, 0.10)), 0.0, 0.0),
        "LowerLeg.R": deg3(6.0 + 7.0 * max(0.0, -sin01(t, 0.10)), 0.0, 0.0),
        "Foot.L": deg3(6.0 * sin01(t, 0.20), 0.0, 0.0),
        "Foot.R": deg3(-6.0 * sin01(t, 0.20), 0.0, 0.0),
    }


def dash(t):
    s = sin01(t)
    return {
        "Hips": deg3(16.0 + 2.0 * sin01(t, 0.0, 2.0), 0.0, 4.0 * s),
        "Torso": deg3(18.0 + 2.4 * sin01(t, 0.0, 2.0), 0.0, -3.2 * s),
        "Head": deg3(-22.0, 5.0 * s, 2.4 * s),
        "UpperArm.L": deg3(-30.0 + 5.0 * s, 0.0, -14.0 - 4.0 * s),
        "UpperArm.R": deg3(-30.0 - 5.0 * s, 0.0, 14.0 + 4.0 * s),
        "LowerArm.L": deg3(38.0 + 7.0 * s, 0.0, 0.0),
        "LowerArm.R": deg3(38.0 - 7.0 * s, 0.0, 0.0),
        "UpperLeg.L": deg3(18.0 + 26.0 * s, 0.0, 0.0),
        "UpperLeg.R": deg3(18.0 - 26.0 * s, 0.0, 0.0),
        "LowerLeg.L": deg3(34.0 + 24.0 * max(0.0, -s), 0.0, 0.0),
        "LowerLeg.R": deg3(34.0 + 24.0 * max(0.0, s), 0.0, 0.0),
        "Foot.L": deg3(12.0 * s, 0.0, 0.0),
        "Foot.R": deg3(-12.0 * s, 0.0, 0.0),
    }


def hit_react(t):
    p = pulse(t)
    return {
        "Hips": deg3(-8.0 * p, 0.0, 4.0 * p),
        "Torso": deg3(-18.0 * p, 6.0 * p, -5.0 * p),
        "Head": deg3(-14.0 * p, 5.0 * p, 4.0 * p),
        "UpperArm.L": deg3(16.0 + 22.0 * p, 0.0, -6.0 - 10.0 * p),
        "UpperArm.R": deg3(16.0 + 14.0 * p, 0.0, 6.0 + 8.0 * p),
        "LowerArm.L": deg3(18.0 + 16.0 * p, 0.0, 0.0),
        "LowerArm.R": deg3(18.0 + 12.0 * p, 0.0, 0.0),
        "UpperLeg.L": deg3(-10.0 * p, 0.0, 0.0),
        "UpperLeg.R": deg3(8.0 * p, 0.0, 0.0),
        "LowerLeg.L": deg3(8.0 * p, 0.0, 0.0),
        "LowerLeg.R": deg3(12.0 * p, 0.0, 0.0),
        "Foot.L": deg3(-6.0 * p, 0.0, 0.0),
        "Foot.R": deg3(6.0 * p, 0.0, 0.0),
    }


def death(t):
    stagger = ease(min(1.0, t / 0.28))
    fall = ease(min(1.0, max(0.0, (t - 0.18) / 0.58)))
    settle = ease(min(1.0, max(0.0, (t - 0.74) / 0.22)))
    hips_x = -14.0 * stagger - 82.0 * fall - 8.0 * settle
    torso_x = -20.0 * stagger * (1.0 - fall) - 12.0 * fall
    return {
        "Hips": deg3(hips_x, 0.0, 6.0 * fall),
        "Torso": deg3(torso_x, 5.0 * stagger * (1.0 - fall), 6.0 * fall),
        "Head": deg3(-16.0 * stagger * (1.0 - fall) + 10.0 * fall, 4.0 * fall, 5.0 * fall),
        "UpperArm.L": deg3(16.0 + 34.0 * stagger * (1.0 - fall) + 40.0 * fall, 0.0, -6.0 - 22.0 * fall),
        "UpperArm.R": deg3(16.0 + 24.0 * stagger * (1.0 - fall) + 34.0 * fall, 0.0, 6.0 + 20.0 * fall),
        "LowerArm.L": deg3(18.0 + 20.0 * fall, 0.0, 0.0),
        "LowerArm.R": deg3(18.0 + 16.0 * fall, 0.0, 0.0),
        "UpperLeg.L": deg3(24.0 * fall - 8.0 * stagger, 0.0, 0.0),
        "UpperLeg.R": deg3(-18.0 * fall + 6.0 * stagger, 0.0, 0.0),
        "LowerLeg.L": deg3(30.0 * fall, 0.0, 0.0),
        "LowerLeg.R": deg3(24.0 * fall, 0.0, 0.0),
        "Foot.L": deg3(16.0 * fall, 0.0, 0.0),
        "Foot.R": deg3(14.0 * fall, 0.0, 0.0),
    }


def victory(t):
    raise_ = ease(min(1.0, t / 0.25))
    drop = ease(min(1.0, max(0.0, (t - 0.80) / 0.20)))
    a = raise_ * (1.0 - 0.25 * drop)
    hop = 4.0 * pulse(min(1.0, t / 0.25)) + 1.6 * sin01(t, 0.0, 2.0) * (1.0 - drop)
    pump = sin01(t, 0.25)
    return {
        "Hips": deg3(-2.0 * a + hop, 0.0, 2.6 * sin01(t, 0.20)),
        "Torso": deg3(-6.0 * a, 3.0 * a, -2.0 * a),
        "Head": deg3(-14.0 * a, 6.0 * sin01(t, 0.10) * (1.0 - drop), 2.0 * a),
        "UpperArm.R": deg3(16.0 - 100.0 * a, 0.0, 6.0 + 10.0 * a),
        "LowerArm.R": deg3(18.0 + 32.0 * a, 0.0, 0.0),
        "UpperArm.L": deg3(16.0 + 12.0 * a, 0.0, -6.0 - 5.0 * a),
        "LowerArm.L": deg3(18.0 + 26.0 * a, 0.0, 0.0),
        "UpperLeg.L": deg3(6.0 * a + 5.0 * pump, 0.0, 0.0),
        "UpperLeg.R": deg3(6.0 * a - 5.0 * pump, 0.0, 0.0),
        "LowerLeg.L": deg3(10.0 * a + 3.0 * pump, 0.0, 0.0),
        "LowerLeg.R": deg3(12.0 * a - 3.0 * pump, 0.0, 0.0),
        "Foot.L": deg3(-6.0 * a + 4.0 * pump, 0.0, 0.0),
        "Foot.R": deg3(6.0 * a - 4.0 * pump, 0.0, 0.0),
    }


# name: (loop, frame_count, pose_fn)
CLIP_SPECS = {
    "Idle_Gun": (True, 72, idle_gun),
    "Walk_Gun": (True, 32, lambda t: gait(t, stride=26, lift=36, lean=5, twist=7, bob=0.9,
                                          arm_base=14, arm_swing=7, arm_bend=20, gun=True)),
    "Run_Gun": (True, 20, lambda t: gait(t, stride=40, lift=54, lean=8, twist=7, bob=1.3,
                                         arm_base=12, arm_swing=11, arm_bend=24, gun=True)),
    "Idle": (True, 60, idle),
    "Run": (True, 20, lambda t: gait(t, stride=40, lift=54, lean=9, twist=7, bob=1.5,
                                     arm_base=0, arm_swing=26, arm_bend=10)),
    "Dash": (True, 14, dash),
    "HitReact": (False, 12, hit_react),
    "Death": (False, 36, death),
    "Victory": (False, 48, victory),
}


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--hero", choices=HEROES, default="rook")
    args = parser.parse_args(sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else [])
    blend = ROOT / f"art_sources/characters_v2/survivor_{args.hero}.blend"
    bpy.ops.wm.open_mainfile(filepath=str(blend))
    bpy.context.scene.render.fps = FPS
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
    for name, (loop, frames, pose_fn) in CLIP_SPECS.items():
        action = bpy.data.actions.new(name)
        action.use_fake_user = True
        rig.animation_data.action = action
        last = frames + 1 if loop else frames
        for frame in range(1, last + 1):
            t = (frame - 1) / float(frames)
            poses = pose_fn(t % 1.0)
            bpy.context.scene.frame_set(frame)
            for bone in rig.pose.bones:
                bone.rotation_euler = (0.0, 0.0, 0.0)
                bone.location = (0.0, 0.0, 0.0)
            for bone_name in GAME_BONES:
                pb = rig.pose.bones.get(bone_name)
                if pb is None:
                    continue
                pb.rotation_mode = "XYZ"
                pb.rotation_euler = poses.get(bone_name, (0.0, 0.0, 0.0))
                pb.keyframe_insert(data_path="rotation_euler", frame=frame)
        for fcurve in action.fcurves:
            for key in fcurve.keyframe_points:
                key.interpolation = "LINEAR"
        track = rig.animation_data.nla_tracks.new()
        track.name = name
        strip = track.strips.new(name, 1, action)
        strip.name = name
        strip.action_frame_start = 1.0
        strip.action_frame_end = float(last)
        built.append(name)
    rig.animation_data.action = None
    bpy.ops.wm.save_as_mainfile(filepath=str(blend))
    print(f"V2_NATIVE_ANIMATIONS_OK hero={args.hero} clips={len(built)} names={','.join(built)}")
    if set(built) != set(CLIP_SPECS):
        raise SystemExit("CLIP_SET_MISMATCH")


if __name__ == "__main__":
    main()
