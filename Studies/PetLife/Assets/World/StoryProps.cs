using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class StoryStage
    {
        const int Ivory=0xeff4f2, Sea=0x2d9fab, Mint=0x72ffe5, Brass=0xffb955, Steel=0x91b3bc, Ink=0x143049;
        // Right hand, viewed from the radial (thumb) side. The wrist anchor
        // is shared by the heel of the glove and the centre of the sleeve.
        static readonly Vector3 Wrist=V(-92,-35,0);
        const float UpperLength=390, ForearmLength=300;
        readonly Transform[] sleeves=new Transform[2];
        Transform thumb;

        void BendArm(bool inside,float size,float lift,float tip,float withdraw)
        {
            Vector3 shoulder=actor.localPosition+actor.localRotation*(V(-185,-89,198)*size);
            Vector3 wrist=hand.localPosition+hand.localRotation*(Wrist*hand.localScale.x);

            // Solve the two lengths in 3D. Lead the elbow out as the fingers
            // roll down, so the forearm carries the tilt instead of folding
            // the wrist back on itself. Recover the forearm on the last pan.
            Vector3 reach=wrist-shoulder;
            float distance=Max(.01f,reach.magnitude);
            Vector3 axis=reach/distance;
            float upper=UpperLength*size, lower=ForearmLength*size;
            float along=(upper*upper-lower*lower+distance*distance)/(2*distance);
            float radius=Sqrt(Max(0,upper*upper-along*along));
            Vector3 pole=inside?V(-1,-.65f+.25f*lift+.88f*tip-1.12f*withdraw,.25f):V(-1,-.64f,.2f);
            Vector3 elbow=shoulder+axis*along+Vector3.ProjectOnPlane(pole,axis).normalized*radius;
            for(int i=0;i<2;i++){
                var node=sleeves[i];
                Vector3 a=i==0?wrist:shoulder, b=elbow-a;
                node.localPosition=a;
                node.localRotation=Quaternion.FromToRotation(Vector3.up,b);
                node.localScale=Vector3.one*size;
            }
        }

        // Elliptical sections running from the heel to the knuckles. Derive
        // normals along the varying profile to avoid a seam across the palm.
        static void Palm(StoryMesh m)
        {
            const int sides=32;
            var rings=new (float x,float y,float height,float width)[]{
                (-116,-43,1,1),(-112,-42,16,19),(-103,-39,23,29),
                (-92,-35,25,34),(-79,-31,24,35),(-66,-27,24,39),
                (-49,-23,25,46),(-33,-21,24,50),(-14,-20,22,53),
                (4,-19,21,55),(19,-18,20,54),(31,-17,18,50),
                (38,-17,14,41),(44,-17,9,26),(46,-17,1,1)
            };
            for(int j=0;j<rings.Length;j++){
                var r=rings[j];
                var a=rings[Max(0,j-1)];
                var b=rings[Min(rings.Length-1,j+1)];
                for(int k=0;k<sides;k++){
                    float angle=k*(2*PI/sides), y=Cos(angle),z=Sin(angle);
                    var along=V(b.x-a.x,b.y-a.y+(b.height-a.height)*y,(b.width-a.width)*z);
                    var across=V(0,-r.height*z,r.width*y);
                    int n=m.Vertex(V(r.x,r.y+r.height*y,r.width*z),Vector3.Cross(across,along),Sea,.24f);
                    if(j==0)continue;
                    int prev=k==0?n+sides-1:n-1;
                    m.Face(prev-sides,n-sides,n);m.Face(prev-sides,n,prev);
                }
            }
        }

        // The three phalanges bend progressively, with slightly broader
        // joints and rounded pads. Each starts embedded in its own knuckle.
        Transform Finger(string name,Vector3 knuckle,float length,float radius,int tint)
        {
            var m=new StoryMesh();
            Vector3 P(float x,float y)=>V(length*x,length*y);
            Vector3 end=P(.95f,.181f), n=V(.82f,.572f);
            Vector3 tip=end+n*radius*.76f;
            m.Tube(new[]{
                V(-19,-1),V(-10,0),V(0,0),P(.2f,.001f),P(.38f,.009f),
                P(.46f,.018f),P(.52f,.031f),P(.66f,.062f),P(.74f,.083f),
                P(.8f,.106f),P(.89f,.146f),end,Vector3.Lerp(end,tip,.5f),
                Vector3.Lerp(end,tip,.866f),Vector3.Lerp(end,tip,.966f),tip
            },new[]{
                radius*.64f,radius*.95f,radius,radius*.96f,radius*.9f,
                radius*.94f,radius*.9f,radius*.82f,radius*.84f,radius*.8f,
                radius*.77f,radius*.76f,radius*.66f,radius*.38f,radius*.2f,0
            },tint,.21f,16);
            var digit=Part(hand,name,m);
            digit.localPosition=knuckle;
            return digit;
        }

        void Glove()
        {
            var m=new StoryMesh();
            // Return the cuff fabric under its rim, to keep a closed surface
            // even when looking directly into the sleeve on the release.
            m.Tube(new[]{V(0,3),V(0,-3),V(0,-5),V(0,-3),V(0,4),V(0,15),V(0,20),V(0,26),V(0,33)},
                new[]{0f,32,40,45,47,47,47,47,46},
                Ink,.35f,28);
            m.Tube(new[]{V(0,10),V(0,11),V(0,15),V(0,16)},new[]{47f,48,48,47},Mint,2,28);
            m.Tube(new[]{V(0,24),V(0,26),V(0,31),V(0,33)},new[]{47f,48,48,46},Steel,.6f,28);
            m.Tube(new[]{V(0,30),V(0,38),V(0,54),V(0,91),V(0,173),V(0,227),V(0,257),V(0,ForearmLength)},
                new[]{46f,49,48,50,55,60,58,57},Ivory,.13f,24);
            m.Ball(V(0,ForearmLength),V(57,57,57),Ivory,.13f,24,14);
            sleeves[0]=Part(closeup,"Forearm and sealed cuff",m);
            m=new StoryMesh();
            m.Tube(new[]{V(0,0),V(0,35),V(0,130),V(0,220),V(0,280),V(0,UpperLength)},
                new[]{63f,65,64,62,60,55},0xbad3df,.13f,24);
            m.Ball(Vector3.zero,Vector3.one*63,0xbad3df,.13f,20,14);
            sleeves[1]=Part(closeup,"Upper sleeve",m);

            m=new StoryMesh();
            Palm(m);
            Part(hand,"Glove",m);
            m=new StoryMesh();
            // Broad thenar pad, first knuckle and the two thumb segments.
            m.Tube(new[]{V(-18,-9,11),V(-8,-4,5),V(0,0),V(12,10,-11),
                V(21,18,-18),V(29,25,-22),V(36,31,-24),V(41,37,-24),
                V(45,44,-23),V(48,50,-21),V(50,55,-19),V(51,59,-17),
                V(52,61,-16),V(52.4f,62,-15.5f)},
                new[]{11f,20,23,22,19,16,15.8f,14.4f,13.7f,13,11.5f,8,5,0},Sea,.24f,20);
            thumb=Part(hand,"Opposing thumb",m);
            thumb.localPosition=V(-57,-22,-31);
            fingers[0]=Finger("Index", V(36,-17,-38),90,13.8f,Sea);
            fingers[1]=Finger("Middle",V(39,-17,-11),98,13.6f,0x2999a8);
            fingers[2]=Finger("Ring",  V(32,-17,15),89,12.8f,0x258d9e);
            fingers[3]=Finger("Little",V(21,-16,39),72,11.8f,0x218396);
        }

        static void Ring(StoryMesh m,float radius,float y,float rx,float ry,int tint,float finish=0)
        {
            const int steps=64, res=10;
            for(int i=0;i<=steps;i++){
                float angle=i*2*PI/steps;
                Vector3 dir=V(Cos(angle),0,Sin(angle));
                for(int j=0;j<res;j++){
                    float phi=j*2*PI/res;
                    Vector3 normal=dir*Cos(phi)+Vector3.up*Sin(phi);
                    int n=m.Vertex(dir*(radius+rx*Cos(phi))+Vector3.up*(y+ry*Sin(phi)),normal,tint,finish);
                    if(i==0)continue;
                    int prev=(j==0?n+res:n)-1;
                    m.Face(prev-res,n-res,n);m.Face(prev-res,n,prev);
                }
            }
        }

        void TubeSet()
        {
            // The lip projects in front of the droplet, the far glass behind
            // it. The tracking move follows it right through the aperture.
            var tube=new StoryMesh();
            var light=new StoryMesh();
            for(int i=0;i<=64;i++){
                float p=PI*i/64, x=Cos(p), z=Sin(p);
                var dir=V(x,0,z);
                int col=Abs(x)<.82f?0x468b9c:0x285064;
                int n=tube.Vertex(90*dir, -dir, col,.25f);
                tube.Vertex(90*dir-267*Vector3.up,-dir,0x10283e,.22f);
                if(i>0){tube.Face(n-2,n-1,n);tube.Face(n,n+1,n-1);}
            }
            // Lit catch deck on a grounded instrument. Keep the interior
            // clear, so the audience sees the droplet enter the glass.
            tube.Ball(V(0,-240),V(91,7,91),0x91cbcd,.42f,40,10);
            tube.Tube(new[]{V(0,-235),V(0,-246),V(0,-269),V(0,-279),V(0,-305)},
                new[]{87f,97,97,103,108},Ink,.6f,48);
            Ring(tube,98,-275,8,6,Ivory,.38f);
            Ring(tube,104,-298,9,8,Steel,.73f);
            Ring(tube,103,-289,3,2,Mint,2);
            tube.Tube(new[]{V(0,-299),V(0,-315),V(0,-520),V(0,-1000)},
                new[]{111f,113,112,115},0x112536,.47f,48);
            for(int j=0;j<2;j++){
                float y=-303-14*j;
                tube.Quad(V(-840,y+2,-480),V(840,y+2,-480),V(840,y-16,-480),V(-840,y-16,-480),j==0?Steel:Ink,.4f);
            }
            tube.Quad(V(-840,-332,-480),V(840,-332,-480),V(840,-1270,-480),V(-840,-1270,-480),Ink);
            tube.Quad(V(-840,-334,-486),V(840,-334,-486),V(840,-337,-486),V(-840,-337,-486),Mint,2);
            tube.Quad(V(-840,-303,-480),V(840,-303,-480),V(840,-303,380),V(-840,-303,380),0x374e63,.4f);
            // Soft contact and machine details on the bench front.
            for(int i=0;i<2;i++){
                float x=i==0?-149:149;
                for(int k=0;k<3;k++){
                    float a=-365-k*8;
                    tube.Quad(V(x-19,a,-484),V(x+19,a,-484),V(x+19,a+3,-484),V(x-19,a+3,-484),0x0b1e2c);
                }
                for(int k=0;k<4;k++){
                    float b=(i==0?-1:1)*(121+k*13);
                    tube.Ball(V(b,-319,-484),V(2.7f,2.7f,2.7f),k==0?Brass:Mint,2,10,6);
                    light.Glow(V(b,-319,-491),11,11,k==0?Brass:Mint,.43f);
                }
            }
            light.Glow(V(0,-338,-491),504,82,0x6affde,.11f);
            light.Glow(V(0,-209,-40),84,44,0x5fffea,.39f);
            Ring(tube,89,0,11,9,Steel,.88f);
            Ring(tube,89,6,10,4,Ivory,.72f);
            Ring(tube,90,-9,6,5,Ink,.43f);
            Ring(tube,94,-8,3,1.65f,Mint,2);
            Ring(tube,89,-243,7,6,Ink,.51f);
            Ring(tube,93,-244,3,2,Mint,2);
            Ring(tube,88,-257,9,9,Steel,.84f);
            for(int s=-1;s<=1;s+=2){
                tube.Ball(V(s*86,-121,-22),V(3,109,3),0xbefaff,.72f,10,16);
                tube.Ball(V(s*77,-72,-46),V(1.2f,49,2),0x99ecfa,2,10,10);
                light.Glow(V(s*78,-117,-47),16,190,0x44dbe2,.27f);
                light.Glow(V(s*87,-12,-60),43,35,0x5dfde6,.44f);
            }
            for(int i=0;i<14;i++){
                float x=-65,y=-39-i*13;
                tube.Quad(V(x,y,-75),V(x+(i%3==0?20:10),y,-75),V(x+(i%3==0?20:10),y+1.8f,-75),V(x,y+1.8f,-75),Ivory,2);
            }
            light.Glow(V(0,-57,23),115,205,0x61ffed,.53f);
            light.Glow(V(0,-19,-110),140,18,0x42eacc,.2f);
            Part(vessel,"Optical tube",tube);
            Part(vessel,"Observation light",light,true);
            vessel.localRotation=Quaternion.Euler(-11,0,0);
        }

        GameObject Backdrop(bool inside)
        {
            Transform scene=Pivot(closeup,inside?"Laboratory":"Night sky");
            var m=new StoryMesh();
            var lights=new StoryMesh();
            var rng=new System.Random(4110);
            for(int i=0;i<=10;i++){
                float y=-900+180*i;
                int col=inside?(i<6?0x193d50:0x0b1b2b):i<=4?0xf7954b:i==5?0x355877:i==6?0x1c3353:0x061531;
                int n=m.Vertex(V(-1050,y,1280),Vector3.back,col,3);
                m.Vertex(V(1050,y,1280),Vector3.back,col,3);
                if(i>0){m.Face(n-2,n-1,n);m.Face(n,n-1,n+1);}
            }
            if(inside){
                for(int j=-6;j<=6;j++){
                    float x=j*142;
                    m.Quad(V(x,630,1060),V(x+130,630,1060),V(x+130,-440,1060),V(x,-440,1060),0x245063,.3f);
                    m.Quad(V(x,598,1040),V(x+4,598,1040),V(x+4,-90,1040),V(x,-90,1040),0x69dadd,2);
                    lights.Glow(V(x,133,900),87,495,0x55ddff,.35f);
                }
                for(int i=0;i<3;i++){
                    float y=381+i*37;
                    m.Quad(V(-950,y,786),V(950,y,786),V(950,y+22,786),V(-950,y+22,786),Ink,.5f);
                    if(i==0)m.Quad(V(-950,y,782),V(950,y,782),V(950,y+4,782),V(-950,y+4,782),Mint,2);
                }
                lights.Glow(V(0,399,750),660,149,0x8bffe7,.64f);
                lights.Glow(V(-80,169,648),250,230,0x89d6ef,.18f);
            }else{
                for(int i=0;i<120;i++){
                    float x=rng.Next(-460,461),y=rng.Next(-160,531),r=rng.Next(1,6);
                    lights.Glow(V(x,y,680),r,r,0xaeefff,.68f);
                }
                lights.Glow(V(-149,22,630),218,201,0xff8938,.7f);
                lights.Glow(V(112,151,630),185,254,0x7cb8e7,.27f);
            }
            for(int i=0;i<21;i++){
                float x=rng.Next(-310,311),y=rng.Next(-281,320),r=rng.Next(5,31);
                lights.Glow(V(x,y,610),r,r,i%3==0?Brass:Mint,.48f);
            }
            Part(scene,"Distant light",m);
            Part(scene,"Defocus",lights,true);
            return scene.gameObject;
        }
    }
}
