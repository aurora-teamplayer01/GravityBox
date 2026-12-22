#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Reach the shortest sleep timer without replaying the guided rooms
        // (which normally raise COghe to level 3). No real save is attached.
        void StartDayPreview(){
            d.Age=4;d.Intro=true;d.XP=8;
            for(int i=0;i<4;i++)d.Need[i]=i==2?65:85;
            m.Save();
        }

        // A day-one E2 with the next milestone otherwise paid for.
        // Exercise the real solar drag, checklist, one-tap nap, wake and reward controls.
        IEnumerator DaysProof(){
            d.Age=4;d.Intro=true;m.Save();
            for(int i=0;i<2;i++){PrepareMolt();Check(m.Evolve(),"E2 fixture");}
            PrepareMolt();d.PetDay=1;d.Need[2]=70;
            Go(Page.Home);yield return null;
            Shot("home");yield return null;
            Go(Page.Sun);yield return null;
            for(int i=0;i<900&&m.CanSun;i++)
                yield return Press(195+109*Mathf.Sin(clock*.7f),490,i==0);
            yield return Release(190,475);
            Check(!m.CanSun && d.Need[2]==100 && m.SunLeft==0,"one solar dose");
            Check(gainNeed==2&&gainText=="Energy  +30","solar gain");
            Shot("solar-gain");
            for(int i=0;i<145;i++)yield return null;
            Shot("sun");yield return null;
            Go(Page.Evolve);yield return null;
            Check(!m.Ready && !m.Evolve() && d.PetDay==1,"needs day two");
            Shot("gate");yield return null;
            yield return Press(195,790);yield return Release(195,790);yield return null;
            Shot("details");yield return null;
            yield return Press(195,334);yield return Release(195,334);
            Check(page==Page.Sleep && !d.Sleeping,"day shortcut at full charge");
            Shot("pod");yield return null;
            long previous=0;
            for(int pass=0;pass<2;pass++){
                yield return Press(195,750);yield return Release(195,750);
                Check(d.Sleeping&&m.CanSkipSleep,"test button available");
                fake+=m.SleepSeconds/3;m.Tick();yield return null;
                if(pass==0){
                    previous=d.SleepId;
                    for(int i=0;i<48;i++)yield return null;
                    Shot("sleep");yield return null;
                    yield return Press(195,763);yield return Release(195,763);
                    Check(page==Page.Wake,"wake confirmation");
                    yield return Press(195,543);yield return Release(195,543);
                    Check(page==Page.Home && !d.Sleeping && d.PetDay==1 && m.SunLeft==0,"early wake");
                    Go(Page.Rest);yield return null;Shot("care");yield return null;
                    yield return Press(195,772);yield return Release(195,772);
                    Check(page==Page.Sleep,"care shortcut");
                }
            }
            long ticket=d.SleepId;
            Check(!m.SkipSleepForTest(previous),"stale reward");
            yield return Press(195,686);yield return Release(195,686);
            Check(page==Page.Home && d.PetDay==2 && d.Need[2]==100 && !d.Sleeping &&
                  m.SunLeft==30 && !m.SkipSleepForTest(ticket) && m.Ready,"exactly one morning");
            for(int i=0;i<17;i++)yield return null;
            Shot("morning");yield return null;
            Go(Page.Evolve);yield return null;
            for(int f=0;f<65;f++)yield return Press(195,748,f==0);
            yield return Release(195,748);
            Check(d.Stage==3 && page==Page.Reveal,"E3 on second day");
            m=new PetLifeModel(null,()=>fake,"0123456789abcdef0123456789abcdef");
            StartDayPreview();
            Go(Page.Sleep);yield return null;
            yield return Press(190,499);yield return Release(190,499);
            Check(d.Level==1 && m.Remaining==30,"shortest sleep");
            for(int f=0;f<48;f++)yield return null;
            Shot("level-one");yield return null;
            fake+=30;m.Tick();yield return null;
            Check(page==Page.Home && d.Level==2 && d.PetDay==2 && m.SleepSeconds==90,"level two timer");
            Check(gainRoom==Page.Home&&gainText=="Energy  +35","sleep gain");
            Debug.Log("PET_DAYS_PASS day=2 stage=3 early_wake=1 skip=1 lv1=30 lv2=90");
        }
    }
}
#endif
