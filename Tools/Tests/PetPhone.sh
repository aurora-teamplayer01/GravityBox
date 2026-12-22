#!/bin/bash
# The isolated iOS test player only. Device argument and an explicit bundle ID
# prevent issuing a launch to the store app. Normal launch never starts a test.
set -euo pipefail
device=${1:?Usage: PetPhone.sh DEVICE full|apex|atlas|mobile|mini [folder]}
mode=${2:?Choose full, apex, atlas, mobile or mini}
out=${3:-Artifacts/PetLifePhoneRun}
app=${PET_PHONE_APP:-house.suri.coghe.petlife}
export DEVELOPER_DIR="${DEVELOPER_DIR:-/Applications/Xcode.app/Contents/Developer}"
case "$app" in house.suri.coghe.petlife|com.gravityboxlab.venom.slimetrial) ;; *) exit 2;;esac
trace=PetLifeTiming.csv
case "$mode" in
  mini) waitsec=196; trace=PetMiniTiming.csv;;
  mobile) waitsec=54;;
  full) waitsec=145;;
  apex) waitsec=82;;
  atlas) waitsec=272; trace=PetAtlasTiming.csv;;
  *) exit 2;;
esac
mkdir -p "$out"
dir=$(mktemp -d)
trap 'rm -rf "$dir"' EXIT
stamp=$(date +%Y%m%d-%H%M%S)
fetch(){
    rm -f "$dir/in.csv"
    xcrun devicectl device copy from --device "$device" --domain-type appDataContainer \
      --domain-identifier "$app" --source "Documents/$trace" \
      --destination "$dir/in.csv" --timeout 12 >"$dir/copy" 2>&1
}
DEVICECTL_CHILD_PET_PHONE_TEST="$mode" xcrun devicectl device process launch --device "$device" \
    --terminate-existing "$app" "petPhone=$mode"
sleep 6
if ! fetch || ! grep -q '^# running' "$dir/in.csv"; then
    tail -3 "$dir/copy"; head -1 "$dir/in.csv" || true; echo 'Trace has not started'; exit 3
fi
echo "Recording $mode $stamp"
sleep "$((waitsec-6))"
for n in {1..20}; do
    if fetch && grep -q "^# mode=$mode " "$dir/in.csv"; then
        dest="$out/$mode-$stamp.csv"
        cp "$dir/in.csv" "$dest"
        echo "$dest"; head -1 "$dest"; tail -1 "$dest"
        grep -qx '# complete' "$dest" || exit 4
        if [[ $mode == atlas ]]; then
            python3 -B "$(dirname "$0")/PetAtlasPhoneReport.py" "$dest" "${dest%.csv}"
        elif [[ $mode == mini ]]; then
            python3 -B "$(dirname "$0")/PetMiniPhoneReport.py" "$dest" "${dest%.csv}-stages.csv"
        fi
        exit 0
    fi
    sleep 4
done
echo "No completed capture. Check iOS lock status and the test process." >&2
exit 1
