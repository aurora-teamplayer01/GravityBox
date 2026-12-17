// Run with node check.cjs. Counts and drawing data only, no Unity player required.
const A=require('./model.js');
const B=require('../../../../../../PLANS/pet-life/balance.cjs');
const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');
const read=file=>fs.readFileSync(path.join(__dirname,file),'utf8');
const days=B.run().days;
assert.equal(A.rest.length,32);
assert.deepEqual(A.rest.map(p=>p[1]).reduce((layers,y)=>(layers[y+1.5]++,layers),[0,0,0,0]),[4,12,12,4]);
assert.equal(A.stages.length,10);
for(let e=0;e<=9;e++){
  const [,lv,day]=A.stages[e];
  if(e>0){assert.equal(B.gate(e).level,lv);assert.equal(days[e-1],day)}
  for(const gym of [false,true]){
    const s=A.create(e,gym);
    const count=s.core.length+s.chains.reduce((sum,ch)=>sum+ch.p.length-1,0);
    assert.equal(count,gym||e<2?32:e<6?48:64);
    assert.equal(s.core.length,32);
    for(let i=0;i<480;i++){
      s.step(i<300?36*Math.sin(i/10):0,i<300?28*Math.cos(i/13):0);
      for(const p of s.chains){
        assert.equal(p.p.length,5);
        for(const v of p.p){
          assert(v.x>0 && v.x<640 && v.y>0 && v.y<420);
          if(i===479)assert(Math.hypot(v.x-v.rx,v.y-v.ry)<.01);
        }
      }
      for(const q of s.core)assert(q.every(Number.isFinite));
    }
  }
}
const html=read('review.html');
for(const m of html.matchAll(/(?:href|src)="([^"]+)"/g)){
  assert(fs.existsSync(path.join(__dirname,m[1])),m[1]);
}
const ids=new Set(Array.from(html.matchAll(/ id="(\w+)"/g),m=>m[1]));
for(const m of read('viewer.js').matchAll(/el\('(\w+)'\)/g))assert(ids.has(m[1]),m[1]);
for(const img of ['e1-e3.png','e4-e6.png','e7-e9.png']){
 const file=fs.readFileSync(path.join(__dirname,img));
 assert.equal(file.readUInt32BE(16),3*file.readUInt32BE(20));
}
console.log('OK · 10 stages × 2 modes × 480 steps · gates, timing, nodes, finite coordinates, settle, links, art ratios');
