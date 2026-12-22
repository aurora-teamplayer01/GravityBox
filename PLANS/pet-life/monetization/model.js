/* COghe Pet Life | hypothetical monthly model. No telemetry or remote services. */
(function (root) {
  'use strict';
  const base = {
    dau:10000, stick:25, ads:25, shop:30, exempt:2, fee:15, refunds:2, ops:250, ua:0, clubCost:600,
    rewardRate:0.38, rewardFill:82, rewardE:7,
    bannerRate:0.22, bannerFill:80, bannerE:0.4,
    interRate:0.12, interFill:85, interE:4,
    buyers:1, basket:2.69, reach:35, remove:0.15, removePrice:2.99, members:0.35, clubPrice:3.99, cannibal:10
  };
  const cases = {
    low:{...base, stick:20,ads:10,shop:15,rewardRate:.18,rewardFill:60,rewardE:3,bannerRate:.10,bannerFill:65,bannerE:.15,
      interRate:.06,interFill:65,interE:1.5,buyers:.35,basket:2.19,reach:20,remove:.06,members:.10,fee:30,refunds:4},
    mid:base,
    high:{...base,stick:32,ads:45,shop:45,rewardRate:.65,rewardFill:90,rewardE:12,bannerRate:.35,bannerFill:90,bannerE:.8,
      interRate:.18,interFill:90,interE:7,buyers:2,basket:3.49,reach:55,remove:.35,members:.85}
  };
  const paths = {
    shop:{reward:false,banner:false,inter:false,remove:false,club:false},
    start:{reward:true,banner:false,inter:false,remove:false,club:false},
    ads:{reward:true,banner:true,inter:true,remove:true,club:false},
    all:{reward:true,banner:true,inter:true,remove:true,club:true}
  };
  function calculate(p, path) {
    const days=30, mau=p.dau*100/p.stick, audience=p.dau*p.ads/100, store=mau*p.shop/100;
    const forced=path.inter||path.banner, pool=audience*(1-p.exempt/100);
    const income=(1-p.fee/100)*(1-p.refunds/100);
    const impressions={}, lines={};
    for (const ad of ['reward','inter','banner']) {
      const daily = ad==='reward'?audience:pool;
      impressions[ad]=path[ad]?daily*days*p[ad+'Rate']*p[ad+'Fill']/100:0;
      lines[ad]=impressions[ad]*p[ad+'E']/1000;
    }
    // Remove Ads can only be offered to adult store users actually exposed.
    // Approximate overlap by the smaller eligible pool and distribution of exposures across the month.
    const seen=Math.min(store,pool*100/p.stick*p.reach/100,
       impressions.inter+impressions.banner);
    const reachable=forced && path.remove ? seen:0;
    const orders=store*p.buyers/100;
    const removals=reachable*p.remove/100, members=path.club?store*p.members/100:0;
    const lost=members>0?orders*p.basket*p.cannibal/100:0;
    const gross=orders*p.basket-lost+removals*p.removePrice+members*p.clubPrice;
    lines.art=(orders*p.basket-lost)*income;
    lines.remove=removals*p.removePrice*income;
    lines.club=members*p.clubPrice*income;
    const iap=gross*income, ads=lines.reward+lines.banner+lines.inter, net=iap+ads;
    const costs=p.ops+p.ua+(path.club?p.clubCost:0);
    return {lines,impressions,mau,audience,pool,store,orders,removals,members,gross,net,ads,iap,costs,
      result:net-costs, arpdau:p.dau?net/p.dau/days:0,
      clubThreshold:income*p.clubPrice>0?Math.ceil((p.clubCost+lost*income)/(income*p.clubPrice)):null,
      breakEven:net>0?Math.ceil(p.dau*costs/net):null};
  }
  const api={cases,paths,calculate};
  if(typeof module!=='undefined') module.exports=api;
  else root.PetPlan=api;
})(globalThis);
