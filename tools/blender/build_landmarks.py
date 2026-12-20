#!/usr/bin/env python3
"""Author production landmark GLBs for DEADLINE ZERO (4 sectors)."""
from __future__ import annotations
import math, sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
import dz_hard_surface as hs

OUT = Path(__file__).resolve().parents[2] / "godot/assets/generated/landmarks"

def group_export(asset_id, parts, hooks, mats):
    groups = {}
    for p in parts:
        if p in hooks:
            continue
        mat = p.data.materials[0] if p.data.materials else None
        groups.setdefault(mat, []).append(p)
    exported = list(hooks)
    for mat, objs in groups.items():
        name = f"{asset_id}_{mat.name.replace('M_', '')}" if mat else f"{asset_id}_Part"
        exported.append(hs.join_objects(objs, name))
    # dedupe while preserving order
    uniq = []
    for o in exported:
        if o not in uniq:
            uniq.append(o)
    tris = hs.tri_budget(uniq)
    assert tris <= 12000, f"{asset_id}: {tris} tris > 12000"
    hs.export_glb(OUT / f"{asset_id}.glb", uniq, asset_id, "environment_landmark")
    return tris

def build_cinder_furnace():
    hs.reset_scene()
    steel = hs.material("M_Steel_Heat", (0.16, 0.13, 0.11), 0.72, 0.42)
    rust = hs.material("M_Rust_Heat", (0.28, 0.10, 0.045), 0.35, 0.78)
    ember = hs.material("M_Glow_Ember", (0.9, 0.25, 0.03), 0.0, 0.4, (1.0, 0.22, 0.025), 2.2)
    paint = hs.material("M_Hazard_Paint", (0.55, 0.22, 0.03), 0.25, 0.62)
    parts = []
    parts.append(hs.lathe("FurnaceBase", [(0.98, 0.0), (1.08, 0.12), (0.98, 0.30), (0.80, 0.42), (0.74, 0.58)], mat=rust, segments=8, bevel=0.018))
    parts += hs.bolt_ring("BaseBolt", 0.90, 0.18, 12, steel, 0.05, 0.07)
    body = hs.lathe("FurnaceBody", [(0.74, 0.56), (0.68, 1.20), (0.64, 2.40), (0.60, 3.30), (0.52, 3.72), (0.46, 3.82)], mat=steel, segments=18, bevel=0.014)
    parts.append(body)
    for z, r in [(0.90, 0.73), (1.90, 0.67), (3.02, 0.63)]:
        parts.append(hs.cylinder(f"Band_{z}", r, 0.17, (0, 0, z), mat=rust, vertices=18, bevel=0.012))
        parts += hs.bolt_ring(f"BandBolt_{z}", r + 0.004, z, 8, steel, 0.028, 0.045)
        parts.append(hs.box(f"BandStrap_{z}", (0.10, 0.22, 0.24), (r * 0.74, 0, z), steel, 0.014, rot=(0, 0, 0.5)))
    for side in (-1, 1):
        parts.append(hs.pipe(f"SideDuct_{side}", [(side * 0.66, 0, 2.55), (side * 1.02, 0, 2.55), (side * 1.02, 0, 1.85), (side * 0.72, 0, 1.72)], 0.11, rust))
        parts.append(hs.box(f"DuctBracket_{side}", (0.10, 0.28, 0.24), (side * 0.80, 0, 2.04), steel, 0.018))
        parts.append(hs.cylinder(f"DuctClamp_{side}", 0.125, 0.10, (side * 1.02, 0, 2.25), (math.pi / 2, 0, 0), steel, vertices=12, bevel=0.01))
    parts.append(hs.box("ServiceHatch", (0.44, 0.06, 0.52), (-0.70, 0.0, 1.05), steel, 0.02))
    parts.append(hs.cylinder("ServiceValve", 0.14, 0.05, (-0.74, 0.0, 1.05), (0, math.pi / 2, 0), paint, vertices=16, bevel=0.008))
    for i in range(5):
        parts.append(hs.box(f"Louver_{i}", (0.38, 0.07, 0.04), (0.69, 0, 1.22 + i * 0.08), rust, 0.006))
    for i in range(8):
        parts.append(hs.box(f"GrateBarV_{i}", (0.035, 0.08, 0.46), (-0.66 + i * 0.075, -0.57, 2.30), steel, 0.004))
    for side in (-1, 1):
        for j in range(4):
            parts.append(hs.box(f"LadderRung_{side}_{j}", (0.05, 0.10, 0.04), (side * 0.83, 0.0, 2.75 + j * 0.24), steel, 0.006))
    maw = hs.lathe("EmberGlow_Main", [(0.0, 1.34), (0.36, 1.34), (0.44, 1.48), (0.40, 1.62), (0.0, 1.62)], mat=ember, segments=18, bevel=0.0)
    maw.rotation_euler = (0, math.pi / 2, 0)
    maw.location = (-0.66, 0, 0)
    parts.append(hs.lathe("Chimney", [(0.46, 3.72), (0.44, 4.05), (0.36, 4.42), (0.34, 4.68)], mat=steel, segments=20, bevel=0.012))
    crown = hs.cylinder("ChimneyCrown", 0.44, 0.15, (0, 0, 4.75), mat=rust, vertices=20, bevel=0.02)
    parts.append(crown)
    parts += hs.bolt_ring("CrownBolt", 0.36, 4.84, 12, steel, 0.024, 0.035)
    top_glow = hs.cylinder("EmberGlow_Top", 0.29, 0.05, (0, 0, 4.84), mat=ember, vertices=18, bevel=0.0)
    for i in range(3):
        parts.append(hs.box(f"HazardTab_{i}", (0.26, 0.035, 0.10), (0.0, -0.71, 0.70 + i * 0.42), paint, 0.006, rot=(0, 0, 0.35)))
    for i in range(4):
        a = i * math.pi / 2 + 0.4
        parts.append(hs.box(f"AnchorFoot_{i}", (0.26, 0.30, 0.12), (math.cos(a) * 0.92, math.sin(a) * 0.92, 0.08), steel, 0.012, rot=(0, 0, a)))
    return group_export("dz_cinder_furnace", parts, {body, maw, top_glow, crown}, [steel, rust, ember, paint])

def build_reactor_spire():
    hs.reset_scene()
    steel = hs.material("M_Steel_Reactor", (0.12, 0.22, 0.19), 0.72, 0.42)
    trim = hs.material("M_Trim_Dark", (0.055, 0.065, 0.065), 0.74, 0.40)
    glow = hs.material("M_Glow_Mint", (0.30, 1.0, 0.62), 0.0, 0.3, (0.25, 1.0, 0.58), 2.2)
    paint = hs.material("M_Hazard_Paint", (0.55, 0.22, 0.03), 0.25, 0.62)
    parts = []
    parts.append(hs.lathe("SpireBase", [(0.96, 0.0), (0.86, 0.18), (0.82, 0.34), (0.62, 0.46), (0.48, 0.58)], mat=steel, segments=8, bevel=0.016))
    parts += hs.bolt_ring("BaseBolt", 0.72, 0.22, 16, trim, 0.042, 0.055)
    parts.append(hs.lathe("SpireBody", [(0.44, 0.58), (0.34, 1.30), (0.28, 2.30), (0.24, 3.10), (0.20, 3.55)], mat=steel, segments=16, bevel=0.012))
    for i in range(10):
        a = math.tau * i / 10
        parts.append(hs.box(f"BodyRib_{i}", (0.06, 0.10, 2.65), (math.cos(a) * 0.34, math.sin(a) * 0.34, 2.02), trim, 0.008, rot=(0, 0, a)))
    rings = []
    for idx, (z, r) in enumerate([(1.05, 0.53), (1.85, 0.46), (2.65, 0.40)]):
        ring = hs.lathe(f"RingGlow_{idx}", [(r - 0.045, z - 0.07), (r + 0.02, z - 0.05), (r + 0.025, z + 0.05), (r - 0.045, z + 0.07)], mat=glow, segments=28, bevel=0.0)
        rings.append(ring); parts.append(ring)
        parts.append(hs.cylinder(f"RingBand_{idx}", r + 0.02, 0.20, (0, 0, z), mat=trim, vertices=28, bevel=0.014))
        for k in range(8):
            a = math.tau * k / 8
            parts.append(hs.box(f"RingClamp_{idx}_{k}", (0.09, 0.12, 0.24), (math.cos(a) * (r + 0.04), math.sin(a) * (r + 0.04), z), steel, 0.01, rot=(0, 0, a)))
        parts += hs.bolt_ring(f"RingBolt_{idx}", r + 0.07, z + 0.12, 12, trim, 0.02, 0.028)
    for side in (-1, 1):
        parts.append(hs.pipe(f"Coolant_{side}", [(side * 0.52, 0.08, 0.55), (side * 0.62, 0.08, 1.20), (side * 0.52, 0.08, 2.10), (side * 0.40, 0.08, 3.05)], 0.055, trim))
        for zz in (0.9, 1.7, 2.5):
            parts.append(hs.box(f"PipeClamp_{side}_{zz}", (0.14, 0.16, 0.09), (side * 0.56, 0.08, zz), steel, 0.01))
    core = hs.cylinder("CoreGlobe", 0.29, 0.52, (0, 0, 3.38), mat=glow, vertices=20, bevel=0.0)
    for i in range(6):
        a = math.tau * i / 6
        parts.append(hs.box(f"CoreCage_{i}", (0.07, 0.08, 0.72), (math.cos(a) * 0.34, math.sin(a) * 0.34, 3.38), trim, 0.012, rot=(0, 0, a)))
    parts.append(hs.cylinder("Crown", 0.26, 0.12, (0, 0, 3.82), mat=trim, vertices=16, bevel=0.014))
    parts += hs.bolt_ring("CrownBolt", 0.20, 3.90, 8, steel, 0.018, 0.026)
    beacon = hs.cylinder("BeaconGlow_Top", 0.12, 0.26, (0, 0, 4.12), mat=glow, vertices=12, bevel=0.0)
    parts.append(hs.cylinder("BeaconMast", 0.045, 0.45, (0, 0, 4.0), mat=steel, vertices=10, bevel=0.006))
    for i in range(6):
        parts.append(hs.box(f"LadderRung_{i}", (0.20, 0.035, 0.035), (0.0, -0.34, 0.95 + i * 0.28), trim, 0.005))
    for i in range(4):
        a = i * math.pi / 2 + 0.3
        parts.append(hs.box(f"FloorAnchor_{i}", (0.20, 0.28, 0.10), (math.cos(a) * 0.82, math.sin(a) * 0.82, 0.06), trim, 0.012, rot=(0, 0, a)))
        parts.append(hs.box(f"WarnPlate_{i}", (0.22, 0.025, 0.07), (math.cos(a) * 0.79, math.sin(a) * 0.79, 0.84), paint, 0.005, rot=(0, 0, a)))
    return group_export("dz_reactor_spire", parts, {rings[0], rings[1], rings[2], core, beacon, parts[1] if False else core}, [steel, trim, glow, paint])

def build_quarantine_checkpoint():
    hs.reset_scene()
    steel = hs.material("M_Steel_Quarantine", (0.22, 0.27, 0.32), 0.72, 0.44)
    concrete = hs.material("M_Concrete_Dark", (0.25, 0.26, 0.27), 0.05, 0.90)
    amber = hs.material("M_Hazard_Amber", (0.58, 0.25, 0.04), 0.25, 0.6)
    glow = hs.material("M_Glow_Cyan", (0.28, 0.72, 1.0), 0.0, 0.3, (0.22, 0.64, 1.0), 2.2)
    parts = []
    parts.append(hs.lathe("CheckpointBase", [(0.96, 0.0), (0.98, 0.20), (0.92, 0.34), (0.80, 0.42)], mat=concrete, segments=8, bevel=0.02))
    bunker = hs.box("CheckpointBunker", (1.30, 0.94, 0.78), (0, 0, 0.82), steel, 0.05)
    parts.append(bunker)
    parts.append(hs.box("BunkerRoof", (1.46, 1.08, 0.12), (0, 0, 1.26), concrete, 0.03))
    parts.append(hs.box("BunkerInset", (0.86, 0.06, 0.43), (0, -0.49, 0.90), concrete, 0.015))
    parts.append(hs.box("BlastShutter", (0.62, 0.06, 0.40), (0.14, -0.53, 0.89), steel, 0.02))
    for i in range(6):
        parts.append(hs.box(f"ShutterSlat_{i}", (0.58, 0.035, 0.035), (0.14, -0.57, 0.73 + i * 0.065), amber if i % 2 == 0 else steel, 0.006))
    for x in (-0.42, 0.42):
        parts.append(hs.cylinder(f"ShutterActuator_{x}", 0.045, 0.36, (x, -0.56, 1.02), (0, 0, 0), steel, vertices=10, bevel=0.006))
    for i in range(6):
        parts.append(hs.box(f"SlitBar_{i}", (0.035, 0.05, 0.26), (-0.56 + i * 0.13, -0.50, 1.54), concrete, 0.006))
    parts.append(hs.box("Mast", (0.10, 0.10, 2.30), (0, 0, 2.42), steel, 0.018))
    parts.append(hs.cylinder("MastCollar", 0.22, 0.14, (0, 0, 1.62), mat=steel, vertices=12, bevel=0.015))
    parts.append(hs.box("LampBar", (1.24, 0.14, 0.14), (0, 0, 3.44), steel, 0.02))
    lamps = []
    for side in (-1, 1):
        parts.append(hs.box(f"LampGuard_{side}", (0.36, 0.30, 0.20), (side * 0.42, 0, 3.30), steel, 0.02))
        lamp = hs.cylinder(f"LampGlow_{'L' if side < 0 else 'R'}", 0.10, 0.08, (side * 0.42, -0.17, 3.30), (math.pi / 2, 0, 0), glow, vertices=14, bevel=0.0)
        lamps.append(lamp); parts.append(lamp)
        parts.append(hs.box(f"LampHood_{side}", (0.42, 0.32, 0.05), (side * 0.42, -0.02, 3.45), steel, 0.012))
        parts.append(hs.pipe(f"MastBrace_{side}", [(side * 0.48, 0.0, 1.34), (side * 0.28, 0.0, 2.35), (side * 0.05, 0.0, 3.18)], 0.024, steel))
    parts.append(hs.cylinder("AntennaMast", 0.025, 0.72, (0.25, 0.16, 3.30), mat=steel, vertices=8, bevel=0.004))
    parts.append(hs.box("AntennaCross", (0.30, 0.06, 0.035), (0.25, 0.16, 3.52), steel, 0.006))
    for side in (-1, 1):
        parts.append(hs.box(f"AntennaFork_{side}", (0.03, 0.04, 0.16), (0.25 + side * 0.12, 0.16, 3.44), steel, 0.004, rot=(0, side * 0.4, 0)))
    for i, side in enumerate((-1, 1)):
        parts.append(hs.box(f"HazardBand_{i}", (0.76, 0.035, 0.10), (0, -0.48, 0.53 + i * 0.02), amber, 0.006))
        for k in range(4):
            parts.append(hs.box(f"Chevron_{i}_{k}", (0.12, 0.03, 0.09), (-0.45 + k * 0.30, -0.51, 0.53), concrete, 0.003, rot=(0, 0, 0.35)))
    for i in range(4):
        a = i * math.pi / 2 + 0.4
        parts.append(hs.box(f"BaseFoot_{i}", (0.28, 0.32, 0.12), (math.cos(a) * 0.86, math.sin(a) * 0.86, 0.08), steel, 0.012, rot=(0, 0, a)))
    parts.append(hs.box("SignalBox", (0.28, 0.14, 0.34), (-0.78, 0, 1.04), steel, 0.015))
    parts.append(hs.box("SignalBoxLens", (0.08, 0.04, 0.10), (-0.78, -0.09, 1.14), glow, 0.005))
    return group_export("dz_quarantine_checkpoint", parts, {bunker, lamps[0], lamps[1]}, [steel, concrete, amber, glow])

def build_tide_relay_tower():
    hs.reset_scene()
    steel = hs.material("M_Steel_Tide", (0.11, 0.16, 0.32), 0.72, 0.44)
    trim = hs.material("M_Trim_Dark", (0.045, 0.055, 0.10), 0.74, 0.40)
    glow = hs.material("M_Glow_Brine", (0.46, 0.66, 1.0), 0.0, 0.3, (0.38, 0.56, 1.0), 2.2)
    paint = hs.material("M_Hazard_Paint", (0.50, 0.25, 0.05), 0.25, 0.62)
    parts = []
    parts.append(hs.lathe("TideBase", [(0.96, 0.0), (0.90, 0.18), (0.80, 0.32), (0.66, 0.42)], mat=trim, segments=8, bevel=0.016))
    parts += hs.bolt_ring("BaseBolt", 0.76, 0.20, 16, steel, 0.04, 0.05)
    parts.append(hs.box("GeneratorBlock", (1.05, 0.78, 0.62), (0, 0, 0.72), steel, 0.045))
    parts.append(hs.box("GeneratorTop", (0.88, 0.60, 0.12), (0, 0, 1.06), trim, 0.02))
    for i in range(7):
        parts.append(hs.box(f"GenFin_{i}", (0.88, 0.035, 0.36), (0, -0.39 + i * 0.008, 0.72 + 0.0), trim, 0.005, rot=(0, 0, 0)))
    for side in (-1, 1):
        parts.append(hs.pipe(f"GenCable_{side}", [(side * 0.46, 0, 0.78), (side * 0.58, 0, 1.25), (side * 0.36, 0, 1.95)], 0.042, trim))
        parts.append(hs.box(f"CableClamp_{side}", (0.14, 0.14, 0.10), (side * 0.56, 0, 1.20), trim, 0.01))
    parts.append(hs.lathe("RelayTowerBody", [(0.26, 1.08), (0.21, 1.65), (0.16, 2.85), (0.12, 3.65), (0.10, 4.15)], mat=steel, segments=12, bevel=0.012))
    for i in range(4):
        a = math.pi / 4 + i * math.pi / 2
        parts.append(hs.box(f"TowerLeg_{i}", (0.07, 0.07, 3.25), (math.cos(a) * 0.20, math.sin(a) * 0.20, 2.40), trim, 0.01, rot=(0, 0, a)))
        for k in range(4):
            zz = 1.35 + k * 0.72
            rr = 0.28 - k * 0.035
            parts.append(hs.pipe(f"Brace_{i}_{k}", [(math.cos(a) * rr, math.sin(a) * rr, zz), (math.cos(a + 1.2) * (rr - 0.03), math.sin(a + 1.2) * (rr - 0.03), zz + 0.72)], 0.022, steel))
    parts.append(hs.cylinder("DishSupport", 0.08, 0.46, (0.18, 0, 3.48), (0, 0.85, 0), trim, vertices=12, bevel=0.01))
    dish = hs.lathe("DishAssembly", [(0.0, 0.0), (0.18, 0.02), (0.34, 0.11), (0.44, 0.25), (0.46, 0.30), (0.44, 0.28), (0.32, 0.16), (0.16, 0.08)], mat=steel, segments=24, bevel=0.0)
    dish.location = (0.42, 0.0, 3.55)
    dish.rotation_euler = (0.0, -0.65, 0.0)
    parts.append(dish)
    for i in range(6):
        a = math.tau * i / 6
        parts.append(hs.box(f"DishRib_{i}", (0.035, 0.045, 0.48), (0.42 + math.cos(a) * 0.24, math.sin(a) * 0.24, 3.50), trim, 0.005, rot=(0.25, -0.65, a)))
    parts.append(hs.cylinder("DishFeed", 0.04, 0.22, (0.66, 0, 3.78), (0, -0.65, 0), trim, vertices=10, bevel=0.006))
    beacon = hs.cylinder("BeaconGlow_Top", 0.11, 0.22, (0, 0, 4.36), mat=glow, vertices=14, bevel=0.0)
    parts.append(hs.cylinder("BeaconRing", 0.17, 0.07, (0, 0, 4.25), mat=trim, vertices=14, bevel=0.01))
    needle = hs.cylinder("NeedleGlow", 0.035, 0.66, (0, 0, 4.78), mat=glow, vertices=8, bevel=0.0)
    for side in (-1, 1):
        parts.append(hs.box(f"Crossbar_{side}", (0.34, 0.07, 0.10), (side * 0.22, 0, 2.92), trim, 0.012))
        parts.append(hs.cylinder(f"BeaconGlow_Side{side}", 0.075, 0.12, (side * 0.38, 0, 2.92), (0, 0, 0), glow, vertices=10, bevel=0.0))
    for i in range(3):
        parts.append(hs.box(f"WarnStripe_{i}", (0.30, 0.03, 0.08), (-0.28 + i * 0.28, -0.40, 0.92), paint, 0.005))
    for i in range(4):
        a = i * math.pi / 2 + 0.35
        parts.append(hs.box(f"Barnacle_{i}", (0.20, 0.16, 0.10), (math.cos(a) * 0.88, math.sin(a) * 0.88, 0.05), trim, 0.02, rot=(0, 0, a)))
    return group_export("dz_tide_relay_tower", parts, {dish, beacon, needle, parts[0] if False else beacon}, [steel, trim, glow, paint])

def main():
    print("tris furnace:", build_cinder_furnace())
    print("tris spire:", build_reactor_spire())
    print("tris checkpoint:", build_quarantine_checkpoint())
    print("tris tide:", build_tide_relay_tower())

if __name__ == "__main__":
    main()
