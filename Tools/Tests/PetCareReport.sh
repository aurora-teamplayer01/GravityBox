#!/bin/bash
# macOS. Run after the care-forms and care-welcome checks in PetPlayer.sh.
set -eu
cd "$(dirname "$0")/../.."
report=Docs/Verification/COghePetLife/CareEvolution
source=Artifacts/PetLifeRuns/care-welcome-reel
art=Artifacts/PetCareImprint
for index in 0 1 2 3 4; do
  grep -Fq "ACT_START hello-$index $((60*index)) E9" "$source.log"
done
grep -q PET_GREETING_PASS "$source.log"
grep -q PET_IMPRINT_PASS Artifacts/PetLifeRuns/care-forms.log
swift Tools/Tests/PetCareSheet.swift
# Synchronise the five 2-second clips. Play once at full speed and
# once at half speed without synthesising or interpolating any poses.
inputs=(-loop 1 -framerate 30 -i "$art/home.png")
filters=''
base=0:v
for i in 1 2 3 4 5; do
  inputs+=(-framerate 30 -start_number $((60*(i-1))) -t 2 -i "$source/take-%05d.png")
  x=$((58+(i%3)*508))
  y=$((202+(i/3)*566))
  filters+="[$i:v]crop=468:436:36:272,setpts=PTS-STARTPTS[t$i];[$base][t$i]overlay=$x:$y:shortest=1[row$i];"
  base=row$i
done
ffmpeg -v error -y "${inputs[@]}" -filter_complex "${filters}[$base]trim=end_frame=60,split=2[a][b];[b]setpts=2*PTS, fps=30,tpad=stop_mode=clone:stop=1[slow];[a][slow]concat=n=2:v=1:a=0[out]" \
    -map '[out]' -an -c:v libx264 -pix_fmt yuv420p -crf 16 -preset fast -movflags +faststart "$report/home.mp4"
ffprobe -v error -select_streams v -show_entries stream=width,height,nb_frames,duration "$report/home.mp4"
