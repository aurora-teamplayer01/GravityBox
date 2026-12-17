// Phòng thử số liệu cho GDD. Chỉ sử dụng Node, không đọc save và không kết nối mạng.
'use strict';
const assert = require('node:assert/strict');
const training = ['Sức mạnh','Linh hoạt','Sáng tạo','Sức bền'];
const stages = [0,1,3,10,24,46,78,122,181,260];
const levels = [1,3,3,6,11,17,25,34,49,70];
const finalStage = stages.length - 1;
const xpFor = l => l === 1 ? 0 : l === 2 ? 10 : 30 + 40 * (l - 3);
const sum = a => a.reduce((x,y) => x+y,0);
const zeros = () => [0,0,0,0];
function gate(i) {
  assert(i > 0 && i <= finalStage);
  const price = stages[i] - stages[i-1];
  return {level: levels[i], xp: xpFor(levels[i]), min: Math.floor(stages[i]/4),
    total: 5*stages[i], fresh:price, drops: 3*price, crystals: price};
}
function pet() {
  return {need: [45,45,90,45], credit: zeros(),times: [[],[],[],[]], xp:0, hour:0,
    lastCare:0, restEnd:null, restId:0, recovery:0, revisit:null, stage:0, stats:zeros(), last:zeros(), wins:0, crystals:0, drops:0, days:[]};
}
// All test profiles use free care. A gain beyond 100 never generates XP.
function restore(p,i,add,cap=100,manual=true) {
  const amount = Math.min(add,cap-p.need[i]);
  if (amount<=0) return;
  if(manual)p.lastCare=p.hour;
  p.need[i] += amount;
  p.times[i] = p.times[i].filter(t=>p.hour-t<24);
  const bank = p.credit[i]+amount;
  p.credit[i] = bank%30;
  const n = Math.min(2-p.times[i].length,Math.floor(bank/30));
  for (let j=0;j<n;j++) { p.xp+=10; p.times[i].push(p.hour); }
}
function care(p,target=75) {
  while (p.need[0]<target) restore(p,0,35);
  if (p.need[1]<target) restore(p,1,100);
  while (p.need[2]<target) restore(p,2,20,80);
  while (p.need[3]<target) restore(p,3,40);
}
function decay(p,hours) {
  assert(hours>=0);
  const rates=[3,1.5,1,2];
  const elapsed=Math.max(0,p.hour+hours-Math.max(p.hour,600/3600));
  p.hour+=hours;
  p.need=p.need.map((v,i)=>Math.max(0,v-rates[i]*elapsed));
}
function beginRest(p) {
  if(p.restEnd!==null || p.recovery || p.need[2]>=100) return false;
  p.restId++; p.restEnd=p.hour+1;
  return true;
}
function wake(p,earned=false,id=p.restId) {
  if(id!==p.restId || p.restEnd===null || p.recovery) return false;
  if(p.hour>=p.restEnd || earned) {
    p.lastCare=Math.max(p.lastCare,p.restEnd-1);
    restore(p,2,100,100,false);
  }
  p.restEnd=null;
  return true;
}
function tick(p,hours) {
  assert(hours>=0);
  const end=p.hour+hours;
  if (p.recovery===2 && p.hour < p.revisit && end >= p.revisit){
    decay(p,p.revisit-p.hour);restore(p,2,100,100,false);
  }
  if(p.restEnd!==null && end>=p.restEnd) {
    decay(p,p.restEnd-p.hour);wake(p);
  }
  decay(p,end-p.hour);
  if(!p.recovery && p.hour-p.lastCare>=72 && p.need.filter(v=>v===0).length>=2)p.recovery=1;
}
// Each visit represents the complete set of required gestures, not a claim on login.
function visit(p) {
  if(p.recovery===1) {
    while(p.need[0]<60)restore(p,0,35);
    restore(p,3,20);
    p.revisit=p.hour+1; p.recovery=2;
  } else if(p.recovery===2 && p.hour>=p.revisit) {
    // Recovery rest finishes after one hour. If the next visit is days later,
    // ordinary care still restores deficits at no cost.
    restore(p,1,100);restore(p,3,40);
    while(p.need[3]<60)restore(p,3,20);
    care(p,60);
    p.recovery=0;p.revisit=null;p.lastCare=p.hour;
  }
}
function available(p) {
  return !p.recovery && p.restEnd===null && p.xp>=10 && p.need[0]>=25 && p.need[2]>=12;
}
function play(p,primary,assist=true,win=true) {
  assert(available(p));
  p.need=p.need.map((v,i)=>Math.max(0,v-[4,3,12,0][i]));
  if(!win) return;
  p.stats[primary]+=4;
  const choices=[0,1,2,3].filter(i=>i!==primary).sort((a,b)=>p.stats[a]-p.stats[b] || a-b);
  p.stats[assist?choices[0]:(primary+1)%4]++;
  p.wins++; if(p.stage<finalStage) p.crystals++; p.drops+=5;
}
function unmet(p) {
  const g=gate(p.stage+1);
  return [
    [p.xp<g.xp,'XP'],[Math.min(...p.need)<60 || p.recovery || p.restEnd!==null,'Chăm sóc'],
    [Math.min(...p.stats)<g.min,'Điểm sàn'],[sum(p.stats)<g.total,'Tổng điểm'],
    [p.wins<g.fresh,'Lượt mới tối thiểu'],[p.drops<g.drops,'Drops'],[p.crystals<g.crystals,'Tinh thạch']
  ].filter(([fail])=>fail).map(([,name])=>name);
}
function grow(p) {
  if (p.stage===finalStage || unmet(p).length) return false;
  const g=gate(p.stage+1);
  p.drops-=g.drops; p.crystals-=g.crystals; p.wins=0;
  p.last=p.stats.slice(); p.stage++; p.days.push(1+Math.floor(p.hour/24));
  return true;
}

// Three guided chambers are a single lesson. In the macOS SlimePilot
// capture S1/S5/S6 took 1/4/1 launches and roughly 2/12/4 s of travel.
// Allow independent thinking and aiming time for every launch. The player
// can miss or retry without ever paying for a second pass through a room.
const glassRooms=[
  {name:'S1 · Phóng lên',pulls:1,flight:2},
  {name:'S5 · Qua khe',pulls:4,flight:12},
  {name:'S6 · Bật nảy',pulls:1,flight:4},
];
function finishGlass(p,i){
  p.need=p.need.map((v,k)=>v-[7,1,4,0][k]);
  p.drops+=i===2?3:1;
  if(i!==2)return;
  p.stats=[1,2,1,1]; p.wins++; p.crystals++;
}
function welcomeCare(p,step=()=>{}){
  step('Đói · Thử kéo, lắc đầu, về bếp',2,2,2);
  step('Táo đầu tiên',1,1); restore(p,0,55);
  step('Xà phòng, xả, lau',3,4); restore(p,1,100);
  step('Ba lượt bóng',2,4,3*1.87); restore(p,3,40);
}

// Sensitivity study in seconds, from launching the app to the end of each
// reveal. These are interaction budgets, not recordings or an in-game timer.
// "decision" includes noticing a prompt and choosing an action. "gesture"
// includes moving to a control, performing the input, and seeing it respond.
// A basic exercise already includes all in-game gestures (GDD 25–60 s).
function firstSession({boot=4,intro=17,decision=7,gesture=3,exercise=45,misses=1,fix=8,guided=true,
    offBeam=8,drums=true,retryRoom=0,roomFirst=false,highThrow=true}={}){
  const p=pet(), steps=[];
  let elapsed=0,protectedIntro=true;
  function step(name,choices,moves,extra=0){
    const seconds=choices*decision+moves*gesture+extra;
    if(steps.length){
      if(protectedIntro)p.hour+=seconds/3600;
      else tick(p,seconds/3600);
    }
    elapsed+=seconds;
    steps.push({name,seconds,elapsed});
  }
  function train(name,skill){
    const taps=guided?1:3; // suggested drill or Training → skill → lesson
    step('Chọn và tập '+name,taps,taps,exercise+misses*fix);
    play(p,skill);
    step('Nhận thưởng '+name,1,1,.72+1.35);
  }
  function reveal(){
    step('Xem điều kiện, giữ để tiến hoá',2,2,1);
    assert(grow(p),'Còn thiếu '+unmet(p).join(', '));
    step('Xem trọn E'+p.stage,0,0,6.5);
    return elapsed;
  }
  step('Mở game, chọn tuổi, gặp bé',1,1,boot+intro);
  for(const [i,{name,pulls,flight}] of glassRooms.entries()){
    if(retryRoom===i+1)step('Chơi lại '+name,pulls,pulls+1,flight);
    step(name,pulls,pulls,flight+2+(i>0?misses*fix:0));
    finishGlass(p,i);
  }
  assert.deepEqual(p.need,[24,42,78,45]);
  assert(!available(p) && !grow(p));
  welcomeCare(p,step);
  protectedIntro=false;
  if(roomFirst)train('phòng 4',1);
  const e1=reveal();
  if(drums){step('Thử trống',2,4,1.37); restore(p,3,40);}
  if(!roomFirst)train('phòng 4',1);
  if(highThrow)train('Core Push',0);
  else train('Shadow Print',2);
  if(roomFirst){
    if(highThrow)train('Shadow Print',2);
    else train('Core Push',0);
  }
  step('Theo nắng',2,2,12+offBeam); restore(p,2,20,80);
  const e2=reveal();
  return {e1,e2,steps,p};
}

function showSession(){
  const scenarios=[
    ['Nhanh, không chơi trống',{decision:3,gesture:1.5,exercise:25,misses:0,offBeam:0,drums:false}],
    ['Cơ sở, không chơi trống',{drums:false}],
    ['Cơ sở, thử trống',{}],
    ['Tự chọn cả hai bài sau E1',{guided:false}],
    ['Thử phòng 4 trước khi tiến hoá',{roomFirst:true}],
    ['Thử lại S1',{retryRoom:1}],
    ['Thử lại S5',{retryRoom:2}],
    ['Chậm, hụt hai lần mỗi bài',{decision:10,gesture:4,exercise:60,misses:2,offBeam:20}]
  ];
  const clock=t=>Math.floor(Math.round(t)/60)+'m'+String(Math.round(t)%60).padStart(2,'0')+'s';
  console.log('\nƯớc tính buổi đầu, tính cả mở game và xem trọn hai lần biến đổi.');
  console.log('Kịch bản cơ sở tính 4 s mở game, 17 s phim và vào phòng, 7 s mỗi quyết định, 3 s mỗi thao tác.');
  console.log('S1/S5/S6 có 1/4/1 cú kéo, 2/12/4 s chuyển động và 2 s chuyển cảnh mỗi phòng.');
  console.log('Sau E1 tính 45 s mỗi bài. Cộng 8 s sửa một lần hụt ở S5, S6 và mỗi bài sau E1, 8 s ngoài tia nắng.');
  console.log('Chặng | Giây | Cộng dồn');
  for(const s of firstSession().steps)console.log(s.name,'|',s.seconds.toFixed(2),'|',clock(s.elapsed));
  console.log('Kịch bản | E1 | E2 | Số giây còn dư so với 300 s / 600 s');
  for(const [name,opts] of scenarios){
    const {e1,e2}=firstSession(opts);
    console.log(name,'|',clock(e1),'|',clock(e2),'|',300-Math.round(e1),'/',600-Math.round(e2));
  }
}

function run({perDay=4,mono=false,assist=true,spend=0,failEvery=0,legacy=false}={}) {
  const p=pet();
  let tries=0;
  for (let d=0;d<365;d++) {
    const visits=d===0?Math.max(perDay,2):perDay;
    for (let j=0;j<visits;j++) {
      if(j>0 && j%2===0)tick(p,24/Math.ceil(visits/2));
      const opening=!legacy && d===0 && j===0;
      tries++;
      const win=opening || !(failEvery && tries%failEvery===0);
      if(opening){
        for(let i=0;i<3;i++)finishGlass(p,i);
        welcomeCare(p);
      }else{
        if(j%2===0 || !available(p))care(p);
        play(p,mono?1:sum(p.stats)/5%4,assist,win);
      }
      if(win)p.drops-=spend;
      if(p.wins>=gate(p.stage+1).fresh){
        if(Math.min(...p.need)<60)care(p);
        grow(p);
      }
      if(p.stage===finalStage)return p;
    }
    tick(p,24/Math.ceil(visits/2));
  }
  return p;
}
function check() {
  assert.equal(stages.length,levels.length);
  for(let i=2;i<=finalStage;i++) assert(gate(i).fresh>gate(i-1).fresh);
  const p=pet(); care(p);
  assert.equal(p.xp,30); assert.deepEqual(p.need,[80,100,90,85]);
  assert(!grow(p));
  play(p,1);assert.deepEqual(p.need,[76,97,78,85]);
  assert(grow(p));assert.equal(p.drops,2);assert.equal(p.crystals,0);assert(!grow(p));
  play(p,2);assert(!grow(p));
  play(p,3);assert.deepEqual(p.need,[68,91,54,85]);assert.deepEqual(unmet(p),['Chăm sóc']);
  restore(p,2,20,80);assert(grow(p));assert(!grow(p));
  assert.deepEqual([p.stage,p.xp,p.drops,p.crystals,sum(p.stats)],[2,30,6,0,15]);
  const sample=firstSession(), skipped=firstSession({drums:false}), replay=firstSession({retryRoom:1});
  assert(sample.e1<=300 && sample.e2<=600 && sample.e1<sample.e2);
  const manual=firstSession({guided:false});
  assert(manual.e1<=300 && manual.e2<=600);
  assert(replay.e1<=300 && replay.e2<=600);
  assert.equal(Math.round(manual.e2-sample.e2),40);
  const longDrills=firstSession({exercise:90});
  assert(longDrills.e1<=300 && longDrills.e2<=600);
  assert.equal(skipped.e1,sample.e1); assert(skipped.e2<sample.e2);
  assert.deepEqual(skipped.p.need,[71,94,74,85]);
  assert.deepEqual(sample.p.need,[71,94,74,100]);
  assert.deepEqual(sample.p.stats,[6,6,2,1]);
  const low=firstSession({highThrow:false});
  assert.deepEqual(low.p.stats,[2,6,5,2]);
  assert.equal(low.e2,sample.e2);
  assert.deepEqual([sample.p.stage,sample.p.xp,sample.p.drops,sample.p.crystals,sum(sample.p.stats)],[2,30,6,0,15]);
  const extra=firstSession({roomFirst:true});
  assert.deepEqual([extra.p.stage,extra.p.drops,extra.p.crystals,extra.p.need[2]],[2,11,1,62]);
  assert.deepEqual(replay.p.need,sample.p.need);
  assert.deepEqual(replay.p.stats,sample.p.stats);
  assert.equal(replay.p.drops,sample.p.drops);
  assert(replay.e1>sample.e1 && replay.e2>sample.e2);
  const grace=pet();
  tick(grace,600/3600);assert.deepEqual(grace.need,[45,45,90,45]);
  tick(grace,1);assert.deepEqual(grace.need,[42,43.5,89,43]);
  // Any two subsequent drills work, including repeating just one skill.
  for(let i=0;i<4;i++)for(let j=0;j<4;j++){
    const route=pet();
    for(let r=0;r<3;r++)finishGlass(route,r);
    welcomeCare(route);assert(grow(route));
    play(route,i,false);play(route,j,false);restore(route,2,20,80);
    assert(grow(route));assert.equal(route.stage,2);
  }
  // Keep testing the original route on older saves.
  for(let i=0;i<4;i++)for(let j=0;j<4;j++)for(let k=0;k<4;k++){
    const route=pet();care(route);
    play(route,i,false);assert(grow(route));
    play(route,j,false);play(route,k,false);restore(route,2,20,80);
    assert(grow(route));assert.equal(route.stage,2);
  }
  const q=pet();q.need=zeros();care(q);assert(available(q));
  beginRest(q);assert(!available(q));wake(q);
  q.need[0]=24;assert(!available(q));q.need[0]=25;q.need[2]=11;assert(!available(q));
  q.need[2]=12;play(q,0,true,false);assert.equal(sum(q.stats),0);assert(!available(q));
  for(let n=0;n<10;n++){q.need=zeros();care(q);}
  assert.equal(q.xp,80);
  assert(xpFor(6)>q.xp); // The old E2 needed 150 XP, beyond the daily care limit.
  const z=pet();care(z);tick(z,71);assert.equal(z.recovery,0);
  tick(z,1);assert.equal(z.recovery,1);visit(z);assert.equal(z.recovery,2);
  assert(!available(z));assert(!beginRest(z));assert(!wake(z,true));
  tick(z,59/60);visit(z);assert.equal(z.recovery,2);
  tick(z,1/60);assert(!available(z));visit(z);assert(available(z));assert.equal(z.need[3],78);
  const late=pet();care(late);tick(late,72);visit(late);tick(late,168);
  assert.equal(late.recovery,2);visit(late);assert(available(late));assert(Math.min(...late.need)>=60);
  const a=pet();a.need[2]=0;beginRest(a);tick(a,59/60);wake(a);assert.equal(a.need[2],0);
  const oldId=a.restId;beginRest(a);assert(!wake(a,true,oldId));tick(a,1.5);assert.equal(a.need[2],99.5);assert(!wake(a,true));
  a.need[2]=20;beginRest(a);wake(a,true);assert.equal(a.need[2],100);assert(!wake(a,true));
  const b=pet();b.need=[100,100,100,100];b.lastCare=-100;tick(b,0);assert.equal(b.recovery,0);
  const end=run();assert.equal(end.stage,finalStage);assert.equal(end.days.at(-1),65);
  care(end);const prior=end.crystals;play(end,0);assert.equal(end.crystals,prior);
  assert.equal(run({mono:true}).stage,finalStage);
  assert.equal(run({failEvery:4}).days.at(-1),87);
  assert.equal(run({perDay:3}).days.at(-1),87);
  assert.equal(run({mono:true,assist:false}).stage,2);
  assert.equal(run({spend:2}).stage,finalStage);
  for(const config of [{},{perDay:3},{failEvery:4},{mono:true},{spend:2}]){
    const a=run(config),b=run({...config,legacy:true});
    assert.deepEqual(a.days,b.days);
    assert.deepEqual([a.drops,a.crystals,sum(a.stats)],[b.drops,b.crystals,sum(b.stats)]);
  }
}
if(require.main===module) {
  check();
  showSession();
  console.log('Mốc | Lv | XP | Sàn | Tổng | Lượt mới tối thiểu | Drops | Thạch');
  for(let i=1;i<=finalStage;i++)console.log('E'+i+' | '+Object.values(gate(i)).join(' | '));
  const cases=[
    ['1 lượt/ngày',{perDay:1}],['2 lượt/ngày',{perDay:2}],['3 lượt/ngày',{perDay:3}],['4 lượt/ngày',{}],
    ['6 lượt/ngày',{perDay:6}],['8 lượt/ngày',{perDay:8}],['4 lượt, trượt mỗi lượt thứ tư',{failEvery:4}],
    ['4 lượt, chỉ Linh hoạt',{mono:true}],['Chỉ Linh hoạt, điểm phụ cố định',{mono:true,assist:false}],
    ['Chi 2/5 Drops', {spend:2}],['Chi 3/5 Drops, bỏ qua quỹ',{spend:3}]];
  for(const [name,params] of cases) {
    const p=run(params);
    console.log(name,p.days.join(' '),p.stage===finalStage?'':unmet(p).join(', '));
  }
}
module.exports={training,gate,pet,restore,care,tick,beginRest,wake,visit,available,play,unmet,grow,run,firstSession};
