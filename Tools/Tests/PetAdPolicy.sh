#!/bin/sh
set -eu
cd "$(dirname "$0")/../.."
out="$(mktemp -d)"
trap 'rm -rf "$out"' EXIT
csc -nologo -out:"$out/PetAdPolicy.exe" Studies/PetLife/Assets/Model/PetAdPolicy.cs Tools/Tests/PetAdPolicy.cs
mono "$out/PetAdPolicy.exe" "$out"
