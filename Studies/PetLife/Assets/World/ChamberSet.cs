using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.HabitatMesh;

namespace AlienPet.Abyss
{
    // One research station with interchangeable equipment. Coordinates are
    // design units, +Z behind the animal. Every tool stays outside the stage.
    internal sealed class ChamberSet
    {
        const int Steel=0x9ab1bd, Dark=0x2a4153, Gasket=0x152839, White=0xf4f2e8;
        const int Mint=0x6bf9e1, Blue=0x6de8ff, Warm=0xffb550, Lilac=0xbba8ff;
        readonly HabitatMesh set=new(), fx=new();
        static Vector3 P(float x,float y,float z=0)=>new(x,y,z);
        // Retain the small release tube for the intro, training and album.
        // Daily rooms have a clear 378-point centre plus a 78-point service
        // ring for instruments. No fitting intrudes on the inspection area.
        internal const int Arrival=8, Vault=9, Count=10;
        const float Extension=78, BenchDepth=99;
        float bench;
        static readonly string[] Rooms={"Observation","Nutrition","Wash","Sleep","Sun lamp","Play","Training","Evolution"};
        static readonly int[] Hue={Mint,0xffac68,Blue,Lilac,0xffd276,0x86cbff,0x60d5e6,0x9cbcff};

        public void Build(int room,out Mesh solid,out Mesh lights)
        {
            set.Clear();fx.Clear();
            bool large=room<6;
            bool tall=room==Vault;
            if(room==Arrival)room=0;
            if(tall)room=6;
            bench=large?BenchDepth:0;
            Bay(room,large,tall);
            switch(room){
                case 0: Diagnostics();break;
                case 1: Nutrition();break;
                case 2: Shower();break;
                case 3: Sleep();break;
                case 4: Solar();break;
                case 5: Play();break;
                case 6: Training();break;
                case 7: Growth();break;
            }
            solid=set.Upload(Rooms[room]);
            lights=fx.Upload(Rooms[room]+" • illumination",180);
        }

        void Bay(int room,bool large,bool tall)
        {
            int hue=Hue[room];
            float add=large?Extension:0;
            // The working surface is flush at zero in every station. Leave
            // space beneath for desks and a dark bevel behind the bottom HUD.
            set.Disk(P(0,-5),189+add,10,Steel,3,Stage,84,true);
            set.Disk(P(0,-12),190+add,4,Gasket,.6f,Solid,84,true);
            set.Disk(P(0,-15.5f),189+add,3,hue,.6f,Lamp,84,true);
            set.Disk(P(0,-23.5f),192+add,13,White,3,Solid,84,true);
            set.Disk(P(0,-34),188+add,8,Dark,2,Solid,72,true);
            set.Disk(P(0,-42),177+add,8,Steel,1,Solid,72,true);
            set.Disk(P(0,-279),174+add,466,Gasket,3,Solid,64,true);

            // Rear glass, lip and rail. Only the rear shell is rendered.
            // In the training room the ceiling is high above the playfield.
            float cap=tall?638:room==6?470:room==7?409:369;
            set.Cowl(190+add,-3,cap,hue,Glass);
            set.Cowl(189+add,0,9,Dark,Solid);
            set.Cowl(188+add,9,11,hue,Lamp);
            set.Cowl(189+add,cap-4,cap+6,hue,Lamp);
            set.Cowl(191+add,cap+6,cap+44,Steel,Fascia);
            set.Cowl(193+add,cap+44,cap+86,Gasket,Solid);
            set.Cowl(194+add,cap+86,cap+257,Dark,Solid);
            for(int side=-1;side<=1;side+=2){
                float x=side*(185+add);
                set.Housing(P(x,cap*.5f,32),21,cap+59,31,Dark,7);
                set.Housing(P(x+3*side,cap*.5f,14),13,cap+36,10,Steel,3);
                set.Housing(P(x-3.5f*side,cap*.5f,13),2.5f,cap-40,4,hue,1,Lamp);
                set.Housing(P(x-1*side,11,21),28,43,40,White,6);
                set.Housing(P(x-1*side,12,-.2f),14,13,4,Gasket,4);
                set.Housing(P(x-1*side,12,-3),8,3,2,hue,1,Lamp);
                set.Housing(P(x-1*side,cap-15,25),27,57,35,Steel,5);
                set.Housing(P(x-1*side,cap-18,7),15,38,5,Dark,3);
                set.Housing(P(x-1*side,cap-22,4),7,19,4,Warm,2,Lamp);
                set.Housing(P(x-1*side,cap-5,4),7,4,4,White,1,Lamp);
                // Vertical emitters inset into the glass on either flank.
                float lamp=side*(large?179:144),wall=large?197:130;
                set.Housing(P(lamp,cap*.5f,wall+8),13,cap-15,11,Dark,5);
                set.Housing(P(lamp,cap*.5f,wall),7,cap-27,6,White,3,Lamp);
                fx.Sprite(P(lamp,cap*.5f,wall-8),26,cap*.67f,hue,Halo,side);
                if(large){
                    // Recessed service sockets at the back of the room.
                    var basePoint=P(side*150,-3,bench+62);
                    set.Disk(basePoint,34,9,Dark,2,Solid,28);
                    set.Disk(basePoint+P(0,2),31,8,Steel,2,Solid,28);
                    set.Disk(basePoint+P(0,4),26,6,hue,1,Lamp,28);
                }
                // Flanking workstations become visible as the viewport widens.
                set.Housing(P(side*(265+add),13,230),144,776,140,Dark,13);
                set.Housing(P(side*(259+add),199,152),82,246,26,Steel,6);
                set.Housing(P(side*(228+add),191,138),8,154,6,Gasket,2);
                set.Housing(P(side*(228+add),205,134),3,109,3,hue,1,Lamp);
                set.Housing(P(side*(335+add),-3,142),228,20,104,Steel,6);
                for(int i=0;i<4;i++){
                    Vector3 basePoint=P(side*(257+add+i*26),7,134);
                    int c=i%2==0?hue:White;
                    float height=46+15*(i%3);
                    set.Disk(basePoint+P(0,height*.5f),8,height,c,2,Solid,9,true);
                    set.Disk(basePoint+P(0,height),9,8,White,1,Solid,9,true);
                }
                for(int i=0;i<4;i++)
                    set.Housing(P(side*(258+add),143+i*8,137),29,4,6,Dark,1);
            }
        }

        // Sealed sample tube with enamel end caps, meniscus and level marks.
        void Cartridge(Vector3 foot,float h,float r,int color)
        {
            set.Disk(foot+P(0,h*.5f),r,h,0x557682,2);
            set.Disk(foot+P(0,h*.39f),r+.34f,h*.59f,color,1.1f);
            set.Disk(foot+P(0,h*.7f),r+.65f,2,color,.35f,Lamp);
            set.Disk(foot+P(0,3),r+1.7f,6,Dark,1);
            set.Disk(foot+P(0,h-3),r+1,7,White,1.7f);
            set.Disk(foot+P(0,h+1),r-.3f,2,Dark,.8f);
            set.Housing(foot+P(-r*.42f,h*.52f,-r),1.3f,h*.69f,1.8f,0xecffff,.45f,Lamp);
            for(int i=0;i<3;i++)
                set.Housing(foot+P(r*.26f,h*.28f+i*5,-r-.2f),i==2?5:3,1.2f,1.7f,White,.5f);
        }

        void Screen(Vector3 center,int color,float signal)
        {
            set.Housing(center,54,47,18,White,6);
            set.Housing(center+P(0,2,-9),49,37,4,Dark,4);
            set.Housing(center+P(0,2,-12),44,31,3,color,3,Monitor,signal);
            for(int i=-1;i<=1;i++)
                set.Housing(center+P(i*10,-19,-9),6,2.2f,2,i==1?Warm:Steel,1,i==1?Lamp:Solid);
            fx.Sprite(center+P(0,0,-17),41,27,color,Halo,signal);
        }

        void Diagnostics()
        {
            Vector3 table=P(146,0,55+bench);
            set.Housing(table+P(0,8),52,16,33,White,4);
            set.Housing(table+P(0,15),46,5,29,Dark,2);
            for(int i=0;i<3;i++)
                Cartridge(table+P((i-1)*15,17),i==1?63:43,5.6f,i==0?Mint:i==1?Blue:Warm);

            Vector3 arm=P(-148,0,58+bench);
            set.Disk(arm+P(0,5),16,10,Steel,2);
            set.Disk(arm+P(0,42),4,77,Dark,1);
            set.Disk(arm+P(0,12),9,6,White);
            set.Tube(2.4f,2.4f,Dark,8,arm+P(-9,5),arm+P(-14,13),arm+P(-15,35),arm+P(-10,52));
            Screen(arm+P(4,71),Mint,0);
            set.Housing(arm+P(0,9,-15),13,3,2,Warm,1,Lamp);
        }

        void Nutrition()
        {
            Vector3 rack=P(-147,0,66+bench);
            set.Housing(rack+P(0,9),52,18,37,White,5);
            set.Housing(rack+P(0,9,-19),32,6,3,Dark,2);
            set.Housing(rack+P(-4,9,-21),18,2,3,Mint,.9f,Lamp);
            Cartridge(rack+P(-10,18),71,8.5f,0xffbf55);
            Cartridge(rack+P(10,18),51,8.5f,0xee7357);
            // A compact nutrient dispenser with an illuminated serving tray.
            Vector3 p=P(146,0,58+bench);
            set.Housing(p+P(0,52,24),47,108,19,Steel,6);
            set.Housing(p+P(0,98),51,19,49,White,6);
            set.Disk(p+P(0,88),17,8,Dark,2);
            set.Disk(p+P(0,82),10,5,Warm,1,Lamp);
            fx.Sprite(p+P(0,76,-15),37,47,Warm,Halo);
            set.Disk(p+P(0,7),26,14,Steel,3);
            set.Disk(p+P(0,14),24,3,White,1);
            set.Oval(p+P(-3,32),15,16,16,0xf3482a);
            set.Oval(p+P(7,32),13,16,14,0xf74831);
            set.Tube(1.8f,1,Dark,8,p+P(0,39),p+P(-2,56));
            set.Oval(p+P(5,53),9,3.8f,4,0x88d751,Solid,12,25);
        }

        void Shower()
        {
            Vector3 basePoint=P(-160,0,58+bench);
            set.Disk(basePoint+P(0,9),11,18,White);
            set.Tube(6,6,Steel,12,basePoint,basePoint+P(0,103),basePoint+P(4,112),
                basePoint+P(12,116),basePoint+P(17,116),basePoint+P(24,111),basePoint+P(25,105));
            set.Disk(basePoint+P(25,102),18,9,White,3);
            set.Disk(basePoint+P(25,97),17,3,Blue,1,Lamp);
            set.Disk(basePoint+P(25,93),15,5,Dark,1);
            for(int i=0;i<18;i++)fx.Sprite(basePoint+P(16+i%5*4,91),1.4f,7,Blue,Drop,i*.383f);
            Vector3 soap=P(146,0,65+bench);
            Cartridge(soap,48,15,Mint);
            set.Disk(soap+P(0,57),4,16,Steel);
            set.Housing(soap+P(-9,66),33,7,11,White,3);
            set.Housing(soap+P(-22,61),6,5,7,Dark);
            for(int i=0;i<22;i++){
                float r=3+(i*29)%8;
                fx.Sprite(P((i%2==0?-1:1)*(121+i*31%47),10+i*59%83,44+bench),r,r,0xbdeefe,Bubble,.617f*i);
            }
        }

        void Sleep()
        {
            Vector3 arm=P(148,0,49+bench);
            set.Disk(arm+P(0,31),6,62,Dark,2);
            Screen(arm+P(-1,81),Lilac,1);
            Vector3 orb=P(-146,0,65+bench);
            set.Disk(orb+P(0,22),20,44,Dark,4);
            set.Disk(orb+P(0,44),24,8,Steel,2);
            set.Disk(orb+P(0,50),20,5,Warm,1,Lamp);
            set.Oval(orb+P(0,56),19,24,19,0xffb36c,Lamp,22);
            fx.Sprite(orb+P(0,59,-25),63,68,Warm,Halo);
            for(int i=0;i<14;i++){
                float r=3+i*7%5;
                fx.Sprite(P((i%2==0?-1:1)*(103+i*23%65),94+i*17%151,47+bench),r,r,0xffdd96,Star,i);
            }
        }

        void Solar()
        {
            // Rail-mounted daylight lamp. The light follows the actual bright
            // area in the game via the sun coordinate passed to the shader.
            for(int i=-1;i<=1;i+=2){
                Vector3 x=P(163*i,0,69+bench);
                set.Disk(x+P(0,42),11,84,Steel,3);
                set.Disk(x+P(0,53),11.5f,44,Dark,1);
                for(int j=0;j<5;j++)
                    set.Disk(x+P(0,37+j*8),11.9f,3,Warm,.5f,Lamp);
                set.Oval(x+P(0,85),10,8,10,0xffd78a,Lamp);
                fx.Sprite(x+P(0,87,-13),35,38,Warm,Halo);
            }
            fx.Sprite(P(0,143,103),108,157,0xffde82,Shaft);
        }

        void Play()
        {
            for(int i=-1;i<=1;i+=2){
                Vector3 p=P(148*i,0,70+bench);
                set.Housing(p+P(0,41),42,84,37,White,7);
                for(int j=0;j<2;j++){
                    Vector3 at=p+P(0,23+j*37,-19);
                    set.Oval(at,16,16,4,Dark,Solid,16);
                    set.Oval(at+P(0,0,-4),11,11,2,j==0?Blue:Warm,Lamp,16);
                    set.Oval(at+P(0,0,-5),9,9,4,Gasket,Solid,16);
                    set.Oval(at+P(0,0,-9),5,5,2,Steel,Solid,12);
                }
            }
        }

        void Training()
        {
            // Keep the trial lane empty for controls, targets and shadows.
            for(int side=-1;side<=1;side+=2)
                for(int i=0;i<9;i++)
                    set.Housing(P(side*169,64+i*34,76),7,4,7,i%4==0?Warm:Steel,1,Lamp);
        }

        void Growth()
        {
            for(int side=-1;side<=1;side+=2){
                // Set the lamps against the back glass, clear of swept wings.
                Vector3 p=P(side*157,0,90);
                set.Disk(p+P(0,15),16,30,White,4);
                set.Disk(p+P(0,110),11,162,Dark,3);
                set.Disk(p+P(0,200),15,26,Steel,4);
                set.Oval(p+P(0,222),8,12,8,Blue,Lamp);
                fx.Sprite(p+P(0,220,-13),38,57,Blue,Halo);
                for(int j=0;j<3;j++)
                    set.Housing(p+P(0,55+j*53,-11),6,40,4,Blue,2,Lamp);
            }
        }
    }
}
