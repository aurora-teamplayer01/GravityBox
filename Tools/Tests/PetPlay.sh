#!/bin/sh
set -eu
cd "$(dirname "$0")/../.."
out="$(mktemp -d)"
trap 'rm -rf "$out"' EXIT
csc -nologo -define:PET_PLAY -out:"$out/PetPlay.exe" \
    Studies/PetLife/Assets/Model/PetMetrics.cs Studies/PetLife/Assets/Model/PetAdPolicy.cs Tools/Tests/PetPlay.cs
mono "$out/PetPlay.exe" "$out"
javac -d "$out" Studies/PetLife/Play/Android/AdPrivacy.java Tools/Tests/PetAdPrivacy.java
java -cp "$out" house.suri.pet.PetAdPrivacy
