#!/bin/sh
# Exercise the shipping model on throwaway profiles, including interrupted writes.
set -eu
cd "$(dirname "$0")/../.."
out="$(mktemp -d)"
trap 'rm -rf "$out"' EXIT
csc -nologo -r:System.Numerics.dll -out:"$out/PetGlassIntro.exe" \
    Studies/AbyssPlay/Assets/Lineage.cs Studies/AbyssPlay/Assets/PetAnatomy.cs \
    Studies/PetLife/Assets/Model/*.cs Tools/Tests/PetGlassIntro.cs
mono "$out/PetGlassIntro.exe" "$out"
