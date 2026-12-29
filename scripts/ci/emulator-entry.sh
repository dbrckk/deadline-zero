#!/usr/bin/env bash
set -euo pipefail
if [ "${DZ_MODE:-smoke}" = "gate" ]; then
  exec bash scripts/ci/emulator-gate.sh
fi
exec bash scripts/ci/emulator-smoke.sh
