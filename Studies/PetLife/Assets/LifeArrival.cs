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

        // The clock keeps running while the player gets acquainted. Only a
        // fresh tap starts the launch clock. Skip ends only the movie.
        float portalAt=-1;
        Vector4 portalPose;
        float PlayBeat=>Repeat(clock-2.64f,6.4f);
        bool FirstContact(bool skipFilm=false){
            if(!skipFilm && !d.Reduced && clock<1.82f)
                skipFilm=Button("Skip",286,25,82,50)||back;
            if(skipFilm){
                if(overture){overture.Stop();music.UnPause();}
                enteringTube=false;
                visible=true;
                clock=2.64f;
            }
            if(enteringTube&&clock<.83f)IrisWash(1-Cue(.49f,.83f));
            if(!d.Reduced)ArrivalMotion();
            if(portalAt<0 && !skipFilm && (d.Reduced||clock>=1.82f) && p.Down){
                if(d.Intro||d.Reduced)return true;
                portalAt=clock;
                portalPose=new Vector4(px,py,stretch,turn);
            }
            float exit=clock-portalAt;
            bool leaving=portalAt>=0;
            float text=leaving?1-Ramp(exit,0,.22f):1;
            float hello=d.Reduced?1:Cue(1.82f,2.25f);
            ui.Text("Welcome to the lab",195,640,26,Alpha(White,text*(1-hello)),true);
            ui.Text("Hi! I'm COghe.",195,640,28,Alpha(White,text*hello),true);
            ui.Text("Life sign detected",195,694,16,Alpha(Mint,text*(1-hello)),true);
            float pulse=.5f+.5f*Motion*Cos(clock*4.5f);
            ui.Glow(195,702,76+12*pulse,Alpha(Mint,.16f*text*hello));
            ui.Text("Tap anywhere to jump",195,701-3*pulse,18,Alpha(Mint,text*hello),true);
            float slip=0;
            if(leaving){
                // Land a playful hop first. Push off, follow an arc, then
                // pour into the mint port. Nothing advances while waiting.
                float gather=Ramp(exit,0,.21f);
                float jump=InverseLerp(.24f,.94f,exit);
                float spring=Wave(exit,.19f,.24f,.4f);
                float crouch=Wave(exit,0,.19f,.34f);
                slip=Ramp(exit,.70f,.96f);
                px=Lerp(portalPose.x,195,gather)+151*jump-14*crouch;
                py=Lerp(portalPose.y,516,gather)-190*jump-276*jump*(1-jump);
                stretch=Lerp(portalPose.z,1,gather)-.25f*crouch+.21f*spring;
                turn=Lerp(portalPose.w,0,gather)+5*crouch-25*Wave(exit,.22f,.57f,.91f);
                factor=1-.94f*slip;
                petTurn=20*Ramp(exit,.04f,.37f);
                if(exit-dt<.24f&&exit>=.24f)Sound("creature_whoosh",.36f);
                if(exit-dt<.81f&&exit>=.81f)Sound("creature_exit",.3f);
                ui.Shade(.9f*Ramp(exit,.88f,1.1f));
            }
            ArrivalPort(d.Reduced?1:hello,slip);
            return leaving && exit>=1.1f;
        }

        // Head tilt, cheeky tongue curl, double hop, then a sideways squint.
        // Relative times loop only the idle, never the first landing sound.
        void ArrivalExpression(ref Pose q,ref float fan,ref float reach,ref float tongueReach,ref float side){
            if(portalAt>=0){
                float spring=Ramp(clock-portalAt,0,.21f);
                q.gaze=spring;q.up=.9f*spring;q.focus=spring;q.smile=spring;
                q.Squeeze(Wave(clock-portalAt,0,.16f,.34f));
                return;
            }
            if(clock<2.64f)return;
            float t=PlayBeat;
            side=Repeat(clock-2.64f,12.8f)<6.4f?1:-1;
            float tease=HoldPose(t,.32f,.66f,1.12f,1.48f);
            float bounce=Wave(t,1.83f,2.26f,2.59f)+Wave(t,2.57f,2.83f,3.14f);
            float squint=HoldPose(t,3.37f,3.79f,4.19f,4.45f);
            float look=HoldPose(t,4.7f,5.06f,5.36f,5.92f);
            q.gaze=side*(.94f*Wave(t,0,.36f,.78f)-squint)+look;
            q.up=.8f*(look+bounce)-.68f*tease;
            q.rise+=.12f*tease-.083f*squint;
            q.roll+=side*(13*tease-14*squint);
            q.nod+=7*tease;
            q.Squeeze(.56f*squint+.96f*Wave(t,1.09f,1.38f,1.67f)+.96f*Wave(t,2.96f,3.14f,3.42f));
            q.Beam(.7f*bounce+.6f*squint+.48f*look);
            q.cheeks+=.85f*squint;
            q.gape+=.35f*look+.48f*bounce;
            q.purse=look;
            fan=Max(fan,tease+squint+bounce);
            reach+=.19f*tease+.11f*squint;
            tongueReach=Max(tongueReach,tease);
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
            if(clock>=2.64f && portalAt<0){
                float t=PlayBeat;
                float hop1=InverseLerp(2.02f,2.51f,t);
                float hop2=InverseLerp(2.65f,3.03f,t);
                float arc1=4*hop1*(1-hop1), arc2=4*hop2*(1-hop2);
                float tuck=Wave(t,1.74f,1.99f,2.13f)+Wave(t,2.48f,2.57f,2.76f)+Wave(t,3,3.1f,3.33f);
                py-=61*arc1+33*arc2;
                px+=28*(hop1-hop2);
                stretch+=.14f*arc1+.10f*arc2-.18f*tuck;
                turn+=-10*arc1+8*arc2;
            }
            if(clock-dt<1.82f&&clock>=1.82f)Sound("creature_land",.44f);
            if(clock-dt<2.16f&&clock>=2.16f)Sound("creature_hi",.46f);
            if(portalAt<0 && clock-dt<4.65f&&clock>=4.65f)Sound("creature_pop",.26f);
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
            float hint=portalAt<0?a:a*(1-Ramp(clock-portalAt,0,.32f));
            for(int i=0;i<2;i++)ui.Icon("arrow",295+17*i+3*pulse,y,22,Alpha(White,hint));
        }
    }
}
