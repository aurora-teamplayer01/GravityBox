using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        static readonly Color SurgeRed=C(0xff314c),ShellBlue=C(0x50eeff),AirMint=C(0x65ffba);
        static Color BoostColor(Aid kind)=>kind switch{
            Aid.Power=>SurgeRed,Aid.Shield=>ShellBlue,Aid.Oxygen=>AirMint,_=>Lilac
        };

        // Record the actual flight in lane metres. The portrait camera can pan
        // faster than the creature at the end of a jump.
        const float WakeLife=.26f;
        struct WakeSample { public Vector2 Point; public float At; }
        readonly WakeSample[] wake=new WakeSample[20];
        int wakeHead,wakeCount,wakeLaunch;
        void ResetBoostArt(){wakeHead=wakeCount=wakeLaunch=0;}
        void StepBoostArt(Vector2 here,bool continuous){
            var s=campaign.Slime;
            if(!continuous || !powerOn || Recalling || d.Reduced){ResetBoostArt();return;}
            if(wakeLaunch!=s.Launches){wakeCount=0;wakeLaunch=s.Launches;}
            while(wakeCount>0 && time-wake[(wakeHead-wakeCount+wake.Length)%wake.Length].At>=WakeLife)wakeCount--;
            if(!s.Flying || s.Launches==0)return;
            if(wakeCount>0 && time-wake[(wakeHead+wake.Length-1)%wake.Length].At<.012f)return;
            wake[wakeHead]=new WakeSample{Point=here,At=time};
            wakeHead=(wakeHead+1)%wake.Length;
            wakeCount=Min(wakeCount+1,wake.Length);
        }

        void DrawPowerWake(Vector2 petAt,float r){
            Vector2 prev=default;
            bool visible=false;
            for(int i=wakeCount;i>0;i--){
                var sample=wake[(wakeHead-i+wake.Length)%wake.Length];
                var pt=ReefPoint(sample.Point);
                bool show=VisibleInLane(pt);
                if(show && visible && (petAt-prev).sqrMagnitude>r*r){
                    float life=Clamp01(1-(time-sample.At)/WakeLife);
                    // Clip the trail against the body even on a fast ricochet.
                    float hit=BoostTouch(prev,pt,petAt,r);
                    var end=hit<=1?Vector2.Lerp(prev,pt,hit):pt;
                    ui.Line(prev.x,prev.y,end.x,end.y,r*.69f*life,Alpha(SurgeRed,.19f*life));
                    ui.Line(prev.x,prev.y,end.x,end.y,r*.24f*life,C(0xff7758,.35f*life));
                    float glow=Min(r*.61f*life,Vector2.Distance(end,petAt)-r*.75f);
                    ui.Glow(end.x,end.y,glow,Alpha(SurgeRed,.37f*life));
                }
                prev=pt;visible=show;
            }
        }

        void AirBubble(Vector2 pt,float r,float opacity){
            ui.Orb(pt.x,pt.y,r,Alpha(AirMint,.07f*opacity),Alpha(AirMint,.46f*opacity));
            ui.Arc(pt.x,pt.y,r,1,0,2*PI,Alpha(White,.78f*opacity));
            ui.Dot(pt.x-r*.34f,pt.y-r*.38f,r*.25f,Alpha(White,opacity));
        }

        void BoostToken(Vector2 at,Aid kind,float r){
            float x=at.x,y=at.y;
            Color c=BoostColor(kind);
            ui.Dot(x,y+r*.055f,r*1.08f,Navy);
            ui.Orb(x,y,r,White,c);
            ui.Orb(x,y,r*.87f,Color.Lerp(c,Navy,.52f),Navy);
            ui.Arc(x,y,r*.92f,r*.094f,-2.86f,-1.66f,White);
            if(kind==Aid.Power){
                ui.Glow(x,y,r*.94f,SurgeRed);
                ui.Icon("bolt",x,y,r*1.64f,C(0xff5235));
                ui.Icon("bolt",x,y-.04f*r,r*1.38f,C(0xffef9c));
                ui.Icon("bolt",x,y-.04f*r,r*.91f,White);
            }else if(kind==Aid.Shield){
                // A faceted crest with a bright central ridge.
                var top=at-Vector2.up*r*.67f;
                var tip=at+Vector2.up*r*.69f;
                for(int i=-1;i<=1;i+=2){
                    var a=at+new Vector2(i*.57f,-.44f)*r;
                    var b=at+new Vector2(i*.45f,.28f)*r;
                    ui.Tri(a,top,tip,i<0?ShellBlue:C(0x2b99ef));
                    ui.Tri(a,b,tip,i<0?C(0x26b6ed):C(0x286cce));
                    ui.Line(top.x,top.y,a.x,a.y,r*.12f,White);
                    ui.Line(a.x,a.y,b.x,b.y,r*.12f,White);
                    ui.Line(b.x,b.y,tip.x,tip.y,r*.12f,White);
                }
                ui.Line(top.x,top.y,tip.x,tip.y,r*.075f,White);
            }else if(kind==Aid.Oxygen){
                ui.Box(x-.29f*r,y-.68f*r,r*.58f,r*.15f,r*.07f,White);
                ui.Box(x-.1f*r,y-.6f*r,r*.2f,r*.26f,0,Dim);
                ui.Gradient(x-.38f*r,y-.45f*r,.76f*r,1.1f*r,r*.23f,White,AirMint);
                ui.Box(x-.38f*r,y-.23f*r,.76f*r,.59f*r,0,C(0x098779));
                ui.Icon("plus",x,y+.06f*r,r*.54f,White);
                AirBubble(at+new Vector2(.48f,-.37f)*r,r*.17f,1);
            }else{
                ui.Glow(x,y,r*.9f,Alpha(Lilac,.7f));
                ui.Icon("flag",x,y-r*.04f,r*1.36f,White);
                ui.Box(x-.47f*r,y+.51f*r,.94f*r,.12f*r,r*.06f,Lilac);
            }
        }

        void DrawPickup(Pickup drop,float r){
            var at=ReefPoint(drop.Spot);
            if(!VisibleInLane(at))return;
            float phase=d.Reduced?0:time*3;
            float pulse=Sin(phase);
            var tint=BoostColor(drop.Kind);
            if(Offers && drop.Kind!=Aid.Checkpoint){
                var foot=ReefPoint(drop.Spot-Vector2.up*.081f);
                ui.Box(foot.x-19,foot.y-5,38,6,3,Navy);
                ui.Box(foot.x-17,foot.y-4,34,3,1.5f,tint);
            }
            ui.Glow(at.x,at.y,r*(2.4f+.17f*pulse),Alpha(tint,.71f));
            BoostToken(at,drop.Kind,r*(1+.035f*pulse));
            ui.Icon("spark",at.x-r*.84f,at.y-r*.78f,9+2*pulse,White);
            if(drop.Kind==Aid.Oxygen){
                for(int i=0;i<3;i++){
                    float f=Repeat(phase*.29f+(i+.5f)/3,1);
                    var spot=at+new Vector2(1+Sin(f*5)*.2f,-.16f-1.54f*f)*r;
                    AirBubble(spot,r*(.11f+.11f*f),Sin(PI*f));
                }
            }
        }

        void PowerAura(Vector2 pt,float r){
            float angle=d.Reduced?0:time*2;
            float radius=r*(.94f+.028f*Sin(angle*3));
            ui.Arc(pt.x,pt.y,radius,7,0,PI*2,Alpha(SurgeRed,.22f));
            ui.Arc(pt.x,pt.y,radius,2.4f,0,PI*2,SurgeRed);
            for(int i=0;i<3;i++){
                float a=angle+i*PI*2/3;
                var edge=pt+new Vector2(Cos(a),Sin(a))*radius;
                ui.Glow(edge.x,edge.y,r*.26f,Alpha(SurgeRed,.86f));
                ui.Arc(pt.x,pt.y,radius,1.4f,a-.58f,a,C(0xffb784));
                ui.Icon("spark",edge.x,edge.y,7,White);
            }
        }

        void ShieldShell(Vector2 pt,float r){
            float charge=Clamp01(shields/3f),light=.16f+.84f*charge;
            float flare=d.Reduced?0:Clamp01(1-(time-shieldBreak)*3.6f);
            r*=(powerOn?1.21f:1.12f)-.06f*flare;
            // Keep the face clear. Only the outer edge reflects the full
            // charge, with a thinner, dimmer film after each absorbed hit.
            ui.Arc(pt.x,pt.y,r,5,0,PI*2,Alpha(ShellBlue,.23f*light));
            ui.Arc(pt.x,pt.y,r,8,0,PI*2,Alpha(ShellBlue,.18f*light));
            ui.Arc(pt.x,pt.y,r,1+charge*1.7f,0,PI*2,Alpha(ShellBlue,light));
            ui.Arc(pt.x,pt.y,r-3,2.3f,-2.76f,-2.03f,Alpha(White,light));
            ui.Arc(pt.x,pt.y,r-3,1.6f,.4f,1.14f,Alpha(White,.84f*light));
            for(int i=0;i<shields;i++){
                float a=-1.57f+(i-(shields-1)*.5f)*.29f;
                var gem=pt+new Vector2(Cos(a),Sin(a))*r;
                bool extra=i>=BasePlates;
                ui.Glow(gem.x,gem.y,8,extra?Gold:ShellBlue);
                ui.Dot(gem.x,gem.y,extra?3:2.2f,extra?Gold:White);
            }
        }

        void ShatterShield(float r){
            float t=(time-shieldBreak)/.53f;
            if(t<0 || t>=1)return;
            var at=ReefPoint(breakPoint);
            if(!VisibleInLane(at))return;
            float light=1-t;
            ui.Arc(at.x,at.y,r*(d.Reduced?1.12f:1.12f+t*.9f),2+light*3,0,2*PI,Alpha(White,light*light));
            if(d.Reduced)return;
            for(int i=0;i<12;i++){
                float a=i*PI/6+.17f;
                var dir=new Vector2(Cos(a),Sin(a));
                var shard=at+dir*r*(1.06f+(1-light*light)*(1+.4f*Sin(3.7f*i)))+Vector2.up*(t*t*24);
                var spin=new Vector2(Cos(a+t*(i%2==0?4:-6)),Sin(a+t*(i%2==0?4:-6)));
                var side=new Vector2(-spin.y,spin.x)*(r*.23f*light);
                var tip=shard+spin*(r*.39f*light);
                ui.Tri(shard-side,shard+side,tip,Alpha(ShellBlue,light));
                ui.Tri(shard,shard+side,tip,Alpha(White,light));
            }
        }

        void CheckpointBeacon(float scale){
            var spot=circuit.Points[checkpointPad];
            var pad=ReefPoint(spot);
            if(!VisibleInLane(pad))return;
            float half=circuit.Widths[checkpointPad]*.5f*scale;
            if(Pool.Flooded && Pool.WetColumn(spot.x) && !Pool.Marks[checkpointPad].Air && Pool.Surface>spot.y){
                ui.Arc(pad.x,pad.y,half,2,PI,2*PI,C(0x87edff));
                ui.Arc(pad.x,pad.y,half-4,1.4f,3.75f,4.32f,White);
            }
            var n=circuit.Normals[checkpointPad];n.y=-n.y;
            var basePt=pad+new Vector2(-n.y,n.x)*(half-5);
            var lamp=basePt-n*22;
            ui.Line(basePt.x,basePt.y,lamp.x,lamp.y,2,Lilac);
            ui.Glow(lamp.x,lamp.y,d.Reduced?23:23+3*Sin(time*4),Lilac);
            BoostToken(lamp,Aid.Checkpoint,10);
        }

        void BoostFeedback(Vector2 petAt,float r){
            float elapsed=time-boostAt;
            if(lastBoost!=Aid.None && elapsed>=0 && elapsed<2 && shieldBreak<boostAt){
                string label=lastBoost switch{
                    Aid.Power=>aimCharges>0?"Landing guide":"Pull farther · 150%",
                    Aid.Shield=>sparePlates>0?"Extra shield":"Shield ×3",
                    Aid.Oxygen=>Pool.DeepTank?"4× dive time":"2× dive time",_=>"Hold 2s to return"
                };
                ui.Box(242,77,139,23,11,Alpha(Navy,.94f));
                BoostToken(new Vector2(255,88.5f),lastBoost,9);
                ui.Text(label,321,88,12,White,true);
                if(!d.Reduced && elapsed<.42f){
                    float t=elapsed/.42f;
                    var at=ReefPoint(boostFxPoint);
                    if(!VisibleInLane(at))return;
                    var c=BoostColor(lastBoost);
                    float ring=16;
                    if(Vector2.Distance(at,petAt)<1.6f*r){
                        at=petAt;
                        ring=r*(shields>0?1.35f:1.11f);
                    }
                    ui.Arc(at.x,at.y,ring+28*t,2,0,PI*2,Alpha(c,1-t));
                    for(int i=0;i<7;i++){
                        float a=i*PI*2/7;
                        var q=at+new Vector2(Cos(a),Sin(a))*(ring+44*t);
                        ui.Icon("spark",q.x,q.y,14*(1-t),i%2==0?White:c);
                    }
                }
                return;
            }
            bool shield=shields>0 || time-shieldBreak<.7f;
            int width=(powerOn?27:0)+(shield?61:0)+(oxygenOn?27:0)+sparePlates*8;
            if(width==0)return;
            ui.Box(242,77,width,23,11,Alpha(Navy,.94f));
            float x=255;
            if(powerOn){BoostToken(new Vector2(x,88.5f),Aid.Power,9);x+=27;}
            if(oxygenOn){BoostToken(new Vector2(x,88.5f),Aid.Oxygen,9);x+=27;}
            if(shield){
                BoostToken(new Vector2(x,88.5f),Aid.Shield,9);
                for(int i=0;i<3;i++)ui.Box(x+13+i*10,84,7,9,3,i<BasePlates?ShellBlue:C(0x3b5361));
                for(int i=0;i<sparePlates;i++)ui.Box(x+43+i*8,84,6,9,3,Gold);
            }
        }

        // Use the existing ballistic preview, with no extra raycasts. This is
        // the first predicted contact, not a promise the soft body will stick.
        void LandingGuide(){
            if(aimCharges<=0 || !campaign.Slime.Pulling || guide==null ||
                !guide.Impact.gameObject.activeSelf || !circuit)return;
            Vector2 at=ui.Local(campaign.Owner.View.WorldToScreenPoint(guide.Impact.position));
            if(at.y<128 || at.y>708 || at.x<ui.Local(Screen.safeArea.min).x+21 ||
                at.x>ui.Local(Screen.safeArea.max).x-21)return;
            aimShown=true;
            int first=FreePickups?0:circuit.Pressed;
            int end=FreePickups?circuit.Free.Required:Min(first+1,circuit.Points.Length);
            bool aligned=false;
            var hit=(Vector2)campaign.Root.InverseTransformPoint(guide.Impact.position);
            for(int target=first;target<end && !aligned;target++){
                if(FreePickups && (circuit.Free.Mask&(1<<target))!=0)continue;
                Vector2 delta=hit-circuit.Points[target];
                var n=circuit.Normals[target];
                aligned=Abs(Vector2.Dot(delta,n))<.02f &&
                    Abs(delta.x*n.y-delta.y*n.x)<=circuit.Widths[target]*.5f;
            }
            Color hue=aligned?Mint:Gold;
            float r=d.Reduced?15:15+Sin(time*5);
            ui.Glow(at.x,at.y,22,Alpha(hue,.25f));
            for(int j=0;j<4;j++){
                float start=PI*.5f*j;
                ui.Arc(at.x,at.y,r,4,start-.55f,start+.55f,Navy);
                ui.Arc(at.x,at.y,r,2,start-.53f,start+.53f,hue);
            }
            ui.Box(at.x-22,at.y+18,44,10,5,Navy);
            for(int j=0;j<5;j++)ui.Dot(at.x+8*(j-2),at.y+23,2.5f,j<aimCharges?hue:Dim);
        }

        static readonly Color LaserRose=C(0xff285e),LaserAmber=C(0xff9129);
        void DrawLaserPad(int i,float scale){
            var pt=ReefPoint(circuit.Points[i]);
            float half=circuit.Widths[i]*scale*.5f;
            var n=circuit.Normals[i];n.y=-n.y;
            var tangent=new Vector2(-n.y,n.x);
            bool armed=laserIndex==i;
            float charge=armed?Clamp01(laserSeconds/LaserDelay):0;
            bool firing=charge>=1;
            var beam=pt+n*7;
            float left=ui.Local(Screen.safeArea.min).x,right=ui.Local(Screen.safeArea.max).x;
            if(beam.x<left-half || beam.x>right+half || beam.y<103 || beam.y>730)return;
            float pulse=d.Reduced?0:.5f+.5f*Sin(time*7);
            // Twin emitters on the ends of the contact strip. Keep the actual
            // circuit's check mark and the next target arrow visible.
            for(int side=-1;side<=1;side+=2){
                var start=beam+tangent*(half*side);
                var end=Vector2.Lerp(start,beam,charge);
                ui.Line(start.x,start.y,beam.x,beam.y,3,Navy);
                for(int k=0;k<3;k++){
                    var stripe=start-tangent*(side*(8+5*k));
                    if(8+5*k>half-1)break;
                    var tip=stripe-tangent*(side*2)+n*4;
                    ui.Line(stripe.x,stripe.y,tip.x,tip.y,2.5f,LaserRose);
                }
                if(armed){
                    ui.Line(start.x,start.y,end.x,end.y,firing?14:7,Alpha(LaserRose,firing?.58f:.36f));
                    ui.Line(start.x,start.y,end.x,end.y,firing?7:3,LaserRose);
                    ui.Line(start.x,start.y,end.x,end.y,firing?3:1.5f,firing?White:Gold);
                    ui.Glow(end.x,end.y,9+11*charge,LaserAmber);
                }
                ui.Glow(start.x,start.y,12+charge*10+3*pulse,Alpha(LaserRose,.8f));
                ui.Dot(start.x,start.y,5.3f,Navy);
                ui.Dot(start.x,start.y,3.6f,LaserRose);
                ui.Dot(start.x,start.y,1.8f,White);
            }
            if(!armed || firing)return;
            var timer=pt-n*45;
            timer.y=Clamp(timer.y,124,714);
            // On the very lowest platforms the footer leaves too little room
            // underneath. Put the clock beside a nozzle, clear of Recall.
            float limit=checkpointOn && timer.y>RecallY-54?RecallX-56:right-17;
            if(timer.y-pt.y<35 || timer.x>limit){
                float offset=half+20;
                timer.x=pt.x+(pt.x+offset<=limit?offset:-offset);
            }
            timer.x=Clamp(timer.x,left+17,limit);
            ui.Dot(timer.x,timer.y,16,Navy);
            ui.Arc(timer.x,timer.y,13,3,-PI*.5f,PI*(1.5f-charge*2),charge<.66f?Gold:LaserRose);
            ui.Text(laserSeconds<1?"3":laserSeconds<2?"2":"1",timer.x,timer.y,17,White,true);
        }

        // Keep the impact on the struck pad if a shield lets the player jump
        // away. During defeat the solver is paused, but the embers still cool.
        void DrawLaserBurst(){
            float elapsed=time-burnAt;
            if(elapsed<0 || elapsed>=1.14f)return;
            var view=campaign.Owner.View;
            float scale=view.pixelHeight/(2*view.orthographicSize*ui.Unit);
            if(DiveLost && circuit && laserIndex>=0)DrawLaserPad(laserIndex,scale);
            var at=ReefPoint(burnPoint);
            if(!VisibleInLane(at))return;
            float r=Clamp(.054f*scale,20,43);
            if(loss!=3){
                // A protected discharge splits and runs around the shell.
                // The separate shard burst carries the cost of the hit.
                float u=Clamp01(elapsed/.46f);
                if(u>=1)return;
                var basePt=at+Vector2.up*(r*.75f);
                ui.Glow(basePt.x,basePt.y,r*.72f,Alpha(ShellBlue,1-u));
                ui.Arc(at.x,at.y,r*1.14f,4,.5f,PI-.5f,Alpha(White,1-u));
                if(!d.Reduced)for(int side=-1;side<=1;side+=2){
                    for(int j=0;j<3;j++){
                        var dir=new Vector2(side,-.55f+j*.48f);
                        var end=basePt+dir*(r*(.72f+u*2));
                        var start=end-dir*(r*.61f*(1-u));
                        ui.Line(start.x,start.y,end.x,end.y,2.2f,Alpha(j==1?White:ShellBlue,1-u));
                        ui.Icon("spark",end.x,end.y,11*(1-u),White);
                    }
                }
                return;
            }
            float intensity=1-SmoothStep(0,1,elapsed/1.14f);
            float flash=Clamp01(1-elapsed*4);
            ui.Glow(at.x,at.y,r*2.6f,Alpha(LaserRose,intensity*.59f));
            ui.Glow(at.x,at.y+r*.49f,r*1.8f,Alpha(LaserAmber,intensity*.64f));
            if(!d.Reduced)ui.Glow(at.x,at.y,r*1.4f,Alpha(White,flash*.62f));
            for(int i=-4;i<=4;i++){
                float f=d.Reduced?.45f:Repeat(i*.38f+elapsed*(1.85f+.1f*i),1);
                float sway=Sin(f*2*PI+i)*.15f;
                var root=at+new Vector2(i*.22f,.65f-.13f*Abs(i))*r;
                var tip=root+new Vector2(sway,-(.54f+f)*intensity*(Abs(i)<2?.58f:1))*r;
                var edge=Vector2.right*(r*.22f*intensity);
                ui.Tri(root-edge,root+edge,tip,Alpha(LaserAmber,.84f*intensity));
                ui.Tri(root-edge*.7f,root+edge*.7f,Vector2.Lerp(root,tip,.68f),C(0xfff4aa,intensity));
                if(!d.Reduced){
                    var spark=tip+new Vector2(i*.16f,-1.84f)*r*f;
                    ui.Dot(spark.x,spark.y,2.5f*(1-f),Alpha(Gold,intensity));
                }
            }
        }

        void DrawBoost(){
            var view=campaign.Owner.View;
            float scale=view.pixelHeight/(2*view.orthographicSize*ui.Unit);
            // At rest the particle cloud is flat under the animated face.
            // Frame the living skin in its own support frame (also on walls
            // and during recall). Flight blends back to the particle centre.
            float solid=1-pet.Liquid;
            var centre=cloud.Mid;
            if(solid>0 && (powerOn || shields>0)){
                var face=pet.FaceOrigin;
                face.y+=.14f-.5f*Max(0,face.y-1.4f);
                centre=Vector3.Lerp(centre,pet.Root.TransformPoint(face),solid);
            }
            float r=Clamp(scale*(.054f+.011f*solid),20,43+5*solid);
            var petAt=ui.Local(view.WorldToScreenPoint(centre));
            if(wakeCount>1)DrawPowerWake(petAt,r);
            if(circuit){
                if(laserMask!=0)
                    for(int i=0;i<circuit.Points.Length;i++)if(LaserPad(i))DrawLaserPad(i,scale);
                if(checkpointOn && (uint)checkpointPad<circuit.Points.Length)CheckpointBeacon(scale);
            }
            for(int i=0;i<pickupCount;i++){
                if(Taken(i) || (circuit && !FreePickups && pickups[i].Gate>circuit.Pressed))continue;
                DrawPickup(CurrentPickup(i),Clamp(scale*.027f,14,18));
            }
            if((powerOn || shields>0) && VisibleInLane(petAt)){
                if(shields>0)ShieldShell(petAt,r);
                if(powerOn)PowerAura(petAt,r);
            }
            ShatterShield(r);
            BoostFeedback(petAt,r);
            LandingGuide();
        }
    }
}
