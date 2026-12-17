"""Export the two macOS QA profiles and the preserved pre-redesign stills.

Run PetPlayer.sh all, ranks and training-film before updating this review.
Keep original stills in the review when refreshing on another computer.
"""
import json
import re
import subprocess
from pathlib import Path

root=Path(__file__).resolve().parents[2]
source=root/'Artifacts/PetLifeRuns'
out=root/'Docs/Verification/COghePetLife/Training'
shots=out/'shots'
shots.mkdir(exist_ok=True,parents=True)
def export(name,dest):
    file=source/(name+'.png')
    target=shots/(dest+'.jpg')
    if not file.exists() and dest.startswith('before-') and target.exists():
        return
    if not file.exists(): raise FileNotFoundError(file)
    if target.exists() and file.stat().st_mtime<target.stat().st_mtime:return
    subprocess.run(['ffmpeg','-loglevel','error','-y','-i',file,'-pix_fmt','yuvj444p','-q:v','2',target],check=True)

for f in ('bay','strength','agility','pause','practice-win'):
    export('training-tour/'+f,f)
export('miss-gallery-slime/missed','missed')
rows=[]
text=(root/'Studies/PetLife/Assets/Training/README.md').read_text()
for s,n,name,level,how in re.findall(r'^\| (\d)/(\d) \| (.*?) \| (\d+) \| (.*?) \|',text,re.M):
    i=s+'-'+n
    glass=s=='1' and int(n)<7
    versions=(
        ['slime','slime','master-route-slime','mix-route-slime'] if glass else
        ['lessons','lessons','master-lessons','adult-lessons'])
    for view,folder in zip(('before','start','rank','adult'),versions):
        still=('slime'+str(int(n)+1) if glass else ('lesson-' if view in ('before','start') else 'play-')+i)
        path=('pre-training/' if view=='before' else '')+folder+'/'+still
        export(path,view+'-'+i)
    rows.append([i,name,int(level),how])
assert len(rows)==len(set(row[0] for row in rows))==31
(out/'lessons.js').write_text('const lessons = '+json.dumps(rows,ensure_ascii=False,indent=1)+';\n')
print(len(rows),'lessons,',len(list(shots.glob('*.jpg'))),'Unity captures')
