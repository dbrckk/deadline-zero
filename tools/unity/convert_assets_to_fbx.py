#!/usr/bin/env python3
"""Convert Godot assets into a Unity-importable tree (FBX + PNG/JPG + WAV)."""
from __future__ import annotations
import shutil
from pathlib import Path
import bpy

ROOT = Path(__file__).resolve().parents[2]
SRC = ROOT / "godot" / "assets"
DST = ROOT / "unity" / "Assets"


def convert_one(src: Path) -> Path:
    rel = src.relative_to(SRC)
    out = DST / "Resources" / "Art" / "Converted" / rel.with_suffix(".fbx")
    out.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(src))
    bpy.ops.export_scene.fbx(
        filepath=str(out), use_selection=False, apply_unit_scale=True,
        apply_scale_options="FBX_SCALE_ALL", bake_space_transform=True,
        add_leaf_bones=False, mesh_smooth_type="FACE", use_mesh_modifiers=True,
        path_mode="COPY", embed_textures=False, bake_anim=True,
        bake_anim_use_all_actions=True, bake_anim_use_nla_strips=True,
        bake_anim_simplify_factor=0.0,
    )
    return out


def main() -> None:
    models = sorted([p for p in SRC.rglob("*") if p.suffix.lower() in {".glb", ".gltf"}])
    tex = sorted([p for p in SRC.rglob("*") if p.suffix.lower() in {".png", ".jpg", ".jpeg"}])
    audio = sorted([p for p in SRC.rglob("*.wav")])
    for src in models:
        convert_one(src)
        print("UNITY_FBX", src.relative_to(SRC))
    for src in tex:
        dst = DST / "Resources" / "Art" / "Textures" / src.relative_to(SRC)
        dst.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(src, dst)
    for src in audio:
        dst = DST / "Resources" / "Audio" / "Authored" / src.name
        dst.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(src, dst)
    print(f"UNITY_ASSET_CONVERSION_OK fbx={len(models)} textures={len(tex)} audio={len(audio)}")


if __name__ == "__main__":
    main()
