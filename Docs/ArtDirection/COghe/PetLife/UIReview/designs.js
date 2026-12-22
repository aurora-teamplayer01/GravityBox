// Screen studies at the game's 390 × 844 reference size. No gameplay logic.
function ico(n,s=24,w=2.25){return '<svg class="i" width="'+s+'" height="'+s+'" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="'+w+'" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">'+paths[n]+'</svg>'}
const props=['apple','pie','candy','cream','lemon','cake','soap','shower','towel','moon','bed','sun','ball','drum','horn','bubble','spin','box','light','ink','music','book','gear','heart','gem','drop','bolt','train','dna','star']
function prop(n,size=32){
 let j=props.indexOf(n),x=j%6,y=Math.floor(j/6),a=[0,229,456,688,909,1138,1374],b=[7,245,476,698,927,1144]
 if(y===4){a[3]=658;a[4]=920}
 if(y===3)a[3]=675
 if(y===1)a[2]=447
 return picture('../../../../../Studies/PetLife/ArtSource/Props.png',1374,1145,a[x],b[y],a[x+1]-a[x],b[y+1]-b[y],size,size,'art')
}
function picture(url,sw,sh,x,y,w,h,r,t,c){
 return `<svg class="${c}" aria-hidden="true" width="${r}" height="${t}" viewBox="${x} ${y} ${w} ${h}" preserveAspectRatio="xMidYMid ${c==='art'?'meet':'slice'}" overflow="hidden"><image href="${url}" width="${sw}" height="${sh}"/></svg>`
}
const lab=(x,y,w,h,r,t)=>picture('../MobileUI/lab.png',1536,1024,x,y,w,h,r,t,'scene')
const bar=(n,col)=>`<em class="rail" style="--hue:${col};--amount:${n}%"><i></i></em>`
const room=(name,kind='')=>`<img class="world ${kind}" src="shots/${name}.png" alt="">`
const chip=(img,cl='')=>`<div class="chip ${cl}">${img}</div>`
const care=[['Feed','apple',45,'#ef5852'],['Wash','soap',45,'#09b79e'],['Rest','moon',90,'#9956e7'],['Play','ball',45,'#eea31b']]
const needNames=['Food','Clean','Energy','Joy']
function home(v,gold){
 const scene=gold?'Gold':'Home'
 const avatar=`<span class="portrait" style="background-image:url(shots/${scene}.png);--y:${gold?'54%':'59%'}"></span>`
 const tag='<strong>COghe</strong><small>Lv 1 &nbsp;·&nbsp; E0 &nbsp;·&nbsp; Day 1</small>'
 const tools=chip(ico('Palette',27)) + chip(v==='a'?prop('book',31):ico('BookOpen',24)) + chip(v==='a'?prop('gear',31):ico('Settings',25))
 const thought=`<div class="thought">${prop('apple',v==='a'?44:34)}<b>I'm hungry!</b></div>`
 const list=care.map(([n,art,pct,c],i)=>`<div class="need" style="--hue:${c}"><div class="orb">${prop(art,v==='a'?49:v==='b'?57:37)}</div><b>${n}</b>${bar(pct,c)}<span>${pct}</span></div>`).join('')
 const action=(img,name,cl)=>`<div class="action ${cl}">${(v==='c'?ico(({star:'Flag',train:'Dumbbell',dna:'Dna'})[img],27):prop(img,img==='star'?45:34))}<b>${name}</b></div>`
 const train=action('train','Train','train'),evo=action('dna','Evolve','evo'),main=action('star','Campaign','campaign')
 const heart=chip(v==='c'?ico('HeartHandshake',27):prop('heart',31),'heart')
 const body=room(scene,'labroom')+'<div class="shade"></div>'
 if(v==='a')return body+`<div class="toprow"><div class="profile">${avatar}<div>${tag}</div></div>${tools}</div>${heart}${thought}<div class="needs">${list}</div><div class="actions">${train+main+evo}</div>`
 if(v==='b')return body+`<div class="toprow"><div class="profile"><div>${tag}</div></div>${tools}</div>${heart}${thought}<div class="shelf"><div class="needs">${list}</div><div class="go">${prop('star',50)}<b>Campaign</b>${ico('ChevronRight',26,3)}</div><div class="twins">${train+evo}</div></div>`
 return body+`<div class="toprow"><div class="profile"><div>${tag}</div></div>${tools}</div>
 <div class="indicators">${care.map(([n,img,pct,color],i)=>`<div><section>${prop(img,23)}${pct}</section>${bar(pct,color)}</div>`).join('')}</div>
 ${heart}${thought}<div class="needs">${list}</div><div class="actions">${train+evo}</div>
 <div class="launch"><span>${ico('Flag',25,2.5)}</span><div><small>ROOM 01</small><b>Glass House</b></div><span>Campaign ${ico('ChevronRight',20,3)}</span></div>`
}
function screenTop(v,name,tool=''){
 return `<div class="topbar">${chip(ico('ChevronLeft',29,2.7))}<strong>${name}</strong>${tool?chip(tool):'<span class="gap"></span>'}</div>`
}
const inks=['Mint','Ocean','Coral','Firefly','Gold','Sakura','Stardust','Aurora','Lava','Pearl','Galaxy','Prism']
const shades=['#2ed3a1','#1883f3','#ff654c','#79d524','#ffaf16','#fa75b2','#22376c','#2fbbd9','#e3321d','#ede8e1','#703fc9','#eb73bd']
const swatch=(i,cls='')=>`<i class="swatch ${cls} s${i}" style="--sw:${shades[i]}">${i>=6||i===3?ico('Sparkles',17):''}</i>`
function ink(v){
 const opts=inks.map((name,i)=>`<div class="vial ${!i?'selected':''}">${swatch(i)}${v==='a'?'<span>'+name+'</span>':''}${!i?'<b>'+ico('Check',13,3.5)+'</b>':''}</div>`).join('')
 const mix=`<div class="blend"><b>My mix</b>${swatch(0,'mini')}<i></i><i></i><i></i></div>`
 return room('Mint')+`<div class="shade"></div>${screenTop(v,'Ink Lab')}<div class="prompt">Hold on COghe to blend</div>
 <section class="tray color-tray"><div class="current">${swatch(0,'sample')}<strong>Mint</strong><small>Solid</small>${mix}</div><div class="vials">${opts}</div>
 <div class="commit"><div>${ico('Undo2',20)}Undo</div><div>${ico('RotateCcw',19)}Reset</div><div class="cta">${ico('Check',22,3)}Done</div></div></section>`
}
function food(v){
 const menu=[['Apple','Free',35],['Apple pie',2,50],['Hot candy',3,55],['Ice cream',9],['Lemon',12],['Berry cake',17]]
 return room('Kitchen2')+`<div class="shade"></div>${screenTop(v,'Snack lab',ico('Rotate3D'))}
 <div class="hud">${prop('apple',28)}${bar(65,'#ff9676')}<b>65</b><em></em>${prop('drop',26)}<b>21</b></div>
 <div class="prompt">Drag a snack to my mouth</div>
 <div class="tray menu">${menu.map(([n,p,g],i)=>`<div class="meal ${g?'':'locked'}">${prop(props[i],g?59:37)}<b>${n}</b><span>${g?(p==='Free'?'<strong>Free</strong>':prop('drop',20)+p)+'<em></em>+'+g:ico('LockKeyhole',15)+' Lv '+p}</span></div>`).join('')}</div>`
}
function wash(v){
 return room('Bath')+`<div class="shade"></div>${screenTop(v,'Wash station',ico('Rotate3D'))}
 <div class="hud">${prop('soap',28)}Clean ${bar(45,'#39dfc3')}<b>45</b></div>
 <div class="prompt">A warm soak first</div><div class="tray bath-tray">
 <div class="steps">${['Soak','Soap','Rinse','Dry'].map((n,i)=>`<div>${prop(['drop','soap','shower','towel'][i],39)}${n}</div>`).join('')}</div>
 <div class="cta">${ico('Droplets')}Hold to fill</div></div>`
}
const fees=`<div class="costs"><b>Per run</b>${prop('bolt',26)}6 ${prop('apple',26)}4 <i></i>${prop('soap',26)}0–3</div>`
function train(v){
 const names=['Strength','Agility','Creativity','Endurance'], games=['Smash Lab','5 games','Living Bridge','Bubble Dive']
 return `${screenTop(v,'Training',ico('BookOpenText'))}<div class="tabs"><span>Mini games</span><span>Classic</span></div>
 <div class="sports">${games.map((n,i)=>`<div class="sport"><div class="poster">${lab(i%2?777:526,i>1?533:235,234,i>1?224:216,185,156)}</div><div class="des"><b>${names[i]}</b><small>${n}</small></div>${ico('ChevronRight',19,3)}</div>`).join('')}</div>
 <div class="tail">${fees}<div class="bonus">${ico('Sparkles',19)} +2 XP per win &nbsp; · &nbsp; 4 of 4 left</div>
 <div class="twins"><div class="action">${prop('heart',27)}Care</div><div class="action">${prop('dna',30)}Evolve</div></div></div>`
}
function campaign(v){
 const rooms=['Glass House','Narrow Passage','Spring Room','Bank & Slide','Glass Well','Tailwind','Updraft','Twin Spires','Cargo Climb','Reactor Run']
 const row=i=>`<div class="maprow ${i<4?'won':'locked'}"><span>${('0'+(i+1)).slice(-2)}</span>${rooms[i]}${ico(i<4?'CircleCheck':'LockKeyhole',21)}</div>`
 const hero=`<div class="next">${prop('star',53)}<section><small>ROOM 05 &nbsp; / &nbsp; +20 XP</small><b>Glass Well</b><span>Climb the well</span></section>${ico('CirclePlay',42)}</div>`
 return screenTop(v,'Campaign')+`<div class="map-main">${fees}
 ${hero}<div class="mapnote"><b>Completed</b><span>4 / 10</span></div>
 <div class="completed">${[0,1,2,3].map(row).join('')}</div>
 <div class="mapnote"><b>Up next</b><span>Clear room 05 for Tailwind</span></div>
 <div class="upnext">${[5,6,7,8,9].map(row).join('')}</div></div>`
}
function evolve(v){
 return screenTop(v,'Evolution',ico('BookOpen'))+`
 <div class="egg">${lab(1029,205,502,366,386,283)}</div>
 <div class="stage-label">E2 ${ico('ArrowRight',24,2.7)} E3</div>
 <div class="tray evolution">
 <h2>One more sleep!</h2>
 <div class="ticks">Days together<b>1 / 2</b></div>${bar(50,v==='c'?'#76f6cd':'#9f64e9')}
 <div class="costs">Cost ${prop('drop',30)} 21 ${prop('gem',32)} 7</div>
 <div class="cta">${prop('bed',44)}Go to bed</div>
 <p>Details ${ico('ChevronRight',18)}</p></div>`
}
function mockup(view,variant,isGold){
 let render={Home:home,Mint:ink,Kitchen2:food,Bath:wash,Train2:train,Map:campaign,Evolve2:evolve}[view]
 return `<div class="phone ${variant} ${view} ${isGold?'gold':''}" lang="en">${render(variant,isGold)}</div>`
}
