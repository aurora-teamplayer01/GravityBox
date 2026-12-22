using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetExercise
    {
        static void EffortArrow(PetUI g,Vector2 center,Vector2 direction,float size,Color color){
            Vector2 nose=center+direction*size,tail=center-direction*size;
            Vector2 wing=new Vector2(-direction.y,direction.x)*(.7f*size);
            g.Line(tail.x,tail.y,nose.x,nose.y,3,color);
            g.Line(center.x+wing.x,center.y+wing.y,nose.x,nose.y,3,color);
            g.Line(center.x-wing.x,center.y-wing.y,nose.x,nose.y,3,color);
        }

        void PaintCore(PetUI g,out string text,out string tip){
            text=Raising?"Lift the bar up":Pulley?"Pull the rope down":Sloped?
                Facing<0?"Push up to the left":"Push up to the right":Facing<0?"Push left":"Push right";
            if(pressed && Seated)text="Let go!";
            else if(pressed && TooFar)text="Ease back to the socket";
            else if(pressed && (distance<0||!InLine))text="Follow the arrow";
            tip=Brake?"Stop inside the mint ring, then release":"Swipe from the dot toward the diamond";
            var signal=Celebrate||Seated?Mint:TooFar||!InLine||distance<0?Coral:Gold;
            if(Raising)PaintBar(g,signal);
            else if(Pulley)PaintPulley(g,signal);
            else PaintWheel(g,signal);
            // A relative stroke works equally well on the model or the
            // thumb pad. Keep the socket and travel bounds tied to the rule.
            Dial(g,17,498,356,176);
            Vector2 origin=GuideOrigin,dir=Direction;
            Vector2 goal=origin+dir*StrokeLength;
            Vector2 tipAt=origin+dir*Clamp(Reach,0,StrokeLength+StrokeMargin+9);
            g.Line(origin.x,origin.y,goal.x,goal.y,13,Ink);
            g.Line(origin.x,origin.y,goal.x,goal.y,3,Rim);
            if(pressed)g.Line(origin.x,origin.y,tipAt.x,tipAt.y,4,signal);
            if(Brake){
                g.Arc(goal.x,goal.y,StrokeMargin,2,0,2*PI,Mint);
                Vector2 sideAxis=new Vector2(-dir.y,dir.x)*8;
                for(int i=-1;i<=1;i+=2){
                    Vector2 stop=goal+i*dir*StrokeMargin;
                    g.Line(stop.x+sideAxis.x,stop.y+sideAxis.y,stop.x-sideAxis.x,stop.y-sideAxis.y,3,Mint);
                }
            }
            Halo(g,goal.x,goal.y,19,Mint);
            Gem(g,goal.x,goal.y,11,Mint);
            g.Dot(origin.x,origin.y,17,Rim);g.Dot(origin.x,origin.y,14,Ink);
            EffortArrow(g,(origin+goal)*.5f,dir,9,White);
            if(!pressed && showHelp && !Reduced && block==0){
                float f=SmoothStep(0,1,Repeat(t*.69f,1.39f));
                var hand=origin+f*dir*StrokeLength;
                g.Dot(hand.x,hand.y,10,Fade(White,.41f));
            }
            if(!pressed)tipAt=origin;
            g.Dot(tipAt.x,tipAt.y,12,signal);
            g.Dot(tipAt.x-3,tipAt.y-4,4,White);
            if(pressed && !Reduced){
                Vector2 load=origin+dir*(Travel*StrokeLength);
                g.Arc(load.x,load.y,15,2,0,2*PI,Fade(White,.70f));
            }
        }

        void PaintWheel(PetUI g,Color signal){
            float x=CoreX,y=CoreY,dir=Facing;
            float start=195-dir*19,stop=start+dir*83;
            float rise=Sloped?62:0;
            if(Sloped){
                Rail(g,dir>0?22:start-4,451,158,Ice);
                float end=start+dir*122;
                g.Line(start,459,end,459-rise*122/83,17,Silver);
                g.Line(start,459,end,459-rise*122/83,12,Ocean);
                g.Line(start,454,end,454-rise*122/83,3,Ice);
            }else Rail(g,22,451,346,Ice);
            g.Line(stop,451-rise,stop,471-rise,4,Mint);
            Gem(g,stop,477-rise,6,Mint);
            Cable(g,X+dir*12,Y-8,x-dir*38,y+14,10,Mint);
            g.Plate(x-dir*39-7,y+1,14,25,6,Ink,signal);
            Halo(g,x,y,36,signal);
            g.Dot(x,y,39,Ink);
            g.Orb(x,y,37,White,Silver);
            g.Dot(x,y,31,Ocean);
            for(int i=0;i<6;i++){
                // Arc length divided by contact radius, including the rise.
                float a=i*PI/3+dir*Travel*(Sloped?103.6f:83)/39;
                g.Dot(x+26*Cos(a),y+26*Sin(a),2.4f,Silver);
            }
            g.Orb(x,y,21,Coral,Ink);
            EffortArrow(g,new Vector2(x,y),Direction,11,White);
        }

        void PaintBar(PetUI g,Color signal){
            float y=BeamY;
            for(int s=-1;s<=1;s+=2){
                float x=195+s*105;
                g.Box(x-5,235,10,214,5,Rim);
                g.Box(x-2,238,4,212,2,Silver);
                Gem(g,x,265,8,Mint);
                Hoist(g,195+s*57,y,s,signal);
            }
            Rail(g,53,466,284,Ice);
            g.Box(81,y-6,228,12,4,Silver);
            g.Box(85,y-5,220,3,1,White);
            for(int s=-1;s<=1;s+=2){
                float x=195+s*77;
                g.Plate(x-13,y-34,26,68,9,Soft,Ocean);
                g.Box(x-9,y-29,18,58,6,Coral);
                g.Box(x-7,y-26,5,52,2,Fade(White,.54f));
            }
            Bearing(g,195,y,17,signal);
            EffortArrow(g,new Vector2(195,y),Direction,9,Ink);
        }

        void PaintPulley(PetUI g,Color signal){
            Rail(g,48,444,113,Ice);
            Rail(g,116,221,190,Ice);
            Cable(g,151,RopeY,151,242,7,signal);
            Cable(g,151,242,266,242,7,signal);
            Cable(g,266,242,266,393-104*Travel,7,signal);
            Bearing(g,151,242,17,Gold);
            Bearing(g,266,242,17,Gold);
            float y=423-104*Travel;
            g.Plate(224,y-32,84,64,11,White,Ocean);
            g.Gradient(229,y-27,74,54,8,Coral,Rim);
            g.Dot(266,y,16,Ocean);
            EffortArrow(g,new Vector2(266,y),Vector2.down,9,signal);
            Cable(g,X+24,Y-6,151,RopeY,10,Mint);
            Bearing(g,151,RopeY,19,signal);
            EffortArrow(g,new Vector2(151,RopeY),Direction,10,Ink);
        }
    }
}
