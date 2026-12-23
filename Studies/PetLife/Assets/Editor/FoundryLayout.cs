using System;
using System.Collections.Generic;
using UnityEngine;

namespace AlienPet.Abyss
{
    // Fixed authoring data only. Neither the gesture pilot nor the plan JSON
    // is packaged with the player. Pad coordinates are mm from bottom left.
    static partial class TankLayout
    {
        sealed class Plan
        {
            public int Width,Height,Water,MinX,MaxX;
            public Vector2 Spawn,Exit;
            public Vector3 Normal;
            public readonly List<Stop> Stops=new();
            public TankChamber.Pole[] Fields;
        }
        sealed class Stop
        {
            public string Key,Kind,Other;
            public int X,Y,DX,DY,AltX,AltY,Width;
            public bool Save;
        }
        static Plan Blueprint(int room){
            if(room>=31)return MagnetPlan(room);
            var p=new Plan();
            void Bay(int w,int h,int launchX,int launchY,int doorX,int doorY,int water=0,int min=0,int max=0){
                p.Width=w;p.Height=h;p.Water=water;p.MinX=min;p.MaxX=max;
                p.Spawn=new(launchX-w/2,launchY-300+47);
                p.Exit=new(doorX-w/2,doorY-300);
                p.Normal=doorY==0?Vector3.down:doorY==h?Vector3.up:doorX==0?Vector3.left:Vector3.right;
            }
            void Step(string key,int x,int y,string kind="rest",bool save=false,int dx=0,int dy=0,int width=206){
                p.Stops.Add(new Stop{Key=key,X=x,Y=y,Kind=kind,Save=save,DX=dx,DY=dy,Width=width});
            }
            void Other(int x,int y,string kind){
                var s=p.Stops[^1];s.AltX=x;s.AltY=y;s.Other=kind;
            }
            switch(room){
                case 21: // Keyling
                    Bay(5560,2900,180,130,0,1940);
                    Step("01",525,310,"rest");
                    Step("12",870,505,"rest");
                    Step("22",1215,500,"power");
                    Step("31",1560,325,"rest");
                    Step("41",1905,380,"rest");
                    Step("52",2250,570,"key");
                    Step("63",2595,800,"rest",save:true);
                    Step("74",2940,1010,"teeth");
                    Step("85",3285,1240,"rest");
                    Step("95",3630,1380,"rest");
                    Other(3570,925,"pad");
                    Step("a4",3975,1360,"rest");
                    Other(3900,680,"rest");
                    Step("b4",4290,1335,"lock");
                    Other(4260,850,"pad");
                    Step("c5",4600,1095,"rest");
                    Step("d5",4940,1325,"rest",save:true);
                    Step("c6",4590,1550,"lift",dy:130);
                    Step("b7",4298,1970,"rest");
                    Step("a7",3936,2080,"rest");
                    Step("97",3574,1980,"rest");
                    Step("87",3212,1950,"slope");
                    Step("77",2850,2050,"rest",save:true);
                    Step("67",2488,2200,"rest");
                    Step("58",2126,2340,"rest");
                    Step("48",1764,2250,"pad");
                    Step("38",1402,2160,"rest");
                    Step("27",1040,1990,"rest");
                    Step("17",678,1830,"gate");
                    Step("07",316,1860,"rest");
                    break;
                case 22: // Doorstop
                    Bay(6080,2950,5830,1040,4580,0);
                    Step("f1",5475,870,"rest");
                    Step("e2",5120,1060,"rest");
                    Step("d2",4765,1220,"power");
                    Step("c1",4410,1060,"rest");
                    Step("b1",4055,1040,"pad");
                    Step("a2",3700,1220,"rest");
                    Step("93",3345,1380,"wedge",save:true);
                    Step("84",2990,1580,"rest");
                    Step("74",2635,1690,"teeth");
                    Step("65",2280,1720,"rest");
                    Other(2270,1970,"crate");
                    Step("55",1925,1660,"slot");
                    Other(1920,2185,"rest");
                    Step("44",1570,1510,"rest");
                    Other(1570,1910,"pad");
                    Step("34",1215,1360,"rest");
                    Step("24",860,1200,"rest",save:true);
                    Step("13",505,980,"lift",dy:-90);
                    Step("12",150,730,"rest");
                    Step("22",490,535,"rest");
                    Step("32",830,370,"pad");
                    Step("42",1170,275,"rest");
                    Step("52",1510,395,"rest");
                    Step("62",1850,470,"slope");
                    Step("72",2190,310,"rest",save:true);
                    Step("82",2530,155,"rest");
                    Step("91",2870,260,"pad");
                    Step("a0",3210,360,"rest");
                    Step("b0",3550,235,"rest");
                    Step("c0",3890,160,"gate");
                    Step("d0",4230,220,"rest");
                    break;
                case 23: // Sunken Lock
                    Bay(6050,2450,200,950,6050,1420,442,90,3090);
                    Step("04",545,1130,"rest");
                    Step("15",890,1350,"power");
                    Step("25",1235,1380,"rest");
                    Step("34",1580,1150,"rest");
                    // The return shelf runs over the float fork. Leave
                    // clearance for the rising arc at both tide extremes,
                    // including a launch from the near lip of the float.
                    Step("44",1925,1160,"key");
                    Step("54",2270,1310,"rest");
                    Step("64",2615,1080,"rest",save:true);
                    Step("53",2275,905,"rest");
                    Step("42",1920,650,"lock");
                    Step("32",1570,492,"rest");
                    Step("22",1220,509,"air");
                    Step("12",870,482,"rest");
                    Step("11",515,300,"valve");
                    Step("21",180,150,"air",save:true);
                    Step("31",505,116,"rest");
                    Step("41",855,120,"fish");
                    Step("51",1205,135,"air");
                    Step("61",1555,155,"air");
                    Step("71",1905,147,"rest");
                    Step("82",2255,180,"buoy",save:true,dy:85);
                    Other(2255,425,"float");
                    Step("93",2605,270,"crate",dx:83);
                    Other(2605,644,"rest");
                    Step("a4",2980,505,"pad",save:true);
                    Step("b5",3350,745,"rest");
                    Step("c6",3740,990,"pad");
                    Step("d6",4140,1150,"rest");
                    Step("e5",4530,1340,"rest");
                    Step("f4",4920,1090,"gate");
                    Step("g4",5310,1250,"rest");
                    Step("h4",5710,1300,"rest");
                    break;
                case 24: // Overprint
                    Bay(5920,2810,5680,125,5430,2810);
                    Step("e1",5324,320,"rest");
                    Step("d1",4968,410,"disc");
                    Step("c2",4612,575,"rest");
                    Step("b2",4256,555,"rest");
                    Step("a1",3900,360,"round");
                    Step("92",3544,435,"rest");
                    Step("83",3188,650,"wedge",save:true);
                    Step("73",2832,590,"rest");
                    Step("63",2476,435,"brush");
                    Step("52",2120,325,"rest");
                    Step("42",1764,260,"slot");
                    Step("32",1408,225,"rest");
                    Step("21",1052,145,"lift",dy:90);
                    Step("11",696,310,"rest");
                    Step("02",340,530,"rest",save:true);
                    Step("13",625,735,"rest");
                    Step("24",972,950,"key");
                    Step("35",1319,1170,"rest");
                    Step("45",1666,1090,"brush");
                    Step("55",2013,1070,"rest");
                    Step("65",2360,1260,"lock");
                    Step("76",2707,1480,"rest");
                    Step("86",3054,1600,"rest",save:true);
                    Step("96",3401,1780,"lift",dy:180);
                    Step("a6",3748,1950,"rest");
                    Step("b5",4095,1730,"rest");
                    Step("c5",4442,1740,"pad");
                    Step("d6",4789,1940,"rest");
                    Step("e7",5136,2170,"gate");
                    Step("f8",5483,2390,"rest");
                    break;
                case 25: // The Blink
                    Bay(6220,3050,195,150,6220,2010);
                    Step("12",547,315,"rest");
                    Step("22",899,490,"crate",dx:92);
                    Step("33",1251,700,"rest");
                    Step("43",1603,680,"pulley");
                    Step("52",1955,480,"rest");
                    Step("62",2307,365,"timed");
                    Step("73",2659,575,"rest");
                    Step("84",3011,810,"key",save:true);
                    Step("75",2670,1040,"rest");
                    Step("65",2328,1220,"rest");
                    Step("55",1986,1220,"teeth");
                    Other(1980,1490,"crate");
                    Step("45",1644,1310,"iris");
                    Other(1640,1720,"rest");
                    Step("35",1302,1250,"rest");
                    Other(1300,1490,"pad");
                    Step("25",960,1210,"rest");
                    Step("15",618,1260,"valve");
                    Step("06",276,1490,"rest",save:true);
                    Step("17",611,1730,"rest");
                    Step("27",967,1860,"buoy",dy:90);
                    Step("37",1323,2100,"rest");
                    Step("47",1679,2080,"rest");
                    Step("57",2035,1980,"pad");
                    Step("67",2391,2100,"rest");
                    Step("77",2747,2250,"lift",dy:110);
                    Step("87",3103,2410,"rest",save:true);
                    Step("97",3459,2430,"rest");
                    Step("a6",3815,2210,"teeth");
                    Step("b6",4171,2080,"rest");
                    Step("c5",4527,1840,"timed");
                    Step("d4",4883,1640,"rest");
                    Step("e4",5239,1570,"rest");
                    Step("f5",5595,1760,"gate");
                    Step("g6",5951,1940,"rest");
                    break;
                case 26: // Hot Pulse
                    Bay(6890,2580,6030,1150,6890,1850);
                    Step("f2",5666,960,"power");
                    Step("e1",5302,770,"rest");
                    Step("d1",4938,730,"pad");
                    Step("c2",4574,930,"rest");
                    Step("b3",4210,1130,"fan");
                    Step("a3",3846,1280,"rest");
                    Step("93",3482,1020,"cool",save:true);
                    Step("82",3118,790,"rest");
                    Step("72",2754,550,"pad");
                    Step("61",2390,315,"rest");
                    Step("51",2026,200,"fan");
                    Step("41",1662,300,"rest");
                    Step("32",1298,485,"cool");
                    Step("22",934,640,"rest");
                    Step("12",570,710,"valve");
                    Step("03",200,920,"rest",save:true);
                    Step("14",555,1130,"lift",dy:100);
                    Step("24",950,1270,"rest");
                    Step("34",1370,1390,"fan");
                    Step("45",1980,1400,"rest");
                    Step("55",2335,1470,"cool");
                    Step("65",2690,1370,"rest");
                    Step("75",3045,1490,"pad");
                    Step("85",3400,1700,"rest",save:true);
                    Step("95",3755,1850,"lift",dy:125);
                    Step("a6",4110,1960,"rest");
                    Step("b6",4465,1890,"rest");
                    Step("c6",4820,1660,"slope");
                    Step("d5",5175,1480,"rest");
                    Step("e5",5530,1660,"rest");
                    Step("f6",5885,1820,"valve");
                    Step("g7",6240,1890,"gate");
                    Step("h7",6595,1840,"rest");
                    break;
                case 27: // Updraft
                    Bay(6760,2880,200,124,0,1540);
                    Step("21",557,192,"power");
                    Step("32",914,395,"rest");
                    Step("42",1271,420,"valve");
                    Step("51",1628,265,"rest");
                    Step("61",1985,198,"rest");
                    Step("72",2342,360,"jet",dy:92);
                    Step("82",2699,570,"rest",save:true);
                    Step("93",3056,800,"timed");
                    Step("a4",3413,1020,"rest");
                    Step("b5",3770,1250,"cool");
                    Step("c5",4127,1300,"rest");
                    Step("d4",4484,1100,"valve");
                    Step("e3",4841,882,"rest");
                    Step("f3",5198,715,"jet",dy:110);
                    Step("g4",5555,910,"rest");
                    Step("h5",5912,1110,"timed");
                    Step("h6",6269,1350,"rest",save:true);
                    Step("g7",5915,1570,"pad");
                    Step("f7",5568,1665,"rest");
                    Step("e6",5221,1540,"cool");
                    Step("d6",4874,1650,"rest");
                    Step("c7",4527,1860,"jet",dy:110);
                    Step("b8",4180,2090,"rest");
                    Step("a8",3833,2200,"valve");
                    Step("98",3486,2260,"rest",save:true);
                    Step("88",3139,2160,"rest");
                    Step("77",2792,2010,"fan");
                    Step("67",2445,1990,"rest");
                    Step("57",2098,1870,"cool");
                    Step("46",1751,1700,"rest");
                    Step("36",1404,1580,"rest");
                    Step("25",1057,1430,"pad");
                    Step("15",710,1370,"gate");
                    Step("05",363,1450,"rest");
                    break;
                case 28: // Lockstep
                    Bay(6750,2600,6380,150,6750,1010);
                    Step("g1",6020,355,"rest");
                    Step("f1",5660,400,"power");
                    Step("e2",5300,585,"rest");
                    Step("d2",4940,580,"wedge");
                    Step("c1",4580,400,"rest");
                    Step("b1",4220,180,"cart",dx:-98);
                    Step("a2",3860,305,"rest");
                    Step("92",3500,490,"slot",save:true);
                    Step("82",3140,510,"rest");
                    Step("73",2780,535,"key");
                    Step("63",2420,430,"rest");
                    Step("52",2060,270,"brush");
                    Step("42",1700,185,"rest");
                    Step("32",1340,130,"lock");
                    Step("21",980,270,"rest");
                    Step("11",620,432,"pad");
                    Step("02",260,624,"rest",save:true);
                    Step("13",604,850,"cart",dx:115);
                    Step("24",957,1070,"rest");
                    Step("34",1310,1160,"fan");
                    Step("45",1663,1310,"rest");
                    Step("55",2016,1290,"cool");
                    Step("65",2369,1340,"rest");
                    Step("75",2722,1560,"fan");
                    Step("86",3075,1730,"rest");
                    Step("96",3428,1900,"pad",save:true);
                    Step("a6",3781,1875,"rest");
                    Step("b5",4134,1680,"cart",dx:102);
                    Step("c5",4487,1580,"rest");
                    Step("d6",4840,1740,"valve");
                    Step("e7",5193,1960,"rest");
                    Step("f7",5546,1840,"rest");
                    Step("g6",5899,1640,"gate");
                    Step("h5",6252,1420,"rest");
                    Step("i4",6605,1200,"rest");
                    break;
                case 29: // Dry Dock
                    Bay(8160,2610,180,1950,7890,0,460,330,3100);
                    Step("15",525,1920,"power");
                    Step("24",870,1810,"rest");
                    Step("34",1215,1610,"valve");
                    Step("44",1560,1480,"rest");
                    Step("53",1905,1350,"air");
                    Step("62",2250,1210,"rest");
                    Step("72",2595,1110,"buoy",dx:50);
                    Step("82",3010,465,"air",save:true);
                    Step("71",2695,130,"rest");
                    Step("61",2265,213,"fish");
                    Step("51",1932,126,"air");
                    Step("41",1599,163,"air");
                    Step("31",1266,174,"rest");
                    Step("21",933,195,"valve");
                    Step("12",600,370,"crate",save:true,dx:96);
                    Step("23",919,545,"rest");
                    Step("33",1253,606,"buoy",save:true,dy:120);
                    Step("43",1587,755,"rest");
                    Step("54",1840,681,"cart",dx:70);
                    Step("64",2200,605,"rest");
                    Step("74",2480,553,"crate",dx:64);
                    Step("84",2795,735,"rest");
                    Step("95",3225,602,"cool");
                    Step("a5",3591,695,"rest");
                    Step("b4",3925,895,"fan");
                    Step("c4",4259,1110,"rest",save:true);
                    Step("d4",4593,1320,"slot");
                    Step("e5",4927,1520,"rest");
                    Step("f5",5261,1640,"fan");
                    Step("g6",5595,1470,"rest");
                    Step("h5",5929,1250,"cool");
                    Step("i4",6263,1040,"rest");
                    Step("j3",6597,820,"valve");
                    Step("k2",6931,595,"rest");
                    Step("k1",7265,365,"gate");
                    Step("k0",7599,180,"rest");
                    break;
                case 30: // Break Quarantine
                    Bay(8210,3320,172,165,2100,3320,730,3500,6550);
                    Step("12",520,375,"rest");
                    Step("22",868,511,"power");
                    Step("32",1216,450,"rest");
                    Step("43",1564,660,"crate",dx:100);
                    Step("53",1912,620,"rest");
                    Step("62",2260,405,"pulley");
                    Step("72",2608,420,"rest");
                    Step("83",2956,635,"timed");
                    Step("94",3304,850,"rest",save:true);
                    Step("a3",3652,630,"rest");
                    Other(3650,1070,"rest");
                    Step("b2",4000,430,"air");
                    Other(4000,1290,"wedge");
                    Step("c1",4348,205,"rest");
                    Other(4350,1410,"rest");
                    Step("d1",4696,120,"fish");
                    Other(4700,1420,"slot");
                    Step("e1",5044,130,"air");
                    Other(5050,1270,"rest");
                    Step("f2",5392,195,"rest");
                    Other(5400,1190,"key");
                    Step("g3",5740,383,"buoy",save:true);
                    Other(5750,1330,"brush");
                    Step("h4",6088,615,"rest");
                    Other(6100,1510,"rest");
                    Step("i4",6436,835,"valve");
                    Other(6450,1310,"lock");
                    Step("j4",6784,1055,"rest",save:true);
                    Step("k5",7132,1250,"valve");
                    Step("l6",7480,1460,"jet",dy:120);
                    Step("l7",7828,1690,"rest");
                    Step("k8",7473,1930,"timed");
                    Step("j8",7127,2130,"rest");
                    Step("i7",6781,2250,"cool");
                    Step("h7",6435,2080,"rest");
                    Step("g8",6089,2140,"valve");
                    Step("f8",5743,2350,"rest",save:true);
                    Step("e8",5397,2460,"rest");
                    Step("d7",5051,2360,"fan");
                    Step("c7",4705,2180,"rest");
                    Step("b8",4359,2290,"cool");
                    Step("a8",4013,2510,"rest");
                    Step("98",3667,2530,"rest");
                    Step("87",3321,2420,"pad");
                    Step("77",2975,2510,"rest");
                    Step("68",2629,2720,"gate");
                    Step("59",2283,2930,"rest");
                    break;
                default:throw new ArgumentOutOfRangeException(nameof(room));
            }
            // The last four jumps are all in open air, beyond any fork.
            // Keep the original vertical profile and the final shot to the
            // outlet. Lengthen the shell at that end, never scale a collider.
            ExtendFinish(p,410+12*(room-21));
            return p;
        }

        static void ExtendFinish(Plan plan,int firstGap){
            int end=plan.Stops.Count-1;
            int sign=plan.Stops[end].X>plan.Stops[end-1].X?1:-1;
            int original=plan.Stops[end].X;
            for(int i=0;i<4;i++){
                var source=plan.Stops[end-4+i];
                var next=plan.Stops[end-3+i];
                int gap=firstGap+20*i;
                next.X=source.X+source.DX+sign*gap;
            }
            int added=sign*(plan.Stops[end].X-original);
            plan.Width+=added;
            // Spawn and exit are already relative to the middle of the
            // shell. All deck and water coordinates start at the left wall.
            plan.Spawn.x-=sign*added/2;
            plan.Exit.x+=sign*added/2;
            if(sign>0)return;
            foreach(var stop in plan.Stops){
                stop.X+=added;
                if(stop.Other!=null)stop.AltX+=added;
            }
            plan.MinX+=added;
            plan.MaxX+=added;
        }

        static string Instruction(string kind)=>kind switch {
            "key"=>"Land on the key press","disc"=>"Print a disc","wedge"=>"Print a wedge",
            "slot"=>"Fit into the notch","round"=>"Match the round socket","lock"=>"Fit the key",
            "iris"=>"Watch the eye blink","power"=>"Turn on the circuit","timed"=>"Jump before the stripes fade",
            "brush"=>"Slip past the wiper","teeth"=>"Clear the teeth","cool"=>"Cool down here",
            "air"=>"Rest in the air pocket","fan"=>"Wait for the vent to cool","jet"=>"Ride the steam",
            "crate"=>"Shift the cargo","cart"=>"Catch the shuttle","lift"=>"Ride the lift",
            "valve"=>"Turn the valve","buoy"=>"Ride the float","pulley"=>"Release the weight",
            "fish"=>"Watch the fish","gate"=>"Open the exit","slope"=>"Cross the slick lip",
            _=>"Jump to the lit ledge"
        };

        static void InstallFoundry(Plan b,GlassCircuit circuit,TankChamber tank,List<TankChamber.Mark> marks,
            Func<int,int,int,string,bool,bool,int,int> deck, Action<int,int,int,float,int,bool> move){
            tank.Poles=b.Fields;
            tank.OutletY=(int)b.Normal.y;
            if(b.Normal.y!=0){
                circuit.Leaf.size=new(circuit.Height,.024f,.14f);
                circuit.Leaf.center=(Vector3)circuit.Door+b.Normal*.011f;
            }
            if(b.Water>0){
                tank.Water=(b.Water-300)*.001f;
                tank.WetMin=(b.MinX-b.Width/2)*.001f;
                tank.WetMax=(b.MaxX-b.Width/2)*.001f;
            }
            tank.AltPoints=new Vector2[b.Stops.Count];
            tank.AltKinds=new string[b.Stops.Count];
            deck((int)b.Spawn.x+b.Width/2,(int)b.Spawn.y+300-47,220,null,false,false,44);
            foreach(var s in b.Stops){
                int k=marks.Count;
                bool moving=s.DX!=0 || s.DY!=0;
                int car=deck(s.X,s.Y,s.Width,Instruction(s.Kind),moving,s.Save||s.Kind=="air",s.Kind=="crate"?92:42);
                var m=marks[k];
                m.Key=s.Key;m.Kind=s.Kind;m.Amber=s.Kind=="timed";
                marks[k]=m;
                if(moving)move(car,s.DX,s.DY,.68f,k+1,false);
                if(s.Other!=null){
                    deck(s.AltX,s.AltY,s.Width,null,false,false,42);
                    tank.AltPoints[k]=new Vector2(s.AltX-b.Width/2,s.AltY-300)*.001f;
                    tank.AltKinds[k]=s.Other;
                }
            }
        }
    }
}
