#!/bin/bash
# Each session creates a temporary atlas with no persistent storage.
set -eu
cd "$(dirname "$0")/../../.."
player="$PWD/Builds/COgheLiquidFoot/COghe.app/Contents/MacOS/COghe"
test -x "$player" || { echo "Run python3 Studies/PetLife/LiquidFoot/build.py first"; exit 1; }
root="$PWD/Artifacts/LiquidFoot/${1:-proof}"
mkdir -p "$root/evolution-atlas"
export PET_QA="$root/evolution-atlas"
export WET_ACTION="${2:-proof}" WET_INDEX="${3:-7}" WET_VARIANTS="${4:-012}"
export WET_STAGE="${5:-10}" WET_ANGLE="${6:-0}"
w="${7:-580}"
"$player" -screen-fullscreen 0 -screen-width "$w" -screen-height "$((2*w))" -logFile "$root/test.log" >"$root/test.out" 2>&1 || { tail -24 "$root/test.log"; exit 1; }
if grep -E 'PET_(SLIME_)?FAIL|Exception:|Shader error|is missing!|NullReference|Assertion failed' "$root/test.log"; then exit 1; fi
grep WET_PASS "$root/test.log"
