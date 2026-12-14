// Design experiment, shared by the offline sketchbook and the pacing checks.
// Order throughout: strength, agility, endurance, intelligence.
(function(scope) {
  'use strict';
  const ranks = [1,3,6,10,15,21,28,36,45,55,66];
  const runs = [0,2,8,16,28,42,60,82,108,138,172];
  const stat = ['Sức mạnh','Nhanh nhẹn','Sức bền','Trí tuệ'];
  const lines = ['Hàm núi','Quỷ lướt','Giáp gai','Mực sao'];
  const hybrids = {'01':'Cá đuối sấm','02':'Tê giác dung nham','03':'Quỷ càng sao','12':'Rồng sứa','13':'Dơi tinh vân','23':'Ốc tiên tri'};
  const sum = t=>t.reduce((a,b)=>a+b,0);
  function gate(n) {
    if(!Number.isInteger(n)||n<1) throw Error('Stage must be positive');
    const extra=Math.max(n-10,0);
    const level=ranks[Math.min(10,n)]+extra*12;
    const clears=runs[Math.min(10,n)]+extra*38;
    const cost=clears-(n<=10?runs[n-1]:clears-38);
    return {n,level,xp:30*(level-2),clears,min:n===1?0:Math.floor(clears/2),
      total:clears*5,drops:cost*3,cores:cost,fresh:n===1?2:4};
  }
  function missing(n,p) {
    const g=gate(n), m=[];
    if(p.xp<g.xp)m.push('XP');
    if(Math.min(...p.stats)<g.min)m.push('4 stats');
    if(sum(p.stats)<g.total)m.push('total');
    if(p.fresh<g.fresh)m.push('fresh');
    if(p.drops<g.drops)m.push('Drops');
    if(p.cores<g.cores)m.push('cores');
    return m;
  }
  function traits(total,last) {
    const recent=total.map((v,i)=>v-last[i]);
    if(recent.some(v=>v<0))throw Error('invalid history');
    const p=total.map((v,i)=>v/(sum(total)||1));
    const q=recent.map((v,i)=>sum(recent)?v/sum(recent):p[i]);
    const w=p.map((v,i)=>Math.round((.35*v+.65*q[i])*10000));
    const order=[0,1,2,3].sort((a,b)=>w[b]-w[a] || recent[b]-recent[a] || a-b);
    const [a,b,,d]=order;
    const key=w[a]-w[d]<=1000?'all':w[b]>=2800 && w[a]-w[b]<=1400?
      [a,b].sort().join(''):String(a);
    return {key,w,order,name:key==='all'?'Quỷ nhật thực':hybrids[key]||lines[a]};
  }
  const data={gate,missing,traits,sum,stat,lines,hybrids};
  if(typeof module!=='undefined'&&module.exports)module.exports=data;
  else scope.petModel=data;
})(globalThis);
