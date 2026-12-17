'use strict';
const el=id=>document.getElementById(id);
const canvas=el('rig'), c=canvas.getContext('2d');
const files=['e1-e3.png','e4-e6.png','e7-e9.png'];
const steps=[],legend=['32 lõi','8 râu đèn','8 gân vây','8 gân mở màng','8 tua đáy'];
const palette=['#ffcb78','#76fcee','#77c1fa','#ce98ff','#ff9978'];
let stage=3,gym=false,sim,dx=0,dy=0,vx=0,vy=0,tx=0,ty=0,drag=null,raf=0,last=0,end=0;
c.scale(2,2);
function line(points,color,width=1){
  c.strokeStyle=color;c.lineWidth=width;c.lineJoin='round';c.lineCap='round';c.beginPath();
  for(let i=0;i<points.length;i++)c[i?'lineTo':'moveTo'](points[i][0],points[i][1]);
  c.stroke();
}
function dot(x,y,r,color){
  c.beginPath();c.arc(x,y,r,0,2*Math.PI);c.fillStyle=color;c.fill();
}
function draw(){
  c.clearRect(0,0,640,420);
  for(let x=20;x<=620;x+=30)line([[x,18],[x,390]],'#90d8ed0c');
  for(let y=30;y<=390;y+=30)line([[20,y],[620,y]],'#90d8ed0c');
  const {core,chains}=sim;
  // Soft translucent membrane between two dynamic spars at the advanced stages.
  for(let i=0;i<2 && chains.length===8;i++){
    const a=chains[2+i].p,b=chains[4+i].p;
    c.beginPath();
    for(const v of a)c.lineTo(v.x,v.y);
    for(let j=4;j>=0;j--)c.lineTo(b[j].x,b[j].y);
    c.closePath();c.fillStyle='#4fffd820';c.fill();
    for(let j=1;j<=4;j++)line([[a[j].x,a[j].y],[b[j].x,b[j].y]],'#8af8ed38');
  }
  for(const [a,b] of Abyss.bonds) line([core[a],core[b]],'#e2b56a59',1.5);
  for(const [x,y,z] of core){
    dot(x,y,10,'#ffa34a17');dot(x,y,5.7+z*.65,'#201c17');
    dot(x,y,4.5+z*.65,z>0?'#ffde94':'#d6964d');
  }
  for(const {color,p} of chains){
    let near=core[0];
    const dist=v=>Math.hypot(v[0]-p[0].x,v[1]-p[0].y);
    for(const v of core)if(dist(v)<dist(near))near=v;
    c.setLineDash([3,5]);line([near,[p[0].x,p[0].y]],'#c6f8ff88',1.5);c.setLineDash([]);
    const xy=p.map(v=>[v.x,v.y]);
    line(xy,color+'25',11);line(xy,color,2.2);
    for(let i=0;i<=4;i++){
      const v=p[i];dot(v.x,v.y,i===0?5.5:7.4,color);
      dot(v.x,v.y,i===0?3.9:6,'#071c23');
      if(i>0)dot(v.x,v.y,4.7,color);
    }
  }
}
function tick(){
  vx=(vx+(tx-dx)*.12)*.78;vy=(vy+(ty-dy)*.12)*.78;
  dx+=vx;dy+=vy;sim.step(dx,dy);
}
function animate(now){
  if(!last)last=now-17;
  last=Math.max(now-80,last);
  while(now-last>=1000/60){tick();last+=1000/60}
  draw();raf=0;
  if(now<end)raf=requestAnimationFrame(animate);
}
function start(){end=performance.now()+1600;if(!raf){last=0;raf=requestAnimationFrame(animate)}}
function loadStage(value){
  stage=value;sim=Abyss.create(stage,gym);drag=null;dx=dy=vx=vy=tx=ty=0;
  const [name,lv,day,desc]=Abyss.stages[stage], n=sim.chains.length;
  steps.forEach((b,i)=>b.setAttribute('aria-pressed',String(i===stage)));
  el('home').setAttribute('aria-pressed',String(!gym));el('gym').setAttribute('aria-pressed',String(gym));
  el('age').textContent='E'+stage+'  /  Lv '+lv+'  /  '+(stage===0?'Mới nở':stage===1?'Mục tiêu ≤ 10 phút':'Ngày '+day+' · lịch mẫu');
  el('name').textContent=name;el('story').textContent=desc;
  const file=stage?files[Math.floor((stage-1)/3)]:'../a-abyss-first.png';
  const art=el('art');art.href=file;art.setAttribute('aria-label','Mở tranh '+name);
  art.style.backgroundImage='url('+file+')';art.style.backgroundSize=stage?'300% auto':'cover';
  art.style.backgroundPosition=stage?((stage-1)%3*50)+'% center':'center 52%';
  el('total').textContent=32+n*4+' điểm';
  el('legend').replaceChildren();
  for(let i=0;i<=n/2;i++){
    const mark=document.createElement('span');mark.style.setProperty('--dot',palette[i]);
    mark.textContent=legend[i];el('legend').appendChild(mark);
  }
  el('mode').textContent=gym?'Giữ 32 hạt chịu lực ở mọi giai đoạn. Vây và tua xếp gọn theo thân. Không để râu đèn mắc vào khe hoặc tính vào điều kiện thắng.':
    n===0?'Râu và tua ngắn đi theo độ nghiêng của thân. Ánh đèn, đốm má và nếp da chưa cần hạt riêng.':
    n===4?'Bốn chuỗi, mỗi chuỗi 4 điểm. Hai râu đèn và hai vây có thể nảy trễ hơn thân. Hàm dọc mở bằng hai mép da.':
    'Tám chuỗi, mỗi chuỗi 4 điểm. Hai gân bổ sung đỡ màng, hai tua đáy cuộn riêng. Có thể khép hoặc bung vòm mà vẫn giữ nguyên số điểm.';
  draw();
}
Abyss.stages.forEach((entry,i)=>{
  const b=document.createElement('button');b.textContent='E'+i;b.title=entry[0];b.onclick=()=>loadStage(i);
  steps.push(b);el('steps').appendChild(b);
});
files.forEach((file,i)=>{
  const image=document.createElement('img');image.src=file;
  image.alt='Ba kỳ liên tiếp từ E'+(i*3+1)+' tới E'+(i*3+3);
  const a=document.createElement('a');a.href=file;a.target='_blank';a.rel='noopener';a.appendChild(image);el('sheet').appendChild(a);
  const row=document.createElement('div');row.className='labels';
  for(let j=1;j<=3;j++){
    const id=i*3+j,b=document.createElement('a');b.textContent='E'+id+' · '+Abyss.stages[id][0];b.href='#steps';
    b.onclick=()=>loadStage(id);row.appendChild(b);
  }
  el('sheet').appendChild(row);
});
el('gym').onclick=()=>{gym=true;loadStage(stage)};
el('home').onclick=()=>{gym=false;loadStage(stage)};
el('bounce').onclick=()=>{tx=ty=0;vx=11;vy=-13;start()};
canvas.onpointerdown=e=>{
 if(drag)return;
 drag={id:e.pointerId,x:e.clientX,y:e.clientY};canvas.setPointerCapture(e.pointerId);
};
canvas.onpointermove=e=>{
 if(!drag||drag.id!==e.pointerId)return;
 const scale=640/canvas.clientWidth;
 tx=Math.max(-36,Math.min(36,(e.clientX-drag.x)*scale));
 ty=Math.max(-34,Math.min(22,(e.clientY-drag.y)*scale));start();
};
canvas.onlostpointercapture=canvas.onpointerup=canvas.onpointercancel=e=>{
 if(!drag||drag.id!==e.pointerId)return;
 drag=null;tx=ty=0;start();
};
loadStage(3);
