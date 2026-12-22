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
# Keep boundary and distance tests identical to those in the live input adapter.
{
    echo 'using static UnityEngine.Mathf; namespace AlienPet.Abyss {'
    sed -n '/^    internal struct PetTouch$/,/^    }$/p' "$src/PetUI.cs"
    echo '}'
} > "$out/Touch.cs"
csc -nologo -r:"$net/netstandard.dll" -r:"$lib/UnityEngine.CoreModule.dll" -r:System.Numerics.dll \
    -out:"$out/PetGestures.exe" Studies/AbyssPlay/Assets/Lineage.cs "$src"/Model/*.cs \
    "$src"/Training/*.cs "$src/LifeToys.cs" "$src/OrbitVolley.cs" "$out/Touch.cs" Tools/Tests/PetGestures.cs
MONO_PATH="$lib" mono "$out/PetGestures.exe"
