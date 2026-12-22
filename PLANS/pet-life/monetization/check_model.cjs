// No network, tracking or build dependency. Run with Node in this folder.
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { cases, paths, calculate } = require('./model.js');
const round = n => +n.toFixed(2);
const expect = {
  low: [38.63,48.35,51.54,67.79],
  mid: [268.89,432.48,480.46,593.16],
  high:[817.64,1765.34,2014.78,2330.30]
};
for(const [id,p] of Object.entries(cases)){
  const results = Object.values(paths).map(mode=>calculate(p,mode));
  assert.deepEqual(results.map(t=>round(t.net)),expect[id]);
  for(const t of results){
    assert.ok(Math.abs(Object.values(t.lines).reduce((a,b)=>a+b,0)-t.net)<1e-7);
    assert.equal(round(t.result),round(t.net-t.costs));
  }
}
const m=cases.mid;
const a=calculate(m,paths.start);
assert.equal(a.orders,120);
assert.equal(a.impressions.reward,23370);
assert.equal(a.breakEven,5781);
assert.equal(round(calculate({...m,ua:300},paths.start).result),-117.52);
assert.equal(round(calculate({...m,ads:0,shop:5},paths.start).net),44.82);
assert.equal(calculate(m,paths.all).clubThreshold,189);
assert.equal(calculate({...m,fee:100},paths.all).clubThreshold,null);
assert.equal(calculate({...m,dau:0},paths.start).breakEven,null);
assert.equal(calculate({...m,shop:0},paths.all).iap,0);
assert.equal(calculate({...m,ads:0},paths.all).ads,0);
assert.equal(calculate({...m,exempt:100},paths.all).ads,a.ads);
assert.equal(calculate({...m,exempt:100},paths.all).removals,0);
assert.equal(calculate(m,{...paths.start,remove:true}).removals,0);
assert.equal(calculate({...m,interFill:0,bannerFill:0},paths.ads).removals,0);
assert.equal(calculate({...m,clubCost:2e6},paths.start).net,a.net);
assert.equal(calculate({...m,refunds:100},paths.all).iap,0);
const read=name=>fs.readFileSync(path.join(__dirname,name),'utf8');
const rows=read('wallet.csv').trim().split('\n').slice(1).map(line=>line.split(','));
assert.equal(rows.length,54);
for(let stage=2;stage<=10;stage++){
  const cases=rows.filter(r=>+r[3]===stage && r[1]==='rotation');
  assert.equal(cases.length,3);
  const expected=[stage,+cases[0][2],...cases.map(r=>+r[4])];
  assert.ok(read('review.js').includes(JSON.stringify(expected)));
}
console.log('OK · 12 revenue scenarios, edge cases and balances for E2–E10');
