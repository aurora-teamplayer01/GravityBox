using System;
using UnityEngine;
using static AlienPet.Abyss.FreeKind;

namespace AlienPet.Abyss
{
    // The third glass wing. Positions are millimetres measured from the
    // bottom-left of the chamber. Only the three seals control the exit.
    sealed partial class FreePlan
    {
        void Roll(int x,int top,int width,float speed)=>Unit(Belt,x,top-24,width,48,ax:speed);
        void Drum(int x,int y,int diameter)=>Unit(Pin,x,y,diameter,diameter);
        void Well(int x,int y,int diameter,float pull,float period=0,float phase=0)
            =>Unit(Pole,x,y,diameter,diameter,period:period,phase:phase,ax:pull);
        void Eddy(int x,int y,int diameter,float spin,float lift)
            =>Unit(Vortex,x,y,diameter,diameter,ax:spin,ay:lift);

        void DrawStorm(int room){
            switch(room){
                case 21: // Slipstream. The express lane ducks two fins, then drops into the far bowl.
                    Room(2070,1550,142,342,0,1080,view:1150);
                    Deck(201,342,402);Roll(800,342,796,3.2f);
                    Unit(Slick,610,585,50,368);Unit(Slick,1030,541,54,286);
                    Deck(1476,582,444,Belly);Deck(751,914,360);
                    Jet(1845,652,278,1080,0,17);
                    Jet(1290,1045,758,226,-13,3);
                    Deck(1030,1324,300,Belly);Deck(238,770,316);
                    Seal(2070,211,207,Vector2.left);Seal(1478,540,205,Vector2.down);Seal(760,914,199);
                    Power=Pad(320,342,132);Beacon=Pad(1470,582);
                    Shield=Pad(242,0);Lasers=new[]{Pad(953,0,307)};
                    Gems(831,380,1772,476,1370,1057);
                    break;
                case 22: // Pinwheel. Climb a pinball chute or bank in from the side.
                    Room(1880,1730,1720,0,838,1730,view:1140);
                    Drum(1186,242,246);Drum(719,561,230);Drum(1131,934,205);
                    Unit(Bounce,535,338,54,527,-9);
                    Jet(934,735,440,1306,1,16);
                    Deck(295,724,421,Belly);Deck(1540,670,354);
                    Deck(1489,1260,423,Belly);Deck(418,1153,330);
                    Seal(1493,1218,198,Vector2.down);Seal(0,891,184,Vector2.right);Seal(302,724,179);
                    Power=Pad(1548,0,132);Shield=Pad(1520,670);Beacon=Pad(428,1153);
                    Lasers=new[]{Pad(917,0,225)};Bugs=new[]{V(201,41)};Pills=new[]{V(1452,1111)};
                    Gems(1237,493,908,1151,431,1342);
                    break;
                case 23: // Gravity Hook. Dip below the repeller or hook around the attractive lens.
                    Room(2220,1490,162,0,2220,1200,view:1180);
                    Unit(Slick,485,349,60,594);Jet(641,94,480,186,12,2);
                    Well(1092,333,638,25);Well(1432,1091,731,-23);
                    Deck(1093,871,494,Belly);Deck(1798,515,385);
                    Unit(Brittle,1576,202,42,404);Unit(Glass,1576,531,42,254);
                    Deck(406,907,425);Jet(268,552,210,510,-1,16);
                    Seal(1073,829,166,Vector2.down);Seal(2220,314,180,Vector2.left);Seal(406,907,183);
                    Power=Pad(327,0,132);Shield=Pad(1810,515);Beacon=Pad(1090,871);
                    Lasers=new[]{Pad(1898,0,236)};Bugs=new[]{V(851,43)};Pills=new[]{V(1990,672)};
                    Gems(668,43,1420,1101,2085,235);
                    break;
                case 24: // Whirlpool. The right side of the eddy lifts out of the pool.
                    Room(2200,1530,2022,584,0,452,510,1190);
                    Deck(2001,584,398);Deck(570,823,420,Belly);
                    Deck(1376,1134,374);Unit(Slick,821,326,64,510);
                    Eddy(1250,405,800,22,4);
                    Current(542,116,765,222,-6,1);
                    Jet(1610,817,258,567,1,18);
                    Drum(298,449,175);Deck(266,1174,298);
                    Seal(1078,0,184);Seal(577,781,177,Vector2.down);Seal(2200,1061,202,Vector2.left);
                    Air=Pad(1894,584,117);Shield=Pad(2145,584,99);Power=Pad(264,1174,141);Beacon=Pad(1370,1134);
                    Lasers=new[]{Pad(565,823,206)};Fishes=new[]{V(1820,161)};
                    Gems(847,37,1456,590,873,1121);
                    break;
                case 25: // Counterflow. Two opposed belts. Travel the upper one in reverse on the ceiling.
                    Room(2350,1590,159,403,503,1590,view:1210);
                    Deck(197,403,394);Roll(786,403,784,3.45f);
                    Unit(Gate,926,578,50,350,0,2.5f,-.11f);Unit(Slick,926,867,50,228);
                    Unit(Brittle,1500,309,40,618);
                    Deck(2131,492,438,Belly);
                    Jet(1770,775,259,1172,0,19);
                    Roll(1363,1067,714,-3.25f);Deck(637,1067,420,Belly);
                    Drum(384,793,186);Unit(Bounce,2216,1061,55,482,12);
                    Seal(2006,450,169,Vector2.down);Seal(610,1025,218,Vector2.down);Seal(2350,1441,174,Vector2.left);
                    Power=Pad(318,403,132);Shield=Pad(2096,492);Beacon=Pad(647,1067);
                    Lasers=new[]{Pad(1297,0,300),Pad(435,0,242)};
                    Bugs=new[]{V(860,51)};Pills=new[]{V(1985,899)};
                    Gems(1291,420,1480,1156,323,1322);
                    break;
                case 26: // Undertow. A submerged shutter feeds an outgoing rip current. Air bypass above.
                    Room(2430,1620,170,594,2430,445,493,1210);
                    Deck(190,594,380);Deck(1036,779,418,Belly);Deck(2088,990,448);
                    Unit(Gate,696,206,56,412,0,2.5f);Unit(Glass,696,636,56,448);
                    Unit(Slick,1514,397,62,648);Current(1025,123,809,226,8,1);
                    Eddy(1820,374,688,-23,4);
                    Drum(2054,472,190);
                    Jet(1416,1108,245,690,-3,20);Deck(448,1207,344);
                    Unit(Bounce,1739,1214,46,349,-18);
                    Seal(1035,737,171,Vector2.down);Seal(1874,0,187);Seal(0,1344,176,Vector2.right);
                    Air=Pad(85,594,126);Power=Pad(292,594,124);Shield=Pad(449,1207);Beacon=Pad(2024,990);
                    Lasers=new[]{Pad(1077,779,185)};Fishes=new[]{V(434,204),V(2187,138)};
                    Bugs=new[]{V(2236,1033)};Pills=new[]{V(2110,747)};
                    Gems(923,128,1531,46,1255,1458);
                    break;
                case 27: // Polarity. Two oscillating fields are half a cycle apart.
                    Room(2480,1780,2292,0,0,1219,view:1190);
                    Well(1802,385,734,27,3.4f);Well(1030,586,752,-27,3.4f);
                    Deck(1310,1033,406,Belly);Deck(2191,765,397);
                    Unit(Slick,1427,308,58,507);
                    Unit(Gate,667,185,52,370,0,2.5f);Unit(Glass,667,608,52,476);
                    Unit(Bounce,327,556,52,474,14);Jet(485,841,237,1103,-1,18);
                    Drum(1709,1179,213);Deck(794,1328,296);
                    Jet(1666,1480,710,203,12,3,3.4f);
                    Seal(1260,991,168,Vector2.down);Seal(0,259,170,Vector2.right);Seal(2480,1423,162,Vector2.left);
                    Power=Pad(2124,0,130);Shield=Pad(2221,765);Beacon=Pad(794,1328);
                    Lasers=new[]{Pad(1140,0,230),Pad(1356,1033,178)};
                    Bugs=new[]{V(802,55),V(176,46)};Pills=new[]{V(331,1005),V(1219,785)};
                    Gems(1794,390,473,333,1959,1511);
                    break;
                case 28: // Bank Run. A low acceleration tunnel feeds the tall pinball shaft.
                    Room(2560,1880,148,292,1684,1880,view:1190);
                    Deck(185,292,370);Roll(730,292,720,3.55f);
                    Unit(Slick,614,537,64,382);Unit(Slick,978,590,70,487);
                    Unit(Brittle,1220,277,44,554);
                    Drum(1622,194,214);Drum(1985,613,238);Drum(1481,1025,190);
                    Unit(Bounce,1253,849,50,531,-13);Unit(Bounce,2124,1138,48,531,14);
                    Jet(1747,939,467,1397,0,18);
                    Deck(2324,455,298,Belly);Deck(755,1000,436,Belly);Deck(371,1460,334);
                    Unit(Gate,1013,1321,48,422,0,2.5f);Jet(682,1591,803,205,13,2,2.5f);
                    Seal(2311,413,171,Vector2.down);Seal(739,958,164,Vector2.down);Seal(0,1589,154,Vector2.right);
                    Power=Pad(299,292,121);Shield=Pad(2323,455);Beacon=Pad(367,1460);
                    Lasers=new[]{Pad(809,1000,201),Pad(1797,0,196)};
                    Bugs=new[]{V(159,42),V(1075,46)};Pills=new[]{V(2287,809),V(416,1176)};
                    Gems(812,335,1643,793,535,1604);
                    break;
                case 29: // Maelstrom. Two flooded pockets spin in opposite directions.
                    Room(2700,1890,2500,706,2700,1583,620,1250);
                    Deck(2490,706,420);Deck(1351,1006,447,Belly);
                    Eddy(1850,458,846,23,3);Eddy(702,478,822,-21,4);
                    Current(1375,127,860,238,-7,1);
                    Unit(Slick,1250,384,74,613);Unit(Gate,2133,239,53,478,0,2.5f);
                    Unit(Glass,2133,705,53,454);
                    Drum(284,727,214);Deck(665,1291,369);
                    Jet(967,1121,216,971,1,18);
                    Well(1593,1461,711,24,3.4f);Unit(Bounce,2079,1341,48,440,-16);
                    Deck(2395,1165,341);
                    Seal(1816,0,154);Seal(0,423,168,Vector2.right);Seal(1350,964,157,Vector2.down);
                    Air=Pad(2384,706,136);Shield=Pad(2644,706,105);Power=Pad(663,1291);Beacon=Pad(2389,1165);
                    Lasers=new[]{Pad(1311,1006,217)};Fishes=new[]{V(474,164),V(1533,244)};
                    Bugs=new[]{V(785,1337)};Pills=new[]{V(1824,1087)};
                    Bubbles=new[]{Pad(645,0,268),0};
                    Gems(1251,45,417,932,1843,1621);
                    break;
                case 30: // Storm Core. Three different faces around a tall return shaft.
                    Room(2830,2040,164,555,621,2040,431,1250);
                    Deck(200,555,400);Roll(757,555,714,3.6f);
                    Unit(Gate,961,730,50,350,0,2.5f);Unit(Slick,961,1085,50,360);
                    Unit(Brittle,542,190,44,380);Current(984,118,795,215,7,2);
                    Deck(1379,790,390,Belly);Current(1294,218,194,422,0,18);
                    Eddy(1641,374,721,23,3);
                    Unit(Slick,2059,388,74,624);
                    Jet(2394,1034,376,1419,0,19);
                    Drum(2245,755,215);Drum(2642,1171,216);
                    Unit(Bounce,2020,1111,57,429,-14);
                    Well(1622,1615,780,-28,3.4f);
                    Deck(1022,1536,328);Deck(2680,1543,300);
                    Deck(349,1075,353);Jet(671,1350,278,1049,-2,18);
                    Unit(Gate,939,1788,54,504,0,2.5f,-.16f);
                    Seal(1304,748,184,Vector2.down);Seal(1831,0,153);Seal(2830,1792,156,Vector2.left);
                    Power=Pad(314,555,129);Air=Pad(68,555,114);Shield=Pad(344,1075);Beacon=Pad(2672,1543);
                    Lasers=new[]{Pad(1386,790,193),Pad(1023,1536,185)};
                    Fishes=new[]{V(906,197),V(2480,180)};Bugs=new[]{V(2244,46),V(1518,837)};
                    Pills=new[]{V(681,1082),V(2595,923)};
                    Bubbles=new[]{Pad(838,0,243),1};
                    Gems(986,131,2398,920,1567,1537);
                    break;
                default: throw new ArgumentOutOfRangeException(nameof(room));
            }
        }
    }
}
