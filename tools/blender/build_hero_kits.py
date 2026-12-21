#!/usr/bin/env python3
"""Build Deadline: Zero hero hard-surface kits (4 GLB).

Run with Blender 4.5:
  blender -b --factory-startup -P tools/blender/build_hero_kits.py

Both material finishes (M_Kit_Metal, M_Kit_Glow) are shared across the four
kits. Geometry is authored in kit space: back mounts sit toward +Z (Godot) so
the GLB can be dropped at the TacticalRig origin in place of the old primitive
kit. Hook nodes: HeroKitRoot (metal mesh) and Glow (emissive mesh).
"""
from __future__ import annotations
import math
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import bpy  # noqa: E402
import bmesh  # noqa: E402
from mathutils import Matrix  # noqa: E402
import dz_hard_surface as hs  # noqa: E402

OUT = Path(__file__).resolve().parents[2] / "godot/assets/generated/heroes"


def B(p):
    """Godot (x right, y up, z back) -> Blender (x, -z, y)."""
    return (p[0], -p[2], p[1])


def gbox(name, size, loc, mat, bevel=0.015, rot=(0, 0, 0)):
    r = [math.radians(v) for v in rot]
    return hs.box(name, (size[0], size[2], size[1]), B(loc), mat=mat,
                  bevel=bevel, rot=(r[0], -r[2], r[1]))


def gcyl(name, r, depth, loc, mat, axis="y", vertices=12, bevel=0.01, r_top=None):
    rot_g = {"y": (0.0, 0.0, 0.0), "x": (0.0, 0.0, math.pi / 2),
             "z": (math.pi / 2, 0.0, 0.0)}[axis]
    return hs.cylinder(name, r, depth, B(loc), (rot_g[0], -rot_g[2], rot_g[1]),
                       mat, vertices=vertices, bevel=bevel, radius_top=r_top)


def gbolt(parts, name, loc, mat, r=0.014, depth=0.02, axis="z"):
    parts.append(gcyl(name, r, depth, loc, mat, axis=axis, vertices=6, bevel=0.0))


def glathe(name, profile, loc, mat, segments=14, bevel=0.008):
    return hs.lathe(name, profile, B(loc), mat=mat, segments=segments, bevel=bevel)


def gpipe(name, points, radius, mat, resolution=2):
    return hs.pipe(name, [B(p) for p in points], radius, mat, resolution=resolution)


def gplate(name, pts, thick, loc, mat, bevel=0.01, rot=(0, 0, 0)):
    """Extruded convex polygon. pts are local Godot (x, y); thickness along z."""
    n = len(pts)
    half = thick * 0.5
    verts = [(x, half, y) for x, y in pts] + [(x, -half, y) for x, y in pts]
    faces = []
    faces.append(tuple(range(n)))
    faces.append(tuple(range(2 * n - 1, n - 1, -1)))
    for i in range(n):
        j = (i + 1) % n
        faces.append((i, n + i, n + j, j))
    mesh = bpy.data.meshes.new(name + "_Mesh")
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    bm = bmesh.new()
    bm.from_mesh(mesh)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.location = B(loc)
    r = [math.radians(v) for v in rot]
    obj.rotation_euler = (r[0], -r[2], r[1])
    if mat:
        obj.data.materials.append(mat)
    hs._finish(obj, bevel)
    return obj


def gblade(name, pts, thick, loc, mat, bevel=0.008, rot=(0, 0, 0)):
    """Convex polygon in local Godot X-Z plane, thickness along local Y."""
    n = len(pts)
    half = thick * 0.5
    verts = [(x, -z, half) for x, z in pts] + [(x, -z, -half) for x, z in pts]
    faces = [tuple(range(n)), tuple(range(2 * n - 1, n - 1, -1))]
    for i in range(n):
        j = (i + 1) % n
        faces.append((i, n + i, n + j, j))
    mesh = bpy.data.meshes.new(name + "_Mesh")
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    bm = bmesh.new()
    bm.from_mesh(mesh)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.location = B(loc)
    r = [math.radians(v) for v in rot]
    obj.rotation_euler = (r[0], -r[2], r[1])
    if mat:
        obj.data.materials.append(mat)
    hs._finish(obj, bevel)
    return obj


def finalize(parts, name):
    return hs.join_objects(parts, name)


def kit_materials():
    metal = hs.material("M_Kit_Metal", (0.20, 0.25, 0.30), 0.72, 0.36)
    glow = hs.material("M_Kit_Glow", (0.20, 0.80, 0.95), 0.0, 0.32,
                       (0.18, 0.82, 1.0), 2.1)
    return metal, glow



def strip_uvs(objects):
    """Materials are untextured; drop UV layers so export stays byte-deterministic."""
    for obj in objects:
        if getattr(obj, "type", None) == "MESH" and obj.data is not None:
            while obj.data.uv_layers:
                obj.data.uv_layers.remove(obj.data.uv_layers[0])


def export_kit(asset_id, file_name, metal_parts, glow_parts):
    metal_obj = finalize(metal_parts, "HeroKitRoot")
    glow_obj = finalize(glow_parts, "Glow")
    strip_uvs([metal_obj, glow_obj])
    tris = hs.tri_budget([metal_obj, glow_obj])
    assert 1200 <= tris <= 3500, f"{asset_id} triangles {tris} out of budget"
    hs.export_glb(OUT / file_name, [metal_obj, glow_obj], asset_id, "hero_kit")
    return tris


def build_rook():
    hs.reset_scene()
    metal, glow = kit_materials()
    m, g = [], []

    # --- bolted shoulder base + articulated comms mast (three segments) ---
    m.append(gbox("RookBase", (0.17, 0.060, 0.17), (-0.285, 1.125, 0.200), metal, 0.018))
    m.append(gbox("RookBasePlate", (0.23, 0.028, 0.22), (-0.285, 1.092, 0.200), metal, 0.010))
    for sx, sz in ((-1, -1), (-1, 1), (1, -1), (1, 1)):
        gbolt(m, f"RookBaseBolt_{sx}_{sz}", (-0.285 + sx * 0.070, 1.160, 0.200 + sz * 0.070), metal)
    m.append(gcyl("RookSwivel", 0.054, 0.050, (-0.285, 1.180, 0.200), metal, vertices=14))
    m.append(gbox("RookMastSeg1", (0.048, 0.175, 0.052), (-0.288, 1.285, 0.200), metal, 0.012))
    m.append(gcyl("RookHinge1", 0.036, 0.086, (-0.292, 1.386, 0.200), metal, axis="x", vertices=12))
    m.append(gbox("RookMastSeg2", (0.042, 0.130, 0.046), (-0.302, 1.462, 0.205), metal, 0.010, rot=(0, 0, -8)))
    m.append(gcyl("RookHinge2", 0.030, 0.072, (-0.317, 1.536, 0.205), metal, axis="x", vertices=6, bevel=0.0))
    m.append(gbox("RookMastSeg3", (0.032, 0.110, 0.036), (-0.330, 1.602, 0.208), metal, 0.008, rot=(0, 0, -6)))
    m.append(gcyl("RookWhipCoil", 0.022, 0.038, (-0.342, 1.666, 0.210), metal, vertices=12))
    m.append(gcyl("RookWhip", 0.008, 0.250, (-0.356, 1.808, 0.212), metal, vertices=8, bevel=0.0,
                  r_top=0.004))
    m.append(gcyl("RookWhipCollar", 0.014, 0.020, (-0.349, 1.690, 0.210), metal, vertices=6, bevel=0.0))
    g.append(gcyl("RookWhipTip", 0.016, 0.034, (-0.366, 1.940, 0.212), glow, vertices=12, bevel=0.008))
    # mast side ribs and gusset
    m.append(gbox("RookSeg1Rib", (0.062, 0.026, 0.060), (-0.288, 1.245, 0.200), metal, 0.006))
    m.append(gbox("RookMastGusset", (0.10, 0.030, 0.050), (-0.235, 1.170, 0.200), metal, 0.008, rot=(0, 0, 24)))

    # --- sensor pod with hooded lens ---
    m.append(gbox("RookPod", (0.160, 0.092, 0.104), (-0.125, 1.285, 0.250), metal, 0.020, rot=(0, 0, -4)))
    m.append(gbox("RookPodHood", (0.176, 0.024, 0.060), (-0.122, 1.338, 0.278), metal, 0.008, rot=(0, 0, -4)))
    m.append(gcyl("RookLensHousing", 0.046, 0.044, (-0.125, 1.280, 0.308), metal, axis="z", vertices=14))
    m.append(gcyl("RookLensBezel", 0.052, 0.016, (-0.125, 1.280, 0.334), metal, axis="z", vertices=14, bevel=0.005))
    g.append(gcyl("RookLens", 0.032, 0.020, (-0.125, 1.280, 0.346), glow, axis="z", vertices=14, bevel=0.006))
    for i in range(2):
        m.append(gbox(f"RookPodVent_{i}", (0.014, 0.026, 0.066), (-0.175 + i * 0.050, 1.334, 0.258), metal, 0.004))
    m.append(gbox("RookPodBracket", (0.125, 0.040, 0.046), (-0.222, 1.252, 0.228), metal, 0.008, rot=(0, 0, 12)))
    m.append(gcyl("RookPodClamp", 0.040, 0.030, (-0.288, 1.252, 0.208), metal, vertices=6, bevel=0.0))
    g.append(gbox("RookPodStatus", (0.052, 0.014, 0.014), (-0.125, 1.232, 0.300), glow, 0.004))

    # --- telemetry box with cooling fins ---
    m.append(gbox("RookTelemetry", (0.170, 0.135, 0.088), (-0.100, 1.182, 0.250), metal, 0.016))
    for i in range(4):
        m.append(gbox(f"RookFin_{i}", (0.016, 0.038, 0.072), (-0.158 + i * 0.038, 1.270, 0.250), metal, 0.004))
    g.append(gbox("RookTelemetryStrip", (0.014, 0.092, 0.050), (-0.192, 1.182, 0.250), glow, 0.004))
    g.append(gbox("RookTelemetryLED", (0.104, 0.018, 0.012), (-0.100, 1.222, 0.298), glow, 0.004))
    for sx in (-1, 1):
        gbolt(m, f"RookTlmBolt_{sx}", (-0.100 + sx * 0.068, 1.135, 0.296), metal, r=0.011, depth=0.016)

    # --- dorsal backplate, straps and cable ---
    m.append(gbox("RookBackplate", (0.300, 0.330, 0.040), (0.0, 1.150, 0.196), metal, 0.018))
    for sx in (-1, 1):
        m.append(gbox(f"RookRib_{sx}", (0.026, 0.280, 0.030), (sx * 0.075, 1.150, 0.220), metal, 0.006))
        m.append(gbox(f"RookShoulderStrap_{sx}", (0.055, 0.190, 0.046), (sx * 0.125, 1.315, 0.200), metal, 0.010,
                      rot=(0, 0, sx * 9)))
    for yy in (1.275, 1.150, 1.025):
        for sx in (-1, 1):
            gbolt(m, f"RookBackBolt_{yy}_{sx}", (sx * 0.130, yy, 0.219), metal, r=0.012, depth=0.016)
    m.append(gbox("RookWaistClamp", (0.250, 0.055, 0.055), (0.0, 0.975, 0.200), metal, 0.012))
    m.append(gbox("RookCableSocket", (0.060, 0.070, 0.040), (-0.035, 1.060, 0.226), metal, 0.008))
    m.append(gpipe("RookCable", [(-0.255, 1.105, 0.230), (-0.185, 1.010, 0.262),
                                 (-0.040, 1.045, 0.228)], 0.017, metal))

    tris = export_kit("dz_hero_kit_rook", "dz_hero_kit_rook.glb", m, g)
    print(f"HERO rook tris={tris}")


def build_vesper():
    hs.reset_scene()
    metal, glow = kit_materials()
    m, g = [], []

    # --- asymmetric stabilizer fin (left) with beveled profile, rib, actuator ---
    fin_pts = [(-0.130, 1.145), (-0.335, 1.170), (-0.560, 1.545), (-0.470, 1.630), (-0.245, 1.330)]
    m.append(gplate("VesperFin", fin_pts, 0.050, (0.0, 0.0, 0.252), metal, bevel=0.010))
    m.append(gbox("VesperFinRib", (0.050, 0.390, 0.072), (-0.345, 1.375, 0.252), metal, 0.010, rot=(0, 0, -21)))
    m.append(gbox("VesperFinSpar", (0.030, 0.250, 0.060), (-0.205, 1.255, 0.250), metal, 0.008, rot=(0, 0, -21)))
    g.append(gbox("VesperFinTip", (0.034, 0.165, 0.056), (-0.492, 1.560, 0.252), glow, 0.008, rot=(0, 0, -21)))
    m.append(gbox("VesperFinRoot", (0.105, 0.068, 0.080), (-0.170, 1.160, 0.248), metal, 0.012, rot=(0, 0, -6)))
    # fin actuator + piston rod
    m.append(gcyl("VesperActuator", 0.028, 0.150, (-0.205, 1.225, 0.278), metal, vertices=12))
    m.append(gcyl("VesperPiston", 0.013, 0.100, (-0.242, 1.335, 0.278), metal, vertices=8, bevel=0.0))
    m.append(gbox("VesperActuatorFoot", (0.070, 0.040, 0.062), (-0.205, 1.148, 0.278), metal, 0.008))
    m.append(gcyl("VesperActuatorPivot", 0.030, 0.076, (-0.250, 1.395, 0.264), metal, axis="x", vertices=10))

    # --- yoke, swivel gimbal and spine plate ---
    m.append(gbox("VesperYoke", (0.330, 0.058, 0.076), (0.0, 1.150, 0.232), metal, 0.014))
    m.append(gbox("VesperSpine", (0.170, 0.270, 0.050), (0.0, 1.150, 0.198), metal, 0.016))
    m.append(gcyl("VesperGimbal", 0.052, 0.050, (-0.060, 1.160, 0.272), metal, axis="z", vertices=12))
    g.append(gcyl("VesperGimbalGlow", 0.024, 0.018, (-0.060, 1.160, 0.302), glow, axis="z", vertices=10, bevel=0.005))
    for i in range(2):
        m.append(gbox(f"VesperSpineRib_{i}", (0.112, 0.026, 0.056), (0.0, 1.070 + i * 0.140, 0.238), metal, 0.006))
    for sx in (-1, 1):
        for yy in (1.055, 1.245):
            gbolt(m, f"VesperYokeBolt_{sx}_{yy}", (sx * 0.140, yy, 0.230), metal, r=0.011, depth=0.016)
    m.append(gbox("VesperWaistClamp", (0.220, 0.050, 0.052), (0.0, 0.995, 0.198), metal, 0.010))

    # --- side sensor pod with lens ---
    m.append(gbox("VesperSensor", (0.150, 0.100, 0.092), (0.190, 1.205, 0.248), metal, 0.018, rot=(0, 0, 5)))
    m.append(gbox("VesperSensorHood", (0.164, 0.022, 0.056), (0.190, 1.262, 0.272), metal, 0.007, rot=(0, 0, 5)))
    m.append(gcyl("VesperSensorRing", 0.044, 0.038, (0.192, 1.205, 0.300), metal, axis="z", vertices=12))
    m.append(gcyl("VesperSensorBezel", 0.050, 0.014, (0.192, 1.205, 0.324), metal, axis="z", vertices=12, bevel=0.004))
    g.append(gcyl("VesperSensorLens", 0.030, 0.018, (0.192, 1.205, 0.336), glow, axis="z", vertices=12, bevel=0.006))
    m.append(gbox("VesperSensorArm", (0.115, 0.040, 0.052), (0.095, 1.180, 0.240), metal, 0.009, rot=(0, 0, 8)))
    m.append(gbox("VesperSensorFin", (0.014, 0.030, 0.060), (0.160, 1.255, 0.252), metal, 0.004))
    gbolt(m, "VesperSensorBoltA", (0.246, 1.238, 0.296), metal, r=0.010, depth=0.014)
    gbolt(m, "VesperSensorBoltB", (0.246, 1.172, 0.296), metal, r=0.010, depth=0.014)

    # --- small reservoir with straps, valve and hose ---
    m.append(glathe("VesperReservoir", [(0.026, 0.0), (0.046, 0.018), (0.054, 0.050),
                                        (0.054, 0.135), (0.046, 0.168), (0.026, 0.186)],
                    (0.100, 0.940, 0.268), metal, segments=12, bevel=0.006))
    for yy in (0.985, 1.075):
        m.append(gcyl(f"VesperReservoirStrap_{yy}", 0.059, 0.024, (0.100, yy, 0.268), metal, vertices=12, bevel=0.006))
    g.append(gcyl("VesperReservoirBand", 0.056, 0.016, (0.100, 1.030, 0.268), glow, vertices=12, bevel=0.004))
    m.append(gcyl("VesperReservoirValve", 0.022, 0.038, (0.100, 1.146, 0.268), metal, vertices=6, bevel=0.0))
    m.append(gpipe("VesperHose", [(0.100, 1.160, 0.268), (0.060, 1.190, 0.268),
                                  (0.030, 1.150, 0.240)], 0.013, metal))
    # right-side counterweight vent block
    m.append(gbox("VesperVentBlock", (0.085, 0.070, 0.060), (0.205, 1.065, 0.222), metal, 0.012, rot=(0, 0, -6)))
    g.append(gbox("VesperVentSlit", (0.050, 0.014, 0.014), (0.205, 1.070, 0.254), glow, 0.004))

    tris = export_kit("dz_hero_kit_vesper", "dz_hero_kit_vesper.glb", m, g)
    print(f"HERO vesper tris={tris}")


def build_anvil():
    hs.reset_scene()
    metal, glow = kit_materials()
    m, g = [], []

    # --- steel yoke with handle bar ---
    m.append(gbox("AnvilYoke", (0.490, 0.078, 0.112), (0.0, 1.150, 0.250), metal, 0.020))
    m.append(gcyl("AnvilHandle", 0.023, 0.235, (0.0, 1.244, 0.250), metal, axis="x", vertices=12))
    for sx in (-1, 1):
        m.append(gbox(f"AnvilHandleRiser_{sx}", (0.042, 0.058, 0.050), (sx * 0.090, 1.218, 0.250), metal, 0.008))
    for sx in (-1, 1):
        gbolt(m, f"AnvilYokeBolt_{sx}", (sx * 0.155, 1.150, 0.308), metal, r=0.013, depth=0.018)

    # --- twin pressurized tanks: domed lathe bodies, collars, stripes, valves ---
    for sx in (-1, 1):
        tx = sx * 0.235
        m.append(glathe(f"AnvilTank_{sx}", [(0.045, 0.0), (0.086, 0.024), (0.096, 0.060),
                                            (0.096, 0.292), (0.088, 0.326), (0.046, 0.356), (0.030, 0.364)],
                        (tx, 0.800, 0.280), metal, segments=12, bevel=0.007))
        for i, yy in enumerate((0.890, 1.065)):
            m.append(gcyl(f"AnvilTankCollar_{sx}_{i}", 0.103, 0.032, (tx, yy, 0.280), metal,
                          vertices=12, bevel=0.007))
        g.append(gcyl(f"AnvilTankStripe_{sx}", 0.0985, 0.015, (tx, 1.005, 0.280), glow,
                      vertices=12, bevel=0.004))
        m.append(gcyl(f"AnvilTankNeck_{sx}", 0.042, 0.034, (tx, 1.176, 0.280), metal, vertices=6, bevel=0.0))
        m.append(gcyl(f"AnvilTankValve_{sx}", 0.027, 0.062, (tx, 1.214, 0.280), metal, vertices=6, bevel=0.0))
        m.append(gcyl(f"AnvilTankWheel_{sx}", 0.050, 0.018, (tx, 1.252, 0.280), metal, vertices=12, bevel=0.005))
        m.append(gbox(f"AnvilTankClamp_{sx}", (0.070, 0.050, 0.082), (tx, 1.142, 0.240), metal, 0.010))
        m.append(gpipe(f"AnvilBraidedHose_{sx}", [(tx, 1.045, 0.358), (sx * 0.150, 0.900, 0.330),
                                                  (0.0, 0.915, 0.250)], 0.019, metal))

    # --- center pressure gauge and manifold ---
    m.append(gbox("AnvilManifold", (0.120, 0.110, 0.050), (0.0, 1.115, 0.305), metal, 0.010))
    m.append(gcyl("AnvilGaugeBody", 0.058, 0.040, (0.0, 1.115, 0.345), metal, axis="z", vertices=12))
    m.append(gcyl("AnvilGaugeBezel", 0.064, 0.018, (0.0, 1.115, 0.368), metal, axis="z", vertices=12, bevel=0.005))
    g.append(gcyl("AnvilGaugeFace", 0.046, 0.014, (0.0, 1.115, 0.382), glow, axis="z", vertices=12, bevel=0.004))
    m.append(gbox("AnvilGaugeNeedle", (0.010, 0.058, 0.008), (0.0, 1.115, 0.394), metal, 0.002, rot=(0, 0, 28)))

    # --- dorsal harness frame + waist clamp ---
    m.append(gbox("AnvilBackframe", (0.270, 0.360, 0.042), (0.0, 1.020, 0.196), metal, 0.018))
    for sx in (-1, 1):
        for yy in (1.160, 0.880):
            gbolt(m, f"AnvilFrameBolt_{sx}_{yy}", (sx * 0.105, yy, 0.220), metal, r=0.012, depth=0.016)

    tris = export_kit("dz_hero_kit_anvil", "dz_hero_kit_anvil.glb", m, g)
    print(f"HERO anvil tris={tris}")


def build_wraith():
    hs.reset_scene()
    metal, glow = kit_materials()
    m, g = [], []

    # --- crossed back frame and mounts ---
    m.append(gbox("WraithBackplate", (0.260, 0.300, 0.055), (0.0, 1.120, 0.198), metal, 0.018))
    for sx in (-1, 1):
        m.append(gbox(f"WraithCrossStrap_{sx}", (0.050, 0.350, 0.036), (0.0, 1.120, 0.236), metal, 0.010,
                      rot=(0, 0, sx * 32)))
        m.append(gbox(f"WraithMount_{sx}", (0.105, 0.090, 0.095), (sx * 0.165, 1.090, 0.212), metal, 0.016))
        m.append(gbox(f"WraithMountBracket_{sx}", (0.135, 0.075, 0.050), (sx * 0.135, 1.135, 0.208), metal, 0.010))
    m.append(gcyl("WraithMountHub", 0.040, 0.060, (0.0, 1.120, 0.238), metal, axis="z", vertices=12))
    for sx in (-1, 1):
        for yy in (1.235, 1.005):
            gbolt(m, f"WraithBackBolt_{sx}_{yy}", (sx * 0.098, yy, 0.222), metal, r=0.011, depth=0.015)

    # --- V-shaped plasma blade sheaths, serrated edges, emitters ---
    rad = math.radians(30.0)
    for sx in (-1, 1):
        ang = -sx * 30.0
        cx, cy, cz = sx * 0.262, 1.332, 0.248
        axis = (sx * math.sin(rad), math.cos(rad))       # center -> outward tip
        perp = (-sx * math.cos(rad), math.sin(rad))      # center -> inner edge
        # sheath body
        m.append(gbox(f"WraithSheath_{sx}", (0.062, 0.560, 0.070), (cx, cy, cz), metal, 0.014, rot=(0, 0, ang)))
        # spine rail
        m.append(gbox(f"WraithRail_{sx}", (0.076, 0.360, 0.038), (cx + sx * 0.012, cy, cz + 0.036), metal, 0.010,
                      rot=(0, 0, ang)))
        # blade-base guard
        m.append(gbox(f"WraithGuard_{sx}", (0.170, 0.050, 0.080), (sx * 0.118, 1.082, 0.250), metal, 0.012,
                      rot=(0, 0, ang)))
        # glowing energy channel on the inner face
        g.append(gbox(f"WraithChannel_{sx}", (0.020, 0.420, 0.022),
                      (cx + perp[0] * 0.034, cy + perp[1] * 0.034, cz + 0.038), glow, 0.006,
                      rot=(0, 0, ang)))
        # emitter tip at the outer end of the V
        m.append(gbox(f"WraithEmitter_{sx}", (0.058, 0.070, 0.078),
                      (cx + axis[0] * 0.275, cy + axis[1] * 0.275, cz), metal, 0.014, rot=(0, 0, ang)))
        g.append(gbox(f"WraithEmitterCore_{sx}", (0.036, 0.026, 0.036),
                      (cx + axis[0] * 0.322, cy + axis[1] * 0.322, cz), glow, 0.008, rot=(0, 0, ang)))
        # serrated teeth along the inner edge
        tooth = [(0.0, -0.030), (-sx * 0.058, 0.0), (0.0, 0.030)]
        for i in range(3):
            t = -0.170 + i * 0.120
            tx = cx + axis[0] * t + perp[0] * 0.030
            ty = cy + axis[1] * t + perp[1] * 0.030
            m.append(gblade(f"WraithTooth_{sx}_{i}", tooth, 0.060, (tx, ty, cz), metal, bevel=0.006,
                            rot=(0, 0, ang)))
        # blade clamp ring seated on the sheath
        m.append(gcyl(f"WraithMountRing_{sx}", 0.040, 0.034,
                      (cx + axis[0] * -0.130, cy + axis[1] * -0.130, cz - 0.008), metal,
                      axis="z", vertices=12, bevel=0.006))
        gbolt(m, f"WraithMountBolt_{sx}",
              (cx + axis[0] * -0.130, cy + axis[1] * -0.130, cz + 0.012), metal, r=0.010, depth=0.014)

    # --- crossed attachment clamps, core bridge and twisted cable ---
    m.append(gbox("WraithUpperClamp", (0.150, 0.036, 0.066), (0.0, 1.260, 0.226), metal, 0.008))
    m.append(gbox("WraithLowerClamp", (0.170, 0.036, 0.060), (0.0, 1.000, 0.226), metal, 0.008))
    m.append(gbox("WraithCoreBracket", (0.460, 0.050, 0.055), (0.0, 1.310, 0.222), metal, 0.010))
    g.append(gbox("WraithCoreGlow", (0.050, 0.100, 0.034), (0.0, 1.360, 0.248), glow, 0.008))
    m.append(gpipe("WraithCable", [(-0.200, 1.085, 0.262), (-0.100, 0.985, 0.292),
                                   (0.105, 0.990, 0.286), (0.200, 1.085, 0.258)], 0.016, metal))
    m.append(gpipe("WraithCableShort", [(-0.150, 1.060, 0.252), (0.0, 1.160, 0.280),
                                        (0.150, 1.060, 0.252)], 0.011, metal))
    m.append(gbox("WraithClampBlockA", (0.050, 0.040, 0.042), (-0.165, 1.065, 0.256), metal, 0.006))
    m.append(gbox("WraithClampBlockB", (0.050, 0.040, 0.042), (0.165, 1.065, 0.256), metal, 0.006))

    tris = export_kit("dz_hero_kit_wraith", "dz_hero_kit_wraith.glb", m, g)
    print(f"HERO wraith tris={tris}")


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    build_rook()
    build_vesper()
    build_anvil()
    build_wraith()
    print("DZ_HERO_KITS_DONE")
