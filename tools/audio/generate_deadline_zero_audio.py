#!/usr/bin/env python3
"""Deterministic production audio builder for Deadline Zero.

Original project DSP + vendored CC0 Kenney one-shots + baked GeneralUser GS
note stems. Outputs 48 kHz 16-bit WAV. Only stdlib wave + numpy are required
at generation time (the soundfont stems are committed under art_sources/audio).

Seed: 20261220.
"""
from __future__ import annotations

import math
import wave
from pathlib import Path

import numpy as np

SR = 48_000
SEED = 20_261_220
ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "godot" / "assets" / "audio" / "authored"
KENNEY = ROOT / "art_sources" / "audio" / "third_party" / "kenney"
SF_STEMS = ROOT / "art_sources" / "audio" / "soundfont"
OUT.mkdir(parents=True, exist_ok=True)

CUE_PEAK_DB = -1.2
MUSIC_LUFS = -16.0
MUSIC_TP_DB = -1.05
BPM = 96.0
BEAT = 60.0 / BPM
BAR = BEAT * 4.0
MUSIC_SECONDS = 40.0
N_MUSIC = int(round(MUSIC_SECONDS * SR))

_CACHE: dict[str, np.ndarray] = {}


# ---------------------------------------------------------------------------
# IO helpers
# ---------------------------------------------------------------------------
def read_wav(path: Path) -> np.ndarray:
    key = str(path)
    if key in _CACHE:
        return _CACHE[key]
    with wave.open(str(path), "rb") as w:
        ch = w.getnchannels()
        sw = w.getsampwidth()
        sr = w.getframerate()
        raw = w.readframes(w.getnframes())
    assert sw == 2, f"expected 16-bit wav: {path}"
    data = np.frombuffer(raw, dtype="<i2").astype(np.float32) / 32768.0
    if ch > 1:
        data = data.reshape(-1, ch).mean(axis=1)
    if sr != SR:
        n = int(round(len(data) * SR / sr))
        x_old = np.linspace(0.0, 1.0, len(data), endpoint=False)
        x_new = np.linspace(0.0, 1.0, n, endpoint=False)
        data = np.interp(x_new, x_old, data).astype(np.float32)
    _CACHE[key] = data
    return data


def load_src(pack: str, name: str) -> np.ndarray:
    path = KENNEY / pack / "wav" / name
    if not path.exists():
        raise FileNotFoundError(f"missing CC0 source sample {path}")
    return read_wav(path)


def load_note(inst: str, midi: int) -> np.ndarray:
    path = SF_STEMS / inst / f"{midi}.wav"
    if not path.exists():
        raise FileNotFoundError(f"missing soundfont stem {path}")
    return read_wav(path)


def save_wav(name: str, samples: np.ndarray) -> None:
    samples = np.asarray(samples, dtype=np.float32)
    if samples.ndim == 1:
        ch = 1
        data = samples[:, None]
    else:
        ch = samples.shape[1]
        data = samples
    pcm = np.clip(data, -0.999, 0.999)
    pcm16 = (pcm * 32767.0).astype("<i2")
    with wave.open(str(OUT / f"{name}.wav"), "wb") as w:
        w.setnchannels(ch)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes(pcm16.tobytes())
    pk = float(np.max(np.abs(data))) + 1e-12
    rms_v = float(np.sqrt(np.mean(np.square(data.astype(np.float64))))) + 1e-12
    print(
        f"DZ_AUDIO {name}.wav ch={ch} dur={len(data)/SR:.3f}s "
        f"peak={20*math.log10(pk):.2f}dB rms={20*math.log10(rms_v):.2f}dB"
    )


# ---------------------------------------------------------------------------
# Basic DSP
# ---------------------------------------------------------------------------
def db_to_gain(db: float) -> float:
    return 10.0 ** (db / 20.0)


def gain_to_db(g: float) -> float:
    return 20.0 * math.log10(max(float(g), 1e-12))


def rms(x: np.ndarray) -> float:
    return float(np.sqrt(np.mean(np.square(x.astype(np.float64))) + 1e-12))


def peak(x: np.ndarray) -> float:
    return float(np.max(np.abs(x))) + 1e-12


def normalize_peak(x: np.ndarray, peak_db: float = -1.0) -> np.ndarray:
    return (x * (db_to_gain(peak_db) / peak(x))).astype(np.float32)


def normalize_rms(x: np.ndarray, rms_db: float) -> np.ndarray:
    return (x * (db_to_gain(rms_db) / rms(x))).astype(np.float32)


def fade(x: np.ndarray, attack: float = 0.002, release: float = 0.02) -> np.ndarray:
    n = len(x)
    out = np.array(x, dtype=np.float32, copy=True)
    a = min(n // 2, max(1, int(attack * SR)))
    r = min(n // 2, max(1, int(release * SR)))
    env = np.ones(n, dtype=np.float32)
    env[:a] = np.linspace(0.0, 1.0, a, dtype=np.float32)
    env[-r:] *= np.linspace(1.0, 0.0, r, dtype=np.float32)
    if out.ndim == 2:
        env = env[:, None]
    return out * env


def exp_env(n: int, tau: float, attack: float = 0.001) -> np.ndarray:
    t = np.arange(n, dtype=np.float32) / SR
    return ((1.0 - np.exp(-t / max(attack, 1e-4))) * np.exp(-t / max(tau, 1e-4))).astype(np.float32)


def synth_noise(n: int, color: str = "white", seed_offset: int = 0, rng=None) -> np.ndarray:
    if rng is None:
        rng = np.random.default_rng(SEED + seed_offset)
    white = rng.standard_normal(n).astype(np.float32)
    if color == "white":
        return white
    spec = np.fft.rfft(white)
    freqs = np.fft.rfftfreq(n, 1.0 / SR)
    if color == "pink":
        spec[1:] /= np.sqrt(np.maximum(freqs[1:], 1.0))
    elif color == "brown":
        spec[1:] /= np.maximum(freqs[1:], 20.0)
    else:
        raise ValueError(color)
    out = np.fft.irfft(spec, n=n).astype(np.float32)
    return out / peak(out)


def spectral_gain(
    x: np.ndarray,
    lp: float | None = None,
    hp: float | None = None,
    lp_order: float = 4.0,
    hp_order: float = 4.0,
    pad: bool = False,
) -> np.ndarray:
    """Zero-phase spectral filter (12 dB/oct with order=4). Works for mono/stereo."""
    is_mono = x.ndim == 1
    if pad:
        p = min(8192, max(256, 1 << int(math.ceil(math.log2(max(2, len(x) // 8))))))
        x = np.pad(x, (p, p) if is_mono else ((p, p), (0, 0)))
    n = len(x)
    spec = np.fft.rfft(x, axis=0)
    freqs = np.fft.rfftfreq(n, 1.0 / SR)
    g = np.ones_like(freqs)
    if lp:
        g *= 1.0 / np.sqrt(1.0 + (freqs / lp) ** lp_order)
    if hp:
        g *= 1.0 / np.sqrt(1.0 + (hp / np.maximum(freqs, 1e-6)) ** hp_order)
    if not is_mono:
        g = g[:, None]
    out = np.fft.irfft(spec * g, n=n, axis=0).astype(np.float32)
    if pad:
        out = out[p:-p]
    return out


def biquad_rbj(kind: str, f0: float, gain_db: float = 0.0, q: float = 0.7071) -> tuple[np.ndarray, np.ndarray]:
    a = 10.0 ** (gain_db / 40.0)
    w0 = 2.0 * math.pi * f0 / SR
    cw, sw = math.cos(w0), math.sin(w0)
    alpha = sw / (2.0 * q)
    sA = math.sqrt(a)
    if kind == "hp":
        b = [(1 + cw) / 2, -(1 + cw), (1 + cw) / 2]
        aa = [1 + alpha, -2 * cw, 1 - alpha]
    elif kind == "lp":
        b = [(1 - cw) / 2, 1 - cw, (1 - cw) / 2]
        aa = [1 + alpha, -2 * cw, 1 - alpha]
    elif kind == "peak":
        b = [1 + alpha * a, -2 * cw, 1 - alpha * a]
        aa = [1 + alpha / a, -2 * cw, 1 - alpha / a]
    elif kind == "lowshelf":
        b = [
            a * ((a + 1) - (a - 1) * cw + 2 * sA * alpha),
            2 * a * ((a - 1) - (a + 1) * cw),
            a * ((a + 1) - (a - 1) * cw - 2 * sA * alpha),
        ]
        aa = [
            (a + 1) + (a - 1) * cw + 2 * sA * alpha,
            -2 * ((a - 1) + (a + 1) * cw),
            (a + 1) + (a - 1) * cw - 2 * sA * alpha,
        ]
    elif kind == "highshelf":
        b = [
            a * ((a + 1) + (a - 1) * cw + 2 * sA * alpha),
            -2 * a * ((a - 1) + (a + 1) * cw),
            a * ((a + 1) + (a - 1) * cw - 2 * sA * alpha),
        ]
        aa = [
            (a + 1) - (a - 1) * cw + 2 * sA * alpha,
            2 * ((a - 1) - (a + 1) * cw),
            (a + 1) - (a - 1) * cw - 2 * sA * alpha,
        ]
    else:
        raise ValueError(kind)
    return np.array(b, dtype=np.float64), np.array(aa, dtype=np.float64)


def apply_biquad(x: np.ndarray, kind: str, f0: float, gain_db: float = 0.0, q: float = 0.7071) -> np.ndarray:
    """Spectral-domain evaluation of an RBJ biquad (zero-phase magnitude, circular)."""
    b, a = biquad_rbj(kind, f0, gain_db, q)
    n = len(x)
    freqs = np.fft.rfftfreq(n, 1.0 / SR)
    z = np.exp(-2j * np.pi * freqs / SR)
    h = (b[0] + b[1] * z + b[2] * z * z) / (a[0] + a[1] * z + a[2] * z * z)
    if x.ndim == 2:
        h = h[:, None]
    return np.fft.irfft(np.fft.rfft(x, axis=0) * h, n=n, axis=0).astype(np.float32)


def saturate(x: np.ndarray, drive: float = 1.4) -> np.ndarray:
    return (np.tanh(x * drive) / math.tanh(drive)).astype(np.float32)


def pitch_shift(x: np.ndarray, semitones: float) -> np.ndarray:
    if abs(semitones) < 1e-6:
        return x
    ratio = 2.0 ** (semitones / 12.0)
    new_len = max(2, int(round(len(x) / ratio)))
    idx = np.arange(new_len, dtype=np.float64) * ratio
    idx = np.clip(idx, 0, len(x) - 1)
    i0 = np.floor(idx).astype(np.int64)
    i1 = np.minimum(i0 + 1, len(x) - 1)
    fr = (idx - i0).astype(np.float32)
    if x.ndim == 2:
        fr = fr[:, None]
    return (x[i0] * (1.0 - fr) + x[i1] * fr).astype(np.float32)


def resample_linear(x: np.ndarray, sr_in: int, sr_out: int = SR) -> np.ndarray:
    if sr_in == sr_out:
        return x
    new_len = int(round(len(x) * sr_out / sr_in))
    old = np.linspace(0.0, 1.0, len(x), endpoint=False)
    new = np.linspace(0.0, 1.0, new_len, endpoint=False)
    return np.interp(new, old, x).astype(np.float32)


def ensure_stereo(x: np.ndarray, pan: float = 0.0) -> np.ndarray:
    if x.ndim == 2:
        return x
    ang = (pan + 1.0) * math.pi / 4.0
    return np.stack([x * math.cos(ang), x * math.sin(ang)], axis=1).astype(np.float32)


def mono(x: np.ndarray) -> np.ndarray:
    if x.ndim == 2:
        return x.mean(axis=1).astype(np.float32)
    return x


def take(x: np.ndarray, seconds: float, start: float = 0.0) -> np.ndarray:
    s = int(round(start * SR))
    e = min(len(x), s + int(round(seconds * SR)))
    if s >= len(x):
        return np.zeros(max(2, int(round(seconds * SR))), dtype=np.float32)
    out = x[s:e]
    target = int(round(seconds * SR))
    if len(out) < target:
        out = np.pad(out, (0, target - len(out)))
    return np.asarray(out, dtype=np.float32)


def delay_copy(x: np.ndarray, delay_s: float, gain_db: float, repeats: int = 2) -> np.ndarray:
    out = np.array(x, dtype=np.float32, copy=True)
    d = int(round(delay_s * SR))
    g = db_to_gain(gain_db)
    for _ in range(repeats):
        if d <= 0 or d >= len(x):
            break
        out[d:] += x[:-d] * g
        x = x * g
    return out


def add_at(out: np.ndarray, sig: np.ndarray, start_s: float, gain_db: float = 0.0, pan: float = 0.0, wrap: bool = False) -> np.ndarray:
    n = len(out)
    st = ensure_stereo(sig, pan) if out.ndim == 2 else sig
    s = int(round(start_s * SR))
    if wrap:
        idx = (np.arange(len(st)) + s) % n
        out[idx] += st * db_to_gain(gain_db)
    else:
        e = min(n, s + len(st))
        if e > s and s >= 0:
            out[s:e] += st[: e - s] * db_to_gain(gain_db)
    return out


def convolve_fft(a: np.ndarray, b: np.ndarray) -> np.ndarray:
    n = len(a) + len(b) - 1
    nfft = 1 << int(math.ceil(math.log2(n)))
    return np.fft.irfft(np.fft.rfft(a, n=nfft) * np.fft.rfft(b, n=nfft), n=nfft)[:n].astype(np.float32)


def cyclic_convolve(a: np.ndarray, b: np.ndarray) -> np.ndarray:
    n = len(a)
    bb = np.zeros(n, dtype=np.float32)
    m = min(n, len(b))
    bb[:m] = b[:m]
    return np.fft.irfft(np.fft.rfft(a, n=n) * np.fft.rfft(bb, n=n), n=n).astype(np.float32)


def make_ir(seconds: float, decay: float, seed: int, brightness: float = 6500.0) -> np.ndarray:
    rng = np.random.default_rng(seed)
    n = max(8, int(round(seconds * SR)))
    ir = rng.standard_normal(n).astype(np.float32)
    t = np.arange(n, dtype=np.float32) / SR
    ir *= np.exp(-t * 6.9 / max(seconds, 0.05))
    # soften direct high end
    ir = spectral_gain(ir, lp=brightness, hp=120.0, lp_order=2.0, hp_order=2.0)
    # short pre-delay smear
    pre = int(0.008 * SR)
    if pre < n:
        ir[:pre] *= np.linspace(0.0, 1.0, pre, dtype=np.float32)
    return (ir / (rms(ir) + 1e-9)).astype(np.float32)


def reverb_mono(x: np.ndarray, seconds: float, decay: float, wet_db: float, seed: int, pre_pad: float = 0.0) -> np.ndarray:
    n = len(x)
    ir = make_ir(seconds, decay, seed)
    wet = convolve_fft(x, ir)[:n]
    if wet_db <= -90:
        return np.zeros(n, dtype=np.float32)
    scale = rms(x) / (rms(wet) + 1e-9) * db_to_gain(wet_db)
    return (wet * scale).astype(np.float32)


def reverb_stereo(x: np.ndarray, seconds: float, decay: float, wet_db: float, seed: int, cyclic: bool = False) -> np.ndarray:
    n = len(x)
    st = ensure_stereo(x)
    ir_l = make_ir(seconds, decay, seed)
    ir_r = make_ir(seconds, decay, seed + 7)
    if cyclic:
        wl = cyclic_convolve(st[:, 0], ir_l)
        wr = cyclic_convolve(st[:, 1], ir_r)
    else:
        wl = convolve_fft(st[:, 0], ir_l)[:n]
        wr = convolve_fft(st[:, 1], ir_r)[:n]
    wet = np.stack([wl, wr], axis=1)
    scale = rms(st) / (rms(wet) + 1e-9) * db_to_gain(wet_db)
    return (wet * scale).astype(np.float32)


# ---------------------------------------------------------------------------
# Oscillators / percussion
# ---------------------------------------------------------------------------
def sweep_freq(f0: float, f1: float, n: int, curve: str = "exp") -> np.ndarray:
    t = np.linspace(0.0, 1.0, n, dtype=np.float32)
    if curve == "lin":
        return f0 + (f1 - f0) * t
    if curve == "square":
        return f0 + (f1 - f0) * (t * t)
    return f0 * (max(f1, 1e-3) / max(f0, 1e-3)) ** t


def osc(freq: np.ndarray | float, n: int, kind: str = "sine", phase0: float = 0.0) -> np.ndarray:
    t = np.arange(n, dtype=np.float32) / SR
    if np.isscalar(freq):
        ph = 2.0 * math.pi * freq * t + phase0
    else:
        ph = 2.0 * math.pi * np.cumsum(freq.astype(np.float64)) / SR + phase0
    ph = ph.astype(np.float32)
    if kind == "sine":
        return np.sin(ph).astype(np.float32)
    if kind == "tri":
        out = np.zeros(n, dtype=np.float32)
        for k in range(1, 8, 2):
            out += ((-1) ** ((k - 1) // 2)) * np.sin(k * ph) / (k * k)
        return (out * (8.0 / (math.pi ** 2))).astype(np.float32)
    if kind == "square":
        out = np.zeros(n, dtype=np.float32)
        for k in range(1, 16, 2):
            out += np.sin(k * ph) / k
        return (out * (4.0 / math.pi)).astype(np.float32)
    if kind == "saw":
        out = np.zeros(n, dtype=np.float32)
        max_f = float(np.max(freq)) if not np.isscalar(freq) else float(freq)
        kmax = int(max(1, min(20, 0.45 * SR / max(max_f, 1.0))))
        for k in range(1, kmax + 1):
            out += ((-1.0) ** (k + 1)) * np.sin(k * ph) / k
        return (out * (2.0 / math.pi)).astype(np.float32)
    raise ValueError(kind)


def sub_impulse(seconds: float, f_start: float, f_end: float, tau: float, attack: float = 0.0012) -> np.ndarray:
    n = int(round(seconds * SR))
    f = sweep_freq(f_start, f_end, n, "exp")
    return (osc(f, n, "sine") * exp_env(n, tau, attack)).astype(np.float32)


def kick_hit(f_hi: float = 155.0, f_lo: float = 47.0, tau: float = 0.16, seconds: float = 0.42, click: float = 0.35) -> np.ndarray:
    n = int(round(seconds * SR))
    t = np.arange(n, dtype=np.float32) / SR
    f = f_lo + (f_hi - f_lo) * np.exp(-t / 0.032)
    body = osc(f, n, "sine") * exp_env(n, tau, 0.001)
    body = saturate(body * 1.35, 1.2)
    rng = np.random.default_rng(SEED + 9001)
    clk = rng.standard_normal(n).astype(np.float32)
    clk = spectral_gain(clk, lp=5500.0, hp=1200.0, lp_order=2.0, hp_order=2.0)
    clk *= exp_env(n, 0.006, 0.0004) * click
    return (body + clk).astype(np.float32)


def hat_hit(seconds: float = 0.055, bright: float = 7800.0, tau: float = 0.035, seed: int = 0) -> np.ndarray:
    n = int(round(seconds * SR))
    rng = np.random.default_rng(SEED + seed)
    x = rng.standard_normal(n).astype(np.float32)
    x = spectral_gain(x, lp=13000.0, hp=bright, lp_order=2.0, hp_order=4.0, pad=True)
    x *= exp_env(n, tau, 0.0005)
    # subtle metallic ring
    x += 0.18 * np.sin(2 * math.pi * 8420.0 * np.arange(n) / SR) * exp_env(n, tau * 1.3, 0.0004)
    return x.astype(np.float32)


# ---------------------------------------------------------------------------
# Mastering / loudness
# ---------------------------------------------------------------------------
def oversample4_mono(x: np.ndarray) -> np.ndarray:
    n = len(x)
    spec = np.fft.rfft(x.astype(np.float64))
    pad = np.zeros(n * 2 + 1, dtype=np.complex128)
    # Band-limited 4x interpolation: keep the same physical frequency grid.
    pad[: n // 2 + 1] = spec[: n // 2 + 1] * 4.0
    if n % 2 == 0:
        pad[n // 2] = spec[n // 2] * 2.0
    del spec
    return np.fft.irfft(pad, n=n * 4).astype(np.float32)


def true_peak_db(x: np.ndarray) -> float:
    if x.ndim == 1:
        return gain_to_db(peak(oversample4_mono(x)))
    pk = 1e-12
    for c in range(x.shape[1]):
        up = oversample4_mono(x[:, c])
        pk = max(pk, peak(up))
        del up
    return gain_to_db(pk)


def k_weight(x: np.ndarray) -> np.ndarray:
    xx = x[:, None] if x.ndim == 1 else x
    n = len(xx)
    freqs = np.fft.rfftfreq(n, 1.0 / SR)
    z = np.exp(-2j * np.pi * freqs / SR)
    b1 = (1.53512485958697, -2.69169618940638, 1.19839281085285)
    a1 = (1.0, -1.69065929318241, 0.73248077421585)
    b2 = (1.0, -2.0, 1.0)
    a2 = (1.0, -1.99004745483398, 0.99007225036621)
    h1 = (b1[0] + b1[1] * z + b1[2] * z * z) / (a1[0] + a1[1] * z + a1[2] * z * z)
    h2 = (b2[0] + b2[1] * z + b2[2] * z * z) / (a2[0] + a2[1] * z + a2[2] * z * z)
    h = (h1 * h2)[:, None]
    y = np.fft.irfft(np.fft.rfft(xx, axis=0) * h, n=n, axis=0)
    return y.astype(np.float32)


def integrated_lufs(x: np.ndarray) -> float:
    y = k_weight(x)
    n = len(y)
    block = int(0.4 * SR)
    step = int(0.1 * SR)
    if n < block:
        y = np.pad(y, ((0, block - n), (0, 0)))
        n = block
    starts = np.arange(0, n - block + 1, step)
    ms = np.empty((len(starts), y.shape[1]), dtype=np.float64)
    for i, s in enumerate(starts):
        seg = y[s : s + block]
        ms[i] = np.mean(seg.astype(np.float64) ** 2, axis=0)
    energy = ms.sum(axis=1)
    with np.errstate(divide="ignore"):
        loud = -0.691 + 10.0 * np.log10(np.maximum(energy, 1e-12))
    abs_gate = loud > -70.0
    if not np.any(abs_gate):
        return -100.0
    rel_thresh = -0.691 + 10.0 * math.log10(np.mean(energy[abs_gate])) - 10.0
    keep = abs_gate & (loud > rel_thresh)
    if not np.any(keep):
        keep = abs_gate
    return float(-0.691 + 10.0 * math.log10(np.mean(energy[keep])))


def compress_bus(x: np.ndarray, threshold_db: float = -14.0, ratio: float = 2.5,
                 attack_s: float = 0.020, release_s: float = 0.180, max_gr_db: float = 4.0) -> np.ndarray:
    st = x[:, None] if x.ndim == 1 else x
    n = len(st)
    block = int(0.010 * SR)
    nb = max(1, n // block)
    usable = nb * block
    seg = st[:usable].reshape(nb, block, st.shape[1]).astype(np.float64)
    block_db = 10.0 * np.log10(np.mean(seg ** 2, axis=(1, 2)) + 1e-12)
    gr_target = np.clip((block_db - threshold_db) * (1.0 - 1.0 / ratio), 0.0, max_gr_db)
    env = np.zeros(nb, dtype=np.float64)
    g = 0.0
    att = math.exp(-block / SR / attack_s)
    rel = math.exp(-block / SR / release_s)
    for i in range(nb):
        tgt = gr_target[i]
        if tgt > g:
            g = att * g + (1.0 - att) * tgt
        else:
            g = rel * g + (1.0 - rel) * tgt
        env[i] = g
    centers = (np.arange(nb, dtype=np.float64) + 0.5) * block
    idx = np.arange(n, dtype=np.float64)
    gain_db = -np.interp(idx, centers, env, left=env[0], right=env[-1])
    gain = (10.0 ** (gain_db / 20.0)).astype(np.float32)
    if st.ndim == 2:
        gain = gain[:, None]
    out = (st * gain).astype(np.float32)
    return out[:, 0] if x.ndim == 1 else out


def limit_true_peak(x: np.ndarray, ceiling_db: float = -1.05) -> np.ndarray:
    is_mono = x.ndim == 1
    st = x[:, None] if is_mono else x
    n = len(st)
    peakenv = np.zeros(n, dtype=np.float32)
    for c in range(st.shape[1]):
        up = oversample4_mono(st[:, c])
        peakenv = np.maximum(peakenv, np.abs(up).reshape(n, 4).max(axis=1))
        del up
    ceil_lin = db_to_gain(ceiling_db)
    req = np.minimum(1.0, ceil_lin / np.maximum(peakenv, 1e-9)).astype(np.float64)
    if req.min() >= 0.9999:
        return x
    block = 240  # 5 ms
    nb = (n + block - 1) // block
    padded = np.ones(nb * block, dtype=np.float64)
    padded[:n] = req
    bmin = padded.reshape(nb, block).min(axis=1)
    bl = bmin.copy()
    # lookahead + lookbehind minima so interpolation stays under local requirement
    prev = np.concatenate([[1.0], bmin[:-1]])
    nxt = np.concatenate([bmin[1:], [1.0]])
    bl = np.minimum(bmin, np.minimum(prev, nxt))
    if nb > 2:
        prev2 = np.concatenate([[1.0, 1.0], bmin[:-2]])
        nxt2 = np.concatenate([bmin[2:], [1.0, 1.0]])
        bl = np.minimum(bl, np.minimum(prev2, nxt2))
    # release smoothing (~110 ms)
    rel = math.exp(-block / SR / 0.110)
    g = 1.0
    for i in range(nb):
        tgt = bl[i]
        if tgt < g:
            g = tgt
        else:
            g = rel * g + (1.0 - rel) * tgt
        if g > tgt:
            g = tgt
        bl[i] = g
    centers = (np.arange(nb, dtype=np.float64) + 0.5) * block
    idx = np.arange(n, dtype=np.float64)
    gain = np.interp(idx, centers, bl, left=bl[0], right=bl[-1]).astype(np.float32)
    out = st * gain[:, None]
    tp = true_peak_db(out)
    if tp > ceiling_db:
        out = out * db_to_gain(ceiling_db - tp)
    out = out.astype(np.float32)
    return out[:, 0] if is_mono else out


def master_stereo(x: np.ndarray, target_lufs: float = MUSIC_LUFS, tp_db: float = MUSIC_TP_DB) -> np.ndarray:
    y = np.array(x, dtype=np.float32, copy=True)
    y = apply_biquad(y, "hp", 28.0, 0.0, 0.7071)
    y = apply_biquad(y, "lowshelf", 70.0, 2.0, 0.7071)
    y = apply_biquad(y, "peak", 300.0, -1.5, 0.9)
    y = apply_biquad(y, "highshelf", 8000.0, 1.0, 0.7071)
    y = compress_bus(y, -14.0, 2.5, 0.020, 0.180, 4.0)
    for _ in range(5):
        cur = integrated_lufs(y)
        y = (y * db_to_gain(target_lufs - cur)).astype(np.float32)
        tp = true_peak_db(y)
        if tp > tp_db:
            y = limit_true_peak(y, tp_db)
        else:
            break
    cur = integrated_lufs(y)
    tp = true_peak_db(y)
    print(f"DZ_MASTER lufs={cur:.2f} true_peak={tp:.2f}dB")
    return y.astype(np.float32)


def finish_cue(name: str, x: np.ndarray, peak_db: float = CUE_PEAK_DB, fade_in: float = 0.001, fade_out: float = 0.01) -> None:
    y = x.astype(np.float32)
    if len(y) > 4:
        y = fade(y, fade_in, fade_out)
    # Keep one-shots band-limited for mobile speakers and to control intersample peaks.
    y = spectral_gain(y, lp=15000.0, lp_order=4.0, pad=True)
    # Normalize on sample peak to -1.0 dBFS, then tame intersample overshoot so
    # the true peak also stays at or below -1.0 dBTP without digital clipping.
    y = (y * (db_to_gain(-1.0) / peak(y))).astype(np.float32)
    tp = true_peak_db(y)
    if tp > -0.95:
        y = limit_true_peak(y, -1.0)
        tp = true_peak_db(y)
        if tp > peak_db:
            y = (y * db_to_gain(peak_db - tp)).astype(np.float32)
    y = np.clip(y, -0.999, 0.999).astype(np.float32)
    save_wav(name, y)


def finish_ambience(name: str, x: np.ndarray) -> None:
    st = ensure_stereo(x)
    n = len(st)
    # smooth circular boundary with a short crossfade of the periodic signal
    y = st.astype(np.float32)
    # remove any DC
    y = y - y.mean(axis=0, keepdims=True)
    y = normalize_rms(y, -28.0)
    if peak(y) > db_to_gain(-1.5):
        y = limit_true_peak(y, -1.5)
        y = normalize_rms(y, -28.0)
    save_wav(name, y)


# ---------------------------------------------------------------------------
# Weapons
# ---------------------------------------------------------------------------
def build_weapons() -> None:
    # vanguard 0.24 s
    n = int(0.24 * SR)
    tr = pitch_shift(load_src("impact-sounds", "impactPlate_heavy_000.wav"), 6)
    tr = spectral_gain(take(tr, 0.10), hp=2000.0, pad=True)
    tr = fade(tr, 0.0005, 0.02) * db_to_gain(-2.0)
    body = sub_impulse(0.20, 165, 70, 0.045) * db_to_gain(0.0)
    rng = np.random.default_rng(SEED + 11)
    clack = rng.standard_normal(n).astype(np.float32)
    clack = spectral_gain(clack, lp=6000.0, hp=900.0, lp_order=2.0, hp_order=2.0)
    clack *= exp_env(n, 0.012, 0.0004) * 0.50
    clack = delay_copy(clack, 0.028, -12.0, repeats=1)
    out = add_at(np.zeros(n, dtype=np.float32), tr, 0.0, 0.0)
    out = add_at(out, take(body, 0.24), 0.0, -1.5)
    out = add_at(out, clack, 0.0, -3.0)
    finish_cue("weapon_vanguard", out)

    # scatter 0.40 s
    n = int(0.40 * SR)
    out = np.zeros(n, dtype=np.float32)
    for i, (off, g) in enumerate([(0.0, 0.0), (0.007, -2.5), (0.014, -4.0)]):
        smp = pitch_shift(load_src("impact-sounds", "impactMetal_heavy_000.wav"), -2.0 - i * 0.2)
        smp = spectral_gain(take(smp, 0.18), hp=220.0, lp=7500.0, pad=True)
        out = add_at(out, smp, off, g - 2.0)
    sub = sub_impulse(0.34, 120, 45, 0.09) + 0.6 * pitch_shift(sub_impulse(0.34, 118, 43, 0.11), 0)
    sub = sub * db_to_gain(-0.5)
    out = add_at(out, sub, 0.0, -1.5)
    rng = np.random.default_rng(SEED + 12)
    breath = synth_noise(n, "brown", rng=rng)
    breath = spectral_gain(breath, lp=900.0, hp=300.0, lp_order=2.0, hp_order=2.0, pad=True)
    breath *= exp_env(n, 0.16, 0.012)
    out = add_at(out, breath, 0.0, -5.0)
    finish_cue("weapon_scatter", out)

    # rail 0.46 s
    n = int(0.46 * SR)
    out = np.zeros(n, dtype=np.float32)
    rng = np.random.default_rng(SEED + 13)
    crack = rng.standard_normal(n).astype(np.float32)
    crack = spectral_gain(crack, hp=3000.0, lp_order=2.0, pad=True)
    crack *= exp_env(n, 0.015, 0.0003) * 0.75
    out += crack
    sub = sub_impulse(0.44, 90, 38, 0.11, 0.002)
    out = add_at(out, sub, 0.0, 0.0)
    f = sweep_freq(2800.0, 700.0, int(0.30 * SR), "exp")
    wh = osc(f, int(0.30 * SR), "saw") * exp_env(int(0.30 * SR), 0.085, 0.002)
    wh = spectral_gain(wh, lp=5200.0, hp=900.0, lp_order=2.0, hp_order=2.0, pad=True)
    wh = delay_copy(wh, 0.060, -9.0, repeats=2)
    out = add_at(out, wh, 0.015, -7.0)
    finish_cue("weapon_rail", out)

    # inferno 0.34 s
    n = int(0.34 * SR)
    out = np.zeros(n, dtype=np.float32)
    rng = np.random.default_rng(SEED + 14)
    whoosh = synth_noise(n, "brown", rng=rng)
    whoosh = spectral_gain(whoosh, lp=1400.0, hp=120.0, lp_order=2.0, hp_order=2.0, pad=True)
    t = np.arange(n, dtype=np.float32) / SR
    env = np.minimum(1.0, t / 0.012) * np.exp(-t / 0.13)
    out += whoosh * env * 0.65
    out = add_at(out, sub_impulse(0.33, 70, 34, 0.10), 0.0, -3.5)
    # embers: random filtered bursts 1-3 kHz
    for _ in range(14):
        s = float(rng.uniform(0.005, 0.26))
        ln = int(rng.uniform(0.004, 0.018) * SR)
        burst = rng.standard_normal(ln).astype(np.float32)
        burst = spectral_gain(burst, lp=3200.0, hp=1000.0, lp_order=2.0, hp_order=2.0, pad=True)
        burst *= np.hanning(ln).astype(np.float32) * float(rng.uniform(0.25, 0.75))
        out = add_at(out, burst, s, -4.0)
    breath = synth_noise(n, "pink", seed_offset=114)
    breath = spectral_gain(breath, lp=2000.0, hp=400.0, lp_order=2.0, hp_order=2.0, pad=True)
    out += breath * exp_env(n, 0.12, 0.015) * 0.55
    finish_cue("weapon_inferno", out)

    # cryo 0.28 s
    n = int(0.28 * SR)
    out = np.zeros(n, dtype=np.float32)
    shard = pitch_shift(load_src("digital-audio", "highDown.wav"), 7)
    shard = spectral_gain(take(shard, 0.16), hp=1200.0, pad=True)
    out = add_at(out, fade(shard, 0.0004, 0.03), 0.0, -16.0)
    out = add_at(out, sub_impulse(0.27, 140, 60, 0.04), 0.0, 0.0)
    t = np.arange(n, dtype=np.float32) / SR
    for fq, g in [(2400.0, 0.16), (3600.0, 0.09), (4800.0, 0.05)]:
        out += (np.sin(2 * math.pi * fq * t) * np.exp(-t / 0.055) * g).astype(np.float32)
    rng = np.random.default_rng(SEED + 15)
    frost = rng.standard_normal(n).astype(np.float32)
    frost = spectral_gain(frost, hp=4000.0, lp_order=2.0, pad=True)
    out += frost * exp_env(n, 0.06, 0.002) * 0.30
    finish_cue("weapon_cryo", out)

    # arc 0.26 s
    n = int(0.26 * SR)
    out = np.zeros(n, dtype=np.float32)
    zap = pitch_shift(load_src("digital-audio", "zap2.wav"), 2)
    zap = spectral_gain(take(zap, 0.15), hp=300.0, lp=9000.0, pad=True)
    out = add_at(out, fade(zap, 0.0003, 0.03), 0.0, -9.0)
    out = add_at(out, sub_impulse(0.25, 110, 50, 0.06), 0.0, -1.0)
    t = np.arange(n, dtype=np.float32) / SR
    buzz = osc(100.0, n, "saw") * (0.55 + 0.45 * np.sin(2 * math.pi * 37.0 * t))
    buzz = spectral_gain(buzz, lp=2600.0, hp=90.0, lp_order=2.0, hp_order=2.0, pad=True)
    out += buzz * exp_env(n, 0.09, 0.002) * 0.26
    rng = np.random.default_rng(SEED + 16)
    for _ in range(7):
        s = float(rng.uniform(0.0, 0.18))
        ln = int(rng.uniform(0.006, 0.022) * SR)
        b = rng.standard_normal(ln).astype(np.float32)
        b = spectral_gain(b, lp=5200.0, hp=1800.0, lp_order=2.0, hp_order=2.0, pad=True)
        b *= np.hanning(ln).astype(np.float32) * float(rng.uniform(0.3, 0.8))
        out = add_at(out, b, s, -6.0)
    finish_cue("weapon_arc", out)


# ---------------------------------------------------------------------------
# Impacts, UI, extra cues
# ---------------------------------------------------------------------------
def build_impacts() -> None:
    # hit 0.18
    n = int(0.18 * SR)
    out = np.zeros(n, dtype=np.float32)
    smp = pitch_shift(load_src("impact-sounds", "impactPunch_medium_000.wav"), -1.0)
    smp = spectral_gain(take(smp, 0.16), hp=90.0, lp=6500.0, pad=True)
    out = add_at(out, fade(smp, 0.0005, 0.03), 0.0, -3.0)
    out = add_at(out, sub_impulse(0.17, 92, 52, 0.040), 0.0, -1.0)
    rng = np.random.default_rng(SEED + 21)
    click = rng.standard_normal(n).astype(np.float32)
    click = spectral_gain(click, lp=6000.0, hp=1500.0, lp_order=2.0, hp_order=2.0, pad=True)
    out += click * exp_env(n, 0.007, 0.0003) * 0.32
    finish_cue("impact_hit", out)

    # critical 0.26
    n = int(0.26 * SR)
    out = np.zeros(n, dtype=np.float32)
    smp = pitch_shift(load_src("impact-sounds", "impactMetal_medium_000.wav"), 2.0)
    smp = spectral_gain(take(smp, 0.22), hp=150.0, lp=9000.0, pad=True)
    out = add_at(out, fade(smp, 0.0005, 0.04), 0.0, -5.0)
    out = add_at(out, sub_impulse(0.24, 110, 48, 0.055), 0.0, -2.0)
    t = np.arange(n, dtype=np.float32) / SR
    ping = np.sin(2 * math.pi * 2400.0 * t) * np.exp(-t / 0.035) * 0.24
    ping += np.sin(2 * math.pi * 3600.0 * t) * np.exp(-t / 0.022) * 0.10
    out += ping.astype(np.float32)
    rng = np.random.default_rng(SEED + 22)
    air = rng.standard_normal(n).astype(np.float32)
    air = spectral_gain(air, hp=2200.0, lp=9000.0, lp_order=2.0, hp_order=2.0, pad=True)
    out += air * exp_env(n, 0.02, 0.0004) * 0.28
    finish_cue("impact_critical", out)

    # kill 0.38
    n = int(0.38 * SR)
    out = np.zeros(n, dtype=np.float32)
    smp = pitch_shift(load_src("impact-sounds", "impactPunch_heavy_000.wav"), -3.0)
    smp = spectral_gain(take(smp, 0.30), hp=70.0, lp=7000.0, pad=True)
    out = add_at(out, fade(smp, 0.0006, 0.06), 0.0, -4.0)
    out = add_at(out, sub_impulse(0.35, 84, 40, 0.09), 0.0, -2.0)
    rng = np.random.default_rng(SEED + 23)
    whoosh = synth_noise(n, "brown", rng=rng)
    whoosh = spectral_gain(whoosh, lp=1800.0, hp=180.0, lp_order=2.0, hp_order=2.0, pad=True)
    t = np.arange(n, dtype=np.float32) / SR
    out += whoosh * (np.minimum(1.0, t / 0.015) * np.exp(-t / 0.11)) * 0.45
    finish_cue("impact_kill", out)

    # boss 0.62
    n = int(0.62 * SR)
    out = np.zeros(n, dtype=np.float32)
    smp = pitch_shift(load_src("impact-sounds", "impactPlate_heavy_000.wav"), -6.0)
    smp = spectral_gain(take(smp, 0.55), hp=50.0, lp=6000.0, pad=True)
    out = add_at(out, fade(smp, 0.0008, 0.08), 0.0, -6.0)
    out = add_at(out, sub_impulse(0.60, 55, 30, 0.16, 0.002), 0.0, -1.5)
    rng = np.random.default_rng(SEED + 24)
    rumble = rng.standard_normal(n).astype(np.float32)
    rumble = spectral_gain(rumble, lp=220.0, hp=30.0, lp_order=2.0, hp_order=2.0, pad=True)
    out += rumble * exp_env(n, 0.22, 0.008) * 0.5
    out = out + reverb_mono(out, 0.5, 0.5, -10.0, SEED + 240)
    finish_cue("impact_boss", out)

    # armor heavy 0.34: metal transient + low body + short tail
    n = int(0.34 * SR)
    out = np.zeros(n, dtype=np.float32)
    armor = pitch_shift(load_src("impact-sounds", "impactMetal_heavy_000.wav"), -2.0)
    armor = spectral_gain(take(armor, 0.30), hp=70.0, lp=7000.0, pad=True)
    out = add_at(out, fade(armor, 0.0006, 0.05), 0.0, -5.0)
    out = add_at(out, sub_impulse(0.30, 88, 44, 0.08), 0.0, -3.0)
    rng = np.random.default_rng(SEED + 25)
    grit = rng.standard_normal(n).astype(np.float32)
    grit = spectral_gain(grit, hp=1600.0, lp=8500.0, lp_order=2.0, hp_order=2.0, pad=True)
    out += grit * exp_env(n, 0.022, 0.0005) * 0.20
    finish_cue("impact_armor_heavy", out)

    # extra: boss_slam 0.70
    n = int(0.70 * SR)
    out = np.zeros(n, dtype=np.float32)
    smp = pitch_shift(load_src("impact-sounds", "impactPlate_heavy_000.wav"), -8.0)
    smp = spectral_gain(take(smp, 0.62), hp=45.0, lp=5200.0, pad=True)
    out = add_at(out, fade(smp, 0.0008, 0.09), 0.0, -5.0)
    out = add_at(out, sub_impulse(0.68, 70, 30, 0.18, 0.002), 0.0, -1.0)
    rng = np.random.default_rng(SEED + 25)
    debris = rng.standard_normal(n).astype(np.float32)
    debris = spectral_gain(debris, lp=3500.0, hp=400.0, lp_order=2.0, hp_order=2.0, pad=True)
    out += debris * exp_env(n, 0.12, 0.004) * 0.35
    out = out + reverb_mono(out, 0.45, 0.45, -11.0, SEED + 250)
    finish_cue("boss_slam", out)

    # extra: enemy_charge 0.45
    n = int(0.45 * SR)
    f = sweep_freq(72.0, 118.0, n, "exp")
    growl = osc(f, n, "saw") * (0.65 + 0.35 * np.sin(2 * math.pi * 21.0 * np.arange(n) / SR))
    growl = spectral_gain(growl, lp=900.0, hp=55.0, lp_order=2.0, hp_order=2.0, pad=True)
    growl *= exp_env(n, 0.20, 0.03) * 0.8
    scrape = pitch_shift(load_src("rpg-audio", "creak1.wav"), -4.0)
    scrape = spectral_gain(take(scrape, 0.38), hp=250.0, lp=4200.0, pad=True)
    rng = np.random.default_rng(SEED + 26)
    hiss = synth_noise(n, "pink", rng=rng)
    hiss = spectral_gain(hiss, hp=700.0, lp=3800.0, lp_order=2.0, hp_order=2.0, pad=True) * exp_env(n, 0.16, 0.04) * 0.30
    out = growl + hiss
    out = add_at(out, fade(scrape, 0.002, 0.05), 0.02, -7.0)
    finish_cue("enemy_charge", out)

    # extra: ui_hit_player 0.30
    n = int(0.30 * SR)
    out = np.zeros(n, dtype=np.float32)
    smp = pitch_shift(load_src("impact-sounds", "impactPunch_medium_000.wav"), -3.0)
    smp = spectral_gain(take(smp, 0.27), hp=70.0, lp=5000.0, pad=True)
    out = add_at(out, fade(smp, 0.0006, 0.05), 0.0, -4.0)
    out = add_at(out, sub_impulse(0.28, 96, 48, 0.065), 0.0, -1.0)
    rng = np.random.default_rng(SEED + 27)
    cloth = synth_noise(n, "pink", rng=rng)
    cloth = spectral_gain(cloth, hp=400.0, lp=2800.0, lp_order=2.0, hp_order=2.0, pad=True) * exp_env(n, 0.045, 0.003) * 0.25
    out += cloth
    finish_cue("ui_hit_player", out)

    # bonus cues (34-file production pack)
    # ui_xp_collect 0.28
    n = int(0.28 * SR)
    out = np.zeros(n, dtype=np.float32)
    note = spectral_gain(take(load_note("arp", 86), 0.25), hp=800.0, pad=True)
    out = add_at(out, fade(note, 0.001, 0.05), 0.0, -6.0)
    clk = pitch_shift(load_src("ui-audio", "click1.wav"), 3.0)
    out = add_at(out, fade(take(clk, 0.08), 0.0005, 0.02), 0.0, -14.0)
    t = np.arange(n, dtype=np.float32) / SR
    out += (np.sin(2 * math.pi * 1760.0 * t) * np.exp(-t / 0.06) * 0.12).astype(np.float32)
    finish_cue("ui_xp_collect", out)

    # enemy_growl 0.55
    n = int(0.55 * SR)
    f = sweep_freq(110.0, 62.0, n, "exp")
    growl = osc(f, n, "saw") * (0.6 + 0.4 * np.sin(2 * math.pi * 17.0 * np.arange(n) / SR))
    growl = spectral_gain(growl, lp=1100.0, hp=45.0, lp_order=2.0, hp_order=2.0, pad=True) * exp_env(n, 0.24, 0.04)
    rng = np.random.default_rng(SEED + 28)
    throat = synth_noise(n, "pink", rng=rng)
    throat = spectral_gain(throat, hp=300.0, lp=2600.0, lp_order=2.0, hp_order=2.0, pad=True) * exp_env(n, 0.20, 0.05) * 0.38
    finish_cue("enemy_growl", growl * 0.85 + throat)

    # boss_roar 1.40
    n = int(1.40 * SR)
    f = sweep_freq(88.0, 38.0, n, "exp")
    roar = osc(f, n, "saw") + 0.5 * osc(f * 1.5, n, "saw")
    roar = spectral_gain(roar, lp=900.0, hp=30.0, lp_order=2.0, hp_order=2.0, pad=True)
    roar *= (np.minimum(1.0, np.arange(n) / (0.05 * SR)) * np.exp(-np.arange(n) / (0.65 * SR)))
    scream = pitch_shift(load_src("sci-fi-sounds", "forceField_000.wav"), -7.0)
    scream = spectral_gain(take(scream, 1.1), hp=180.0, lp=4800.0, pad=True)
    rng = np.random.default_rng(SEED + 29)
    grit = synth_noise(n, "brown", rng=rng)
    grit = spectral_gain(grit, lp=1200.0, hp=90.0, lp_order=2.0, hp_order=2.0, pad=True) * exp_env(n, 0.35, 0.02) * 0.55
    out = roar.astype(np.float32) * 0.55 + grit
    out = add_at(out, fade(scream, 0.004, 0.15), 0.05, -8.0)
    out = add_at(out, sub_impulse(1.2, 60, 28, 0.35, 0.004), 0.0, -2.0)
    out = out + reverb_mono(out, 1.0, 1.0, -10.0, SEED + 290)
    finish_cue("boss_roar", out)

    # ui_sector_clear 0.80
    n = int(0.80 * SR)
    out = np.zeros(n, dtype=np.float32)
    for i, (midi, off) in enumerate([(62, 0.0), (65, 0.12), (69, 0.24), (74, 0.36)]):
        nt = spectral_gain(take(load_note("arp", midi), 0.42), hp=450.0, pad=True)
        out = add_at(out, fade(nt, 0.002, 0.08), off, -8.0 - i * 0.5)
    rng = np.random.default_rng(SEED + 30)
    sh = rng.standard_normal(n).astype(np.float32)
    sh = spectral_gain(sh, hp=5000.0, lp_order=2.0, pad=True) * exp_env(n, 0.22, 0.02) * 0.18
    out += sh
    finish_cue("ui_sector_clear", out)


def build_ui() -> None:
    # level_up 0.90
    n = int(0.90 * SR)
    out = np.zeros(n, dtype=np.float32)
    for i, midi in enumerate([62, 65, 69, 74]):
        nt = spectral_gain(take(load_note("arp", midi), 0.55), hp=320.0, pad=True)
        out = add_at(out, fade(nt, 0.001, 0.10), i * 0.11, -5.0 - i * 0.5)
    t = np.arange(n, dtype=np.float32) / SR
    shimmer = (np.sin(2 * math.pi * 3520.0 * t) + 0.6 * np.sin(2 * math.pi * 5280.0 * t + 0.4)) * np.exp(-t / 0.30) * 0.09
    rng = np.random.default_rng(SEED + 31)
    air = rng.standard_normal(n).astype(np.float32)
    air = spectral_gain(air, hp=6000.0, lp_order=2.0, pad=True) * exp_env(n, 0.28, 0.03) * 0.14
    out += (shimmer).astype(np.float32) + air
    finish_cue("ui_level_up", out)

    # upgrade_confirm 0.45
    n = int(0.45 * SR)
    out = np.zeros(n, dtype=np.float32)
    clunk = pitch_shift(load_src("rpg-audio", "metalClick.wav"), -2.0)
    clunk = spectral_gain(take(clunk, 0.22), hp=120.0, lp=7500.0, pad=True)
    out = add_at(out, fade(clunk, 0.0004, 0.04), 0.0, -7.0)
    t = np.arange(n, dtype=np.float32) / SR
    for fq, g, tau in [(880.0, 0.28, 0.15), (1320.0, 0.20, 0.12), (1760.0, 0.08, 0.08)]:
        out += (np.sin(2 * math.pi * fq * t) * np.exp(-t / tau) * g).astype(np.float32)
    out = add_at(out, sub_impulse(0.4, 180, 90, 0.05), 0.0, -8.0)
    finish_cue("ui_upgrade_confirm", out)

    # pause_toggle 0.16
    n = int(0.16 * SR)
    out = np.zeros(n, dtype=np.float32)
    sw = pitch_shift(load_src("interface-sounds", "toggle_001.wav"), 1.0)
    sw = spectral_gain(take(sw, 0.13), hp=150.0, lp=8500.0, pad=True)
    out = add_at(out, fade(sw, 0.0004, 0.03), 0.0, -10.0)
    t = np.arange(n, dtype=np.float32) / SR
    out += (np.sin(2 * math.pi * 310.0 * t) * np.exp(-t / 0.035) * 0.28).astype(np.float32)
    finish_cue("ui_pause_toggle", out)

    # game_over 1.90
    n = int(1.90 * SR)
    out = np.zeros(n, dtype=np.float32)
    imp = pitch_shift(load_src("impact-sounds", "impactSoft_heavy_000.wav"), -6.0)
    imp = spectral_gain(take(imp, 1.1), hp=45.0, lp=3800.0, pad=True)
    out = add_at(out, fade(imp, 0.001, 0.20), 0.0, -5.0)
    f = sweep_freq(230.0, 42.0, int(1.6 * SR), "exp")
    fall = osc(f, int(1.6 * SR), "saw") + 0.4 * osc(f * 0.5, int(1.6 * SR), "sine")
    fall = spectral_gain(fall, lp=850.0, hp=35.0, lp_order=2.0, hp_order=2.0, pad=True)
    fall *= np.minimum(1.0, np.arange(len(fall)) / (0.02 * SR)) * np.exp(-np.arange(len(fall)) / (0.62 * SR))
    out = add_at(out, fall.astype(np.float32), 0.03, -9.0)
    out = add_at(out, sub_impulse(1.7, 62, 28, 0.65, 0.004), 0.0, -1.0)
    rng = np.random.default_rng(SEED + 32)
    rumble = rng.standard_normal(n).astype(np.float32)
    rumble = spectral_gain(rumble, lp=320.0, hp=35.0, lp_order=2.0, hp_order=2.0, pad=True) * exp_env(n, 0.55, 0.04) * 0.26
    out += rumble
    out = out + reverb_mono(out, 0.9, 0.9, -14.0, SEED + 320)
    finish_cue("ui_game_over", out)

    # ui_bounty_claimed 0.70: rising confirmation with metallic ping
    n = int(0.70 * SR)
    out = np.zeros(n, dtype=np.float32)
    for i, midi in enumerate([69, 74, 81]):
        nt = spectral_gain(take(load_note("arp", midi), 0.45), hp=300.0, pad=True)
        out = add_at(out, fade(nt, 0.001, 0.12), i * 0.09, -6.0 - i * 0.5)
    click = pitch_shift(load_src("rpg-audio", "metalClick.wav"), 3.0)
    click = spectral_gain(take(click, 0.20), hp=250.0, lp=9000.0, pad=True)
    out = add_at(out, fade(click, 0.0004, 0.04), 0.0, -9.0)
    t = np.arange(n, dtype=np.float32) / SR
    out += (np.sin(2 * math.pi * 1760.0 * t) * np.exp(-t / 0.16) * 0.14).astype(np.float32)
    finish_cue("ui_bounty_claimed", out)

    # boss_phase_break 0.95: slam + rising warning texture
    n = int(0.95 * SR)
    out = np.zeros(n, dtype=np.float32)
    slam = pitch_shift(load_src("impact-sounds", "impactPlate_heavy_000.wav"), -8.0)
    slam = spectral_gain(take(slam, 0.80), hp=45.0, lp=4500.0, pad=True)
    out = add_at(out, fade(slam, 0.001, 0.12), 0.0, -4.0)
    out = add_at(out, sub_impulse(0.90, 72, 32, 0.20, 0.002), 0.0, -2.0)
    f = sweep_freq(85.0, 210.0, int(0.55 * SR), "exp")
    rise = osc(f, int(0.55 * SR), "saw")
    rise = spectral_gain(rise, hp=80.0, lp=1600.0, lp_order=2.0, hp_order=2.0, pad=True)
    rise *= np.minimum(1.0, np.arange(len(rise)) / (0.05 * SR)) * np.exp(-np.arange(len(rise)) / (0.24 * SR))
    out = add_at(out, rise.astype(np.float32), 0.12, -8.0)
    out = out + reverb_mono(out, 0.6, 0.6, -11.0, SEED + 330)
    finish_cue("boss_phase_break", out)

    # dash 0.32
    n = int(0.32 * SR)
    rng = np.random.default_rng(SEED + 33)
    wh = rng.standard_normal(n).astype(np.float32)
    wh = spectral_gain(wh, lp=3500.0, hp=250.0, lp_order=2.0, hp_order=2.0, pad=True)
    t = np.arange(n, dtype=np.float32) / SR
    wh *= np.minimum(1.0, t / 0.012) * np.exp(-t / 0.075)
    f = sweep_freq(1400.0, 320.0, n, "exp")
    tone = osc(f, n, "saw") * exp_env(n, 0.06, 0.004)
    tone = spectral_gain(tone, lp=1800.0, hp=150.0, lp_order=2.0, hp_order=2.0, pad=True)
    out = wh * 0.8 + tone.astype(np.float32) * 0.22
    out = add_at(out, sub_impulse(0.30, 105, 46, 0.07), 0.0, -3.0)
    finish_cue("ui_dash", out)

    # medkit 0.55
    n = int(0.55 * SR)
    out = np.zeros(n, dtype=np.float32)
    rng = np.random.default_rng(SEED + 34)
    breath = rng.standard_normal(n).astype(np.float32)
    breath = spectral_gain(breath, lp=4200.0, hp=450.0, lp_order=2.0, hp_order=2.0, pad=True)
    t = np.arange(n, dtype=np.float32) / SR
    breath *= np.minimum(1.0, t / 0.08) * np.exp(-t / 0.18)
    out += breath * 0.5
    for i, (fq, off) in enumerate([(880.0, 0.06), (1320.0, 0.20)]):
        tt = np.arange(int(0.3 * SR), dtype=np.float32) / SR
        bell = (np.sin(2 * math.pi * fq * tt) + 0.35 * np.sin(2 * math.pi * fq * 2.0 * tt) + 0.15 * np.sin(2 * math.pi * fq * 3.02 * tt)) * np.exp(-tt / 0.11)
        out = add_at(out, fade(bell.astype(np.float32), 0.001, 0.04), off, -11.0)
    click = pitch_shift(load_src("interface-sounds", "confirmation_001.wav"), 2.0)
    out = add_at(out, fade(take(click, 0.2), 0.0005, 0.04), 0.0, -17.0)
    finish_cue("ui_medkit", out)

    # chain 0.40
    n = int(0.40 * SR)
    out = np.zeros(n, dtype=np.float32)
    t = np.arange(n, dtype=np.float32) / SR
    for fq, g, tau in [(880.0, 0.20, 0.12), (1320.0, 0.16, 0.10), (1760.0, 0.12, 0.08), (2640.0, 0.06, 0.05)]:
        out += (np.sin(2 * math.pi * fq * t) * np.exp(-t / tau) * g).astype(np.float32)
    met = pitch_shift(load_src("rpg-audio", "metalPot1.wav"), 5.0)
    met = spectral_gain(take(met, 0.28), hp=400.0, lp=9000.0, pad=True)
    out = add_at(out, fade(met, 0.0005, 0.06), 0.0, -9.0)
    finish_cue("ui_chain", out)

    # hazard_warning 0.90
    n = int(0.90 * SR)
    out = np.zeros(n, dtype=np.float32)
    t = np.arange(n, dtype=np.float32) / SR
    for start, fq in [(0.0, 620.0), (0.36, 740.0)]:
        ln = int(0.42 * SR)
        tt = np.arange(ln, dtype=np.float32) / SR
        beep = (np.sin(2 * math.pi * fq * tt) + 0.4 * np.sin(2 * math.pi * fq * 2.0 * tt) + 0.2 * np.sin(2 * math.pi * fq * 3.0 * tt))
        env = np.minimum(1.0, tt / 0.008) * np.exp(-tt / 0.18)
        beep = spectral_gain((beep * env).astype(np.float32), lp=4200.0, hp=220.0, lp_order=2.0, hp_order=2.0, pad=True)
        out = add_at(out, beep, start, -11.0)
        echo = delay_copy(beep, 0.12, -9.0, repeats=2)
        out = add_at(out, echo, start, -16.0)
    clk = pitch_shift(load_src("interface-sounds", "click_001.wav"), -1.0)
    out = add_at(out, fade(take(clk, 0.1), 0.0004, 0.03), 0.0, -18.0)
    finish_cue("ui_hazard_warning", out)

    # hazard_blast 0.65
    n = int(0.65 * SR)
    out = np.zeros(n, dtype=np.float32)
    t = np.arange(n, dtype=np.float32) / SR
    rumble = (np.sin(2 * math.pi * 45.0 * t) + 0.6 * np.sin(2 * math.pi * 90.0 * t + 0.3)) * exp_env(n, 0.22, 0.004)
    out += rumble.astype(np.float32) * 0.5
    ex = pitch_shift(load_src("sci-fi-sounds", "explosionCrunch_000.wav"), -2.0)
    ex = spectral_gain(take(ex, 0.55), hp=60.0, lp=5200.0, pad=True)
    out = add_at(out, fade(ex, 0.001, 0.10), 0.0, -6.0)
    out = add_at(out, sub_impulse(0.6, 80, 32, 0.16, 0.002), 0.0, -2.0)
    rng = np.random.default_rng(SEED + 35)
    crackle = rng.standard_normal(n).astype(np.float32)
    crackle = spectral_gain(crackle, lp=4800.0, hp=900.0, lp_order=2.0, hp_order=2.0, pad=True) * exp_env(n, 0.15, 0.004) * 0.3
    out += crackle
    finish_cue("ui_hazard_blast", out)

    # surge 1.20
    n = int(1.20 * SR)
    out = np.zeros(n, dtype=np.float32)
    f = sweep_freq(140.0, 280.0, n, "exp")
    horn = osc(f, n, "saw") + 0.5 * osc(f * 0.5, n, "square") + 0.25 * osc(f * 1.5, n, "saw")
    horn = spectral_gain(horn, lp=1500.0, hp=55.0, lp_order=2.0, hp_order=2.0, pad=True)
    t = np.arange(n, dtype=np.float32) / SR
    env = np.minimum(1.0, t / 0.12) * np.minimum(1.0, (1.20 - t) / 0.35)
    out += horn.astype(np.float32) * env * 0.55
    growl = osc(f * 0.5, n, "saw") * (0.6 + 0.4 * np.sin(2 * math.pi * 5.5 * t))
    growl = spectral_gain(growl, lp=520.0, hp=35.0, lp_order=2.0, hp_order=2.0, pad=True)
    out += growl.astype(np.float32) * env * 0.45
    rng = np.random.default_rng(SEED + 36)
    riser = rng.standard_normal(n).astype(np.float32)
    riser = spectral_gain(riser, hp=600.0, lp=6000.0, lp_order=2.0, hp_order=2.0, pad=True)
    riser *= (np.minimum(1.0, t / 0.4) ** 1.7) * np.minimum(1.0, (1.20 - t) / 0.12)
    out += riser * 0.28
    out = add_at(out, sub_impulse(1.1, 75, 36, 0.4, 0.01), 0.0, -3.0)
    finish_cue("ui_surge", out)


# ---------------------------------------------------------------------------
# Music (96 BPM, D Phrygian, 40.000 s, two synchronized layers)
# ---------------------------------------------------------------------------
CHORDS = [
    # (pad notes, arp notes, bass root, brass notes)
    ([50, 53, 57], [62, 65, 69, 74, 77, 81], 38, [50, 53, 57]),      # Dm: D F A
    ([46, 50, 53], [58, 62, 65, 70, 74, 77], 34, [46, 50, 53]),      # Bb: Bb D F
    ([55, 58, 62], [55, 58, 62, 67, 70, 74], 43, [55, 58, 62]),      # Gm: G Bb D
    ([45, 49, 52], [57, 61, 64, 69, 73, 76], 33, [45, 49, 52]),      # A: A C# E
]


def _new_music_buf() -> np.ndarray:
    return np.zeros((N_MUSIC, 2), dtype=np.float32)


def _rms_norm_stem(stem: np.ndarray, target_peak_db: float) -> np.ndarray:
    """Normalize a stem by peak level so sparse transients cannot blow up the bus."""
    pk = peak(stem)
    if pk < 1e-7:
        return stem
    return (stem * (db_to_gain(target_peak_db) / pk)).astype(np.float32)


def _make_kick_music() -> np.ndarray:
    return normalize_peak(kick_hit(150.0, 46.0, 0.17, 0.45, 0.32), -3.0)


def _make_snare_clank() -> np.ndarray:
    n = int(0.32 * SR)
    smp = pitch_shift(load_src("impact-sounds", "impactMetal_heavy_000.wav"), -3.0)
    smp = spectral_gain(take(smp, 0.32), hp=160.0, lp=6800.0, pad=True)
    rng = np.random.default_rng(SEED + 300)
    noise = rng.standard_normal(n).astype(np.float32)
    noise = spectral_gain(noise, hp=900.0, lp=5200.0, lp_order=2.0, hp_order=2.0, pad=True)
    t = np.arange(n, dtype=np.float32) / SR
    noise *= exp_env(n, 0.055, 0.001) * 0.55
    body = np.sin(2 * math.pi * 170.0 * t) * exp_env(n, 0.035, 0.001) * 0.25
    out = smp * 0.8 + noise + body.astype(np.float32)
    return normalize_peak(fade(out, 0.0005, 0.05), -4.0)


def _build_run_layer() -> np.ndarray:
    kick_smp = _make_kick_music()
    snare_smp = _make_snare_clank()
    hat_smp = normalize_peak(hat_hit(0.06, 7600.0, 0.030, 301), -9.0)
    hat_open = normalize_peak(hat_hit(0.14, 6800.0, 0.095, 302), -10.0)

    kick_stem = _new_music_buf()
    for bar in range(16):
        if bar in (8, 9):
            continue
        for beat in range(4):
            t0 = bar * BAR + beat * BEAT
            g = 0.0 if beat == 0 else -1.6
            add_at(kick_stem, kick_smp, t0, g, wrap=True)

    snare_stem = _new_music_buf()
    for bar in range(16):
        for beat in (1, 3):
            t0 = bar * BAR + beat * BEAT
            g = -1.0 if bar in (8, 9) else 0.0
            add_at(snare_stem, snare_smp, t0, g, pan=0.04, wrap=True)
    # fill at end of bar 16
    for i in range(4):
        add_at(snare_stem, snare_smp, 15 * BAR + 3 * BEAT + i * BEAT / 4, -5.0 + i * 1.2, pan=0.1, wrap=True)

    hat_stem = _new_music_buf()
    for bar in range(16):
        for step in range(16):
            t0 = bar * BAR + step * BEAT / 4
            if step % 2 == 0:
                g = -5.0 if step % 4 == 2 else -8.0
                add_at(hat_stem, hat_smp, t0, g, pan=-0.22, wrap=True)
            else:
                add_at(hat_stem, hat_smp, t0, -13.0 if bar not in (8, 9) else -16.0, pan=0.22, wrap=True)
            if step == 14 and bar % 2 == 1:
                add_at(hat_stem, hat_open, t0, -8.0, pan=0.1, wrap=True)

    # Bass: soundfont Synth Bass 1, 8th-note groove, lowpass, sidechain
    bass_stem = _new_music_buf()
    pattern = [0, 0, 12, 0, 0, 7, 0, 12]
    for bar in range(16):
        root = CHORDS[bar % 4][2]
        cutoff = 220.0 + 55.0 * ((bar % 4))
        for i, semi in enumerate(pattern):
            midi = int(np.clip(root + semi, 33, 57))
            note = load_note("bass", midi)
            note = take(note, 0.31)
            note = fade(note, 0.002, 0.06)
            note = spectral_gain(note, lp=cutoff * 1.6, hp=32.0, lp_order=2.0, hp_order=2.0, pad=True)
            t0 = bar * BAR + i * BEAT / 2
            vel = -6.0 if i in (0, 4) else -8.5
            add_at(bass_stem, note, t0, vel, wrap=True)
    # sidechain kick (-3 dB)
    side = np.ones(N_MUSIC, dtype=np.float32)
    tt = np.arange(int(0.22 * SR), dtype=np.float32) / SR
    duck = 1.0 - 0.70 * np.exp(-tt / 0.075)
    duck[: int(0.002 * SR)] = np.linspace(1.0, duck[int(0.002 * SR)], int(0.002 * SR), dtype=np.float32)
    for bar in range(16):
        if bar in (8, 9):
            continue
        for beat in range(4):
            s = int(round((bar * BAR + beat * BEAT) * SR)) % N_MUSIC
            idx = (s + np.arange(len(duck))) % N_MUSIC
            side[idx] = np.minimum(side[idx], duck)
    bass_stem *= side[:, None]

    # Pad: Warm Pad chords, detuned +/-7 cents, stereo spread, bars 5-16 prominent
    pad_dry = _new_music_buf()
    for bar in range(16):
        notes = CHORDS[bar % 4][0]
        bar_gain = -8.0 if bar < 4 else (-4.0 if bar < 8 else 0.0)
        for nidx, midi in enumerate(notes):
            base = load_note("pad", midi)
            for det, pan in [(-0.07, -0.45), (0.07, 0.45), (0.0, 0.0)]:
                nt = pitch_shift(base, det)
                nt = take(nt, BAR + 0.35)
                nt = fade(nt, 0.12, 0.30)
                add_at(pad_dry, nt, bar * BAR, bar_gain - 4.0 + nidx * 0.3, pan=pan, wrap=True)

    # Arp: Crystal plucks 16ths on off-beats from bar 5
    arp_dry = _new_music_buf()
    for bar in range(4, 16):
        arp_notes = CHORDS[bar % 4][1]
        for step in range(1, 16, 2):
            midi = arp_notes[(step // 2 + bar) % len(arp_notes)]
            nt = load_note("arp", midi)
            nt = take(nt, 0.28)
            nt = fade(nt, 0.001, 0.08)
            nt = spectral_gain(nt, hp=320.0, lp=9500.0, lp_order=2.0, hp_order=2.0, pad=True)
            t0 = bar * BAR + step * BEAT / 4
            g = -3.0 if step % 4 == 1 else -6.0
            add_at(arp_dry, nt, t0, g, pan=0.35 if (step // 2) % 2 == 0 else -0.35, wrap=True)
    arp_delay = np.zeros_like(arp_dry)
    d = int(round(0.46875 * SR))
    arp_delay[d:] = arp_dry[:-d] * db_to_gain(-9.0)
    arp_delay[2 * d:] += arp_dry[:-2 * d] * db_to_gain(-15.0)
    arp_dry = arp_dry + arp_delay

    # Lead motif bars 9-12
    lead_dry = _new_music_buf()
    motif = [74, 77, 75, 74, 69, 72, 70, 69]
    for i, midi in enumerate(motif):
        nt = load_note("lead", midi)
        nt = take(nt, 1.10)
        nt = fade(nt, 0.015, 0.12)
        nt = spectral_gain(nt, hp=220.0, lp=6200.0, lp_order=2.0, hp_order=2.0, pad=True)
        add_at(lead_dry, nt, 8 * BAR + i * (BAR / 2), -2.0, pan=0.08 * (-1) ** i, wrap=True)
    lead_echo = np.zeros_like(lead_dry)
    de = int(round(3 * BEAT / 4 * SR))
    lead_echo[de:] = lead_dry[:-de] * db_to_gain(-10.0)
    lead_dry = lead_dry + lead_echo

    # Texture bed
    rng = np.random.default_rng(SEED + 310)
    tex_l = synth_noise(N_MUSIC, "pink", rng=rng)
    tex_r = synth_noise(N_MUSIC, "pink", rng=np.random.default_rng(SEED + 311))
    tex = np.stack([tex_l, tex_r], axis=1)
    tex = np.fft.irfft(np.fft.rfft(tex, axis=0) * (
        np.ones(len(np.fft.rfftfreq(N_MUSIC, 1.0 / SR)))
    )[:, None], n=N_MUSIC, axis=0).astype(np.float32)
    # circle-safe band filter
    freqs = np.fft.rfftfreq(N_MUSIC, 1.0 / SR)
    g = 1.0 / np.sqrt(1.0 + (freqs / 2400.0) ** 4) * 1.0 / np.sqrt(1.0 + (180.0 / np.maximum(freqs, 1e-6)) ** 4)
    tex = np.fft.irfft(np.fft.rfft(tex, axis=0) * g[:, None], n=N_MUSIC, axis=0).astype(np.float32)
    t = np.arange(N_MUSIC, dtype=np.float32) / SR
    mod = 0.65 + 0.25 * np.sin(2 * math.pi * t / 10.0) + 0.10 * np.sin(2 * math.pi * t / 2.5 + 0.8)
    tex *= mod[:, None]

    # Risers into bar 13 and loop end (bars 13-16 build)
    riser = np.zeros((N_MUSIC, 2), dtype=np.float32)
    for target_bar in (12, 16):
        t_end = target_bar * BAR
        ln = int(1.6 * SR)
        rr = np.random.default_rng(SEED + 320 + target_bar)
        nz = rr.standard_normal(ln).astype(np.float32)
        nz = spectral_gain(nz, hp=350.0, lp=5200.0, lp_order=2.0, hp_order=2.0, pad=True)
        tt = np.linspace(0.0, 1.0, ln, dtype=np.float32)
        nz *= (tt ** 2.2)
        add_at(riser, nz, t_end - 1.6, -26.0, pan=-0.1, wrap=True)
        add_at(riser, nz[::-1], t_end - 1.6, -27.0, pan=0.1, wrap=True)

    stems = [
        ("kick", kick_stem, -4.0),
        ("snare", snare_stem, -8.0),
        ("hats", hat_stem, -19.0),
        ("bass", bass_stem, -10.0),
        ("pad", pad_dry, -11.0),
        ("arp", arp_dry, -15.0),
        ("lead", lead_dry, -12.0),
        ("texture", tex, -27.0),
        ("riser", riser, -24.0),
    ]
    mix = _new_music_buf()
    for name, stem, target in stems:
        stem = _rms_norm_stem(stem, target)
        if name in ("pad", "arp", "lead"):
            wet = reverb_stereo(stem, 0.9, 0.9, -16.0, SEED + 330 + len(name), cyclic=True)
            stem = stem + wet
        mix += stem
    return mix


def _build_pressure_layer() -> np.ndarray:
    kick_smp = normalize_peak(kick_hit(175.0, 44.0, 0.14, 0.40, 0.42), -3.0)
    clank_smp = pitch_shift(load_src("sci-fi-sounds", "impactMetal_000.wav"), 3.0)
    clank_smp = normalize_peak(fade(spectral_gain(take(clank_smp, 0.22), hp=450.0, lp=8500.0, pad=True), 0.0004, 0.04), -6.0)
    hat_smp = normalize_peak(hat_hit(0.045, 8600.0, 0.020, 303), -10.0)
    shaker_smp = normalize_peak(hat_hit(0.085, 5600.0, 0.045, 304), -11.0)

    kick_stem = _new_music_buf()
    for bar in range(16):
        for beat in range(4):
            t0 = bar * BAR + beat * BEAT
            add_at(kick_stem, kick_smp, t0, 0.0 if beat == 0 else -1.2, wrap=True)
            # industrial off-beat clank
            add_at(kick_stem, clank_smp, t0 + BEAT / 2, -9.0, pan=0.15, wrap=True)

    hat_stem = _new_music_buf()
    for bar in range(16):
        for step in range(16):
            t0 = bar * BAR + step * BEAT / 4
            add_at(hat_stem, hat_smp, t0, -2.0 if step % 2 == 0 else -7.0, pan=-0.28 if step % 2 == 0 else 0.28, wrap=True)
            if step % 4 == 2:
                add_at(hat_stem, shaker_smp, t0, -6.0, pan=0.12, wrap=True)

    # Saturated bass one octave above run
    bass_stem = _new_music_buf()
    pattern = [0, 0, 12, 0, 0, 7, 0, 12]
    for bar in range(16):
        root = CHORDS[bar % 4][2] + 12
        for i, semi in enumerate(pattern):
            midi = int(np.clip(root + semi, 33, 57))
            note = load_note("bass", midi)
            note = take(note, 0.26)
            note = fade(note, 0.002, 0.05)
            note = spectral_gain(note, lp=620.0, hp=55.0, lp_order=2.0, hp_order=2.0, pad=True)
            note = saturate(note * 1.6, 1.5)
            t0 = bar * BAR + i * BEAT / 2
            vel = -4.0 if i in (0, 4) else -7.0
            add_at(bass_stem, note, t0, vel, wrap=True)
    t = np.arange(N_MUSIC, dtype=np.float32) / SR
    lfo = (0.72 + 0.28 * np.sin(2 * math.pi * (1.0 / BEAT * 2) * t)).astype(np.float32)
    bass_stem *= lfo[:, None]
    # sidechain
    side = np.ones(N_MUSIC, dtype=np.float32)
    tt = np.arange(int(0.20 * SR), dtype=np.float32) / SR
    duck = 1.0 - 0.65 * np.exp(-tt / 0.065)
    for bar in range(16):
        for beat in range(4):
            s = int(round((bar * BAR + beat * BEAT) * SR)) % N_MUSIC
            idx = (s + np.arange(len(duck))) % N_MUSIC
            side[idx] = np.minimum(side[idx], duck)
    bass_stem *= side[:, None]

    # Brass stabs on chord changes and syncopations
    brass_stem = _new_music_buf()
    for bar in range(16):
        chord = CHORDS[bar % 4][3]
        hits = [(0.0, 0.42, 0.0), (1.5, 0.32, -5.0), (2.5, 0.28, -6.0), (3.5, 0.22, -7.0)]
        for b_off, gate, g in hits:
            for idx, midi in enumerate(chord[:3]):
                nt = load_note("brass", midi)
                nt = take(nt, gate)
                nt = fade(nt, 0.006, 0.06)
                nt = spectral_gain(nt, hp=95.0, lp=3400.0, lp_order=2.0, hp_order=2.0, pad=True)
                t0 = bar * BAR + b_off * BEAT
                add_at(brass_stem, nt, t0, g - 3.0 + idx * 0.8, pan=(idx - 1) * 0.3, wrap=True)

    # Distant two-tone alarm every 2 bars (660/880 Hz)
    alarm_stem = _new_music_buf()
    for bar in range(0, 16, 2):
        for i, fq in enumerate([660.0, 880.0]):
            ln = int(0.55 * SR)
            tt = np.arange(ln, dtype=np.float32) / SR
            tone = np.sin(2 * math.pi * fq * tt) + 0.35 * np.sin(2 * math.pi * fq * 2.0 * tt) + 0.15 * np.sin(2 * math.pi * fq * 3.0 * tt)
            tone = spectral_gain(tone.astype(np.float32), lp=1700.0, hp=350.0, lp_order=2.0, hp_order=2.0, pad=True)
            tone *= np.minimum(1.0, tt / 0.04) * np.exp(-tt / 0.28)
            add_at(alarm_stem, tone, bar * BAR + i * 0.55, -4.0, pan=0.55 if i == 0 else -0.55, wrap=True)

    # Noise risers 1.5 s before bars 5/9/13 and loop end
    riser = np.zeros((N_MUSIC, 2), dtype=np.float32)
    for target_bar in (4, 8, 12, 16):
        t_end = target_bar * BAR
        ln = int(1.5 * SR)
        rr = np.random.default_rng(SEED + 340 + target_bar)
        nz = rr.standard_normal(ln).astype(np.float32)
        nz = spectral_gain(nz, hp=500.0, lp=6500.0, lp_order=2.0, hp_order=2.0, pad=True)
        tt = np.linspace(0.0, 1.0, ln, dtype=np.float32)
        nz *= tt ** 2.0
        add_at(riser, nz, t_end - 1.5, -23.0, pan=-0.15, wrap=True)
        add_at(riser, nz * 0.85, t_end - 1.5, -24.0, pan=0.15, wrap=True)

    stems = [
        ("kick", kick_stem, -4.0),
        ("hats", hat_stem, -18.0),
        ("bass", bass_stem, -10.0),
        ("brass", brass_stem, -12.0),
        ("alarm", alarm_stem, -22.0),
        ("riser", riser, -22.0),
    ]
    mix = _new_music_buf()
    for name, stem, target in stems:
        stem = _rms_norm_stem(stem, target)
        if name == "brass":
            wet = reverb_stereo(stem, 0.9, 0.9, -16.0, SEED + 360, cyclic=True)
            stem = stem + wet
        mix += stem
    return mix


def build_music() -> None:
    run = master_stereo(_build_run_layer(), MUSIC_LUFS, MUSIC_TP_DB)
    save_wav("music_run_loop", run)
    pressure = master_stereo(_build_pressure_layer(), MUSIC_LUFS, MUSIC_TP_DB)
    save_wav("music_pressure_layer", pressure)
    # report combined headroom at gameplay faders (-18 dB run, -14 dB pressure)
    combo = run * db_to_gain(-18.0) + pressure * db_to_gain(-14.0)
    print(
        f"DZ_MUSIC_COMBO peak={20*math.log10(peak(combo)):.2f}dB "
        f"rms={20*math.log10(rms(combo)):.2f}dB"
    )


# ---------------------------------------------------------------------------
# Boss stinger + ambience loops
# ---------------------------------------------------------------------------
def build_boss_stinger() -> None:
    seconds = 2.8
    n = int(seconds * SR)
    out = np.zeros((n, 2), dtype=np.float32)
    t = np.arange(n, dtype=np.float32) / SR

    # sub impact 42 Hz
    sub = sub_impulse(seconds, 120, 42, 0.75, 0.003)
    add_at(out, sub, 0.0, -1.5, pan=0.0)

    # low brass D1/A1 via soundfont brass (D2/A2) + saw low octave
    for midi, pan, g in [(38, -0.15, -6.0), (45, 0.15, -8.0)]:
        nt = load_note("bass", midi)
        nt = take(nt, 2.1)
        nt = fade(nt, 0.01, 0.5)
        nt = spectral_gain(nt, hp=30.0, lp=520.0, lp_order=2.0, hp_order=2.0, pad=True)
        add_at(out, nt, 0.0, g, pan=pan)
    saw = osc(36.71, n, "saw") + 0.55 * osc(55.0, n, "saw")
    saw = spectral_gain(saw, lp=420.0, hp=28.0, lp_order=2.0, hp_order=2.0, pad=True)
    saw *= np.minimum(1.0, t / 0.02) * np.exp(-t / 1.1)
    add_at(out, saw.astype(np.float32), 0.0, -11.0, pan=0.0)

    # metallic scream CC0 pitched -5
    scream = pitch_shift(load_src("impact-sounds", "impactBell_heavy_000.wav"), -5.0)
    scream = pitch_shift(scream, 0.0)
    scream = spectral_gain(take(scream, 2.4), hp=120.0, lp=5200.0, lp_order=2.0, hp_order=2.0, pad=True)
    add_at(out, fade(scream, 0.004, 0.5), 0.16, -11.0, pan=0.22)
    screen2 = pitch_shift(load_src("sci-fi-sounds", "forceField_000.wav"), -5.0)
    screen2 = spectral_gain(take(screen2, 2.3), hp=150.0, lp=4200.0, lp_order=2.0, hp_order=2.0, pad=True)
    add_at(out, fade(screen2, 0.005, 0.5), 0.25, -12.0, pan=-0.22)

    # riser
    rng = np.random.default_rng(SEED + 400)
    ln = int(1.2 * SR)
    ris = rng.standard_normal(ln).astype(np.float32)
    ris = spectral_gain(ris, hp=300.0, lp=5000.0, lp_order=2.0, hp_order=2.0, pad=True)
    tt = np.linspace(0.0, 1.0, ln, dtype=np.float32)
    ris *= tt ** 2.0 * 0.6
    add_at(out, ris, 0.0, -15.0, pan=-0.1)
    add_at(out, ris * 0.8, 0.0, -16.0, pan=0.1)

    # 1.4 s reverb
    wet = reverb_stereo(out, 1.4, 1.4, -12.0, SEED + 401)
    out = out + wet
    finish_cue("boss_stinger", out, CUE_PEAK_DB, 0.001, 0.08)


def _ambience_loop(name: str, kind: str, seed: int) -> None:
    seconds = 24.0
    n = int(seconds * SR)
    t = np.arange(n, dtype=np.float32) / SR
    L = np.zeros(n, dtype=np.float32)
    R = np.zeros(n, dtype=np.float32)

    def add_st(sig: np.ndarray, start: float, gain_db: float, pan: float) -> None:
        st = ensure_stereo(sig, pan)
        gl, gr = db_to_gain(gain_db), db_to_gain(gain_db)
        nonlocal L, R
        add_at(L, st[:, 0], start, gain_db, wrap=True)
        add_at(R, st[:, 1], start, gain_db, wrap=True)

    def circ_noise(seed_off: int, color: str, hp: float | None, lp: float | None) -> np.ndarray:
        rng = np.random.default_rng(seed + seed_off)
        white = rng.standard_normal(n).astype(np.float32)
        spec = np.fft.rfft(white)
        freqs = np.fft.rfftfreq(n, 1.0 / SR)
        if color == "pink":
            spec[1:] /= np.sqrt(np.maximum(freqs[1:], 1.0))
        elif color == "brown":
            spec[1:] /= np.maximum(freqs[1:], 20.0)
        g = np.ones_like(freqs)
        if lp:
            g *= 1.0 / np.sqrt(1.0 + (freqs / lp) ** 4)
        if hp:
            g *= 1.0 / np.sqrt(1.0 + (hp / np.maximum(freqs, 1e-6)) ** 4)
        out = np.fft.irfft(spec * g, n=n).astype(np.float32)
        return out / (rms(out) + 1e-9)

    # stereo decorrelated base noises
    base_l = circ_noise(1, "brown" if kind in ("quarantine_yard", "cinder_foundry") else "pink", 30.0, 900.0)
    base_r = circ_noise(2, "brown" if kind in ("quarantine_yard", "cinder_foundry") else "pink", 30.0, 900.0)

    if kind == "quarantine_yard":
        wind = 0.55 + 0.25 * np.sin(2 * math.pi * t / 12.0) + 0.20 * np.sin(2 * math.pi * t / 6.0 + 1.1)
        L += base_l * wind * 0.9
        R += base_r * wind * 0.9
        # gusts
        gust = circ_noise(3, "pink", 180.0, 1500.0)
        L += gust * (0.25 + 0.25 * np.sin(2 * math.pi * t / 8.0 + 0.5)) * 0.45
        R += circ_noise(4, "pink", 180.0, 1500.0) * (0.25 + 0.25 * np.sin(2 * math.pi * t / 8.0 + 0.5)) * 0.45
        # droplets
        rng = np.random.default_rng(seed + 20)
        for _ in range(42):
            ln = int(rng.uniform(0.03, 0.07) * SR)
            tt = np.arange(ln, dtype=np.float32) / SR
            fq = float(rng.uniform(1400.0, 3600.0))
            drop = np.sin(2 * math.pi * fq * tt * (1.0 - 0.15 * tt / (ln / SR))) * np.exp(-tt / 0.012)
            drop = fade(drop.astype(np.float32), 0.0006, 0.01)
            add_st(drop, float(rng.uniform(0.0, seconds)), float(rng.uniform(-24.0, -16.0)), float(rng.uniform(-0.6, 0.6)))
        # distant gate creak
        creak = pitch_shift(load_src("rpg-audio", "creak1.wav"), -5.0)
        creak = fade(spectral_gain(take(creak, 1.2), hp=180.0, lp=2400.0, pad=True), 0.05, 0.2)
        add_st(creak, 7.0, -14.0, -0.4)
        add_st(creak, 19.0, -18.0, 0.45)

    elif kind == "cinder_foundry":
        rumble = 0.7 + 0.3 * np.sin(2 * math.pi * t / 6.0)
        L += base_l * rumble
        R += base_r * rumble
        # furnace roar band
        roar = circ_noise(3, "brown", 40.0, 220.0)
        L += roar * 0.9
        R += circ_noise(4, "brown", 40.0, 220.0) * 0.9
        # fire crackles
        rng = np.random.default_rng(seed + 30)
        for _ in range(85):
            ln = int(rng.uniform(0.004, 0.02) * SR)
            b = rng.standard_normal(ln).astype(np.float32)
            b = spectral_gain(b, hp=800.0, lp=3600.0, lp_order=2.0, hp_order=2.0, pad=True) * np.hanning(ln).astype(np.float32)
            add_st(b, float(rng.uniform(0.0, seconds)), float(rng.uniform(-26.0, -17.0)), float(rng.uniform(-0.6, 0.6)))
        # industrial bell every 8 s
        bell = pitch_shift(load_src("impact-sounds", "impactBell_heavy_000.wav"), -6.0)
        bell = fade(spectral_gain(take(bell, 2.0), hp=100.0, lp=2600.0, pad=True), 0.01, 0.5)
        for start in (2.5, 10.5, 18.5):
            add_st(bell, start, -15.0, 0.3 if start != 10.5 else -0.35)

    elif kind == "reactor_core":
        hum = np.sin(2 * math.pi * 50.0 * t) * 0.8 + 0.4 * np.sin(2 * math.pi * 100.0 * t + 0.3) + 0.25 * np.sin(2 * math.pi * 150.0 * t + 0.7)
        hum *= 0.75 + 0.25 * np.sin(2 * math.pi * t / 4.0)
        L += hum.astype(np.float32) * 0.35
        R += hum.astype(np.float32) * 0.35
        L += base_l * 0.55
        R += base_r * 0.55
        # liquid bubbling
        rng = np.random.default_rng(seed + 40)
        for _ in range(34):
            ln = int(rng.uniform(0.05, 0.16) * SR)
            tt = np.arange(ln, dtype=np.float32) / SR
            fq = float(rng.uniform(180.0, 520.0))
            f = fq * (1.0 + 0.8 * tt / (ln / SR))
            bub = np.sin(2 * math.pi * np.cumsum(f) / SR) * np.sin(math.pi * tt / (ln / SR))
            add_st(bub.astype(np.float32), float(rng.uniform(0.0, seconds)), float(rng.uniform(-25.0, -17.0)), float(rng.uniform(-0.5, 0.5)))
        # pulse every 1 s
        for k in range(24):
            ln = int(0.35 * SR)
            tt = np.arange(ln, dtype=np.float32) / SR
            pulse = (np.sin(2 * math.pi * 58.0 * tt) + 0.4 * np.sin(2 * math.pi * 116.0 * tt)) * np.exp(-tt / 0.12)
            add_st(pulse.astype(np.float32), float(k * 1.0), -20.0, 0.0)
        # mechanical electrical chirps
        chirp = pitch_shift(load_src("sci-fi-sounds", "forceField_000.wav"), -3.0)
        chirp = fade(spectral_gain(take(chirp, 1.1), hp=250.0, lp=2200.0, pad=True), 0.05, 0.3)
        add_st(chirp, 5.5, -21.0, -0.4)
        add_st(chirp, 17.5, -22.0, 0.4)

    elif kind == "drowned_relay":
        # rain
        rain_l = circ_noise(5, "white", 1800.0, 8500.0)
        rain_r = circ_noise(6, "white", 1800.0, 8500.0)
        rainmod = 0.75 + 0.25 * np.sin(2 * math.pi * t / 8.0 + 0.2)
        L += rain_l * rainmod * 0.9
        R += rain_r * rainmod * 0.9
        # underground wave swells
        swell = 0.5 + 0.5 * np.sin(2 * math.pi * t / 12.0 - 1.0)
        L += base_l * swell * 1.1
        R += base_r * swell * 1.1
        # radio static bursts
        rng = np.random.default_rng(seed + 50)
        for start in (2.0, 9.5, 16.0, 21.0):
            ln = int(rng.uniform(0.6, 1.2) * SR)
            st = rng.standard_normal(ln).astype(np.float32)
            st = spectral_gain(st, hp=700.0, lp=3200.0, lp_order=2.0, hp_order=2.0, pad=True)
            tt = np.arange(ln, dtype=np.float32) / SR
            st *= 0.6 + 0.4 * np.sign(np.sin(2 * math.pi * 19.0 * tt + 0.5))
            st *= np.minimum(1.0, tt / 0.03) * np.minimum(1.0, (ln / SR - tt) / 0.08)
            add_st(st * 0.35, start, -19.0, float(rng.uniform(-0.5, 0.5)))
        # distant computer noise
        comp = pitch_shift(load_src("sci-fi-sounds", "computerNoise_000.wav"), -4.0)
        comp = fade(spectral_gain(take(comp, 1.0), hp=150.0, lp=1800.0, pad=True), 0.05, 0.3)
        add_st(comp, 12.0, -23.0, 0.35)

    y = np.stack([L, R], axis=1)
    finish_ambience(name, y)


def build_ambience() -> None:
    _ambience_loop("ambience_quarantine_yard", "quarantine_yard", SEED + 500)
    _ambience_loop("ambience_cinder_foundry", "cinder_foundry", SEED + 510)
    _ambience_loop("ambience_reactor_core", "reactor_core", SEED + 520)
    _ambience_loop("ambience_drowned_relay", "drowned_relay", SEED + 530)


# ---------------------------------------------------------------------------
# Entry point
# ---------------------------------------------------------------------------
def main() -> None:
    build_weapons()
    build_impacts()
    build_ui()
    build_music()
    build_boss_stinger()
    build_ambience()
    produced = sorted(p.name for p in OUT.glob("*.wav"))
    print(f"Generated {len(produced)} Deadline: Zero production WAV assets in {OUT}")


if __name__ == "__main__":
    main()
