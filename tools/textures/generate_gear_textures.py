#!/usr/bin/env python3
"""Deterministic procedural PBR gear texture sets for Deadline: Zero (v4 visual pass, v16 1024 px).

Generates 5 sets x {albedo, normal, orm} at 1024 px into godot/assets/generated/textures/.
Albedo maps are near-white grayscale detail so DZCharacterFinish _Tint colours stay meaningful
(metal panel lines, polymer ribs, rubber grain, enemy corrosion, boss grooves).
Sampling in Unity is triplanar (object space) because v3 GLBs are exported without UVs.
"""
from __future__ import annotations

import math
import sys
from pathlib import Path

import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "godot/assets/generated/textures"
SIZE = 1024

SETS = {
    "gear_metal": dict(seed=11, base=(0.86, 0.88, 0.92), rough=(0.34, 0.52), metal=0.88, style="metal"),
    "gear_polymer": dict(seed=23, base=(0.86, 0.88, 0.90), rough=(0.70, 0.86), metal=0.08, style="polymer"),
    "gear_rubber": dict(seed=37, base=(0.84, 0.86, 0.88), rough=(0.84, 0.96), metal=0.0, style="rubber"),
    "enemy_armor": dict(seed=41, base=(0.82, 0.86, 0.80), rough=(0.50, 0.72), metal=0.68, style="enemy"),
    "boss_metal": dict(seed=53, base=(0.86, 0.82, 0.84), rough=(0.38, 0.56), metal=0.90, style="boss"),
}


def periodic_noise(rng: np.random.RandomState, cutoff: float) -> np.ndarray:
    noise = rng.rand(SIZE, SIZE).astype(np.float32)
    spec = np.fft.fft2(noise)
    fy = np.fft.fftfreq(SIZE)[:, None]
    fx = np.fft.fftfreq(SIZE)[None, :]
    mask = np.exp(-(fx * fx + fy * fy) / (2.0 * cutoff * cutoff))
    out = np.real(np.fft.ifft2(spec * mask)).astype(np.float32)
    lo, hi = float(out.min()), float(out.max())
    return (out - lo) / max(hi - lo, 1e-6)


def seam_lines(size: int, spacing: int, width: float) -> np.ndarray:
    coords = np.arange(size, dtype=np.float32)
    d = np.abs(((coords + spacing * 0.5) % spacing) - spacing * 0.5)
    line = np.clip(1.0 - d / max(width, 0.1), 0.0, 1.0)
    return np.maximum(line[:, None], line[None, :])


def rivets(size: int, spacing: int, radius: float) -> np.ndarray:
    yy, xx = np.mgrid[0:size, 0:size].astype(np.float32)
    gx = ((xx + spacing * 0.5) % spacing) - spacing * 0.5
    gy = ((yy + spacing * 0.5) % spacing) - spacing * 0.5
    dist = np.sqrt(gx * gx + gy * gy)
    return np.clip(1.0 - dist / radius, 0.0, 1.0)


def make_set(name: str, cfg: dict) -> list[Path]:
    rng = np.random.RandomState(int(cfg["seed"]))
    scale = SIZE / 512.0
    yy, xx = np.mgrid[0:SIZE, 0:SIZE].astype(np.float32)
    u = xx / SIZE
    v = yy / SIZE

    low = periodic_noise(rng, 6.0)
    mid = periodic_noise(rng, 22.0)
    high = periodic_noise(rng, 90.0)
    style = cfg["style"]
    base = np.array(cfg["base"], dtype=np.float32)

    albedo = np.ones((SIZE, SIZE), dtype=np.float32)
    height = np.zeros((SIZE, SIZE), dtype=np.float32)
    ao = np.ones((SIZE, SIZE), dtype=np.float32)
    rough = np.full((SIZE, SIZE), (cfg["rough"][0] + cfg["rough"][1]) * 0.5, dtype=np.float32)
    metal = np.full((SIZE, SIZE), cfg["metal"], dtype=np.float32)

    if style in ("metal", "boss", "enemy"):
        spacing = int(round((128 if style != "boss" else 170) * scale))
        seams = seam_lines(SIZE, spacing, (3.2 if style != "boss" else 6.0) * scale)
        rivet = rivets(SIZE, spacing, (5.0 if style != "boss" else 7.0) * scale)
        brush = 0.5 + 0.5 * np.sin(yy / scale * (0.55 if style != "boss" else 0.22) + mid * 5.0)
        albedo *= 0.80 + 0.16 * low + 0.08 * high - 0.20 * seams + 0.14 * rivet
        height += 0.35 * rivet - 0.55 * seams + 0.10 * brush + 0.12 * mid
        ao *= 1.0 - 0.45 * seams
        rough += (mid - 0.5) * 0.22 + 0.12 * seams
        metal *= 1.0 - 0.35 * seams - 0.25 * (1.0 - low)

    if style == "boss":
        grooves = 0.5 + 0.5 * np.sin(v * np.pi * 26.0)
        groove_mask = np.clip((grooves - 0.72) * 4.0, 0.0, 1.0)
        albedo *= 1.0 - 0.28 * groove_mask
        height -= 0.65 * groove_mask
        ao *= 1.0 - 0.35 * groove_mask
        rough += 0.14 * groove_mask

    if style == "enemy":
        blotch = np.clip((low - 0.54) * 3.2, 0.0, 1.0)
        pitting = np.clip((high - 0.62) * 3.0, 0.0, 1.0)
        albedo *= 1.0 - 0.26 * blotch - 0.10 * pitting
        albedo = albedo * (1.0 - 0.25 * blotch) + (0.46 * 0.25 * blotch)
        height -= 0.30 * blotch + 0.20 * pitting
        rough += 0.22 * blotch
        metal *= 1.0 - 0.55 * blotch
        ao *= 1.0 - 0.20 * blotch

    if style == "polymer":
        ribs = 0.5 + 0.5 * np.sin(u * np.pi * 48.0)
        cross = 0.5 + 0.5 * np.sin(v * np.pi * 12.0)
        albedo *= 0.82 + 0.14 * ribs + 0.06 * mid
        height += 0.55 * ribs + 0.18 * cross + 0.10 * high
        ao *= 0.86 + 0.14 * ribs
        rough += (low - 0.5) * 0.10
        metal = np.full((SIZE, SIZE), cfg["metal"], dtype=np.float32)

    if style == "rubber":
        grain = periodic_noise(rng, 180.0)
        ridges = 0.5 + 0.5 * np.sin((u + v) * np.pi * 90.0)
        albedo *= 0.78 + 0.16 * grain + 0.08 * ridges
        height += 0.35 * grain + 0.20 * ridges + 0.12 * mid
        ao *= 0.88 + 0.12 * grain
        rough += (grain - 0.5) * 0.10
        metal = np.zeros((SIZE, SIZE), dtype=np.float32)

    # v16: directional scratches + chipped paint/pitting, deterministic and scale-normalized.
    if style in ("metal", "boss", "enemy"):
        angle = 0.24 if style == "metal" else (-0.31 if style == "boss" else 0.42)
        ca, sa = math.cos(angle), math.sin(angle)
        warp = periodic_noise(rng, 24.0)
        line_coord = (u * ca + v * sa) * 90.0 + warp * 1.4
        streak = 0.5 + 0.5 * np.sin(line_coord * np.pi * 2.0)
        scratch = np.clip((streak - 0.90) * 10.0, 0.0, 1.0) * np.clip((mid - 0.38) * 2.4, 0.0, 1.0)
        chips = np.clip((high - 0.74) * 4.5, 0.0, 1.0) * np.clip((low - 0.42) * 2.5, 0.0, 1.0)
        albedo *= 1.0 - 0.16 * scratch - 0.20 * chips
        height -= 0.30 * scratch + 0.22 * chips
        rough += 0.12 * scratch + 0.16 * chips
        metal *= 1.0 - 0.28 * chips
        ao *= 1.0 - 0.10 * chips

    albedo = np.clip(albedo, 0.0, 1.0)
    rough = np.clip(rough, 0.06, 0.98)
    metal = np.clip(metal, 0.0, 1.0)
    ao = np.clip(ao, 0.0, 1.0)

    albedo_rgb = np.clip(albedo[..., None] * base[None, None, :], 0.0, 1.0)

    strength = 2.2
    dx = (np.roll(height, -1, axis=1) - np.roll(height, 1, axis=1)) * strength
    dy = (np.roll(height, -1, axis=0) - np.roll(height, 1, axis=0)) * strength
    nx = -dx
    ny = -dy
    nz = np.ones_like(nx)
    inv = 1.0 / np.sqrt(nx * nx + ny * ny + nz * nz)
    normal_rgb = np.stack(((nx * inv) * 0.5 + 0.5, (ny * inv) * 0.5 + 0.5, (nz * inv) * 0.5 + 0.5), axis=-1)

    orm_rgb = np.stack((ao, rough, metal), axis=-1)

    paths = []
    for suffix, rgb in (("albedo", albedo_rgb), ("normal", normal_rgb), ("orm", orm_rgb)):
        path = OUT / f"{name}_{suffix}.png"
        arr = np.clip(rgb * 255.0 + 0.5, 0.0, 255.0).astype(np.uint8)
        Image.fromarray(arr, "RGB").save(path, optimize=True)
        paths.append(path)
    return paths


def main() -> int:
    OUT.mkdir(parents=True, exist_ok=True)
    count = 0
    for name, cfg in SETS.items():
        paths = make_set(name, cfg)
        for path in paths:
            print(f"GEAR_TEXTURE {path.relative_to(ROOT)} {path.stat().st_size}B")
            count += 1
    print(f"GEAR_TEXTURES_OK sets={len(SETS)} files={count}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
