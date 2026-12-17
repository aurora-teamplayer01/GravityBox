// Schematic only. Positions are drawing units, never Unity body coordinates.
const Abyss = (() => {
  const stages = [
    ['Chạm kính',1,1,'Nằm sát nền, hai râu đèn lệch nhau. Khi chủ chạm kính, một giọt mực ở chân cũng chạm đúng chỗ đó.'],
    ['Mầm vây',3,1,'Vây bên hay đón bóng nhô lên thành một nếp. Lần đầu bé biết búng bóng lại thay vì lấy bụng đỡ.'],
    ['Cánh lướt',6,3,'Hai vây trải ngang như cá đuối. Búng nhẹ mép vây, nó quạt bóng lăn về phía chủ.'],
    ['Hàm hoa',11,7,'Thân cong lên, vây dựng và đường sáng dọc hé thành miệng. Vệt mực ngắn cuộn táo, hai đèn chớp thành lời chào.'],
    ['Dải lụa',17,12,'Mép vây tách dải. Vuốt một đường, hai dải giăng võng hứng bóng. Hai mép cùng chuyển động theo gân chính.'],
    ['Túi sóng',25,18,'Nếp võng cuộn thành túi, ba đốm má lặp lại trên mép túi. Chạm nhẹ, nó trả quả bóng đang giấu.'],
    ['Đôi tua',34,25,'Thân vươn cao, hai tua ở chân có thể cuộn riêng. Một bên đón bóng, bên kia đưa tới mặt trống.'],
    ['Nhịp đôi',44,35,'Dải vây tách thành hai nhánh cong. Hai tua thay nhau gõ lại đoạn nhịp người chơi hay đánh.'],
    ['Áo choàng',56,47,'Khi ngủ, màng vây khép quanh thân. Nghe tiếng bóng quen, bé mở hé một bên mắt rồi tung vây.'],
    ['Vòm triều',70,60,'Vây mở thành một vòm sáng. Bé hứng bóng về bên quen, gõ nhịp cũ rồi đưa đầu tua đến ngón tay như lần đầu chạm kính.']
  ];
  // Same rest lattice test as CohesiveOrganism.Initialize, rotated to show depth.
  const rest = [];
  for(let y=-1.5;y<=1.5;y++)for(let z=-1.5;z<=1.5;z++)for(let x=-1.5;x<=1.5;x++)
    if(x*x+y*y+z*z<=2.75)rest.push([x,y,z]);
  const bonds = [];
  rest.forEach((v,i)=>rest.slice(0,i).forEach((w,j)=>{
    if(v.reduce((s,n,k)=>s+(n-w[k])**2,0)===1)bonds.push([i,j]);
  }));
  const count = (e,gym) => gym || e<2 ? 0 : e<6 ? 4 : 8;
  const clamp = (n,a,b)=>Math.max(a,Math.min(b,n));
  function create(e,gym) {
    const n=count(e,gym);
    const originY=[295,294,277,249,259,248,231,235,245,230][e];
    const spread=[0,0,163,130,182,152,153,181,140,191][e];
    const fanY=[0,0,-26,-65,8,-46,-87,-47,36,-96][e];
    const chains=[];
    const colors=['#76fcee','#77c1fa','#ce98ff','#ff9978'];
    function pose(id) {
      const [x,y,z]=rest[id], depth=x*.42+z*.91;
      const relative=(y+1.5)/3;
      const tilt=gym?0:Math.sin(relative*Math.PI)*-14;
      const posY=originY-26;
      const pX=320+tilt+(x*.91-z*.42)*(gym?40:38+relative*9);
      const pY=(gym?260-y*40:361+(posY-361)*relative)+depth*11;
      return [pX,pY,depth];
    }
    const core=rest.map((_,i)=>pose(i));
    for(let i=0;i<n;i++){
      const side=i%2?1:-1, role=Math.floor(i/2), reach=side<0?0.82:1, h=originY;
      const upper=[58,h-19],s=spread;
      const layout=[
        [[21,h-28],[35,h-78*reach],[69,h-128*reach],[99,h-124*reach],[118,h-88*reach]],
        [upper,[89,h-30],[125,h-37+fanY*.3],[125+s*.35,h-22+fanY*.7],[67+s,h+fanY]],
        [[57,h+24],[95,h+39],[124,h+47],[147,h+58],[171,h+66]],
        [[49,340],[104,353],[157,354],[199,326],[182,291]]
      ];
      if(e===8){
        layout[1]=[upper,[128,h-46],[187,h-23],[203,h+41],[152,h+90]];
        layout[2]=[[51,h+20],[86,h+43],[94,h+78],[68,h+98],[15,h+123]];
      }
      if(e===9){
        layout[1]=[upper,[132,h-8],[206,h-42],[214,h-103],[147,h-153]];
        layout[2]=[[51,h+24],[119,h+54],[188,h+58],[233,h+10],[255,h-38]];
      }
      if(e===7)layout[2]=[[52,h+26],[130,h+46],[187,h+55],[208,h+25],[182,h+11]];
      const coords=layout[role].map(([x,y])=>[320+side*x,y]);
      chains.push({role,color:colors[role],p:coords.map(([x,y],k)=>({
        x,y,px:x,py:y,rx:x,ry:y,l:k?Math.hypot(x-coords[k-1][0],y-coords[k-1][1]):0
      }))});
    }
    // Small damped 2D secondary-chain illustration. Core display follows a prescribed lean.
    function step(dx,dy) {
      const x=clamp(dx,-44,44),y=clamp(dy,-38,28);
      for(let i=0;i<core.length;i++){
        const s=(rest[i][1]+1.5)/3, home=pose(i);
        core[i][0]=home[0]+x*s;core[i][1]=home[1]+y*s;
      }
      for(const {p,role} of chains){
        const f=role===3?.16:role===2?.72:1;
        p[0].x=p[0].rx+f*x;p[0].y=p[0].ry+f*y;
        for(let j=1;j<=4;j++){
          const a=p[j],ox=a.x,oy=a.y;
          const spring=.08-j*.008;
          a.x+=(a.x-a.px)*.86+(a.rx+f*x-a.x)*spring;
          a.y+=(a.y-a.py)*.86+(a.ry+f*y-a.y)*spring;
          a.px=ox;a.py=oy;
        }
        for(let pass=0;pass<4;pass++)for(let j=4;j>=1;j--){
          const a=p[j],b=p[j-1],u=a.x-b.x,v=a.y-b.y;
          const err=(1-a.l/Math.max(.001,Math.hypot(u,v)))*(j===1?1:.5);
          a.x-=u*err;a.y-=v*err;
          if(j>1){b.x+=u*err;b.y+=v*err}
        }
      }
    }
    return {core,chains,step,originY};
  }
  return {stages,rest,bonds,count,create};
})();
if(typeof module!=='undefined')module.exports=Abyss;
