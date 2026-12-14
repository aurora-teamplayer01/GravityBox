// node PLANS/pet-evolution/simulate.cjs > PLANS/pet-evolution/RESULTS.md
'use strict';
const assert=require('node:assert/strict');
const {gate,missing,traits,sum}=require('./evolution.js');
const secondary=[2,0,3,1];
const costs=[5,3,0,7,0], hourly=[3,1.5,1.5,2,2];
const profiles=[
 ['Thưa',1,1,'rotate',0],
 ['Đều',2,2,'rotate',0],
 ['Chuyên Nhanh',2,2,'focus',0],
 ['Chỉ Nhanh',2,2,'only',0],
 ['Chỉ Nhanh, bù điểm phụ',2,2,'assist',0],
 ['Đều, tiêu 60%',2,2,'rotate',3],
 ['Đều, tiêu 60% có giữ quỹ',2,2,'rotate',3,true],
 ['Nhiều',3,3,'rotate',0]
];
function simulate([name,sessions,volume,style,spend,reserve]){
  const p={xp:0,stats:[0,0,0,0],cores:0,drops:0,fresh:0}, days=[], history=[];
  let needs=[35,45,80,85,45],clears=0,late=0,spent=0,scarcity='',prev=[0,0,0,0];
  function care(){
    needs=needs.map(v=>{if(v>60)return v;p.xp+=10;return 85;});
  }
  function check(day){
    const n=days.length+1,g=gate(n),wait=missing(n,p);
    if(wait.length){scarcity=wait.join(', ');return;}
    days.push(day);
    history.push([n,day,clears,p.xp,...p.stats,traits(p.stats,prev).name,p.drops-g.drops,p.cores-g.cores]);
    prev=p.stats.slice();p.fresh=0;p.drops-=g.drops;p.cores-=g.cores;
    assert(p.cores>=0&&p.drops>=0);
  }
  for(let session=0;session<365*sessions&&days.length<10;session++){
    const day=1+Math.floor(session/sessions);
    if(session)needs=needs.map((v,i)=>Math.max(0,v-hourly[i]*24/sessions));
    care();check(day);
    const count=session===0?2:volume;
    for(let k=0;k<count&&days.length<10;k++){
      assert(needs[0]>=25&&needs[3]>=25);
      let a=clears%4;
      if(style==='only'||style==='assist')a=1;
      if(style==='focus'){
        a=1;
        if(clears%2===1 && Math.min(...p.stats)<gate(days.length+1).min){
          a=p.stats.indexOf(Math.min(...p.stats));late++;
        }
      }
      const b=style==='assist' && days.length>0
        ? [0,2,3].sort((i,j)=>p.stats[i]-p.stats[j])[0] : secondary[a];
      p.stats[a]+=4;p.stats[b]++;
      p.fresh++;p.drops+=5;p.cores++;clears++;
      needs=needs.map((v,i)=>Math.max(0,v-costs[i]));
      const paid=reserve?Math.min(spend,Math.max(0,p.drops-gate(days.length+1).drops)):spend;
      p.drops-=paid;spent+=paid;
      care();check(day);
    }
  }
  assert.equal(sum(p.stats),clears*5);
  return {name,days,late,history,spent,scarcity};
}
const outcomes=profiles.map(simulate);
assert.equal(outcomes[3].days.length,1);
assert.equal(outcomes[1].days[0],1);
assert.equal(outcomes[2].days.length,10);
assert.equal(outcomes[4].days.length,10);
assert.equal(outcomes[5].history[0][2],3);
assert.equal(outcomes[6].history[0][2],2);
assert.deepEqual(traits([25,25,25,25],[0,0,0,0]).key,'all');
assert.equal(traits([40,40,10,10],[0,0,0,0]).key,'01');
assert.equal(traits([104,8,8,36],[104,8,8,8]).key,'3');
// GENOME.md: all ten transitions must be reachable with the four actual games.
// Isolate training and affordability by granting exactly the required care XP.
const route=[
  [0,2,0,0], [1,5,1,1], [2,10,2,2], [3,17,4,4], [4,24,6,8],
  [5,31,7,17], [7,39,10,26], [10,48,14,36], [14,59,18,47], [18,71,23,60]
];
const points=games=>games.map((n,i)=>4*n+games[secondary.indexOf(i)]);
let before=[0,0,0,0],spentDrops=0,spentCores=0;
route.forEach((games,i)=>{
  const totals=points(games),runs=sum(games),g=gate(i+1);
  const player={stats:totals,xp:g.xp,fresh:runs-sum(before),drops:5*runs-spentDrops,cores:runs-spentCores};
  assert(games.every((v,j)=>v>=before[j]));
  assert.deepEqual(missing(i+1,player),[]);
  assert.equal(traits(totals,points(before)).key,i<5?'1':'13');
  if(i===5){
    const alt=points([5,40,7,8]);
    assert.deepEqual(alt,[60,168,33,39]);
    assert.deepEqual(missing(6,{...player,stats:alt}),[]);
    assert.equal(traits(alt,points(before)).key,'1');
  }
  before=games;spentDrops+=g.drops;spentCores+=g.cores;
});
const e1Keys=new Set();
for (let i=0;i<4;i++) for (let j=0;j<4;j++){
  const games=[0,0,0,0];games[i]++;games[j]++;
  const stats=points(games);
  assert.deepEqual(missing(1,{xp:30,stats,drops:10,cores:2,fresh:2}),[]);
  e1Keys.add(traits(stats,[0,0,0,0]).key);
}
assert.equal(e1Keys.size,10);
for(let n=2;n<=1000;n++){
  const g=gate(n),b=gate(n-1);
  assert(g.xp>b.xp && g.clears>b.clears && g.total>=4*g.min && g.cores===g.clears-b.clears);
}
const table=(h,rows)=>['| '+h.join(' | ')+' |','|'+h.map(()=>'---').join('|')+'|',...rows.map(r=>'| '+r.join(' | ')+' |')].join('\n');
console.log('# Kiểm tra nhịp chơi · mô hình 0.1\n');
console.log('Chạy từ gốc repo bằng `node PLANS/pet-evolution/simulate.cjs`. Các con số là kết quả của lịch giả định, không phải dữ liệu người chơi.\n');
console.log('## Ngày sớm nhất đạt từng lần tiến hoá trong lịch mô phỏng\n');
console.log(table(['Hồ sơ',...Array.from({length:10},(_,i)=>'E'+(i+1))],outcomes.map(o=>[o.name,...Array.from({length:10},(_,i)=>o.days[i]??'—')])));
console.log('\nNgày đầu tính là 1. Dấu — nghĩa là không đạt trong 365 ngày. Mỗi hồ sơ hoàn thành đúng hai lượt ở phiên đầu, sau đó chơi theo lịch bên dưới. Mỗi lượt mặc định thành công, không tính phút trôi trong phiên. Chăm đầy mọi nhu cầu ≤60 lên 85 mỗi lần mở và sau mỗi lượt. Tiến hoá ngay khi đủ, không dùng quà, quảng cáo, thưởng mở màn hay tiền từ save cũ.\n');
console.log('- Thưa 1 phiên × 1 lượt/ngày, Đều 2 × 2, Nhiều 3 × 3. Các phiên cách đều nhau. Luân phiên Mạnh → Nhanh → Bền → Trí.\n- Chuyên Nhanh 2 × 2. Lượt lẻ luyện Nhanh. Lượt chẵn bù chỉ số thấp nhất nếu dưới sàn kỳ kế, còn lại luyện Nhanh. Chỉ Nhanh 2 × 2 chỉ nhận Nhanh và Mạnh.\n- Tiêu 60% trừ 3/5 Drops sau mỗi lượt, trước xét tiến hoá. Có giữ quỹ thì chỉ tiêu phần vượt giá kỳ gần nhất, tối đa 3. Đây là thử sức chịu đựng của cấu hình, không phải hành vi mua quan sát được.\n');
console.log('Chỉ Nhanh, bù điểm phụ dùng bài bổ trợ sau E1. Mỗi lượt vẫn nhận +4 Nhanh, nhưng +1 chuyển sang hệ yếu nhất trong ba hệ khác. Đây là một biến thể chủ động có thao tác bổ trợ. Mô hình giả định luôn hoàn thành phần này. Nếu không bù, người chỉ chơi Nhanh sẽ không đạt sàn Bền và Trí ở E2.\n');
console.log('## Điều kiện cân bằng do thiết kế đề xuất\n');
console.log(table(['Kỳ','Lv','XP tổng','Sàn mỗi hệ','Tổng điểm','Lượt mới ≥','Drops trả','Lõi trả'],Array.from({length:11},(_,i)=>Object.values(gate(i+1))).map(([n,l,x,c,m,t,d,k,f])=>[n,l,x,m,t,f,d,k])));
for(const o of [outcomes[1],outcomes[2]]){
  console.log('\n## '+o.name+' · số dư sau khi trừ giá từng kỳ\n');
  console.log(table(['Kỳ','Ngày','Lượt tổng','XP','Mạnh','Nhanh','Bền','Trí','Dáng chủ đạo','Drops','Lõi'],o.history));
}
console.log('\nMô hình chỉ dùng bốn trò nền. Nó chưa tính thời gian học, tỷ lệ thua, ngủ dài, điều kiện hồi sinh, đổi giờ, chi phí trang trí thật, việc chủ động giữ dáng hoặc phiên bỏ dở. Bảng kiểm tra được luồng tài nguyên theo giả định. Cần playtest để hiệu chỉnh thời gian và mức thích thú.');
