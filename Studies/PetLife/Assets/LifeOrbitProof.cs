#if UNITY_STANDALONE
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Sample real vertices only in the isolated desktop QA harness. A
        // changing hairstyle must never drive the production camera's zoom.
        readonly List<Vector3> orbitVertices=new();
        readonly List<int> orbitIndices=new();
        int[] vertexMark=System.Array.Empty<int>();
        int geometryPass;
        float soakRadiusSq;
        void CheckSight(MeshFilter[] parts,ref Vector2 lo,ref Vector2 hi){
            var lens=world.View;
            var view=lens.worldToCameraMatrix;
            float near=lens.nearClipPlane,farClip=lens.farClipPlane;
            foreach(var part in parts){
                if(!part || !part.gameObject.activeInHierarchy || !part.GetComponent<MeshRenderer>().enabled)continue;
                Mesh mesh=part.sharedMesh;
                if(!mesh||!mesh.isReadable)continue;
                var model=view*part.transform.localToWorldMatrix;
                bool checkBowl=page==Page.Bath && RimLift>.999f;
                var basinFrame=checkBowl?world.Deck.worldToLocalMatrix*part.transform.localToWorldMatrix:default;
                mesh.GetVertices(orbitVertices);
                // LiquidField reserves a power-of-two buffer. Unreferenced
                // slots are uninitialised and are not part of the live pose.
                if(vertexMark.Length<orbitVertices.Count)vertexMark=new int[orbitVertices.Count];
                geometryPass++;
                for(int sub=0;sub<mesh.subMeshCount;sub++){
                    mesh.GetIndices(orbitIndices,sub);
                    foreach(int index in orbitIndices){
                        if(vertexMark[index]==geometryPass)continue;
                        vertexMark[index]=geometryPass;
                        var eye=model.MultiplyPoint3x4(orbitVertices[index]);
                        if(checkBowl){
                            var local=basinFrame.MultiplyPoint3x4(orbitVertices[index]);
                            if(local.y<=74)soakRadiusSq=Max(soakRadiusSq,local.x*local.x+local.z*local.z);
                        }
                        if(!(-eye.z>near&&-eye.z<farClip))
                            Check(false,$"camera clipping {mesh.name} {eye} #{index}");
                        lo.x=Min(lo.x,eye.x);lo.y=Min(lo.y,eye.y);
                        hi.x=Max(hi.x,eye.x);hi.y=Max(hi.y,eye.y);
                    }
                }
            }
        }

        IEnumerator BasinProof(){
            int count=0;
            float peak=0;
            for(int group=0;group<2;group++){
                bool catalog=group==LifeAtlasSamples.Families;
                for(int k=0;k<LifeAtlasSamples.Counts[group];k++){
                    var sample=LifeAtlasSamples.Make(group,k).Data;
                    for(int stage=1;stage<=PetLifeModel.MaxStage;stage++){
                        GrowImprint(sample,catalog?4:k%5,stage);
                        if(!catalog&&stage!=PetLifeModel.MaxStage)continue;
                        Go(Page.Bath);
                        for(int i=0;i<4;i++)yield return null;
                        var parts=pet.Root.GetComponentsInChildren<MeshFilter>(true);
                        Vector2 lo=Vector2.one*100,hi=-lo;
                        soakRadiusSq=0;
                        for(int a=0;a<8;a++){
                            tilt=a*45;
                            yield return null;
                            Check(RimLift==1&&page==Page.Bath,"raised bath");
                            CheckSight(parts,ref lo,ref hi);
                        }
                        float r=Sqrt(soakRadiusSq);
                        peak=Max(peak,r);
                        Debug.Log($"TUB {group} {k} E{stage} species={m.Dna.Species} r={r:F2}");
                        count++;
                    }
                }
            }
            Check(peak<WarmBasin.InsideRadius && peak>50,"tub clearance "+peak);
            Debug.Log($"PET_BASIN_PASS {count} forms, 8 views each, radius {peak:F2} / {WarmBasin.InsideRadius:F2}");
        }

        IEnumerator OrbitProof(){
            d.Age=4;d.Intro=true;m.Save();
            int views=0;
            bool catalog=qa.EndsWith("families-orbit-checks");
            int cases=catalog?LifeAtlasSamples.Counts[LifeAtlasSamples.Families]:3;
            for(int k=0;k<cases;k++){
                int stage=catalog||k==2?PetLifeModel.MaxStage:k*3;
                if(catalog){
                    var sample=LifeAtlasSamples.Make(LifeAtlasSamples.Families,k).Data;
                    for(int j=1;j<=stage;j++)GrowImprint(sample,4,j);
                    Check(d.Album[stage].Body.Species==k,"catalog species");
                }else while(d.Stage<stage){PrepareMolt();Check(m.Evolve(),"test evolution");}
                string tag=catalog?SpeciesName(k):"E"+stage;
                for(int i=0;i<4;i++)d.Need[i]=95;
                long xp=d.XP;
                foreach(var roomPage in new[]{Page.Home,Page.Rest,Page.Kitchen,Page.Bath,Page.Sun,Page.Sleep,Page.Toys}){
                    Go(roomPage);
                    for(int i=0;i<12;i++)yield return null;
                    Check(DialVisible && tilt==0 && !orbitDrag,"new page facing front");
                    var parts=pet.Root.GetComponentsInChildren<MeshFilter>(true);
                    soakRadiusSq=0;
                    Vector2 lo=Vector2.one*100,hi=-lo;
                    float dial=DialY;
                    if(roomPage==Page.Home)Shot($"{tag}-Home-0");
                    for(int quarter=0;quarter<4;quarter++){
                        yield return Press(145,dial);
                        for(int i=1;i<=6;i++){
                            // Sweep diagonally through the actual touch zone.
                            yield return Press(145+i*100f/6,dial+i*72,false);
                            float target=quarter*90+i*15;
                            Check(orbitDrag&&drag<0&&Abs(DeltaAngle(tilt,target))<.02f,"camera gesture ownership");
                            var aim=world.View.transform.forward;
                            Check(Abs(DeltaAngle(Atan2(aim.x,aim.z)*Rad2Deg,target))<.02f,"real lens bearing");
                            Check(Mathf.Abs(DeltaAngle(pet.Root.eulerAngles.y,0))<55,"pet is not facing the lens automatically");
                            var foot=ui.Local(world.View.WorldToScreenPoint(pet.Root.position));
                            // Some sample pets hop as a greeting. Check the whole
                            // airborne silhouette, not a stationary root, there.
                            if(catalog)Check(pet.Vertices>0 && foot.y>0 && foot.y<540,"sample on screen");
                            else Check(Abs(foot.x-px)<1 && Abs(foot.y-py)<3 && pet.Vertices>0,"pet in frame");
                            CheckSight(parts,ref lo,ref hi);
                            views++;
                        }
                        yield return Release(245,565);
                        Check(!orbitDrag&&drag<0&&page==roomPage&&d.XP==xp&&d.Run==null,"no care or task triggered");
                        if(roomPage==Page.Home&&quarter<3 || stage==PetLifeModel.MaxStage&&quarter==0 || stage==0&&quarter==1)
                            Shot($"{tag}-{roomPage}-{(quarter+1)*90}");
                    }
                    float size=Screen.height/(2*world.View.orthographicSize);
                    Vector2 low=ui.Local(new Vector2(Screen.width,Screen.height)*.5f+new Vector2(lo.x,hi.y)*size);
                    Vector2 high=ui.Local(new Vector2(Screen.width,Screen.height)*.5f+new Vector2(hi.x,lo.y)*size);
                    Debug.Log($"PET_ORBIT {tag} {roomPage} bounds={low}..{high}");
                    if(roomPage==Page.Bath)Debug.Log($"BASIN {tag} {Sqrt(soakRadiusSq):F2}");
                    Check(float.IsFinite(high.x+low.y)&&high.x>low.x&&Abs(DeltaAngle(tilt,0))<.01f,"full revolution");
                    float header=roomPage==Page.Home && FirstSteps?260:216;
                    Check(low.x>=8&&high.x<=382&&low.y>header&&high.y<540,"out of UI safe area");
                }
            }

            if(catalog){
                Check(views==cases*7*24,"complete orbit catalog");
                Debug.Log($"PET_ORBIT_FAMILIES_PASS {views} views, {cases} E10 forms, seven rooms");
                yield break;
            }

            // In profile the same world-space crossing runs in depth.
            Go(Page.Home);yield return null;
            yield return Press(145,121);yield return Release(245,121);
            float distance=0;
            for(int i=0;i<185;i++){
                yield return null;
                var at=ui.Local(world.View.WorldToScreenPoint(pet.Root.position));
                Check(Abs(at.x-195)<1 && Abs(at.y-py)<1,"sideways lens follows the crawl");
                distance=Max(distance,Abs(at.y-516));
            }
            Check(distance>4,"movement in depth");

            Go(Page.Home);yield return null;
            for(int i=0;i<160&&!roam.Walking;i++)yield return null;
            Check(roam.Walking,"crossing for orbit");
            float phase=roam.Time;
            yield return Press(8,345);yield return Press(108,345,false);yield return Release(108,345);
            Check(roam.Walking&&roam.Time>phase&&tilt==90,"inspection does not interrupt the walk");

            // Reduced motion, quick reverse swipe, focus loss and re-centre.
            d.Reduced=true;Go(Page.Home);yield return null;
            yield return Press(295,121);yield return Release(95,121);
            Check(tilt==180&&!orbitDrag,"fast swipe");
            yield return Press(250,121);yield return Release(250,121);
            Check(tilt==225,"tap to turn");
            yield return Press(145,121);yield return Press(195,121,false);
            CancelInput();yield return Press(250,121,false);yield return Release(250,121);
            Check(!orbitDrag&&tilt==270,"interrupted orbit");
            yield return Press(195,121);yield return Release(195,121);
            Check(tilt==0,"return to face");
            yield return Press(195,441);
            var stroke=Press(255,121,false);stroke.DY=-320;yield return stroke;
            Check(tilt==0&&drag==Hugged,"stroking owns the drag");
            yield return Release(255,121);

            Go(Page.Kitchen);yield return null;
            yield return Press(250,133);yield return Release(250,133);
            d.Need[0]=22;
            yield return Press(76,578);yield return Press(145,133,false);yield return Release(195,412);
            Check(tilt==45&&d.Need[0]>22,"feed at an angle");
            Go(Page.Sun);yield return null;
            yield return Press(250,133);yield return Release(250,133);
            yield return Press(195,421);yield return Press(288,133,false);yield return Release(288,405);
            Check(tilt==45&&sunX>235,"sun slider owns the drag");
            Shot("E10-Sun-edge");yield return null;
            Go(Page.Sleep);yield return null;
            yield return Press(140,133);yield return Release(140,133);
            yield return Press(180,630);yield return Press(252,133,false);yield return Release(252,400);
            Check(tilt==315&&blanket&&!d.Sleeping,"blanket owns the drag");
            d.Reduced=false;d.Need[1]=70;Go(Page.Bath);yield return null;
            for(int step=0;step<3;step++){
                for(int frame=0;frame<150&&!DialVisible;frame++)yield return null;
                yield return Press(145,133);yield return Release(245,133);
                Check(tilt==(step+1)*90,"wash bearing");
                var strokeTest=WashGesture(step);
                while(strokeTest.MoveNext())yield return strokeTest.Current;
                Check(tilt==(step+1)*90,"tool retains gesture ownership");
                Shot($"E10-Wash-{step}");yield return null;
            }
            Check(bathDone&&d.Need[1]==100,"bathed in profile and rear views");
            Debug.Log($"PET_ORBIT_PASS {views} views E0/E3/E10, seven rooms, interrupted input, reduced motion and care");
            yield return null;
        }
    }
}
#endif
