"""Export the actual 30 Hz Pet Life preview frames with the game's scheduled audio cues."""
import re
import subprocess
import sys
import tempfile
from pathlib import Path

root = Path(__file__).resolve().parents[2]
source = root / "Artifacts/PetLifeRuns" / (sys.argv[1] if len(sys.argv)>1 else "motion-reel")
audio = root / "Artifacts/PetLifeUnity/Assets/_Game/Venom/Resources/COgheAudio"
out = root / "Docs/Verification/COghePetLife/Lab" / ("Growth.mp4" if source.name=="growth-reel" else "COghe.mp4")
if source.name=="creature-reel":
    out=out.parent.parent/"CreatureMotion"/"COghe.mp4"
if source.name=="relay-reel-slime":
    out=out.parent.parent/"OrbitTraining"/"Spring.mp4"
if source.name=="circuit-reel":
    out=out.parent.parent/"OrbitTraining"/"Circuit.mp4"
if source.name=="care-reel":
    out=out.parent.parent/"Care"/"Care.mp4"
    out.parent.mkdir(exist_ok=True,parents=True)
if source.name=="first-steps-reel":
    out=out.parent.parent/"FirstSteps"/"FirstSteps.mp4"
if source.name=="glass-story-reel":
    out=out.parent.parent/"FirstContact"/"FirstContact.mp4"
cue_pattern = r"ACT_CUE (\d+) (\w+) ([\d.]+)"
training=source.name=="training"
if source.name=="emergence":
    # Two full transformations from a single growth-reel, at the game's
    # original 30 Hz. Drop only the intervening rooms and their audio cues.
    run=source.parent/"growth-reel"
    log=run.with_suffix(".log").read_text()
    if "PET_ACT_PASS" not in log: raise ValueError("Incomplete growth-reel")
    scratch=tempfile.TemporaryDirectory(dir=source.parent)
    source=Path(scratch.name)
    out=out.parent.parent/"CareResponse"/"emergence.mp4"
    frames=0
    cues=[]
    for stage in (1,10):
        start=int(re.search(rf"ACT_START molt{stage} (\d+)",log)[1])
        end=int(re.search(rf"ACT_START home{stage} (\d+)",log)[1])-1
        cues.extend((frames+int(f)-start,n,v) for f,n,v in re.findall(cue_pattern,log) if start<=int(f)<end)
        for i in range(start,end):
            (source/f"take-{frames:05d}.png").symlink_to(run/f"take-{i:05d}.png")
            frames+=1
elif training or source.name=="expressions":
    # The S1 replay samples every other frame of a 60 Hz simulation.
    # Join its real frames with the 30 Hz care and exercise captures.
    scratch=tempfile.TemporaryDirectory(dir=source.parent)
    runs=source.parent
    source=Path(scratch.name)
    out=out.parent.parent/"Training"/"Workout.mp4" if training else out.with_name("Expressions.mp4")
    cues=[]
    frames=0
    takes=("rank-film-gallery-slime","training-reel") if training else (
        "film-gallery-slime","motion-reel","response-reel","mature-film-gallery-slime")
    for name in takes:
        folder=runs/name
        log=folder.with_suffix(".log").read_text()
        if name.endswith("slime"):
            if "PET_GLASS_PASS" not in log: raise ValueError(name)
            files=sorted(folder.glob("frame-*.png"))
            if not files or files[-1].name!=f"frame-{len(files)-1:04d}.png": raise ValueError(name)
            launch=float(re.search(r"LAUNCH .*? t=([\d.]+)s",log)[1])
            finish=float(re.search(r"PET_GLASS_EXIT .*? t=([\d.]+)",log)[1])
            cues.extend([(frames+round(30*launch),"game_level_start",.36),
                         (frames+round(30*finish),"game_win",.60)])
        else:
            total=int(re.search(r"PET_ACT_PASS frames=(\d+)",log)[1])
            start=int(re.search(r"ACT_START apple (\d+)",log)[1]) if name=="motion-reel" else 0
            end=int(re.search(r"ACT_START molt1 (\d+)",log)[1]) if name=="motion-reel" else total
            files=[folder/f"take-{i:05d}.png" for i in range(start,end)]
            cues.extend((frames+int(f)-start,n,v) for f,n,v in re.findall(cue_pattern,log) if start<=int(f)<end)
        print(name,frames,len(files))
        for file in files:
            (source/f"take-{frames:05d}.png").symlink_to(file)
            frames+=1
else:
    log = source.with_suffix(".log").read_text()
    frames = int(re.search(r"PET_ACT_PASS frames=(\d+)",log)[1])
    cues=re.findall(cue_pattern,log)
    if source.name=="first-steps-reel":
        # Only include the audio belonging to the two recorded segments.
        cues=[]
        capturing=False
        for line in log.splitlines():
            if line.startswith("ACT_START "):
                capturing=line.startswith("ACT_START ready-")
            match=re.match(cue_pattern,line)
            if capturing and match:cues.append(match.groups())
if not all((source/f"take-{i:05d}.png").exists() for i in range(frames)):
    raise ValueError("Missing capture frames")
seconds = frames/30
cmd = ["ffmpeg","-v","error","-y","-framerate","30","-i",str(source/"take-%05d.png"),
       "-stream_loop","-1","-i",str(audio/"music_lab_loop.ogg")]
# The lab loop yields to the first-contact score through the landing.
starts=[int(f)/30 for f,n,_ in cues if n=="FirstSignal"]
gain="0.075"
if starts:
    a=starts[0]
    gain=f"'if(between(t,{a},{a+12.17}),0,0.075)':eval=frame"
filters = [f"[1:a]atrim=duration={seconds},volume={gain}[bg]"]
tracks = "[bg]"
last_voice,previous=-30,None
for frame,name,volume in cues:
    if name=="FirstSignal":
        path=root/"Studies/PetLife/Assets/Resources/PetArrival/FirstSignal.wav"
    else:
        if name==previous and int(frame)-last_voice<3: continue
        # A fresh staged player uses the filtered WAV bank. Keep the original
        # Ogg and hand-recorded bath clips for older study exports.
        path=audio/(name+".wav")
        if not path.is_file():
            path=(root/"Studies/PetLife/Assets/Resources/COgheAudio"/(name+".wav")
                  if name.startswith("wash_") else audio/(name+".ogg"))
        volume=min(.72,float(volume))*(.55 if int(frame)-last_voice<3 else .90)
        last_voice,previous=int(frame),name
    n=len(filters)+1
    cmd += ["-i",str(path)]
    filters.append(f"[{n}:a]volume={volume},adelay={round(int(frame)*1000/30)}:all=1[v{n}]")
    tracks += f"[v{n}]"
mix = (f"{tracks}amix=inputs={len(filters)}:duration=first:normalize=0,"
       f"alimiter=limit=0.94:level=0:latency=1,afade=t=out:st={seconds-.65}:d=0.65[sound]")
out.parent.mkdir(exist_ok=True,parents=True)
subs=out.with_suffix(".vi.vtt")
if subs.is_file():
    cmd += ["-i",str(subs)]
cmd += ["-filter_complex",";".join(filters+[mix]),"-map","0:v","-map","[sound]"]
if subs.is_file():
    cmd += ["-map",f"{len(filters)+1}:s","-c:s","mov_text","-metadata:s:s:0","language=vie",
            "-disposition:s:0","0"]
cmd += ["-t",str(seconds),"-c:v","libx264","-crf","16","-pix_fmt","yuv420p",
        "-c:a","aac","-b:a","160k","-movflags","+faststart",str(out)]
subprocess.run(cmd,check=True)
print(f"{frames} frames, {len(filters)-1} audio cues, {seconds:.2f} seconds",out)

if source.name=="glass-story-reel":
    # Start with the streak rather than the age form, end after the
    # handoff so the first playable chamber is visible for two seconds.
    begin=starts[0] if starts else 0
    end=int(re.search(r"CONTACT_ROOM 0 frame=(\d+)",log)[1])/30+2
    subprocess.run(["ffmpeg","-v","error","-y","-ss",str(begin),"-i",str(out),
        "-t",str(end-begin),"-map","0:v","-map","0:a","-map","0:s?",
        "-c:v","libx264","-crf","16","-pix_fmt","yuv420p","-c:a","aac","-b:a","160k",
        "-af",f"afade=t=out:st={end-begin-.35}:d=0.35",
        "-c:s","mov_text","-movflags","+faststart",str(out.with_name("FirstSignal.mp4"))],check=True)
