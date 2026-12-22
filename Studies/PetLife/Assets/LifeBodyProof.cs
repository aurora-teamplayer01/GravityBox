#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Run on the actual player with disposable PET_QA profiles. The
        // synthetic trajectories below exercise the presentation only.
        void ProveSprings(){
            foreach(int hz in new[]{15,30,60,90,120}){
                float step=1f/hz;
                foreach(float maturity in new[]{0,.5f,1}){
                    BodyTravel body=default;
                    Vector2 pos=default;
                    body.Sample(pos,50,maturity,step);
                    for(int i=0;i<hz;i++){
                        pos.y-=150*step;
                        body.Sample(pos,50,maturity,step);
                        if(i==0)Check(body.Upper.y>0,"inertia on descent");
                    }
                    Check(body.Upper.magnitude<.001f,"no drift at constant speed");
                    body.Sample(pos,50,maturity,step);
                    Check(body.Upper.y<0,"compression on first contact");
                    float deepest=body.Upper.y;
                    var paused=body.Upper;
                    body.Sample(pos,50,maturity,0);
                    Check(paused==body.Upper,"zero delta freezes tissue");
                    bool rebound=false;
                    for(int k=0;k<2*hz;k++){
                        body.Sample(pos,50,maturity,step);
                        if((k+2)*step<=.1f)deepest=Min(deepest,body.Upper.y);
                        rebound|=body.Upper.y>.002f;
                    }
                    Check(deepest<-.035f&&deepest>-.075f,$"first 100 ms landing at {hz} Hz E{maturity} depth={deepest}");
                    Check(rebound&&body.Upper.magnitude<.0001f&&body.Tips.magnitude<.0001f,"elastic return");
                    body.Sample(Vector2.one*1200,50,maturity,step);
                    Check(body.Upper==default&&body.Tips==default,"cut without kick");
                }
            }
            var side=Vector3.right*.44f;
            Check(TissuePose.Dent(side,Vector3.right).x<.40f&&
                TissuePose.Dent(-side,Vector3.right)==-side,"indent only the pressed cheek");
            Debug.Log("PET_SPRING_PASS 15/30/60/90/120 Hz, 3 masses, descent, impact, rebound, pause, cuts, cheek");
        }

        IEnumerator CreatureReel(){
            ProveSprings();
            d.Intro=true;d.Age=4;
            Go(Page.Home);
            for(int i=0;i<5;i++)yield return null;
            ShotStart("stalk");
            float pad=0,recoil=0;
            for(int i=0;i<238;i++){
                yield return null;
                pad=Max(pad,pet.Tissue.Spread);
                recoil=Max(recoil,pet.Tissue.Head.magnitude);
            }
            Check(pad>.05f&&recoil>.014f,"moving pad and upper body");
            ShotStart("stroke");
            float pressure=0;
            var face=ui.Local(world.View.WorldToScreenPoint(pet.Root.TransformPoint(pet.FaceOrigin)));
            for(int i=0;i<=24;i++){
                var finger=Press(face.x-45+i*4,face.y-12-16*Sin(PI*i/24),i==0);
                if(i>0)finger.DX=4;
                yield return finger;
                pressure=Max(pressure,pet.Tissue.Pressure.magnitude);
            }
            float lastX=face.x+51;
            for(int i=1;i<=48;i++){
                float u=i/48f;
                var scratch=Press(face.x+51-93*Ramp(u,.22f,.84f),face.y-12-8*Sin(PI*u),false);
                scratch.DX=scratch.X-lastX;
                lastX=scratch.X;
                yield return scratch;
            }
            yield return Release(face.x-42,face.y-12);
            for(int j=0;j<34;j++)yield return null;
            Check(acting==Act.Cuddle&&pressure>.4f&&pet.Tissue.Pressure.magnitude<.001f,"stroke and release");

            Go(Page.Kitchen);ShotStart("bite");
            float gazeGap=0;
            for(int i=0;i<101;i++){
                float t=Ramp(i,8,45);
                if(i>=8&&i<46)yield return Press(74+120*t,602-177*t-83*Sin(t*PI),i==8);
                else if(i==46)yield return Release(194,426);
                else yield return null;
                gazeGap=Max(gazeGap,Abs(cloud.Look-(pet.SkullLook??cloud.Look)));
            }
            Check(d.Need[0]==80&&gazeGap>.04f,"follow the meal before turning");
            PrepareMolt();Check(m.Evolve(),"newborn to E1");
            for(int i=0;i<4;i++){
                ShotStart("play-"+i);
                Go(Page.Arcade);OpenArcade(i,0);
                float peak=0;
                for(int k=0;k<108&&!arcade.Won;k++){
                    if(k<9)yield return null;
                    else yield return arcade.Demo(dt);
                    peak=Max(peak,pet.Tissue.Fringe.magnitude);
                    Check(float.IsFinite(peak)&&peak<1.001f&&pet.Tissue.Active,"play with bounded recoil");
                }
                Check(peak>.03f,"live reaction "+i);
                Debug.Log($"PET_FOLLOW game={i} fringe={peak:F3}");
            }
            ShotStart(null);PickArcade();
            m=LifeAtlasSamples.Grown(3,()=>fake);
            Go(Page.Home);
            for(int j=0;j<5;j++)yield return null;
            ShotStart("adult");
            for(int j=0;j<205;j++)yield return null;
            ShotStart(null);
            int frames=sampleIndex;
            d.Reduced=true;Go(Page.Home);
            for(int j=0;j<38;j++){yield return null;Check(!pet.Tissue.Active&&!pet.SkullLook.HasValue,"reduced motion bypass");}
            Debug.Log($"PET_BODY_PASS pad={pad:F3} upper={recoil:F3} pressure={pressure:F3} gazeGap={gazeGap:F3}");
            Debug.Log("PET_ACT_PASS frames="+frames);
        }
    }
}
#endif
