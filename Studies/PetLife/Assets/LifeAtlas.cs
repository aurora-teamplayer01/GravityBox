#if UNITY_STANDALONE || (UNITY_IOS && PET_EVOLUTION_LAB)
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using static AlienPet.Abyss.PetUI;
using static AlienPet.Abyss.LifeAtlasSamples;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        sealed class AtlasView
        {
            internal readonly string[] Tabs={"12 forms","100 pets","Compare"};
            internal readonly string[] Stages={"0","1","2","3","4","5","6","7","8","9","10"};
            internal readonly string[] Scores=new string[4];
            internal readonly int[] Jumps={0,2,5,10};
            internal int Group=-1,Index;
            internal bool Clean,Empty,Filming;
            internal float Yaw,StartYaw,CameraArc;
            internal string Title,Counter,Story;
        }
        AtlasView atlas;
        void StartAtlas(){
            atlas=new AtlasView();
            AtlasSelect(Families,0,PetLifeModel.MaxStage);
            next=Page.Portrait;
            Debug.Log("PET_EVOLUTION_LAB temporary, no rewards or writes");
        }
        void AtlasSelect(int group,int index,int stage){
            var a=atlas;
            ResetAct();
            int count=Counts[group];
            index=(index+count)%count;
            if(group!=a.Group||index!=a.Index){
                m=LifeAtlasSamples.Make(group,index);
                a.Group=group;a.Index=index;
            }
            album=Clamp(stage,0,PetLifeModel.MaxStage);
            var entry=d.Album[album];
            a.Title=FormTitle(entry.Body);
            a.Counter=group==Pair?(index==0?"A   /   Strength first":"B   /   Agility first"):$"{index+1:00}   /   {count}";
            a.Story=group==Pair?"One hatch · same final scores · different order":
                group==Population?"Drag the nameplate to browse 100 pets":"Drag to rotate   ·   Tap COghe to say hello";
            for(int i=0;i<4;i++)a.Scores[i]=entry.Stats[i].ToString();
        }

        void AtlasGesture(){
            var a=atlas;
            if(p.Down&&p.In(0,147,390,411)){drag=0;a.StartYaw=a.Yaw;}
            if(drag!=0)return;
            if(p.Held||p.Up)a.Yaw=Repeat(a.StartYaw+(firstX-p.X)*.95f,360);
            if(p.Up&&travel<7&&p.Distance(firstX,firstY)<7){
                a.Yaw=0;
                var face=ui.Local(world.View.WorldToScreenPoint(pet.Root.TransformPoint(pet.MouthLocal)));
                if(p.Distance(face.x,face.y-31)<98||p.In(98,393,194,160))React(Act.Poke);
            }
        }
        void AtlasScores(float y){
            for(int i=0;i<4;i++){
                float x=63+i*88;
                ui.Text(skills[i],x,y,13,tones[i],true);
                ui.Text(atlas.Scores[i],x,y+27,20,White,true);
            }
        }
        void Atlas(){
            var a=atlas;
#if UNITY_STANDALONE
            if(a.Filming){
                AtlasGesture();
                AtlasFilmTitle();
            }else if(a.Clean){
                time=2f;lifeTime=.8f;
            }else
#endif
            {
                var keys=Keyboard.current;
                for(int i=0;i<3;i++)
                    if(Button(a.Tabs[i],14+i*123,15,116,46,a.Group==i?Mint:default)&&a.Group!=i)
                        AtlasSelect(i,0,album);
                if(a.Group==Population&&p.Down&&p.In(74,74,242,68))drag=2;
                if(drag==2&&(p.Held||p.Up)){
                    int index=RoundToInt(InverseLerp(74,316,p.X)*(Counts[Population]-1));
                    if(index!=a.Index)AtlasSelect(Population,index,album);
                }
                if(Round("back",40,108)||keys?.leftArrowKey.wasPressedThisFrame==true)AtlasSelect(a.Group,a.Index-1,album);
                if(Round("arrow",350,108)||keys?.rightArrowKey.wasPressedThisFrame==true)AtlasSelect(a.Group,a.Index+1,album);
                if(keys?.upArrowKey.wasPressedThisFrame==true)AtlasSelect(a.Group,a.Index,album+1);
                if(keys?.downArrowKey.wasPressedThisFrame==true)AtlasSelect(a.Group,a.Index,album-1);
                Card(74,74,242,68);
                ui.Text(a.Title,195,97,22,White,true);
                ui.Text(a.Counter,195,124,14,Mint,true);
                AtlasGesture();
                Card(14,566,362,104);
                ui.Text(a.Story,195,586,14,White,true);
                AtlasScores(615);
                Card(14,682,362,60);
                if(p.Down&&p.In(14,682,362,60))drag=1;
                if(drag==1&&p.Held){
                    int stage=Clamp(RoundToInt((p.X-35)/32),0,PetLifeModel.MaxStage);
                    if(stage!=album)AtlasSelect(a.Group,a.Index,stage);
                }
                for(int i=0;i<a.Stages.Length;i++){
                    float x=35+i*32;
                    if(album==i)ui.Dot(x,712,16,Mint);
                    ui.Text(a.Stages[i],x,712,15,album==i?Navy:White,true);
                }
                for(int i=0;i<4;i++){
                    int j=a.Jumps[i];
                    if(Button(j==0?"E0":j==2?"E2":j==5?"E5":"E10",14+i*92,754,86,54,album==j?Mint:default))
                        AtlasSelect(a.Group,a.Index,j);
                }
            }
            petTurn=a.Yaw+a.CameraArc;py=544;
            poseAngle=Sin(petTurn*Deg2Rad)*65;
            factor=album==0?1.72f:Lerp(1.62f,.98f,album/(float)PetLifeModel.MaxStage);
        }

#if UNITY_STANDALONE
        IEnumerator AtlasProof(){
            Check(page==Page.Portrait&&d.Stage==PetLifeModel.MaxStage,"open evolution lab");
            for(int i=0;i<16;i++)yield return null;
            Shot("controls");
            yield return Press(195,440);yield return Release(195,440);yield return null;
            Check(acting==Act.Poke,"greet specimen");
            yield return Press(195,34);yield return Release(195,34);
            yield return Press(310,97);yield return Release(316,97);
            Check(atlas.Group==Population&&atlas.Index==99,"scrub population");
            yield return Press(315,34);yield return Release(315,34);
            Check(atlas.Group==Pair&&m.Dna.Species==0,"compare training histories");
            yield return Press(72,34);yield return Release(72,34);
            yield return Press(350,108);yield return Release(350,108);
            Check(atlas.Index==1,"cycle specimens");
            yield return Press(38,712);yield return Release(38,712);
            Check(album==0,"select hatchling");
            yield return Press(270,350);yield return new PetTouch{Held=true,X=120,Y=350,DX=-150};
            yield return Release(120,350);
            Check(atlas.Yaw>100,"rotate specimen");
            // Let the room see the same foot shadow and light as the E10
            // cohort before hiding the mesh for the reference plate.
            AtlasSelect(Families,0,PetLifeModel.MaxStage);
            atlas.Yaw=0;atlas.Clean=true;
            for(int i=0;i<8;i++)yield return null;
            atlas.Empty=true;
            for(int i=0;i<8;i++)yield return null;
            Shot("background");yield return null;
            atlas.Empty=false;
            var rows=new StringBuilder("file\tstage\tspecies\tname\thybrid\tmutation\ttoy\tstrength\tagility\tcreativity\tendurance\tseed\thistory\n");
            string control=null;
            int captured=0;
            for(int g=0;g<3;g++)for(int index=0;index<Counts[g];index++){
                foreach(int stage in atlas.Jumps){
                    if(g!=Families&&stage!=PetLifeModel.MaxStage)continue;
                    AtlasSelect(g,index,stage);
                    var form=m.At(stage);
                    Check(g!=Families||m.Dna.Species==index,"catalog species");
                    Check(d.XP==0&&d.Drops==0&&d.Crystals==0,"no rewards");
                    if(g==Pair){
                        string key=d.Seed+string.Join("/",form.Total);
                        if(index==0)control=key;
                        else Check(key==control&&form.Species==1,"matched pair");
                    }
                    string stem=g==Families?$"family-{index:00}-E{stage}":g==Population?$"sample-{index+1:000}":index==0?"pair-A":"pair-B";
                    for(int i=0;i<10;i++)yield return null;
                    Shot(stem);captured++;
                    rows.Append($"{stem}.png\t{stage}\t{form.Species}\t{SpeciesName(form.Species)}\t{form.Hybrid}\t{form.Mutation}\t{form.MemoryToy}\t");
                    rows.Append(string.Join("\t",form.Total)).Append('\t').Append(d.Seed);
                    for(int i=0;i<=stage;i++)rows.Append(i==0?'\t':';').Append(string.Join(",",d.Album[i].Stats));
                    rows.Append('\n');
                    yield return null;
                }
            }
            File.WriteAllText(Path.Combine(qa,"atlas.tsv"),rows.ToString());
            Debug.Log($"PET_ATLAS_PASS {captured}");
        }
#endif
    }
}
#endif
