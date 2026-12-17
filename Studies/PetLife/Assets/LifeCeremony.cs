using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Drive the skin, eye line, silhouette, light and sound with the same
        // clock. No queued events survive Skip, a replay or a page change.
        Color eggGlow;
        float Cue(float from,float to)=>SmoothStep(0,1,InverseLerp(from,to,clock));
        float Beat(float from,float peak,float to)=>Cue(from,peak)*(1-Cue(peak,to));
        bool Performing=>page==Page.Reveal&&!d.Reduced&&clock<RevealDone;
        float RevealDeck=>Lerp(replay?463:331,516,Cue(0,.62f));
        float RevealPanel=>page==Page.Reveal?Cue(5.97f,RevealDone):0;
        float Cocoon=>Performing?Cue(.92f,1.44f)*(1-Cue(3.04f,3.84f)):0;
        float RevealSmile=>Performing?ceremonySmile:0;
        float RevealGaze=>Performing?ceremonyLook:0;
        float RevealLids=>Performing?ceremonyLids:0;
        float RevealLift=>Performing?ceremonyLift:0;
        float ceremonyTime,ceremonySmile,ceremonyLook,ceremonyLids,ceremonyLift;

        void Ceremony(PetMemory a){
            Lineage form=a.Form;
            int trait=form.Family==10 && a.Skill>=0?a.Skill:form.Main;
            float side=form.Side==0?-1:1;
            float size=(a.Stage-1)/8f;
            Color gleam=a.Stage==9?Gold:Color.Lerp(Mint,tones[trait],.68f);

            eggGlow=gleam;
            // A tracking light catches the pet's eye. It leans in,
            // blinks at the tickle, then takes a breath and curls up.
            float peek=Beat(.08f,.64f,1.19f), tickle=Beat(.72f,.94f,1.18f);
            float inhale=Beat(.99f,1.13f,1.42f), curl=Beat(1.16f,1.36f,1.63f);
            float tuck=Cocoon;
            factor=Lerp(Lerp(replay?.87f:.73f,1,Cue(0,.62f)),.93f,tuck);
            py=Lerp(RevealDeck,511,tuck);
            turn=side*(7*peek-11*tickle+6*curl);
            petTurn=side*(24*peek-10*inhale);
            stretch=1-.11f*tickle+.105f*inhale-.19f*curl;
            ceremonyLook=side*(.95f*peek-.54f*tickle);
            ceremonyLids=Max(Beat(.78f,.91f,1.11f),Cue(1.31f,1.7f)*(1-Cue(3.07f,3.36f)));
            ceremonySmile=.55f*peek;
            ceremonyLift=0;
            float mote=Beat(.03f,.48f,1.03f);
            Calibrate(Cue(.07f,1.38f),RevealDeck-111,Mint,Beat(0,.64f,1.4f));
            if(mote>0){
                float x=195+side*(138-119*Cue(.29f,1.01f));
                float y=RevealDeck-116-81*Beat(0,.42f,1.08f);
                ui.Glow(x,y,31,Alpha(gleam,.69f*mote));
                ui.Dot(x,y,4*mote,White);
                ui.Arc(x,y,9*mote,1.6f,0,PI*2,Alpha(gleam,mote));
            }
            if(clock>=2.91f)Unfurl(form,trait,size,side);
            if(clock>=1.22f && clock<4.56f)Hatching(a.Stage,side,gleam);
            if(clock>=LandAt)Landing(trait,size,side,gleam,form.Stage>=2&&form.Species>=0);
            if(ceremonyTime<.87f&&clock>=.87f)Sound("creature_pop",.28f);
            if(ceremonyTime<1.35f&&clock>=1.35f)Sound("creature_melt",.42f);
            if(ceremonyTime<1.73f&&clock>=1.73f)Sound("glass_tok",.27f);
            if(ceremonyTime<2.19f&&clock>=2.19f)Sound("glass_tok",.39f);
            if(ceremonyTime<2.57f&&clock>=2.57f)Sound("creature_split",.28f);
            if(ceremonyTime<2.91f&&clock>=2.91f){
                Sound("confetti_pop",.40f);Sound("creature_merge_full",.53f);
            }
            if(ceremonyTime<3.43f&&clock>=3.43f)Sound(a.Stage==9?"creature_tada":"creature_happy",.5f);
            if(ceremonyTime<LandAt&&clock>=LandAt)Sound(trait==0?"creature_splat":"creature_land",.44f);
            if(ceremonyTime<5.73f&&clock>=5.73f)Sound(a.Toy==1?"drum_hi":"creature_hi",.38f);
            ceremonyTime=clock;
        }

        void Unfurl(Lineage form,int trait,float size,float side){
            // Each family has its own hang time and silhouette. Hybrids
            // echo their second skill on the way down.
            float launch=Beat(2.91f,3.82f,LandAt);
            float drift=Cue(3.12f,3.81f)*(1-Cue(trait==3?4.44f:4.03f,LandAt));
            float arc=Beat(3.05f,3.78f,4.67f)-Beat(3.78f,4.46f,LandAt);
            ceremonyLift=Clamp01(drift*(.8f+.2f*size));
            ceremonySmile=.9f*Beat(3.13f,3.82f,4.88f);
            ceremonyLook=side*.61f*arc;
            // The feet rise with the centre of mass, then descend with
            // increasing speed. Full size is reached in the air.
            py-=(82+size*26)*drift;
            // Ink shoots up through the opening and unfurls into the new body.
            float jet=Beat(2.97f,3.29f,3.75f);
            stretch+=.47f*jet;
            py+=12*jet;
            turn+=side*6*jet;
            factor+=.045f*launch;
            if(trait==1)factor*=1-.07f*launch;
            for(int pass=0;pass<2;pass++){
                if(pass==1 && (form.Family<4||form.Family==10))break;
                float weight=pass==0?1:.52f*Cue(3.6f,4.03f);
                switch(pass==0?trait:form.Second){
                    case 0: // broad chest, short heavy drop
                        stretch-=weight*.13f*drift;
                        petTurn+=side*weight*24*arc;
                        py+=weight*22*launch;
                        break;
                    case 1: // a dart and a counterbank
                        px+=side*weight*23*arc;
                        turn+=side*weight*13*arc;
                        py-=weight*16*launch;
                        break;
                    case 2: // sweeping figure eight
                        petTurn+=side*weight*45*arc;
                        turn-=side*weight*9*launch;
                        px-=side*weight*14*arc;
                        break;
                    case 3: // float with the tide, then stretch to land
                        turn+=side*weight*6*arc;
                        stretch+=weight*.075f*launch;
                        py-=weight*13*drift;
                        break;
                }
            }
        }

        void Landing(int trait,float size,float side,Color gleam,bool hasInstinct){
            float thump=Beat(LandAt,4.922f,5.14f);
            float spring=Beat(4.91f,5.13f,5.37f);
            float inspect=Beat(5.07f,5.45f,5.83f);
            float shy=Beat(5.39f,5.63f,5.84f),hello=Beat(5.64f,5.93f,6.23f);
            float settle=Beat(6.13f,6.27f,RevealDone);
            // Give the first intact gesture room after the shared touchdown.
            // Keep the smile, tone and heart on the original welcome cue.
            if(hasInstinct){
                inspect*=.17f;shy*=.27f;hello*=.34f;
            }
            py-=spring*(trait==1?24:8)+hello*(21+size*12);
            stretch+=spring*.094f-thump*(trait==0?.23f:.17f)-shy*.14f+hello*.085f-settle*.082f;
            turn+=side*(4*thump-8*inspect+7*hello-3*settle);
            petTurn+=side*(32*inspect-10*hello);
            ceremonyLift=Clamp01(spring*.46f+hello);
            ceremonyLids=Max(Beat(LandAt,4.93f,5.06f),hasInstinct?0:Beat(5.62f,5.88f,6.13f));
            ceremonyLook=-side*.88f*inspect;
            ceremonySmile=Max(ceremonySmile,Beat(5.30f,5.84f,RevealDone));
            float ring=Cue(LandAt,5.52f);
            if(ring>0 && ring<1){
                float radius=35+125*ring;
                Color water=Alpha(gleam,.68f*Sin(PI*ring));
                // A front half-reflection on the shelf, never across the eyes.
                for(int i=0;i<24;i++){
                    float t=PI*i/24,u=PI*(i+1)/24;
                    ui.Line(195+radius*Cos(t),516+.15f*radius*Sin(t),
                        195+radius*Cos(u),516+.15f*radius*Sin(u),2,water);
                }
            }
            float love=Cue(5.7f,RevealDone);
            if(love>0){
                float x=195+side*(112+16*Sin(PI*love));
                float y=337-119*love;
                float opacity=Sin(PI*love);
                ui.Glow(x,y,37,Alpha(Peach,.45f*opacity));
                ui.Icon("heart",x,y,24*opacity,Alpha(Peach,opacity));
            }
        }

        void Hatching(int stage,float side,Color gleam){
            const float split=2.91f;
            float charge=Cue(1.22f,1.75f)*(1-Cue(split,3.21f));
            float spark=Beat(2.72f,split,3.26f);
            float burst=Cue(split,3.59f);
            float radius=75+93*burst;
            if(charge>0){
                Calibrate(Cue(1.29f,2.76f),435,gleam,charge*.74f);
                float breath=1+.06f*Sin(17*clock);
                for(int i=0;i<4;i++){
                    float a=PI*.5f*i+side*clock;
                    ui.Arc(195,435,92*breath,1.7f,a,a+.49f,Alpha(gleam,charge*.78f));
                    ui.Dot(195+Cos(a)*92*breath,435+Sin(a)*92*breath,2.4f,Alpha(White,charge));
                }
            }
            if(spark>0){
                ui.Glow(195,422,165,Alpha(gleam,.42f*spark));
                ui.Glow(195,411,80,Alpha(White,.45f*spark));
                ui.Arc(195,428,radius,3,0,PI*2,Alpha(White,.61f*spark));
            }
            // The radiating droplets follow independent parabolic paths.
            float t=clock-split;
            int count=14+stage*2;
            for(int i=0;i<count;i++){
                float seed=Repeat(i*.618034f,1);
                float angle=i*2.399963f+side*.26f;
                float speed=76+89*seed;
                float life=t-.075f*seed;
                if(life<0){
                    float a=angle+side*clock*.64f, r=95+23*seed;
                    float x=195+Cos(a)*r,y=430+Sin(a)*r;
                    ui.Dot(x,y,1.4f+seed,Alpha(White,charge*(.54f+.42f*Sin(i+5*clock))));
                    continue;
                }
                float fade=1-SmoothStep(0,1,InverseLerp(.19f,.77f+.58f*seed,life));
                if(fade<=0)continue;
                float u=Cos(angle),v=Sin(angle);
                float x0=195+u*(55+speed*life);
                float y0=425+v*52+(v*speed-152)*life+157*life*life;
                if(y0>519||x0<0||x0>390)continue;
                Color c=i%3==1?Gold:gleam;
                float alpha=fade*(1-SmoothStep(0,1,InverseLerp(493,518,y0)));
                float length=Max(0,1-life*3)*.09f;
                if(length>0)ui.Line(x0,y0,x0-length*speed*u,y0-length*(v*speed-152),2,Alpha(c,alpha));
                if(i%3==0){
                    ui.Dot(x0,y0,4*alpha,Alpha(Slate,alpha));
                    ui.Dot(x0-alpha,y0-alpha,2*alpha,Alpha(c,alpha));
                }else{
                    ui.Glow(x0,y0,14,Alpha(c,.57f*alpha));
                    ui.Icon("spark",x0,y0,(6+7*seed)*alpha,Alpha(White,alpha));
                }
            }
        }
    }
}
