#!/bin/sh
set -eu
cd "$(dirname "$0")/../.."
out="$(mktemp -d)"
trap 'rm -rf "$out"' EXIT
csc -nologo -r:System.Numerics.dll -out:"$out/PetLife.exe" Studies/AbyssPlay/Assets/Lineage.cs Studies/AbyssPlay/Assets/PetAnatomy.cs \
    Studies/PetLife/Assets/Model/*.cs Tools/Tests/PetArchiveFixture.cs Tools/Tests/PetLife.cs
mono "$out/PetLife.exe"
