const {gate,evolution,estimate,wait,caps,defaults}=require('./lab.js');
const assert=require('node:assert/strict');
const fs=require('node:fs'), path=require('node:path');
let checks=0;function eq(a,b){assert.deepEqual(a,b);checks++}
const initial={adult:true,removed:false,fill:true,count:0,recent:false,training:0,video:false};
function go(start,...actions){
 let state={...initial,...start};
 for(const a of actions){state=gate(state,a).state}
 return state;
}
for(const action of ['retry','early','train','boost','gap'])eq(go({},action).count,0);
eq(go({},'train','retry','train').count,1);
eq(go({},'early','early','early','win').count,1);
eq(go({},'win','train','train','gap').count,1);
eq(go({},'win','gap','train','train').count,2);
eq(go({},'win','win','win').count,1);
eq(go({},'boost','retry','gap','win').count,0);
eq(go({},'boost','retry','gap','win','gap','win').count,1);
for(const a of [{adult:false},{removed:true},{fill:false}])eq(go(a,'win','gap','train','train').count,0);
eq(go({},...Array(15).fill(['win','gap']).flat()).count,4);
eq(wait.slice(1),[15,30,90,180,360,600,900,1500,2400,3600]);
eq(caps.reduce((a,b)=>a+b,0),15);
for(let i=1;i<=10;i++){
 const a=evolution(i,wait[i],0);
 eq(a.ready,i>=5);eq(a.after,wait[i]-(i>=5?300:0));eq(evolution(i,299,0).ready,false);
 eq(evolution(i,wait[i],caps[i]).ready,false);
}
const t=estimate(defaults);
eq([t.eligible,t.offer,t.yes,t.videos,t.grants],[180000,72000,21600,20520,17442]);
eq([t.total,t.boost,t.inter,t.train,t.speed,t.delta].map(x=>+x.toFixed(2)),[546.56,143.64,187.55,117.6,9.58,119.51]);
eq(estimate({...defaults,adult:0}).total,0);
eq(estimate({...defaults,ready:0}).boost,0);
eq(estimate({...defaults,exempt:100}).total,t.boost+t.speed);
eq(estimate({...defaults,accept:0}).total.toFixed(2),'427.06');
const at=estimate({...defaults,accept:t.rateAtParity});
eq(at.boost.toFixed(2),(at.train+at.inter).toFixed(2));
const plan=fs.readFileSync(path.join(__dirname,'PLAN.md'),'utf8');
for (const link of plan.matchAll(/\]\(([^)]+)\)/g))if(!link[1].startsWith('https:'))eq(fs.existsSync(path.join(__dirname,link[1].split('#')[0])),true);
for(let i=11;i<=20;i++){
 const room=fs.readFileSync(path.join(__dirname,'../../../Docs/LevelDesign/COghe/PetFlood/C'+i+'/README.md'),'utf8');
 const mark=plan.split('\n').find(l=>l.startsWith('| C'+i+' ')).match(/P(\d+) \((\d+),(\d+)\)/);
 const pad=+mark[1];
 eq(room.includes('| '+pad+' | '+mark[2]+', '+mark[3]+' | Bệ'),true);
 eq([2,Math.floor((i+4)/2)+1,i+3].includes(pad),false);
}
console.log(checks+' checks passed for model, local links, powers and C11–20 anchors.');
