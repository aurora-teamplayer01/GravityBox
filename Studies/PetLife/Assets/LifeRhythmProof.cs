#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // The initial album and needs are a fixture. All six clears use
        // exercise inputs and the regular bonus gesture, including rank 5.
        IEnumerator RhythmProof(){
            d.Age=4;d.Intro=true;m.Save();
            for(int i=0;i<2;i++){PrepareMolt();Check(m.Evolve(),"E2 fixture");}
            for(int i=0;i<4;i++)d.Need[i]=100;
            for(int n=1;n<=6;n++){
                if(n==6)m=LifeAtlasSamples.Grown(clock:()=>fake);
                int xp=d.XP,coins=d.Drops,crystals=d.Crystals;
                double energy=d.Need[2];
                Go(Page.Train);yield return null;
                if(n==1){Shot("training");yield return null;}
                yield return Press(82,493);yield return Release(82,493);
                yield return Press(193,170);yield return Release(193,170);
                Check(page==Page.Exercise&&d.Run==null&&skill==0&&lesson==0,"no early charge");
                if(n==1){Shot("entry");yield return null;}
                for(int i=0;i<3600&&page==Page.Exercise;i++)yield return exercise.Demo(dt);
                Check(page==Page.Bonus && d.Run.Won && d.Need[2]==energy-12 && d.XP==xp,"paid win");
                string id=d.Run.Id;
                for(int i=0;i<88;i++)yield return Press(195,686,i==0);
                yield return Release(195,686);
                bool award=n!=5;
                Check(page==Page.Win && d.XP==xp+(award?2:0) && !m.Reward(-1,id) && d.Run==null,"single XP receipt");
                Check((trainingReceipt!=null)==award && d.Drops==coins+5 && d.Crystals==crystals+(n==6?0:1),"bonus card");
                if(n>=4){Shot("win-"+n);yield return null;}
                if(n!=5)continue;
                Check(m.TrainingXPLeft==0&&d.Need[2]==40,"four bonuses");
                Go(Page.Train);yield return null;Shot("cooldown");yield return null;
                Go(Page.Home);yield return Press(232,620);yield return Release(232,620);
                Check(page==Page.Sun,"energy shortcut");
                for(int i=0;i<35;i++)yield return null;
                Check(d.Sun==0,"passive sunlight");
                for(int i=0;i<1470;i++){
                    if(i==100)Shot("sun");
                    yield return Press(195+109*Mathf.Sin(clock*.7f),490,i==0);
                }
                yield return Release(190,475);
                Check(d.Need[2]==80 && m.SunLeft==0 && m.SunWait==86400,"lamp limit");
                for(int i=0;i<145;i++)yield return null;
                Shot("lamp-empty");yield return null;
                // Simulate six paid exits to bring the same rested pet below
                // the gate. No artificial energy assignment or time reset.
                for(int i=0;i<6;i++)Check(m.Begin(0)&&m.Abandon(),"spent attempt");
                Go(Page.Rest);yield return null;Shot("care");yield return null;
                Check(!m.CanTrain&&d.Need[2]==8,"need nap");
                yield return Press(102,678);yield return Release(102,678);
                Check(page==Page.Sleep&&!d.Sleeping,"route to nap");
                Shot("nap");yield return null;
                yield return Press(190,640);yield return Press(190,421,false);yield return Release(190,421);
                yield return Press(195,750);yield return Release(195,750);
                Check(d.Sleeping&&!m.CanTrain,"bed");
                fake+=3599;m.Tick();yield return null;
                Check(d.Sleeping&&m.Remaining==1,"no partial sleep");
                fake++;m.Tick();yield return null;
                Check(page==Page.Home && d.Need[2]==100 && m.CanTrain && m.SunLeft==0 &&
                      m.TrainingXPLeft==0 && m.TrainingXPWait==82800 && m.SunWait==82800,"rested");
                fake+=82800;m.Tick();yield return null;
                Check(m.TrainingXPLeft==4 && m.SunLeft==40,"reopened");
            }
            Debug.Log("PET_RHYTHM_PASS E2 ranks 1-5, E9, XP, lamp, sleep and next day");
        }
    }
}
#endif
