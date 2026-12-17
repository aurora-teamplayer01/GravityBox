#!/usr/bin/env python3
"""Measure geometric separation in paired Unity silhouettes, Python 3.10+ and ffmpeg.

Run with a detailed ABYSS_PORTRAITS folder, optionally --before OLD_FOLDER.
Requires 11 schedules × 10 matched seeds at E3 and E9. If present, S0-P0-E9
through S3-P3-E9 provide a fixed-seed progression for each pure skill.

These are geometric proxies. They cannot establish player recognition or
whether a monster's shape communicates the intended training attribute.
"""
import argparse
import json
import runpy
from itertools import combinations
from pathlib import Path
from statistics import median

# Share exactly the same PNG decoder, fitting and registration as the pair audit.
audit = runpy.run_path(str(Path(__file__).with_name("abyss-shape-check.py")))
VIEWS = audit["VIEWS"]
FAMILIES = range(11)
SEEDS = range(10)


def read(folder, keys):
    files = [folder / f"{key}-{view}.png" for key in keys for view in VIEWS]
    for file in files:
        if not file.is_file():
            raise ValueError(f"Missing comparison mask {file}")
    shapes, aspect, clipped = {}, {}, []
    for path, pixels, n in audit["masks"](files):
        key, view = path.stem.rsplit("-", 1)
        bits, edge = audit["silhouette"](pixels, n)
        if edge:
            clipped.append(path.name)
        if view == "front":
            rows = [pixels[i:i+n] for i in range(0, n*n, n) if b"\1" in pixels[i:i+n]]
            width = max(r.rfind(b"\1") for r in rows) - min(r.index(b"\1") for r in rows) + 1
            aspect[key] = round(width / len(rows), 4)
        shapes.setdefault(key, []).append(bits)
    return shapes, aspect, clipped


def compare(shapes):
    # Each view has its own registration. Keep both values for front-only tests.
    scores = {}
    for a, bits in shapes.items():
        variants = [audit["shifts"](v) for v in bits]
        for b, other in shapes.items():
            if a >= b:
                continue
            pair = tuple(audit["overlap"](offset, mask) for offset, mask in zip(variants, other))
            scores[a, b] = scores[b, a] = pair
    return scores


def identify(keys, scores, front_only):
    # Hold out the subject's entire hatch key, including every other family.
    # Every schedule contributes nine examples. Count a tie across families as
    # unresolved, even when the correct family is among the tied candidates.
    hits = {f"F{f:02}": 0 for f in FAMILIES}
    margins, missed = [], []
    for query in keys:
        family, seed, _ = query.split("-")
        nearest = {}
        for other in keys:
            f, n, _ = other.split("-")
            if n == seed:
                continue
            front, angle = scores[query, other]
            score = front if front_only else (front + angle) / 2
            nearest[f] = max(nearest.get(f, (0, "")), (score, other))
        own, _ = nearest.pop(family)
        rival, example = max(nearest.values())
        margins.append(own - rival)
        if own > rival:
            hits[family] += 1
        else:
            missed.append(dict(query=query, rival=example, margin=round(own-rival, 5)))
    return dict(correct=sum(hits.values()), tested=len(keys), medianMargin=round(median(margins), 5),
                correctByFamily=hits, missed=missed)


def stage(folder, e):
    keys = [f"F{f:02}-N{n:02}-E{e}" for f in FAMILIES for n in SEEDS]
    shapes, aspect, clipped = read(folder, keys)
    scores = compare(shapes)
    matched, siblings = {}, []
    for a, b in combinations(keys, 2):
        similarity = sum(scores[a, b]) / 2
        if a[:3] == b[:3]:
            siblings.append(similarity)
        elif a[4:] == b[4:]:
            matched[a, b] = similarity
    medians = {}
    for i, j in combinations(FAMILIES, 2):
        pair = f"F{i:02}/F{j:02}"
        medians[pair] = round(median(matched[f"F{i:02}-N{n:02}-E{e}", f"F{j:02}-N{n:02}-E{e}"]
                                     for n in SEEDS), 5)
    ratios = {f"F{i:02}": round(median(aspect[k] for k in keys if k.startswith(f"F{i:02}-")), 4)
              for i in FAMILIES}
    result = dict(clipped=clipped, front=identify(keys, scores, True), both=identify(keys, scores, False),
                  medianAspectFront=ratios, sameFamilyMedianIoU=round(median(siblings), 5),
                  sameSeedMedianIoU=round(median(matched.values()), 5), sameSeedPairs=len(matched),
                  sameSeedMedianByPair=medians, closestFamilies=max(medians, key=medians.get))
    return result, matched


def progression(folder):
    if not any(folder.glob("S*-P*-E9-*.png")):
        return {}
    keys = [f"S{s}-P{p}-E9" for s in range(4) for p in range(4)]
    shapes, aspect, clipped = read(folder, keys)
    scores = compare(shapes)
    result = {"clipped": clipped}
    for s in range(4):
        row = keys[4*s:4*s+4]
        result[f"S{s}"] = dict(aspectFront=[aspect[k] for k in row], meanIoU={
            f"P{i}/P{j}": round(sum(scores[row[i], row[j]]) / 2, 5) for i, j in combinations(range(4), 2)})
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path)
    parser.add_argument("--before", type=Path)
    parser.add_argument("--output", type=Path)
    args = parser.parse_args()
    report = dict(method="96px fitted masks, +/-2px alignment, mean IoU of 0 and 43 degrees. "
                         "Nearest example from another hatch key. Positive margin favours own family. "
                         "Geometry only. Human recognition requires a separate test.")
    clipped = []
    baseline = {}
    for label, folder in (("before", args.before), ("current", args.folder)):
        if folder is None:
            continue
        run = report[label] = {}
        for e in (3, 9):
            data, pairs = stage(folder, e)
            run[f"E{e}"] = data
            clipped.extend(data["clipped"])
            if label == "before":
                baseline[e] = pairs
            elif baseline:
                gains = [baseline[e][pair] - score for pair, score in pairs.items()]
                data["sameSeedLowerIoU"] = sum(g > 0 for g in gains)
                data["medianIoUReduction"] = round(median(gains), 5)
            print(f"{label} E{e} nearest family, front {data['front']['correct']}/110, "
                  f"both {data['both']['correct']}/110, median margin {data['both']['medianMargin']}, "
                  f"median IoU within family {data['sameFamilyMedianIoU']}, across families "
                  f"at fixed seed {data['sameSeedMedianIoU']}, closest {data['closestFamilies']}")
        if levels := progression(folder):
            run["progression"] = levels
            clipped.extend(levels["clipped"])
            for i in range(4):
                print(f"{label} S{i} P0 to P3 IoU {levels[f'S{i}']['meanIoU']['P0/P3']}")
    if args.output:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(json.dumps(report, indent=2) + "\n")
    if clipped:
        raise SystemExit(f"Results include {len(clipped)} clipped views, first {clipped[0]}")


if __name__ == "__main__":
    main()
