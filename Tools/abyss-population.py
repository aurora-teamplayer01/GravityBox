#!/usr/bin/env python3
"""Measure 10,000 fixed-pose 96px Unity silhouettes. Requires Python 3.10+ and ffmpeg.

Use F00-N00-E1-front.png, F00-N00-E1-angle.png etc. Each F is a training
history, each N a hatch key. At E0 use only F10. No names, colors or genes
participate in the similarity calculation. This is a stratified sample,
not an exhaustive comparison of every possible pair across all stages.
"""
import argparse
import json
import operator
import os
import statistics
import subprocess
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path

N = 96
REVIEW = .93
VIEWS = ("front", "angle")
THRESHOLD = bytes([0]*128 + [1]*128)
ASCII = bytes.maketrans(b"\x00\x01", b"01")


def frames(files):
    for start in range(0, len(files), 512):
        batch = files[start:start+512]
        images = [p.read_bytes() for p in batch]
        if any(b[16:24] != N.to_bytes(4, "big") * 2 for b in images):
            raise ValueError(f"Expected 96 × 96 PNGs in batch starting with {batch[0]}")
        decoded = subprocess.check_output(
            ["ffmpeg", "-v", "error", "-threads", "1", "-f", "image2pipe", "-c:v", "png",
             "-i", "pipe:0", "-pix_fmt", "gray", "-f", "rawvideo", "pipe:1"],
            input=b"".join(images))
        if len(decoded) != len(batch) * N*N:
            raise ValueError("Unexpected frame count")
        for i, path in enumerate(batch):
            frame = decoded[i*N*N:(i+1)*N*N]
            if min(frame) > 8 or max(frame) < 247:
                raise ValueError(f"Expected opaque white anatomy on black in {path}")
            yield path, frame.translate(THRESHOLD)


# Sample 3 × 3 per output pixel using byte lanes of a single Python integer.
# Each lane contains a sum from 0 to 9, so lanes cannot overflow into neighbors.
SIDE = 3*N
BIAS = int.from_bytes(b"\x03"*SIDE, "big")
ONES = int.from_bytes(b"\x01"*SIDE, "big")
ZERO = int.from_bytes(b"0"*SIDE, "big")


def silhouette(pixels):
    rows = [pixels[i:i+N] for i in range(0, N*N, N)]
    top, bottom = pixels.index(b"\x01")//N, pixels.rindex(b"\x01")//N+1
    left = min(r.index(b"\x01") for r in rows if b"\x01" in r)
    right = max(r.rfind(b"\x01") for r in rows)+1
    clipped = min(top, left, N-bottom, N-right) == 0
    span = max(right-left, bottom-top)
    native = int(b"0000".join(rows).translate(ASCII), 2)

    # Center the tight bounding box, preserving aspect ratio. The sentinel
    # index N denotes padding beyond an edge of the input canvas.
    def axis(a, b):
        for i in range(SIDE):
            p = ((a+b-span)*SIDE + (2*i+1)*span) // (2*SIDE)
            yield p if 0 <= p < N else N

    gather = operator.itemgetter(*axis(left, right))
    # Multiplication by 1 + 256 + 256² gives a running horizontal sum of 3.
    sums = [int.from_bytes(bytes(gather(r+b"\0")), "big") * 0x010101 for r in rows] + [0]
    ys = list(axis(top, bottom))
    normalized = 0
    for j in range(0, SIDE, 3):
        vote = sums[ys[j]] + sums[ys[j+1]] + sums[ys[j+2]]
        # Adding three sets bit 3 when at least five samples are occupied.
        majority = (((vote + BIAS) >> 3) & ONES) | ZERO
        row = majority.to_bytes(SIDE, "big")[::3]
        normalized = (normalized << (N+4)) | int(row, 2)
    # Padding for up to two pixels of registration in either direction.
    pad = 2*(N+4)+2
    return normalized << pad, native << pad, clipped


def offsets(mask):
    return [mask << k if k >= 0 else mask >> -k for y in range(-2, 3)
            for k in range(y*(N+4)-2, y*(N+4)+3)]


def iou(variants, mask):
    common = max((candidate & mask).bit_count() for candidate in variants)
    return common / (variants[0].bit_count() + mask.bit_count() - common)


def compare(group, shapes):
    for i, a in enumerate(group):
        variants = [offsets(m) for m in shapes[a]]
        for b in group[i+1:]:
            yield (a, b, *(iou(v, m) for v, m in zip(variants, shapes[b])))


def summary(pairs):
    # A pair is flagged only when BOTH views exceed the review threshold.
    scores = [min(p[2:4]) for p in pairs]
    best = sorted(pairs, key=lambda p: min(p[2:4]), reverse=True)[:5]
    return dict(pairs=len(pairs), flagged=sum(s > REVIEW for s in scores),
                nativeFlagged=sum(min(p[4:]) > REVIEW for p in pairs),
                median=round(statistics.median(scores), 6),
                closest=[dict(a=a, b=b, front=round(f, 6), angle=round(t, 6),
                              nativeFront=round(nf, 6), nativeAngle=round(nt, 6))
                         for a, b, f, t, nf, nt in best])


def analyze(task):
    folder, stage = task
    families = range(11) if stage else [10]
    groups = [[f"F{f:02}-N{s:02}-E{stage}" for s in range(100)] for f in families]
    files = [folder / f"{a}-{v}.png" for group in groups for a in group for v in VIEWS]
    shapes, clipped = {}, []
    for path, frame in frames(files):
        name = path.stem.rsplit("-", 1)[0]
        normalized, native, edge = silhouette(frame)
        if edge:
            clipped.append(path.name)
        shapes.setdefault(name, []).append((normalized, native))
    shapes = {k: (front[0], angle[0], front[1], angle[1]) for k, (front, angle) in shapes.items()}
    within = [list(compare(group, shapes)) for group in groups]
    across = [pair for column in zip(*groups) for pair in compare(column, shapes)]
    same = [p for rows in within for p in rows]
    return dict(specimens=len(shapes), clipped=clipped, all=summary(same+across),
                sameFamily=summary(same), sameSeed=summary(across) if across else None,
                families={f"F{f:02}": summary(rows) for f, rows in zip(families, within)})


def siblings(task):
    # Every key has the same training (F07), care, age, camera and pose.
    # Use consecutive, non-overlapping groups to bound quadratic comparisons.
    folder, start = task
    group = [f"F07-N{i:02}-E9" for i in range(start, start+100)]
    files = [folder / f"{a}-{v}.png" for a in group for v in VIEWS]
    shapes, clipped = {}, []
    for p, frame in frames(files):
        a, _ = p.stem.rsplit("-", 1)
        bits, native, edge = silhouette(frame)
        if edge:
            clipped.append(p.name)
        shapes.setdefault(a, []).append((bits, native))
    shapes = {a:(f[0], t[0], f[1], t[1]) for a, (f,t) in shapes.items()}
    return clipped, [m[:2] for m in shapes.values()], summary(list(compare(group, shapes)))


def analyze_siblings(args):
    groups = [(args.folder, start) for start in range(0, 10000, 100)]
    exact, clipped, closest = set(), [], []
    counts = {k:0 for k in ("pairs", "flagged", "nativeFlagged")}
    with ProcessPoolExecutor(max_workers=args.jobs) as pool:
        for edges, masks, results in pool.map(siblings, groups):
            exact.update(masks)
            clipped.extend(edges)
            closest.extend(results["closest"])
            for key in counts:
                counts[key] += results[key]
    closest.sort(key=lambda p:min(p["front"],p["angle"]), reverse=True)
    print(f"Peers E9 F07, 10,000 individuals, {len(exact)} distinct mask pairs, {counts}, clipped {len(clipped)}")
    report=dict(size=N, reviewIfBothAbove=REVIEW, alignmentPx=2, specimens=10000,
                uniqueMaskPairs=len(exact), clipped=clipped, totals=counts, closest=closest[:10],
                sampling="100 disjoint groups of 100 consecutive birth keys, both views, F07 E9")
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(report,indent=2)+"\n")
    if clipped:
        raise SystemExit(f"Check framing of {clipped[0]}")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--jobs", type=int, default=min(os.cpu_count() or 1, 4))
    parser.add_argument("--peers",action="store_true",help="F07 E9 only, 10,000 independent hatch keys")
    args = parser.parse_args()
    if args.peers:
        return analyze_siblings(args)
    report = dict(size=N, reviewIfBothAbove=REVIEW, alignmentPx=2, specimens=0, clipped=[])
    counts = {k: 0 for k in ("pairs", "flagged", "nativeFlagged")}
    with ProcessPoolExecutor(max_workers=args.jobs) as pool:
        for i, result in enumerate(pool.map(analyze, [(args.folder, i) for i in range(10)])):
            report[f"E{i}"] = result
            report["specimens"] += result["specimens"]
            report["clipped"].extend(result["clipped"])
            totals = result["all"]
            for key in counts:
                counts[key] += totals[key]
            print(f"E{i}  {totals['flagged']}/{totals['pairs']} flagged, "
                  f"median min-IoU {totals['median']}, {len(result['clipped'])} clipped", flush=True)
    report["totals"] = counts
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(report, indent=2) + "\n")
    print(f"{report['specimens']} specimens  {counts}")
    if report["clipped"]:
        raise SystemExit(f"Check framing of {len(report['clipped'])} masks, e.g. {report['clipped'][0]}")


if __name__ == "__main__":
    main()
