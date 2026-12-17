#!/bin/bash
# ABYSS_IOS_TEAM=... [ABYSS_IOS_DEVICE=...] bash Tools/build-abyss-iphone.sh [--native-only]
# With no device this builds only. Installation never launches the app.
set -euo pipefail
cd "$(dirname "$0")/.."
export DEVELOPER_DIR="${DEVELOPER_DIR:-/Applications/Xcode.app/Contents/Developer}"
: "${ABYSS_IOS_TEAM:?Set the Apple Development team ID for local signing}"
project="$PWD/Builds/COghePetLife/AbyssEvolution-iOS/Unity-iPhone.xcodeproj"
build="$PWD/Artifacts/AbyssPlayUnityiOS"
identifier=house.suri.coghe.abyss.evolution
case "$*" in
  --native-only) test -d "$project";;
  "") python3 Tools/build-abyss-play.py --evolution --ios;;
  *) echo 'Usage: bash Tools/build-abyss-iphone.sh [--native-only]' >&2; exit 2;;
esac
grep -Fq -e "PRODUCT_BUNDLE_IDENTIFIER = $identifier;" -e "PRODUCT_BUNDLE_IDENTIFIER = \"$identifier\";" "$project/project.pbxproj" ||
  { echo 'Unexpected project. Verify the iOS study bundle ID.' >&2; exit 1; }
if ! xcodebuild -project "$project" -scheme Unity-iPhone -configuration Release \
    -sdk iphoneos -destination 'generic/platform=iOS' -derivedDataPath "$build/DerivedData" \
    -allowProvisioningUpdates DEVELOPMENT_TEAM="$ABYSS_IOS_TEAM" CODE_SIGN_STYLE=Automatic \
    PROVISIONING_PROFILE_SPECIFIER= build >"$build/xcode.log" 2>&1; then
  grep -E 'error:|\*\* BUILD FAILED' "$build/xcode.log" |tail -8 >&2
  exit 1
fi
apps=("$build"/DerivedData/Build/Products/Release-iphoneos/*.app)
[[ ${#apps[@]} -eq 1 ]]
app=${apps[0]}
[[ "$(plutil -extract CFBundleIdentifier raw "$app/Info.plist")" == "$identifier" ]]
codesign --verify --deep --strict "$app"
echo "ABYSS_IOS_OK $app"
if [[ -n "${ABYSS_IOS_DEVICE:-}" ]]; then
  xcrun devicectl device install app --device "$ABYSS_IOS_DEVICE" "$app"
fi
