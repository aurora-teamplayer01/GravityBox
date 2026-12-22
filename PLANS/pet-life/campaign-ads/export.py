"""Make a single, offline approval copy. Requires Python Markdown 3.7 or later."""
from base64 import b64encode
from html import escape
from pathlib import Path
import re
import sys

import markdown

here = Path(__file__).resolve().parent
out = Path(sys.argv[1]) if len(sys.argv) > 1 else here.parents[2]/'Artifacts/PetRevenue/COghe-Campaign-Ads.html'
out.parent.mkdir(exist_ok=True, parents=True)
read = lambda name: (here/name).read_text(encoding='utf-8')

def inline_image(m):
    data = b64encode((here/m.group(1)).read_bytes()).decode('ascii')
    return f'src="data:image/png;base64,{data}"'

def local_link(m):
    url, label = m.groups()
    if url.startswith('https://'):
        return m.group(0)
    if url.endswith('wallet.csv'):
        return '<a download="wallet.csv" href="data:text/csv;base64,'+csv+'">'+label+'</a>'
    if url.startswith('index.html'):
        return '<a href="#'+('cash' if '#' in url else 'flow')+'">'+label+'</a>'
    # The shareable copy should not depend on or expose an absolute workstation path.
    return label+' <span class="source">('+escape(url)+')</span>'

csv = b64encode((here/'../monetization/wallet.csv').read_bytes()).decode('ascii')
html = read('index.html')
html = html.replace('<link rel="stylesheet" href="lab.css">','<style>'+read('lab.css')+'</style>')
html = re.sub(r'src="([^"]+\.png)"',inline_image,html)
for script in ['lab.js','interface.js']:
    html = html.replace(f'<script src="{script}"></script>','<script>'+read(script)+'</script>')
html = html.replace('href="wallet.csv"','download="wallet.csv" href="data:text/csv;base64,'+csv+'"')
html = html.replace('PLAN.md','#plan')

parts = re.split(r'^## ',read('PLAN.md'),flags=re.MULTILINE)
titles = []
sections = []
for i,part in enumerate(parts[1:],1):
    title, text = part.split('\n',1)
    body = markdown.markdown(text,extensions=['tables','sane_lists'])
    body = re.sub(r'<a href="([^"]+)">(.+?)</a>',local_link,body)
    body = body.replace('<table>','<div class="scroll"><table>').replace('</table>', '</table></div>')
    titles.append(f'<a href="#p{i}">{escape(title)}</a>')
    sections.append(f'<details id="p{i}"'+(' open' if i==1 else '')+'><summary>'+escape(title)+'</summary>'+body+
                    '<p><a href="#plan">Về mục lục ↑</a></p></details>')
assert len(titles)==8
extra = """
<style>
#contents{display:grid;grid-template-columns:1fr 1fr;gap:6px 20px;margin:20px 0;font-size:15px}
#contents a{color:#b6e5ff}
#plan summary{cursor:pointer} #plan details{background:#112937;border:1px solid #264a58;padding:17px;border-radius:14px;scroll-margin-top:25px;line-height:1.66}
#plan h3{color:#fcce88;margin:28px 0 12px}
#plan summary{font-weight:680;font-size:17px;color:#e8f5ff}
#plan details[open] summary{color:var(--bright)}
#plan .scroll{overflow:auto;margin:18px 0}#plan table{font-size:14px;width:100%;min-width:740px;white-space:normal}
#plan th,#plan td{text-align:left!important;vertical-align:top;padding:12px;min-width:105px}
#plan td:first-child{font-weight:620;color:#daf7f8}
#plan tbody tr:nth-child(odd){background:#0d1e2b}
#plan li{margin:8px 0;font-size:15px;color:#c3d8e6}
#plan details p{font-size:15px;margin:13px 0} #plan details table{border-collapse:collapse} #plan td,#plan th{border-bottom:1px solid #2e4e62}
#plan .source,code{font-size:12px;color:var(--dim);overflow-wrap:anywhere}
#plan a{overflow-wrap:anywhere}
#plan strong{color:#effaff}
@media(max-width:700px){#contents{grid-template-columns:1fr}#plan ol,#plan ul{padding-left:20px}}
</style>
<section id="plan"><div class="eyebrow">04 &nbsp; / &nbsp; 22.12.2026</div>
<h2>Thiết kế, quy tắc và kiểm thử</h2><p>Chọn một mục để đọc. Các đường dẫn mã nguồn được ghi theo thư mục trong dự án.</p>
<div id="contents">""" + ''.join(titles) + '</div>' + ''.join(sections) + """
</section>
<script>
function expandPlan(){
  if(!/^#p[0-9]+$/.test(location.hash))return;
  const target=document.getElementById(location.hash.slice(1));
  if(target){target.open=true;target.scrollIntoView()}
}
window.addEventListener('hashchange',expandPlan);
window.addEventListener('load',expandPlan);
</script>
"""
html = html.replace('</main>',extra+'</main>')
out.write_text(html,encoding='utf-8')
print(out, out.stat().st_size,'bytes')
