using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        void LabSeal(){
            const float y=113;
            ui.Glow(195,y,108,Alpha(Mint,.18f));
            ui.Dot(195,y,49,Navy);
            ui.Arc(195,y,49,2,0,2*PI,Rim);
            ui.Icon("pet",195,y,59,Mint);
            for(int i=0;i<2;i++){
                float a=i*PI-.68f+Motion*clock*.48f;
                var c=i==0?Mint:Gold;
                ui.Arc(195,y,58,2,a-2.25f,a,Alpha(c,.67f));
                float x=195+58*Cos(a),h=y+58*Sin(a);
                ui.Glow(x,h,13,Alpha(c,.55f));ui.Dot(x,h,3.1f,c);
            }
        }

        // The same living portrait as Home. The first scene's elapsed time
        // drives both sound and pose. No queued callback can outlive Skip.
        bool FirstContact(){
            if(enteringTube&&clock<.83f)IrisWash(1-Cue(.49f,.83f));
            if(!d.Reduced)ArrivalMotion();
            else ArrivalPort(1,0);
            bool skip=Button("Skip",286,25,82,50)||back;
            bool touch=Hit(px-88,py-176,176,198);

            float first=1-Cue(1.8f,2.14f);
            float hello=Cue(1.98f,2.32f)*(1-Cue(3.83f,4.16f));
            float ask=Cue(4.02f,4.4f);
            ui.Text("Welcome to the lab",195,640,26,Alpha(White,first),true);
            ui.Text("Hi! I'm COghe.",195,640,28,Alpha(White,hello),true);
            ui.Text("Help me escape!",195,640,27,Alpha(White,ask),true);
            ui.Text("Life sign detected",195,694,16,Alpha(Mint,first),true);
            ui.Text("Tap to say hello",195,694,16,Alpha(Mint,hello),true);
            ui.Text("Pull back and let go",195,694,16,Alpha(Mint,ask),true);
            // This doubles as the old Meet target, including quick taps.
            bool advance=Hit(50,604,290,115);
            for(int i=0;i<3;i++){
                float x=145+i*37;
                ui.Box(x,753,26,4,2,Alpha(White,.21f));
                float fill=InverseLerp(i*2.18f,(i+1)*2.18f,clock);
                if(fill>0)ui.Box(x,753,26*(d.Reduced?1:fill),4,2,Mint);
            }
            if(!d.Reduced && clock>6.35f)ui.Shade(.82f*Cue(6.35f,6.60f));
            return skip||touch||advance||clock>=6.6f;
        }

        void ArrivalMotion(){
            float fall=InverseLerp(.44f,1.82f,clock);
            float land=Beat(1.67f,1.86f,2.10f);
            float hop=InverseLerp(1.96f,2.40f,clock);
            py=209+307*fall*fall-65*hop*(1-hop);
            factor=.29f+.71f*Cue(.49f,1.78f);
            stretch=1+.24f*Beat(.48f,1.43f,1.82f)-.23f*land+.08f*Beat(1.91f,2.10f,2.46f);
            if(clock<2.62f){
                float lockOn=Beat(.04f,.72f,1.94f);
                Calibrate(fall,py-67*factor,Mint,lockOn);
                for(int side=-1;side<=1;side+=2){
                    float x=195+side*(39+25*fall);
                    ui.Gradient(x-9,152,18,py-167,8,Alpha(Mint,0),Alpha(Mint,.43f*lockOn));
                    ui.Glow(x,py-16,23,Alpha(Mint,.4f*lockOn));
                }
                if(clock>1.82f)ArrivalSplash(Cue(1.82f,2.62f));
            }
            if(clock>=4){
                float notice=Beat(4,4.47f,5.21f), crouch=Beat(5.04f,5.47f,5.73f);
                float jump=InverseLerp(5.58f,6.43f,clock);
                float slip=Cue(6.10f,6.49f);
                // Lean away, compress, spring in an arc and slip through
                // the same mint port shape that opens in the first room.
                px=195+151*jump-24*crouch;
                py=516-184*jump-282*jump*(1-jump);
                factor=1-.94f*slip;
                stretch+=.08f*notice-.21f*crouch+.24f*Beat(5.53f,5.83f,6.34f);
                petTurn=18*notice+21*jump;
                turn=6*crouch-29*Beat(5.53f,5.94f,6.38f);
                ArrivalPort(Cue(4,4.42f),slip);
            }
            if(clock-dt<1.82f&&clock>=1.82f)Sound("creature_land",.52f);
            if(clock-dt<2.16f&&clock>=2.16f)Sound("creature_hi",.62f);
            if(clock-dt<2.79f&&clock>=2.79f)React(Act.Cuddle);
            if(clock-dt<4.17f&&clock>=4.17f){
                React(Act.Peek);contact=1;
                Sound("glass_tok",.46f);
            }
            if(clock-dt<4.48f&&clock>=4.48f)Sound("creature_curious_1",.48f);
            if(clock-dt<5.57f&&clock>=5.57f)Sound("creature_whoosh",.43f);
            if(clock-dt<6.27f&&clock>=6.27f)Sound("creature_exit",.39f);
        }

        void ArrivalSplash(float u){
            for(int i=0;i<12;i++){
                float side=i%2==0?1:-1;
                float x=195+side*(57+u*(47+8*i));
                float y=516-4*(40+13*(i%5))*u*(1-u);
                ui.Dot(x,y,(1-u)*(3+i%3),Alpha(Mint,1-u));
            }
        }

        void ArrivalPort(float a,float slip){
            const float x=346,y=326;
            float pulse=Motion*Sin(clock*7);
            ui.Glow(x,y,77+6*pulse,Alpha(Mint,.53f*a));
            ui.Box(x-15,y-42,30,84,15,Alpha(Navy,.86f*a));
            ui.Box(x-12,y-39,24,78,12,Alpha(Mint,a));
            ui.Gradient(x-9,y-36,18,72,9,Alpha(Slate,a),Alpha(Navy,a));
            if(slip>0)ui.Glow(x,y,43,Alpha(Mint,slip));
            float hint=a*(1-Motion*Cue(5.27f,5.57f));
            for(int i=0;i<2;i++)ui.Icon("arrow",295+17*i+3*pulse,y,22,Alpha(White,hint));
        }
    }
}
