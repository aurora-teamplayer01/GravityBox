"""Build an offline review of the macOS evolution-atlas run (requires ffmpeg)."""
import argparse
import csv
import json
import re
import struct
import subprocess
import tempfile
from pathlib import Path


SKILLS = ("strength", "agility", "creativity", "endurance")
SAMPLES = [f"sample-{i:03d}" for i in range(1, 101)]
PAIR = ["pair-A", "pair-B"]


def family_keys(terminal):
    # Sorting the file names puts E10 ahead of E2. Keep the display order
    # explicit for both the original E9 cohorts and the E10 hatchling build.
    return [f"family-{i:02d}-E{s}" for i in range(12) for s in (0, 2, 5, terminal)]


def read_capture(source):
    rows = {}
    with (source / "atlas.tsv").open(encoding="utf-8-sig", newline="") as stream:
        for row in csv.DictReader(stream, delimiter="\t"):
            key = row["file"].removesuffix(".png")
            if key in rows or not re.fullmatch("[a-zA-Z0-9-]+", key):
                raise ValueError(f"Unexpected frame {key}")
            history = [[int(n) for n in scores.split(",")] for scores in row["history"].split(";")]
            stage = int(row["stage"])
            if len(history) != stage + 1 or history[-1] != [int(row[s]) for s in SKILLS]:
                raise ValueError(f"Inconsistent training totals for {key}")
            rows[key] = dict(stage=stage, name=row["name"], species=int(row["species"]), scores=history,
                             hybrid=int(row["hybrid"]), mutation=int(row["mutation"]), toy=int(row["toy"]),
                             seed=row["seed"])
    terminal = rows.get(PAIR[0], {}).get("stage")
    if terminal not in (9, 10):
        raise ValueError("Expected a comparison subject at E9 or E10")
    families = family_keys(terminal)
    if set(rows) != set(families + SAMPLES + PAIR):
        raise ValueError("Expected 12 families at four ages, 100 samples and one matched pair")
    for i, key in enumerate(families):
        a = rows[key]
        if (a["stage"] != int(key.rsplit("-E", 1)[1]) or a["seed"] != rows[families[i - i % 4]]["seed"]
                or a["species"] != (i // 4 if a["stage"] else -1)):
            raise ValueError(f"Incorrect family sequence for {key}")
    if any(rows[k]["stage"] != terminal for k in SAMPLES + PAIR):
        raise ValueError(f"The population and both comparison subjects must reach E{terminal}")
    if len({rows[k]["seed"] for k in SAMPLES}) != len(SAMPLES):
        raise ValueError("Repeated individual in population")
    a, b = (rows[k] for k in PAIR)
    if (a["seed"] != b["seed"] or a["scores"][-1] != b["scores"][-1] or a["scores"] == b["scores"]
            or a["species"] != 0 or b["species"] != 1):
        raise ValueError("Expected a single hatch with different histories and identical final scores")
    log = source.with_suffix(".log")
    if log.exists():
        text = log.read_text(errors="replace")
        if "PET_ATLAS_PASS 150" not in text or "PET_FAIL" in text or any(
                f"PET_SCREEN {key} Portrait " not in text for key in rows):
            raise ValueError("The latest atlas run did not finish successfully")
    return rows


def transcode(paths, codec, filters, destination):
    command = ["ffmpeg", "-v", "error", "-xerror", "-f", "image2pipe", "-c:v", codec,
               "-i", "-", "-vf", filters, "-q:v", "5" if codec == "png" else "3", "-y", str(destination)]
    subprocess.run(command, check=True, input=b"".join(p.read_bytes() for p in paths))


def make_review(source, output):
    rows = read_capture(source)
    terminal = rows[PAIR[0]]["stage"]
    families = family_keys(terminal)
    sheet = f"E{terminal}.jpg"
    output.mkdir(parents=True, exist_ok=True)
    paths = [source / f"{key}.png" for key in rows]
    sizes = set()
    for path in paths:
        with path.open("rb") as f:
            sizes.add(struct.unpack(">II", f.read(24)[16:24]))
    if len(sizes) != 1:
        raise ValueError("All specimens must use the same viewport")
    width, height = sizes.pop()
    # Reconstruct PetWorld.Draw's portrait area. Use one fixed window across
    # every age and family so that the relative scale is never retouched.
    zoom = min(width / 390, height / 844)
    side = round(390 * zoom)
    x = (width - side) // 2
    y = round(height / 2 + (220 - 422) * zoom)
    size = min(side // 2 * 2, 432)
    with tempfile.TemporaryDirectory(dir=output) as tmp:
        temp = Path(tmp)
        transcode(paths, "png", f"crop={side}:{side}:{x}:{y},scale={size}:{size}:flags=lanczos", temp / "%03d.jpg")
        for i, key in enumerate(rows, 1):
            (temp / f"{i:03d}.jpg").rename(temp / f"{key}.jpg")
        transcode([temp / f"{key}.jpg" for key in families[3::4]], "mjpeg",
                  "scale=280:280:flags=lanczos,tile=4x3:padding=4:margin=4:color=0x081a25", temp / sheet)
        transcode([temp / f"{key}.jpg" for key in PAIR], "mjpeg",
                  "tile=2x1:padding=4:margin=4:color=0x081a25", temp / "pair.jpg")
        encoded = json.dumps(rows, separators=(",", ":")).replace("<", r"\u003c")
        video = FILM if (output / "evolution.mp4").is_file() else ""
        html = (PAGE.replace("__FILM__", video).replace("__FINAL__", str(terminal))
                .replace("__FAMILIES__", json.dumps(families)).replace("__DATA__", encoded))
        (temp / "review.html").write_text(html, encoding="utf-8")
        targets = output / "images"
        targets.mkdir(exist_ok=True)
        for file in temp.glob("*.jpg"):
            file.replace((output if file.name in (sheet, "pair.jpg") else targets) / file.name)
        (temp / "review.html").replace(output / "review.html")
    print(output / "review.html")


FILM = """<section id="film">
<h2>Cử chỉ của từng loài</h2>
<p>Chọn một loài để xem COghe ở E2, E5 và cách nó đáp lại khi được chạm ở E__FINAL__.</p>
<div class="viewer">
<video id="reel" src="evolution.mp4" controls playsinline preload="metadata" poster="images/family-00-E__FINAL__.jpg" aria-label="COghe ở ba mốc tiến hoá"></video>
<div id="chapters"></div>
</div>
</section>"""


PAGE = """<!doctype html>
<html lang="vi">
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>COghe · Hồ sơ tiến hoá</title>
<style>
:root{color-scheme:dark;--bg:#06141e;--panel:#102837;--line:#284656;--muted:#a8c4cd;--mint:#83f6d7;--ink:#f3fcff}
*{box-sizing:border-box}body{margin:0;background:radial-gradient(ellipse at 20% 0,#113543,transparent 58rem),var(--bg);color:var(--ink);font:16px/1.45 system-ui,-apple-system,sans-serif}
button,select{font:inherit;cursor:pointer;color:inherit;background:var(--panel);border:1px solid var(--line);border-radius:12px;padding:10px 15px}button:hover,select:hover{border-color:var(--mint)}:focus-visible{outline:3px solid var(--mint);outline-offset:2px}
main{max-width:1112px;margin:auto;padding:0 clamp(14px,4vw,42px) 5rem}nav,header,.tools,.top,.summary,.rail,.detail{display:flex;gap:12px;align-items:center}
header{padding:20px 0;border-bottom:1px solid var(--line);justify-content:space-between;flex-wrap:wrap}header strong{font-size:23px;letter-spacing:-.04em}
header small{margin-left:10px;font-weight:500;letter-spacing:0}small,p,.muted{color:var(--muted)}nav{gap:22px;font-size:14px}
a{color:var(--mint);text-decoration:none}a:hover{text-decoration:underline}section{margin-top:48px;scroll-margin-top:18px}
h1,h2,h3,p{margin:0}h1,h2{letter-spacing:-.033em;line-height:1.19}h1{font-size:clamp(29px,4.5vw,46px);max-width:800px}h2{font-size:clamp(25px,4vw,34px)}
p{max-width:75ch;margin:12px 0 22px}.kicker{font-size:12px;font-weight:750;letter-spacing:.13em;color:var(--mint);margin:0 0 10px}
.pair,.grid,.row,.head{display:grid;gap:12px}.pair{grid-template-columns:repeat(2,1fr);max-width:830px;margin:auto}.pair .tile img{max-height:384px;object-fit:contain;background:#0a1a25}
.tile{display:block;min-width:0;overflow:hidden;text-align:left;padding:0;border-radius:17px;position:relative;background:#0f2736;transition:border-color .14s}
.tile img{width:100%;height:auto;aspect-ratio:1;display:block}.copy{display:block;padding:10px 13px 13px}.copy b{display:block;font-size:19px;letter-spacing:-.02em}.copy small{display:block;margin-top:3px}.badge{position:absolute;top:9px;left:9px;background:#06141eda;border:1px solid #b2f4e74d;color:var(--mint);font:700 12px/1.2 ui-monospace,monospace;border-radius:20px;padding:6px 10px}
.summary{justify-content:center;flex-wrap:wrap;font-size:14px;margin:19px auto 0}.summary span{display:inline-flex;gap:6px;align-items:center}.dot{height:8px;width:8px;background:var(--tone);border-radius:50%}
details{max-width:720px;margin:16px auto;font-size:14px}summary{color:var(--mint);cursor:pointer;padding:8px}
table{width:100%;border-collapse:collapse;font-size:clamp(11px,2.6vw,15px);font-variant-numeric:tabular-nums}
td,th{padding:8px 0;border-bottom:1px solid var(--line)}th{color:var(--muted)}tr.common{background:#26454c50}
.viewer{display:grid;grid-template-columns:minmax(0,2fr) minmax(0,3fr);gap:20px;max-width:820px;margin:auto;align-items:center}
video{display:block;width:100%;aspect-ratio:1/2;border-radius:18px;background:#06141e}
#chapters{display:grid;gap:8px;grid-template-columns:repeat(3,minmax(0,1fr))}
#chapters button{font-size:14px;padding:0 0 5px;overflow:hidden}#chapters img{display:block;width:100%;aspect-ratio:1.18;object-fit:cover;margin-bottom:4px}
#chapters [aria-current=true]{color:var(--mint);border-color:var(--mint)}
@media(max-width:680px){.viewer{grid-template-columns:1fr}video{max-height:63vh;object-fit:contain}#chapters button{font-size:13px}}
#compare{text-align:center}#compare h1,#compare p{margin-left:auto;margin-right:auto}
.row,.head{grid-template-columns:minmax(113px,.72fr) repeat(4,1fr);align-items:center}.head{position:sticky;top:0;z-index:1;padding:12px 0;background:var(--bg);font-size:14px;color:var(--muted);font-weight:650;text-align:center}
.row{padding:10px 0;border-top:1px solid var(--line)}.row b{font-size:17px}.row small{display:block;font-size:12px;color:var(--mint)}
.tools{flex-wrap:wrap;margin:18px 0}.tools strong{margin-left:auto;color:var(--mint);font-variant-numeric:tabular-nums}
.grid{grid-template-columns:repeat(auto-fill,minmax(174px,1fr))}.grid .copy b{font-size:16px}.grid .copy small{font-size:12px}
dialog{width:min(800px,94vw);max-height:94vh;background:#0b202e;color:inherit;border:1px solid var(--line);border-radius:23px;padding:18px}
dialog::backdrop{background:#02090edb}.top,.rail{justify-content:space-between}.detail{margin-top:14px;gap:20px}.detail>img{width:51%;border-radius:16px}.detail>div{flex:1}
.rail{margin-top:17px;font-size:14px}.detail p{font-size:14px;margin:8px 0 16px}.stat{font-size:13px;display:grid;grid-template-columns:83px 1fr 35px;align-items:center;gap:9px;margin:11px 0}
.stat b{text-align:right}.track{height:7px;background:#1c3d4d;border-radius:9px;overflow:hidden}.track i{display:block;background:var(--tone);height:100%}
footer{border-top:1px solid var(--line);margin-top:36px;padding-top:18px;color:var(--muted);font-size:14px}
@media(max-width:680px){header{justify-content:center}section{margin-top:32px}.pair,.grid{gap:8px}.grid{grid-template-columns:1fr 1fr}.copy{padding:10px}.copy small{font-size:12px}.copy b{font-size:17px}.summary{gap:10px;font-size:13px}
.head,.row{grid-template-columns:repeat(4,1fr);gap:6px}.head>span:first-child{display:none}.row>div{grid-column:1/-1;display:flex;align-items:center;gap:8px}.row .tile{border-radius:9px}.detail{display:block}.detail>img{width:min(100%,300px);display:block;margin:0 auto 15px}.top h2{font-size:21px}.tools{gap:7px}.tools select{max-width:100%;font-size:14px}dialog{padding:13px}.rail{gap:5px}}
</style>
<main>
<header><strong>COghe <small>Hồ sơ tiến hoá</small></strong><nav><a href="#compare">So sánh</a><a href="#families">12 loài</a><a href="#pets">100 cá thể</a></nav></header>
<section id="compare">
<div class="kicker">THÍ NGHIỆM 01</div><h1>Thứ tự luyện tập thay đổi COghe thế nào?</h1>
<p>Cùng một COghe sơ sinh, cùng cách chăm sóc và cùng điểm số khi đạt E__FINAL__. Hãy xem điều gì xảy ra khi đổi thứ tự luyện Sức mạnh và Linh hoạt.</p>
<div class="pair" id="duo"></div><div class="summary" id="totals"></div>
<details><summary>Xem lịch sử điểm của hai nhánh</summary>
<table><thead><tr><th>Mốc</th><th>A · Titan</th><th>B · Leviathan</th></tr></thead><tbody id="path"></tbody></table>
<p>Các cột điểm lần lượt là Sức mạnh, Linh hoạt, Sáng tạo và Sức bền. Hàng tô nền đánh dấu những lần hai nhánh có cùng điểm.</p>
</details>
</section>
__FILM__
<section id="families"><div class="kicker">THÍ NGHIỆM 02</div><h2>Từ sơ sinh đến E__FINAL__</h2>
<p>Mỗi hàng ghi lại bốn mốc của cùng một cá thể. Chọn một ảnh để xem chỉ số, đặc điểm lai và món đồ chơi COghe nhớ ở thời điểm đó.</p>
<div class="head"><span>Loài tại E__FINAL__</span><span>E0</span><span>E2</span><span>E5</span><span>E__FINAL__</span></div><div id="familial"></div>
</section>
<section id="pets"><div class="kicker">THÍ NGHIỆM 03</div><h2>100 cá thể trưởng thành</h2>
<p>100 mã khởi tạo liên tiếp với các lịch luyện tập và chăm sóc khác nhau. Giữ cả những cá thể trông giống nhau để dễ đối chiếu. Đây là mẫu thử kỹ thuật, không đại diện cho tỉ lệ xuất hiện trong game.</p>
<div class="tools">
<select id="species" aria-label="Loài"><option value="">Tất cả loài</option></select>
<select id="hybrid" aria-label="Hướng lai"><option value="">Tất cả hướng lai</option></select>
<select id="mutation" aria-label="Đột biến"><option value="">Tất cả biến thể</option><option value="any">Có đột biến</option></select>
<button id="reset">Đặt lại</button><strong id="count" aria-live="polite"></strong>
</div>
<div id="samples" class="grid"></div>
</section>
<footer>Ảnh chụp trực tiếp từ Unity trên macOS, trong cùng buồng quan sát. Mọi ảnh dùng chung khung cắt. <a href="E__FINAL__.jpg">Mở ảnh tổng hợp 12 loài ở E__FINAL__</a>.</footer>
</main>
<dialog id="focus" aria-labelledby="subject">
<div class="top"><h2 id="subject"></h2><button id="dismiss" autofocus>Đóng</button></div>
<div class="detail"><img id="photo" alt=""><div id="info"></div></div>
<div class="rail"><button id="prev">‹ Trước</button><span id="rank"></span><button id="next">Sau ›</button></div>
</dialog>
<script>
const data=__DATA__;
const byId=id=>document.getElementById(id);
const pair=['pair-A','pair-B'], families=__FAMILIES__, terminal=__FINAL__;
const samples=Object.keys(data).filter(k=>k.startsWith('sample-')).sort();
const sports=['Sức mạnh','Linh hoạt','Sáng tạo','Sức bền'], ink=['#ffae89','#83f6d7','#dab6ff','#ffd288'];
const traits=['Không đột biến','Song sinh','Lõi phát sáng','Vệ tinh','Đảo ngược','Mô phỏng','Nhật thực'];
const toys=['Bóng quỹ đạo','Trống','Kèn','Bong bóng','Con quay','Hộp nhạc','Đèn lồng','Mực đôi','Ban nhạc'];
const nameOf=r=>r.stage===0?'COghe sơ sinh':r.name;
function tile(k,tag,desc) {
 const r=data[k], name=nameOf(r), alt=name+' · E'+r.stage;
 return `<button type="button" class="tile" data-key="${k}" aria-label="${tag} ${alt}"><img loading="lazy" src="images/${k}.jpg" alt="${alt}">${tag?`<span class="badge">${tag}</span>`:''}${desc?`<span class="copy"><b>${name}</b><small>${desc}</small></span>`:''}</button>`;
}
byId('duo').innerHTML=pair.map((k,i)=>tile(k,(i?'B':'A')+' · E'+terminal,i?'Linh hoạt rồi đến Sức mạnh':'Sức mạnh rồi đến Linh hoạt')).join('');
byId('totals').innerHTML=sports.map((s,i)=>`<span><i class="dot" style="--tone:${ink[i]}"></i>${s} <b>${data[pair[0]].scores[terminal][i]}</b></span>`).join('');
const scoresAt=a=>a.map((value,i)=>`<b style="color:${ink[i]}">${value}</b>`).join(' · ');
byId('path').innerHTML=data[pair[0]].scores.map((a,i)=>{
 const b=data[pair[1]].scores[i];
 return `<tr class="${a.every((v,j)=>v===b[j])?'common':''}"><th>E${i}</th><td>${scoresAt(a)}</td><td>${scoresAt(b)}</td></tr>`;
}).join('');
const options=(id,arr)=>arr.forEach((label,i)=>byId(id).add(new Option(label,i)));
options('species',families.filter(k=>data[k].stage===terminal).map(k=>data[k].name));
options('hybrid',sports);options('mutation',traits);
const reel=byId('reel');
if(reel){
 const chapters=byId('chapters');
 const length=130/30;
 chapters.innerHTML=families.filter(k=>data[k].stage===terminal).map(k=>
  `<button type="button"><img src="images/${k}.jpg" loading="lazy" alt="">${data[k].name}</button>`).join('');
 const list=Array.from(chapters.children);
 const active=()=>list.forEach((button,i)=>button.setAttribute('aria-current',String(i===Math.min(list.length-1,Math.floor(reel.currentTime/length)))));
 list.forEach((button,i)=>button.onclick=()=>{reel.currentTime=length*i;reel.play().catch(()=>{});active()});
 reel.addEventListener('timeupdate',active);active();
}
for(let i=0;i<families.length;i+=4){
 const group=families.slice(i,i+4);
 byId('familial').insertAdjacentHTML('beforeend',`<div class="row"><div><small>${String(i/4+1).padStart(2,'0')}</small><b>${data[group[3]].name}</b></div>${group.map(k=>tile(k,'','')).join('')}</div>`);
}
let current=[],position=0,filtered=[];
const filters=['species','hybrid','mutation'];
function update(){
 filtered=samples.filter(k=>filters.every(id=>{
  const v=byId(id).value;
  return v===''||(v==='any'?data[k][id]>0:data[k][id]===Number(v));
 }));
 byId('count').textContent=filtered.length+' / '+samples.length;
 byId('samples').innerHTML=filtered.map(k=>tile(k,'#'+k.slice(-3),data[k].mutation?traits[data[k].mutation]:'Lai '+sports[data[k].hybrid])).join('')||'<p>Không có mẫu phù hợp. Thử bỏ bớt bộ lọc.</p>';
}
filters.forEach(id=>byId(id).onchange=update);
byId('reset').onclick=()=>{filters.forEach(id=>byId(id).value='');update()};
update();
const modal=byId('focus');
function inspect(step){
 position=(position+step+current.length)%current.length;
 const k=current[position],r=data[k],s=r.scores.at(-1),peak=Math.max(...s,1);
 const label=k.startsWith('sample')?'#'+k.slice(-3):k.startsWith('pair')?'Nhánh '+k.slice(-1):data[k.split('-E')[0]+'-E'+terminal].name;
 byId('photo').src='images/'+k+'.jpg';byId('photo').alt=nameOf(r);
 byId('subject').textContent=nameOf(r)+' · E'+r.stage;
 byId('rank').textContent=(position+1)+' / '+current.length;
 const list=[r.hybrid>=0?'Lai '+sports[r.hybrid]:'',r.mutation?traits[r.mutation]:'',r.toy>=0?'Đồ chơi gắn bó · '+toys[r.toy]:''].filter(Boolean);
 byId('info').innerHTML=`<div class="kicker">${label}</div>`+
 sports.map((sport,i)=>`<div class="stat"><span>${sport}</span><div class="track"><i style="width:${100*s[i]/peak}%;--tone:${ink[i]}"></i></div><b>${s[i]}</b></div>`).join('')+
 `<p>${list.join('<br>')}</p>`+
 (r.stage>=2?`<small>Điểm tại E2 · ${r.scores[2].join(' / ')}</small>`:'');
 if(!modal.open)modal.showModal();
}
document.addEventListener('click',e=>{
 const tile=e.target.closest('[data-key]');if(!tile)return;
 const k=tile.dataset.key;current=pair.includes(k)?pair:families.includes(k)?families:filtered;
 position=current.indexOf(k);inspect(0);
});
byId('dismiss').onclick=()=>modal.close();byId('prev').onclick=()=>inspect(-1);byId('next').onclick=()=>inspect(1);
modal.addEventListener('keydown',e=>{if(e.key==='ArrowLeft')inspect(-1);if(e.key==='ArrowRight')inspect(1)});
</script>
</html>"""


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source", type=Path)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    make_review(args.source, args.output)
