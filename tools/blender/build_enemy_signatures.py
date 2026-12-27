#!/usr/bin/env python3
"""Build Deadline: Zero enemy archetype signatures and boss frame/sigils.

Run with Blender 4.5:
  blender -b --factory-startup -P tools/blender/build_enemy_signatures.py

Hook nodes keep the gameplay node names (RunnerBladeL/R, BrutePlateL/R,
BruteEdgeL/R, EliteFinL/R, BossWingL/R, BossHornL/R, BossCore,
SignatureBeacon) and are authored in enemy-local space (Godot axes: x right,
y up, z back).
"""
from __future__ import annotations
import math
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import bpy  # noqa: E402
import bmesh  # noqa: E402
import dz_hard_surface as hs  # noqa: E402

OUT = Path(__file__).resolve().parents[2] / "godot/assets/generated/enemies"


def B(p):
    return (p[0], -p[2], p[1])


def brot(rot):
    """Godot euler degrees -> Blender euler radians."""
    return (math.radians(rot[0]), -math.radians(rot[2]), math.radians(rot[1]))


def gbox(name, size, loc, mat, bevel=0.014, rot=(0, 0, 0)):
    return hs.box(name, (size[0], size[2], size[1]), B(loc), mat=mat,
                  bevel=bevel, rot=brot(rot))


def gcyl(name, r, depth, loc, mat, axis="y", vertices=12, bevel=0.008, r_top=None, rot=(0, 0, 0)):
    axis_rot = {"y": (0.0, 0.0, 0.0), "x": (0.0, 0.0, 90.0),
                "z": (90.0, 0.0, 0.0)}[axis]
    if axis == "y" and any(abs(v) > 1e-6 for v in rot):
        gr = rot
    else:
        gr = (axis_rot[0] + rot[0], axis_rot[1] + rot[1], axis_rot[2] + rot[2])
    return hs.cylinder(name, r, depth, B(loc), brot(gr), mat, vertices=vertices,
                       bevel=bevel, radius_top=r_top)


def gbolt(parts, name, loc, mat, r=0.016, depth=0.02, axis="z"):
    parts.append(gcyl(name, r, depth, loc, mat, axis=axis, vertices=6, bevel=0.0))


def gpipe(name, points, radius, mat, resolution=2):
    return hs.pipe(name, [B(p) for p in points], radius, mat, resolution=resolution)


def _finish_mesh(name, verts, faces, loc, mat, bevel, rot):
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
    obj.rotation_euler = brot(rot)
    if mat:
        obj.data.materials.append(mat)
    hs._finish(obj, bevel)
    return obj


def gplate(name, pts, thick, loc, mat, bevel=0.008, rot=(0, 0, 0)):
    """Convex polygon in local Godot X-Y plane, thickness along local Z."""
    n = len(pts)
    half = thick * 0.5
    verts = [(x, half, y) for x, y in pts] + [(x, -half, y) for x, y in pts]
    faces = [tuple(range(n)), tuple(range(2 * n - 1, n - 1, -1))]
    for i in range(n):
        j = (i + 1) % n
        faces.append((i, n + i, n + j, j))
    return _finish_mesh(name, verts, faces, loc, mat, bevel, rot)


def gblade(name, pts, thick, loc, mat, bevel=0.008, rot=(0, 0, 0)):
    """Convex polygon in local Godot X-Z plane, thickness along local Y."""
    n = len(pts)
    half = thick * 0.5
    verts = [(x, -z, half) for x, z in pts] + [(x, -z, -half) for x, z in pts]
    faces = [tuple(range(n)), tuple(range(2 * n - 1, n - 1, -1))]
    for i in range(n):
        j = (i + 1) % n
        faces.append((i, n + i, n + j, j))
    return _finish_mesh(name, verts, faces, loc, mat, bevel, rot)


def gring(name, major_r, minor_r, loc, mat, plane="xz", major_seg=12, minor_seg=5, rot=(0, 0, 0)):
    verts, faces = [], []
    for i in range(major_seg):
        a = math.tau * i / major_seg
        for j in range(minor_seg):
            b = math.tau * j / minor_seg
            rr = major_r + minor_r * math.cos(b)
            if plane == "xz":
                p = (math.cos(a) * rr, minor_r * math.sin(b), math.sin(a) * rr)
            else:
                p = (math.cos(a) * rr, math.sin(a) * rr, minor_r * math.sin(b))
            verts.append(B(p))
    for i in range(major_seg):
        for j in range(minor_seg):
            a = i * minor_seg + j
            b = i * minor_seg + (j + 1) % minor_seg
            c = ((i + 1) % major_seg) * minor_seg + (j + 1) % minor_seg
            d = ((i + 1) % major_seg) * minor_seg + j
            faces.append((a, b, c, d))
    obj = _finish_mesh(name, verts, faces, loc, mat, 0.0, rot)
    return obj


def globe(name, r, loc, mat, segments=8):
    prof = [(0.0, 0.0), (r * 0.58, r * 0.16), (r * 0.96, r * 0.52),
            (r * 0.58, r * 0.86), (0.0, r * 1.02)]
    return hs.lathe(name, prof, (B(loc)[0], B(loc)[1], B(loc)[2] - r * 0.5), mat=mat,
                    segments=segments, bevel=0.0)


def finalize_at(objs, name, loc=(0, 0, 0), rot=(0, 0, 0)):
    obj = hs.join_objects(objs, name)
    obj.location = B(loc)
    obj.rotation_euler = brot(rot)
    return obj


def finalize(objs, name):
    return hs.join_objects(objs, name)


def beacon_node(at, radius, glow, metal, name="SignatureBeacon"):
    parts = [globe(name + "_Glow", radius, (0, 0, 0), glow, segments=8)]
    parts.append(gring(name + "_Ring", radius * 1.08, radius * 0.30, (0, 0, 0), metal,
                       plane="xz", major_seg=10, minor_seg=4))
    return finalize_at(parts, name, loc=at)



def strip_uvs(objects):
    """Materials are untextured; drop UV layers so export stays byte-deterministic."""
    for obj in objects:
        if getattr(obj, "type", None) == "MESH" and obj.data is not None:
            while obj.data.uv_layers:
                obj.data.uv_layers.remove(obj.data.uv_layers[0])


def export_asset(asset_id, file_name, objects, role, lo, hi):
    strip_uvs(objects)
    tris = hs.tri_budget(objects)
    assert lo <= tris <= hi, f"{asset_id} triangles {tris} out of budget {lo}-{hi}"
    hs.export_glb(OUT / file_name, objects, asset_id, role)
    print(f"SIGNATURE {asset_id} tris={tris}")
    return tris


def enemy_materials(glow_color=(0.80, 0.30, 0.12), metal_color=(0.095, 0.105, 0.115)):
    metal = hs.material("M_Signature_Metal", metal_color, 0.76, 0.42)
    glow = hs.material("M_Signature_Glow", glow_color, 0.0, 0.32,
                       (min(1.0, glow_color[0] * 1.15), min(1.0, glow_color[1] * 1.1),
                        min(1.0, glow_color[2] * 1.1)), 2.1)
    return metal, glow


# ---------------------------------------------------------------------------
# 1. Runner blades
# ---------------------------------------------------------------------------
def build_runner_blades():
    hs.reset_scene()
    metal, glow = enemy_materials((0.56, 1.0, 0.20))
    objects = []
    for side, sx in (("L", -1), ("R", 1)):
        m, g = [], []
        # forearm cuff, straps, wrist hub and guard
        m.append(gbox("CuffTop", (0.130, 0.050, 0.150), (0, 0.062, -0.130), metal, 0.014))
        m.append(gbox("CuffBottom", (0.112, 0.040, 0.132), (0, -0.056, -0.130), metal, 0.012))
        m.append(gbox("CuffSide", (0.038, 0.122, 0.150), (sx * 0.062, 0.004, -0.130), metal, 0.010))
        m.append(gbox("Strap", (0.146, 0.026, 0.028), (0, 0.0, -0.184), metal, 0.006))
        g.append(gbox("CuffGlow", (0.018, 0.012, 0.092), (sx * 0.086, 0.022, -0.130), glow, 0.004))
        m.append(gcyl("Hub", 0.050, 0.058, (0, 0.0, -0.030), metal, axis="z"))
        m.append(gbox("Guard", (0.158, 0.056, 0.036), (sx * 0.012, 0.0, 0.006), metal, 0.010))
        # single-piece curved serrated blade (concave polygon prism)
        blade_pts = [
            (0.000, -0.010), (0.095, 0.010), (0.155, 0.180), (0.255, 0.360), (0.335, 0.620),
            (0.245, 0.555),
            (0.220, 0.500), (0.119, 0.475), (0.174, 0.400),
            (0.156, 0.360), (0.058, 0.335), (0.110, 0.260),
            (0.092, 0.220), (-0.004, 0.195), (0.046, 0.120),
            (0.022, 0.045),
        ]
        m.append(gblade("BladeCore", [(sx * x, z) for x, z in blade_pts], 0.056, (0, 0, 0), metal, 0.008))
        # glowing inlaid edge channel and emitter tip on the blade face
        edge = [(0.078, 0.140), (0.112, 0.140), (0.204, 0.350), (0.170, 0.350)]
        g.append(gblade("EdgeGlow", [(sx * x, z) for x, z in edge], 0.014, (0, 0.032, 0), glow, 0.004))
        g.append(gblade("TipGlow", [(sx * 0.276, 0.470), (sx * 0.318, 0.480), (sx * 0.322, 0.590)],
                        0.014, (0, 0.032, 0), glow, 0.004))
        for i, (bx, bz) in enumerate(((sx * 0.058, -0.110), (sx * 0.058, -0.180))):
            gbolt(m, f"CuffBolt_{i}", (bx, 0.092, bz), metal, r=0.014, depth=0.018, axis="y")
        # v3 detail: layered finger blades, emitter strips, guard plates, rivets
        for k, pts in enumerate((
            ((0.150, 0.210), (0.360, 0.300), (0.270, 0.420), (0.120, 0.330)),
            ((0.230, 0.400), (0.440, 0.470), (0.360, 0.600), (0.200, 0.500)),
            ((0.020, 0.030), (0.170, 0.020), (0.140, 0.150), (-0.020, 0.120)),
            ((0.050, 0.220), (0.150, 0.260), (0.110, 0.360), (0.020, 0.310)),
        )):
            m.append(gblade(f"FingerBlade_{k}", [(sx * x, y) for x, y in pts], 0.030, (0, 0, 0), metal, 0.006))
        g.append(gblade("FinTipGlow", [(sx * 0.380, 0.480), (sx * 0.435, 0.475), (sx * 0.418, 0.535), (sx * 0.372, 0.520)],
                        0.014, (0, 0, 0.022), glow, 0.004))
        g.append(gblade("BladeEdgeGlow2", [(sx * 0.118, 0.180), (sx * 0.146, 0.180), (sx * 0.262, 0.420), (sx * 0.234, 0.420)],
                        0.012, (0, 0, 0.030), glow, 0.004))
        for k in range(3):
            gbolt(m, f"CuffCenterRivet_{k}", (0.0, 0.092, -0.085 - k * 0.045), metal, r=0.010, depth=0.014, axis="y")
        m.append(gbox("GuardPlateA", (0.150, 0.020, 0.070), (0, 0.036, -0.218), metal, 0.008))
        m.append(gbox("GuardPlateB", (0.132, 0.018, 0.064), (0, -0.078, -0.210), metal, 0.008))
        for k in range(2):
            gbolt(m, f"GuardBolt_{k}", (-0.045 + k * 0.090, 0.050, -0.218), metal, r=0.012, depth=0.016, axis="y")
        anchor = (sx * 0.43, 0.82, 0.02)
        orient = (0, sx * 16, 0)
        objects.append(finalize_at(m, f"RunnerBlade{side}", loc=anchor, rot=orient))
        objects.append(finalize_at(g, f"RunnerBladeGlow{side}", loc=anchor, rot=orient))
    objects.append(beacon_node((0.0, 1.54, -0.30), 0.070, glow, metal))
    export_asset("dz_enemy_runner_blades", "dz_enemy_runner_blades.glb", objects,
                 "enemy_signature", 2200, 3600)


# ---------------------------------------------------------------------------
# 2. Brute shoulders
# ---------------------------------------------------------------------------
def build_brute_shoulders():
    hs.reset_scene()
    metal, glow = enemy_materials((1.0, 0.30, 0.10))
    objects = []
    plate_rot = (-4, 7, -12)
    for side, sx in (("L", -1), ("R", 1)):
        m = []
        m.append(gbox("BruteBasePlate", (0.270, 0.055, 0.340), (0, -0.060, 0.0), metal, 0.018))
        m.append(gbox("BruteMidPlate", (0.235, 0.090, 0.300), (0, 0.005, -0.010), metal, 0.020))
        m.append(gbox("BruteTopPlate", (0.185, 0.062, 0.225), (sx * -0.012, 0.072, -0.025), metal, 0.016,
                      rot=(-6, 0, 0)))
        m.append(gbox("BruteRidge", (0.055, 0.050, 0.290), (0, 0.105, -0.010), metal, 0.012))
        m.append(gbox("BruteSideRim", (0.045, 0.140, 0.315), (sx * 0.118, -0.005, 0.0), metal, 0.012))
        for i, (bx, bz) in enumerate(((0.065, 0.105), (-0.065, 0.105), (0.0, -0.118))):
            gbolt(m, f"PlateBolt_{i}", (bx, 0.130, bz), metal, r=0.016, depth=0.020, axis="y")
        # twin short exhaust stacks with heat shields
        for j, ex in enumerate((sx * 0.060, sx * -0.040)):
            m.append(gcyl(f"Exhaust_{j}", 0.027, 0.140, (ex, 0.060, 0.165), metal, axis="y"))
            m.append(gcyl(f"ExhaustCollar_{j}", 0.036, 0.022, (ex, 0.128, 0.165), metal, axis="y",
                          bevel=0.005))
            m.append(gbox(f"ExhaustShield_{j}", (0.052, 0.062, 0.070), (ex, 0.000, 0.160), metal, 0.008))
        # v3 detail: crown plate, spikes, lower lip, hinge drum, fins
        m.append(gbox("BruteCrown", (0.170, 0.050, 0.240), (sx * 0.018, 0.128, -0.030), metal, 0.014, rot=(-8, 0, 0)))
        for k in range(3):
            m.append(gbox(f"BruteSpike_{k}", (0.050, 0.095, 0.050), (sx * (-0.060 + k * 0.060), 0.170, 0.080 - k * 0.060),
                          metal, 0.010, rot=(-14, 0, 0)))
        m.append(gbox("BruteLowerLip", (0.280, 0.046, 0.070), (0, -0.088, 0.000), metal, 0.010))
        m.append(gcyl("BruteHinge", 0.058, 0.300, (sx * 0.095, -0.020, -0.040), metal, axis="x", vertices=10))
        for k in range(3):
            gbolt(m, f"LipBolt_{k}", (-0.095 + k * 0.095, -0.106, 0.005), metal, r=0.014, depth=0.018, axis="y")
        for k in range(2):
            m.append(gbox(f"BruteFin_{k}", (0.030, 0.080, 0.170), (sx * 0.080, 0.060, -0.190 - k * 0.050), metal, 0.008,
                          rot=(12, 0, 0)))
        joined = finalize_at(m, f"BrutePlate{side}",
                             loc=(sx * 0.47, 1.12, 0.03),
                             rot=(-4, sx * 7, -sx * 12))
        objects.append(joined)
        # separate narrow emissive edge
        edge = gbox("BruteEdge", (0.048, 0.048, 0.270), (0, 0, 0), glow, 0.008)
        objects.append(finalize_at([edge], f"BruteEdge{side}",
                                   loc=(sx * 0.57, 1.14, -0.02),
                                   rot=(-4, sx * 7, -sx * 12)))
    objects.append(beacon_node((0.0, 1.72, -0.34), 0.072, glow, metal))
    export_asset("dz_enemy_brute_shoulders", "dz_enemy_brute_shoulders.glb", objects,
                 "enemy_signature", 2600, 4200)


# ---------------------------------------------------------------------------
# 3. Charger ram
# ---------------------------------------------------------------------------
def build_charger_ram():
    hs.reset_scene()
    metal, glow = enemy_materials((1.0, 0.32, 0.08))
    objects = []
    anchor = (0.0, 0.95, -0.40)
    # main armored front plate
    m = []
    m.append(gbox("RamPlate", (0.520, 0.380, 0.075), (0, 0.0, 0.0), metal, 0.024))
    m.append(gbox("RamBrow", (0.440, 0.140, 0.075), (0, 0.205, -0.030), metal, 0.018, rot=(-24, 0, 0)))
    m.append(gbox("RamChin", (0.360, 0.095, 0.070), (0, -0.205, -0.020), metal, 0.016, rot=(18, 0, 0)))
    for sx in (-1, 1):
        m.append(gbox(f"RamSideWing_{sx}", (0.110, 0.290, 0.090), (sx * 0.255, 0.0, 0.020), metal, 0.016,
                      rot=(0, sx * -8, sx * 6)))
        m.append(gbox(f"RamBrace_{sx}", (0.060, 0.310, 0.055), (sx * 0.170, 0.030, 0.085), metal, 0.010,
                      rot=(0, 0, sx * 18)))
    m.append(gbox("RamBackPlate", (0.320, 0.250, 0.045), (0, 0.0, 0.095), metal, 0.012))
    m.append(gbox("RamCrossBrace", (0.400, 0.055, 0.050), (0, 0.155, 0.078), metal, 0.010))
    for sx in (-1, 1):
        for sy in (-1, 1):
            gbolt(m, f"RamRivet_{sx}_{sy}", (sx * 0.195, sy * 0.125, -0.042), metal, r=0.019, depth=0.024)
    # v3 detail: twin side pistons, ram blade, claws, boss and extra bolts
    for sx in (-1, 1):
        m.append(gcyl(f"RamPiston_{sx}", 0.040, 0.220, (sx * 0.215, -0.150, -0.060), metal, axis="y", vertices=10))
        m.append(gcyl(f"RamPistonCap_{sx}", 0.052, 0.032, (sx * 0.215, -0.262, -0.060), metal, axis="y", vertices=10))
        m.append(gbox(f"RamFin_{sx}", (0.040, 0.130, 0.030), (sx * 0.220, 0.150, -0.055), metal, 0.008, rot=(0, 0, sx * 14)))
        for k in range(2):
            gbolt(m, f"PistonBolt_{sx}_{k}", (sx * 0.215, -0.070 - k * 0.085, -0.108), metal, r=0.013, depth=0.018)
        for k in range(2):
            m.append(gbox(f"RamClaw_{sx}_{k}", (0.060, 0.120, 0.045), (sx * 0.160, 0.140 - k * 0.280, -0.048), metal, 0.010,
                          rot=(0, 0, sx * (22 if k == 0 else -22))))
    m.append(gbox("RamTopFin", (0.360, 0.040, 0.050), (0, 0.230, -0.030), metal, 0.010, rot=(-22, 0, 0)))
    m.append(gbox("RamBottomFin", (0.300, 0.038, 0.046), (0, -0.238, -0.026), metal, 0.010, rot=(18, 0, 0)))
    for sx in (-1, 1):
        gbolt(m, f"RamFinBolt_{sx}", (sx * 0.120, 0.248, -0.036), metal, r=0.014, depth=0.018)
    m.append(gblade("RamBlade", [(0.0, 0.170), (0.115, 0.060), (0.0, -0.180), (-0.115, 0.060)], 0.036,
                    (0, 0.0, -0.030), metal, 0.006))
    m.append(gcyl("RamBoss", 0.085, 0.050, (0, 0.0, -0.035), metal, axis="z", vertices=12))
    gbolt(m, "RamBossBolt", (0, 0.0, -0.068), metal, r=0.022, depth=0.026)
    for k in range(3):
        gbolt(m, f"RamPlateBolt_{k}", (-0.120 + k * 0.120, 0.0, -0.046), metal, r=0.016, depth=0.022)
    objects.append(finalize_at(m, "ChargerRam", loc=anchor))

    # wedge horn with collar
    h = []
    h.append(gcyl("HornCollar", 0.105, 0.040, (0, 0.0, -0.060), metal, axis="z"))
    h.append(gcyl("HornWedge", 0.014, 0.300, (0, 0.0, -0.230), metal, axis="z", r_top=0.088))
    h.append(gcyl("HornMidRing", 0.062, 0.032, (0, 0.0, -0.150), metal, axis="z", bevel=0.006))
    h.append(gbox("HornFinTop", (0.050, 0.120, 0.140), (0, 0.075, -0.120), metal, 0.010, rot=(-18, 0, 0)))
    for sx in (-1, 1):
        gbolt(h, f"HornBolt_{sx}", (sx * 0.072, 0.0, -0.082), metal, r=0.016, depth=0.020)
        h.append(gbox(f"HornFinSide_{sx}", (0.030, 0.110, 0.120), (sx * 0.078, 0.0, -0.130), metal, 0.008,
                      rot=(0, 0, sx * 12)))
    objects.append(finalize_at(h, "ChargerHorn", loc=anchor))

    # emissive vent slits
    g = []
    for i, gx in enumerate((-0.110, 0.0, 0.110)):
        g.append(gbox(f"RamSlit_{i}", (0.036, 0.130, 0.020), (gx, 0.030, -0.044), glow, 0.005))
    g.append(gbox("RamBrowGlow", (0.280, 0.016, 0.018), (0, 0.235, -0.070), glow, 0.004, rot=(-24, 0, 0)))
    objects.append(finalize_at(g, "ChargerGlow", loc=anchor))
    objects.append(beacon_node((0.0, 1.62, -0.28), 0.068, glow, metal))
    export_asset("dz_enemy_charger_ram", "dz_enemy_charger_ram.glb", objects,
                 "enemy_signature", 2400, 3800)


# ---------------------------------------------------------------------------
# 4. Harrier wings
# ---------------------------------------------------------------------------
def build_harrier_wings():
    hs.reset_scene()
    metal, glow = enemy_materials((0.12, 0.82, 1.0))
    objects = []
    for side, sx in (("L", -1), ("R", 1)):
        m, g = [], []
        # stretched membrane split into two convex panels
        inner = [(0.0, 0.05), (0.44, 0.35), (0.51, 0.09), (0.08, -0.07)]
        outer = [(0.51, 0.09), (0.44, 0.35), (0.79, 0.25), (0.58, -0.04)]
        m.append(gplate("MembraneInner", [(sx * x, y) for x, y in inner], 0.030, (0, 0, 0), metal, 0.006))
        m.append(gplate("MembraneOuter", [(sx * x, y) for x, y in outer], 0.026, (0, 0, 0.006), metal, 0.006))
        # leading-edge spar, tip spar and ribs
        m.append(gbox("SparLead", (0.560, 0.040, 0.052), (sx * 0.225, 0.185, 0.010), metal, 0.010,
                      rot=(0, 0, sx * 34)))
        m.append(gbox("SparTip", (0.380, 0.032, 0.046), (sx * 0.610, 0.295, 0.006), metal, 0.008,
                      rot=(0, 0, -sx * 13)))
        for i, (rx, ry, ang, ln) in enumerate(((0.240, 0.090, 22, 0.480), (0.190, 0.000, 2, 0.420),
                                               (0.230, -0.035, -12, 0.360))):
            m.append(gbox(f"Rib_{i}", (ln, 0.020, 0.040), (sx * rx, ry, 0.004), metal, 0.006,
                          rot=(0, 0, sx * ang)))
        # root mount block + bolts
        m.append(gbox("WingRoot", (0.105, 0.130, 0.105), (0, 0.0, 0.0), metal, 0.016))
        gbolt(m, "RootBolt", (0, 0.0, 0.060), metal, r=0.016, depth=0.022)
        # wingtip spike (cone points outward)
        if sx > 0:
            m.append(gcyl("TipSpike", 0.005, 0.230, (sx * 0.890, 0.250, 0.0), metal, axis="x",
                          r_top=0.032, bevel=0.004))
        else:
            m.append(gcyl("TipSpike", 0.032, 0.230, (sx * 0.890, 0.250, 0.0), metal, axis="x",
                          r_top=0.005, bevel=0.004))
        # sensor pod with ringed lens
        m.append(gbox("WingSensor", (0.120, 0.072, 0.082), (sx * 0.130, 0.130, 0.040), metal, 0.014))
        m.append(gcyl("SensorRing", 0.032, 0.030, (sx * 0.130, 0.130, 0.086), metal, axis="z"))
        g.append(gcyl("SensorLens", 0.022, 0.016, (sx * 0.130, 0.130, 0.108), glow, axis="z", bevel=0.004))
        g.append(gbox("WingEdgeGlow", (0.340, 0.016, 0.014), (sx * 0.600, 0.300, 0.034), glow, 0.004,
                      rot=(0, 0, -sx * 13)))
        g.append(gbox("RootGlow", (0.040, 0.016, 0.014), (sx * 0.030, -0.050, 0.058), glow, 0.004))
        # v3 detail: trailing membrane, veins, root fairing, lower membrane, bolts
        tail_pts = [(0.30, -0.005), (0.44, 0.35), (0.86, 0.16), (0.60, -0.060)]
        m.append(gplate("MembraneTail", [(sx * x, y) for x, y in tail_pts], 0.024, (0, 0, 0.012), metal, 0.006))
        for k, (rx, ry, ang) in enumerate(((0.300, 0.080, 26.0), (0.360, -0.010, 10.0), (0.430, 0.070, 30.0))):
            m.append(gbox(f"Vein_{k}", (0.320, 0.016, 0.026), (sx * rx, ry, 0.024), metal, 0.005, rot=(0, 0, sx * ang)))
        m.append(gbox("RootFairing", (0.150, 0.190, 0.120), (0, 0.0, 0.030), metal, 0.016))
        m.append(gplate("MembraneLow", [(sx * 0.10, -0.06), (sx * 0.50, -0.05), (sx * 0.42, -0.16), (sx * 0.08, -0.15)],
                        0.022, (0, 0, 0.018), metal, 0.006))
        for k in range(3):
            gbolt(m, f"MembraneBolt_{k}", (sx * (0.130 + k * 0.160), 0.100, 0.052), metal, r=0.012, depth=0.016)
        g.append(gbox("TrailGlow", (0.300, 0.014, 0.014), (sx * 0.640, 0.060, 0.050), glow, 0.004))
        for k in range(2):
            m.append(gbox(f"WingClamp_{k}", (0.075, 0.095, 0.055), (sx * (0.340 + k * 0.260), 0.115 + k * 0.115, 0.028), metal, 0.008,
                          rot=(0, 0, sx * (34 - k * 30))))
        m.append(gplate("MembraneTip", [(sx * 0.560, -0.020), (sx * 0.760, 0.020), (sx * 0.700, 0.140), (sx * 0.530, 0.080)],
                        0.020, (0, 0, 0.020), metal, 0.005))
        m.append(gplate("MembraneHook", [(sx * 0.820, 0.230), (sx * 0.880, 0.250), (sx * 0.850, 0.330), (sx * 0.800, 0.300)],
                        0.018, (0, 0, 0.014), metal, 0.005))
        m.append(gplate("MembraneHook2", [(sx * 0.720, 0.230), (sx * 0.780, 0.260), (sx * 0.740, 0.320), (sx * 0.690, 0.290)],
                        0.016, (0, 0, 0.016), metal, 0.005))
        for k in range(2):
            gbolt(m, f"ClampBolt_{k}", (sx * (0.340 + k * 0.260), 0.115 + k * 0.115, 0.062), metal, r=0.011, depth=0.014)
        g.append(gbox("SparGlow", (0.240, 0.012, 0.012), (sx * 0.330, 0.205, 0.040), glow, 0.003, rot=(0, 0, sx * 34)))
        anchor = (sx * 0.52, 1.30, 0.12)
        orient = (0, -sx * 16, sx * 10)
        objects.append(finalize_at(m, f"HarrierWing{side}", loc=anchor, rot=orient))
        objects.append(finalize_at(g, f"HarrierWingGlow{side}", loc=anchor, rot=orient))
    objects.append(beacon_node((0.0, 1.56, -0.28), 0.068, glow, metal))
    export_asset("dz_enemy_harrier_wings", "dz_enemy_harrier_wings.glb", objects,
                 "enemy_signature", 2800, 4600)


# ---------------------------------------------------------------------------
# 5. Regenerator sacs
# ---------------------------------------------------------------------------
def build_regenerator_sacs():
    hs.reset_scene()
    sac_mat = hs.material("M_Signature_Sac", (0.20, 0.095, 0.075), 0.08, 0.62)
    glow = hs.material("M_Signature_Glow", (0.58, 1.0, 0.22), 0.0, 0.30, (0.55, 1.0, 0.18), 2.0)
    metal = hs.material("M_Signature_Metal", (0.11, 0.095, 0.085), 0.65, 0.50)
    objects = []

    def sac(node_name, loc, scale, phase):
        s = []
        g = []
        prof = [(0.0, -0.170), (0.070, -0.150), (0.112, -0.070), (0.120, 0.020),
                (0.102, 0.100), (0.060, 0.155), (0.0, 0.175)]
        prof = [(r * scale, z * scale) for r, z in prof]
        s.append(hs.lathe(node_name + "_Body", prof, B((0, 0, 0)), mat=sac_mat, segments=8, bevel=0.006))
        # ribbed band hugging the sac
        s.append(gcyl(node_name + "_Rib", 0.124 * scale, 0.028 * scale, (0, -0.040 * scale, 0.0), sac_mat,
                      axis="y", vertices=12, bevel=0.008))
        # vertical tendons
        s.append(gbox(f"{node_name}_Tendon", (0.024 * scale, 0.290 * scale, 0.030 * scale),
                      (0.082 * scale, 0.0, 0.060 * scale), sac_mat, 0.008))
        # inner glow visible through front seam
        g.append(gbox(f"{node_name}_GlowSeam", (0.030 * scale, 0.165 * scale, 0.020 * scale),
                      (0, 0.000 * scale, 0.098 * scale), glow, 0.004))
        if abs(phase) > 0.5 and abs(loc[0]) < 0.05:
            g.append(gbox(f"{node_name}_GlowNode", (0.050 * scale, 0.036 * scale, 0.028 * scale),
                          (0.0, -0.095 * scale, 0.086 * scale), glow, 0.006))
        glow_name = node_name.replace("RegenSac", "SacGlow")
        return [finalize_at(s, node_name, loc=loc), finalize_at(g, glow_name, loc=loc)]

    objects.extend(sac("RegenSacL", (-0.205, 1.035, 0.295), 0.95, 1))
    objects.extend(sac("RegenSacC", (0.000, 1.175, 0.330), 1.22, -1))
    objects.extend(sac("RegenSacR", (0.215, 1.010, 0.295), 0.88, 1))
    objects.extend(sac("RegenSacLowL", (-0.120, 0.870, 0.300), 0.55, 2))
    objects.extend(sac("RegenSacLowR", (0.155, 0.860, 0.300), 0.50, -2))
    objects.extend(sac("RegenSacTop", (0.020, 1.360, 0.330), 0.48, 2))

    # cage of tubes, mounting plate and rack
    c = []
    c.append(gbox("SacRack", (0.430, 0.360, 0.040), (0, 1.12, 0.408), metal, 0.014))
    for sx in (-1, 1):
        c.append(gpipe(f"SacTube_{sx}", [(sx * 0.300, 0.880, 0.360), (sx * 0.330, 1.120, 0.330)],
                       0.022, metal))
        c.append(gbox(f"SacClamp_{sx}", (0.050, 0.052, 0.045), (sx * 0.315, 1.120, 0.355), metal, 0.008))
        gbolt(c, f"SacRackBolt_{sx}", (sx * 0.170, 1.120, 0.432), metal, r=0.016, depth=0.020)
    for sx in (-1, 1):
        c.append(gpipe(f"SacFeed_{sx}", [(sx * 0.165, 0.930, 0.330), (sx * 0.205, 1.030, 0.310)], 0.018, metal))
        c.append(gpipe(f"SacVent_{sx}", [(sx * 0.060, 1.320, 0.360), (sx * 0.110, 1.420, 0.330)], 0.016, metal))
        gbolt(c, f"SacCageRivet_{sx}", (sx * 0.360, 1.120, 0.375), metal, r=0.015, depth=0.020)
        c.append(gbox(f"SacBracket_{sx}", (0.060, 0.120, 0.040), (sx * 0.250, 1.220, 0.395), metal, 0.008))
    objects.append(finalize(c, "SacCage"))
    objects.append(beacon_node((0.0, 1.62, -0.28), 0.068, glow, metal))
    export_asset("dz_enemy_regenerator_sacs", "dz_enemy_regenerator_sacs.glb", objects,
                 "enemy_signature", 2600, 4400)


# ---------------------------------------------------------------------------
# 6. Elite crown
# ---------------------------------------------------------------------------
def build_elite_crown():
    hs.reset_scene()
    metal, glow = enemy_materials((0.72, 0.30, 1.0))
    objects = []

    # collar ring with front housing and brow
    c = []
    c.append(hs.lathe("CrownCollar", [(0.235, 0.0), (0.300, 0.045), (0.295, 0.110), (0.225, 0.150)],
                      B((0, 1.415, 0.060)), mat=metal, segments=10, bevel=0.008))
    c.append(gbox("CrownNeckPlate", (0.230, 0.070, 0.030), (0, 1.475, -0.150), metal, 0.012))
    c.append(gbox("CrownBrow", (0.215, 0.042, 0.085), (0, 1.690, -0.250), metal, 0.012, rot=(-14, 0, 0)))
    c.append(gbox("CrownHousing", (0.165, 0.130, 0.075), (0, 1.500, -0.245), metal, 0.016))
    for sx in (-1, 1):
        for yy in (1.430, 1.520):
            gbolt(c, f"CollarBolt_{sx}_{yy}", (sx * 0.245, yy, -0.090), metal, r=0.015, depth=0.020)
    for k in range(4):
        gbolt(c, f"CollarRivet_{k}", (-0.180 + k * 0.120, 1.470, -0.190), metal, r=0.012, depth=0.016)
    c.append(gbox("CollarFrontFin", (0.060, 0.090, 0.050), (0, 1.545, -0.235), metal, 0.010))
    objects.append(finalize(c, "EliteCollar"))

    # emissive frontal lens
    lens = []
    lens.append(gcyl("LensFace", 0.052, 0.022, (0, 1.500, -0.292), glow, axis="z", bevel=0.006))
    lens.append(gring("LensRing", 0.060, 0.012, (0, 1.500, -0.286), glow, plane="xy",
                      major_seg=10, minor_seg=4))
    objects.append(finalize(lens, "EliteLens"))

    def fin(node_name, loc, lean, height, width, thick, with_glow=True):
        m, g = [], []
        pts = [(-width * 0.55, 0.0), (width * 0.55, 0.0), (width * 0.85, height * 0.78),
               (width * 0.10, height)]
        m.append(gplate(node_name + "_Blade", pts, thick, (0, 0, 0), metal, 0.010))
        m.append(gbox(node_name + "_Socket", (width * 1.1, 0.060, thick * 1.9), (0, 0.030, 0), metal, 0.010))
        g.append(gplate(node_name + "_Edge",
                        [(0.010, height * 0.25), (width * 0.42, height * 0.30),
                         (width * 0.78, height * 0.80), (width * 0.44, height * 0.78)],
                        thick * 0.55, (0, 0, thick * 0.62), glow, 0.005))
        gbolt(m, node_name + "_Bolt", (0, 0.030, thick * 0.98), metal, r=0.012, depth=0.016)
        return [finalize_at(m, node_name, loc=loc, rot=(0, 0, lean)),
                finalize_at(g, node_name + "Glow", loc=loc, rot=(0, 0, lean))]

    objects.extend(fin("EliteFinL", (-0.235, 1.545, 0.045), 26.0, 0.420, 0.105, 0.045))
    objects.extend(fin("EliteFinR", (0.235, 1.545, 0.045), -26.0, 0.420, 0.105, 0.045))
    objects.extend(fin("EliteFinC", (0.0, 1.640, 0.105), 0.0, 0.460, 0.110, 0.050))
    objects.extend(fin("EliteFinBackL", (-0.110, 1.600, 0.185), 14.0, 0.320, 0.085, 0.040))
    objects.extend(fin("EliteFinBackR", (0.110, 1.600, 0.185), -14.0, 0.320, 0.085, 0.040))
    objects.extend(fin("EliteFinOutL", (-0.330, 1.520, 0.020), 40.0, 0.300, 0.080, 0.038))
    objects.extend(fin("EliteFinOutR", (0.330, 1.520, 0.020), -40.0, 0.300, 0.080, 0.038))
    objects.extend(fin("EliteFinInL", (-0.145, 1.590, 0.145), 20.0, 0.360, 0.090, 0.042))
    objects.extend(fin("EliteFinInR", (0.145, 1.590, 0.145), -20.0, 0.360, 0.090, 0.042))
    objects.extend(fin("EliteFinMidL", (-0.285, 1.535, 0.100), 33.0, 0.340, 0.090, 0.040))
    objects.extend(fin("EliteFinMidR", (0.285, 1.535, 0.100), -33.0, 0.340, 0.090, 0.040))
    objects.extend(fin("EliteFinRearC", (0.0, 1.610, 0.145), 0.0, 0.300, 0.075, 0.036))
    objects.append(beacon_node((0.0, 1.72, -0.34), 0.060, glow, metal))
    export_asset("dz_enemy_elite_crown", "dz_enemy_elite_crown.glb", objects,
                 "enemy_signature", 2600, 4400)


# ---------------------------------------------------------------------------
# 7. Boss frame
# ---------------------------------------------------------------------------
def build_boss_frame():
    hs.reset_scene()
    metal = hs.material("M_Boss_Metal", (0.085, 0.090, 0.105), 0.82, 0.40)
    trim = hs.material("M_Boss_Trim", (0.32, 0.105, 0.050), 0.48, 0.56)
    glow = hs.material("M_Boss_Glow", (1.0, 0.34, 0.10), 0.0, 0.30, (1.0, 0.32, 0.08), 2.4)
    objects = []

    # --- asymmetric shoulder yoke ---
    y = []
    y.append(gbox("YokeBeam", (1.100, 0.140, 0.200), (-0.060, 1.580, 0.130), metal, 0.026))
    y.append(gbox("YokeLeftStack", (0.400, 0.230, 0.300), (-0.610, 1.640, 0.120), metal, 0.026))
    y.append(gbox("YokeLeftPlate", (0.330, 0.090, 0.230), (-0.640, 1.780, 0.100), trim, 0.020, rot=(0, 0, 8)))
    y.append(gbox("YokeRightBlock", (0.290, 0.170, 0.230), (0.585, 1.545, 0.140), metal, 0.022))
    y.append(gbox("YokeRightPlate", (0.230, 0.070, 0.170), (0.620, 1.650, 0.130), trim, 0.016, rot=(0, 0, -7)))
    for sx in (-1, 1):
        y.append(gbox(f"YokeBackStrut_{sx}", (0.070, 0.300, 0.080), (sx * 0.420, 1.380, 0.200), metal, 0.014,
                      rot=(10, 0, sx * 10)))
        y.append(gbox(f"HornSocket_{sx}", (0.180, 0.240, 0.180), (sx * 0.585, 1.815, 0.080), metal, 0.024))
        y.append(gbox(f"WingStrut_{sx}", (0.160, 0.230, 0.170), (sx * 0.780, 1.420, 0.095), metal, 0.022,
                      rot=(0, 0, sx * -10)))
    gbolt(y, "YokeBolt", (-0.060, 1.665, 0.030), metal, r=0.032, depth=0.042)
    objects.append(finalize(y, "BossYoke"))

    # --- ribcage around torso front ---
    rc = []
    for i, yy in enumerate((1.045, 1.180, 1.320, 1.465)):
        w = 0.44 - i * 0.020
        for sx in (-1, 1):
            rc.append(gbox(f"RibSide_{i}_{sx}", (0.075, 0.105, w), (sx * (0.400 - i * 0.008), yy, -0.080),
                           metal, 0.016, rot=(0, sx * -10, 0)))
            rc.append(gbox(f"RibFront_{i}_{sx}", (0.095, 0.085, 0.320), (sx * 0.240, yy, -0.330),
                           metal, 0.016, rot=(0, sx * 38, 0)))
    rc.append(gbox("Sternum", (0.165, 0.520, 0.090), (0, 1.255, -0.430), metal, 0.022))
    rc.append(gbox("SternumRidge", (0.070, 0.420, 0.070), (0, 1.255, -0.470), trim, 0.014))
    rc.append(gbox("SpineColumn", (0.150, 0.560, 0.130), (0, 1.240, 0.190), metal, 0.020))
    for i, yy in enumerate((1.060, 1.440)):
        gbolt(rc, f"SternumBolt_{i}", (0, yy, -0.520), trim, r=0.028, depth=0.032)
    objects.append(finalize(rc, "BossRibcage"))

    # --- layered wings ---
    for side, sx in (("L", -1), ("R", 1)):
        w = []
        w.append(gbox("WingHub", (0.180, 0.220, 0.230), (0, 0.0, 0.020), metal, 0.024))
        w.append(gcyl("WingPivot", 0.105, 0.170, (0, 0.0, 0.020), metal, axis="x"))
        # wing blades lie in local Y-Z plane (rotated about Y 90 from gplate XY plane)
        pr = (0, 90.0, 0)
        w.append(gplate("WingLower", [(0.00, -0.130), (0.56, -0.050), (0.48, 0.130), (-0.02, 0.105)],
                        0.095, (0.010, 0, 0.0), metal, 0.018, rot=pr))
        w.append(gplate("WingUpper", [(0.48, 0.130), (0.56, -0.050), (0.84, 0.300), (0.42, 0.265)],
                        0.085, (0.010, 0, 0.0), trim, 0.016, rot=pr))
        w.append(gplate("WingOverlay", [(0.04, 0.020), (0.44, 0.070), (0.40, 0.170), (0.00, 0.140)],
                        0.060, (0.075, 0, 0.0), metal, 0.014, rot=pr))
        wg = []
        wg.append(gplate("WingGlowEdge", [(0.060, 0.160), (0.430, 0.290), (0.820, 0.330), (0.400, 0.305)],
                         0.020, (0.060, 0, 0.0), glow, 0.004, rot=pr))
        w.append(gbox("WingRib", (0.120, 0.060, 0.080), (0.020, 0.010, 0.400), metal, 0.010,
                      rot=(-8, 0, 0)))
        for i in range(2):
            gbolt(w, f"WingBolt_{i}", (0.075, 0.060 - i * 0.120, 0.060), metal, r=0.024, depth=0.030, axis="x")
        w.append(gcyl("WingTipSpike", 0.042, 0.260, (0.060, 0.300, 0.880), metal, axis="z",
                      r_top=0.006, bevel=0.006))
        wing_anchor = (sx * 0.84, 1.22, 0.04)
        wing_orient = (0, sx * 20, -sx * 17)
        objects.append(finalize_at(w, f"BossWing{side}", loc=wing_anchor, rot=wing_orient))
        objects.append(finalize_at(wg, f"BossWingGlow{side}", loc=wing_anchor, rot=wing_orient))

    # --- curved segmented horns ---
    for side, sx in (("L", -1), ("R", 1)):
        hn = []
        def hx(x):
            return sx * x
        hn.append(gcyl("HornBaseRing", 0.095, 0.070, (0, 0.030, 0), metal, axis="y"))
        hn.append(gbox("HornSeg1", (0.115, 0.240, 0.125), (hx(0.000), 0.180, 0), metal, 0.020,
                       rot=(0, 0, -sx * 8)))
        hn.append(gbox("HornSeg2", (0.100, 0.230, 0.110), (hx(0.085), 0.375, 0), trim, 0.018,
                       rot=(0, 0, -sx * 22)))
        hn.append(gbox("HornSeg3", (0.080, 0.200, 0.090), (hx(0.205), 0.545, 0), metal, 0.016,
                       rot=(0, 0, -sx * 38)))
        hn.append(gplate("HornClaw", [(hx(0.250), 0.610), (hx(0.345), 0.585), (hx(0.455), 0.760),
                                      (hx(0.380), 0.800)], 0.075, (0, 0, 0), metal, 0.014))
        hng = []
        hng.append(gcyl("HornGlowRing", 0.064, 0.022, (hx(0.110), 0.400, 0), glow,
                        axis="y", bevel=0.005, rot=(0, 0, -sx * 20)))
        for i in range(2):
            gbolt(hn, f"HornBolt_{i}", (hx(0.0) + sx * (0.045 if i == 0 else -0.045), 0.030, 0.075),
                  metal, r=0.024, depth=0.030)
        horn_anchor = (sx * 0.60, 1.92, 0.05)
        horn_orient = (0, 0, -sx * 34)
        objects.append(finalize_at(hn, f"BossHorn{side}", loc=horn_anchor, rot=horn_orient))
        objects.append(finalize_at(hng, f"BossHornGlow{side}", loc=horn_anchor, rot=horn_orient))

    # --- suspended core + cage ---
    core = []
    core.append(hs.lathe("BossCoreOrb", [(0.0, -0.180), (0.100, -0.140), (0.165, -0.040),
                                         (0.165, 0.040), (0.090, 0.140), (0.0, 0.180)],
                         B((0.0, 1.40, -0.52)), mat=glow, segments=12, bevel=0.0))
    objects.append(hs.join_objects(core, "BossCore"))

    cage = []
    for i, (cx, cz) in enumerate(((0.21, 0.0), (-0.21, 0.0), (0.0, 0.21), (0.0, -0.21))):
        cage.append(gbox(f"CoreClaw_{i}", (0.045, 0.380, 0.050), (cx, 1.40, -0.52 + cz), metal, 0.010))
        if i < 2:
            cage.append(gbox(f"CoreClawTip_{i}", (0.055, 0.090, 0.060),
                             (cx * 0.72, 1.40 + 0.215, -0.52), trim, 0.010))
    for i, yy in enumerate((1.245, 1.555)):
        cage.append(gring(f"CoreHalo_{i}", 0.235, 0.024, (0, yy, -0.52), metal, plane="xz",
                          major_seg=12, minor_seg=5))
    core_glow = [gring("CoreHaloGlow", 0.205, 0.016, (0, 1.400, -0.52), glow, plane="xz",
                       major_seg=12, minor_seg=4)]
    cage.append(gpipe("CoreSuspension", [(0.0, 1.700, 0.060), (0.0, 1.650, -0.200),
                                         (0.0, 1.560, -0.520)], 0.028, metal))
    for sx in (-1, 1):
        cage.append(gpipe(f"CoreCable_{sx}", [(sx * 0.150, 1.520, -0.380), (sx * 0.100, 1.260, -0.450)],
                          0.024, metal))
    objects.append(finalize(cage, "BossCage"))
    objects.append(finalize(core_glow, "BossCoreGlow"))

    # pipes from yoke back to bosses and wings
    p = []
    for sx in (-1, 1):
        p.append(gpipe(f"YokePipe_{sx}", [(sx * 0.360, 1.520, 0.200), (sx * 0.620, 1.360, 0.180),
                                          (sx * 0.780, 1.240, 0.100)], 0.030, metal))
        p.append(gpipe(f"YokeCable_{sx}", [(sx * 0.460, 1.650, 0.080), (sx * 0.560, 1.700, 0.060)],
                       0.022, trim))
    objects.append(finalize(p, "BossPipes"))
    # --- v3 detail layer: dorsal stacks, rib studs, cabling, collar spikes --------
    d = []
    for sx in (-1, 1):
        d.append(gcyl(f"DorsalStack_{sx}", 0.070, 0.300, (sx * 0.260, 1.560, 0.250), metal, axis="y", vertices=10))
        d.append(gcyl(f"DorsalCap_{sx}", 0.085, 0.040, (sx * 0.260, 1.720, 0.250), trim, axis="y", vertices=10))
        for k, yy in enumerate((1.460, 1.620)):
            d.append(gring(f"DorsalRing_{sx}_{k}", 0.082, 0.020, (sx * 0.260, yy, 0.250), trim, plane="xz",
                           major_seg=10, minor_seg=4))
        d.append(gbox(f"DorsalFin_{sx}", (0.040, 0.180, 0.160), (sx * 0.330, 1.680, 0.210), trim, 0.010, rot=(0, 0, sx * 18)))
        d.append(gpipe(f"CableA_{sx}", [(sx * 0.150, 1.720, 0.180), (sx * 0.200, 1.560, 0.300),
                                        (sx * 0.260, 1.420, 0.280)], 0.022, metal))
        d.append(gpipe(f"CableB_{sx}", [(sx * 0.520, 1.700, 0.120), (sx * 0.640, 1.560, 0.060)], 0.018, trim))
        for k in range(4):
            d.append(gbox(f"RibStud_{sx}_{k}", (0.050, 0.050, 0.050), (sx * 0.455, 1.070 + k * 0.130, -0.120), trim, 0.008))
            gbolt(d, f"CageRivet_{sx}_{k}", (sx * 0.520, 1.030 + k * 0.130, 0.060), metal, r=0.020, depth=0.026)
        d.append(gblade(f"CollarSpike_{sx}", [(0.0, 0.0), (0.075, 0.020), (0.020, 0.180), (-0.030, 0.140)],
                        0.030, (sx * 0.560, 1.800, 0.260), trim, 0.006))
        for k in range(2):
            d.append(gbox(f"ClawPlate_{sx}_{k}", (0.045, 0.140, 0.100), (sx * (0.470 - k * 0.050), 0.980 + k * 0.060, -0.360),
                          trim, 0.010, rot=(12, 0, sx * -14)))
    for k in range(6):
        d.append(gbox(f"SpinePlate_{k}", (0.180, 0.070, 0.090), (0.0, 1.060 + k * 0.085, 0.240), metal, 0.010, rot=(8, 0, 0)))
    d.append(gbox("BossSpineCap", (0.240, 0.080, 0.140), (0.0, 1.660, 0.240), metal, 0.012))
    d.append(gring("SpineRing", 0.130, 0.028, (0.0, 1.640, 0.240), trim, plane="xz", major_seg=10, minor_seg=4))
    for sx in (-1, 1):
        d.append(gbox(f"WingBrace_{sx}", (0.090, 0.240, 0.090), (sx * 0.700, 1.560, 0.180), trim, 0.012, rot=(0, 0, sx * 12)))
        for k in range(2):
            d.append(gbox(f"BackBaffle_{sx}_{k}", (0.110, 0.060, 0.140), (sx * (0.200 + k * 0.120), 1.480 + k * 0.180, 0.330), metal, 0.010))
            gbolt(d, f"BaffleBolt_{sx}_{k}", (sx * (0.200 + k * 0.120), 1.480 + k * 0.180, 0.400), metal, r=0.016, depth=0.020)
    objects.append(finalize(d, "BossDetail"))
    dg = []
    for sx in (-1, 1):
        dg.append(gbox(f"DorsalGlow_{sx}", (0.030, 0.040, 0.020), (sx * 0.260, 1.700, 0.322), glow, 0.004))
    dg.append(gbox("SpineGlow", (0.040, 0.300, 0.018), (0.0, 1.300, 0.290), glow, 0.004))
    objects.append(finalize(dg, "BossDetailGlow"))
    objects.append(beacon_node((0.0, 1.96, -0.50), 0.130, glow, metal))
    export_asset("dz_boss_frame", "dz_boss_frame.glb", objects, "boss_frame", 8000, 14500)


# ---------------------------------------------------------------------------
# 8-11. Boss sector sigils
# ---------------------------------------------------------------------------
def sigil_materials(trim_color=(0.32, 0.105, 0.050)):
    metal = hs.material("M_Boss_Metal", (0.085, 0.090, 0.105), 0.82, 0.40)
    trim = hs.material("M_Boss_Trim", trim_color, 0.48, 0.56)
    glow = hs.material("M_Boss_Glow", (1.0, 0.40, 0.14), 0.0, 0.30, (1.0, 0.38, 0.12), 2.3)
    return metal, trim, glow


def crown_details(metal, trim, glow, cy, radius, count, height):
    """Outer crown ring of segments + spikes + rivets around the sigil Y axis."""
    m, g = [], []
    for i in range(count):
        a = math.tau * i / count
        deg = math.degrees(a) + 90.0
        px, pz = math.cos(a) * radius, math.sin(a) * radius
        m.append(gbox(f"CrownSeg_{i}", (0.085, 0.070, 0.110), (px, cy, pz), metal, 0.010, rot=(0, deg, 0)))
        m.append(gblade(f"CrownSpike_{i}", [(0.0, 0.010), (0.055, 0.010), (0.020, height), (-0.020, height * 0.82)],
                        0.026, (px, cy + 0.060, pz), trim, bevel=0.005, rot=(0, deg, 0)))
        if i % 2 == 0:
            g.append(gbox(f"CrownGlow_{i}", (0.030, 0.022, 0.020), (px, cy + 0.050, pz), glow, 0.004))
            gbolt(m, f"CrownBolt_{i}", (px, cy, pz + 0.048), metal, r=0.014, depth=0.018)
    return m, g


def build_sigil_quarantine():
    hs.reset_scene()
    metal, trim, glow = sigil_materials((0.30, 0.22, 0.46))
    objects = []
    h = []
    # tilted halo rings stacked around a central spindle
    for i, (yy, rr, rz) in enumerate(((0.30, 0.52, 12), (0.58, 0.44, -8), (0.84, 0.36, 16))):
        h.append(gring(f"HaloRing_{i}", rr, 0.040, (0, yy, 0), metal, plane="xz",
                       major_seg=16, minor_seg=5, rot=(rz, 0, 0)))
        for k in range(2):
            a = math.tau * k / 2 + i * 0.4
            h.append(gbox(f"HaloClamp_{i}_{k}", (0.075, 0.085, 0.075),
                          (math.cos(a) * rr, yy, math.sin(a) * rr), metal, 0.012,
                          rot=(0, 0, math.degrees(a))))
    h.append(gbox("HaloSpindle", (0.090, 0.980, 0.090), (0, 0.50, 0), metal, 0.018))
    h.append(gbox("HaloBase", (0.420, 0.070, 0.360), (0, 0.040, 0), metal, 0.018))
    h.append(gbox("HaloCrown", (0.210, 0.070, 0.190), (0, 1.010, 0), trim, 0.014))
    h.append(gring("HaloVertical", 0.50, 0.034, (0, 0.570, 0), trim, plane="xy",
                   major_seg=12, minor_seg=4, rot=(0, 0, 0)))
    for i, (bx, bz) in enumerate(((0.150, 0.120), (-0.150, 0.120), (0.150, -0.120), (-0.150, -0.120))):
        gbolt(h, f"HaloBolt_{i}", (bx, 0.085, bz), metal, r=0.024, depth=0.030)
    objects.append(finalize(h, "SigilHalo"))
    g = []
    for i, (yy, rr) in enumerate(((0.30, 0.435), (0.58, 0.355), (0.84, 0.275))):
        g.append(gring(f"HaloGlow_{i}", rr, 0.018, (0, yy, 0), glow, plane="xz",
                       major_seg=12, minor_seg=4, rot=((12, -8, 16)[i], 0, 0)))
    g.append(gbox("HaloCore", (0.110, 0.240, 0.110), (0, 0.560, 0), glow, 0.012))
    objects.append(finalize(g, "SigilGlow"))
    cm, cg = crown_details(metal, trim, glow, cy=0.085, radius=0.460, count=12, height=0.180)
    objects.append(finalize(cm, "SigilCrown"))
    objects.append(finalize(cg, "SigilCrownGlow"))
    objects.append(beacon_node((0.0, 1.060, 0.0), 0.085, glow, metal))
    export_asset("dz_boss_sigil_quarantine", "dz_boss_sigil_quarantine.glb", objects,
                 "boss_sigil", 2000, 5000)


def build_sigil_cinder():
    hs.reset_scene()
    metal, trim, glow = sigil_materials((0.36, 0.12, 0.05))
    objects = []
    c = []
    c.append(hs.lathe("ChimneyBase", [(0.400, 0.0), (0.430, 0.050), (0.360, 0.120), (0.260, 0.150)],
                      B((0, 0.0, 0)), mat=trim, segments=8, bevel=0.012))
    c.append(hs.lathe("ChimneyStack", [(0.240, 0.120), (0.225, 0.260), (0.200, 0.520), (0.215, 0.640),
                                       (0.270, 0.700), (0.290, 0.760)],
                      B((0, 0.0, 0)), mat=metal, segments=12, bevel=0.010))
    # crown of six curved prongs around the stack
    for i in range(6):
        a = math.tau * i / 6.0
        px, pz = math.cos(a) * 0.228, math.sin(a) * 0.228
        c.append(gbox(f"CrownProng_{i}", (0.070, 0.270, 0.055), (px, 0.700, pz), metal, 0.010,
                      rot=(math.degrees(math.sin(a)) * 20, 0, -math.degrees(math.cos(a)) * 20)))
        c.append(gbox(f"CrownFoot_{i}", (0.090, 0.070, 0.075),
                      (math.cos(a) * 0.268, 0.640, math.sin(a) * 0.268), trim, 0.010))
    for i in range(4):
        a = math.tau * i / 4.0 + 0.5
        gbolt(c, f"BaseBolt_{i}", (math.cos(a) * 0.360, 0.075, math.sin(a) * 0.360), metal,
              r=0.026, depth=0.030, axis="y")
    for sx in (-1, 1):
        c.append(gcyl(f"VentStub_{sx}", 0.055, 0.150, (sx * 0.285, 0.360, 0), metal, axis="x"))
        c.append(gbox(f"VentBracket_{sx}", (0.060, 0.120, 0.140), (sx * 0.235, 0.360, 0), trim, 0.010))
    objects.append(finalize(c, "SigilChimney"))
    g = []
    g.append(gcyl("ChimneyMaw", 0.205, 0.050, (0, 0.770, 0), glow, vertices=12, bevel=0.008))
    g.append(gcyl("ChimneyThroat", 0.120, 0.030, (0, 0.785, 0), glow, vertices=12, bevel=0.005))
    for i in range(3):
        a = math.tau * i / 3.0 + 0.3
        g.append(gbox(f"EmberVent_{i}", (0.050, 0.160, 0.020), (math.cos(a) * 0.205, 0.360, math.sin(a) * 0.205),
                      glow, 0.004, rot=(0, 0, math.degrees(a))))
    objects.append(finalize(g, "SigilGlow"))
    cm, cg = crown_details(metal, trim, glow, cy=0.090, radius=0.520, count=10, height=0.160)
    objects.append(finalize(cm, "SigilCrown"))
    objects.append(finalize(cg, "SigilCrownGlow"))
    objects.append(beacon_node((0.0, 0.830, 0.0), 0.080, glow, metal))
    export_asset("dz_boss_sigil_cinder", "dz_boss_sigil_cinder.glb", objects,
                 "boss_sigil", 2000, 5000)


def build_sigil_reactor():
    hs.reset_scene()
    metal, trim, glow = sigil_materials((0.16, 0.30, 0.22))
    objects = []
    c = []
    # four-post coil cage
    for i, (px, pz) in enumerate(((0.30, 0.30), (-0.30, 0.30), (0.30, -0.30), (-0.30, -0.30))):
        c.append(gbox(f"CagePost_{i}", (0.070, 1.020, 0.070), (px, 0.510, pz), metal, 0.014))
        c.append(gbox(f"CageFoot_{i}", (0.120, 0.060, 0.120), (px, 0.030, pz), trim, 0.012))
        gbolt(c, f"CageBolt_{i}", (px, 0.980, pz), metal, r=0.026, depth=0.032, axis="y")
    c.append(gbox("CageTop", (0.760, 0.070, 0.760), (0, 1.030, 0), metal, 0.018))
    c.append(gbox("CageBottom", (0.760, 0.070, 0.760), (0, 0.080, 0), metal, 0.018))
    c.append(gbox("CageCrossTop", (0.640, 0.045, 0.070), (0, 1.075, 0), trim, 0.010))
    for i, yy in enumerate((0.290, 0.560, 0.830)):
        c.append(gring(f"Coil_{i}", 0.255, 0.045, (0, yy, 0), trim, plane="xz",
                       major_seg=12, minor_seg=5))
        c.append(gbox(f"CoilBand_{i}", (0.560, 0.050, 0.070), (0, yy, 0), metal, 0.010))
    c.append(gcyl("ReactorPipe", 0.040, 0.240, (-0.440, 0.530, 0.0), metal, axis="y"))
    objects.append(finalize(c, "SigilCoilCage"))
    g = []
    g.append(gcyl("ReactorCore", 0.125, 0.480, (0, 0.550, 0), glow, vertices=12, bevel=0.010))
    for i, yy in enumerate((0.410, 0.700)):
        g.append(gring(f"CoilGlow_{i}", 0.205, 0.020, (0, yy, 0), glow, plane="xz",
                       major_seg=12, minor_seg=4))
    objects.append(finalize(g, "SigilGlow"))
    cm, cg = crown_details(metal, trim, glow, cy=0.085, radius=0.520, count=10, height=0.160)
    objects.append(finalize(cm, "SigilCrown"))
    objects.append(finalize(cg, "SigilCrownGlow"))
    objects.append(beacon_node((0.0, 1.120, 0.0), 0.082, glow, metal))
    export_asset("dz_boss_sigil_reactor", "dz_boss_sigil_reactor.glb", objects,
                 "boss_sigil", 2000, 5000)


def build_sigil_drowned():
    hs.reset_scene()
    metal, trim, glow = sigil_materials((0.14, 0.24, 0.38))
    objects = []
    f = []
    f.append(gbox("SigilBase", (0.640, 0.080, 0.420), (0, 0.040, 0), metal, 0.018))
    f.append(gbox("SigilBaseRim", (0.700, 0.040, 0.470), (0, 0.015, 0), trim, 0.012))
    # three swept fins
    fin_shapes = [
        ([(0.00, 0.00), (0.290, 0.055), (0.235, 0.330), (0.040, 0.190)], -0.180, 0.120),
        ([(0.00, 0.00), (0.360, 0.075), (0.300, 0.430), (0.050, 0.245)], -0.020, 0.190),
        ([(0.00, 0.00), (0.250, 0.050), (0.200, 0.280), (0.040, 0.160)], 0.140, 0.110),
    ]
    for i, (pts, zz, thick) in enumerate(fin_shapes):
        # fin profile in local Y-Z plane: use gplate XY plane rotated about Y 90
        f.append(gplate(f"DrownedFin_{i}", pts, thick, (0.0, 0.070, zz), metal, 0.014,
                        rot=(0, 90.0, 0)))
        f.append(gbox(f"DrownedFinBase_{i}", (thick + 0.080, 0.070, 0.150), (0, 0.095, zz), trim, 0.010))
    # two orb pedestals
    for sx in (-1, 1):
        f.append(gbox(f"OrbPedestal_{sx}", (0.160, 0.200, 0.160), (sx * 0.170, 0.170, -0.130), metal, 0.014))
        f.append(gring(f"OrbCradle_{sx}", 0.105, 0.022, (sx * 0.170, 0.270, -0.130), trim, plane="xz",
                       major_seg=10, minor_seg=4))
        gbolt(f, f"OrbPedestalBolt_{sx}", (sx * 0.170, 0.070, -0.190), metal, r=0.022, depth=0.028)
    objects.append(finalize(f, "SigilFins"))
    o = []
    for sx in (-1, 1):
        o.append(globe(f"DrownedOrb_{sx}", 0.105, (sx * 0.170, 0.355, -0.130), glow, segments=10))
    objects.append(finalize(o, "SigilOrbs"))
    g = []
    for sx in (-1, 1):
        g.append(gring(f"OrbHalo_{sx}", 0.118, 0.014, (sx * 0.170, 0.355, -0.130), glow, plane="xz",
                       major_seg=12, minor_seg=4))
        g.append(gbox(f"FinGlow_{sx}", (0.014, 0.095, 0.150), (sx * 0.100, 0.250, 0.020), glow, 0.004))
    objects.append(finalize(g, "SigilGlow"))
    cm, cg = crown_details(metal, trim, glow, cy=0.085, radius=0.420, count=8, height=0.130)
    objects.append(finalize(cm, "SigilCrown"))
    objects.append(finalize(cg, "SigilCrownGlow"))
    objects.append(beacon_node((0.0, 0.500, -0.130), 0.068, glow, metal))
    export_asset("dz_boss_sigil_drowned", "dz_boss_sigil_drowned.glb", objects,
                 "boss_sigil", 2000, 5000)


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    build_runner_blades()
    build_brute_shoulders()
    build_charger_ram()
    build_harrier_wings()
    build_regenerator_sacs()
    build_elite_crown()
    build_boss_frame()
    build_sigil_quarantine()
    build_sigil_cinder()
    build_sigil_reactor()
    build_sigil_drowned()
    print("DZ_ENEMY_SIGNATURES_DONE")
