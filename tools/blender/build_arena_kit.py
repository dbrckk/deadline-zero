#!/usr/bin/env python3
"""Author modular arena kit GLBs for DEADLINE ZERO."""
from __future__ import annotations
import math, sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
import dz_hard_surface as hs

ROOT = Path(__file__).resolve().parents[2]
OUT_ARENA = ROOT / "godot/assets/generated/arena"
OUT_HOME = ROOT / "godot/assets/generated/home"

def export_group(out_dir, asset_id, parts, hooks, budget=12000):
    groups = {}
    for p in parts:
        if p in hooks: continue
        mat = p.data.materials[0] if p.data.materials else None
        groups.setdefault(mat, []).append(p)
    exported = list(hooks)
    for mat, objs in groups.items():
        name = f"{asset_id}_{mat.name.replace('M_', '')}" if mat else f"{asset_id}_Part"
        exported.append(hs.join_objects(objs, name))
    uniq = []
    for o in exported:
        if o not in uniq: uniq.append(o)
    tris = hs.tri_budget(uniq)
    assert tris <= budget, f"{asset_id}: {tris} tris > {budget}"
    hs.export_glb(out_dir / f"{asset_id}.glb", uniq, asset_id, "environment_prop")
    return tris

def build_floor_plate():
    hs.reset_scene()
    steel = hs.material("M_Steel_Arena", (0.16, 0.19, 0.21), 0.68, 0.50)
    dark = hs.material("M_Dark", (0.035, 0.045, 0.052), 0.35, 0.80)
    rust = hs.material("M_Rust_Heat", (0.26, 0.10, 0.045), 0.32, 0.80)
    hazard = hs.material("M_Hazard_Paint", (0.55, 0.24, 0.035), 0.25, 0.62)
    signal = hs.material("M_Signal_Arena", (0.04, 0.28, 0.36), 0.20, 0.5, (0.02, 0.20, 0.28), 0.9)
    parts = []
    parts.append(hs.box("PlateBase", (2.4, 1.4, 0.05), (0, 0, 0.025), dark, 0.012))
    for side in (-1, 1):
        parts.append(hs.box(f"FrameLong_{side}", (2.48, 0.085, 0.075), (0, side * 0.69, 0.04), steel, 0.014))
        parts.append(hs.box(f"FrameEnd_{side}", (0.085, 1.44, 0.075), (side * 1.2, 0, 0.04), steel, 0.014))
        for k in (-1, 1):
            parts.append(hs.box(f"CornerArmor_{side}_{k}", (0.20, 0.20, 0.09), (side * 1.13, k * 0.62, 0.05), steel, 0.016))
            parts.append(hs.cylinder(f"CornerBolt_{side}_{k}", 0.036, 0.028, (side * 1.13, k * 0.62, 0.102), mat=rust, vertices=6, bevel=0.004))
    for i in range(9):
        parts.append(hs.box(f"GrateSlat_{i}", (0.075, 1.08, 0.04), (-0.80 + i * 0.20, 0, 0.075), rust, 0.006))
    for j in range(3):
        parts.append(hs.box(f"GrateCross_{j}", (1.78, 0.055, 0.035), (0, -0.40 + j * 0.40, 0.098), steel, 0.005))
    for i in range(3):
        parts.append(hs.box(f"HazardStripe_{i}", (0.34, 0.035, 0.018), (0.88, -0.26 + i * 0.26, 0.094), hazard, 0.004, rot=(0, 0, 0.4)))
    parts.append(hs.box("SignalStrip", (0.62, 0.035, 0.02), (-0.92, -0.60, 0.10), signal, 0.004))
    parts.append(hs.box("ServiceLid", (0.38, 0.46, 0.03), (0.86, 0.0, 0.085), steel, 0.01))
    parts += [hs.cylinder(f"LidBolt_{i}", 0.022, 0.02, (0.86 + math.cos(i * 1.57 + 0.78) * 0.13, math.sin(i * 1.57 + 0.78) * 0.16, 0.11), mat=rust, vertices=6, bevel=0.003) for i in range(4)]
    return export_group(OUT_ARENA, "dz_floor_plate_cluster", parts, set())

def build_service_pylon():
    hs.reset_scene()
    steel = hs.material("M_Steel_Arena", (0.16, 0.19, 0.21), 0.68, 0.50)
    dark = hs.material("M_Dark", (0.035, 0.045, 0.052), 0.35, 0.80)
    rust = hs.material("M_Rust_Heat", (0.26, 0.10, 0.045), 0.32, 0.80)
    hazard = hs.material("M_Hazard_Paint", (0.55, 0.24, 0.035), 0.25, 0.62)
    signal = hs.material("M_Signal_Arena", (0.04, 0.28, 0.36), 0.20, 0.5, (0.02, 0.20, 0.28), 0.9)
    parts = []
    parts.append(hs.lathe("PylonBase", [(0.46, 0.0), (0.48, 0.14), (0.40, 0.24), (0.30, 0.28)], mat=rust, segments=8, bevel=0.016))
    for i in range(4):
        a = math.pi / 4 + i * math.pi / 2
        parts.append(hs.box(f"Foot_{i}", (0.20, 0.26, 0.10), (math.cos(a) * 0.44, math.sin(a) * 0.44, 0.06), steel, 0.012, rot=(0, 0, a)))
        parts.append(hs.cylinder(f"FootBolt_{i}", 0.03, 0.04, (math.cos(a) * 0.44, math.sin(a) * 0.44, 0.125), mat=steel, vertices=6, bevel=0.004))
    parts.append(hs.box("PylonShaft", (0.44, 0.40, 1.55), (0, 0, 1.04), steel, 0.035))
    for side in (-1, 1):
        parts.append(hs.box(f"ShaftInset_{side}", (0.28, 0.03, 1.02), (0, side * 0.215, 1.04), dark, 0.012))
        for j in range(4):
            parts.append(hs.box(f"ShaftRib_{side}_{j}", (0.30, 0.035, 0.045), (0, side * 0.235, 0.62 + j * 0.28), steel, 0.006))
    parts.append(hs.box("JunctionBox", (0.34, 0.24, 0.42), (0.0, -0.30, 0.90), steel, 0.022))
    parts.append(hs.box("JunctionDoor", (0.24, 0.025, 0.30), (0.0, -0.43, 0.90), dark, 0.008))
    parts.append(hs.box("JunctionLens", (0.08, 0.02, 0.055), (0.06, -0.448, 1.02), signal, 0.004))
    parts.append(hs.cylinder("JunctionLatch", 0.028, 0.03, (-0.07, -0.452, 0.86), (math.pi / 2, 0, 0), rust, vertices=8, bevel=0.004))
    for side in (-1, 1):
        parts.append(hs.pipe(f"Cable_{side}", [(side * 0.21, 0.12, 0.42), (side * 0.28, 0.12, 0.80), (side * 0.20, 0.16, 1.30), (side * 0.14, 0.12, 1.62)], 0.030, dark))
        parts.append(hs.box(f"CableClamp_{side}", (0.07, 0.18, 0.06), (side * 0.21, 0.12, 0.72), steel, 0.008))
    parts.append(hs.box("PylonCap", (0.56, 0.52, 0.16), (0, 0, 1.88), steel, 0.035))
    for i in range(5):
        parts.append(hs.box(f"CapFin_{i}", (0.035, 0.48, 0.15), (-0.20 + i * 0.10, 0, 2.03), rust, 0.008))
    parts.append(hs.box("CapSignalFront", (0.34, 0.035, 0.055), (0, -0.265, 1.88), signal, 0.006))
    parts.append(hs.box("HazardTab", (0.36, 0.03, 0.08), (0, -0.235, 0.40), hazard, 0.005))
    for i in range(4):
        parts.append(hs.box(f"TopVentSlat_{i}", (0.40, 0.045, 0.028), (0, -0.17 + i * 0.11, 2.12), dark, 0.005))
    return export_group(OUT_ARENA, "dz_service_pylon", parts, set())

def build_overhead_gantry():
    hs.reset_scene()
    steel = hs.material("M_Steel_Arena", (0.16, 0.19, 0.21), 0.68, 0.50)
    dark = hs.material("M_Dark", (0.035, 0.045, 0.052), 0.35, 0.80)
    rust = hs.material("M_Rust_Heat", (0.26, 0.10, 0.045), 0.32, 0.80)
    hazard = hs.material("M_Hazard_Paint", (0.55, 0.24, 0.035), 0.25, 0.62)
    signal = hs.material("M_Signal_Arena", (0.04, 0.28, 0.36), 0.20, 0.5, (0.02, 0.20, 0.28), 0.9)
    parts = []
    for side in (-1, 1):
        x = side * 3.0
        parts.append(hs.lathe(f"GantryBase_{side}", [(0.50, 0.0), (0.46, 0.16), (0.32, 0.28)], loc=(x, 0, 0), mat=rust, segments=8, bevel=0.014))
        parts.append(hs.box(f"GantryColumn_{side}", (0.36, 0.36, 3.05), (x, 0, 1.78), steel, 0.032))
        for j in range(3):
            parts.append(hs.box(f"ColumnBrace_{side}_{j}", (0.48, 0.26, 0.07), (x, 0, 0.55 + j * 0.9), steel, 0.012))
            parts += [hs.cylinder(f"ColBolt_{side}_{j}_{k}", 0.028, 0.03, (x + k * 0.18, -0.20, 0.55 + j * 0.9), (math.pi / 2, 0, 0), steel, vertices=6, bevel=0.004) for k in (-1, 1)]
        parts.append(hs.box(f"ColumnHazard_{side}", (0.30, 0.03, 0.13), (x, -0.195, 0.85), hazard, 0.005))
        parts.append(hs.pipe(f"ColumnCable_{side}", [(x + side * 0.16, 0.14, 0.45), (x + side * 0.20, 0.14, 1.7), (x + side * 0.16, 0.10, 3.25)], 0.032, dark))
    # truss beam
    parts.append(hs.box("BeamTop", (6.40, 0.24, 0.16), (0, 0, 3.45), steel, 0.025))
    parts.append(hs.box("BeamBottom", (6.40, 0.20, 0.13), (0, 0, 3.03), steel, 0.022))
    for i in range(9):
        x = -2.80 + i * 0.70
        parts.append(hs.box(f"TrussDiagA_{i}", (0.74, 0.10, 0.09), (x, 0, 3.24), steel, 0.008, rot=(0, 0.60 if i % 2 == 0 else -0.60, 0)))
        parts.append(hs.box(f"TrussPost_{i}", (0.075, 0.14, 0.42), (x - 0.35, 0, 3.24), rust, 0.008))
    # walkway
    parts.append(hs.box("WalkwayDeck", (6.0, 0.62, 0.07), (0, -0.42, 2.98), dark, 0.014))
    for i in range(13):
        parts.append(hs.box(f"WalkSlat_{i}", (0.05, 0.58, 0.035), (-2.75 + i * 0.46, -0.42, 3.03), rust, 0.005))
    for zz in (3.22, 3.56):
        parts.append(hs.box(f"Rail_{zz}", (6.0, 0.06, 0.06), (0, -0.72, zz), steel, 0.01))
    for i in range(7):
        parts.append(hs.box(f"RailPost_{i}", (0.07, 0.07, 0.70), (-2.8 + i * 0.93, -0.72, 3.30), steel, 0.008))
    # hoist + lamps
    parts.append(hs.box("HoistBlock", (0.34, 0.30, 0.30), (0.6, -0.25, 2.86), steel, 0.025))
    parts.append(hs.cylinder("HoistDrum", 0.13, 0.26, (0.6, -0.25, 2.86), (0, 0, math.pi / 2), rust, vertices=14, bevel=0.012))
    parts.append(hs.pipe("HoistChain", [(0.6, -0.25, 2.68), (0.6, -0.25, 2.45)], 0.022, dark))
    parts.append(hs.box("HoistHookBlock", (0.15, 0.12, 0.18), (0.6, -0.25, 2.36), hazard, 0.012))
    for side in (-1, 1):
        parts.append(hs.box(f"LampHousing_{side}", (0.34, 0.26, 0.18), (side * 1.45, -0.32, 2.88), steel, 0.02))
        parts.append(hs.box(f"LampGlow_{side}", (0.24, 0.18, 0.04), (side * 1.45, -0.32, 2.78), signal, 0.006))
        parts.append(hs.box(f"LampGuard_{side}", (0.40, 0.30, 0.04), (side * 1.45, -0.32, 2.98), steel, 0.008))
    return export_group(OUT_ARENA, "dz_overhead_gantry", parts, set())

def build_cable_trench():
    hs.reset_scene()
    steel = hs.material("M_Steel_Arena", (0.16, 0.19, 0.21), 0.68, 0.50)
    concrete = hs.material("M_Concrete_Dark", (0.25, 0.26, 0.27), 0.05, 0.90)
    dark = hs.material("M_Dark", (0.035, 0.045, 0.052), 0.35, 0.80)
    rust = hs.material("M_Rust_Heat", (0.26, 0.10, 0.045), 0.32, 0.80)
    hazard = hs.material("M_Hazard_Paint", (0.55, 0.24, 0.035), 0.25, 0.62)
    parts = []
    parts.append(hs.box("TrenchBed", (2.4, 1.15, 0.06), (0, 0, 0.03), concrete, 0.018))
    for side in (-1, 1):
        parts.append(hs.box(f"TrenchKerb_{side}", (2.48, 0.13, 0.16), (0, side * 0.56, 0.08), concrete, 0.02))
        parts.append(hs.box(f"KerbWear_{side}", (2.1, 0.035, 0.035), (0, side * 0.56, 0.168), steel, 0.006))
    parts.append(hs.box("TrenchRecess", (2.1, 0.84, 0.04), (0, 0, 0.07), dark, 0.01))
    for i in range(3):
        yy = -0.26 + i * 0.26
        parts.append(hs.pipe(f"Cable_{i}", [(-1.00, yy, 0.12), (-0.30, yy + 0.04, 0.13), (0.35, yy - 0.03, 0.13), (1.00, yy, 0.12)], 0.048, dark if i != 1 else rust))
        for x in (-0.72, 0.72):
            parts.append(hs.box(f"CableClamp_{i}_{x}", (0.10, 0.17, 0.07), (x, yy, 0.16), steel, 0.008))
            parts.append(hs.cylinder(f"ClampBolt_{i}_{x}", 0.022, 0.025, (x, yy - 0.09, 0.20), (math.pi / 2, 0, 0), steel, vertices=6, bevel=0.003))
    # removable grate sections laid over center
    for i in range(9):
        parts.append(hs.box(f"TrenchSlat_{i}", (0.075, 0.86, 0.04), (-0.88 + i * 0.22, 0, 0.20), rust, 0.006))
    for j in range(3):
        parts.append(hs.box(f"TrenchCross_{j}", (1.86, 0.055, 0.045), (0, -0.32 + j * 0.32, 0.225), steel, 0.006))
    parts.append(hs.box("TrenchFrameLip", (2.16, 0.07, 0.07), (0, -0.47, 0.21), steel, 0.01))
    parts.append(hs.box("TrenchFrameLipRear", (2.16, 0.07, 0.07), (0, 0.47, 0.21), steel, 0.01))
    parts.append(hs.box("WarnPlate", (0.40, 0.035, 0.10), (0.92, -0.50, 0.18), hazard, 0.006))
    for i in range(4):
        parts.append(hs.cylinder(f"TrenchBolt_{i}", 0.035, 0.035, (-1.05 + (i % 2) * 2.10, -0.50 + (i // 2) * 1.0, 0.17), mat=steel, vertices=6, bevel=0.004))
    return export_group(OUT_ARENA, "dz_cable_trench", parts, set())

def build_bulkhead_wall():
    hs.reset_scene()
    steel = hs.material("M_Steel_Arena", (0.16, 0.19, 0.21), 0.68, 0.50)
    dark = hs.material("M_Dark", (0.035, 0.045, 0.052), 0.35, 0.80)
    rust = hs.material("M_Rust_Heat", (0.26, 0.10, 0.045), 0.32, 0.80)
    hazard = hs.material("M_Hazard_Paint", (0.55, 0.24, 0.035), 0.25, 0.62)
    signal = hs.material("M_Signal_Arena", (0.04, 0.28, 0.36), 0.20, 0.5, (0.02, 0.20, 0.28), 0.9)
    parts = []
    parts.append(hs.box("WallShell", (3.0, 0.24, 2.55), (0, 0, 1.28), steel, 0.035))
    for x in (-1.42, 0.0, 1.42):
        parts.append(hs.box(f"WallPillar_{x}", (0.22, 0.34, 2.65), (x, 0, 1.32), steel, 0.028))
        for j in range(4):
            parts.append(hs.cylinder(f"PillarBolt_{x}_{j}", 0.035, 0.03, (x, -0.18, 0.35 + j * 0.62), (math.pi / 2, 0, 0), rust, vertices=6, bevel=0.004))
    for side in (-1, 1):
        parts.append(hs.box(f"InsetPanel_{side}", (1.18, 0.055, 1.05), (side * 0.70, -0.135, 1.55), dark, 0.015))
        parts.append(hs.box(f"LowerPanel_{side}", (1.18, 0.055, 0.72), (side * 0.70, -0.135, 0.52), dark, 0.015))
        for j in range(3):
            parts.append(hs.box(f"PanelRib_{side}_{j}", (1.12, 0.035, 0.055), (side * 0.70, -0.172, 1.18 + j * 0.36), steel, 0.008))
    # armored door frame (decorative, off-center)
    parts.append(hs.box("DoorFrame", (0.92, 0.08, 1.88), (-0.0, -0.17, 1.10), steel, 0.03))
    parts.append(hs.box("DoorLeaf", (0.68, 0.07, 1.58), (0, -0.205, 1.08), dark, 0.022))
    parts.append(hs.box("DoorWindow", (0.30, 0.03, 0.20), (0, -0.25, 1.48), signal, 0.008))
    for side in (-1, 1):
        parts.append(hs.box(f"DoorBar_{side}", (0.045, 0.06, 0.52), (side * 0.22, -0.245, 1.0), rust, 0.01))
        parts.append(hs.cylinder(f"DoorHinge_{side}", 0.05, 0.16, (side * 0.39, -0.20, 0.55 + (0.4 if side > 0 else 0.0)), (0, 0, 0), steel, vertices=10, bevel=0.008))
    parts.append(hs.cylinder("DoorLock", 0.085, 0.055, (0.20, -0.28, 1.0), (math.pi / 2, 0, 0), hazard, vertices=12, bevel=0.01))
    # pipe run + vent + hazard chevrons
    parts.append(hs.pipe("WallPipeHigh", [(-1.25, -0.24, 2.20), (-0.45, -0.24, 2.20), (0.0, -0.26, 2.06), (0.48, -0.24, 2.20), (1.25, -0.24, 2.20)], 0.065, rust))
    for x in (-1.0, -0.55, 0.55, 1.0):
        parts.append(hs.box(f"PipeClamp_{x}", (0.10, 0.18, 0.18), (x, -0.22, 2.20), steel, 0.01))
    for i in range(6):
        parts.append(hs.box(f"VentSlat_{i}", (0.44, 0.045, 0.045), (0.94, -0.185, 1.30 + i * 0.075), rust, 0.006))
    parts.append(hs.box("VentFrame", (0.56, 0.05, 0.56), (0.94, -0.155, 1.49), steel, 0.016))
    for i in range(5):
        parts.append(hs.box(f"HazardChevron_{i}", (0.20, 0.03, 0.09), (-1.05 + i * 0.26, -0.18, 1.06), hazard, 0.006, rot=(0, 0, 0.38)))
    parts.append(hs.box("TopSignal", (0.94, 0.06, 0.08), (0.72, -0.17, 2.38), signal, 0.008))
    for side in (-1, 1):
        parts.append(hs.box(f"WallFoot_{side}", (1.10, 0.46, 0.14), (0, 0, 0.07), steel, 0.022))
    return export_group(OUT_ARENA, "dz_bulkhead_wall", parts, set())

def build_diorama_plinth():
    hs.reset_scene()
    steel = hs.material("M_Steel_Arena", (0.18, 0.23, 0.27), 0.68, 0.44)
    dark = hs.material("M_Dark", (0.035, 0.045, 0.052), 0.35, 0.80)
    rust = hs.material("M_Rust_Heat", (0.26, 0.10, 0.045), 0.32, 0.80)
    signal = hs.material("M_Signal_Arena", (0.04, 0.32, 0.42), 0.20, 0.5, (0.02, 0.24, 0.34), 1.0)
    parts = []
    parts.append(hs.lathe("DioramaPlinth", [(0.78, 0.0), (0.82, 0.10), (0.76, 0.22), (0.66, 0.28), (0.62, 0.36), (0.58, 0.40)], mat=steel, segments=8, bevel=0.018))
    parts.append(hs.lathe("DioramaUpper", [(0.64, 0.40), (0.62, 0.45), (0.56, 0.47), (0.54, 0.46)], mat=dark, segments=8, bevel=0.012))
    parts.append(hs.lathe("DioramaGrate", [(0.52, 0.465), (0.50, 0.475), (0.30, 0.475), (0.28, 0.465)], mat=rust, segments=8, bevel=0.0))
    for i in range(8):
        a = math.tau * i / 8 + 0.2
        parts.append(hs.box(f"PlinthBolt_{i}", (0.08, 0.08, 0.05), (math.cos(a) * 0.72, math.sin(a) * 0.72, 0.25), rust, 0.008, rot=(0, 0, a)))
        parts.append(hs.box(f"PlinthRail_{i}", (0.035, 0.26, 0.06), (math.cos(a) * 0.58, math.sin(a) * 0.58, 0.40), steel, 0.006, rot=(0, 0, a)))
    for i in range(4):
        a = math.pi / 4 + i * math.pi / 2
        parts.append(hs.box(f"GrateBar_{i}", (0.06, 0.42, 0.025), (math.cos(a) * 0.22, math.sin(a) * 0.22, 0.485), dark, 0.004, rot=(0, 0, a)))
    parts.append(hs.cylinder("DioramaSignal", 0.035, 0.70, (0, -0.70, 0.36), (0, math.pi / 2, 0), signal, vertices=8, bevel=0.0))
    for i in range(4):
        a = i * math.pi / 2 + 0.2
        parts.append(hs.box(f"PlinthFoot_{i}", (0.18, 0.16, 0.10), (math.cos(a) * 0.74, math.sin(a) * 0.74, 0.05), dark, 0.012, rot=(0, 0, a)))
    return export_group(OUT_HOME, "dz_diorama_plinth", parts, set(), budget=6000)

if __name__ == "__main__":
    print("floor_plate", build_floor_plate())
    print("service_pylon", build_service_pylon())
    print("overhead_gantry", build_overhead_gantry())
    print("cable_trench", build_cable_trench())
    print("bulkhead_wall", build_bulkhead_wall())
    print("diorama_plinth", build_diorama_plinth())
