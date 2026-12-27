#!/usr/bin/env python3
"""Deterministic additive VFX sprite textures for Deadline: Zero (v5 visual pass).

Generates 128 px RGBA sprites into godot/assets/generated/textures/:
  fx_spark.png   soft hot core with falloff (impact/muzzle sparks)
  fx_ring.png    thin expanding shock ring (ground bursts / dash)
  fx_flare.png   star flare with 4 streaks (muzzle flash / kill flash)
  fx_streak.png  elongated speed streak (dash burst)
Sampled with DeadlineZero/DZFxBillboard (additive) via billboarded quads.
"""
from __future__ import annotations

import sys
from pathlib import Path

import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "godot/assets/generated/textures"
SIZE = 128


def grid():
    yy, xx = np.mgrid[0:SIZE, 0:SIZE].astype(np.float32)
    cx = (SIZE - 1) * 0.5
    u = (xx - cx) / cx
    v = (yy - cx) / cx
    return u, v


def save(name: str, rgb: np.ndarray, alpha: np.ndarray) -> float:
    arr = np.zeros((SIZE, SIZE, 4), dtype=np.float32)
    arr[..., :3] = np.clip(rgb, 0.0, 1.0)
    arr[..., 3] = np.clip(alpha, 0.0, 1.0)
    path = OUT / f"{name}.png"
    Image.fromarray((arr * 255.0 + 0.5).astype(np.uint8), "RGBA").save(path, optimize=True)
    return path.stat().st_size


def make_spark():
    u, v = grid()
    r = np.sqrt(u * u + v * v)
    core = np.exp(-(r * r) / 0.012)
    halo = np.exp(-(r * r) / 0.16)
    alpha = np.clip(core * 1.15 + halo * 0.55, 0.0, 1.0) * np.clip(1.0 - r, 0.0, 1.0) ** 0.35
    hot = np.clip(core, 0.0, 1.0)
    rgb = np.zeros((SIZE, SIZE, 3), dtype=np.float32)
    rgb[..., 0] = 1.0
    rgb[..., 1] = 0.72 + 0.28 * hot
    rgb[..., 2] = 0.34 + 0.62 * hot
    return rgb, alpha


def make_ring():
    u, v = grid()
    r = np.sqrt(u * u + v * v)
    dist = np.abs(r - 0.80)
    band = np.exp(-(dist * dist) / 0.0022)
    glow = np.exp(-(dist * dist) / 0.020)
    inner = np.clip(0.10 - np.abs(r - 0.68) * 0.25, 0.0, 1.0)
    alpha = np.clip(band * 1.0 + glow * 0.35 + inner * 0.25, 0.0, 1.0) * np.clip((1.0 - r) * 12.0, 0.0, 1.0)
    rgb = np.zeros((SIZE, SIZE, 3), dtype=np.float32)
    rgb[..., 0] = 1.0
    rgb[..., 1] = 0.86
    rgb[..., 2] = 0.70
    return rgb, alpha


def make_flare():
    u, v = grid()
    r = np.sqrt(u * u + v * v)
    core = np.exp(-(r * r) / 0.010)
    horiz = np.exp(-(v * v) / 0.0025) * np.exp(-(u * u) / 0.30)
    vert = np.exp(-(u * u) / 0.0025) * np.exp(-(v * v) / 0.18)
    diag_a = np.exp(-((u - v) * (u - v)) / 0.006) * np.exp(-(r * r) / 0.12) * 0.30
    diag_b = np.exp(-((u + v) * (u + v)) / 0.006) * np.exp(-(r * r) / 0.12) * 0.30
    alpha = np.clip(core * 1.1 + horiz * 0.55 + vert * 0.45 + diag_a + diag_b, 0.0, 1.0)
    alpha *= np.clip((1.05 - r) * 4.0, 0.0, 1.0)
    hot = np.clip(core + horiz * 0.4, 0.0, 1.0)
    rgb = np.zeros((SIZE, SIZE, 3), dtype=np.float32)
    rgb[..., 0] = 1.0
    rgb[..., 1] = 0.78 + 0.22 * hot
    rgb[..., 2] = 0.42 + 0.55 * hot
    return rgb, alpha


def make_streak():
    u, v = grid()
    body = np.exp(-(v * v) / 0.020) * np.clip(1.0 - np.abs(u), 0.0, 1.0) ** 1.4
    head = np.exp(-((u + 0.45) * (u + 0.45)) / 0.08) * np.exp(-(v * v) / 0.05)
    alpha = np.clip(body * 0.85 + head * 0.65, 0.0, 1.0)
    rgb = np.zeros((SIZE, SIZE, 3), dtype=np.float32)
    rgb[..., 0] = 0.82 + 0.18 * head
    rgb[..., 1] = 0.90 + 0.10 * head
    rgb[..., 2] = 1.0
    return rgb, alpha


def main() -> int:
    OUT.mkdir(parents=True, exist_ok=True)
    builders = {
        "fx_spark": make_spark,
        "fx_ring": make_ring,
        "fx_flare": make_flare,
        "fx_streak": make_streak,
    }
    count = 0
    for name, builder in builders.items():
        rgb, alpha = builder()
        size = save(name, rgb, alpha)
        print(f"FX_TEXTURE {name}.png {size}B")
        count += 1
    print(f"FX_TEXTURES_OK files={count}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
