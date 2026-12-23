#!/bin/sh
set -eu
cd "$(dirname "$0")/../.."
out="$(mktemp -d)"
trap 'rm -rf "$out"' EXIT
csc -nologo -define:PET_AD_LAB -r:System.Numerics.dll -out:"$out/PetRewards.exe" \
    Studies/AbyssPlay/Assets/Lineage.cs Studies/AbyssPlay/Assets/PetAnatomy.cs \
    Studies/PetLife/Assets/Model/*.cs Tools/Tests/PetRewards.cs
mono "$out/PetRewards.exe" "$out"
