#!/usr/bin/env python3
"""Blocking automated gate for Deadline: Zero AAA art target."""
from __future__ import annotations
from pathlib import Path
import json
import struct
import sys
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
TEXTURES = ROOT / "godot/assets/generated/textures"
GLB_DIR = ROOT / "godot/assets/generated/actors"
errors = []

for name in ["hero_skin_albedo", "hero_skin_normal", "hero_skin_orm",
             "hero_fabric_albedo", "hero_fabric_normal", "hero_fabric_orm",
             "hero_armor_albedo", "hero_armor_normal", "hero_armor_orm"]:
    p = TEXTURES / f"{name}.png"
    if not p.exists():
        errors.append(f"missing {p.name}")
        continue
    im = Image.open(p)
    if im.size != (2048, 2048):
        errors.append(f"{p.name}: size {im.size} != (2048, 2048)")

for hero in ["rook", "vesper", "anvil", "wraith"]:
    sp = TEXTURES / f"hero_skin_albedo_{hero}.png"
    if not sp.exists() or Image.open(sp).size != (2048, 2048):
        errors.append(f"missing/invalid {sp.name}")
    p = GLB_DIR / f"dz_{hero}_v2.glb"
    if not p.exists():
        errors.append(f"missing {p.name}")
        continue
    data = p.read_bytes()
    if data[:4] != b"glTF":
        errors.append(f"{p.name}: not GLB")
        continue
    off = 12
    jlen, _ = struct.unpack_from("<II", data, off)
    meta = json.loads(data[off + 8: off + 8 + jlen])
    clips = len(meta.get("animations", []))
    if clips < 7:
        errors.append(f"{p.name}: clips {clips} < 7")
    materials = {m.get("name") for m in meta.get("materials", [])}
    if "M_Hero_Skin" not in materials or "M_Hero_Fabric" not in materials:
        errors.append(f"{p.name}: missing skin/fabric material split")
    for armor in ["armor", "helmet"]:
        ap = GLB_DIR / f"dz_v2_{armor}_{hero}.glb"
        if not ap.exists():
            errors.append(f"missing {ap.name}")
    for lod in ["lod1", "lod2"]:
        lp = GLB_DIR / f"dz_v2_armor_{hero}_{lod}.glb"
        if not lp.exists():
            errors.append(f"missing {lp.name}")

if errors:
    print("AAA_ART_AUTOMATED_FAIL")
    for e in errors:
        print(" -", e)
    sys.exit(1)
print("AAA_ART_AUTOMATED_OK")
