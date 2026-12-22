#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Only the time spent with each need satisfied changes. Borrow training
        // and care gestures from a real v2 catalog pet, including the rare rolls.
        void GrowImprint(PetState source,int kind,int stage){
            if(stage==1){
                m=new PetLifeModel(null,()=>fake,source.Seed);
                d.Age=4;d.Intro=true;d.Sound=false;m.Save();
            }
            var pageData=source.Album[stage];
            SeedMoltRoute(d);
            var gate=m.Goal;d.PetDay=m.NextMoltDay;
            d.XP=gate.XP;d.Drops=gate.Drops;d.Crystals=gate.Crystals;d.Wins=gate.Fresh;
            d.Stats=(long[])pageData.Stats.Clone();
            d.Care=(long[])pageData.Care.Clone();
            d.PeriodPlays=(int[])pageData.ToyPlays.Clone();
            d.LastSkill=pageData.Skill;
            for(int i=0;i<4;i++)d.Need[i]=kind==4?85:i==kind?97:65;
            fake+=stage<=2?300:7200;
            m.Tick();
            for(int i=0;i<4;i++)d.Need[i]=95;
            Check(m.Evolve(),"care gate E"+stage+" / "+source.Seed);
            var form=m.Dna;
            Check(form.CareKind==kind&&form.CareBond>65&&form.Stage==stage,"wrong imprint");
            var frozen=form.Freeze();
            for(int i=1;i<Lineage.PetRecipeSize;i++)Check(frozen[i]==pageData.Genes[i],"altered lineage "+i);
        }

        void VerifyGreeting(int kind){
            Pose gesture=default;
            Temperament(ref gesture,m.Dna);
            bool matches=kind switch{
                0=>gesture.cheeks>.55f,1=>Mathf.Abs(gesture.twist)>12,
                2=>gesture.squash>.06f,3=>gesture.blush>.5f,_=>gesture.nod<-5};
            Check(matches,"welcome "+kind+" t="+roam.Time+" act="+roam.Act+" page="+page);
            Pose Quiet(){
                Pose quiet=default;
                Temperament(ref quiet,m.Dna);
                return quiet;
            }
            d.Reduced=true;
            Check(Quiet().Equals(default(Pose)),"greeting under reduced motion");
            d.Reduced=false;
            d.Need[2]=5;
            Check(Quiet().Equals(default(Pose)),"tired pet must rest");
            d.Need[2]=95;d.Need[3]=10;
            Check(Quiet().Equals(default(Pose)),"low mood");
            d.Need[3]=95;
            orbitDrag=true;
            Check(Quiet().Equals(default(Pose)),"turning room");
            orbitDrag=false;
        }

        IEnumerator CareProof(){
            bool film=qa.EndsWith("reel");
            for(int family=0;family<(film?1:12);family++){
                int id=film?3:family;
                var source=LifeAtlasSamples.Make(LifeAtlasSamples.Families,id).Data;
                for(int kind=0;kind<5;kind++){
                    for(int stage=1;stage<=PetLifeModel.MaxStage;stage++){
                        // In the Kraken set every pet has the very same E9.
                        GrowImprint(source,id==3&&stage<PetLifeModel.MaxStage?4:kind,stage);
                        if(film)continue;
                        bool capture=family==0||family==7||stage==PetLifeModel.MaxStage||family==3&&stage==PetLifeModel.MaxStage-1&&kind==4;
                        Go(Page.Album);OpenPortrait();poseAngle=0;
                        time=1.17f;
                        for(int j=0;j<(capture?10:3);j++)yield return null;
                        CheckPortraitBounds(pet,"family "+family+" type "+kind+" E"+stage);
                        if(capture){Shot($"species-{family}-type-{kind}-e{stage}");yield return null;}
                        if(stage==PetLifeModel.MaxStage){
                            for(int angle=45;angle<360;angle+=45){
                                poseAngle=Mathf.DeltaAngle(0,angle);yield return null;
                                CheckPortraitBounds(pet,"family "+family+" type "+kind+" angle "+angle);
                            }
                            FramePhoto(true,PetLifeModel.MaxStage-1);
                            for(int angle=0;angle<360;angle+=45){
                                poseAngle=Mathf.DeltaAngle(0,angle);yield return null;
                                CheckPortraitBounds(earlierPet,"earlier "+family+" type "+kind+" angle "+angle);
                                CheckPortraitBounds(pet,"paired "+family+" type "+kind+" angle "+angle);
                            }
                        }
                    }
                    if(!film&&family!=3)continue;
                    Go(Page.Album);yield return null;
                    if(!film){Shot("album-"+kind);yield return null;}
                    time=1.17f;Go(Page.Home);
                    if(film)ShotStart("hello-"+kind);
                    for(int f=0;f<(film?60:43);f++){
                        if(f==(film?18:36)){
                            VerifyGreeting(kind);
                            if(!film)Shot("welcome-"+kind);
                        }
                        yield return null;
                    }
                    if(film)ShotStart(null);
                }
            }
            Debug.Log(film?"PET_GREETING_PASS 5 welcome gestures":"PET_IMPRINT_PASS 12 species x 5 profiles x E1-E10, 480 adult solo + 480 paired views");
        }
    }
}
#endif
