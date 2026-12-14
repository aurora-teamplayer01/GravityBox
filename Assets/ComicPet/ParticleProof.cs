using System;
using System.IO;
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Comic
{
    // Automated capture drives the same screen gestures and fixed steps as
    // hands-on play. No frame capture or scripted input during normal play.
    public sealed partial class ComicPetDemo
    {
        float widest,tallest,maxLink,minClearance,worstChain,homeWidth,homeHeight,drift;
        bool bad;
        int testedGrabs;
        Vector3 tipStart;
        bool caughtTip;
        float travel;
        void ParticleInput(ref Vector2 pos,ref bool down,ref bool held,ref bool up)
        {
            down=held=up=false;pos=Vector2.zero;
            if(perf){
                if(take==120||take==520||take==920)gel.Change((take-120)/400,480+(take-120)/400);
                if(take==180||take==580||take==980)ReportGeometry();
                if(take>=120&&take<1320)samples[count++]=Time.unscaledDeltaTime*1000;
                int at=take%100;
                if(take>=120&&at>=36&&at<=77){
                    pos=lens.WorldToScreenPoint(new Vector3(-.25f,.99f,0)+new Vector3(Sin(take*.042f)*1.6f,1.7f,0)*SmoothStep(0,1,(at-36)/30f));
                    down=at==36;held=at<77;up=at==77;
                }
                return;
            }
            int[] starts=grabFrames;
            for(int i=0;i<starts.Length;i++){
                int frame=take-starts[i];
                if(frame<0||frame>30)continue;
                var delta=i switch {0=>new Vector3(.84f,2.04f,0),1=>new Vector3(1.8f,.82f,0),2=>new Vector3(-1.06f,1.57f,0),_=>new Vector3(2.55f,-1.46f,0)};
                pos=lens.WorldToScreenPoint(new Vector3(-.27f,1.22f,0)+delta*SmoothStep(0,1,frame/23f));
                down=frame==0;held=frame<30;up=frame==30;
            }
            if(take>=518&&take<=556){
                if(take==518)tipStart=gel.At(32+7);
                pos=lens.WorldToScreenPoint(tipStart+new Vector3(-.33f,.97f,0)*SmoothStep(0,1,(take-518)/28f));
                down=take==518;held=take<556;up=take==556;
            }
            if(take>=133&&take<=151){
                pos=lens.WorldToScreenPoint(Vector3.Lerp(InkSnack.Perch,pet.Mouth,Clamp01((take-133)/16f)));
                down=take==133;held=take<151;up=take==151;
            }
            for(int i=0;i<taps.Length;i++){
                int f=take-taps[i].frame;
                if(f<0||f>1)continue;
                var id=taps[i].id;pos=id>=6?hud.EvolutionPoint(id):DockPoint(id);
                down=f==0;up=f==1;
            }
            if(take>=380&&take<506){
                int tick=(take-380)%42;down=tick==0;held=tick<22;up=tick==22;
            }
        }
        static readonly int[] grabFrames={26,86,277,330};
        static readonly (int frame,int id)[] taps={(79,8),(127,8),(179,6),(205,6),(231,7),(235,8),(243,8),(254,7),(312,7),(365,9),(374,4),(509,4),(572,7),(598,7),(625,7)};
        static readonly int[] shots={20,48,50,59,75,83,110,129,166,201,228,240,252,274,302,327,354,371,486,500,516,549,590,617,647};
        IEnumerator ParticleRecord()
        {
            var end=new WaitForEndOfFrame();
            for(;;take++){
                yield return end;
                if(perf){
                    if(count<samples.Length)continue;
                    for(int i=0;i<3;i++){
                        var m=new float[400];Array.Copy(samples,i*400,m,0,400);Array.Sort(m);
                        float sum=0;int slow=0;
                        foreach(var sample in m){sum+=sample;if(sample>33.33f)slow++;}
                        Debug.Log($"LAB_FRAME particles={32+i*16} fps={400000/sum:F2} p50={m[199]:F2} p95={m[379]:F2} p99={m[395]:F2} peak={m[399]:F2} over33={slow} {SystemInfo.graphicsDeviceName} {Screen.width}x{Screen.height}");
                    }
                    break;
                }
                if(take==20){homeWidth=gel.Radii.x;homeHeight=gel.Radii.y;}
                if(take==75)drift=(gel.Radii-new Vector3(homeWidth,homeHeight,gel.Radii.z)).magnitude;
                if(Array.IndexOf(grabFrames,take-1)>=0&&gel.Holding)testedGrabs++;
                if(take>0){
                    float link=gel.MeasureLinks();
                    minClearance=Min(minClearance,gel.Lowest);
                    widest=Max(widest,gel.Radii.x);tallest=Max(tallest,gel.Radii.y);
                    maxLink=Max(maxLink,link);worstChain=Max(worstChain,gel.Stress);
                    if(gel.Groups!=1||gel.Extra!=16*gel.Stage||!float.IsFinite(link))bad=true;
                    for(int n=0;n<32+gel.Extra;n++)if(!float.IsFinite(gel.At(n).sqrMagnitude))bad=true;
                }
                bool snap=Array.IndexOf(shots,take)>=0;
                if(snap)Debug.Log($"LAB_SHOT {take} stage={gel.Stage} seed={gel.Seed} x={gel.Xray} hold={gel.Holding} center={gel.Center:F2} radius={gel.Radii:F2} pushes={gym.Pushes} links={gel.Bones} stretch={gel.PeakBond:F2}");
                if((video&&take<375)||(!video&&snap)){
                    var tex=ScreenCapture.CaptureScreenshotAsTexture();
                    File.WriteAllBytes(Path.Combine(evidence,$"{take:0000}.png"),tex.EncodeToPNG());
                    Destroy(tex);
                }
                if(take==500&&gym.Pushes!=3)bad=true;
                if(take==520)caughtTip=gel.PullingTip;
                if(take==549)travel=(gel.At(32+7)-tipStart).magnitude;
                if(take>=648){
                    Debug.Log($"LAB_DONE bad={bad} tip={caughtTip} travel={travel:F2} grabs={testedGrabs} meals={meals} gym={training} width={widest/homeWidth:F2} height={tallest/homeHeight:F2} settle={drift:F3} maxLink={maxLink:F3} floor={minClearance:F5} chain={worstChain:F4} dt={Time.fixedDeltaTime:F6}");
                    if(bad||!caughtTip||travel<.10f||minClearance<-.0006f||testedGrabs!=4||meals!=1||training||gel.Stage!=2||gel.Xray||drift>.08f||tallest<homeHeight*1.15f)Debug.LogError("FAIL PARTICLE LAB");
                    break;
                }
            }
            Application.Quit();
        }
    }
}
