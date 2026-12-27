#!/usr/bin/env python3
"""Build MPFB2-space helmets (dz_bone=Head) for survivor v2 characters.

The Quaternius-space survivor armor sits lower than the taller MPFB2 head
(z 1.55..1.81), so these authored helmets cover the v2 head directly while the
body armor remains bound to the torso/limb bones.
"""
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


def mat_main():
    return hs.material("M_Armor_Main", (0.075, 0.105, 0.125), 0.78, 0.36)


def mat_rubber():
    return hs.material("M_Rubber", (0.022, 0.024, 0.028), 0.0, 0.86)


def mat_glow(hero: str):
    color = {
        "rook": (0.50, 0.88, 1.0),
        "vesper": (0.42, 1.0, 0.72),
        "anvil": (1.0, 0.62, 0.24),
        "wraith": (0.72, 0.56, 1.0),
    }[hero]
    return hs.material("M_Accent_Glow", (0.35, 0.50, 0.58), 0.0, 0.30, color, 2.0)


def decorate_helmet(hero, m, r, g, main, rubber, glow):
    # Bolts de jupe + rails latéraux + module arrière communs aux 4 héros.
    for sx in (-1, 1):
        for zb in (1.640, 1.700):
            m.append(hs.cylinder(f"HelmBolt_{sx}_{zb}", 0.010, 0.016, (sx * 0.150, -0.075, zb),
                                 (0.0, math.pi / 2, 0.0), main, vertices=6, bevel=0.0))
        m.append(hs.box(f"HelmRail_{sx}", (0.020, 0.190, 0.026), (sx * 0.150, -0.030, 1.742), mat=main, bevel=0.005))
        m.append(hs.pipe(f"HelmHose_{sx}", [(sx * 0.120, 0.070, 1.640), (sx * 0.155, 0.020, 1.590),
                                            (sx * 0.120, -0.090, 1.560)], 0.010, rubber))
        r.append(hs.box(f"HelmVent_{sx}", (0.030, 0.086, 0.012), (sx * 0.148, 0.010, 1.640), mat=rubber, bevel=0.003))
    m.append(hs.cylinder("HelmRearModule", 0.052, 0.040, (0.0, 0.116, 1.672), (math.pi / 2, 0.0, 0.0), main, vertices=10, bevel=0.005))
    g.append(hs.box("HelmRearLed", (0.026, 0.014, 0.014), (0.0, 0.140, 1.672), mat=glow, bevel=0.003))
    # Crête spécifique par héros (silhouette lisible à l'échelle téléphone).
    if hero == "rook":
        m.append(hs.box("CrestFin", (0.022, 0.170, 0.070), (0.0, -0.040, 1.812), mat=main, bevel=0.006))
        g.append(hs.box("CrestLamp", (0.014, 0.040, 0.016), (0.0, -0.070, 1.840), mat=glow, bevel=0.003))
    elif hero == "vesper":
        for sx in (-1, 1):
            m.append(hs.box(f"CrestWing_{sx}", (0.020, 0.140, 0.110), (sx * 0.106, -0.010, 1.800), mat=main, bevel=0.006,
                            rot=(0.0, math.radians(sx * 22), 0.0)))
    elif hero == "anvil":
        for i in range(3):
            m.append(hs.box(f"CrestRib_{i}", (0.036, 0.110, 0.036), (0.0, -0.090 + i * 0.060, 1.826), mat=main, bevel=0.006))
        m.append(hs.cylinder("CrestBoss", 0.030, 0.024, (0.0, 0.080, 1.800), (0.0, 0.0, 0.0), main, vertices=8, bevel=0.004))
    else:  # wraith
        for sx in (-1, 1):
            m.append(hs.box(f"CrestHorn_{sx}", (0.020, 0.180, 0.030), (sx * 0.128, 0.020, 1.812), mat=main, bevel=0.005,
                            rot=(math.radians(-18), 0.0, math.radians(sx * 10))))
        g.append(hs.box("CrestSlit", (0.090, 0.016, 0.010), (0.0, -0.120, 1.800), mat=glow, bevel=0.002))


def build_hero(hero: str) -> None:
    hs.reset_scene()
    main, rubber, glow = mat_main(), mat_rubber(), mat_glow(hero)
    m, r, g = [], [], []
    dome = hs.lathe(
        "HelmetDomeV2",
        [(0.120, 0.0), (0.150, 0.030), (0.166, 0.090), (0.160, 0.150),
         (0.130, 0.210), (0.075, 0.250), (0.0, 0.270)],
        (0.0, -0.045, 1.595), mat=main, segments=12, bevel=0.008,
    )
    dome.scale = (1.04, 0.96, 1.0)
    m.append(dome)
    m.append(hs.box("BrowShield", (0.245, 0.070, 0.048), (0.0, -0.185, 1.725), mat=main, bevel=0.010))
    m.append(hs.box("VisorHousing", (0.205, 0.050, 0.080), (0.0, -0.206, 1.665), mat=rubber, bevel=0.006))
    g.append(hs.box("VisorGlow", (0.160, 0.016, 0.016), (0.0, -0.236, 1.668), mat=glow, bevel=0.004))
    for sx in (-1, 1):
        m.append(hs.box(f"CheekPlate_{sx}", (0.046, 0.135, 0.125),
                        (sx * 0.124, -0.070, 1.625), mat=main, bevel=0.008))
        m.append(hs.cylinder(f"EarPod_{sx}", 0.050, 0.045,
                             (sx * 0.156, -0.020, 1.690), (0.0, math.pi / 2, 0.0),
                             mat=main, vertices=10, bevel=0.006))
        g.append(hs.cylinder(f"EarGlow_{sx}", 0.020, 0.016,
                             (sx * 0.183, -0.020, 1.690), (0.0, math.pi / 2, 0.0),
                             mat=glow, vertices=6, bevel=0.0))
    m.append(hs.box("JawGuard", (0.190, 0.072, 0.060), (0.0, -0.176, 1.572), mat=main, bevel=0.010))
    m.append(hs.cylinder("FilterCan", 0.038, 0.085, (-0.100, -0.190, 1.590),
                         (math.pi / 2, 0.0, 0.0), mat=main, vertices=10, bevel=0.006))
    m.append(hs.cylinder("FilterCap", 0.030, 0.022, (-0.100, -0.240, 1.590),
                         (math.pi / 2, 0.0, 0.0), mat=main, vertices=8, bevel=0.0))
    m.append(hs.box("RearCrest", (0.050, 0.230, 0.048), (0.0, -0.005, 1.790), mat=main, bevel=0.008,
                    rot=(math.radians(14), 0.0, 0.0)))
    m.append(hs.box("OccipitalPlate", (0.205, 0.058, 0.145), (0.0, 0.078, 1.675), mat=main, bevel=0.010))
    m.append(hs.box("NapeGuard", (0.245, 0.085, 0.052), (0.0, 0.080, 1.585), mat=main, bevel=0.009))
    for sx in (-1, 1):
        m.append(hs.box(f"RearTemple_{sx}", (0.034, 0.125, 0.120),
                        (sx * 0.128, 0.025, 1.670), mat=main, bevel=0.007))
        g.append(hs.cylinder(f"RearVentGlow_{sx}", 0.014, 0.012,
                             (sx * 0.070, 0.112, 1.640), (math.pi / 2, 0.0, 0.0),
                             mat=glow, vertices=6, bevel=0.0))
    # Hero-specific dedicated face plate / respirator sculpt.
    if hero == "rook":
        m.append(hs.box("FaceRespirator", (0.120, 0.060, 0.115), (0.0, -0.198, 1.575), mat=main, bevel=0.012))
        m.append(hs.box("RespiratorBridge", (0.060, 0.050, 0.070), (0.0, -0.210, 1.660), mat=main, bevel=0.008))
        for sx in (-1, 1):
            m.append(hs.cylinder(f"TwinFilter_{sx}", 0.036, 0.070, (sx * 0.085, -0.215, 1.570),
                                 (math.pi / 2, 0, 0), mat=main, vertices=10, bevel=0.005))
            g.append(hs.box(f"FilterGlow_{sx}", (0.016, 0.012, 0.024), (sx * 0.085, -0.254, 1.570), mat=glow, bevel=0.003))
    elif hero == "vesper":
        m.append(hs.box("VisorBrowV2", (0.210, 0.070, 0.040), (0.0, -0.205, 1.705), mat=main, bevel=0.008))
        m.append(hs.box("CheekFinL", (0.026, 0.110, 0.120), (0.132, -0.130, 1.630), mat=main, bevel=0.006,
                        rot=(0, 0, math.radians(-8))))
        m.append(hs.box("CheekFinR", (0.026, 0.110, 0.120), (-0.132, -0.130, 1.630), mat=main, bevel=0.006,
                        rot=(0, 0, math.radians(8))))
        g.append(hs.box("ChinGlow", (0.045, 0.016, 0.012), (0.0, -0.214, 1.565), mat=glow, bevel=0.003))
    elif hero == "anvil":
        m.append(hs.box("JawGrilleV2", (0.215, 0.080, 0.130), (0.0, -0.200, 1.585), mat=main, bevel=0.016))
        for i in range(4):
            m.append(hs.box(f"GrilleSlat_{i}", (0.030, 0.022, 0.085), (-0.075 + i * 0.050, -0.244, 1.585), mat=rubber, bevel=0.004))
        g.append(hs.box("JawStatusV2", (0.030, 0.016, 0.014), (0.100, -0.240, 1.650), mat=glow, bevel=0.003))
    elif hero == "wraith":
        m.append(hs.box("MaskPlateV2", (0.170, 0.055, 0.230), (0.0, -0.195, 1.650), mat=main, bevel=0.014))
        for sx in (-1, 1):
            m.append(hs.cylinder(f"MaskFilter_{sx}", 0.044, 0.075, (sx * 0.060, -0.225, 1.575),
                                 (math.pi / 2, 0, 0), mat=main, vertices=10, bevel=0.005))
            g.append(hs.box(f"MaskEye_{sx}", (0.038, 0.016, 0.016), (sx * 0.050, -0.232, 1.705), mat=glow, bevel=0.003))
    decorate_helmet(hero, m, r, g, main, rubber, glow)
    obj = hs.join_objects(m + r + g, "V2Helmet")
    obj["dz_bone"] = "Head"
    obj["dz_bone_role"] = "rigid"
    while obj.data.uv_layers:
        obj.data.uv_layers.remove(obj.data.uv_layers[0])
    tris = hs.tri_budget([obj])
    assert 2100 <= tris <= 2900, f"v2 helmet {hero} tris {tris} out of budget"
    hs.export_glb(OUT / f"dz_v2_helmet_{hero}.glb", [obj], f"dz_v2_helmet_{hero}", "survivor_helmet")
    print(f"V2_HEADGEAR_EXPORTED hero={hero} tris={tris} nodes=1")


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    for hero in HEROES:
        build_hero(hero)
    print("DZ_V2_HEADGEAR_DONE")
