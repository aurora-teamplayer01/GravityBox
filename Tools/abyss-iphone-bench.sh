#!/bin/bash
# Run only the stand-alone, already installed Abyss Evolution test player.
# The game writes snapshots to Documents; no Apple ID or developer key is used.
set -eu
device=${1:?Usage: abyss-iphone-bench.sh DEVICE [before|auto|mobile|eco|soak] [output-folder]}
mode=${2:-auto}
out=${3:-Artifacts/AbyssCrownRuns}
app=house.suri.coghe.abyss.evolution
# Only when the user has opted into replacing the old prototype to fit
# a free local device slot. This flag never installs, removes or signs apps.
if [[ "${ABYSS_SLIME_SLOT:-0}" == 1 ]]; then app=com.gravityboxlab.venom.slimetrial; fi
export DEVELOPER_DIR=${DEVELOPER_DIR:-/Applications/Xcode.app/Contents/Developer}
mkdir -p "$out"
case "$mode" in
  before|auto|mobile|eco) limit=165 ;;
  soak) limit=1600 ;;
  *) echo "Unknown measurement '$mode'"; exit 2 ;;
esac
tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT
log="$out/iphone-$mode.log"
DEVICECTL_CHILD_ABYSS_BENCH="$mode" xcrun devicectl device process launch --device "$device" \
    --terminate-existing "$app" "abyssBench=$mode"
sleep 9
while (( SECONDS < limit )); do
    rm -f "$tmp/measure"
    if xcrun devicectl device copy from --device "$device" --domain-type appDataContainer \
        --domain-identifier "$app" --source Documents/AbyssTiming.log \
        --destination "$tmp/measure" --timeout 12 >"$tmp/copy" 2>&1; then
        if grep -q "^ABYSS_TIMING run=$mode " "$tmp/measure"; then
            cp "$tmp/measure" "$log"
            tail -1 "$log"
            if grep -q '^ABYSS_TIMING_DONE' "$log"; then
                for step in 0 1 2 3 4 5; do
                    grep -q "^ABYSS_MEASURE run=$mode step=$step .* n=300 " "$log" || exit 3
                done
                echo "$log"
                exit 0
            fi
        fi
    else tail -2 "$tmp/copy"
    fi
    sleep 9
done
echo "No complete $mode sample. Inspect the device lock state, the study and its log." >&2
exit 1
