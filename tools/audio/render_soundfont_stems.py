#!/usr/bin/env python3
"""Render deterministic melodic note stems from GeneralUser GS using tinysoundfont.

This is an offline authoring tool (not needed by the CI generator): it bakes a
small set of mono note sources into art_sources/audio/soundfont/ so that
generate_deadline_zero_audio.py can sequence sampled melodic layers using only
stdlib wave + numpy.

Usage:
    /opt/data/venvs/audio/bin/python tools/audio/render_soundfont_stems.py \
        --sf2 /opt/data/tools/sf2/GeneralUser-GS.sf2
"""
from __future__ import annotations

import argparse
import wave
from pathlib import Path

import numpy as np
import tinysoundfont

SR = 24_000
ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "art_sources" / "audio" / "soundfont"

# name -> (preset 0-based, midi_start, midi_end, hold_s, release_s, peak)
INSTRUMENTS = {
    "bass": (38, 33, 57, 0.60, 0.55, 0.78),   # Synth Bass 1
    "pad": (89, 45, 65, 2.00, 0.90, 0.70),    # Warm Pad
    "arp": (98, 55, 86, 0.28, 0.70, 0.72),    # Crystal
    "lead": (81, 67, 81, 0.95, 0.60, 0.72),   # Saw Lead
    "brass": (62, 45, 64, 0.45, 0.65, 0.72),  # Synth Brass 1
}


def save_mono(path: Path, samples: np.ndarray) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    peak = float(np.max(np.abs(samples))) + 1e-9
    pcm = np.clip(samples / peak * 0.78, -0.999, 0.999)
    pcm16 = (pcm * 32767.0).astype("<i2")
    with wave.open(str(path), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes(pcm16.tobytes())


def render(sf2: Path) -> None:
    synth = tinysoundfont.Synth(gain=0.0, samplerate=SR)
    sfid = synth.sfload(str(sf2))
    for name, (preset, lo, hi, hold_s, release_s, peak) in INSTRUMENTS.items():
        synth.program_change(0, preset)
        for midi in range(lo, hi + 1):
            synth.notes_off(0)
            synth.sounds_off(0)
            synth.noteon(0, midi, 108)
            hold = np.frombuffer(synth.generate(int(hold_s * SR)), dtype=np.float32).reshape(-1, 2)
            synth.noteoff(0, midi)
            rel = np.frombuffer(synth.generate(int(release_s * SR)), dtype=np.float32).reshape(-1, 2)
            mono = np.concatenate([hold, rel], axis=0).mean(axis=1).astype(np.float32)
            # Gentle edge fades so sequenced notes never click.
            a = min(len(mono) // 4, int(0.003 * SR))
            r = min(len(mono) // 4, int(0.03 * SR))
            mono[:a] *= np.linspace(0.0, 1.0, a, dtype=np.float32)
            mono[-r:] *= np.linspace(1.0, 0.0, r, dtype=np.float32)
            p = float(np.max(np.abs(mono))) + 1e-9
            save_mono(OUT / name / f"{midi}.wav", mono / p * peak)
        print(f"rendered {name}: {hi - lo + 1} notes")
    print(f"DZ_SF2_STEMS_OK {OUT}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--sf2", default="/opt/data/tools/sf2/GeneralUser-GS.sf2")
    args = parser.parse_args()
    render(Path(args.sf2))
