#!/usr/bin/env bash
set -euo pipefail
ARCHIVE="${1:?usage: install_mpfb_assets.sh <makehuman_system_assets_cc0.zip>}"
DEST="/opt/data/.config/blender/4.5/extensions/.user/user_default/mpfb/data"
mkdir -p "$DEST"
python3 -m zipfile -e "$ARCHIVE" "$DEST"
test -d "$DEST/skins" -o -d "$DEST/eyes" -o -d "$DEST/hair"
echo "MPFB_ASSETS_INSTALLED $DEST"
