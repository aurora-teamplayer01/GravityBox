"""Summarize Pet Life iOS frame traces. Usage: python3 Tools/Tests/PetPhoneReport.py run*.csv"""
import argparse
from bisect import bisect_left, bisect_right
from decimal import Decimal
from itertools import groupby
from typing import NamedTuple


BRANCHES = {"0": "Sức mạnh", "1": "Linh hoạt", "2": "Sáng tạo", "3": "Sức bền"}
SCENES = {
    "home": "Ở nhà", "reveal": "Tiến hoá", "touch": "Chạm và vuốt", "repeat": "Xem lại",
    "orbit": "Xoay phòng", "feed": "Kéo táo và cho ăn", "egg": "Trứng tiến hoá",
    "menu": "Chọn bài", "smash": "Smash Lab", "candy": "Candy Vault",
    "bridge": "Living Bridge", "dive": "Bubble Dive",
}
from pathlib import Path


class Frame(NamedTuple):
    phase: str
    stage: int
    branch: str
    clock: float
    timestamp: int
    paint_ms: float
    target: str
    eco: str
    gc: int


def ns(seconds):
    # Subtract in integer ticks so an exact 50 ms gap never counts as >50 ms.
    return round(Decimal(seconds) * 1_000_000_000)


def read(path):
    frames, displays, states = [], set(), []
    marked = complete = False
    with path.open(encoding="utf-8-sig") as stream:
        for line in stream:
            if line.startswith("# mode="):
                marked = True
            if line.rstrip() == "# complete":
                complete = True
            tag, *fields = line.strip().split(",")
            if tag == "F":
                phase, stage, branch, clock, mono, paint, _, target, eco, gc = fields
                frames.append(Frame(phase, int(stage), branch, float(clock), ns(mono),
                                    float(paint) / 1000, target, eco, int(gc)))
            elif tag == "P":
                stamp = ns(fields[0])
                if stamp > 0:
                    displays.add(stamp)
            elif tag == "T" and len(fields) >= 3:
                stage, thermal, power = fields[:3]
                if not states or states[-1][1:] != (thermal, power):
                    states.append((stage, thermal, power))
    if marked and not complete:
        raise ValueError(f"{path} không phải lượt đo trọn vẹn")
    if len(frames) < 2 or any(a.timestamp >= b.timestamp for a, b in zip(frames, frames[1:])):
        raise ValueError(f"{path} cần ít nhất hai mốc F theo thứ tự thời gian tăng dần")
    return frames, sorted(displays), states


def percentile(ordered, percent):
    return ordered[(len(ordered) * percent - 1) // 100]


def report(path):
    frames, displays, states = read(path)
    # Archived trials ended at E9. Mobile-only profiles stop below either apex.
    final_stage = max(9, max(frame.stage for frame in frames))
    times = [frame.timestamp for frame in frames]
    print(f"## {path.name}\n")
    if len(displays) < 2:
        print("**Thiếu dữ liệu Metal.** FPS dưới đây đo nhịp vòng lặp Unity theo mốc F.\n")
        displays = times
    else:
        print("FPS theo thời điểm Metal hiển thị khung hình trên màn hình.\n")
    if states:
        print("Nhiệt / tiết kiệm pin · " + " → ".join(
            f"E{s} {t}/{p}" for s, t, p in states) + "\n")

    print("| Cấp · nhánh · cảnh | Mẫu | Giây | FPS | p50 | p95 | p99 | Đỉnh | >25 | >33,3 | >33,5 | >50 | Paint p95 | ΔGC |")
    print("|---|" + "---:|" * 13)
    slow, gaps, apex = [], [], []
    groups = groupby(frames, key=lambda f: (f.phase, f.stage, f.branch))
    offset = 0
    for (phase, stage, branch), group in groups:
        markers = list(group)
        offset += len(markers)
        if phase in ("settle", "end"):
            continue
        label = f"E{stage} · {BRANCHES.get(branch, branch)} · {SCENES.get(phase, phase)}"
        # Assign a displayed interval to the phase where it *ends*. Split
        # consecutive runs at the next marker even if that marker is a warmup.
        stop = times[offset] if offset < len(times) else times[-1] + 1
        start_i = max(1, bisect_left(displays, markers[0].timestamp))
        stop_i = bisect_left(displays, stop)
        samples = [(displays[i] - displays[i-1], displays[i]) for i in range(start_i, stop_i)]
        if not samples:
            gaps.append(label)
            continue
        intervals = sorted(gap / 1e6 for gap, _ in samples)
        seconds = sum(intervals) / 1000
        paint = percentile(sorted(m.paint_ms for m in markers), 95)
        gc = markers[-1].gc - markers[0].gc
        counts = " | ".join(str(sum(v > limit for v in intervals)) for limit in (25, 33.3, 33.5, 50))
        print(f"| {label} | {len(intervals)} | {seconds:.2f} | {len(intervals)/seconds:.2f} | "
              f"{percentile(intervals, 50):.2f} | {percentile(intervals, 95):.2f} | {percentile(intervals, 99):.2f} | "
              f"{intervals[-1]:.2f} | {counts} | {paint:.2f} | {gc} |")
        if stage == final_stage:
            apex.extend(intervals)
        if stage == final_stage and intervals[-1] > 25:
            worst = sorted((pair for pair in samples if pair[0] > 25_000_000), reverse=True)[:3]
            events = []
            for gap, end in sorted(worst, key=lambda pair: pair[1]):
                clock = frames[bisect_right(times, end)-1].clock
                events.append(f"{clock:.3f} s → {gap/1e6:.2f} ms")
            slow.append(f"- {label} · " + " · ".join(events))
    modes = dict.fromkeys((f.target, f.eco) for f in frames if f.phase not in ("settle", "end"))
    if not modes:
        raise ValueError(f"{path} thiếu các cảnh cần đo")
    print("\nMục tiêu FPS / Eco · " + ", ".join(f"{t}/{e}" for t, e in modes) + ". "
          "Thời gian khung hình và thời gian chạy hàm Paint tính bằng ms. ΔGC là số lần thu gom bộ nhớ.\n")
    if apex:
        duration = sum(apex) / 1000
        print(f"**E{final_stage} gộp các cảnh đo** · {duration:.2f} giây · {len(apex)/duration:.2f} FPS · "
              f"{sum(ms > 33.3 for ms in apex)}/{len(apex)} khoảng trên 33,3 ms · "
              f"{sum(ms > 33.5 for ms in apex)} khoảng trên 33,5 ms · "
              f"{sum(ms > 50 for ms in apex)} khoảng trên 50 ms.\n")
    if gaps:
        print("**Thiếu mẫu** · " + ", ".join(gaps) + "\n")
    if slow:
        print(f"### E{final_stage} · Tối đa ba khung chậm nhất trên 25 ms mỗi cảnh\n")
        print("Mốc thời gian ước tính theo đồng hồ cảnh tại lần cập nhật gần nhất.\n")
        print("\n".join(slow) + "\n")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("logs", type=Path, nargs="+")
    for filename in parser.parse_args().logs:
        report(filename)
