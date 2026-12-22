using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    // One UI mesh, no extra renderers, colliders, rigid bodies or lights.
    public sealed partial class LifeGame
    {
        static readonly Color VenomGreen=C(0xbafa63),FinRed=C(0xff6c5b);
        bool VisibleInLane(Vector2 a){
            var rect=campaign.Owner.View.pixelRect;
            return a.x>ui.Local(rect.min).x-10 && a.x<ui.Local(rect.max).x+10 && a.y>103 && a.y<728;
        }
        void TickBug(Vector2 pt,float r,float age){
            float x=pt.x,y=pt.y;
            for(int s=-1;s<=1;s+=2){
                for(int i=-1;i<=1;i++){
                    float wave=d.Reduced?0:Sin(age*10+i*2+s*3);
                    ui.Line(x+s*r*.44f,y+i*r*.32f,x+s*r*(1.04f+.16f*wave),y+i*r*.61f+r*.12f*wave,r*.19f,Navy);
                    ui.Dot(x+s*r*(1.04f+.16f*wave),y+i*r*.61f+r*.12f*wave,r*.115f,VenomGreen);
                }
            }
            ui.Dot(x,y,r*.92f,Navy);
            ui.Orb(x,y-r*.07f,r*.8f,VenomGreen,C(0x458052));
            ui.Dot(x-r*.29f,y-r*.48f,r*.165f,C(0xebffc2));
            ui.Dot(x+r*.43f,y+r*.25f,.12f*r,C(0x184d48));
            for(int k=-1;k<=1;k+=2){
                float dx=x+k*.29f*r;
                ui.Dot(dx,y-.06f*r,.29f*r,White);
                ui.Dot(dx+k*.045f*r,y,.16f*r,Navy);
            }
            ui.Arc(x,y+r*.18f,r*.19f,r*.095f,0,PI,Navy);
        }
        void Pill(Vector2 at,float r,float age){
            float z=d.Reduced?0:Sin(3.5f*age);
            float x=at.x,y=at.y;
            ui.Glow(x,y,2.2f*r,Alpha(AquaUI,.39f+.08f*z));
            var dir=new Vector2(.68f,-.73f)*r*.57f;
            Vector2 a=at-dir,b=at+dir;
            ui.Line(a.x,a.y,b.x,b.y,r*1.28f,Navy);
            ui.Dot(a.x,a.y,.64f*r,Navy);ui.Dot(b.x,b.y,.64f*r,Navy);
            ui.Dot(a.x,a.y,.50f*r,AquaUI);ui.Dot(b.x,b.y,.50f*r,White);
            ui.Line(a.x,a.y,x,y,r,AquaUI);ui.Line(x,y,b.x,b.y,r,White);
            ui.Line(b.x-r*.29f,b.y,b.x+r*.29f,b.y,r*.16f,C(0x007f83));
            ui.Line(b.x,b.y-r*.29f,b.x,b.y+r*.29f,r*.16f,C(0x007f83));
            ui.Dot(a.x-.18f*r,a.y-.17f*r,r*.12f,White);
            ui.Icon("spark",x-r*.88f,y-r*.84f,8+3*z,White);
        }
        void StripeFish(Vector2 a,float r,float dir,float warning,float age){
            // Bright fins, a dark eye stripe and a pearl jaw distinguish
            // the little predators from triggers and collectible capsules.
            float wag=d.Reduced?0:.23f*Sin(age*(9+warning*6));
            Color fin=Color.Lerp(C(0xffac48),FinRed,warning);
            Vector2 V(float x,float y)=>a+new Vector2(dir*x,y)*r;
            ui.Tri(V(-.42f,0),V(-1.33f+wag,-.55f),V(-1.33f-wag,.55f),Navy);
            ui.Tri(V(-.46f,0),V(-1.2f+wag,-.37f),V(-1.2f-wag,.37f),fin);
            ui.Tri(V(-.52f,-.34f),V(-.21f,-.88f),V(.4f,-.29f),FinRed);
            float x=a.x,y=a.y;
            ui.Box(x-.85f*r,y-.62f*r,r*1.7f,1.24f*r,r*.57f,Navy);
            ui.Gradient(x-.74f*r,y-.51f*r,1.48f*r,r*1.02f,.48f*r,fin,White);
            for(int k=0;k<2;k++){
                float dx=dir*(-.43f+.34f*k);
                ui.Line(x+dx*r,y-.41f*r,x+(dx-.08f*dir)*r,y+.29f*r,.146f*r,C(0xad4055));
            }
            ui.Dot(x+dir*r*.31f,y-.13f*r,.275f*r,White);
            ui.Dot(x+dir*r*.385f,y-.1f*r,.176f*r,Navy);
            ui.Dot(x+dir*r*.43f,y-.15f*r,.055f*r,White);
            ui.Tri(V(.2f,.19f),V(.92f,.08f),V(.72f,.36f+.23f*warning),Navy);
            ui.Tri(V(.42f,.16f),V(.62f,.13f),V(.52f,.34f),White);
        }

        void DrawHitchhikers(){
            var face=ui.Local(world.View.WorldToScreenPoint(pet.Root.TransformPoint(pet.FaceOrigin)));
            for(int i=0;i<d.Parasites;i++){
                float x=face.x+(i==2?0:i==1?1:-1)*54*factor;
                float y=face.y+(i==2?44:27)*factor;
                TickBug(new Vector2(x,y),12*factor,time+i);
            }
        }
        void DrawReef(){
            if(reef==null)return;
            var petAt=ui.Local(campaign.Owner.View.WorldToScreenPoint(cloud.Mid));
            float now=reef.Clock;
            float scale=campaign.Owner.View.pixelHeight/(2*campaign.Owner.View.orthographicSize*ui.Unit);
            float r=Clamp(scale*.022f,10,16);
            if(!DiveLost){
                for(int i=0;i<reef.BugCount;i++){
                    if(((d.Run?.SpentBugs??0)&(1<<i))!=0)continue;
                    var at=ReefPoint(reef.Bugs[i].At(now));
                    if(VisibleInLane(at))TickBug(at,r,now+i);
                }
                for(int i=0;i<reef.PillCount;i++){
                    if((pillMask&(1<<i))!=0)continue;
                    var at=ReefPoint(reef.Pills[i]);
                    if(VisibleInLane(at))Pill(at,r,now);
                }
                if(!d.Reduced && cureAt>=0 && time-cureAt<.53f){
                    var at=ReefPoint(curePoint);
                    float progress=(time-cureAt)/.53f;
                    ui.Glow(at.x,at.y,42,Alpha(AquaUI,.67f*(1-progress)));
                    for(int k=0;k<7;k++){
                        float phase=k*2*PI/7;
                        var v=at+new Vector2(Cos(phase),Sin(phase))*(10+42*progress);
                        ui.Icon("spark",v.x,v.y,16*(1-progress),k%2==0?AquaUI:White);
                    }
                }
                if(d.Parasites>0){
                    float k=Clamp(scale*.036f,14,32);
                    for(int i=0;i<d.Parasites;i++){
                        float angle=i==0?.27f:i==1?2.87f:1.57f;
                        var pt=petAt+new Vector2(Cos(angle),Sin(angle))*k;
                        TickBug(pt,r*.73f,now+i);
                    }
                    float pop=d.Reduced?0:Sin(PI*Clamp01((time-bugAt)/.66f));
                    if(pop>0)ui.Box(10,80,136,32,16,Alpha(VenomGreen,pop));
                    ui.Box(12,82,132,28,14,Navy);
                    TickBug(new Vector2(28,96),9+3*pop,now);
                    ui.Text(Loads[d.Parasites].Badge,90,96,13,VenomGreen,true);
                }
            }
            for(int i=0;i<reef.ShoalCount;i++){
                var s=reef.Shoals[i];
                float alert=s.Chase;
                var centre=ReefPoint(s.Home);
                if(centre.x<-s.Half.x*scale-50 || centre.x>440+s.Half.x*scale+50 || centre.y<80 || centre.y>760)continue;
                for(int j=0;j<26;j++){
                    float q=j*(PI*2/26);
                    var edge=ReefPoint(s.Home+new Vector2(Cos(q)*s.Half.x,Sin(q)*s.Half.y));
                    if(VisibleInLane(edge))ui.Dot(edge.x,edge.y,1.45f+.55f*alert,Alpha(FinRed,.57f+.41f*alert));
                }
                for(int k=0;k<3;k++){
                    var fish=s.Fish(now,k);
                    var at=ReefPoint(fish);
                    if(!VisibleInLane(at))continue;
                    if(loss==2 && i==reef.Threat){
                        // Release and wheel away after the bite to show the face again.
                        float u=SmoothStep(0,1,Clamp01((defeatAge-.10f)/.57f));
                        at+=new Vector2((k-1)*42,-24-32*(k%2))*u;
                    }
                    float dir=alert>.15f?Sign(s.Target.x-fish.x):Sign(Cos(now*2.5f+k*2.08f));
                    StripeFish(at,r*(k==0?1.05f:.80f),dir,alert,now+k);
                }
                if(!DiveLost && alert>0){
                    float x=Clamp(petAt.x,47,343),y=Clamp(petAt.y-r*4.5f,154,682);
                    ui.Dot(x,y,16,Navy);
                    ui.Arc(x,y,14,3,-PI*.5f,PI*(2*alert-.5f),FinRed);
                    ui.Text("!",x,y,18,White,true);
                }
            }
            if(DiveLost && !CanRetryDive){
                if(!d.Reduced && loss==1)for(int i=0;i<8;i++){
                    float phase=Repeat(defeatAge*1.68f+i*.127f,1);
                    float x=petAt.x+14*Sin(i+phase*5),y=petAt.y-5-63*phase;
                    if(y<ReefPoint(new Vector2(0,Pool.Surface)).y)continue;
                    ui.Arc(x,y,1+phase*4,1.4f,0,PI*2,Alpha(White,1-phase));
                }
                if(loss==2 && defeatAge<.5f)ui.Arc(petAt.x,petAt.y,14+82*defeatAge,2,0,PI*2,Alpha(FinRed,1-2*defeatAge));
            }
        }
    }
}
