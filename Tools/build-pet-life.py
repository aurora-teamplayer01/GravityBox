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
opt=args.parse_args()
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
b.rooms=[1,5,6,13,4,11,18]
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
mute('Slime/COgheSlimeControl.cs')
if not opt.warm:
    dest=b.cache/'Assets/PetLife'
    dest.mkdir(exist_ok=True)
    subprocess.run(['rsync','-a','--delete','--exclude=*.meta',str(root/'Studies/PetLife/Assets')+'/',str(dest)+'/'],check=True)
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
    game=dest/'LifeGame.cs'
    edit_once(game,'void Start(){','void Start(){\n            PhoneInit();')
    edit_once(game,'if(paused){CancelInput();','if(paused){phoneInterrupted|=phoneRun;CancelInput();')
    edit_once(game,'if(active&&!focus){CancelInput();','if(active&&!focus){phoneInterrupted|=phoneRun;CancelInput();')
    edit_once(game,'if(p.Down){firstX=', 'if(phoneRun)PhoneInput();\n            if(p.Down){firstX=')
    edit_once(game,'if(!loading)Paint();','if(phoneRun)paintStart=PetNow();\n            if(!loading)Paint();\n            if(phoneRun)paintCost=(PetNow()-paintStart)*1e6;')
    edit_once(game,'ui.End();','ui.End();\n            if(phoneRun)PhoneSample();')
if opt.stage:print(b.cache);raise SystemExit()
method=[] if opt.warm else ['-executeMethod','AlienPet.Abyss.LifeBuild.Build']
env=dict(os.environ,ABYSS_OUTPUT=str(b.output),PET_TARGET=target,
         PET_TRAINING_LAB='1' if opt.training_lab else '0',
         PET_EVOLUTION_LAB='1' if opt.evolution_lab else '0')
log=b.cache/('warm.log' if opt.warm else 'build.log')
b.run_editor([editor,'-batchmode','-nographics','-quit','-projectPath',b.cache,'-buildTarget',target,
            *method,'-logFile',log],env,log,True)
if not opt.warm:
    if 'ABYSS_PLAY_OK' not in log.read_text() or not b.output.exists(): raise RuntimeError(f'Check {log}')
    if opt.android:b.verify_android(b.output,tools,java,'house.suri.coghe.petlife')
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
        care=preview.with_name('COghe - Care Lab.command')
        care.write_text(preview.read_text().replace('E0 playtest','care playtest with snacks and toys unlocked').replace('-pet-preview','-pet-care-preview'))
        care.chmod(0o755)
        training=preview.with_name('COghe - Training Lab.command')
        training.write_text(preview.read_text().replace('E0 playtest','training playtest with all 31 lessons unlocked').replace('-pet-preview','-pet-training-preview'))
        training.chmod(0o755)
        evolution=preview.with_name('COghe - Evolution Lab.command')
        evolution.write_text(preview.read_text().replace('E0 playtest','evolution lab with 12 forms, 100 pets and a matched pair').replace('-pet-preview','-pet-evolution-preview'))
        evolution.chmod(0o755)
        grown=preview.with_name('COghe - Grown Pet.command')
        grown.write_text(preview.read_text().replace('E0 playtest','E9 home and album playtest').replace('-pet-preview','-pet-grown-preview'))
        grown.chmod(0o755)
    if opt.phone_bench:
        metal=b.output/'Classes/Unity/MetalHelper.mm'
        edit_once(metal,'#include "UnityAppController.h"','#include "UnityAppController.h"\n'+(tools/'PetPresent.inc').read_text())
        edit_once(metal,'if (swapchain->drawable)\n            [cb presentDrawable:swapchain->drawable];',
                  'if (swapchain->drawable) {\n            PetPresented(swapchain->drawable);\n            [cb presentDrawable:swapchain->drawable];\n        }')
    print(b.output)
