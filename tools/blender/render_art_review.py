#!/usr/bin/env python3
"""Render deterministic review stills (models + one pose per hero clip) with Eevee."""
from __future__ import annotations

import argparse
import sys
from pathlib import Path

import bpy
from mathutils import Vector

ROOT = Path(__file__).resolve().parents[2]
GEN = ROOT / "godot/assets/generated"
HERO_CLIPS = ["Idle_Gun", "Walk_Gun", "Run_Gun", "Idle", "Run", "Dash", "HitReact", "Death", "Victory"]


def parse_args():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--out", default="build/art-review")
    parser.add_argument("--only", default="")
    parser.add_argument("--engine", default="", help="BLENDER_EEVEE_NEXT | BLENDER_EEVEE | BLENDER_WORKBENCH")
    return parser.parse_args(argv)


def setup_scene(engine_override: str):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    engines = [engine_override] if engine_override else ["BLENDER_EEVEE_NEXT", "BLENDER_EEVEE", "BLENDER_WORKBENCH"]
    for engine in engines:
        try:
            scene.render.engine = engine
            break
        except TypeError:
            continue
    scene.render.resolution_x = 512
    scene.render.resolution_y = 512
    scene.render.resolution_percentage = 100
    try:
        scene.eevee.taa_render_samples = 16
    except AttributeError:
        pass
    scene.render.film_transparent = False
    scene.render.image_settings.file_format = "PNG"
    scene.world = bpy.data.worlds.new("ReviewWorld")
    scene.world.use_nodes = True
    bg = scene.world.node_tree.nodes.get("Background")
    if bg:
        bg.inputs[0].default_value = (0.03, 0.04, 0.055, 1.0)
        bg.inputs[1].default_value = 1.0
    for idx, energy in enumerate((3.5, 1.4)):
        data = bpy.data.lights.new("ReviewSun", "SUN")
        data.energy = energy
        light = bpy.data.objects.new(f"ReviewSun{idx}", data)
        bpy.context.collection.objects.link(light)
        light.rotation_euler = (0.75, 0.25, 0.65) if idx == 0 else (1.05, 0.0, -0.75)


def setup_camera(objs):
    points = [o.matrix_world @ Vector(corner) for o in objs if o.type == "MESH" for corner in o.bound_box]
    if not points:
        return
    lo = Vector((min(p.x for p in points), min(p.y for p in points), min(p.z for p in points)))
    hi = Vector((max(p.x for p in points), max(p.y for p in points), max(p.z for p in points)))
    center = (lo + hi) * 0.5
    radius = max((hi - lo).length * 0.5, 0.25)
    cam_data = bpy.data.cameras.new("ReviewCam")
    cam_data.lens = 50
    cam = bpy.data.objects.new("ReviewCam", cam_data)
    bpy.context.collection.objects.link(cam)
    direction = Vector((0.85, -1.5, 0.75)).normalized()
    cam.location = center + direction * (radius * 3.4)
    cam.rotation_euler = (center - cam.location).to_track_quat("-Z", "Y").to_euler()
    bpy.context.scene.camera = cam


def render_one(glb: Path, out_png: Path, clip: str | None, engine: str):
    setup_scene(engine)
    bpy.ops.import_scene.gltf(filepath=str(glb))
    if clip is not None:
        arm = next((o for o in bpy.data.objects if o.type == "ARMATURE"), None)
        action = bpy.data.actions.get(clip)
        if arm is not None and action is not None:
            if arm.animation_data is None:
                arm.animation_data_create()
            arm.animation_data.action = action
            start, end = action.frame_range
            bpy.context.scene.frame_set(int(round(start + (end - start) * 0.45)))
    setup_camera([o for o in bpy.data.objects if o.type == "MESH"])
    out_png.parent.mkdir(parents=True, exist_ok=True)
    bpy.context.scene.render.filepath = str(out_png)
    bpy.ops.render.render(write_still=True)
    print(f"ART_REVIEW_RENDERED {out_png.name}")


def main():
    args = parse_args()
    out_dir = ROOT / args.out
    targets = sorted(p for sub in ("actors", "weapons", "enemies", "pickups") for p in (GEN / sub).glob("*.glb"))
    if args.only:
        targets = [p for p in targets if args.only in p.name]
    for glb in targets:
        render_one(glb, out_dir / f"{glb.stem}.png", None, args.engine)
    for hero in ("rook", "vesper", "anvil", "wraith"):
        glb = GEN / "actors" / f"dz_{hero}_v2.glb"
        if not glb.exists() or (args.only and args.only != "dz_" and args.only not in hero):
            continue
        for clip in HERO_CLIPS:
            render_one(glb, out_dir / "anims" / f"{hero}_{clip}.png", clip, args.engine)
    print("ART_REVIEW_DONE")


if __name__ == "__main__":
    main()
