"""Summarize Metal presentation intervals for an Evolution Lab iPhone run."""
import argparse
from bisect import bisect_left
from collections import defaultdict
import gzip
from html import escape
from itertools import groupby
import json
from pathlib import Path
from typing import NamedTuple

from PetPhoneReport import ns, percentile

SPECIES = ("Titan", "Leviathan", "Eclipse", "Kraken", "Mantis", "Behemoth",
           "Spectre", "Stag", "Watcher", "Manta", "Hydra", "Swarm")
SCENES = {"home": "Đứng yên", "touch": "Xoay và chạm", "repeat": "Lượt bổ sung", "reveal": "Tiến hoá"}
THERMAL = ("bình thường", "ấm", "nóng", "rất nóng")


class Tick(NamedTuple):
    phase: str
    stage: int
    branch: int
    timestamp: int
    paint_ms: float
    vertices: int
    target: int
    eco: int
    gc: int


def fields(line):
    return dict(item.split("=", 1) for item in line.split() if "=" in item)


def read(path):
    frames, raw, sensors = [], [], []
    meta = {}
    opener = gzip.open if path.suffix == ".gz" else open
    with opener(path, "rt", encoding="utf-8-sig") as stream:
        last = ""
        for line in stream:
            if not line.strip():
                continue
            if last == "# complete" or line.startswith("# interrupted"):
                raise ValueError("Tệp chứa lượt đo bị ngắt hoặc nhiều lượt đo.")
            last = line.strip()
            if last.startswith("# mode="):
                meta = fields(last)
            elif last.startswith("# marker "):
                m = fields(last)
                if not sensors or sensors[-1]["stage"] != int(m["stage"]) or "branch" in sensors[-1]:
                    raise ValueError(f"Mốc trạng thái chưa khớp {last}")
                sensors[-1].update(branch=int(m["branch"]), t=float(m["mono"]), MiB=float(m["footprintMiB"]))
            elif last.startswith("T,"):
                _, stage, thermal, low = last.split(",")
                if int(thermal) not in range(len(THERMAL)) or int(low) not in (0, 1):
                    raise ValueError(f"Mốc trạng thái không hợp lệ {last}")
                sensors.append(dict(stage=int(stage), thermal=int(thermal), low_power=int(low)))
            elif last.startswith("F,"):
                _, phase, stage, branch, _, t, cost, verts, target, eco, gc = last.split(",")
                f = Tick(phase, int(stage), int(branch), ns(t), float(cost)/1000,
                         int(verts), int(target), int(eco), int(gc))
                if (f.phase not in {*SCENES, "settle", "end"} or f.stage not in range(11)
                        or f.branch not in range(len(SPECIES)) or frames and f.timestamp <= frames[-1].timestamp):
                    raise ValueError(f"Mốc Unity không hợp lệ hoặc sai thứ tự {last}")
                frames.append(f)
            elif last.startswith("P,"):
                raw.append(ns(last[2:]))
    if meta.get("mode") != "atlas" or last != "# complete":
        raise ValueError("Cần một lượt đo Atlas hoàn chỉnh.")
    if len(frames) != int(meta["samples"]) or len(raw) != int(meta["presented"]):
        raise ValueError("Số mốc khác với khai báo của bản đo.")
    shown = sorted({t for t in raw if t > 0})
    if len(shown) < 2 or len(frames) < 2:
        raise ValueError("Thiếu thời điểm hiển thị từ Metal hoặc mốc Unity.")
    return meta, frames, shown, sensors


def summarize(parts):
    intervals = sorted(gap for gaps, _, _ in parts for gap in gaps)
    if not intervals:
        return None
    paint = sorted(f.paint_ms for _, fs, _ in parts for f in fs)
    seconds = sum(intervals)/1e9
    return {
        "samples": len(intervals), "seconds": round(seconds, 4), "fps": round(len(intervals)/seconds, 3),
        **{f"p{k}_ms": percentile(intervals, k)/1e6 for k in (50, 95, 99)},
        "max_ms": intervals[-1]/1e6,
        "over25": sum(x > 25_000_000 for x in intervals),
        "over33_3": sum(x > 33_300_000 for x in intervals),
        "over50": sum(x > 50_000_000 for x in intervals),
        "paint_p95_ms": round(percentile(paint, 95), 3),
        "gc": sum(change for _, _, change in parts),
        "max_vertices": max(f.vertices for _, fs, _ in parts for f in fs),
        "target_fps": sorted({f.target for _, fs, _ in parts for f in fs}),
        "eco": sorted({f.eco for _, fs, _ in parts for f in fs}),
    }


def measure(path):
    meta, frames, shown, sensors = read(path)
    # Keep E9 reports reproducible from the archived pre-hatchling traces.
    last = max(9, max(f.stage for f in frames))
    stages = range(last + 1)
    bins = defaultdict(list)
    slow, notices, segments = [], [], []
    missing = {(name, stage, "home") for name in SPECIES for stage in stages}
    missing.update((name, last, "touch") for name in SPECIES)
    offset = 0
    for (phase, stage, branch), group in groupby(frames, lambda f: f[:3]):
        ticks = list(group)
        name = SPECIES[branch]
        start = ticks[0].timestamp
        previous_gc = frames[max(0, offset-1)].gc
        offset += len(ticks)
        # Same convention as PetPhoneReport. Charge each interval to the segment
        # in which it ends. First/last timestamps outside the frame trace are ignored.
        stop = frames[offset].timestamp if offset < len(frames) else frames[-1].timestamp+1
        lo, hi = max(1, bisect_left(shown, start)), bisect_left(shown, stop)
        gaps = [shown[i]-shown[i-1] for i in range(lo, hi)]
        if not gaps:
            if phase in SCENES:
                raise ValueError(f"Thiếu mốc hiển thị cho {name} E{stage} {phase}.")
            continue
        first = ticks[0] == frames[0]
        bucket = ("startup" if first else "switch") if phase == "settle" else phase
        sample = (gaps, ticks, ticks[-1].gc-previous_gc)
        bins[bucket].append(sample)
        if phase in SCENES:
            missing.discard((name, stage, phase))
            bins["overall"].append(sample)
            bins[f"E{stage}"].append(sample)
            if stage == last:
                bins[name].append(sample)
                bins["apex_"+phase].append(sample)
                if phase == "touch":
                    # PetPhone.AtlasStep drags for 3.6 seconds before release.
                    # Estimate this boundary from F, never from a nominal frame count.
                    split = start + 3_600_000_000
                    i = bisect_left(shown, split, lo, hi)-lo
                    j = bisect_left([tick.timestamp for tick in ticks], split)
                    if 0 < i < len(gaps) and 0 < j < len(ticks):
                        bins["drag"].append((gaps[:i], ticks[:j], ticks[j-1].gc-previous_gc))
                        bins["greet"].append((gaps[i:], ticks[j:], ticks[-1].gc-ticks[j-1].gc))
        segments.append(dict(phase=bucket, stage=stage, species=name, **summarize([sample])))
        for i, gap in enumerate(gaps, lo):
            if gap > 25_000_000:
                slow.append(dict(phase=bucket, species=name, stage=stage,
                                 at_sec=round((shown[i]-frames[0].timestamp)/1e9, 4),
                                 in_scene_sec=round((shown[i]-start)/1e9, 4), gap_ms=gap/1e6))
    if missing:
        raise ValueError(f"Thiếu {len(missing)} cảnh, gồm {sorted(missing)[:4]}")
    extra = int(meta["presented"])-len(shown)
    if extra:
        notices.append(f"Đã bỏ {extra} mốc trùng hoặc bằng 0.")
    if int(meta["discarded"]):
        notices.append(f"Loại {meta['discarded']} lần báo của Metal không có mốc hiển thị hợp lệ.")
    if any(m["thermal"] >= 2 or m["low_power"] for m in sensors):
        notices.append("Có mốc nhiệt cao hoặc bật tiết kiệm pin.")
    memory = [s["MiB"] for s in sensors if s.get("MiB", 0) > 0]
    if not memory:
        notices.append("Không có mẫu bộ nhớ hợp lệ.")
    if len(bins["drag"]) != len(bins["apex_touch"]):
        notices.append("Thiếu dữ liệu để tách riêng giai đoạn xoay và giai đoạn chào.")
    marker_count = len(SPECIES)*len(stages)
    if len({(m.get("branch"), m["stage"]) for m in sensors}) < marker_count:
        notices.append(f"Không đủ các mốc trạng thái máy cho {marker_count} cảnh.")
    overall = summarize(bins["overall"])
    if overall["target_fps"] != [60] or overall["eco"] != [0]:
        notices.append("Mục tiêu FPS khác 60 hoặc chế độ giảm tải đã bật trong lượt đo.")
    return dict(source=path.name, meta=meta, notices=notices, markers=sensors,
                peak_sampled_MiB=max(memory, default=None), overall=overall,
                excluded={k: summarize(bins[k]) for k in ("startup", "switch", "end") if k in bins},
                by_stage={f"E{i}": summarize(bins[f"E{i}"]) for i in stages},
                **{f"e{last}_phase": {k: summarize(bins["apex_"+k]) for k in SCENES if "apex_"+k in bins},
                   f"e{last}_touch": {k: summarize(bins[k]) for k in ("drag", "greet")
                                      if len(bins["drag"]) == len(bins["apex_touch"])},
                   f"e{last}_species": {k: summarize(bins[k]) for k in SPECIES}},
                segments=segments,
                slow_intervals=sorted(slow, key=lambda x: -x["gap_ms"]))


def write(data, dest):
    """Emit a phone report with optional matching portraits from the Mac atlas."""
    dest.mkdir(parents=True, exist_ok=True)
    (dest/"metrics.json").write_text(json.dumps(data, ensure_ascii=False, indent=2)+"\n", encoding="utf-8")
    title = "COghe · Evolution Lab trên iPhone"
    md = ["# "+title]
    web = ['''<!doctype html><html lang="vi"><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>COghe · Evolution Lab</title><style>
body{background:#0a1926;color:#ecf7f8;font:16px/1.55 system-ui;margin:auto;padding:24px;max-width:1040px}
h1,h2{line-height:1.2;color:#82efd8}h2{margin-top:2em}
div{overflow:auto}table{width:100%;font:14px/1.6 system-ui;font-variant-numeric:tabular-nums;border-collapse:collapse}
th,td{padding:7px 10px;text-align:right;border-bottom:1px solid #26465c;white-space:nowrap}
th{color:#97c8e2}tr:hover{background:#183446}td:first-child,th:first-child{text-align:left}
strong{color:#ffca74}a{color:#83e0ff}
.grid td:first-child,.grid th:first-child{position:sticky;left:0;background:#0a1926;text-align:left}
.grid img{vertical-align:middle;border-radius:10px;margin-right:10px}
.grid td{color:#a3ecdc;text-align:center}.grid td.slow{color:#ffca74;background:#452c2c}
.grid tr:hover td{box-shadow:0 -1px #53798c inset}
</style><body><h1>'''+title+'</h1>']

    def paragraph(line):
        md.append(line)
        web.append(f"<p>{escape(line)}</p>")

    def table(heading, rows):
        labels = ["Nhóm", "Mẫu", "Giây", "FPS", "p95", "p99", "Đỉnh", ">25", ">33,3", ">50", "Paint p95", "ΔGC"]
        md.append(f"## {heading}")
        web.append(f"<h2>{heading}</h2><div><table>")
        lines = ["| "+" | ".join(labels)+" |", "|---|"+"---:|"*(len(labels)-1)]
        web.append("<tr>"+"".join(f"<th>{escape(k)}</th>" for k in labels)+"</tr>")
        for name, r in rows.items():
            values = [name, str(r["samples"]), *(f"{r[key]:.2f}" for key in
                      ("seconds", "fps", "p95_ms", "p99_ms", "max_ms")), str(r["over25"]),
                      str(r["over33_3"]), str(r["over50"]), f"{r['paint_p95_ms']:.2f}", str(r["gc"])]
            lines.append("| "+" | ".join(values)+" |")
            cells = [escape(v) for v in values]
            for i in (7, 8, 9):
                if cells[i] != "0":
                    cells[i] = f"<strong>{cells[i]}</strong>"
            web.append("<tr>"+"".join(f"<td>{v}</td>" for v in cells)+"</tr>")
        web.append("</table></div>")
        md.append("\n".join(lines))

    stages = range(len(data["by_stage"]))
    final = f"E{stages[-1]}"
    apex = data["by_stage"][final]
    paragraph(f"{final} đạt {apex['fps']:.2f} FPS trong {apex['seconds']:.2f} giây trên 12 dòng. "
              f"Có {apex['over25']} trong {apex['samples']} khoảng hiển thị dài hơn 25 ms, "
              f"trong đó {apex['over50']} khoảng dài hơn 50 ms.")
    overall = data["overall"]
    meta = data["meta"]
    paragraph(f"Màn hình {meta['screen']} · texture {meta['texture']} px · mục tiêu "
              f"{', '.join(map(str,overall['target_fps']))} FPS · chế độ giảm tải "
              f"{', '.join('bật' if eco else 'tắt' for eco in overall['eco'])}.")
    if data["markers"]:
        thermal = sorted({THERMAL[m["thermal"]] for m in data["markers"]})
        power = sorted({"bật" if m["low_power"] else "tắt" for m in data["markers"]})
        paragraph(f"{len(data['markers'])} lần lấy mẫu · nhiệt {', '.join(thermal)} · tiết kiệm pin {', '.join(power)}."
                  + (f" Bộ nhớ cao nhất ghi nhận {data['peak_sampled_MiB']:.1f} MiB." if data["peak_sampled_MiB"] else ""))
    for notice in data["notices"]:
        paragraph(notice)
    if (dest/"README.md").is_file():
        web.append('<p><a href="README.md">Thiết bị và cách đo</a></p>')
    for s in data["slow_intervals"][:5]:
        action = {"startup":"khởi động", "switch":"chuyển mẫu", "end":"kết thúc",
                  "home":"đứng yên", "touch":"xoay hoặc chạm"}.get(s["phase"], s["phase"])
        if s["phase"] == "touch":
            action = "xoay" if s["in_scene_sec"] < 3.6 else "thả, chạm và chào"
        paragraph(f"Giây {s['at_sec']:.2f} · {s['species']} E{s['stage']} · {action} · {s['gap_ms']:.2f} ms.")
    paragraph("Các cột p95, p99, Đỉnh và Paint p95 tính bằng mili giây. >25, >33,3 và >50 đếm khoảng vượt ngưỡng. "
              "ΔGC đếm lần thu gom bộ nhớ. Paint chỉ đo thời gian gọi hàm vẽ của game.")
    table(f"{final} theo thao tác", {SCENES[k]: v for k, v in data[final.lower()+"_phase"].items()})
    touch = data[final.lower()+"_touch"]
    if touch:
        table(f"Chi tiết thao tác ở {final}", {"Xoay": touch["drag"], "Thả, chạm và chào": touch["greet"]})
        paragraph("Hai hàng trên chia nhỏ nhóm xoay và chạm. Mốc thả tay ước tính ở giây 3,6 của mỗi lượt.")
    table(f"{final} theo dòng", data[final.lower()+"_species"])
    idle = {(s["species"], s["stage"]): s for s in data["segments"] if s["phase"] == "home"}
    portraits = [f"../images/family-{i:02d}-{final}.jpg" for i in range(len(SPECIES))]
    illustrated = all((dest/p).is_file() for p in portraits)
    web.append(f"<h2>{len(idle)} mẫu đứng yên · p95 (ms)</h2>")
    web.append(f"<p>Màu vàng đánh dấu p95 vượt 20 ms. Cột {final} trong bảng này chỉ tính lúc đứng yên."
               + (f" Ảnh nhận diện {final} lấy từ bản macOS." if illustrated else "") + "</p>")
    web.append('<div><table class="grid"><tr><th>Dòng</th>'+
               ''.join(f"<th>E{stage}</th>" for stage in stages)+"</tr>")
    for i, name in enumerate(SPECIES):
        image = f'<img width="52" height="52" src="{portraits[i]}" alt="">' if illustrated else ""
        web.append(f"<tr><th>{image}{name}</th>")
        for stage in stages:
            s = idle[name, stage]
            style = "slow" if s["p95_ms"] > 20 else ""
            hint = f"{s['fps']:.2f} FPS · đỉnh {s['max_ms']:.2f} ms · {s['samples']} mẫu"
            web.append(f'<td class="{style}" title="{hint}">{s["p95_ms"]:.2f}</td>')
        web.append("</tr>")
    web.append("</table></div>")
    table(f"{len(stages)} hình thái", {**data["by_stage"], "Gộp": overall})
    paragraph(f"E0–E{stages[-2]} đo khi quan sát từng hình thái. {final} tính thêm các thao tác mô phỏng. "
              "Các mốc E0 và E1 dùng dáng sơ sinh và dáng mầm của từng cá thể.")
    if data["excluded"]:
        labels = {"startup":"Khởi động", "switch":"Chuyển mẫu và ổn định", "end":"Kết thúc"}
        table("Đo riêng, ngoài kết quả chính", {labels[k]: v for k, v in data["excluded"].items()})
    paragraph("Dùng mốc hiển thị Metal hợp lệ, duy nhất, sắp theo thời gian. Mỗi khoảng thuộc cảnh tại lúc kết thúc. "
              "Ranh giới với luồng Unity có thể lệch vài khung. FPS gộp bằng tổng số khoảng chia cho tổng số giây. "
              "Đây là thử nghiệm ngắn ở phòng xem thử, chưa đo cảm ứng vật lý hoặc chơi lâu.")
    web.append('<a href="metrics.json">Chi tiết từng cảnh và khung chậm</a></body></html>')
    md.append("[Chi tiết từng cảnh và khung chậm](metrics.json)")
    (dest/"review.html").write_text("\n".join(web), encoding="utf-8")
    (dest/"metrics.md").write_text("\n\n".join(md)+"\n", encoding="utf-8")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("trace", type=Path)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    write(measure(args.trace), args.output)
    print(args.output/"metrics.md")
