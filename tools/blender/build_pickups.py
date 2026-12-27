#!/usr/bin/env python3
"""Deterministic authored pickup models for Deadline: Zero (v4 visual pass).

Exports three GLBs into godot/assets/generated/pickups/:
  dz_xp_orb.glb      nodes: XpCore, XpHalo
  dz_medkit.glb      nodes: MedkitBody, MedkitGlow
  dz_field_cache.glb nodes: CacheBody, CacheGlow
Runtime (Unity) overrides materials per node and drives scale/pulse itself.
"""
from __future__ import annotations

from pathlib import Path

import bpy

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "godot/assets/generated/pickups"


def reset_scene() -> None:
    bpy.ops.wm.read_factory_settings(use_empty=True)


def make_material(name: str, color, emission: float = 0.0):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf is not None:
        bsdf.inputs["Base Color"].default_value = (color[0], color[1], color[2], 1.0)
        if "Metallic" in bsdf.inputs:
            bsdf.inputs["Metallic"].default_value = 0.55
        if "Roughness" in bsdf.inputs:
            bsdf.inputs["Roughness"].default_value = 0.45
        if emission > 0.0:
            if "Emission Color" in bsdf.inputs:
                bsdf.inputs["Emission Color"].default_value = (color[0], color[1], color[2], 1.0)
            if "Emission Strength" in bsdf.inputs:
                bsdf.inputs["Emission Strength"].default_value = emission
    return mat


def _finish(obj, name: str, material):
    obj.name = name
    obj.data.materials.append(material)
    return obj


def cube(name, loc, scale, material, bevel=0.0, rot=(0.0, 0.0, 0.0)):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=loc, rotation=rot)
    obj = bpy.context.active_object
    obj.scale = scale
    if bevel > 0.0:
        bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
        mod = obj.modifiers.new("Bevel", "BEVEL")
        mod.width = bevel
        mod.segments = 1
        bpy.context.view_layer.objects.active = obj
        bpy.ops.object.modifier_apply(modifier=mod.name)
    return _finish(obj, name, material)


def cyl(name, loc, radius, depth, material, vertices=10, rot=(0.0, 0.0, 0.0)):
    bpy.ops.mesh.primitive_cylinder_add(
        vertices=vertices, radius=radius, depth=depth, location=loc, rotation=rot
    )
    return _finish(bpy.context.active_object, name, material)


def ico(name, loc, radius, material, subdivisions=2, scale=(1.0, 1.0, 1.0)):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=subdivisions, radius=radius, location=loc)
    obj = bpy.context.active_object
    obj.scale = scale
    return _finish(obj, name, material)


def torus(name, loc, major, minor, material, major_seg=24, minor_seg=4, rot=(0.0, 0.0, 0.0)):
    bpy.ops.mesh.primitive_torus_add(
        major_radius=major,
        minor_radius=minor,
        major_segments=major_seg,
        minor_segments=minor_seg,
        location=loc,
        rotation=rot,
    )
    return _finish(bpy.context.active_object, name, material)


def join(name: str, objects: list):
    bpy.ops.object.select_all(action="DESELECT")
    for obj in objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = objects[0]
    bpy.ops.object.join()
    obj = bpy.context.active_object
    obj.name = name
    obj.data.name = name
    return obj


def export(name: str, objects: list):
    OUT.mkdir(parents=True, exist_ok=True)
    bpy.ops.object.select_all(action="DESELECT")
    for obj in objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = objects[0]
    path = OUT / f"{name}.glb"
    bpy.ops.export_scene.gltf(
        filepath=str(path),
        export_format="GLB",
        use_selection=True,
        export_apply=True,
        export_animations=False,
        export_yup=True,
    )
    tris = 0
    for obj in objects:
        tris += sum(max(0, len(poly.vertices) - 2) for poly in obj.data.polygons)
    print(f"PICKUP_EXPORTED {name} tris={tris} nodes={','.join(o.name for o in objects)}")


def build_xp_orb():
    reset_scene()
    shell = make_material("M_Pickup_Shell", (0.16, 0.38, 0.34), 0.0)
    core_mat = make_material("M_Pickup_Core", (0.20, 0.95, 0.75), 2.2)
    glow = make_material("M_Pickup_Glow", (0.45, 1.0, 0.85), 3.0)

    core_parts = [
        ico("CoreCrystal", (0.0, 0.0, 0.0), 0.115, core_mat, subdivisions=3, scale=(0.82, 0.82, 1.20)),
        cyl("CoreTipTop", (0.0, 0.0, 0.155), 0.038, 0.09, core_mat, vertices=4, rot=(0.0, 0.0, 0.785)),
        cyl("CoreTipBottom", (0.0, 0.0, -0.155), 0.038, 0.09, core_mat, vertices=4, rot=(0.0, 0.0, 0.785)),
        cube("CoreProngA", (0.105, 0.0, 0.02), (0.03, 0.03, 0.14), shell),
        cube("CoreProngB", (-0.052, 0.091, 0.02), (0.03, 0.03, 0.14), shell),
        cube("CoreProngC", (-0.052, -0.091, 0.02), (0.03, 0.03, 0.14), shell),
    ]
    core = join("XpCore", core_parts)

    halo_parts = [
        torus("HaloRing", (0.0, 0.0, 0.0), 0.205, 0.020, glow, major_seg=24, minor_seg=4),
        cube("HaloTickA", (0.248, 0.0, 0.0), (0.036, 0.036, 0.036), shell),
        cube("HaloTickB", (-0.124, 0.215, 0.0), (0.036, 0.036, 0.036), shell),
        cube("HaloTickC", (-0.124, -0.215, 0.0), (0.036, 0.036, 0.036), shell),
    ]
    halo = join("XpHalo", halo_parts)
    export("dz_xp_orb", [core, halo])


def build_medkit():
    reset_scene()
    body_mat = make_material("M_Medkit_Body", (0.10, 0.22, 0.19), 0.0)
    trim_mat = make_material("M_Medkit_Trim", (0.62, 0.90, 0.78), 0.0)
    glow = make_material("M_Medkit_Glow", (0.35, 1.0, 0.68), 3.0)

    parts = [
        cube("BodyCase", (0.0, 0.0, 0.15), (0.38, 0.24, 0.26), body_mat, 0.022),
        cube("BodyLid", (0.0, 0.0, 0.292), (0.40, 0.26, 0.05), trim_mat, 0.012),
        cube("BodyPostFL", (0.176, 0.108, 0.15), (0.045, 0.045, 0.27), trim_mat, 0.008),
        cube("BodyPostFR", (0.176, -0.108, 0.15), (0.045, 0.045, 0.27), trim_mat, 0.008),
        cube("BodyPostBL", (-0.176, 0.108, 0.15), (0.045, 0.045, 0.27), trim_mat, 0.008),
        cube("BodyPostBR", (-0.176, -0.108, 0.15), (0.045, 0.045, 0.27), trim_mat, 0.008),
        cube("BodyBand", (0.0, 0.0, 0.15), (0.392, 0.252, 0.05), trim_mat, 0.010),
        torus("BodyHandle", (0.0, 0.0, 0.405), 0.105, 0.014, trim_mat, major_seg=20, minor_seg=6, rot=(1.5708, 0.0, 0.0)),
        cyl("BodyHandleL", (0.105, 0.0, 0.352), 0.016, 0.025, trim_mat, vertices=10),
        cyl("BodyHandleR", (-0.105, 0.0, 0.352), 0.016, 0.025, trim_mat, vertices=10),
        cyl("BodyLatchL", (0.19, 0.0, 0.245), 0.022, 0.030, trim_mat, vertices=10, rot=(0.0, 1.5708, 0.0)),
        cyl("BodyLatchR", (-0.19, 0.0, 0.245), 0.022, 0.030, trim_mat, vertices=10, rot=(0.0, 1.5708, 0.0)),
    ]
    for i, (bx, by) in enumerate(((0.15, 0.09), (0.15, -0.09), (-0.15, 0.09), (-0.15, -0.09))):
        parts.append(cyl(f"BodyBolt{i}", (bx, by, 0.318), 0.011, 0.012, trim_mat, vertices=8))
    body = join("MedkitBody", parts)

    glow_parts = [
        cube("GlowCrossLong", (0.0, 0.0, 0.328), (0.21, 0.045, 0.022), glow, 0.006),
        cube("GlowCrossShort", (0.0, 0.0, 0.328), (0.045, 0.21, 0.022), glow, 0.006),
    ]
    glow_obj = join("MedkitGlow", glow_parts)
    export("dz_medkit", [body, glow_obj])


def build_field_cache():
    reset_scene()
    body_mat = make_material("M_Cache_Body", (0.34, 0.30, 0.24), 0.0)
    trim_mat = make_material("M_Cache_Trim", (0.22, 0.26, 0.28), 0.0)
    glow = make_material("M_Cache_Glow", (0.24, 0.86, 0.98), 2.8)

    parts = [
        cube("CacheCrate", (0.0, 0.0, 0.30), (0.86, 0.86, 0.56), body_mat, 0.025),
        cube("CacheLid", (0.0, 0.0, 0.60), (0.92, 0.92, 0.06), trim_mat, 0.015),
        cube("CacheFootFL", (0.36, 0.36, 0.04), (0.12, 0.12, 0.08), trim_mat, 0.010),
        cube("CacheFootFR", (0.36, -0.36, 0.04), (0.12, 0.12, 0.08), trim_mat, 0.010),
        cube("CacheFootBL", (-0.36, 0.36, 0.04), (0.12, 0.12, 0.08), trim_mat, 0.010),
        cube("CacheFootBR", (-0.36, -0.36, 0.04), (0.12, 0.12, 0.08), trim_mat, 0.010),
        cube("CachePostFL", (0.40, 0.40, 0.31), (0.07, 0.07, 0.58), trim_mat, 0.012),
        cube("CachePostFR", (0.40, -0.40, 0.31), (0.07, 0.07, 0.58), trim_mat, 0.012),
        cube("CachePostBL", (-0.40, 0.40, 0.31), (0.07, 0.07, 0.58), trim_mat, 0.012),
        cube("CachePostBR", (-0.40, -0.40, 0.31), (0.07, 0.07, 0.58), trim_mat, 0.012),
        cube("CachePanelA", (0.435, 0.0, 0.30), (0.03, 0.52, 0.36), trim_mat, 0.010),
        cube("CachePanelB", (-0.435, 0.0, 0.30), (0.03, 0.52, 0.36), trim_mat, 0.010),
        cyl("CacheMastBase", (0.0, 0.0, 0.66), 0.09, 0.08, trim_mat, vertices=12),
        cyl("CacheMast", (0.0, 0.0, 0.90), 0.035, 0.42, trim_mat, vertices=10),
        cube("CacheFinA", (0.0, 0.075, 1.04), (0.025, 0.11, 0.20), trim_mat, 0.004),
        cube("CacheFinB", (0.0, -0.075, 1.04), (0.025, 0.11, 0.20), trim_mat, 0.004),
        cube("CacheFinC", (0.075, 0.0, 1.04), (0.11, 0.025, 0.20), trim_mat, 0.004),
        cube("CacheFinD", (-0.075, 0.0, 1.04), (0.11, 0.025, 0.20), trim_mat, 0.004),
        ico("CacheBeacon", (0.0, 0.0, 1.13), 0.065, glow, subdivisions=2),
    ]
    for i, (bx, by) in enumerate(((0.34, 0.34), (0.34, -0.34), (-0.34, 0.34), (-0.34, -0.34))):
        parts.append(cyl(f"CacheBolt{i}", (bx, by, 0.645), 0.020, 0.020, trim_mat, vertices=8))
    for i, bz in enumerate((0.18, 0.42)):
        parts.append(cube(f"CacheSideBoltL{i}", (0.448, 0.18 - i * 0.36, bz + 0.12), (0.022, 0.022, 0.022), trim_mat))
    body = join("CacheBody", parts)

    glow_parts = [
        cube("GlowBandFront", (0.0, -0.452, 0.30), (0.56, 0.022, 0.075), glow, 0.006),
        cube("GlowBandBack", (0.0, 0.452, 0.30), (0.56, 0.022, 0.075), glow, 0.006),
        cube("GlowStripLeft", (0.452, 0.0, 0.30), (0.022, 0.56, 0.075), glow, 0.006),
        cube("GlowStripRight", (-0.452, 0.0, 0.30), (0.022, 0.56, 0.075), glow, 0.006),
    ]
    glow_obj = join("CacheGlow", glow_parts)
    export("dz_field_cache", [body, glow_obj])


def main():
    build_xp_orb()
    build_medkit()
    build_field_cache()
    print("DZ_PICKUPS_DONE")


if __name__ == "__main__":
    main()
