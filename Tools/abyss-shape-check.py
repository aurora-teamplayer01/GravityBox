#!/usr/bin/env python3
"""Audit paired, fixed-pose Unity masks with Python 3.10+ and ffmpeg.

Input: F00-N00-E9-front.png, F00-N00-E9-angle.png, etc. White anatomy on
black, no glow, UI or shadows. Families use equal training and care across
seeds. A matching seed across families keeps the same hatch key.
"""
import argparse
import json
import re
import statistics
import struct
import subprocess
from pathlib import Path

SIZE = 96
THRESHOLD = .93
NAME = re.compile(r"F(\d{2})-N(\d{2,})-E([39])-(front|angle)\.png")
VIEWS = ("front", "angle")


def masks(files):
    # Decode a batch in one ffmpeg invocation to avoid one process per PNG.
    reference = None
    for start in range(0, len(files), 32):
        batch = files[start:start + 32]
        data = [p.read_bytes() for p in batch]
        n, height = struct.unpack(">II", data[0][16:24])
        reference = reference or data[0][16:24]
        if n < SIZE or height != n or any(b[16:24] != reference for b in data):
            raise ValueError(f"Expected equal square masks of at least {SIZE} px in {batch[0].parent}")
        raw = subprocess.check_output(
            ["ffmpeg", "-v", "error", "-f", "image2pipe", "-c:v", "png", "-i", "pipe:0",
             "-pix_fmt", "gray", "-f", "rawvideo", "pipe:1"], input=b"".join(data))
        if len(raw) != len(batch) * n * n:
            raise ValueError("Unexpected number of decoded pixels")
        for i, file in enumerate(batch):
            frame = raw[i*n*n:(i+1)*n*n]
            if min(frame) > 8 or max(frame) < 247:
                raise ValueError(f"Expected solid white on black in {file}")
            yield file, frame.translate(bytes([0]*128 + [1]*128)), n


def silhouette(pixels, n):
    # Fit uniformly to 96 px. Majority vote over a 3x3 subpixel grid keeps
    # one-pixel noise from counting as anatomical detail. Pad for registration.
    rows = [pixels[y:y+n] for y in range(0, len(pixels), n)]
    top = pixels.find(b"\1") // n
    bottom = pixels.rfind(b"\1") // n + 1
    left = min(row.index(b"\1") for row in rows if b"\1" in row)
    right = max(row.rfind(b"\1") for row in rows) + 1
    span = max(right - left, bottom - top)
    clipped = min(left, top, n - right, n - bottom) == 0
    if span < SIZE:
        raise ValueError(f"Body spans only {span} pixels, increase capture resolution")

    def axis(a, b):
        resolution = 3 * SIZE
        for i in range(resolution):
            value = ((a+b-span)*resolution + (2*i+1)*span) // (2*resolution)
            yield value if 0 <= value < n else n

    xs = list(axis(left, right))
    cols = list(zip(xs[::3], xs[1::3], xs[2::3]))
    ys = list(axis(top, bottom))
    rows = [row + b"\0" for row in rows] + [bytes(n+1)]
    bits = 0
    for y in range(0, 3*SIZE, 3):
        a, b, c = (rows[i] for i in ys[y:y+3])
        row = 0
        for i, j, k in cols:
            row = (row << 1) | (a[i]+a[j]+a[k]+b[i]+b[j]+b[k]+c[i]+c[j]+c[k] >= 5)
        bits = (bits << (SIZE + 4)) | row
    if not bits:
        raise ValueError("Empty silhouette")
    return bits << (2*(SIZE+4)+2), clipped


def shifts(bits):
    # Pixel rounding of bounding boxes can leave a small translation.
    return [bits << d if d >= 0 else bits >> -d
            for y in range(-2, 3) for d in range(y*(SIZE+4)-2, y*(SIZE+4)+3)]


def overlap(aligned, other):
    intersection = max((candidate & other).bit_count() for candidate in aligned)
    return intersection / (aligned[0].bit_count() + other.bit_count() - intersection)


def summarize(pairs, limit=1):
    # Smaller IoU is the limiting view. BOTH must exceed .93 for review.
    scores = [min(front, angle) for a, b, front, angle in pairs]
    most = sorted(pairs, key=lambda item: min(item[2:]), reverse=True)[:limit]
    return dict(pairs=len(scores), flagged=sum(s > THRESHOLD for s in scores),
                median=round(statistics.median(scores), 5),
                closest=[dict(a=a, b=b, front=round(f, 5), angle=round(t, 5)) for a, b, f, t in most])


def analyze(folder, stage, files):
    families = [f"F{i:02}" for i in range(11)]
    count = len({NAME.fullmatch(p.name)[2] for p in files})
    seeds = [f"N{i:02}" for i in range(max(10, count))]
    names = [f"{f}-{s}-E{stage}" for f in families for s in seeds]
    expected = [folder / f"{name}-{view}.png" for name in names for view in VIEWS]
    mismatch = set(expected) ^ set(files)
    if mismatch:
        raise ValueError(f"Missing or unexpected masks ({len(mismatch)}), e.g. {min(mismatch)}")
    shapes, clipped = {}, []
    for file, pixels, n in masks(expected):
        name, view = file.stem.rsplit("-", 1)
        try:
            bits, touches_edge = silhouette(pixels, n)
        except ValueError as error:
            raise ValueError(f"{file.name}: {error}") from error
        if touches_edge:
            clipped.append(file.name)
        shapes.setdefault(name, {})[view] = bits

    pairs = []
    for index, a in enumerate(names):
        alignment = [shifts(shapes[a][v]) for v in VIEWS]
        for b in names[index+1:]:
            scores = [overlap(offsets, shapes[b][v]) for v, offsets in zip(VIEWS, alignment)]
            pairs.append((a, b, *scores))
    within = [p for p in pairs if p[0][:3] == p[1][:3]]
    fixed = [p for p in pairs if p[0][4:] == p[1][4:]]
    return dict(specimens=len(names), clipped=clipped, all=summarize(pairs, 10),
                sameFamily=summarize(within, 5), sameSeed=summarize(fixed, 5),
                families={f: summarize([p for p in within if p[0][:3] == f]) for f in families},
                seeds={s: summarize([p for p in fixed if p[0][4:-3] == s]) for s in seeds})


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path)
    parser.add_argument("--output", type=Path)
    args = parser.parse_args()
    by_stage = {}
    for file in args.folder.glob("*.png"):
        if match := NAME.fullmatch(file.name):
            by_stage.setdefault(match[3], []).append(file)
    if "9" not in by_stage:
        parser.error("Missing E9 Unity masks")
    report = {"size": SIZE, "reviewIfBothAbove": THRESHOLD, "alignmentPx": 2}
    clips = []
    for stage, files in sorted(by_stage.items()):
        result = report[f"E{stage}"] = analyze(args.folder, stage, files)
        print(f"E{stage} · {result['specimens']} specimens · {len(result['clipped'])} clipped masks")
        clips.extend(result['clipped'])
        for key in ("all", "sameFamily", "sameSeed"):
            g = result[key]
            closest = g["closest"][0]
            print(f"  {key}  {g['flagged']}/{g['pairs']} to review, median min-IoU {g['median']}, "
                  f"closest {closest['a']} / {closest['b']} ({closest['front']}, {closest['angle']})")
    if args.output:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(json.dumps(report, indent=2) + "\n")
    if clips:
        raise SystemExit(f"Check framing before accepting these results, e.g. {clips[0]}")


if __name__ == "__main__":
    main()
