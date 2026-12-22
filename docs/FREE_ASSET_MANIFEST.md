# Free asset manifest — Deadline: Zero

All shipped/derived assets must be CC0 or project-owned; external archives stay
outside the repository under `/opt/data/cache/free_assets/` and are never
committed.

| Asset | Source URL | License | Local archive SHA256 | Installed to | Status |
| --- | --- | --- | --- | --- | --- |
| MakeHuman system assets | `https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html` → `https://files.makehumancommunity.org/asset_packs/makehuman_system_assets/makehuman_system_assets_cc0.zip` | CC0 1.0 | `b542127a8e25547c7c29c19f2d1d2adb9a664c80396ecd694095dbc8028a0107` (verified locally on 2026-12-22) | `/opt/data/.config/blender/4.5/extensions/.user/user_default/mpfb/data` | **Downloaded & installed** (skins, eyes, teeth, eyebrows, eyelashes, hair) |
| Quaternius Universal Animation Library 2 (Standard, free CC0 subset) | `https://quaternius.itch.io/universal-animation-library-2` | CC0 1.0 | — | `/opt/data/tools/ual2/` | **Blocked**: anonymous curl returns HTTP 403; download from official itch page in a browser, then drop archive in `/opt/data/cache/free_assets/` and run `tools/art/install_mpfb_assets.sh`-style extraction. Procedural native clips remain active as fallback. |
| CMU Motion Capture Database | `https://mocap.cs.cmu.edu/faqs.php` | Free for all uses, including commercial products; do not resell the data alone | — | — | Fallback if UAL2 unavailable; ASF/AMC conversion required. |

## What was derived from MakeHuman system assets

- 4 hero skin albedos (`hero_skin_albedo_<hero>.png`, 2048 px) generated from
  CC0 MakeHuman diffuse maps (Rook/Vesper/Anvil/Wraith), combined with our
  generated pore normal/ORM maps.
- Eyes/teeth/eyebrows/hair assets are installed in MPFB2 data for future
  authored character passes; authored helmets/face plates currently cover the
  head in-game.

## Reproduce

```bash
mkdir -p /opt/data/cache/free_assets
curl -fL https://files.makehumancommunity.org/asset_packs/makehuman_system_assets/makehuman_system_assets_cc0.zip \
  -o /opt/data/cache/free_assets/makehuman_system_assets_cc0.zip
sha256sum /opt/data/cache/free_assets/makehuman_system_assets_cc0.zip
# Expected: b542127a8e25547c7c29c19f2d1d2adb9a664c80396ecd694095dbc8028a0107
bash tools/art/install_mpfb_assets.sh /opt/data/cache/free_assets/makehuman_system_assets_cc0.zip
python3 tools/textures/generate_character_textures.py
# Expected: CHARACTER_TEXTURES_OK files=13
```
