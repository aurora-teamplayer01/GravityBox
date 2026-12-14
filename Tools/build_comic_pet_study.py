"""Build a disposable Mac project using the game's exact URP/mobile settings, without migrating saves."""
from pathlib import Path
import argparse
import json
import os
import re
import shutil
import subprocess
import tempfile

root = Path(__file__).resolve().parents[1]
out = root / 'Builds/ComicPet'
out.mkdir(parents=True, exist_ok=True)
version = (root / 'ProjectSettings/ProjectVersion.txt').read_text().splitlines()[0].split()[-1]
unity = Path('/Applications/Unity/Hub/Editor') / version / 'Unity.app/Contents/MacOS/Unity'
clips = 'creature_happy creature_gulp creature_pop creature_land creature_snore creature_merge balloon_pop creature_ack_1 creature_grab creature_swing'.split()


def copy(source, dest):
    dest.parent.mkdir(exist_ok=True, parents=True)
    shutil.copyfile(source, dest)


def stage(folder):
    for name in ['Assets/_Game/Settings', 'Assets/ComicPet', 'Assets/_Game/Venom/Runtime',
                 'Assets/_Game/Scripts/Foundation', 'Assets/_Game/Scripts/Simulation']:
        shutil.copytree(root / name, folder / name)
    for name in ['Assets/ComicPet.meta', 'ProjectSettings/ProjectVersion.txt',
                 'ProjectSettings/TimeManager.asset', 'ProjectSettings/DynamicsManager.asset',
                 'ProjectSettings/QualitySettings.asset', 'ProjectSettings/GraphicsSettings.asset',
                 'Assets/UniversalRenderPipelineGlobalSettings.asset', 'Assets/UniversalRenderPipelineGlobalSettings.asset.meta']:
        copy(root / name, folder / name)
    for clip in clips:
        name = clip + '.ogg'
        copy(root / 'Assets/_Game/Venom/Resources/COgheAudio' / name, folder / 'Assets/Resources/COgheAudio' / name)

    manifest = Path('Packages/manifest.json')
    deps = json.loads((root / manifest).read_text())['dependencies']
    (folder / manifest.parent).mkdir()
    (folder / manifest).write_text(json.dumps({'dependencies': {k:v for k,v in deps.items()
                                       if k.startswith('com.unity.') and not k.endswith('profile-analyzer')}}))
    settings = Path('ProjectSettings/ProjectSettings.asset')
    data = (root / settings).read_text()
    for k,v in {'companyName':'Alien Pet Lab', 'productName':'ComicPet', 'defaultScreenWidth':'450',
                'defaultScreenHeight':'800', 'macRetinaSupport':'1', 'm_ShowUnitySplashScreen':'0',
                'runInBackground':'1', 'fullscreenMode':'3'}.items():
        data = re.sub(r'(?m)^  ' + k + r': .*$', '  ' + k + ': ' + v, data)
    # Do not bind the prototype to shipping project icons or splash screens.
    data = re.sub(r'\{fileID: [^{}]*?guid: [a-z0-9]+, type: [0-9]+\}', '{fileID: 0}', data)
    (folder / settings).write_text(data)


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--particles',action='store_true',help='Build the playable 32-particle variation')
    physics = parser.parse_args().particles
    method = 'Particles' if physics else 'Mac'
    with tempfile.TemporaryDirectory(prefix='ComicStudy-') as location:
        folder = Path(location)
        stage(folder)
        log = out / 'build.log'
        app = out / ('Alien Pet Particle Lab.app' if physics else 'Alien Pet Comic.app')
        subprocess.run([unity, '-batchmode', '-nographics', '-quit', '-projectPath', folder,
                        '-buildTarget', 'StandaloneOSX', '-executeMethod', 'AlienPet.Comic.ComicStudyBuild.'+method,
                        '-logFile', log], env=dict(os.environ, COMIC_PET_OUTPUT=str(app)), check=True)
        if 'COMIC_PET_BUILD_OK' not in log.read_text() or not app.is_dir():
            raise RuntimeError(f'Check {log}')
        print(app)
