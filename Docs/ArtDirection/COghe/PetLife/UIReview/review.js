const items={
 Home:['Home','Giữ vị trí quen tay, dùng thanh ngang cho 4 nhu cầu. Vẫn có khá nhiều nút cùng lúc.','Đưa bé lại gần, để bé nói điều đang cần. Campaign có nút riêng, Train và Evolve vẫn chạm một lần.','Hiện đủ bốn chỉ số và phòng kế tiếp. Hợp người thích tối ưu, nhưng cần đọc nhiều hơn.','<strong>Chọn B cho Home.</strong> Bé là điểm nhìn đầu tiên. Người mới thấy ngay nên cho ăn, người quay lại có thể vào Campaign bằng một chạm. Chạm tên bé để xem số chi tiết.'],
 Kitchen2:['Cho ăn','Sáu món cùng một khay. Giá và điểm no nằm thành hai phần riêng.','Phóng to ba món có thể dùng ngay. Món khoá lùi xuống thành hàng gọn.','Giữ các mốc mở món và số tài nguyên trên nền tối.','<strong>Ưu tiên B.</strong> Tách món đang dùng được và món chờ mở. Ví nằm cạnh thanh no, không chen vào khay đồ ăn. Dấu xoay mở thao tác xoay phòng.'],
 Bath:['Tắm','Giữ bố cục gốc và hiển thị đủ bốn bước trong một khay.','Chỉ nhấn mạnh dụng cụ hiện tại và một hành động tiếp theo.','Theo dõi rõ bước nào đang thực hiện khi đang dùng dụng cụ.','<strong>Giữ nút xoay riêng cho phòng tắm.</strong> Dùng dải bốn bước để đỡ phải nhớ thứ tự. Thao tác quanh COghe dành cho xà phòng, vòi sen và khăn.'],
 Mint:['Ink Lab','Hiện tên cả 12 màu. Nhanh tìm theo tên nhưng dễ chật.','Chọn giọt màu lớn. Đầu khay chỉ ghi tên và chất liệu của màu đang chọn.','Khay tối, viền sáng và dấu chọn trắng. Các màu đậm cần đường viền rõ.','<strong>Chọn B cho thao tác tiêm.</strong> Hiện tên khi chạm, đọc tên qua trợ năng và giữ dấu chọn riêng cho màu đang dùng. Bốn ô My mix biểu thị màu đã tiêm.'],
 Train2:['Training','Giữ bộ bốn tranh. Tên hệ và tên trò thành hai dòng.','Bốn hàng có hình và tên chỉ số lớn. Dễ chọn hệ, tranh nhỏ hơn.','Bốn thẻ nền tối với tên hệ nổi trực tiếp dưới tranh.','<strong>Chọn A cho Training.</strong> Giữ tranh, ghi rõ Strength, Agility, Creativity, Endurance trước tên trò. Dòng hao sạch 0–3 là hệ quả của lượt chơi, không phải điều kiện tham gia.'],
 Map:['Campaign','Giữ danh sách, ưu tiên phòng đang mở. Các tên phòng vẫn quen thuộc.','Thẻ lớn cho phòng tiếp theo. Các bài đã qua và sắp mở chia thành hai nhóm.','Có số phòng, thưởng XP, trạng thái và dấu khoá trên một nền ổn định.','<strong>Chọn C cho Campaign.</strong> Đưa phòng được đề xuất lên đầu, chỉ ghi lý do khoá kế tiếp một lần. Chạm một phòng khác để xem yêu cầu riêng của nó.'],
 Evolve2:['Tiến hoá','Giữ hình trứng, tách phần chi phí và việc cần làm.','Một mục tiêu và một nút lớn. Đưa lý do thiếu ngày vào ngay dòng tiến trình.','Chi phí và số ngày nằm cùng một bảng, dễ so khi kiểm tra điều kiện.','<strong>Giữ sự bất ngờ.</strong> Bảng tiến hoá chỉ mô tả điều kiện và việc tiếp theo. Hình dạng E3 vẫn được giữ kín cho đến lúc nở.']
}
const names=['Men sứ','COghe là trung tâm','Trạm nghiên cứu']
const audit=[
 ['Gold','Home · Dễ chạm nhầm','Nút pha màu và hồ sơ chồng vùng chạm 14 × 48. Nhiều viền, bóng và cung ngắn làm mắt phải dò. Chia vùng chạm trước khi làm lại hình.'],
 ['Mint','Ink Lab · 12 dòng chữ nhỏ','Tên từng lọ và tên màu đã pha chỉ cỡ 11–12. Tên đang chọn lại lặp phía trên. Dành diện tích cho giọt màu và dấu chọn.'],
 ['Kitchen2','Chăm sóc · Quá nhiều lời nhắc','Tên phòng, thanh no, 360° và hướng dẫn xếp bốn tầng. Thu xoay vào một nút, đặt chỉ số và ví cùng hàng.'],
 ['Bath','Phòng tắm · Chưa thấy thứ tự','Có cả quay về ở góc trái và Back home dưới cùng. Dùng khoảng trống đó cho các bước ngâm, xoa, xả, lau.'],
 ['Train2','Training · Trò nào tăng gì?','Ba thẻ ghi tên trò, một thẻ ghi tên chỉ số. Ở bản mở đầu, số tài nguyên trắng trên nền kính sáng rất khó đọc.'],
 ['Map','Campaign · Phòng tiếp theo','Dòng hướng dẫn hoàn thành phòng trước lặp ở nhiều hàng. Tách phòng đang chơi thành mục chính, giữ giá và XP trong tầm nhìn.'],
 ['Evolve2','Tiến hoá · Điều còn thiếu','Trứng và nút đi ngủ đang có thứ bậc tốt. Cung tím khó ước lượng. Ghi rõ số ngày đã đạt trên cùng thang đo.'],
 ['Settings','Cài đặt · Trạng thái','Sound và Reduced motion đang giống nút chuyển trang. Dùng công tắc có chữ On hoặc Off, tách thông tin tài khoản khỏi điều khiển.']
]
const by=id=>document.getElementById(id)
const variants=['a','b','c']
let view='Home',gold=true,focusMode=-1
function fit(){document.querySelectorAll('.frame').forEach(el=>el.style.setProperty('--s',el.getBoundingClientRect().width/390))}
function draw(){
 let data=items[view], pic=view==='Home'&&gold?'Gold':view
 by('tags').innerHTML='<div class="selector">'+(view==='Home'?[true,false].map((g,k)=>`<button type="button" aria-pressed="${gold===g}" data-ink="${k}"><i class="dot ${g?'gold':''}"></i>${g?'Pha vàng':'Mực đen'}</button>`).join(''):'')+(focusMode>=0?'<button class="back" data-focus="-1">← Cả ba mẫu</button>':'<button class="back" data-focus="'+(view==="Map"?2:view==="Train2"?0:1)+'">So với bản gốc</button>')+'</div>'
 by('pages').innerHTML=Object.keys(items).map(k=>`<button data-view="${k}" aria-pressed="${k===view}">${items[k][0]}</button>`).join('')
 const cur=`<article class="choice"><a href="shots/current-${pic}.png" class="mhead"><span>Hiện tại · Unity</span>${ico('ArrowUpRight')}</a><div class="frame"><img class="original" src="shots/current-${pic}.png" alt="Ảnh gốc Unity"></div><p>Mở ảnh gốc để xem các nét ở 860 × 1864 px.</p></article>`
 by('stage').className=focusMode<0?'':'focus'
 by('stage').innerHTML=(focusMode<0?'':cur)+variants.map((v,i)=>focusMode>=0&&i!==focusMode?'':`<article class="choice"><button type="button" class="mhead" data-focus="${focusMode<0?i:-1}" title="${focusMode<0?'Đối chiếu với bản gốc':'Trở về cả ba mẫu'}"><span><strong class="${(view==='Map'?2:view==='Train2'?0:1)===i?'fav':''}">${v.toUpperCase()}</strong> ${names[i]}</span>${ico(focusMode<0?'Expand':'X')}</button><div class="frame">${mockup(view,v,gold)}<button class="zoom" aria-label="Đối chiếu ${names[i]}" data-focus="${focusMode<0?i:-1}"></button></div><p>${data[i+1]}</p></article>`).join('')
 by('verdict').innerHTML=data[4]
 fit()
}
by('audit').innerHTML=audit.map(([pic,title,note])=>`<article><a href="shots/current-${pic}.png"><img loading="lazy" alt="${title}" src="shots/current-${pic}.png"></a><div><h3>${title}</h3><p>${note}</p></div></article>`).join('')
document.addEventListener('click',e=>{
 let b=e.target.closest('button')
 if(!b)return
 let d=b.dataset
 if(d.view)view=d.view
 if(d.ink!=null)gold=d.ink==='0'
 if(d.focus!=null)focusMode=Number(d.focus)
 draw()
 if(innerWidth<=740 && (d.focus!=null || d.view))by('pages').scrollIntoView({block:'start'})
})
window.addEventListener('resize',fit)
document.addEventListener('keydown',e=>{if(e.key==='Escape'){focusMode=-1;draw()}})
draw()
