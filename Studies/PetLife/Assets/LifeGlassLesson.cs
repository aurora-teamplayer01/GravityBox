using GravityBox.Venom;
using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // The three introductory chambers use the live Slime controls. This
        // overlay is a demonstration only. It never sends or adjusts a drag.
        static readonly string[] ChamberCount={"1 / 3","2 / 3","3 / 3"};
        float glassIdle;
        bool dropHeard;
        bool GlassLanding=>glass?.Drop!=null && !glass.Drop.Settled;

        void ResumeGlassInput(){
            // VenomLevelController automatically pauses on OS suspension.
            // A player-initiated pause has a separate page. Never close it.
            if(adPanel!=AdPanel.None || DiveLost || Recalling || loading || !campaign || page!=Page.Slime || !campaign.Owner.Paused)return;
            ui?.ResetPointer();
            campaign.CancelPointer();
            campaign.Owner.TogglePause();
        }

        void PoseGlassDrop(float now){
            var hit=glass.Drop.ImpactAt;
            float t=now-hit;
            float speed=Clamp01(Abs(Vector3.Dot(cloud.Velocity,campaign.Root.up))/2.5f);
            float squash=hit<0?-.84f*speed:Wave(t,-.01f,.026f,.097f)-.48f*Wave(t,.064f,.12f,.186f);
            var pose=pet.Tissue;
            pose.Compress=squash*1.83f;
            pose.Head.y=-.22f*squash;
            pose.Fringe.y=-.81f*squash;
            pet.Tissue=pose;
        }

        void ShowGlassDrop(){
            Footer("Pull down-left a little, then release");
            var drop=glass.Drop;
            if(drop.ImpactAt<0){dropHeard=false;return;}
            if(!dropHeard){
                landing=slimeBeat;
                dropHeard=true;
                TrainingSound("creature_splat",.47f,.88f);
            }
            if(d.Reduced)return;
            float age=Clamp01((campaign.Matter.SimulationTime-drop.ImpactAt)/.23f);
            if(age>=1)return;
            var s=campaign.Slime;
            var floor=campaign.Root.InverseTransformPoint(s.Centre());
            floor.y=s.RoomMin.y;
            var at=ui.Local(campaign.Owner.View.WorldToScreenPoint(campaign.Root.TransformPoint(floor)));
            for(int side=-1;side<=1;side+=2)
                for(int i=0;i<3;i++){
                    float a=.14f+i*.39f;
                    var dir=new Vector2(side*Cos(a),-Sin(a));
                    var point=at+dir*(29+age*39);
                    var tail=point+dir*(11*(1-age));
                    ui.Line(point.x,point.y,tail.x,tail.y,2.8f,Alpha(Mint,1-age));
                }
        }

        readonly struct GlassCue
        {
            public readonly Vector3 Direction;
            public readonly float Power;
            public readonly string Tip;
            public GlassCue(float degrees,float power,string tip){
                Direction=new Vector3(Cos(degrees*Deg2Rad),Sin(degrees*Deg2Rad),0);
                Power=power;Tip=tip;
            }
        }

        GlassCue GlassMove(Vector3 here){
            // Use the current side of each slit, not how many times the
            // player has launched. A short hop can land on the same side.
            if(SeekingPad){
                if(lesson==0 && here.y<-.18f && here.x<-.07f)
                    return new GlassCue(45,.33f,"Pull down-left a little, then release");
                if(lesson==2){
                    switch(circuit.Pressed){
                        case 0 when here.x<-.28f && here.y>.44f:
                            return new GlassCue(37,.94f,"Spring to the gold wall pad");
                        case 1 when here.x>.48f && here.y>.26f:
                            return new GlassCue(107,.95f,"Spring up to the ceiling");
                        case 2 when here.y>.76f && here.x>.25f:
                            return new GlassCue(-90,.30f,"Drop onto the glass step");
                        case 3 when here.y>.1f && here.x>.21f:
                            return new GlassCue(180,.20f,"Hop off the left edge");
                        case 3 when here.y<-.18f && here.x<.2f:
                            return new GlassCue(40,.85f,"Bounce to the right wall");
                        case 4 when here.x>.48f:
                            return new GlassCue(180,.74f,"Skim left across the last pad");
                    }
                }
                var toPad=circuit.Points[circuit.Pressed]-(Vector2)here;
                float t=Clamp(toPad.magnitude*.44f,.11f,.5f);
                toPad.y+=4.9f*t*t;
                return new GlassCue(Atan2(toPad.y,toPad.x)*Rad2Deg,Clamp((toPad.magnitude/t-1)/2.4f,.12f,1),"Land on the gold pad");
            }
            if(lesson==0 && here.y<-.18f && here.x>.1f)
                return new GlassCue(78,.93f,"Pull down farther to reach the exit");
            if(lesson==1){
                if(here.x<-.5f)return new GlassCue(-27,.5f,"Pull up-left to slide under the glass");
                if(here.x<.15f)return new GlassCue(0,.70f,"Pull left to skim the floor");
                if(here.y<-.21f)return new GlassCue(60,.80f,"Pull down and left to hop up");
                if(here.x<.69f)return new GlassCue(-10,.50f,"Slip through the last gap");
            }
            // After a detour, show how to aim back toward the real outlet.
            var delta=campaign.Root.InverseTransformPoint(campaign.Owner.Outlet.position)-here;
            float power=lesson==0?.94f:.78f;
            float flight=Abs(delta.x)/COgheSlimeControl.SpeedFor(power);
            return new GlassCue(Atan2(delta.y+4.9f*flight*flight,delta.x)*Rad2Deg,power,"Aim for the glowing exit");
        }

        void DrawGlassLesson(){
            Card(70,20,250,55);
            ui.Text(PetExercise.Title(1,lesson),195,37,17,White,true);
            ui.Text(ChamberCount[lesson],162,59,12,Mint,true);
            for(int i=0;i<3;i++)
                ui.Box(187+21*i,57,17,5,2.5f,i<lesson?Mint:i==lesson?Gold:Alpha(Alloy,.27f));
            var body=campaign.Slime;
            if(GlassLanding || p.Held || p.Up || body.Pulling || body.Flying || !campaign.Owner.CanControl ||
               campaign.Owner.Completed || campaign.Owner.Lost || campaign.Matter.EscapedCount!=0){
                glassIdle=0;return;
            }
            glassIdle+=dt;
            float ready=body.Launches==0?.15f:1.2f;
            if(glassIdle<ready || !body.Anchored)return;
            var view=campaign.Owner.View;
            var centre=body.Centre();
            var cue=GlassMove(campaign.Root.InverseTransformPoint(centre));
            // Finger distance is projected in metres so the demonstration
            // stays valid on both phone and tablet safe areas.
            float reach=Lerp(COgheSlimeControl.DeadZone,COgheSlimeControl.MaxPull,cue.Power);
            var target=centre-campaign.Root.TransformDirection(cue.Direction*reach);
            var petAt=ui.Local(view.WorldToScreenPoint(centre));
            var drag=ui.Local(view.WorldToScreenPoint(target))-petAt;
            if(drag.sqrMagnitude<1)return;
            var pivot=new Vector2(195,422);
            if(Abs(petAt.y-pivot.y)<118)pivot.y+=petAt.y<pivot.y?127:-127;
            var from=pivot-drag*.5f;
            var to=pivot+drag*.5f;
            var axis=drag.normalized;
            var side=new Vector2(-axis.y,axis.x);
            float beat=Repeat(glassIdle-ready,2.85f);
            float a=d.Reduced?1:SmoothStep(0,1,beat/.35f)*SmoothStep(1,0,(beat-2)/.45f);
            if(a<.01f)return;
            float f=d.Reduced?0:SmoothStep(0,1,(beat-.54f)/1.03f);
            var at=Vector2.Lerp(from,to,f);
            // The old glove occupied almost all of the first short
            // drag and completely hid its arrowhead as it reached the
            // release point. Reserve a parallel lane above the finger.
            // Same origin-to-release vector, no artificial minimum pull.
            var ink=Alpha(Navy,.95f*a);
            var motion=Alpha(Mint,a);
            if(Abs(side.y)<.52f?side.x>0:side.y>0)side=-side;
            var lane=side*31;
            var tail=from+lane;
            var tip=to+lane;
            var end=tip-axis*10;
            ui.Line(tail.x,tail.y,end.x,end.y,9,ink);
            ui.Line(tail.x,tail.y,end.x,end.y,4,motion);
            ui.Dot(tail.x,tail.y,6,ink);
            ui.Dot(tail.x,tail.y,3,Alpha(White,a));
            ui.Tri(tip+axis*3,end+side*11-axis*5,end-side*11-axis*5,ink);
            ui.Tri(tip,end+side*7-axis*2,end-side*7-axis*2,motion);
            var trace=Vector2.Lerp(tail,end,f);
            ui.Dot(trace.x,trace.y,2.5f,Alpha(White,a));
            ui.Dot(from.x,from.y,10,ink);
            ui.Arc(from.x,from.y,9,2,0,2*PI,motion);
            ui.Dot(from.x,from.y,3,Alpha(White,a));
            for(int j=15;j<drag.magnitude;j+=10){
                var spot=from+j*axis;
                ui.Dot(spot.x,spot.y,2.8f,ink);
                ui.Dot(spot.x,spot.y,1.5f,motion);
            }
            ui.Glow(at.x,at.y,26,Alpha(Mint,.4f*a));
            if(!d.Reduced)ui.Arc(at.x,at.y,10+9*Clamp01((beat-1.59f)/.5f),2,0,2*PI,motion);
            LessonHand(at.x,at.y,a);
        }

        // Outline and fill a tiny glove using the existing screen mesh.
        void LessonHand(float x,float y,float opacity){
            for(int layer=0;layer<2;layer++){
                float b=layer==0?2:0;
                Color tint=Alpha(layer==0?Navy:White,opacity);
                ui.Box(x-3-b,y-2-b,7+2*b,24+2*b,4+b,tint);
                ui.Box(x-3-b,y+11-b,22+2*b,19+2*b,6+b,tint);
                ui.Line(x+1,y+25,x-8,y+15,7+2*b,tint);
                ui.Dot(x-8,y+15,3.5f+b,tint);
                for(int j=0;j<3;j++)ui.Box(x+3+5*j-b,y+7+2*j-b,6+2*b,12+2*b,3+b,tint);
            }
            ui.Box(x-1,y+26,17,5,2,Alpha(Navy,opacity));
            ui.Box(x,y+27,15,3,1.5f,Alpha(Mint,opacity));
        }

        void GlassLessonFooter(){
            var body=campaign.Slime;
            Card(21,753,348,56);
            string tip;
            var tint=White;
            if(body.Flying || !body.Anchored)tip=body.Bounces>0?"Bounce!":"Wait for me to land";
            else if(!body.Pulling && body.Launches==0 && body.Cancels>0)tip="Drag farther, then let go";
            else{
                var cue=GlassMove(campaign.Root.InverseTransformPoint(body.Centre()));
                tip=cue.Tip;
                if(body.Pulling){
                    // Feedback is advisory only. The real launch angle,
                    // power and preview still belong to SlimeControl.
                    var aim=campaign.Root.InverseTransformDirection(body.PreviewVelocity);
                    float margin=lesson==0?.065f:.11f;
                    if(aim.sqrMagnitude<.01f)tip="Pull a little farther";
                    else if(Vector3.Dot(aim.normalized,cue.Direction)<.982f)tip="Aim the dotted path";
                    else if(body.Power<cue.Power-margin)tip="Pull a little farther";
                    else if(body.Power>cue.Power+margin)tip="Try a shorter pull";
                    else{tip="Let go to launch!";tint=Mint;}
                }
            }
            ui.Text(tip,195,781,15,tint,true);
        }
    }
}
