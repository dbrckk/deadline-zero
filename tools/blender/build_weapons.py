#!/usr/bin/env python3
"""Build Deadline: Zero weapon hard-surface models (6 GLB).

Run with Blender 4.5:
  blender -b --factory-startup -P tools/blender/build_weapons.py

Convention: origin at the grip, long axis toward -Z (Godot forward), an empty
named MuzzleSocket sits at the muzzle. Materials: M_Gunmetal, M_Polymer,
M_Accent_Glow. Mesh hook nodes: WeaponGunmetal, WeaponPolymer, WeaponGlow.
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

OUT = Path(__file__).resolve().parents[2] / "godot/assets/generated/weapons"


def B(p):
    """Godot (x right, y up, z backward) -> Blender (x, -z, y)."""
    return (p[0], -p[2], p[1])


def gbox(name, size, loc, mat, bevel=0.012, rot=(0, 0, 0)):
    r = [math.radians(v) for v in rot]
    return hs.box(name, (size[0], size[2], size[1]), B(loc), mat=mat,
                  bevel=bevel, rot=(r[0], -r[2], r[1]))


def gcyl(name, r, depth, loc, mat, axis="z", vertices=12, bevel=0.008, r_top=None):
    rot_g = {"y": (0.0, 0.0, 0.0), "x": (0.0, 0.0, math.pi / 2),
             "z": (math.pi / 2, 0.0, 0.0)}[axis]
    return hs.cylinder(name, r, depth, B(loc), (rot_g[0], -rot_g[2], rot_g[1]),
                       mat, vertices=vertices, bevel=bevel, radius_top=r_top)


def gbolt(parts, name, loc, mat, r=0.011, depth=0.014, axis="x"):
    parts.append(gcyl(name, r, depth, loc, mat, axis=axis, vertices=6, bevel=0.0))


def gpipe(name, points, radius, mat, resolution=2):
    return hs.pipe(name, [B(p) for p in points], radius, mat, resolution=resolution)


def gplate(name, pts, thick, loc, mat, bevel=0.008, rot=(0, 0, 0)):
    n = len(pts)
    half = thick * 0.5
    verts = [(x, half, y) for x, y in pts] + [(x, -half, y) for x, y in pts]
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


def gside(name, pts_zy, thick, loc, mat, bevel=0.009):
    """Extruded convex polygon in local Godot Y-Z plane, thickness along X."""
    n = len(pts_zy)
    half = thick * 0.5
    verts = [(half, -z, y) for z, y in pts_zy] + [(-half, -z, y) for z, y in pts_zy]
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
    r = [math.radians(v) for v in rot] if False else [0.0, 0.0, 0.0]
    obj.location = B(loc)
    obj.rotation_euler = (r[0], -r[2], r[1])
    if mat:
        obj.data.materials.append(mat)
    hs._finish(obj, bevel)
    return obj


def weapon_materials():
    gun = hs.material("M_Gunmetal", (0.115, 0.135, 0.155), 0.82, 0.38)
    poly = hs.material("M_Polymer", (0.040, 0.046, 0.052), 0.05, 0.72)
    glow = hs.material("M_Accent_Glow", (0.95, 0.36, 0.08), 0.0, 0.30,
                       (1.0, 0.36, 0.06), 2.2)
    return gun, poly, glow



def strip_uvs(objects):
    """Materials are untextured; drop UV layers so export stays byte-deterministic."""
    for obj in objects:
        if getattr(obj, "type", None) == "MESH" and obj.data is not None:
            while obj.data.uv_layers:
                obj.data.uv_layers.remove(obj.data.uv_layers[0])


def export_weapon(asset_id, file_name, gun_parts, poly_parts, glow_parts, muzzle):
    gun_obj = hs.join_objects(gun_parts, "WeaponGunmetal")
    poly_obj = hs.join_objects(poly_parts, "WeaponPolymer")
    glow_obj = hs.join_objects(glow_parts, "WeaponGlow")
    socket = bpy.data.objects.new("MuzzleSocket", None)
    socket.empty_display_type = "ARROWS"
    socket.empty_display_size = 0.08
    socket.location = B(muzzle)
    bpy.context.collection.objects.link(socket)
    socket["dz_hook"] = "muzzle"
    strip_uvs([gun_obj, poly_obj, glow_obj])
    tris = hs.tri_budget([gun_obj, poly_obj, glow_obj])
    assert 4200 <= tris <= 7000, f"{asset_id} triangles {tris} out of budget"
    hs.export_glb(OUT / file_name, [gun_obj, poly_obj, glow_obj, socket], asset_id, "weapon")
    return tris


def add_grip(m, p, trigger_parts, metal, poly, glow, x=0.0, z=0.03, y=-0.05):
    """Common pistol grip, trigger housing/guard and trigger seated under the receiver."""
    gy = y + 0.030
    p.append(gbox("Grip", (0.044, 0.145, 0.060), (x, gy, z), poly, 0.012, rot=(-14, 0, 0)))
    p.append(gbox("GripFront", (0.036, 0.092, 0.016), (x, gy + 0.010, z - 0.026), poly, 0.005, rot=(-14, 0, 0)))
    m.append(gbox("GripCap", (0.048, 0.016, 0.066), (x, gy - 0.074, z + 0.020), metal, 0.005, rot=(-14, 0, 0)))
    m.append(gbox("TriggerHousing", (0.040, 0.032, 0.075), (x, 0.020, z - 0.090), metal, 0.006))
    p.append(gbox("TriggerGuardFront", (0.016, 0.096, 0.014), (x, -0.015, z - 0.128), poly, 0.005))
    p.append(gbox("TriggerGuardBottom", (0.016, 0.012, 0.150), (x, -0.062, z - 0.052), poly, 0.005))
    trigger_parts.append(gbox("Trigger", (0.010, 0.058, 0.012), (x, -0.024, z - 0.070), metal, 0.003, rot=(16, 0, 0)))


def add_weapon_details(m, p, g, metal, poly, glow, kind, top_y, half_w, barrel_y, clamp_z,
                       side_z, foregrip=None, extra_plate=True):
    """v3 attachment pack: casing bolts, side rails, vents, foregrip, barrel clamp, glow line."""
    for sx in (-1, 1):
        for i in range(3):
            gbolt(m, f"{kind}CaseBolt_{sx}_{i}", (sx * (half_w + 0.004), top_y - 0.075, side_z + 0.100 - i * 0.085),
                  metal, r=0.009, depth=0.012)
        m.append(gbox(f"{kind}SideRail_{sx}", (0.012, 0.022, 0.230), (sx * (half_w + 0.006), top_y - 0.060, side_z), metal, 0.003))
        for i in range(3):
            p.append(gbox(f"{kind}SideVent_{sx}_{i}", (0.010, 0.030, 0.034),
                          (sx * (half_w + 0.005), top_y - 0.105, side_z + 0.075 - i * 0.070), poly, 0.003))
        if extra_plate:
            m.append(gbox(f"{kind}SidePlate2_{sx}", (0.012, 0.066, 0.150), (sx * (half_w + 0.004), top_y - 0.030, side_z + 0.170), metal, 0.006))
            gbolt(m, f"{kind}PlateBolt_{sx}", (sx * (half_w + 0.010), top_y - 0.030, side_z + 0.170), metal, r=0.009, depth=0.012)
        m.append(gbox(f"{kind}LowerRail_{sx}", (0.012, 0.026, 0.190), (sx * (half_w + 0.006), top_y - 0.100, side_z - 0.020), metal, 0.003))
        for k in range(2):
            gbolt(m, f"{kind}LowerBolt_{sx}_{k}", (sx * (half_w + 0.010), top_y - 0.100, side_z + 0.050 - k * 0.140),
                  metal, r=0.008, depth=0.012)
        m.append(gbox(f"{kind}SideFin_{sx}", (0.011, 0.050, 0.120), (sx * (half_w + 0.004), top_y - 0.015, side_z - 0.160), metal, 0.004))
        m.append(gbox(f"{kind}SideRib_{sx}", (0.010, 0.016, 0.140), (sx * (half_w + 0.005), top_y - 0.050, side_z - 0.090), metal, 0.002))
    m.append(gbox(f"{kind}TopCover", (0.022, 0.014, 0.200), (0.0, top_y + 0.004, side_z), metal, 0.003))
    g.append(gbox(f"{kind}TopLed", (0.012, 0.006, 0.026), (0.0, top_y + 0.014, side_z + 0.060), glow, 0.002))
    m.append(gcyl(f"{kind}SlingBar", 0.011, 0.070, (0.0, top_y - 0.020, side_z + 0.150), metal, axis="x", vertices=8, bevel=0.0))
    g.append(gbox(f"{kind}AmmoLed", (0.008, 0.020, 0.028), (half_w + 0.004, top_y - 0.092, side_z + 0.125), glow, 0.003))
    g.append(gpipe(f"{kind}FeedTube", [(half_w + 0.002, top_y - 0.070, side_z + 0.140),
                                       (half_w + 0.008, top_y - 0.100, side_z + 0.020),
                                       (half_w + 0.002, top_y - 0.085, side_z - 0.100)], 0.007, metal))
    if foregrip is not None:
        fz, fy = foregrip
        m.append(gbox(f"{kind}ForeGrip", (0.044, 0.125, 0.056), (0.0, fy, fz), poly, 0.010, rot=(16, 0, 0)))
        m.append(gcyl(f"{kind}ForeGripCap", 0.024, 0.022, (0.0, fy - 0.062, fz + 0.018), metal, axis="y", vertices=8, bevel=0.0))
    g.append(gpipe(f"{kind}PowerLine", [(half_w - 0.010, top_y - 0.040, side_z + 0.060),
                                        (half_w - 0.004, top_y - 0.095, side_z - 0.035),
                                        (half_w - 0.010, top_y - 0.066, side_z - 0.140)], 0.006, glow))
    if clamp_z is not None:
        m.append(gcyl(f"{kind}BarrelClamp", 0.026, 0.030, (0.0, barrel_y, clamp_z), metal, axis="z", vertices=12, bevel=0.004))
        for sx in (-1, 1):
            gbolt(m, f"{kind}ClampBolt_{sx}", (sx * 0.028, barrel_y, clamp_z), metal, r=0.008, depth=0.012)
    # v17 accessory pack: left laser module, right battery cell, folded backup sight.
    laser_x = -(half_w + 0.016)
    m.append(gbox(f"{kind}LaserBody", (0.022, 0.026, 0.078), (laser_x, top_y - 0.055, side_z + 0.030), metal, 0.004))
    g.append(gbox(f"{kind}LaserLens", (0.008, 0.012, 0.012), (laser_x - 0.006, top_y - 0.055, side_z - 0.012), glow, 0.002))
    cell_x = half_w + 0.016
    m.append(gcyl(f"{kind}SideCell", 0.011, 0.080, (cell_x, top_y - 0.055, side_z + 0.040), metal, axis="z", vertices=8, bevel=0.003))
    for k in range(2):
        m.append(gcyl(f"{kind}CellBand_{k}", 0.013, 0.008, (cell_x, top_y - 0.055, side_z + 0.012 + k * 0.055), poly, axis="z", vertices=8, bevel=0.0))
    m.append(gbox(f"{kind}BackupSightBase", (0.030, 0.014, 0.034), (0.0, top_y + 0.014, side_z - 0.190), metal, 0.003))
    m.append(gcyl(f"{kind}BackupSightRing", 0.012, 0.018, (0.0, top_y + 0.038, side_z - 0.190), metal, axis="z", vertices=8, bevel=0.0))


def build_vanguard():
    hs.reset_scene()
    metal, poly, glow = weapon_materials()
    m, p, g = [], [], []

    # receiver group
    m.append(gbox("VanguardUpper", (0.064, 0.058, 0.300), (0, 0.155, -0.100), metal, 0.010))
    m.append(gbox("VanguardLower", (0.072, 0.092, 0.240), (0, 0.075, -0.060), metal, 0.012))
    p.append(gbox("VanguardEjectionPort", (0.010, 0.036, 0.086), (0.038, 0.142, -0.050), poly, 0.004))
    m.append(gbox("VanguardChargingHandle", (0.032, 0.018, 0.046), (-0.050, 0.150, -0.015), metal, 0.005))
    m.append(gcyl("VanguardChargingKnob", 0.012, 0.032, (-0.068, 0.150, -0.015), metal, axis="x", vertices=6, bevel=0.0))
    p.append(gbox("VanguardLowerPanel", (0.014, 0.052, 0.150), (-0.039, 0.078, -0.080), poly, 0.005))

    # handguard with cooling slots and receiver collar
    m.append(gbox("VanguardBarrelNut", (0.076, 0.098, 0.060), (0, 0.102, -0.210), metal, 0.010))
    m.append(gbox("VanguardHandguard", (0.070, 0.088, 0.260), (0, 0.105, -0.360), metal, 0.012))
    for sy in (-1, 1):
        p.append(gbox(f"VanguardHandPanel_{sy}", (0.010, 0.064, 0.210), (sy * 0.038, 0.105, -0.360), poly, 0.004))
        for i in range(3):
            m.append(gbox(f"VanguardSlot_{sy}_{i}", (0.008, 0.018, 0.140),
                          (sy * 0.044, 0.083 + i * 0.022, -0.360), metal, 0.003))
    # top rail + teeth
    m.append(gbox("VanguardRail", (0.030, 0.018, 0.470), (0, 0.192, -0.220), metal, 0.004))
    for i in range(6):
        m.append(gbox(f"VanguardRailTooth_{i}", (0.032, 0.012, 0.022), (0, 0.206, -0.010 - i * 0.045), metal, 0.003))

    # barrel, gas block, muzzle brake
    m.append(gcyl("VanguardBarrel", 0.015, 0.180, (0, 0.150, -0.580), metal))
    m.append(gcyl("VanguardShroudCollar", 0.025, 0.050, (0, 0.150, -0.505), metal))
    m.append(gbox("VanguardGasBlock", (0.036, 0.062, 0.055), (0, 0.166, -0.470), metal, 0.006))
    m.append(gbox("VanguardBrake", (0.044, 0.044, 0.078), (0, 0.150, -0.675), metal, 0.008))
    for sy in (-1, 1):
        p.append(gbox(f"VanguardBrakeSlot_{sy}", (0.010, 0.016, 0.050), (sy * 0.020, 0.150, -0.675), poly, 0.003))
    m.append(gcyl("VanguardMuzzleRing", 0.021, 0.022, (0, 0.150, -0.722), metal))

    # iron sights
    m.append(gbox("VanguardFrontSight", (0.026, 0.070, 0.030), (0, 0.198, -0.452), metal, 0.005))
    g.append(gbox("VanguardFrontDot", (0.010, 0.012, 0.010), (0, 0.240, -0.452), glow, 0.003))
    m.append(gbox("VanguardRearSight", (0.036, 0.030, 0.048), (0, 0.206, 0.010), metal, 0.005))
    m.append(gcyl("VanguardRearAperture", 0.013, 0.028, (0, 0.226, 0.010), metal, axis="z", vertices=6, bevel=0.0))
    for sx in (-1, 1):
        m.append(gbox(f"VanguardRearWing_{sx}", (0.008, 0.036, 0.030), (sx * 0.018, 0.222, 0.010), metal, 0.003))

    # magazine well + curved magazine (two angled polymer bodies)
    m.append(gbox("VanguardMagWell", (0.078, 0.058, 0.092), (0, 0.030, -0.160), metal, 0.010))
    mag_pts = [(-0.130, 0.040), (-0.205, 0.040), (-0.255, -0.190), (-0.206, -0.212), (-0.168, -0.212)]
    p.append(gside("VanguardMagazine", mag_pts, 0.046, (0, 0, 0), poly, 0.010))
    m.append(gbox("VanguardMagBase", (0.053, 0.020, 0.086), (0, -0.218, -0.224), metal, 0.006, rot=(-20, 0, 0)))

    # grip + trigger
    add_grip(m, p, m, metal, poly, glow)
    # folding stock: hinge, twin bars, cheek pad, butt plate
    m.append(gbox("VanguardStockHinge", (0.052, 0.064, 0.050), (0, 0.100, 0.072), metal, 0.010))
    m.append(gcyl("VanguardStockPin", 0.014, 0.062, (0, 0.132, 0.072), metal, axis="y", vertices=6, bevel=0.0))
    m.append(gbox("VanguardStockUpper", (0.038, 0.040, 0.200), (0, 0.116, 0.182), metal, 0.008))
    m.append(gbox("VanguardStockLower", (0.030, 0.026, 0.160), (0, 0.062, 0.168), metal, 0.006))
    m.append(gbox("VanguardStockStrut", (0.026, 0.026, 0.120), (0, 0.090, 0.246), metal, 0.006, rot=(26, 0, 0)))
    p.append(gbox("VanguardButtPlate", (0.050, 0.130, 0.030), (0, 0.078, 0.286), poly, 0.010))
    p.append(gbox("VanguardCheekPad", (0.040, 0.030, 0.120), (0, 0.148, 0.172), poly, 0.008))
    # bolts
    for sx in (-1, 1):
        for zz in (-0.020, -0.150):
            gbolt(m, f"VanguardBolt_{sx}_{zz}", (sx * 0.036, 0.115, zz), metal)
    # emissive zones
    g.append(gbox("VanguardReceiverStrip", (0.010, 0.014, 0.150), (0.038, 0.104, -0.150), glow, 0.004))
    g.append(gbox("VanguardMagIndicator", (0.008, 0.060, 0.012), (0.0250, -0.090, -0.190), glow, 0.003,
                  rot=(-16, 0, 0)))
    g.append(gbox("VanguardTopIndicator", (0.018, 0.010, 0.034), (0, 0.206, -0.320), glow, 0.003))

    add_weapon_details(m, p, g, metal, poly, glow, "Vanguard", top_y=0.192, half_w=0.035,
                       barrel_y=0.150, clamp_z=-0.545, side_z=-0.330, foregrip=(-0.360, 0.005))
    tris = export_weapon("dz_weapon_vanguard", "dz_weapon_vanguard.glb", m, p, g, (0.0, 0.150, -0.742))
    print(f"WEAPON vanguard tris={tris}")


def build_scatter():
    hs.reset_scene()
    metal, poly, glow = weapon_materials()
    m, p, g = [], [], []

    # heavy receiver
    m.append(gbox("ScatterReceiver", (0.086, 0.142, 0.300), (0, 0.085, -0.080), metal, 0.016))
    m.append(gbox("ScatterReceiverLower", (0.078, 0.062, 0.200), (0, 0.018, -0.060), poly, 0.010))
    for sx in (-1, 1):
        p.append(gbox(f"ScatterReceiverPanel_{sx}", (0.012, 0.092, 0.210), (sx * 0.046, 0.090, -0.080), poly, 0.005))
        for i in range(2):
            gbolt(m, f"ScatterBolt_{sx}_{i}", (sx * 0.048, 0.090, -0.190 + i * 0.200), metal)

    # double tube: barrel + magazine tube with clamps and heat shield
    m.append(gcyl("ScatterBarrel", 0.029, 0.500, (0, 0.136, -0.400), metal))
    m.append(gcyl("ScatterMagTube", 0.025, 0.420, (0, 0.073, -0.360), metal))
    m.append(gbox("ScatterBarrelClamp", (0.064, 0.118, 0.036), (0, 0.105, -0.560), metal, 0.008))
    m.append(gbox("ScatterTopRib", (0.030, 0.018, 0.420), (0, 0.166, -0.290), metal, 0.004))
    for i in range(4):
        m.append(gbox(f"ScatterRibTooth_{i}", (0.034, 0.012, 0.020), (0, 0.180, -0.140 - i * 0.090), metal, 0.003))
    for sx in (-1, 1):
        m.append(gbox(f"ScatterHeatShield_{sx}", (0.010, 0.058, 0.230), (sx * 0.034, 0.136, -0.390), metal, 0.004))
        for i in range(3):
            p.append(gbox(f"ScatterShieldHole_{sx}_{i}", (0.010, 0.016, 0.034),
                          (sx * 0.038, 0.136, -0.320 - i * 0.060), poly, 0.003))

    # ribbed pump forend + action bars
    p.append(gbox("ScatterPump", (0.088, 0.082, 0.180), (0, 0.082, -0.310), poly, 0.014))
    for i in range(4):
        p.append(gbox(f"ScatterPumpRib_{i}", (0.094, 0.088, 0.016), (0, 0.082, -0.248 - i * 0.042), poly, 0.005))
    for sx in (-1, 1):
        m.append(gbox(f"ScatterActionBar_{sx}", (0.012, 0.022, 0.220), (sx * 0.048, 0.082, -0.270), metal, 0.004))

    # ribbed muzzle brake / heat cage
    m.append(gcyl("ScatterBrake", 0.035, 0.120, (0, 0.136, -0.660), metal))
    for i, zz in enumerate((-0.630, -0.680, -0.722)):
        m.append(gcyl(f"ScatterBrakeRib_{i}", 0.041, 0.014, (0, 0.136, zz), metal, bevel=0.004))
    m.append(gcyl("ScatterBrakeCrown", 0.039, 0.030, (0, 0.136, -0.744), metal))
    for sx in (-1, 1):
        p.append(gbox(f"ScatterPort_{sx}", (0.010, 0.016, 0.040), (sx * 0.030, 0.136, -0.700), poly, 0.003))

    # massive stock, recoil pad, comb and shell carrier
    m.append(gbox("ScatterStockWrist", (0.064, 0.135, 0.090), (0, 0.068, 0.085), metal, 0.016))
    m.append(gbox("ScatterStock", (0.070, 0.150, 0.235), (0, 0.052, 0.165), metal, 0.020, rot=(4, 0, 0)))
    p.append(gbox("ScatterStockPanel", (0.078, 0.090, 0.120), (0, 0.048, 0.175), poly, 0.010, rot=(4, 0, 0)))
    p.append(gbox("ScatterComb", (0.060, 0.050, 0.160), (0, 0.128, 0.150), poly, 0.010, rot=(4, 0, 0)))
    p.append(gbox("ScatterRecoilPad", (0.078, 0.172, 0.036), (0, 0.040, 0.290), poly, 0.012, rot=(4, 0, 0)))
    m.append(gbox("ScatterShellHolder", (0.024, 0.078, 0.130), (0.050, 0.092, 0.165), metal, 0.008, rot=(4, 0, 0)))
    for i in range(3):
        zz = 0.123 + i * 0.042
        m.append(gcyl(f"ScatterStockShell_{i}", 0.014, 0.068, (0.064, 0.092, zz), metal, axis="y"))
        g.append(gcyl(f"ScatterStockPrimer_{i}", 0.009, 0.012, (0.064, 0.130, zz), glow, axis="y", vertices=6, bevel=0.0))
    # side shell box on receiver
    m.append(gbox("ScatterShellBox", (0.032, 0.086, 0.136), (-0.060, 0.082, -0.070), metal, 0.010))
    for i in range(2):
        m.append(gcyl(f"ScatterBoxShell_{i}", 0.014, 0.070, (-0.078, 0.084, -0.035 - i * 0.070), metal, axis="y"))
        g.append(gcyl(f"ScatterBoxPrimer_{i}", 0.009, 0.012, (-0.078, 0.122, -0.035 - i * 0.070), glow,
                      axis="y", vertices=6, bevel=0.0))

    # bead sight, trigger group
    g.append(gbox("ScatterBead", (0.014, 0.016, 0.014), (0, 0.184, -0.690), glow, 0.003))
    m.append(gbox("ScatterBeadBase", (0.020, 0.014, 0.030), (0, 0.178, -0.690), metal, 0.004))
    add_grip(m, p, m, metal, poly, glow, z=0.050, y=-0.048)
    g.append(gbox("ScatterReceiverStrip", (0.010, 0.014, 0.120), (0.052, 0.112, -0.030), glow, 0.004))

    add_weapon_details(m, p, g, metal, poly, glow, "Scatter", top_y=0.156, half_w=0.043,
                       barrel_y=0.136, clamp_z=-0.430, side_z=-0.080, foregrip=None)
    tris = export_weapon("dz_weapon_scatter", "dz_weapon_scatter.glb", m, p, g, (0.0, 0.136, -0.762))
    print(f"WEAPON scatter tris={tris}")


def build_rail():
    hs.reset_scene()
    metal, poly, glow = weapon_materials()
    m, p, g = [], [], []

    # breech receiver + side armor plates
    m.append(gbox("RailReceiver", (0.092, 0.142, 0.260), (0, 0.090, -0.020), metal, 0.016))
    for sx in (-1, 1):
        m.append(gbox(f"RailSidePlate_{sx}", (0.012, 0.104, 0.210), (sx * 0.052, 0.090, -0.020), metal, 0.008))
        for i in range(2):
            gbolt(m, f"RailBolt_{sx}_{i}", (sx * 0.060, 0.090, -0.090 + i * 0.150), metal)
    m.append(gbox("RailRearBlock", (0.074, 0.104, 0.052), (0, 0.090, 0.128), metal, 0.010))

    # twin accelerator rails and spacers
    for sx in (-1, 1):
        m.append(gbox(f"RailTwin_{sx}", (0.026, 0.050, 0.720), (sx * 0.046, 0.102, -0.470), metal, 0.008))
        g.append(gbox(f"RailChargeStrip_{sx}", (0.010, 0.012, 0.500), (sx * 0.046, 0.132, -0.500), glow, 0.003))
    for i, zz in enumerate((-0.800, -0.520, -0.240)):
        m.append(gbox(f"RailSpacer_{i}", (0.122, 0.034, 0.036), (0, 0.102, zz), metal, 0.008))
    m.append(gbox("RailSpine", (0.022, 0.028, 0.740), (0, 0.132, -0.500), metal, 0.006))

    # four tight coils (bobine = outer drum + rib + emissive core)
    for i, zz in enumerate((-0.300, -0.430, -0.560, -0.690)):
        m.append(gcyl(f"RailCoil_{i}", 0.068, 0.058, (0, 0.102, zz), metal))
        m.append(gcyl(f"RailCoilRib_{i}", 0.076, 0.016, (0, 0.102, zz), metal, bevel=0.004))
        g.append(gcyl(f"RailCoilCore_{i}", 0.040, 0.022, (0, 0.102, zz), glow, bevel=0.005))
    # muzzle end cap with twin tips
    m.append(gbox("RailEndCap", (0.074, 0.078, 0.048), (0, 0.102, -0.868), metal, 0.010))
    for sx in (-1, 1):
        m.append(gbox(f"RailTip_{sx}", (0.024, 0.034, 0.060), (sx * 0.046, 0.102, -0.912), metal, 0.006))

    # scope: tube, bell, eyepiece, lenses, turrets, mount rings
    m.append(gcyl("RailScopeTube", 0.028, 0.240, (0, 0.218, -0.100), metal))
    m.append(gcyl("RailScopeBell", 0.039, 0.056, (0, 0.218, -0.232), metal))
    m.append(gcyl("RailScopeEyepiece", 0.035, 0.042, (0, 0.218, 0.032), metal))
    g.append(gcyl("RailScopeLens", 0.030, 0.012, (0, 0.218, -0.262), glow, bevel=0.004))
    m.append(gcyl("RailScopeTurretTop", 0.016, 0.038, (0, 0.256, -0.100), metal, axis="y", vertices=6, bevel=0.004))
    m.append(gcyl("RailScopeTurretSide", 0.016, 0.038, (0.042, 0.218, -0.100), metal, axis="x", vertices=6, bevel=0.004))
    for i, zz in enumerate((-0.180, -0.030)):
        m.append(gcyl(f"RailScopeRing_{i}", 0.034, 0.026, (0, 0.218, zz), metal, bevel=0.005))
        m.append(gbox(f"RailScopeMount_{i}", (0.042, 0.064, 0.036), (0, 0.176, zz), metal, 0.008))

    # skeleton precision stock
    m.append(gbox("RailStockUpper", (0.038, 0.032, 0.240), (0, 0.136, 0.228), metal, 0.008))
    m.append(gbox("RailStockLower", (0.030, 0.028, 0.200), (0, 0.046, 0.215), metal, 0.006, rot=(12, 0, 0)))
    m.append(gbox("RailStockStrut", (0.032, 0.150, 0.030), (0, 0.085, 0.318), metal, 0.006))
    p.append(gbox("RailCheekRiser", (0.044, 0.052, 0.150), (0, 0.176, 0.190), poly, 0.010))
    p.append(gbox("RailButtHook", (0.048, 0.176, 0.034), (0, 0.086, 0.344), poly, 0.010))
    p.append(gbox("RailButtPad", (0.040, 0.092, 0.022), (0, 0.078, 0.372), poly, 0.008))

    # folded bipod under the rails
    m.append(gbox("RailBipodMount", (0.056, 0.040, 0.050), (0, 0.072, -0.520), metal, 0.008))
    for sx in (-1, 1):
        m.append(gbox(f"RailBipodLeg_{sx}", (0.014, 0.016, 0.250), (sx * 0.054, 0.050, -0.640), metal, 0.005,
                      rot=(0, 0, sx * 6)))
        m.append(gcyl(f"RailBipodFoot_{sx}", 0.014, 0.024, (sx * 0.066, 0.050, -0.770), metal, vertices=6, bevel=0.0))

    # side capacitor pack and cables
    m.append(gbox("RailCapacitor", (0.032, 0.078, 0.155), (-0.064, 0.088, 0.005), metal, 0.010))
    g.append(gbox("RailCapacitorStrip", (0.010, 0.022, 0.115), (-0.084, 0.088, 0.005), glow, 0.003))
    for sx in (-1, 1):
        m.append(gpipe(f"RailCable_{sx}", [(sx * 0.064, 0.078, -0.070), (sx * 0.076, 0.070, -0.220),
                                           (sx * 0.066, 0.092, -0.380)], 0.010, metal))

    add_grip(m, p, m, metal, poly, glow, z=0.055, y=-0.040)
    g.append(gbox("RailAmmoIndicator", (0.034, 0.012, 0.012), (0, 0.168, 0.070), glow, 0.003))

    add_weapon_details(m, p, g, metal, poly, glow, "Rail", top_y=0.161, half_w=0.046,
                       barrel_y=0.102, clamp_z=-0.190, side_z=-0.020, foregrip=None)
    tris = export_weapon("dz_weapon_rail", "dz_weapon_rail.glb", m, p, g, (0.0, 0.102, -0.952))
    print(f"WEAPON rail tris={tris}")


def build_inferno():
    hs.reset_scene()
    metal, poly, glow = weapon_materials()
    m, p, g = [], [], []

    # receiver + side plates + heat shield
    m.append(gbox("InfernoReceiver", (0.078, 0.124, 0.250), (0, 0.086, -0.060), metal, 0.014))
    for sx in (-1, 1):
        m.append(gbox(f"InfernoSidePlate_{sx}", (0.010, 0.090, 0.190), (sx * 0.044, 0.086, -0.060), metal, 0.006))
        for i in range(2):
            gbolt(m, f"InfernoBolt_{sx}_{i}", (sx * 0.050, 0.090, -0.130 + i * 0.140), metal)

    # ringed fuel bottle with tapered ends, collars, valve and wheel
    m.append(gcyl("InfernoTank", 0.082, 0.300, (0, 0.048, 0.205), metal))
    m.append(gcyl("InfernoTankFrontCap", 0.035, 0.070, (0, 0.048, 0.028), metal, r_top=0.082))
    m.append(gcyl("InfernoTankRearCap", 0.082, 0.060, (0, 0.048, 0.385), metal, r_top=0.032))
    for i, zz in enumerate((0.095, 0.205, 0.315)):
        m.append(gcyl(f"InfernoTankCollar_{i}", 0.088, 0.030, (0, 0.048, zz), metal, bevel=0.006))
    g.append(gcyl("InfernoTankStripe", 0.086, 0.014, (0, 0.048, 0.150), glow, bevel=0.004))
    m.append(gcyl("InfernoTankValve", 0.022, 0.062, (0, 0.142, 0.070), metal, axis="y", vertices=6, bevel=0.0))
    m.append(gcyl("InfernoTankWheel", 0.046, 0.016, (0, 0.182, 0.070), metal, axis="y", bevel=0.005))
    m.append(gbox("InfernoTankCradle", (0.090, 0.040, 0.230), (0, -0.026, 0.200), metal, 0.010))

    # braided hose from tank front to lance with clamps
    m.append(gpipe("InfernoHose", [(0, 0.030, 0.000), (0, -0.040, -0.190), (0, 0.020, -0.400),
                                   (0, 0.086, -0.520)], 0.022, metal))
    for zz, yy in ((0.000, 0.030), (-0.520, 0.086)):
        m.append(gcyl(f"InfernoHoseClamp_{zz}", 0.029, 0.030, (0, yy, zz), metal, axis="y", vertices=6, bevel=0.0))

    # lance barrel + perforated heat shroud
    m.append(gcyl("InfernoLance", 0.026, 0.480, (0, 0.125, -0.420), metal))
    m.append(gbox("InfernoShroud", (0.062, 0.062, 0.270), (0, 0.125, -0.405), metal, 0.008))
    for i in range(3):
        p.append(gbox(f"InfernoShroudSlot_{i}", (0.068, 0.014, 0.040), (0, 0.125, -0.310 - i * 0.070), poly, 0.004))
    # annular nozzle: ring, collar, orbit jets, glow orifice
    m.append(gcyl("InfernoNozzleBody", 0.046, 0.070, (0, 0.125, -0.690), metal))
    m.append(gcyl("InfernoNozzleRing", 0.058, 0.026, (0, 0.125, -0.728), metal, bevel=0.006))
    g.append(gcyl("InfernoNozzleCore", 0.020, 0.034, (0, 0.125, -0.726), glow, bevel=0.005))
    for i in range(6):
        a = math.tau * i / 6.0
        m.append(gcyl(f"InfernoJet_{i}", 0.008, 0.046, (math.cos(a) * 0.032, 0.125 + math.sin(a) * 0.032, -0.742),
                      metal, vertices=6, bevel=0.0))

    # pilot light (veilleuse) under the muzzle with cage bars
    m.append(gbox("InfernoPilotBlock", (0.032, 0.044, 0.060), (0, 0.066, -0.630), metal, 0.007))
    m.append(gcyl("InfernoPilotTube", 0.010, 0.070, (0, 0.066, -0.690), metal, vertices=6, bevel=0.0))
    g.append(gbox("InfernoPilotFlame", (0.018, 0.022, 0.022), (0, 0.066, -0.730), glow, 0.004))
    for sx in (-1, 1):
        m.append(gbox(f"InfernoPilotCage_{sx}", (0.006, 0.030, 0.050), (sx * 0.018, 0.066, -0.700), metal, 0.002))

    # carry handle
    m.append(gbox("InfernoHandleBar", (0.028, 0.024, 0.250), (0, 0.222, -0.130), metal, 0.008))
    for i, zz in enumerate((-0.020, -0.240)):
        m.append(gbox(f"InfernoHandleRiser_{i}", (0.026, 0.048, 0.032), (0, 0.194, zz), metal, 0.006))

    # fuel gauge dial, igniter box, rear grip and butt rest
    m.append(gcyl("InfernoGaugeBody", 0.038, 0.026, (-0.060, 0.102, -0.015), metal, axis="x"))
    g.append(gcyl("InfernoGaugeFace", 0.027, 0.012, (-0.076, 0.102, -0.015), glow, axis="x", bevel=0.004))
    m.append(gbox("InfernoIgniter", (0.032, 0.052, 0.072), (0.056, 0.100, -0.100), metal, 0.008))
    g.append(gbox("InfernoIgniterLED", (0.010, 0.016, 0.030), (0.074, 0.120, -0.100), glow, 0.003))
    add_grip(m, p, m, metal, poly, glow, z=0.035, y=-0.045)
    p.append(gbox("InfernoButtRest", (0.062, 0.110, 0.032), (0, 0.080, 0.442), poly, 0.010))
    m.append(gbox("InfernoButtStrut", (0.036, 0.034, 0.070), (0, 0.085, 0.405), metal, 0.006))

    add_weapon_details(m, p, g, metal, poly, glow, "Inferno", top_y=0.148, half_w=0.039,
                       barrel_y=0.125, clamp_z=-0.565, side_z=-0.060, foregrip=None)
    tris = export_weapon("dz_weapon_inferno", "dz_weapon_inferno.glb", m, p, g, (0.0, 0.125, -0.760))
    print(f"WEAPON inferno tris={tris}")


def build_cryo():
    hs.reset_scene()
    metal, poly, glow = weapon_materials()
    m, p, g = [], [], []

    # receiver
    m.append(gbox("CryoReceiver", (0.082, 0.132, 0.260), (0, 0.092, -0.040), metal, 0.014))
    for sx in (-1, 1):
        p.append(gbox(f"CryoSidePanel_{sx}", (0.012, 0.094, 0.200), (sx * 0.047, 0.092, -0.040), poly, 0.005))
        for i in range(2):
            gbolt(m, f"CryoBolt_{sx}_{i}", (sx * 0.054, 0.092, -0.110 + i * 0.150), metal)

    # twin frosted tanks with domed ends, collars, frost strips and valves
    for sx in (-1, 1):
        tx = sx * 0.072
        m.append(gcyl(f"CryoTank_{sx}", 0.056, 0.300, (tx, 0.070, 0.090), metal))
        m.append(gcyl(f"CryoTankFrontCap_{sx}", 0.024, 0.056, (tx, 0.070, -0.088), metal, r_top=0.056))
        m.append(gcyl(f"CryoTankRearCap_{sx}", 0.056, 0.056, (tx, 0.070, 0.268), metal, r_top=0.022))
        m.append(gcyl(f"CryoTankCollar_{sx}", 0.062, 0.028, (tx, 0.070, 0.140), metal, bevel=0.005))
        g.append(gbox(f"CryoTankFrost_{sx}", (0.012, 0.080, 0.020), (tx + sx * 0.052, 0.070, 0.060), glow, 0.004))
        m.append(gcyl(f"CryoTankValve_{sx}", 0.018, 0.036, (tx, 0.070, -0.126), metal, axis="y", vertices=6, bevel=0.0))

    # cooling fin stack, barrel, diffuser nozzle
    for i in range(4):
        m.append(gcyl(f"CryoFin_{i}", 0.068, 0.014, (0, 0.120, -0.250 - i * 0.045), metal, bevel=0.004))
    m.append(gcyl("CryoBarrel", 0.031, 0.560, (0, 0.120, -0.400), metal))
    m.append(gcyl("CryoDiffuser", 0.064, 0.120, (0, 0.120, -0.715), metal, r_top=0.034))
    m.append(gcyl("CryoNozzleRing", 0.068, 0.030, (0, 0.120, -0.775), metal, bevel=0.006))
    g.append(gcyl("CryoNozzleGlow", 0.040, 0.016, (0, 0.120, -0.778), glow, bevel=0.004))
    for sx in (-1, 1):
        p.append(gbox(f"CryoNozzleVent_{sx}", (0.012, 0.018, 0.062), (sx * 0.052, 0.120, -0.700), poly, 0.004))

    # feed pipes from tanks to receiver
    for sx in (-1, 1):
        m.append(gpipe(f"CryoFeed_{sx}", [(sx * 0.072, 0.070, 0.180), (sx * 0.052, 0.092, 0.100),
                                          (sx * 0.030, 0.100, 0.020)], 0.012, metal))

    # manometer on the left side of the receiver
    m.append(gcyl("CryoManometerBody", 0.040, 0.028, (-0.060, 0.110, 0.010), metal, axis="x"))
    g.append(gcyl("CryoManometerFace", 0.029, 0.012, (-0.078, 0.110, 0.010), glow, axis="x", bevel=0.004))
    p.append(gbox("CryoManometerNeedle", (0.008, 0.044, 0.008), (-0.088, 0.120, 0.010), poly, 0.002, rot=(0, 0, 0)))

    # top rail + rear aperture, compact stock with padded butt
    m.append(gbox("CryoTopRail", (0.026, 0.016, 0.220), (0, 0.170, -0.100), metal, 0.004))
    for i in range(4):
        m.append(gbox(f"CryoRailTooth_{i}", (0.028, 0.012, 0.022), (0, 0.184, -0.020 - i * 0.050), metal, 0.003))
    m.append(gbox("CryoRearSight", (0.032, 0.032, 0.040), (0, 0.186, 0.030), metal, 0.005))
    g.append(gbox("CryoFrontSightDot", (0.010, 0.014, 0.010), (0, 0.192, -0.400), glow, 0.003))
    m.append(gbox("CryoStockStrut", (0.034, 0.032, 0.100), (0, 0.128, 0.292), metal, 0.006, rot=(-12, 0, 0)))
    p.append(gbox("CryoCheekRest", (0.046, 0.042, 0.130), (0, 0.164, 0.255), poly, 0.009))
    p.append(gbox("CryoButtPad", (0.052, 0.140, 0.034), (0, 0.060, 0.345), poly, 0.012))

    add_grip(m, p, m, metal, poly, glow, z=0.055, y=-0.044)
    g.append(gbox("CryoStatusStrip", (0.010, 0.014, 0.110), (0.055, 0.118, -0.100), glow, 0.004))

    add_weapon_details(m, p, g, metal, poly, glow, "Cryo", top_y=0.158, half_w=0.041,
                       barrel_y=0.120, clamp_z=-0.565, side_z=-0.040, foregrip=(-0.460, 0.040))
    tris = export_weapon("dz_weapon_cryo", "dz_weapon_cryo.glb", m, p, g, (0.0, 0.120, -0.792))
    print(f"WEAPON cryo tris={tris}")


def build_arc():
    hs.reset_scene()
    metal, poly, glow = weapon_materials()
    m, p, g = [], [], []

    # receiver + side plates
    m.append(gbox("ArcReceiver", (0.086, 0.130, 0.260), (0, 0.086, -0.020), metal, 0.015))
    for sx in (-1, 1):
        m.append(gbox(f"ArcSidePlate_{sx}", (0.010, 0.094, 0.190), (sx * 0.048, 0.086, -0.020), metal, 0.006))
        for i in range(2):
            gbolt(m, f"ArcBolt_{sx}_{i}", (sx * 0.054, 0.092, -0.090 + i * 0.140), metal)

    # coil cage frame
    for sx in (-1, 1):
        m.append(gbox(f"ArcFrameSide_{sx}", (0.014, 0.022, 0.560), (sx * 0.082, 0.130, -0.450), metal, 0.005))
    m.append(gbox("ArcFrameTop", (0.030, 0.016, 0.560), (0, 0.196, -0.450), metal, 0.005))
    m.append(gbox("ArcFrameBottom", (0.030, 0.016, 0.560), (0, 0.064, -0.450), metal, 0.005))
    m.append(gbox("ArcSpine", (0.026, 0.032, 0.540), (0, 0.130, -0.440), metal, 0.006))

    # three copper coils: drum + winding ring + glowing core
    for i, zz in enumerate((-0.280, -0.430, -0.580)):
        m.append(gcyl(f"ArcCoil_{i}", 0.064, 0.070, (0, 0.130, zz), metal))
        for sy in (-1, 1):
            m.append(gcyl(f"ArcCoilWind_{i}_{sy}", 0.072, 0.016, (0, 0.130, zz + sy * 0.022), metal, bevel=0.004))
        g.append(gcyl(f"ArcCoilCore_{i}", 0.036, 0.032, (0, 0.130, zz), glow, bevel=0.005))
    for i, zz in enumerate((-0.355, -0.505)):
        m.append(gcyl(f"ArcInsulator_{i}", 0.058, 0.020, (0, 0.130, zz), poly))

    # twin discharge prongs on insulator bases with glowing points
    for sx in (-1, 1):
        m.append(gcyl(f"ArcProngBase_{sx}", 0.030, 0.038, (sx * 0.040, 0.130, -0.655), poly))
        m.append(gcyl(f"ArcProng_{sx}", 0.005, 0.225, (sx * 0.040, 0.130, -0.785), metal, r_top=0.019))
        g.append(gbox(f"ArcProngTip_{sx}", (0.014, 0.014, 0.028), (sx * 0.040, 0.130, -0.892), glow, 0.004))

    # rear capacitor bank
    for i, (cx, cy, cz) in enumerate(((-0.055, 0.070, 0.185), (0.055, 0.070, 0.185), (0.0, 0.160, 0.165))):
        m.append(gcyl(f"ArcCapacitor_{i}", 0.036, 0.150, (cx, cy, cz), metal))
        m.append(gcyl(f"ArcCapacitorBand_{i}", 0.040, 0.018, (cx, cy, cz - 0.030), metal, bevel=0.004))
        g.append(gcyl(f"ArcCapacitorGlow_{i}", 0.030, 0.012, (cx, cy, cz + 0.078), glow, bevel=0.004))
    m.append(gbox("ArcRearCap", (0.132, 0.116, 0.036), (0, 0.090, 0.288), metal, 0.010))
    m.append(gbox("ArcRearGrip", (0.050, 0.060, 0.100), (0, 0.090, 0.340), poly, 0.012))

    # cables from capacitor bank to the coils
    for sx in (-1, 1):
        m.append(gpipe(f"ArcCable_{sx}", [(sx * 0.056, 0.080, 0.110), (sx * 0.086, 0.074, -0.080),
                                          (sx * 0.080, 0.104, -0.270)], 0.011, metal))

    # optic with lit rear lens
    m.append(gbox("ArcOpticBase", (0.044, 0.028, 0.120), (0, 0.176, 0.030), metal, 0.006))
    m.append(gbox("ArcOpticHousing", (0.052, 0.050, 0.095), (0, 0.212, 0.030), metal, 0.010))
    g.append(gcyl("ArcOpticLens", 0.018, 0.012, (0, 0.212, 0.082), glow, bevel=0.004))
    m.append(gbox("ArcOpticHood", (0.056, 0.014, 0.050), (0, 0.240, 0.020), metal, 0.004))

    add_grip(m, p, m, metal, poly, glow, z=0.055, y=-0.042)
    g.append(gbox("ArcStatusStrip", (0.010, 0.014, 0.100), (0.054, 0.114, -0.060), glow, 0.004))
    g.append(gbox("ArcTopIndicator", (0.020, 0.010, 0.030), (0, 0.198, -0.150), glow, 0.003))

    add_weapon_details(m, p, g, metal, poly, glow, "Arc", top_y=0.151, half_w=0.043,
                       barrel_y=0.130, clamp_z=None, side_z=-0.020, foregrip=None)
    tris = export_weapon("dz_weapon_arc", "dz_weapon_arc.glb", m, p, g, (0.0, 0.130, -0.910))
    print(f"WEAPON arc tris={tris}")


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    build_vanguard()
    build_scatter()
    build_rail()
    build_inferno()
    build_cryo()
    build_arc()
    print("DZ_WEAPONS_DONE")
