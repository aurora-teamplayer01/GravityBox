"""Build the independent macOS Pet Life laboratory with the game's actual simulation and URP."""
import argparse
import json
import os
from pathlib import Path
import re
import shutil
import subprocess

root = Path(__file__).resolve().parents[1]
cache = root / 'Artifacts/AbyssUnity'
out = root / 'Builds/COghePetLife'
app = out / 'COghe - Abyss Liquid.app'
ver = (root/'ProjectSettings/ProjectVersion.txt').read_text().splitlines()[0].split()[-1]
editor = Path('/Applications/Unity/Hub/Editor') / ver / 'Unity.app/Contents/MacOS/Unity'
clips = 'creature_happy creature_gulp creature_pop creature_land creature_merge creature_ack_1 creature_grab creature_swing creature_curious_1'.split()

def copy(src,dest):
    dest.parent.mkdir(parents=True,exist_ok=True)
    shutil.copy2(src,dest)

def sync(src,dest):
    dest.mkdir(parents=True,exist_ok=True)
    # Only synchronize this study's dedicated build mirror.
    subprocess.run(['rsync','-a','--delete','--exclude=*.meta' if src.name=='Abyss' else '--exclude=.DS_Store',
                    str(src)+'/',str(dest)+'/'],check=True)

def stage(warm):
    cache.mkdir(parents=True,exist_ok=True)
    out.mkdir(parents=True,exist_ok=True)
    for path in ['_Game/Settings','_Game/Venom/Runtime','_Game/Scripts/Foundation','_Game/Scripts/Simulation']:
        sync(root/'Assets'/path,cache/'Assets'/path)
    if not warm:
        sync(root/'Studies/Abyss/Assets/Abyss',cache/'Assets/Abyss')
        copy(root/'Studies/AbyssPlay/Assets/Lineage.cs', cache/'Assets/Abyss/Lineage.cs')
    for path in ['ProjectSettings/ProjectVersion.txt','ProjectSettings/TimeManager.asset',
                 'ProjectSettings/DynamicsManager.asset','ProjectSettings/QualitySettings.asset',
                 'ProjectSettings/GraphicsSettings.asset','Assets/UniversalRenderPipelineGlobalSettings.asset',
                 'Assets/UniversalRenderPipelineGlobalSettings.asset.meta']:
        copy(root/path,cache/path)
    for name in clips:
        copy(root/f'Assets/_Game/Venom/Resources/COgheAudio/{name}.ogg',cache/f'Assets/Resources/COgheAudio/{name}.ogg')
    manifest=Path('Packages/manifest.json')
    (cache/manifest.parent).mkdir(exist_ok=True)
    deps=json.loads((root/manifest).read_text())['dependencies']
    (cache/manifest).write_text(json.dumps({'dependencies':{k:v for k,v in deps.items()
        if k.startswith('com.unity.') and not k.endswith('profile-analyzer')}}))
    settings=Path('ProjectSettings/ProjectSettings.asset')
    data=(root/settings).read_text()
    for k,v in {'companyName':'COghe Studies','productName':'Abyss Liquid','defaultScreenWidth': '480',
                'defaultScreenHeight':'840','macRetinaSupport':'1','m_ShowUnitySplashScreen':'0',
                'runInBackground':'1','fullscreenMode':'3','resizableWindow':'1'}.items():
        data=re.sub(r'(?m)^  '+k+': .*$', '  '+k+': '+v, data)
    data=re.sub(r'\{fileID: [^{}]*?guid: [a-z0-9]+, type: [0-9]+\}', '{fileID: 0}',data)
    (cache/settings).write_text(data)

if __name__=='__main__':
    p=argparse.ArgumentParser()
    p.add_argument('--warm',action='store_true')
    args=p.parse_args()
    stage(args.warm)
    log=cache/('warm.log' if args.warm else 'build.log')
    method=[] if args.warm else ['-executeMethod','AlienPet.Abyss.AbyssBuild.Mac']
    subprocess.run([editor,'-batchmode','-nographics','-quit','-projectPath',cache,'-buildTarget','StandaloneOSX',
                    *method,'-logFile',log],env=dict(os.environ,ABYSS_OUTPUT=str(app)),check=True)
    if not args.warm:
        if 'ABYSS_BUILD_OK' not in log.read_text() or not app.is_dir():
            raise RuntimeError(f'Check {log}')
        print(app)
