#!/usr/bin/env python3
"""Author production vent, medkit and XP pickup GLBs for DEADLINE ZERO."""
from __future__ import annotations
import math, sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
import dz_hard_surface as hs

ROOT = Path(__file__).resolve().parents[2]
OUT_HAZ = ROOT / "godot/assets/generated/hazards"
OUT_PICK = ROOT / "godot/assets/generated/pickups"

def export_group(out_dir, asset_id, parts, hooks, budget=6000):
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

def build_sector_vent():
    hs.reset_scene()
    collar = hs.material("M_Vent_Collar", (0.24, 0.25, 0.26), 0.25, 0.86)
    grate = hs.material("M_Vent_Grate", (0.13, 0.15, 0.17), 0.65, 0.62)
    glow = hs.material("M_Glow_Vent", (0.9, 0.32, 0.05), 0.0, 0.35, (1.0, 0.28, 0.04), 2.2)
    rust = hs.material("M_Rust_Heat", (0.26, 0.10, 0.045), 0.32, 0.80)
    parts = []
    parts.append(hs.lathe("HazardCollar", [(0.95, 0.0), (0.96, 0.10), (0.86, 0.15), (0.74, 0.15), (0.72, 0.10)], mat=collar, segments=8, bevel=0.018))
    for i in range(8):
        a = math.tau * i / 8 + 0.2
        parts.append(hs.box(f"CollarClamp_{i}", (0.16, 0.16, 0.08), (math.cos(a) * 0.82, math.sin(a) * 0.82, 0.14), rust, 0.012, rot=(0, 0, a)))
        parts.append(hs.cylinder(f"CollarBolt_{i}", 0.04, 0.035, (math.cos(a) * 0.83, math.sin(a) * 0.83, 0.19), mat=grate, vertices=6, bevel=0.005))
    parts.append(hs.lathe("CollarRecess", [(0.72, 0.09), (0.70, 0.06), (0.52, 0.06), (0.50, 0.09)], mat=rust, segments=16, bevel=0.0))
    for side in (-1, 1):
        parts.append(hs.cylinder(f"FeedPipe_{side}", 0.10, 0.62, (side * 0.88, 0.0, 0.12), (0, math.pi / 2, 0), rust, vertices=12, bevel=0.012))
        parts.append(hs.box(f"FeedFlange_{side}", (0.10, 0.30, 0.24), (side * 0.58, 0.0, 0.12), grate, 0.014))
    # separate hook VentGrate: slatted cross grate
    slats = []
    for i in range(9):
        slats.append(hs.box(f"VentSlatX_{i}", (0.075, 1.07, 0.06), (-0.44 + i * 0.11, 0, 0.165), grate, 0.008))
    for j in range(3):
        slats.append(hs.box(f"VentBraceY_{j}", (0.98, 0.06, 0.07), (0, -0.34 + j * 0.34, 0.19), rust, 0.008))
    grate_obj = hs.join_objects(slats, "VentGrate")
    core = hs.cylinder("VentCore", 0.36, 0.055, (0, 0, 0.115), mat=glow, vertices=18, bevel=0.0)
    for i in range(6):
        a = math.tau * i / 6 + 0.25
        parts.append(hs.box(f"GuardBar_{i}", (0.045, 0.26, 0.05), (math.cos(a) * 0.52, math.sin(a) * 0.52, 0.17), grate, 0.006, rot=(0, 0, a)))
    for i in range(4):
        a = i * math.pi / 2 + 0.4
        parts.append(hs.box(f"RootTab_{i}", (0.22, 0.18, 0.08), (math.cos(a) * 0.98, math.sin(a) * 0.98, 0.04), grate, 0.012, rot=(0, 0, a)))
    parts.append(grate_obj); parts.append(core)
    return export_group(OUT_HAZ, "dz_sector_vent", parts, {grate_obj, core}, budget=4000)

def build_medkit():
    hs.reset_scene()
    case = hs.material("M_Case", (0.08, 0.16, 0.13), 0.48, 0.46)
    trim = hs.material("M_Trim", (0.18, 0.24, 0.22), 0.62, 0.38)
    rub = hs.material("M_Dark", (0.035, 0.045, 0.05), 0.20, 0.86)
    glow = hs.material("M_Glow_Cross", (0.32, 1.0, 0.66), 0.0, 0.3, (0.16, 1.0, 0.54), 2.4)
    parts = []
    body = hs.box("MedKitBody", (0.42, 0.32, 0.24), (0, 0, 0.16), case, 0.028)
    parts.append(body)
    parts.append(hs.box("MedKitLid", (0.36, 0.27, 0.045), (0, 0, 0.30), trim, 0.015))
    parts.append(hs.box("MedKitBaseRail", (0.45, 0.35, 0.035), (0, 0, 0.045), rub, 0.01))
    for side in (-1, 1):
        parts.append(hs.box(f"Latch_{side}", (0.06, 0.055, 0.085), (side * 0.13, -0.165, 0.255), trim, 0.01))
        parts.append(hs.box(f"CornerGuard_{side}", (0.06, 0.055, 0.22), (side * 0.205, -0.145, 0.16), rub, 0.012))
        parts.append(hs.box(f"CornerGuardRear_{side}", (0.06, 0.055, 0.22), (side * 0.205, 0.145, 0.16), rub, 0.012))
    parts.append(hs.box("HandleTop", (0.18, 0.035, 0.03), (0, 0.17, 0.255), trim, 0.01))
    for side in (-1, 1):
        parts.append(hs.box(f"HandlePost_{side}", (0.03, 0.035, 0.07), (side * 0.08, 0.17, 0.225), trim, 0.008))
    cross_a = hs.box("MedKitCrossLong", (0.20, 0.032, 0.05), (0, 0, 0.335), glow, 0.008)
    cross_b = hs.box("MedKitCrossShort", (0.05, 0.032, 0.18), (0, 0, 0.335), glow, 0.008)
    cross = hs.join_objects([cross_a, cross_b], "MedKitCross")
    parts.append(cross)
    for side in (-1, 1):
        parts.append(hs.box(f"SideStrap_{side}", (0.03, 0.30, 0.05), (side * 0.222, 0, 0.21), rub, 0.006))
    return export_group(OUT_PICK, "dz_medkit", parts, {body, cross}, budget=2500)

def build_xp_orb():
    hs.reset_scene()
    core = hs.material("M_Core", (0.12, 0.75, 0.70), 0.35, 0.25, (0.08, 0.85, 0.76), 2.2)
    metal = hs.material("M_Halo", (0.20, 0.24, 0.28), 0.75, 0.38)
    parts = []
    # faceted data capsule generated by lathe (not a raw sphere)
    orb = hs.lathe("XpOrbVisual", [(0.0, -0.17), (0.075, -0.14), (0.13, -0.06), (0.14, 0.02), (0.105, 0.11), (0.055, 0.16), (0.0, 0.18)], mat=core, segments=6, bevel=0.0)
    parts.append(orb)
    for i in range(3):
        a = math.tau * i / 3 + 0.3
        parts.append(hs.box(f"CapsuleFin_{i}", (0.035, 0.13, 0.22), (math.cos(a) * 0.135, math.sin(a) * 0.135, 0.0), metal, 0.008, rot=(0, 0, a)))
        parts.append(hs.box(f"CapsuleClamp_{i}", (0.075, 0.06, 0.055), (math.cos(a) * 0.14, math.sin(a) * 0.14, 0.10), metal, 0.008, rot=(0, 0, a)))
    parts.append(hs.lathe("CapsuleCapTop", [(0.06, 0.16), (0.075, 0.185), (0.04, 0.21), (0.0, 0.215)], mat=metal, segments=12, bevel=0.0))
    parts.append(hs.lathe("CapsuleCapBottom", [(0.0, -0.20), (0.05, -0.195), (0.075, -0.17), (0.06, -0.15)], mat=metal, segments=12, bevel=0.0))
    return export_group(OUT_PICK, "dz_xp_orb", parts, {orb}, budget=1500)

if __name__ == "__main__":
    print("vent", build_sector_vent())
    print("medkit", build_medkit())
    print("xp_orb", build_xp_orb())
