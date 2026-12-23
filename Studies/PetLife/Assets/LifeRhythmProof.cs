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
                long xp=d.XP;int coins=d.Drops,crystals=d.Crystals;
                double energy=d.Need[2];
                Go(Page.Train);yield return null;
                foreach(var touch in BrowseTo(ShelfPackStart))yield return touch;
                if(n==1){Shot("training");yield return null;}
                foreach(var touch in PickTraining(ShelfPackStart))yield return touch;
                yield return Press(193,170);yield return Release(193,170);
                Check(page==Page.Exercise&&d.Run==null&&skill==0&&lesson==0,"no early charge");
                if(n==1){Shot("entry");yield return null;}
                for(int i=0;i<3600&&page==Page.Exercise;i++)yield return exercise.Demo(dt);
                Check(page==Page.Bonus && d.Run.Won && d.Need[2]==energy-6 && d.XP==xp,"paid win");
                string id=d.Run.Id;
                for(int i=0;i<88;i++)yield return Press(195,686,i==0);
                yield return Release(195,686);
                bool award=n!=5;
                Check(page==Page.Win && d.XP==xp+(award?2:0) && !m.Reward(-1,id) && d.Run==null,"single XP receipt");
                int units=n==1||n==6?3:1;
                Check((trainingReceipt!=null)==award && d.Drops==coins+5*units && d.Crystals==crystals+(n==6?0:units),"bonus card");
                if(n>=4){Shot("win-"+n);yield return null;}
                if(n!=5)continue;
                Check(m.TrainingXPLeft==0&&d.Need[2]==70,"four bonuses");
                Go(Page.Train);yield return null;Shot("cooldown");yield return null;
                Go(Page.Home);yield return Press(232,620);yield return Release(232,620);yield return Press(286,654);yield return Release(286,654);
                Check(page==Page.Sun,"energy shortcut");
                for(int i=0;i<35;i++)yield return null;
                Check(d.Sun==0,"passive sunlight");
                for(int i=0;i<1470;i++){
                    if(i==100)Shot("sun");
                    yield return Press(195+109*Mathf.Sin(clock*.7f),490,i==0);
                }
                yield return Release(190,475);
                Check(d.Need[2]==100 && m.SunLeft==0 && !m.CanSun,"lamp limit");
                for(int i=0;i<145;i++)yield return null;
                Shot("lamp-empty");yield return null;
                // 21 attempts total with one lamp session and a free snack.
                for(int i=0;i<16;i++){
                    if(d.Need[0]<25)Check(m.Feed(0),"apple");
                    Check(m.Begin(0)&&m.Abandon(),"spent attempt");
                }
                Go(Page.Rest);yield return null;Shot("care");yield return null;
                Check(!m.CanTrain&&d.Need[2]==4 && d.Need[0]>=25,"need nap");
                yield return Press(102,678);yield return Release(102,678);
                Check(page==Page.Sleep&&!d.Sleeping,"route to nap");
                Shot("nap");yield return null;
                yield return Press(190,640);yield return Press(190,421,false);yield return Release(190,421);
                yield return Press(195,750);yield return Release(195,750);
                Check(d.Sleeping&&!m.CanTrain,"bed");
                int duration=m.SleepSeconds,day=d.PetDay;
                fake+=duration-1;m.Tick();yield return null;
                Check(d.Sleeping&&m.Remaining==1,"no partial sleep");
                fake++;m.Tick();yield return null;
                Check(page==Page.Home && d.Need[2]==100 && m.CanTrain && d.PetDay==day+1 &&
                      m.TrainingXPLeft==0 && m.TrainingXPWait==86400-duration && m.SunLeft==30,"rested");
                fake+=86400-duration;m.Tick();yield return null;
                Check(m.TrainingXPLeft==4 && m.SunLeft==30 && d.PetDay==day+1,"reopened");
            }
            Debug.Log("PET_RHYTHM_PASS E2 ranks 1-5, E10, XP, lamp, sleep and next day");
        }
    }
}
#endif
