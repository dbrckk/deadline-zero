#!/usr/bin/env python3
"""Generate deterministic CC0-style PBR textures for survivor skin and fabric.

Outputs 1024px skin albedo/normal/ORM and 512px weave fabric albedo/normal/ORM
under godot/assets/generated/textures/. Uses numpy + Pillow only.
"""
from __future__ import annotations
import math
from pathlib import Path
import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "godot/assets/generated/textures"
SEED = 20261222


def _noise(h: int, w: int, rng: np.random.Generator) -> np.ndarray:
    return rng.random((h, w), dtype=np.float32)


def _blur(a: np.ndarray, passes: int = 2) -> np.ndarray:
    out = a.copy()
    for _ in range(passes):
        out = (out + np.roll(out, 1, 0) + np.roll(out, -1, 0) + np.roll(out, 1, 1) + np.roll(out, -1, 1)) / 5.0
    return out


def save_map(name: str, rgb: np.ndarray) -> None:
    OUT.mkdir(parents=True, exist_ok=True)
    arr = np.clip(rgb, 0.0, 1.0)
    Image.fromarray((arr * 255.0 + 0.5).astype(np.uint8), "RGB").save(OUT / name, optimize=True)


def normal_from_height(height: np.ndarray, strength: float) -> np.ndarray:
    dx = np.roll(height, -1, 1) - np.roll(height, 1, 1)
    dy = np.roll(height, -1, 0) - np.roll(height, 1, 0)
    nx = -dx * strength
    ny = -dy * strength
    nz = np.ones_like(height)
    length = np.sqrt(nx * nx + ny * ny + nz * nz) + 1e-6
    return np.stack([(nx / length) * 0.5 + 0.5, (ny / length) * 0.5 + 0.5, (nz / length) * 0.5 + 0.5], axis=-1)


def build_skin(size: int = 2048) -> None:
    rng = np.random.default_rng(SEED)
    coarse = _blur(_noise(size, size, rng), 6)
    mid = _blur(_noise(size, size, rng), 2)
    pores = _noise(size, size, rng)
    variation = (coarse - 0.5) * 0.16 + (mid - 0.5) * 0.08 + (pores - 0.5) * 0.035
    base = np.array([0.56, 0.38, 0.29], dtype=np.float32)
    albedo = base[None, None, :] + variation[..., None] * np.array([1.0, 0.72, 0.58], dtype=np.float32)
    # Subtle redder micro-veins / mottling.
    mottle = _blur(_noise(size, size, rng), 4)
    albedo[..., 0] += (mottle - 0.5) * 0.06
    save_map("hero_skin_albedo.png", albedo)
    height = _blur(pores, 1) * 0.6 + mid * 0.4
    save_map("hero_skin_normal.png", normal_from_height(height, 1.1))
    orm = np.zeros((size, size, 3), dtype=np.float32)
    orm[..., 0] = 1.0 - (1.0 - _blur(pores, 2)) * 0.10
    orm[..., 1] = 0.58 + (mid - 0.5) * 0.18
    orm[..., 2] = 0.0
    save_map("hero_skin_orm.png", orm)


def build_fabric(size: int = 2048) -> None:
    rng = np.random.default_rng(SEED + 1)
    yy, xx = np.mgrid[0:size, 0:size].astype(np.float32)
    weave = (np.sin(xx * 0.78) * np.sin(yy * 0.78) * 0.5 + 0.5)
    thread = np.sin(yy * 1.56) * 0.5 + 0.5
    noise = _blur(_noise(size, size, rng), 2)
    base = np.array([0.055, 0.070, 0.082], dtype=np.float32)
    albedo = base[None, None, :] * (0.78 + weave[..., None] * 0.30 + (noise[..., None] - 0.5) * 0.10)
    albedo[..., 2] += weave * 0.012
    save_map("hero_fabric_albedo.png", albedo)
    height = weave * 0.55 + thread * 0.25 + noise * 0.20
    save_map("hero_fabric_normal.png", normal_from_height(height, 2.2))
    orm = np.zeros((size, size, 3), dtype=np.float32)
    orm[..., 0] = 1.0 - (1.0 - weave) * 0.18
    orm[..., 1] = 0.80 + (noise - 0.5) * 0.12
    orm[..., 2] = 0.0
    save_map("hero_fabric_orm.png", orm)


def build_armor(size: int = 2048) -> None:
    rng = np.random.default_rng(SEED + 2)
    yy, xx = np.mgrid[0:size, 0:size].astype(np.float32)
    brushed = np.sin(yy * 5.5 + np.sin(xx * 0.10) * 1.5) * 0.5 + 0.5
    coarse = _blur(_noise(size, size, rng), 7)
    fine = _noise(size, size, rng)
    scratches = np.zeros((size, size), dtype=np.float32)
    for _ in range(140):
        x0 = int(rng.integers(0, size)); y0 = int(rng.integers(0, size))
        length = int(rng.integers(30, 180)); angle = rng.random() * 0.9 + 0.3
        for step in range(length):
            px = int(x0 + math.cos(angle) * step) % size
            py = int(y0 + math.sin(angle) * step) % size
            scratches[py, px] = max(scratches[py, px], float(rng.random()) * 0.7)
    base = np.array([0.050, 0.072, 0.088], dtype=np.float32)
    albedo = base[None, None, :] * (0.76 + brushed[..., None] * 0.22 + (coarse[..., None] - 0.5) * 0.28)
    albedo += (scratches[..., None] * np.array([0.34, 0.40, 0.44], dtype=np.float32))
    albedo += (fine[..., None] - 0.5) * 0.025
    save_map("hero_armor_albedo.png", albedo)
    height = brushed * 0.25 + coarse * 0.45 + scratches * 2.0 + fine * 0.15
    save_map("hero_armor_normal.png", normal_from_height(height, 2.6))
    orm = np.zeros((size, size, 3), dtype=np.float32)
    orm[..., 0] = 1.0 - (1.0 - coarse) * 0.18 - scratches * 0.25
    orm[..., 1] = np.clip(0.46 + (coarse - 0.5) * 0.35 - scratches * 0.22, 0.12, 0.85)
    orm[..., 2] = np.clip(0.62 + (brushed - 0.5) * 0.18 - scratches * 0.35, 0.15, 0.95)
    save_map("hero_armor_orm.png", orm)


MPFB_SKIN_SOURCES = {
    "rook": "young_caucasian_male/young_lightskinned_male_diffuse.png",
    "vesper": "young_asian_female/young_lightskinned_female_diffuse3.png",
    "anvil": "young_african_male/young_darkskinned_male_diffuse.png",
    "wraith": "middleage_caucasian_female/middleage_lightskinned_female_diffuse.png",
}
MPFB_SKINS_ROOT = Path("/opt/data/.config/blender/4.5/extensions/.user/user_default/mpfb/data/skins")


def build_mpfb_skin_maps(size: int = 2048) -> None:
    """Use installed MakeHuman CC0 skin diffuse maps when available; otherwise
    keep the procedural skin albedo as fallback."""
    for hero, rel in MPFB_SKIN_SOURCES.items():
        src = MPFB_SKINS_ROOT / rel
        if not src.exists():
            continue
        im = Image.open(src).convert("RGB")
        if im.size != (size, size):
            im = im.resize((size, size), Image.LANCZOS)
        # Keep a small warm grade so the pale MakeHuman diffuse sits in the
        # dark containment palette without losing pore/detail contrast.
        arr = np.asarray(im, dtype=np.float32) / 255.0
        arr = np.clip(arr * np.array([0.90, 0.82, 0.78], dtype=np.float32), 0.0, 1.0)
        save_map(f"hero_skin_albedo_{hero}.png", arr)
        if hero == "rook":
            save_map("hero_skin_albedo.png", arr)


if __name__ == "__main__":
    build_skin()
    build_fabric()
    build_armor()
    build_mpfb_skin_maps()
    files = sorted(p.name for p in OUT.glob("hero_*_*.png"))
    print(f"CHARACTER_TEXTURES_OK files={len(files)} names={','.join(files)}")
