using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetExercise
    {
        static string StrideName(Stride step){
            switch(step){
                case Stride.Left:return "Left";
                case Stride.Right:return "Right";
                case Stride.Jump:return "Jump";
                case Stride.Duck:return "Duck";
                default:return "Step";
            }
        }

        static void StepMark(PetUI g,Stride step,float x,float y,Color color){
            if(step==Stride.Step){g.Icon("star",x,y,21,color);return;}
            var dir=step==Stride.Left?Vector2.left:step==Stride.Right?Vector2.right:
                step==Stride.Jump?Vector2.down:Vector2.up;
            EffortArrow(g,new Vector2(x,y),dir,9,color);
        }

        void PaintTrack(PetUI g,out string text,out string tip){
            text=OnBeat?"Tap now!":Foot==Stride.Jump?"Jump the next hurdle":Foot==Stride.Duck?"Duck under the bar":
                Foot==Stride.Left?"Left foot next":Foot==Stride.Right?"Right foot next":"Tap as the star enters the gate";
            tip=streak>0?"Hit the gold center to keep the streak":"Tap the lit key when the star is in mint";
            // Scrolling belt, shallow uphill in the back half of late courses.
            float a=TrackY(32),b=TrackY(356);
            g.Line(32,a+13,356,b+13,28,Silver);
            g.Line(32,a+13,356,b+13,24,Ocean);
            g.Line(32,a+3,356,b+3,3,Ice);
            for(int j=0;j<10;j++){
                float x=42+32*j+32-belt;
                if(x>348)continue;
                g.Line(x,TrackY(x)+9,x-5,TrackY(x)+21,3,Rim);
            }
            Bearing(g,32,a+13,15,Ice);
            Bearing(g,356,b+13,15,Ice);
            var foot=Foot;
            float gateX=GateX;
            float floor=TrackY(gateX);
            if(foot==Stride.Jump){
                g.Plate(gateX-12,floor-54,24,54,6,Soft,Ocean);
                for(int i=0;i<3;i++)g.Box(gateX-10,floor-15-i*16,20,7,2,Coral);
                StepMark(g,foot,gateX,floor-78,Gold);
            }else if(foot==Stride.Duck){
                float height=floor-85;
                g.Line(gateX,240,gateX,height,9,Rim);
                g.Line(gateX-2,240,gateX-2,height,2,Soft);
                g.Plate(gateX-20,height-39,40,39,9,White,Ocean);
                StepMark(g,foot,gateX,height-20,Gold);
                g.Box(gateX-23,height,46,9,3,Coral);
            }else{
                float y=floor-36;
                if(!Celebrate){
                    Halo(g,gateX,y,19,Gold);
                    Bearing(g,gateX,y,19,Gold);
                    StepMark(g,foot,gateX,y,Ink);
                }
            }
            // The moving star and lit region use the exact same equation as
            // the timing test. The label and key work without colour vision.
            Dial(g,14,495,362,72);
            ScaleTrack(g,40,532,352);
            Window(g,198,532,Speed*RunWindow,17,OnBeat);
            float perfect=Speed*RunWindow*.32f;
            g.Box(198-perfect,517,perfect*2,30,5,Fade(Gold,.74f));
            Star(g,BeatX,532,15,OnBeat?Mint:Gold);
            for(int i=0;i<3;i++){
                int x=170+i*25;
                g.Dot(x,214,11,Ink);
                if(streak>=3&&!Reduced)Halo(g,x,214,12,Gold);
                g.Icon("star",x,214,16,i<streak?Gold:Rim);
            }
            for(int lane=0;lane<Lanes;lane++){
                float x=StepX(lane),w=LaneWidth-8;
                bool selected=lane==StepLane;
                Color ink=selected?Ink:Soft;
                float y=Celebrate&&selected?593:589;
                g.Plate(x-w*.5f,y,w,73,17,selected?White:Rim,selected?OnBeat?Mint:Gold:Ocean);
                StepMark(g,KeyAt(lane),x,y+21,ink);
                g.Text(StrideName(KeyAt(lane)),x,y+49,15,ink,true);
            }
        }
    }
}
