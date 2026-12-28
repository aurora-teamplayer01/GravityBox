using System;
using UnityEngine;
using static AlienPet.Abyss.FreeKind;

namespace AlienPet.Abyss
{
    // Tempo Lab. Motion is continuous even before the first jump. Distances in
    // mm, phase in seconds, positive phase leads the reference mechanism.
    sealed partial class FreePlan
    {
        void Puck(int x,int y,int d,int dx,int dy,float period,float phase=0,bool orbit=false){
            Unit(orbit?Orbit:Shuttle,x,y,d,d,period:period,phase:phase);
            Units[^1].Travel=new Vector2(dx,dy)*.001f;
        }
        void Fan(int x,int y,int w,int h,int dx,int dy,float ax,float ay,float period,float phase=0){
            Unit(Sweep,x,y,w,h,period:period,phase:phase,ax:ax,ay:ay);
            Units[^1].Travel=new Vector2(dx,dy)*.001f;
        }
        void Beat(int x,int y,int w,int h,float window,float phase=0,float period=2.5f){
            Unit(Gate,x,y,w,h,period:period,phase:phase);
            Units[^1].Window=window;
        }

        void DrawTempo(int room){
            switch(room){
                case 41: // Turnstile. Wait in the saddle or skim under the travelling bumper.
                    Room(2340,1720,148,0,2340,1360,view:1200);
                    Deck(212,748,424);
                    Unit(Slick,663,369,54,616);
                    Beat(976,231,58,462,.88f);
                    Unit(Glass,976,1091,58,1258);
                    Lane(1176,111,312,210,0,4.5f);
                    Puck(1510,682,246,0,414,2.5f,.63f);
                    Jet(1818,760,252,1396,0,17);
                    Deck(2144,804,392,Belly);
                    Seal(0,382,204,Vector2.right);Seal(2090,0,193);
                    Seal(2123,762,208,Vector2.down);
                    Power=Pad(316,0,140);Shield=Pad(211,748);Beacon=Pad(2149,804);
                    Lasers=new[]{Pad(1256,0,174)};
                    Gems(669,39,1503,394,1820,1274);
                    break;
                case 42: // Cross Traffic. Two opposite strokes leave a diagonal lane through the hatch.
                    Room(2430,1990,2278,0,436,1990,view:1210);
                    Puck(1190,486,232,534,0,2.5f,.81f);
                    Puck(1190,1494,232,-507,0,2.5f,.45f);
                    Jet(1192,942,304,1818,0,17);
                    Deck(445,1000,890,Belly);Deck(1955,1000,950,Belly);
                    Beat(1185,979,590,42,.81f);
                    Trampoline(479,27,300);
                    Deck(2137,1500,406);
                    Seal(2430,386,198,Vector2.left);Seal(338,958,200,Vector2.down);
                    Seal(0,1364,190,Vector2.right);
                    Power=Pad(2112,0,139);Shield=Pad(797,0);Beacon=Pad(1922,1000);
                    Lasers=new[]{Pad(680,1000,174)};Bugs=new[]{V(1646,44)};Pills=new[]{V(1165,914)};
                    Gems(899,474,1374,1118,1680,1767);
                    break;
                case 43: // Flywheel. A returning wheel changes the bank into a catch under the lid.
                    Room(2500,1930,169,498,1851,0,view:1200);
                    Deck(212,498,424,Belly); Roll(655,498,462,3.25f);
                    Unit(Slick,629,864,54,612);
                    Puck(1394,932,254,249,394,2.5f,.19f,true);
                    Trampoline(1212,27,582);
                    Deck(1270,1760,550,Belly);
                    Unit(Glass,2014,1218,54,1424);
                    Beat(2014,253,54,506,.74f,-.22f);
                    Jet(2236,824,240,1514,0,16);
                    Deck(188,1300,376);Unit(Bounce,547,1480,54,358,-18);
                    Seal(181,456,186,Vector2.down);Seal(1310,1718,250,Vector2.down);
                    Seal(2500,976,193,Vector2.left);
                    Power=Pad(333,498,131);Shield=Pad(200,1300);Beacon=Pad(1607,0,136);
                    Lasers=new[]{Pad(668,0,196)};Bugs=new[]{V(2455,245)};Pills=new[]{V(2197,1655)};
                    Gems(615,530,1596,1336,2287,449);
                    break;
                case 44: // High Window. Catch a rising wind just as it crosses the only skylight.
                    Room(2510,2080,175,0,2510,1664,view:1210);
                    Fan(1140,939,363,1828,520,0,0,20,3.2f,.58f);
                    Deck(422,1132,844,Belly);Deck(1954,1132,1112,Belly);
                    Beat(1121,1111,554,42,.69f,period:3.2f);
                    Unit(Slick,534,423,64,724);
                    Trampoline(2160,27,370,0,5.3f);
                    Puck(1878,1607,245,0,210,3.2f,.41f);
                    Deck(215,1614,430);
                    Seal(0,461,187,Vector2.right);Seal(2168,1090,208,Vector2.down);
                    Seal(249,1614,192);
                    Power=Pad(341,0,140);Shield=Pad(1836,0);Beacon=Pad(1532,1132);
                    Lasers=new[]{Pad(671,1132,185),Pad(1427,0,190)};
                    Gems(540,35,1123,1166,1872,1878);
                    break;
                case 45: // Double Clutch. Pair the fast lane with staggered jaws or climb to the weak panel.
                    Room(2770,1890,2622,0,0,1490,view:1220);
                    Beat(1950,220,52,440,.64f);Beat(1110,220,52,440,.64f,-.22f);
                    Unit(Glass,1950,1165,52,1450);
                    Unit(Slick,1110,867,52,854);Unit(Brittle,1110,1592,52,596);
                    Lane(1524,193,724,242,180,4.9f);
                    Puck(1536,1026,228,0,407,2.5f,1.07f);
                    Deck(2217,809,482,Belly);Trampoline(2185,27,315);
                    Jet(664,874,262,1650,0,17);
                    Deck(213,883,426);
                    Seal(2212,767,201,Vector2.down);Seal(1521,0,202);
                    Seal(0,388,197,Vector2.right);
                    Power=Pad(2450,0,136);Shield=Pad(2231,809);Beacon=Pad(213,883);
                    Lasers=new[]{Pad(879,0,177)};Bugs=new[]{V(189,44)};Pills=new[]{V(693,807)};
                    Gems(1672,1145,1299,101,656,1548);
                    break;
                case 46: // Tide Lock. Flooded sluice with a fresh-air shelf on each side.
                    Room(2710,1910,182,578,2350,1910,417,1220);
                    Deck(242,578,484,Belly);
                    Beat(1080,209,58,418,.61f);Unit(Glass,1080,1164,58,1492);
                    Current(1275,151,845,234,8,1);
                    Puck(1782,624,231,0,365,2.5f,.56f);
                    Current(2134,230,342,437,0,16);Jet(2134,1066,313,1340,0,16);
                    Deck(2529,756,362);Deck(1322,1190,420,Belly);
                    Unit(Bounce,2463,1312,58,355,18);
                    Seal(254,536,202,Vector2.down);Seal(1470,0,198);
                    Seal(2710,1080,186,Vector2.left);
                    Air=Pad(68,578,121);Power=Pad(349,578,141);Shield=Pad(1373,1190);Beacon=Pad(2532,756);
                    Bubbles=new[]{Pad(764,0,188),1};Lasers=new[]{Pad(1231,1190,118)};
                    Fishes=new[]{V(2350,159)};Bugs=new[]{V(2673,1473)};Pills=new[]{V(1909,1503)};
                    Gems(991,180,1814,440,2318,1683);
                    break;
                case 47: // Counterweight. One side drops as the other rises. Swap lanes under the bridge.
                    Room(2730,2170,155,873,1684,0,view:1230);
                    Deck(244,873,488,Belly);Deck(2487,873,486,Belly);
                    Puck(815,996,246,0,617,2.5f);Puck(1915,996,246,0,-617,2.5f);
                    Trampoline(819,27,387,0,5.45f);Trampoline(2033,27,387,0,5.45f);
                    Deck(1365,1518,486,Belly);
                    Beat(1365,650,56,632,.57f);Unit(Slick,1365,1221,56,510);
                    Unit(Glass,1365,167,56,334);
                    Jet(276,1396,297,985,0,15);Jet(2472,1407,327,1015,0,15);
                    Seal(0,433,196,Vector2.right);Seal(1233,1476,172,Vector2.down);
                    Seal(2730,1734,177,Vector2.left);
                    Power=Pad(327,873,143);Shield=Pad(263,0);Beacon=Pad(2454,873);
                    Lasers=new[]{Pad(1119,0,149),Pad(2410,0,144)};
                    Gems(857,873,1364,658,2018,1420);
                    break;
                case 48: // Overdrive. A low belt feeds a two-beat sprint. Break back through the high divider.
                    Room(3030,2090,159,424,0,1620,view:1250);
                    Deck(215,424,430,Belly);Roll(662,424,464,3.6f);
                    Unit(Slick,651,801,58,631);
                    Beat(934,598,52,348,.49f);Beat(1823,598,52,348,.49f,-.19f);
                    Unit(Glass,934,212,52,424);Unit(Glass,1823,212,52,424);
                    Lane(1389,494,779,172,0,5.1f);
                    Deck(1379,390,836);
                    Unit(Slick,934,1161,52,778);Unit(Brittle,934,1820,52,540);
                    Unit(Glass,1823,1130,52,716);
                    Puck(1372,1128,206,146,296,2.5f,.38f,true);
                    Well(2076,960,679,-23,2.5f,.64f);
                    Trampoline(2216,27,423,0,5.5f);
                    Fan(2662,1007,322,1940,157,0,0,18,2.5f,.6f);
                    Deck(2737,1432,586,Belly);
                    Lane(1774,1794,1136,232,180,4.9f);Deck(272,1182,544);
                    Seal(0,841,191,Vector2.right);Seal(3030,494,193,Vector2.left);
                    Seal(2732,1390,213,Vector2.down);
                    Power=Pad(337,424,135);Shield=Pad(142,1182);Beacon=Pad(2567,1432);
                    Lasers=new[]{Pad(2540,0,144),Pad(2818,1432,151)};
                    Bugs=new[]{V(1900,49),V(2976,1805)};Pills=new[]{V(2420,764),V(1138,1821)};
                    Gems(653,461,1467,705,2594,1861);
                    break;
                case 49: // Undertow Express. Swim left through two staggered locks, then release into the travelling jet.
                    Room(3040,2170,2852,622,0,1718,461,1250);
                    Deck(2797,622,486,Belly);
                    Beat(2254,218,58,436,.45f);Beat(1344,218,58,436,.45f,-.38f);
                    Unit(Glass,2254,1303,58,1734);Unit(Slick,1344,847,58,822);
                    Current(1844,148,1000,244,-9,1);
                    Puck(1701,1078,225,0,646,2.5f,.87f);
                    Current(711,217,354,406,0,14);
                    Fan(625,1150,354,1453,302,0,0,20,2.5f,.2f);
                    Deck(205,960,410,Belly);Deck(2081,1357,286);
                    Unit(Slick,1027,481,66,840);
                    Puck(1016,1745,221,303,155,2.5f,-.52f,true);
                    Seal(2772,580,216,Vector2.down);Seal(1886,0,195);
                    Seal(0,464,207,Vector2.right);
                    Power=Pad(2684,622,137);Air=Pad(2967,622,112);Shield=Pad(2077,1357);
                    Beacon=Pad(225,960);Bubbles=new[]{1,Pad(2466,0,178),Pad(804,0,222)};
                    Lasers=new[]{Pad(173,0,155)};Fishes=new[]{V(1520,315),V(557,139)};
                    Bugs=new[]{V(44,1227)};Pills=new[]{V(813,1593)};
                    Gems(2117,292,1023,38,1402,1851);
                    break;
                case 50: // Midnight Run. A timed launch, a dive, then a choice of two routes up the last shaft.
                    Room(3280,2310,183,706,2675,2310,416,1280);
                    Deck(294,706,440,Belly);Roll(746,706,464,3.5f);
                    Unit(Slick,717,1033,51,541);
                    Beat(1008,899,60,386,.40f);Unit(Glass,1008,385,60,642);
                    Unit(Glass,1008,1701,60,1218);
                    // A missed take-off has a return slit below the starting chute.
                    // A lifting current leads back towards the door or the hanging seal.
                    Current(1204,220,270,407,0,15);
                    Jet(1193,1074,233,1322,0,16);
                    Current(1559,220,227,405,0,17);
                    Jet(1559,787,227,723,0,17);
                    Lane(1899,783,280,178,0,4.8f);
                    Deck(1558,1252,570,Belly);
                    Puck(1572,1748,245,237,216,2.5f,.27f,true);
                    Unit(Slick,1411,306,53,498);
                    Beat(2106,198,62,396,.39f,-.51f);
                    Unit(Slick,2106,1353,62,1914);
                    Current(1944,127,552,226,9,1);
                    Puck(2498,751,216,0,463,2.5f,-.37f);
                    Current(2820,232,336,439,0,16);
                    Fan(2830,1288,303,1740,201,0,0,18,2.5f,.39f);
                    Deck(3091,825,378);Deck(2297,1541,320);Deck(3110,1541,340);
                    Beat(2699,1520,484,42,.36f,.23f);
                    Unit(Bounce,3054,1986,53,342,17);
                    Seal(0,1166,191,Vector2.right);Seal(1571,1210,188,Vector2.down);
                    Seal(3280,463,186,Vector2.left);
                    Power=Pad(336,706,126);Air=Pad(458,706,90);Shield=Pad(1416,1252);
                    Beacon=Pad(3085,825);Bubbles=new[]{Pad(1702,0,198),Pad(2380,0,229)};
                    Lasers=new[]{Pad(1746,1252,141),Pad(2287,1541,138)};
                    Fishes=new[]{V(863,189),V(2687,168)};Bugs=new[]{V(3240,1854)};
                    Pills=new[]{V(1612,865),V(2849,1777)};
                    Gems(724,741,1409,34,2643,1511);
                    break;
                default:throw new ArgumentOutOfRangeException(nameof(room));
            }

        }

        // Conservative bound over all phases, including a fully closed shutter.
        // A fast bumper must never be able to scissor a pet against a hard edge.
        void CheckTempoTracks(float apertureHeight){
            Vector2 Extent(FreeUnit u){
                float a=u.Angle*Mathf.Deg2Rad,c=Mathf.Abs(Mathf.Cos(a)),s=Mathf.Abs(Mathf.Sin(a));
                return new Vector2(c*u.Size.x+s*u.Size.y,s*u.Size.x+c*u.Size.y)*.5f+
                    new Vector2(Mathf.Abs(u.Travel.x),Mathf.Abs(u.Travel.y));
            }
            var rim=new Vector2(.020f,apertureHeight*.5f+.0125f);
            if(Normal.y!=0)rim=new Vector2(rim.y,rim.x);
            float edge=float.PositiveInfinity;
            foreach(var u in Units){
                if(u.Kind is Wind or Pole or Vortex or Rail or Gel or Sweep)continue;
                var offset=u.Centre-Exit;
                var half=Extent(u)+rim;
                float gap=Mathf.Max(Mathf.Abs(offset.x)-half.x,Mathf.Abs(offset.y)-half.y);
                if(gap<.06f)throw new InvalidOperationException($"C{Number} {u.Kind} too close to outlet");
                edge=Mathf.Min(edge,gap);
            }
            float clearance=float.PositiveInfinity;
            foreach(var mover in Units){
                if(mover.Kind is not (Orbit or Shuttle))continue;
                Vector2 bounds=Extent(mover);
                var lo=mover.Centre-bounds-V(0,0);var hi=V(Width,Height)-mover.Centre-bounds;
                clearance=Mathf.Min(clearance,lo.x,lo.y,hi.x,hi.y);
                foreach(var u in Units){
                    if(u==mover || u.Kind is Wind or Pole or Vortex or Rail or Gel or Sweep)continue;
                    Vector2 delta=u.Centre-mover.Centre,ext=bounds+Extent(u);
                    float gap=new Vector2(Mathf.Max(0,Mathf.Abs(delta.x)-ext.x),
                        Mathf.Max(0,Mathf.Abs(delta.y)-ext.y)).magnitude;
                    if(gap<.11999f)throw new InvalidOperationException($"C{Number} {mover.Kind} / {u.Kind} gap {gap*1000:F1} mm");
                    clearance=Mathf.Min(clearance,gap);
                }
            }
            if(clearance<.11999f)throw new InvalidOperationException($"C{Number} bumper clearance {clearance*1000:F1} mm");
            Debug.Log($"PET_TEMPO C{Number} swept_gap_mm={clearance*1000:F1} rim_gap_mm={edge*1000:F1}");
        }
    }
}
