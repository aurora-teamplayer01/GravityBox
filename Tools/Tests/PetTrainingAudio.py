"""Check the standalone player's PET_AUDIO_PROOF=1 replays after a real build."""
from collections import Counter, defaultdict
from pathlib import Path
import re
import sys

runs = Path(__file__).resolve().parents[2] / "Artifacts/PetLifeRuns"
campaign_rooms = 20


def checked(name, marker):
    log = (runs / (name + ".log")).read_text()
    if marker not in log or re.search(r'No training sound|Exception:|GameObject has multiple AudioSources|PET_(SLIME_)?FAIL', log):
        raise RuntimeError(f"{name}: incomplete run or playback error")
    cues = defaultdict(Counter)
    for key, clip in re.findall(r'^PET_SFX (\d+\.\d+) (\S+)', log, re.M):
        cues[key][clip] += 1
    peaks = [float(n) for n in re.findall(r'PET_AUDIO_MIX buffers=\d+ peak=([\d.]+)', log) if float(n) > .001]
    bank = {cue: (float(db),float(edge)) for cue, db, edge in
            re.findall(r'^PET_BANK (\w+) RMS=(-?[\d.]+)dBFS peak=[\d.]+ edge=([\d.]+)', log, re.M)}
    require(set(bank) == {"wash_rinse", "horn_0", "glass_tok", "mbox_7", "creature_slide"},
            f"{name}: inspect the actual audio bank with PET_AUDIO_PROOF=1")
    require(all(-45 < db < -17 and edge < .00015 for db, edge in bank.values()), f"{name} unfiltered assets: {bank}")
    return log, cues, peaks


def require(ok, message):
    if not ok:
        raise RuntimeError(message)


def glass(name):
    log, cues, peaks = checked(name, f"PET_SLIME_PASS rooms={campaign_rooms}")
    # Home, transition and victory scenes now also produce real mixer output.
    require(len(peaks) >= campaign_rooms and max(peaks) < 1, f"{name} mixer: {peaks}")
    counts = re.findall(r'PET_GLASS_PATH lesson=(\d+) launches=(\d+) pads=(\d+)', log)
    require([int(row[0]) for row in counts] == list(range(1, campaign_rooms + 1)), name + " missing rooms")
    require(set(cues) == {f"1.{i}" for i in range(campaign_rooms)}, name + " unexpected sound sources")
    for lesson, launches, pads in counts:
        fx = cues[f"1.{int(lesson)-1}"]
        require(fx["creature_whoosh"] == int(launches), f"{name} {lesson} wrong launch count")
        # C01 has one extra soft slap before the first controllable jump.
        arrival = int(lesson == "1")
        require(fx["glass_tok"] > 0 and fx["glass_tok"] + arrival == fx["creature_splat"] + fx["creature_land"], f"{name} {lesson} bad impact")
        require(fx["tube_in"] == 1 and fx["creature_grab"], f"{name} {lesson} grab/exit")
        require(fx["mbox_4"] + fx["mbox_7"] == int(pads), f"{name} {lesson} pad")
    fx = sum(cues.values(), Counter())
    require(fx["xylo_4"] == log.count("SLIME BOUNCE ") > 0, name + " spring mismatch")
    require(fx["creature_slide"] and fx["balloon_puff"], name + " missing glide or stretch")
    print(name, f"{campaign_rooms} rooms", {k: fx[k] for k in ("creature_whoosh", "glass_tok", "creature_slide", "xylo_4", "tube_in")}, "peaks", peaks)


if __name__ == "__main__":
    if len(sys.argv)>1 and Path(sys.argv[1]).is_dir():
        runs = Path(sys.argv.pop(1))
    expected = {f"{skill}.{i}" for skill in (0, 2, 3) for i in range(7)}
    _, cues, peaks = checked("lessons", f"PET_LESSONS_PASS played={len(expected)}")
    require(set(cues) == expected, f"missing or unexpected drills: {expected ^ set(cues)}")
    require(peaks and max(peaks) < 1, f"lessons mixer: {peaks}")
    print(f"{len(expected)} exercises", sum(sum(fx.values()) for fx in cues.values()), "cues, peaks", peaks)
    for test in sys.argv[1:] or ("slime", "adult-slime"):
        glass(test)
