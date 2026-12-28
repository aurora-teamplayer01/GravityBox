using System;
using System.IO;
using UnityEngine;
namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        static long fake=1217376000;
        void InitProof(){
            if(qa==null)return;
            Directory.CreateDirectory(qa);
            m=new PetLifeModel(null,()=>fake,qa.EndsWith("growth-reel")?16.ToString("x32"):"0123456789abcdef0123456789abcdef");
            Application.targetFrameRate=-1;Time.captureFramerate=qa.EndsWith("lessons")?20:(qa.EndsWith("reel")||qa.EndsWith("motionchecks"))?30:60;
            if(qa.Contains("glass-story"))Time.captureFramerate=60;
            if(qa.EndsWith("arcade")){next=Page.Arcade;Time.captureFramerate=30;}
            if(qa.EndsWith("mini-games")||qa.EndsWith("agility-games"))Time.captureFramerate=30;
            if(qa.EndsWith("slow-wash-checks"))Time.captureFramerate=15;
            Application.runInBackground=true;
#if UNITY_STANDALONE
            if(qa.EndsWith("evolution-atlas")||qa.EndsWith("evolution-turntable")){
                StartAtlas();
                atlas.Filming=qa.EndsWith("evolution-turntable");
                if(atlas.Filming)Time.captureFramerate=30;
            }
#endif
        }
        System.Collections.IEnumerator script;
        void Drive(){
#if UNITY_STANDALONE
            // Loading a campaign scene restores the mobile frame cap. Replay
            // keeps fixed dt but need not wait for display refresh in batch.
            if(Application.isBatchMode && Application.targetFrameRate>0)Application.targetFrameRate=-1;
            if(qa.EndsWith("slime",StringComparison.OrdinalIgnoreCase)){SlimeProof();return;}
            p=default;back=false;
            try{
                if(script==null)script=atlas?.Filming==true?AtlasTurntable():
                    atlas!=null?AtlasProof():
                    qa.EndsWith("continuity")?ContinuityProof():
                    qa.EndsWith("free-motion")?FreeMotionProof():
                    qa.EndsWith("gaze-checks")?GazeProof():
                    qa.EndsWith("sample-ink-checks")?InkSampleProof():
                    qa.EndsWith("ink-checks")?InkProof():
                    qa.EndsWith("care-forms")||qa.EndsWith("care-welcome-reel")?CareProof():
                    qa.EndsWith("arcade")?ArcadeProof():
                    qa.EndsWith("agility-games")?AgilityProof():
#if UNITY_STANDALONE_OSX
                    qa.EndsWith("mini-reel")||qa.EndsWith("mini-sampler")?MiniLabProof():
#endif
                    qa.EndsWith("mini-games")?MiniProof():
                    qa.EndsWith("rhythm")?RhythmProof():
                    qa.EndsWith("lab-ui")?MobileProof():
                    qa.EndsWith("pet-days")?DaysProof():
                    qa.EndsWith("memories")?MemoryProof():
                    qa.EndsWith("creature-reel")?CreatureReel():
                    qa.EndsWith("circuit-reel")?CircuitReel():
                    qa.EndsWith("basin-orbit-checks")?BasinProof():
                    qa.EndsWith("orbit-checks")?OrbitProof():
                    qa.EndsWith("roam-checks")?RoamProof():
                    qa.EndsWith("toy-checks")?ToyProof():
                    qa.EndsWith("wash-checks")||qa.EndsWith("care-reel")?WashProof():
                    qa.Contains("glass-story")?GlassStoryProof():qa.EndsWith("first-steps-reel")?FirstOuting():qa.EndsWith("training-tour")?TrainingTour():qa.EndsWith("forms")?FormGrid():qa.EndsWith("lessons")?Lessons():qa.EndsWith("motionchecks")?CheckMotion():IsActingTest?Acting():Story();
                if(!script.MoveNext()){Application.Quit(0);return;}
                if(script.Current is PetTouch input)p=input;
            }catch(Exception e){
                Debug.LogError("PET_FAIL "+page+" "+e);Application.Quit(1);
            }
#endif
        }
#if UNITY_STANDALONE
        static PetTouch Press(float x,float y,bool down=true)=>new(){X=x,Y=y,Down=down,Held=true};
        static PetTouch Release(float x,float y)=>new(){X=x,Y=y,Up=true};
        void Check(bool ok,string test){if(!ok)throw new Exception(test+" / "+page+" / XP "+d.XP);}
        void Shot(string name){
            Debug.Log($"PET_SCREEN {name} {page} stage={d.Stage} xp={d.XP} needs={string.Join(",",d.Need)} energy={d.Need[2]} coins={d.Drops} steps={d.Wins}");
            ScreenCapture.CaptureScreenshot(Path.Combine(qa,name+".png"));
        }
        System.Collections.IEnumerator FormGrid(){
            void Grow(int first,int second){
                SeedMoltRoute(d);
                var g=m.Goal;d.PetDay=m.NextMoltDay;d.XP=g.XP;d.Drops=g.Drops;d.Crystals=g.Crystals;d.Wins=g.Fresh;
                for(int k=0;k<4;k++){d.Stats[k]=Math.Max(g.Min,d.Stats[k]);d.Need[k]=95;}
                long free=Math.Max(0L,g.Total-m.Total);
                long share=first==second?0:free/2;
                d.Stats[first]+=free-share;d.Stats[second]+=share;
                Check(m.Evolve(),"grid");
            }
            for(int branch=0;branch<4;branch++){
                m=new PetLifeModel(null,()=>fake,"0123456789abcdef0123456789abcde"+branch);
                d.Age=4;d.Intro=true;
                for(int i=0;i<=PetLifeModel.MaxStage;i++){
                    if(i!=0)Grow(branch,branch);
                    Go(Page.Home);
                    for(int j=0;j<23;j++)yield return null;
                    for(int j=0;j<20&&pet.ClosedEyes>.09f;j++)yield return null;
                    var o=new PetAnatomy(d.Album[d.Stage].Body);
                    Debug.Log($"PET_FORM {branch} E{i} build={o.Build} plumes={o.Plumes} limbs={o.Arms} antlers={o.Antlers} gills={o.Gills} eyes={o.Eyes} spines={o.Spines} verts={pet.Vertices}");
                    Shot($"line-{branch}-{i}");yield return null;
                }
            }
            // Same score history within a specialist row. Pick the seeds
            // before looking at the silhouettes, including any close matches.
            var pairs=new[]{(0,1),(0,2),(0,3),(1,2),(1,3),(2,3)};
            for(int row=0;row<5;row++)for(int col=0;col<pairs.Length;col++){
                var (first,second)=row<4?(row,row):pairs[col];
                string seed=(1+row*pairs.Length+col).ToString("x32");
                m=new PetLifeModel(null,()=>fake,seed);
                d.Age=4;d.Intro=true;
                for(int stage=1;stage<=PetLifeModel.MaxStage;stage++)Grow(first,second);
                Check(d.Stage==PetLifeModel.MaxStage&&m.Dna.Family==(row<4?row:4+col),"E10 family");
                Go(Page.Home);
                for(int j=0;j<23;j++)yield return null;
                for(int j=0;j<20&&pet.ClosedEyes>.09f;j++)yield return null;
                var o=new PetAnatomy(d.Album[d.Stage].Body);
                string id=$"kin-{row}-{col}";
                Debug.Log($"PET_KIN {id} E10 seed={seed} branch={first}/{second} family={m.Dna.Family} stats={string.Join(",",d.Stats)} build={o.Build} shape={o.Shape} arms={o.Arms} antlers={o.Antlers} gills={o.Gills} eyes={o.Eyes} plumes={o.Plumes} spines={o.Spines} verts={pet.Vertices}");
                Shot(id);yield return null;
                if((row==0&&col==1)||(row==1&&col==2)||(row==2&&col==3)||(row==3&&col==0)){
                    Go(Page.Album);yield return Press(350,48);yield return Release(350,48);
                    for(int k=0;k<188;k++)yield return null;
                    Check(page==Page.Portrait&&album==PetLifeModel.MaxStage,"portrait of adult");
                    Shot("card-"+row);yield return null;
                    Debug.Log($"PET_PORTRAIT {id} {formName}");
                }
            }
            Debug.Log("PET_FORMS_PASS 44 lineage portraits, 30 E10 comparisons");
        }
        System.Collections.IEnumerator Lessons(){
            d.Age=4;d.Intro=true;m.Save();Go(Page.Home);
            int fixtureStage=qa.EndsWith("adult-lessons")?PetLifeModel.MaxStage:2;
            while(d.Stage<fixtureStage){PrepareMolt();Check(m.Evolve(),"exercise fixture");}
            d.XP=Math.Max(d.XP,1670);
            long initial=m.Total;
            // The Campaign scenes have their own glass physics suite.
            int count=0,campaignWins=d.CampaignWins;
            foreach(int i in new[]{0,2,3})for(int j=0;j<7;j++){
                for(int k=0;k<4;k++)d.Need[k]=100;
                d.Need[3]=j%2==0?80:15;
                skill=i;lesson=j;
                Check(m.Unlocked(i,j),"prerequisite "+i+"."+j);
                bool replay=qa.EndsWith("master-lessons")||qa.EndsWith("adult-lessons");
                if(replay){int bit=PetLifeModel.LessonIndex(i,j);d.Lessons|=1<<bit;d.Clears[bit]=4;}
                var previous=m.Total;
                int units=m.TrainingUnits;
                OpenLesson();yield return null;
                int actions=0;
                for(int f=0;f<1200&&page==Page.Exercise;f++){
                    if(f==7)Shot($"lesson-{i}-{j}");
                    if(f==17)Shot($"play-{i}-{j}");
                    var action=exercise.Demo(dt);
                    if(action.Down)actions++;
                    yield return action;
                }
                Debug.Log($"PET_DRILL skill={skill} lesson={lesson+1} inputs={actions} misses={exercise.Misses} rank={PriorClears+1}");
                Check(page==Page.Bonus&&d.Run.Won&&d.Need[2]==94,"win "+i+"."+j);
                yield return Press(195,685);
                for(int k=0;k<32;k++)yield return Press(195,685,false);
                yield return Release(195,685);
                Check(m.Total==previous+5*units,"drill reward");
                Check(page==Page.Win&&d.Run==null&&m.Cleared(i,j),"reward");
                Check(m.Clears(i,j)==(replay?5:1),"rank after reward");
                count++;
            }
            Check(count==21 && d.CampaignWins==campaignWins,"training only");
            Debug.Log($"PET_LESSONS_PASS played={count} claimed={m.Total-initial} E{d.Stage}");
        }
        System.Collections.IEnumerator Story(){
            Debug.Log("PET_LESSONS "+PetExerciseProof.TestAll());
            for(int i=0;i<8;i++)yield return null;
            Shot("00-age");yield return null;
            yield return Press(195,577);yield return Release(195,577);
            for(int i=0;i<100;i++)yield return null;
            Shot("01-meet");yield return null;
            // Existing profile with the equivalent of the first three wins.
            d.Intro=true;d.XP=24;m.Save();
            yield return Press(195,685);yield return Release(195,685);
            Check(page==Page.Home&&d.Intro,"first home");
            for(int i=0;i<142;i++)yield return null;
            Shot("02-home");yield return null;
            yield return Press(60,615);yield return Release(60,615);
            Shot("03-kitchen");yield return null;
            yield return Press(72,600);yield return Release(28,204);
            Check(d.XP==24,"miss");
            yield return Press(72,600);yield return Press(133,460,false);yield return Release(195,396);
            Check(d.XP==26&&d.Need[0]==80,"food");
            yield return Press(39,48);yield return Press(151,610);yield return null;
            Shot("04-bath");yield return null;
            for(int i=0;i<3;i++){
                var wash=WashGesture(i);
                while(wash.MoveNext())yield return wash.Current;
            }
            Check(bathDone&&d.XP==28&&d.Need[1]==100,"bath");Shot("clean");yield return null;
            yield return Press(39,48);yield return Press(335,610);yield return null;
            Shot("05-play");yield return null;
            for(int j=0;j<3;j++){
                yield return Press(195,600);yield return Release(195,j==0?420:600);
                for(int k=0;k<127;k++)yield return null;
                Debug.Log($"PET_CATCH {playStep} joy={d.Need[3]} phase={span}/{response}");
            }
            Check(d.XP==30&&d.Need[3]>=80,"toy");
            yield return Press(39,48);
            yield return Press(100,688);yield return null;
            Shot("06-train");yield return null;
            for(int j=0;j<2;j++){
                foreach(var touch in PickTraining(ShelfPackStart))yield return touch;
                yield return null;
                if(j==0){Shot("07-map");yield return null;}
                yield return Press(195,178);yield return Release(195,178);yield return null;
                Check(page==Page.Exercise,"entry");
                if(j==0){
                    yield return Press(15,198);yield return Release(15,198);
                    Check(d.Run==null,"early debit");Shot("08-exercise");yield return null;
                    yield return Press(101,623);
                    Check(d.Run!=null,"no charge");
                    yield return Press(353,47);
                }
                for(int frame=0;frame<3600&&page==Page.Exercise;frame++)yield return exercise.Demo(dt);
                Check(page==Page.Bonus&&d.Run.Won&&d.Need[2]==84-j*6,"lesson or duplicate charge");
                yield return null;Shot("09-bonus");yield return null;
                yield return Press(196,685);
                for(int k=0;k<93;k++)yield return Press(196,685,false);
                yield return Release(196,685);Check(page==Page.Win&&d.Run==null,"claim");
                Shot("10-win");yield return null;
                yield return Press(188,j==0?776:716);yield return null;
            }
            Check(page==Page.Evolve&&m.Ready,"gates");Shot("11-evolve");yield return null;
            yield return Press(195,751);yield return Release(195,751);
            Check(d.Stage==0,"early evolve");
            yield return Press(195,751);
            for(int k=0;k<69;k++)yield return Press(195,751,false);
            yield return Release(195,751);Check(page==Page.Reveal&&d.Stage==1&&d.Drops==7 && d.Crystals==1,"commit");
            for(int i=0;i<Mathf.CeilToInt((RevealDone+.25f)*60);i++){if(i==384)Shot("12-bloom");yield return null;}
            Shot("13-e1");yield return null;yield return Press(103,751);yield return null;
            Check(page==Page.Album,"album");Shot("14-album");yield return null;
            yield return Press(45,316);yield return null;Check(album==0,"prev");
            int paid=d.Drops;
            yield return Press(350,48);yield return Release(350,48);
            Check(page==Page.Portrait&&ViewedStage()==0&&d.Stage==1,"past portrait");
            yield return Press(121,410);
            var pan=Press(251,410,false);pan.DX=130;yield return pan;yield return Release(251,410);
            Check(page==Page.Portrait&&poseAngle< -50,"turn in portrait");
            yield return Press(190,361);yield return Release(190,361);yield return null;
            Check(page==Page.Album&&album==0&&d.Drops==paid&&d.Stage==1,"portrait return");
            yield return Press(345,316);yield return null;Check(album==1,"next");
            yield return Press(283,751);yield return null;
            Shot("15-dye");yield return null;
            yield return Press(108,614);
            for(int j=0;j<45;j++)yield return Press(195,412,false);
            yield return Release(195,412);
            yield return Press(293,772);yield return Release(293,772);
            Check(page==Page.Home && d.Ink.Inks[0]==2 && d.Ink.Valid,"save ocean ink");
            Go(Page.Sun);yield return null;Shot("16-sun");yield return null;
            for(int i=0;i<741;i++)yield return Press(195+109*Mathf.Sin(clock*.7f),490,i==0);
            Check(d.Need[2]==100 && m.SunLeft==0,"sun");
            yield return Release(185,494);yield return Press(39,48);yield return Release(39,48);
            yield return Press(85,54);yield return Release(85,54);
            yield return Press(196,772);yield return null;
            yield return Press(190,640);yield return Press(190,420,false);yield return Release(190,420);
            yield return Press(195,750);yield return null;
            Check(d.Sleeping,"nap");Shot("17-sleep");yield return null;
            fake+=m.Remaining;m.Tick();Check(!d.Sleeping&&d.Need[2]==100&&d.PetDay==2,"waking");
            Go(Page.Shop);yield return null;Shot("18-shop");yield return null;
            // Accelerate only this transient test profile for a high-detail render.
            for(int st=2;st<=PetLifeModel.MaxStage;st++){
                SeedMoltRoute(d);
                var g=m.Goal;d.PetDay=m.NextMoltDay;d.XP=g.XP;d.Drops=g.Drops;d.Crystals=g.Crystals;d.Wins=g.Fresh;
                for(int j=0;j<4;j++){d.Stats[j]=Math.Max(d.Stats[j],g.Min);d.Need[j]=95;}
                d.Stats[2]+=Math.Max(0L,g.Total-m.Total);
                Check(m.Evolve(),"late stage");
                Go(Page.Home);
                for(int k=0;k<9;k++)yield return null;
                Shot("home-e"+st);yield return null;
            }
            Go(Page.Evolve);yield return null;Shot("19-e10");yield return null;
            Debug.Log("PET_STORY_PASS E0-E1, sleep, play, E2–10 render");
        }
#endif
    }
}
