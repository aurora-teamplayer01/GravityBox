#if UNITY_STANDALONE
using GravityBox.Venom;
using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // QA-only replay through the same safe-area touch path as a player. Shot
    // pairs (launch angle, power) describe one solution for each new layout
    // using the original Slime controls. Never advance the
    // simulation, reposition a particle, change progress or force an outcome.
    internal static class SlimePilot
    {
        static readonly Vector2[][] Shots = {
            new Vector2[] { new(45,0.33f), new(78,0.93f) }, // S1
            new Vector2[] { new(-27,.5f), new(0,.7f), new(60,.8f), new(-10,.5f) },         // S5
            new Vector2[] { new(37,0.94f), new(107,0.95f), new(-90,0.3f), new(180,0.2f), new(40,0.85f), new(180,0.74f) }, // S6
            new Vector2[] { new(138,0.8f), new(0,0.35f), new(67,0.64f), new(0,0.15f), new(144,0.04f), new(0,0.32f), new(180,0.84f) }, // S13
            new Vector2[] { new(145,0.15f), new(56,0.9f), new(130,0.9f), new(50,0.9f), new(130,0.8f), new(50,0.9f), new(115,0.95f), new(-167,0.5f) }, // S4
            new Vector2[] { new(123,0.66f), new(72,0.81f), new(-44,0.39f), new(153,0.1f), new(63,0.66f), new(15,0.35f), new(90,1f), new(145,0.15f), new(55,0.72f) }, // S11
            new Vector2[] { new(135,0.38f), new(110,0.68f), new(205,0.05f), new(70,0.72f), new(121,0.58f), new(20,1f), new(-15,0.07f), new(45,0.5f), new(-35,0.9f), new(180,0.15f) }, // S18
            new Vector2[] { new(75,.9f), new(105,.8f), new(-20,.1f), new(175,.18f), new(1,.03f), new(110,.8f), new(75,.8f), new(105,.8f), new(75,.8f), new(105,.8f), new(100,.4f) }, // S16
            new Vector2[] { new(145,1f), new(1,.98f), new(10,.96f), new(52,.9f), new(91,.83f), new(140,.2f), new(185,.2f), new(120,.9f), new(175,.5f), new(140,.9f), new(90,.9f), new(96,.64f) }, // S17
            new Vector2[] { new(110,.8f), new(72,.88f), new(140,.96f), new(68,.94f), new(145,.61f), new(-75,.13f), new(5,.6f), new(10,.2f), new(70,.9f), new(20,.3f), new(5,.6f), new(100,.9f), new(50,.9f), new(75,.9f) }, // S20
        };
        static Vector2 TankShot(VenomCampaign game,GlassCircuit c){
            Vector2 pos=game.Root.InverseTransformPoint(game.Slime.Centre());
            int k=c.Pressed;
            var n=c.ExitUnlocked?Vector2.zero:c.Normals[k];
            var goal=c.ExitUnlocked?c.Door:c.Points[k]+n*.029f;
            Vector2 d=goal-pos;
            // Find a one-finger throw for the visible ledge. Integrate
            // through the moving water line, respecting currents, buoyancy
            // and drag. Solver is desktop QA only, never a gameplay assist.
            bool wall=c.ExitUnlocked || n.x!=0;
            var v=Vector2.zero;
            float best=float.PositiveInfinity;
            const float dt=1f/120;
            for(int ticks=9;ticks<120;ticks+=3){
                float t=ticks*dt;
                var launch=d/t+Vector2.up*(4.905f*t);
                var end=launch;
                for(int it=0;it<8;it++){
                    var pt=pos;
                    end=launch;
                    for(int a=0;a<ticks;a++){
                        var force=Vector2.down*9.81f;
                        if(c.Tank.Flooded)force+=c.Tank.WaterAcceleration(pt,end);
                        end+=force*dt;
                        pt+=end*dt;
                    }
                    launch=Vector2.ClampMagnitude(launch+(goal-pt)/t,5);
                }
                float speed=launch.magnitude;
                bool submerged=c.Tank.Flooded && pos.y<.13f && goal.y<.13f;
                float merit=wall?Abs(speed-2.78f)+t:Abs(end.y+(submerged?.68f:1.44f))+.24f*t;
                if(!wall && d.y<-.03f)merit+=9*Max(0,(submerged?.65f:1.28f)-launch.y);
                if(!wall && end.y>-.32f)merit+=10;
                merit+=100*Max(0,1.04f-speed,speed-3.29f);
                if(merit<best){best=merit;v=launch;}
            }
            float angle=Atan2(v.y,v.x)*Rad2Deg;
            var shot=new Vector2(angle,InverseLerp(1,3.4f,v.magnitude));
            Debug.Log($"TANK_QA n={launches} pad={k} at={pos:F3} goal={goal:F3} air={c.Tank.Breath:F2} shot={shot:F3}");
            return shot;
        }
        static int instance, previousLesson=-1, launches, slitRetries;
        static bool dragging;
        static float lastClock, released, still, pressed;
        static Vector3 start, finish;
        static Vector2 cursor;

        public static PetTouch Next(VenomCampaign game, PetUI ui, int lesson, float dt, GlassCircuit circuit)
        {
            if(!game || lesson<0 || lesson>=PetLifeModel.CampaignLength || game.Owner==null ||
               !game.Slime || game.Owner.Completed || game.Owner.Lost || !game.Owner.CanControl)
                return default;

            var slime=game.Slime;
            var now=game.Matter.SimulationTime;
            int id=game.GetInstanceID();
            if(id!=instance || lesson!=previousLesson || now<lastClock || slime.Launches<launches)
            {
                instance=id;
                previousLesson=lesson;
                slitRetries=0;
                dragging=false;
                still=0;
                released=now;
            }
            lastClock=now;
            launches=slime.Launches;
            var view=game.Owner.View;
            if(dragging)
            {
                // Project the world endpoint through the current follow camera.
                // Preserve all sixteen physics ticks of the original drag.
                float fraction=Clamp01((now-pressed)*7.5f);
                var point=ui.Local(view.WorldToScreenPoint(Vector3.Lerp(start,finish,fraction)));
                var delta=point-cursor;
                cursor=point;
                if(fraction>=.9999f)
                {
                    dragging=false;
                    released=now;
                }
                return new PetTouch{X=point.x,Y=point.y,DX=delta.x,DY=delta.y,Held=dragging,Up=!dragging};
            }

            float wait=now-released;
            if(wait<(launches==0?.60f:.30f) || slime.Pulling || !slime.Anchored || game.Matter.EscapedCount!=0)
            {
                still=0;
                return default;
            }
            float speed=0;
            foreach(var body in game.Matter.Bodies) speed+=body.linearVelocity.magnitude;
            still=speed<.03f*game.Matter.Bodies.Length ? still+dt : 0;
            float settleLimit=lesson>=10 ? .89f : lesson>=7 ? 1.55f : lesson==2 ? 1.8f : lesson==1 && launches>=4 ? 1.65f : 4.6f;
            if(still<(launches==0?.25f:.50f) && wait<settleLimit) return default;
            Vector2 shot;
            if(lesson>=10){
                if(circuit.Tank.Moving)return default;
                shot=TankShot(game,circuit);
            }
            else if(lesson==1 && launches>=3)
            {
                if(launches>=10) return default;
                // The third slit (x .60–.64) is on top of a 12 cm step.
                // A squeeze can bounce or stop halfway. Aim *under* the
                // lintel until all of COghe has cleared it, then target the
                // higher outlet. Never assume a fixed shot has succeeded.
                Vector3 p=game.Root.InverseTransformPoint(slime.Centre());
                if(p.y<-.21f) shot=Shots[1][p.x<.15f ? 1 : 2];
                else if(p.x<.69f)
                {
                    if(launches==3) shot=Shots[1][3];
                    else if((launches&1)==0) shot=new Vector2(-14,.74f);
                    else shot=new Vector2(-9,.88f);
                }
                else
                {
                    Vector3 hole=game.Root.InverseTransformPoint(game.Owner.Outlet.position);
                    float dx=Max(.018f,hole.x-p.x), flight=dx/COgheSlimeControl.SpeedFor(.78f);
                    float angle=Atan2(hole.y-p.y+4.9f*flight*flight,dx)*Rad2Deg;
                    shot=new Vector2(Clamp(angle,-60f,75f),.78f);
                }
            }
            else if(lesson==7 && launches>=3 && launches<22)
            {
                // The spring can send the pet straight down or back to the
                // low right ledge. Read the actual landing before aiming.
                var p=game.Root.InverseTransformPoint(slime.Centre());
                if(circuit.Pressed==2 && p.y>-.2f)shot=Shots[7][3];
                else if(circuit.Pressed==2)shot=new Vector2(180,.9f);
                else if(circuit.Pressed==3)
                    shot=new Vector2(0,Clamp((.047f-p.x-.233f)/.576f,.02f,.43f));
                else if(p.y<-.20f && (p.x<-.028f || p.x>.087f))
                    shot=p.x>-.14f?new Vector2(180,.92f):new Vector2(0,Clamp((.047f-p.x-.233f)/.576f,.02f,.43f));
                else if(p.y<-.20f)shot=Shots[7][5];
                else if(p.x>0 && p.y<.20f)shot=Shots[7][3];
                else shot=Shots[7][Clamp(6+RoundToInt(p.y/.30f),6,10)];
            }
            else if(lesson==8 && launches>=3 && launches-slitRetries<12)
            {
                // The tail may catch on the low sill. Slide clear before
                // aiming up the wall, just as a player does after a miss.
                var p=game.Root.InverseTransformPoint(slime.Centre());
                int step=launches-slitRetries;
                if(step==3 && p.x<.495f && slitRetries<4){
                    slitRetries++;
                    shot=new Vector2(3,Clamp((.605f-p.x-.233f)/.576f,.055f,.90f));
                }else shot=Shots[8][step];
            }
            else if(lesson==8 && launches-slitRetries>=12 && launches-slitRetries<16 && circuit.ExitUnlocked)
            {
                // One more short hop if the previous one caught the rim.
                var p=game.Root.InverseTransformPoint(slime.Centre());
                if(p.x>-.79f)return default;
                shot=p.y<1.20f?new Vector2(102,.57f):new Vector2(-103,.27f);
            }
            else if(lesson==9 && launches>=9 && launches<24)
            {
                // A different settling pose on the moving cargo changes
                // the runway length. Aim under the column from this pose.
                var p=game.Root.InverseTransformPoint(slime.Centre());
                if(p.x<-.36f)shot=new Vector2(20,p.y>-.755f?.48f:.30f);
                else if(p.x<.41f)shot=new Vector2(5,Clamp((.543f-p.x-.256f)/.604f,.02f,1));
                else if(p.y<-.42f)shot=Shots[9][11];
                else if(p.y<-.14f)shot=Shots[9][12];
                else if(p.x<.60f)shot=Shots[9][13];
                else if(p.y<.6f)shot=new Vector2(p.x>.81f?110:70,.56f);
                else shot=new Vector2(7,.35f);
            }
            else if(launches<Shots[lesson].Length) shot=Shots[lesson][launches];
            else if(lesson==3 && circuit && circuit.ExitUnlocked && launches<Shots[lesson].Length+3)
            {
                // Bank & Slide: even after the centre clears the 35 mm slit,
                // a trailing particle can catch on the lip and spring back.
                // Only retry on the lower floor after all five pads, with the
                // normal anchoring, settling and zero-escaped checks above.
                Vector3 p=game.Root.InverseTransformPoint(slime.Centre());
                if(p.y>-.255f || p.x<-.62f) return default;
                int retry=launches-Shots[lesson].Length;
                shot=retry==0 ? new Vector2(180,1f) :
                    retry==1 ? new Vector2(183,.92f) : new Vector2(180,.78f);
                Debug.Log($"PET_SLIME_RETRY S13 attempt={retry+1} x={p.x:F3} y={p.y:F3}");
            }
            else return default;
            cursor=new Vector2(195,422);
            if(!slime.ToLane(ui.Pixel(cursor.x,cursor.y),out start)) return default;
            float distance=Lerp(COgheSlimeControl.DeadZone+.0005f,COgheSlimeControl.MaxPull,shot.y);
            float a=shot.x*Deg2Rad;
            finish=start-game.Root.TransformDirection(new Vector3(Cos(a),Sin(a),0)*distance);
            pressed=now;
            still=0;
            dragging=true;
            Debug.Log($"PET_SLIME_QA lesson={lesson} shot={launches+1} angle={shot.x} power={shot.y} t={now:F2}");
            return new PetTouch{X=cursor.x,Y=cursor.y,Down=true,Held=true};
        }
    }
}
#endif
