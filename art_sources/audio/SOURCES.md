# Audio sources — Deadline: Zero

Acquisition date: 2026-12-20.

## Third-party CC0 one-shots (Kenney)

All packs are distributed by Kenney (www.kenney.nl) under **CC0-1.0**
(Creative Commons Zero, https://creativecommons.org/publicdomain/zero/1.0/). Each pack's original
`License.txt` is kept alongside the vendored WAVs.

Downloaded from the URLs recorded in the canonical audio plan:

| Pack | URL | Selected files (in `wav/`) |
| --- | --- | --- |
| impact-sounds | https://kenney.nl/media/pages/assets/impact-sounds/87b4ddecda-1677589768/kenney_impact-sounds.zip | impactMetal_heavy_000, impactMetal_medium_000, impactPlate_heavy_000, impactPunch_heavy_000, impactPunch_medium_000, impactBell_heavy_000, impactSoft_heavy_000 |
| sci-fi-sounds | https://kenney.nl/media/pages/assets/sci-fi-sounds/6b296f9ecf-1677589334/kenney_sci-fi-sounds.zip | explosionCrunch_000, lowFrequency_explosion_000, laserLarge_000, laserSmall_000, forceField_000, impactMetal_000, thrusterFire_000, computerNoise_000 |
| digital-audio | https://kenney.nl/media/pages/assets/digital-audio/216eac4753-1677590265/kenney_digital-audio.zip | zap1, zap2, phaserDown1, laser1, powerUp1, highDown |
| rpg-audio | https://kenney.nl/media/pages/assets/rpg-audio/8e99002d76-1677590336/kenney_rpg-audio.zip | metalClick, metalLatch, metalPot1, creak1, knifeSlice, doorClose_1 |
| interface-sounds | https://kenney.nl/media/pages/assets/interface-sounds/fa43c1dd4d-1677589452/kenney_interface-sounds.zip | click_001, switch_001, toggle_001, confirmation_001, select_001, glitch_001 |
| ui-audio | https://kenney.nl/media/pages/assets/ui-audio/490d233f68-1677590494/kenney_ui-audio.zip | click1, switch1, rollover1, switch2 |

Vendored layout: `art_sources/audio/third_party/kenney/<pack>/wav/<name>.wav` (48 kHz mono 16-bit
PCM) and `art_sources/audio/third_party/kenney/<pack>/License.txt`.

Conversion from each pack's `Audio/<name>.ogg`:

```bash
ffmpeg -y -hide_banner -loglevel error -i <pack>/Audio/<name>.ogg \
  -ar 48000 -ac 1 -c:a pcm_s16le art_sources/audio/third_party/kenney/<pack>/wav/<name>.wav
```

## Baked melodic note stems (GeneralUser GS)

- Soundfont: GeneralUser GS v2.0 by S. Christian Collins (`/opt/data/tools/sf2/GeneralUser-GS.sf2`),
  GeneralUser GS License v2.0: free for personal and commercial music creation and software
  projects (embedded license text in the SF2).
- Offline renderer: `tools/audio/render_soundfont_stems.py` using tinysoundfont from
  `/opt/data/venvs/audio` (24 kHz mono 16-bit WAV, peak-normalized; the builder linearly resamples
  to 48 kHz with numpy).
- Baked files: `art_sources/audio/soundfont/{bass,pad,arp,lead,brass}/<midi>.wav`
  (presets Synth Bass 1, Warm Pad, Crystal, Saw Lead, Synth Brass 1). The CI generator only needs
  stdlib `wave` + numpy.
- Regenerate stems: `/opt/data/venvs/audio/bin/python tools/audio/render_soundfont_stems.py`.

## Original project synthesis

All other sound layers (noise beds, sub bodies, industrial percussion, UI tones, risers, reverb
IRs, ambience composition and mastering) are original Deadline: Zero DSP code in
`tools/audio/generate_deadline_zero_audio.py`, deterministic seed `20261220`.

## Manifest provenance

`godot/assets/asset_manifest.json` records the Kenney CC0 packs as source entry `kenney_cc0_audio`:

```json
{
  "id": "kenney_cc0_audio",
  "provider": "kenney",
  "page": "https://kenney.nl/assets/audio",
  "license": "CC0-1.0",
  "tier": "B",
  "kind": "source_audio",
  "roles": ["sfx", "ui", "impacts"],
  "source_root": "art_sources/audio/third_party/kenney",
  "usage": "selected CC0 one-shots converted to 48 kHz mono 16-bit WAV and layered by tools/audio/generate_deadline_zero_audio.py",
  "packs": ["impact-sounds", "sci-fi-sounds", "digital-audio", "rpg-audio", "interface-sounds", "ui-audio"]
}
```

The baked GeneralUser GS note stems (`art_sources/audio/soundfont`) are render intermediates under
GeneralUser GS License v2.0, not raw redistributed assets; the manifest records them under
`reviewed_render_exceptions` because its shipped-source allowlist accepts only CC0-1.0 and
Project-Owned entries. The resulting generated WAVs are project-owned arrangements and DSP.
