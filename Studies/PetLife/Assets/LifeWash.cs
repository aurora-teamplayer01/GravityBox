using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // A little coat of lather, in animated face coordinates. Its three
        // columns (two halves for the towel) still commit the original save bits.
        // The player can lift a finger, change direction or leave between steps.
        const int Spots=15;
        readonly Vector2[] skinSpot=new Vector2[Spots];
        readonly float[] coverage=new float[Spots], suds=new float[Spots], moisture=new float[Spots];
        static readonly string[] WashHint={"Rub the soap all over me","Move the shower from side to side","Pat me dry with the towel"};
        Vector2 lastWash,toolAt;
        float showerX,washAge,wetAmount,washContact,washStroke,dripSound;
        bool coatReady;
        void ResetWash(){
            if(page!=Page.Bath)return;
            StartSoak();
            coatReady=false;showerX=195;washAge=washContact=washStroke=wetAmount=dripSound=0;
            for(int i=0;i<Spots;i++){
                float done=(d.BathMask&(1<<Zone(d.Bath,i)))!=0?1:0;
                coverage[i]=done;
                suds[i]=d.Bath==0?done:d.Bath==1?1-done:0;
                moisture[i]=d.Bath==2?1-done:d.Bath==1?done:0;
            }
        }
        // Keep the middle dots of the drying pass on alternating sides.
        static int Zone(int step,int i)=>step!=2?i%3:i%3==1?(i/3)%2:i%3/2;
        float Foam(){
            if(page!=Page.Bath)return 0;
            float total=0;
            for(int i=0;i<Spots;i++)total+=suds[i];
            return total/Spots;
        }
        void Bath(){
            room=2;if(Top("Wash station"))return;NeedBar(1);
            factor=Lerp(1.64f,1.21f,InverseLerp(0,8,d.Stage));
            washAge+=dt;
            if(Warming){WarmBath();return;}
            if(!bathDone)WashInput();
            if(bathDone){
                Caption("All clean!",186,Mint);
                WashTray(3);
                if(FirstSteps && NextStep()!=Page.Bath){
                    var target=NextStep();
                    if(Button(NextLabel(target),66,735,258,54,Mint))FollowStep(target);
                }else if(Button("Back home",66,735,258,54,Mint))Go(Page.Home);
                return;
            }
            Caption(WashHint[d.Bath],186,Mint);
            WashTray(d.Bath);
            if(d.Guided)Caption(d.Bath==1?"Hold to spray":"Drag the glowing tool onto me",764,White);
            else if(Button("Back home",66,735,258,54,d.Need[1]>95?Mint:default))Go(Page.Home);
        }
        void WashInput(){
            int step=d.Bath;
            if(p.Down && (p.In(25+115*step,575,110,128) || p.In(43,217,304,342))){
                drag=step;
                lastWash=new Vector2(p.X,p.Y);
                Sound("creature_grab",.23f);
            }
            float pressure=0;
            if(drag==step && (p.Held||p.Up)){
                var point=new Vector2(p.X,p.Y);
                var delta=point-lastWash;
                toolAt=new Vector2(Clamp(p.X,32,356),Clamp(p.Y,219,688));
                if(step==1)showerX=Clamp(p.X,68,322);
                if(coatReady)pressure=ApplyWash(step,point,delta);
                washStroke=Lerp(washStroke,Clamp(delta.x/Max(1,dt*440),-1,1),1-Exp(-16*dt));
                lastWash=point;
            }
            washContact=MoveTowards(washContact,pressure,dt*7);
        }
        float ApplyWash(int step,Vector2 point,Vector2 delta){
            // Integrate distance in short segments. A tap, stationary bar or
            // sweep in empty space has no effect. A held nozzle runs on time.
            bool shower=step==1;
            float length=delta.magnitude;
            int samples=shower?1:Clamp(CeilToInt(length/9),1,48);
            float work=shower?dt*2.05f:Min(length,dt*880)/(samples*(step==0?65f:54f));
            float near=0;
            bool changed=false;
            for(int k=0;k<samples;k++){
                Vector2 cursor=lastWash+delta*((k+.5f)/samples);
                for(int i=0;i<Spots;i++){
                    float distance=shower?Abs(showerX-skinSpot[i].x):Vector2.Distance(cursor,skinSpot[i]);
                    float weight=1-SmoothStep(0,1,InverseLerp(shower?20:30,shower?53:70,distance));
                    near=Max(near,weight);
                    if(weight<=0 || work<=0 || coverage[i]>=1)continue;
                    changed=true;coverage[i]=Min(1,coverage[i]+work*weight);
                }
            }
            if(!changed)return near;
            if(time>=dripSound){
                Sound(step==0?"wash_soap":shower?"wash_rinse":"wash_dry",shower?.26f:.22f);
                dripSound=time+.58f;
            }
            for(int z=0;z<(step==2?2:3);z++){
                if((d.BathMask&(1<<z))!=0)continue;
                float total=0,lowest=1;int count=0;
                for(int i=0;i<Spots;i++)if(Zone(step,i)==z){
                    total+=coverage[i];lowest=Min(lowest,coverage[i]);count++;
                }
                // Generous end tolerance keeps a last tiny bead from blocking a child.
                if(total<count*.72f || lowest<.14f || !m.Wash(step,z,Abs(delta.y)>Abs(delta.x)))continue;
                for(int i=0;i<Spots;i++)if(Zone(step,i)==z)coverage[i]=1;
                if(d.Bath==step){Sound("balloon_pop",.23f);continue;}
                System.Array.Clear(coverage,0,Spots);
                drag=-1;washAge=0;bathDone=step==2;
                Say(step==0?"Now rinse!":step==1?"Time to dry!":"Sparkling clean!",step==2?"creature_happy":step==1?"creature_ack_2":"creature_curious_1");
                React(step==0?Act.Soap:step==1?Act.Rinse:Act.Dry);
                break;
            }
            return near;
        }

        void WashTray(int step){
            float total=0;
            for(int i=0;i<Spots;i++)total+=coverage[i];
            for(int i=0;i<3;i++){
                float x=80+115*i;
                bool current=i==step;
                if(current)ui.Glow(x,637,87,Alpha(Mint,.23f));
                ui.Plate(x-52,586,104,107,21,current?Mint:Rim,current?C(0x164958):Panel);
                if(i<step)ui.Icon("check",x,622,33,Mint);
                else{
                    int mark=ui.VertexMark;
                    WashTool(i,x,622);
                    ui.ShrinkAfter(mark,x,622,current&&drag<0?1:.77f);
                    if(!current)ui.Box(x-39,594,78,55,14,Alpha(Panel,.44f));
                }
                ui.Text(WashNames[i],x,661,16,current?Mint:i<step?White:Dim,true);
                if(current)Meter(x-33,678,66,total/Spots,Mint,5);
            }
        }

        // Sample AFTER the pose and the chamber camera have been committed.
        // Do not pin bubbles to screen coordinates or sample the collider.
        void DrawWash(){
            if(!visible||!coatReady&&pet.FaceScale.x<=0)return;
            if(Warming){pet.Polish(.42f*WarmWater,0,0);Steam();return;}
            float wet=0,minY=516;
            for(int i=0;i<Spots;i++){
                int row=i/3,col=i%3-1;
                float x=col*(row==0?.41f:row==1?.59f:row==2?.64f:.56f);
                float y=.70f-row*.330f-(row==0?.096f*Abs(col):0);
                if(i==4){x=-.14f;y=.515f;}
                if(i==7){x=.07f;y=-.085f;}
                x+=.044f*Sin(2.9f*i);y+=.064f*Sin(1.58f*i);
                var onHead=pet.FaceOrigin+pet.FaceRotation*Vector3.Scale(pet.FaceScale,new Vector3(x,y,row==0?-.35f:-.49f));
                if(row>=3)onHead=Vector3.Lerp(onHead,new Vector3((row==3?.68f:.51f)*col+.05f*Sin(i*17),row==3?.465f:.19f+.078f*Cos(i*2.4f),-.49f),row==3?.62f:1);
                Vector2 at=ui.Local(world.View.WorldToScreenPoint(pet.Root.TransformPoint(OrbitSurface(onHead))));
                skinSpot[i]=at;
                minY=Min(at.y,minY);
                float soap=bathDone?0:d.Bath==0?coverage[i]:d.Bath==1?1-coverage[i]:0;
                float water=bathDone?0:d.Bath==2?1-coverage[i]:d.Bath==1?coverage[i]:0;
                suds[i]=MoveTowards(suds[i],soap,dt*4.8f);
                moisture[i]=MoveTowards(moisture[i],water,dt*5.8f);
                wet+=moisture[i];
            }
            coatReady=true;wetAmount=wet/Spots;
            float shine=bathDone&&!d.Reduced?Wave(washAge,.06f,.65f,2.05f):0;
            pet.Polish(bathDone?.59f:wetAmount*.69f,Lerp(-1.4f,1.6f,Clamp01((washAge-.25f)/1.18f)),shine);
            if(bathDone){AfterWash();return;}
            int step=d.Bath;
            float headY=Clamp(minY-84,239,300);
            if(step==1)Shower(showerX,headY,drag==1&&p.Held);
            // Join the crown and belly into two tufts, leaving the eyes
            // and mouth readable. The bridges disappear with their neighbours.
            for(int i=0;i<Spots;i++){
                if(i%3==2 || (i>=3&&i<12))continue;
                float a=Min(suds[i],suds[i+1]);
                if(a<.05f)continue;
                Vector2 mid=(skinSpot[i]+skinSpot[i+1])*.5f;
                Lather(mid.x,mid.y+5*Sin(i*3.5f),i+23,a,step==1);
            }
            int next=0;
            for(int i=0;i<Spots;i++){
                if(coverage[i]<coverage[next])next=i;
                Vector2 at=skinSpot[i];
                if(moisture[i]>.015f)Beads(at.x,at.y,i,moisture[i]);
                if(suds[i]>.015f)Lather(at.x,at.y,i,suds[i],step==1);
            }
            if(drag==step&&step!=1)WashTool(step,toolAt.x,toolAt.y);
            else if(drag<0&&washAge>.65f&&(!p.Held)&&(d.Guided||washAge>4f)){
                Vector2 aim=skinSpot[next];
                if(step==1)CareSwipe(showerX,headY,aim.x,headY);
                else CareSwipe(80+115*step,615,aim.x,aim.y);
            }
        }
    }
}
