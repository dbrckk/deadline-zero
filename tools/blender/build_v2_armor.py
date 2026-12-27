#!/usr/bin/env python3
"""Build full MPFB2-space body armor kits for survivor v2 characters."""
from __future__ import annotations
import math
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import bpy  # noqa: E402
import dz_hard_surface as hs  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "godot/assets/generated/actors"
HEROES = ["rook", "vesper", "anvil", "wraith"]


def mats(hero: str):
    main = hs.material("M_Armor_Main", (0.075, 0.105, 0.125), 0.78, 0.36)
    rubber = hs.material("M_Rubber", (0.022, 0.024, 0.028), 0.0, 0.86)
    color = {
        "rook": (0.50, 0.88, 1.0),
        "vesper": (0.42, 1.0, 0.72),
        "anvil": (1.0, 0.62, 0.24),
        "wraith": (0.72, 0.56, 1.0),
    }[hero]
    glow = hs.material("M_Accent_Glow", (0.35, 0.50, 0.58), 0.0, 0.30, color, 2.0)
    return main, rubber, glow


def finish(parts, name, bone):
    obj = hs.join_objects(parts, name)
    obj["dz_bone"] = bone
    obj["dz_bone_role"] = "rigid"
    return obj


def add_to_bone(objects, bone, parts):
    for i, obj in enumerate(objects):
        if obj["dz_bone"] == bone:
            joined = hs.join_objects([obj] + parts, obj.name)
            joined["dz_bone"] = bone
            joined["dz_bone_role"] = "rigid"
            objects[i] = joined
            return joined
    raise SystemExit(f"BONE_NOT_FOUND {bone}")


def decorate_hero(hero, objects, main, rubber, glow):
    def bolt(prefix, loc, mat=main, r=0.011, d=0.016, rot=(0.0, 0.0, 0.0)):
        return hs.cylinder(prefix, r, d, loc, rot, mat, vertices=6, bevel=0.0)

    # --- Torso: layered keel plate, vents, harness, pack, conduits -------------------
    t = [hs.box("TorsoKeel", (0.150, 0.052, 0.250), (0.0, -0.172, 1.240), mat=main, bevel=0.012),
         hs.box("HarnessStrapL", (0.052, 0.030, 0.330), (0.135, -0.168, 1.265), mat=rubber, bevel=0.006,
                rot=(0.0, 0.0, math.radians(-9))),
         hs.box("HarnessStrapR", (0.052, 0.030, 0.330), (-0.135, -0.168, 1.265), mat=rubber, bevel=0.006,
                rot=(0.0, 0.0, math.radians(9))),
         hs.box("SternumLamp", (0.034, 0.018, 0.026), (0.0, -0.204, 1.322), mat=glow, bevel=0.004)]
    for sx in (-1, 1):
        for i in range(2):
            t.append(hs.box(f"ChestVent_{sx}_{i}", (0.066, 0.018, 0.014),
                            (sx * 0.118, -0.158, 1.130 + i * 0.036), mat=rubber, bevel=0.003))
        t.append(hs.pipe(f"ChestCable_{sx}", [(sx * 0.150, -0.110, 1.390), (sx * 0.172, -0.164, 1.290),
                                              (sx * 0.132, -0.170, 1.190)], 0.010, rubber))
        for zz in (1.170, 1.320):
            t.append(bolt(f"ChestBolt_{sx}_{zz}", (sx * 0.104, -0.196, zz)))
    t.append(hs.box("PackSpine", (0.060, 0.070, 0.300), (0.0, 0.226, 1.250), mat=main, bevel=0.010))
    t.append(hs.cylinder("PackAntenna", 0.008, 0.200, (0.092, 0.205, 1.520), mat=main, vertices=6, bevel=0.002))
    t.append(hs.box("PackAntennaTip", (0.020, 0.020, 0.018), (0.092, 0.205, 1.628), mat=glow, bevel=0.004))
    add_to_bone(objects, "Torso", t)

    # --- Hips: dump pouches, canisters, thigh rig, buckle bolts ----------------------
    h = [hs.box("HipPlateFront", (0.120, 0.036, 0.086), (0.0, -0.146, 0.910), mat=main, bevel=0.008),
         hs.cylinder("BeltCanisterL", 0.030, 0.110, (0.150, 0.100, 0.900), (0.0, 0.0, 0.0), main, vertices=8, bevel=0.006),
         hs.cylinder("BeltCanisterR", 0.030, 0.110, (-0.150, 0.100, 0.900), (0.0, 0.0, 0.0), main, vertices=8, bevel=0.006),
         hs.box("BeltCanisterCapL", (0.044, 0.044, 0.016), (0.150, 0.100, 0.962), mat=glow, bevel=0.004),
         hs.box("BeltCanisterCapR", (0.044, 0.044, 0.016), (-0.150, 0.100, 0.962), mat=glow, bevel=0.004)]
    for sx in (-1, 1):
        h.append(hs.box(f"HipPouch_{sx}", (0.100, 0.080, 0.090), (sx * 0.150, -0.090, 0.860), mat=rubber, bevel=0.008))
        h.append(bolt(f"BeltBolt_{sx}", (sx * 0.060, -0.146, 0.915)))
    add_to_bone(objects, "Hips", h)

    for tag, sx in (("L", 1), ("R", -1)):
        bone_arm = "UpperArm.L" if sx > 0 else "UpperArm.R"
        arm = [hs.box(f"PauldronLayer_{tag}", (0.150, 0.200, 0.062), (sx * 0.252, 0.0, 1.512), mat=main, bevel=0.010,
                      rot=(0.0, math.radians(sx * -16), 0.0)),
               hs.box(f"PauldronEdge_{tag}", (0.128, 0.170, 0.030), (sx * 0.262, 0.0, 1.546), mat=rubber, bevel=0.006,
                      rot=(0.0, math.radians(sx * -16), 0.0)),
               hs.box(f"PauldronLamp_{tag}", (0.026, 0.052, 0.020), (sx * 0.300, -0.070, 1.470), mat=glow, bevel=0.004)]
        for yy in (-0.070, 0.070):
            arm.append(bolt(f"PauldronBolt_{tag}_{yy}", (sx * 0.304, yy, 1.462),
                            rot=(0.0, math.radians(sx * 90), 0.0)))
        add_to_bone(objects, bone_arm, arm)

        bone_fore = "LowerArm.L" if sx > 0 else "LowerArm.R"
        fore = [hs.box(f"BracerRail_{tag}", (0.030, 0.116, 0.200), (sx * 0.408, -0.070, 1.145), mat=rubber, bevel=0.006),
                hs.box(f"BracerDisplay_{tag}", (0.012, 0.060, 0.070), (sx * 0.444, -0.030, 1.150), mat=glow, bevel=0.003)]
        for i in range(2):
            fore.append(hs.box(f"BracerVent_{tag}_{i}", (0.022, 0.080, 0.012),
                               (sx * 0.398, 0.010, 1.105 + i * 0.060), mat=rubber, bevel=0.003))
        for zz in (1.070, 1.220):
            fore.append(bolt(f"BracerBolt_{tag}_{zz}", (sx * 0.440, -0.070, zz),
                             rot=(0.0, math.radians(sx * 90), 0.0)))
        fore.append(hs.box(f"GauntletShell_{tag}", (0.130, 0.180, 0.110), (sx * 0.545, -0.312, 1.010),
                           mat=main, bevel=0.014, rot=(-0.55, 0.0, math.radians(sx * 6))))
        fore.append(hs.box(f"GauntletKnuckle_{tag}", (0.112, 0.052, 0.046), (sx * 0.552, -0.398, 0.975),
                           mat=rubber, bevel=0.005, rot=(-0.55, 0.0, math.radians(sx * 6))))
        fore.append(hs.box(f"GauntletGlow_{tag}", (0.016, 0.082, 0.026), (sx * 0.610, -0.332, 1.012),
                           mat=glow, bevel=0.003, rot=(-0.55, 0.0, math.radians(sx * 6))))
        add_to_bone(objects, bone_fore, fore)

        bone_thigh = "UpperLeg.L" if sx > 0 else "UpperLeg.R"
        thigh = [hs.box(f"ThighStrap_{tag}", (0.130, 0.128, 0.044), (sx * 0.122, -0.052, 0.700), mat=rubber, bevel=0.008)]
        for zz in (0.640, 0.850):
            thigh.append(bolt(f"ThighBolt_{tag}_{zz}", (sx * 0.174, -0.116, zz),
                              rot=(math.radians(90), 0.0, 0.0)))
        add_to_bone(objects, bone_thigh, thigh)

        bone_shin = "LowerLeg.L" if sx > 0 else "LowerLeg.R"
        shin = [hs.box(f"GreaveFin_{tag}", (0.026, 0.090, 0.210), (sx * 0.180, -0.052, 0.345), mat=main, bevel=0.008,
                       rot=(0.0, math.radians(sx * 4), 0.0)),
                hs.box(f"KneeStrap_{tag}", (0.140, 0.132, 0.036), (sx * 0.124, -0.050, 0.628), mat=rubber, bevel=0.007)]
        for i in range(1):
            shin.append(hs.cylinder(f"ShinVent_{tag}_{i}", 0.018, 0.020, (sx * 0.140, -0.112, 0.270),
                                    (math.pi / 2, 0.0, 0.0), rubber, vertices=8, bevel=0.0))
        add_to_bone(objects, bone_shin, shin)

        bone_foot = "Foot.L" if sx > 0 else "Foot.R"
        foot = [hs.box(f"BootTread_{tag}", (0.130, 0.230, 0.026), (sx * 0.135, -0.075, 0.014), mat=rubber, bevel=0.005),
                hs.box(f"BootToeGlow_{tag}", (0.060, 0.012, 0.014), (sx * 0.135, -0.176, 0.062), mat=glow, bevel=0.003)]
        add_to_bone(objects, bone_foot, foot)


def build_hero(hero: str) -> None:
    hs.reset_scene()
    main, rubber, glow = mats(hero)
    objects = []
    m, r, g = [], [], []
    m.append(hs.box("ChestFront", (0.340, 0.105, 0.300), (0.0, -0.105, 1.235), mat=main, bevel=0.018))
    m.append(hs.box("ChestUpper", (0.300, 0.120, 0.090), (0.0, -0.090, 1.365), mat=main, bevel=0.014))
    m.append(hs.box("BackPlate", (0.330, 0.100, 0.300), (0.0, 0.100, 1.235), mat=main, bevel=0.016))
    m.append(hs.box("CollarGuard", (0.300, 0.175, 0.055), (0.0, -0.010, 1.435), mat=main, bevel=0.010))
    m.append(hs.box("AbdomenPlate", (0.280, 0.105, 0.115), (0.0, -0.075, 1.035), mat=main, bevel=0.012))
    for sx in (-1, 1):
        m.append(hs.box(f"ChestRib_{sx}", (0.060, 0.180, 0.230), (sx * 0.175, -0.020, 1.235), mat=main, bevel=0.010))
        m.append(hs.box(f"BackTank_{sx}", (0.090, 0.095, 0.230), (sx * 0.105, 0.160, 1.280), mat=main, bevel=0.012))
        g.append(hs.box(f"TankGlow_{sx}", (0.020, 0.012, 0.070), (sx * 0.105, 0.212, 1.300), mat=glow, bevel=0.003))
        m.append(hs.cylinder(f"TankCap_{sx}", 0.038, 0.040, (sx * 0.105, 0.160, 1.405), mat=main, vertices=8, bevel=0.005))
    g.append(hs.box("ChestStatus", (0.090, 0.018, 0.026), (0.0, -0.164, 1.330), mat=glow, bevel=0.004))
    m.append(hs.cylinder("BackModule", 0.095, 0.070, (0.0, 0.185, 1.260), (math.pi / 2, 0, 0), mat=main, vertices=10, bevel=0.006))
    # v10 silhouette pass: antenna mast + twin radiator fins + sternum ridge.
    m.append(hs.cylinder("BackAntenna", 0.012, 0.320, (0.128, 0.205, 1.560), mat=main, vertices=6, bevel=0.0))
    g.append(hs.box("AntennaTip", (0.026, 0.026, 0.026), (0.128, 0.205, 1.720), mat=glow, bevel=0.004))
    m.append(hs.box("BackFinL", (0.024, 0.070, 0.180), (-0.170, 0.165, 1.330), mat=main, bevel=0.006,
                    rot=(0, math.radians(14), 0)))
    m.append(hs.box("BackFinR", (0.024, 0.070, 0.180), (0.170, 0.165, 1.330), mat=main, bevel=0.006,
                    rot=(0, math.radians(-14), 0)))
    m.append(hs.box("SternumRidge", (0.050, 0.030, 0.220), (0.0, -0.166, 1.225), mat=main, bevel=0.008))
    objects.append(finish(m + r + g, "V2Chest", "Torso"))

    m, r, g = [], [], []
    m.append(hs.box("BeltBand", (0.320, 0.230, 0.070), (0.0, 0.0, 0.915), mat=rubber, bevel=0.012))
    m.append(hs.box("BeltBuckle", (0.100, 0.050, 0.085), (0.0, -0.130, 0.915), mat=main, bevel=0.010))
    g.append(hs.box("BuckleGlow", (0.045, 0.016, 0.030), (0.0, -0.162, 0.915), mat=glow, bevel=0.003))
    for sx in (-1, 1):
        m.append(hs.box(f"Pouch_{sx}", (0.095, 0.080, 0.120), (sx * 0.170, -0.035, 0.875), mat=main, bevel=0.012))
        m.append(hs.box(f"PouchFlap_{sx}", (0.105, 0.090, 0.040), (sx * 0.170, -0.035, 0.935), mat=rubber, bevel=0.008))
        m.append(hs.box(f"HipPlate_{sx}", (0.040, 0.190, 0.170), (sx * 0.185, 0.0, 0.860), mat=main, bevel=0.008))
    objects.append(finish(m + r + g, "V2Belt", "Hips"))

    for tag, sx in (("L", 1), ("R", -1)):
        m, g = [], []
        m.append(hs.box(f"Pauldron_{tag}", (0.160, 0.215, 0.115), (sx * 0.235, 0.0, 1.445), mat=main, bevel=0.016,
                        rot=(0, math.radians(sx * -12), 0)))
        m.append(hs.box(f"PauldronRim_{tag}", (0.175, 0.180, 0.045), (sx * 0.245, 0.0, 1.490), mat=main, bevel=0.010))
        g.append(hs.box(f"PauldronGlow_{tag}", (0.024, 0.120, 0.036), (sx * 0.320, 0.0, 1.440), mat=glow, bevel=0.004))
        objects.append(finish(m + g, f"V2Pauldron{tag}", "UpperArm.L" if sx > 0 else "UpperArm.R"))

        m, r, g = [], [], []
        m.append(hs.box(f"Bracer_{tag}", (0.125, 0.135, 0.240), (sx * 0.375, -0.010, 1.145), mat=main, bevel=0.014,
                        rot=(0, math.radians(sx * 10), 0)))
        r.append(hs.cylinder(f"WristCuff_{tag}", 0.070, 0.045, (sx * 0.405, 0.0, 1.045), mat=rubber, vertices=8, bevel=0.004,
                             rot=(0, 0, 0)))
        g.append(hs.box(f"BracerGlow_{tag}", (0.032, 0.022, 0.100), (sx * 0.435, -0.060, 1.145), mat=glow, bevel=0.004))
        objects.append(finish(m + r + g, f"V2Bracer{tag}", "LowerArm.L" if sx > 0 else "LowerArm.R"))

        m, g = [], []
        m.append(hs.box(f"ThighPlate_{tag}", (0.135, 0.135, 0.270), (sx * 0.105, -0.055, 0.760), mat=main, bevel=0.014))
        m.append(hs.box(f"ThighSide_{tag}", (0.080, 0.115, 0.210), (sx * 0.150, 0.010, 0.780), mat=main, bevel=0.010))
        g.append(hs.box(f"ThighGlow_{tag}", (0.026, 0.020, 0.070), (sx * 0.105, -0.118, 0.790), mat=glow, bevel=0.004))
        objects.append(finish(m + g, f"V2Thigh{tag}", "UpperLeg.L" if sx > 0 else "UpperLeg.R"))

        m, r, g = [], [], []
        m.append(hs.box(f"KneePad_{tag}", (0.135, 0.125, 0.115), (sx * 0.115, -0.080, 0.575), mat=main, bevel=0.016))
        m.append(hs.box(f"ShinPlate_{tag}", (0.120, 0.095, 0.270), (sx * 0.125, -0.060, 0.335), mat=main, bevel=0.014))
        r.append(hs.cylinder(f"AnkleCuff_{tag}", 0.078, 0.050, (sx * 0.130, 0.010, 0.140), mat=rubber, vertices=8, bevel=0.004))
        g.append(hs.box(f"ShinGlow_{tag}", (0.024, 0.020, 0.085), (sx * 0.125, -0.110, 0.340), mat=glow, bevel=0.004))
        objects.append(finish(m + r + g, f"V2Greave{tag}", "LowerLeg.L" if sx > 0 else "LowerLeg.R"))

        m = []
        m.append(hs.box(f"BootCap_{tag}", (0.125, 0.210, 0.090), (sx * 0.135, -0.075, 0.060), mat=main, bevel=0.014))
        objects.append(finish(m, f"V2Boot{tag}", "Foot.L" if sx > 0 else "Foot.R"))

    decorate_hero(hero, objects, main, rubber, glow)
    for obj in objects:
        while obj.data.uv_layers:
            obj.data.uv_layers.remove(obj.data.uv_layers[0])
    tris = hs.tri_budget(objects)
    assert 4500 <= tris <= 6200, f"v2 armor {hero} tris {tris} out of budget"
    hs.export_glb(OUT / f"dz_v2_armor_{hero}.glb", objects, f"dz_v2_armor_{hero}", "survivor_v2_armor")
    print(f"V2_ARMOR_EXPORTED hero={hero} tris={tris} nodes={len(objects)}")
    for suffix, ratio in (("lod1", 0.40), ("lod2", 0.15)):
        copies = []
        for src in objects:
            copy = src.copy()
            copy.data = src.data.copy()
            bpy.context.collection.objects.link(copy)
            copy.name = f"{src.name}_{suffix}"
            mod = copy.modifiers.new(name="LOD_Decimate", type="DECIMATE")
            mod.decimate_type = "COLLAPSE"
            mod.ratio = ratio
            bpy.context.view_layer.objects.active = copy
            bpy.ops.object.modifier_apply(modifier=mod.name)
            copy["dz_bone"] = src["dz_bone"]
            copy["dz_bone_role"] = "rigid"
            copies.append(copy)
        hs.export_glb(OUT / f"dz_v2_armor_{hero}_{suffix}.glb", copies,
                      f"dz_v2_armor_{hero}_{suffix}", "survivor_v2_armor")
        print(f"V2_ARMOR_LOD_EXPORTED hero={hero} lod={suffix} tris={hs.tri_budget(copies)}")
        for copy in copies:
            bpy.data.objects.remove(copy, do_unlink=True)


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    for hero in HEROES:
        build_hero(hero)
    print("DZ_V2_ARMOR_DONE")
