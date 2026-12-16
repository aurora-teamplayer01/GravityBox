// Phòng thử số liệu cho GDD. Chỉ sử dụng Node, không đọc save và không kết nối mạng.
'use strict';
const assert = require('node:assert/strict');
const training = ['Sức mạnh','Linh hoạt','Sáng tạo','Sức bền'];
const stages = [0,2,10,25,45,70,100,140,186,240];
const levels = [1,3,6,11,17,25,34,44,56,70];
const finalStage = stages.length - 1;
const xpFor = l => l === 1 ? 0 : l === 2 ? 10 : 30 + 40 * (l - 3);
const sum = a => a.reduce((x,y) => x+y,0);
const zeros = () => [0,0,0,0];
function gate(i) {
  assert(i > 0 && i <= finalStage);
  const price = stages[i] - stages[i-1];
  return {level: levels[i], xp: xpFor(levels[i]), min: Math.floor(stages[i]/4),
    total: 5*stages[i], fresh:i===1?2:4, drops: 3*price, crystals: price};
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
  p.hour+=hours;
  p.need=p.need.map((v,i)=>Math.max(0,v-rates[i]*hours));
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
function run({perDay=4,mono=false,assist=true,spend=0,failEvery=0}={}) {
  const p=pet();
  let tries=0;
  for (let d=0;d<365;d++) {
    const visits=d===0?Math.max(perDay,2):perDay;
    for (let j=0;j<visits;j++) {
      if(j>0 && j%2===0)tick(p,24/Math.ceil(visits/2));
      if(j%2===0 || !available(p))care(p);
      const win=!(failEvery && ++tries%failEvery===0);
      play(p,mono?1:sum(p.stats)/5%4,assist,win);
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
  const p=pet(); care(p);
  assert.equal(p.xp,30); assert.deepEqual(p.need,[80,100,90,85]);
  play(p,1);play(p,2);assert.deepEqual(p.need,[72,94,66,85]);
  assert(grow(p));assert.equal(p.drops,4);assert.equal(p.crystals,0);assert(!grow(p));
  const q=pet();q.need=zeros();care(q);assert(available(q));
  beginRest(q);assert(!available(q));wake(q);
  q.need[0]=24;assert(!available(q));q.need[0]=25;q.need[2]=11;assert(!available(q));
  q.need[2]=12;play(q,0,true,false);assert.equal(sum(q.stats),0);assert(!available(q));
  for(let n=0;n<10;n++){q.need=zeros();care(q);}
  assert.equal(q.xp,80);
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
  const end=run();assert.equal(end.stage,finalStage);assert.equal(end.days.at(-1),60);
  care(end);const prior=end.crystals;play(end,0);assert.equal(end.crystals,prior);
  assert.equal(run({mono:true}).stage,finalStage);
  assert.equal(run({failEvery:4}).days.at(-1),80);
  assert.equal(run({perDay:3}).days.at(-1),80);
  assert.equal(run({mono:true,assist:false}).stage,1);
  assert.equal(run({spend:2}).stage,finalStage);
}
if(require.main===module) {
  check();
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
module.exports={training,gate,pet,restore,care,tick,beginRest,wake,visit,available,play,unmet,grow,run};
