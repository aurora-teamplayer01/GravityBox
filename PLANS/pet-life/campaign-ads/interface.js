'use strict';
const {wait,caps,gate,evolution,defaults,estimate}=ReviewAds;
const $=id=>document.getElementById(id);
const titles=['Glass House','Narrow Passage','Spring Room','Bank & Slide','Glass Well','Tailwind','Updraft','Twin Spires','Cargo Climb','Reactor Run','Last Grip','Switch Sides','Crane Lift','Rail Hop','Reverse Rail','Air Pocket','Deep Dive','Float Ferry','Siphon','High Tide'];
const rooms=[
 ['Làm quen với bật nhảy, nút và cửa. Giữ intro sạch.','Không đặt vật phẩm quảng cáo.'],
 ['Tập chúi qua khe hẹp, ưu tiên mũi tên hướng kéo.','Không đặt vật phẩm quảng cáo.'],
 ['Tập nối chốt và đệm nảy trước khi bé đói.','Không đặt vật phẩm quảng cáo.'],
 ['Nhìn trước điểm rơi để lướt qua khe. Dạy bằng vật phẩm cạnh bệ trước cú trượt.','Thử miễn phí 1 cú. Xen kẽ sớm nhất sau khi xong C04.'],
 ['Nhìn ký sinh bò ở đáy giếng rồi chọn đường né. Không thu phí viên thuốc.','Màng bảo vệ 1 lần miễn phí. Chỉ có một ký sinh.'],
 ['Quạt có pha gió mạnh và lặng, đèn quạt dự báo. Đáp trước quạt để quan sát.','Hỗ trợ hướng gió miễn phí khi làm quen.'],
 ['Hai ký sinh ở tuyến đổi tầng. Chọn bệ đứng trước khi gặp con đầu tiên.','Màng chặn 1 → 2 lần nếu còn đủ hai nguy cơ.'],
 ['Giữ đường hầm đổi tháp trống. Bố trí vật phẩm ở gờ chờ trước vách phải.','Màng 1 lần miễn phí. Không mời nâng khi chỉ còn một con.'],
 ['Bật từ phía phải để đẩy thùng sang trái. Dạy cách ngắm ở gờ trước thùng.','Thước ngắm va chạm 1 → 3 cú trong khu thùng.'],
 ['Kết hợp thùng, đệm nảy và gió. Cua máy tuần tra nhánh phụ bên trên, có chỗ chờ.','Thước ngắm 1 → 3 cú. Không đánh dấu lời giải.'],
 ['P13 · 3033,672. Bệ chờ trước vách phải P14. Dạy biểu tượng tăng thời gian bám.','Cộng 0,75 giây miễn phí cho dải kế tiếp.'],
 ['P14 · 472,998. Cần đổi bên trước dải cuối P15, vách trái.','Bám thêm 0,75 → 1,50 giây trên dải tiếp theo.'],
 ['P12 · 3112,268. Quan sát thân chuyển tải, đợi ray 4 nâng.','Xem trước vùng đáp 1 → 3 cú.'],
 ['P11 · 390,592. Cửa chớp mới ở lối phụ sau tay đòn khi bệ đã dừng.','Bám thêm 0,75 → 1,50 giây ở P12.'],
 ['P16 · 2467,1458. Đọc ray 5 trước khi bệ chuyển sang phải.','Vùng đáp 1 → 3 cú, không ngắm qua tường.'],
 ['P3 · 3129,634. Học nhận diện cá trước khi đi xuống P4.','Mồi sáng trì hoãn đàn cá 0,6 giây miễn phí.'],
 ['P10 · 2997,787. Xem trước ổ cá thứ hai trước khi lặn vào P12.','Mồi sáng → khiên đỡ 1 cú cắn và 1,2 giây rời vùng.'],
 ['P7 · 2394,116. Chờ ở hốc khí trước vách thứ hai. Sứa phồng xẹp ở nhánh sao.','Mồi sáng → khiên đỡ 1 cú cắn. Không che hốc khí.'],
 ['P5 · 2026,247. Từ hốc khí theo dòng hướng tới P6 và vùng cá thứ hai.','Thử khiên cá. Chỉ thử oxy riêng nếu có nhiều ca ngạt thật.'],
 ['P6 · 2909,122. Hốc khí trước P7, phối hợp van và dòng ngược.','Một khiên cá. Không bỏ chốt, không tự mở cửa mái.']
];
function buttonsActive(parent,match){for(const b of $(parent).querySelectorAll('button'))b.setAttribute('aria-pressed',!!match(b))}
for(const [n,title] of ['C01–05','C06–10','C11–15','C16–20'].entries()){
  const b=document.createElement('button');b.textContent=title;
  b.onclick=()=>{
    buttonsActive('roomGroups',v=>v===b);
    $('roomCards').innerHTML=rooms.slice(5*n,5*n+5).map(([a,z],i)=>{
      let r=5*n+i;
      return '<article><div class="over">C'+String(r+1).padStart(2,'0')+'</div><h3>'+titles[r]+'</h3><p>'+a+'</p><small>'+z+'</small></article>';
    }).join('');
  };$('roomGroups').appendChild(b);
}
$('roomGroups').lastElementChild.click();
let tab='booster',scene='fish',timer=null,stage=5,left=360,used=0,variant='wait',flow,videoStart=null;
const baseImage=$('shot').src;
const picture=k=>k==='fish'?baseImage:$('pictures').content.querySelector('[data-key='+k+']').src;
const adult=()=>$('adult').checked;
const available=()=>adult()&&$('supply').checked;
const forced=()=>adult()&&!$('noads').checked;
const btn=(key,txt,css='')=>'<button data-action="'+key+'" class="'+css+'">'+txt+'</button>';
const note=text=>{$('feedback').textContent=text};
function cancel(){clearTimeout(timer);clearInterval(timer);timer=null}
function overlay(body,dim=true,banner=false){
  cancel();$('overlay').innerHTML=body;$('overlay').className=dim?'dim':'';
  $('adslot').hidden=!(forced()&&banner);
}
const icon=path=>'<div class="orb"><svg viewBox="0 0 40 40" stroke="currentColor" fill="none" stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5"><path d="'+path+'"/></svg></div>';
const shape={fish:'M20 3L34 8V19Q32 31 20 37Q8 31 6 19V8ZM13 20L18 25L27 15',grip:'M10 32Q5 28 4 20Q4 16 8 18L12 22V9Q14 5 17 9V18V5Q20 1 23 5V18V8Q26 4 29 9V19V13Q32 9 35 14V24Q32 37 18 36Q12 36 10 32Z',evolve:'M20 4C10 4 5 21 7 28C9 38 31 38 33 28C35 21 30 4 20 4ZM8 24L15 21L18 25L24 17L31 19'};
function card(tag,title,text,buttons,ornament=''){
  overlay('<div class="pop">'+ornament+'<div class="tag">'+tag+'</div><h3>'+title+'</h3><p>'+text+'</p>'+buttons+'</div>');
}
function tagBox(label,body,buttons,show=true){
  overlay('<div class="badge"><b>'+label+'</b><p>'+body+'</p>'+buttons+'</div>',false,show);
}
function initial(){
  videoStart=null;cancel();buttonsActive('tabs',b=>b.dataset.tab===tab);
  $('shot').src=picture(tab==='booster'?scene:tab);
  $('shot').alt=tab==='booster'?(scene==='fish'?'Deep Dive':'Switch Sides'):tab==='inter'?'Kết quả phòng thử':'Hình thái minh hoạ';
  if(tab==='booster'){
    $('controls').innerHTML='<h3>Nhặt được vật phẩm trong lúc di chuyển</h3><p>Chọn phòng rồi bấm nhặt trên điện thoại mẫu. Cảnh nền minh hoạ nguy cơ, điểm nhận nằm ở bệ an toàn trước đó.</p><div class="row">'+btn('fish','C17 · Khiên cá')+btn('grip','C12 · Bám kính')+'</div><label><input id="instant" type="checkbox" '+(variant==='fast'?'checked':'')+'> So sánh bản B · bỏ chờ 5 giây</label>';
    buttonsActive('controls',b=>b.dataset.action===scene);
    $('instant').onchange=()=>{variant=$('instant').checked?'fast':'wait';initial()};
    tagBox(scene==='fish'?'C17 · Deep Dive':'C12 · Switch Sides',scene==='fish'?'Preview · Safe dock P10':'Preview · Safe dock P14',btn('pick','Collect boost','primary'));
    note('Collect boost mô phỏng nhặt rồi chủ động mở bảng tại bệ an toàn. Nếu có video, chỉ người chơi bấm xem mới mở video. Vùng banner chỉ minh hoạ bố cục.');
  }else if(tab==='inter'){
    flow={training:0,video:false,count:0,recent:false,pitched:false,paused:false};
    $('controls').innerHTML='<h3>Thử đếm lượt xen kẽ</h3><p>Bắt đầu sau C03. Bấm một hoặc nhiều kết quả bên dưới. Khi quảng cáo mẫu đang mở, thao tác trong khung điện thoại.</p><div class="row">'+btn('early','Thắng C01–03')+btn('win','Thắng C04+','primary')+btn('retry','Retry')+btn('train','Xong 1 bài tập')+btn('boost','Đã xem booster')+btn('gap','Qua 90s + đủ thao tác')+btn('clear','Đặt lại')+'</div>';
    counters('Thử thắng C04 để xem quảng cáo mẫu và lời mời Remove Ads đầu tiên.');
  }else{
    $('controls').innerHTML='<h3>Buồng tiến hoá</h3><p>Chọn mốc để thử. Mỗi lượt xem đủ trừ đúng 5 phút. Ảnh nền chỉ minh hoạ cá thể hiện tại, hình thái sắp tới được giữ kín.</p><div class="row"><select id="stage" aria-label="Chọn mốc">'+wait.slice(1).map((sec,i)=>'<option value="'+(i+1)+'">E'+(i+1)+' · '+fmt(sec)+'</option>').join('')+'</select>'+btn('advance','Tua 1 phút')+btn('finish','Tua hết')+btn('clear','Đặt lại')+'</div>';
    $('stage').value=stage;$('stage').onchange=e=>{stage=Number(e.target.value);initial()};
    left=wait[stage];used=0;showClock();
  }
}
function counters(text){
  flow.paused=false;tagBox('Session · Demo',flow.training+'/2 training wins · '+flow.count+'/4 interstitials','');
  note(text+' · '+flow.training+'/2 bài · '+flow.count+' lần xen kẽ.');
}
function pickup(){
  note('Phần cơ bản có hiệu lực ngay. Lời mời chỉ xuất hiện khi đã đứng an toàn. Chọn tiếp tục bất kỳ lúc nào.');
  if(!available()){result(false);return}
  const seconds=variant==='wait'?5:0;
  charging(seconds);
}
function charging(sec){
  let fish=scene==='fish';
  card('FREE BOOST ACTIVE',fish?'Glow lure · +0.6s':'Glass grip · +0.75s',
    fish?'Watch one ad for a shield against the next bite.':'Watch one ad to extend your next grip to +1.50s in total.',
    (sec?'<button disabled>Charging · '+sec+'s</button>':btn('watch','Watch 1 ad · Upgrade','primary'))+btn('keep','Play with free boost','quiet'),icon(shape[scene]));
  if(sec>0)timer=setTimeout(()=>charging(sec-1),1000);
  else note('Đã sẵn sàng. Không tự mở video. Bấm Watch 1 ad để thử hoặc tiếp tục với phần miễn phí.');
}
function result(upgraded){
  const fish=scene==='fish';
  tagBox(upgraded?(fish?'Shield ready':'Grip +1.50s'):(fish?'Glow lure +0.6s':'Grip +0.75s'),'Demo · Back to the same room',btn('clear','Try again','primary'));
  note(upgraded?'Mô phỏng đã nhận quà một lần. Vé này được miễn xen kẽ khi kết thúc.':
    (available()?'Vẫn giữ hỗ trợ cơ bản.':'Không có đề nghị xem quảng cáo. Nhận hỗ trợ cơ bản ngay.'));
}
function video(){
  if(!available())return;
  if(tab==='evolve')videoStart=Date.now();
  card('VIDEO MẪU · KHÔNG CÓ QUẢNG CÁO THẬT','Rewarded video','Chọn kết quả cần kiểm tra trong mô phỏng.',btn('grant','Đã xem đủ · earned','primary')+btn('skip','Đóng trước khi nhận thưởng','quiet'));
  note('Mô phỏng hai kết quả SDK. Không có giao dịch hoặc lượt xem thật.');
}
function fmt(s){return Math.floor(s/60)+':'+String(s%60).padStart(2,'0')}
function showClock(){
  const status=evolution(stage,left,used);
  if(!left){card('READY','E'+stage+' is ready','Your next form is a surprise.',btn('clear','Restart demo','primary'));note('Đã đủ thời gian. Chờ người chơi chọn xem nghi thức, không tự phát quảng cáo.');return}
  card('EVOLVING · E'+stage,'<div id="clock" class="clock">'+fmt(left)+'</div>','You can leave. The timer keeps running.',
    ((status.ready&&available())?btn('watch','Watch 1 ad · −5 min','primary'):'')+btn('finish','Demo · Finish wait','quiet'),icon(shape.evolve));
  note('E'+stage+' · Chờ '+fmt(wait[stage])+' · Đã nhận '+used+'/'+caps[stage]+' lượt rút ngắn. '+(!available()?'Video không khả dụng.':left<300?'Còn dưới 5 phút nên ẩn video.':'Mỗi video giảm 300 giây.'));
  const until=Date.now()+left*1000;
  timer=setInterval(()=>{
    const prior=left;
    left=Math.max(0,Math.ceil((until-Date.now())/1000));
    if(left===0||prior>=300&&left<300){showClock();return}
    $('clock').textContent=fmt(left);
  },200);
}
function doAction(action){
  if(action==='clear'){initial();return}
  if(tab==='inter'){
    if(action==='close'){
      if(!flow.pitched&&forced()){
        flow.pitched=true;
        card('ONE-TIME PURCHASE','Remove Ads','Remove banners and interstitials permanently. Rewarded videos stay optional.',
          btn('buy','Preview · $2.99','primary')+btn('decline','Not now','quiet'));
        note('Chỉ hiện sau lần xen kẽ đầu tiên đã hiển thị và đóng. Đây là giá giả định. Không mở thanh toán.');
      }else counters('Đã đóng xen kẽ. Không nhắc mua lại.');
      return;
    }
    if(action==='buy'||action==='decline'){
      if(action==='buy')$('noads').checked=true;
      counters(action==='buy'?'Đã mô phỏng mua. Không còn banner hoặc xen kẽ.':'Đã bỏ qua. Không hỏi lại trong lần mô phỏng này.');return;
    }
    if(flow.paused)return;
    if(action==='boost'&&!available()){note('Video không khả dụng.');return}
    const event=gate({...flow,adult:adult(),removed:!forced(),fill:$('supply').checked},action);
    flow=event.state;
    if(event.show){
      flow.paused=true;
      card('QUẢNG CÁO MÔ PHỎNG','Interstitial #'+flow.count,'Quà chơi đã được lưu trước khi hiển thị.',btn('close','Đóng quảng cáo mẫu','primary'));note(event.reason);
    }else counters(event.reason);return;
  }
  if(action==='watch'){video();return}
  if(tab==='booster'){
    if(['fish','grip'].includes(action)){scene=action;initial()}
    else if(action==='pick')pickup();
    else {result(action==='grant'); if(action==='skip')note('Đã đóng sớm. Giữ quà cơ bản và miễn xen kẽ trong vé này vì đã hiện video.');}
    return;
  }
  if(videoStart!==null){
    if(!['grant','skip'].includes(action))return;
    left=Math.max(0,left-Math.floor((Date.now()-videoStart)/1000));videoStart=null;
    if(action==='grant'){left=Math.max(0,left-300);used++}
  }
  if(action==='advance')left=Math.max(0,left-60);
  if(action==='finish')left=0;
  showClock();
}
$('tabs').onclick=e=>{if(e.target.dataset.tab){tab=e.target.dataset.tab;initial()}};
for(const key of ['overlay','controls'])$(key).onclick=e=>{if(e.target.dataset.action)doAction(e.target.dataset.action)};
for(const id of ['adult','noads','supply'])$(id).onchange=initial;
initial();

const fields = {};
const fieldGroups=[
  ['Người chơi và cơ hội',[
    ['dau','DAU',1e8],['adult','DAU đủ điều kiện ads (%)'],['rooms','Vé C04+ / ngày hợp lệ',30],['safe','Có điểm nhặt an toàn (%)'],['accept','Chọn xem khi có đề nghị (%)'],['ready','Có sẵn video (%)']]],
  ['Doanh thu video',[
    ['show','Hiện được sau đồng ý (%)'],['earned','Xem đủ để cấp quà (%)'],['rewardCPM','eCPM video ($)',500],['evo','Cơ hội tiến hoá / ngày hợp lệ',3],['skip','Chọn giảm thời gian (%)']]],
  ['Quảng cáo bắt buộc',[
    ['win','Vé C04+ thắng (%)'],['training','Bài luyện xong / ngày hợp lệ',30],['pass','Cơ hội qua lọc và hiện (%)'],['interCPM','eCPM xen kẽ ($)',500],['exempt','Có Remove Ads / Club (%)'],['banner','Lượt hiện banner / ngày',100],['bannerCPM','eCPM banner ($)',500]]]
];
function bound(v){return Math.max(0,Math.min(Number(v.max),Number(v.value)||0))}
for(const [i,[title,rows]] of fieldGroups.entries()){
  const section=document.createElement('details');section.open=i===0;
  section.innerHTML='<summary>'+title+'</summary>';
  $('fields').appendChild(section);
  for(const [key,label,max=100] of rows){
    const line=document.createElement('label');line.className='field';line.textContent=label;
    const entry=document.createElement('input');entry.type='number';entry.min=0;entry.max=max;entry.step='any';entry.id='v-'+key;entry.value=defaults[key];
    entry.oninput=render;entry.onchange=()=>{entry.value=bound(entry);render()};
    fields[key]=entry;line.appendChild(entry);section.appendChild(line);
  }
}
const dollars=n=>n.toLocaleString('en-US',{style:'currency',currency:'USD'});
const count=n=>Math.round(n).toLocaleString('en-US');
function render(){
  const p=Object.fromEntries(Object.entries(fields).map(([k,input])=>[k,bound(input)]));
  const t=estimate(p);
  const bars=Object.entries({boost:'Booster',speed:'Tiến hoá',inter:'Campaign',train:'Training',banner:'Banner'}).map(([key,desc])=>
    '<div class="bar"><span>'+desc+'</span><i><em style="width:'+(t.total?100*t[key]/t.total:0)+'%;background:'+
    (['boost','speed'].includes(key)?'#6cebc9':'#8dc4ed')+'"></em></i><b>'+dollars(t[key])+'</b></div>').join('');
  const threshold=t.rateAtParity===null||t.rateAtParity>100?'Không thể vượt tổng xen kẽ với các giả định hiện tại.':'Tỷ lệ chọn xem để booster ngang doanh thu của cả hai vị trí xen kẽ là <b>'+t.rateAtParity.toFixed(1)+'%</b>.';
  $('totals').innerHTML='<div class="amount">'+dollars(t.total)+'</div><small>Video tự chọn màu xanh ngọc · Xen kẽ và banner màu xanh lam</small>'+bars+
    '<div class="funnel"><b>'+count(t.eligible)+' vé C04+ trong 30 ngày</b><p>'+count(t.offer)+' đề nghị hợp lệ → '+count(t.yes)+' chọn xem → '+count(t.videos)+' lượt hiển thị → '+count(t.grants)+' lượt cấp quà.</p>'+
    '<p>Trừ '+dollars(t.displaced)+' xen kẽ được miễn, booster tăng thêm <b>'+dollars(t.delta)+'</b> so với cùng mô hình không có booster.</p><p>'+threshold+'</p></div>'+
    '<p style="font-size:13px;margin-top:13px">Ước lượng theo trung bình. Tỷ lệ hiện xen kẽ đã gộp giới hạn thời gian, số lần và tình trạng có quảng cáo. Chưa tính phần mất đi do nghỉ giữa các vé, số người quay lại hay chênh lệch xác suất thắng sau khi có booster.</p>';
}
$('reset').onclick=()=>{for(const [k,v] of Object.entries(fields))v.value=defaults[k];render()};
render();
