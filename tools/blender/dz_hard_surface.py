#!/usr/bin/env python3
"""Shared deterministic hard-surface authoring helpers for Deadline Zero assets."""
from __future__ import annotations
import math, sys
from pathlib import Path
import bpy
from mathutils import Vector

FPS = 24

def reset_scene() -> None:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.context.scene.render.fps = FPS

def material(name: str, color, metallic=0.0, roughness=0.5,
             emission=None, emission_strength=0.0, alpha=1.0):
    mat = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Alpha"].default_value = alpha
    if emission is not None:
        if "Emission Color" in bsdf.inputs:
            bsdf.inputs["Emission Color"].default_value = (*emission, 1.0)
            bsdf.inputs["Emission Strength"].default_value = emission_strength
    return mat

def _finish(obj, bevel=0.0, segments=1, weighted=True):
    if bevel > 0.0:
        bpy.context.view_layer.objects.active = obj
        obj.select_set(True)
        mod = obj.modifiers.new("DZ_Bevel", "BEVEL")
        mod.width = bevel
        mod.segments = segments
        mod.limit_method = "ANGLE"
        mod.angle_limit = math.radians(35.0)
        mod.harden_normals = True
        bpy.ops.object.modifier_apply(modifier=mod.name)
        obj.select_set(False)
    for poly in obj.data.polygons:
        poly.use_smooth = True
    if weighted:
        bpy.ops.object.select_all(action="DESELECT")
        obj.select_set(True)
        bpy.context.view_layer.objects.active = obj
        mod = obj.modifiers.new("DZ_WeightedNormals", "WEIGHTED_NORMAL")
        mod.keep_sharp = True
        bpy.ops.object.modifier_apply(modifier=mod.name)
        obj.select_set(False)

def box(name, size, loc=(0, 0, 0), mat=None, bevel=0.02, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cube_add(location=loc, rotation=rot)
    obj = bpy.context.active_object
    obj.name = name
    obj.scale = (size[0] * 0.5, size[1] * 0.5, size[2] * 0.5)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    _finish(obj, bevel)
    if mat: obj.data.materials.append(mat)
    return obj

def cylinder(name, radius, depth, loc=(0, 0, 0), rot=(0, 0, 0), mat=None,
             vertices=24, bevel=0.012, radius_top=None):
    bpy.ops.mesh.primitive_cylinder_add(
        vertices=vertices, radius=radius, depth=depth, location=loc, rotation=rot)
    obj = bpy.context.active_object
    obj.name = name
    if radius_top is not None and abs(radius_top - radius) > 1e-5:
        top_z = max(v.co.z for v in obj.data.vertices)
        for v in obj.data.vertices:
            if abs(v.co.z - top_z) < 1e-4:
                v.co.x *= radius_top / radius
                v.co.y *= radius_top / radius
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=False)
    _finish(obj, bevel)
    if mat: obj.data.materials.append(mat)
    return obj

def lathe(name, profile, loc=(0, 0, 0), mat=None, segments=28, bevel=0.01):
    """profile = [(radius, z), ...] du bas vers le haut ; objet centré en XY."""
    verts, faces = [], []
    for r, z in profile:
        for i in range(segments):
            a = math.tau * i / segments
            verts.append((math.cos(a) * r, math.sin(a) * r, z))
    rings = len(profile)
    for j in range(rings - 1):
        for i in range(segments):
            a = j * segments + i
            b = j * segments + (i + 1) % segments
            c = (j + 1) * segments + (i + 1) % segments
            d = (j + 1) * segments + i
            faces.append((a, b, c, d))
    bottom = len(verts); verts.append((0, 0, profile[0][1]))
    for i in range(segments):
        faces.append((bottom, (i + 1) % segments, i))
    top = len(verts); verts.append((0, 0, profile[-1][1]))
    base = (rings - 1) * segments
    for i in range(segments):
        faces.append((top, base + i, base + (i + 1) % segments))
    mesh = bpy.data.meshes.new(name + "_Mesh")
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.location = loc
    if mat: obj.data.materials.append(mat)
    _finish(obj, bevel)
    return obj

def pipe(name, points, radius, mat, resolution=4):
    curve = bpy.data.curves.new(name + "_Curve", "CURVE")
    curve.dimensions = "3D"
    curve.bevel_depth = radius
    curve.bevel_resolution = resolution
    curve.resolution_u = 6
    spline = curve.splines.new("BEZIER")
    spline.bezier_points.add(len(points) - 1)
    for bp, p in zip(spline.bezier_points, points):
        bp.co = Vector(p)
        bp.handle_left_type = bp.handle_right_type = "AUTO"
    obj = bpy.data.objects.new(name, curve)
    bpy.context.collection.objects.link(obj)
    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    bpy.ops.object.convert(target="MESH")
    obj = bpy.context.active_object
    if mat: obj.data.materials.append(mat)
    obj.select_set(False)
    return obj

def bolt_ring(prefix, radius, z, count, mat, bolt_radius=0.028, bolt_depth=0.03, axis="Z"):
    objs = []
    for i in range(count):
        a = math.tau * i / count
        x, y = math.cos(a) * radius, math.sin(a) * radius
        if axis == "Z":
            pos, rot = (x, y, z), (0, 0, 0)
        elif axis == "X":
            pos, rot = (z, x, y), (0, math.pi / 2, 0)
        else:
            pos, rot = (x, z, y), (math.pi / 2, 0, 0)
        objs.append(cylinder(f"{prefix}_{i:02d}", bolt_radius, bolt_depth,
                             pos, rot, mat, vertices=6, bevel=0.003))
    return objs

def join_objects(objs, name):
    objs = [o for o in objs if o is not None]
    bpy.ops.object.select_all(action="DESELECT")
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    if len(objs) > 1:
        bpy.ops.object.join()
    joined = bpy.context.active_object
    joined.name = name
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    return joined

def tri_budget(objects) -> int:
    total = 0
    for o in objects:
        if o.type == "MESH":
            o.data.calc_loop_triangles()
            total += len(o.data.loop_triangles)
    return total

def export_glb(path: Path, objects, asset_id: str, role: str):
    path = Path(path)
    path.parent.mkdir(parents=True, exist_ok=True)
    root = bpy.data.objects.new(asset_id, None)
    bpy.context.collection.objects.link(root)
    for o in objects:
        if o is None: continue
        o.parent = root
        o["dz_asset_id"] = asset_id
        o["dz_asset_role"] = role
        o["dz_project_owned"] = True
    bpy.ops.object.select_all(action="DESELECT")
    root.select_set(True)
    for o in objects:
        if o is not None: o.select_set(True)
    bpy.context.view_layer.objects.active = root
    bpy.ops.export_scene.gltf(
        filepath=str(path.resolve()), export_format="GLB", use_selection=True,
        export_apply=True, export_animations=False, export_extras=True,
        export_yup=True)
    tris = tri_budget(objects)
    print(f"DZ_EXPORTED {path.name} triangles={tris} objects={len([o for o in objects if o is not None])} role={role}")

if __name__ == "__main__":
    print("dz_hard_surface library OK")
