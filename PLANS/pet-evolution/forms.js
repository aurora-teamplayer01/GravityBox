// Offline visual shorthand. No textures, network, device IDs, game data or Unity dependencies.
'use strict';
const $=id=>document.getElementById(id);
const {traits,stat,lines,hybrids}=petModel;
const samples=[[76,8,8,8],[8,76,8,8],[8,8,76,8],[8,8,8,76],[25,25,25,25]];
for(const key of Object.keys(hybrids).sort()) samples.push([0,1,2,3].map(i=>key.includes(String(i))?42:8));
let seed=317, mono=false, dye=0, serial=0;
const pal=['#ff886f','#5ee6cd','#ffc95d','#b696ff','#74cfff'];
const elem=(tag,attrs,inside='')=>'<'+tag+' '+attrs+'>'+inside+'</'+tag+'>';
const shape=(d,c)=>elem('path','d="'+d+'" fill="'+c+'"');
const oval=(x,y,rx,ry,c)=>elem('ellipse','cx="'+x+'" cy="'+y+'" rx="'+rx+'" ry="'+ry+'" fill="'+c+'"');
const line=(d,c,w)=>elem('path','d="'+d+'" fill="none" stroke="'+c+'" stroke-linecap="round" stroke-width="'+w+'"');
function sketch(t,stage,identity=seed) {
  const id='j'+(++serial),k=stage?t.key:'', has=i=>k.includes(String(i)), bal=k==='all';
  let x=Math.imul(identity,2654435761)>>>0;const rand=()=>((x=(Math.imul(x,1664525)+1013904223)>>>0)/4294967296);
  const A=rand(),B=rand(),C=rand(),D=rand(),F=rand();
  const primary=stage===0?1:bal?4:t.order[0], second=stage===0?4:bal?1:t.order[1];
  const ink='#13172b', dark='#0d0d21', hue=pal[dye?dye-1:primary], glint=pal[second];
  const body=mono?ink:'url(#'+id+')', color=mono?ink:hue;
  const age=stage===0?0:stage===1?.44:stage===3?.72:stage===6?.9:1;
  const scale=.72+age*.27, W=72+age*(has(0)?25:has(1)?-7:has(2)?11:0)+32*(A-.5);
  const H=74+age*(has(3)?19:has(2)?9:has(0)?-6:2)+33*(B-.5);
  let rear='',skin='',face='';
  for(const s of [-1,1]){
    const mirror=v=>elem('g','transform="scale('+s+' 1)"',v);
    const v=s>0?C:D;
    const height=Math.min(160,H+22+37*v);
    const tx=21+v*42+age*(has(3)?8:0);
    const antenna='M 18 '+(15-H)+' Q '+(5+v*42)+' '+(-height-8)+' '+tx+' '+(-height+9);
    rear+=mirror(line(antenna,ink,5.5)+oval(tx,-height+9,6+2*age,6+2*age,ink)+oval(tx,-height+8,3.4,3.4,color));
    let parts='';
    if(has(0)){
      parts+=shape('M 25 -44 Q 90 -56 88 -122 Q 122 -73 79 -18Z',color);
      parts+=shape('M 89 -98 Q 97 -74 69 -49 L 90 -60 Z',ink);
      parts+=shape('M 35 22 Q 76 -59 102 -39 C 120 -27 110 6 131 21 Q 153 56 117 61 L 66 61 Q 34 56 35 22',body);
      parts+=line('M 101 -13 Q 107 13 120 23',color,7);
      if(stage>=3)parts+=shape('M 80 40 L 99 14 L 104 26 L 117 16 L 131 42 L 118 31 L 109 49 L 100 35 Z',color);
      if(stage>=6)parts+=shape('M 100 -22 L 125 -53 L 122 -13 L 142 -20 L 126 21Z',body);
    }
    if(has(1)){
      parts+=shape('M 36 18 Q 89 38 137 6 L 118 26 L 169 8 Q 132 67 65 43Z',body);
      if(stage>=3)parts+=shape('M 67 -19 L 153 -74 L 124 -46 L 165 -52 L 96 3Z',color);
      const tip=-52-86*v;
      parts+=shape('M 38 -22 C 75 -32 121 '+tip+' '+(136+18*F)+' '+tip+' Q '+(115+45*v)+' -18 69 2 L 43 36 Z',body);
      parts+=line('M 66 -12 Q 104 -40 '+(117+18*F)+' '+(tip+25),color,6);
      if(stage>=3)parts+=shape('M 45 7 Q 92 2 135 -36 Q 121 14 57 26 Z',body);
    }
    if(has(2)){
      const layers=stage>=6?3:stage>=3?2:1;
      for(let i=0;i<layers;i++){
        const cx=73+i*17,cy=-49+i*24;
        parts+=shape('M '+(cx-24)+' '+cy+' l 25 -65 10 35 22 -12 -15 67 Z',color);
        parts+=oval(cx,cy,29-i*2,47-i*4,body)+line('M '+(cx+1)+' '+(cy-28)+' q 18 12 8 40',color,5);
      }
      parts+=shape('M 42 21 Q 109 -29 128 18 Q 158 77 56 54Z',body);
    }
    if(has(3)){
      parts+=line('M 8 30 C 94 94 158 -2 105 -20 C 79 -30 74 12 107 3',ink,18)+line('M 32 40 Q 99 81 122 13',color,4);
      if(stage>=3)parts+=line('M 11 44 Q 78 98 128 45 Q 159 12 164 49',ink,9);
      const y=-85-53*v;
      parts+=line('M 34 -40 Q 107 -57 84 '+y,ink,12)+oval(84,y,16,16,body)+oval(84,y,10,10,color);
      if(stage>=3)parts+=line('M 85 -76 Q 115 -78 118 -100',ink,7)+oval(118,-100,10,10,ink)+oval(118,-100,5,5,color);
    }
    if(bal){
      parts+=shape('M 30 8 Q 129 -82 93 -21 Q 160 25 83 43 Q 74 82 30 48 Z',body);
      parts+=oval(91,14,13,9,color);
      if(stage>=3)parts+=line('M 6 -50 C 19 -151 145 -69 93 -15',ink,9)+line('M 25 -91 Q 62 -122 92 -79',color,5);
    }
    if(stage>=6 && (has(3)||bal)){
      const a=(has(1)?-36:has(3)?-52:-24)+60*(v-.5);
      parts+=line('M 43 27 C 108 '+(33+45*C)+' 158 30 153 '+a,ink,6)+oval(153,a,7+v*6,8+v*5,ink)+oval(153,a,4+v*4,5+v*4,color);
    }
    if(stage>=10){
      parts+=line('M 36 -35 Q 44 -127 60 -142',ink,7)+oval(60,-142,10,10,ink)+oval(60,-142,6,6,color);
      parts+=line('M 55 39 Q 136 84 167 24',ink,5)+oval(167,24,9,9,ink)+oval(167,24,5,5,color);
    }
    rear+=mirror(elem('g','transform="scale('+((.54+.46*age)*(.84+.23*F))+' '+((.52+.48*age)*(.79+.26*v))+')"',parts));
  }
  skin+=shape('M 0 '+(-H)+' C '+W*.85+' '+(-H-4)+' '+W*.78+' -10 '+W+' 5 C '+(W+30)+' 33 '+(W+5)+' 63 '+W*.54+' 59 Q 0 70 '+(-W*.54)+' 59 C '+(-W-12)+' 64 '+(-W-24)+' 35 '+(-W)+' 5 C '+(-W*.8)+' -17 '+(-W*.85)+' '+(-H+5)+' 0 '+(-H),body);
  if(!mono){
    skin+=line('M '+(-W*.58)+' '+(-H*.54)+' Q '+(-W*.4)+' '+(-H*.89)+' -6 '+(-H*.86),'#ffffff60',7);
    skin+=oval(4,-H*.87,4,3,'#ffffff70');
    for(let i=0;i<3+Math.round(3*age);i++)skin+=oval((i%2?1:-1)*(34+rand()*13),16+rand()*21,2+rand()*3,2+rand()*2,i%2?glint:hue);
    const m=F>.5?-1:1;
    skin+=oval(m*14,40,7,4,hue)+oval(m*25,37,3.5,3.5,hue);
    if(stage>=3)skin+=line('M -36 46 Q 0 63 36 46',hue,4);
    for(const s of [-1,1]){
      const cx=s*(19+2*A);
      face+=oval(cx,-13,20,23,dark)+oval(cx,-13,18.1,21,'#fffefa')+oval(cx+2,-12,11.8,15,dark)+oval(cx-1,-18,4,4,'white')+oval(cx+5,-9,1.9,1.9,'white');
    }
    if(stage===0)face+=line('M -9 14 Q 0 24 9 14','#fef6dd',3.6);
    else{
      const mouth=stage===1?.58:has(0)?1.21:has(3)?.8:1;
      let jaw=shape('M -36 10 Q -5 22 38 6 Q 22 42 -5 37 Q -24 36 -36 10',dark);
      jaw+=shape('M -21 26 Q -10 21 12 32 Q -7 42 -21 26','#fa727a');
      jaw+=shape('M -30 14 L -22 28 L -16 17 L -7 23 L -2 17 L 4 25 L 10 16 L 17 28 L 22 14 L 32 10 Q 2 23 -30 14','#fff6d6');
      if(has(0)||has(2))jaw+=shape('M -23 32 Q -37 30 -35 8 L -15 35 M 20 32 Q 36 28 36 5 L 13 35','#fff6d6');
      if(stage>=3)for(const side of [-1,1]){
        face+=elem('g','transform="scale('+side+' 1)"',shape('M 0 -23 Q 14 -36 51 -46 L 36 -33 L 49 -34 L 4 -13Z',ink)+line('M 9 -24 L 37 -38',hue,3));
      }
      face+=elem('g','transform="scale('+mouth+' 1)"',jaw);
    }
  }
  const defs='<defs><pattern id="dot'+id+'" width="5" height="5" patternUnits="userSpaceOnUse"><circle cx="2" cy="2" r="1" fill="#17172d" opacity=".7"/></pattern><linearGradient id="'+id+'" x1="20%" y1="0%" x2="70%" y2="100%"><stop stop-color="'+hue+'" stop-opacity=".96"/><stop offset=".21" stop-color="'+(dye?'#345569':'#314c56')+'"/><stop offset=".22" stop-color="'+ink+'"/><stop offset="1" stop-color="'+dark+'"/></linearGradient></defs>';
  return elem('svg','xmlns="http://www.w3.org/2000/svg" viewBox="-200 -170 400 263" role="img" aria-label="'+(stage?t.name:'Mới nở')+' E'+stage+'"',defs+oval(0,67,115*scale,11,'#2156571a')+
    elem('g','transform="translate(0 '+(64*(1-scale))+') scale('+scale+')"',
      elem('g','stroke="'+ink+'" stroke-width="4.5" stroke-linejoin="round" paint-order="stroke fill"',rear+skin)
      +(mono?'':shape('M -52 37 Q -10 78 74 18 Q 65 69 -13 59Z','url(#dot'+id+')'))+face));
}
const inputs=[];
for(let i=0;i<4;i++){
  const label=document.createElement('label'),input=document.createElement('input');
  label.htmlFor=input.id='s'+i;
  label.innerHTML=stat[i]+'<output class="tabular-nums" id="o'+i+'"></output>';
  input.type='range';input.min=0;input.max=100;input.value=samples[1][i];inputs.push(input);
  input.oninput=()=>{if(!inputs.some(e=>+e.value)) input.value=1;draw()};
  $('sliders').append(label,input);
}
function choose(i,resetHistory){
  inputs.forEach((e,j)=>e.value=samples[i][j]);
  if(resetHistory)$('old').value='0';draw();
}
['Mạnh','Nhanh','Bền','Trí','Đều'].forEach((s,i)=>{
  const b=document.createElement('button');b.textContent=s;b.onclick=()=>choose(i,false);$('presets').append(b);
});
function draw(){
  serial=0;
  const stage=+$('stage').value, old=+$('old').value, last=old?samples[old-1]:[0,0,0,0];
  const cur=inputs.map((e,i)=>$('o'+i).value=+e.value).map(Number);
  const t=traits(last.map((v,i)=>v+cur[i]),last);
  Array.from($('presets').children).forEach((b,i)=>b.setAttribute('aria-pressed',String(cur.every((v,j)=>v===samples[i][j]))));
  $('identity').textContent='Bé '+seed+'  /  E'+stage;
  $('name').textContent=stage?t.name:'Giọt mầm';
  $('main').innerHTML=sketch(t,stage);
  $('weights').textContent='Tỉ trọng Mạnh · Nhanh · Bền · Trí — '+t.w.map(v=>(v/100).toFixed(1)+'%').join(' / ');
  $('mono').setAttribute('aria-pressed',String(mono));$('mono').textContent=mono?'Xem màu':'Xem bóng';
  $('dye').disabled=mono;$('dye').textContent=dye?'Mực '+['','san hô','bạc hà','mật ong','tử đinh hương','biển'][dye]+' · Đổi tiếp':'Đổi màu mực';
  const hints=['hàm dưới lớn, sừng cuộn và thuỳ đấm','vây vuốt dài ra sau','giáp gai xếp lớp dọc lưng','râu phân nhánh và tua cuộn'];
  $('explain').textContent=!stage?'Hai râu lệch và cụm đốm nhỏ là dấu riêng từ lúc nở.':t.key==='all'?'Bốn hướng gần nhau. Vòng mềm ôm thân, hai bên đối xứng.':t.order.filter(i=>t.key.includes(String(i))).map(i=>stat[i]+' tạo '+hints[i]).join('. ')+'.';
  $('ages').innerHTML=[0,1,3,6,10].map(i=>'<button data-e="'+i+'" aria-pressed="'+(i===stage)+'">'+sketch(t,i)+'E'+i+'</button>').join('');
  $('siblings').innerHTML=[0,1,2,3,4].map(i=>{const n=(seed+137*i)%10000;return '<button data-seed="'+n+'" aria-pressed="'+(n===seed)+'">'+sketch(t,stage,n)+'Bé '+n+'</button>'}).join('');
  $('families').innerHTML=samples.map((s,i)=>{
    const tt=traits(s,[0,0,0,0]);return '<button data-id="'+i+'">'+sketch(tt,stage||3)+tt.name+'</button>';
  }).join('');
}
$('ages').onclick=e=>{const b=e.target.closest('button');if(b){$('stage').value=b.dataset.e;draw();$('main').scrollIntoView({block:'nearest'})}};
$('families').onclick=e=>{const b=e.target.closest('button');if(b){if(+$('stage').value===0)$('stage').value=3;choose(+b.dataset.id,true);$('main').scrollIntoView({block:'nearest'})}};
$('siblings').onclick=e=>{const b=e.target.closest('button');if(b){seed=+b.dataset.seed;draw();$('main').scrollIntoView({block:'nearest'})}};
$('newborn').onclick=()=>{seed=(seed+137)%10000;draw()};
$('dye').onclick=()=>{dye=(dye+1)%6;draw()};
$('mono').onclick=()=>{mono=!mono;draw()};
$('old').onchange=$('stage').onchange=draw;
draw();
