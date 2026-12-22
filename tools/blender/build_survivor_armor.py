#!/usr/bin/env python3
"""Build Deadline: Zero survivor armor overlays (4 GLB).

Run with Blender 4.5:
  blender -b --factory-startup -P tools/blender/build_survivor_armor.py

Geometry is authored in the rest-pose space of
godot/assets/third_party/quaternius/zombie_apocalypse/player_matt.gltf
(Blender axes: +X = character left, -Y = front, +Z = up, T-pose arms along X),
so the exported GLB overlays the imported survivor at rest pose. Every rigid
piece is a separate named hook node carrying a `dz_bone` extra (exact
player_matt bone name) plus `dz_bone_role`; soft scarf/hood pieces carry
`dz_bone` + `dz_secondary_bone` (2-bone weight contract).
Materials: M_Armor_Main, M_Rubber, M_Accent_Glow.
"""
from __future__ import annotations
import math
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import bpy  # noqa: E402
import dz_hard_surface as hs  # noqa: E402

OUT = Path(__file__).resolve().parents[2] / "godot/assets/generated/actors"


def armor_materials():
    main = hs.material("M_Armor_Main", (0.075, 0.105, 0.125), 0.78, 0.36)
    rubber = hs.material("M_Rubber", (0.022, 0.024, 0.028), 0.0, 0.86)
    glow = hs.material("M_Accent_Glow", (0.55, 0.88, 0.98), 0.0, 0.30,
                       (0.50, 0.88, 1.0), 2.0)
    return main, rubber, glow


def bbox(parts, name, size, loc, mat, bevel=0.014, rot=(0, 0, 0)):
    r = [math.radians(v) for v in rot]
    parts.append(hs.box(name, size, loc, mat=mat, bevel=bevel, rot=(r[0], r[1], r[2])))


def bcyl(parts, name, r, depth, loc, mat, axis="z", vertices=12, bevel=0.008, r_top=None):
    rot = {"z": (0.0, 0.0, 0.0), "x": (0.0, math.pi / 2, 0.0),
           "y": (math.pi / 2, 0.0, 0.0)}[axis]
    parts.append(hs.cylinder(name, r, depth, loc, rot, mat, vertices=vertices,
                             bevel=bevel, radius_top=r_top))


def hexbolt(parts, name, loc, mat, r=0.017, depth=0.02, axis="z"):
    bcyl(parts, name, r, depth, loc, mat, axis=axis, vertices=6, bevel=0.0)


def dome_lathe(name, profile, loc, mat, segments=12, scale=(1.0, 1.0, 1.0)):
    obj = hs.lathe(name, profile, loc, mat=mat, segments=segments, bevel=0.008)
    obj.scale = scale
    return obj



def strip_uvs(objects):
    """Materials are untextured; drop UV layers so export stays byte-deterministic."""
    for obj in objects:
        if getattr(obj, "type", None) == "MESH" and obj.data is not None:
            while obj.data.uv_layers:
                obj.data.uv_layers.remove(obj.data.uv_layers[0])


def piece(objs, name, bone, secondary=None, kind="rigid"):
    obj = hs.join_objects(objs, name)
    obj["dz_bone"] = bone
    obj["dz_bone_role"] = kind
    if secondary:
        obj["dz_secondary_bone"] = secondary
    return obj


# ---------------------------------------------------------------------------
# Shared piece builders (Blender rest-pose coordinates)
# ---------------------------------------------------------------------------
def helmet_shell(m, main, scale=1.0, base=1.02, segments=12):
    prof = [(0.235, 0.0), (0.295, 0.055), (0.322, 0.14), (0.318, 0.25),
            (0.276, 0.35), (0.190, 0.43), (0.095, 0.475), (0.0, 0.495)]
    prof = [(r * scale, z * scale) for r, z in prof]
    return dome_lathe("HelmetDome", prof, (0, 0.10, base), main, segments=segments,
                      scale=(1.0, 0.88, 1.0))


def ear_pods(m, g, main, glow, y=0.10, z=1.235, r=0.075, x=0.300, glow_dot=True):
    for sx in (-1, 1):
        bcyl(m, f"EarPod_{sx}", r, 0.060, (sx * x, y, z), main, axis="x")
        if glow_dot:
            bcyl(g, f"EarGlow_{sx}", r * 0.40, 0.020, (sx * (x + r * 0.62), y, z), glow, axis="x",
                 vertices=6, bevel=0.0)


def make_shoulder(m, g, sx, main, glow, style):
    tag = "L" if sx > 0 else "R"
    if style == "heavy":
        bbox(m, f"ShoulderBase_{tag}", (0.26, 0.34, 0.11), (sx * 0.30, 0.13, 0.955), main, 0.016,
             rot=(0, sx * -10, 0))
        bbox(m, f"ShoulderMid_{tag}", (0.23, 0.29, 0.075), (sx * 0.315, 0.13, 1.020), main, 0.014,
             rot=(0, sx * -12, 0))
        bbox(m, f"ShoulderTop_{tag}", (0.16, 0.22, 0.06), (sx * 0.325, 0.12, 1.075), main, 0.012,
             rot=(0, sx * -14, 0))
        bbox(g, f"ShoulderEdge_{tag}", (0.035, 0.24, 0.030), (sx * 0.405, 0.13, 0.985), glow, 0.006,
             rot=(0, sx * -10, 0))
        hexbolt(m, f"ShoulderBolt_{tag}", (sx * 0.30, 0.13, 1.095), main, r=0.022, depth=0.026)
    elif style == "medium":
        bbox(m, f"ShoulderPlate_{tag}", (0.22, 0.30, 0.095), (sx * 0.30, 0.13, 0.965), main, 0.016,
             rot=(0, sx * -10, 0))
        bbox(m, f"ShoulderUpper_{tag}", (0.16, 0.24, 0.055), (sx * 0.315, 0.13, 1.025), main, 0.012,
             rot=(0, sx * -12, 0))
        bbox(g, f"ShoulderEdge_{tag}", (0.032, 0.20, 0.026), (sx * 0.385, 0.13, 0.995), glow, 0.005,
             rot=(0, sx * -10, 0))
        hexbolt(m, f"ShoulderBolt_{tag}", (sx * 0.30, 0.13, 1.045), main, r=0.018, depth=0.022)
    elif style == "light":
        bbox(m, f"ShoulderCap_{tag}", (0.19, 0.27, 0.08), (sx * 0.295, 0.13, 0.955), main, 0.014,
             rot=(0, sx * -12, 0))
        bbox(g, f"ShoulderEdge_{tag}", (0.028, 0.16, 0.022), (sx * 0.365, 0.13, 0.970), glow, 0.005,
             rot=(0, sx * -12, 0))
    else:  # cloth cap with a small plate
        bbox(m, f"ShoulderWrap_{tag}", (0.20, 0.30, 0.075), (sx * 0.285, 0.13, 0.945), main, 0.014,
             rot=(0, sx * -8, 0))
        bbox(m, f"ShoulderStrap_{tag}", (0.05, 0.26, 0.035), (sx * 0.345, 0.13, 0.975), main, 0.008,
             rot=(0, sx * -10, 0))


def make_forearm(m, g, sx, main, rubber, glow):
    tag = "L" if sx > 0 else "R"
    bbox(m, f"ForearmTop_{tag}", (0.245, 0.150, 0.052), (sx * 0.600, 0.152, 0.972), main, 0.014)
    bbox(m, f"ForearmFront_{tag}", (0.225, 0.045, 0.135), (sx * 0.600, 0.066, 0.890), main, 0.012)
    bbox(m, f"ElbowCap_{tag}", (0.105, 0.175, 0.080), (sx * 0.445, 0.150, 0.985), main, 0.016)
    bcyl(m, f"ForearmStrap_{tag}", 0.118, 0.034, (sx * 0.540, 0.150, 0.890), rubber, axis="x", vertices=6, bevel=0.0)
    bcyl(m, f"WristCuff_{tag}", 0.105, 0.045, (sx * 0.705, 0.150, 0.890), rubber, axis="x", vertices=6, bevel=0.0)
    bbox(g, f"ForearmGlow_{tag}", (0.140, 0.018, 0.014), (sx * 0.600, 0.100, 1.000), glow, 0.004)
    hexbolt(m, f"ForearmBolt_{tag}", (sx * 0.445, 0.150, 1.030), main, r=0.018, depth=0.022, axis="z")


def make_thigh(m, main, glow, sx):
    tag = "L" if sx > 0 else "R"
    bbox(m, f"ThighPlate_{tag}", (0.165, 0.060, 0.210), (sx * 0.145, 0.005, 0.415), main, 0.014)
    bcyl(m, f"ThighStrap_{tag}", 0.128, 0.030, (sx * 0.145, 0.140, 0.495), main, axis="z", vertices=6, bevel=0.0)
    bbox(m, f"ThighMark_{tag}", (0.060, 0.018, 0.014), (sx * 0.145, -0.030, 0.470), glow, 0.004)


def make_greave(m, g, sx, main, rubber, glow):
    tag = "L" if sx > 0 else "R"
    bbox(m, f"KneePad_{tag}", (0.175, 0.085, 0.125), (sx * 0.140, 0.020, 0.305), main, 0.020)
    bbox(m, f"ShinPlate_{tag}", (0.155, 0.060, 0.235), (sx * 0.140, 0.022, 0.150), main, 0.014)
    bbox(m, f"CalfPlate_{tag}", (0.150, 0.050, 0.180), (sx * 0.140, 0.212, 0.135), main, 0.012)
    bcyl(m, f"GreaveStrap_{tag}", 0.110, 0.030, (sx * 0.138, 0.125, 0.080), rubber, axis="z", vertices=6, bevel=0.0)
    bbox(g, f"ShinGlow_{tag}", (0.028, 0.016, 0.095), (sx * 0.140, -0.026, 0.165), glow, 0.004)


def make_boot(m, sx, main, glow):
    tag = "L" if sx > 0 else "R"
    bbox(m, f"ToeCap_{tag}", (0.165, 0.105, 0.072), (sx * 0.140, -0.060, 0.052), main, 0.014)


def make_pouch(m, g, sx, main, rubber, glow, tag):
    bbox(m, f"PouchBody_{tag}", (0.130, 0.080, 0.135), (sx * 0.170, -0.045, 0.545), main, 0.016)
    bbox(m, f"PouchFlap_{tag}", (0.142, 0.092, 0.050), (sx * 0.170, -0.045, 0.600), rubber, 0.010)
    bcyl(g, f"PouchSnap_{tag}", 0.015, 0.016, (sx * 0.170, -0.084, 0.580), glow, axis="y", vertices=6, bevel=0.0)


# ---------------------------------------------------------------------------
# Hero-specific helmets
# ---------------------------------------------------------------------------
def helmet_rook(m, r, g, main, rubber, glow):
    m.append(helmet_shell(m, main, scale=1.0, base=1.02))
    bbox(m, "BrowPlate", (0.470, 0.100, 0.075), (0, -0.135, 1.305), main, 0.016)
    bbox(m, "BrowTempleL", (0.080, 0.240, 0.070), (0.232, -0.020, 1.298), main, 0.012)
    bbox(m, "BrowTempleR", (0.080, 0.240, 0.070), (-0.232, -0.020, 1.298), main, 0.012)
    bbox(r, "VisorRecess", (0.405, 0.058, 0.092), (0, -0.172, 1.236), rubber, 0.010)
    bbox(g, "VisorSlit", (0.300, 0.018, 0.020), (0, -0.207, 1.238), glow, 0.004)
    ear_pods(m, g, main, glow)
    bbox(m, "CheekL", (0.078, 0.200, 0.165), (0.240, -0.020, 1.100), main, 0.014)
    bbox(m, "CheekR", (0.078, 0.200, 0.165), (-0.240, -0.020, 1.100), main, 0.014)
    bbox(m, "Crest", (0.078, 0.340, 0.055), (0, 0.030, 1.500), main, 0.010)
    # sealed filter canister on the right cheek
    bcyl(m, "FilterCan", 0.058, 0.105, (-0.150, -0.245, 1.055), main, axis="y")
    bcyl(m, "FilterCap", 0.046, 0.026, (-0.150, -0.305, 1.055), main, axis="y", vertices=6, bevel=0.0)
    for i in range(2):
        bbox(r, f"FilterSlat_{i}", (0.075, 0.014, 0.012), (-0.150, -0.322, 1.032 + i * 0.024), rubber, 0.003)
    hexbolt(m, "HelmetBolt", (0.318, 0.100, 1.330), main, r=0.018, depth=0.022, axis="x")
    # Rear shell detail: the camera sees the survivor from behind, so the
    # occipital plating, nape guard and vents carry the AAA silhouette read.
    bbox(m, "RearCrest", (0.070, 0.290, 0.060), (0, 0.170, 1.400), main, 0.010, rot=(18, 0, 0))
    bbox(m, "OccipitalPlate", (0.340, 0.085, 0.210), (0, 0.240, 1.175), main, 0.014)
    bbox(m, "NapeGuard", (0.390, 0.135, 0.085), (0, 0.245, 1.050), main, 0.012)
    bbox(m, "RearTempleL", (0.055, 0.170, 0.185), (0.205, 0.170, 1.205), main, 0.010, rot=(0, 0, -8))
    bbox(m, "RearTempleR", (0.055, 0.170, 0.185), (-0.205, 0.170, 1.205), main, 0.010, rot=(0, 0, 8))
    for sx in (-1, 1):
        bcyl(m, f"RearVent_{sx}", 0.040, 0.060, (sx * 0.120, 0.296, 1.245), main, axis="y", vertices=8)
        bcyl(g, f"RearVentGlow_{sx}", 0.018, 0.016, (sx * 0.120, 0.328, 1.245), glow, axis="y", vertices=6, bevel=0.0)
        hexbolt(m, f"NapeBolt_{sx}", (sx * 0.150, 0.318, 1.055), main, r=0.014, depth=0.018, axis="y")


def helmet_vesper(m, r, g, main, rubber, glow):
    m.append(helmet_shell(m, main, scale=0.98, base=1.03))
    bbox(m, "BrowCenter", (0.470, 0.095, 0.062), (0, -0.138, 1.315), main, 0.014)
    bbox(m, "NoseBridge", (0.078, 0.095, 0.165), (0, -0.200, 1.236), main, 0.012)
    bbox(r, "VisorLeft", (0.165, 0.055, 0.080), (0.136, -0.182, 1.236), rubber, 0.008)
    bbox(r, "VisorRight", (0.165, 0.055, 0.080), (-0.136, -0.182, 1.236), rubber, 0.008)
    bbox(g, "VisorSlitL", (0.132, 0.016, 0.018), (0.136, -0.212, 1.240), glow, 0.004)
    bbox(g, "VisorSlitR", (0.132, 0.016, 0.018), (-0.136, -0.212, 1.240), glow, 0.004)
    ear_pods(m, g, main, glow, r=0.062, x=0.292)
    bbox(m, "CheekL", (0.070, 0.185, 0.150), (0.232, -0.020, 1.105), main, 0.013)
    bbox(m, "CheekR", (0.070, 0.185, 0.150), (-0.232, -0.020, 1.105), main, 0.013)
    bbox(m, "TempleFinL", (0.032, 0.300, 0.115), (0.300, 0.060, 1.330), main, 0.012, rot=(-25, 0, 0))
    bbox(m, "TempleFinR", (0.032, 0.300, 0.115), (-0.300, 0.060, 1.330), main, 0.012, rot=(-25, 0, 0))
    bbox(r, "ChinScarfMount", (0.220, 0.090, 0.075), (0, -0.190, 1.055), rubber, 0.010)
    hexbolt(m, "HelmetBolt", (0.306, 0.100, 1.300), main, r=0.016, depth=0.020, axis="x")


def helmet_anvil(m, r, g, main, rubber, glow):
    m.append(helmet_shell(m, main, scale=1.05, base=1.010))
    bbox(m, "BrowPlate", (0.500, 0.120, 0.095), (0, -0.140, 1.315), main, 0.020)
    bbox(m, "BrowTempleL", (0.092, 0.250, 0.086), (0.248, -0.010, 1.305), main, 0.016)
    bbox(m, "BrowTempleR", (0.092, 0.250, 0.086), (-0.248, -0.010, 1.305), main, 0.016)
    bbox(r, "VisorRecess", (0.405, 0.060, 0.068), (0, -0.196, 1.238), rubber, 0.009)
    bbox(g, "VisorSlit", (0.300, 0.018, 0.020), (0, -0.230, 1.240), glow, 0.004)
    bbox(m, "JawGuard", (0.505, 0.175, 0.150), (0, -0.115, 1.025), main, 0.022)
    bbox(m, "ChinBar", (0.360, 0.070, 0.075), (0, -0.220, 1.030), main, 0.012)
    for i in range(2):
        bbox(r, f"Grille_{i}", (0.026, 0.030, 0.090), (-0.105 + i * 0.070, -0.232, 1.040), rubber, 0.006)
    bbox(m, "JawSideL", (0.085, 0.225, 0.155), (0.262, -0.020, 1.050), main, 0.016)
    bbox(m, "JawSideR", (0.085, 0.225, 0.155), (-0.262, -0.020, 1.050), main, 0.016)
    bcyl(m, "EarPodL", 0.090, 0.072, (0.315, 0.100, 1.240), main, axis="x")
    bcyl(m, "EarPodR", 0.090, 0.072, (-0.315, 0.100, 1.240), main, axis="x")
    bbox(m, "NeckGuard", (0.490, 0.120, 0.150), (0, 0.315, 1.070), main, 0.018)
    hexbolt(m, "TempleRivet", (0.326, 0.090, 1.315), main, r=0.026, depth=0.030, axis="x")
    bbox(g, "JawStatus", (0.040, 0.016, 0.014), (0.170, -0.200, 1.090), glow, 0.004)


def helmet_wraith(m, r, g, main, rubber, glow):
    m.append(helmet_shell(m, main, scale=0.96, base=1.035))
    bbox(m, "MaskPlate", (0.310, 0.078, 0.285), (0, -0.188, 1.145), main, 0.016)
    bbox(m, "MaskSideL", (0.062, 0.180, 0.205), (0.168, -0.130, 1.160), main, 0.013)
    bbox(m, "MaskSideR", (0.062, 0.180, 0.205), (-0.168, -0.130, 1.160), main, 0.013)
    bbox(r, "EyeRecess", (0.265, 0.036, 0.058), (0, -0.232, 1.245), rubber, 0.008)
    bbox(g, "EyeSlit", (0.205, 0.016, 0.016), (0, -0.252, 1.245), glow, 0.004)
    for i, (fx, fz) in enumerate(((0.088, 1.155), (-0.088, 1.155), (0.088, 1.060), (-0.088, 1.060))):
        bcyl(m, f"BreathFilter_{i}", 0.040, 0.085, (fx, -0.245, fz), main, axis="y")
        bcyl(m, f"BreathFilterCap_{i}", 0.029, 0.020, (fx, -0.298, fz), main, axis="y", vertices=6, bevel=0.0)
        if i == 0:
            bbox(g, f"FilterGlow_{i}", (0.018, 0.012, 0.014), (fx + 0.032, -0.262, fz + 0.028), glow, 0.003)


def hood_wraith(m, rubber, main):
    # soft cowl + draped hood: weighted to Head with Neck secondary (2 groups max)
    m.append(dome_lathe("HoodCowl", [(0.270, 0.0), (0.328, 0.055), (0.322, 0.130),
                                     (0.235, 0.190), (0.105, 0.225), (0.0, 0.238)],
                        (0, 0.105, 1.315), rubber, segments=8, scale=(1.0, 0.94, 1.0)))
    bbox(m, "HoodBackDrape", (0.420, 0.095, 0.400), (0, 0.360, 1.165), rubber, 0.020, rot=(-10, 0, 0))
    bbox(m, "HoodSideL", (0.105, 0.270, 0.360), (0.292, 0.140, 1.160), rubber, 0.018, rot=(0, 0, 8))
    bbox(m, "HoodSideR", (0.105, 0.270, 0.360), (-0.292, 0.140, 1.160), rubber, 0.018, rot=(0, 0, -8))


def scarf_vesper(m, rubber, main, glow):
    # short scarf/cowl: soft, weighted Head + Neck
    m.append(hs.lathe("ScarfRoll", [(0.205, 0.0), (0.278, 0.030), (0.288, 0.085), (0.230, 0.130)],
                      (0, 0.105, 0.945), mat=rubber, segments=10, bevel=0.008))
    bbox(m, "ScarfTailA", (0.210, 0.070, 0.300), (-0.080, 0.345, 0.860), rubber, 0.016, rot=(12, 0, 4))
    bbox(m, "ScarfTailB", (0.160, 0.060, 0.210), (-0.110, 0.400, 0.720), rubber, 0.014, rot=(18, 0, 8))
    bbox(m, "ScarfKnot", (0.130, 0.075, 0.095), (-0.085, 0.270, 0.970), rubber, 0.014)
    bbox(m, "ScarfGlow", (0.024, 0.016, 0.024), (-0.085, 0.310, 0.985), glow, 0.003)


# ---------------------------------------------------------------------------
# Torso, belt and pouch builders
# ---------------------------------------------------------------------------
def chest_builder(hero, m, r, g, main, rubber, glow):
    if hero == "anvil":
        bbox(m, "ChestCenter", (0.390, 0.095, 0.300), (0, -0.005, 0.870), main, 0.024)
        bbox(m, "ChestSideL", (0.215, 0.085, 0.265), (0.255, 0.025, 0.870), main, 0.018, rot=(0, 0, 30))
        bbox(m, "ChestSideR", (0.215, 0.085, 0.265), (-0.255, 0.025, 0.870), main, 0.018, rot=(0, 0, -30))
        bbox(m, "CollarGuard", (0.530, 0.130, 0.105), (0, 0.020, 0.998), main, 0.020)
        bbox(m, "SternumRidge", (0.070, 0.060, 0.260), (0, -0.048, 0.885), main, 0.012)
        bbox(m, "AbdomenPlate", (0.360, 0.090, 0.095), (0, 0.010, 0.735), main, 0.016)
        bbox(m, "AbdomenLame", (0.320, 0.085, 0.080), (0, 0.015, 0.650), main, 0.014)
        for sx in (-1, 1):
            bbox(m, f"ChestRib_{sx}", (0.075, 0.250, 0.210), (sx * 0.315, 0.145, 0.855), main, 0.014)
            hexbolt(m, f"ChestBolt_{sx}", (sx * 0.185, -0.055, 0.900), main, r=0.022, depth=0.026, axis="y")
        bbox(g, "ChestCore", (0.050, 0.022, 0.110), (0, -0.060, 0.900), glow, 0.006)
        bcyl(r, "NeckSeal", 0.160, 0.120, (0, 0.115, 0.995), rubber, axis="z", vertices=6, bevel=0.0)
    elif hero == "wraith":
        bbox(m, "ChestCenter", (0.300, 0.062, 0.235), (0, -0.002, 0.880), main, 0.018)
        bbox(m, "ChestSideL", (0.170, 0.058, 0.215), (0.205, 0.020, 0.880), main, 0.014, rot=(0, 0, 32))
        bbox(m, "ChestSideR", (0.170, 0.058, 0.215), (-0.205, 0.020, 0.880), main, 0.014, rot=(0, 0, -32))
        bbox(m, "ChestLower", (0.270, 0.058, 0.085), (0, 0.008, 0.745), main, 0.014)
        bbox(m, "CollarPlate", (0.360, 0.090, 0.065), (0, 0.020, 0.990), main, 0.012)
        bbox(m, "Bandolier", (0.075, 0.050, 0.390), (0.030, -0.030, 0.855), rubber, 0.010, rot=(0, 32, 0))
        for i in range(2):
            bbox(m, f"BandolierCell_{i}", (0.060, 0.055, 0.070), (0.135 - i * 0.075, -0.050, 0.960 - i * 0.060),
                 main, 0.010, rot=(0, 32, 0))
        bbox(g, "ChestCore", (0.036, 0.020, 0.080), (0, -0.042, 0.885), glow, 0.005)
        bcyl(r, "NeckSeal", 0.145, 0.110, (0, 0.115, 0.995), rubber, axis="z", vertices=6, bevel=0.0)
    else:
        thick = 0.075 if hero == "rook" else 0.066
        bbox(m, "ChestCenter", (0.340, thick, 0.255), (0, -0.002, 0.870), main, 0.020, rot=(-4, 0, 0))
        bbox(m, "ChestSideL", (0.200, thick, 0.235), (0.240, 0.022, 0.870), main, 0.016, rot=(0, 0, 30))
        bbox(m, "ChestSideR", (0.200, thick, 0.235), (-0.240, 0.022, 0.870), main, 0.016, rot=(0, 0, -30))
        bbox(m, "CollarPlate", (0.440, 0.095, 0.070), (0, 0.020, 0.992), main, 0.014)
        bbox(m, "AbdomenPlate", (0.330, 0.078, 0.090), (0, 0.008, 0.735), main, 0.014)
        bbox(m, "AbdomenLame", (0.290, 0.078, 0.075), (0, 0.014, 0.652), main, 0.012)
        for sx in (-1, 1):
            bbox(m, f"ChestRib_{sx}", (0.062, 0.235, 0.195), (sx * 0.295, 0.140, 0.850), main, 0.012)
            hexbolt(m, f"ChestBolt_{sx}", (sx * 0.170, -0.050, 0.935), main, r=0.016, depth=0.020, axis="y")
        bbox(g, "ChestCore", (0.036, 0.020, 0.090), (0, -0.048, 0.885), glow, 0.005)
        bcyl(r, "NeckSeal", 0.150, 0.115, (0, 0.115, 0.995), rubber, axis="z", vertices=6, bevel=0.0)
        if hero == "rook":
            bbox(m, "ChestLampHousing", (0.085, 0.050, 0.065), (-0.150, -0.052, 0.955), main, 0.010)
            bbox(g, "ChestLamp", (0.060, 0.018, 0.036), (-0.150, -0.082, 0.955), glow, 0.004)
            bbox(r, "ChestStrapL", (0.060, 0.185, 0.060), (0.170, 0.240, 0.975), rubber, 0.010, rot=(20, 0, 0))
            bbox(r, "ChestStrapR", (0.060, 0.185, 0.060), (-0.170, 0.240, 0.975), rubber, 0.010, rot=(20, 0, 0))
        else:  # vesper: asymmetric strap and vent slits
            bbox(r, "ChestStrap", (0.070, 0.050, 0.360), (0.010, -0.044, 0.855), rubber, 0.010, rot=(0, 34, 0))
            bbox(g, "ChestVent", (0.028, 0.018, 0.070), (0.105, -0.048, 0.800), glow, 0.004)


def back_builder(hero, m, g, main, rubber, glow):
    if hero == "anvil":
        bbox(m, "BackPlate", (0.500, 0.085, 0.330), (0, 0.380, 0.860), main, 0.022)
        bbox(m, "BackSpine", (0.080, 0.060, 0.350), (0, 0.432, 0.860), main, 0.012)
        bbox(m, "BackLower", (0.360, 0.070, 0.100), (0, 0.365, 0.690), main, 0.014)
    elif hero == "wraith":
        bbox(m, "BackPlate", (0.360, 0.060, 0.280), (0, 0.372, 0.865), main, 0.018)
        bbox(m, "BackSpine", (0.060, 0.050, 0.300), (0, 0.415, 0.865), main, 0.010)
    else:
        bbox(m, "BackPlate", (0.450, 0.070, 0.300), (0, 0.376, 0.860), main, 0.020)
        bbox(m, "BackSpine", (0.070, 0.052, 0.310), (0, 0.422, 0.860), main, 0.012)
    for i in range(1):
        bbox(g, f"BackVent_{i}", (0.230 - i * 0.040, 0.016, 0.016), (0, 0.452 if hero != "wraith" else 0.442,
                                                                      0.925 - i * 0.055), glow, 0.004)
    for sx in (-1, 1):
        bbox(m, f"BackStrap_{sx}", (0.065, 0.180, 0.060), (sx * 0.170, 0.285, 0.985), rubber, 0.010, rot=(-20, 0, 0))
        hexbolt(m, f"BackBolt_{sx}", (sx * 0.165, 0.452 if hero != "wraith" else 0.442, 0.790), main,
                r=0.016, depth=0.020, axis="y")


def belt_builder(hero, m, g, main, rubber, glow):
    bbox(m, "BeltFront", (0.430, 0.062, 0.078), (0, -0.006, 0.600), main, 0.012)
    bbox(m, "BeltBack", (0.410, 0.062, 0.078), (0, 0.302, 0.600), main, 0.012)
    bbox(m, "BeltSideL", (0.062, 0.300, 0.078), (0.238, 0.148, 0.600), main, 0.012)
    bbox(m, "BeltSideR", (0.062, 0.300, 0.078), (-0.238, 0.148, 0.600), main, 0.012)
    bbox(m, "Buckle", (0.115, 0.040, 0.090), (0, -0.040, 0.600), main, 0.010)
    bbox(g, "BuckleGlow", (0.048, 0.018, 0.032), (0, -0.062, 0.600), glow, 0.004)
    if hero == "anvil":
        bbox(m, "HipPlateL", (0.070, 0.240, 0.170), (0.285, 0.140, 0.545), main, 0.014)
        bbox(m, "HipPlateR", (0.070, 0.240, 0.170), (-0.285, 0.140, 0.545), main, 0.014)


# ---------------------------------------------------------------------------
# Assemble an armor asset
# ---------------------------------------------------------------------------
def build_armor(hero, shoulder_style, soft_kind):
    hs.reset_scene()
    main, rubber, glow = armor_materials()
    objects = []

    # helmet
    m, r, g = [], [], []
    {"rook": helmet_rook, "vesper": helmet_vesper, "anvil": helmet_anvil, "wraith": helmet_wraith}[hero](m, r, g, main, rubber, glow)
    objects.append(piece(m + r + g, "Helmet", "Head"))

    # soft piece (Vesper scarf / Wraith hood)
    if soft_kind == "scarf":
        sm = []
        scarf_vesper(sm, rubber, main, glow)
        objects.append(piece(sm, "Scarf", "Head", secondary="Neck", kind="soft"))
    elif soft_kind == "hood":
        hm = []
        hood_wraith(hm, rubber, main)
        objects.append(piece(hm, "Hood", "Head", secondary="Neck", kind="soft"))

    # chest + back
    m, r, g = [], [], []
    chest_builder(hero, m, r, g, main, rubber, glow)
    objects.append(piece(m + r + g, "ChestPlate", "Torso"))
    m, g, r = [], [], []
    back_builder(hero, m, g, main, rubber, glow)
    objects.append(piece(m + g + r, "BackPlate", "Torso"))

    # belt + pouches
    m, g, r = [], [], []
    belt_builder(hero, m, g, main, rubber, glow)
    objects.append(piece(m + g + r, "Belt", "Hips"))
    for tag, sx in (("L", 1), ("R", -1)):
        m, g = [], []
        make_pouch(m, g, sx, main, rubber, glow, tag)
        objects.append(piece(m + g, f"Pouch{tag}", "Hips"))

    # shoulders
    for tag, sx in (("L", 1), ("R", -1)):
        m, g = [], []
        make_shoulder(m, g, sx, main, glow, shoulder_style)
        objects.append(piece(m + g, f"Shoulder{tag}", "UpperArm.L" if sx > 0 else "UpperArm.R"))

    # forearms
    for tag, sx in (("L", 1), ("R", -1)):
        m, g = [], []
        make_forearm(m, g, sx, main, rubber, glow)
        objects.append(piece(m + g, f"Forearm{tag}", "LowerArm.L" if sx > 0 else "LowerArm.R"))

    # thighs, greaves, boots
    for tag, sx in (("L", 1), ("R", -1)):
        m, g = [], []
        make_thigh(m, main, glow, sx)
        objects.append(piece(m + g, f"Thigh{tag}", "UpperLeg.L" if sx > 0 else "UpperLeg.R"))
        m, g = [], []
        make_greave(m, g, sx, main, rubber, glow)
        objects.append(piece(m + g, f"Greave{tag}", "LowerLeg.L" if sx > 0 else "LowerLeg.R"))
        m, g = [], []
        make_boot(m, sx, main, glow)
        objects.append(piece(m + g, f"Boot{tag}", "Foot.L" if sx > 0 else "Foot.R"))

    strip_uvs(objects)
    tris = hs.tri_budget(objects)
    assert 1500 <= tris <= 4500, f"dz_survivor_armor_{hero} triangles {tris} out of budget"
    asset_id = f"dz_survivor_armor_{hero}"
    hs.export_glb(OUT / f"{asset_id}.glb", objects, asset_id, "survivor_armor")
    print(f"ARMOR {hero} tris={tris} nodes={len(objects)}")


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    build_armor("rook", "medium", None)
    build_armor("vesper", "light", "scarf")
    build_armor("anvil", "heavy", None)
    build_armor("wraith", "cloth", "hood")
    print("DZ_SURVIVOR_ARMOR_DONE")
