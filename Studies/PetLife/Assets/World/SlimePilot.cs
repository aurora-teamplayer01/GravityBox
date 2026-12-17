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
            new Vector2[] { new(10,.4f), new(0,.7f), new(60,.8f), new(-10,.5f) },         // S5
            new Vector2[] { new(37,0.94f), new(107,0.95f), new(-90,0.3f), new(180,0.2f), new(40,0.85f), new(180,0.74f) }, // S6
            new Vector2[] { new(138,0.8f), new(0,0.35f), new(67,0.64f), new(0,0.15f), new(144,0.04f), new(0,0.32f), new(180,0.84f) }, // S13
            new Vector2[] { new(145,0.15f), new(56,0.9f), new(130,0.9f), new(50,0.9f), new(130,0.8f), new(50,0.9f), new(115,0.95f), new(-167,0.5f) }, // S4
            new Vector2[] { new(123,0.66f), new(72,0.81f), new(-44,0.39f), new(153,0.1f), new(63,0.66f), new(15,0.35f), new(90,1f), new(145,0.15f), new(55,0.72f) }, // S11
            new Vector2[] { new(135,0.38f), new(110,0.68f), new(205,0.05f), new(70,0.72f), new(121,0.58f), new(20,1f), new(-15,0.07f), new(45,0.5f), new(-35,0.9f), new(180,0.15f) }, // S18
        };
        static int instance, previousLesson=-1, launches;
        static bool dragging;
        static float lastClock, released, still, pressed;
        static Vector3 start, finish;
        static Vector2 cursor;

        public static PetTouch Next(VenomCampaign game, PetUI ui, int lesson, float dt, bool gateOpen)
        {
            if(!game || lesson<0 || lesson>=Shots.Length || game.Owner==null ||
               !game.Slime || game.Owner.Completed || game.Owner.Lost || !game.Owner.CanControl)
                return default;

            var slime=game.Slime;
            var now=game.Matter.SimulationTime;
            int id=game.GetInstanceID();
            if(id!=instance || lesson!=previousLesson || now<lastClock || slime.Launches<launches)
            {
                instance=id;
                previousLesson=lesson;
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
            float settleLimit=lesson==2 ? 1.8f : lesson==1 && launches>=4 ? 1.65f : 4.6f;
            if(still<(launches==0?.25f:.50f) && wait<settleLimit) return default;
            Vector2 shot;
            if(lesson==1 && launches>=3)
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
            else if(launches<Shots[lesson].Length) shot=Shots[lesson][launches];
            else if(lesson==3 && gateOpen && launches<Shots[lesson].Length+3)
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
