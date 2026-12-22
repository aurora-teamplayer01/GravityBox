using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class StoryStage
    {
        const int Ivory=0xeff4f2, Sea=0x2d9fab, Mint=0x72ffe5, Brass=0xffb955, Steel=0x91b3bc, Ink=0x143049;
        // The left arm reuses the right arm’s meshes. The reflection
        // includes the entire chain from the shoulder to the fingertips.
        static readonly Vector3 Wrist=V(-92,-35,0);
        const float UpperLength=315, ForearmLength=278;
        sealed class Arm
        {
            public Transform Root, Hand, Thumb, Upper, Forearm;
            public readonly Transform[] Fingers=new Transform[4];
            public Arm Mirror(Transform parent){
                var other=new Arm();
                other.Root=Object.Instantiate(Root,parent,false);
                other.Root.name="Left arm";
                other.Root.localScale=V(-1,1,1);
                other.Upper=other.Root.GetChild(Upper.GetSiblingIndex());
                other.Forearm=other.Root.GetChild(Forearm.GetSiblingIndex());
                other.Hand=other.Root.GetChild(Hand.GetSiblingIndex());
                other.Thumb=other.Hand.GetChild(Thumb.GetSiblingIndex());
                for(int i=0;i<Fingers.Length;i++)other.Fingers[i]=other.Hand.GetChild(Fingers[i].GetSiblingIndex());
                return other;
            }
        }
        readonly Arm right=new Arm(), left;

        static void BendArm(Arm arm,float size,Vector3 shoulder)
        {
            var hand=arm.Hand;
            Vector3 wrist=hand.localPosition+hand.localRotation*(Wrist*hand.localScale.x);
            Vector3 reach=wrist-shoulder;
            float distance=Max(.01f,reach.magnitude);
            Vector3 axis=reach/distance;
            float upper=UpperLength*size, lower=ForearmLength*size;
            float along=(upper*upper-lower*lower+distance*distance)/(2*distance);
            float radius=Sqrt(Max(0,upper*upper-along*along));
            Vector3 pole=V(-.58f,-1,-.19f);
            Vector3 elbow=shoulder+axis*along+Vector3.ProjectOnPlane(pole,axis).normalized*radius;
            arm.Upper.localPosition=shoulder;
            arm.Upper.localRotation=Quaternion.FromToRotation(Vector3.up,elbow-shoulder);
            arm.Forearm.localPosition=wrist;
            arm.Forearm.localRotation=Quaternion.FromToRotation(Vector3.up,elbow-wrist);
            arm.Forearm.localScale=arm.Upper.localScale=Vector3.one*size;
        }

        void Cup(Arm arm,float t,float size,float track,float cradle)
        {
            // Fingers reach forward, little fingers meet under the pet. Open
            // the thumbs first, then let the pads separate before gravity wins.
            float lag=arm==left?.026f:0;
            float relax=Ease(t,9.36f+lag,9.93f+lag);
            float open=Ease(t,9.80f+lag,10.23f+lag);
            float back=Ease(t,10.08f+lag,10.62f+lag);
            var hand=arm.Hand;
            float yaw=63-4*open+15*back;
            float bank=17+4*cradle-8*relax+10*back;
            float bend=2+2*cradle-12*open+15*back;
            hand.localRotation=Quaternion.AngleAxis(yaw,Vector3.up)*
                Quaternion.AngleAxis(bend,Vector3.forward)*Quaternion.AngleAxis(bank,Vector3.right);
            hand.localScale=Vector3.one*size;
            for(int i=0;i<4;i++){
                float curl=6+i+4*cradle-(7+i)*relax+10*back;
                arm.Fingers[i].localRotation=Quaternion.Euler(0,(1.5f-i)*(1.4f+2*open),curl);
            }
            arm.Thumb.localRotation=Quaternion.Euler(5*cradle-8*relax,10+12*relax,3+3*cradle-9*relax);
            var pinky=arm.Fingers[3];
            var pad=hand.localRotation*(pinky.localPosition+pinky.localRotation*V(66,9,0));
            // The tube grows toward the lens. The gloves must clear its
            // expanded rim, including during the final camera push.
            float clearance=11*size+58*open+48*back+114*track;
            float seat=Seat(t)+track*158;
            var contact=V(-clearance,seat-6*size-9*open+15*back,bodyDepth-14*size+68*back);
            hand.localPosition=contact-size*pad;
            // Shoulders stay on the coat, well behind both wrists.
            BendArm(arm,size,V(-185*size,actor.localPosition.y-89*size,actor.localPosition.z+198*size));
        }

        // Elliptical sections running from the heel to the knuckles. Derive
        // normals along the varying profile to avoid a seam across the palm.
        static void Palm(StoryMesh m)
        {
            const int sides=32;
            var rings=new (float x,float y,float height,float width)[]{
                (-120,-42,0,0),(-116,-42,17,22),(-107,-39,26,32),
                (-92,-35,31,36),(-79,-31,30,40),(-66,-27,28,44),
                (-49,-23,26,48),(-33,-21,25,52),(-14,-20,23,54),
                (4,-19,21,55),(19,-18,20,55),(31,-17,20,53),
                (39,-17,18,48),(46,-17,14,37),(51,-17,9,22),(54,-17,0,0)
            };
            // A flatter row of knuckles and a continuous mound under the
            // thumb. Derive the normal from this same surface on both sides.
            Vector3 Point(int j,float angle){
                var r=rings[j];
                float y=Cos(angle),z=Sin(angle);
                float flat=SmoothStep(0,1,InverseLerp(-21,28,r.x));
                float u=(r.x+33)/34;
                float pad=Exp(-u*u)*Max(0,-z)*Clamp01(r.width/35);
                return V(r.x,r.y+r.height*y*(1+.37f*flat*z*z)+9*pad, r.width*z-12*pad);
            }
            for(int j=0;j<rings.Length;j++){
                for(int k=0;k<sides;k++){
                    float angle=k*(2*PI/sides);
                    var along=Point(Min(rings.Length-1,j+1),angle)-Point(Max(0,j-1),angle);
                    var across=Point(j,angle+.02f)-Point(j,angle-.02f);
                    int n=m.Vertex(Point(j,angle),Vector3.Cross(across,along),Sea,.24f);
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
            Vector3 end=P(.95f,.134f), n=V(.89f,.456f);
            Vector3 tip=end+n*radius*.76f;
            m.Tube(new[]{
                V(-19,-1),V(-10,0),V(0,0),P(.2f,.001f),P(.38f,.009f),
                P(.46f,.016f),P(.52f,.024f),P(.66f,.049f),P(.74f,.065f),
                P(.8f,.081f),P(.89f,.109f),end,Vector3.Lerp(end,tip,.5f),
                Vector3.Lerp(end,tip,.866f),Vector3.Lerp(end,tip,.966f),tip
            },new[]{
                radius*.74f,radius*1.09f,radius*1.07f,radius,radius*.9f,
                radius*.94f,radius*.9f,radius*.82f,radius*.84f,radius*.8f,
                radius*.77f,radius*.76f,radius*.66f,radius*.38f,radius*.2f,0
            },tint,.21f,16);
            var digit=Part(right.Hand,name,m);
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
            // Keep the soft glove hem fixed to the cuff as the wrist turns.
            // The palm overlaps it through the entire range of motion.
            m.Tube(new[]{V(0,6),V(0,-3),V(0,-8),V(0,-15),V(0,-23),V(0,-29)},
                new[]{40f,39,37,34,26,0},Sea,.24f,28);
            m.Tube(new[]{V(0,30),V(0,38),V(0,54),V(0,91),V(0,173),V(0,227),V(0,254),V(0,ForearmLength)},
                new[]{46f,49,48,50,55,60,58,57},Ivory,.13f,24);
            m.Ball(V(0,ForearmLength),V(57,57,57),Ivory,.13f,24,14);
            right.Forearm=Part(right.Root,"Forearm and sealed cuff",m);
            m=new StoryMesh();
            m.Tube(new[]{V(0,0),V(0,35),V(0,130),V(0,220),V(0,280),V(0,UpperLength)},
                new[]{63f,65,64,62,60,55},0xbad3df,.13f,24);
            m.Ball(Vector3.zero,Vector3.one*63,0xbad3df,.13f,20,14);
            right.Upper=Part(right.Root,"Upper sleeve",m);

            m=new StoryMesh();
            Palm(m);
            Part(right.Hand,"Glove",m);
            m=new StoryMesh();
            // The base of the thumb sits in the palm, clear of the cuff.
            // Its pad curves back in above the index to cradle the droplet.
            m.Tube(new[]{V(-24,-9,9),V(-15,-6,4),V(-7,-3,2),V(0,0),V(9,6,-6),
                V(16,14,-11),V(22,22,-14),V(28,30,-14),V(34,39,-13),
                V(39,47,-11),V(42,53,-8),V(44,57,-6),V(46,61,-3),
                V(47,63,-1),V(47,64,0)},
                new[]{10f,17,21,22,21,18,15,14.5f,13,12.5f,12,11,8,5,0},Sea,.24f,20);
            right.Thumb=Part(right.Hand,"Opposing thumb",m);
            right.Thumb.localPosition=V(-41,-11,-43);
            right.Fingers[0]=Finger("Index", V(36,-17,-38),90,13.8f,Sea);
            right.Fingers[1]=Finger("Middle",V(39,-17,-11),98,13.6f,0x2999a8);
            right.Fingers[2]=Finger("Ring",  V(32,-17,15),89,12.8f,0x258d9e);
            right.Fingers[3]=Finger("Little",V(21,-16,39),72,11.8f,0x218396);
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
