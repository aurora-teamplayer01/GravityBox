"""Build the standalone Pet Life game on top of the pinned Slime gameplay."""
import argparse
import importlib.util
import os
from pathlib import Path
import subprocess
import shutil

root=Path(__file__).resolve().parents[1]
spec=importlib.util.spec_from_file_location('study',root/'Tools/build-abyss-play.py')
b=importlib.util.module_from_spec(spec)
spec.loader.exec_module(b)
args=argparse.ArgumentParser()
platform=args.add_mutually_exclusive_group()
platform.add_argument('--android',action='store_true')
platform.add_argument('--ios',action='store_true')
args.add_argument('--ios-folder',default='COghe-iOS',help='Xcode export name under Builds/COghePetLife, e.g. COghe-Game-iOS')
args.add_argument('--warm',action='store_true')
args.add_argument('--stage',action='store_true')
args.add_argument('--phone-bench',action='store_true',help='Include opt-in iOS frame instrumentation')
args.add_argument('--evolution-lab',action='store_true',help='iPhone preview of the 12 evolutionary lines on a temporary profile')
args.add_argument('--training-lab',action='store_true',help='Launch directly into all 31 lessons on a temporary iPhone profile')
args.add_argument('--arcade-lab',action='store_true',help='Launch the four free mini games on a temporary iPhone profile')
args.add_argument('--mini-lab',action='store_true',help='All Mini games on an isolated iPhone practice profile')
args.add_argument('--campaign-lab',action='store_true',help='iPhone campaign and Agility trial, separate in-memory E4 pet')
args.add_argument('--ad-lab',action='store_true',help='Local ad simulator with isolated saves, no SDK or payments')
args.add_argument('--play',choices=['qa','internal','production'],help='Alien Pet Android: test-unit APK, test-unit AAB or live-unit AAB')
args.add_argument('--side-by-side',action='store_true',help='Install the QA APK as Alien Pet Test, separate from the Play save')
args.add_argument('--play-code',type=int,help='Google Play version code, required for bundles')
args.add_argument('--play-version',default='2.0.0')
opt=args.parse_args()
if opt.side_by_side and (not opt.android or opt.play!='qa'):
    args.error('--side-by-side is only for --android --play qa')
if opt.play and (not opt.android or opt.ad_lab or opt.stage or opt.warm or opt.phone_bench or opt.evolution_lab or opt.training_lab or opt.arcade_lab or opt.mini_lab or opt.campaign_lab):
    args.error('--play requires a full --android build without labs or instrumentation')
if opt.play and opt.play!='qa' and (opt.play_code or 0)<=12:
    args.error('Specify a new --play-code greater than the previous release (12)')
if opt.ad_lab and (opt.stage or opt.warm or opt.phone_bench or opt.evolution_lab or opt.training_lab or opt.arcade_lab or opt.mini_lab or opt.campaign_lab):
    args.error('--ad-lab requires a full build without another preview')
if opt.mini_lab and (not opt.ios or opt.warm or opt.stage or opt.evolution_lab or opt.training_lab or opt.arcade_lab or opt.campaign_lab):
    args.error('--mini-lab requires a full --ios build without other labs')
if opt.campaign_lab and (not opt.ios or opt.stage or opt.warm or opt.evolution_lab or opt.arcade_lab or opt.training_lab or opt.phone_bench):
    args.error('--campaign-lab requires a full --ios build without other labs or bench')
if opt.arcade_lab and (not opt.ios or opt.stage or opt.warm or opt.evolution_lab or opt.training_lab or opt.phone_bench):
    args.error('--arcade-lab requires a standalone --ios export without other labs or bench')
if Path(opt.ios_folder).name!=opt.ios_folder or not opt.ios_folder.endswith('-iOS'):
    args.error('--ios-folder must be a single directory name ending in -iOS')
if opt.evolution_lab and (not opt.ios or opt.warm or opt.stage or opt.training_lab):
    args.error('--evolution-lab requires a full --ios build without --training-lab')
if opt.training_lab and (not opt.ios or opt.warm or opt.stage or opt.phone_bench):
    args.error('--training-lab requires a full --ios build without --phone-bench')
if opt.phone_bench and (not opt.ios or opt.warm):
    args.error('--phone-bench requires --ios and a full build')
target='Android' if opt.android else 'iOS' if opt.ios else 'StandaloneOSX'
b.cache=root/'Artifacts'/('PetLifeUnity'+(target if target!='StandaloneOSX' else ''))
b.output=root/'Builds/COghePetLife'/('COghe-arm64.apk' if opt.android else opt.ios_folder if opt.ios else 'COghe.app')
if opt.play:
    import pet_play
    b.cache=root/'Artifacts'/('PetLifeUnitySideQA' if opt.side_by_side else 'PetLifeUnityPlay')
    b.output=pet_play.output(root,opt)
b.rooms=[1,5,6,13,4,11,18,16,17,20]
b.app_name='COghe'
version=(root/'ProjectSettings/ProjectVersion.txt').read_text().splitlines()[0].split()[-1]
editor=Path('/Applications/Unity/Hub/Editor')/version/'Unity.app/Contents/MacOS/Unity'
if opt.android:tools,java=b.android_tools(editor)
b.stage(opt.warm,opt.android or opt.ios)
# Keep mutation confined to the staged project. Old Slime HUD/input would
# otherwise process the same touches as our new touch owner and charge twice.
def mute(file):
    p=b.cache/b.venom/'Runtime'/file
    old=p.read_text()
    src=old.replace('LỐI RA','EXIT')
    needle='private void Update()\n        {'
    if needle in src:
        assert src.count(needle)==1
        src=src.replace(needle, 'private void LegacyInputDisabled()\n        {')
    assert 'private void LegacyInputDisabled()' in src
    # A staged cache may already have its legacy input disabled, while
    # still carrying the original camera-space exit label.
    if old!=src:
        p.write_text(src)
mute('VenomCampaign.cs')
# Pet Life imports this controller from a pinned commit. Only edit the
# disposable export, including on a second pass over a warm project.
def patch_staged(path, replacements):
    original=source=path.read_text()
    for old,new in replacements:
        if source.count(new)==1:continue
        if source.count(old)!=1:raise RuntimeError(f'Recheck {path.name}: {old}')
        source=source.replace(old,new)
    if source!=original:path.write_text(source)

# A door, raft or moving ledge can request a rebuild every 350 ms. Keep
# transform synchronisation, but defer the legacy tap graph until FindPath.
motion=b.cache/b.venom/'Runtime/VenomCampaignMotion.cs'
patch_staged(motion,[
    ('sealed class VenomCampaignMotion','sealed partial class VenomCampaignMotion'),
    ('if(!force&&graphRevision.Matches(game))return;',
     'if(DeferWalkGraph){Physics.SyncTransforms();return;}\n            if(!force&&graphRevision.Matches(game))return;'),
    ('if(nodes.Count==0&&(!game.Definition.Passive||game.Home))BuildGraph();',
     'if(nodes.Count==0&&!DeferWalkGraph&&(!game.Definition.Passive||game.Home))BuildGraph();'),
    ('if(keepOff!=null&&Search(start,goal,path,avoidSlippery,true,keepOff))return true;',
     'EnsureWalkGraph();\n            if(keepOff!=null&&Search(start,goal,path,avoidSlippery,true,keepOff))return true;'),
])
shutil.copyfile(root/'Studies/PetLife/Slime/PetSlimeNavigation.cs',motion.parent/'PetSlimeNavigation.cs')
# The original trial skin used a fixed 2.2 m sphere. Keep its fail-safe
# for small rooms, but allow the player to reach the far side of a tank.
# Slime's per-particle RoomMin/Max checks still catch wall penetration.
campaign=b.cache/b.venom/'Runtime/VenomCampaign.cs'
source=campaign.read_text()
guard='if(!Owner.Completed&&!Owner.Lost)for(int i=0;i<32;i++)'
old=guard+'\n                    if(Matter.Bodies[i].position.magnitude>2.2f)'
new=('float radius=Slime ? Mathf.Max(2.2f,Slime.RoomMax.magnitude+.25f) : 2.2f;\n                '+
     guard+'\n                    if(Matter.Bodies[i].position.sqrMagnitude>radius*radius)')

cached=guard+'\n                    if(Matter.Bodies[i].position.magnitude>(Slime ? Mathf.Max(2.2f,Slime.RoomMax.magnitude+.25f) : 2.2f))'
if source.count(old)==1 or source.count(cached)==1:
    campaign.write_text(source.replace(old,new).replace(cached,new))
elif source.count(new)!=1:
    raise RuntimeError('Recheck Slime room bounds before building Pet Life')
# Allow an authored follow window for the longest magnet spans. Keep
# framing, touch mapping and backdrop on the same camera projection.
camera=b.cache/b.venom/'Runtime/VenomCampaignCamera.cs'
source=camera.read_text()
before='new Bounds(Vector3.zero,COgheSlimeControl.FollowWindow)'
after='new Bounds(Vector3.zero,game.Slime.PetViewWindow)'
if source.count(before)==1:
    camera.write_text(source.replace(before,after))
elif source.count(after)!=1:
    raise RuntimeError('Recheck Slime follow window before building Pet Life')
mute('Slime/COgheSlimeControl.cs')
# The Slime control comes from a pinned experiment. Stage the extension
# only in Pet Life, on the velocity used by both the dotted aim and launch.
control=b.cache/b.venom/'Runtime/Slime/COgheSlimeControl.cs'
source=control.read_text()
if 'public float PetExtraSpeed' not in source:
    anchor='private void Refresh()'
    speed='pull.normalized*SpeedFor(Power)'
    if source.count(anchor)!=1 or source.count(speed)!=1:
        raise RuntimeError('Recheck Slime aim and launch before building Pet Life')
    control.write_text(source.replace(anchor,'public float PetExtraSpeed {get;set;}\n        '+anchor)
        .replace(speed,'pull.normalized*(SpeedFor(Power)*(1f+PetExtraSpeed*Mathf.InverseLerp(MaxPull+.015f,MaxPull+.085f,pull.magnitude)))'))
# Install the recovery partial in the pinned controller's assembly. Never
# patch the release project, Slime Compare or other Abyss studies.
source=control.read_text()
for old,new in [
    ('sealed class COgheSlimeControl :', 'sealed partial class COgheSlimeControl :'),
    ('GripCount()>=2||restingGripless>=RestingLaunchSeconds)', 'GripCount()>=2||restingGripless>=RestingLaunchSeconds||CanPushOff)'),
    ('restingGripless=0;System.Array.Clear(viaVent', 'ResetPetRecovery();System.Array.Clear(viaVent'),
    ('restingGripless=grips<2&&contacts>=2&&v.magnitude<.05f?restingGripless+dt:0;', 'StepPetRecovery(dt,grips,contacts,c,v);'),
    ('Flying=true;launchedAt=now;', 'ResetPetRecovery();Flying=true;launchedAt=now;'),
]:
    if source.count(new)==1: continue
    if source.count(old)!=1:
        raise RuntimeError('Recheck Pet Life Slime recovery hook: '+old)
    source=source.replace(old,new)
# Keep the Slime aiming dots on the same trajectory as the new water
# forces. This patch is scoped to the disposable Pet Life staging area.
# The attached creatures change the launch itself, never the input
# distance. The same vector is used for prediction, history and release.
if 'PetJumpScale' not in source:
    origin='pull.normalized*(SpeedFor(Power)*'
    if source.count(origin)!=1:raise RuntimeError('Recheck Pet Life jump scale')
    source=source.replace('public float PetExtraSpeed', 'public float PetJumpScale {get;set;}=1f;\n        public float PetExtraSpeed')
    source=source.replace(origin,'pull.normalized*(SpeedFor(Power)*PetJumpScale*')
if 'PetWater' not in source:
    dry='v+=Vector3.down*9.81f*step;'
    if source.count(dry)!=1:raise RuntimeError('Recheck Slime preview for water')
    source=source.replace(dry,'if(PetWater!=null)v+=PetWater(p,v)*step;'+dry)
if source!=control.read_text():control.write_text(source)
# GlassGuide uses the Power transform and its own labels. Avoid formatting
# a second, hidden TextMesh while preserving its position and the live arc.
patch_staged(control,[
    ('var accel=new Vector3[group.Count];','var accel=petChargeForces;'),
    ('powerText.text=PreviewVelocity.sqrMagnitude>0?',
     'if(!PetGuideOwnsPower)powerText.text=PreviewVelocity.sqrMagnitude>0?'),
])
shutil.copyfile(root/'Studies/PetLife/Slime/PetSlimeRecovery.cs',control.parent/'PetSlimeRecovery.cs')
if not opt.warm:
    dest=b.cache/'Assets/PetLife'
    dest.mkdir(exist_ok=True)
    subprocess.run(['rsync','-a','--delete','--exclude=*.meta',str(root/'Studies/PetLife/Assets')+'/',str(dest)+'/'],check=True)
    # Keep both the pinned Ogg bank and Pet Life's own bath recordings
    # outside Resources. Unity bakes them together in the disposable project.
    bank=b.cache/b.venom/'Resources/COgheAudio'
    dry=b.cache/'Assets/PetDryAudio'
    dry.mkdir(exist_ok=True)
    for cue in [*bank.glob('*.ogg'), *(dest/'Resources/COgheAudio').glob('*.wav')]:
        if cue.stem.startswith(('music_', 'intro_score')):continue
        for f in (cue, cue.with_suffix(cue.suffix+'.meta')):
            if f.exists():f.replace(dry/f.name)
    font=Path(b.venom)/'Resources/COgheUI/Manrope.ttf'
    if not (b.cache/font).is_file():
        (b.cache/font).write_bytes(subprocess.check_output(['git','show',b.slime+':'+str(font)],cwd=root))
    p=b.cache/'Assets/AbyssPlay/AbyssPlay.cs'
    p.write_text(p.read_text().replace('static void Init(){','static void Init(){return;}\n        static void StudyInit(){'))
if opt.phone_bench:
    # Keep the live player and the normal iOS export free of test hooks.
    tools=root/'Tools/Tests'
    shutil.copyfile(tools/'PetPhone.cs',dest/'PetPhone.cs')
    def edit_once(path,old,new):
        source=path.read_text()
        if source.count(old)!=1:raise RuntimeError(f'Unexpected {path}: {old}')
        path.write_text(source.replace(old,new))
    # Reuse the Mac-only demo gestures and E2 sample in this disposable
    # project. Retail exports never receive the automation or phone trace.
    shutil.copyfile(tools/'PetPhoneMobile.cs',dest/'PetPhoneMobile.cs')
    for path in [dest/'LifeMobileProof.cs',*(dest/'Arcade'/(name+'.cs') for name in
                  ('PetArcade','SmashLab','CandyVault','LivingBridge','BubbleDive',
                   'Achoo','FreezeFlash','JellyJuggle','SnackSnap','TentacleBeat'))]:
        edit_once(path,'#if UNITY_STANDALONE\n','#if UNITY_STANDALONE || UNITY_IOS\n')
    game=dest/'LifeGame.cs'
    edit_once(game,'void Start(){','void Start(){\n            PhoneInit();')
    edit_once(game,'if(paused){CancelInput();','if(paused){phoneInterrupted|=phoneRun;CancelInput();')
    edit_once(game,'if(active&&!focus){CancelInput();','if(active&&!focus){phoneInterrupted|=phoneRun;CancelInput();')
    edit_once(game,'if(p.Down){firstX=', 'if(phoneRun)PhoneInput();\n            if(p.Down){firstX=')
    edit_once(game,'if(!loading)Paint();','if(phoneRun)paintStart=PetNow();\n            if(!loading)Paint();\n            if(phoneRun)paintCost=(PetNow()-paintStart)*1e6;')
    edit_once(game,'\n            ui.End();\n','\n            ui.End();\n            if(phoneRun)PhoneSample();\n')
if opt.stage:print(b.cache);raise SystemExit()
method=[] if opt.warm else ['-executeMethod','AlienPet.Abyss.LifeBuild.Build']
env=dict(os.environ,ABYSS_OUTPUT=str(b.output),PET_TARGET=target,
         PET_LAB_ART=str(root/"Docs/ArtDirection/COghe/PetLife/MobileUI/lab.png"),
         PET_STATION_SYMBOLS=str(root/"Studies/PetLife/ArtSource/StationSymbols.png"),
         PET_LAB_PROPS=str(root/"Studies/PetLife/ArtSource/Props.png"),
         PET_AD_LAB='1' if opt.ad_lab else '0',
         PET_CAMPAIGN_LAB='1' if opt.campaign_lab else '0',
         PET_ARCADE_LAB='1' if opt.arcade_lab else '0',
         PET_MINI_LAB='1' if opt.mini_lab else '0',
         PET_TRAINING_LAB='1' if opt.training_lab else '0',
         PET_EVOLUTION_LAB='1' if opt.evolution_lab else '0')
if opt.play:
    pet_play.stage(root,b.cache,editor,env,opt)
log=b.cache/('warm.log' if opt.warm else 'build.log')
try:
    b.run_editor([editor,'-batchmode','-nographics','-quit','-projectPath',b.cache,'-buildTarget',target,
                *method,'-logFile',log],env,log,True)
finally:
    if opt.play and opt.play!='qa':pet_play.scrub_signing(b.cache,env)
if not opt.warm:
    if 'ABYSS_PLAY_OK' not in log.read_text() or not b.output.exists(): raise RuntimeError(f'Check {log}')
    if opt.play:
        pet_play.verify(root,b.output,editor,opt)
        if opt.side_by_side:
            pet_play.verify_side_apk(b.output,tools,opt)
    elif opt.android:b.verify_android(b.output,tools,java,'house.suri.coghe.petlife')
    if target=='StandaloneOSX':
        preview=b.output.parent/'COghe - Fresh Start.command'
        preview.write_text('''#!/bin/sh
set -eu
cd "$(dirname "$0")"
echo "Temporary E0 playtest. Your usual save is untouched. This session ends when you quit."
unset PET_QA
exec open -n ./COghe.app --args -pet-preview
''')
        preview.chmod(0o755)
        ink=preview.with_name('COghe - Ink Lab.command')
        ink.write_text(preview.read_text().replace('E0 playtest','E0 Ink Lab').replace('-pet-preview','-pet-ink-preview'))
        ink.chmod(0o755)
        lab=preview.with_name('COghe - Campaign Lab.command')
        lab.write_text(preview.read_text().replace('E0 playtest','E4 Campaign and Agility trial').replace('-pet-preview','-pet-campaign-preview'))
        lab.chmod(0o755)
        demo=preview.with_name('COghe - Ad Lab.command')
        demo.write_text(preview.read_text().replace('Temporary E0 playtest. Your usual save is untouched. This session ends when you quit.','Ad Lab demo. Offline mock ads and payments. Separate local save.').replace('-pet-preview','-pet-ad-lab'))
        demo.chmod(0o755)
        mobile=preview.with_name('COghe - Mobile UI.command')
        mobile.write_text(preview.read_text().replace('E0 playtest','E2 Mobile UI playtest').replace('-pet-preview','-pet-mobile-preview'))
        mobile.chmod(0o755)
        care=preview.with_name('COghe - Care Lab.command')
        care.write_text(preview.read_text().replace('E0 playtest','care playtest with snacks and toys unlocked').replace('-pet-preview','-pet-care-preview'))
        care.chmod(0o755)
        day=preview.with_name('COghe - Day One.command')
        day.write_text(preview.read_text().replace('E0 playtest','Level 1 sleep preview').replace('-pet-preview','-pet-day-preview'))
        day.chmod(0o755)
        training=preview.with_name('COghe - Training Lab.command')
        training.write_text(preview.read_text().replace('E0 playtest','training playtest with all 41 lessons unlocked').replace('-pet-preview','-pet-training-preview'))
        training.chmod(0o755)
        mini=preview.with_name('COghe - Mini Games.command')
        mini.write_text(preview.read_text().replace('E0 playtest','E1 playtest with four training games').replace('-pet-preview','-pet-mini-preview'))
        mini.chmod(0o755)
        sampler=preview.with_name('COghe - All Mini Games.command')
        sampler.write_text(preview.read_text().replace('E0 playtest','all mini games and lessons').replace('-pet-preview','-pet-mini-lab'))
        sampler.chmod(0o755)
        arcade=preview.with_name('COghe - Play Lab.command')
        arcade.write_text(preview.read_text().replace('Temporary E0 playtest. Your usual save is untouched. This session ends when you quit.','Four mini games. No saved scores. Pet Life opens the normal game.').replace('-pet-preview','-pet-arcade'))
        arcade.chmod(0o755)
        evolution=preview.with_name('COghe - Evolution Lab.command')
        evolution.write_text(preview.read_text().replace('E0 playtest','evolution lab with 12 forms, 100 pets and a matched pair').replace('-pet-preview','-pet-evolution-preview'))
        evolution.chmod(0o755)
        grown=preview.with_name('COghe - Grown Pet.command')
        grown.write_text(preview.read_text().replace('E0 playtest','E10 home and album playtest').replace('-pet-preview','-pet-grown-preview'))
        grown.chmod(0o755)
    if opt.phone_bench:
        metal=b.output/'Classes/Unity/MetalHelper.mm'
        edit_once(metal,'#include "UnityAppController.h"','#include "UnityAppController.h"\n'+(tools/'PetPresent.inc').read_text())
        edit_once(metal,'if (swapchain->drawable)\n            [cb presentDrawable:swapchain->drawable];',
                  'if (swapchain->drawable) {\n            PetPresented(swapchain->drawable);\n            [cb presentDrawable:swapchain->drawable];\n        }')
    print(b.output)
