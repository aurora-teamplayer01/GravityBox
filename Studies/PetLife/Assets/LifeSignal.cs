using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // At 10.35 the drop is released. Track it through the rim before
        // handing the same rig to the arrival animation already in progress.
        const float ReleaseTime=10.35f, TransferTime=ReleaseTime+.49f;
        StoryStage signal;
        bool enteringTube;
        AudioSource overture;

        void BeginSignal(){
            enteringTube=false;
            if(d.Intro||d.Reduced)return;
            Shader shader=Resources.Load<Shader>("PetArrival/Signal");
            if(!shader||!shader.isSupported)return;
            signal=new StoryStage(world.View,shader);
            world.ShowSet(false);
            visible=false;
            if(!d.Sound)return;
#if UNITY_STANDALONE
            if(ContactFilm)Debug.Log($"ACT_CUE {contactFrames} FirstSignal 0.4");
#endif
            if(qa!=null)return;
            var score=Resources.Load<AudioClip>("PetArrival/FirstSignal");
            if(!score)return;
            music.Pause();
            overture=gameObject.AddComponent<AudioSource>();
            overture.clip=score;overture.volume=.4f;overture.Play();
        }

        void EndSignal(){
            signal?.Dispose();signal=null;
            world.ShowSet(true);
        }

        bool SignalFrame(){
            if(Button("Skip",286,25,82,50)||back||d.Intro){
                EndSignal();
                return true;
            }
            visible=clock>=4.04f;
            if(clock<2.46f){
                float light=Beat(1.81f,2.15f,2.46f);
                if(light>0)ui.Box(-800,-800,1990,2444,0,Alpha(C(0xffe2a3),.56f*light));
            }
            if(clock<5.8f){
                float up=Cue(4.04f,4.62f);
                float hop=InverseLerp(5.52f,5.92f,clock);
                py=554-63*up-94*hop*hop;
                factor=.1f+.93f*up+.16f*hop;
                stretch=1+.32f*Beat(4.09f,4.43f,4.7f)-.18f*Beat(4.45f,4.68f,4.93f)
                         -.24f*Beat(5.14f,5.49f,5.72f)+.23f*hop;
                petTurn=-13*Beat(4.54f,4.9f,5.19f)+23*Beat(4.95f,5.37f,5.76f);
            }else if(clock<8.16f){
                float down=InverseLerp(5.8f,6.23f,clock);
                float dip=HoldPose(clock,5.8f,6.23f,6.23f,6.58f);
                px=195-12*(1-down);
                py=522+16*dip-3*Sin(3*(clock-6))-115*(1-down*down);
                factor=1.12f;
                stretch=1+.22f*(1-down)-.22f*Beat(6.12f,6.26f,6.53f);
                petTurn=-24*Beat(6.5f,7.05f,7.66f);
            }else{
                float lift=Cue(8.16f,9.42f),tip=Cue(9.33f,10.1f);
                float slide=Cue(9.49f,10.12f), sink=InverseLerp(9.99f,10.56f,clock);
                px=195+(-85+17*lift)*(1-slide);
                // Follow the drop only once it crosses the rim. The camera and
                // lip move together and land on the chamber's first scan beat.
                py=422-(94+62*lift)+35*slide+273*sink*sink-365*StoryStage.FollowDrop(clock);
                factor=.64f-.35f*Cue(9.89f,10.46f);
                stretch=1-.15f*Beat(9.54f,9.88f,10.22f)+.28f*Beat(10.03f,10.39f,10.66f);
                turn=-24*tip*(1-Cue(10.11f,10.41f));
                petTurn=20*Beat(8.52f,9.75f,10.17f);
            }
            if(clock>7.87f&&clock<8.45f){
                float edge=Lerp(-650,1040,InverseLerp(7.87f,8.45f,clock));
                ui.Glow(edge,395,765,Alpha(Mint,.7f));
                ui.Box(-800,-800,1990,2444,0,Alpha(C(0xa9e9ec),.83f*Beat(7.96f,8.16f,8.42f)));
            }
            if(clock>10.65f)IrisWash(Cue(10.65f,TransferTime));
            if(clock-dt<4.74f&&clock>=4.74f)Sound("creature_curious_2",.52f);
            if(clock-dt<5.55f&&clock>=5.55f)Sound("creature_whoosh",.31f);
            if(clock-dt<6.21f&&clock>=6.21f)Sound("creature_pop",.41f);
            if(clock-dt<7.21f&&clock>=7.21f)Sound("creature_happy",.43f);
            if(clock-dt<10.12f&&clock>=10.12f)Sound("creature_melt",.28f);
            return false;
        }
        void IrisWash(float strength){
            ui.Box(-800,-800,1990,2444,0,Alpha(C(0x9cebe7),strength));
        }
        void SignalPose(ref Pose q){
            q.gaze=Beat(4.62f,5.22f,5.73f)-Beat(6.37f,6.81f,7.4f)+Beat(8.39f,9.35f,10.25f);
            q.up=Beat(4.71f,5.49f,6.12f)+Beat(6.39f,6.95f,7.78f)-.9f*Beat(8.46f,9.57f,10.26f);
            q.gape=.55f*Beat(4.5f,4.84f,5.17f)+.52f*Beat(8.88f,9.77f,10.12f);
            q.focus=.74f*Abs(q.up);
            q.flare=Beat(4.08f,4.55f,5.2f)+Beat(6.3f,6.83f,7.62f);
            q.Squeeze(Beat(6.11f,6.28f,6.56f));
            q.Beam(Beat(6.48f,7.34f,8.58f));
            q.roll=10*Beat(6.44f,6.94f,7.46f);
            q.Squeeze(Beat(7.1f,7.45f,7.99f));
            q.lids=Max(q.lids,Cue(9.93f,10.29f));
        }
    }
}
