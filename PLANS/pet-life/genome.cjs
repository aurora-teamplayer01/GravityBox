// Internal design proof only. Use after evolution, never as a player-facing predictor.
'use strict';
const crypto = require('node:crypto');
const assert = require('node:assert/strict');
const keys = ['M','L','S','B'];
const families = { M:'Búa con', L:'Cá lướt', S:'Mực vẽ', B:'Mai núi', ML:'Sừng gió',
  MS:'Kìm mực', MB:'Tê giác đá', LS:'Dơi lụa', LB:'Rùa bay', SB:'Ốc đèn', X:'Nhật thực' };
const normalize = (numerator,denominator) => Number((2n*numerator+denominator)/(2n*denominator));
function classify(total,old) {
  assert(total.length===4 && old.length===4);
  const delta=total.map((v,i)=>{
    assert(Number.isSafeInteger(v) && Number.isSafeInteger(old[i]) && v>=old[i] && old[i]>=0);
    return v-old[i];
  });
  const t=total.map(BigInt), d=delta.map(BigInt);
  const T=t.reduce((a,b)=>a+b), D=d.reduce((a,b)=>a+b);
  assert(D>0n);
  const weight=t.map((v,i)=>normalize(3500n*v*D+6500n*d[i]*T,T*D));
  const order=[0,1,2,3].sort((a,b)=>weight[b]-weight[a] || delta[b]-delta[a] || a-b);
  const [a,b,,z]=order;
  const key=weight[a]-weight[z]<=1000?'X':weight[b]>=2800 && weight[a]-weight[b]<=1400 ?
      [a,b].sort().map(i=>keys[i]).join(''):keys[a];
  return {key,weight,order};
}
function form(seed,stage,total,old,care,prev=null) {
  assert(/^[0-9a-f]{32}$/.test(seed) && Number.isInteger(stage) && stage>=1 && stage<=9);
  const pick=(tag,n)=>crypto.createHash('sha256').update('pet1/'+seed+'/'+tag,'ascii').digest().readUInt32BE(0)%n;
  const t=classify(total,old);
  const {sun,rest,high,low,wide,close,swirls,strokes}=care;
  assert(Object.values(care).every(x=>Number.isSafeInteger(x) && x>=0));
  const warm=Math.round(100*(sun+10)/(sun+rest+20));
  // Compare coarse structural traits only. Exclude seed, face spots, paint and posture.
  const catchStyle=high===low?pick('catch',2):Number(high>low);
  const growth = ['birth','sprout','fold','profile','pair','transform','reframe','branch','display','crown'];
  const shape={stage, feature:growth[stage], family:t.key, frame:pick('frame',4), antenna:pick('antenna',5),
    tail:pick('tail',5), edge:pick('edge/'+t.key,4),
    catchStyle, curve:swirls===strokes?pick('curve',2):Number(swirls>strokes),
    cheek:wide===close?pick('cheek',2):Number(wide>close),
    echo:prev?prev.family:'E0'};
  const contour = {spread:pick('spread',37)-18, side:pick('side',17)-8, bend:pick('bend',31)-15};
  return {shape, contour, warm, weights:t.weight, mark:pick('mark',16), main:keys[t.order[0]],
          second:keys[t.order[1]], extension:t.weight.map(w=>Math.round(100+50*w/10000))};
}
if(require.main===module){
  const seed='38dc1830447e10b298c00a67dd220238';
  const care={sun:80,rest:20,high:5,low:2,wide:4,close:1,swirls:2,strokes:5};
  const zero=[0,0,0,0], old=[20,70,20,15], total=[30,110,60,25];
  const a=form(seed,4,total,old,care,{family:'L'});
  assert.equal(a.shape.family,'LS');assert.equal(a.warm,75);
  assert.deepEqual(a,form(seed,4,total,old,care,{family:'L'}));
  const b=form(seed,4,total,old,{...care,sun:20,rest:80,high:1,low:6},{family:'L'});
  assert.equal(b.warm,25);assert.notEqual(a.shape.catchStyle,b.shape.catchStyle);
  assert.deepEqual(a.weights,b.weights);
  assert.equal(classify([30,30,20,20],zero).key,'X');
  assert.equal(classify([42,28,15,15],zero).key,'ML');
  assert.equal(classify([43,28,15,14],zero).key,'M');
  for(let i=0;i<4;i++)for(let j=i;j<4;j++){
    const stats=zero.map((_,k)=>(k===i || k===j)?40:10);
    assert.equal(classify(stats,zero).key,i===j?keys[i]:keys[i]+keys[j]);
  }
  const {pet,care:fill,play,grow}=require('./balance.cjs');
  const first=new Map();
  for(let i=0;i<4;i++)for(let j=0;j<4;j++){
    const p=pet();fill(p);play(p,i);play(p,j);
    const k=classify(p.stats,zero).key;
    first.set(k,(first.get(k)||0)+1);
    assert(grow(p));
  }
  assert.equal(first.size,10);
  for (const [k,n] of first)assert.equal(n,k.length===1?1:2);
  const balanced=pet();fill(balanced);for(let i=0;i<4;i++)play(balanced,i);
  fill(balanced);assert.equal(classify(balanced.stats,zero).key,'X');assert(grow(balanced));
  console.log('16 cách vào E1',Object.fromEntries(first));
  const counts=new Map(), curves=new Set();
  for(let i=0;i<10000;i++) {
    const id=i.toString(16).padStart(32,'0');
    const x=form(id,4,total,old,care,{family:'L'});
    curves.add(JSON.stringify([x.shape,x.contour]));
    const k=JSON.stringify(x.shape); counts.set(k,(counts.get(k)||0)+1);
  }
  console.log('E4',a);
  console.log('10.000 hạt giống cùng lịch, số tổ hợp hình thô',counts.size,
    'nhóm đông nhất',Math.max(...counts.values()),'có thông số đường biên',curves.size);
}
module.exports={classify,form,families};
