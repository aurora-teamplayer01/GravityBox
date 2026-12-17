using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Two lenses on the same valley. Geometry lives in camera units, independently
    // of the Slime simulation. The hinge mechanism surrounds the live pet.
    internal sealed class StoryCrater : IDisposable
    {
        const float Dark = 3f, Hot = 2f;
        const int Mint = 0x8affed, Gold = 0xffbe68;
        readonly Transform hills, near, wide, meteor, comet, blast, shower, crash, capsule, mist, heart;
        readonly Transform[] doors = new Transform[6];
        readonly System.Random noise = new(170411);
        float Rand(float a,float b)=>Lerp(a,b,(float)noise.NextDouble());
        static float Ease(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
        static void Enable(Transform g,bool on){if(g.gameObject.activeSelf!=on)g.gameObject.SetActive(on);}

        static void Triangle(StoryMesh m,Vector3 a,Vector3 b,Vector3 c,int ca,int cb,int cc)
        {
            var n=Vector3.back;
            int i=m.Vertex(a,n,ca,Dark);
            m.Vertex(b,n,cb,Dark);
            m.Vertex(c,n,cc,Dark);
            m.Face(i,i+1,i+2);
        }

        static void Gradient(StoryMesh m,float bottom,float top,int low,int high,float z)
        {
            Vector3 a=new(-780,bottom,z),b=new(780,bottom,z),c=new(780,top,z),d=new(-780,top,z);
            Triangle(m,a,b,c,low,low,high);
            Triangle(m,c,d,a,high,high,low);
        }

        static void Flare(StoryMesh m,Vector3 p,float r,int color)
        {
            m.Glow(p,r*4,r*4,color,.29f);
            m.Glow(p,r*.42f,r*2,color);
            m.Glow(p,r*1.5f,r*.39f,color);
            m.Glow(p,r*.67f,r*.67f,0xfffdf7);
        }

        // Broad blue air perspective. Mountain faces share the ridge line but
        // have individual folds directed away from the sunlit valley.
        Transform Landscape(StoryStage stage,Transform parent)
        {
            var sky=new StoryMesh();
            var lights=new StoryMesh();
            Gradient(sky,318,870,0x0b1d44,0x02091c,1530);
            Gradient(sky,125,318,0x19416b,0x0b1d44,1530);
            Gradient(sky,-35,125,0x419bad,0x19416b,1530);
            Gradient(sky,-106,-35,0xffb67d,0x419bad,1530);
            Gradient(sky,-830,-106,0x1a2536,0xffb67d,1530);
            lights.Glow(new(-78,224,1480),223,290,0x4587ad,.29f);
            lights.Glow(new(44,-92,1480),383,156,Gold,.63f);
            for(int i=0;i<279;i++){
                var p=new Vector3(Rand(-538,538),Rand(8,600),1440);
                float r=Rand(.34f,1.1f);
                if(i%13==0)Flare(lights,p,r*3.2f,0xade6ff);
                else lights.Glow(p,2.5f*r,2.5f*r,0xc8faff,Rand(.35f,.92f));
            }
            // Silvery moon, dark side lit by the atmosphere.
            Vector3 moon=new(-107,215,1420);
            lights.Glow(moon+Vector3.back*60,99,99,0x7ac0ff,.56f);
            for(int i=0;i<48;i++){
                float a=PI*i/48,b=PI*(i+1)/48;
                Vector3 Edge(float t,float k)=>moon+Quaternion.Euler(0,0,-25)*new Vector3(41*Sin(t)*k,41*Cos(t),0);
                Triangle(sky,Edge(a,-1),Edge(a,-.53f),Edge(b,-1),0xd6f6ff,0xaccfe6,0xe2ffff);
                Triangle(sky,Edge(b,-1),Edge(a,-.53f),Edge(b,-.53f),0xe2ffff,0xaccfe6,0xbddfef);
            }
            for(int i=0;i<48;i++){
                float x=Rand(-550,550),y=Rand(-92,120);
                lights.Glow(new(x,y,1340),Rand(45,220),Rand(2,13),0x7da5bc,.16f);
            }
            var horizon=stage.Pivot(parent,"Winter sky");
            stage.Part(horizon,"Dusk",sky);
            stage.Part(horizon,"Starlight",lights,true);
            return horizon;
        }

        void Ridge(StoryMesh m,float z,float altitude,float slope,float step,float rough,int dark,int lit,int baseColor,bool pines)
        {
            float Height(float x)=>altitude+slope*Min(280,Abs(x)) + rough*(.5f*Sin(x*.046f)+Rand(-.6f,.6f));
            float x=-710, h=Height(x);
            while(x<710){
                float w=Rand(.62f,1.5f)*step;
                float y=Height(x+w);
                Vector3 a=new(x,h,z), b=new(x+w,y,z);
                Vector3 a0=new(x,-820,z+3), b0=new(x+w,-820,z+3);
                int face=(h-y)*(x+w*.5f)<0?lit:dark;
                Triangle(m,a,b,a0,face,face,baseColor);
                Triangle(m,b,b0,a0,face,baseColor,baseColor);
                if(!pines){
                    Vector3 foot=Vector3.Lerp(a,b,.24f)+new Vector3(step*.81f,-98,-6);
                    Triangle(m,a,b,foot,face,face,dark);
                }else{
                    for(int i=0;i<8;i++){
                        Vector3 root=Vector3.Lerp(a,b,i/8f)+new Vector3(0,-2,-10-i);
                        float size=Rand(8,52);
                        for(int j=0;j<4;j++){
                            float r=size*(.13f-.021f*j);
                            Vector3 u=root+Vector3.up*size*.19f*j;
                            Triangle(m,u-Vector3.right*r,u+Vector3.right*r,u+Vector3.up*size*.46f,dark,dark,lit);
                        }
                    }
                }
                x+=w;h=y;
            }
        }

        // A faceted ring of basalt. Colors at the inner lip carry the reflected
        // amber heat, then drop back to cool blue in the foreground.
        void Scree(StoryMesh m,Vector3 p,float r,int shade,int face,int edge)
        {
            Vector3 apex=p+new Vector3(Rand(-.42f,.42f)*r,r*Rand(.38f,1.2f),0);
            Vector3 Point(float a)=>p+new Vector3(r*Cos(a),.22f*r*Sin(a),r*Sin(a));
            for(int j=0;j<7;j++){
                Vector3 a=Point(2*PI*j/7), b=Point(2*PI*(j+1)/7);
                int c=(a.x-p.x)*p.x<0?face:shade;
                Triangle(m,a,b,apex,c,c,j%3==0?edge:c);
            }
        }

        Transform ImpactSite(StoryStage stage,Transform parent)
        {
            var m=new StoryMesh();
            var ember=new StoryMesh();
            Gradient(m,-780,-185,0x071626,0x172d44,380);
            Gradient(m,-185,10,0x172d44,0x304764,380);
            Vector3 floor=new(0,-170,265);
            for(int i=0;i<72;i++){
                float a=PI*i/36, b=PI*(i+1)/36;
                Vector3 Ground(float angle,float r)=>floor+new Vector3(r*Cos(angle),r*.32f*Sin(angle),r*.27f*Sin(angle));
                Vector3 left=Ground(a,208),right=Ground(b,208);
                int col=i%3==0?0x995141:0x684040;
                Triangle(m,floor,left,right,0xffbe75,col,0xa85332);
                Vector3 far=Ground(a,600),other=Ground(b,600);
                Triangle(m,left,right,far,0x442c30,0x4a3338,0x0c1e33);
                Triangle(m,right,far,other,0x462d36,0x0c1e33,0x132034);
                if(i%3==0){
                    Vector3 p=Ground(a,Rand(127,197));
                    p.z-=18;
                    Vector3 q=Ground(b,213);q.z-=18;
                    Vector3 s=Ground(b-.06f,Rand(236,309));s.z-=16;
                    Triangle(m,p,q,q+Vector3.up*2,Gold,0xff8733,0xff6931);
                    Triangle(m,q,q+Vector3.up*2,s,0xff8733,0xff6931,0x742c21);
                    ember.Glow(q+Vector3.back*6,29,10,0xff6618,.4f);
                }
            }
            for(int i=0;i<139;i++){
                float a=Rand(0,2*PI),r=Rand(210,524);
                float x=Cos(a)*r,y=Sin(a)*r*.32f-171;
                float size=Rand(4,36)*(1+.7f*Abs(x)/450);
                if(y< -171)Scree(m,new(x,y,-189+y*.78f),size,0x0c1929,0x354762,0xca805e);
                else Scree(m,new(x,y,177+y*.43f),size,0x243753,0x835443,0xffbd7b);
            }
            for(int i=0;i<26;i++){
                float x=Rand(-500,500),y=Rand(-540,-354);
                Scree(m,new(x,y,-601),Rand(21,99),0x050f21,0x152235,0x344356);
            }
            ember.Glow(new(0,-164,117),236,69,0xff7324,.9f);
            ember.Glow(new(0,-154,115),128,25,0xffb95a);
            var site=stage.Pivot(parent,"Impact basin");
            stage.Part(site,"Melted basalt",m);
            stage.Part(site,"Heat",ember,true);
            return site;
        }

        // Shell sections share a meridian until the warm seal splits. Each
        // section then pivots on its own horizontal axis, exposing a mint liner.
        const float PivotRadius=62;
        const int Gasket=0x163348, Pearl=0xd7e6e9, Brass=0xe0a565;
        static void Panel(StoryMesh m,float r,float from,float to,float left,float right,
                          int color,float finish,bool inner=false,int cols=14,int rows=3)
        {
            for(int j=0;j<=rows;j++){
                float tilt=Deg2Rad*Lerp(from,to,j/(float)rows);
                for(int i=0;i<=cols;i++){
                    float along=Deg2Rad*Lerp(left,right,i/(float)cols);
                    Vector3 n=new(Cos(tilt)*Sin(along),Sin(tilt),-Cos(tilt)*Cos(along));
                    Vector3 p=n*r+Vector3.forward*PivotRadius;
                    int k=m.Vertex(p,inner?-n:n,color,finish);
                    if(i==0||j==0)continue;
                    m.Face(k-cols-2,k-1,k);
                    m.Face(k,k-cols-1,k-cols-2);
                }
            }
        }

        static StoryMesh Petal()
        {
            var m=new StoryMesh();
            Panel(m,105,0,90,-29.9f,29.9f,Gasket,.49f,false,14,16);
            Panel(m,106,2,83,-27.8f,27.8f,Pearl,.78f,false,14,16);
            Panel(m,106.5f,16,20,-28,28,0x385467,.74f);
            Panel(m,106.7f,17,18,-22,22,Gold,Hot);
            Panel(m,106.6f,65,67,-28,28,Brass,.87f);
            Panel(m,106,77,90,-29.4f,29.4f,Gasket,.36f);
            Panel(m,106.5f,80,87,-24,24,Mint,Hot);
            Panel(m,101,0,90,-29.9f,29.9f,0x386379,.87f,true,12,16);
            Panel(m,100.4f,7,79,-23,23,0x4a8990,.55f,true,10,15);
            for(int side=-1;side<=1;side+=2){
                Vector3[] seam=new Vector3[19];
                float[] size=new float[seam.Length];
                float a=side*29*Deg2Rad;
                Panel(m,107,2,81,side*28,side*29.3f,Gold,Hot,false,1,18);
                Panel(m,100,9,79,side*24,side*26,Mint,Hot,true,1,18);
                for(int j=0;j<19;j++){
                    float q=PI*j/36;
                    seam[j]=Vector3.forward*PivotRadius+103*new Vector3(Cos(q)*Sin(a),Sin(q),-Cos(q)*Cos(a));
                    size[j]=2.25f;
                }
                m.Tube(seam,size,Brass,.84f,7);
            }
            // Curved inspection window in the pearl housing.
            Panel(m,107,31,55,-8,8,0x678a99,.78f,false,5,8);
            Panel(m,107.5f,33,53,-6,6,Gasket,.53f,false,5,8);
            for(int i=0;i<3;i++)Panel(m,108,36+6*i,38+6*i,-3,3,Mint,Hot,false,3,1);
            return m;
        }

        static void Rim(StoryMesh m,float y,float radius,float width,int rgb,float finish)
        {
            const int count=64;
            var p=new Vector3[count+1];
            var r=new float[count+1];
            for(int i=0;i<=count;i++){
                float a=i*2*PI/count;
                p[i]=new(radius*Cos(a),y,radius*Sin(a));
                r[i]=width;
            }
            m.Tube(p,r,rgb,finish,8);
        }

        void Hull(StoryStage stage,Transform shell)
        {
            var m=new StoryMesh();
            Panel(m,105,-90,0,-180,180,0x88a4b2,.84f,false,60,16);
            Panel(m,106,-72,-24,-180,180,Pearl,.62f,false,60,10);
            Panel(m,107,-46,-43,-180,180,Gasket,.45f,false,60,2);
            Panel(m,107,-23,-9,-180,180,Gasket,.45f,false,60,3);
            for(int i=-6;i<6;i++)Panel(m,108,-17,-15,i*30+4,i*30+22,Mint,Hot,false,6,1);
            Transform lower=stage.Part(shell,"Capsule hull",m);
            lower.localPosition=Vector3.back*PivotRadius;
            var trim=new StoryMesh();
            trim.Ball(new(0,-4,0),new(104,4,104),0x1e4b60,.2f,42,6);
            trim.Ball(new(0,-2,0),new(82,3,82),0x97e7df,.21f,42,6);
            Rim(trim,-5,104,4,Brass,.84f);
            Rim(trim,0,103,1.8f,Gold,Hot);
            Rim(trim,0,88,2.6f,Mint,Hot);
            Rim(trim,-42,96,2.6f,Brass,.84f);
            // Concentric camera eye below the separation seam.
            trim.Ball(new(0,-23,-104),new(22,22,8),Gasket,.54f);
            trim.Ball(new(0,-23,-107),new(18,18,8),Brass,.85f);
            trim.Ball(new(0,-23,-111),new(14,14,8),Gasket,.45f);
            trim.Ball(new(0,-23,-116),new(9,9,5),Mint,Hot);
            stage.Part(shell,"Biometric seal",trim);
            var petal=Petal();
            for(int i=0;i<6;i++){
                var axis=stage.Pivot(shell,"Meridian");
                axis.localRotation=Quaternion.Euler(0,60*i,0);
                doors[i]=stage.Part(axis,"Folding shield",petal);
                doors[i].localPosition=Vector3.back*PivotRadius;
            }
        }

        public StoryCrater(StoryStage stage,Transform parent)
        {
            hills=Landscape(stage,parent);
            var background=new StoryMesh();
            Ridge(background,1140,-93,.45f,84,50,0x486586,0xa89796,0x564e65,false);
            Ridge(background,978,-111,.45f,58,78,0x274262,0x52647e,0x162947,false);
            Ridge(background,850,-144,.38f,42,44,0x162d48,0x23435a,0x0e1928,true);
            near=stage.Part(parent,"Glacial pass",background);

            wide=stage.Pivot(parent,"The fall");
            var bank=new StoryMesh();
            Ridge(bank,37,-255,.54f,59,28,0x091326,0x122237,0x081323,true);
            stage.Part(wide,"Forest",bank);
            meteor=stage.Pivot(wide,"Re-entry");
            meteor.localRotation=Quaternion.Euler(0,0,-23);
            var rock=new StoryMesh();
            rock.Ball(Vector3.zero,new(20,21,20),0xffae51,.67f);
            for(int i=0;i<7;i++){
                float x=Rand(-12,12),length=Rand(132,453);
                rock.Tube(new[]{new Vector3(x,0,2),new Vector3(x*1.4f,43,2),new Vector3(x*.5f,114,2),new Vector3(x*.3f,length,2)},
                    new[]{7f,5f,2f,.04f},i%3==0?0xff7133:0xffcd68,Hot,6);
            }
            stage.Part(meteor,"Descending sphere",rock);
            var flare=new StoryMesh();
            flare.Glow(new(0,104,0),46,267,0xff5520,.96f);
            flare.Glow(new(0,25,-20),68,138,0xff6b14,.8f);
            flare.Glow(new(0,1,-24),104,94,0xff7525,.55f);
            flare.Glow(new(0,0,-25),36,49,0xffdb6b,1.3f);
            flare.Glow(new(0,2,-26),25,41,0xfffaf1,1.4f);
            for(int i=0;i<67;i++){
                float x=Rand(14,44)*(i%2==0?-1:1);
                flare.Glow(new(x,Rand(4,345),-18),Rand(.8f,3),Rand(4,34),i%3==0?0xff9131:0xffdd90);
            }
            comet=stage.Part(meteor,"Ion trail",flare,true);
            flare=new StoryMesh();
            flare.Glow(Vector3.zero,385,339,0xff5912,.7f);
            flare.Glow(Vector3.zero,330,184,0xffb856,1.2f);
            flare.Glow(Vector3.zero,230,140,0xffefbc,1.6f);
            flare.Glow(Vector3.zero,632,19,0xffeba8,1.35f);
            blast=stage.Part(wide,"Touchdown",flare,true);
            blast.localPosition=new Vector3(0,-159,72);
            var sparks=new StoryMesh();
            for(int i=0;i<72;i++){
                float a=Rand(.03f,3.11f);
                Vector3 d=new(Cos(a),Sin(a),Rand(-.1f,.1f));
                float r=Rand(90,366);
                Vector3 p=r*d;
                Vector3 w=new Vector3(d.y,-d.x,0)*Rand(.7f,2.6f);
                Triangle(sparks,p+w,p-w,d*r*Rand(.46f,.96f),0xffce57,0xffefa5,0xff6512);
            }
            shower=stage.Part(wide,"Impact fan",sparks);
            crash=stage.Pivot(parent,"Discovery");
            ImpactSite(stage,crash);
            capsule=stage.Pivot(crash,"Seed vessel");
            Hull(stage,capsule);
            var gas=new StoryMesh();
            for(int i=0;i<66;i++){
                var mote=new Vector3(Rand(-236,236),Rand(-212,57),Rand(110,125));
                if(i%5==0)Flare(gas,mote,Rand(1.5f,4.2f),Gold);
                else gas.Glow(mote,2,5,Gold,.95f);
            }
            gas.Glow(new(0,-79,134),310,135,0xff993a,.52f);
            mist=stage.Part(crash,"Cinders",gas,true);
            gas=new StoryMesh();
            gas.Glow(new(0,-34,132),229,237,0x3effed,.8f);
            gas.Glow(new(0,-42,130),127,221,0x9cfff0,.98f);
            gas.Glow(new(0,-50,128),96,259,0xffecc4,.56f);
            gas.Glow(new(0,-28,126),330,6,0x9fffee,.67f);
            for(int i=0;i<15;i++)Flare(gas,new(Rand(-112,112),Rand(-67,93),121),Rand(1.9f,5.1f),Mint);
            heart=stage.Part(crash,"Northern light",gas,true);
            Pose(0,false);
        }

        // Sample directly by time so a missed frame or skip never leaves a
        // lid attached to the creature. StoryStage owns all mesh lifetimes.
        public void Pose(float t,bool reduced)
        {
            bool close=t>=2.15f;
            Enable(wide,!close);
            Enable(crash,close);
            float pan=reduced?0:Ease(0,2.2f,t);
            float approach=reduced?0:Ease(2.15f,5.8f,t);
            hills.localPosition=new(9*pan,pan*32+74*approach,0);
            near.localPosition=new(-13*pan+6*approach,20*pan+134*approach,0);
            if(!close){
                float u=Clamp01(t/1.75f);
                float f=u*(.52f+.48f*u);
                meteor.localPosition=new(238*(1-f),419-578*f,168);
                float r=(.38f+.94f*Ease(.1f,.69f,u)-.6f*Ease(.76f,1,u))*(1-Ease(1.71f,1.83f,t));
                meteor.localScale=Vector3.one*Max(.001f,r);
                comet.localScale=new(1+(reduced?0:.08f*Sin(t*31)),1+.08f*Sin(t*21),1);
                float e=Max(.001f,Ease(1.70f,2.15f,t));
                blast.localScale=new(1.9f*e,1.48f*e,1);
                shower.localPosition=new(0,-159-67*e*e,94);
                shower.localScale=Vector3.one*(reduced?.001f:e);
                return;
            }
            float zoom=reduced?1:.68f+.32f*Ease(2.15f,4.0f,t);
            float life=Ease(3.25f,4.37f,t);
            float drop=1-zoom;
            capsule.localScale=Vector3.one*zoom;
            capsule.localPosition=new(0,-69-drop*102,0);
            // Look slightly down into the opened cradle so the front lip
            // clears the feet. The top of the seat remains at y = -69.
            capsule.localRotation=Quaternion.Euler(-8,0,0);
            for(int i=0;i<6;i++){
                float delay=.045f*Min(i,6-i);
                float open=Ease(3.20f+delay,4.03f+delay,t);
                float extent=i==0?158:i==3?83:94;
                doors[i].localRotation=Quaternion.Euler(-extent*open,0,0);
            }
            float breath=reduced?0:Sin(5*t);
            heart.localScale=new Vector3(.01f+life*(1+.052f*breath),.01f+life*(1+.04f*breath),1);
            mist.localPosition=new(0,reduced?0:23*(t-2.15f),0);
        }
        public void Dispose(){}
    }
}
