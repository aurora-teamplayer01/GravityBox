"""Run non-clicking consent and event smoke checks on an isolated QA emulator."""
import argparse
import re
import subprocess
import time

APP = 'com.gravityboxlab.venom'


def run(device, case, side_by_side=False):
    package=APP+'.pettest' if side_by_side else APP
    main=package+'/com.unity3d.player.UnityPlayerGameActivity'
    def adb(*args):
        return subprocess.check_output(['adb', '-s', device, *args], text=True, timeout=25).strip()

    def shell(*args):
        return adb('shell', *args)

    if not re.fullmatch('emulator-[0-9]+', device) or shell('getprop', 'ro.hardware') not in ('ranchu','goldfish'):
        raise RuntimeError('Use an isolated Android emulator')
    if not re.search(r'\bversionName=\d+\.\d+\.\d+-qa\b',shell('dumpsys','package',package)):
        raise RuntimeError('Install the local test-unit QA APK first')
    if shell('getprop','debug.firebase.analytics.app') != package:
        raise RuntimeError('Enable Firebase debug mode on the test emulator first')

    # Never touch a real ad. No test changes a persistent privacy choice or
    # erases the pet. Each fixture starts a fresh temporary pet inside Unity.
    shell('am','force-stop',package)
    try:
        start = shell('date', '+%s.000')
        shell('am','start','-n',main,'-e','pet_case',case)
        until = time.monotonic()+50
        pid = ''
        while time.monotonic()<until:
            time.sleep(1)
            if not pid:
                pid = shell('pidof '+package+' || true')
                if not pid:
                    continue
            log = adb('logcat','-d','-v','brief','-T',start,'Unity:I','PetLive:I','AndroidRuntime:E',
                      'FA:V','FA-SVC:V','Ads:I','FirebaseApp:I','UserMessagingPlatform:I','*:S')
            app = '\n'.join(s for s in log.splitlines() if re.search(r'\(\s*'+pid+r'\):',s))
            if 'E/Unity' in app or 'FATAL EXCEPTION' in app:
                raise RuntimeError('Player error in '+case)
            if 'PET_PLAY_TEST '+case+' ' not in app:
                continue
            if case in ('child','teen','unknown','off'):
                if re.search(r'/((PetLive|FA|Ads|FirebaseApp|UserMessagingPlatform) *)\(',app):
                    raise RuntimeError('Blocked profile started services in '+case)
                ready = 'result analytics=False audience=False eligible=False watch=False pending=False' in app
            elif case == 'analytics':
                if 'consent=' in app or 'event ad_show' in app:
                    raise RuntimeError('Unexpected ads in Analytics mode')
                names = re.findall(r'Logging event: origin=app,name=(level_\w+),params=Bundle\[\{[^\n]*level_id=pet_C04',log)
                ready = names[-7:]==['level_start','level_end','level_fail','level_retry','level_start','level_end','level_complete']
                sent = log.rpartition('name=level_complete,params=Bundle')[2]
                ready = ready and bool(re.search(r'(response\. code, size|uploadAttempted): 204,',sent))
            elif case == 'adsonly':
                if 'analytics=1' in app or 'PetLive' in app and re.search(r'PetLive *\([^)]+\): event ',app):
                    raise RuntimeError('Unexpected Analytics in ads-only mode')
                ready = 'PET_PLAY_TEST banner active pixels=' in app and 'reward=1' in app and 'inter=1' in app
            else:
                if 'event should_not_log' in app:
                    raise RuntimeError('Event after withdrawal')
                ready = 'revoked ads=False analytics=False banner=0' in app and 'analytics=0' in app
            if ready:
                print('PASS',case,flush=True)
                return
        raise RuntimeError('No confirmation in '+case+'. Inspect Android logcat and Play services compatibility.')
    finally:
        shell('am','force-stop',package)


if __name__ == '__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--device',required=True)
    parser.add_argument('--side-by-side',action='store_true',help='Use the isolated .pettest QA package')
    parser.add_argument('--offline',action='store_true',help='Check the four blocked profiles only')
    args=parser.parse_args()
    cases=['child','teen','unknown','off']
    if not args.offline:
        cases.extend(['analytics','adsonly','revoke'])
    for scenario in cases:
        run(args.device, scenario, args.side_by_side)
