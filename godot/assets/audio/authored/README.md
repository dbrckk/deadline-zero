# Deadline: Zero authored audio

The production audio pack is original project sound design generated deterministically from a
committed numpy DSP builder, selected CC0 Kenney one-shots, and baked GeneralUser GS melodic note
stems.

- Generator: `tools/audio/generate_deadline_zero_audio.py` (`python3 tools/audio/generate_deadline_zero_audio.py`)
- Deterministic seed: `20261220`
- Delivery format: 48 kHz, 16-bit PCM WAV (mono SFX/UI cues, stereo score and ambience loops)
- Original DSP mastering: master high-pass 28 Hz, low shelf +2 dB @ 70 Hz, -1.5 dB dip @ 300 Hz,
  air shelf +1 dB @ 8 kHz, 2.5:1 bus compressor (20 ms attack / 180 ms release, max 4 dB GR),
  look-ahead true-peak limiting.
- Mastering targets: score layers about **-16 LUFS** integrated with true peak <= **-1 dBTP**;
  every one-shot cue sample peak <= -1.0 dBFS and true peak <= -1 dBTP; ambience loops
  -28 dBFS RMS (about -28 LUFS), 24 s seamless.
- CC0 audio sources: **CC0-1.0** Kenney packs (`impact-sounds`, `sci-fi-sounds`, `digital-audio`,
  `rpg-audio`, `interface-sounds`, `ui-audio`) vendored as 48 kHz mono 16-bit WAV under
  `art_sources/audio/third_party/kenney/<pack>/wav` with their `License.txt`. See
  `art_sources/audio/SOURCES.md` for URLs, selected files and conversion command.
- Sampled melodic layers: GeneralUser GS (GeneralUser GS License v2.0, free for personal and
  commercial music/software use) rendered offline with tinysoundfont via
  `tools/audio/render_soundfont_stems.py` into `art_sources/audio/soundfont/<instrument>/<midi>.wav`.
  The CI generator reads these WAV note stems with stdlib `wave` + numpy only and needs no
  soundfont or audio encoder at build time.
- All other layers (noise beds, sub bodies, industrial percussion, risers, reverbs, ambience
  composition) are original Deadline: Zero DSP synthesis; no copyrighted recordings, loops or
  third-party music are used.

## Generated production set (34 WAV files)

Weapons (layered: CC0 transient + sub body + texture/tail): `weapon_vanguard.wav` (0.24 s),
`weapon_scatter.wav` (0.40 s), `weapon_rail.wav` (0.46 s), `weapon_inferno.wav` (0.34 s),
`weapon_cryo.wav` (0.28 s), `weapon_arc.wav` (0.26 s).

Combat impacts (strictly increasing duration): `impact_hit.wav` (0.18 s),
`impact_critical.wav` (0.26 s), `impact_kill.wav` (0.38 s), `impact_boss.wav` (0.62 s).

Boss: `boss_stinger.wav` (2.8 s, stereo, low brass + sub + metallic scream + 1.4 s reverb).

Score (96 BPM, D Phrygian, 4/4, 16 bars, exactly 40.000 s, synchronized layers):
`music_run_loop.wav` and `music_pressure_layer.wav`. Sampled bass, pad, crystal arp, saw lead and
synth-brass stabs are layered with original DSP drums, sidechain and noise risers; both loop
seamlessly and master to -16 LUFS / true peak <= -1 dBTP.

UI/progression: `ui_level_up.wav` (0.90 s), `ui_upgrade_confirm.wav` (0.45 s),
`ui_pause_toggle.wav` (0.16 s), `ui_game_over.wav` (1.90 s), `ui_dash.wav` (0.32 s),
`ui_medkit.wav` (0.55 s), `ui_chain.wav` (0.40 s), `ui_hazard_warning.wav` (0.90 s),
`ui_hazard_blast.wav` (0.65 s), `ui_surge.wav` (1.20 s), `ui_xp_collect.wav` (0.28 s),
`ui_sector_clear.wav` (0.80 s).

Per-sector ambience loops (24 s stereo, seamless, -28 dBFS RMS):
`ambience_quarantine_yard.wav` (wind + droplets + distant gate), `ambience_cinder_foundry.wav`
(furnace rumble + crackles + industrial bell), `ambience_reactor_core.wav` (electrical hum +
liquid + pulse), `ambience_drowned_relay.wav` (rain + underground swells + radio static).

Gameplay extras: `boss_slam.wav` (0.70 s heavy impact + reverb), `enemy_charge.wav` (0.45 s
filtered growl + scrape), `ui_hit_player.wav` (0.30 s body impact + sub), `enemy_growl.wav`
(0.55 s), `boss_roar.wav` (1.40 s), `ui_sector_clear.wav` (0.80 s), `ui_xp_collect.wav` (0.28 s).

The generator produces 34 WAV assets in total. The generated WAV files are build artifacts and
are intentionally git-ignored; official Godot CI/release workflows install numpy and run the
generator before the first Godot import so the exact deterministic audio is packaged into
APK/AAB builds.

## Regeneration and verification

```bash
python3 tools/audio/generate_deadline_zero_audio.py
ffprobe -v error -show_entries format=duration -of csv=p=0 godot/assets/audio/authored/music_run_loop.wav
ffmpeg -hide_banner -i godot/assets/audio/authored/music_run_loop.wav -af ebur128=peak=true -f null -
```
