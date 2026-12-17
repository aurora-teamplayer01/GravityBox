#!/bin/bash
# Exercise the actual macOS build, with no access to the owner's save slots.
set -eu
cd "$(dirname "$0")/../.."
app="$PWD/Builds/COghePetLife/COghe.app/Contents/MacOS/COghe"
if ! test -x "$app"; then echo "Build first with python3 Tools/build-pet-life.py" >&2; exit 1; fi
out="$PWD/Artifacts/PetLifeRuns"
mkdir -p "$out"
run(){
  local test="$1" width="$2" height="$3" proof="$4"
  local dest="$out/$test"
  mkdir -p "$dest"
  PET_QA="$dest" "$app" -screen-fullscreen 0 -screen-width "$width" -screen-height "$height" -logFile "$dest.log" >"$dest.out" 2>&1 || {
    tail -40 "$dest.log"; return 1;
  }
  if grep -E 'PET_(SLIME_)?FAIL|Exception:|Shader error|is missing!|NullReference|Assertion failed' "$dest.log"; then return 1; fi
  grep "$proof" "$dest.log" || return 1
}
case "${1:-all}" in
  rhythm) run rhythm 430 932 PET_RHYTHM_PASS; run tablet-rhythm 768 1024 PET_RHYTHM_PASS ;;
  memories) run memories 480 1040 PET_MEMORIES_PASS; run tablet-memories 768 1024 PET_MEMORIES_PASS ;;
  toys) run toy-checks 430 932 PET_TOY_PASS ;;
  orbit) run orbit-checks 430 932 PET_ORBIT_PASS; run tablet-orbit-checks 768 1024 PET_ORBIT_PASS ;;
  roam) run roam-checks 430 932 PET_ROAM_PASS ;;
  wash) run wash-checks 430 932 PET_WASH_PASS; run slow-wash-checks 768 1024 PET_WASH_PASS ;;
  relay-film)
    run relay-reel-slime 540 1080 PET_SLIME_PASS
    python3 Tools/Tests/PetMotion.py relay-reel-slime ;;
  circuit-film)
    run circuit-reel 540 1080 PET_ACT_PASS
    python3 Tools/Tests/PetMotion.py circuit-reel ;;
  care-film)
    run care-reel 540 1080 PET_WASH_PASS
    python3 Tools/Tests/PetMotion.py care-reel ;;
  intro) run glass-story 430 860 PET_CONTACT_PASS ;;
  intro-tablet) run glass-story-skip 768 1024 PET_CONTACT_PASS ;;
  cinema)
    run glass-story-cuts 430 932 PET_CUT_PASS
    run glass-story-tablet-cuts 768 1024 PET_CUT_PASS
    run glass-story-lab 430 860 PET_CUT_PASS
    run glass-story-release 430 860 PET_CUT_PASS
    run glass-story-reduced 430 860 PET_CUT_PASS ;;
  intro-film)
    run glass-story-reel 540 1080 PET_CONTACT_PASS
    python3 Tools/Tests/PetMotion.py glass-story-reel ;;
  all) run story 430 860 PET_STORY_PASS; run lessons 430 860 PET_LESSONS_PASS; run slime 430 860 PET_SLIME_PASS; run adult-slime 520 844 PET_SLIME_PASS ;;
  ranks)
    run miss-gallery-slime 430 860 PET_GLASS_PASS
    run training-tour 430 860 PET_TOUR_PASS
    run master-lessons 430 860 PET_LESSONS_PASS
    run adult-lessons 520 844 PET_LESSONS_PASS
    run master-route-slime 430 860 PET_SLIME_PASS
    run mix-route-slime 520 844 PET_SLIME_PASS
    sh Tools/Tests/PetStarRoutes.sh ;;
  motion) run motionchecks 460 880 PET_MOTION_PASS; run after-acting 460 880 PET_ACT_PASS ;;
  growth) run growth-reel 540 1080 PET_ACT_PASS; python3 Tools/Tests/PetMotion.py growth-reel ;;
  glass)
    run gallery-slime 430 860 PET_GLASS_PASS
    run mature-gallery-slime 540 1080 PET_GLASS_PASS
    run wide-gallery-slime 720 1280 PET_GLASS_PASS
    run tall-gallery-slime 720 1612 PET_GLASS_PASS
    run tablet-gallery-slime 768 1024 PET_GLASS_PASS ;;
  first-steps)
    run first-steps-reel 540 1080 PET_OPENING_PASS
    python3 Tools/Tests/PetMotion.py first-steps-reel ;;
  training-film)
    run rank-film-gallery-slime 540 1080 PET_GLASS_PASS
    run training-reel 540 1080 PET_ACT_PASS
    python3 Tools/Tests/PetMotion.py training ;;
  expressions)
    run film-gallery-slime 540 1080 PET_GLASS_PASS
    run mature-film-gallery-slime 540 1080 PET_GLASS_PASS
    run response-reel 540 1080 PET_ACT_PASS
    if ! test -f "$out/motion-reel/take-00660.png"; then run motion-reel 540 1080 PET_ACT_PASS; fi
    python3 Tools/Tests/PetMotion.py expressions ;;
  evolution|evolution-film)
    report=Docs/Verification/COghePetLife/EvolutionAtlas
    mkdir -p "$report"
    if test "$1" = evolution-film; then
      run evolution-turntable 540 1080 "PET_TURNTABLE_PASS 1560"
      ffmpeg -loglevel error -y -framerate 30 -start_number 0 \
        -i "$out/evolution-turntable/frame-%04d.png" -frames:v 1560 -an \
        -c:v libx264 -preset veryfast -crf 17 -pix_fmt yuv420p -movflags +faststart "$report/evolution.mp4"
    fi
    run evolution-atlas 540 1080 "PET_ATLAS_PASS 150"
    python3 Tools/Tests/PetSilhouettes.py "$out/evolution-atlas" >"$out/evolution-silhouettes.json"
    cp "$out/evolution-silhouettes.json" "$report/silhouettes.json"
    python3 Tools/Tests/PetEvolutionAtlas.py "$out/evolution-atlas" "$report" ;;
  forms) run portraits-forms 432 864 PET_FORMS_PASS ;;
  reel) run motion-reel 540 1080 PET_ACT_PASS; python3 Tools/Tests/PetMotion.py ;;
  story) run story 430 860 PET_STORY_PASS ;;
  lessons) run lessons 430 860 PET_LESSONS_PASS ;;
  slime) run slime 430 860 PET_SLIME_PASS ;;
  adult-slime) run adult-slime 520 844 PET_SLIME_PASS ;;
  *) echo "Expected rhythm, memories, evolution, evolution-film, orbit, relay-film, circuit-film, toys, roam, wash, care-film, cinema, intro, intro-tablet, intro-film, all, story, lessons, slime, adult-slime, ranks, first-steps, training-film, motion, glass, expressions, forms, growth or reel" >&2; exit 2 ;;
esac
