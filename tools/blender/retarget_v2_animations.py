#!/usr/bin/env python3
"""Copy the Quaternius zombie-apocalypse actions onto the MPFB2 survivor rig.

Run:
  LD_LIBRARY_PATH=/opt/data/tools/blender/libs/usr/lib/x86_64-linux-gnu:/opt/data/tools/blender \
    /opt/data/tools/blender/blender -b --factory-startup -P tools/blender/retarget_v2_animations.py
"""
from __future__ import annotations
from pathlib import Path
import bpy

ROOT = Path(__file__).resolve().parents[2]
BLEND = ROOT / "art_sources/characters_v2/survivor_rook.blend"
SRC = ROOT / "godot/assets/third_party/quaternius/zombie_apocalypse/player_matt.gltf"


def main() -> None:
    bpy.ops.wm.open_mainfile(filepath=str(BLEND))
    rig = next((o for o in bpy.data.objects if o.type == "ARMATURE"), None)
    if rig is None:
        raise SystemExit("NO_V2_ARMATURE")
    before_objects = set(bpy.data.objects.keys())
    before_actions = set(bpy.data.actions.keys())
    bpy.ops.import_scene.gltf(filepath=str(SRC))
    imported = [o for o in bpy.data.objects if o.name not in before_objects]
    source_actions = [a for a in bpy.data.actions if a.name not in before_actions]
    if not source_actions:
        raise SystemExit("NO_SOURCE_ACTIONS")
    if rig.animation_data is None:
        rig.animation_data_create()
    bone_names = {b.name for b in rig.data.bones}
    bone_map = {
        "Abdomen": "spine_02",
        "Neck": "neck_01",
        "Shoulder.L": "clavicle_l",
        "Shoulder.R": "clavicle_r",
    }
    copied = []
    for action in source_actions:
        original_name = action.name
        clip = action.copy()
        for fc in list(clip.fcurves):
            path = fc.data_path
            if not path.startswith('pose.bones["'):
                continue
            bone = path.split('"')[1]
            if bone in bone_names:
                continue
            mapped = bone_map.get(bone)
            if mapped is not None and mapped in bone_names:
                fc.data_path = path.replace('"' + bone + '"', '"' + mapped + '"', 1)
            else:
                clip.fcurves.remove(fc)
        if len(clip.fcurves) == 0:
            bpy.data.actions.remove(clip)
            continue
        clip.use_fake_user = True
        # Remove the imported duplicate action so the copy can reclaim the
        # original clip name (otherwise glTF exports Idle_Gun.001 etc.).
        bpy.data.actions.remove(action)
        clip.name = original_name
        track = rig.animation_data.nla_tracks.new()
        track.name = original_name
        strip = track.strips.new(original_name, 0, clip)
        strip.name = original_name
        copied.append(original_name)
    # Remove imported source objects so only the v2 survivor is exported.
    for obj in imported:
        bpy.data.objects.remove(obj, do_unlink=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND))
    print(f"V2_ANIMATIONS_OK actions={len(copied)} names={','.join(sorted(copied))}")


if __name__ == "__main__":
    main()
