using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // The toy table is projected orthographically. Its 390 pt width stands
    // for 1.625 m of play space. Positive y is down. Exact parabolas avoid a
    // different bounce at 30/60/120 Hz. The free ball has no homing force.
    internal struct OrbitVolley
    {
        internal const float Gravity=9.81f*240f, Radius=23, RestY=600;
        internal float Hit,End,Floor,Push,Leap,Rise,Land,Stride,Clock;
        internal Vector2 Position;
        internal bool Returned, Bounced;
        internal float ErrorX;
        Vector2 start,velocity;
        float reference,initial,previousGap,previousClock,pushSpeed;
        bool onBrow;
        internal const float Contact=.056f;
        static float TimeToFall(float h)=>Sqrt(Max(0,2*h/Gravity));
        static float Displacement(float speed,float elapsed)=>elapsed*(speed+.5f*Gravity*elapsed);

        internal void Throw(float x,float y,float direction,float height,Vector2 brow,bool reduced){
            this=default;
            Position=start=new Vector2(x,y);
            float scalp=Clamp(brow.y,282,422);
            Stride=reduced?0:direction*Lerp(29,54,height);
            Rise=reduced?0:Min(scalp-272,Lerp(31,65,height));
            float meet=scalp-Radius-Rise;
            float high=Max(218,meet-Lerp(32,66,height));
            float ascent=TimeToFall(y-high);
            Hit=ascent+TimeToFall(meet-high);
            // The approach under the ball puts the rising forehead under
            // its descent. Contact can be earlier than predicted on a nod.
            float lift=TimeToFall(Rise);
            Push=Hit-.84f*lift;
            Leap=Push+lift;
            Land=Leap+lift;
            End=1.89f;
            velocity=new Vector2((brow.x+Stride-x)/Hit,-Gravity*ascent);
            previousGap=-1000;
        }

        internal float Height(float t){
            float u=t-Leap;
            return Max(0,Rise-.5f*Gravity*u*u);
        }
        internal float Approach(float t){
            float step=SmoothStep(0,1,InverseLerp(.05f,Push,t));
            return Stride*step*(1-SmoothStep(0,1,InverseLerp(Land,End,t)));
        }
        internal float BallRadius(float t){
            float u=Returned?InverseLerp(Hit,Floor,t):InverseLerp(Hit,0,t);
            return Lerp(Radius,37,u);
        }
        Vector2 Sample(float t){
            float u=t-reference;
            return new Vector2(start.x+velocity.x*u,start.y+Displacement(velocity.y,u));
        }
        internal void Advance(float t,Vector2 brow){
            Clock=t;
            if(!Returned){
                // Sweep the distance to the live deforming crown. Solve
                // within this frame instead of burying the toy in its face.
                Vector2 at=Sample(t);
                float dx=at.x-brow.x;
                float gap=at.y+BallRadius(t)-brow.y-Min(13,dx*dx*.009f);
                float incoming=velocity.y+Gravity*t;
                if(incoming>0 && gap>=0){
                    float touch=Lerp(previousClock,t,InverseLerp(previousGap,gap,0));
                    float interval=Max(.001f,t-previousClock);
                    float speed=Max(0,(gap-previousGap)/interval-incoming);
                    Hit=Max(touch,-velocity.y/Gravity);
                    ErrorX=Abs(dx);
                    start=Sample(Hit);
                    // A brief compliant impact transfers momentum. The ball
                    // rides the rising skin through the compression phase.
                    reference=Hit+Contact;
                    Returned=true;
                    // Restitution plus a bounded push from the moving head.
                    // Aim back at the owner with a separate horizontal impulse.
                    pushSpeed=Max(245,.62f*(velocity.y+Gravity*Hit)+.84f*speed);
                    onBrow=true;
                }
                previousGap=gap;
            }
            if(onBrow){
                // Interpolate the release point too. A recoil near the end of
                // contact must not leave a gap between the ball and the skin.
                float margin=Clamp01((reference-previousClock)/Max(.001f,t-previousClock));
                start.y=Lerp(start.y,brow.y-Radius+3f,margin);
                onBrow=t<reference;
                float cap=Gravity*TimeToFall(Max(0,start.y-217));
                float launch=Min(cap,pushSpeed);
                float impactVelocity=Sqrt(launch*launch+2*Gravity*Max(0,RestY-start.y));
                float flight=(launch+impactVelocity)/Gravity;
                velocity=new Vector2((195-start.x)/flight,-launch);
                Floor=reference+flight;
                initial=-impactVelocity*.18f;
                End=Floor-2*initial/Gravity;
            }
            previousClock=t;
            if(onBrow){
                Position=start;
                return;
            }
            Bounced=Returned&&t>=Floor;
            Position=Bounced?new Vector2(195,RestY+Displacement(initial,Min(End,t)-Floor)):Sample(t);
        }
    }
}
