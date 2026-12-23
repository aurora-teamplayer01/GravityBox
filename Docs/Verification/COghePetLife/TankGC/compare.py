"""Print the two Campaign frame captures as one per-room CSV, using only Python 3."""
import csv
import gzip
import re
import sys
from bisect import bisect_left, bisect_right
from itertools import groupby
from pathlib import Path
from tempfile import TemporaryDirectory

here = Path(__file__).resolve().parent
sys.path.insert(0, str(here.parents[3] / 'Tools/Tests'))
from PetPhoneReport import percentile, read

rooms = list(range(1, 31))
water = [16, 17, 18, 19, 20, 23, 29, 30]


def capture(version):
    with TemporaryDirectory() as tmp:
        raw = gzip.decompress((here / (version + '.csv.gz')).read_bytes())
        path = Path(tmp) / 'timing.csv'
        path.write_bytes(raw)
        frames, metal, states = read(path)

    # Discard any early C1 before the final menu. Do not bridge room loads.
    home = max((i for i, f in enumerate(frames) if f.stage == 0), default=-1)
    frames = frames[home + 1:]
    if [n for n, _ in groupby(frames, key=lambda f: f.stage)] != rooms:
        raise ValueError('Expected a complete C01 to C30 run')
    if any(f.eco != '0' or f.target != '60' for f in frames):
        raise ValueError('Unexpected frame target')
    markers = re.findall(rb'# marker stage=(\d+) branch=(\d+)', raw)[-60:]
    if [int(n) for n, _ in markers] != [n for n in rooms for _ in range(2)]:
        raise ValueError('Missing room markers')
    launches = {int(n): int(k) for n, k in markers}
    samples = {}
    for n, group in groupby(frames, key=lambda f: f.stage):
        playing = [f for f in group if f.phase == 'play']
        i = bisect_left(metal, playing[0].timestamp)
        j = bisect_right(metal, playing[-1].timestamp)
        gaps = [(metal[k] - metal[k-1]) / 1e6 for k in range(i+1, j)]
        if not gaps:
            raise ValueError(f'Missing Metal samples for room {n}')
        samples[n] = (gaps, playing[-1].gc - playing[0].gc, launches[n])
    return samples


def stats(samples, ids):
    ms = sorted(x for n in ids for x in samples[n][0])
    gc = sum(samples[n][1] for n in ids)
    jumps = sum(samples[n][2] for n in ids)
    return [round(sum(ms) / 1000, 3), len(ms), round(1000 * len(ms) / sum(ms), 2),
            jumps, gc, round(percentile(ms, 95), 2), round(percentile(ms, 99), 2),
            round(ms[-1], 2), *(sum(x > limit for x in ms) for limit in (25, 33.5, 50))]


if __name__ == '__main__':
    w = csv.writer(sys.stdout, lineterminator='\n')
    w.writerow(['area', 'version', 'seconds', 'intervals', 'fps', 'jumps', 'gc', 'p95_ms',
                'p99_ms', 'max_ms', 'over25', 'over33_5', 'over50'])
    captures = {name: capture(name) for name in ('before', 'after')}
    groups = {'all': rooms, 'water': water, 'dry': [n for n in rooms if n not in water]}
    groups.update({f'C{n:02}': [n] for n in rooms})
    for area, ids in groups.items():
        for version, sample in captures.items():
            w.writerow([area, version, *stats(sample, ids)])
