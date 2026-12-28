#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;

namespace AlienPet.Abyss
{
    internal sealed partial class HybridSkin
    {
        internal Vector4 BoundLid=>ink.GetVector(LidId);
        internal Vector4 BoundIris=>ink.GetVector(IrisId);
        internal Vector4 BoundCut=>ink.GetVector(CutId);
    }

    public sealed partial class LifeGame
    {
        // Use real generated histories on the same renderer, going backwards
        // through the album. Inspect the material actually consumed by Metal.
        IEnumerator GazeProof(){
            int forms=0,adult=0;
            for(int k=0;k<12;k++){
                m=LifeAtlasSamples.Grown(k,()=>fake);
                d.Sound=false;
                long before=d.XP;
                Go(Page.Album);
                for(int stage=10;stage>=0;stage--){
                    album=stage;
                    for(int f=0;f<4;f++)yield return null;
                    var current=ViewedForm();
                    bool changed=stage>=8 && current.Species is 0 or 1 or 4 or 10;
                    float expected=changed?Mathf.SmoothStep(0,1,(stage-7)/3f):0;
                    Check(Mathf.Abs(pet.BoundLid.x-expected)<.001f,"gaze profile "+k+" E"+stage);
                    if(changed){
                        Check(pet.BoundIris.w>0 && pet.BoundCut.y>0,"mature lens");
                        adult++;
                    }else Check(pet.BoundLid==Vector4.zero && pet.BoundIris==Vector4.zero && pet.BoundCut==Vector4.zero,"clear all eye parameters");
                    forms++;
                    if(stage>=7 && k is 0 or 1 or 4 or 10){
                        for(int f=0;f<20 || f<45 && pet.ClosedEyes>.12f;f++)yield return null;
                        Shot($"family-{k}-E{stage}");yield return null;
                    }
                }
                Check(d.Stage==10 && d.XP==before && d.Album.Count==11,"album keeps growth");
                if(k is not (0 or 1 or 4 or 10))continue;
                Go(Page.Dye);
                for(int f=0;f<25;f++)yield return null;
                Check(pet.BoundLid.x==1 && ViewedForm().Species==k,"live face after album");
                foreach(int dir in new[]{-1,1}){
                    for(int f=0;f<30;f++)yield return Press(195+dir*115,350,f==0);
                    Check(dir*cloud.Look>.5f,"follows finger "+k+" direction "+dir);
                    Shot($"look-{k}-{dir}");yield return Release(195+dir*115,350);
                }
                d.Need[3]=47;
                Go(Page.Home);
                for(int f=0;f<27;f++)yield return null;
                float x=px;
                yield return Press(x,432);
                for(int f=1;f<=20;f++){
                    var move=Press(x+6*f,432,false);move.DX=6;
                    yield return move;
                }
                yield return Release(x+120,432);
                for(int f=0;f<37;f++)yield return null;
                Check(acting==Act.Cuddle && pet.PetFace.w>.65f,"relax brow when stroked "+k);
                Shot("happy-"+k);yield return null;
                Go(Page.Sleep);
                for(int f=0;f<10;f++)yield return null;
                yield return Press(195,520);yield return Release(195,520);
                for(int f=0;f<115;f++)yield return null;
                Check(d.Sleeping && pet.ClosedEyes>.96f,"eyes shut while asleep "+k);
                Shot("sleep-"+k);yield return null;
            }
            Check(forms==132 && adult==12,"gaze rollout");
            Debug.Log($"PET_GAZE_PASS {forms} forms, {adult} changed, finger tracking, cuddles and sleep");
        }
    }
}
#endif
