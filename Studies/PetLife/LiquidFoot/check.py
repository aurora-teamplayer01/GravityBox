"""Validate the optional macOS study from raw player measurements."""
from collections import defaultdict
from pathlib import Path
import csv
import statistics
import sys

root = Path(__file__).resolve().parents[3] / "Artifacts/LiquidFoot"


def folder(name):
    return root / name / 'evolution-atlas'


def table(name):
    with (folder(name) / 'contact.tsv').open() as f:
        return list(csv.DictReader(f, delimiter='\t'))


def require(condition, message):
    if not condition:
        raise ValueError(message)


def connected(row, contact):
    # BaseParts is sampled before adding the sole in the same pose. Comparing
    # against a different pose would count moving eyes as pieces of new feet.
    return (int(row['parts']) <= int(row['originalParts']) and
            int(row['otherVerticesOnDeck']) == 0 and
            (not contact or 0 <= float(row['bodyBottom']) <= .006))


def survey(name, expected):
    groups = defaultdict(dict)
    for row in table(name):
        key = int(row['sample']), int(row['stage'])
        style = int(row['style'])
        require(style not in groups[key], f"{name} repeated {key} / {style}")
        groups[key][style] = row
    require(groups.keys() == expected, f"{name} missing or unexpected poses")
    for variant in (1, 2):
        ratios, area, young, suspended = [], [], 0, 0
        for (line, stage), group in groups.items():
            require(group.keys() == {0, 1, 2}, f"Missing variant {line} E{stage}")
            a, b = group[0], group[variant]
            pose = f"p{line:02d}-e{stage:02d}"
            require(a['species'] == b['species'] and a['angle'] == b['angle'], pose)
            if stage < 2:
                base = folder(name) / (pose + '-0.png')
                shot = folder(name) / f"{pose}-{variant}.png"
                require(base.read_bytes() == shot.read_bytes(), f"Changed baseline {pose}")
                young += 1
                continue
            require(connected(b, True) and float(b['deckArea']) > 0, f"{name} {pose} {variant} {b}")
            ratios.append(int(b['vertices']) / int(a['vertices']))
            area.append(float(b['deckArea']) - float(a['deckArea']))
            suspended += float(a['bodyBottom']) > .006
        print(f"{name} {'ABC'[variant]} contacts {len(ratios)}, initially off deck {suspended}, "
              f"unchanged E0/E1 {young}, mean vertex delta {statistics.mean(ratios)-1:+.1%}, "
              f"mean contact area delta {statistics.mean(area):+.3f}")


def hops(names):
    count = down = up = 0
    for stage, name in enumerate(names, start=2):
        keys = {(i, s, f) for i in range(12) for s in (1, 2) for f in range(61)}
        jumps = defaultdict(set)
        for row in table(name):
            key = int(row['line']), int(row['style']), int(row['frame'])
            keys.remove(key)
            require(int(row['stage']) == stage, f"Incorrect stage in {name}")
            contact = float(row['contact'])
            require(connected(row, contact == 1), f"{name} {row}")
            jumps[key[:2]].add(contact)
            count += 1
            down += contact == 1
            up += contact == 0
        require(not keys and all({0., 1.} <= s for s in jumps.values()), f"Incomplete jump {name}")
    print(f"Motion {count} frames / {down} fully grounded / {up} fully lifted / {count-down-up} transitions")


def motion(name):
    samples = defaultdict(set)
    keys = {(i, s, f) for i in range(12) for s in range(3) for f in range(152)}
    for row in table(name):
        k = int(row['line']), int(row['style']), int(row['frame'])
        keys.remove(k)
        samples[k[0], k[2]].add(tuple(row[v] for v in ['x','spread','contact','load','drag']))
    require(not keys and all(len(s) == 1 for s in samples.values()), "Home poses are out of sync")
    print(f"Home {len(samples)} synchronised triples")


def bench(name):
    data = table(name)
    for s in range(3):
        rows = [r for r in data if int(r['style']) == s]
        ms = [float(r['ms']) for r in rows]
        require(len(rows) == 504, "Incomplete timing sample")
        print(f"Paint {'ABC'[s]} p50 {statistics.median(ms):.3f} ms "
              f"p95 {statistics.quantiles(ms,n=20)[18]:.3f} ms "
              f"max allocated {max(int(r['bytes']) for r in rows)} B")


if __name__ == '__main__':
    if len(sys.argv) not in (1,4):
        sys.exit("Usage: check.py [front side population]")
    front, side, population = sys.argv[1:] or ['final-front','final-side','final-100']
    for name in (front, side):
        survey(name, {(i,e) for i in range(12) for e in range(11)})
    survey(population, {(i,10) for i in range(100)})
    if len(sys.argv) == 1:
        hops([f'check-hop{i}' for i in range(2, 11)])
        motion('home-final')
        bench('bench')
