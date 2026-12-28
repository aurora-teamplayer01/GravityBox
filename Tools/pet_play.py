"""Isolated Google Play variant of Pet Life. The QA APK and Internal AAB never request live units."""
from pathlib import Path
import hashlib
import json
import os
import re
import shutil
import struct
import subprocess
from xml.etree import ElementTree as ET
from zipfile import ZipFile

PACKAGE = 'com.gravityboxlab.venom'
PUBLISHER = 'ca-app-pub-7806638519709442'
ADMOB = PUBLISHER+'~4983717950'
LIVE = [PUBLISHER+'/'+i for i in ('2373866483','7274839373','1245541087')]
TEST = ['ca-app-pub-3940256099942544/'+i for i in ('9214589741','1033173712','5224354917')]
FIREBASE = '1:446362971270:android:0c8ad45b9a697531dc3507'
VERSION_FLOOR = 12
LIBRARIES = (
    'com.google.android.gms:play-services-ads:25.6.0',
    'com.google.android.ump:user-messaging-platform:4.0.0',
    'com.google.firebase:firebase-analytics:24.0.0',
)
KEY_VARS = ('ALIEN_PET_KEYSTORE','ALIEN_PET_KEY_ALIAS','ALIEN_PET_STORE_PASSWORD','ALIEN_PET_KEY_PASSWORD')

def output(root,opt):
    if not re.fullmatch(r'[0-9]+\.[0-9]+\.[0-9]+',opt.play_version):
        raise ValueError('Use a three-part --play-version')
    if opt.play=='qa':
        name = 'AlienPet-Test.apk' if opt.side_by_side else 'PetLife-services-qa.apk'
    else:
        name = 'AlienPet-'+opt.play_version+('-internal' if opt.play=='internal' else '')+'-'+str(opt.play_code)+'.aab'
    dest=root/'Builds/AlienPet/GooglePlay'/name
    dest.parent.mkdir(exist_ok=True,parents=True)
    return dest

def signing(env):
    if all(env.get(k) for k in KEY_VARS):
        return
    # Reuse the existing local upload key. Never copy it into a Unity project.
    folder=Path.home()/'.android/alien-pet-upload'
    path=folder/'alien-pet-upload.jks'
    if not path.is_file(): raise FileNotFoundError('Set the existing ALIEN_PET_* upload signing variables.')
    data=json.loads((folder/'credentials.json').read_text())
    env.update(dict(zip(KEY_VARS,[str(path),data['alias'],data['store_password'],data['key_password']])))

def player(editor):
    return editor.parents[3]/'PlaybackEngines/AndroidPlayer'

def stage(root,cache,editor,env,opt):
    src=root/'Studies/PetLife/Play'
    fb=json.loads((root/'Assets/google-services.json').read_text())
    client=next(c for c in fb['client'] if c['client_info']['android_client_info']['package_name']==PACKAGE)
    if client['client_info']['mobilesdk_app_id']!=FIREBASE or fb['project_info']['project_id']!='coghe-57f21':
        raise ValueError('Wrong Android Firebase client')
    if opt.play!='qa': signing(env)
    live=opt.play=='production'
    code=opt.play_code or VERSION_FLOOR+1
    env.update(PET_SIDE_APK='1' if opt.play=='qa' and opt.side_by_side else '0',
               PET_PLAY_MODE=opt.play,PET_PLAY_VERSION=opt.play_version+('' if live else '-'+opt.play),
               PET_PLAY_CODE=str(code),PET_PLAY_APP=ADMOB)
    settings=cache/'ProjectSettings/ProjectSettings.asset'
    data=settings.read_text()
    for name in ['useCustomMainGradleTemplate','useCustomGradlePropertiesTemplate','ForceInternetPermission']:
        data=re.sub('(?m)^  '+name+': .*$', '  '+name+': 1',data)
    settings.write_text(data)
    assets=cache/'Assets'
    (assets/'csc.rsp').write_text('-define:PET_PLAY_PROJECT\n')
    shutil.copyfile(src/'PlayBuild.cs',assets/'PetLife/Editor/PlayBuild.cs')
    shutil.copyfile(root/'Assets/_Game/Branding/COghe-AppIcon.png',assets/'PetLifeIcon.png')
    shutil.copyfile(root/'Assets/_Game/Branding/COghe-AppIcon.png.meta',assets/'PetLifeIcon.png.meta')
    templates=player(editor)/'Tools/GradleTemplates'
    dest=assets/'Plugins/Android'
    dest.mkdir(parents=True,exist_ok=True)
    gradle=(templates/'mainTemplate.gradle').read_text()
    if gradle.count('**DEPS**')!=1: raise ValueError('Check Unity Android dependencies template')
    deps=''.join("    implementation '"+a+"'\n" for a in LIBRARIES)
    (dest/'mainTemplate.gradle').write_text(gradle.replace('**DEPS**',deps+'**DEPS**'))
    (dest/'gradleTemplate.properties').write_text((templates/'gradleTemplate.properties').read_text()+
        '\nandroid.useAndroidX=true\n')
    # Android resources normally emitted by google-services. Generate only for
    # this client, without staging the old title's Unity packages or test stubs.
    files=cache/'PetServices'
    files.mkdir(exist_ok=True)
    for existing in files.glob('*.java'):
        if not (src/'Android'/existing.name).is_file() and existing.name!='Units.java':
            existing.unlink()
    strings=ET.Element('resources')
    for key,value in {'google_app_id':FIREBASE,'google_api_key':client['api_key'][0]['current_key'],
        'gcm_defaultSenderId':fb['project_info']['project_number'],'project_id':fb['project_info']['project_id'],
        'google_storage_bucket':fb['project_info']['storage_bucket']}.items():
        ET.SubElement(strings,'string',name=key,translatable='false').text=value
    ET.ElementTree(strings).write(files/'pet_google.xml',encoding='utf-8',xml_declaration=True)
    for source in (src/'Android').glob('*.java'):
        shutil.copyfile(source,files/source.name)
    config='package house.suri.pet;\nfinal class Units {\n'
    for name,val in zip(['BANNER','INTERSTITIAL','REWARDED'],LIVE if live else TEST):
        config+='    static final String '+name+'="'+val+'";\n'
    config+='    static final boolean TEST='+('false' if live else 'true')+';\n'
    config+='    static final boolean EMULATOR_QA='+('true' if opt.play=='qa' else 'false')+';\n}\n'
    (files/'Units.java').write_text(config)

def scrub_signing(cache,env):
    # Unity's Gradle launcher can contain literal passwords even when they came
    # from an environment variable. Remove them on both success and failure.
    secret=[env.pop(k,'').encode() for k in KEY_VARS[2:]]
    if not any(secret):
        return
    # Unity 6000 can write the launcher in either the incremental Bee output
    # or the older exported Gradle tree. Limit cleanup to this disposable cache.
    base=cache/'Library/Bee'
    candidates=[*cache.glob('*.log'),*base.rglob('*.gradle'),*base.rglob('*.gradle.kts'),*base.rglob('*.properties'),
                cache/'ProjectSettings/ProjectSettings.asset']
    for f in candidates:
        if not f.is_file() or f.is_symlink():
            continue
        data=f.read_bytes()
        clean=data
        for value in secret:
            if value:clean=clean.replace(value,b'REDACTED_AFTER_SIGNING')
        if clean!=data:f.write_bytes(clean)

def verify(root,path,editor,opt):
    cmd=[str(player(editor)/'OpenJDK/bin/java'),'-jar',str(next((player(editor)/'Tools').glob('bundletool-all-*.jar')))]
    if path.suffix=='.aab':
        subprocess.run(cmd+['validate','--bundle='+str(path)],check=True,stdout=subprocess.DEVNULL)
        xml=subprocess.check_output(cmd+['dump','manifest','--bundle='+str(path),'--module=base'])
        audit(ET.fromstring(xml),opt)
        config=json.loads(subprocess.check_output(cmd+['dump','config','--bundle='+str(path)]))
        libs=config['optimizations']['uncompressNativeLibraries']
        if libs.get('alignment')!='PAGE_ALIGNMENT_16K':
            raise ValueError('Unexpected native library packaging alignment')
        def fingerprint(file):
            keytool=player(editor)/'OpenJDK/bin/keytool'
            cert=subprocess.check_output([keytool,'-J-Duser.language=en','-printcert','-jarfile',file],text=True)
            return re.search('SHA256: ([A-F0-9:]+)',cert).group(1)
        old=root/'Builds/AlienPet/GooglePlay/AlienPet-1.0.9-12.aab'
        if old.is_file() and fingerprint(old)!=fingerprint(path):
            raise ValueError('Upload certificate mismatch against 1.0.9 (12)')
        subprocess.run([player(editor)/'OpenJDK/bin/jarsigner','-verify',path],check=True,stdout=subprocess.DEVNULL)
    with ZipFile(path) as z:
        dex=b''.join(z.read(n) for n in z.namelist() if n.endswith('.dex'))
        expect,forbid=(LIVE,TEST) if opt.play=='production' else (TEST,LIVE)
        for unit in expect:
            if unit.encode() not in dex:raise ValueError('Missing expected ad unit')
        meta=z.read(next(n for n in z.namelist() if n.endswith('/global-metadata.dat')))
        required=[b'PetLive',b'level_complete',b'level_fail',b'rewarded_earned',b'Privacy policy',
                  b'house.suri.pet.Services',b'PrivacyPanel']
        if any(m not in meta for m in required):
            raise ValueError('Missing compiled Play flow or Firebase events')
        if any(m in meta for m in (b'Unlock demo',b'Remove ads   ',b'Ad Lab',b'Orbit Bloom',
                                  b'Simulate purchase',b'Restore local',b'Test only   ',b'No real ad')):
            raise ValueError('Unexpected simulated ad or purchase UI in Play app')
        if any((name in meta)!=(opt.play=='qa') for name in (b'PET_PLAY_TEST',b'pet_case',b'PET_STORE_CAPTURE')):
            raise ValueError('Unexpected QA fixture mode')
        if (b'pet_eea_test' in dex)!=(opt.play=='qa'):
            raise ValueError('Unexpected UMP test configuration')
        if (b'ad_revenue' in dex)!=(opt.play=='production'):
            raise ValueError('Unexpected paid-event configuration for this channel')
        for signal in (b'Lhouse/suri/pet/AdPrivacy;', b'IABTCF_PurposeConsents', b'IABTCF_VendorConsents'):
            if signal not in dex:
                raise ValueError('Missing ad privacy check in Android bytecode')
        if any(b'L'+p in dex for p in (b'com/tenjin/android/TenjinSDK;',b'com/unity3d/ads/UnityAds;')):
            raise ValueError('Unexpected attribution or Unity Ads SDK')
        if path.suffix=='.aab':
            # The lobby and all 50 playable rooms must be present together.
            missing={'base/assets/bin/Data/level'+str(i) for i in range(51)}-set(z.namelist())
            if missing:raise ValueError('Missing Pet Life scenes: '+str(sorted(missing)))
            if 'base/lib/arm64-v8a/libil2cpp.so' not in z.namelist():
                raise ValueError('Missing ARM64 IL2CPP player')
            for name in z.namelist():
                if name.startswith('base/lib/arm64-v8a/') and name.endswith('.so'):
                    with z.open(name) as so:
                        check_elf_alignment(so,name)
        # Check the packaged classes, not just the Gradle input. A stale
        # plugin or incremental build must not swap test and live inventory.
        if any(s.encode() in dex for s in forbid):
            raise ValueError('Ad unit belongs to the wrong build channel')
        if set(re.findall(rb'ca-app-pub-\d+/\d+',dex))!={u.encode() for u in expect}:
            raise ValueError('Unexpected ad unit in Android bytecode')
        if b'Lcom/android/billingclient/api/BillingClient;' in dex: raise ValueError('Unexpected Billing SDK')
        for code in ['Lhouse/suri/pet/Services;',
                     'Lcom/google/firebase/analytics/FirebaseAnalytics;','Lcom/google/android/gms/ads/MobileAds;']:
            if code.encode() not in dex:raise ValueError('Missing '+code)
    print('PLAY_SERVICES_VERIFIED',opt.play,path,hashlib.sha256(path.read_bytes()).hexdigest())

def verify_side_apk(path,tools,opt):
    # A local install must never attempt to replace the Play-signed package.
    if opt.play!='qa' or path.suffix!='.apk':
        raise ValueError('Side-by-side testing requires the QA APK')
    # Use Unity's JDK even when macOS only provides a java launcher stub.
    java=tools.parents[2]/'OpenJDK'
    subprocess.run([tools/'apksigner','verify',path],check=True,env=dict(os.environ,JAVA_HOME=str(java)))
    subprocess.run([tools/'zipalign','-c','-P','16','4',path],check=True)
    listing=subprocess.check_output([tools/'aapt','dump','badging',path],text=True)
    code=opt.play_code or VERSION_FLOOR+1
    expected=f"package: name='{PACKAGE}.pettest' versionCode='{code}' versionName='{opt.play_version}-qa'"
    if not listing.startswith(expected) or "application-label:'Alien Pet Test'" not in listing.splitlines():
        raise ValueError('Unexpected application ID, name or version for the separate test app')
    with ZipFile(path) as apk:
        required={'assets/bin/Data/level'+str(i) for i in range(51)}
        required.add('lib/arm64-v8a/libil2cpp.so')
        if not required.issubset(apk.namelist()):
            raise ValueError('Missing ARM64 player or Campaign scenes in Alien Pet Test')

def check_elf_alignment(so,name):
    # ELF64, little endian. Only inspect the program headers, not the assets.
    header=so.read(64)
    if header[:6]!=b'\x7fELF\x02\x01':raise ValueError('Expected ELF64: '+name)
    offset=struct.unpack_from('<Q',header,32)[0]
    step,count=struct.unpack_from('<HH',header,54)
    so.seek(offset)
    loads=0
    for _ in range(count):
        kind,_,offset,address,_,_,_,alignment=struct.unpack_from('<IIQQQQQQ',so.read(step))
        if kind!=1:continue
        loads+=1
        if alignment<16384 or (address-offset)%16384:
            raise ValueError('ELF segment is not 16K aligned: '+name)
    if not loads:raise ValueError('Missing ELF segments: '+name)

def audit(manifest,opt):
    ns='{http://schemas.android.com/apk/res/android}'
    if manifest.get('package')!=PACKAGE or int(manifest.get(ns+'versionCode'))!=opt.play_code:
        raise ValueError('Unexpected Play bundle identity')
    expected=opt.play_version+('-internal' if opt.play=='internal' else '')
    if manifest.get(ns+'versionName')!=expected:raise ValueError('Unexpected Play version')
    sdk=manifest.find('uses-sdk')
    if sdk.get(ns+'minSdkVersion')!='26' or int(sdk.get(ns+'targetSdkVersion'))<36:
        raise ValueError('Unexpected Android SDK version')
    app=manifest.find('application')
    permissions={p.get(ns+'name') for p in manifest.findall('uses-permission')}
    providers={p.get(ns+'name') for p in app.findall('provider')}
    meta={p.get(ns+'name'):p.get(ns+'value') for p in app.findall('meta-data')}
    if app.get(ns+'debuggable')=='true' or app.get(ns+'testOnly')=='true':raise ValueError('Debug APK')
    if 'com.android.vending.BILLING' in permissions or 'android.permission.INTERNET' not in permissions:raise ValueError('Unexpected permission set')
    if any('AD_ID' in s or 'ACCESS_ADSERVICES' in s for s in permissions):raise ValueError('Advertising permission')
    if any(p.endswith(('FirebaseInitProvider','MobileAdsInitProvider')) for p in providers):raise ValueError('Automatic init')
    if meta.get('com.google.android.gms.ads.APPLICATION_ID')!=ADMOB:raise ValueError('Wrong AdMob app')
    if meta.get('com.google.android.gms.ads.DELAY_APP_MEASUREMENT_INIT')!='true':
        raise ValueError('Ad measurement is not delayed')
    for k in ['firebase_data_collection_default_enabled','firebase_analytics_collection_enabled',
              'google_analytics_adid_collection_enabled','google_analytics_default_allow_analytics_storage',
              'google_analytics_default_allow_ad_storage','google_analytics_default_allow_ad_user_data',
              'google_analytics_default_allow_ad_personalization_signals','google_analytics_automatic_screen_reporting_enabled']:
        if meta.get(k)!='false':raise ValueError('Unsafe default '+k)
