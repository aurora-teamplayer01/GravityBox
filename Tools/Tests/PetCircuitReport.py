"""Đối chiếu thao tác trên macOS và xuất báo cáo luyện tập.

Chạy PetPlayer.sh với all, ranks, orbit, toys, roam, wash, intro, intro-tablet,
circuit-film và relay-film trước. Có thể thêm kết quả kiểm thử mô hình, ví dụ
bash Tools/Tests/PetLife.sh > Artifacts/PetLifeRuns/test-PetLife.txt.
"""
import html
from pathlib import Path
import re
import subprocess

root = Path(__file__).resolve().parents[2]
runs = root/'Artifacts/PetLifeRuns'
dest = root/'Docs/Verification/COghePetLife/OrbitTraining'
dest.mkdir(parents=True, exist_ok=True)
proof = []
sizes = (7, 10, 7, 7)
names = ('Sức mạnh', 'Linh hoạt', 'Sáng tạo', 'Sức bền')
rooms = (1, 5, 6, 13, 4, 11, 18)
plates = {}
logs = {}


def trace(name, passed):
    if name not in logs:
        log = (runs/(name+'.log')).read_text()
        if re.search(r'PET_(SLIME_)?FAIL|Exception:|Shader error|is missing!|Assertion failed', log):
            raise ValueError('Player báo lỗi ở '+name)
        status = re.findall('^PET_'+passed+r'_PASS.*', log, re.M)
        if not status:
            raise ValueError('Chưa có lượt đạt yêu cầu ở '+name)
        proof.append(name+'   '+status[-1].replace(str(runs)+'/', ''))
        logs[name] = log
    return logs[name]


def read(regular, glass, rank):
    rows = [[None]*n for n in sizes]
    def add(s, i, n):
        if not 0<=s<len(sizes) or not 1<=i<=sizes[s] or rows[s][i-1] is not None:
            raise ValueError('Bài ngoài danh sách hoặc bị lặp '+str((s,i,n)))
        rows[s][i-1] = n
    for m in re.findall(r'PET_DRILL skill=(\d+) lesson=(\d+) inputs=(\d+) misses=(\d+) rank=(\d+)', trace(regular,'LESSONS')):
        s,i,n,misses,r = map(int,m)
        if r!=rank or misses or (s==1 and i<8):
            raise ValueError('Sai hạng hoặc có thao tác hụt '+str(m))
        add(s,i,n)
    log = trace(glass,'SLIME')
    order = re.findall(r'PET_SLIME_OPEN S(\d+) lesson=(\d+)', log)
    if order != [(str(room),str(i)) for i,room in enumerate(rooms)]:
        raise ValueError('Sai thứ tự phòng kính ở '+glass)
    tracking = re.findall(r'^PET_CAMERA lesson=(\d+) frames=(\d+) aim=(\d+) x=([\d.]+) y=([\d.]+)',log,re.M)
    if [int(rec[0]) for rec in tracking]!=list(range(1,8)) or any(int(rec[2])<2 for rec in tracking):
        raise ValueError('Thiếu kiểm tra camera ở '+glass)
    proof.append(f'PET_CAMERA_PASS {glass}   {sum(int(rec[1]) for rec in tracking)} frames, '
                 f'{sum(int(rec[2]) for rec in tracking)} aiming, '
                 f'Narrow Passage X={tracking[1][3]} m, Glass Well Y={tracking[4][4]} m')
    # Công tắc kích hoạt khi các hạt chạm mặt kính. Một cú bật có thể
    # chạm nhiều công tắc, nên chỉ đếm các lần phóng thực trong nhật ký.
    for m in re.findall(r'PET_GLASS_PATH lesson=(\d+) launches=(\d+) pads=(\d+)', log):
        i,launch,pads = map(int,m)
        if (not 1<=i<=len(rooms) or launch<2 or (pads==0)!=(rooms[i-1]==5)
                or plates.get(i,pads)!=pads):
            raise ValueError('Sai đường đi hoặc số công tắc '+glass+' '+str(m))
        plates[i]=pads
        add(1,i,launch)
        proof.append(f'  S{rooms[i-1]:02}   {launch} lần bật · {pads} công tắc')
    for k,row in enumerate(rows):
        # Đường giải vật lý không đặt số lần bật bắt buộc. Giữ kiểm tra
        # tăng dần trong từng nhóm bài có số thao tác xác định.
        fixed = row[len(rooms):] if k==1 else row
        if None in row or row[0]<2 or any(x>=y for x,y in zip(fixed,fixed[1:])):
            raise ValueError(f'{regular} / {glass}: {names[k]} {row}')
        if k==1:
            for i,(x,y) in enumerate(zip(row,row[1:]),1):
                if x>=y:
                    proof.append(f'  Lưu ý · đường mẫu bài {i} → {i+1} có {x} → {y} thao tác')
        proof.append(f'{names[k]:12}   '+ ' '.join(map(str,row)))
    proof.append('PET_PATH_PASS 31/31   '+regular+' + '+glass+'\n')
    return rows


base = read('lessons','slime',1)
adult = read('lessons','adult-slime',1)
high = read('master-lessons','master-route-slime',5)
read('adult-lessons','mix-route-slime',5)
for scenario,test in [('orbit-checks','ORBIT'),('tablet-orbit-checks','ORBIT'),('roam-checks','ROAM'),
                      ('toy-checks','TOY'),('wash-checks','WASH'),('slow-wash-checks','WASH'),
                      ('glass-story','CONTACT'),('glass-story-skip','CONTACT'),('story','STORY'),
                      ('miss-gallery-slime','GLASS'),('training-tour','TOUR'),('circuit-reel','ACT'),
                      ('relay-reel-slime','SLIME')]:
    trace(scenario,test)
proof.append(subprocess.check_output(['sh','Tools/Tests/PetStarRoutes.sh'],cwd=root,text=True).strip())
reel=logs['circuit-reel']
start=int(re.search(r'^ACT_START lesson-1-10 (\d+)',reel,re.M)[1])
if not re.search(r'^ACT_CUE \d+ game_win ',reel[reel.index('ACT_START lesson-1-10 '):],re.M):
    raise ValueError('Thiếu lượt đáp cuối trong Slipstream')
subprocess.run(['ffmpeg','-v','error','-y','-ss',str(start/30),'-i',dest/'Circuit.mp4',
                '-c:v','libx264','-crf','17','-pix_fmt','yuv420p','-c:a','aac','-b:a','160k',
                '-movflags','+faststart',dest/'Candy.mp4'],check=True)
for test in ('PetLife','PetGlassIntro','PetGestures'):
    f = runs/('test-'+test+'.txt')
    if f.exists():
        proof.extend(line for line in f.read_text().splitlines() if 'PASS' in line or 'solves' in line)

table = (root/'Studies/PetLife/Assets/Training/README.md').read_text()
rows = re.findall(r'^\| (\d)/(\d) \| (.*?) \| (\d+) \| (.*?) \|',table,re.M)
if [(int(a),int(b)) for a,b,*_ in rows] != [(s,i) for s,n in enumerate(sizes) for i in range(n)]:
    raise ValueError('Thiếu hồ sơ bài tập hoặc sai thứ tự')
images = dest/'shots'
images.mkdir(exist_ok=True)


def frame(path, label):
    src = runs/(path+'.png')
    if path.startswith(('slime/view-', 'lessons/summit-', 'lessons/candy-')):
        if 'PET_SCREEN '+src.stem+' ' not in logs[src.parent.name]:
            raise ValueError('Chưa ghi hình trong lượt chạy này '+path)
    image = images/(path.split('/')[-1]+'.jpg')
    if not image.exists() or src.stat().st_mtime>image.stat().st_mtime:
        subprocess.run(['ffmpeg','-loglevel','error','-y','-i',src,'-pix_fmt','yuvj444p','-q:v','2',image],check=True)
    title = html.escape(label)
    url = 'shots/'+image.name
    return f'<a href="{url}" title="{title}"><img loading="lazy" src="{url}" alt="{title}"></a>'


def card(path,label,detail=''):
    return '<article>'+frame(path,label)+'<h3>'+html.escape(label)+'</h3><p>'+html.escape(detail)+'</p></article>'


def view(i):
    return f'slime/view-{rooms[i]}-{(base[1][i]+1)//2}'


content = []
for i in range(7,10):
    title = next(title for a,b,title,*_ in rows if a=='1' and int(b)==i)
    content.append(card(f'lessons/summit-{i}',title,'Ngắm bục cuối.'))
    content.append(card(f'lessons/candy-{i}',title,'COghe nhận kẹo khi đáp trúng.'))
content.append('</div><h2>Một vòng quanh E9</h2><p>Kéo thanh xoay để nhìn COghe từ mọi phía. Chạm giữa thanh để trở về chính diện.</p><div class="grid">')
for angle in (0,90,180,270):
    content.append(card('orbit-checks/E9-Home-'+str(angle),'E9 · '+str(angle)+'°'))
content.append('</div><h2>Tắm nước ấm</h2><div class="grid">')
for pic,label in [('soak','Ngâm'), ('pass-0-40','Xoa xà phòng'),('pass-1-40','Xả bọt'),('pass-2-40','Lau khô')]:
    content.append(card('wash-checks/'+pic,label))
content.append('</div>')
for s,name in enumerate(names):
    strip = ' → '.join(str(x) if x==y else f'{min(x,y)}–{max(x,y)}'
                       for x,y in zip(base[s],adult[s]))
    content.append(f'<section id="s{s}"><small>0{s+1} / 04</small><h2>{name}</h2><p>Hạng 1 · {strip} thao tác</p><div class="grid">')
    for a,b,title,level,detail in rows:
        if int(a)!=s:
            continue
        i = int(b)
        n = base[s][i]
        if s==1 and i<len(rooms):
            pic=view(i)
            mechanism=f'{plates[i+1]} công tắc' if plates[i+1] else '3 khe hẹp'
            detail=re.sub(r'^\d+(?:–\d+)? lượt\.\s*','',detail)
            detail=f'{n} lần bật trong đường mẫu · {mechanism}. '+detail
        else:
            match = re.match(r'^(\d+)(?:–(\d+))? lượt\.',detail)
            if not match or not all(int(match[1])<=k<=int(match[2] or match[1]) for k in (n, adult[s][i])):
                raise ValueError('Hồ sơ khác đường giải của bài '+title)
            pic=f'lessons/play-{s}-{i}'
        content.append(card(pic,f'{i+1:02}  {title}',detail))
    content.append('</div></section>')
(dest/'checks.txt').write_text('\n'.join(proof)+'\n')
print('\n'.join(proof))

page = """<!doctype html>
<html lang="vi"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>COghe Lab · Bốn môn luyện tập</title>
<style>
*{box-sizing:border-box}body{margin:0;color:#edf9f7;background:radial-gradient(ellipse at top left,#134456,transparent 900px),#081921;font:16px/1.5 system-ui}
main{max-width:1140px;margin:auto;padding:44px 4vw 80px}
h1,h2,h3,p{margin:0}h1{font-size:clamp(38px,6vw,72px);line-height:1.06;letter-spacing:-.045em;margin:12px 0 20px}
small,a{color:#87f5dc}small{letter-spacing:.15em;font-weight:700}p{color:#c0d5db;margin:8px 0;max-width:70ch}
nav,.videos,.grid{display:grid;gap:20px;grid-template-columns:repeat(4,minmax(0,1fr))}
nav{margin:26px 0 30px;gap:10px}nav a{padding:12px;text-align:center;border-radius:18px;background:#183740;text-decoration:none;font-weight:650}
.videos{grid-template-columns:repeat(2,minmax(0,1fr));max-width:740px;gap:30px}
video{display:block;width:100%;max-height:64vh;border-radius:20px;background:#04141b;margin:16px 0}
section{padding:48px 0 4px}h2{margin-top:16px;font-size:30px;letter-spacing:-.025em}h3{font-size:17px;line-height:1.3;margin:12px 0 4px}
.grid{padding:15px 0}.climb{grid-template-columns:repeat(6,minmax(0,1fr));gap:12px}.grid p{font-size:14px;line-height:1.55}img{width:100%;display:block;border-radius:18px;border:1px solid #33505b}a:hover{filter:brightness(1.15)}
footer{padding-top:44px}b{color:white}
@media(max-width:990px){.climb{grid-template-columns:repeat(2,minmax(0,1fr));max-width:540px}}
@media(max-width:690px){.grid,nav{grid-template-columns:repeat(2,minmax(0,1fr));gap:14px}.videos{grid-template-columns:1fr}}
</style>
<main><small>COGHE LAB &nbsp; / &nbsp; PET LIFE &nbsp; · &nbsp; UNITY MACOS</small>
<h1>Bật qua phòng kính<br>Leo tới bục kẹo</h1>
<p>Kéo ngược hướng muốn bay rồi thả. Camera đi theo COghe. Trong phòng có công tắc, đưa COghe chạm từng công tắc theo thứ tự để mở cửa. Ở Narrow Passage, tìm đường lách qua ba khe kính.</p>
<nav><a href="#s0">Sức mạnh</a><a href="#s1">Linh hoạt</a><a href="#s2">Sáng tạo</a><a href="#s3">Sức bền</a></nav>
<div class="videos"><div><h3>01 · Spring Room</h3>
<video controls playsinline preload="metadata" poster="shots/SPRING_POSTER.jpg" src="Spring.mp4"></video>
<p>Phòng kính thứ ba. Quan sát hướng nảy khi COghe chạm đệm và vị trí công tắc tiếp theo.</p></div>
<div><h3>02 · Slipstream</h3>
<video controls playsinline preload="metadata" poster="shots/summit-9.jpg" src="Candy.mp4"></video>
<p>Theo COghe qua 13 bục đến viên kẹo trên đỉnh. <a href="Circuit.mp4">Xem cả lượt chăm sóc và tập bốn môn</a></p></div></div>
<h2>Bục cuối và phần thưởng</h2><p>Nhắm vị trí bệ khi COghe đáp xuống. Hai bài sau còn cần bay qua ngôi sao. Chạm ảnh để xem rõ từng bước.</p>
<div class="grid climb">"""
page = page.replace('SPRING_POSTER',Path(view(2)).name)
page += '\n'.join(content)
page += """<footer><b>Cách đếm</b><p>Ảnh và phim ghi từ Unity trên macOS với đầu vào mô phỏng. Bảy phòng kính chỉ đếm các lần COghe bật đi. Chạm công tắc, nảy trên đệm hoặc bay theo gió không cộng thêm thao tác. Các bài còn lại đếm lần chạm hoặc kéo trong đường giải không mắc lỗi. Khoảng số thể hiện chênh lệch giữa hai lượt kiểm tra hạng 1. Người chơi có thể tìm đường ngắn hơn. Chưa đo độ khó cảm nhận với người chơi thực.</p>
<a href="checks.txt">Kết quả kiểm tra</a> · <a href="../../../../Studies/PetLife/Assets/Training/README.md">Hồ sơ bài tập</a> · <a href="#">Lên đầu</a></footer></main></html>"""
(dest/'review.html').write_text(page)
