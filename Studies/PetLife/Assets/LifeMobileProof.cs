#if UNITY_STANDALONE
using System;
using System.Collections;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Only for synthetic album fixtures. The opening and campaign
        // proofs earn every prerequisite through gameplay instead.
        static void SeedMoltRoute(PetState state){
            if(state.Stage==1){
                for(int i=0;i<4;i++){
                    int index=PetLifeModel.LessonIndex(1,i);
                    state.Clears[index]=Math.Max(1,state.Clears[index]);
                    state.Lessons|=1<<index;
                }
                state.CampaignWins=Math.Max(4,state.CampaignWins);
            }
            if(state.Stage>=2)state.CampaignThisStage=true;
        }

        // A disposable day-one pet, in exactly the state used for the HUD comparison.
        // Normal startup and both real household slots are independent of this sample.
        static PetLifeModel MobilePreview(Func<long> now=null){
            var sample=new PetLifeModel(null,now,"0123456789abcdef0123456789abcdef");
            var data=sample.Data;
            data.Age=4;data.Intro=true;
            for(int stage=0;stage<=2;stage++){
                var g=sample.Goal;
                data.XP=g.XP;data.Wins=g.Fresh;data.Drops=g.Drops;data.Crystals=g.Crystals;
                for(int i=0;i<4;i++){
                    data.Stats[i]=Math.Max(g.Min,data.Stats[i]);data.Need[i]=95;
                }
                data.Stats[stage==0?0:2]+=Math.Max(0L,g.Total-sample.Total);
                SeedMoltRoute(data);
                if(stage!=2&&!sample.Evolve())throw new InvalidOperationException("Temporary pet requires E2");
            }
            data.Need[0]=65;data.Need[1]=74;data.Need[2]=70;data.Need[3]=69;
            sample.Save();
            return sample;
        }

#if UNITY_STANDALONE && !UNITY_IOS
        IEnumerator MobileProof(){
            m=MobilePreview(()=>fake);
            Check(d.Stage==2&&d.PetDay==1&&!m.Ready,"mobile sample");
            int drops=d.Drops,gems=d.Crystals;
            Go(Page.Home);
            for(int i=0;i<25;i++)yield return null;
            Shot("home");
            yield return null;
            var visits=new (int x,int y,Page where,string photo)[]{
                (100,688,Page.Train,"train"),(195,755,Page.Map,"campaign"),(300,688,Page.Evolve,"evolve"),
                (241,621,Page.Sun,"rest"),(241,621,Page.Sun,null),
                (58,621,Page.Kitchen,"feed"),(149,621,Page.Bath,"wash"),
                (333,621,Page.Toys,"play"),(67,49,Page.Rest,"status"),
                (346,55,Page.Settings,"settings"),(284,56,Page.Album,"album")
            };
            foreach(var v in visits){
                yield return Press(v.x,v.y);yield return Release(v.x,v.y);
                Check(page==v.where,"shortcut "+v.photo);
                if(v.where==Page.Map)Check(skill==1 && d.Run==null,"campaign landing");
                for(int i=0;i<17;i++)yield return null;
                if(v.photo!=null){Shot(v.photo);yield return null;}
                if(v.where==Page.Evolve){
                    yield return Press(195,721);yield return Release(195,721);
                    Check(page==Page.Sleep&&!d.Sleeping,"next action opens pod without starting");
                }else if(v.where==Page.Sun){
                    Check(choosingRest&&!d.Sleeping,"two ways to recharge");
                    int x=v.photo!=null?286:104;
                    yield return Press(x,654);yield return Release(x,654);
                    Check(!choosingRest&&page==(x==104?Page.Sleep:Page.Sun),"rest choice");
                }else if(v.where==Page.Kitchen){
                    double before=d.Need[0];
                    yield return Press(75,579);yield return Press(142,492,false);
                    Shot("drag");yield return Press(180,426,false);yield return Release(180,426);
                    Check(d.Need[0]>before,"free apple drag");
                }
                yield return Press(39,48);yield return Release(39,48);yield return null;
                Check(page==Page.Home,"back from "+v.photo);
                Check(!d.Sleeping&&d.PetDay==1&&d.Need[2]==70&&m.SunLeft==30&&d.Crystals==gems&&d.Drops==drops,"no silent charge");
            }
            // A new Home hint resolves at tap time, including the case where
            // the pet has enough energy but needs a new day to evolve.
            yield return Press(195,225);yield return Release(195,225);
            Check(page==Page.Sleep&&!d.Sleeping&&d.Drops==drops,"thought opens the right room");
            Debug.Log("PET_UI_PASS home, train, evolve, both rest choices, snack drag, wash, play, profile, settings, book");
        }
#endif
    }
}
#endif
