"""Build the isolated A/B room player from pinned Slime trial assets and the two Abyss renderers."""
import argparse
import json
import os
from pathlib import Path
import re
import shutil
import signal
import subprocess
from tempfile import TemporaryDirectory
from zipfile import ZipFile

root=Path(__file__).resolve().parents[1]
cache=root/'Artifacts/AbyssPlayUnity'
output=root/'Builds/COghePetLife/COghe - Abyss Play.app'
source=root/'Studies/AbyssPlay/Assets'
lab=root/'Studies/Abyss/Assets/Abyss'
slime='8223e30e9354100915e439121fa9e1d95ab98720'
venom='Assets/_Game/Venom'
rooms=[1,5,6]

def android_tools(editor):
    player=editor.parents[3]/'PlaybackEngines/AndroidPlayer'
    sdk=player/'SDK'
    versions=[p for p in (sdk/'build-tools').glob('*') if re.fullmatch(r'\d+(\.\d+)+',p.name)]
    if not versions or not any((sdk/'platforms').glob('android-*/android.jar')):
        raise RuntimeError(f'Install the Unity Android SDK and build tools at {sdk}')
    tools=max(versions,key=lambda p:tuple(map(int,p.name.split('.'))))
    java=player/'OpenJDK'
    for dep in [player/'UnityEditor.Android.Extensions.dll',java/'bin/java',player/'NDK/source.properties',
                tools/'aapt',tools/'apksigner']:
        if not dep.is_file():
            raise RuntimeError(f'Missing Android Build Support component: {dep}')
    return tools,java

def verify_android(apk,tools,java,package='house.suri.coghe.abyss.evolution'):
    # Verify the final merged permissions and ABI, not just the Unity settings.
    subprocess.run([tools/'apksigner','verify',apk],check=True,env=dict(os.environ,JAVA_HOME=str(java)))
    badging=subprocess.check_output([tools/'aapt','dump','badging',apk],text=True)
    if f"package: name='{package}'" not in badging:
        raise RuntimeError('Unexpected Android package in the lab build')
    for permission in ('android.permission.INTERNET','android.permission.ACCESS_NETWORK_STATE',
                       'com.google.android.gms.permission.AD_ID'):
        if permission in badging:
            raise RuntimeError(f'Unexpected permission in offline lab: {permission}')
    with ZipFile(apk) as bundle:
        abis={path.split('/')[1] for path in bundle.namelist() if path.startswith('lib/') and path.endswith('.so')}
        if abis!={'arm64-v8a'} or 'lib/arm64-v8a/libil2cpp.so' not in bundle.namelist():
            raise RuntimeError('Expected an ARM64-only IL2CPP APK')
    print(f'ABYSS_ANDROID_OK {package} arm64-v8a IL2CPP offline')

def run_editor(command,env,log,mobile):
    try:
        subprocess.run(command,env=env,check=True)
    except subprocess.CalledProcessError as error:
        # On this Mac, Unity 6000.3 can crash in its own Analytics dispatcher
        # during shutdown. Retry once only after successful batch-mode quit.
        if not mobile or error.returncode not in (-signal.SIGILL,-signal.SIGSEGV) or not log.is_file():
            raise
        trace=log.read_text(errors='replace')
        if 'Batchmode quit successfully invoked - shutting down!' not in trace:
            raise
        if '-executeMethod' in command and 'ABYSS_PLAY_OK' not in trace:
            raise
        backup=log.with_suffix('.shutdown-crash.log')
        log.replace(backup)
        print(f'Unity crashed on exit. Retrying once. First log at {backup}',flush=True)
        subprocess.run(command,env=env,check=True)

def copy(src,dest):
    dest.parent.mkdir(parents=True,exist_ok=True)
    shutil.copy2(src,dest)

def pin():
    # The trial levels live on the experimental branch. No checkout, rebase or
    # edits to the release scenes or the user's local Unity project.
    paths=['Assets/_Game/'+p for p in ['Settings','Shaders','Scripts/Foundation','Scripts/Simulation']]
    paths += [venom+'/'+p for p in ['Runtime','Materials','Meshes','SlimeTrial',
        'Resources/COgheAudio','Resources/COgheStyle','Resources/COgheInk']]
    top=subprocess.check_output(['git','ls-tree','--name-only',slime+':'+venom],cwd=root,text=True)
    paths += [venom+'/'+p for p in top.splitlines() if p.endswith(('.asset','.asset.meta'))]
    art=venom+'/Art/DayLab'
    files=subprocess.check_output(['git','ls-tree','--name-only',slime+':'+art],cwd=root,text=True)
    paths += [art+'/'+p for p in files.splitlines() if p.endswith(('.mat','.asset','.mat.meta','.asset.meta'))]
    paths += [art+'/Meshes/'+part+str(i) for part in ('SlimeTrial/S','SpatialGlass/SlimeS') for i in rooms]
    paths += [venom+'/Art/GlassDepth']
    deps=['Assets/_Game/PhysicsLab/Profiles/Hand rotation.asset',venom+'/Campaign/Contact.physicMaterial',
        venom+'/SpatialCampaign/Ivory bodies.mat',venom+'/SpatialCampaign/Lavender slippery.mat',
        venom+'/Resources/COgheUI/ManropeBold.ttf']
    paths += deps+[p+'.meta' for p in deps]
    with TemporaryDirectory() as td:
        arc=Path(td)/'rooms.tar'
        subprocess.run(['git','archive','-o',arc,slime,'--',*paths],check=True,cwd=root)
        subprocess.run(['tar','-xf',arc,'-C',cache],check=True)
    for order,i in enumerate(rooms,1):
        p=cache/venom/f'SlimeTrial/Definitions/SlimeS{i}.asset'
        s=p.read_text()
        assert 'ProgressKey: coghe.slime.trial' in s
        s=re.sub('  Order: [0-9]+','  Order: '+str(order),s)
        s=re.sub(r'(  SceneSequence:\n)(?:  - COgheSlimeS\d+\n)+',lambda m:m[1]+''.join(f'  - COgheSlimeS{k}\n' for k in rooms),s)
        p.write_text(s)
    p=cache/venom/'Runtime/Slime/COgheSlimeControl.cs'
    # A press still has to begin in the play field. Do not discard an existing
    # drag when the finger crosses the HUD or window boundary before release.
    s,changes=re.subn(r' +if\(!AllowsPointer\(screen\)\)\{CancelPull\("released outside the play area".*?\}\n','',p.read_text())
    assert changes==1
    s=s.replace('public static float ReservedTop;', 'public static float ReservedTop; public static bool Inspecting;')
    for sig in ('public bool AllowsPointer(Vector2 screen)', 'public bool PressHud(Vector2 screen)'):
        block=sig+'\n        {'
        assert block in s
        s=s.replace(block, block+'\n            if(Inspecting)return false;')
    p.write_text(s)
    # The pinned release runtime normally asks StoreKit for purchases on
    # launch. The lab has no store or native plugins. Compile the existing
    # unavailable-store path in the isolated checkout only.
    shop=cache/venom/'Runtime/Shop/COgheAppleStore.cs'
    offline,n=re.subn(r'(?m)^#if UNITY_IOS && !UNITY_EDITOR$', '#if false // offline Abyss study',shop.read_text())
    assert n==4 and 'DllImport("__Internal")' in offline
    shop.write_text(offline)
    (cache/'pinned.txt').write_text(pin_key())

def pin_key():
    # Room order is part of the cached definitions and the meshes we extract.
    return slime+':'+','.join(map(str,rooms))

def stage(warm,mobile=False):
    cache.mkdir(parents=True,exist_ok=True)
    output.parent.mkdir(parents=True,exist_ok=True)
    marker=cache/'pinned.txt'
    if not marker.exists() or marker.read_text()!=pin_key() or marker.stat().st_mtime<Path(__file__).stat().st_mtime:
        pin()
    if not warm:
        dest=cache/'Assets/AbyssPlay'
        dest.mkdir(parents=True,exist_ok=True)
        subprocess.run(['rsync','-a','--delete','--exclude=*.meta',str(source)+'/',str(dest)+'/'],check=True)
        for name in ['Skin.shader','Hatchling.hlsl','Fronds.shader','Fronds.cs','LiquidField.cs','Anatomy.cs']:
            copy(lab/name,dest/name)
        # The home shader expects the ink field to be stationary, at unit scale.
        # Keep its highlights in the moving field's frame on the Slime board.
        shader=dest/'Skin.shader'
        code=shader.read_text().replace('v.w=TransformObjectToWorld(p);','v.w=p;')
        code=code.replace('TransformWorldToHClip(v.w)','TransformObjectToHClip(v.w)')
        shader.write_text(code.replace('GetWorldSpaceViewDir(i.w)','GetWorldSpaceViewDir(TransformObjectToWorld(i.w))'))
    for path in ['ProjectSettings/ProjectVersion.txt','ProjectSettings/TimeManager.asset',
                 'ProjectSettings/DynamicsManager.asset','ProjectSettings/QualitySettings.asset',
                 'ProjectSettings/GraphicsSettings.asset','Assets/UniversalRenderPipelineGlobalSettings.asset',
                 'Assets/UniversalRenderPipelineGlobalSettings.asset.meta']:
        copy(root/path,cache/path)
    manifest=Path('Packages/manifest.json')
    (cache/manifest.parent).mkdir(exist_ok=True)
    deps=json.loads((root/manifest).read_text())['dependencies']
    (cache/manifest).write_text(json.dumps({'dependencies':{k:v for k,v in deps.items()
        if k.startswith('com.unity.') and not k.endswith('profile-analyzer')
        and not (mobile and k=='com.unity.modules.unityanalytics')}}))
    settings=Path('ProjectSettings/ProjectSettings.asset')
    data=(root/settings).read_text()
    if mobile:
        # Do not inherit a store build's signing key, optional SDK flags or Gradle templates.
        data=re.sub(r'(?m)^  (AndroidKeystoreName|AndroidKeyaliasName):.*$',r'  \1: ',data)
        data=re.sub(r'(?m)^  (androidUseCustomKeystore|submitAnalytics|ForceInternetPermission|useCustom\w+(?:Manifest|Template)): .*$',r'  \1: 0',data)
        data=re.sub(r'(?m)^  scriptingDefineSymbols:\n(?:    .*\n)*','  scriptingDefineSymbols: {}\n',data)
    for k,v in {'companyName':'COghe Studies','productName':app_name,'defaultScreenWidth': '480',
                'defaultScreenHeight':'840','macRetinaSupport':'1','m_ShowUnitySplashScreen':'0',
                'runInBackground':'1','fullscreenMode':'3','resizableWindow':'1'}.items():
        data=re.sub(r'(?m)^  '+k+': .*$', '  '+k+': '+v, data)
    data=re.sub(r'\{fileID: [^{}]*?guid: [a-z0-9]+, type: [0-9]+\}', '{fileID: 0}',data)
    (cache/settings).write_text(data)

if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('--warm',action='store_true')
    parser.add_argument('--hybrid',action='store_true',help='Build the separate monster-to-liquid study')
    parser.add_argument('--evolution',action='store_true',help='Build the offline E0–E9 evolution lab with Slime trials')
    platform=parser.add_mutually_exclusive_group()
    platform.add_argument('--android',action='store_true',help='With --evolution, build a separate offline ARM64 APK')
    platform.add_argument('--ios',action='store_true',help='With --evolution, export an isolated Xcode project for iPhone')
    args=parser.parse_args()
    mobile=args.android or args.ios
    if mobile and not args.evolution:
        parser.error('--android and --ios require --evolution')
    args.hybrid=args.hybrid or args.evolution
    app_name='Abyss Shift' if args.hybrid else 'Abyss Play'
    if args.hybrid:
        output=output.with_name('COghe - Abyss Shift.app')
    if args.evolution:
        app_name='Abyss Evolution'
        output=output.with_name('COghe - Abyss Evolution.app')
    ver=(root/'ProjectSettings/ProjectVersion.txt').read_text().splitlines()[0].split()[-1]
    editor=Path('/Applications/Unity/Hub/Editor')/ver/'Unity.app/Contents/MacOS/Unity'
    if not editor.is_file():
        parser.error(f'Unity {ver} not found at {editor}')
    if args.android:
        tools,java=android_tools(editor)
        cache=root/'Artifacts/AbyssPlayUnityAndroid'
        output=output.with_name('COghe-Abyss-Evolution-arm64.apk')
    if args.ios:
        if not (editor.parents[3]/'PlaybackEngines/iOSSupport').is_dir():
            parser.error('Install iOS Build Support for Unity '+ver)
        cache=root/'Artifacts/AbyssPlayUnityiOS'
        output=output.with_name('AbyssEvolution-iOS')
    stage(args.warm,mobile)
    log=cache/('warm.log' if args.warm else 'build.log')
    target='Android' if args.android else 'iOS' if args.ios else 'StandaloneOSX'
    entry='Android' if args.android else 'IOS' if args.ios else 'Mac'
    method=[] if args.warm else ['-executeMethod','AlienPet.Abyss.AbyssPlayBuild.'+entry]
    env=dict(os.environ,ABYSS_OUTPUT=str(output),ABYSS_EVOLUTION='1' if args.evolution else '0',
             ABYSS_PLAY_HYBRID='1' if args.hybrid else '0')
    run_editor([editor,'-batchmode','-nographics','-quit','-projectPath',cache,'-buildTarget',target,
                *method,'-logFile',log],env,log,mobile)
    if not args.warm:
        if 'ABYSS_PLAY_OK' not in log.read_text() or not (output.is_file() if args.android else output.is_dir()):
            raise RuntimeError(f'Check {log}')
        if args.android:
            verify_android(output,tools,java)
        print(output)
