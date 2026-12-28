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
  ad-lab)
    # Entry verifies a cold save and a disk reload. Repeated runs need a new sandbox.
    out=$(mktemp -d "$out/ad-lab.XXXXXX")
    echo "Demo captures: $out"
    run entry-ads 430 932 PET_AD_ENTRY_PASS
    run journey-ads 430 932 PET_AD_PASS
    run compact-journey-ads 375 667 PET_AD_PASS
    run tablet-journey-ads 768 1024 PET_AD_PASS
    run placements-ads 430 932 PET_PLACEMENTS_PASS
    PET_THROW="120,.9 170,.53 -90,.22 0,.12" run bare-revive-ads 430 932 PET_REVIVE_PASS
    PET_THROW="100,.88 -26,.93 -8,.06 97,.95 283,.45 0,.39" run beacon-air-revive-ads 430 932 PET_REVIVE_PASS
    PET_THROW="175,.47 101,.93 193,.95 180,.4 110,1 65,.83 69,.19 7,.52 342,.012 289,.39" run beacon-fish-revive-ads 430 932 PET_REVIVE_PASS
    run early-booster-ads 430 932 PET_BOOST_AD_PASS
    run spring-booster-ads 430 932 PET_BOOST_AD_PASS
    run reserve-booster-ads 430 932 PET_BOOST_AD_PASS
    run cargo-booster-ads 430 932 PET_BOOST_AD_PASS
    run reactor-booster-ads 430 932 PET_BOOST_AD_PASS
    # The optional pads are deliberately off the normal free-room solve.
    PET_THROW="191,.01 95,.95 178,.44" run booster-ads 430 932 PET_BOOST_AD_PASS
    PET_THROW="75,.18" run aim-booster-ads 430 932 PET_BOOST_AD_PASS
    PET_THROW="75,.18 0,.25" run oxygen-booster-ads 430 932 PET_BOOST_AD_PASS
    run studio-ads 430 932 PET_STUDIO_PASS
    ;;
  continuity) run continuity 430 932 PET_CONTINUITY_PASS; run tablet-continuity 768 1024 PET_CONTINUITY_PASS ;;
  ink)
    run ink-checks 430 932 PET_INK_PASS
    run tablet-ink-checks 768 1024 PET_INK_PASS
    run sample-ink-checks 430 932 PET_SAMPLE_INK_PASS
    run gaze-checks 430 932 PET_GAZE_PASS ;;
  ui) run lab-ui 430 932 PET_UI_PASS; run tablet-lab-ui 768 1024 PET_UI_PASS ;;
  days) run pet-days 430 932 PET_DAYS_PASS; run tablet-pet-days 768 1024 PET_DAYS_PASS ;;
  care-forms) run care-forms 720 1440 PET_IMPRINT_PASS ;;
  care-welcome) run care-welcome-reel 540 1080 PET_GREETING_PASS ;;
  mini-sampler) run mini-sampler 430 932 PET_LAB_PASS ;;
  mini-reel) run mini-reel 430 932 PET_LAB_PASS ;;
  mini-games) run mini-games 430 932 PET_MINI_PASS; run tablet-mini-games 768 1024 PET_MINI_PASS ;;
  agility) run agility-games 430 932 PET_AGILITY_PASS ;;
  agility-tablet) run tablet-agility-games 768 1024 PET_AGILITY_PASS ;;
  campaign-controls)
    for n in {8..40}; do
      export PET_ROOM="$n"
      run "C$n-fast-controls-slime" 430 932 PET_CONTROLS_PASS
      run "C$n-slow-controls-slime" 768 1024 PET_CONTROLS_PASS
    done ;;
  foundry|storm|magnets|flux|tempo)
    # The later chapters use free routing and persist independent seals.
    # Keep the aliases for existing callers of the older catalog.
    start=21
    if [[ $1 == flux || $1 == magnets ]]; then start=31; fi
    if [[ $1 == tempo ]]; then start=41; fi
    run free-motion 430 932 PET_FREE_MOTION_PASS
    grep -q PET_FIELD_MOTION_PASS "$out/free-motion.log"
    if [[ $start -ge 31 ]]; then grep -q PET_FLUX_MOTION_PASS "$out/free-motion.log"; fi
    if [[ $start == 41 ]]; then grep -q PET_TEMPO_MOTION_PASS "$out/free-motion.log"; fi
    for ((n=start;n<start+10;n++)); do
      export PET_ROOM="$n"
      for mode in fast bare-slow; do
        if [[ $mode == fast ]]; then width=430; height=932; else width=768; height=1024; fi
        caseName="C$n-$mode-controls-slime"
        run "$caseName" "$width" "$height" PET_CONTROLS_PASS
        grep -q "PET_SEALS_PASS C$n mask=7 escaped=32" "$out/$caseName.log"
      done
      if [[ $n == 37 ]]; then
        # Clip the lip on purpose, then bounce off the spring to contact
        # seal C from below. Neither a near miss nor a retry should light C.
        miss='79,1 91,1 91,1 188,1 145,1 144,1 14,.67 -75,1 207,.42 138,1 180,1 145,1,1.85,2.16 89,1 89,1'
        caseName=C37-recover-bare-controls-slime
        PET_THROW="$miss" run "$caseName" 430 932 "PET_CONTROLS_PASS C37 .*pads=3 retry=free"
        grep -q '^FREE_AT n=7 .*mask=3 bank=0 ' "$out/$caseName.log"
        grep -q '^FREE_AT n=8 .*mask=7 bank=1 ' "$out/$caseName.log"
        grep -q 'PET_SEALS_PASS C37 mask=7 escaped=32' "$out/$caseName.log"
      fi
      run "C$n-wander-slime" 430 932 PET_WANDER_PASS
      if [[ $start -ge 31 ]]; then
        # Stand on Power long enough for the optional video offer. In C39
        # the spawn ledge offers Oxygen, so bank off the spring to reach Power.
        # C47 has a vertical jet over the pad. Skim below it along the deck.
        case $n in
          32|35|37|42|45|49) flicks='135,.14' ;;
          39) flicks='85,.5 198,.68' ;;
          47) flicks='-30,.18' ;;
          *) flicks='45,.14' ;;
        esac
        offer=flux
        if [[ $start == 41 ]]; then offer=tempo; fi
        PET_THROW="$flicks" run "C$n-$offer-booster-ads" 430 932 "PET_BOOST_AD_PASS C$n Power"
      fi
    done
    if [[ $start == 41 ]]; then
      # The old ceiling now opens into the upper tank. Monitor time
      # from the first escaped particle at the new outlet on the left.
      for mode in bare-slow fast; do
        PET_ROOM=46 run "C46-quick-rim-$mode-controls-slime" 430 932 "PET_SEALS_PASS C46 mask=7 escaped=32"
      done
    fi
    for n in "$start" "$((start+7))" "$((start+8))"; do
      PET_ROOM="$n" run "C$n-resume-controls-slime" 430 932 PET_RESUME_PASS
    done
    n=$((start-1))
    PET_ROOM="$n" run "C$n-bare-slow-controls-slime" 430 932 PET_CONTROLS_PASS
    if [[ $start == 21 ]]; then
      PET_ROOM=31 run C31-bare-slow-controls-slime 430 932 PET_CONTROLS_PASS
    fi ;;
  tanks|free-glass)
    run free-motion 430 932 PET_FREE_MOTION_PASS
    for n in {11..20}; do
      export PET_ROOM="$n"
      run "C$n-gallery-controls-slime" 430 932 PET_CONTROLS_PASS
      run "C$n-bare-slow-controls-slime" 768 1024 PET_CONTROLS_PASS
      run "C$n-wander-slime" 430 932 PET_WANDER_PASS
    done
    # Prove two independent orders on the same underside switches.
    PET_ROOM=13 PET_THROW="76,1 68,.9 96,.94 180,.96 173,.49 -75,.15 54,.94 182,.94 100,.99 60,.97" \
      run C13-reverse-bare-slow-controls-slime 430 932 PET_CONTROLS_PASS
    grep -q 'mask=2 ' "$out/C13-reverse-bare-slow-controls-slime.log"
    grep -q 'mask=1 ' "$out/C13-bare-slow-controls-slime.log"
    PET_ROOM=14 PET_THROW="18,.15 35,1.5 192,.79 12,.15 0,1 0,.5 90,.76" \
      run C14-quick-bank-slow-controls-slime 430 932 PET_CONTROLS_PASS
    grep -Eq 'PET_SEALS_PASS C14 .*combo=[2-9]' "$out/C14-quick-bank-slow-controls-slime.log"
    # First collect Power, then break intact glass in one hit and finish.
    PET_ROOM=15 PET_THROW="18,.15 7,1.5 180,.51 95,.88 -17,.87 0,.99 36,.67 111,.96 210,.55 157,.85" \
      run C15-quick-power-slow-controls-slime 430 932 PET_CONTROLS_PASS
    grep -q 'FREE_AT n=1 .*cracks=0 ' "$out/C15-quick-power-slow-controls-slime.log"
    grep -q 'FREE_AT n=2 .*cracks=2 ' "$out/C15-quick-power-slow-controls-slime.log"
    # Bank through the narrow channel before taking the long route to all three seals.
    PET_ROOM=19 PET_THROW="35,.93 0,.54 100,1 75,1 -92,1 10,.99 32,1 42,1 90,1 94,1 137,.18 115,1" \
      run C19-quick-chain-slow-controls-slime 430 932 PET_CONTROLS_PASS
    grep -q 'FREE_AT n=1 .*bank=3 ' "$out/C19-quick-chain-slow-controls-slime.log"
    grep -q 'PET_SEALS_PASS C19 mask=7 escaped=32' "$out/C19-quick-chain-slow-controls-slime.log"
    PET_ROOM=16 run C16-water-controls-slime 430 932 PET_WATER_PASS
    PET_ROOM=20 run C20-resume-controls-slime 430 932 PET_RESUME_PASS ;;
  recovery)
    for snag in one two four wall top corner pillar; do
      run "$snag-recovery-slime" 430 932 PET_RECOVERY_PASS
    done ;;
  boosters)
    # Land on either side of the original strip, then miss it on
    # purpose by jumping in place and by flying clear of the pad.
    PET_ROOM=41 PET_THROW="80,.1" run C41-quick-edge-probe-slow-controls-slime 430 932 PET_BOOST_EDGE_PASS
    PET_ROOM=41 PET_THROW="45,.3" run C41-quick-edge-right-probe-slow-controls-slime 430 932 PET_BOOST_EDGE_PASS
    PET_ROOM=41 PET_THROW="90,.25" run C41-quick-edge-miss-probe-slow-controls-slime 430 932 PET_BOOST_EDGE_PASS
    PET_ROOM=41 PET_THROW="45,.35" run C41-quick-edge-miss-high-probe-slow-controls-slime 430 932 PET_BOOST_EDGE_PASS
    # Real gestures, independent fixture. The shield test re-enters the
    # same laser four times; the last hit must create the defeat modal.
    PET_ROOM=5 run C5-probe-fast-controls-slime 430 932 PET_BOOST_PASS
    # Test optional supplies by steering onto their actual support. The
    # free-room solve itself can bypass any or all of these pads.
    for n in 11 18; do
      PET_ROOM="$n" PET_THROW="75,.18" run "C$n-quick-probe-fast-controls-slime" 430 932 PET_BOOST_PASS
    done
    laser="191,.01 95,.95 178,.44"
    PET_ROOM=12 PET_THROW="$laser" run C12-quick-probe-bare-slow-controls-slime 768 1024 PET_BOOST_PASS
    PET_ROOM=12 PET_THROW="$laser" run C12-quick-plates-probe-fast-controls-slime 430 932 PET_PLATES_PASS
    for speed in fast bare-slow; do
      PET_ROOM=16 PET_THROW="75,.18 0,.25" run "C16-quick-probe-$speed-controls-slime" 430 932 PET_BOOST_PASS
    done
    PET_ROOM=17 PET_THROW="74,.16 183,.16 258,.48" run C17-quick-probe-slow-controls-slime 430 932 PET_BOOST_PASS
    beacon="0,.92 0,.96 27,.58 102,.85 108,.18 175,.2"
    PET_ROOM=11 PET_THROW="$beacon" run C11-quick-drop-recall-fast-controls-slime 430 932 PET_RECALL_PASS
    PET_ROOM=11 PET_THROW="$beacon" run C11-quick-reload-slow-controls-slime 430 932 PET_RELOAD_PASS
    # Reach beacons physically, leave them and fly back. Changing rooms
    # in the reload proof must retain seals independently of the beacon.
    for n in 24 25 26; do
      case "$n" in
        24) route="76,1 150,.91 230,.89" ;;
        25) route="10,.91,1.25 0,1 86,.99 212,.8 63,1 100,.92 6,.88 139,1 175,1 178,.63 25.5,1 164,.96" ;;
        26) route="105,.92 91,.84 9,1 10,1 88,1 88,1 180,.55 130,1" ;;
      esac
      PET_ROOM="$n" PET_THROW="$route" run "C$n-quick-reload-slow-controls-slime" 430 932 PET_RELOAD_PASS
      PET_ROOM="$n" PET_THROW="$route" run "C$n-quick-recall-slow-controls-slime" 430 932 PET_RECALL_PASS
    done ;;
  reef)
    PET_ROOM=5 run C5-bare-reef-slime 430 932 PET_REEF_PASS
    PET_ROOM=16 PET_THROW="75,.18 0,.25" run C16-bare-reef-slime 430 932 PET_REEF_PASS
    PET_ROOM=17 PET_THROW="74,.16 183,.16 263,.48" run C17-bare-reef-slime 430 932 PET_REEF_PASS ;;
  weight)
    PET_ROOM=5 run C5-weight-reef-slime 430 932 PET_WEIGHT_PASS
    for n in {1..20}; do
      PET_ROOM="$n" run "C$n-pill-reef-slime" 430 932 PET_PILL_PASS
    done ;;
  deck-film)
    PET_ROOM=15 run C15-deck-film-controls-slime 430 932 PET_CONTROLS_PASS ;;
  crates)
    for bay in cargo reactor; do
      for snag in single two four; do
        run "$bay-$snag-recovery-slime" 430 932 PET_RECOVERY_PASS
      done
    done
    for n in 9 10; do
      PET_ROOM="$n" run "C$n-ram-controls-slime" 430 932 PET_CONTROLS_PASS
      PET_ROOM="$n" run "C$n-ram-strong-slow-controls-slime" 768 1024 PET_CONTROLS_PASS
    done ;;
  wander)
    for n in {1..20}; do
      PET_ROOM="$n" run "C$n-wander-slime" 430 932 PET_WANDER_PASS
    done ;;
  campaign) run campaign-slime 430 932 PET_CAMPAIGN_PASS ;;
  arcade) run arcade 430 932 PET_ARCADE_PASS; run tablet-arcade 768 1024 PET_ARCADE_PASS ;;
  rhythm) run rhythm 430 932 PET_RHYTHM_PASS; run tablet-rhythm 768 1024 PET_RHYTHM_PASS ;;
  memories) run memories 480 1040 PET_MEMORIES_PASS; run tablet-memories 768 1024 PET_MEMORIES_PASS ;;
  toys) run toy-checks 430 932 PET_TOY_PASS ;;
  orbit)
    run orbit-checks 430 932 PET_ORBIT_PASS
    run tablet-orbit-checks 768 1024 PET_ORBIT_PASS
    run families-orbit-checks 430 932 PET_ORBIT_FAMILIES_PASS ;;
  roam) run roam-checks 430 932 PET_ROAM_PASS ;;
  wash)
    run wash-checks 430 932 PET_WASH_PASS
    run slow-wash-checks 768 1024 PET_WASH_PASS
    run basin-orbit-checks 430 932 PET_BASIN_PASS ;;
  relay-film)
    run relay-reel-slime 540 1080 PET_SLIME_PASS
    python3 Tools/Tests/PetMotion.py relay-reel-slime ;;
  creature-film)
    run creature-reel 540 1080 PET_BODY_PASS
    python3 Tools/Tests/PetMotion.py creature-reel ;;
  circuit-film)
    run circuit-reel 540 1080 PET_ACT_PASS
    python3 Tools/Tests/PetMotion.py circuit-reel ;;
  care-film)
    run care-reel 540 1080 PET_WASH_PASS
    python3 Tools/Tests/PetMotion.py care-reel ;;
  intro) run glass-story 430 860 PET_CONTACT_PASS ;;
  growth-xp)
    run growth-ads 430 860 PET_GROWTH_UI_PASS
    run tablet-growth-ads 768 1024 PET_GROWTH_UI_PASS ;;
  intro-legacy) run glass-story-legacy 430 860 PET_CONTACT_PASS ;;
  intro-tablet) run glass-story-skip 768 1024 PET_CONTACT_PASS ;;
  cinema)
    run glass-story-cuts 430 932 PET_CUT_PASS
    run glass-story-tablet-cuts 768 1024 PET_CUT_PASS
    run glass-story-lab 430 860 PET_CUT_PASS
    run glass-story-release 430 860 PET_CUT_PASS
    run glass-story-tube 430 860 PET_CUT_PASS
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
  *) echo "Expected continuity, ink, campaign, campaign-controls, tempo, flux, magnets, storm, foundry, boosters, tanks, reef, weight, deck-film, crates, wander, recovery, agility, agility-tablet, mini-games, mini-sampler, mini-reel, arcade, ui, days, creature-film, rhythm, memories, evolution, evolution-film, orbit, relay-film, circuit-film, toys, roam, wash, care-film, cinema, intro, intro-tablet, intro-film, all, story, lessons, slime, adult-slime, ranks, first-steps, training-film, motion, glass, expressions, forms, growth, growth-xp or reel" >&2; exit 2 ;;
esac
