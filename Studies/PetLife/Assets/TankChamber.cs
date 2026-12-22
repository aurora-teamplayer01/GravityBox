using System;
using GravityBox.Venom;
using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Fixed-step companion of GlassCircuit. No input of its own. Each pose
    // depends on completed contacts, not on frame rate or time in the room.
    public sealed class TankChamber:MonoBehaviour
    {
        [Serializable] public struct Mark {public string Hint;public int Car;public bool Amber,Air;}
        [Serializable] public struct Car {public Rigidbody Body;public Vector2 Start;public float Width,Depth;}
        [Serializable] public struct Cue {
            public int Index,After;
            public Vector2 Delta;
            public float Duration;
            public int Swing; // -1 clockwise, +1 counterclockwise, 0 linear
            public Vector2 Offset(float progress){
                if(Swing==0)return Delta*progress;
                float a=PI*progress;
                return (Delta*(1-Cos(a))+new Vector2(Delta.y,-Delta.x)*(Swing*Sin(a)))*.5f;
            }
        }
        [Serializable] public struct Flow {public Vector2 Centre,Half,Acceleration;public int After;}
        public Flow[] Flows;
        public Car[] Cars;
        public Cue[] Cues;
        public Mark[] Marks;
        public int Number;
        public float Water=-1;
        public bool Flooded=>Number>=16;
        public float Surface{get;private set;}
        public int GripIndex{get;private set;}=-1;
        public int Rescues{get;private set;}
        public int Slips{get;private set;}
        public float Grip=>Clamp01(1-gripTime/gripLimit);
        public bool Exhausted {get;private set;}
        public float Breath=>Clamp01(1-diveTime/airLimit);
        public float Deepest{get;private set;}
        public bool Moving{get;private set;}
        public bool Roof=>Number==20;
        public Vector2[] Centres{get;private set;}
        Vector2[] rest,initial;
        Vector3[] offsets;
        Vector2 start;
        int station=-1;
        public byte AirStop=>(byte)(station+1);
        public bool Restore(VenomCampaign game,GlassCircuit c,int completed){
            if(completed<=0 || completed>Marks.Length || !Marks[completed-1].Air)return false;
            station=completed-1;
            for(int i=0;i<Cars.Length;i++){
                var location=Cars[i].Start;
                foreach(var cue in Cues)if(cue.Index==i && cue.After<=completed)location+=cue.Delta;
                rest[i]=Centres[i]=location;
                Cars[i].Body.position=Cars[i].Body.transform.position=game.Root.TransformPoint(location);
            }
            PositionMarks(c);
            if(Roof)Surface=FloodLevel(completed);
            Recover(game,c);
            return true;
        }
        float noticeTime;
        public string Notice=>noticeTime>0?notice:null;
        string notice;
        float elapsed,stranded,gripTime,diveTime,gripLimit=2.8f,airLimit=5;
        public void Tune(long strength,long endurance){
            gripLimit=Lerp(2.8f,4.2f,Clamp01((strength-2)/24f));
            airLimit=Lerp(5,7,Clamp01((endurance-2)/24f));
        }
        public Vector2 Landing(GlassCircuit c,int i){
            Vector2 at=initial==null?c.Points[i]:initial[i];
            foreach(var cue in Cues)if(cue.Index==Marks[i].Car&&cue.After<=i)at+=cue.Delta;
            return at;
        }

        public void ResetRoom(VenomCampaign game,GlassCircuit c){
            initial??=(Vector2[])c.Points.Clone();
            Array.Copy(initial,c.Points,initial.Length);
            Centres??=new Vector2[Cars.Length];rest??=new Vector2[Cars.Length];
            for(int i=0;i<Cars.Length;i++){
                Centres[i]=rest[i]=Cars[i].Start;
                var body=Cars[i].Body;
                body.position=body.transform.position=game.Root.TransformPoint(Centres[i]);
            }
            var bodies=game.Matter.Bodies;
            offsets??=new Vector3[bodies.Length];
            Vector3 mean=Vector3.zero;
            foreach(var body in bodies)mean+=body.position;
            mean/=bodies.Length;
            for(int i=0;i<bodies.Length;i++)offsets[i]=bodies[i].position-mean;
            start=game.Root.InverseTransformPoint(mean);
            Exhausted=false;Surface=Water;GripIndex=station=-1;Moving=false;Rescues=Slips=0;
            noticeTime=stranded=gripTime=diveTime=elapsed=Deepest=0;
            chamber=game.Root;
            current=c;
            if(Flooded)game.Slime.PetWater=PreviewWater;
        }

        public void Trip(GlassCircuit c){
            int i=c.Pressed-1;
            if(Marks[i].Air){station=i;diveTime=0;}
            elapsed=stranded=0;
            Array.Copy(Centres,rest,rest.Length);
            foreach(var cue in Cues)if(cue.After==c.Pressed)Moving=true;

        }

        public string Hint(GlassCircuit c){
            if(!Moving)return c.Pressed<Marks.Length?Marks[c.Pressed].Hint:"Reach the exit";
            if(Roof && c.Pressed==Marks.Length-2)return "Clearing the raft path";
            foreach(var cue in Cues)
                if(cue.After==c.Pressed && cue.Swing!=0)return "Swing over the divider";
            return "Ride the moving platform";
        }

        void Ride(VenomCampaign g,GlassCircuit c,float dt){
            elapsed+=dt;
            bool underway=false;
            foreach(var cue in Cues){
                if(cue.After!=c.Pressed)continue;
                int k=cue.Index;
                // In the roof chamber the last raft rests on a stop
                // until the tide reaches its underside. Holding the first
                // fill below the stop keeps the raft reachable if we wait.
                bool tide=Roof && cue.After==Marks.Length-1 && cue.Delta.y>0;
                float phase=tide?(Surface-rest[k].y)/cue.Delta.y:elapsed/cue.Duration;
                Centres[k]=rest[k]+cue.Offset(tide?Clamp01(phase):SmoothStep(0,1,phase));
                Cars[k].Body.MovePosition(g.Root.TransformPoint(Centres[k]));
                underway|=phase<1;
            }
            PositionMarks(c);
            Moving=underway;
            if(!Moving && c.ExitUnlocked)c.Leaf.enabled=false;
        }
        void PositionMarks(GlassCircuit c){
            for(int i=0;i<Marks.Length;i++){
                int k=Marks[i].Car;
                if(k>=0)c.Points[i]=initial[i]+Centres[k]-Cars[k].Start;
            }
        }

        void GripClock(VenomCampaign game,GlassCircuit c,Vector2 pos,float dt){
            int found=-1;
            for(int i=0;i<Marks.Length;i++){
                if(!Marks[i].Amber)continue;
                var delta=pos-c.Points[i];
                if(Abs(delta.x)<.065f && Abs(delta.y)<c.Widths[i]*.5f+.022f && game.Slime.Anchored){found=i;break;}
            }
            if(found!=GripIndex){GripIndex=found;gripTime=0;}
            if(found<0)return;
            gripTime+=dt;
            if(gripTime<gripLimit)return;
            game.Slime.CancelPull("strip released");
            game.Motion.Detach(game.Slime.Anchor,.24f);
            Vector3 push=game.Root.TransformDirection(c.Normals[found]*.62f+Vector2.down*.32f);
            foreach(var body in game.Matter.Bodies)body.linearVelocity=push;
            Slips++;gripTime=0;GripIndex=-1;
            notice="Grip faded   ·   Jump before the last stripe";noticeTime=1.65f;
        }

        public bool Pocket(GlassCircuit c,int i,Vector2 p){
            if(!Marks[i].Air)return false;
            var d=p-c.Points[i];
            return d.y>=-.009f&&d.y<.148f&&Abs(d.x)<c.Widths[i]*.5f+.024f;
        }

        // In the water, submerged particles displace roughly 64% of
        // their weight and lose momentum to flow-relative drag. A soft
        // transition through the meniscus avoids a velocity discontinuity.
        Transform chamber;
        GlassCircuit current;
        public Vector2 WaterAcceleration(Vector2 point,Vector2 velocity){
            float wet=Clamp01((Surface+.018f-point.y)/.036f);
            if(wet<=0)return Vector2.zero;
            Vector2 force=Vector2.up*6.30f-velocity*(2.1f+.31f*velocity.magnitude);
            foreach(var flow in Flows){
                if(current.Pressed<flow.After)continue;
                Vector2 q=point-flow.Centre;
                float edge=Min(flow.Half.x-Abs(q.x),flow.Half.y-Abs(q.y));
                force+=flow.Acceleration*Clamp01(edge/.036f);
            }
            return force*wet;
        }

        Vector3 PreviewWater(Vector3 p,Vector3 v){
            return chamber.TransformDirection(WaterAcceleration(chamber.InverseTransformPoint(p),chamber.InverseTransformDirection(v)));
        }
        float FloodLevel(int count)=>count>=Marks.Length-1?1.95f:
            count>=Marks.Length-2?1.26f:count>=1?.202f:Water;
        public void Step(VenomCampaign game,GlassCircuit c,float dt){
            if(Exhausted)return;
            noticeTime-=dt;
            if(Moving)Ride(game,c,dt);
            if(game.Matter.EscapedCount>0)return;
            Vector2 p=game.Root.InverseTransformPoint(game.Slime.Centre());
            GripClock(game,c,p,dt);
            // A long drop below the shaft can leave no ledge in reach.
            // Allow normal recovery jumps first. Only return to a previous
            // horizontal stop after settling below an entire jump height.
            var target=c.Pressed<Marks.Length?c.Points[c.Pressed]:c.Door;
            if(c.Pressed>0 && !Moving && target.y-p.y>.64f && !game.Slime.Pulling && game.Slime.Anchored){
                stranded+=dt;
                if(stranded>=1.2f){
                    for(int i=c.Pressed-1;i>=0;i--){
                        if(c.Normals[i].y<.9f || c.Points[i].y-p.y<.24f)continue;
                        Recover(game,c,i);Rescues++;
                        notice="Back on the last ledge";noticeTime=1.4f;
                        return;
                    }
                }
            }else stranded=0;
            if(!Flooded)return;
            if(Roof)Surface=MoveTowards(Surface,FloodLevel(c.Pressed),.56f*dt);
            // Gripped contacts already carry the pet's weight. Applying
            // buoyancy on top of the solver's gravity cancellation would
            // detach a resting body, canceling a valid pull under water.
            if(game.Slime.Flying || !game.Slime.Anchored)foreach(var body in game.Matter.Bodies){
                if(chamber.InverseTransformPoint(body.position).y>=Surface+.018f)continue;
                body.AddForce(PreviewWater(body.position,body.linearVelocity),ForceMode.Acceleration);
            }
            bool dry=p.y>Surface || (p-start).sqrMagnitude<.085f*.085f;
            for(int i=0;!dry&&i<Marks.Length;i++)dry=Pocket(c,i,p);
            diveTime=dry?0:diveTime+dt;
            Deepest=Max(Deepest,diveTime);
            if(diveTime<airLimit)return;
            Exhausted=true;
            game.Slime.CancelPull("out of air");
        }
        void Recover(VenomCampaign game,GlassCircuit c,int from=-1){
            stranded=0;
            if(from<0)from=station;
            // Recover the whole original soft body at a known clear point.
            // No scene reload, reset of switches, extra ticket or reward.
            game.Slime.CancelPull("back to air");
            game.Motion.Reset();
            var safe=from<0?start:c.Points[from]+Vector2.up*.054f;
            Vector3 anchor=game.Root.TransformPoint(safe);
            for(int i=0;i<offsets.Length;i++){
                var body=game.Matter.Bodies[i];
                body.position=anchor+offsets[i];body.linearVelocity=body.angularVelocity=Vector3.zero;
            }
            diveTime=0;
        }
    }
}
