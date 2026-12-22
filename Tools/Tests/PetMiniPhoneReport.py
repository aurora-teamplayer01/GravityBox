"""Summarize the in-game Metal intervals of a PetPhone.sh mini run."""
import argparse
from bisect import bisect_right
from collections import defaultdict
import csv
from pathlib import Path
import re

from PetPhoneReport import read, percentile


CARDS = ("Smash Lab", "Candy Vault", "Living Bridge", "Bubble Dive", "Achoo!",
         "Snack Snap", "Power gym", "Puzzle lab", "Race track", "Tentacle Beat",
         "Jelly Juggle", "Freeze Flash")
LESSONS = {
    6: ("Core Push", "Switchback", "Barbell Lift", "Pulley Press", "Hill Freight", "Dock Control", "Power Circuit"),
    7: ("Shadow Match", "Missing Beat", "Memory Lab", "Echo Code", "Ink Pipes", "Twin Pipes", "Lab Remix"),
    8: ("Track Steps", "Twin Tracks", "Pace Change", "Hurdle Run", "Low Clearance", "Hill Climb", "Lab Marathon"),
}


def measure(path):
    frames, shown, states = read(path)
    with path.open(encoding="utf-8-sig") as f:
        if not f.readline().startswith("# mode=mini "):
            raise ValueError("Expected a mini trace")
    times = [f.timestamp for f in frames]
    span = defaultdict(list)
    for a, b in zip(shown, shown[1:]):
        index = bisect_right(times, b)-1
        if index < 0 or b > times[-1]:
            continue
        frame = frames[index]
        gap = (b-a)/1e6
        span["session"].append(gap)
        if frame.phase == "mini":
            key = (int(frame.branch), frame.stage)
            span[key].append(gap)
            span[key[0]].append(gap)
            span["play"].append(gap)
    for card in range(len(CARDS)):
        for tier in range(len(LESSONS.get(card, range(4)))):
            if len(span[card, tier]) < 10:
                raise ValueError(f"Insufficient Metal intervals for {CARDS[card]} {tier+1}")
    if len([key for key in span if isinstance(key, tuple)]) != 57:
        raise ValueError("Unexpected number of stages")
    marks = [float(s) for s in re.findall(r'footprintMiB=([\d.]+)', path.read_text())]
    print("Thermal and low power", sorted({(heat, power) for _, heat, power in states}))
    print("Target and economy", sorted({(f.target, f.eco) for f in frames if f.phase == "mini"}))
    if marks:
        print("Sampled footprint MiB", min(marks), max(marks))
    print("GC delta", frames[-1].gc-frames[0].gc)
    return span


def metrics(values):
    ms = sorted(values)
    seconds = sum(ms)/1000
    return [len(ms), round(seconds, 3), round(len(ms)/seconds, 2),
            round(percentile(ms, 95), 2), round(percentile(ms, 99), 2), round(ms[-1], 2),
            sum(t > 25 for t in ms), sum(t > 50 for t in ms)]


def report(path, output):
    span = measure(path)
    with output.open("w", encoding="utf-8", newline="") as stream:
        writer = csv.writer(stream, lineterminator="\n")
        writer.writerow(["Game", "Challenge", "Intervals", "Seconds", "FPS", "p95_ms",
                         "p99_ms", "Max_ms", "Over25ms", "Over50ms"])
        for card, name in enumerate(CARDS):
            for index, label in enumerate(LESSONS.get(card, ("1", "2", "3", "4"))):
                writer.writerow([name, label, *metrics(span[card, index])])
    print("| Nhóm | Khoảng hình | Giây | FPS | p95 (ms) | p99 (ms) | Max (ms) | >25 ms | >50 ms |")
    print("|---|" + "---:|"*8)
    for key, name in [("session", "Cả lượt"), ("play", "Trong bài"), *enumerate(CARDS)]:
        print("| " + " | ".join(map(str, [name, *metrics(span[key])])) + " |")


if __name__ == "__main__":
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("trace", type=Path)
    cli.add_argument("csv", type=Path)
    args = cli.parse_args()
    if args.trace.resolve() == args.csv.resolve():
        cli.error("Keep the original trace separate from the report")
    report(args.trace, args.csv)
