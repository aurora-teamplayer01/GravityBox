'use strict';
const {cases,paths,calculate}=PetPlan;
const el=id=>document.getElementById(id);
const money=x=>x.toLocaleString('en-US',{style:'currency',currency:'USD',maximumFractionDigits:2});
const qty=x=>Math.round(x).toLocaleString('en-US');
const stories={
  'Chơi miễn phí':[
   ['NGÀY 1','Bé mực đầu tiên','Chơi Glass House, cho ăn, tắm, chơi với bé. E1 và E2 được lưu thành cặp ảnh. Không có quảng cáo, nút mua hay đồng hồ đếm ngược.'],
   ['TỪ E2','Dấu ấn tuần','Hoàn thành ba việc ở những phòng đã mở. Tắm sạch, thắng một bài luyện, lấy sao trong Campaign. Nhận phông ảnh kèm hoạt cảnh bé đập tay.'],
   ['TỪ E3','Trang trí theo cách riêng','Dùng 8 Drops dư mua khung đầu tiên. Nếu thiếu thì để dành. Có thể quay lại sau và vẫn giữ toàn bộ ảnh, mực, hình dạng và quà đã mở.']],
  'Người lớn · Album':[
   ['TỪ NGÀY 2 · SAU E2','Thử ánh sáng mới','Chủ động mở Studio. Chọn cảnh Thủy cung để xem bản thử trên chính cá thể đang nuôi. Có thể quay về cảnh miễn phí ngay.'],
   ['TUỲ CHỌN','Mượn hoặc sở hữu','Một video mở cảnh trong 10 phút. Mua một lần với giá dự kiến 3,99 USD để giữ cảnh, một lời chào và một kiểu khung. Không có quảng cáo thì luôn còn cảnh miễn phí.'],
   ['KẾT QUẢ','Lưu khoảnh khắc','Xuất ảnh trước và sau tiến hoá không có logo quảng cáo. Ảnh đã lưu vẫn nguyên vẹn khi hết lượt mượn. Mỗi phông có bố cục cho sừng, đuôi và xúc tu.']],
  'Trẻ em · Gia đình':[
   ['DƯỚI 18 HOẶC CHƯA RÕ','Chơi trọn vẹn','Không gọi SDK quảng cáo hoặc phân tích. Không có video, xen kẽ hay nút thúc mua trong vòng chơi. Album và tuyến nhiệm vụ miễn phí vẫn hoạt động.'],
   ['KHU VỰC PHỤ HUYNH','Khu vực mua riêng','Chỉ khi bản phát hành cho phép. Người lớn chủ động qua cổng phụ huynh trong Cài đặt, xem rõ món vĩnh viễn, giá và nút khôi phục.'],
   ['ĐỔI MÁY','Giữ quyền mua','Khôi phục gói vĩnh viễn bằng tài khoản cùng cửa hàng. Hệ thống sao lưu cá thể riêng cần được thử trước khi bán. Không dùng quyền mua để mở theo dõi cho trẻ.']],
  'Người nuôi lâu dài':[
   ['E6–E10','Dáng mới, cử chỉ mới','Bé có sừng húc bóng đèn, bé có xúc tu vẫy chào. Động tác gốc mở theo hình thái. Phông và khung chỉ bổ sung cách ghi lại cử chỉ.'],
   ['SAU E10','Một bộ sưu tập sống','Mỗi tuần có thử thách cũ theo cách mới và một ảnh bộ sưu tập. Thử tự đặt kỷ lục sạch ký sinh hoặc tìm đường lấy đủ sao. Không cần sinh thêm pet.'],
   ['KHI ĐỦ NỘI DUNG','Studio Club dự kiến 3,99 USD/tháng','Mỗi tháng có cảnh, tư thế và bố cục ảnh mới. Có thể huỷ gia hạn. Hết kỳ vẫn giữ ảnh và món đã mua riêng, bé giữ nguyên hình dáng và thành tích.']]
};
function choose(container,k){
  for(const button of el(container).querySelectorAll('button')) button.setAttribute('aria-pressed',button.dataset.key===k);
}
function buttons(id,dict,fn) {
  for(const [key,title] of Object.entries(dict)) {
    const b=document.createElement('button');
    b.textContent=title;b.dataset.key=key;
    b.onclick=()=>{choose(id,key);fn(key)};
    el(id).appendChild(b);
  }
}
buttons('players',Object.fromEntries(Object.keys(stories).map(k=>[k,k])),key=>{
  el('story').innerHTML=stories[key].map(([step,title,body])=>'<article><b class="tag">'+step+'</b><h3>'+title+'</h3><p>'+body+'</p></article>').join('');
});
el('players').firstElementChild.click();
el('wallet').innerHTML=[[2,1,10,10,10],[3,2,24,16,8],[4,6,53,25,1],[5,11,102,44,0],[6,19,166,59,22],[7,30,254,97,31],[8,45,377,125,24],[9,65,540,188,32],[10,90,746,254,38]].map(row=>'<tr><td>E'+row.join('</td><td>')+'</td></tr>').join('');
const groups=[
 ['Người chơi', [['dau','DAU',0,1e8],['stick','DAU / MAU (%)',3.34],['ads','DAU có thể xem ads (%)'],['shop','MAU có thể mua (%)']]],
 ['Gói trang trí & phí',[['buyers','Có mua trong tháng (%)'],['basket','USD mỗi người mua',0,500],['fee','Phí store (%)'],['refunds','Hoàn tiền của store (%)']]],
 ['Tần suất & giá quảng cáo', ['reward','banner','inter'].flatMap((k,i)=>{const name=['Video','Banner','Xen kẽ'][i];return [[k+'Rate',name+' · cơ hội/ngày',0,[2,1,1][i]],[k+'Fill',name+' · hiển thị (%)'],[k+'E',name+' · eCPM ($)',0,1000]]})],
 ['Bỏ quảng cáo & thuê bao', [['exempt','Đã miễn ads bắt buộc (%)'],['reach','Còn thấy ads / tháng (%)'],['remove','Mua bỏ quảng cáo (%)'],['removePrice','Giá bỏ quảng cáo ($)',0,1000],['members','Kỳ Club / MAU đủ điều kiện (%)'],['clubPrice','Giá Club ($)',0,1000],['cannibal','Giảm doanh số gói lẻ (%)']]],
 ['Chi phí 30 ngày', [['ops','Vận hành chung ($)',0,1e8],['ua','Thu hút người chơi ($)',0,1e8],['clubCost','Sản xuất cho Club ($)',0,1e8]]]
];
const names={reward:'Video tự chọn',inter:'Xen kẽ',banner:'Banner',remove:'Remove Ads',club:'Studio Club'};
const fields={}, toggles={};
for(const [i,[title,rows]] of groups.entries()){
  const parent=document.createElement('details');parent.open=i===0;
  parent.innerHTML='<summary>'+title+'</summary>';
  el('groups').appendChild(parent);
  for(const [key,caption,min=0,max=100] of rows){
    const field=document.createElement('label');field.className='field';field.textContent=caption;
    const input=document.createElement('input');input.type='number';input.step='any';input.min=min;input.max=max;input.id='v-'+key;
    fields[key]=input;
    field.appendChild(input);parent.appendChild(field);
    input.oninput=()=>{choose('presets','');render()};
    input.onchange=()=>{input.value=safe(input);render()};
  }
}
for(const [key,caption] of Object.entries(names)){
  const label=document.createElement('label');label.className='chip';
  const box=document.createElement('input');box.type='checkbox';box.onchange=render;
  toggles[key]=box;label.append(box,caption);el('toggles').appendChild(label);
}
function safe(input){return Math.max(+input.min,Math.min(+input.max,Number(input.value)||0))}
const pathTitles={shop:'01 · Chỉ gói trang trí',start:'02 · Thêm video tự chọn',ads:'03 · Thêm banner, xen kẽ và Remove Ads',all:'04 · Thêm Studio Club'};
function loadPath(k){
  for(const [key,value] of Object.entries(paths[k]))toggles[key].checked=value;
  render();
}
function render(){
  const p=Object.fromEntries(Object.entries(fields).map(([k,v])=>[k,safe(v)]));
  toggles.remove.disabled=!toggles.banner.checked&&!toggles.inter.checked;
  if(toggles.remove.disabled)toggles.remove.checked=false;
  const path=Object.fromEntries(Object.entries(toggles).map(([k,v])=>[k,v.checked]));
  const t=calculate(p,path);
  const cell=(label,value,klass='')=>'<div class="num"><small>'+label+'</small><strong class="'+klass+'">'+value+'</strong></div>';
  el('summary').innerHTML='<div class="nums">'+cell('Thu về / 30 ngày',money(t.net))+cell('Chi phí nhập',money(t.costs))+cell('Còn sau chi phí',money(t.result),t.result<0?'negative':'positive')+'</div>'+
   '<p class="muted">'+qty(t.mau)+' MAU · '+qty(t.audience)+' DAU hợp lệ cho ads · '+qty(t.store)+' MAU đủ điều kiện mua</p>';
  el('bars').innerHTML=['art','reward','banner','inter','remove','club'].map(k=>{
    const amount=t.lines[k];
    return '<div class="bar '+(k==='club'?'sub':['reward','banner','inter'].includes(k)?'ad':'')+'"><span>'+(names[k]||'Gói trang trí')+'</span><div><i style="width:'+(t.net?amount/t.net*100:0)+'%"></i></div><b>'+money(amount)+'</b></div>';
  }).join('');
  const full=calculate(p,paths.all);
  el('note').innerHTML='<p><strong>'+qty(t.impressions.reward)+'</strong> lượt hiện video, <strong>'+qty(t.impressions.banner)+'</strong> banner và <strong>'+qty(t.impressions.inter)+'</strong> lượt xen kẽ trong 30 ngày.</p>'+
    '<p>Ước tính <strong>'+qty(t.orders)+'</strong> khách trang trí trước khi tính thay thế, '+qty(t.removals)+' giao dịch bỏ quảng cáo và '+qty(t.members)+' kỳ Club.</p>'+
    '<p>Thu / DAU / ngày <strong>$'+t.arpdau.toFixed(5)+'</strong>. DAU để bù chi phí đã nhập <strong>'+(t.breakEven===null?'chưa xác định':qty(t.breakEven))+'</strong>.</p>'+
    '<p>Nếu mở Club theo phương án 04, cần <strong>'+(full.clubThreshold===null?'xem lại giá và phí':qty(full.clubThreshold)+' kỳ trả phí')+'</strong> để bù chi phí riêng và doanh thu gói lẻ mất đi. Dự tính có '+qty(full.members)+' kỳ.</p>';
  el('compare').innerHTML=Object.entries(paths).map(([k,combination])=>{
    const a=calculate(p,combination);
    const active=Object.keys(path).every(f=>path[f]===combination[f]);
    return '<tr class="'+(active?'active':'')+'"><td><button data-path="'+k+'">'+pathTitles[k]+'</button></td><td>'+money(a.ads)+'</td><td>'+money(a.iap)+'</td><td>'+money(a.net)+'</td><td class="'+(a.result<0?'negative':'positive')+'">'+money(a.result)+'</td></tr>';
  }).join('');
}
el('compare').onclick=e=>{if(e.target.dataset.path)loadPath(e.target.dataset.path)};
buttons('presets',{low:'Thận trọng',mid:'Cơ sở',high:'Thuận lợi'},k=>{
  for(const [key,value] of Object.entries(cases[k]))fields[key].value=value;
  render();
});
el('reset').onclick=()=>{
  el('presets').children[1].click();loadPath('start');
};
el('reset').click();
