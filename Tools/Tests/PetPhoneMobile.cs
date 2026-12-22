// Staged only in the optional iOS instrumented player. No user save directory.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        IEnumerator<PetTouch> mobileScript;
        static PetTouch MobileTap(float x,float y,bool down=true)=>
            new PetTouch{X=x,Y=y,Down=down,Held=down,Up=!down};
        static void MobileExpect(bool ok,string what){
            if(!ok)throw new InvalidOperationException("Mobile UI test stopped at "+what);
        }
        void MobilePhase(Pass phase){
            PhoneEnter(phase);
            if(phase!=Pass.settle)PetMark(trialStage,branch);
        }
        void PhoneMobileFrame(){
            try{
                if(mobileScript.MoveNext())p=mobileScript.Current;
                else PhoneEnd(1);
            }catch(Exception e){
                Debug.LogError(e);
                PhoneEnd(-1);
            }
        }
#if PET_MINI_LAB
        // Real display clock and gameplay input. In this trace branch is the
        // shelf card, stage is its zero-based challenge or lesson index.
        IEnumerator<PetTouch> PhoneMiniRoute(){
            while(PetNow()-since<2.5)yield return default;
            int visited=0;
            for(int card=0;card<ShelfCount;card++){
                ShelfEntry(card,out int sport,out int reflex,out int pack);
                bool game=(uint)pack>=PackSkills.Length;
                int count=game?PetLifeModel.ArcadeTiers:Actions[sport].Length;
                for(int i=0;i<count;i++){
                    branch=card;trialStage=i;
                    MobilePhase(Pass.settle);
                    agilityGame=reflex;
                    ChooseLesson(sport,i,game);
                    Page playing=game?Page.Arcade:Page.Exercise;
                    MobileExpect(page==playing && skill==sport && lesson==i,"open "+card+"/"+i);
                    yield return default;
                    MobilePhase(Pass.mini);
                    double duration=i==count-1?5.5:3.25;
                    while(page==playing && PetNow()-since<duration && !(game?arcade.Won:exercise.Won)){
                        yield return game?arcade.Demo(dt):exercise.Demo(dt);
                    }
                    MobileExpect(page==playing && d.Run!=null && d.Need[2]==100 &&
                        (!game || !arcadePaused),"play "+card+"/"+i);
                    visited++;
                    MobilePhase(Pass.menu);
                    if(game){QuietArcade();PickArcade();}
                    m=PetLifeModel.MiniGameLab();
                    Go(Page.Train);
                    while(PetNow()-since<.23)yield return default;
                }
                Debug.Log("PET_MINI_PHONE played="+visited);
            }
            MobileExpect(visited==57 && d.Run==null && m.MiniLab,"all 57");
            MobilePhase(Pass.end);
            while(PetNow()-since<.55)yield return default;
        }
#endif
        IEnumerator<PetTouch> PhoneMobileRoute(){
            while(PetNow()-since<2.5)yield return default;
            MobileExpect(page==Page.Home&&d.Stage==2,"E2 Home");
            MobilePhase(Pass.home);
            while(PetNow()-since<6)yield return default;

            MobilePhase(Pass.touch);
            for(int swipe=0;swipe<5;swipe++){
                double t=PetNow();
                float start=px-46,x=start;
                yield return MobileTap(x,433);
                while(PetNow()-t<.64){
                    float next=start+98*Mathf.Clamp01((float)(PetNow()-t)/.64f);
                    yield return new PetTouch{X=next,Y=433,DX=next-x,Held=true};
                    x=next;
                }
                yield return MobileTap(x,433,false);
                while(PetNow()-t<1.4)yield return default;
            }
            MobileExpect(page==Page.Home&&d.Need[3]>69,"soothe");
            while(time<until+.15f)yield return default;
            MobilePhase(Pass.orbit);
            float last=195;
            yield return MobileTap(last,121);
            float maxTurn=0;
            while(PetNow()-since<6){
                float x=195+153*Mathf.Sin((float)(PetNow()-since)*2.0943951f);
                maxTurn=Mathf.Max(maxTurn,Mathf.Abs(tilt));
                yield return new PetTouch{X=x,Y=121,Held=true,DX=x-last};
                last=x;
            }
            yield return MobileTap(195,121,false);
            MobileExpect(maxTurn>45,"rotation");
            MobilePhase(Pass.feed);
            yield return MobileTap(57,621);
            yield return MobileTap(57,621,false);
            MobileExpect(page==Page.Kitchen,"kitchen");
            while(clock<1)yield return default;
            float prevX=75,prevY=579;
            yield return MobileTap(75,579);
            while(clock<5){
                float x=75+111*Mathf.Clamp01(clock-1)+47*Mathf.Sin((clock-1)*4);
                float y=579-175*Mathf.Clamp01(clock-1)+28*Mathf.Sin((clock-1)*3);
                yield return new PetTouch{X=x,Y=y,Held=true,DX=x-prevX,DY=y-prevY};
                prevX=x;prevY=y;
            }
            yield return MobileTap(185,411,false);
            MobileExpect(d.Need[0]>65,"apple");
            while(clock<7)yield return default;
            yield return MobileTap(39,48);
            yield return MobileTap(39,48,false);
            MobilePhase(Pass.egg);
            yield return MobileTap(300,688);
            yield return MobileTap(300,688,false);
            MobileExpect(page==Page.Evolve,"egg");
            while(clock<5)yield return default;
            for(int s=0;s<4;s++){
                m=MobilePreview();
                Go(Page.Home);
                yield return default;
                MobilePhase(Pass.menu);
                yield return MobileTap(100,688);
                yield return MobileTap(100,688,false);
                MobileExpect(page==Page.Train,"training");
                while(clock<1.8)yield return default;
                float x=104+s%2*181,y=286+s/2*191;
                yield return MobileTap(x,y);
                yield return MobileTap(x,y,false);
                MobileExpect(page==Page.GamePath&&skill==s,"card "+s);
                while(clock<.9)yield return default;
                MobilePhase((Pass)((int)Pass.smash+s));
                yield return MobileTap(191,282);
                yield return MobileTap(191,282,false);
                MobileExpect(page==Page.Arcade&&arcadeIndex==s&&arcadeTier==0,"launch "+s);
                while(page==Page.Arcade&&PetNow()-since<60)yield return arcade.Demo(dt);
                MobileExpect(page==Page.Bonus&&d.Run.Won&&Math.Abs(d.Need[2]-64)<.5,"finish "+s);
                MobilePhase(Pass.settle);
                while(clock<.65)yield return default;
            }
            MobilePhase(Pass.end);
            Go(Page.Home);
            while(clock<.65)yield return default;
        }
    }
}
