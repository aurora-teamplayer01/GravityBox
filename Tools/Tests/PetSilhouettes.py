#!/usr/bin/env python3
"""Screen-space QA for PetPlayer.sh forms (Python 3.10+, ffmpeg).

The two contact sheets preserve the Home camera's scale. The adult overlap
test also aligns and rescales each outline to suppress simple size changes.
These are single-view estimates from rendered portraits, affected by poses,
lighting and occlusion. Review flagged pairs and drops in the original PNGs.

Pass an evolution-atlas capture directory to audit the matched pair and
100-pet cohort instead. This mode prints JSON and never changes the images.
"""
import argparse
from collections import Counter
from itertools import combinations
import json
from pathlib import Path
import re
import runpy
import statistics
import struct
import subprocess

TOOLS = Path(__file__).resolve().parents[1]
RUNS = TOOLS.parent / "Artifacts/PetLifeRuns"
W, TOP, H = 432, 198, 364
KIN = [[f"kin-{row}-{i}" for i in range(6)] for row in range(5)]
AUDIT = runpy.run_path(str(TOOLS / "abyss-shape-check.py"))


def lineage_rows(source):
    # A reused output directory can contain stale portraits from an earlier
    # run. The completed run's marker defines its terminal stage.
    log = source.with_suffix(".log").read_text()
    marker = re.search(r"PET_FORMS_PASS (\d+) lineage portraits, 30 E(\d+) comparisons", log)
    if not marker or "PET_FAIL" in log:
        raise ValueError("Run bash Tools/Tests/PetPlayer.sh forms on the current build first.")
    count, terminal = map(int, marker.groups())
    if terminal not in (9, 10) or count != 4 * (1 + terminal):
        raise ValueError("Expected four complete lineages through E9 or E10")
    return [[f"line-{row}-{i}" for i in range(terminal + 1)] for row in range(4)], log


def frames(source, names, log):
    images = []
    for name in names:
        data = (source / (name + ".png")).read_bytes()
        if f"PET_SCREEN {name} Home " not in log or data[16:24] != struct.pack(">II", W, 864):
            raise ValueError(f"Expected current Home capture at 432 × 864 pixels for {name}")
        images.append(data)
    raw = subprocess.check_output([
        "ffmpeg", "-v", "error", "-xerror", "-f", "image2pipe", "-c:v", "png", "-i", "-",
        "-vf", f"crop={W}:{H}:0:{TOP}", "-pix_fmt", "rgb24", "-f", "rawvideo", "-"
    ], input=b"".join(images))
    stride = W * H * 3
    if len(raw) != stride * len(names):
        raise ValueError("Unexpected number of decoded frames")
    return [raw[i:i+stride] for i in range(0, len(raw), stride)]


def background(images):
    # The first E0 frame is clear around the edges. Inside its bounding
    # area, reconstruct the wall and podium from recurring lab colours.
    # Black marks pixels without a reliable plate, mostly behind the pet.
    base = bytearray(images[0])
    # The first two portraits have an extra milestone strip. The E2
    # portrait in the same row provides the glass behind that strip.
    base[:(280-TOP)*W*3] = images[2][:(280-TOP)*W*3]
    for y in range(280, 554):
        for x in range(86 if y >= 507 else 115, 338):
            k = 3*((y-TOP)*W + x)
            (colour, hits), = Counter(a[k:k+3] for a in images).most_common(1)
            r, g, b = colour
            wall = g >= 130 and g-r > 40 and b-r > 33
            floor = (r >= 102 and g-r > 10 and b > g) or (g > 115 and g-r > 36 and b >= g)
            rim = 480 <= y <= 502 and b-r > 30 and g >= 48
            if hits > 1 and (wall if y < 463 else floor or rim):
                base[k:k+3] = colour
            else:
                base[k:k+3] = bytes(3)
    return base


def foreground(image, base, milestones):
    mask = bytearray(W*H)
    for y in range(200, 554):
        for x in range(W):
            # Exclude the speech bubble and its tail, plus the heart button.
            if (y < 208 and 90 < x < 340) or (y < 216 and 201 < x < 231) or (y < 223 and x > 330):
                continue
            if milestones and 224 <= y <= 270 and 105 <= x <= 327:
                continue
            i = (y-TOP)*W + x
            k = 3*i
            r, g, b = image[k:k+3]
            R, G, B = base[k:k+3]
            if R+G+B:
                lab = abs(r-R) < 24 and abs(g-G) < 24 and abs(b-B) < 24
                # A small moving pulse on the monitor behind the pet.
                lab |= 45 < x < 91 and 441 < y < 457 and g-r > 65 and abs(g-b) < 20
            elif y < 487:
                lab = g-r > 46 and g > 133 and -14 < b-g < 16
            else:
                lab = (r > 102 and 10 <= g-r <= 47 and 1 <= b-g <= 18) or (
                    r > 94 and g-r > 56 and g > 161 and -12 < b-g < 27)
            mask[i] = 0 if lab else 255
    return mask


def masks(source, rows, log):
    names = sum(rows + KIN, [])
    images = frames(source, names, log)
    base = background(images)
    early = {name for row in rows for name in row[:2]}
    raw = b"".join(foreground(image, base, name in early) for image, name in zip(images, names))
    # Close specular streaks and remove 1px dots. Use the same binary data
    # for all measurements and contact sheets, including borderline pairs.
    cleaned = subprocess.check_output([
        "ffmpeg", "-v", "error", "-s", f"{W}x{H}", "-f", "rawvideo", "-pix_fmt", "gray",
        "-i", "-", "-vf", "dilation,dilation,erosion,erosion,median=radius=3",
        "-f", "rawvideo", "-pix_fmt", "gray", "-"
    ], input=raw)
    if len(cleaned) != len(raw):
        raise ValueError("Unexpected number of masks")
    return {name: cleaned[i*W*H:(i+1)*W*H] for i, name in enumerate(names)}


def sheet(data, rows, dest, scale):
    colours = ("format=rgb24,lutrgb=r=12+val*0.77:g=32+val*0.85:b=46+val*0.73")
    tiles = f"tile={len(rows[0])}x{len(rows)}:padding=3:margin=3:color=0x284554"
    subprocess.run([
        "ffmpeg", "-v", "error", "-y", "-s", f"{W}x{H}", "-f", "rawvideo",
        "-pix_fmt", "gray", "-i", "-", "-vf", f"{colours},scale={scale}:-2:flags=area,{tiles}",
        "-frames:v", "1", "-update", "1", str(dest)
    ], input=b"".join(data[name] for row in rows for name in row), check=True)


def compare(data, adult):
    shapes = {}
    for name in sum(KIN, []):
        square = data[name].replace(b"\xff", b"\1") + bytes(W*(W-H))
        shapes[name], _ = AUDIT["silhouette"](square, W)
    shifted = {k: AUDIT["shifts"](v) for k, v in shapes.items()}
    pairs = sorted(((AUDIT["overlap"](shifted[a], shapes[b]), a, b)
                    for a, b in combinations(shapes, 2)), reverse=True)

    def summary(scores):
        threshold = AUDIT["THRESHOLD"]
        return dict(count=len(scores), median_IoU=round(statistics.median(x for x, _, _ in scores), 4),
                    review_above=threshold, flagged=sum(x > threshold for x, _, _ in scores),
                    closest=[(round(x, 4), a, b) for x, a, b in scores[:5]])

    # Only the first four rows each use one fixed training history. The
    # last row includes the six distinct pairs of complementary sports.
    return {f"{adult}_same_training": summary([p for p in pairs if any(
                p[1] in row and p[2] in row for row in KIN[:4])]),
            f"{adult}_all": summary(pairs)}


def growth(data, rows):
    result = []
    for row in rows:
        areas = [data[k].count(255) for k in row]
        if min(areas) == 0:
            raise ValueError(f"Empty pet silhouette in {row}")
        deltas = [100*(b-a)/a for a, b in zip(areas, areas[1:])]
        result.append({"row": row[0].rsplit("-", 1)[0], "area_px": areas,
                       "growth_pct": [round(d, 2) for d in deltas],
                       f"E{len(row)-1}_over_E0": round(areas[-1]/areas[0], 2),
                       "peak_stage": areas.index(max(areas)),
                       "drops_over_3pct": [row[i+1] for i, d in enumerate(deltas) if d < -3]})
    return result


def atlas_masks(source, keys, width, height):
    # A locked camera and light provide a real empty plate. Only foreground
    # occupancy contributes to IoU. Compare RGB channels before converting to
    # a binary mask, so a different hue cannot count as a different contour.
    filters = ("[0:v]format=gbrp[img];[1:v]format=gbrp[bg];"
               "[img][bg]blend=all_mode=difference:shortest=1,extractplanes=r+g+b[r][g][b];"
               "[r][g]blend=all_mode=lighten[rg];[rg][b]blend=all_mode=lighten,"
               "lut='if(gte(val,24),255,0)',dilation,dilation,erosion,erosion,median=radius=1")
    stride = width * height
    binary = bytes([0] * 255 + [1])
    for offset in range(0, len(keys), 25):
        batch = keys[offset:offset + 25]
        images = [(source / (key + ".png")).read_bytes() for key in batch]
        for key, image in zip(batch, images):
            if image[16:24] != struct.pack(">II", width, height):
                raise ValueError(f"Frame dimensions do not match background for {key}")
        pixels = subprocess.check_output([
            "ffmpeg", "-v", "error", "-xerror", "-f", "image2pipe", "-c:v", "png", "-i", "-",
            "-loop", "1", "-i", str(source / "background.png"), "-filter_complex", filters,
            "-pix_fmt", "gray", "-f", "rawvideo", "-"
        ], input=b"".join(images))
        if len(pixels) != stride * len(batch):
            raise ValueError("Incomplete atlas decode")
        for i, key in enumerate(batch):
            mask = pixels[i*stride:(i+1)*stride].translate(binary)
            if not mask.count(1):
                raise ValueError(f"Empty subject in {key}")
            top = mask.index(1) // width
            bottom = mask.rindex(1) // width
            lines = [mask[y*width:(y+1)*width] for y in range(top, bottom+1)]
            left = min(line.index(1) for line in lines if 1 in line)
            right = max(line.rfind(b"\1") for line in lines)
            side = max(right-left+1, len(lines))
            square = b"".join(line[left:right+1].ljust(side, b"\0") for line in lines).ljust(side*side, b"\0")
            shape, _ = AUDIT["silhouette"](square, side)
            yield key, (left, top, right, bottom), shape


def atlas_audit(source):
    gallery = runpy.run_path(str(Path(__file__).with_name("PetEvolutionAtlas.py")))
    records = gallery["read_capture"](source)
    subjects = gallery["SAMPLES"]
    a, b = gallery["PAIR"]
    with (source / "background.png").open("rb") as plate:
        width, height = struct.unpack(">II", plate.read(24)[16:24])
    shapes, boxes, touches = {}, [], []
    for key, box, shape in atlas_masks(source, list(records), width, height):
        x, y, right, bottom = box
        if min(x, y, width-1-right, height-1-bottom) == 0:
            touches.append(key)
        shapes[key] = shape
        boxes.append(box)
    normalized = {k: AUDIT["shifts"](shapes[k]) for k in subjects + [a]}
    matched = AUDIT["overlap"](normalized[a], shapes[b])
    pairs = [(AUDIT["overlap"](normalized[i], shapes[j]), i, j) for i, j in combinations(subjects, 2)]
    pairs.sort(reverse=True)
    nearest = {k: 0 for k in subjects}
    for score, i, j in pairs:
        nearest[i] = max(nearest[i], score)
        nearest[j] = max(nearest[j], score)

    def summary(group):
        if not group:
            return dict(pairs=0)
        scores = [s for s, _, _ in group]
        return dict(pairs=len(group), min=round(min(scores), 5), median=round(statistics.median(scores), 5),
                    max=round(max(scores), 5), above_092=sum(s > .92 for s in scores))

    same = [(s, i, j) for s, i, j in pairs if records[i]["species"] == records[j]["species"]]
    repeated = [(s, i, j) for s, i, j in pairs if records[i]["scores"] == records[j]["scores"]]
    left, top, right, bottom = zip(*boxes)
    return dict(frames=len(shapes), terminal_stage=records[a]["stage"], viewport=[width, height],
                bounds_xyxy=[min(left), min(top), max(right), max(bottom)],
                touching_edges=len(touches), clipped=touches,
                mask="max RGB delta >=24, close 2px, median 3x3, fit 96px, align +/-2px",
                matched_pair_IoU=round(matched, 5), cohort=len(subjects),
                nearest_median_IoU=round(statistics.median(nearest.values()), 5),
                all_pairs=summary(pairs), within_species=summary(same), same_training_history=summary(repeated),
                by_species={name: summary([p for p in same if records[p[1]]["name"] == name])
                            for name in sorted({records[k]["name"] for k in subjects})},
                closest=[[round(s, 5), i, j] for s, i, j in pairs[:5]],
                duplicates=[[i, j] for i, j in combinations(shapes, 2) if shapes[i] == shapes[j]])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("atlas", nargs="?", type=Path, help="Directory containing atlas.tsv and background.png")
    parser.add_argument("--source", type=Path, default=RUNS / "portraits-forms")
    parser.add_argument("--out", type=Path, default=RUNS)
    parser.add_argument("--strict", action="store_true",
                        help="Fail on a >3%% regression, a peak before the last stage or >93%% adult overlap.")
    args = parser.parse_args()
    if args.atlas:
        audit = atlas_audit(args.atlas)
        print(json.dumps(audit, indent=2))
        if audit["clipped"] or audit["duplicates"]:
            raise SystemExit("Clipping or identical normalized masks in the evolution atlas.")
        return
    rows, log = lineage_rows(args.source)
    terminal = len(rows[0]) - 1
    adult = f"E{terminal}"
    data = masks(args.source, rows, log)
    result = dict(growth=growth(data, rows), **compare(data, adult))
    args.out.mkdir(exist_ok=True, parents=True)
    sheet(data, rows, args.out / "lineages-outline.png", 216)
    sheet(data, KIN, args.out / "kin-outline.png", 288)
    (args.out / "outlines.json").write_text(json.dumps(result, indent=2) + "\n")
    for row in result["growth"]:
        print(row["row"], row["area_px"], "peak E" + str(row["peak_stage"]),
              f"{adult}/E0", row[f"{adult}_over_E0"], "drops >3%", row["drops_over_3pct"])
    for name in (f"{adult}_same_training", f"{adult}_all"):
        group = result[name]
        print(name, group["count"], "pairs, median IoU", group["median_IoU"],
              "flagged", group["flagged"], "closest", group["closest"][0])
    print(args.out / "outlines.json")
    if args.strict and (result[f"{adult}_all"]["flagged"] or any(
            row["peak_stage"] != terminal or row["drops_over_3pct"] for row in result["growth"])):
        raise SystemExit("Review the flagged portraits in the original Home captures.")


if __name__ == "__main__":
    main()
