#!/usr/bin/env python3
"""Blocking v3 art gate for Deadline: Zero (pure stdlib, Blender not required).

Checks triangle budgets, material sets and hero animation richness measured from the
exported GLB files: rotation travel of the 13 gameplay bones, active-bone count, loop
seams and clip durations.
"""
from __future__ import annotations

import argparse
import json
import math
import struct
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
GEN = ROOT / "godot/assets/generated"

HEROES = ["rook", "vesper", "anvil", "wraith"]
WEAPONS = ["vanguard", "scatter", "rail", "inferno", "cryo", "arc"]
SIGNATURES = ["dz_enemy_runner_blades", "dz_enemy_brute_shoulders", "dz_enemy_charger_ram",
              "dz_enemy_harrier_wings", "dz_enemy_regenerator_sacs", "dz_enemy_elite_crown"]
SIGILS = ["dz_boss_sigil_quarantine", "dz_boss_sigil_cinder", "dz_boss_sigil_reactor",
          "dz_boss_sigil_drowned"]
PICKUPS = ["dz_xp_orb", "dz_medkit", "dz_field_cache"]
FX_TEXTURES = ["fx_spark.png", "fx_ring.png", "fx_flare.png", "fx_streak.png", "fx_puff.png", "cookie_key.png"]
TEXTURE_SETS = ["gear_metal", "gear_polymer", "gear_rubber", "enemy_armor", "boss_metal"]
TEXTURE_FILES = [f"{texture_set}_{suffix}.png"
                 for texture_set in TEXTURE_SETS
                 for suffix in ("albedo", "normal", "orm")] + FX_TEXTURES
GAME_BONES = ["Hips", "Torso", "Head", "UpperArm.L", "UpperArm.R", "LowerArm.L", "LowerArm.R",
              "UpperLeg.L", "UpperLeg.R", "LowerLeg.L", "LowerLeg.R", "Foot.L", "Foot.R"]

# clip: (loop, min_active_bones, min_travel_deg, min_duration_s, max_seam_deg, max_duration_s)
HERO_CLIPS = {
    "Idle_Gun": (True, 10, 150.0, 2.0, 2.0, 4.0),
    "Walk_Gun": (True, 11, 320.0, 1.0, 2.0, 2.0),
    "Run_Gun": (True, 11, 480.0, 0.7, 2.0, 1.2),
    "Idle": (True, 10, 140.0, 2.0, 2.0, 4.0),
    "Run": (True, 11, 480.0, 0.7, 2.0, 1.2),
    "Dash": (True, 10, 180.0, 0.4, 2.0, 0.9),
    "HitReact": (False, 10, 180.0, 0.35, 0.0, 0.7),
    "Death": (False, 11, 380.0, 1.1, 0.0, 2.0),
    "Victory": (False, 10, 220.0, 1.5, 0.0, 2.5),
}
HERO_TRI = (12000, 22000)
HERO_MATS = {"M_Hero_Skin", "M_Hero_Fabric"}

COMPONENT = {5126: ("f", 4), 5123: ("H", 2), 5125: ("I", 4), 5121: ("B", 1)}
NCOMP = {"SCALAR": 1, "VEC2": 2, "VEC3": 3, "VEC4": 4}


def asset_gates():
    gates = {}
    for hero in HEROES:
        gates[f"actors/dz_v2_armor_{hero}.glb"] = (4500, 6200, {"M_Armor_Main", "M_Rubber", "M_Accent_Glow"})
        gates[f"actors/dz_v2_helmet_{hero}.glb"] = (2100, 2900, {"M_Armor_Main", "M_Rubber", "M_Accent_Glow"})
        gates[f"actors/dz_v2_armor_{hero}_lod1.glb"] = (1500, 3000, {"M_Armor_Main", "M_Rubber", "M_Accent_Glow"})
        gates[f"actors/dz_v2_armor_{hero}_lod2.glb"] = (500, 1400, {"M_Armor_Main", "M_Rubber", "M_Accent_Glow"})
    for weapon in WEAPONS:
        gates[f"weapons/dz_weapon_{weapon}.glb"] = (4200, 7000, {"M_Gunmetal", "M_Polymer", "M_Accent_Glow"})
    gates["enemies/dz_enemy_armor_basic.glb"] = (4200, 6500, {"M_Enemy_Armor", "M_Enemy_Glow"})
    gates["enemies/dz_enemy_armor_chubby.glb"] = (4200, 6500, {"M_Enemy_Armor", "M_Enemy_Glow"})
    for sig in SIGNATURES:
        gates[f"enemies/{sig}.glb"] = (2200, 6500, None)
    gates["enemies/dz_boss_frame.glb"] = (8000, 14500, {"M_Boss_Metal", "M_Boss_Trim", "M_Boss_Glow"})
    for sigil in SIGILS:
        gates[f"enemies/{sigil}.glb"] = (2000, 5000, {"M_Boss_Metal", "M_Boss_Trim", "M_Boss_Glow"})
    gates["pickups/dz_xp_orb.glb"] = (420, 700, None)
    gates["pickups/dz_medkit.glb"] = (700, 1200, None)
    gates["pickups/dz_field_cache.glb"] = (900, 1400, None)
    return gates


def load_glb(path: Path):
    data = path.read_bytes()
    if data[:4] != b"glTF":
        raise ValueError("not a GLB")
    jlen, _ = struct.unpack_from("<II", data, 12)
    doc = json.loads(data[20:20 + jlen])
    return doc, data[20 + jlen + 8:]


def count_tris(doc):
    acc = doc.get("accessors", [])
    total = 0
    for mesh in doc.get("meshes", []):
        for prim in mesh.get("primitives", []):
            if prim.get("mode", 4) != 4:
                continue
            if "indices" in prim:
                total += int(acc[prim["indices"]]["count"]) // 3
            else:
                pos = prim.get("attributes", {}).get("POSITION")
                if pos is not None:
                    total += int(acc[pos]["count"]) // 3
    return total


def read_accessor(doc, binbuf, index):
    acc = doc["accessors"][index]
    bv = doc["bufferViews"][acc["bufferView"]]
    fmt, size = COMPONENT[acc["componentType"]]
    ncomp = NCOMP[acc["type"]]
    stride = bv.get("byteStride") or (size * ncomp)
    off = bv.get("byteOffset", 0) + acc.get("byteOffset", 0)
    out = []
    for i in range(int(acc["count"])):
        vals = struct.unpack_from("<" + fmt * ncomp, binbuf, off + i * stride)
        out.append(vals if ncomp > 1 else vals[0])
    return out


def quat_angle_deg(q1, q2):
    dot = abs(sum(a * b for a, b in zip(q1, q2)))
    return math.degrees(2.0 * math.acos(max(-1.0, min(1.0, dot))))


def clip_metrics(doc, binbuf):
    nodes = doc.get("nodes", [])
    acc = doc.get("accessors", [])
    metrics = {}
    for anim in doc.get("animations", []):
        bone_q = {}
        duration = 0.0
        for ch in anim.get("channels", []):
            target = ch.get("target", {})
            if target.get("path") != "rotation":
                continue
            node = nodes[target.get("node", 0)] if nodes else {}
            if node.get("name", "") not in GAME_BONES:
                continue
            sampler = anim["samplers"][ch["sampler"]]
            bone_q[node["name"]] = read_accessor(doc, binbuf, sampler["output"])
            inp = acc[sampler["input"]]
            if inp.get("max"):
                duration = max(duration, float(inp["max"][0]))
        travel = {}
        seam = 0.0
        for bone, q in bone_q.items():
            if len(q) < 2:
                continue
            travel[bone] = sum(quat_angle_deg(q[i], q[i + 1]) for i in range(len(q) - 1))
            seam = max(seam, quat_angle_deg(q[0], q[-1]))
        metrics[anim.get("name", "")] = {
            "active_bones": sum(1 for v in travel.values() if v > 8.0),
            "travel_deg": sum(travel.values()),
            "seam_deg": seam,
            "duration": duration,
        }
    return metrics


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--json", default="")
    args = parser.parse_args()
    failures = []
    report = {"assets": {}, "heroes": {}, "textures": []}

    for texture_file in TEXTURE_FILES:
        path = GEN / "textures" / texture_file
        if not path.exists():
            failures.append(f"textures/{texture_file}: missing")
            print(f"ART_V3 FAIL textures/{texture_file} missing")
            continue
        report["textures"].append(texture_file)

    for rel, (lo, hi, mats) in sorted(asset_gates().items()):
        path = GEN / rel
        if not path.exists():
            failures.append(f"{rel}: missing")
            continue
        doc, _ = load_glb(path)
        tris = count_tris(doc)
        found_mats = {m.get("name", "") for m in doc.get("materials", [])}
        report["assets"][rel] = {"tris": tris, "materials": sorted(found_mats)}
        ok = lo <= tris <= hi and (mats is None or mats <= found_mats)
        if not ok:
            failures.append(f"{rel}: tris={tris} bounds=[{lo},{hi}] mats={sorted(found_mats)}")
            print(f"ART_V3 FAIL {rel} tris={tris} bounds=[{lo},{hi}] mats={sorted(found_mats)}")
        else:
            print(f"ART_V3 OK {rel} tris={tris}")

    for hero in HEROES:
        rel = f"actors/dz_{hero}_v2.glb"
        doc, binbuf = load_glb(GEN / rel)
        tris = count_tris(doc)
        mats = {m.get("name", "") for m in doc.get("materials", [])}
        metrics = clip_metrics(doc, binbuf)
        report["heroes"][hero] = {"tris": tris, "clips": {k: {kk: round(vv, 2) for kk, vv in v.items()}
                                                         for k, v in metrics.items()}}
        ok = HERO_TRI[0] <= tris <= HERO_TRI[1] and HERO_MATS <= mats
        if not ok:
            failures.append(f"{rel}: tris={tris} mats={sorted(mats)}")
        for clip, (loop, min_active, min_travel, min_dur, max_seam, max_dur) in HERO_CLIPS.items():
            m = metrics.get(clip)
            if m is None:
                failures.append(f"{rel}: clip {clip} missing")
                print(f"ART_V3 FAIL {rel} clip={clip} missing")
                continue
            bad = []
            if m["active_bones"] < min_active:
                bad.append(f"active={m['active_bones']}<{min_active}")
            if m["travel_deg"] < min_travel:
                bad.append(f"travel={m['travel_deg']:.0f}<{min_travel:.0f}")
            if m["duration"] < min_dur or m["duration"] > max_dur:
                bad.append(f"dur={m['duration']:.2f}")
            if loop and m["seam_deg"] > max_seam:
                bad.append(f"seam={m['seam_deg']:.1f}>{max_seam}")
            if bad:
                failures.append(f"{rel} clip={clip} " + " ".join(bad))
                print(f"ART_V3 FAIL {rel} clip={clip} " + " ".join(bad))
        print(f"ART_V3 HERO {hero} tris={tris} clips={len(metrics)}")

    if args.json:
        out = ROOT / args.json
        out.parent.mkdir(parents=True, exist_ok=True)
        out.write_text(json.dumps({"failures": failures, **report}, indent=2))
    if failures:
        print(f"ART_V3_GATE_FAIL failures={len(failures)}")
        return 1
    print(f"ART_V3_GATE_OK assets={len(report['assets'])} heroes={len(report['heroes'])} textures={len(report['textures'])}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
