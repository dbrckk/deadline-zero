#!/usr/bin/env python3
"""Build Deadline: Zero authored containment-armor overlays for infected enemies.

Run with Blender 4.5:
  blender -b --factory-startup -P tools/blender/build_enemy_armor.py

Two GLBs are produced in enemy rest-pose space, one for the standard zombie rig
and one bulkier kit for the chubby rig (brute/elite/boss). Each rigid piece is
a named mesh node carrying `dz_bone` extras so Godot can attach it to the
Quaternius skeleton through BoneAttachment3D and keep the hard-surface gear
animated with the host.
"""
from __future__ import annotations
import math
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import bpy  # noqa: E402
import dz_hard_surface as hs  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "godot/assets/generated/enemies"
SRC_BASIC = ROOT / "godot/assets/third_party/quaternius/zombie_apocalypse/zombie_basic.gltf"
SRC_CHUBBY = ROOT / "godot/assets/third_party/quaternius/zombie_apocalypse/zombie_chubby.gltf"


def read_joints(path: Path) -> dict:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(path))
    arm = next(o for o in bpy.data.objects if o.type == "ARMATURE")
    joints = {}
    for name in ["Head", "Torso", "Hips", "UpperArm.L", "LowerArm.L",
                 "UpperLeg.L", "LowerLeg.L", "Foot.L"]:
        b = arm.data.bones.get(name)
        if b is None:
            continue
        h = arm.matrix_world @ b.head_local
        t = arm.matrix_world @ b.tail_local
        joints[name] = (tuple(h), tuple(t))
    return joints


def mats():
    armor = hs.material("M_Enemy_Armor", (0.105, 0.115, 0.125), 0.62, 0.48)
    # Straps share the armor material so each rigid piece keeps only two
    # draw surfaces (armor + glow) on mobile instead of three.
    strap = armor
    glow = hs.material("M_Enemy_Glow", (0.45, 0.95, 0.72), 0.0, 0.30,
                       (0.30, 1.0, 0.68), 2.0)
    return armor, strap, glow


def box(parts, name, size, loc, mat, bevel=0.012, rot=(0.0, 0.0, 0.0)):
    parts.append(hs.box(name, size, loc, mat=mat, bevel=bevel, rot=rot))


def cyl(parts, name, radius, depth, loc, mat, axis="x", vertices=10, bevel=0.006):
    rot = {"x": (0.0, math.pi / 2, 0.0), "y": (math.pi / 2, 0.0, 0.0),
           "z": (0.0, 0.0, 0.0)}[axis]
    parts.append(hs.cylinder(name, radius, depth, loc, rot, mat,
                             vertices=vertices, bevel=bevel))


def bolt(parts, name, loc, mat, r=0.015, depth=0.02, axis="y"):
    cyl(parts, name, r, depth, loc, mat, axis=axis, vertices=6, bevel=0.0)


def finish(piece_objs, name, bone):
    obj = hs.join_objects(piece_objs, name)
    obj["dz_bone"] = bone
    obj["dz_bone_role"] = "rigid"
    return obj


def build_kit(asset_id: str, src: Path, bulk: float):
    j = read_joints(src)
    hs.reset_scene()
    armor, strap, glow = mats()
    objects = []

    h = j["Head"][0]
    hy, hz = h[1], h[2]
    # --- head cage / respirator ---
    m, r, g = [], [], []
    box(m, "HelmBrow", (0.44 * bulk, 0.32 * bulk, 0.075 * bulk), (0.0, hy - 0.02, hz + 0.13), armor, 0.014)
    box(m, "HelmJaw", (0.35 * bulk, 0.18 * bulk, 0.10 * bulk), (0.0, hy - 0.10, hz - 0.06), armor, 0.014)
    for sx in (-1, 1):
        box(m, f"HelmCheek_{sx}", (0.065 * bulk, 0.27 * bulk, 0.20 * bulk),
            (sx * 0.205 * bulk, hy, hz + 0.01), armor, 0.012)
        cyl(m, f"HelmPod_{sx}", 0.050 * bulk, 0.055, (sx * 0.245 * bulk, hy, hz + 0.02), armor, axis="x")
        cyl(g, f"HelmPodGlow_{sx}", 0.020 * bulk, 0.018,
            (sx * (0.245 * bulk + 0.034), hy, hz + 0.02), glow, axis="x", vertices=6)
        bolt(m, f"HelmRivet_{sx}", (sx * 0.245 * bulk, hy - 0.07, hz + 0.10), armor, r=0.014, depth=0.022, axis="x")
    box(r, "VisorRecess", (0.30 * bulk, 0.030, 0.060 * bulk), (0.0, hy - 0.225 * bulk, hz + 0.025), strap, 0.006)
    box(g, "VisorSlit", (0.23 * bulk, 0.014, 0.020 * bulk), (0.0, hy - 0.244 * bulk, hz + 0.025), glow, 0.003)
    box(m, "HelmCrest", (0.060, 0.26 * bulk, 0.045), (0.0, hy + 0.02, hz + 0.175), armor, 0.008)
    box(r, "RespiratorHose", (0.060, 0.10, 0.075 * bulk), (0.15 * bulk, hy - 0.19, hz - 0.075), strap, 0.006)
    for i in range(3):
        box(m, f"JawSlat_{i}", (0.060 * bulk, 0.030, 0.080 * bulk),
            (-0.110 * bulk + i * 0.110 * bulk, hy - 0.205 * bulk, hz - 0.095), armor, 0.006)
    box(m, "HelmSpike", (0.045, 0.12 * bulk, 0.045), (0.0, hy + 0.02, hz + 0.215 * bulk), armor, 0.012,
        rot=(math.radians(18), 0.0, 0.0))
    for sx in (-1, 1):
        bolt(m, f"CrestBolt_{sx}", (sx * 0.10 * bulk, hy + 0.02, hz + 0.17), armor, r=0.012, depth=0.016, axis="y")
    objects.append(finish(m + r + g, "EnemyHelmet", "Head"))

    t = j["Torso"][0]
    ty, tz = t[1], t[2]
    # --- torso harness + back pack ---
    m, r, g = [], [], []
    box(m, "ChestPlate", (0.52 * bulk, 0.12, 0.32 * bulk), (0.0, ty - 0.31, tz + 0.05), armor, 0.020)
    box(m, "ChestLower", (0.42 * bulk, 0.105, 0.10 * bulk), (0.0, ty - 0.30, tz - 0.13), armor, 0.014)
    box(m, "BackPlate", (0.48 * bulk, 0.085, 0.30 * bulk), (0.0, ty + 0.20, tz + 0.05), armor, 0.018)
    for sx in (-1, 1):
        box(m, f"ChestRib_{sx}", (0.075 * bulk, 0.24, 0.20 * bulk),
            (sx * 0.255 * bulk, ty - 0.10, tz + 0.04), armor, 0.012)
        box(r, f"HarnessStrap_{sx}", (0.055, 0.18, 0.24 * bulk),
            (sx * 0.15 * bulk, ty + 0.02, tz + 0.24), strap, 0.008, rot=(0.35, 0.0, 0.0))
        bolt(m, f"ChestBolt_{sx}", (sx * 0.18 * bulk, ty - 0.375, tz + 0.11), armor, r=0.016, depth=0.022)
    box(m, "CollarGuard", (0.36 * bulk, 0.13, 0.055), (0.0, ty - 0.04, tz + 0.225), armor, 0.010)
    box(g, "ChestCore", (0.075, 0.020, 0.095), (0.0, ty - 0.378, tz + 0.075), glow, 0.004)
    # containment back module
    box(m, "BackModule", (0.30 * bulk, 0.13, 0.24 * bulk), (0.0, ty + 0.31, tz + 0.10), armor, 0.016)
    for i in range(2):
        cyl(m, f"BackVent_{i}", 0.045 * bulk, 0.07, (0.0, ty + 0.315, tz + 0.03 + i * 0.10 * bulk),
            armor, axis="y", vertices=8)
        cyl(g, f"BackVentGlow_{i}", 0.026 * bulk, 0.020, (0.0, ty + 0.352, tz + 0.03 + i * 0.10 * bulk),
            glow, axis="y", vertices=8)
    for sx in (-1, 1):
        for i in range(2):
            box(m, f"RibPlate_{sx}_{i}", (0.150 * bulk, 0.045, 0.062),
                (sx * 0.235 * bulk, ty - 0.16, tz - 0.09 + i * 0.125), armor, 0.010, rot=(0.0, sx * 0.14, 0.0))
        cyl(m, f"HarnessRing_{sx}", 0.055 * bulk, 0.030, (sx * 0.16 * bulk, ty - 0.195, tz + 0.17), armor,
            axis="y", vertices=10)
        cyl(g, f"HarnessGlow_{sx}", 0.026 * bulk, 0.016, (sx * 0.16 * bulk, ty - 0.222, tz + 0.17), glow,
            axis="y", vertices=8, bevel=0.0)
        box(m, f"TankStrap_{sx}", (0.05, 0.10, 0.26 * bulk), (sx * 0.13 * bulk, ty + 0.30, tz + 0.09), armor, 0.008)
    for i in range(3):
        box(g, f"SpineLed_{i}", (0.035, 0.018, 0.026), (0.0, ty + 0.345, tz - 0.03 + i * 0.075), glow, 0.004)
    objects.append(finish(m + r + g, "EnemyChest", "Torso"))

    hip = j["Hips"][0]
    hipz = hip[2] + 0.065
    m, r, g = [], [], []
    box(m, "BeltFront", (0.46 * bulk, 0.08, 0.085), (0.0, hip[1] - 0.27, hipz), armor, 0.012)
    box(m, "BeltBack", (0.42 * bulk, 0.08, 0.085), (0.0, hip[1] + 0.18, hipz), armor, 0.012)
    for sx in (-1, 1):
        box(m, f"BeltSide_{sx}", (0.075, 0.28, 0.085), (sx * 0.21 * bulk, hip[1] - 0.01, hipz), armor, 0.012)
    box(m, "BeltBuckle", (0.10, 0.045, 0.085), (0.0, hip[1] - 0.325, hipz), armor, 0.010)
    box(g, "BuckleGlow", (0.045, 0.018, 0.032), (0.0, hip[1] - 0.350, hipz), glow, 0.004)
    for sx in (-1, 1):
        box(r, f"BeltPouch_{sx}", (0.10, 0.09, 0.11), (sx * 0.20 * bulk, hip[1] - 0.06, hipz - 0.085), strap, 0.010)
        bolt(m, f"BeltRivet_{sx}", (sx * 0.26 * bulk, hip[1] - 0.27, hipz), armor, r=0.014, depth=0.018, axis="y")
    objects.append(finish(m + r + g, "EnemyBelt", "Hips"))

    ua = j["UpperArm.L"][0]
    la = j["LowerArm.L"][0]
    for tag, sx in (("L", 1), ("R", -1)):
        m, g = [], []
        ax = ua[0] * sx
        box(m, f"ShoulderPad_{tag}", (0.20 * bulk, 0.24 * bulk, 0.105 * bulk),
            (ax + sx * 0.055 * bulk, ua[1] - 0.01, ua[2] + 0.055), armor, 0.016)
        box(m, f"ShoulderRim_{tag}", (0.16 * bulk, 0.20 * bulk, 0.045 * bulk),
            (ax + sx * 0.06 * bulk, ua[1] - 0.01, ua[2] + 0.115), armor, 0.012)
        box(g, f"ShoulderGlow_{tag}", (0.022, 0.14 * bulk, 0.026),
            (ax + sx * 0.155 * bulk, ua[1] - 0.05, ua[2] + 0.065), glow, 0.004)
        box(m, f"ShoulderSpike_{tag}", (0.055, 0.075 * bulk, 0.150),
            (ax + sx * 0.150 * bulk, ua[1] - 0.01, ua[2] + 0.145), armor, 0.010, rot=(0.0, sx * 0.38, 0.0))
        for k in range(2):
            bolt(m, f"ShoulderRivet_{tag}_{k}",
                 (ax + sx * 0.085 * bulk, ua[1] - 0.01 + (k - 0.5) * 0.09 * bulk, ua[2] + 0.145),
                 armor, r=0.012, depth=0.016, axis="y")
        objects.append(finish(m + g, f"EnemyShoulder{tag}", "UpperArm.L" if sx > 0 else "UpperArm.R"))

        m, r, g = [], [], []
        lx = la[0] * sx
        box(m, f"Bracer_{tag}", (0.24 * bulk, 0.16 * bulk, 0.095 * bulk),
            (lx + sx * 0.14, la[1] - 0.01, la[2]), armor, 0.014)
        box(m, f"BracerTop_{tag}", (0.16 * bulk, 0.13 * bulk, 0.045),
            (lx + sx * 0.14, la[1] - 0.01, la[2] + 0.055), armor, 0.010)
        cyl(r, f"WristBand_{tag}", 0.085 * bulk, 0.045, (lx + sx * 0.265, la[1], la[2] + 0.004), strap, axis="x", vertices=8, bevel=0.004)
        box(g, f"BracerGlow_{tag}", (0.13 * bulk, 0.018, 0.018),
            (lx + sx * 0.14, la[1] - 0.10 * bulk, la[2] + 0.015), glow, 0.003)
        for k in range(2):
            box(r, f"BracerStrap_{tag}_{k}", (0.20 * bulk, 0.12 * bulk, 0.026),
                (lx + sx * 0.14, la[1] - 0.01, la[2] - 0.04 + k * 0.08), strap, 0.006)
        objects.append(finish(m + r + g, f"EnemyBracer{tag}", "LowerArm.L" if sx > 0 else "LowerArm.R"))

    ul = j["UpperLeg.L"][0]
    ll = j["LowerLeg.L"][0]
    ft = j["Foot.L"][0]
    for tag, sx in (("L", 1), ("R", -1)):
        m, r, g = [], [], []
        x = ul[0] * sx
        z = ul[2] - 0.07
        box(m, f"ThighPlate_{tag}", (0.17 * bulk, 0.16 * bulk, 0.22 * bulk),
            (x, ul[1] - 0.17, z), armor, 0.014)
        box(g, f"ThighGlow_{tag}", (0.045, 0.018, 0.065), (x, ul[1] - 0.16 * bulk, z + 0.01), glow, 0.004)
        cyl(r, f"ThighStrap_{tag}", 0.112 * bulk, 0.05, (x, ul[1] - 0.01, ul[2] + 0.02), strap, axis="z", vertices=8, bevel=0.004)
        box(r, f"ThighBand_{tag}", (0.185 * bulk, 0.17 * bulk, 0.036), (x, ul[1] - 0.12, ul[2] - 0.17), strap, 0.006)
        box(m, f"ThighHolster_{tag}", (0.055, 0.09, 0.15), (x + sx * 0.105 * bulk, ul[1] - 0.10, ul[2] - 0.13), armor, 0.010)
        objects.append(finish(m + r + g, f"EnemyThigh{tag}", "UpperLeg.L" if sx > 0 else "UpperLeg.R"))

        m, g = [], []
        lx = ll[0] * sx
        box(m, f"KneePad_{tag}", (0.155 * bulk, 0.09, 0.105), (lx, ll[1] - 0.07, ll[2] + 0.02), armor, 0.016)
        box(m, f"ShinPlate_{tag}", (0.16 * bulk, 0.08, 0.23 * bulk),
            (lx, ll[1] - 0.15, ll[2] - 0.08), armor, 0.014)
        box(g, f"ShinGlow_{tag}", (0.032, 0.018, 0.085), (lx, ll[1] - 0.115, ll[2] - 0.08), glow, 0.004)
        box(m, f"ShinFin_{tag}", (0.035, 0.075, 0.19), (lx + sx * 0.095 * bulk, ll[1] - 0.09, ll[2] - 0.09), armor, 0.008,
            rot=(0.0, sx * 0.10, 0.0))
        bolt(m, f"KneeRivet_{tag}", (lx, ll[1] - 0.115, ll[2] + 0.02), armor, r=0.013, depth=0.018, axis="y")
        objects.append(finish(m + g, f"EnemyGreave{tag}", "LowerLeg.L" if sx > 0 else "LowerLeg.R"))

        m, r = [], []
        fx = ft[0] * sx
        box(m, f"BootCap_{tag}", (0.155 * bulk, 0.25, 0.085), (fx, ft[1] - 0.075, ft[2] + 0.035), armor, 0.014)
        box(r, f"BootTread_{tag}", (0.16 * bulk, 0.25, 0.028), (fx, ft[1] - 0.075, ft[2] + 0.005), strap, 0.005)
        box(m, f"HeelBlock_{tag}", (0.12 * bulk, 0.08, 0.075), (fx, ft[1] + 0.035, ft[2] + 0.05), armor, 0.008)
        objects.append(finish(m + r, f"EnemyBoot{tag}", "Foot.L" if sx > 0 else "Foot.R"))

    for obj in objects:
        while obj.data.uv_layers:
            obj.data.uv_layers.remove(obj.data.uv_layers[0])
    tris = hs.tri_budget(objects)
    assert 4200 <= tris <= 6500, f"{asset_id} tris {tris} out of budget"
    hs.export_glb(OUT / f"{asset_id}.glb", objects, asset_id, "enemy_armor")
    print(f"ENEMY_ARMOR {asset_id} tris={tris} nodes={len(objects)}")


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    build_kit("dz_enemy_armor_basic", SRC_BASIC, 1.0)
    build_kit("dz_enemy_armor_chubby", SRC_CHUBBY, 1.32)
    print("DZ_ENEMY_ARMOR_DONE")
