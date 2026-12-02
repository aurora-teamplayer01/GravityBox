# Direct-control product integration — 2 December 2026

Requested by Mrk in [Venom](buzz://message?channel=1c3a4604-73ef-4fe7-b2fd-ac9f87e89f30&id=ae07f470a25f65b8ffe94fe3c321c6cc4caebefe68f4a9dc4c01620a78e4ba55).

## Runtime contract

- Product definitions use `COgheSlimeControl.CampaignProgressKey` (`coghe.slime.campaign`). Trial and Compare keys retain their existing testing behavior.
- The level builder supplies `Resources/COgheUI/SlimeCatalog.asset`, with stable definition references in exactly the same order as `SceneSequence`. The runtime does not substitute the old Spatial catalog if it is missing.
- Boss completion opens Home as before. An existing Spatial Home unlock carries forward. Old completed levels do not count as completed Slime levels. Home/style milestones consult the new catalog and retain previously earned Spatial milestones.
- Home, feeding, snacks, energy, furniture, toys and camera orbit reuse existing code. The direct controller does not run its launch physics, bounds checks or pointer handling in Home. Entering Home restarts the room, through the existing confirmation dialog; this does not add checkpoint/resume semantics.
- The new campaign has no Ability button, card selection, Agility speed scaling, Intelligence automation or Ability particles. Existing stored cards remain untouched. Built expression animations are available without Emotion cards, subject to their existing context/clearance/cooldown rules. Pulling interrupts idle acts immediately. Home care still uses the existing hunger rules; no new power multiplier is introduced.
- Successful launch, landing, bounce and refused launch read actual controller counters and use existing creature clips. Home and mechanism audio reuse the original audio system. Effects/music settings continue to apply.
- Product pause/help, level picker, victory and progression are connected. Help describes pull/release; the trial HUD is hidden while retained product UI is active. The offscreen-exit arrow remains available.

## Verification and limits

Unity 6000.3.19f1, macOS Editor. `COgheSlimeProductTests` uses a temporary catalog only when the builder has not created one, changes the S1 key in memory and restores it in teardown. It checks:

1. Home/feed/orbit/return with legacy Agility and Intelligence at level 10; no Ability UI or automatic controller.
2. Pause cancels a queued launch before its physics step.
3. Direct input interrupts an idle act and audio binds to the new campaign.
4. A real S1 launch through pointer input wins with all 32 particles escaped, plays the creature cue, records one stable completion and cannot duplicate its win reward.

Initial integration: 4/4 passed (`Artifacts/SlimeHome/integration4.xml`, 02:23:45–02:23:50 UTC). This preceded the final catalog-milestone correction; the full-suite run must verify the final commit. First fresh imports were terminated with exit 137 before tests; reusing asset import cache from the base checkout allowed tests to run. Firebase SDK was copied from that checkout (ignored dependency, not a source change).

The 12 new level definitions/scenes, final 20-level catalog and Android build belong to the level/build integration work. No APK or device playtest is certified by these runtime tests. The full PlayMode suite and final combined player still need their own result evidence.
