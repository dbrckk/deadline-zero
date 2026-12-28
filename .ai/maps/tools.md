This file is a merged representation of a subset of the codebase, containing specifically included files and files not matching ignore patterns, combined into a single document by Repomix.
The content has been processed where content has been compressed (code blocks are separated by ⋮---- delimiter).

# File Summary

## Purpose
This file contains a packed representation of a subset of the repository's contents that is considered the most important context.
It is designed to be easily consumable by AI systems for analysis, code review,
or other automated processes.

## File Format
The content is organized as follows:
1. This summary section
2. Repository information
3. Directory structure
4. Repository files (if enabled)
5. Multiple file entries, each consisting of:
  a. A header with the file path (## File: path/to/file)
  b. The full contents of the file in a code block

## Usage Guidelines
- This file should be treated as read-only. Any changes should be made to the
  original repository files, not this packed version.
- When processing this file, use the file path to distinguish
  between different files in the repository.
- Be aware that this file may contain sensitive information. Handle it with
  the same level of security as you would the original repository.

## Notes
- Some files may have been excluded based on .gitignore rules and Repomix's configuration
- Binary files are not included in this packed representation. Please refer to the Repository Structure section for a complete list of file paths, including binary files
- Only files matching these patterns are included: **/*.{py,js,mjs,cjs,ts,tsx,jsx,java,kt,kts,gd,groovy,gradle,toml,json,yaml,yml,sql,sh}
- Files matching these patterns are excluded: .ai/**, **/node_modules/**, **/.gradle/**, **/build/**, **/dist/**, **/.venv/**, **/__pycache__/**, **/.pytest_cache/**, **/.git/**, **/coverage/**, **/*.lock, **/*.min.js, **/*.map, assets/**, art/**, art_sources/**, marketing/**, colab/**, kaggle/**, discovery-cache.json, health-snapshot.json, history.json
- Files matching patterns in .gitignore are excluded
- Files matching default ignore patterns are excluded
- Content has been compressed - code blocks are separated by ⋮---- delimiter
- Files are sorted by Git change count (files with more changes are at the bottom)

# Directory Structure
```
android/
  build_runtime_release_evidence.py
  godot_capture_physical_qa.sh
  scan_runtime_log.py
  test_build_runtime_release_evidence.py
  test_scan_runtime_log.py
  verify_play_aab.sh
audio/
  generate_deadline_zero_audio.py
  render_soundfont_stems.py
blender/
  add_rex_rifle.py
  animate_v2_character.py
  build_arena_kit.py
  build_art_v3.sh
  build_enemy_armor.py
  build_enemy_signatures.py
  build_hero_kits.py
  build_industrial_kit.py
  build_landmarks.py
  build_pickups.py
  build_props.py
  build_rex_actions.py
  build_survivor_armor.py
  build_v2_armor.py
  build_v2_headgear.py
  build_weapons.py
  catalog_blend_actions.py
  dz_hard_surface.py
  generate_mpfb_character.py
  import_character_v2.py
  inspect_actor_source.py
  optimize_game_asset.py
  prepare_meshy_actor.py
  promote_kenney_space_kit.py
  refine_rex_rifle_attack.py
  render_actor_8dir.py
  render_art_review.py
  repair_rex_weights.py
  retarget_ual2_selected.py
  retarget_v2_animations.py
  style_rex_materials.py
  validate_rex_weapon_visibility.py
  validate_rig.py
environment/
  candidate_utils.py
  generate_cinder_foundry_candidate.py
  generate_cryo_vault_candidate.py
  generate_cryogenic_depths_candidate.py
  generate_null_sector_candidate.py
  generate_quarantine_yard_candidate.py
  install_all_environment_candidates.py
  pack_environment_art.py
  qa_environment_candidates.py
  test_upsert_environment_atlas.py
  test_validate_environment_art_contract.py
  upsert_environment_atlas.py
  validate_environment_art_contract.py
perf/
  compare_android_benchmark.py
  test_compare_android_benchmark.py
sprites/
  assemble_actor_sheet.py
  audit_final_art_status.py
  normalize_actor_frames.py
  normalize_rex_frames.py
  resolve_actor_actions.py
  resolve_actor_candidate.py
  test_resolve_actor_actions.py
  test_validate_actor_production_contracts.py
  test_validate_actor_role_metrics.py
  upsert_directional_actor_atlas.py
  validate_actor_production_contracts.py
  validate_actor_role_metrics.py
  validate_final_art_promotion_consistency.py
  validate_ranged_attack_readability.py
textures/
  generate_character_textures.py
  generate_fx_textures.py
  generate_gear_textures.py
unity/
  build_local.sh
  convert_assets_to_fbx.py
  verify_unity_ci.sh
build_final_sprite_frames.py
import_pixellab_idle.py
slice_sprite_sheet.py
test_verify_final_atlas.py
texturepacker-final.json
validate_final_sprite_layout.py
validate_rex_reference.py
verify_final_atlas.py
```

# Files

## File: android/build_runtime_release_evidence.py
```python
#!/usr/bin/env python3
⋮----
REQUIRED_PROFILE_COMBINATIONS = {
⋮----
def load(path: str) -> dict
⋮----
def build_evidence(crash: dict, probe: dict, stress: dict, profiles: dict, commit: str = "") -> dict
⋮----
errors = []
⋮----
rows = profiles.get("combinations", [])
actual = {
⋮----
fx = row.get("effectiveFxQuality")
ceiling = row.get("qualityCeiling")
⋮----
def main() -> int
⋮----
parser = argparse.ArgumentParser()
⋮----
args = parser.parse_args()
⋮----
evidence = build_evidence(
rendered = json.dumps(evidence, indent=2, sort_keys=True)
```

## File: android/godot_capture_physical_qa.sh
```bash
#!/usr/bin/env bash
# Real physical Android evidence for the native Godot game, not the legacy libGDX package.
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
PACKAGE="${DZ_PACKAGE:-com.deadlinezero.godot}"
SKIP_INSTALL="${DZ_SKIP_INSTALL:-0}"
APK="${1:-}"
OUTPUT="${2:-build/godot-physical-qa/$(date +%Y%m%d-%H%M%S)}"

if [[ "$SKIP_INSTALL" != "1" && ( -z "$APK" || ! -s "$APK" ) ]]; then
  echo "Usage: $0 /path/to/app.apk [output-directory]" >&2
  echo "       DZ_PACKAGE=com.deadlinezero.game DZ_SKIP_INSTALL=1 DZ_RELEASE_QA=1 $0 '' [output-directory]" >&2
  exit 2
fi
for command_name in adb python3; do
  if ! command -v "$command_name" >/dev/null 2>&1; then
    echo "Missing required command: $command_name" >&2
    exit 2
  fi
done
if [[ "$(adb get-state 2>/dev/null)" != "device" ]]; then
  echo "Connect one authorized physical Android phone (USB debugging; ANDROID_SERIAL if needed)." >&2
  exit 2
fi
if [[ "$(adb shell getprop ro.kernel.qemu | tr -d '\r')" == "1" ]]; then
  echo "Android emulator detected; this QA path requires physical hardware." >&2
  exit 2
fi
if [[ -n "${DZ_APK_COMMIT:-}" && ! "${DZ_APK_COMMIT}" =~ ^[0-9a-fA-F]{40}$ ]]; then
  echo "DZ_APK_COMMIT must be the full 40-character source commit SHA." >&2
  exit 2
fi

mkdir -p "$OUTPUT"
if [[ "$SKIP_INSTALL" == "1" ]]; then
  printf 'N/A - already installed via Google Play internal testing\n' > "$OUTPUT/apk-sha256.txt"
else
  python3 - "$APK" "$OUTPUT/apk-sha256.txt" <<'PY'
import hashlib
import pathlib
import sys
apk = pathlib.Path(sys.argv[1])
digest = hashlib.sha256()
with apk.open("rb") as source:
    for block in iter(lambda: source.read(1024 * 1024), b""):
        digest.update(block)
pathlib.Path(sys.argv[2]).write_text(f"{digest.hexdigest()}  {apk.name}\n")
PY
fi

{
  printf 'Package: %s\n' "$PACKAGE"
  printf 'APK build commit (user-provided): %s\n' "${DZ_APK_COMMIT:-UNVERIFIED - use SHA from original GitHub Actions artifact}"
  printf 'Local analysis checkout commit (not necessarily APK source): %s\n' "$(git -C "$ROOT" rev-parse HEAD 2>/dev/null || echo unavailable)"
  printf 'Device model: %s\n' "$(adb shell getprop ro.product.model | tr -d '\r')"
  printf 'Android version: %s\n' "$(adb shell getprop ro.build.version.release | tr -d '\r')"
  printf 'API level: %s\n' "$(adb shell getprop ro.build.version.sdk | tr -d '\r')"
} > "$OUTPUT/device.txt"

if [[ "$SKIP_INSTALL" == "1" ]]; then
  echo "Using the already installed Play build for package ${PACKAGE}..."
else
  echo "Installing actual Godot Android APK on selected device..."
  adb install -r "$APK"
fi
adb shell pm path "$PACKAGE" | grep -q 'package:'
adb shell am force-stop "$PACKAGE"
# This clears the device's prior log buffer; only do this on an explicitly
# authorized QA device. Captured logcat stays local and may contain private data.
adb logcat -c
LOG_PID=""
stop_capture() {
  if [[ -n "$LOG_PID" ]]; then
    kill "$LOG_PID" 2>/dev/null || true
    wait "$LOG_PID" 2>/dev/null || true
    LOG_PID=""
  fi
}
trap stop_capture EXIT
adb logcat -v threadtime > "$OUTPUT/logcat.txt" &
LOG_PID=$!
adb shell am start -W -a android.intent.action.MAIN -p "$PACKAGE" | tee "$OUTPUT/launch.txt"
date -u +%Y-%m-%dT%H:%M:%SZ > "$OUTPUT/session-start-utc.txt"

echo "Play the real 3D game for at least 2–5 minutes with movement, pressure and upgrades."
echo "Keep the app foregrounded; press ENTER here when the player-controlled session ends."
read -r -p "Finish capture: " _
date -u +%Y-%m-%dT%H:%M:%SZ > "$OUTPUT/session-end-utc.txt"
stop_capture

adb exec-out screencap -p > "$OUTPUT/real-phone-screen.png"
adb shell dumpsys thermalservice > "$OUTPUT/thermalservice.txt" 2>&1 || true
adb shell dumpsys battery > "$OUTPUT/battery.txt" 2>&1 || true

SCAN_ARGS=(--package "$PACKAGE" --json-out "$OUTPUT/godot-physical-qa.json")
if [[ "${DZ_RELEASE_QA:-0}" != "1" ]]; then
  SCAN_ARGS+=(--godot-perf
    --min-perf-snapshots "${DZ_MIN_SNAPSHOTS:-6}"
    --max-p95-ms "${DZ_MAX_P95_MS:-33.33}"
    --max-hitch-pct "${DZ_MAX_HITCH_PCT:-5}"
    --min-fps "${DZ_MIN_FPS:-25}")
fi
python3 "$ROOT/tools/android/scan_runtime_log.py" "$OUTPUT/logcat.txt" "${SCAN_ARGS[@]}"
echo "Native physical Android evidence saved to: $OUTPUT"
echo "Review on-phone touch, real GPU output and thermal behavior manually; a passing gate is not Play certification."
```

## File: android/scan_runtime_log.py
```python
#!/usr/bin/env python3
⋮----
DEFAULT_PACKAGE = "com.deadlinezero.game"
⋮----
def _exact_package(pattern_prefix: str, package: str) -> re.Pattern
⋮----
# Require a delimiter that cannot continue an Android package name. This prevents
# com.deadlinezero.game.test from being mistaken for com.deadlinezero.game.
⋮----
def scan(text: str, package: str = DEFAULT_PACKAGE) -> dict
⋮----
lines = text.splitlines()
findings = []
⋮----
anr = _exact_package(r"\bANR in\s+", package)
process = _exact_package(r"\bProcess:\s*", package)
cmdline = _exact_package(r"\bCmdline:\s*", package)
fatal_exception = re.compile(r"\bFATAL EXCEPTION\b")
native_fatal = re.compile(r"\bFatal signal\s+(?:6|11)\b", re.IGNORECASE)
⋮----
window = "\n".join(lines[i:min(len(lines), i + 8)])
⋮----
start = max(0, i - 3)
end = min(len(lines), i + 8)
window = "\n".join(lines[start:end])
⋮----
GODOT_PERF_KEYS = {
⋮----
"""Evaluate actual Godot debug DZ_PERF windows; never infer a device-wide p95."""
⋮----
windows = []
malformed = 0
⋮----
fields = {}
⋮----
window = {key: float(fields[key]) for key in GODOT_PERF_KEYS}
⋮----
errors = []
⋮----
summary = {
⋮----
def main() -> int
⋮----
parser = argparse.ArgumentParser()
⋮----
args = parser.parse_args()
⋮----
log_text = Path(args.logcat).read_text(errors="replace")
result = scan(log_text, args.package)
⋮----
rendered = json.dumps(result, indent=2, sort_keys=True)
```

## File: android/test_build_runtime_release_evidence.py
```python
MODULE_PATH = Path(__file__).with_name("build_runtime_release_evidence.py")
SPEC = importlib.util.spec_from_file_location("build_runtime_release_evidence", MODULE_PATH)
MODULE = importlib.util.module_from_spec(SPEC)
⋮----
def performance(scenario)
⋮----
def profiles()
⋮----
rows = []
ceilings = {"LOW": 0.50, "MEDIUM": 0.68, "HIGH": 0.86, "ULTRA": 1.0}
⋮----
class RuntimeReleaseEvidenceTest(unittest.TestCase)
⋮----
def test_complete_clean_evidence_passes(self)
⋮----
result = MODULE.build_evidence(
⋮----
def test_missing_profile_combination_fails(self)
⋮----
profile_data = profiles()
⋮----
def test_crash_finding_fails(self)
⋮----
def test_fx_ceiling_violation_fails(self)
```

## File: android/test_scan_runtime_log.py
```python
ROOT = pathlib.Path(__file__).resolve().parents[2]
MODULE_PATH = ROOT / "tools" / "android" / "scan_runtime_log.py"
spec = importlib.util.spec_from_file_location("scan_runtime_log", MODULE_PATH)
mod = importlib.util.module_from_spec(spec)
⋮----
class RuntimeLogScannerTest(unittest.TestCase)
⋮----
def test_clean_log_passes(self)
⋮----
result = mod.scan("I ActivityManager: Start proc com.deadlinezero.game\nI DeadlineZero: running")
⋮----
def test_detects_package_anr(self)
⋮----
result = mod.scan("E ActivityManager: ANR in com.deadlinezero.game (com.deadlinezero.game/.android.AndroidLauncher)")
⋮----
def test_detects_java_crash_only_for_game_process(self)
⋮----
log = """E AndroidRuntime: FATAL EXCEPTION: main
result = mod.scan(log)
⋮----
def test_ignores_other_process_java_crash(self)
⋮----
def test_ignores_instrumentation_process_with_package_prefix(self)
⋮----
log = """E AndroidRuntime: FATAL EXCEPTION: Instr: androidx.test.runner.AndroidJUnitRunner
⋮----
def test_ignores_instrumentation_process_anr_with_package_prefix(self)
⋮----
def test_exact_game_package_still_matches_with_activity_suffix(self)
⋮----
def test_detects_native_crash_when_package_is_in_context(self)
⋮----
log = """I DEBUG: Cmdline: com.deadlinezero.game
⋮----
def test_ignores_intentional_force_stop(self)
```

## File: android/verify_play_aab.sh
```bash
#!/usr/bin/env bash
# Verify the exact Godot Play AAB identity, manifest, ABI and signature.
# Usage: verify_play_aab.sh <bundle.aab> <expected_version_code> <expected_version_name>
set -euo pipefail
AAB="${1:?usage: verify_play_aab.sh <bundle.aab> <version_code> <version_name>}"
VERSION_CODE="${2:?missing version code}"
VERSION_NAME="${3:?missing version name}"
BUNDLETOOL_JAR="${BUNDLETOOL_JAR:-/tmp/bundletool.jar}"
OUT_DIR="$(dirname "$AAB")"
mkdir -p "$OUT_DIR"

if [[ ! -s "$BUNDLETOOL_JAR" ]]; then
  curl -fsSL -o "$BUNDLETOOL_JAR" \
    "https://github.com/google/bundletool/releases/download/1.18.1/bundletool-all-1.18.1.jar"
fi

unzip -l "$AAB" > "$OUT_DIR/aab-contents.txt"
grep -q 'base/lib/arm64-v8a/' "$OUT_DIR/aab-contents.txt"
! grep -q 'base/lib/x86_64/' "$OUT_DIR/aab-contents.txt"
! grep -q 'base/lib/armeabi-v7a/' "$OUT_DIR/aab-contents.txt"

java -jar "$BUNDLETOOL_JAR" dump manifest --bundle "$AAB" > "$OUT_DIR/merged-manifest.xml"
for needle in \
  'package="com.deadlinezero.game"' \
  'android:targetSdkVersion="36"' \
  'android:minSdkVersion="26"' \
  "android:versionCode=\"${VERSION_CODE}\"" \
  "android:versionName=\"${VERSION_NAME}\""; do
  if ! grep -Fq "$needle" "$OUT_DIR/merged-manifest.xml"; then
    echo "PLAY_AAB_VERIFY_FAIL missing manifest token: $needle" >&2
    exit 1
  fi
done

jarsigner -verify "$AAB" > "$OUT_DIR/jarsigner-verify.txt"
grep -q 'jar verified' "$OUT_DIR/jarsigner-verify.txt"
keytool -printcert -jarfile "$AAB" > "$OUT_DIR/aab-certificate.txt"
grep -q 'SHA256:' "$OUT_DIR/aab-certificate.txt"

python3 - "$OUT_DIR/merged-manifest.xml" "$OUT_DIR/permissions.txt" <<'PY'
import xml.etree.ElementTree as ET
import sys

android_ns = "{http://schemas.android.com/apk/res/android}"
root = ET.parse(sys.argv[1]).getroot()
perms = sorted({
    element.get(android_ns + "name")
    for tag in ("uses-permission", "uses-permission-sdk-23")
    for element in root.findall(tag)
    if element.get(android_ns + "name")
})
open(sys.argv[2], "w", encoding="utf-8").write("\n".join(perms) + ("\n" if perms else ""))
print("AAB_PERMISSIONS " + (", ".join(perms) if perms else "none"))
PY

echo "PLAY_AAB_VERIFY_OK package=com.deadlinezero.game versionCode=${VERSION_CODE} versionName=${VERSION_NAME} targetSdk=36 minSdk=26 abi=arm64-v8a"
```

## File: audio/generate_deadline_zero_audio.py
```python
#!/usr/bin/env python3
"""Deterministic production audio builder for Deadline Zero.

Original project DSP + vendored CC0 Kenney one-shots + baked GeneralUser GS
note stems. Outputs 48 kHz 16-bit WAV. Only stdlib wave + numpy are required
at generation time (the soundfont stems are committed under art_sources/audio).

Seed: 20261220.
"""
⋮----
SR = 48_000
SEED = 20_261_220
ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "godot" / "assets" / "audio" / "authored"
KENNEY = ROOT / "art_sources" / "audio" / "third_party" / "kenney"
SF_STEMS = ROOT / "art_sources" / "audio" / "soundfont"
⋮----
CUE_PEAK_DB = -1.2
MUSIC_LUFS = -16.0
MUSIC_TP_DB = -1.05
BPM = 96.0
BEAT = 60.0 / BPM
BAR = BEAT * 4.0
MUSIC_SECONDS = 40.0
N_MUSIC = int(round(MUSIC_SECONDS * SR))
⋮----
_CACHE: dict[str, np.ndarray] = {}
⋮----
# ---------------------------------------------------------------------------
# IO helpers
⋮----
def read_wav(path: Path) -> np.ndarray
⋮----
key = str(path)
⋮----
ch = w.getnchannels()
sw = w.getsampwidth()
sr = w.getframerate()
raw = w.readframes(w.getnframes())
⋮----
data = np.frombuffer(raw, dtype="<i2").astype(np.float32) / 32768.0
⋮----
data = data.reshape(-1, ch).mean(axis=1)
⋮----
n = int(round(len(data) * SR / sr))
x_old = np.linspace(0.0, 1.0, len(data), endpoint=False)
x_new = np.linspace(0.0, 1.0, n, endpoint=False)
data = np.interp(x_new, x_old, data).astype(np.float32)
⋮----
def load_src(pack: str, name: str) -> np.ndarray
⋮----
path = KENNEY / pack / "wav" / name
⋮----
def load_note(inst: str, midi: int) -> np.ndarray
⋮----
path = SF_STEMS / inst / f"{midi}.wav"
⋮----
def save_wav(name: str, samples: np.ndarray) -> None
⋮----
samples = np.asarray(samples, dtype=np.float32)
⋮----
ch = 1
data = samples[:, None]
⋮----
ch = samples.shape[1]
data = samples
pcm = np.clip(data, -0.999, 0.999)
pcm16 = (pcm * 32767.0).astype("<i2")
⋮----
pk = float(np.max(np.abs(data))) + 1e-12
rms_v = float(np.sqrt(np.mean(np.square(data.astype(np.float64))))) + 1e-12
⋮----
# Basic DSP
⋮----
def db_to_gain(db: float) -> float
⋮----
def gain_to_db(g: float) -> float
⋮----
def rms(x: np.ndarray) -> float
⋮----
def peak(x: np.ndarray) -> float
⋮----
def normalize_peak(x: np.ndarray, peak_db: float = -1.0) -> np.ndarray
⋮----
def normalize_rms(x: np.ndarray, rms_db: float) -> np.ndarray
⋮----
def fade(x: np.ndarray, attack: float = 0.002, release: float = 0.02) -> np.ndarray
⋮----
n = len(x)
out = np.array(x, dtype=np.float32, copy=True)
a = min(n // 2, max(1, int(attack * SR)))
r = min(n // 2, max(1, int(release * SR)))
env = np.ones(n, dtype=np.float32)
⋮----
env = env[:, None]
⋮----
def exp_env(n: int, tau: float, attack: float = 0.001) -> np.ndarray
⋮----
t = np.arange(n, dtype=np.float32) / SR
⋮----
def synth_noise(n: int, color: str = "white", seed_offset: int = 0, rng=None) -> np.ndarray
⋮----
rng = np.random.default_rng(SEED + seed_offset)
white = rng.standard_normal(n).astype(np.float32)
⋮----
spec = np.fft.rfft(white)
freqs = np.fft.rfftfreq(n, 1.0 / SR)
⋮----
out = np.fft.irfft(spec, n=n).astype(np.float32)
⋮----
"""Zero-phase spectral filter (12 dB/oct with order=4). Works for mono/stereo."""
is_mono = x.ndim == 1
⋮----
p = min(8192, max(256, 1 << int(math.ceil(math.log2(max(2, len(x) // 8))))))
x = np.pad(x, (p, p) if is_mono else ((p, p), (0, 0)))
⋮----
spec = np.fft.rfft(x, axis=0)
⋮----
g = np.ones_like(freqs)
⋮----
g = g[:, None]
out = np.fft.irfft(spec * g, n=n, axis=0).astype(np.float32)
⋮----
out = out[p:-p]
⋮----
def biquad_rbj(kind: str, f0: float, gain_db: float = 0.0, q: float = 0.7071) -> tuple[np.ndarray, np.ndarray]
⋮----
a = 10.0 ** (gain_db / 40.0)
w0 = 2.0 * math.pi * f0 / SR
⋮----
alpha = sw / (2.0 * q)
sA = math.sqrt(a)
⋮----
b = [(1 + cw) / 2, -(1 + cw), (1 + cw) / 2]
aa = [1 + alpha, -2 * cw, 1 - alpha]
⋮----
b = [(1 - cw) / 2, 1 - cw, (1 - cw) / 2]
⋮----
b = [1 + alpha * a, -2 * cw, 1 - alpha * a]
aa = [1 + alpha / a, -2 * cw, 1 - alpha / a]
⋮----
b = [
aa = [
⋮----
def apply_biquad(x: np.ndarray, kind: str, f0: float, gain_db: float = 0.0, q: float = 0.7071) -> np.ndarray
⋮----
"""Spectral-domain evaluation of an RBJ biquad (zero-phase magnitude, circular)."""
⋮----
z = np.exp(-2j * np.pi * freqs / SR)
h = (b[0] + b[1] * z + b[2] * z * z) / (a[0] + a[1] * z + a[2] * z * z)
⋮----
h = h[:, None]
⋮----
def saturate(x: np.ndarray, drive: float = 1.4) -> np.ndarray
⋮----
def pitch_shift(x: np.ndarray, semitones: float) -> np.ndarray
⋮----
ratio = 2.0 ** (semitones / 12.0)
new_len = max(2, int(round(len(x) / ratio)))
idx = np.arange(new_len, dtype=np.float64) * ratio
idx = np.clip(idx, 0, len(x) - 1)
i0 = np.floor(idx).astype(np.int64)
i1 = np.minimum(i0 + 1, len(x) - 1)
fr = (idx - i0).astype(np.float32)
⋮----
fr = fr[:, None]
⋮----
def resample_linear(x: np.ndarray, sr_in: int, sr_out: int = SR) -> np.ndarray
⋮----
new_len = int(round(len(x) * sr_out / sr_in))
old = np.linspace(0.0, 1.0, len(x), endpoint=False)
new = np.linspace(0.0, 1.0, new_len, endpoint=False)
⋮----
def ensure_stereo(x: np.ndarray, pan: float = 0.0) -> np.ndarray
⋮----
ang = (pan + 1.0) * math.pi / 4.0
⋮----
def mono(x: np.ndarray) -> np.ndarray
⋮----
def take(x: np.ndarray, seconds: float, start: float = 0.0) -> np.ndarray
⋮----
s = int(round(start * SR))
e = min(len(x), s + int(round(seconds * SR)))
⋮----
out = x[s:e]
target = int(round(seconds * SR))
⋮----
out = np.pad(out, (0, target - len(out)))
⋮----
def delay_copy(x: np.ndarray, delay_s: float, gain_db: float, repeats: int = 2) -> np.ndarray
⋮----
d = int(round(delay_s * SR))
g = db_to_gain(gain_db)
⋮----
x = x * g
⋮----
def add_at(out: np.ndarray, sig: np.ndarray, start_s: float, gain_db: float = 0.0, pan: float = 0.0, wrap: bool = False) -> np.ndarray
⋮----
n = len(out)
st = ensure_stereo(sig, pan) if out.ndim == 2 else sig
s = int(round(start_s * SR))
⋮----
idx = (np.arange(len(st)) + s) % n
⋮----
e = min(n, s + len(st))
⋮----
def convolve_fft(a: np.ndarray, b: np.ndarray) -> np.ndarray
⋮----
n = len(a) + len(b) - 1
nfft = 1 << int(math.ceil(math.log2(n)))
⋮----
def cyclic_convolve(a: np.ndarray, b: np.ndarray) -> np.ndarray
⋮----
n = len(a)
bb = np.zeros(n, dtype=np.float32)
m = min(n, len(b))
⋮----
def make_ir(seconds: float, decay: float, seed: int, brightness: float = 6500.0) -> np.ndarray
⋮----
rng = np.random.default_rng(seed)
n = max(8, int(round(seconds * SR)))
ir = rng.standard_normal(n).astype(np.float32)
⋮----
# soften direct high end
ir = spectral_gain(ir, lp=brightness, hp=120.0, lp_order=2.0, hp_order=2.0)
# short pre-delay smear
pre = int(0.008 * SR)
⋮----
def reverb_mono(x: np.ndarray, seconds: float, decay: float, wet_db: float, seed: int, pre_pad: float = 0.0) -> np.ndarray
⋮----
ir = make_ir(seconds, decay, seed)
wet = convolve_fft(x, ir)[:n]
⋮----
scale = rms(x) / (rms(wet) + 1e-9) * db_to_gain(wet_db)
⋮----
def reverb_stereo(x: np.ndarray, seconds: float, decay: float, wet_db: float, seed: int, cyclic: bool = False) -> np.ndarray
⋮----
st = ensure_stereo(x)
ir_l = make_ir(seconds, decay, seed)
ir_r = make_ir(seconds, decay, seed + 7)
⋮----
wl = cyclic_convolve(st[:, 0], ir_l)
wr = cyclic_convolve(st[:, 1], ir_r)
⋮----
wl = convolve_fft(st[:, 0], ir_l)[:n]
wr = convolve_fft(st[:, 1], ir_r)[:n]
wet = np.stack([wl, wr], axis=1)
scale = rms(st) / (rms(wet) + 1e-9) * db_to_gain(wet_db)
⋮----
# Oscillators / percussion
⋮----
def sweep_freq(f0: float, f1: float, n: int, curve: str = "exp") -> np.ndarray
⋮----
t = np.linspace(0.0, 1.0, n, dtype=np.float32)
⋮----
def osc(freq: np.ndarray | float, n: int, kind: str = "sine", phase0: float = 0.0) -> np.ndarray
⋮----
ph = 2.0 * math.pi * freq * t + phase0
⋮----
ph = 2.0 * math.pi * np.cumsum(freq.astype(np.float64)) / SR + phase0
ph = ph.astype(np.float32)
⋮----
out = np.zeros(n, dtype=np.float32)
⋮----
max_f = float(np.max(freq)) if not np.isscalar(freq) else float(freq)
kmax = int(max(1, min(20, 0.45 * SR / max(max_f, 1.0))))
⋮----
def sub_impulse(seconds: float, f_start: float, f_end: float, tau: float, attack: float = 0.0012) -> np.ndarray
⋮----
n = int(round(seconds * SR))
f = sweep_freq(f_start, f_end, n, "exp")
⋮----
def kick_hit(f_hi: float = 155.0, f_lo: float = 47.0, tau: float = 0.16, seconds: float = 0.42, click: float = 0.35) -> np.ndarray
⋮----
f = f_lo + (f_hi - f_lo) * np.exp(-t / 0.032)
body = osc(f, n, "sine") * exp_env(n, tau, 0.001)
body = saturate(body * 1.35, 1.2)
rng = np.random.default_rng(SEED + 9001)
clk = rng.standard_normal(n).astype(np.float32)
clk = spectral_gain(clk, lp=5500.0, hp=1200.0, lp_order=2.0, hp_order=2.0)
⋮----
def hat_hit(seconds: float = 0.055, bright: float = 7800.0, tau: float = 0.035, seed: int = 0) -> np.ndarray
⋮----
rng = np.random.default_rng(SEED + seed)
x = rng.standard_normal(n).astype(np.float32)
x = spectral_gain(x, lp=13000.0, hp=bright, lp_order=2.0, hp_order=4.0, pad=True)
⋮----
# subtle metallic ring
⋮----
# Mastering / loudness
⋮----
def oversample4_mono(x: np.ndarray) -> np.ndarray
⋮----
spec = np.fft.rfft(x.astype(np.float64))
pad = np.zeros(n * 2 + 1, dtype=np.complex128)
# Band-limited 4x interpolation: keep the same physical frequency grid.
⋮----
def true_peak_db(x: np.ndarray) -> float
⋮----
pk = 1e-12
⋮----
up = oversample4_mono(x[:, c])
pk = max(pk, peak(up))
⋮----
def k_weight(x: np.ndarray) -> np.ndarray
⋮----
xx = x[:, None] if x.ndim == 1 else x
n = len(xx)
⋮----
b1 = (1.53512485958697, -2.69169618940638, 1.19839281085285)
a1 = (1.0, -1.69065929318241, 0.73248077421585)
b2 = (1.0, -2.0, 1.0)
a2 = (1.0, -1.99004745483398, 0.99007225036621)
h1 = (b1[0] + b1[1] * z + b1[2] * z * z) / (a1[0] + a1[1] * z + a1[2] * z * z)
h2 = (b2[0] + b2[1] * z + b2[2] * z * z) / (a2[0] + a2[1] * z + a2[2] * z * z)
h = (h1 * h2)[:, None]
y = np.fft.irfft(np.fft.rfft(xx, axis=0) * h, n=n, axis=0)
⋮----
def integrated_lufs(x: np.ndarray) -> float
⋮----
y = k_weight(x)
n = len(y)
block = int(0.4 * SR)
step = int(0.1 * SR)
⋮----
y = np.pad(y, ((0, block - n), (0, 0)))
n = block
starts = np.arange(0, n - block + 1, step)
ms = np.empty((len(starts), y.shape[1]), dtype=np.float64)
⋮----
seg = y[s : s + block]
⋮----
energy = ms.sum(axis=1)
⋮----
loud = -0.691 + 10.0 * np.log10(np.maximum(energy, 1e-12))
abs_gate = loud > -70.0
⋮----
rel_thresh = -0.691 + 10.0 * math.log10(np.mean(energy[abs_gate])) - 10.0
keep = abs_gate & (loud > rel_thresh)
⋮----
keep = abs_gate
⋮----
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
⋮----
tgt = gr_target[i]
⋮----
g = att * g + (1.0 - att) * tgt
⋮----
g = rel * g + (1.0 - rel) * tgt
⋮----
centers = (np.arange(nb, dtype=np.float64) + 0.5) * block
idx = np.arange(n, dtype=np.float64)
gain_db = -np.interp(idx, centers, env, left=env[0], right=env[-1])
gain = (10.0 ** (gain_db / 20.0)).astype(np.float32)
⋮----
gain = gain[:, None]
out = (st * gain).astype(np.float32)
⋮----
def limit_true_peak(x: np.ndarray, ceiling_db: float = -1.05) -> np.ndarray
⋮----
st = x[:, None] if is_mono else x
⋮----
peakenv = np.zeros(n, dtype=np.float32)
⋮----
up = oversample4_mono(st[:, c])
peakenv = np.maximum(peakenv, np.abs(up).reshape(n, 4).max(axis=1))
⋮----
ceil_lin = db_to_gain(ceiling_db)
req = np.minimum(1.0, ceil_lin / np.maximum(peakenv, 1e-9)).astype(np.float64)
⋮----
block = 240  # 5 ms
nb = (n + block - 1) // block
padded = np.ones(nb * block, dtype=np.float64)
⋮----
bmin = padded.reshape(nb, block).min(axis=1)
bl = bmin.copy()
# lookahead + lookbehind minima so interpolation stays under local requirement
prev = np.concatenate([[1.0], bmin[:-1]])
nxt = np.concatenate([bmin[1:], [1.0]])
bl = np.minimum(bmin, np.minimum(prev, nxt))
⋮----
prev2 = np.concatenate([[1.0, 1.0], bmin[:-2]])
nxt2 = np.concatenate([bmin[2:], [1.0, 1.0]])
bl = np.minimum(bl, np.minimum(prev2, nxt2))
# release smoothing (~110 ms)
rel = math.exp(-block / SR / 0.110)
g = 1.0
⋮----
tgt = bl[i]
⋮----
g = tgt
⋮----
gain = np.interp(idx, centers, bl, left=bl[0], right=bl[-1]).astype(np.float32)
out = st * gain[:, None]
tp = true_peak_db(out)
⋮----
out = out * db_to_gain(ceiling_db - tp)
out = out.astype(np.float32)
⋮----
def master_stereo(x: np.ndarray, target_lufs: float = MUSIC_LUFS, tp_db: float = MUSIC_TP_DB) -> np.ndarray
⋮----
y = np.array(x, dtype=np.float32, copy=True)
y = apply_biquad(y, "hp", 28.0, 0.0, 0.7071)
y = apply_biquad(y, "lowshelf", 70.0, 2.0, 0.7071)
y = apply_biquad(y, "peak", 300.0, -1.5, 0.9)
y = apply_biquad(y, "highshelf", 8000.0, 1.0, 0.7071)
y = compress_bus(y, -14.0, 2.5, 0.020, 0.180, 4.0)
⋮----
cur = integrated_lufs(y)
y = (y * db_to_gain(target_lufs - cur)).astype(np.float32)
tp = true_peak_db(y)
⋮----
y = limit_true_peak(y, tp_db)
⋮----
def finish_cue(name: str, x: np.ndarray, peak_db: float = CUE_PEAK_DB, fade_in: float = 0.001, fade_out: float = 0.01) -> None
⋮----
y = x.astype(np.float32)
⋮----
y = fade(y, fade_in, fade_out)
# Keep one-shots band-limited for mobile speakers and to control intersample peaks.
y = spectral_gain(y, lp=15000.0, lp_order=4.0, pad=True)
# Normalize on sample peak to -1.0 dBFS, then tame intersample overshoot so
# the true peak also stays at or below -1.0 dBTP without digital clipping.
y = (y * (db_to_gain(-1.0) / peak(y))).astype(np.float32)
⋮----
y = limit_true_peak(y, -1.0)
⋮----
y = (y * db_to_gain(peak_db - tp)).astype(np.float32)
y = np.clip(y, -0.999, 0.999).astype(np.float32)
⋮----
def finish_ambience(name: str, x: np.ndarray) -> None
⋮----
# smooth circular boundary with a short crossfade of the periodic signal
y = st.astype(np.float32)
# remove any DC
y = y - y.mean(axis=0, keepdims=True)
y = normalize_rms(y, -28.0)
⋮----
y = limit_true_peak(y, -1.5)
⋮----
# Weapons
⋮----
def build_weapons() -> None
⋮----
# vanguard 0.24 s
n = int(0.24 * SR)
tr = pitch_shift(load_src("impact-sounds", "impactPlate_heavy_000.wav"), 6)
tr = spectral_gain(take(tr, 0.10), hp=2000.0, pad=True)
tr = fade(tr, 0.0005, 0.02) * db_to_gain(-2.0)
body = sub_impulse(0.20, 165, 70, 0.045) * db_to_gain(0.0)
rng = np.random.default_rng(SEED + 11)
clack = rng.standard_normal(n).astype(np.float32)
clack = spectral_gain(clack, lp=6000.0, hp=900.0, lp_order=2.0, hp_order=2.0)
⋮----
clack = delay_copy(clack, 0.028, -12.0, repeats=1)
out = add_at(np.zeros(n, dtype=np.float32), tr, 0.0, 0.0)
out = add_at(out, take(body, 0.24), 0.0, -1.5)
out = add_at(out, clack, 0.0, -3.0)
⋮----
# scatter 0.40 s
n = int(0.40 * SR)
⋮----
smp = pitch_shift(load_src("impact-sounds", "impactMetal_heavy_000.wav"), -2.0 - i * 0.2)
smp = spectral_gain(take(smp, 0.18), hp=220.0, lp=7500.0, pad=True)
out = add_at(out, smp, off, g - 2.0)
sub = sub_impulse(0.34, 120, 45, 0.09) + 0.6 * pitch_shift(sub_impulse(0.34, 118, 43, 0.11), 0)
sub = sub * db_to_gain(-0.5)
out = add_at(out, sub, 0.0, -1.5)
rng = np.random.default_rng(SEED + 12)
breath = synth_noise(n, "brown", rng=rng)
breath = spectral_gain(breath, lp=900.0, hp=300.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
out = add_at(out, breath, 0.0, -5.0)
⋮----
# rail 0.46 s
n = int(0.46 * SR)
⋮----
rng = np.random.default_rng(SEED + 13)
crack = rng.standard_normal(n).astype(np.float32)
crack = spectral_gain(crack, hp=3000.0, lp_order=2.0, pad=True)
⋮----
sub = sub_impulse(0.44, 90, 38, 0.11, 0.002)
out = add_at(out, sub, 0.0, 0.0)
f = sweep_freq(2800.0, 700.0, int(0.30 * SR), "exp")
wh = osc(f, int(0.30 * SR), "saw") * exp_env(int(0.30 * SR), 0.085, 0.002)
wh = spectral_gain(wh, lp=5200.0, hp=900.0, lp_order=2.0, hp_order=2.0, pad=True)
wh = delay_copy(wh, 0.060, -9.0, repeats=2)
out = add_at(out, wh, 0.015, -7.0)
⋮----
# inferno 0.34 s
n = int(0.34 * SR)
⋮----
rng = np.random.default_rng(SEED + 14)
whoosh = synth_noise(n, "brown", rng=rng)
whoosh = spectral_gain(whoosh, lp=1400.0, hp=120.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
env = np.minimum(1.0, t / 0.012) * np.exp(-t / 0.13)
⋮----
out = add_at(out, sub_impulse(0.33, 70, 34, 0.10), 0.0, -3.5)
# embers: random filtered bursts 1-3 kHz
⋮----
s = float(rng.uniform(0.005, 0.26))
ln = int(rng.uniform(0.004, 0.018) * SR)
burst = rng.standard_normal(ln).astype(np.float32)
burst = spectral_gain(burst, lp=3200.0, hp=1000.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
out = add_at(out, burst, s, -4.0)
breath = synth_noise(n, "pink", seed_offset=114)
breath = spectral_gain(breath, lp=2000.0, hp=400.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
# cryo 0.28 s
n = int(0.28 * SR)
⋮----
shard = pitch_shift(load_src("digital-audio", "highDown.wav"), 7)
shard = spectral_gain(take(shard, 0.16), hp=1200.0, pad=True)
out = add_at(out, fade(shard, 0.0004, 0.03), 0.0, -16.0)
out = add_at(out, sub_impulse(0.27, 140, 60, 0.04), 0.0, 0.0)
⋮----
rng = np.random.default_rng(SEED + 15)
frost = rng.standard_normal(n).astype(np.float32)
frost = spectral_gain(frost, hp=4000.0, lp_order=2.0, pad=True)
⋮----
# arc 0.26 s
n = int(0.26 * SR)
⋮----
zap = pitch_shift(load_src("digital-audio", "zap2.wav"), 2)
zap = spectral_gain(take(zap, 0.15), hp=300.0, lp=9000.0, pad=True)
out = add_at(out, fade(zap, 0.0003, 0.03), 0.0, -9.0)
out = add_at(out, sub_impulse(0.25, 110, 50, 0.06), 0.0, -1.0)
⋮----
buzz = osc(100.0, n, "saw") * (0.55 + 0.45 * np.sin(2 * math.pi * 37.0 * t))
buzz = spectral_gain(buzz, lp=2600.0, hp=90.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
rng = np.random.default_rng(SEED + 16)
⋮----
s = float(rng.uniform(0.0, 0.18))
ln = int(rng.uniform(0.006, 0.022) * SR)
b = rng.standard_normal(ln).astype(np.float32)
b = spectral_gain(b, lp=5200.0, hp=1800.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
out = add_at(out, b, s, -6.0)
⋮----
# Impacts, UI, extra cues
⋮----
def build_impacts() -> None
⋮----
# hit 0.18
n = int(0.18 * SR)
⋮----
smp = pitch_shift(load_src("impact-sounds", "impactPunch_medium_000.wav"), -1.0)
smp = spectral_gain(take(smp, 0.16), hp=90.0, lp=6500.0, pad=True)
out = add_at(out, fade(smp, 0.0005, 0.03), 0.0, -3.0)
out = add_at(out, sub_impulse(0.17, 92, 52, 0.040), 0.0, -1.0)
rng = np.random.default_rng(SEED + 21)
click = rng.standard_normal(n).astype(np.float32)
click = spectral_gain(click, lp=6000.0, hp=1500.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
# critical 0.26
⋮----
smp = pitch_shift(load_src("impact-sounds", "impactMetal_medium_000.wav"), 2.0)
smp = spectral_gain(take(smp, 0.22), hp=150.0, lp=9000.0, pad=True)
out = add_at(out, fade(smp, 0.0005, 0.04), 0.0, -5.0)
out = add_at(out, sub_impulse(0.24, 110, 48, 0.055), 0.0, -2.0)
⋮----
ping = np.sin(2 * math.pi * 2400.0 * t) * np.exp(-t / 0.035) * 0.24
⋮----
rng = np.random.default_rng(SEED + 22)
air = rng.standard_normal(n).astype(np.float32)
air = spectral_gain(air, hp=2200.0, lp=9000.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
# kill 0.38
n = int(0.38 * SR)
⋮----
smp = pitch_shift(load_src("impact-sounds", "impactPunch_heavy_000.wav"), -3.0)
smp = spectral_gain(take(smp, 0.30), hp=70.0, lp=7000.0, pad=True)
out = add_at(out, fade(smp, 0.0006, 0.06), 0.0, -4.0)
out = add_at(out, sub_impulse(0.35, 84, 40, 0.09), 0.0, -2.0)
rng = np.random.default_rng(SEED + 23)
⋮----
whoosh = spectral_gain(whoosh, lp=1800.0, hp=180.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
# boss 0.62
n = int(0.62 * SR)
⋮----
smp = pitch_shift(load_src("impact-sounds", "impactPlate_heavy_000.wav"), -6.0)
smp = spectral_gain(take(smp, 0.55), hp=50.0, lp=6000.0, pad=True)
out = add_at(out, fade(smp, 0.0008, 0.08), 0.0, -6.0)
out = add_at(out, sub_impulse(0.60, 55, 30, 0.16, 0.002), 0.0, -1.5)
rng = np.random.default_rng(SEED + 24)
rumble = rng.standard_normal(n).astype(np.float32)
rumble = spectral_gain(rumble, lp=220.0, hp=30.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
out = out + reverb_mono(out, 0.5, 0.5, -10.0, SEED + 240)
⋮----
# armor heavy 0.34: metal transient + low body + short tail
⋮----
armor = pitch_shift(load_src("impact-sounds", "impactMetal_heavy_000.wav"), -2.0)
armor = spectral_gain(take(armor, 0.30), hp=70.0, lp=7000.0, pad=True)
out = add_at(out, fade(armor, 0.0006, 0.05), 0.0, -5.0)
out = add_at(out, sub_impulse(0.30, 88, 44, 0.08), 0.0, -3.0)
rng = np.random.default_rng(SEED + 25)
grit = rng.standard_normal(n).astype(np.float32)
grit = spectral_gain(grit, hp=1600.0, lp=8500.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
# extra: boss_slam 0.70
n = int(0.70 * SR)
⋮----
smp = pitch_shift(load_src("impact-sounds", "impactPlate_heavy_000.wav"), -8.0)
smp = spectral_gain(take(smp, 0.62), hp=45.0, lp=5200.0, pad=True)
out = add_at(out, fade(smp, 0.0008, 0.09), 0.0, -5.0)
out = add_at(out, sub_impulse(0.68, 70, 30, 0.18, 0.002), 0.0, -1.0)
⋮----
debris = rng.standard_normal(n).astype(np.float32)
debris = spectral_gain(debris, lp=3500.0, hp=400.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
out = out + reverb_mono(out, 0.45, 0.45, -11.0, SEED + 250)
⋮----
# extra: enemy_charge 0.45
n = int(0.45 * SR)
f = sweep_freq(72.0, 118.0, n, "exp")
growl = osc(f, n, "saw") * (0.65 + 0.35 * np.sin(2 * math.pi * 21.0 * np.arange(n) / SR))
growl = spectral_gain(growl, lp=900.0, hp=55.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
scrape = pitch_shift(load_src("rpg-audio", "creak1.wav"), -4.0)
scrape = spectral_gain(take(scrape, 0.38), hp=250.0, lp=4200.0, pad=True)
rng = np.random.default_rng(SEED + 26)
hiss = synth_noise(n, "pink", rng=rng)
hiss = spectral_gain(hiss, hp=700.0, lp=3800.0, lp_order=2.0, hp_order=2.0, pad=True) * exp_env(n, 0.16, 0.04) * 0.30
out = growl + hiss
out = add_at(out, fade(scrape, 0.002, 0.05), 0.02, -7.0)
⋮----
# extra: ui_hit_player 0.30
n = int(0.30 * SR)
⋮----
smp = pitch_shift(load_src("impact-sounds", "impactPunch_medium_000.wav"), -3.0)
smp = spectral_gain(take(smp, 0.27), hp=70.0, lp=5000.0, pad=True)
out = add_at(out, fade(smp, 0.0006, 0.05), 0.0, -4.0)
out = add_at(out, sub_impulse(0.28, 96, 48, 0.065), 0.0, -1.0)
rng = np.random.default_rng(SEED + 27)
cloth = synth_noise(n, "pink", rng=rng)
cloth = spectral_gain(cloth, hp=400.0, lp=2800.0, lp_order=2.0, hp_order=2.0, pad=True) * exp_env(n, 0.045, 0.003) * 0.25
⋮----
# bonus cues (34-file production pack)
# ui_xp_collect 0.28
⋮----
note = spectral_gain(take(load_note("arp", 86), 0.25), hp=800.0, pad=True)
out = add_at(out, fade(note, 0.001, 0.05), 0.0, -6.0)
clk = pitch_shift(load_src("ui-audio", "click1.wav"), 3.0)
out = add_at(out, fade(take(clk, 0.08), 0.0005, 0.02), 0.0, -14.0)
⋮----
# enemy_growl 0.55
n = int(0.55 * SR)
f = sweep_freq(110.0, 62.0, n, "exp")
growl = osc(f, n, "saw") * (0.6 + 0.4 * np.sin(2 * math.pi * 17.0 * np.arange(n) / SR))
growl = spectral_gain(growl, lp=1100.0, hp=45.0, lp_order=2.0, hp_order=2.0, pad=True) * exp_env(n, 0.24, 0.04)
rng = np.random.default_rng(SEED + 28)
throat = synth_noise(n, "pink", rng=rng)
throat = spectral_gain(throat, hp=300.0, lp=2600.0, lp_order=2.0, hp_order=2.0, pad=True) * exp_env(n, 0.20, 0.05) * 0.38
⋮----
# boss_roar 1.40
n = int(1.40 * SR)
f = sweep_freq(88.0, 38.0, n, "exp")
roar = osc(f, n, "saw") + 0.5 * osc(f * 1.5, n, "saw")
roar = spectral_gain(roar, lp=900.0, hp=30.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
scream = pitch_shift(load_src("sci-fi-sounds", "forceField_000.wav"), -7.0)
scream = spectral_gain(take(scream, 1.1), hp=180.0, lp=4800.0, pad=True)
rng = np.random.default_rng(SEED + 29)
grit = synth_noise(n, "brown", rng=rng)
grit = spectral_gain(grit, lp=1200.0, hp=90.0, lp_order=2.0, hp_order=2.0, pad=True) * exp_env(n, 0.35, 0.02) * 0.55
out = roar.astype(np.float32) * 0.55 + grit
out = add_at(out, fade(scream, 0.004, 0.15), 0.05, -8.0)
out = add_at(out, sub_impulse(1.2, 60, 28, 0.35, 0.004), 0.0, -2.0)
out = out + reverb_mono(out, 1.0, 1.0, -10.0, SEED + 290)
⋮----
# ui_sector_clear 0.80
n = int(0.80 * SR)
⋮----
nt = spectral_gain(take(load_note("arp", midi), 0.42), hp=450.0, pad=True)
out = add_at(out, fade(nt, 0.002, 0.08), off, -8.0 - i * 0.5)
rng = np.random.default_rng(SEED + 30)
sh = rng.standard_normal(n).astype(np.float32)
sh = spectral_gain(sh, hp=5000.0, lp_order=2.0, pad=True) * exp_env(n, 0.22, 0.02) * 0.18
⋮----
def build_ui() -> None
⋮----
# level_up 0.90
n = int(0.90 * SR)
⋮----
nt = spectral_gain(take(load_note("arp", midi), 0.48), hp=320.0, lp=9500.0, pad=True)
out = add_at(out, fade(nt, 0.001, 0.10), i * 0.095, -5.0 - i * 0.5)
⋮----
shimmer = (np.sin(2 * math.pi * 3520.0 * t) * 0.6 + np.sin(2 * math.pi * 5280.0 * t + 0.4) * 0.25) * np.exp(-t / 0.24) * 0.035
rng = np.random.default_rng(SEED + 31)
⋮----
air = spectral_gain(air, hp=6000.0, lp_order=2.0, pad=True) * exp_env(n, 0.28, 0.03) * 0.14
⋮----
# upgrade_confirm 0.45
⋮----
clunk = pitch_shift(load_src("rpg-audio", "metalClick.wav"), -2.0)
clunk = spectral_gain(take(clunk, 0.22), hp=120.0, lp=7500.0, pad=True)
out = add_at(out, fade(clunk, 0.0004, 0.04), 0.0, -7.0)
⋮----
nt = spectral_gain(take(load_note("arp", midi), 0.36), hp=260.0, lp=9000.0, pad=True)
out = add_at(out, fade(nt, 0.001, 0.10), i * 0.055, -7.0 - i * 0.8)
out = add_at(out, sub_impulse(0.4, 180, 90, 0.05), 0.0, -9.0)
⋮----
# pause_toggle 0.16
n = int(0.16 * SR)
⋮----
sw = pitch_shift(load_src("interface-sounds", "toggle_001.wav"), 1.0)
sw = spectral_gain(take(sw, 0.13), hp=150.0, lp=8500.0, pad=True)
out = add_at(out, fade(sw, 0.0004, 0.03), 0.0, -8.0)
out = add_at(out, sub_impulse(0.14, 240, 110, 0.035), 0.0, -9.0)
⋮----
# game_over 1.90
n = int(1.90 * SR)
⋮----
imp = pitch_shift(load_src("impact-sounds", "impactSoft_heavy_000.wav"), -6.0)
imp = spectral_gain(take(imp, 1.1), hp=45.0, lp=3800.0, pad=True)
out = add_at(out, fade(imp, 0.001, 0.20), 0.0, -5.0)
f = sweep_freq(230.0, 42.0, int(1.6 * SR), "exp")
fall = osc(f, int(1.6 * SR), "saw") + 0.4 * osc(f * 0.5, int(1.6 * SR), "sine")
fall = spectral_gain(fall, lp=850.0, hp=35.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
out = add_at(out, fall.astype(np.float32), 0.03, -9.0)
out = add_at(out, sub_impulse(1.7, 62, 28, 0.65, 0.004), 0.0, -1.0)
rng = np.random.default_rng(SEED + 32)
⋮----
rumble = spectral_gain(rumble, lp=320.0, hp=35.0, lp_order=2.0, hp_order=2.0, pad=True) * exp_env(n, 0.55, 0.04) * 0.26
⋮----
out = out + reverb_mono(out, 0.9, 0.9, -14.0, SEED + 320)
⋮----
# ui_bounty_claimed 0.70: rising confirmation with metallic ping
⋮----
nt = spectral_gain(take(load_note("arp", midi), 0.45), hp=300.0, pad=True)
out = add_at(out, fade(nt, 0.001, 0.12), i * 0.09, -6.0 - i * 0.5)
click = pitch_shift(load_src("rpg-audio", "metalClick.wav"), 3.0)
click = spectral_gain(take(click, 0.20), hp=250.0, lp=9000.0, pad=True)
out = add_at(out, fade(click, 0.0004, 0.04), 0.0, -9.0)
tail = spectral_gain(take(load_note("arp", 86), 0.45), hp=420.0, lp=10000.0, pad=True)
out = add_at(out, fade(tail, 0.001, 0.14), 0.16, -10.5)
⋮----
# boss_phase_break 0.95: slam + rising warning texture
n = int(0.95 * SR)
⋮----
slam = pitch_shift(load_src("impact-sounds", "impactPlate_heavy_000.wav"), -8.0)
slam = spectral_gain(take(slam, 0.80), hp=45.0, lp=4500.0, pad=True)
out = add_at(out, fade(slam, 0.001, 0.12), 0.0, -4.0)
out = add_at(out, sub_impulse(0.90, 72, 32, 0.20, 0.002), 0.0, -2.0)
f = sweep_freq(85.0, 210.0, int(0.55 * SR), "exp")
rise = osc(f, int(0.55 * SR), "saw")
rise = spectral_gain(rise, hp=80.0, lp=1600.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
out = add_at(out, rise.astype(np.float32), 0.12, -8.0)
out = out + reverb_mono(out, 0.6, 0.6, -11.0, SEED + 330)
⋮----
# dash 0.32
n = int(0.32 * SR)
rng = np.random.default_rng(SEED + 33)
wh = rng.standard_normal(n).astype(np.float32)
wh = spectral_gain(wh, lp=3500.0, hp=250.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
f = sweep_freq(1400.0, 320.0, n, "exp")
tone = osc(f, n, "saw") * exp_env(n, 0.06, 0.004)
tone = spectral_gain(tone, lp=1800.0, hp=150.0, lp_order=2.0, hp_order=2.0, pad=True)
out = wh * 0.8 + tone.astype(np.float32) * 0.22
out = add_at(out, sub_impulse(0.30, 105, 46, 0.07), 0.0, -3.0)
⋮----
# medkit 0.55
⋮----
rng = np.random.default_rng(SEED + 34)
breath = rng.standard_normal(n).astype(np.float32)
breath = spectral_gain(breath, lp=4200.0, hp=450.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
bell = spectral_gain(take(load_note("arp", midi), 0.32), hp=420.0, lp=9000.0, pad=True)
out = add_at(out, fade(bell, 0.001, 0.06), off, -11.0)
click = pitch_shift(load_src("interface-sounds", "confirmation_001.wav"), 2.0)
out = add_at(out, fade(take(click, 0.2), 0.0005, 0.04), 0.0, -17.0)
⋮----
# chain 0.40
⋮----
nt = spectral_gain(take(load_note("arp", midi), 0.24), hp=360.0, lp=10000.0, pad=True)
out = add_at(out, fade(nt, 0.0008, 0.07), i * 0.030, -10.0 - i * 0.8)
met = pitch_shift(load_src("rpg-audio", "metalPot1.wav"), 5.0)
met = spectral_gain(take(met, 0.28), hp=400.0, lp=9000.0, pad=True)
out = add_at(out, fade(met, 0.0005, 0.06), 0.0, -9.0)
⋮----
# hazard_warning 0.90
⋮----
ln = int(0.42 * SR)
tt = np.arange(ln, dtype=np.float32) / SR
beep = osc(fq, ln, "square") * 0.55 + osc(fq * 1.5, ln, "saw") * 0.35 + osc(fq * 2.0, ln, "sine") * 0.20
env = np.minimum(1.0, tt / 0.008) * np.exp(-tt / 0.18)
beep = spectral_gain((beep * env).astype(np.float32), lp=3800.0, hp=220.0, lp_order=2.0, hp_order=2.0, pad=True)
out = add_at(out, beep, start, -11.0)
echo = delay_copy(beep, 0.12, -9.0, repeats=2)
out = add_at(out, echo, start, -16.0)
clk = pitch_shift(load_src("interface-sounds", "click_001.wav"), -1.0)
out = add_at(out, fade(take(clk, 0.1), 0.0004, 0.03), 0.0, -18.0)
⋮----
# hazard_blast 0.65
n = int(0.65 * SR)
⋮----
rumble = (np.sin(2 * math.pi * 45.0 * t) + 0.6 * np.sin(2 * math.pi * 90.0 * t + 0.3)) * exp_env(n, 0.22, 0.004)
⋮----
ex = pitch_shift(load_src("sci-fi-sounds", "explosionCrunch_000.wav"), -2.0)
ex = spectral_gain(take(ex, 0.55), hp=60.0, lp=5200.0, pad=True)
out = add_at(out, fade(ex, 0.001, 0.10), 0.0, -6.0)
out = add_at(out, sub_impulse(0.6, 80, 32, 0.16, 0.002), 0.0, -2.0)
rng = np.random.default_rng(SEED + 35)
crackle = rng.standard_normal(n).astype(np.float32)
crackle = spectral_gain(crackle, lp=4800.0, hp=900.0, lp_order=2.0, hp_order=2.0, pad=True) * exp_env(n, 0.15, 0.004) * 0.3
⋮----
# surge 1.20
n = int(1.20 * SR)
⋮----
f = sweep_freq(140.0, 280.0, n, "exp")
horn = osc(f, n, "saw") + 0.5 * osc(f * 0.5, n, "square") + 0.25 * osc(f * 1.5, n, "saw")
horn = spectral_gain(horn, lp=1500.0, hp=55.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
env = np.minimum(1.0, t / 0.12) * np.minimum(1.0, (1.20 - t) / 0.35)
⋮----
growl = osc(f * 0.5, n, "saw") * (0.6 + 0.4 * np.sin(2 * math.pi * 5.5 * t))
growl = spectral_gain(growl, lp=520.0, hp=35.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
rng = np.random.default_rng(SEED + 36)
riser = rng.standard_normal(n).astype(np.float32)
riser = spectral_gain(riser, hp=600.0, lp=6000.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
out = add_at(out, sub_impulse(1.1, 75, 36, 0.4, 0.01), 0.0, -3.0)
⋮----
# Music (96 BPM, D Phrygian, 40.000 s, two synchronized layers)
⋮----
CHORDS = [
⋮----
# (pad notes, arp notes, bass root, brass notes)
([50, 53, 57], [62, 65, 69, 74, 77, 81], 38, [50, 53, 57]),      # Dm: D F A
([46, 50, 53], [58, 62, 65, 70, 74, 77], 34, [46, 50, 53]),      # Bb: Bb D F
([55, 58, 62], [55, 58, 62, 67, 70, 74], 43, [55, 58, 62]),      # Gm: G Bb D
([45, 49, 52], [57, 61, 64, 69, 73, 76], 33, [45, 49, 52]),      # A: A C# E
⋮----
def _new_music_buf() -> np.ndarray
⋮----
def _rms_norm_stem(stem: np.ndarray, target_peak_db: float) -> np.ndarray
⋮----
"""Normalize a stem by peak level so sparse transients cannot blow up the bus."""
pk = peak(stem)
⋮----
def _make_kick_music() -> np.ndarray
⋮----
def _make_snare_clank() -> np.ndarray
⋮----
smp = pitch_shift(load_src("impact-sounds", "impactMetal_heavy_000.wav"), -3.0)
smp = spectral_gain(take(smp, 0.32), hp=160.0, lp=6800.0, pad=True)
rng = np.random.default_rng(SEED + 300)
noise = rng.standard_normal(n).astype(np.float32)
noise = spectral_gain(noise, hp=900.0, lp=5200.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
body = np.sin(2 * math.pi * 170.0 * t) * exp_env(n, 0.035, 0.001) * 0.25
out = smp * 0.8 + noise + body.astype(np.float32)
⋮----
def _build_run_layer() -> np.ndarray
⋮----
kick_smp = _make_kick_music()
snare_smp = _make_snare_clank()
hat_smp = normalize_peak(hat_hit(0.06, 7600.0, 0.030, 301), -9.0)
hat_open = normalize_peak(hat_hit(0.14, 6800.0, 0.095, 302), -10.0)
⋮----
kick_stem = _new_music_buf()
⋮----
t0 = bar * BAR + beat * BEAT
g = 0.0 if beat == 0 else -1.6
⋮----
snare_stem = _new_music_buf()
⋮----
g = -1.0 if bar in (8, 9) else 0.0
⋮----
# fill at end of bar 16
⋮----
hat_stem = _new_music_buf()
⋮----
t0 = bar * BAR + step * BEAT / 4
⋮----
g = -5.0 if step % 4 == 2 else -8.0
⋮----
# Bass: soundfont Synth Bass 1, 8th-note groove, lowpass, sidechain
bass_stem = _new_music_buf()
pattern = [0, 0, 12, 0, 0, 7, 0, 12]
⋮----
root = CHORDS[bar % 4][2]
cutoff = 220.0 + 55.0 * ((bar % 4))
⋮----
midi = int(np.clip(root + semi, 33, 57))
note = load_note("bass", midi)
note = take(note, 0.31)
note = fade(note, 0.002, 0.06)
note = spectral_gain(note, lp=cutoff * 1.6, hp=32.0, lp_order=2.0, hp_order=2.0, pad=True)
t0 = bar * BAR + i * BEAT / 2
vel = -6.0 if i in (0, 4) else -8.5
⋮----
# sidechain kick (-3 dB)
side = np.ones(N_MUSIC, dtype=np.float32)
tt = np.arange(int(0.22 * SR), dtype=np.float32) / SR
duck = 1.0 - 0.70 * np.exp(-tt / 0.075)
⋮----
s = int(round((bar * BAR + beat * BEAT) * SR)) % N_MUSIC
idx = (s + np.arange(len(duck))) % N_MUSIC
⋮----
# Pad: Warm Pad chords, detuned +/-7 cents, stereo spread, bars 5-16 prominent
pad_dry = _new_music_buf()
⋮----
notes = CHORDS[bar % 4][0]
bar_gain = -8.0 if bar < 4 else (-4.0 if bar < 8 else 0.0)
⋮----
base = load_note("pad", midi)
⋮----
nt = pitch_shift(base, det)
nt = take(nt, BAR + 0.35)
nt = fade(nt, 0.12, 0.30)
⋮----
# Arp: Crystal plucks 16ths on off-beats from bar 5
arp_dry = _new_music_buf()
⋮----
arp_notes = CHORDS[bar % 4][1]
⋮----
midi = arp_notes[(step // 2 + bar) % len(arp_notes)]
nt = load_note("arp", midi)
nt = take(nt, 0.28)
nt = fade(nt, 0.001, 0.08)
nt = spectral_gain(nt, hp=320.0, lp=9500.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
g = -3.0 if step % 4 == 1 else -6.0
⋮----
arp_delay = np.zeros_like(arp_dry)
d = int(round(0.46875 * SR))
⋮----
arp_dry = arp_dry + arp_delay
⋮----
# Lead motif bars 9-12
lead_dry = _new_music_buf()
motif = [74, 77, 75, 74, 69, 72, 70, 69]
⋮----
nt = load_note("lead", midi)
nt = take(nt, 1.10)
nt = fade(nt, 0.015, 0.12)
nt = spectral_gain(nt, hp=220.0, lp=6200.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
lead_echo = np.zeros_like(lead_dry)
de = int(round(3 * BEAT / 4 * SR))
⋮----
lead_dry = lead_dry + lead_echo
⋮----
# Texture bed
rng = np.random.default_rng(SEED + 310)
tex_l = synth_noise(N_MUSIC, "pink", rng=rng)
tex_r = synth_noise(N_MUSIC, "pink", rng=np.random.default_rng(SEED + 311))
tex = np.stack([tex_l, tex_r], axis=1)
tex = np.fft.irfft(np.fft.rfft(tex, axis=0) * (
# circle-safe band filter
freqs = np.fft.rfftfreq(N_MUSIC, 1.0 / SR)
g = 1.0 / np.sqrt(1.0 + (freqs / 2400.0) ** 4) * 1.0 / np.sqrt(1.0 + (180.0 / np.maximum(freqs, 1e-6)) ** 4)
tex = np.fft.irfft(np.fft.rfft(tex, axis=0) * g[:, None], n=N_MUSIC, axis=0).astype(np.float32)
t = np.arange(N_MUSIC, dtype=np.float32) / SR
mod = 0.65 + 0.25 * np.sin(2 * math.pi * t / 10.0) + 0.10 * np.sin(2 * math.pi * t / 2.5 + 0.8)
⋮----
# Risers into bar 13 and loop end (bars 13-16 build)
riser = np.zeros((N_MUSIC, 2), dtype=np.float32)
⋮----
t_end = target_bar * BAR
ln = int(1.6 * SR)
rr = np.random.default_rng(SEED + 320 + target_bar)
nz = rr.standard_normal(ln).astype(np.float32)
nz = spectral_gain(nz, hp=350.0, lp=5200.0, lp_order=2.0, hp_order=2.0, pad=True)
tt = np.linspace(0.0, 1.0, ln, dtype=np.float32)
⋮----
stems = [
mix = _new_music_buf()
⋮----
stem = _rms_norm_stem(stem, target)
⋮----
wet = reverb_stereo(stem, 0.9, 0.9, -16.0, SEED + 330 + len(name), cyclic=True)
stem = stem + wet
⋮----
def _build_pressure_layer() -> np.ndarray
⋮----
kick_smp = normalize_peak(kick_hit(175.0, 44.0, 0.14, 0.40, 0.42), -3.0)
clank_smp = pitch_shift(load_src("sci-fi-sounds", "impactMetal_000.wav"), 3.0)
clank_smp = normalize_peak(fade(spectral_gain(take(clank_smp, 0.22), hp=450.0, lp=8500.0, pad=True), 0.0004, 0.04), -6.0)
hat_smp = normalize_peak(hat_hit(0.045, 8600.0, 0.020, 303), -10.0)
shaker_smp = normalize_peak(hat_hit(0.085, 5600.0, 0.045, 304), -11.0)
⋮----
# industrial off-beat clank
⋮----
# Saturated bass one octave above run
⋮----
root = CHORDS[bar % 4][2] + 12
⋮----
note = take(note, 0.26)
note = fade(note, 0.002, 0.05)
note = spectral_gain(note, lp=620.0, hp=55.0, lp_order=2.0, hp_order=2.0, pad=True)
note = saturate(note * 1.6, 1.5)
⋮----
vel = -4.0 if i in (0, 4) else -7.0
⋮----
lfo = (0.72 + 0.28 * np.sin(2 * math.pi * (1.0 / BEAT * 2) * t)).astype(np.float32)
⋮----
# sidechain
⋮----
tt = np.arange(int(0.20 * SR), dtype=np.float32) / SR
duck = 1.0 - 0.65 * np.exp(-tt / 0.065)
⋮----
# Brass stabs on chord changes and syncopations
brass_stem = _new_music_buf()
⋮----
chord = CHORDS[bar % 4][3]
hits = [(0.0, 0.42, 0.0), (1.5, 0.32, -5.0), (2.5, 0.28, -6.0), (3.5, 0.22, -7.0)]
⋮----
nt = load_note("brass", midi)
nt = take(nt, gate)
nt = fade(nt, 0.006, 0.06)
nt = spectral_gain(nt, hp=95.0, lp=3400.0, lp_order=2.0, hp_order=2.0, pad=True)
t0 = bar * BAR + b_off * BEAT
⋮----
# Distant two-tone alarm every 2 bars (660/880 Hz)
alarm_stem = _new_music_buf()
⋮----
ln = int(0.55 * SR)
⋮----
tone = np.sin(2 * math.pi * fq * tt) + 0.35 * np.sin(2 * math.pi * fq * 2.0 * tt) + 0.15 * np.sin(2 * math.pi * fq * 3.0 * tt)
tone = spectral_gain(tone.astype(np.float32), lp=1700.0, hp=350.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
# Noise risers 1.5 s before bars 5/9/13 and loop end
⋮----
ln = int(1.5 * SR)
rr = np.random.default_rng(SEED + 340 + target_bar)
⋮----
nz = spectral_gain(nz, hp=500.0, lp=6500.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
wet = reverb_stereo(stem, 0.9, 0.9, -16.0, SEED + 360, cyclic=True)
⋮----
def build_music() -> None
⋮----
run = master_stereo(_build_run_layer(), MUSIC_LUFS, MUSIC_TP_DB)
⋮----
pressure = master_stereo(_build_pressure_layer(), MUSIC_LUFS, MUSIC_TP_DB)
⋮----
# report combined headroom at gameplay faders (-18 dB run, -14 dB pressure)
combo = run * db_to_gain(-18.0) + pressure * db_to_gain(-14.0)
⋮----
# Boss stinger + ambience loops
⋮----
def build_boss_stinger() -> None
⋮----
seconds = 2.8
n = int(seconds * SR)
out = np.zeros((n, 2), dtype=np.float32)
⋮----
# sub impact 42 Hz
sub = sub_impulse(seconds, 120, 42, 0.75, 0.003)
⋮----
# low brass D1/A1 via soundfont brass (D2/A2) + saw low octave
⋮----
nt = load_note("bass", midi)
nt = take(nt, 2.1)
nt = fade(nt, 0.01, 0.5)
nt = spectral_gain(nt, hp=30.0, lp=520.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
saw = osc(36.71, n, "saw") + 0.55 * osc(55.0, n, "saw")
saw = spectral_gain(saw, lp=420.0, hp=28.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
# metallic scream CC0 pitched -5
scream = pitch_shift(load_src("impact-sounds", "impactBell_heavy_000.wav"), -5.0)
scream = pitch_shift(scream, 0.0)
scream = spectral_gain(take(scream, 2.4), hp=120.0, lp=5200.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
screen2 = pitch_shift(load_src("sci-fi-sounds", "forceField_000.wav"), -5.0)
screen2 = spectral_gain(take(screen2, 2.3), hp=150.0, lp=4200.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
# riser
rng = np.random.default_rng(SEED + 400)
ln = int(1.2 * SR)
ris = rng.standard_normal(ln).astype(np.float32)
ris = spectral_gain(ris, hp=300.0, lp=5000.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
# 1.4 s reverb
wet = reverb_stereo(out, 1.4, 1.4, -12.0, SEED + 401)
out = out + wet
⋮----
def _ambience_loop(name: str, kind: str, seed: int) -> None
⋮----
seconds = 24.0
⋮----
L = np.zeros(n, dtype=np.float32)
R = np.zeros(n, dtype=np.float32)
⋮----
def add_st(sig: np.ndarray, start: float, gain_db: float, pan: float) -> None
⋮----
st = ensure_stereo(sig, pan)
⋮----
def circ_noise(seed_off: int, color: str, hp: float | None, lp: float | None) -> np.ndarray
⋮----
rng = np.random.default_rng(seed + seed_off)
⋮----
out = np.fft.irfft(spec * g, n=n).astype(np.float32)
⋮----
# stereo decorrelated base noises
base_l = circ_noise(1, "brown" if kind in ("quarantine_yard", "cinder_foundry") else "pink", 30.0, 900.0)
base_r = circ_noise(2, "brown" if kind in ("quarantine_yard", "cinder_foundry") else "pink", 30.0, 900.0)
⋮----
wind = 0.55 + 0.25 * np.sin(2 * math.pi * t / 12.0) + 0.20 * np.sin(2 * math.pi * t / 6.0 + 1.1)
⋮----
# gusts
gust = circ_noise(3, "pink", 180.0, 1500.0)
⋮----
# droplets
rng = np.random.default_rng(seed + 20)
⋮----
ln = int(rng.uniform(0.03, 0.07) * SR)
⋮----
fq = float(rng.uniform(1400.0, 3600.0))
drop = np.sin(2 * math.pi * fq * tt * (1.0 - 0.15 * tt / (ln / SR))) * np.exp(-tt / 0.012)
drop = fade(drop.astype(np.float32), 0.0006, 0.01)
⋮----
# distant gate creak
creak = pitch_shift(load_src("rpg-audio", "creak1.wav"), -5.0)
creak = fade(spectral_gain(take(creak, 1.2), hp=180.0, lp=2400.0, pad=True), 0.05, 0.2)
⋮----
rumble = 0.7 + 0.3 * np.sin(2 * math.pi * t / 6.0)
⋮----
# furnace roar band
roar = circ_noise(3, "brown", 40.0, 220.0)
⋮----
# fire crackles
rng = np.random.default_rng(seed + 30)
⋮----
ln = int(rng.uniform(0.004, 0.02) * SR)
⋮----
b = spectral_gain(b, hp=800.0, lp=3600.0, lp_order=2.0, hp_order=2.0, pad=True) * np.hanning(ln).astype(np.float32)
⋮----
# industrial bell every 8 s
bell = pitch_shift(load_src("impact-sounds", "impactBell_heavy_000.wav"), -6.0)
bell = fade(spectral_gain(take(bell, 2.0), hp=100.0, lp=2600.0, pad=True), 0.01, 0.5)
⋮----
hum = np.sin(2 * math.pi * 50.0 * t) * 0.8 + 0.4 * np.sin(2 * math.pi * 100.0 * t + 0.3) + 0.25 * np.sin(2 * math.pi * 150.0 * t + 0.7)
⋮----
# liquid bubbling
rng = np.random.default_rng(seed + 40)
⋮----
ln = int(rng.uniform(0.05, 0.16) * SR)
⋮----
fq = float(rng.uniform(180.0, 520.0))
f = fq * (1.0 + 0.8 * tt / (ln / SR))
bub = np.sin(2 * math.pi * np.cumsum(f) / SR) * np.sin(math.pi * tt / (ln / SR))
⋮----
# pulse every 1 s
⋮----
ln = int(0.35 * SR)
⋮----
pulse = (np.sin(2 * math.pi * 58.0 * tt) + 0.4 * np.sin(2 * math.pi * 116.0 * tt)) * np.exp(-tt / 0.12)
⋮----
# mechanical electrical chirps
chirp = pitch_shift(load_src("sci-fi-sounds", "forceField_000.wav"), -3.0)
chirp = fade(spectral_gain(take(chirp, 1.1), hp=250.0, lp=2200.0, pad=True), 0.05, 0.3)
⋮----
# rain
rain_l = circ_noise(5, "white", 1800.0, 8500.0)
rain_r = circ_noise(6, "white", 1800.0, 8500.0)
rainmod = 0.75 + 0.25 * np.sin(2 * math.pi * t / 8.0 + 0.2)
⋮----
# underground wave swells
swell = 0.5 + 0.5 * np.sin(2 * math.pi * t / 12.0 - 1.0)
⋮----
# radio static bursts
rng = np.random.default_rng(seed + 50)
⋮----
ln = int(rng.uniform(0.6, 1.2) * SR)
st = rng.standard_normal(ln).astype(np.float32)
st = spectral_gain(st, hp=700.0, lp=3200.0, lp_order=2.0, hp_order=2.0, pad=True)
⋮----
# distant computer noise
comp = pitch_shift(load_src("sci-fi-sounds", "computerNoise_000.wav"), -4.0)
comp = fade(spectral_gain(take(comp, 1.0), hp=150.0, lp=1800.0, pad=True), 0.05, 0.3)
⋮----
y = np.stack([L, R], axis=1)
⋮----
def build_ambience() -> None
⋮----
# Entry point
⋮----
def main() -> None
⋮----
produced = sorted(p.name for p in OUT.glob("*.wav"))
```

## File: audio/render_soundfont_stems.py
```python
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
⋮----
SR = 24_000
ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "art_sources" / "audio" / "soundfont"
⋮----
# name -> (preset 0-based, midi_start, midi_end, hold_s, release_s, peak)
INSTRUMENTS = {
⋮----
"bass": (38, 33, 57, 0.60, 0.55, 0.78),   # Synth Bass 1
"pad": (89, 45, 65, 2.00, 0.90, 0.70),    # Warm Pad
"arp": (98, 55, 86, 0.28, 0.70, 0.72),    # Crystal
"lead": (81, 67, 81, 0.95, 0.60, 0.72),   # Saw Lead
"brass": (62, 45, 64, 0.45, 0.65, 0.72),  # Synth Brass 1
⋮----
def save_mono(path: Path, samples: np.ndarray) -> None
⋮----
peak = float(np.max(np.abs(samples))) + 1e-9
pcm = np.clip(samples / peak * 0.78, -0.999, 0.999)
pcm16 = (pcm * 32767.0).astype("<i2")
⋮----
def render(sf2: Path) -> None
⋮----
synth = tinysoundfont.Synth(gain=0.0, samplerate=SR)
sfid = synth.sfload(str(sf2))
⋮----
hold = np.frombuffer(synth.generate(int(hold_s * SR)), dtype=np.float32).reshape(-1, 2)
⋮----
rel = np.frombuffer(synth.generate(int(release_s * SR)), dtype=np.float32).reshape(-1, 2)
mono = np.concatenate([hold, rel], axis=0).mean(axis=1).astype(np.float32)
# Gentle edge fades so sequenced notes never click.
a = min(len(mono) // 4, int(0.003 * SR))
r = min(len(mono) // 4, int(0.03 * SR))
⋮----
p = float(np.max(np.abs(mono))) + 1e-9
⋮----
parser = argparse.ArgumentParser()
⋮----
args = parser.parse_args()
```

## File: blender/add_rex_rifle.py
```python
#!/usr/bin/env python3
"""Add a deterministic separate sci-fi rifle to Rex.

The rifle is authored around a grip origin, placed explicitly at the evaluated
right-wrist joint in the rest pose, then bone-parented while preserving that
world transform. This avoids Blender bone-parent tail offsets that previously
left the weapon visibly detached from the hand after GLB export/import.
"""
⋮----
def argv()
⋮----
a = sys.argv
a = a[a.index("--") + 1:] if "--" in a else []
p = argparse.ArgumentParser()
⋮----
def mat(name, color, metal=.5, rough=.32, emission=None)
⋮----
m = bpy.data.materials.new(name)
⋮----
bs = m.node_tree.nodes.get("Principled BSDF")
⋮----
e = bs.inputs.get("Emission Color") or bs.inputs.get("Emission")
⋮----
s = bs.inputs.get("Emission Strength")
⋮----
def cube(name, loc, scale, material)
⋮----
o = bpy.context.object
⋮----
def main()
⋮----
a = argv()
⋮----
arms = [o for o in bpy.context.scene.objects if o.type == "ARMATURE"]
⋮----
arm = arms[0]
bone = "R_Wrist" if arm.data.bones.get("R_Wrist") else "RightHand"
⋮----
dark = mat("Rifle_Gunmetal", (0.012, 0.020, 0.030), .88, .22)
navy = mat("Rifle_Navy", (0.020, 0.060, 0.090), .72, .27)
cyan = mat("Rifle_Cyan", (0.01, .36, .54), .35, .18, (0.01, .34, .52))
orange = mat("Rifle_Orange", (.56, .11, .02), .5, .30)
⋮----
# Weapon-local coordinates: +X muzzle, origin = firing-hand grip.
# Slightly exaggerated silhouette is deliberate for 96px readability.
parts = [
⋮----
rifle = bpy.context.object
⋮----
# Move the joined object's origin to the authored grip at world (0,0,0)
# without moving geometry.
⋮----
# Explicit rest-pose world placement. Rex faces -Y in the Blender sprite
# scene; +X points inward from his right hand toward the torso. A diagonal
# forward/inward low-ready vector remains legible from all 8 cameras.
pb = arm.pose.bones[bone]
⋮----
wrist_world = arm.matrix_world @ pb.matrix.translation
direction = Vector((0.42, -0.88, -0.22)).normalized()
rot = direction.to_track_quat("X", "Z").to_matrix().to_4x4()
desired = rot
⋮----
grip_error = (rifle.matrix_world.translation - desired.translation).length
```

## File: blender/animate_v2_character.py
```python
#!/usr/bin/env python3
"""Author dense, loop-clean hero clips on the MPFB2 v2 survivor rig.

Replaces the sparse 3-4 key pose stubs with procedural per-frame clips covering all
13 gameplay bones (Hips, Torso, Head, arms, legs, feet).
Run with:
  blender -b --factory-startup -P tools/blender/animate_v2_character.py -- --hero rook
"""
⋮----
ROOT = Path(__file__).resolve().parents[2]
HEROES = ["rook", "vesper", "anvil", "wraith"]
FPS = 24
GAME_BONES = ["Hips", "Torso", "Head", "UpperArm.L", "UpperArm.R", "LowerArm.L", "LowerArm.R",
⋮----
def sin01(t, phase=0.0, k=1.0)
⋮----
def ease(u)
⋮----
u = max(0.0, min(1.0, u))
⋮----
def pulse(u)
⋮----
def deg3(x=0.0, y=0.0, z=0.0)
⋮----
def gait(t, stride, lift, lean, twist, bob, arm_base, arm_swing, arm_bend, gun=False)
⋮----
"""Shared biped cycle, t in [0,1]. Sign conventions match the legacy clips."""
s = sin01(t)
c = math.cos(math.tau * t)
l_knee = lift * max(0.0, -sin01(t, -0.08))
r_knee = lift * max(0.0, sin01(t, -0.08))
⋮----
# v14: asymmetric two-hand weapon carry — support arm (L) leads higher, trigger arm
# (R) tucks closer, both damped vs the free arm swing, plus heel/toe roll on feet.
arms = {
foot_l = deg3(16.0 * sin01(t, 0.05) + 5.0 * max(0.0, sin01(t, 0.28)), 0.0, 0.0)
foot_r = deg3(-16.0 * sin01(t, 0.05) - 5.0 * max(0.0, -sin01(t, 0.28)), 0.0, 0.0)
⋮----
foot_l = deg3(14.0 * sin01(t, 0.08), 0.0, 0.0)
foot_r = deg3(-14.0 * sin01(t, 0.08), 0.0, 0.0)
result = {
⋮----
def idle(t)
⋮----
br = sin01(t)
br2 = sin01(t, 0.0, 2.0)
sway = sin01(t, 0.18)
⋮----
def idle_gun(t)
⋮----
scan = sin01(t, 0.18)
⋮----
def dash(t)
⋮----
def hit_react(t)
⋮----
p = pulse(t)
⋮----
def death(t)
⋮----
stagger = ease(min(1.0, t / 0.28))
fall = ease(min(1.0, max(0.0, (t - 0.18) / 0.58)))
settle = ease(min(1.0, max(0.0, (t - 0.74) / 0.22)))
hips_x = -14.0 * stagger - 82.0 * fall - 8.0 * settle
torso_x = -20.0 * stagger * (1.0 - fall) - 12.0 * fall
⋮----
def victory(t)
⋮----
raise_ = ease(min(1.0, t / 0.25))
drop = ease(min(1.0, max(0.0, (t - 0.80) / 0.20)))
a = raise_ * (1.0 - 0.25 * drop)
hop = 4.0 * pulse(min(1.0, t / 0.25)) + 1.6 * sin01(t, 0.0, 2.0) * (1.0 - drop)
pump = sin01(t, 0.25)
⋮----
# name: (loop, frame_count, pose_fn)
CLIP_SPECS = {
⋮----
def main() -> None
⋮----
parser = argparse.ArgumentParser()
⋮----
args = parser.parse_args(sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else [])
blend = ROOT / f"art_sources/characters_v2/survivor_{args.hero}.blend"
⋮----
rig = next((o for o in bpy.data.objects if o.type == "ARMATURE"), None)
⋮----
built = []
⋮----
action = bpy.data.actions.new(name)
⋮----
last = frames + 1 if loop else frames
⋮----
t = (frame - 1) / float(frames)
poses = pose_fn(t % 1.0)
⋮----
pb = rig.pose.bones.get(bone_name)
⋮----
track = rig.animation_data.nla_tracks.new()
⋮----
strip = track.strips.new(name, 1, action)
```

## File: blender/build_arena_kit.py
```python
#!/usr/bin/env python3
"""Author modular arena kit GLBs for DEADLINE ZERO."""
⋮----
ROOT = Path(__file__).resolve().parents[2]
OUT_ARENA = ROOT / "godot/assets/generated/arena"
OUT_HOME = ROOT / "godot/assets/generated/home"
⋮----
def export_group(out_dir, asset_id, parts, hooks, budget=12000)
⋮----
groups = {}
⋮----
mat = p.data.materials[0] if p.data.materials else None
⋮----
exported = list(hooks)
⋮----
name = f"{asset_id}_{mat.name.replace('M_', '')}" if mat else f"{asset_id}_Part"
⋮----
uniq = []
⋮----
tris = hs.tri_budget(uniq)
⋮----
def build_floor_plate()
⋮----
steel = hs.material("M_Steel_Arena", (0.16, 0.19, 0.21), 0.68, 0.50)
dark = hs.material("M_Dark", (0.035, 0.045, 0.052), 0.35, 0.80)
rust = hs.material("M_Rust_Heat", (0.26, 0.10, 0.045), 0.32, 0.80)
hazard = hs.material("M_Hazard_Paint", (0.55, 0.24, 0.035), 0.25, 0.62)
signal = hs.material("M_Signal_Arena", (0.04, 0.28, 0.36), 0.20, 0.5, (0.02, 0.20, 0.28), 0.9)
parts = []
⋮----
def build_service_pylon()
⋮----
a = math.pi / 4 + i * math.pi / 2
⋮----
def build_overhead_gantry()
⋮----
x = side * 3.0
⋮----
# truss beam
⋮----
x = -2.80 + i * 0.70
⋮----
# walkway
⋮----
# hoist + lamps
⋮----
def build_cable_trench()
⋮----
concrete = hs.material("M_Concrete_Dark", (0.25, 0.26, 0.27), 0.05, 0.90)
⋮----
yy = -0.26 + i * 0.26
⋮----
# removable grate sections laid over center
⋮----
def build_bulkhead_wall()
⋮----
# armored door frame (decorative, off-center)
⋮----
# pipe run + vent + hazard chevrons
⋮----
def build_diorama_plinth()
⋮----
steel = hs.material("M_Steel_Arena", (0.18, 0.23, 0.27), 0.68, 0.44)
⋮----
signal = hs.material("M_Signal_Arena", (0.04, 0.32, 0.42), 0.20, 0.5, (0.02, 0.24, 0.34), 1.0)
⋮----
a = math.tau * i / 8 + 0.2
⋮----
a = i * math.pi / 2 + 0.2
```

## File: blender/build_art_v3.sh
```bash
#!/usr/bin/env bash
# Deterministic Deadline: Zero art v3 pipeline (Blender headless, no external services).
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
BIN="${BLENDER_BIN:-/opt/blender-4.5.18-linux-x64/blender}"
if [ ! -x "$BIN" ]; then
  echo "BLENDER_NOT_FOUND: set BLENDER_BIN to a Blender 4.5.18 binary" >&2
  exit 2
fi
cd "$ROOT"
python3 tools/textures/generate_gear_textures.py
python3 tools/textures/generate_fx_textures.py
for script in build_v2_armor.py build_v2_headgear.py build_weapons.py build_enemy_armor.py build_enemy_signatures.py build_pickups.py; do
  "$BIN" -b --factory-startup --python-exit-code 1 -P "tools/blender/$script"
done
for hero in rook vesper anvil wraith; do
  "$BIN" -b --factory-startup --python-exit-code 1 -P tools/blender/animate_v2_character.py -- --hero "$hero"
  "$BIN" -b --factory-startup --python-exit-code 1 -P tools/blender/import_character_v2.py -- \
    --source "art_sources/characters_v2/survivor_${hero}.blend" \
    --output "godot/assets/generated/actors/dz_${hero}_v2.glb" --role survivor
done
git checkout -- art_sources/characters_v2
python3 tools/assets/audit_art_v3.py --json build/art-audit/v3.json
echo "ART_V3_PIPELINE_DONE"
```

## File: blender/build_enemy_armor.py
```python
#!/usr/bin/env python3
"""Build Deadline: Zero authored containment-armor overlays for infected enemies.

Run with Blender 4.5:
  blender -b --factory-startup -P tools/blender/build_enemy_armor.py

Two GLBs are produced in enemy rest-pose space, one for the standard zombie rig
and one bulkier kit for the chubby rig (brute/elite/boss). Each rigid piece is
a named mesh node carrying `dz_bone` extras so Godot can attach it to the
Quaternius skeleton through BoneAttachment3D and keep the hard-surface gear
animated with the host.
"""
⋮----
import bpy  # noqa: E402
import dz_hard_surface as hs  # noqa: E402
⋮----
ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "godot/assets/generated/enemies"
SRC_BASIC = ROOT / "godot/assets/third_party/quaternius/zombie_apocalypse/zombie_basic.gltf"
SRC_CHUBBY = ROOT / "godot/assets/third_party/quaternius/zombie_apocalypse/zombie_chubby.gltf"
⋮----
def read_joints(path: Path) -> dict
⋮----
arm = next(o for o in bpy.data.objects if o.type == "ARMATURE")
joints = {}
⋮----
b = arm.data.bones.get(name)
⋮----
h = arm.matrix_world @ b.head_local
t = arm.matrix_world @ b.tail_local
⋮----
def mats()
⋮----
armor = hs.material("M_Enemy_Armor", (0.105, 0.115, 0.125), 0.62, 0.48)
# Straps share the armor material so each rigid piece keeps only two
# draw surfaces (armor + glow) on mobile instead of three.
strap = armor
glow = hs.material("M_Enemy_Glow", (0.45, 0.95, 0.72), 0.0, 0.30,
⋮----
def box(parts, name, size, loc, mat, bevel=0.012, rot=(0.0, 0.0, 0.0))
⋮----
def cyl(parts, name, radius, depth, loc, mat, axis="x", vertices=10, bevel=0.006)
⋮----
rot = {"x": (0.0, math.pi / 2, 0.0), "y": (math.pi / 2, 0.0, 0.0),
⋮----
def bolt(parts, name, loc, mat, r=0.015, depth=0.02, axis="y")
⋮----
def finish(piece_objs, name, bone)
⋮----
obj = hs.join_objects(piece_objs, name)
⋮----
def build_kit(asset_id: str, src: Path, bulk: float)
⋮----
j = read_joints(src)
⋮----
objects = []
⋮----
h = j["Head"][0]
⋮----
# --- head cage / respirator ---
⋮----
t = j["Torso"][0]
⋮----
# --- torso harness + back pack ---
⋮----
# containment back module
⋮----
hip = j["Hips"][0]
hipz = hip[2] + 0.065
⋮----
ua = j["UpperArm.L"][0]
la = j["LowerArm.L"][0]
⋮----
ax = ua[0] * sx
⋮----
lx = la[0] * sx
⋮----
ul = j["UpperLeg.L"][0]
ll = j["LowerLeg.L"][0]
ft = j["Foot.L"][0]
⋮----
x = ul[0] * sx
z = ul[2] - 0.07
⋮----
lx = ll[0] * sx
⋮----
fx = ft[0] * sx
⋮----
tris = hs.tri_budget(objects)
```

## File: blender/build_enemy_signatures.py
```python
#!/usr/bin/env python3
"""Build Deadline: Zero enemy archetype signatures and boss frame/sigils.

Run with Blender 4.5:
  blender -b --factory-startup -P tools/blender/build_enemy_signatures.py

Hook nodes keep the gameplay node names (RunnerBladeL/R, BrutePlateL/R,
BruteEdgeL/R, EliteFinL/R, BossWingL/R, BossHornL/R, BossCore,
SignatureBeacon) and are authored in enemy-local space (Godot axes: x right,
y up, z back).
"""
⋮----
import bpy  # noqa: E402
import bmesh  # noqa: E402
import dz_hard_surface as hs  # noqa: E402
⋮----
OUT = Path(__file__).resolve().parents[2] / "godot/assets/generated/enemies"
⋮----
def B(p)
⋮----
def brot(rot)
⋮----
"""Godot euler degrees -> Blender euler radians."""
⋮----
def gbox(name, size, loc, mat, bevel=0.014, rot=(0, 0, 0))
⋮----
def gcyl(name, r, depth, loc, mat, axis="y", vertices=12, bevel=0.008, r_top=None, rot=(0, 0, 0))
⋮----
axis_rot = {"y": (0.0, 0.0, 0.0), "x": (0.0, 0.0, 90.0),
⋮----
gr = rot
⋮----
gr = (axis_rot[0] + rot[0], axis_rot[1] + rot[1], axis_rot[2] + rot[2])
⋮----
def gbolt(parts, name, loc, mat, r=0.016, depth=0.02, axis="z")
⋮----
def gpipe(name, points, radius, mat, resolution=2)
⋮----
def _finish_mesh(name, verts, faces, loc, mat, bevel, rot)
⋮----
mesh = bpy.data.meshes.new(name + "_Mesh")
⋮----
bm = bmesh.new()
⋮----
obj = bpy.data.objects.new(name, mesh)
⋮----
def gplate(name, pts, thick, loc, mat, bevel=0.008, rot=(0, 0, 0))
⋮----
"""Convex polygon in local Godot X-Y plane, thickness along local Z."""
n = len(pts)
half = thick * 0.5
verts = [(x, half, y) for x, y in pts] + [(x, -half, y) for x, y in pts]
faces = [tuple(range(n)), tuple(range(2 * n - 1, n - 1, -1))]
⋮----
j = (i + 1) % n
⋮----
def gblade(name, pts, thick, loc, mat, bevel=0.008, rot=(0, 0, 0))
⋮----
"""Convex polygon in local Godot X-Z plane, thickness along local Y."""
⋮----
verts = [(x, -z, half) for x, z in pts] + [(x, -z, -half) for x, z in pts]
⋮----
def gring(name, major_r, minor_r, loc, mat, plane="xz", major_seg=12, minor_seg=5, rot=(0, 0, 0))
⋮----
a = math.tau * i / major_seg
⋮----
b = math.tau * j / minor_seg
rr = major_r + minor_r * math.cos(b)
⋮----
p = (math.cos(a) * rr, minor_r * math.sin(b), math.sin(a) * rr)
⋮----
p = (math.cos(a) * rr, math.sin(a) * rr, minor_r * math.sin(b))
⋮----
a = i * minor_seg + j
b = i * minor_seg + (j + 1) % minor_seg
c = ((i + 1) % major_seg) * minor_seg + (j + 1) % minor_seg
d = ((i + 1) % major_seg) * minor_seg + j
⋮----
obj = _finish_mesh(name, verts, faces, loc, mat, 0.0, rot)
⋮----
def globe(name, r, loc, mat, segments=8)
⋮----
prof = [(0.0, 0.0), (r * 0.58, r * 0.16), (r * 0.96, r * 0.52),
⋮----
def finalize_at(objs, name, loc=(0, 0, 0), rot=(0, 0, 0))
⋮----
obj = hs.join_objects(objs, name)
⋮----
def finalize(objs, name)
⋮----
def beacon_node(at, radius, glow, metal, name="SignatureBeacon")
⋮----
parts = [globe(name + "_Glow", radius, (0, 0, 0), glow, segments=8)]
⋮----
def strip_uvs(objects)
⋮----
"""Materials are untextured; drop UV layers so export stays byte-deterministic."""
⋮----
def export_asset(asset_id, file_name, objects, role, lo, hi)
⋮----
tris = hs.tri_budget(objects)
⋮----
def enemy_materials(glow_color=(0.80, 0.30, 0.12), metal_color=(0.095, 0.105, 0.115))
⋮----
metal = hs.material("M_Signature_Metal", metal_color, 0.76, 0.42)
glow = hs.material("M_Signature_Glow", glow_color, 0.0, 0.32,
⋮----
# ---------------------------------------------------------------------------
# 1. Runner blades
⋮----
def build_runner_blades()
⋮----
objects = []
⋮----
# forearm cuff, straps, wrist hub and guard
⋮----
# single-piece curved serrated blade (concave polygon prism)
blade_pts = [
⋮----
# glowing inlaid edge channel and emitter tip on the blade face
edge = [(0.078, 0.140), (0.112, 0.140), (0.204, 0.350), (0.170, 0.350)]
⋮----
# v3 detail: layered finger blades, emitter strips, guard plates, rivets
⋮----
anchor = (sx * 0.43, 0.82, 0.02)
orient = (0, sx * 16, 0)
⋮----
# 2. Brute shoulders
⋮----
def build_brute_shoulders()
⋮----
plate_rot = (-4, 7, -12)
⋮----
m = []
⋮----
# twin short exhaust stacks with heat shields
⋮----
# v3 detail: crown plate, spikes, lower lip, hinge drum, fins
⋮----
joined = finalize_at(m, f"BrutePlate{side}",
⋮----
# separate narrow emissive edge
edge = gbox("BruteEdge", (0.048, 0.048, 0.270), (0, 0, 0), glow, 0.008)
⋮----
# 3. Charger ram
⋮----
def build_charger_ram()
⋮----
anchor = (0.0, 0.95, -0.40)
# main armored front plate
⋮----
# v3 detail: twin side pistons, ram blade, claws, boss and extra bolts
⋮----
# wedge horn with collar
h = []
⋮----
# emissive vent slits
g = []
⋮----
# 4. Harrier wings
⋮----
def build_harrier_wings()
⋮----
# stretched membrane split into two convex panels
inner = [(0.0, 0.05), (0.44, 0.35), (0.51, 0.09), (0.08, -0.07)]
outer = [(0.51, 0.09), (0.44, 0.35), (0.79, 0.25), (0.58, -0.04)]
⋮----
# leading-edge spar, tip spar and ribs
⋮----
# root mount block + bolts
⋮----
# wingtip spike (cone points outward)
⋮----
# sensor pod with ringed lens
⋮----
# v3 detail: trailing membrane, veins, root fairing, lower membrane, bolts
tail_pts = [(0.30, -0.005), (0.44, 0.35), (0.86, 0.16), (0.60, -0.060)]
⋮----
anchor = (sx * 0.52, 1.30, 0.12)
orient = (0, -sx * 16, sx * 10)
⋮----
# 5. Regenerator sacs
⋮----
def build_regenerator_sacs()
⋮----
sac_mat = hs.material("M_Signature_Sac", (0.20, 0.095, 0.075), 0.08, 0.62)
glow = hs.material("M_Signature_Glow", (0.58, 1.0, 0.22), 0.0, 0.30, (0.55, 1.0, 0.18), 2.0)
metal = hs.material("M_Signature_Metal", (0.11, 0.095, 0.085), 0.65, 0.50)
⋮----
def sac(node_name, loc, scale, phase)
⋮----
s = []
⋮----
prof = [(0.0, -0.170), (0.070, -0.150), (0.112, -0.070), (0.120, 0.020),
prof = [(r * scale, z * scale) for r, z in prof]
⋮----
# ribbed band hugging the sac
⋮----
# vertical tendons
⋮----
# inner glow visible through front seam
⋮----
glow_name = node_name.replace("RegenSac", "SacGlow")
⋮----
# cage of tubes, mounting plate and rack
c = []
⋮----
# 6. Elite crown
⋮----
def build_elite_crown()
⋮----
# collar ring with front housing and brow
⋮----
# emissive frontal lens
lens = []
⋮----
def fin(node_name, loc, lean, height, width, thick, with_glow=True)
⋮----
pts = [(-width * 0.55, 0.0), (width * 0.55, 0.0), (width * 0.85, height * 0.78),
⋮----
# 7. Boss frame
⋮----
def build_boss_frame()
⋮----
metal = hs.material("M_Boss_Metal", (0.085, 0.090, 0.105), 0.82, 0.40)
trim = hs.material("M_Boss_Trim", (0.32, 0.105, 0.050), 0.48, 0.56)
glow = hs.material("M_Boss_Glow", (1.0, 0.34, 0.10), 0.0, 0.30, (1.0, 0.32, 0.08), 2.4)
⋮----
# --- asymmetric shoulder yoke ---
y = []
⋮----
# --- ribcage around torso front ---
rc = []
⋮----
w = 0.44 - i * 0.020
⋮----
# --- layered wings ---
⋮----
w = []
⋮----
# wing blades lie in local Y-Z plane (rotated about Y 90 from gplate XY plane)
pr = (0, 90.0, 0)
⋮----
wg = []
⋮----
wing_anchor = (sx * 0.84, 1.22, 0.04)
wing_orient = (0, sx * 20, -sx * 17)
⋮----
# --- curved segmented horns ---
⋮----
hn = []
def hx(x)
⋮----
hng = []
⋮----
horn_anchor = (sx * 0.60, 1.92, 0.05)
horn_orient = (0, 0, -sx * 34)
⋮----
# --- suspended core + cage ---
core = []
⋮----
cage = []
⋮----
core_glow = [gring("CoreHaloGlow", 0.205, 0.016, (0, 1.400, -0.52), glow, plane="xz",
⋮----
# pipes from yoke back to bosses and wings
p = []
⋮----
# --- v3 detail layer: dorsal stacks, rib studs, cabling, collar spikes --------
d = []
⋮----
dg = []
⋮----
# 8-11. Boss sector sigils
⋮----
def sigil_materials(trim_color=(0.32, 0.105, 0.050))
⋮----
trim = hs.material("M_Boss_Trim", trim_color, 0.48, 0.56)
glow = hs.material("M_Boss_Glow", (1.0, 0.40, 0.14), 0.0, 0.30, (1.0, 0.38, 0.12), 2.3)
⋮----
def crown_details(metal, trim, glow, cy, radius, count, height)
⋮----
"""Outer crown ring of segments + spikes + rivets around the sigil Y axis."""
⋮----
a = math.tau * i / count
deg = math.degrees(a) + 90.0
⋮----
def build_sigil_quarantine()
⋮----
# tilted halo rings stacked around a central spindle
⋮----
a = math.tau * k / 2 + i * 0.4
⋮----
def build_sigil_cinder()
⋮----
# crown of six curved prongs around the stack
⋮----
a = math.tau * i / 6.0
⋮----
a = math.tau * i / 4.0 + 0.5
⋮----
a = math.tau * i / 3.0 + 0.3
⋮----
def build_sigil_reactor()
⋮----
# four-post coil cage
⋮----
def build_sigil_drowned()
⋮----
f = []
⋮----
# three swept fins
fin_shapes = [
⋮----
# fin profile in local Y-Z plane: use gplate XY plane rotated about Y 90
⋮----
# two orb pedestals
⋮----
o = []
```

## File: blender/build_hero_kits.py
```python
#!/usr/bin/env python3
"""Build Deadline: Zero hero hard-surface kits (4 GLB).

Run with Blender 4.5:
  blender -b --factory-startup -P tools/blender/build_hero_kits.py

Both material finishes (M_Kit_Metal, M_Kit_Glow) are shared across the four
kits. Geometry is authored in kit space: back mounts sit toward +Z (Godot) so
the GLB can be dropped at the TacticalRig origin in place of the old primitive
kit. Hook nodes: HeroKitRoot (metal mesh) and Glow (emissive mesh).
"""
⋮----
import bpy  # noqa: E402
import bmesh  # noqa: E402
from mathutils import Matrix  # noqa: E402
import dz_hard_surface as hs  # noqa: E402
⋮----
OUT = Path(__file__).resolve().parents[2] / "godot/assets/generated/heroes"
⋮----
def B(p)
⋮----
"""Godot (x right, y up, z back) -> Blender (x, -z, y)."""
⋮----
def gbox(name, size, loc, mat, bevel=0.015, rot=(0, 0, 0))
⋮----
r = [math.radians(v) for v in rot]
⋮----
def gcyl(name, r, depth, loc, mat, axis="y", vertices=12, bevel=0.01, r_top=None)
⋮----
rot_g = {"y": (0.0, 0.0, 0.0), "x": (0.0, 0.0, math.pi / 2),
⋮----
def gbolt(parts, name, loc, mat, r=0.014, depth=0.02, axis="z")
⋮----
def glathe(name, profile, loc, mat, segments=14, bevel=0.008)
⋮----
def gpipe(name, points, radius, mat, resolution=2)
⋮----
def gplate(name, pts, thick, loc, mat, bevel=0.01, rot=(0, 0, 0))
⋮----
"""Extruded convex polygon. pts are local Godot (x, y); thickness along z."""
n = len(pts)
half = thick * 0.5
verts = [(x, half, y) for x, y in pts] + [(x, -half, y) for x, y in pts]
faces = []
⋮----
j = (i + 1) % n
⋮----
mesh = bpy.data.meshes.new(name + "_Mesh")
⋮----
bm = bmesh.new()
⋮----
obj = bpy.data.objects.new(name, mesh)
⋮----
def gblade(name, pts, thick, loc, mat, bevel=0.008, rot=(0, 0, 0))
⋮----
"""Convex polygon in local Godot X-Z plane, thickness along local Y."""
⋮----
verts = [(x, -z, half) for x, z in pts] + [(x, -z, -half) for x, z in pts]
faces = [tuple(range(n)), tuple(range(2 * n - 1, n - 1, -1))]
⋮----
def finalize(parts, name)
⋮----
def kit_materials()
⋮----
metal = hs.material("M_Kit_Metal", (0.20, 0.25, 0.30), 0.72, 0.36)
glow = hs.material("M_Kit_Glow", (0.20, 0.80, 0.95), 0.0, 0.32,
⋮----
def strip_uvs(objects)
⋮----
"""Materials are untextured; drop UV layers so export stays byte-deterministic."""
⋮----
def export_kit(asset_id, file_name, metal_parts, glow_parts)
⋮----
metal_obj = finalize(metal_parts, "HeroKitRoot")
glow_obj = finalize(glow_parts, "Glow")
⋮----
tris = hs.tri_budget([metal_obj, glow_obj])
⋮----
def build_rook()
⋮----
# --- bolted shoulder base + articulated comms mast (three segments) ---
⋮----
# mast side ribs and gusset
⋮----
# --- sensor pod with hooded lens ---
⋮----
# --- telemetry box with cooling fins ---
⋮----
# --- dorsal backplate, straps and cable ---
⋮----
tris = export_kit("dz_hero_kit_rook", "dz_hero_kit_rook.glb", m, g)
⋮----
def build_vesper()
⋮----
# --- asymmetric stabilizer fin (left) with beveled profile, rib, actuator ---
fin_pts = [(-0.130, 1.145), (-0.335, 1.170), (-0.560, 1.545), (-0.470, 1.630), (-0.245, 1.330)]
⋮----
# fin actuator + piston rod
⋮----
# --- yoke, swivel gimbal and spine plate ---
⋮----
# --- side sensor pod with lens ---
⋮----
# --- small reservoir with straps, valve and hose ---
⋮----
# right-side counterweight vent block
⋮----
tris = export_kit("dz_hero_kit_vesper", "dz_hero_kit_vesper.glb", m, g)
⋮----
def build_anvil()
⋮----
# --- steel yoke with handle bar ---
⋮----
# --- twin pressurized tanks: domed lathe bodies, collars, stripes, valves ---
⋮----
tx = sx * 0.235
⋮----
# --- center pressure gauge and manifold ---
⋮----
# --- dorsal harness frame + waist clamp ---
⋮----
tris = export_kit("dz_hero_kit_anvil", "dz_hero_kit_anvil.glb", m, g)
⋮----
def build_wraith()
⋮----
# --- crossed back frame and mounts ---
⋮----
# --- V-shaped plasma blade sheaths, serrated edges, emitters ---
rad = math.radians(30.0)
⋮----
ang = -sx * 30.0
⋮----
axis = (sx * math.sin(rad), math.cos(rad))       # center -> outward tip
perp = (-sx * math.cos(rad), math.sin(rad))      # center -> inner edge
# sheath body
⋮----
# spine rail
⋮----
# blade-base guard
⋮----
# glowing energy channel on the inner face
⋮----
# emitter tip at the outer end of the V
⋮----
# serrated teeth along the inner edge
tooth = [(0.0, -0.030), (-sx * 0.058, 0.0), (0.0, 0.030)]
⋮----
t = -0.170 + i * 0.120
tx = cx + axis[0] * t + perp[0] * 0.030
ty = cy + axis[1] * t + perp[1] * 0.030
⋮----
# blade clamp ring seated on the sheath
⋮----
# --- crossed attachment clamps, core bridge and twisted cable ---
⋮----
tris = export_kit("dz_hero_kit_wraith", "dz_hero_kit_wraith.glb", m, g)
```

## File: blender/build_industrial_kit.py
```python
#!/usr/bin/env python3
"""Build Deadline: Zero's original industrial hard-surface kit.

Run with Blender 5.2 LTS:
  blender -b --factory-startup -P tools/blender/build_industrial_kit.py -- \
    --output build/industrial-kit

Outputs are project-owned source geometry. No third-party mesh or texture data is used.
"""
⋮----
def args()
⋮----
argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
p = argparse.ArgumentParser()
⋮----
def material(name, color, metallic, roughness)
⋮----
mat = bpy.data.materials.get(name) or bpy.data.materials.new(name)
⋮----
# glTF exports its PBR channels from the node graph. Updating viewport
# diffuse_color alone can silently export bright white materials.
⋮----
bsdf = mat.node_tree.nodes.get("Principled BSDF")
⋮----
STEEL = None
DARK = None
HAZARD = None
CYAN = None
RUST = None
⋮----
def apply_bevel(obj, width=0.025, segments=2)
⋮----
mod = obj.modifiers.new("DZ_EdgeBevel", "BEVEL")
⋮----
def box(name, size, location, mat, bevel=0.025)
⋮----
obj = bpy.context.active_object
⋮----
def cylinder(name, radius, depth, location, rotation, mat, vertices=16)
⋮----
def ring_bolts(prefix, radius, z, count, mat, bolt_radius=0.025, bolt_depth=0.018)
⋮----
result = []
⋮----
angle = math.tau * i / count
x = math.cos(angle) * radius
y = math.sin(angle) * radius
⋮----
def clear_scene()
⋮----
def export_asset(path: Path, objects, role: str)
⋮----
def build_cargo_crate(out: Path)
⋮----
objs = []
⋮----
# Recessed front/back plates and corner armor.
⋮----
y = side * 0.49
⋮----
# Hazard identity is geometry, not a baked texture, so it remains sharp after atlas downsizing.
⋮----
def build_service_pillar(out: Path)
⋮----
objs = [
# Four mechanical feet and cap bolts.
⋮----
def build_pipe_rack(out: Path)
⋮----
def build_bulkhead(out: Path)
⋮----
def build_grate(out: Path)
⋮----
x = -1.02 + i * (2.04 / 11.0)
⋮----
def build_utility_cabinet(out: Path)
⋮----
def build_wall_vent(out: Path)
⋮----
z = 0.18 + i * 0.085
⋮----
def build_floor_hatch(out: Path)
⋮----
def build_hazard_bollard(out: Path)
⋮----
def build_junction_box(out: Path)
⋮----
def build_light_bar(out: Path)
⋮----
def main()
⋮----
a = args()
⋮----
STEEL = material("DZ_DarkSteel", (0.035, 0.055, 0.065), 0.72, 0.38)
DARK = material("DZ_Recess", (0.008, 0.014, 0.018), 0.18, 0.84)
HAZARD = material("DZ_HazardOrange", (0.64, 0.105, 0.012), 0.34, 0.48)
CYAN = material("DZ_SystemCyan", (0.015, 0.32, 0.42), 0.28, 0.40)
RUST = material("DZ_PipeRust", (0.22, 0.070, 0.025), 0.62, 0.50)
```

## File: blender/build_landmarks.py
```python
#!/usr/bin/env python3
"""Author production landmark GLBs for DEADLINE ZERO (4 sectors)."""
⋮----
OUT = Path(__file__).resolve().parents[2] / "godot/assets/generated/landmarks"
⋮----
def group_export(asset_id, parts, hooks, mats)
⋮----
groups = {}
⋮----
mat = p.data.materials[0] if p.data.materials else None
⋮----
exported = list(hooks)
⋮----
name = f"{asset_id}_{mat.name.replace('M_', '')}" if mat else f"{asset_id}_Part"
⋮----
# dedupe while preserving order
uniq = []
⋮----
tris = hs.tri_budget(uniq)
⋮----
def build_cinder_furnace()
⋮----
steel = hs.material("M_Steel_Heat", (0.16, 0.13, 0.11), 0.72, 0.42)
rust = hs.material("M_Rust_Heat", (0.28, 0.10, 0.045), 0.35, 0.78)
ember = hs.material("M_Glow_Ember", (0.9, 0.25, 0.03), 0.0, 0.4, (1.0, 0.22, 0.025), 2.2)
paint = hs.material("M_Hazard_Paint", (0.55, 0.22, 0.03), 0.25, 0.62)
parts = []
⋮----
body = hs.lathe("FurnaceBody", [(0.74, 0.56), (0.68, 1.20), (0.64, 2.40), (0.60, 3.30), (0.52, 3.72), (0.46, 3.82)], mat=steel, segments=18, bevel=0.014)
⋮----
maw = hs.lathe("EmberGlow_Main", [(0.0, 1.34), (0.36, 1.34), (0.44, 1.48), (0.40, 1.62), (0.0, 1.62)], mat=ember, segments=18, bevel=0.0)
⋮----
crown = hs.cylinder("ChimneyCrown", 0.44, 0.15, (0, 0, 4.75), mat=rust, vertices=20, bevel=0.02)
⋮----
top_glow = hs.cylinder("EmberGlow_Top", 0.29, 0.05, (0, 0, 4.84), mat=ember, vertices=18, bevel=0.0)
⋮----
a = i * math.pi / 2 + 0.4
⋮----
def build_reactor_spire()
⋮----
steel = hs.material("M_Steel_Reactor", (0.12, 0.22, 0.19), 0.72, 0.42)
trim = hs.material("M_Trim_Dark", (0.055, 0.065, 0.065), 0.74, 0.40)
glow = hs.material("M_Glow_Mint", (0.30, 1.0, 0.62), 0.0, 0.3, (0.25, 1.0, 0.58), 2.2)
⋮----
a = math.tau * i / 10
⋮----
rings = []
⋮----
ring = hs.lathe(f"RingGlow_{idx}", [(r - 0.045, z - 0.07), (r + 0.02, z - 0.05), (r + 0.025, z + 0.05), (r - 0.045, z + 0.07)], mat=glow, segments=28, bevel=0.0)
⋮----
a = math.tau * k / 8
⋮----
core = hs.cylinder("CoreGlobe", 0.29, 0.52, (0, 0, 3.38), mat=glow, vertices=20, bevel=0.0)
⋮----
a = math.tau * i / 6
⋮----
beacon = hs.cylinder("BeaconGlow_Top", 0.12, 0.26, (0, 0, 4.12), mat=glow, vertices=12, bevel=0.0)
⋮----
a = i * math.pi / 2 + 0.3
⋮----
def build_quarantine_checkpoint()
⋮----
steel = hs.material("M_Steel_Quarantine", (0.22, 0.27, 0.32), 0.72, 0.44)
concrete = hs.material("M_Concrete_Dark", (0.25, 0.26, 0.27), 0.05, 0.90)
amber = hs.material("M_Hazard_Amber", (0.58, 0.25, 0.04), 0.25, 0.6)
glow = hs.material("M_Glow_Cyan", (0.28, 0.72, 1.0), 0.0, 0.3, (0.22, 0.64, 1.0), 2.2)
⋮----
bunker = hs.box("CheckpointBunker", (1.30, 0.94, 0.78), (0, 0, 0.82), steel, 0.05)
⋮----
lamps = []
⋮----
lamp = hs.cylinder(f"LampGlow_{'L' if side < 0 else 'R'}", 0.10, 0.08, (side * 0.42, -0.17, 3.30), (math.pi / 2, 0, 0), glow, vertices=14, bevel=0.0)
⋮----
def build_tide_relay_tower()
⋮----
steel = hs.material("M_Steel_Tide", (0.11, 0.16, 0.32), 0.72, 0.44)
trim = hs.material("M_Trim_Dark", (0.045, 0.055, 0.10), 0.74, 0.40)
glow = hs.material("M_Glow_Brine", (0.46, 0.66, 1.0), 0.0, 0.3, (0.38, 0.56, 1.0), 2.2)
paint = hs.material("M_Hazard_Paint", (0.50, 0.25, 0.05), 0.25, 0.62)
⋮----
a = math.pi / 4 + i * math.pi / 2
⋮----
zz = 1.35 + k * 0.72
rr = 0.28 - k * 0.035
⋮----
dish = hs.lathe("DishAssembly", [(0.0, 0.0), (0.18, 0.02), (0.34, 0.11), (0.44, 0.25), (0.46, 0.30), (0.44, 0.28), (0.32, 0.16), (0.16, 0.08)], mat=steel, segments=24, bevel=0.0)
⋮----
beacon = hs.cylinder("BeaconGlow_Top", 0.11, 0.22, (0, 0, 4.36), mat=glow, vertices=14, bevel=0.0)
⋮----
needle = hs.cylinder("NeedleGlow", 0.035, 0.66, (0, 0, 4.78), mat=glow, vertices=8, bevel=0.0)
⋮----
a = i * math.pi / 2 + 0.35
⋮----
def main()
```

## File: blender/build_pickups.py
```python
#!/usr/bin/env python3
"""Deterministic authored pickup models for Deadline: Zero (v4 visual pass).

Exports three GLBs into godot/assets/generated/pickups/:
  dz_xp_orb.glb      nodes: XpCore, XpHalo
  dz_medkit.glb      nodes: MedkitBody, MedkitGlow
  dz_field_cache.glb nodes: CacheBody, CacheGlow
Runtime (Unity) overrides materials per node and drives scale/pulse itself.
"""
⋮----
ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "godot/assets/generated/pickups"
⋮----
def reset_scene() -> None
⋮----
def make_material(name: str, color, emission: float = 0.0)
⋮----
mat = bpy.data.materials.new(name)
⋮----
bsdf = mat.node_tree.nodes.get("Principled BSDF")
⋮----
def _finish(obj, name: str, material)
⋮----
def cube(name, loc, scale, material, bevel=0.0, rot=(0.0, 0.0, 0.0))
⋮----
obj = bpy.context.active_object
⋮----
mod = obj.modifiers.new("Bevel", "BEVEL")
⋮----
def cyl(name, loc, radius, depth, material, vertices=10, rot=(0.0, 0.0, 0.0))
⋮----
def ico(name, loc, radius, material, subdivisions=2, scale=(1.0, 1.0, 1.0))
⋮----
def torus(name, loc, major, minor, material, major_seg=24, minor_seg=4, rot=(0.0, 0.0, 0.0))
⋮----
def join(name: str, objects: list)
⋮----
def export(name: str, objects: list)
⋮----
path = OUT / f"{name}.glb"
⋮----
tris = 0
⋮----
def build_xp_orb()
⋮----
shell = make_material("M_Pickup_Shell", (0.16, 0.38, 0.34), 0.0)
core_mat = make_material("M_Pickup_Core", (0.20, 0.95, 0.75), 2.2)
glow = make_material("M_Pickup_Glow", (0.45, 1.0, 0.85), 3.0)
⋮----
core_parts = [
core = join("XpCore", core_parts)
⋮----
halo_parts = [
halo = join("XpHalo", halo_parts)
⋮----
def build_medkit()
⋮----
body_mat = make_material("M_Medkit_Body", (0.10, 0.22, 0.19), 0.0)
trim_mat = make_material("M_Medkit_Trim", (0.62, 0.90, 0.78), 0.0)
glow = make_material("M_Medkit_Glow", (0.35, 1.0, 0.68), 3.0)
⋮----
parts = [
⋮----
body = join("MedkitBody", parts)
⋮----
glow_parts = [
glow_obj = join("MedkitGlow", glow_parts)
⋮----
def build_field_cache()
⋮----
body_mat = make_material("M_Cache_Body", (0.34, 0.30, 0.24), 0.0)
trim_mat = make_material("M_Cache_Trim", (0.22, 0.26, 0.28), 0.0)
glow = make_material("M_Cache_Glow", (0.24, 0.86, 0.98), 2.8)
⋮----
body = join("CacheBody", parts)
⋮----
glow_obj = join("CacheGlow", glow_parts)
⋮----
def main()
```

## File: blender/build_props.py
```python
#!/usr/bin/env python3
"""Author production vent, medkit and XP pickup GLBs for DEADLINE ZERO."""
⋮----
ROOT = Path(__file__).resolve().parents[2]
OUT_HAZ = ROOT / "godot/assets/generated/hazards"
OUT_PICK = ROOT / "godot/assets/generated/pickups"
⋮----
def export_group(out_dir, asset_id, parts, hooks, budget=6000)
⋮----
groups = {}
⋮----
mat = p.data.materials[0] if p.data.materials else None
⋮----
exported = list(hooks)
⋮----
name = f"{asset_id}_{mat.name.replace('M_', '')}" if mat else f"{asset_id}_Part"
⋮----
uniq = []
⋮----
tris = hs.tri_budget(uniq)
⋮----
def build_sector_vent()
⋮----
collar = hs.material("M_Vent_Collar", (0.24, 0.25, 0.26), 0.25, 0.86)
grate = hs.material("M_Vent_Grate", (0.13, 0.15, 0.17), 0.65, 0.62)
glow = hs.material("M_Glow_Vent", (0.9, 0.32, 0.05), 0.0, 0.35, (1.0, 0.28, 0.04), 2.2)
rust = hs.material("M_Rust_Heat", (0.26, 0.10, 0.045), 0.32, 0.80)
parts = []
⋮----
a = math.tau * i / 8 + 0.2
⋮----
# separate hook VentGrate: slatted cross grate
slats = []
⋮----
grate_obj = hs.join_objects(slats, "VentGrate")
core = hs.cylinder("VentCore", 0.36, 0.055, (0, 0, 0.115), mat=glow, vertices=18, bevel=0.0)
⋮----
a = math.tau * i / 6 + 0.25
⋮----
a = i * math.pi / 2 + 0.4
⋮----
def build_medkit()
⋮----
case = hs.material("M_Case", (0.08, 0.16, 0.13), 0.48, 0.46)
trim = hs.material("M_Trim", (0.18, 0.24, 0.22), 0.62, 0.38)
rub = hs.material("M_Dark", (0.035, 0.045, 0.05), 0.20, 0.86)
glow = hs.material("M_Glow_Cross", (0.32, 1.0, 0.66), 0.0, 0.3, (0.16, 1.0, 0.54), 2.4)
⋮----
body = hs.box("MedKitBody", (0.42, 0.32, 0.24), (0, 0, 0.16), case, 0.028)
⋮----
cross_a = hs.box("MedKitCrossLong", (0.20, 0.032, 0.05), (0, 0, 0.335), glow, 0.008)
cross_b = hs.box("MedKitCrossShort", (0.05, 0.032, 0.18), (0, 0, 0.335), glow, 0.008)
cross = hs.join_objects([cross_a, cross_b], "MedKitCross")
⋮----
def build_xp_orb()
⋮----
core = hs.material("M_Core", (0.12, 0.75, 0.70), 0.35, 0.25, (0.08, 0.85, 0.76), 2.2)
metal = hs.material("M_Halo", (0.20, 0.24, 0.28), 0.75, 0.38)
⋮----
# faceted data capsule generated by lathe (not a raw sphere)
orb = hs.lathe("XpOrbVisual", [(0.0, -0.17), (0.075, -0.14), (0.13, -0.06), (0.14, 0.02), (0.105, 0.11), (0.055, 0.16), (0.0, 0.18)], mat=core, segments=6, bevel=0.0)
⋮----
a = math.tau * i / 3 + 0.3
```

## File: blender/build_rex_actions.py
```python
#!/usr/bin/env python3
"""Build deterministic Rex animation actions on a rigged SMPL22 GLB.

These actions are deformation/animation QA motions. They remain intentionally
conservative so a valid skin is stressed without forcing anatomically absurd
poses that would make a good rig look broken.
"""
⋮----
REQUIRED_BONES = {
⋮----
def parse_args() -> argparse.Namespace
⋮----
argv = sys.argv
argv = argv[argv.index("--") + 1 :] if "--" in argv else []
p = argparse.ArgumentParser()
⋮----
def reset_scene() -> None
⋮----
def import_asset(path: Path) -> None
⋮----
suffix = path.suffix.lower()
⋮----
def armature_and_meshes()
⋮----
arms = [o for o in bpy.context.scene.objects if o.type == "ARMATURE"]
⋮----
arm = arms[0]
meshes = [
⋮----
missing = sorted(REQUIRED_BONES - set(arm.pose.bones.keys()))
⋮----
def bounds(meshes)
⋮----
points = [obj.matrix_world @ Vector(corner) for obj in meshes for corner in obj.bound_box]
mins = Vector((min(p.x for p in points), min(p.y for p in points), min(p.z for p in points)))
maxs = Vector((max(p.x for p in points), max(p.y for p in points), max(p.z for p in points)))
⋮----
def ground_actor(arm, meshes) -> None
⋮----
shift = Vector((-(mins.x + maxs.x) * 0.5, -(mins.y + maxs.y) * 0.5, -mins.z))
actor_objects = set(meshes) | {arm}
roots = [o for o in actor_objects if o.parent not in actor_objects]
⋮----
world = obj.matrix_world.copy()
⋮----
def clear_actions(arm) -> None
⋮----
def zero_pose(arm) -> None
⋮----
def apply_pose(arm, rotations=None, locations=None) -> None
⋮----
rotations = rotations or {}
locations = locations or {}
⋮----
bone = arm.pose.bones[name]
⋮----
def key_pose(arm, frame: int) -> None
⋮----
def make_action(arm, name: str, frames: int, poses: list[tuple[int, dict, dict]]) -> None
⋮----
action = bpy.data.actions.new(name=name)
⋮----
def build_actions(arm) -> None
⋮----
# Idle: subtle breathing/weight shift.
idle_a = {
idle_b = {
⋮----
# Run: keep the rifle-ready upper body stable while the legs drive the gait.
# Large opposing shoulder swings move the rifle/cape silhouette enough to
# violate the final 6px horizontal-pivot budget in side/diagonal views.
run_a = {
run_b = {
⋮----
# Rifle attack: compact low-ready -> shoulder aim -> recoil -> recovery.
# Negative shoulder X raises the firing arm on this SMPL22 rest pose. The
# support arm follows without extreme cape-adjacent shoulder deformation.
ready = {
aim = {
recoil = {
⋮----
# Hit: compact recoil.
hit = {
⋮----
# Death QA: controlled knee-collapse rather than stacking huge spine bends.
fall_mid = {
fall_end = {
⋮----
def main() -> None
⋮----
args = parse_args()
⋮----
expected = {"idle", "run", "attack", "hit", "death"}
missing = expected - set(bpy.data.actions.keys())
```

## File: blender/build_survivor_armor.py
```python
#!/usr/bin/env python3
"""Build Deadline: Zero survivor armor overlays (4 GLB).

Run with Blender 4.5:
  blender -b --factory-startup -P tools/blender/build_survivor_armor.py

Geometry is authored in the rest-pose space of
godot/assets/third_party/quaternius/zombie_apocalypse/player_matt.gltf
(Blender axes: +X = character left, -Y = front, +Z = up, T-pose arms along X),
so the exported GLB overlays the imported survivor at rest pose. Every rigid
piece is a separate named hook node carrying a `dz_bone` extra (exact
player_matt bone name) plus `dz_bone_role`; soft scarf/hood pieces carry
`dz_bone` + `dz_secondary_bone` (2-bone weight contract).
Materials: M_Armor_Main, M_Rubber, M_Accent_Glow.
"""
⋮----
import bpy  # noqa: E402
import dz_hard_surface as hs  # noqa: E402
⋮----
OUT = Path(__file__).resolve().parents[2] / "godot/assets/generated/actors"
⋮----
def armor_materials()
⋮----
main = hs.material("M_Armor_Main", (0.075, 0.105, 0.125), 0.78, 0.36)
rubber = hs.material("M_Rubber", (0.022, 0.024, 0.028), 0.0, 0.86)
glow = hs.material("M_Accent_Glow", (0.55, 0.88, 0.98), 0.0, 0.30,
⋮----
def bbox(parts, name, size, loc, mat, bevel=0.014, rot=(0, 0, 0))
⋮----
r = [math.radians(v) for v in rot]
⋮----
def bcyl(parts, name, r, depth, loc, mat, axis="z", vertices=12, bevel=0.008, r_top=None)
⋮----
rot = {"z": (0.0, 0.0, 0.0), "x": (0.0, math.pi / 2, 0.0),
⋮----
def hexbolt(parts, name, loc, mat, r=0.017, depth=0.02, axis="z")
⋮----
def dome_lathe(name, profile, loc, mat, segments=12, scale=(1.0, 1.0, 1.0))
⋮----
obj = hs.lathe(name, profile, loc, mat=mat, segments=segments, bevel=0.008)
⋮----
def strip_uvs(objects)
⋮----
"""Materials are untextured; drop UV layers so export stays byte-deterministic."""
⋮----
def piece(objs, name, bone, secondary=None, kind="rigid")
⋮----
obj = hs.join_objects(objs, name)
⋮----
# ---------------------------------------------------------------------------
# Shared piece builders (Blender rest-pose coordinates)
⋮----
def helmet_shell(m, main, scale=1.0, base=1.02, segments=12)
⋮----
prof = [(0.235, 0.0), (0.295, 0.055), (0.322, 0.14), (0.318, 0.25),
prof = [(r * scale, z * scale) for r, z in prof]
⋮----
def ear_pods(m, g, main, glow, y=0.10, z=1.235, r=0.075, x=0.300, glow_dot=True)
⋮----
def make_shoulder(m, g, sx, main, glow, style)
⋮----
tag = "L" if sx > 0 else "R"
⋮----
else:  # cloth cap with a small plate
⋮----
def make_forearm(m, g, sx, main, rubber, glow)
⋮----
def make_thigh(m, main, glow, sx)
⋮----
def make_greave(m, g, sx, main, rubber, glow)
⋮----
def make_boot(m, sx, main, glow)
⋮----
def make_pouch(m, g, sx, main, rubber, glow, tag)
⋮----
# Hero-specific helmets
⋮----
def helmet_rook(m, r, g, main, rubber, glow)
⋮----
# sealed filter canister on the right cheek
⋮----
# Rear shell detail: the camera sees the survivor from behind, so the
# occipital plating, nape guard and vents carry the AAA silhouette read.
⋮----
def helmet_vesper(m, r, g, main, rubber, glow)
⋮----
def helmet_anvil(m, r, g, main, rubber, glow)
⋮----
def helmet_wraith(m, r, g, main, rubber, glow)
⋮----
def hood_wraith(m, rubber, main)
⋮----
# soft cowl + draped hood: weighted to Head with Neck secondary (2 groups max)
⋮----
def scarf_vesper(m, rubber, main, glow)
⋮----
# short scarf/cowl: soft, weighted Head + Neck
⋮----
# Torso, belt and pouch builders
⋮----
def chest_builder(hero, m, r, g, main, rubber, glow)
⋮----
thick = 0.075 if hero == "rook" else 0.066
⋮----
else:  # vesper: asymmetric strap and vent slits
⋮----
def back_builder(hero, m, g, main, rubber, glow)
⋮----
def belt_builder(hero, m, g, main, rubber, glow)
⋮----
# Assemble an armor asset
⋮----
def build_armor(hero, shoulder_style, soft_kind)
⋮----
objects = []
⋮----
# helmet
⋮----
# soft piece (Vesper scarf / Wraith hood)
⋮----
sm = []
⋮----
hm = []
⋮----
# chest + back
⋮----
# belt + pouches
⋮----
# shoulders
⋮----
# forearms
⋮----
# thighs, greaves, boots
⋮----
tris = hs.tri_budget(objects)
⋮----
asset_id = f"dz_survivor_armor_{hero}"
```

## File: blender/build_v2_armor.py
```python
#!/usr/bin/env python3
"""Build full MPFB2-space body armor kits for survivor v2 characters."""
⋮----
import bpy  # noqa: E402
import dz_hard_surface as hs  # noqa: E402
⋮----
ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "godot/assets/generated/actors"
HEROES = ["rook", "vesper", "anvil", "wraith"]
⋮----
def mats(hero: str)
⋮----
main = hs.material("M_Armor_Main", (0.075, 0.105, 0.125), 0.78, 0.36)
rubber = hs.material("M_Rubber", (0.022, 0.024, 0.028), 0.0, 0.86)
color = {
glow = hs.material("M_Accent_Glow", (0.35, 0.50, 0.58), 0.0, 0.30, color, 2.0)
⋮----
def finish(parts, name, bone)
⋮----
obj = hs.join_objects(parts, name)
⋮----
def add_to_bone(objects, bone, parts)
⋮----
joined = hs.join_objects([obj] + parts, obj.name)
⋮----
def decorate_hero(hero, objects, main, rubber, glow)
⋮----
def bolt(prefix, loc, mat=main, r=0.011, d=0.016, rot=(0.0, 0.0, 0.0))
⋮----
# --- Torso: layered keel plate, vents, harness, pack, conduits -------------------
t = [hs.box("TorsoKeel", (0.150, 0.052, 0.250), (0.0, -0.172, 1.240), mat=main, bevel=0.012),
⋮----
# --- Hips: dump pouches, canisters, thigh rig, buckle bolts ----------------------
h = [hs.box("HipPlateFront", (0.120, 0.036, 0.086), (0.0, -0.146, 0.910), mat=main, bevel=0.008),
⋮----
bone_arm = "UpperArm.L" if sx > 0 else "UpperArm.R"
arm = [hs.box(f"PauldronLayer_{tag}", (0.150, 0.200, 0.062), (sx * 0.252, 0.0, 1.512), mat=main, bevel=0.010,
⋮----
bone_fore = "LowerArm.L" if sx > 0 else "LowerArm.R"
fore = [hs.box(f"BracerRail_{tag}", (0.030, 0.116, 0.200), (sx * 0.408, -0.070, 1.145), mat=rubber, bevel=0.006),
⋮----
bone_thigh = "UpperLeg.L" if sx > 0 else "UpperLeg.R"
thigh = [hs.box(f"ThighStrap_{tag}", (0.130, 0.128, 0.044), (sx * 0.122, -0.052, 0.700), mat=rubber, bevel=0.008)]
⋮----
bone_shin = "LowerLeg.L" if sx > 0 else "LowerLeg.R"
shin = [hs.box(f"GreaveFin_{tag}", (0.026, 0.090, 0.210), (sx * 0.180, -0.052, 0.345), mat=main, bevel=0.008,
⋮----
bone_foot = "Foot.L" if sx > 0 else "Foot.R"
foot = [hs.box(f"BootTread_{tag}", (0.130, 0.230, 0.026), (sx * 0.135, -0.075, 0.014), mat=rubber, bevel=0.005),
⋮----
def build_hero(hero: str) -> None
⋮----
objects = []
⋮----
# v10 silhouette pass: antenna mast + twin radiator fins + sternum ridge.
⋮----
m = []
⋮----
tris = hs.tri_budget(objects)
⋮----
copies = []
⋮----
copy = src.copy()
⋮----
mod = copy.modifiers.new(name="LOD_Decimate", type="DECIMATE")
```

## File: blender/build_v2_headgear.py
```python
#!/usr/bin/env python3
"""Build MPFB2-space helmets (dz_bone=Head) for survivor v2 characters.

The Quaternius-space survivor armor sits lower than the taller MPFB2 head
(z 1.55..1.81), so these authored helmets cover the v2 head directly while the
body armor remains bound to the torso/limb bones.
"""
⋮----
import bpy  # noqa: E402
import dz_hard_surface as hs  # noqa: E402
⋮----
ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "godot/assets/generated/actors"
HEROES = ["rook", "vesper", "anvil", "wraith"]
⋮----
def mat_main()
⋮----
def mat_rubber()
⋮----
def mat_glow(hero: str)
⋮----
color = {
⋮----
def decorate_helmet(hero, m, r, g, main, rubber, glow)
⋮----
# Bolts de jupe + rails latéraux + module arrière communs aux 4 héros.
⋮----
# Crête spécifique par héros (silhouette lisible à l'échelle téléphone).
⋮----
else:  # wraith
⋮----
def build_hero(hero: str) -> None
⋮----
dome = hs.lathe(
⋮----
# Hero-specific dedicated face plate / respirator sculpt.
⋮----
obj = hs.join_objects(m + r + g, "V2Helmet")
⋮----
tris = hs.tri_budget([obj])
```

## File: blender/build_weapons.py
```python
#!/usr/bin/env python3
"""Build Deadline: Zero weapon hard-surface models (6 GLB).

Run with Blender 4.5:
  blender -b --factory-startup -P tools/blender/build_weapons.py

Convention: origin at the grip, long axis toward -Z (Godot forward), an empty
named MuzzleSocket sits at the muzzle. Materials: M_Gunmetal, M_Polymer,
M_Accent_Glow. Mesh hook nodes: WeaponGunmetal, WeaponPolymer, WeaponGlow.
"""
⋮----
import bpy  # noqa: E402
import bmesh  # noqa: E402
from mathutils import Matrix  # noqa: E402
import dz_hard_surface as hs  # noqa: E402
⋮----
OUT = Path(__file__).resolve().parents[2] / "godot/assets/generated/weapons"
⋮----
def B(p)
⋮----
"""Godot (x right, y up, z backward) -> Blender (x, -z, y)."""
⋮----
def gbox(name, size, loc, mat, bevel=0.012, rot=(0, 0, 0))
⋮----
r = [math.radians(v) for v in rot]
⋮----
def gcyl(name, r, depth, loc, mat, axis="z", vertices=12, bevel=0.008, r_top=None)
⋮----
rot_g = {"y": (0.0, 0.0, 0.0), "x": (0.0, 0.0, math.pi / 2),
⋮----
def gbolt(parts, name, loc, mat, r=0.011, depth=0.014, axis="x")
⋮----
def gpipe(name, points, radius, mat, resolution=2)
⋮----
def gplate(name, pts, thick, loc, mat, bevel=0.008, rot=(0, 0, 0))
⋮----
n = len(pts)
half = thick * 0.5
verts = [(x, half, y) for x, y in pts] + [(x, -half, y) for x, y in pts]
faces = [tuple(range(n)), tuple(range(2 * n - 1, n - 1, -1))]
⋮----
j = (i + 1) % n
⋮----
mesh = bpy.data.meshes.new(name + "_Mesh")
⋮----
bm = bmesh.new()
⋮----
obj = bpy.data.objects.new(name, mesh)
⋮----
def gside(name, pts_zy, thick, loc, mat, bevel=0.009)
⋮----
"""Extruded convex polygon in local Godot Y-Z plane, thickness along X."""
n = len(pts_zy)
⋮----
verts = [(half, -z, y) for z, y in pts_zy] + [(-half, -z, y) for z, y in pts_zy]
⋮----
r = [math.radians(v) for v in rot] if False else [0.0, 0.0, 0.0]
⋮----
def weapon_materials()
⋮----
gun = hs.material("M_Gunmetal", (0.115, 0.135, 0.155), 0.82, 0.38)
poly = hs.material("M_Polymer", (0.040, 0.046, 0.052), 0.05, 0.72)
glow = hs.material("M_Accent_Glow", (0.95, 0.36, 0.08), 0.0, 0.30,
⋮----
def strip_uvs(objects)
⋮----
"""Materials are untextured; drop UV layers so export stays byte-deterministic."""
⋮----
def export_weapon(asset_id, file_name, gun_parts, poly_parts, glow_parts, muzzle)
⋮----
gun_obj = hs.join_objects(gun_parts, "WeaponGunmetal")
poly_obj = hs.join_objects(poly_parts, "WeaponPolymer")
glow_obj = hs.join_objects(glow_parts, "WeaponGlow")
socket = bpy.data.objects.new("MuzzleSocket", None)
⋮----
tris = hs.tri_budget([gun_obj, poly_obj, glow_obj])
⋮----
def add_grip(m, p, trigger_parts, metal, poly, glow, x=0.0, z=0.03, y=-0.05)
⋮----
"""Common pistol grip, trigger housing/guard and trigger seated under the receiver."""
gy = y + 0.030
⋮----
"""v3 attachment pack: casing bolts, side rails, vents, foregrip, barrel clamp, glow line."""
⋮----
# v17 accessory pack: left laser module, right battery cell, folded backup sight.
laser_x = -(half_w + 0.016)
⋮----
cell_x = half_w + 0.016
⋮----
def build_vanguard()
⋮----
# receiver group
⋮----
# handguard with cooling slots and receiver collar
⋮----
# top rail + teeth
⋮----
# barrel, gas block, muzzle brake
⋮----
# iron sights
⋮----
# magazine well + curved magazine (two angled polymer bodies)
⋮----
mag_pts = [(-0.130, 0.040), (-0.205, 0.040), (-0.255, -0.190), (-0.206, -0.212), (-0.168, -0.212)]
⋮----
# grip + trigger
⋮----
# folding stock: hinge, twin bars, cheek pad, butt plate
⋮----
# bolts
⋮----
# emissive zones
⋮----
tris = export_weapon("dz_weapon_vanguard", "dz_weapon_vanguard.glb", m, p, g, (0.0, 0.150, -0.742))
⋮----
def build_scatter()
⋮----
# heavy receiver
⋮----
# double tube: barrel + magazine tube with clamps and heat shield
⋮----
# ribbed pump forend + action bars
⋮----
# ribbed muzzle brake / heat cage
⋮----
# massive stock, recoil pad, comb and shell carrier
⋮----
zz = 0.123 + i * 0.042
⋮----
# side shell box on receiver
⋮----
# bead sight, trigger group
⋮----
tris = export_weapon("dz_weapon_scatter", "dz_weapon_scatter.glb", m, p, g, (0.0, 0.136, -0.762))
⋮----
def build_rail()
⋮----
# breech receiver + side armor plates
⋮----
# twin accelerator rails and spacers
⋮----
# four tight coils (bobine = outer drum + rib + emissive core)
⋮----
# muzzle end cap with twin tips
⋮----
# scope: tube, bell, eyepiece, lenses, turrets, mount rings
⋮----
# skeleton precision stock
⋮----
# folded bipod under the rails
⋮----
# side capacitor pack and cables
⋮----
tris = export_weapon("dz_weapon_rail", "dz_weapon_rail.glb", m, p, g, (0.0, 0.102, -0.952))
⋮----
def build_inferno()
⋮----
# receiver + side plates + heat shield
⋮----
# ringed fuel bottle with tapered ends, collars, valve and wheel
⋮----
# braided hose from tank front to lance with clamps
⋮----
# lance barrel + perforated heat shroud
⋮----
# annular nozzle: ring, collar, orbit jets, glow orifice
⋮----
a = math.tau * i / 6.0
⋮----
# pilot light (veilleuse) under the muzzle with cage bars
⋮----
# carry handle
⋮----
# fuel gauge dial, igniter box, rear grip and butt rest
⋮----
tris = export_weapon("dz_weapon_inferno", "dz_weapon_inferno.glb", m, p, g, (0.0, 0.125, -0.760))
⋮----
def build_cryo()
⋮----
# receiver
⋮----
# twin frosted tanks with domed ends, collars, frost strips and valves
⋮----
tx = sx * 0.072
⋮----
# cooling fin stack, barrel, diffuser nozzle
⋮----
# feed pipes from tanks to receiver
⋮----
# manometer on the left side of the receiver
⋮----
# top rail + rear aperture, compact stock with padded butt
⋮----
tris = export_weapon("dz_weapon_cryo", "dz_weapon_cryo.glb", m, p, g, (0.0, 0.120, -0.792))
⋮----
def build_arc()
⋮----
# receiver + side plates
⋮----
# coil cage frame
⋮----
# three copper coils: drum + winding ring + glowing core
⋮----
# twin discharge prongs on insulator bases with glowing points
⋮----
# rear capacitor bank
⋮----
# cables from capacitor bank to the coils
⋮----
# optic with lit rear lens
⋮----
tris = export_weapon("dz_weapon_arc", "dz_weapon_arc.glb", m, p, g, (0.0, 0.130, -0.910))
```

## File: blender/catalog_blend_actions.py
```python
#!/usr/bin/env python3
"""Emit deterministic structural/action metadata for the currently opened .blend file."""
⋮----
def argv_after_separator() -> list[str]
⋮----
def main() -> None
⋮----
parser = argparse.ArgumentParser()
⋮----
args = parser.parse_args(argv_after_separator())
⋮----
actions = []
⋮----
armatures = []
⋮----
meshes = []
⋮----
payload = {
output = Path(args.output)
```

## File: blender/dz_hard_surface.py
```python
#!/usr/bin/env python3
"""Shared deterministic hard-surface authoring helpers for Deadline Zero assets."""
⋮----
FPS = 24
⋮----
def reset_scene() -> None
⋮----
mat = bpy.data.materials.get(name) or bpy.data.materials.new(name)
⋮----
bsdf = mat.node_tree.nodes.get("Principled BSDF")
⋮----
def _finish(obj, bevel=0.0, segments=1, weighted=True)
⋮----
mod = obj.modifiers.new("DZ_Bevel", "BEVEL")
⋮----
mod = obj.modifiers.new("DZ_WeightedNormals", "WEIGHTED_NORMAL")
⋮----
def box(name, size, loc=(0, 0, 0), mat=None, bevel=0.02, rot=(0, 0, 0))
⋮----
obj = bpy.context.active_object
⋮----
top_z = max(v.co.z for v in obj.data.vertices)
⋮----
def lathe(name, profile, loc=(0, 0, 0), mat=None, segments=28, bevel=0.01)
⋮----
"""profile = [(radius, z), ...] du bas vers le haut ; objet centré en XY."""
⋮----
a = math.tau * i / segments
⋮----
rings = len(profile)
⋮----
a = j * segments + i
b = j * segments + (i + 1) % segments
c = (j + 1) * segments + (i + 1) % segments
d = (j + 1) * segments + i
⋮----
bottom = len(verts); verts.append((0, 0, profile[0][1]))
⋮----
top = len(verts); verts.append((0, 0, profile[-1][1]))
base = (rings - 1) * segments
⋮----
mesh = bpy.data.meshes.new(name + "_Mesh")
⋮----
obj = bpy.data.objects.new(name, mesh)
⋮----
def pipe(name, points, radius, mat, resolution=4)
⋮----
curve = bpy.data.curves.new(name + "_Curve", "CURVE")
⋮----
spline = curve.splines.new("BEZIER")
⋮----
obj = bpy.data.objects.new(name, curve)
⋮----
def bolt_ring(prefix, radius, z, count, mat, bolt_radius=0.028, bolt_depth=0.03, axis="Z")
⋮----
objs = []
⋮----
a = math.tau * i / count
⋮----
def join_objects(objs, name)
⋮----
objs = [o for o in objs if o is not None]
⋮----
joined = bpy.context.active_object
⋮----
def tri_budget(objects) -> int
⋮----
total = 0
⋮----
def export_glb(path: Path, objects, asset_id: str, role: str)
⋮----
path = Path(path)
⋮----
root = bpy.data.objects.new(asset_id, None)
⋮----
tris = tri_budget(objects)
```

## File: blender/generate_mpfb_character.py
```python
#!/usr/bin/env python3
"""Generate a free CC0-asset human base with MPFB2 (MakeHuman) in Blender.

Prerequisites (one-time, free):
  1. Build/install MPFB2 into Blender 4.5:
       blender --command extension build --source-dir /opt/data/tools/mpfb2/src/mpfb \
         --output-dir /opt/data/cache/scratch
       blender --command extension install-file -r user_default -e \
         /opt/data/cache/scratch/mpfb-2.0.18.zip
  2. Run this script without --factory-startup so the extension is enabled:
       blender -b -P tools/blender/generate_mpfb_character.py
  3. Validate/export with import_character_v2.py.

Outputs art_sources/characters_v2/survivor_rook.blend with the 13 required
Quaternius-compatible bone names (MPFB game_engine rig renamed) and the mesh
decimated to <= 22000 triangles.
"""
⋮----
ROOT = Path(__file__).resolve().parents[2]
PRESETS = {
# Dedicated face sculpt targets (nose/chin/cheek/head), loaded per hero so
# the authored head base has a distinct face even under the v2 helmet.
FACE_TARGETS = {
BONE_MAP = {
⋮----
def _service(name: str, key: str)
⋮----
def tri_count(mesh) -> int
⋮----
def _assign_skin_fabric_surfaces(mesh_obj) -> None
⋮----
"""Split surfaces into M_Hero_Skin (head/hands/neck) and M_Hero_Fabric."""
mesh = mesh_obj.data
skin_mat = bpy.data.materials.get("M_Hero_Skin") or bpy.data.materials.new("M_Hero_Skin")
fabric_mat = bpy.data.materials.get("M_Hero_Fabric") or bpy.data.materials.new("M_Hero_Fabric")
⋮----
skin_groups = set()
⋮----
low = vg.name.lower()
⋮----
weights = {}
⋮----
total = 0.0
⋮----
avg = sum(weights.get(vi, 0.0) for vi in poly.vertices) / float(max(len(poly.vertices), 1))
⋮----
def main() -> None
⋮----
HumanService = _service("mpfb.services.humanservice", "HumanService")
⋮----
# factory reset can unload the extension module; re-enable and re-import.
⋮----
HumanObjectProperties = _service("mpfb.entities.objectproperties", "HumanObjectProperties")
TargetService = _service("mpfb.services.targetservice", "TargetService")
LocationService = _service("mpfb.services.locationservice", "LocationService")
⋮----
parser = argparse.ArgumentParser()
⋮----
args = parser.parse_args(sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else [])
preset = PRESETS[args.hero]
out_blend = ROOT / f"art_sources/characters_v2/survivor_{args.hero}.blend"
⋮----
human = HumanService.create_human()
⋮----
targets_root = LocationService.get_mpfb_data("targets")
⋮----
full = os.path.join(targets_root, target_path)
⋮----
extra_targets = {
⋮----
rig = HumanService.add_builtin_rig(human, "game_engine")
⋮----
# Bake MPFB shape keys, then decimate while preserving vertex groups/weights.
⋮----
tris = tri_count(human.data)
budget = 22000
⋮----
mod = human.modifiers.new(name="DZ_Decimate", type="DECIMATE")
⋮----
bone = rig.data.bones.get(old)
```

## File: blender/import_character_v2.py
```python
#!/usr/bin/env python3
"""Import an authored character source, validate skeleton/budget and export GLB.

Usage:
  blender -b --factory-startup -P tools/blender/import_character_v2.py -- \
    --source art_sources/characters_v2/survivor_rook.blend \
    --output godot/assets/generated/actors/dz_rook_v2.glb \
    --role survivor
"""
⋮----
ROOT = Path(__file__).resolve().parents[2]
REQUIRED_BONES = ["Hips", "Torso", "Head", "UpperArm.L", "UpperArm.R",
BUDGETS = {"survivor": 22000, "enemy": 9000, "elite": 14000, "boss": 30000}
⋮----
def parse_args()
⋮----
argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
parser = argparse.ArgumentParser()
⋮----
def count_tris(objs)
⋮----
total = 0
⋮----
mesh = obj.data
⋮----
def main()
⋮----
args = parse_args()
source = Path(args.source)
⋮----
source = (ROOT / source).resolve()
output = Path(args.output)
⋮----
output = (ROOT / output).resolve()
⋮----
arm = next((o for o in bpy.data.objects if o.type == "ARMATURE"), None)
⋮----
bones = {b.name for b in arm.data.bones}
missing = [name for name in REQUIRED_BONES if name not in bones and name.replace(".", "_") not in bones]
⋮----
meshes = [o for o in bpy.data.objects if o.type == "MESH"]
tris = count_tris(meshes)
budget = BUDGETS[args.role]
```

## File: blender/inspect_actor_source.py
```python
#!/usr/bin/env python3
"""Inspect a Blender actor source without modifying it.

Usage:
  blender -b actor.blend -P tools/blender/inspect_actor_source.py -- \
    --json-out build/actor-source-inspection.json
"""
⋮----
def parse_args() -> argparse.Namespace
⋮----
argv = sys.argv
argv = argv[argv.index("--") + 1 :] if "--" in argv else []
parser = argparse.ArgumentParser()
⋮----
def rounded(values)
⋮----
def main() -> None
⋮----
args = parse_args()
scene = bpy.context.scene
meshes = [obj for obj in scene.objects if obj.type == "MESH"]
armatures = [obj for obj in scene.objects if obj.type == "ARMATURE"]
actions = []
⋮----
mesh_rows = []
total_vertices = 0
total_polygons = 0
total_triangles = 0
⋮----
mesh = obj.data
⋮----
armature_rows = []
⋮----
images = []
⋮----
report = {
```

## File: blender/optimize_game_asset.py
```python
#!/usr/bin/env python3
"""Normalize and budget a game asset in Blender before Godot import.

Usage:
  blender -b --factory-startup -P tools/blender/optimize_game_asset.py -- \
    --input source.glb --output build/prop.glb --role environment_prop --lod 0

This is intentionally conservative: it never auto-rigs or invents materials.
"""
⋮----
ROOT = Path(__file__).resolve().parents[2]
MANIFEST = ROOT / "godot/assets/asset_manifest.json"
⋮----
def parse()
⋮----
argv = sys.argv[sys.argv.index("--")+1:] if "--" in sys.argv else []
p = argparse.ArgumentParser()
⋮----
def import_asset(path: Path)
⋮----
ext = path.suffix.lower()
⋮----
def meshes()
⋮----
def triangles(obj)
⋮----
dg = bpy.context.evaluated_depsgraph_get()
eval_obj = obj.evaluated_get(dg)
mesh = eval_obj.to_mesh()
⋮----
count = len(mesh.loop_triangles)
⋮----
def main()
⋮----
a = parse()
manifest = json.loads(MANIFEST.read_text())
budget = manifest["budgets"]["mobile"].get(a.role)
⋮----
key = "triangles_lod0" if a.lod == 0 else "triangles_lod1"
target = a.target_triangles or budget.get(key)
⋮----
objs = meshes()
⋮----
before = sum(triangles(o) for o in objs)
⋮----
ratio = max(0.02, min(1.0, target / float(before)))
⋮----
# Do not destructively decimate skinned actors; use authored/retopo LODs for them.
⋮----
mod = obj.modifiers.new(f"DZ_LOD{a.lod}_Decimate", "DECIMATE")
⋮----
after = sum(triangles(o) for o in objs)
material_slots = sum(len(o.material_slots) for o in objs)
```

## File: blender/prepare_meshy_actor.py
```python
#!/usr/bin/env python3
"""Prepare a raw Meshy GLB as a Deadline Zero actor master.

Blender usage:
  blender -b --factory-startup -P tools/blender/prepare_meshy_actor.py -- \
    --input path/to/rex.glb --output build/rex_master.blend --actor Rex

This deliberately does NOT invent an armature. Automatic rigging without a
validated humanoid skeleton can silently produce bad deformation. Instead it
performs every safe deterministic preprocessing step and leaves a clean,
normalized master ready for rigging.
"""
⋮----
def args()
⋮----
a = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
p = argparse.ArgumentParser()
⋮----
def mesh_objects()
⋮----
def world_bounds(objs)
⋮----
pts = [o.matrix_world @ Vector(corner) for o in objs for corner in o.bound_box]
lo = Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts)))
hi = Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts)))
⋮----
def triangles(obj)
⋮----
deps = bpy.context.evaluated_depsgraph_get()
m = obj.evaluated_get(deps).to_mesh()
m.calc_loop_triangles(); n = len(m.loop_triangles)
⋮----
def main()
⋮----
a = args()
⋮----
objs = mesh_objects()
⋮----
# Keep the HD source collection untouched by modifiers where possible.
⋮----
h = hi.z - lo.z
⋮----
scale = a.target_height / h
center_xy = Vector(((lo.x + hi.x) * .5, (lo.y + hi.y) * .5, lo.z))
⋮----
# Apply transforms so downstream armatures/rendering get stable coordinates.
⋮----
before = sum(triangles(o) for o in objs)
⋮----
ratio = max(0.01, min(1.0, a.decimate / before))
⋮----
mod = o.modifiers.new('DZ_PreviewDecimate', 'DECIMATE'); mod.ratio = ratio
⋮----
after = sum(triangles(o) for o in objs)
⋮----
# Neutral material makes an untextured Meshy export readable while rigging.
⋮----
mat = bpy.data.materials.new('DZ_RiggingNeutral')
```

## File: blender/promote_kenney_space_kit.py
```python
#!/usr/bin/env python3
"""Promote curated Kenney CC0 source geometry into Deadline: Zero GLBs.

Run with Blender 5.2.2 LTS:
  blender -b --factory-startup -P tools/blender/promote_kenney_space_kit.py -- \
    --source art_sources/third_party/kenney/space_kit \
    --output build/kenney-space-kit

The source FBX files remain outside Godot. This script creates runtime-ready GLB
LOD0/LOD1 meshes with project-owned material grading and no embedded textures.
"""
⋮----
ASSETS = {
⋮----
def parse()
⋮----
argv = sys.argv[sys.argv.index("--")+1:] if "--" in sys.argv else []
p = argparse.ArgumentParser()
⋮----
def make_material(name, color, metallic, roughness, emission=None)
⋮----
mat = bpy.data.materials.get(name) or bpy.data.materials.new(name)
⋮----
bsdf = mat.node_tree.nodes.get("Principled BSDF")
⋮----
def clear_scene()
⋮----
def meshes()
⋮----
def import_fbx(path: Path)
⋮----
def bbox_diagonal(obj)
⋮----
corners = [obj.matrix_world @ mathutils.Vector(corner) for corner in obj.bound_box]
xs=[p.x for p in corners]; ys=[p.y for p in corners]; zs=[p.z for p in corners]
⋮----
def prepare_geometry(objs, steel, accent, lod)
⋮----
# Normalize source material count to two shared project materials.
⋮----
original_names=[slot.material.name.lower() if slot.material else "" for slot in obj.material_slots]
⋮----
# Preserve accent-like faces if the imported source exposed a dedicated light/glass material.
⋮----
old = original_names[poly.material_index] if poly.material_index < len(original_names) else ""
⋮----
# Small real bevels create stable specular edge definition from the gameplay camera.
dims=max(obj.dimensions.x,obj.dimensions.y,obj.dimensions.z)
⋮----
bevel=obj.modifiers.new("DZ_HardSurfaceBevel","BEVEL")
⋮----
# Source assets are already lightweight; only decimate meaningful meshes.
⋮----
dec=obj.modifiers.new("DZ_LOD1","DECIMATE")
⋮----
def export_asset(path: Path, objs)
⋮----
def main()
⋮----
a=parse()
# Import mathutils lazily so the file remains inspectable outside Blender.
⋮----
source=a.source/filename
⋮----
objs=meshes()
⋮----
steel=make_material("DZ_KenneyDarkSteel",(0.045,0.065,0.075),0.68,0.42)
accent=make_material("DZ_KenneySystemAccent",(0.025,0.34,0.46),0.30,0.34,(0.01,0.18,0.28))
```

## File: blender/refine_rex_rifle_attack.py
```python
#!/usr/bin/env python3
"""Refine Rex's generic attack QA action into a clearer rifle-firing motion.

This runs after build_rex_actions.py on the generated .blend. It only replaces
the armature's `attack` action, leaving idle/run/hit/death untouched.
"""
⋮----
def parse_args() -> argparse.Namespace
⋮----
argv = sys.argv
argv = argv[argv.index("--") + 1 :] if "--" in argv else []
p = argparse.ArgumentParser()
⋮----
def find_armature()
⋮----
arms = [o for o in bpy.context.scene.objects if o.type == "ARMATURE"]
⋮----
def zero_pose(arm) -> None
⋮----
def apply_pose(arm, rotations=None, locations=None) -> None
⋮----
rotations = rotations or {}
locations = locations or {}
⋮----
bone = arm.pose.bones[name]
⋮----
def key_pose(arm, frame: int) -> None
⋮----
def rebuild_attack(arm) -> None
⋮----
old = bpy.data.actions.get("attack")
⋮----
action = bpy.data.actions.new("attack")
⋮----
# Stronger phone-scale silhouette: low-ready -> shoulder aim -> recoil -> settle.
# Angles stay below extreme cape-stressing ranges used by early QA versions.
poses = [
⋮----
def main() -> None
⋮----
args = parse_args()
arm = find_armature()
```

## File: blender/render_actor_8dir.py
```python
#!/usr/bin/env python3
"""Blender-side renderer for Deadline Zero actor sprites."""
⋮----
DIRECTIONS = [
DEFAULT_COUNTS = {"idle": 4, "run": 8, "attack": 6, "hit": 3, "death": 8}
⋮----
def parse_args() -> argparse.Namespace
⋮----
argv = sys.argv
argv = argv[argv.index("--") + 1 :] if "--" in argv else []
p = argparse.ArgumentParser()
⋮----
def find_armature()
⋮----
arms = [o for o in bpy.context.scene.objects if o.type == "ARMATURE"]
⋮----
def ensure_camera(args: argparse.Namespace)
⋮----
cam_obj = bpy.data.objects.get("DZ_Camera")
⋮----
data = bpy.data.cameras.new("DZ_Camera")
cam_obj = bpy.data.objects.new("DZ_Camera", data)
⋮----
def look_at(obj, point: Vector)
⋮----
direction = point - obj.location
⋮----
def select_eevee(scene) -> str
⋮----
def configure_scene(args: argparse.Namespace)
⋮----
scene = bpy.context.scene
engine = select_eevee(scene)
⋮----
def ensure_preview_material_and_lights(armature)
⋮----
meshes = [o for o in bpy.context.scene.objects if o.type == "MESH" and any(m.type == "ARMATURE" and m.object == armature for m in o.modifiers)]
fallback = bpy.data.materials.get("DZ_ActorPreview") or bpy.data.materials.new("DZ_ActorPreview")
⋮----
data = bpy.data.lights.new(name, "AREA")
⋮----
obj = bpy.data.objects.new(name, data)
⋮----
def _parse_vec(name: str, default: tuple[float, float, float]) -> Vector
⋮----
raw = os.environ.get(name, "").strip()
⋮----
parts = [float(v) for v in raw.split(",")]
⋮----
def _material(name, color, metallic, roughness, emission=None)
⋮----
mat = bpy.data.materials.get(name) or bpy.data.materials.new(name)
⋮----
bsdf = mat.node_tree.nodes.get("Principled BSDF")
⋮----
slot = bsdf.inputs.get("Emission Color") or bsdf.inputs.get("Emission")
⋮----
strength = bsdf.inputs.get("Emission Strength")
⋮----
def _weapon_cube(name, loc, scale, material)
⋮----
obj = bpy.context.object
⋮----
def attach_configured_weapon(armature)
⋮----
style = os.environ.get("DZ_WEAPON_STYLE", "").strip()
⋮----
bone_name = os.environ.get("DZ_WEAPON_BONE", "").strip()
⋮----
available = ", ".join(b.name for b in armature.data.bones)
⋮----
dark = _material("DZ_Weapon_Gunmetal", (0.018, 0.024, 0.032), .85, .24)
body = _material("DZ_Weapon_Body", (0.035, 0.08, 0.12), .68, .28)
accent = _material("DZ_Weapon_Accent", (0.02, .42, .58), .32, .20, (0.02, .38, .58))
parts = [
⋮----
weapon = bpy.context.object
⋮----
pose_bone = armature.pose.bones[bone_name]
⋮----
grip_world = armature.matrix_world @ pose_bone.matrix.translation
forward = _parse_vec("DZ_WEAPON_FORWARD", (0.0, -1.0, 0.0)).normalized()
offset = _parse_vec("DZ_WEAPON_GRIP_OFFSET", (0.0, 0.0, 0.0))
desired = forward.to_track_quat("X", "Z").to_matrix().to_4x4()
⋮----
def _git_blob_sha(data: bytes) -> str
⋮----
def _download_defensive_prop(work_root: Path) -> Path | None
⋮----
url = os.environ.get("DZ_DEFENSIVE_PROP_URL", "").strip()
⋮----
filename = os.environ.get("DZ_DEFENSIVE_PROP_FILENAME", "").strip() or "defensive-prop.fbx"
out_dir = work_root / "defensive-prop"
⋮----
path = out_dir / filename
⋮----
data = response.read()
⋮----
expected_size = int(os.environ.get("DZ_DEFENSIVE_PROP_SIZE", "0") or 0)
⋮----
expected_blob = os.environ.get("DZ_DEFENSIVE_PROP_BLOB", "").strip()
actual_blob = _git_blob_sha(data)
⋮----
actual_sha256 = hashlib.sha256(data).hexdigest()
expected_sha256 = os.environ.get("DZ_DEFENSIVE_PROP_SHA256", "").strip()
⋮----
report = {
⋮----
def _import_prop(path: Path)
⋮----
before = set(bpy.context.scene.objects)
suffix = path.suffix.lower()
⋮----
imported = [o for o in bpy.context.scene.objects if o not in before]
meshes = [o for o in imported if o.type == "MESH"]
⋮----
prop = bpy.context.object
⋮----
def attach_configured_defensive_prop(armature, work_root: Path)
⋮----
path = _download_defensive_prop(work_root)
⋮----
bone_name = os.environ.get("DZ_DEFENSIVE_PROP_BONE", "").strip()
⋮----
prop = _import_prop(path)
⋮----
# Deterministic readable material. Source geometry remains authoritative while
# avoiding broken external texture references in FBX-only CI renders.
steel = _material("DZ_Shield_Steel", (0.08, 0.13, 0.20), .72, .24)
accent = _material("DZ_Shield_Accent", (0.03, 0.30, 0.48), .45, .22)
⋮----
scale = float(os.environ.get("DZ_DEFENSIVE_PROP_SCALE", "1") or 1.0)
⋮----
forward = _parse_vec("DZ_DEFENSIVE_PROP_FORWARD", (0.0, -1.0, 0.0)).normalized()
offset = _parse_vec("DZ_DEFENSIVE_PROP_GRIP_OFFSET", (0.0, 0.0, 0.0))
rotation = _parse_vec("DZ_DEFENSIVE_PROP_ROTATION", (0.0, 0.0, 0.0))
desired = forward.to_track_quat("Y", "Z").to_matrix().to_4x4()
desired = desired @ Euler(tuple(math.radians(v) for v in rotation), "XYZ").to_matrix().to_4x4()
⋮----
def set_action(armature, action_name: str)
⋮----
action = bpy.data.actions.get(action_name)
⋮----
matches = [a for a in bpy.data.actions if a.name.lower() == action_name.lower()]
⋮----
available = ", ".join(sorted(a.name for a in bpy.data.actions))
⋮----
action = matches[0]
⋮----
def sample_frames(action, wanted: int) -> list[int]
⋮----
span = max(1, end_i - start_i + 1)
⋮----
def main()
⋮----
args = parse_args()
action_map = {"idle": args.idle_action, "run": args.run_action, "attack": args.attack_action, "hit": args.hit_action, "death": args.death_action}
engine = configure_scene(args)
armature = find_armature()
weapon = attach_configured_weapon(armature)
defensive_prop = attach_configured_defensive_prop(armature, args.output.parent)
⋮----
cam = ensure_camera(args)
root = args.output.resolve(); root.mkdir(parents=True, exist_ok=True)
target = Vector((0.0, 0.0, args.target_height))
⋮----
rendered = 0
⋮----
radians = math.radians(degrees)
⋮----
action = set_action(armature, action_map[animation])
frames = sample_frames(action, wanted)
out_dir = root / animation / direction; out_dir.mkdir(parents=True, exist_ok=True)
```

## File: blender/render_art_review.py
```python
#!/usr/bin/env python3
"""Render deterministic review stills (models + one pose per hero clip) with Eevee."""
⋮----
ROOT = Path(__file__).resolve().parents[2]
GEN = ROOT / "godot/assets/generated"
HERO_CLIPS = ["Idle_Gun", "Walk_Gun", "Run_Gun", "Idle", "Run", "Dash", "HitReact", "Death", "Victory"]
⋮----
def parse_args()
⋮----
argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
parser = argparse.ArgumentParser()
⋮----
def setup_scene(engine_override: str)
⋮----
scene = bpy.context.scene
engines = [engine_override] if engine_override else ["BLENDER_EEVEE_NEXT", "BLENDER_EEVEE", "BLENDER_WORKBENCH"]
⋮----
bg = scene.world.node_tree.nodes.get("Background")
⋮----
data = bpy.data.lights.new("ReviewSun", "SUN")
⋮----
light = bpy.data.objects.new(f"ReviewSun{idx}", data)
⋮----
def setup_camera(objs)
⋮----
points = [o.matrix_world @ Vector(corner) for o in objs if o.type == "MESH" for corner in o.bound_box]
⋮----
lo = Vector((min(p.x for p in points), min(p.y for p in points), min(p.z for p in points)))
hi = Vector((max(p.x for p in points), max(p.y for p in points), max(p.z for p in points)))
center = (lo + hi) * 0.5
radius = max((hi - lo).length * 0.5, 0.25)
cam_data = bpy.data.cameras.new("ReviewCam")
⋮----
cam = bpy.data.objects.new("ReviewCam", cam_data)
⋮----
direction = Vector((0.85, -1.5, 0.75)).normalized()
⋮----
def render_one(glb: Path, out_png: Path, clip: str | None, engine: str)
⋮----
arm = next((o for o in bpy.data.objects if o.type == "ARMATURE"), None)
action = bpy.data.actions.get(clip)
⋮----
def main()
⋮----
args = parse_args()
out_dir = ROOT / args.out
targets = sorted(p for sub in ("actors", "weapons", "enemies", "pickups") for p in (GEN / sub).glob("*.glb"))
⋮----
targets = [p for p in targets if args.only in p.name]
⋮----
glb = GEN / "actors" / f"dz_{hero}_v2.glb"
```

## File: blender/repair_rex_weights.py
```python
#!/usr/bin/env python3
"""Repair Rex auto-rig weight leaks before animation rendering.

Rex is exported as a triangle-soup style mesh, so topology-based cape isolation
is unreliable. The repair therefore combines two deterministic spatial gates:
1. remove arm weights from central vertices far from the arm chain;
2. lock the back-central cape slab to torso bones so shoulder motion cannot
   stretch it into the arms.
"""
⋮----
ARM_CHAINS = {
TORSO_BONES = ["Pelvis", "Spine1", "Spine2", "Spine3", "Neck"]
⋮----
def parse_args() -> argparse.Namespace
⋮----
argv = sys.argv
argv = argv[argv.index("--") + 1 :] if "--" in argv else []
p = argparse.ArgumentParser()
⋮----
def reset_scene() -> None
⋮----
def import_asset(path: Path) -> None
⋮----
suffix = path.suffix.lower()
⋮----
def get_armature_and_meshes()
⋮----
arms = [o for o in bpy.context.scene.objects if o.type == "ARMATURE"]
⋮----
arm = arms[0]
meshes = [
⋮----
def world_bounds(meshes)
⋮----
pts = [obj.matrix_world @ Vector(c) for obj in meshes for c in obj.bound_box]
lo = Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts)))
hi = Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts)))
⋮----
def segment_distance(p: Vector, a: Vector, b: Vector) -> float
⋮----
ab = b - a
denom = ab.length_squared
⋮----
t = max(0.0, min(1.0, (p - a).dot(ab) / denom))
⋮----
def bone_segment_world(arm, name: str)
⋮----
bone = arm.data.bones.get(name)
⋮----
def chain_distance(p: Vector, arm, names: list[str]) -> float
⋮----
vals = []
⋮----
seg = bone_segment_world(arm, name)
⋮----
def nearest_torso_bone(p: Vector, arm) -> str
⋮----
best_name = None
best_dist = math.inf
⋮----
d = segment_distance(p, seg[0], seg[1])
⋮----
def group_weight(vertex, group_index: int) -> float
⋮----
def ensure_group(obj, name: str)
⋮----
def replace_all_weights(obj, vertex, target_group) -> None
⋮----
def repair_mesh(obj, arm, global_lo, global_hi, args)
⋮----
height = global_hi.z - global_lo.z
width = global_hi.x - global_lo.x
depth = global_hi.y - global_lo.y
center_x = (global_lo.x + global_hi.x) * 0.5
center_y = (global_lo.y + global_hi.y) * 0.5
arm_limit = height * args.arm_distance
central_limit = width * args.central_x
cape_x_limit = width * args.cape_half_width
cape_y_cut = center_y + depth * args.cape_back
⋮----
arm_groups = {
torso_groups = {
⋮----
changed_vertices = set()
removed_weight = 0.0
suspicious_before = 0
cross_side_removed = 0.0
⋮----
# Pass 1: remove obvious arm influence leaks.
⋮----
p = obj.matrix_world @ v.co
x_rel = p.x - center_x
⋮----
entries = [(n, g) for n, g in arm_groups[side] if g is not None]
weights = [(n, g, group_weight(v, g.index)) for n, g in entries]
total_arm = sum(w for _, _, w in weights)
⋮----
d_arm = chain_distance(p, arm, names)
wrong_side = (side == "L" and x_rel < -central_limit) or (side == "R" and x_rel > central_limit)
leak = d_arm > arm_limit and abs(x_rel) <= central_limit
⋮----
target = torso_groups[nearest_torso_bone(p, arm)]
transfer = 0.0
⋮----
existing = group_weight(v, target.index)
⋮----
# Pass 2: Rex's cape is a back-central slab. Lock it to the torso so arm
# bones cannot pull cape triangles outward. Limit the vertical range to
# below the helmet and above the boots.
cape_vertices = 0
⋮----
z_norm = (p.z - global_lo.z) / height
⋮----
target_name = nearest_torso_bone(p, arm)
⋮----
# Normalize edited non-cape vertices. Cape vertices are already exactly 1.
⋮----
v = obj.data.vertices[vidx]
weighted = [(g.group, g.weight) for g in v.groups if g.weight > 0]
total = sum(w for _, w in weighted)
⋮----
suspicious_after = 0
⋮----
total = sum(
⋮----
def export_glb(path: Path) -> None
⋮----
def main() -> None
⋮----
args = parse_args()
⋮----
reports = [repair_mesh(m, arm, lo, hi, args) for m in meshes]
residual = sum(r["suspicious_after"] for r in reports)
payload = {
```

## File: blender/retarget_ual2_selected.py
```python
#!/usr/bin/env python3
"""Retarget selected CC0 UAL2 mocap clips onto an MPFB2 survivor blend.

Selected clips: Hit_Knockback -> HitReact, Shield_Dash -> Dash, Yes -> Victory.
Keeps authored Idle_Gun/Run_Gun/Walk_Gun/Death for weapon locomotion.
Run:
  blender -b --factory-startup -P tools/blender/retarget_ual2_selected.py -- \
    --hero rook --source "/opt/data/tools/ual2/Universal Animation Library 2[Standard]/Unreal-Godot/UAL2_Standard.glb"
"""
⋮----
ROOT = Path(__file__).resolve().parents[2]
BONE_MAP = {
PICK = {"Hit_Knockback": "HitReact", "Shield_Dash": "Dash", "Yes": "Victory"}
⋮----
def main() -> None
⋮----
argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
parser = argparse.ArgumentParser()
⋮----
args = parser.parse_args(argv)
blend = ROOT / f"art_sources/characters_v2/survivor_{args.hero}.blend"
⋮----
rig = next((o for o in bpy.data.objects if o.type == "ARMATURE"), None)
⋮----
bone_names = {b.name for b in rig.data.bones}
before_objects = set(bpy.data.objects.keys())
before_actions = set(bpy.data.actions.keys())
⋮----
imported = [o for o in bpy.data.objects if o.name not in before_objects]
source_actions = {a.name: a for a in bpy.data.actions if a.name not in before_actions}
copied = []
⋮----
action = source_actions.get(source_name)
⋮----
clip = action.copy()
⋮----
path = fc.data_path
⋮----
bone = path.split('"')[1]
mapped = BONE_MAP.get(bone)
⋮----
mapped = bone
⋮----
track = rig.animation_data.nla_tracks.new()
⋮----
strip = track.strips.new(target_name, 0, clip)
```

## File: blender/retarget_v2_animations.py
```python
#!/usr/bin/env python3
"""Copy the Quaternius zombie-apocalypse actions onto the MPFB2 survivor rig.

Run:
  LD_LIBRARY_PATH=/opt/data/tools/blender/libs/usr/lib/x86_64-linux-gnu:/opt/data/tools/blender \
    /opt/data/tools/blender/blender -b --factory-startup -P tools/blender/retarget_v2_animations.py
"""
⋮----
ROOT = Path(__file__).resolve().parents[2]
BLEND = ROOT / "art_sources/characters_v2/survivor_rook.blend"
SRC = ROOT / "godot/assets/third_party/quaternius/zombie_apocalypse/player_matt.gltf"
⋮----
def main() -> None
⋮----
rig = next((o for o in bpy.data.objects if o.type == "ARMATURE"), None)
⋮----
before_objects = set(bpy.data.objects.keys())
before_actions = set(bpy.data.actions.keys())
⋮----
imported = [o for o in bpy.data.objects if o.name not in before_objects]
source_actions = [a for a in bpy.data.actions if a.name not in before_actions]
⋮----
bone_names = {b.name for b in rig.data.bones}
bone_map = {
copied = []
⋮----
original_name = action.name
clip = action.copy()
⋮----
path = fc.data_path
⋮----
bone = path.split('"')[1]
⋮----
mapped = bone_map.get(bone)
⋮----
# Remove the imported duplicate action so the copy can reclaim the
# original clip name (otherwise glTF exports Idle_Gun.001 etc.).
⋮----
track = rig.animation_data.nla_tracks.new()
⋮----
strip = track.strips.new(original_name, 0, clip)
⋮----
# Remove imported source objects so only the v2 survivor is exported.
```

## File: blender/style_rex_materials.py
```python
#!/usr/bin/env python3
"""Apply a deterministic phone-scale Rex palette to an imported rigged actor.

The Meshy Lite source has no UV/material data. This pass therefore uses narrow,
stable spatial regions rather than broad body bands. The goal is readability at
96px: dark navy/black armor as the dominant mass, a small cyan visor/energy cue,
very restrained orange accents, and a dark cape. No geometry or weights change.
"""
⋮----
def parse()
⋮----
a=sys.argv; a=a[a.index('--')+1:] if '--' in a else []
p=argparse.ArgumentParser()
⋮----
def mat(name,color,metallic=.0,rough=.5,emit=None,emit_strength=.0)
⋮----
m=bpy.data.materials.new(name)
⋮----
bs=m.node_tree.nodes.get('Principled BSDF')
⋮----
def main()
⋮----
a=parse()
⋮----
meshes=[o for o in bpy.context.scene.objects if o.type=='MESH' and any(x.type=='ARMATURE' for x in o.modifiers)]
⋮----
mats=[
⋮----
pts=[o.matrix_world@Vector(c) for c in o.bound_box]
lo=Vector(tuple(min(p[i] for p in pts) for i in range(3)))
hi=Vector(tuple(max(p[i] for p in pts) for i in range(3)))
h=hi.z-lo.z; w=hi.x-lo.x; d=hi.y-lo.y
cx=(lo.x+hi.x)/2; cy=(lo.y+hi.y)/2
⋮----
p=o.matrix_world@poly.center
zn=(p.z-lo.z)/h
xn=abs(p.x-cx)/w
yn=(p.y-cy)/d
idx=0
⋮----
# Cape: keep it darker than the armor but not pitch black.
⋮----
idx=2
# Cyan visor: deliberately narrow, front-most and high on the helmet.
⋮----
idx=3
# Small chest energy marker only; avoid turning the breastplate white/cyan.
⋮----
# Restrained orange: tiny outer-shoulder tabs and shin tabs on the front half.
⋮----
idx=4
# Dark undersuit/joints: elbows, inner legs, waist gaps.
⋮----
idx=1
```

## File: blender/validate_rex_weapon_visibility.py
```python
#!/usr/bin/env python3
"""Validate that Rex's separate rifle is actually visible in sprite camera views.

Run inside Blender on the animated .blend after the rifle has been attached.
The check projects the rifle's evaluated mesh into the same orthographic camera
used by render_actor_8dir.py and verifies that representative poses keep a
meaningful weapon footprint on canvas. This catches successful-but-invisible
bone attachments before spending time judging 232 flattened PNGs manually.
"""
⋮----
DIRECTIONS = [
ANIMATIONS = ("idle", "run", "attack", "hit", "death")
⋮----
def parse_args() -> argparse.Namespace
⋮----
argv = sys.argv
argv = argv[argv.index("--") + 1 :] if "--" in argv else []
p = argparse.ArgumentParser()
⋮----
def find_armature()
⋮----
arms = [o for o in bpy.context.scene.objects if o.type == "ARMATURE"]
⋮----
def find_rifle()
⋮----
exact = bpy.data.objects.get("Rex_Rifle")
⋮----
matches = [o for o in bpy.context.scene.objects if o.type == "MESH" and "rifle" in o.name.lower()]
⋮----
def ensure_camera(args: argparse.Namespace)
⋮----
cam = bpy.data.objects.get("DZ_Camera")
⋮----
data = bpy.data.cameras.new("DZ_Camera")
cam = bpy.data.objects.new("DZ_Camera", data)
⋮----
def look_at(obj, point: Vector) -> None
⋮----
direction = point - obj.location
⋮----
def set_action(armature, name: str)
⋮----
action = bpy.data.actions.get(name)
⋮----
matches = [a for a in bpy.data.actions if a.name.lower() == name.lower()]
⋮----
action = matches[0]
⋮----
def representative_frame(action) -> int
⋮----
def projected_metrics(scene, cam, obj, size: int)
⋮----
depsgraph = bpy.context.evaluated_depsgraph_get()
evaluated = obj.evaluated_get(depsgraph)
mesh = evaluated.to_mesh()
⋮----
coords = []
⋮----
world = evaluated.matrix_world @ vertex.co
ndc = world_to_camera_view(scene, cam, world)
⋮----
xs = [p[0] for p in coords]
ys = [p[1] for p in coords]
visible = [p for p in coords if 0.0 <= p[0] <= 1.0 and 0.0 <= p[1] <= 1.0 and p[2] >= 0.0]
width = max(xs) - min(xs)
height = max(ys) - min(ys)
⋮----
def main() -> None
⋮----
args = parse_args()
scene = bpy.context.scene
⋮----
arm = find_armature()
rifle = find_rifle()
cam = ensure_camera(args)
target = Vector((0.0, 0.0, args.target_height))
⋮----
samples = []
failures = []
⋮----
radians = math.radians(degrees)
⋮----
action = set_action(arm, animation)
frame = representative_frame(action)
⋮----
metrics = projected_metrics(scene, cam, rifle, args.size)
ok = (
sample = {
⋮----
report = {
```

## File: blender/validate_rig.py
```python
#!/usr/bin/env python3
"""Validate a rigged Rex asset in headless Blender and render neutral previews."""
⋮----
def parse_args() -> argparse.Namespace
⋮----
argv = sys.argv
argv = argv[argv.index("--") + 1 :] if "--" in argv else []
p = argparse.ArgumentParser()
⋮----
def reset_scene() -> None
⋮----
def import_asset(path: Path) -> None
⋮----
suffix = path.suffix.lower()
⋮----
def world_bounds(meshes)
⋮----
points = [obj.matrix_world @ Vector(corner) for obj in meshes for corner in obj.bound_box]
mins = Vector((min(p.x for p in points), min(p.y for p in points), min(p.z for p in points)))
maxs = Vector((max(p.x for p in points), max(p.y for p in points), max(p.z for p in points)))
⋮----
def look_at(obj, target: Vector) -> None
⋮----
def ensure_material(meshes) -> None
⋮----
fallback = bpy.data.materials.get("DZ_RigPreview") or bpy.data.materials.new("DZ_RigPreview")
⋮----
def add_area(name: str, location: Vector, energy: float, size: float, target: Vector)
⋮----
data = bpy.data.lights.new(name, "AREA")
⋮----
obj = bpy.data.objects.new(name, data)
⋮----
def select_eevee_engine(scene) -> str
⋮----
def render_previews(meshes, output: Path, size: int) -> tuple[list[str], str]
⋮----
scene = bpy.context.scene
engine = select_eevee_engine(scene)
⋮----
center = (mins + maxs) * 0.5
height = max(0.01, maxs.z - mins.z)
radius = max(maxs.x - mins.x, maxs.y - mins.y, height) * 1.8
⋮----
cam_data = bpy.data.cameras.new("DZ_RigValidationCamera")
⋮----
cam = bpy.data.objects.new("DZ_RigValidationCamera", cam_data)
⋮----
preview_dir = output / "preview"
⋮----
results = []
⋮----
angle = math.radians(degrees)
⋮----
path = preview_dir / f"rex_{name}.png"
⋮----
def main() -> None
⋮----
args = parse_args()
⋮----
all_meshes = [o for o in bpy.context.scene.objects if o.type == "MESH"]
armatures = [o for o in bpy.context.scene.objects if o.type == "ARMATURE"]
⋮----
armature = armatures[0]
# GLTF import may create editor-only custom-shape meshes for bones. They are
# not Rex geometry. Validate and render only meshes actually deformed by the
# single imported armature.
meshes = [
⋮----
bones = list(armature.data.bones)
triangles = 0
total_vertices = 0
weighted_vertices = 0
vertex_groups = 0
⋮----
ratio = weighted_vertices / total_vertices if total_vertices else 0.0
⋮----
report = {
report_path = args.output / "rig-report.json"
```

## File: environment/candidate_utils.py
```python
"""Shared deterministic finishing helpers for environment candidate generators."""
⋮----
def make_tileable_edges(image: Image.Image, band: int = 24) -> Image.Image
⋮----
"""Mirror-average opposite edge bands so repeated floor tiles join cleanly.

    The operation preserves the interior material treatment while making both
    sides of each seam share the same pixel band. This is deterministic and is
    intentionally applied only to opaque floor candidates.
    """
out = image.convert("RGBA").copy()
⋮----
px = out.load()
⋮----
# Pair left/right edge bands. Repeated tiles then meet with mirrored,
# identical neighborhoods rather than merely matching the outermost pixel.
⋮----
left = px[i, y]
right = px[width - 1 - i, y]
avg = tuple((left[c] + right[c]) // 2 for c in range(4))
⋮----
# Pair top/bottom after horizontal reconciliation so corners also agree.
⋮----
top = px[x, i]
bottom = px[x, height - 1 - i]
avg = tuple((top[c] + bottom[c]) // 2 for c in range(4))
```

## File: environment/generate_cinder_foundry_candidate.py
```python
#!/usr/bin/env python3
"""Generate deterministic Cinder Foundry environment candidate masters.

These are authored procedural candidates, not final release art.
"""
⋮----
SIZE=512
SLOTS=(
BLACK=(20,22,23,255); STEEL=(48,49,47,255); STEEL2=(70,68,62,255)
CERAMIC=(108,94,78,255); ASH=(64,60,54,255); ORANGE=(238,96,22,255)
HOT=(255,151,42,255); RED=(152,42,25,255)
⋮----
def transparent(): return Image.new("RGBA",(SIZE,SIZE),(0,0,0,0))
def clamp(v): return 0 if v<0 else 255 if v>255 else int(v)
⋮----
def noise(base,seed,strength=12)
⋮----
rnd=random.Random(seed); img=Image.new("RGBA",(SIZE,SIZE)); px=img.load()
⋮----
n=(math.sin(x*.075+rnd.random()*.02)+math.cos(y*.061))*strength*.32+rnd.uniform(-strength,strength)
⋮----
def seams(img,spacing=128,hot=False)
⋮----
d=ImageDraw.Draw(img,"RGBA")
⋮----
def scuffs(img,seed,count=60)
⋮----
d=ImageDraw.Draw(img,"RGBA"); rnd=random.Random(seed)
⋮----
x,y=rnd.randrange(SIZE),rnd.randrange(SIZE); l=rnd.randrange(8,55); a=rnd.random()*math.tau
⋮----
def finish(img,slot,seed)
⋮----
img=img.convert("RGBA")
⋮----
img=ImageEnhance.Contrast(img).enhance(1.12)
img=ImageEnhance.Sharpness(img).enhance(1.22)
⋮----
alpha=img.getchannel("A")
shadow=Image.new("RGBA",img.size,(0,0,0,0)); sm=alpha.filter(ImageFilter.GaussianBlur(12))
shifted=Image.new("L",img.size,0); shifted.paste(sm,(10,14)); shadow.putalpha(shifted.point(lambda p:int(p*.36)))
out=Image.alpha_composite(shadow,img)
edge=ImageChops.subtract(alpha,alpha.filter(ImageFilter.MinFilter(7)))
hi=Image.new("RGBA",img.size,(208,169,115,0)); hi.putalpha(edge.point(lambda p:int(p*.30)))
out=Image.alpha_composite(out,hi)
⋮----
def floor_a()
⋮----
img=noise((42,43,40,255),101,13); seams(img,128); scuffs(img,102)
⋮----
def floor_b()
⋮----
img=noise((34,35,34,255),111,10); seams(img,96)
⋮----
def floor_c()
⋮----
img=noise((53,49,43,255),121,14); seams(img,160)
d=ImageDraw.Draw(img,"RGBA"); rnd=random.Random(122)
⋮----
x,y=rnd.randrange(SIZE),rnd.randrange(SIZE); r=rnd.randrange(8,28)
⋮----
def floor_hazard()
⋮----
img=noise((28,29,28,255),131,10); seams(img,128)
⋮----
def lava_crack()
⋮----
img=transparent(); d=ImageDraw.Draw(img,"RGBA"); rnd=random.Random(141); o=(256,256)
⋮----
pts=[o]; a=b*math.tau/10+rnd.uniform(-.18,.18)
⋮----
r=s*rnd.randrange(22,32); pts.append((o[0]+math.cos(a)*r+rnd.uniform(-12,12),o[1]+math.sin(a)*r+rnd.uniform(-12,12)))
⋮----
def blood()
⋮----
img=transparent(); d=ImageDraw.Draw(img,"RGBA"); rnd=random.Random(151)
⋮----
def scorch()
⋮----
img=transparent(); d=ImageDraw.Draw(img,"RGBA")
⋮----
def shadowed(box,fill,outline=(150,112,74,255),radius=24)
⋮----
img=transparent(); x0,y0,x1,y1=box
sh=transparent(); sd=ImageDraw.Draw(sh,"RGBA"); sd.rounded_rectangle((x0+15,y0+18,x1+18,y1+22),radius=radius,fill=(0,0,0,125))
img=Image.alpha_composite(img,sh.filter(ImageFilter.GaussianBlur(10)))
d=ImageDraw.Draw(img,"RGBA"); d.rounded_rectangle(box,radius=radius,fill=fill,outline=outline,width=8)
⋮----
def barrier()
⋮----
img=shadowed((70,164,442,334),(49,45,40,255)); d=ImageDraw.Draw(img,"RGBA")
⋮----
def debris(seed,slag=False)
⋮----
img=transparent(); d=ImageDraw.Draw(img,"RGBA"); rnd=random.Random(seed)
⋮----
cx,cy=rnd.randrange(110,402),rnd.randrange(120,392); r=rnd.randrange(14,44)
pts=[(cx+math.cos(k*math.tau/5)*r*rnd.uniform(.6,1.2),cy+math.sin(k*math.tau/5)*r*rnd.uniform(.6,1.2)) for k in range(5)]
⋮----
def wall(seed,hotpanel=False)
⋮----
img=shadowed((56,112,456,378),(49,46,42,255)); d=ImageDraw.Draw(img,"RGBA")
⋮----
def crate()
⋮----
img=shadowed((116,110,396,386),(63,58,50,255)); d=ImageDraw.Draw(img,"RGBA")
⋮----
def beacon()
⋮----
img=transparent()
glow=transparent(); gd=ImageDraw.Draw(glow,"RGBA")
⋮----
img=Image.alpha_composite(img,glow.filter(ImageFilter.GaussianBlur(10)))
d=ImageDraw.Draw(img,"RGBA"); d.ellipse((145,135,367,357),fill=(28,27,25,240),outline=(118,94,68,255),width=9)
⋮----
GENERATORS={
⋮----
def main()
⋮----
p=argparse.ArgumentParser(); p.add_argument("--output",type=Path,default=Path("art_sources/environment/cinder_foundry")); p.add_argument("--manifest",type=Path,default=Path("art_sources/environment/cinder_foundry/candidate-manifest.json")); a=p.parse_args()
a.output.mkdir(parents=True,exist_ok=True); assets=[]
⋮----
path=a.output/(slot+".png"); path.parent.mkdir(parents=True,exist_ok=True)
img=finish(GENERATORS[slot](),slot,2000+i*101); img.save(path,"PNG",optimize=True); assets.append(str(path).replace("\\","/"))
manifest={"schema":1,"biome":"cinder_foundry","stage":"procedural-authored-candidate-v1","production_ready":False,"visual_qa_pass":False,"generator":"tools/environment/generate_cinder_foundry_candidate.py","master_size":[512,512],"asset_count":14,"assets":assets,"notes":"Distinct blackened-steel/ceramic/slag candidate. Not FINAL until premium visual QA."}
⋮----
# Regeneration trigger: seam-safe floor masters.
```

## File: environment/generate_cryo_vault_candidate.py
```python
#!/usr/bin/env python3
"""Generate deterministic Cryo Vault environment candidate masters."""
⋮----
SIZE=512
SLOTS=("floor/concrete_a","floor/concrete_b","floor/concrete_c","floor/hazard_a",
NAVY=(20,31,43,255); STEEL=(56,72,84,255); STEEL2=(82,99,111,255)
ICE=(156,222,238,255); ICE2=(98,180,207,255); WHITE=(220,242,246,255); BLOOD=(80,16,24,255)
⋮----
def clamp(v): return 0 if v<0 else 255 if v>255 else int(v)
def transparent(): return Image.new("RGBA",(SIZE,SIZE),(0,0,0,0))
def noise(base,seed,strength=10)
⋮----
rnd=random.Random(seed); im=Image.new("RGBA",(SIZE,SIZE)); px=im.load()
⋮----
n=(math.sin(x*.051)+math.cos(y*.047))*strength*.25+rnd.uniform(-strength,strength)
⋮----
def panels(im,spacing=128)
⋮----
d=ImageDraw.Draw(im,"RGBA")
⋮----
def frost(im,seed,count=26)
⋮----
overlay=transparent(); d=ImageDraw.Draw(overlay,"RGBA"); rnd=random.Random(seed)
⋮----
def finish(im,slot)
⋮----
im=im.convert("RGBA")
⋮----
im=ImageEnhance.Contrast(im).enhance(1.08); im=ImageEnhance.Sharpness(im).enhance(1.18); im.putalpha(Image.new("L",im.size,255)); return make_tileable_edges(im)
a=im.getchannel("A"); shadow=Image.new("RGBA",im.size,(0,0,0,0)); sm=a.filter(ImageFilter.GaussianBlur(12)); shifted=Image.new("L",im.size,0); shifted.paste(sm,(10,14)); shadow.putalpha(shifted.point(lambda p:int(p*.30)))
out=Image.alpha_composite(shadow,im); inner=ImageChops.subtract(a,a.filter(ImageFilter.MinFilter(7))); hi=Image.new("RGBA",im.size,(220,245,250,0)); hi.putalpha(inner.point(lambda p:int(p*.26))); return ImageEnhance.Sharpness(Image.alpha_composite(out,hi)).enhance(1.24)
⋮----
def floor_a()
⋮----
im=noise((43,58,70,255),301,9); panels(im,128); frost(im,302,20); return im
def floor_b()
⋮----
im=noise((35,49,62,255),311,9); panels(im,96); d=ImageDraw.Draw(im,"RGBA")
⋮----
def floor_c()
⋮----
im=noise((50,62,71,255),321,10); panels(im,160); frost(im,322,32); return im
def floor_hazard()
⋮----
im=noise((30,43,55,255),331,8); panels(im,128); d=ImageDraw.Draw(im,"RGBA")
⋮----
def ice_crack()
⋮----
im=transparent(); d=ImageDraw.Draw(im,"RGBA"); rnd=random.Random(341); o=(256,256)
⋮----
pts=[o]; ang=b*math.tau/12+rnd.uniform(-.16,.16)
⋮----
r=s*rnd.randrange(18,30); pts.append((o[0]+math.cos(ang)*r+rnd.uniform(-9,9),o[1]+math.sin(ang)*r+rnd.uniform(-9,9)))
⋮----
def blood()
⋮----
im=transparent(); d=ImageDraw.Draw(im,"RGBA"); rnd=random.Random(351)
⋮----
def scorch()
⋮----
im=transparent(); d=ImageDraw.Draw(im,"RGBA")
⋮----
def framed(box,fill,outline=STEEL2,radius=22)
⋮----
im=transparent(); x0,y0,x1,y1=box; sh=transparent(); sd=ImageDraw.Draw(sh,"RGBA"); sd.rounded_rectangle((x0+12,y0+16,x1+16,y1+20),radius=radius,fill=(0,0,0,105)); im=Image.alpha_composite(im,sh.filter(ImageFilter.GaussianBlur(9))); d=ImageDraw.Draw(im,"RGBA"); d.rounded_rectangle(box,radius=radius,fill=fill,outline=outline,width=7); return im
def barrier()
⋮----
im=framed((72,166,440,334),(54,68,79,255)); d=ImageDraw.Draw(im,"RGBA"); d.rectangle((108,194,404,302),fill=(31,45,57,255),outline=(90,112,124,255),width=4)
⋮----
def debris(seed,icy=False)
⋮----
im=transparent(); d=ImageDraw.Draw(im,"RGBA"); rnd=random.Random(seed)
⋮----
cx,cy=rnd.randrange(110,402),rnd.randrange(120,392); r=rnd.randrange(14,42); pts=[(cx+math.cos(k*math.tau/6)*r*rnd.uniform(.6,1.2),cy+math.sin(k*math.tau/6)*r*rnd.uniform(.6,1.2)) for k in range(6)]; d.polygon(pts,fill=((58,78,90,255) if icy else (62,70,76,255)),outline=(20,29,36,230))
⋮----
def wall(seed,frosted=False)
⋮----
im=framed((58,112,454,378),(55,67,77,255)); d=ImageDraw.Draw(im,"RGBA"); d.rectangle((90,145,422,342),fill=(28,41,52,255),outline=(94,116,128,255),width=4)
⋮----
def crate()
⋮----
im=framed((118,112,394,386),(66,79,87,255)); d=ImageDraw.Draw(im,"RGBA"); d.rectangle((146,142,366,354),fill=(36,50,59,255),outline=(102,124,133,255),width=4); d.line((152,148,360,348),fill=(156,184,190,130),width=8); d.line((360,148,152,348),fill=(156,184,190,130),width=8); d.rectangle((218,217,294,277),fill=(49,92,108,230),outline=ICE,width=3); return im
def beacon()
⋮----
im=transparent(); glow=transparent(); gd=ImageDraw.Draw(glow,"RGBA")
⋮----
im=Image.alpha_composite(im,glow.filter(ImageFilter.GaussianBlur(10))); d=ImageDraw.Draw(im,"RGBA"); d.ellipse((146,136,366,356),fill=(38,52,61,245),outline=(105,129,141,255),width=8); d.ellipse((184,174,328,318),fill=(42,77,91,255),outline=ICE,width=5); d.ellipse((222,212,290,280),fill=(111,202,224,255),outline=WHITE,width=4); return im
⋮----
GEN={"floor/concrete_a":floor_a,"floor/concrete_b":floor_b,"floor/concrete_c":floor_c,"floor/hazard_a":floor_hazard,
⋮----
def main()
⋮----
p=argparse.ArgumentParser(); p.add_argument("--output",type=Path,default=Path("art_sources/environment/cryo_vault")); p.add_argument("--manifest",type=Path,default=Path("art_sources/environment/cryo_vault/candidate-manifest.json")); a=p.parse_args(); a.output.mkdir(parents=True,exist_ok=True); assets=[]
⋮----
path=a.output/(slot+".png"); path.parent.mkdir(parents=True,exist_ok=True); finish(GEN[slot](),slot).save(path,"PNG",optimize=True); assets.append(str(path).replace("\\","/"))
m={"schema":1,"biome":"cryo_vault","stage":"procedural-authored-candidate-v1","production_ready":False,"visual_qa_pass":False,"generator":"tools/environment/generate_cryo_vault_candidate.py","master_size":[512,512],"asset_count":14,"assets":assets,"notes":"Cryogenic-facility candidate with frost and restrained white-blue accents. Not FINAL until premium visual QA."}
⋮----
# Regeneration trigger: seam-safe floor masters.
```

## File: environment/generate_cryogenic_depths_candidate.py
```python
#!/usr/bin/env python3
"""Generate deterministic Cryogenic Depths environment candidate masters."""
⋮----
SIZE=512
SLOTS=("floor/concrete_a","floor/concrete_b","floor/concrete_c","floor/hazard_a",
ABYSS=(8,22,31,255); STEEL=(34,58,67,255); STEEL2=(52,86,96,255)
TEAL=(45,182,185,255); CYAN=(93,222,231,255); ICE=(180,246,248,255); BLOOD=(64,12,24,255)
⋮----
def clamp(v): return 0 if v<0 else 255 if v>255 else int(v)
def transparent(): return Image.new("RGBA",(SIZE,SIZE),(0,0,0,0))
def noise(base,seed,strength=9)
⋮----
rnd=random.Random(seed); im=Image.new("RGBA",(SIZE,SIZE)); px=im.load()
⋮----
n=(math.sin(x*.038+p1)+math.cos(y*.043+p2))*strength*.35+rnd.uniform(-strength,strength)
⋮----
def seams(im,spacing=128)
⋮----
d=ImageDraw.Draw(im,"RGBA")
⋮----
def frost(im,seed,count=30)
⋮----
overlay=transparent(); d=ImageDraw.Draw(overlay,"RGBA"); rnd=random.Random(seed)
⋮----
def finish(im,slot)
⋮----
im=im.convert("RGBA")
⋮----
im=ImageEnhance.Contrast(im).enhance(1.10)
im=ImageEnhance.Sharpness(im).enhance(1.18)
⋮----
a=im.getchannel("A")
sh=Image.new("RGBA",im.size,(0,0,0,0))
sm=a.filter(ImageFilter.GaussianBlur(13))
shifted=Image.new("L",im.size,0); shifted.paste(sm,(11,15))
⋮----
out=Image.alpha_composite(sh,im)
edge=ImageChops.subtract(a,a.filter(ImageFilter.MinFilter(7)))
hi=Image.new("RGBA",im.size,(160,244,246,0))
⋮----
def floor_a()
⋮----
im=noise((24,45,54,255),401); seams(im,128); frost(im,402,26)
⋮----
def floor_b()
⋮----
im=noise((17,38,48,255),411); seams(im,96); frost(im,412,20)
⋮----
def floor_c()
⋮----
im=noise((29,53,62,255),421); seams(im,160); frost(im,422,38); return im
def floor_hazard()
⋮----
im=noise((13,31,41,255),431); seams(im,128); d=ImageDraw.Draw(im,"RGBA")
⋮----
def crack()
⋮----
im=transparent(); d=ImageDraw.Draw(im,"RGBA"); rnd=random.Random(441); o=(256,256)
⋮----
pts=[o]; ang=b*math.tau/14+rnd.uniform(-.15,.15)
⋮----
r=s*rnd.randrange(17,28)
⋮----
def blood()
⋮----
im=transparent(); d=ImageDraw.Draw(im,"RGBA"); rnd=random.Random(451)
⋮----
def scorch()
⋮----
im=transparent(); d=ImageDraw.Draw(im,"RGBA")
⋮----
def framed(box,fill,outline=STEEL2,radius=22)
⋮----
im=transparent(); x0,y0,x1,y1=box
sh=transparent(); sd=ImageDraw.Draw(sh,"RGBA")
⋮----
im=Image.alpha_composite(im,sh.filter(ImageFilter.GaussianBlur(10)))
⋮----
def barrier()
⋮----
im=framed((70,166,442,334),(31,55,63,255)); d=ImageDraw.Draw(im,"RGBA")
⋮----
def debris(seed,crystal=False)
⋮----
im=transparent(); d=ImageDraw.Draw(im,"RGBA"); rnd=random.Random(seed)
⋮----
cx,cy=rnd.randrange(110,402),rnd.randrange(120,392); r=rnd.randrange(14,42)
pts=[(cx+math.cos(k*math.tau/6)*r*rnd.uniform(.6,1.2),cy+math.sin(k*math.tau/6)*r*rnd.uniform(.6,1.2)) for k in range(6)]
⋮----
def wall(seed,window=False)
⋮----
im=framed((58,112,454,378),(35,58,66,255)); d=ImageDraw.Draw(im,"RGBA")
⋮----
def crate()
⋮----
im=framed((118,112,394,386),(45,66,71,255)); d=ImageDraw.Draw(im,"RGBA")
⋮----
def beacon()
⋮----
im=transparent(); glow=transparent(); gd=ImageDraw.Draw(glow,"RGBA")
⋮----
im=Image.alpha_composite(im,glow.filter(ImageFilter.GaussianBlur(10)))
⋮----
GEN={"floor/concrete_a":floor_a,"floor/concrete_b":floor_b,"floor/concrete_c":floor_c,"floor/hazard_a":floor_hazard,
⋮----
def main()
⋮----
p=argparse.ArgumentParser()
⋮----
a=p.parse_args(); a.output.mkdir(parents=True,exist_ok=True); assets=[]
⋮----
path=a.output/(slot+".png"); path.parent.mkdir(parents=True,exist_ok=True)
⋮----
m={"schema":1,"biome":"cryogenic_depths","stage":"procedural-authored-candidate-v1","production_ready":False,
⋮----
# Deterministic by design: reruns must not mutate approved candidate masters.
⋮----
# Regeneration trigger: seam-safe floor masters.
⋮----
# Regeneration trigger: translucent frost correction.
```

## File: environment/generate_null_sector_candidate.py
```python
#!/usr/bin/env python3
"""Generate deterministic Null Sector environment candidate masters.

Authored procedural candidate only; never marks assets production-ready.
"""
⋮----
SIZE=512
SLOTS=(
BLACK=(11,13,18,255); ALLOY=(28,31,39,255); ALLOY2=(40,44,55,255)
VIOLET=(137,72,220,255); VIOLET2=(83,42,145,255); CYAN=(63,202,226,255); PALE=(130,149,170,255)
⋮----
def clamp(v): return 0 if v<0 else 255 if v>255 else int(v)
def transparent(): return Image.new("RGBA",(SIZE,SIZE),(0,0,0,0))
def noise(base,seed,strength=9)
⋮----
rnd=random.Random(seed); im=Image.new("RGBA",(SIZE,SIZE)); px=im.load()
⋮----
n=(math.sin(x*.049+p1)+math.cos(y*.057+p2))*strength*.28+rnd.uniform(-strength,strength)
⋮----
def panel(img,spacing=128,diag=False)
⋮----
d=ImageDraw.Draw(img,"RGBA")
⋮----
def finish(img,slot)
⋮----
img=img.convert("RGBA")
⋮----
img=ImageEnhance.Contrast(img).enhance(1.08)
img=ImageEnhance.Sharpness(img).enhance(1.18)
⋮----
a=img.getchannel("A")
sh=Image.new("RGBA",img.size,(0,0,0,0)); m=a.filter(ImageFilter.GaussianBlur(12)); shifted=Image.new("L",img.size,0); shifted.paste(m,(9,13)); sh.putalpha(shifted.point(lambda p:int(p*.34)))
out=Image.alpha_composite(sh,img)
inner=ImageChops.subtract(a,a.filter(ImageFilter.MinFilter(7)))
hi=Image.new("RGBA",img.size,(110,190,210,0)); hi.putalpha(inner.point(lambda p:int(p*.22)))
⋮----
def floor_a()
⋮----
im=noise((24,27,35,255),201); panel(im,128,True); d=ImageDraw.Draw(im,"RGBA")
⋮----
def floor_b()
⋮----
im=noise((19,22,29,255),211); panel(im,96); d=ImageDraw.Draw(im,"RGBA")
⋮----
def floor_c()
⋮----
im=noise((30,31,39,255),221); panel(im,160,True); d=ImageDraw.Draw(im,"RGBA"); rnd=random.Random(222)
⋮----
x,y=rnd.randrange(SIZE),rnd.randrange(SIZE); r=rnd.randrange(9,24)
⋮----
def floor_hazard()
⋮----
im=noise((17,19,27,255),231); panel(im,128); d=ImageDraw.Draw(im,"RGBA")
⋮----
def fracture()
⋮----
im=transparent(); d=ImageDraw.Draw(im,"RGBA"); rnd=random.Random(241); o=(256,255)
⋮----
pts=[o]; ang=b*math.tau/12+rnd.uniform(-.2,.2)
⋮----
r=s*rnd.randrange(18,29); pts.append((o[0]+math.cos(ang)*r+rnd.uniform(-10,10),o[1]+math.sin(ang)*r+rnd.uniform(-10,10)))
⋮----
def blood()
⋮----
im=transparent(); d=ImageDraw.Draw(im,"RGBA"); rnd=random.Random(251)
⋮----
def scorch()
⋮----
im=transparent(); d=ImageDraw.Draw(im,"RGBA")
⋮----
def framed(box,fill,outline=(83,93,120,255),radius=22)
⋮----
im=transparent(); x0,y0,x1,y1=box
sh=transparent(); sd=ImageDraw.Draw(sh,"RGBA"); sd.rounded_rectangle((x0+12,y0+16,x1+16,y1+20),radius=radius,fill=(0,0,0,130))
im=Image.alpha_composite(im,sh.filter(ImageFilter.GaussianBlur(9))); d=ImageDraw.Draw(im,"RGBA")
⋮----
def barrier()
⋮----
im=framed((70,166,442,334),(26,29,38,255)); d=ImageDraw.Draw(im,"RGBA")
⋮----
def debris(seed,void=False)
⋮----
im=transparent(); d=ImageDraw.Draw(im,"RGBA"); rnd=random.Random(seed)
⋮----
cx,cy=rnd.randrange(110,402),rnd.randrange(120,392); r=rnd.randrange(15,42)
pts=[(cx+math.cos(k*math.tau/6)*r*rnd.uniform(.6,1.2),cy+math.sin(k*math.tau/6)*r*rnd.uniform(.6,1.2)) for k in range(6)]
⋮----
def wall(seed,portal=False)
⋮----
im=framed((58,112,454,378),(29,31,41,255)); d=ImageDraw.Draw(im,"RGBA")
⋮----
def crate()
⋮----
im=framed((118,112,394,386),(38,40,50,255)); d=ImageDraw.Draw(im,"RGBA")
⋮----
def beacon()
⋮----
im=transparent(); glow=transparent(); gd=ImageDraw.Draw(glow,"RGBA")
⋮----
im=Image.alpha_composite(im,glow.filter(ImageFilter.GaussianBlur(10))); d=ImageDraw.Draw(im,"RGBA")
⋮----
GEN={"floor/concrete_a":floor_a,"floor/concrete_b":floor_b,"floor/concrete_c":floor_c,"floor/hazard_a":floor_hazard,
⋮----
def main()
⋮----
p=argparse.ArgumentParser(); p.add_argument("--output",type=Path,default=Path("art_sources/environment/null_sector")); p.add_argument("--manifest",type=Path,default=Path("art_sources/environment/null_sector/candidate-manifest.json")); a=p.parse_args()
a.output.mkdir(parents=True,exist_ok=True); assets=[]
⋮----
path=a.output/(slot+".png"); path.parent.mkdir(parents=True,exist_ok=True); finish(GEN[slot](),slot).save(path,"PNG",optimize=True); assets.append(str(path).replace("\\","/"))
m={"schema":1,"biome":"null_sector","stage":"procedural-authored-candidate-v1","production_ready":False,"visual_qa_pass":False,"generator":"tools/environment/generate_null_sector_candidate.py","master_size":[512,512],"asset_count":14,"assets":assets,"notes":"Near-black/violet/cyan candidate. Keep floors dark; not FINAL until premium visual QA."}
```

## File: environment/generate_quarantine_yard_candidate.py
```python
#!/usr/bin/env python3
"""Generate a deterministic Quarantine Yard environment candidate pack.

This is an authored procedural candidate, not final release art. It exists to move
M3 from zero environment sources to a reviewable, reproducible first-biome pack
without mislabeling generated references as final.
"""
⋮----
SIZE = 512
BG = (18, 29, 34, 255)
STEEL = (55, 72, 78, 255)
STEEL_DARK = (29, 41, 46, 255)
STEEL_LIGHT = (90, 108, 112, 255)
RED = (165, 42, 38, 255)
RED_BRIGHT = (224, 62, 48, 255)
CYAN = (76, 202, 218, 255)
DIRTY = (70, 66, 54, 255)
⋮----
SLOTS = (
⋮----
def clamp(v: int) -> int
⋮----
def rgba_noise(base, strength: int, seed: int, *, periodic: bool = False) -> Image.Image
⋮----
img = Image.new("RGBA", (SIZE, SIZE))
px = img.load()
rnd = random.Random(seed)
phases = [rnd.random() * math.tau for _ in range(6)]
⋮----
n = (
⋮----
n = rnd.uniform(-strength, strength)
⋮----
def vignette(img: Image.Image, amount: float = .18) -> None
⋮----
cx = cy = SIZE / 2
maxd = math.hypot(cx, cy)
⋮----
d = math.hypot(x - cx, y - cy) / maxd
f = 1.0 - amount * d * d
⋮----
def add_panel_seams(img: Image.Image, spacing: int, alpha: int = 80) -> None
⋮----
d = ImageDraw.Draw(img, "RGBA")
⋮----
def add_scuffs(img: Image.Image, seed: int, count: int = 45) -> None
⋮----
x = rnd.randrange(SIZE)
y = rnd.randrange(SIZE)
length = rnd.randrange(8, 52)
angle = rnd.random() * math.tau
x2 = int(x + math.cos(angle) * length)
y2 = int(y + math.sin(angle) * length)
shade = rnd.choice(((8, 13, 15, 32), (120, 118, 96, 20), (145, 55, 43, 14)))
⋮----
def floor_variant(seed: int, base=(43, 56, 61, 255), seam=128) -> Image.Image
⋮----
img = rgba_noise(base, 15, seed, periodic=True)
⋮----
def floor_concrete_a() -> Image.Image
⋮----
img = floor_variant(11, (41, 53, 58, 255), 128)
⋮----
def floor_concrete_b() -> Image.Image
⋮----
img = floor_variant(17, (36, 48, 54, 255), 96)
⋮----
def floor_concrete_c() -> Image.Image
⋮----
img = floor_variant(23, (47, 57, 59, 255), 160)
⋮----
rnd = random.Random(23)
⋮----
rr = rnd.randrange(10, 34)
⋮----
def floor_hazard() -> Image.Image
⋮----
img = floor_variant(29, (32, 43, 47, 255), 128)
overlay = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
d = ImageDraw.Draw(overlay, "RGBA")
band = 32
⋮----
overlay = overlay.filter(ImageFilter.GaussianBlur(.35))
img = Image.alpha_composite(img, overlay)
⋮----
def transparent() -> Image.Image
⋮----
def glow_layer(color, center, radii) -> Image.Image
⋮----
layer = transparent()
d = ImageDraw.Draw(layer, "RGBA")
⋮----
def crack() -> Image.Image
⋮----
img = transparent()
⋮----
rnd = random.Random(41)
origin = (256, 260)
⋮----
pts = [origin]
angle = branch * (math.tau / 11) + rnd.uniform(-.16, .16)
length = rnd.randrange(85, 210)
steps = rnd.randrange(5, 9)
⋮----
r = length * s / steps
⋮----
def blood() -> Image.Image
⋮----
rnd = random.Random(47)
⋮----
x = int(rnd.gauss(256, 72))
y = int(rnd.gauss(256, 56))
rx = rnd.randrange(10, 52)
ry = rnd.randrange(6, 36)
⋮----
x = rnd.randrange(100, 412)
y = rnd.randrange(110, 402)
r = rnd.randrange(3, 10)
⋮----
def scorch() -> Image.Image
⋮----
center = (256, 256)
⋮----
rnd = random.Random(53)
⋮----
ang = rnd.random() * math.tau
r = rnd.randrange(35, 165)
x = int(center[0] + math.cos(ang) * r)
y = int(center[1] + math.sin(ang) * r * .72)
rr = rnd.randrange(6, 22)
⋮----
def premium_finish(img: Image.Image, slot: str, seed: int) -> Image.Image
⋮----
"""Apply deterministic phone-scale material finishing without changing silhouette intent."""
img = img.convert("RGBA")
⋮----
graded = ImageEnhance.Contrast(img).enhance(1.10)
graded = ImageEnhance.Color(graded).enhance(1.04)
graded = ImageEnhance.Sharpness(graded).enhance(1.20)
# Fine periodic speckle so floors retain material read after 2x downsample.
px = graded.load()
⋮----
x = rnd.randrange(SIZE); y = rnd.randrange(SIZE)
⋮----
delta = rnd.choice((-5, -3, -2, 2, 3, 5))
⋮----
alpha = img.getchannel("A")
⋮----
# Contact/ambient occlusion under transparent objects and decals.
ao_mask = alpha.filter(ImageFilter.GaussianBlur(13))
ao = Image.new("RGBA", img.size, (0, 0, 0, 0))
shifted = Image.new("L", img.size, 0)
⋮----
out = Image.alpha_composite(ao, img)
⋮----
# Crisp bevel read: dark outer edge + cool upper edge highlight.
expanded = alpha.filter(ImageFilter.MaxFilter(9))
contracted = alpha.filter(ImageFilter.MinFilter(7))
outer = ImageChops.subtract(expanded, alpha)
inner = ImageChops.subtract(alpha, contracted)
⋮----
rim_dark = Image.new("RGBA", img.size, (7, 12, 14, 0))
⋮----
out = Image.alpha_composite(rim_dark, out)
⋮----
highlight = Image.new("RGBA", img.size, (150, 178, 181, 0))
# Bias highlight toward the upper-left by masking with a simple directional ramp.
ramp = Image.new("L", img.size)
rp = ramp.load()
⋮----
hi_mask = ImageChops.multiply(inner, ramp)
⋮----
out = Image.alpha_composite(out, highlight)
⋮----
# Subtle material grain clipped to the original silhouette.
grain = Image.new("RGBA", img.size, (0, 0, 0, 0))
gp = grain.load()
⋮----
v = rnd.choice((-1, 1))
⋮----
out = Image.alpha_composite(out, grain)
⋮----
out = ImageEnhance.Contrast(out).enhance(1.08)
out = ImageEnhance.Sharpness(out).enhance(1.28)
⋮----
def metallic_shadow(img: Image.Image, box, alpha=110)
⋮----
shadow = transparent()
d = ImageDraw.Draw(shadow, "RGBA")
⋮----
def barrier() -> Image.Image
⋮----
img = metallic_shadow(img, (70, 170, 442, 340))
⋮----
def debris(seed: int, warm=False) -> Image.Image
⋮----
pieces=[]
⋮----
cx=rnd.randrange(120,392); cy=rnd.randrange(125,390)
rr=rnd.randrange(18,52)
pts=[]
⋮----
a=k*math.tau/rnd.randrange(4,7)+rnd.uniform(-.25,.25)
rad=rr*rnd.uniform(.55,1.2)
⋮----
shadow=transparent(); sd=ImageDraw.Draw(shadow,"RGBA")
⋮----
img=Image.alpha_composite(img,shadow.filter(ImageFilter.GaussianBlur(7)))
d=ImageDraw.Draw(img,"RGBA")
⋮----
base=(83,74,55,255) if warm else ((55,66,69,255) if i%2==0 else (74,78,72,255))
⋮----
def wall(seed: int, red_panel=False) -> Image.Image
⋮----
img=transparent()
img=metallic_shadow(img,(60,120,452,385),125)
⋮----
def crate() -> Image.Image
⋮----
img=metallic_shadow(img,(120,110,392,390),125)
⋮----
def beacon() -> Image.Image
⋮----
img=Image.alpha_composite(img,glow_layer(CYAN,(256,245),((120,18),(80,28),(48,48))))
⋮----
rad=math.radians(a)
x=256+math.cos(rad)*94; y=246+math.sin(rad)*94
⋮----
GENERATORS = {
⋮----
def main() -> int
⋮----
p=argparse.ArgumentParser(description=__doc__)
⋮----
args=p.parse_args()
⋮----
produced=[]
⋮----
path=args.output/(slot+".png")
⋮----
img=GENERATORS[slot]().convert("RGBA")
img=premium_finish(img, slot, 1000 + len(produced) * 97)
⋮----
# Contract requires fully opaque floors.
alpha=Image.new("L",img.size,255)
⋮----
manifest={
```

## File: environment/install_all_environment_candidates.py
```python
#!/usr/bin/env python3
"""Install all authored environment candidate packs into the runtime atlas.

This is an integration helper: it packs every contracted biome from
art_sources/environment/<biome>, installs the generated atlas pages into
assets/art/game.atlas, then enforces 70/70 runtime coverage.

Candidate manifests remain candidate manifests; this tool does not mark visual
QA or production approval as complete.
"""
⋮----
ROOT = Path(__file__).resolve().parents[2]
CONTRACT = ROOT / "config" / "environment-art-contract.json"
BUILD = ROOT / "build" / "environment_art"
PACK = ROOT / "tools" / "environment" / "pack_environment_art.py"
UPSERT = ROOT / "tools" / "environment" / "upsert_environment_atlas.py"
VALIDATE = ROOT / "tools" / "environment" / "validate_environment_art_contract.py"
ATLAS = ROOT / "assets" / "art" / "game.atlas"
⋮----
def run(*args: str) -> None
⋮----
def load_biomes() -> list[str]
⋮----
data = json.loads(CONTRACT.read_text(encoding="utf-8"))
biomes = [item["id"] for item in data["biomes"]]
⋮----
def validate_candidate_manifest(biome: str) -> None
⋮----
manifest = ROOT / "art_sources" / "environment" / biome / "candidate-manifest.json"
⋮----
data = json.loads(manifest.read_text(encoding="utf-8"))
⋮----
assets = data.get("assets")
⋮----
# Integration must never silently promote art approval state.
⋮----
def main() -> int
⋮----
parser = argparse.ArgumentParser(description=__doc__)
⋮----
args = parser.parse_args()
atlas = args.atlas.resolve()
⋮----
biomes = load_biomes()
⋮----
fragment = BUILD / f"environment-{biome}.atlas.txt"
page = BUILD / f"environment-{biome}.png"
⋮----
installed_pages = [atlas.parent / f"environment-{biome}.png" for biome in biomes]
missing_pages = [str(path) for path in installed_pages if not path.is_file()]
⋮----
# Runtime integration is intentionally idempotent across CI reruns.
```

## File: environment/pack_environment_art.py
```python
#!/usr/bin/env python3
"""Pack one authored biome environment set into a deterministic libGDX atlas page.

Source layout:
  art_sources/environment/<biome>/<slot path>.png

Example:
  art_sources/environment/cinder_foundry/floor/concrete_a.png
  art_sources/environment/cinder_foundry/prop/crate_a.png

The source master is expected to be 512x512. This tool downsamples each slot to
256x256, writes one 1024x1024 RGBA page (14 occupied cells in a 4x4 grid), an
atlas fragment and a QA manifest. It does not mutate game.atlas automatically.
"""
⋮----
ROOT = Path(__file__).resolve().parents[2]
CONTRACT = ROOT / "config" / "environment-art-contract.json"
DEFAULT_SOURCE = ROOT / "art_sources" / "environment"
DEFAULT_BUILD = ROOT / "build" / "environment_art"
MASTER = 512
CELL = 256
COLUMNS = 4
⋮----
def sha256(path: Path) -> str
⋮----
h = hashlib.sha256()
⋮----
def load_contract() -> dict
⋮----
def alpha_bbox(image: Image.Image)
⋮----
def normalize(source: Path, slot: dict) -> tuple[Image.Image, dict]
⋮----
image = raw.convert("RGBA")
⋮----
alpha = image.getchannel("A")
extrema = alpha.getextrema()
bbox = alpha_bbox(image)
⋮----
coverage = (bbox[2] - bbox[0]) * (bbox[3] - bbox[1]) / float(MASTER * MASTER)
⋮----
runtime = image.resize((CELL, CELL), Image.Resampling.LANCZOS)
⋮----
def atlas_fragment(page_name: str, biome: str, slots: list[dict]) -> str
⋮----
lines = [
⋮----
key = f"environment/{biome}/{slot['path']}"
⋮----
def main() -> int
⋮----
parser = argparse.ArgumentParser(description=__doc__)
⋮----
args = parser.parse_args()
⋮----
contract = load_contract()
biome_ids = {item["id"] for item in contract["biomes"]}
⋮----
slots = contract["slots"]
page = Image.new("RGBA", (COLUMNS * CELL, COLUMNS * CELL), (0, 0, 0, 0))
records = []
⋮----
source = args.source_root / args.biome / (slot["path"] + ".png")
⋮----
page_name = f"environment-{args.biome}.png"
page_path = args.output / page_name
fragment_path = args.output / f"environment-{args.biome}.atlas.txt"
manifest_path = args.output / f"environment-{args.biome}.manifest.json"
⋮----
manifest = {
```

## File: environment/qa_environment_candidates.py
```python
#!/usr/bin/env python3
"""Static semantic QA for authored biome environment candidates.

This complements the packer with inexpensive checks that catch obvious visual
production defects before Android capture review. It never marks art FINAL.
"""
⋮----
ROOT = Path(__file__).resolve().parents[2]
CONTRACT = ROOT / "config" / "environment-art-contract.json"
SOURCE = ROOT / "art_sources" / "environment"
DEFAULT_OUT = ROOT / "build" / "environment_art" / "semantic_qa"
MASTER = 512
⋮----
def sha256(path: Path) -> str
⋮----
def luminance(rgb: tuple[float, float, float]) -> float
⋮----
def edge_rgb_mae(image: Image.Image) -> dict[str, float]
⋮----
rgb = image.convert("RGB")
left = rgb.crop((0, 0, 1, MASTER))
right = rgb.crop((MASTER - 1, 0, MASTER, MASTER))
top = rgb.crop((0, 0, MASTER, 1))
bottom = rgb.crop((0, MASTER - 1, MASTER, MASTER))
lr = ImageStat.Stat(ImageChops.difference(left, right)).mean
tb = ImageStat.Stat(ImageChops.difference(top, bottom)).mean
⋮----
def border_alpha_max(image: Image.Image) -> int
⋮----
a = image.getchannel("A")
strips = [
⋮----
def alpha_coverage(image: Image.Image) -> float
⋮----
hist = a.histogram()
nonzero = sum(hist[1:])
⋮----
def make_review_sheet(records: list[dict], output: Path) -> None
⋮----
tile = 128
cols = 5
rows = math.ceil(len(records) / cols)
sheet = Image.new("RGBA", (cols * tile, rows * tile), (8, 12, 16, 255))
⋮----
image = raw.convert("RGBA")
⋮----
preview = Image.new("RGBA", (tile, tile), (0, 0, 0, 255))
unit = tile // 3
small = image.resize((unit, unit), Image.Resampling.LANCZOS)
⋮----
preview = Image.new("RGBA", (tile, tile), (8, 12, 16, 255))
small = image.resize((64, 64), Image.Resampling.LANCZOS)
⋮----
def main() -> int
⋮----
parser = argparse.ArgumentParser(description=__doc__)
⋮----
args = parser.parse_args()
⋮----
contract = json.loads(CONTRACT.read_text(encoding="utf-8"))
biomes = [b["id"] for b in contract["biomes"]]
slots = contract["slots"]
failures: list[str] = []
hashes: dict[str, str] = {}
records: list[dict] = []
⋮----
manifest_path = SOURCE / biome / "candidate-manifest.json"
⋮----
manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
⋮----
path = SOURCE / biome / (slot["path"] + ".png")
⋮----
digest = sha256(path)
previous = hashes.get(digest)
⋮----
alpha = image.getchannel("A")
extrema = alpha.getextrema()
bbox = alpha.getbbox()
coverage = alpha_coverage(image)
stat = ImageStat.Stat(image.convert("RGB"))
mean_rgb = tuple(stat.mean)
record = {
⋮----
edges = edge_rgb_mae(image)
⋮----
# This is a deliberately conservative automated guard. Final seam
# acceptance still comes from the generated 3x3 review sheet.
⋮----
report = {
⋮----
# CI retrigger after deterministic candidate regeneration.
⋮----
# Final retrigger after cryo frost regeneration.
```

## File: environment/test_upsert_environment_atlas.py
```python
#!/usr/bin/env python3
⋮----
class EnvironmentAtlasUpsertTest(unittest.TestCase)
⋮----
def test_appends_new_page_without_touching_existing_page(self)
⋮----
existing = """actor.png
fragment = """environment-quarantine_yard.png
result = target.upsert_atlas_text(existing, fragment)
⋮----
def test_replaces_existing_environment_page_instead_of_duplicating_it(self)
⋮----
fragment = """environment-null_sector.png
```

## File: environment/test_validate_environment_art_contract.py
```python
#!/usr/bin/env python3
⋮----
class EnvironmentArtContractTest(unittest.TestCase)
⋮----
def contract(self)
⋮----
def test_expected_matrix_is_seventy_unique_regions(self)
⋮----
keys = target.expected_keys(self.contract())
⋮----
def test_atlas_coverage_ignores_page_declarations(self)
⋮----
contract = self.contract()
key = target.expected_keys(contract)[0]
text = f"""environment-b0.png
⋮----
atlas = Path(directory) / "game.atlas"
⋮----
def test_load_contract_rejects_duplicate_slots(self)
⋮----
path = Path(directory) / "contract.json"
```

## File: environment/upsert_environment_atlas.py
```python
#!/usr/bin/env python3
"""Install or replace one generated environment atlas page in assets/art/game.atlas."""
⋮----
ROOT = Path(__file__).resolve().parents[2]
DEFAULT_ATLAS = ROOT / "assets" / "art" / "game.atlas"
⋮----
def is_page_line(line: str) -> bool
⋮----
stripped = line.strip()
⋮----
def page_blocks(text: str) -> tuple[list[str], list[list[str]]]
⋮----
lines = text.splitlines()
starts = [i for i, line in enumerate(lines) if is_page_line(line)]
⋮----
prefix = lines[: starts[0]]
blocks: list[list[str]] = []
⋮----
end = starts[index + 1] if index + 1 < len(starts) else len(lines)
block = lines[start:end]
⋮----
def upsert_atlas_text(existing: str, fragment: str) -> str
⋮----
fragment_lines = fragment.strip().splitlines()
⋮----
page_name = fragment_lines[0].strip()
⋮----
kept = [block for block in blocks if not block or block[0].strip() != page_name]
⋮----
out: list[str] = []
⋮----
def main() -> int
⋮----
parser = argparse.ArgumentParser(description=__doc__)
⋮----
args = parser.parse_args()
⋮----
fragment = args.fragment.read_text(encoding="utf-8")
first = fragment.strip().splitlines()[0].strip()
⋮----
updated = upsert_atlas_text(args.atlas.read_text(encoding="utf-8"), fragment)
destination = args.atlas.parent / args.page.name
```

## File: environment/validate_environment_art_contract.py
```python
#!/usr/bin/env python3
"""Validate the Deadline Zero biome environment-art contract and report atlas coverage."""
⋮----
ROOT = Path(__file__).resolve().parents[2]
DEFAULT_CONTRACT = ROOT / "config" / "environment-art-contract.json"
DEFAULT_ATLAS = ROOT / "assets" / "art" / "game.atlas"
EXPECTED_BIOMES = 5
EXPECTED_SLOTS = 14
⋮----
def load_contract(path: Path) -> dict
⋮----
data = json.loads(path.read_text(encoding="utf-8"))
biomes = data.get("biomes")
slots = data.get("slots")
⋮----
biome_ids = [item.get("id") for item in biomes]
⋮----
slot_paths = [item.get("path") for item in slots]
⋮----
kind = slot.get("kind")
⋮----
def expected_keys(contract: dict) -> list[str]
⋮----
def atlas_region_names(path: Path) -> set[str]
⋮----
names: set[str] = set()
⋮----
stripped = raw.strip()
⋮----
lower = stripped.lower()
⋮----
def coverage(contract: dict, atlas: Path) -> tuple[list[str], list[str]]
⋮----
expected = expected_keys(contract)
regions = atlas_region_names(atlas) if atlas.is_file() else set()
present = [key for key in expected if key in regions]
missing = [key for key in expected if key not in regions]
⋮----
def main() -> int
⋮----
parser = argparse.ArgumentParser(description=__doc__)
⋮----
args = parser.parse_args()
⋮----
contract = load_contract(args.contract)
⋮----
payload = {
```

## File: perf/compare_android_benchmark.py
```python
#!/usr/bin/env python3
⋮----
MAX_AVG_FPS_DROP = 0.15
MAX_P95_INCREASE = 0.15
MAX_P99_INCREASE = 0.20
MAX_JANK_ABSOLUTE_INCREASE = 0.05
⋮----
COMPARABLE_THERMAL = {"UNKNOWN", "NORMAL", "LIGHT"}
⋮----
def load(path: str) -> dict
⋮----
def finite_positive(value) -> bool
⋮----
def validate(data: dict) -> None
⋮----
required = {
missing = required - data.keys()
⋮----
def comparable(base: dict, current: dict) -> tuple[bool, str]
⋮----
def compare(base: dict, current: dict) -> dict
⋮----
result = {
⋮----
avg_drop = (base["averageFps"] - current["averageFps"]) / base["averageFps"]
p95_inc = (current["p95FrameMs"] - base["p95FrameMs"]) / base["p95FrameMs"]
p99_inc = (current["p99FrameMs"] - base["p99FrameMs"]) / base["p99FrameMs"]
jank_inc = current["jankRatio"] - base["jankRatio"]
⋮----
latency_regression = p95_inc > MAX_P95_INCREASE or p99_inc > MAX_P99_INCREASE
jank_regression = jank_inc > MAX_JANK_ABSOLUTE_INCREASE
⋮----
# SwiftShader/host scheduling can depress average FPS while percentile frame times
# remain unchanged. Treat average FPS as a corroborating signal, not a standalone gate.
⋮----
def main() -> int
⋮----
parser = argparse.ArgumentParser()
⋮----
args = parser.parse_args()
⋮----
result = compare(load(args.baseline), load(args.current))
rendered = json.dumps(result, indent=2, sort_keys=True)
```

## File: perf/test_compare_android_benchmark.py
```python
ROOT = pathlib.Path(__file__).resolve().parents[2]
MODULE_PATH = ROOT / "tools" / "perf" / "compare_android_benchmark.py"
spec = importlib.util.spec_from_file_location("compare_android_benchmark", MODULE_PATH)
mod = importlib.util.module_from_spec(spec)
⋮----
def sample(**overrides)
⋮----
data = {
⋮----
class CompareAndroidBenchmarkTest(unittest.TestCase)
⋮----
def test_equal_runs_pass(self)
⋮----
result = mod.compare(sample(), sample())
⋮----
def test_detects_relative_regressions(self)
⋮----
current = sample(averageFps=46.0, p95FrameMs=24.0, p99FrameMs=32.0, jankRatio=0.16)
result = mod.compare(sample(), current)
⋮----
def test_average_fps_drop_alone_is_advisory(self)
⋮----
current = sample(averageFps=42.0, p95FrameMs=19.0, p99FrameMs=24.0, jankRatio=0.08)
⋮----
def test_thermal_pressure_skips_comparison(self)
⋮----
result = mod.compare(sample(), sample(thermalLevel="SEVERE"))
⋮----
def test_different_target_skips_comparison(self)
⋮----
result = mod.compare(sample(), sample(targetFps=90))
⋮----
def test_materially_lighter_enemy_workload_skips_comparison(self)
⋮----
result = mod.compare(sample(), sample(activeEnemies=30))
⋮----
def test_materially_lighter_projectile_workload_skips_comparison(self)
⋮----
baseline = sample(scenario="horde-160-projectile-180", activeEnemies=160, activeProjectiles=180)
current = sample(scenario="horde-160-projectile-180", activeEnemies=160, activeProjectiles=120)
result = mod.compare(baseline, current)
⋮----
def test_zero_projectile_baseline_remains_comparable(self)
⋮----
baseline = sample(activeProjectiles=0)
current = sample(activeProjectiles=0)
⋮----
def test_legacy_baseline_schema_skips_instead_of_failing(self)
⋮----
baseline = {
result = mod.compare(baseline, sample())
```

## File: sprites/assemble_actor_sheet.py
```python
#!/usr/bin/env python3
"""Assemble normalized directional actor frames into the canonical source-sheet layout.

Input layout:
  <input>/<motion>/<direction>/<motion>_<index>.png

Output layout:
  rows: n, ne, e, se, s, sw, w, nw
  columns: idle, run, attack, hit, death

The resulting sheet is deterministic and is intended to round-trip through
tools/slice_sprite_sheet.py without changing any pixel.
"""
⋮----
DIRECTIONS = ("n", "ne", "e", "se", "s", "sw", "w", "nw")
MOTIONS = ("idle", "run", "attack", "hit", "death")
STANDARD_COUNTS = {"idle": 4, "run": 8, "attack": 6, "hit": 3, "death": 8}
⋮----
def parse_args() -> argparse.Namespace
⋮----
p = argparse.ArgumentParser(description=__doc__)
⋮----
def sha256(path: Path) -> str
⋮----
h = hashlib.sha256()
⋮----
def main() -> int
⋮----
args = parse_args()
⋮----
counts = dict(STANDARD_COUNTS)
⋮----
columns = sum(counts[m] for m in MOTIONS)
width = columns * args.cell
height = len(DIRECTIONS) * args.cell
sheet = Image.new("RGBA", (width, height), (0, 0, 0, 0))
⋮----
inputs: list[dict] = []
⋮----
column = 0
⋮----
source = args.input / motion / direction / f"{motion}_{index:02d}.png"
⋮----
rgba = image.convert("RGBA")
⋮----
manifest = {
```

## File: sprites/audit_final_art_status.py
```python
#!/usr/bin/env python3
"""Report final-art maturity from published manifests plus production-contract evidence."""
⋮----
ROOT = Path(__file__).resolve().parents[2]
LAYOUT = ROOT / "art_sources" / "final-sprite-layout.json"
CONTRACTS = ROOT / "config" / "actor-production-contracts.json"
ART = ROOT / "assets" / "art"
GATES = (
⋮----
def parse_args()
⋮----
p = argparse.ArgumentParser(description=__doc__)
⋮----
def manifest_path(actor_id: str) -> Path
⋮----
direct = ART / f"{actor_id}-manifest.json"
⋮----
fallback = ART / "boss-manifest.json"
⋮----
def contract_key(actor_id: str) -> str
⋮----
def main() -> int
⋮----
args = parse_args()
layout = json.loads(LAYOUT.read_text(encoding="utf-8"))
contracts = json.loads(CONTRACTS.read_text(encoding="utf-8")).get("actors", {})
rows = []
⋮----
actor_id = actor["id"]
path = manifest_path(actor_id)
data = json.loads(path.read_text(encoding="utf-8")) if path.is_file() else {}
contract = contracts.get(contract_key(actor_id), {})
validation = contract.get("validation", {})
⋮----
manifest_phone = data.get("phone_qa_pass") is True
contract_phone = validation.get("phone_qa_pass") is True
manifest_android = data.get("android_visual_qa_pass") is True
contract_android = validation.get("android_visual_qa_pass") is True
manifest_accepted = data.get("android_accepted") is True
contract_accepted = contract.get("status") == "accepted"
⋮----
gate_state = {
missing_gates = [label for key, label in GATES if not gate_state[key]]
score = len(GATES) - len(missing_gates)
drift = []
⋮----
minimum_score = min((r["maturity_score"] for r in rows), default=0)
summary = {
```

## File: sprites/normalize_actor_frames.py
```python
#!/usr/bin/env python3
"""Normalize 512px actor renders into Deadline Zero's 96x96 sprite contract.

Uses one fixed transform per direction and one global scale across directions so
animation motion is preserved instead of independently recentering every frame.
"""
⋮----
EXPECTED = {"idle": 4, "run": 8, "attack": 6, "hit": 3, "death": 8}
DIRS = ("n", "ne", "e", "se", "s", "sw", "w", "nw")
⋮----
def parse_args()
⋮----
p = argparse.ArgumentParser()
⋮----
def bbox_alpha(im)
⋮----
def union_boxes(boxes)
⋮----
def main()
⋮----
a = parse_args()
⋮----
expected_paths=[]
⋮----
missing=[str(p) for *_,p in expected_paths if not p.exists()]
⋮----
source=[]; boxes_by_direction=defaultdict(list); source_size=None
⋮----
im=Image.open(p).convert("RGBA")
if source_size is None: source_size=im.size
⋮----
b=bbox_alpha(im)
⋮----
unions={d:union_boxes(boxes_by_direction[d]) for d in DIRS}
maxw=max(b[2]-b[0] for b in unions.values()); maxh=max(b[3]-b[1] for b in unions.values())
scale=min(a.max_width/maxw, a.max_height/maxh)
source_center_x=source_size[0]/2.0
transforms={}
⋮----
nw=max(1,round(uw*scale)); nh=max(1,round(uh*scale))
⋮----
# Some native actions (notably death animations) contain asymmetric
# root motion. Centering the *whole* directional motion envelope keeps
# every frame inside the 96px cell without per-frame recentering, so
# the actual animation motion remains intact.
x=round((96-nw)/2)
⋮----
x=round(48-(source_center_x-b[0])*scale)
y=92-nh
⋮----
cells={}
⋮----
u=unions[d]; t=transforms[d]
crop=im.crop(u).resize(tuple(t["scaled_size"]),Image.Resampling.LANCZOS)
cell=Image.new("RGBA",(96,96),(0,0,0,0)); cell.alpha_composite(crop,tuple(t["dest"]))
⋮----
attack_adjustments=[]
⋮----
attack_keys=[("attack",d,i) for i in range(EXPECTED["attack"])]
centers=[]
⋮----
bb=bbox_alpha(cells[key])
⋮----
median=statistics.median(centers)
⋮----
delta=cx-median
⋮----
target=median+(a.attack_center_limit if delta>0 else -a.attack_center_limit)
shift=round(target-cx)
cell=cells[key]
bb=bbox_alpha(cell)
min_shift=2-bb[0]
max_shift=(96-2)-bb[2]
shift=max(min_shift,min(max_shift,shift))
shifted=Image.new("RGBA",(96,96),(0,0,0,0))
⋮----
new_bb=bbox_alpha(shifted)
new_cx=(new_bb[0]+new_bb[2])/2.0 if new_bb else None
⋮----
rows=[]; motion=defaultdict(list)
⋮----
cell=cells[(anim,d,i)]
out=a.output/anim/d/f"{anim}_{i:02d}.png"; out.parent.mkdir(parents=True,exist_ok=True); cell.save(out)
⋮----
row={"path":str(out.relative_to(a.output)),"bbox":None,"margin":-1,"width":0,"height":0}
⋮----
margin=min(bb[0],bb[1],96-bb[2],96-bb[3])
row={"path":str(out.relative_to(a.output)),"bbox":list(bb),"margin":margin,"width":bb[2]-bb[0],"height":bb[3]-bb[1]}
⋮----
bad=[r for r in rows if r["margin"]<2 or r["width"]<12 or r["height"]<20]
motion_ranges={}
⋮----
report={
⋮----
sheet=Image.new("RGBA",(8*96,5*96),(28,28,32,255)); draw=ImageDraw.Draw(sheet)
⋮----
idx=count//2
⋮----
im=Image.open(a.output/anim/d/f"{anim}_{idx:02d}.png").convert("RGBA")
```

## File: sprites/normalize_rex_frames.py
```python
#!/usr/bin/env python3
"""Normalize Rex 512px renders into the 96x96 production cell contract.

A single fixed transform is used for every frame of a direction. This preserves
intra-animation motion and cross-action pose offsets instead of independently
recentering/grounding every frame, which can erase run bob, recoil and collapse
motion. The transform is still deterministic and uses one global scale across
all eight directions.
"""
⋮----
EXPECTED = {"idle": 4, "run": 8, "attack": 6, "hit": 3, "death": 8}
DIRS = ("n", "ne", "e", "se", "s", "sw", "w", "nw")
⋮----
def args()
⋮----
p = argparse.ArgumentParser()
⋮----
def bbox_alpha(im)
⋮----
def union_boxes(boxes)
⋮----
def main()
⋮----
a = args()
⋮----
expected_paths = []
⋮----
missing = [str(p) for *_, p in expected_paths if not p.exists()]
⋮----
source = []
boxes_by_direction = defaultdict(list)
source_size = None
⋮----
im = Image.open(p).convert("RGBA")
⋮----
source_size = im.size
⋮----
b = bbox_alpha(im)
⋮----
unions = {d: union_boxes(boxes_by_direction[d]) for d in DIRS}
maxw = max(b[2] - b[0] for b in unions.values())
maxh = max(b[3] - b[1] for b in unions.values())
scale = min(82 / maxw, 88 / maxh)
⋮----
source_center_x = source_size[0] / 2.0
transforms = {}
⋮----
nw = max(1, round(uw * scale))
nh = max(1, round(uh * scale))
# Preserve the renderer's world-centre projection horizontally instead
# of centering an asymmetric cape/rifle silhouette.
pivot_x_in_crop = source_center_x - b[0]
x = round(48 - pivot_x_in_crop * scale)
# Ground the whole direction union once. Individual frames are never
# re-grounded, so their relative vertical movement survives.
y = 92 - nh
⋮----
rows = []
motion = defaultdict(list)
⋮----
u = unions[d]
t = transforms[d]
crop = im.crop(u).resize(tuple(t["scaled_size"]), Image.Resampling.LANCZOS)
cell = Image.new("RGBA", (96, 96), (0, 0, 0, 0))
⋮----
out = a.output / anim / d / f"{anim}_{i:02d}.png"
⋮----
bb = bbox_alpha(cell)
⋮----
row = {"path": str(out.relative_to(a.output)), "bbox": None, "margin": -1, "width": 0, "height": 0}
⋮----
margin = min(bb[0], bb[1], 96 - bb[2], 96 - bb[3])
row = {
⋮----
bad = [r for r in rows if r["margin"] < 2 or r["width"] < 12 or r["height"] < 20]
⋮----
motion_ranges = {}
⋮----
report = {
⋮----
# Phone-scale sheet: one representative sample for each animation/direction.
thumb = 96
sheet = Image.new("RGBA", (8 * thumb, 5 * thumb), (28, 28, 32, 255))
draw = ImageDraw.Draw(sheet)
⋮----
idx = count // 2
⋮----
im = Image.open(a.output / anim / d / f"{anim}_{idx:02d}.png").convert("RGBA")
```

## File: sprites/resolve_actor_actions.py
```python
#!/usr/bin/env python3
"""Resolve required actor motions against imported Blender action names.

Candidate configs use semantic aliases while Blender importers may append object,
armature, rig, skeleton, or numeric suffixes. Resolution is deterministic:
exact names win; canonical matches are accepted only when unique; ambiguous
canonical matches are reported and never guessed.
"""
⋮----
REQUIRED = ("idle", "run", "attack", "hit", "death")
KNOWN_SUFFIXES = ("characterarmature", "armature", "rig", "skeleton")
⋮----
def normalize(name: str) -> str
⋮----
value = re.sub(r"\.\d{3}$", "", name.strip().lower())
compact = re.sub(r"[^a-z0-9]+", "", value)
changed = True
⋮----
changed = False
⋮----
compact = compact[: -len(suffix)]
⋮----
def resolve(actions: dict[str, list[str]], available: list[str]) -> dict
⋮----
lowered = {name.lower(): name for name in available}
canonical_to_names: dict[str, list[str]] = {}
⋮----
mapped: dict[str, str] = {}
methods: dict[str, str] = {}
ambiguities: dict[str, dict[str, list[str]]] = {}
⋮----
exact = lowered.get(alias.lower())
⋮----
matches = canonical_to_names.get(normalize(alias), [])
⋮----
missing = [motion for motion in REQUIRED if motion not in mapped]
⋮----
def main() -> None
⋮----
parser = argparse.ArgumentParser()
⋮----
args = parser.parse_args()
⋮----
candidate = json.loads(args.candidate.read_text())
inspection = json.loads(args.inspection.read_text())
available = [row["name"] for row in inspection["actions"]]
payload = resolve(candidate["actions"], available)
```

## File: sprites/resolve_actor_candidate.py
```python
#!/usr/bin/env python3
"""Resolve a production actor candidate into deterministic CI metadata."""
⋮----
def load_candidates(config: Path, fragments_dir: Path) -> dict
⋮----
data = json.loads(config.read_text())
candidates = dict(data.get("candidates", {}))
⋮----
payload = json.loads(fragment.read_text())
fragment_candidates = payload.get("candidates", payload)
overlap = candidates.keys() & fragment_candidates.keys()
⋮----
def immutable_url(source: dict) -> str
⋮----
def main() -> None
⋮----
parser = argparse.ArgumentParser()
⋮----
args = parser.parse_args()
⋮----
candidates = load_candidates(args.config, args.fragments_dir)
⋮----
c = candidates[args.candidate]
source = c["source"]
render = c["render"]
actions = c["actions"]
weapon = c.get("weapon", {})
defensive_prop = dict(c.get("defensive_prop", {}))
path = source["path"]
source_url = immutable_url(source)
⋮----
filename = Path(path).name
payload = {
⋮----
forward = weapon.get("forward", [])
grip_offset = weapon.get("grip_offset", [])
prop_forward = defensive_prop.get("forward", [])
prop_offset = defensive_prop.get("grip_offset", [])
prop_rotation = defensive_prop.get("rotation", [])
values = {
⋮----
value = str(value)
```

## File: sprites/test_resolve_actor_actions.py
```python
class ResolveActorActionsTest(unittest.TestCase)
⋮----
def test_exact_match_wins(self)
⋮----
result = resolve(
⋮----
def test_import_suffixes_are_ignored(self)
⋮----
def test_ambiguous_canonical_match_does_not_guess(self)
⋮----
def test_blender_numeric_suffix_is_ignored(self)
```

## File: sprites/test_validate_actor_production_contracts.py
```python
#!/usr/bin/env python3
⋮----
MODULE_PATH = Path(__file__).with_name("validate_actor_production_contracts.py")
spec = importlib.util.spec_from_file_location("production_contracts", MODULE_PATH)
module = importlib.util.module_from_spec(spec)
⋮----
class CompleteRosterContractTest(unittest.TestCase)
⋮----
def actors(self)
⋮----
def test_accepts_exact_complete_roster(self)
⋮----
def test_rejects_missing_actor(self)
⋮----
actors = self.actors()
⋮----
def test_rejects_unexpected_accepted_actor(self)
⋮----
def test_ignores_nonaccepted_candidate(self)
```

## File: sprites/test_validate_actor_role_metrics.py
```python
class ValidateActorRoleMetricsTest(unittest.TestCase)
⋮----
def setUp(self)
⋮----
def test_no_constraints_passes(self)
⋮----
report = validate({"role_gate": {}}, self.metrics)
⋮----
def test_minimum_constraints_pass(self)
⋮----
candidate = {"role_gate": {"metrics": {
report = validate(candidate, self.metrics)
⋮----
def test_failed_constraint_is_reported(self)
⋮----
candidate = {"role_gate": {"metrics": {"min_median_bbox_area_px2": 6000}}}
⋮----
def test_maximum_constraint_passes(self)
⋮----
candidate = {"role_gate": {"metrics": {"max_median_bbox_width_px": 80}}}
⋮----
def test_unknown_gate_fails_closed(self)
⋮----
candidate = {"role_gate": {"metrics": {"minimum_bossiness": 1}}}
⋮----
def test_boolean_threshold_is_rejected(self)
⋮----
candidate = {"role_gate": {"metrics": {"min_median_bbox_width_px": True}}}
```

## File: sprites/upsert_directional_actor_atlas.py
```python
#!/usr/bin/env python3
"""Build or replace one directional actor page in the production LibGDX atlas.

The key property is *upsert*, not overwrite: existing atlas pages for other actors
are preserved. This makes validated actor publication composable as the roster
moves from Rex to Shambler and beyond.
"""
⋮----
DIRECTIONS = ("n", "ne", "e", "se", "s", "sw", "w", "nw")
ANIMATIONS = (("idle", 4), ("run", 8), ("attack", 6), ("hit", 3), ("death", 8))
CELL = 96
EXPECTED_FRAMES = 232
⋮----
def parse_args() -> argparse.Namespace
⋮----
p = argparse.ArgumentParser()
⋮----
def atlas_page_starts(lines: list[str]) -> list[int]
⋮----
starts = []
⋮----
line = lines[i]
⋮----
def split_pages(text: str) -> list[list[str]]
⋮----
lines = text.splitlines()
starts = atlas_page_starts(lines)
⋮----
prefix = [line for line in lines[: starts[0]] if line.strip()]
⋮----
pages = []
⋮----
end = starts[pos + 1] if pos + 1 < len(starts) else len(lines)
page = lines[start:end]
⋮----
def build_sheet(sprite_root: Path, atlas_root: str) -> tuple[Image.Image, list[tuple[str, int, int, int]]]
⋮----
columns = sum(count for _, count in ANIMATIONS)
sheet = Image.new("RGBA", (columns * CELL, len(DIRECTIONS) * CELL), (0, 0, 0, 0))
entries: list[tuple[str, int, int, int]] = []
⋮----
column = 0
⋮----
path = sprite_root / animation / direction / f"{animation}_{frame:02d}.png"
⋮----
image = source.convert("RGBA")
⋮----
x = column * CELL
y = row * CELL
⋮----
def page_lines(png_name: str, sheet: Image.Image, entries: list[tuple[str, int, int, int]]) -> list[str]
⋮----
lines = [
⋮----
def main() -> None
⋮----
args = parse_args()
⋮----
existing = split_pages(args.atlas.read_text()) if args.atlas.is_file() else []
png_name = args.png.name
kept = [page for page in existing if page and page[0].strip() != png_name]
replaced = len(kept) != len(existing)
⋮----
source = {}
⋮----
source = json.loads(args.source_manifest.read_text())
⋮----
metadata = {
```

## File: sprites/validate_actor_production_contracts.py
```python
#!/usr/bin/env python3
⋮----
ROOT = Path(__file__).resolve().parents[2]
CONFIG = ROOT / "config" / "actor-production-contracts.json"
ATLAS = ROOT / "assets" / "art" / "game.atlas"
EXPECTED_COMPLETE_ROSTER = {
⋮----
def fail(message: str) -> None
⋮----
def validate_complete_roster(actors) -> None
⋮----
accepted_names = {actor for actor, spec in actors.items() if spec.get("status") == "accepted"}
⋮----
missing = sorted(EXPECTED_COMPLETE_ROSTER - accepted_names)
unexpected = sorted(accepted_names - EXPECTED_COMPLETE_ROSTER)
⋮----
def main() -> None
⋮----
data = json.loads(CONFIG.read_text(encoding="utf-8"))
⋮----
contract = data.get("frame_contract") or {}
directions = contract.get("directions") or []
animations = contract.get("animations") or {}
total = contract.get("total_frames")
frames_per_direction = contract.get("frames_per_direction")
⋮----
atlas_text = ATLAS.read_text(encoding="utf-8") if ATLAS.exists() else ""
actors = data.get("actors") or {}
⋮----
accepted = []
⋮----
status = spec.get("status")
root = spec.get("atlas_root")
⋮----
png = spec.get("published_png")
⋮----
manifest_path = spec.get("published_manifest")
⋮----
path = ROOT / manifest_path
⋮----
manifest = json.loads(path.read_text(encoding="utf-8"))
⋮----
expected_png_sha256 = manifest.get("png_sha256")
⋮----
actual_png_sha256 = hashlib.sha256((ROOT / png).read_bytes()).hexdigest()
⋮----
source = spec.get("source") or {}
provenance_pairs = (
⋮----
evidence_value = manifest.get(evidence_key)
⋮----
key = f"{root}/{direction}/{animation}\n"
got = atlas_text.count(key)
```

## File: sprites/validate_actor_role_metrics.py
```python
#!/usr/bin/env python3
⋮----
ALLOWED = {
⋮----
def _load(path)
⋮----
def validate(candidate, metrics)
⋮----
constraints = candidate.get("role_gate", {}).get("metrics", {})
⋮----
unknown = sorted(set(constraints) - set(ALLOWED))
⋮----
checks = []
passed = True
⋮----
actual = metrics[metric_name]
⋮----
ok = actual >= threshold if operator == ">=" else actual <= threshold
⋮----
passed = passed and ok
⋮----
def main()
⋮----
parser = argparse.ArgumentParser(description="Validate config-driven actor role silhouette metrics")
⋮----
args = parser.parse_args()
⋮----
candidate = _load(args.candidate)
metrics = _load(args.metrics)
report = validate(candidate, metrics)
rendered = json.dumps(report, indent=2) + "\n"
```

## File: sprites/validate_final_art_promotion_consistency.py
```python
#!/usr/bin/env python3
"""Fail when accepted actor QA evidence and published manifest state drift apart."""
⋮----
ROOT = Path(__file__).resolve().parents[2]
CONTRACTS = ROOT / "config" / "actor-production-contracts.json"
ART = ROOT / "assets" / "art"
⋮----
def manifest_path(actor: str) -> Path
⋮----
def is_explicit_candidate(manifest: dict) -> bool
⋮----
stage = str(manifest.get("source_stage") or "").lower()
⋮----
def main() -> int
⋮----
contracts = json.loads(CONTRACTS.read_text(encoding="utf-8")).get("actors", {})
failures: list[str] = []
checked = 0
skipped_candidates: list[str] = []
⋮----
validation = contract.get("validation", {})
⋮----
path = manifest_path(actor)
⋮----
manifest = json.loads(path.read_text(encoding="utf-8"))
⋮----
expected_run = validation.get("android_runtime_run_id")
⋮----
expected_artifact = validation.get("android_visual_artifact_id")
```

## File: sprites/validate_ranged_attack_readability.py
```python
#!/usr/bin/env python3
"""Validate that a RANGED actor has a phone-readable forward attack protrusion."""
⋮----
def bbox(path: Path)
⋮----
def directional_extension(root: Path, direction: str) -> dict
⋮----
idle = sorted((root / "idle" / direction).glob("*.png"))
attack = sorted((root / "attack" / direction).glob("*.png"))
⋮----
ib = [bbox(p) for p in idle]
ab = [bbox(p) for p in attack]
⋮----
idle_front = median(b[2] for b in ib)
attack_front = max(b[2] for b in ab)
extension = attack_front - idle_front
⋮----
idle_front = median(b[0] for b in ib)
attack_front = min(b[0] for b in ab)
extension = idle_front - attack_front
⋮----
def main() -> None
⋮----
ap = argparse.ArgumentParser()
⋮----
args = ap.parse_args()
rows = [directional_extension(args.input, "e"), directional_extension(args.input, "w")]
minimum = min(r["forward_extension_px"] for r in rows)
payload = {
```

## File: textures/generate_character_textures.py
```python
#!/usr/bin/env python3
"""Generate deterministic CC0-style PBR textures for survivor skin and fabric.

Outputs 1024px skin albedo/normal/ORM and 512px weave fabric albedo/normal/ORM
under godot/assets/generated/textures/. Uses numpy + Pillow only.
"""
⋮----
ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "godot/assets/generated/textures"
SEED = 20261222
⋮----
def _noise(h: int, w: int, rng: np.random.Generator) -> np.ndarray
⋮----
def _blur(a: np.ndarray, passes: int = 2) -> np.ndarray
⋮----
out = a.copy()
⋮----
out = (out + np.roll(out, 1, 0) + np.roll(out, -1, 0) + np.roll(out, 1, 1) + np.roll(out, -1, 1)) / 5.0
⋮----
def save_map(name: str, rgb: np.ndarray) -> None
⋮----
arr = np.clip(rgb, 0.0, 1.0)
⋮----
def normal_from_height(height: np.ndarray, strength: float) -> np.ndarray
⋮----
dx = np.roll(height, -1, 1) - np.roll(height, 1, 1)
dy = np.roll(height, -1, 0) - np.roll(height, 1, 0)
nx = -dx * strength
ny = -dy * strength
nz = np.ones_like(height)
length = np.sqrt(nx * nx + ny * ny + nz * nz) + 1e-6
⋮----
def build_skin(size: int = 2048) -> None
⋮----
rng = np.random.default_rng(SEED)
coarse = _blur(_noise(size, size, rng), 6)
mid = _blur(_noise(size, size, rng), 2)
pores = _noise(size, size, rng)
variation = (coarse - 0.5) * 0.16 + (mid - 0.5) * 0.08 + (pores - 0.5) * 0.035
base = np.array([0.56, 0.38, 0.29], dtype=np.float32)
albedo = base[None, None, :] + variation[..., None] * np.array([1.0, 0.72, 0.58], dtype=np.float32)
# Subtle redder micro-veins / mottling.
mottle = _blur(_noise(size, size, rng), 4)
⋮----
height = _blur(pores, 1) * 0.6 + mid * 0.4
⋮----
orm = np.zeros((size, size, 3), dtype=np.float32)
⋮----
def build_fabric(size: int = 2048) -> None
⋮----
rng = np.random.default_rng(SEED + 1)
⋮----
weave = (np.sin(xx * 0.78) * np.sin(yy * 0.78) * 0.5 + 0.5)
thread = np.sin(yy * 1.56) * 0.5 + 0.5
noise = _blur(_noise(size, size, rng), 2)
base = np.array([0.055, 0.070, 0.082], dtype=np.float32)
albedo = base[None, None, :] * (0.78 + weave[..., None] * 0.30 + (noise[..., None] - 0.5) * 0.10)
⋮----
height = weave * 0.55 + thread * 0.25 + noise * 0.20
⋮----
def build_armor(size: int = 2048) -> None
⋮----
rng = np.random.default_rng(SEED + 2)
⋮----
brushed = np.sin(yy * 5.5 + np.sin(xx * 0.10) * 1.5) * 0.5 + 0.5
coarse = _blur(_noise(size, size, rng), 7)
fine = _noise(size, size, rng)
scratches = np.zeros((size, size), dtype=np.float32)
⋮----
x0 = int(rng.integers(0, size)); y0 = int(rng.integers(0, size))
length = int(rng.integers(30, 180)); angle = rng.random() * 0.9 + 0.3
⋮----
px = int(x0 + math.cos(angle) * step) % size
py = int(y0 + math.sin(angle) * step) % size
⋮----
base = np.array([0.050, 0.072, 0.088], dtype=np.float32)
albedo = base[None, None, :] * (0.76 + brushed[..., None] * 0.22 + (coarse[..., None] - 0.5) * 0.28)
⋮----
height = brushed * 0.25 + coarse * 0.45 + scratches * 2.0 + fine * 0.15
⋮----
MPFB_SKIN_SOURCES = {
MPFB_SKINS_ROOT = Path("/opt/data/.config/blender/4.5/extensions/.user/user_default/mpfb/data/skins")
⋮----
def build_mpfb_skin_maps(size: int = 2048) -> None
⋮----
"""Use installed MakeHuman CC0 skin diffuse maps when available; otherwise
    keep the procedural skin albedo as fallback."""
⋮----
src = MPFB_SKINS_ROOT / rel
⋮----
im = Image.open(src).convert("RGB")
⋮----
im = im.resize((size, size), Image.LANCZOS)
# Keep a small warm grade so the pale MakeHuman diffuse sits in the
# dark containment palette without losing pore/detail contrast.
arr = np.asarray(im, dtype=np.float32) / 255.0
arr = np.clip(arr * np.array([0.90, 0.82, 0.78], dtype=np.float32), 0.0, 1.0)
⋮----
files = sorted(p.name for p in OUT.glob("hero_*_*.png"))
```

## File: textures/generate_fx_textures.py
```python
#!/usr/bin/env python3
"""Deterministic additive VFX sprite textures for Deadline: Zero (v5 visual pass).

Generates 128 px RGBA sprites into godot/assets/generated/textures/:
  fx_spark.png   soft hot core with falloff (impact/muzzle sparks)
  fx_ring.png    thin expanding shock ring (ground bursts / dash)
  fx_flare.png   star flare with 4 streaks (muzzle flash / kill flash)
  fx_streak.png  elongated speed streak (dash burst)
Sampled with DeadlineZero/DZFxBillboard (additive) via billboarded quads.
"""
⋮----
ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "godot/assets/generated/textures"
SIZE = 128
⋮----
def grid()
⋮----
cx = (SIZE - 1) * 0.5
u = (xx - cx) / cx
v = (yy - cx) / cx
⋮----
def save(name: str, rgb: np.ndarray, alpha: np.ndarray) -> float
⋮----
arr = np.zeros((SIZE, SIZE, 4), dtype=np.float32)
⋮----
path = OUT / f"{name}.png"
⋮----
def make_spark()
⋮----
r = np.sqrt(u * u + v * v)
core = np.exp(-(r * r) / 0.012)
halo = np.exp(-(r * r) / 0.16)
alpha = np.clip(core * 1.15 + halo * 0.55, 0.0, 1.0) * np.clip(1.0 - r, 0.0, 1.0) ** 0.35
hot = np.clip(core, 0.0, 1.0)
rgb = np.zeros((SIZE, SIZE, 3), dtype=np.float32)
⋮----
def make_ring()
⋮----
dist = np.abs(r - 0.80)
band = np.exp(-(dist * dist) / 0.0022)
glow = np.exp(-(dist * dist) / 0.020)
inner = np.clip(0.10 - np.abs(r - 0.68) * 0.25, 0.0, 1.0)
alpha = np.clip(band * 1.0 + glow * 0.35 + inner * 0.25, 0.0, 1.0) * np.clip((1.0 - r) * 12.0, 0.0, 1.0)
⋮----
def make_flare()
⋮----
core = np.exp(-(r * r) / 0.010)
horiz = np.exp(-(v * v) / 0.0025) * np.exp(-(u * u) / 0.30)
vert = np.exp(-(u * u) / 0.0025) * np.exp(-(v * v) / 0.18)
diag_a = np.exp(-((u - v) * (u - v)) / 0.006) * np.exp(-(r * r) / 0.12) * 0.30
diag_b = np.exp(-((u + v) * (u + v)) / 0.006) * np.exp(-(r * r) / 0.12) * 0.30
alpha = np.clip(core * 1.1 + horiz * 0.55 + vert * 0.45 + diag_a + diag_b, 0.0, 1.0)
⋮----
hot = np.clip(core + horiz * 0.4, 0.0, 1.0)
⋮----
def make_streak()
⋮----
body = np.exp(-(v * v) / 0.020) * np.clip(1.0 - np.abs(u), 0.0, 1.0) ** 1.4
head = np.exp(-((u + 0.45) * (u + 0.45)) / 0.08) * np.exp(-(v * v) / 0.05)
alpha = np.clip(body * 0.85 + head * 0.65, 0.0, 1.0)
⋮----
def make_puff()
⋮----
# Deterministic fbm-like clumpiness from a fixed seed so smoke reads as wispy, not a disc.
rng = np.random.default_rng(20261227)
coarse = rng.standard_normal((8, 8)).astype(np.float32)
clump = np.zeros((SIZE, SIZE), dtype=np.float32)
fy = np.linspace(0.0, 7.999, SIZE)
fx = np.linspace(0.0, 7.999, SIZE)
y0 = fy.astype(int)
x0 = fx.astype(int)
ty = (fy - y0)[:, None]
tx = (fx - x0)[None, :]
ty = ty * ty * (3.0 - 2.0 * ty)
tx = tx * tx * (3.0 - 2.0 * tx)
c00 = coarse[np.ix_(y0, x0)]
c10 = coarse[np.ix_((y0 + 1) % 8, x0)]
c01 = coarse[np.ix_(y0, (x0 + 1) % 8)]
c11 = coarse[np.ix_((y0 + 1) % 8, (x0 + 1) % 8)]
clump = (c00 * (1 - tx) + c01 * tx) * (1 - ty) + (c10 * (1 - tx) + c11 * tx) * ty
clump = np.clip(0.5 + clump * 0.35, 0.0, 1.0)
body = np.clip(1.0 - r * 1.08, 0.0, 1.0) ** 1.6
alpha = np.clip(body * (0.35 + 0.75 * clump), 0.0, 1.0) * np.clip((1.0 - r) * 6.0, 0.0, 1.0)
shade = 0.55 + 0.32 * clump
rgb = np.stack([shade, shade * 0.98, shade * 0.95], axis=-1)
⋮----
def make_cookie()
⋮----
bars = (0.5 + 0.5 * np.cos(u * np.pi * 4.0)) ** 0.8
cross = 0.5 + 0.5 * np.cos(v * np.pi * 3.0)
grate = 0.55 + 0.30 * bars + 0.15 * cross
edge = np.clip(1.0 - 0.35 * np.maximum(np.abs(u), np.abs(v)), 0.55, 1.0)
gray = np.clip(0.72 + 0.28 * grate * edge, 0.0, 1.0)
rgb = np.stack([gray, gray, gray], axis=-1)
⋮----
def main() -> int
⋮----
builders = {
count = 0
⋮----
size = save(name, rgb, alpha)
```

## File: textures/generate_gear_textures.py
```python
#!/usr/bin/env python3
"""Deterministic procedural PBR gear texture sets for Deadline: Zero (v4 visual pass, v16 1024 px).

Generates 5 sets x {albedo, normal, orm} at 1024 px into godot/assets/generated/textures/.
Albedo maps are near-white grayscale detail so DZCharacterFinish _Tint colours stay meaningful
(metal panel lines, polymer ribs, rubber grain, enemy corrosion, boss grooves).
Sampling in Unity is triplanar (object space) because v3 GLBs are exported without UVs.
"""
⋮----
ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "godot/assets/generated/textures"
SIZE = 1024
⋮----
SETS = {
⋮----
def periodic_noise(rng: np.random.RandomState, cutoff: float) -> np.ndarray
⋮----
noise = rng.rand(SIZE, SIZE).astype(np.float32)
spec = np.fft.fft2(noise)
fy = np.fft.fftfreq(SIZE)[:, None]
fx = np.fft.fftfreq(SIZE)[None, :]
mask = np.exp(-(fx * fx + fy * fy) / (2.0 * cutoff * cutoff))
out = np.real(np.fft.ifft2(spec * mask)).astype(np.float32)
⋮----
def seam_lines(size: int, spacing: int, width: float) -> np.ndarray
⋮----
coords = np.arange(size, dtype=np.float32)
d = np.abs(((coords + spacing * 0.5) % spacing) - spacing * 0.5)
line = np.clip(1.0 - d / max(width, 0.1), 0.0, 1.0)
⋮----
def rivets(size: int, spacing: int, radius: float) -> np.ndarray
⋮----
gx = ((xx + spacing * 0.5) % spacing) - spacing * 0.5
gy = ((yy + spacing * 0.5) % spacing) - spacing * 0.5
dist = np.sqrt(gx * gx + gy * gy)
⋮----
def make_set(name: str, cfg: dict) -> list[Path]
⋮----
rng = np.random.RandomState(int(cfg["seed"]))
scale = SIZE / 512.0
⋮----
u = xx / SIZE
v = yy / SIZE
⋮----
low = periodic_noise(rng, 6.0)
mid = periodic_noise(rng, 22.0)
high = periodic_noise(rng, 90.0)
style = cfg["style"]
base = np.array(cfg["base"], dtype=np.float32)
⋮----
albedo = np.ones((SIZE, SIZE), dtype=np.float32)
height = np.zeros((SIZE, SIZE), dtype=np.float32)
ao = np.ones((SIZE, SIZE), dtype=np.float32)
rough = np.full((SIZE, SIZE), (cfg["rough"][0] + cfg["rough"][1]) * 0.5, dtype=np.float32)
metal = np.full((SIZE, SIZE), cfg["metal"], dtype=np.float32)
⋮----
spacing = int(round((128 if style != "boss" else 170) * scale))
seams = seam_lines(SIZE, spacing, (3.2 if style != "boss" else 6.0) * scale)
rivet = rivets(SIZE, spacing, (5.0 if style != "boss" else 7.0) * scale)
brush = 0.5 + 0.5 * np.sin(yy / scale * (0.55 if style != "boss" else 0.22) + mid * 5.0)
⋮----
grooves = 0.5 + 0.5 * np.sin(v * np.pi * 26.0)
groove_mask = np.clip((grooves - 0.72) * 4.0, 0.0, 1.0)
⋮----
blotch = np.clip((low - 0.54) * 3.2, 0.0, 1.0)
pitting = np.clip((high - 0.62) * 3.0, 0.0, 1.0)
⋮----
albedo = albedo * (1.0 - 0.25 * blotch) + (0.46 * 0.25 * blotch)
⋮----
ribs = 0.5 + 0.5 * np.sin(u * np.pi * 48.0)
cross = 0.5 + 0.5 * np.sin(v * np.pi * 12.0)
⋮----
grain = periodic_noise(rng, 180.0)
ridges = 0.5 + 0.5 * np.sin((u + v) * np.pi * 90.0)
⋮----
metal = np.zeros((SIZE, SIZE), dtype=np.float32)
⋮----
# v16: directional scratches + chipped paint/pitting, deterministic and scale-normalized.
⋮----
angle = 0.24 if style == "metal" else (-0.31 if style == "boss" else 0.42)
⋮----
warp = periodic_noise(rng, 24.0)
line_coord = (u * ca + v * sa) * 90.0 + warp * 1.4
streak = 0.5 + 0.5 * np.sin(line_coord * np.pi * 2.0)
scratch = np.clip((streak - 0.90) * 10.0, 0.0, 1.0) * np.clip((mid - 0.38) * 2.4, 0.0, 1.0)
chips = np.clip((high - 0.74) * 4.5, 0.0, 1.0) * np.clip((low - 0.42) * 2.5, 0.0, 1.0)
⋮----
albedo = np.clip(albedo, 0.0, 1.0)
rough = np.clip(rough, 0.06, 0.98)
metal = np.clip(metal, 0.0, 1.0)
ao = np.clip(ao, 0.0, 1.0)
⋮----
albedo_rgb = np.clip(albedo[..., None] * base[None, None, :], 0.0, 1.0)
⋮----
strength = 2.2
dx = (np.roll(height, -1, axis=1) - np.roll(height, 1, axis=1)) * strength
dy = (np.roll(height, -1, axis=0) - np.roll(height, 1, axis=0)) * strength
nx = -dx
ny = -dy
nz = np.ones_like(nx)
inv = 1.0 / np.sqrt(nx * nx + ny * ny + nz * nz)
normal_rgb = np.stack(((nx * inv) * 0.5 + 0.5, (ny * inv) * 0.5 + 0.5, (nz * inv) * 0.5 + 0.5), axis=-1)
⋮----
orm_rgb = np.stack((ao, rough, metal), axis=-1)
⋮----
paths = []
⋮----
path = OUT / f"{name}_{suffix}.png"
arr = np.clip(rgb * 255.0 + 0.5, 0.0, 255.0).astype(np.uint8)
⋮----
def main() -> int
⋮----
count = 0
⋮----
paths = make_set(name, cfg)
```

## File: unity/build_local.sh
```bash
#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
UNITY_VERSION="${UNITY_VERSION:-6000.0.40f1}"
SCRATCH="${DZ_SCRATCH:-/opt/data/cache/scratch/unity}"
BUILD_METHOD="${DZ_BUILD_METHOD:-DeadlineZero.EditorTools.DzAndroidBuild.BuildCi}"
mkdir -p "$SCRATCH"

if [ -n "${UNITY_BIN:-}" ]; then
  BIN="$UNITY_BIN"
elif [ -x "$HOME/Unity/Hub/Editor/${UNITY_VERSION}/Editor/Unity" ]; then
  BIN="$HOME/Unity/Hub/Editor/${UNITY_VERSION}/Editor/Unity"
elif [ -x "/opt/data/tools/unity/Unity-${UNITY_VERSION}/Editor/Unity" ]; then
  BIN="/opt/data/tools/unity/Unity-${UNITY_VERSION}/Editor/Unity"
else
  echo "UNITY_EDITOR_NOT_FOUND: installez Unity ${UNITY_VERSION} ou exportez UNITY_BIN" >&2
  exit 2
fi

echo "UNITY_BIN=$BIN"
"$BIN" -version
"$BIN" -batchmode -nographics -quit \
  -projectPath "$ROOT/unity" \
  -executeMethod "$BUILD_METHOD" \
  -logFile "$SCRATCH/BuildCi.log"

if [ "$BUILD_METHOD" = "DeadlineZero.EditorTools.DzAndroidBuild.BuildTest" ]; then
  APK="$ROOT/unity/build/Android/deadline-zero-unity-test.apk"
  REPORT="$ROOT/unity/build/Android/unity-ci-report-test.txt"
  test -s "$APK"
  test -s "$REPORT"
  echo "DZ_TEST_REPORT_CONTENT=$(cat "$REPORT")"
  echo "DZ_TEST_APK_OK $APK"
  exit 0
fi

APK="$ROOT/unity/build/Android/deadline-zero-unity-debug.apk"
REPORT="$ROOT/unity/build/Android/unity-ci-report.txt"
test -s "$APK"
test -s "$REPORT"
bash "$ROOT/tools/unity/verify_unity_ci.sh" "$APK" "$REPORT"
```

## File: unity/convert_assets_to_fbx.py
```python
#!/usr/bin/env python3
"""Convert Godot assets into a Unity-importable tree (FBX + PNG/JPG + WAV)."""
⋮----
ROOT = Path(__file__).resolve().parents[2]
SRC = ROOT / "godot" / "assets"
DST = ROOT / "unity" / "Assets"
⋮----
def convert_one(src: Path) -> Path
⋮----
rel = src.relative_to(SRC)
out = DST / "Resources" / "Art" / "Converted" / rel.with_suffix(".fbx")
⋮----
def main() -> None
⋮----
models = sorted([p for p in SRC.rglob("*") if p.suffix.lower() in {".glb", ".gltf"}])
tex = sorted([p for p in SRC.rglob("*") if p.suffix.lower() in {".png", ".jpg", ".jpeg"}])
audio = sorted([p for p in SRC.rglob("*.wav")])
⋮----
dst = DST / "Resources" / "Art" / "Textures" / src.relative_to(SRC)
⋮----
dst = DST / "Resources" / "Audio" / "Authored" / src.name
```

## File: unity/verify_unity_ci.sh
```bash
#!/usr/bin/env bash
set -euo pipefail
APK="${1:-unity/build/Android/deadline-zero-unity-debug.apk}"
REPORT="${2:-unity/build/Android/unity-ci-report.txt}"
test -s "$APK" || { echo "MISSING_APK $APK"; exit 1; }
test -s "$REPORT" || { echo "MISSING_REPORT $REPORT"; exit 1; }
grep -q 'DZ_CI_REPORT_OK' "$REPORT"
grep -qE 'probes=[0-9]+' "$REPORT"
echo "DZ_APK_BYTES=$(stat -c%s "$APK")"
echo "DZ_APK_SHA256=$(sha256sum "$APK" | awk '{print $1}')"
echo "DZ_CI_ARTIFACT_OK"
```

## File: build_final_sprite_frames.py
```python
#!/usr/bin/env python3
"""Batch-cut all production actor sheets defined by final-sprite-layout.json.

Requires Pillow because it delegates frame extraction to slice_sprite_sheet.py.
Typical final-art command:

  python tools/build_final_sprite_frames.py --clean --require-all --strict

Without --require-all, missing source PNGs are skipped so artists can deliver actors incrementally.
"""
⋮----
ROOT = Path(__file__).resolve().parents[1]
LAYOUT = ROOT / "art_sources" / "final-sprite-layout.json"
CUTTER = ROOT / "tools" / "slice_sprite_sheet.py"
DEFAULT_OUTPUT = ROOT / "build" / "art_frames"
⋮----
cell_arg = str(cell_w) if cell_w == cell_h else f"{cell_w}x{cell_h}"
command = [
⋮----
def manifest_path(actor: dict, output: Path) -> Path
⋮----
def main() -> int
⋮----
parser = argparse.ArgumentParser(description=__doc__)
⋮----
args = parser.parse_args()
⋮----
layout = json.loads(LAYOUT.read_text(encoding="utf-8"))
actors = sorted(layout["actors"], key=lambda actor: (actor["priority"], actor["id"]))
output = args.output.resolve()
⋮----
missing: list[str] = []
warnings: list[str] = []
built: list[dict] = []
⋮----
sheet = ROOT / "art_sources" / f"{actor['id']}.png"
⋮----
completed = subprocess.run(
⋮----
manifest = manifest_path(actor, output)
⋮----
metadata = json.loads(manifest.read_text(encoding="utf-8"))
actor_warnings = metadata.get("warnings", [])
⋮----
aggregate = {
aggregate_path = output / "final-sprite-build.json"
```

## File: import_pixellab_idle.py
```python
#!/usr/bin/env python3
"""Import a manually generated PixelLab idle animation into Deadline Zero.

The tool accepts an animated GIF or a directory of PNG frames, normalizes it to
the actor cell from art_sources/final-sprite-layout.json, selects the contracted
idle frame count, preserves pixel scale by default, anchors frames to a stable
foot pivot, and writes production-named frames plus a preview/QA manifest.

Example:
  python -m pip install pillow
  python tools/import_pixellab_idle.py rex s art_sources/pixellab/rex_idle_s.gif

Output:
  build/pixellab_idle/survivor/rex/idle/s/idle_00.png ... idle_03.png
  build/pixellab_idle/rex_idle_s.gif
  build/pixellab_idle/rex_idle_s.json
"""
⋮----
ROOT = Path(__file__).resolve().parents[1]
LAYOUT = ROOT / "art_sources" / "final-sprite-layout.json"
DEFAULT_OUT = ROOT / "build" / "pixellab_idle"
DIRECTIONS = ("n", "ne", "e", "se", "s", "sw", "w", "nw")
⋮----
def load_actor(actor_id: str) -> tuple[dict, dict]
⋮----
layout = json.loads(LAYOUT.read_text(encoding="utf-8"))
⋮----
def load_frames(source: Path) -> tuple[list[Image.Image], list[int]]
⋮----
paths = sorted(source.glob("*.png"))
⋮----
im = Image.open(source)
⋮----
def alpha_bbox(im: Image.Image)
⋮----
def evenly_spaced_indices(count: int, wanted: int) -> list[int]
⋮----
def normalize(frame: Image.Image, cell: tuple[int, int], foot_y: int | None) -> tuple[Image.Image, dict]
⋮----
bbox = alpha_bbox(frame)
⋮----
art = frame.crop(bbox)
⋮----
scale = min((cw - 4) / aw, (ch - 4) / ah)
⋮----
art = art.resize((nw, nh), Image.Resampling.NEAREST)
⋮----
target_foot = foot_y if foot_y is not None else ch - 3
x = (cw - aw) // 2
y = target_foot - ah
⋮----
y = 2
canvas = Image.new("RGBA", (cw, ch), (0, 0, 0, 0))
⋮----
out_bbox = alpha_bbox(canvas)
⋮----
def main() -> int
⋮----
ap = argparse.ArgumentParser(description=__doc__)
⋮----
args = ap.parse_args()
⋮----
wanted = (layout["bossFrames"] if actor["profile"] == "boss" else layout["standardFrames"])["idle"]
cell = tuple(actor["cell"])
⋮----
chosen = evenly_spaced_indices(len(frames), wanted)
⋮----
foot_values = [m["footY"] for m in metrics]
center_values = [m["centerX"] for m in metrics]
warnings = []
⋮----
out = args.output.resolve()
frame_dir = out / actor["root"] / "idle" / args.direction
⋮----
preview = out / f"{args.actor}_idle_{args.direction}.gif"
⋮----
manifest = {
manifest_path = out / f"{args.actor}_idle_{args.direction}.json"
```

## File: slice_sprite_sheet.py
```python
#!/usr/bin/env python3
"""Cut a deterministic Deadline Zero actor sprite sheet into atlas-ready PNG frames.

Requires Pillow (`python -m pip install pillow`). The sheet layout is intentionally simple:
- rows: 8 directions in N, NE, E, SE, S, SW, W, NW order
- columns: motion groups in idle, run, attack, hit, death order
- every source cell has the same dimensions

The cutter also records alpha bounds and catches unstable foot/center pivots before packing.
Death is excluded from pivot-stability checks because the authored silhouette is expected to fall.
"""
⋮----
DIRECTIONS = ("n", "ne", "e", "se", "s", "sw", "w", "nw")
STANDARD = {"idle": 4, "run": 8, "attack": 6, "hit": 3, "death": 8}
BOSS = {"idle": 6, "run": 8, "attack": 8, "hit": 4, "death": 10}
PIVOT_CHECKED_MOTIONS = frozenset(("idle", "run", "attack", "hit"))
⋮----
def parse_cell(value: str) -> Tuple[int, int]
⋮----
token = value.lower().replace("x", ",")
parts = [part.strip() for part in token.split(",") if part.strip()]
⋮----
size = int(parts[0])
⋮----
def frame_counts(args: argparse.Namespace) -> Dict[str, int]
⋮----
base = dict(BOSS if args.boss else STANDARD)
⋮----
override = getattr(args, motion)
⋮----
def occupied_bbox(frame: Image.Image)
⋮----
def validate_padding(frame: Image.Image, padding: int) -> bool
⋮----
bbox = occupied_bbox(frame)
⋮----
def alpha_metrics(frame: Image.Image)
⋮----
valid = [item for item in sequence if item["metrics"] is not None]
⋮----
median_foot = statistics.median(item["metrics"]["footY"] for item in valid)
median_center = statistics.median(item["metrics"]["centerX"] for item in valid)
motion_multiplier = 2.0 if motion == "attack" else 1.0
allowed_foot = foot_tolerance * motion_multiplier
allowed_center = center_tolerance * motion_multiplier
⋮----
frame_index = item["index"]
metrics = item["metrics"]
foot_delta = abs(metrics["footY"] - median_foot)
center_delta = abs(metrics["centerX"] - median_center)
⋮----
total_columns = sum(counts.values())
required_w = total_columns * cell_w
required_h = len(DIRECTIONS) * cell_h
⋮----
root_path = Path(*root.split("/"))
metadata = {
⋮----
column = 0
⋮----
sequence: list[dict] = []
⋮----
x = column * cell_w
y = row * cell_h
frame = sheet.crop((x, y, x + cell_w, y + cell_h))
metrics = alpha_metrics(frame)
⋮----
target_dir = output / root_path / direction
⋮----
target = target_dir / f"{motion}_{frame_index:02d}.png"
⋮----
frame_record = {
⋮----
def main() -> int
⋮----
parser = argparse.ArgumentParser(description=__doc__)
⋮----
args = parser.parse_args()
⋮----
counts = frame_counts(args)
⋮----
sheet = source.convert("RGBA")
metadata = export(
⋮----
manifest_name = args.root.strip("/").replace("/", "__") + ".frames.json"
manifest_path = args.output / manifest_name
⋮----
warnings = metadata["warnings"]
```

## File: test_verify_final_atlas.py
```python
#!/usr/bin/env python3
⋮----
class FinalAtlasVerifierTest(unittest.TestCase)
⋮----
def test_parse_atlas_preserves_paths_pages_and_frame_indices(self) -> None
⋮----
text = """game.png
⋮----
atlas = Path(directory) / "game.atlas"
⋮----
parsed = verify_final_atlas.parse_atlas(atlas)
pages = verify_final_atlas.atlas_pages(atlas)
⋮----
def test_expected_contract_applies_fast_run_override_only_to_run(self) -> None
⋮----
layout = {
expected = verify_final_atlas.expected_contract(layout)
```

## File: texturepacker-final.json
```json
{
  "pot": false,
  "paddingX": 4,
  "paddingY": 4,
  "edgePadding": true,
  "duplicatePadding": true,
  "rotation": false,
  "minWidth": 256,
  "minHeight": 256,
  "maxWidth": 4096,
  "maxHeight": 4096,
  "stripWhitespaceX": false,
  "stripWhitespaceY": false,
  "alias": true,
  "ignoreBlankImages": false,
  "fast": false,
  "debug": false,
  "filterMin": "Nearest",
  "filterMag": "Nearest",
  "wrapX": "ClampToEdge",
  "wrapY": "ClampToEdge",
  "format": "RGBA8888",
  "useIndexes": true,
  "bleed": true,
  "bleedIterations": 2,
  "limitMemory": true,
  "grid": false,
  "scale": [1.0],
  "scaleSuffix": [""]
}
```

## File: validate_final_sprite_layout.py
```python
#!/usr/bin/env python3
"""Validate the final production sprite-sheet contract without external dependencies.

The validator always checks layout integrity and TexturePacker parity. If actor PNG
files are present in art_sources/, it also validates their PNG dimensions directly
from the IHDR chunk.
"""
⋮----
ROOT = Path(__file__).resolve().parents[1]
LAYOUT_PATH = ROOT / "art_sources" / "final-sprite-layout.json"
PACKER_PATH = ROOT / "tools" / "texturepacker-final.json"
PNG_SIGNATURE = b"\x89PNG\r\n\x1a\n"
EXPECTED_DIRECTIONS = ["n", "ne", "e", "se", "s", "sw", "w", "nw"]
EXPECTED_MOTIONS = ["idle", "run", "attack", "hit", "death"]
⋮----
def fail(message: str) -> None
⋮----
def positive_int(value, label: str) -> int
⋮----
def validate_frame_map(value, label: str) -> dict[str, int]
⋮----
def png_dimensions(path: Path) -> tuple[int, int]
⋮----
header = handle.read(24)
⋮----
def validate_actor(actor: dict, standard: dict[str, int], boss: dict[str, int]) -> tuple[str, str, int, int, int]
⋮----
actor_id = actor.get("id")
root = actor.get("root")
profile = actor.get("profile")
cell = actor.get("cell")
priority = actor.get("priority")
⋮----
cell_w = positive_int(cell[0], f"{actor_id}.cell[0]")
cell_h = positive_int(cell[1], f"{actor_id}.cell[1]")
⋮----
expected_cell = 128 if profile == "boss" else 96
⋮----
priority = positive_int(priority, f"{actor_id}.priority")
⋮----
counts = dict(boss if profile == "boss" else standard)
⋮----
columns = sum(counts.values())
⋮----
def validate_packing(layout_packing: dict) -> None
⋮----
padding = positive_int(layout_packing.get("padding"), "packing.padding")
⋮----
max_page = layout_packing.get("maxPage")
⋮----
packer = json.loads(PACKER_PATH.read_text(encoding="utf-8"))
parity = {
⋮----
def main() -> int
⋮----
layout = json.loads(LAYOUT_PATH.read_text(encoding="utf-8"))
⋮----
standard = validate_frame_map(layout.get("standardFrames"), "standardFrames")
boss = validate_frame_map(layout.get("bossFrames"), "bossFrames")
actors = layout.get("actors")
⋮----
ids: set[str] = set()
roots: set[str] = set()
present = 0
⋮----
png = ROOT / "art_sources" / f"{actor_id}.png"
```

## File: validate_rex_reference.py
```python
#!/usr/bin/env python3
"""Keep Rex's final-art reference aligned with the machine-readable sprite contract."""
⋮----
ROOT = Path(__file__).resolve().parents[1]
LAYOUT = ROOT / "art_sources" / "final-sprite-layout.json"
REFERENCE = ROOT / "art_sources" / "rex-reference.md"
EXPECTED_DIRECTIONS = ["n", "ne", "e", "se", "s", "sw", "w", "nw"]
EXPECTED_MOTIONS = ["idle", "run", "attack", "hit", "death"]
⋮----
def fail(message: str) -> None
⋮----
def main() -> int
⋮----
layout = json.loads(LAYOUT.read_text(encoding="utf-8"))
reference = REFERENCE.read_text(encoding="utf-8")
rex = next((actor for actor in layout["actors"] if actor["id"] == "rex"), None)
⋮----
counts = dict(layout["standardFrames"])
⋮----
columns = sum(counts[motion] for motion in EXPECTED_MOTIONS)
width = columns * rex["cell"][0]
height = len(EXPECTED_DIRECTIONS) * rex["cell"][1]
total = columns * len(EXPECTED_DIRECTIONS)
⋮----
required_tokens = [
```

## File: verify_final_atlas.py
```python
#!/usr/bin/env python3
"""Verify that a packed libGDX TextureAtlas covers the final actor animation contract."""
⋮----
ROOT = Path(__file__).resolve().parents[1]
LAYOUT_PATH = ROOT / "art_sources" / "final-sprite-layout.json"
PNG_SIGNATURE = b"\x89PNG\r\n\x1a\n"
⋮----
def atlas_pages(path: Path) -> list[str]
⋮----
pages: list[str] = []
⋮----
stripped = raw.strip()
⋮----
lower = stripped.lower()
⋮----
def png_dimensions(path: Path) -> tuple[int, int]
⋮----
header = handle.read(24)
⋮----
def parse_atlas(path: Path) -> dict[str, set[int]]
⋮----
regions: dict[str, set[int]] = {}
current: str | None = None
current_index = -1
⋮----
def commit() -> None
⋮----
current = None
⋮----
current = stripped.replace("\\", "/").strip("/")
⋮----
current_index = int(value.strip())
⋮----
def expected_contract(layout: dict) -> dict[str, set[int]]
⋮----
directions = layout["directions"]
motions = layout["motionOrder"]
expected: dict[str, set[int]] = {}
⋮----
counts = dict(layout["bossFrames"] if actor["profile"] == "boss" else layout["standardFrames"])
⋮----
key = f"{actor['root']}/{direction}/{motion}"
⋮----
def validate_pages(atlas: Path, layout: dict) -> list[tuple[str, int, int]]
⋮----
names = atlas_pages(atlas)
⋮----
root = atlas.parent.resolve()
seen: set[str] = set()
result: list[tuple[str, int, int]] = []
⋮----
page = (atlas.parent / name).resolve()
⋮----
def main() -> int
⋮----
parser = argparse.ArgumentParser(description=__doc__)
⋮----
args = parser.parse_args()
atlas = args.atlas.resolve()
⋮----
layout = json.loads(LAYOUT_PATH.read_text(encoding="utf-8"))
pages = validate_pages(atlas, layout)
actual = parse_atlas(atlas)
expected = expected_contract(layout)
missing_keys: list[str] = []
bad_indices: list[str] = []
⋮----
actual_indices = actual.get(key)
⋮----
missing = sorted(required_indices - actual_indices)
extra = sorted(actual_indices - required_indices)
⋮----
expected_frames = sum(len(indices) for indices in expected.values())
```
