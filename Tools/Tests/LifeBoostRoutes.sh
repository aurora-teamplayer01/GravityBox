#!/bin/sh
# No Unity editor, display or save directory required. Uses the version of
# UnityEngine.CoreModule shipped with this project's Unity installation.
set -eu
cd "$(dirname "$0")/../.."
out="$(mktemp -d)"
trap 'rm -rf "$out"' EXIT
version=$(awk '/^m_EditorVersion:/ {print $2;exit}' ProjectSettings/ProjectVersion.txt)
lib="${UNITY_MANAGED:-/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/Resources/Scripting/Managed/UnityEngine}"
net="${MONO_FACADES:-/Library/Frameworks/Mono.framework/Versions/Current/lib/mono/4.7.2-api/Facades}"
src=Studies/PetLife/Assets
csc -nologo -r:"$net/netstandard.dll" -r:"$lib/UnityEngine.CoreModule.dll" \
    -out:"$out/LifeBoostRoutes.exe" "$src/LifeBoostMap.cs" "$src/GlassWildlife.cs" Tools/Tests/LifeBoostRoutes.cs
# Give explicit, completed flight logs if also testing pickup placement.
# Older builds wrote 10-room traces under the same default filenames.
MONO_PATH="$lib" mono "$out/LifeBoostRoutes.exe" "$@"
