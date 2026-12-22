// Local planning tool. No ad code, network requests, payments or device identifiers.
(function(root){
  const wait=[0,15,30,90,180,360,600,900,1500,2400,3600];
  const caps=[0,0,0,0,0,1,2,3,3,3,3];
  function evolution(stage,left,earned){
    const ready=left>=300 && caps[stage]>earned;
    return {ready, after:ready?Math.max(0,left-300):left, quota:Math.max(0,caps[stage]-earned)};
  }
  function gate(state,action){
    const s={...state};
    let opportunity=false,reason='';
    if(action==='boost'){
      s.video=true;s.recent=true;reason='Đã xem thưởng ở lượt này';
    } else if(action==='gap'){
      s.recent=false;reason='Đã qua khoảng nghỉ và có đủ thao tác mới';
    } else if(action==='retry'){
      reason='Retry giữ nguyên vé';
    } else if(action==='train'){
      s.training=1-s.training;opportunity=s.training===0;
      reason=opportunity?'Đủ hai bài tập':'Đã hoàn thành 1/2 bài';
    } else if(action==='early'){
      s.video=false;reason='C01–03 miễn xen kẽ';
    } else if(action==='win'){
      opportunity=!s.video;reason=opportunity?'Hoàn tất phòng từ C04':'Miễn xen kẽ vì đã hiện video trong vé này';s.video=false;
    }
    if(opportunity){
      if(!s.adult)reason='Hồ sơ không thuộc nhóm quảng cáo';
      else if(s.removed)reason='Đã có quyền tắt quảng cáo';
      else if(s.recent)reason='Đang trong khoảng nghỉ 90 giây hoặc chưa đủ thao tác';
      else if(s.count>=4)reason='Đạt giới hạn 4 lần trong phiên thử';
      else if(!s.fill)reason='Không có quảng cáo sẵn, bỏ lượt';
      else { s.count+=1;s.recent=true;return {state:s,reason,show:true}; }
    }
    return {state:s,reason,show:false};
  }
  const defaults={dau:10000,adult:25,rooms:2.4,safe:50,accept:30,ready:80,show:95,earned:85,
    rewardCPM:7,interCPM:4,pass:40,win:75,training:2,exempt:2,
    banner:3,bannerCPM:.4,evo:0.04,skip:60};
  function estimate(p){
    // Averages per qualified adult-day, 30 days, one optional boost opportunity per ticket.
    const days=p.dau*p.adult/100*30;
    const can=1-p.exempt/100;
    const eligible=days*p.rooms;
    const offer=eligible*p.safe/100*p.ready/100;
    const yes=offer*p.accept/100;
    const videos=yes*p.show/100;
    const grants=videos*p.earned/100;
    const boost=videos*p.rewardCPM/1000;
    const speed=days*p.evo*p.skip/100*p.ready/100*p.show/100*p.rewardCPM/1000;
    const interUnit=can*p.win/100*p.pass/100*p.interCPM/1000;
    const inter=(eligible-videos)*interUnit;
    const train=days*p.training/2*can*p.pass/100*p.interCPM/1000;
    const banner=days*p.banner*can*p.bannerCPM/1000;
    const total=boost+speed+inter+train+banner;
    const displaced=videos*interUnit;
    const rateAtParity=offer*p.show/100*p.rewardCPM>0?
      100*(eligible*interUnit+train)/(offer*p.show/100*(p.rewardCPM/1000+interUnit)):null;
    return {eligible,offer,yes,videos,grants,boost,speed,inter,train,banner,total,displaced,delta:boost-displaced,rateAtParity};
  }
  const api={wait,caps,evolution,gate,defaults,estimate};
  if(typeof module!=='undefined')module.exports=api;else root.ReviewAds=api;
})(globalThis);
