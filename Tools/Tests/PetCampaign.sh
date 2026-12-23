#!/bin/sh
set -eu
cd "$(dirname "$0")/../.."
out="$(mktemp -d)"
trap 'rm -rf "$out"' EXIT
csc -define:PET_CAMPAIGN_LAB -nologo -r:System.Numerics.dll -out:"$out/PetCampaign.exe" \
    Studies/AbyssPlay/Assets/Lineage.cs Studies/AbyssPlay/Assets/PetAnatomy.cs \
    Studies/PetLife/Assets/Model/*.cs Tools/Tests/PetArchiveFixture.cs Tools/Tests/PetCampaign.cs
mono "$out/PetCampaign.exe" "$out"
