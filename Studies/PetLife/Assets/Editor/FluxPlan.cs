using System;
using UnityEngine;
using static AlienPet.Abyss.FreeKind;

namespace AlienPet.Abyss
{
    // Flux Lab. Dimensions in mm, measured from the lower left of the playable pane.
    // A lock can be touched at any time. The routes in FreeReplay are desktop QA only.
    sealed partial class FreePlan
    {
        void Trampoline(int x,int y,int width,float tilt=0,float speed=4.85f)=>
            Unit(Spring,x,y,width,54,angle:tilt,ax:speed);
        void Wheel(int x,int y,int diameter,float spin)=>
            Unit(Rotor,x,y,diameter,diameter,ax:spin);
        void Lane(int x,int y,int length,int width,float angle,float speed=4.7f,float period=0,float phase=0)=>
            Unit(Rail,x,y,length,width,angle,period,phase,speed);
        void Foam(int x,int y,int w,int h,float drag=5)=>
            Unit(Gel,x,y,w,h,ax:drag);

        void DrawFlux(int room){
            switch(room){
                case 31: // Moon Bounce. Dive to the spring to touch the underside in one jump.
                    Room(2300,1730,144,430,1834,1730,view:1200);
                    Deck(213,430,426,Belly);Roll(638,430,424,3.5f);
                    Unit(Slick,625,761,52,560);
                    Trampoline(1060,27,565,0,5.1f);
                    Deck(1090,1234,436,Belly);
                    Unit(Bounce,1572,501,62,531,17);
                    Jet(1894,976,305,1260,-1,16);
                    Deck(2092,670,416);
                    Deck(324,1082,360);
                    Seal(216,388,186,Vector2.down);Seal(1089,1192,204,Vector2.down);
                    Seal(2300,350,205,Vector2.left);
                    Power=Pad(320,430,140);Shield=Pad(317,1082);Beacon=Pad(2148,670);
                    Lasers=new[]{Pad(1430,0,145)};
                    Gems(660,452,1095,830,1933,1464);
                    break;
                case 32: // Spin Cycle. Two opposite rims feed the same rising jet.
                    Room(2290,1840,2117,0,0,1461,view:1180);
                    Wheel(1510,392,266,3.8f);Wheel(736,915,245,-3.9f);
                    Jet(1096,748,305,1370,0,17);
                    Deck(2038,804,504,Belly);
                    Deck(1236,1505,415,Belly);
                    Deck(218,692,436);Trampoline(295,27,402,-4);
                    Unit(Slick,1736,1304,54,639);
                    Seal(1965,762,183,Vector2.down);Seal(1236,1463,178,Vector2.down);
                    Seal(0,250,182,Vector2.right);
                    Power=Pad(1945,0,142);Shield=Pad(2025,804);Beacon=Pad(223,692);
                    Lasers=new[]{Pad(856,0,196)};
                    Bugs=new[]{V(671,42)};Pills=new[]{V(1116,927)};
                    Gems(1420,594,797,1180,332,1413);
                    break;
                case 33: // Sky Rail. Thread the low fins, smash through or bank above the wall.
                    Room(2630,1740,156,0,2630,1482,view:1230);
                    Unit(Slick,583,361,56,605);Unit(Slick,997,303,58,503);
                    Lane(844,101,893,200,0,4.95f);
                    Unit(Brittle,1482,225,46,450);
                    Deck(1482,492,392,Belly);
                    Unit(Glass,1482,752,56,520);
                    Trampoline(2163,22,428,4,5.2f);
                    Deck(2054,1160,427,Belly);
                    Deck(752,970,434);Deck(221,584,442);
                    Lane(1161,1345,900,214,180);
                    Jet(2450,908,237,1071,0,16);
                    Seal(0,1011,177,Vector2.right);Seal(1360,450,149,Vector2.down);
                    Seal(2030,1118,182,Vector2.down);
                    Power=Pad(318,0,127);Shield=Pad(227,584);Beacon=Pad(2124,1160);
                    Lasers=new[]{Pad(751,970,193)};
                    Bugs=new[]{V(1846,44)};Pills=new[]{V(2394,932)};
                    Gems(770,50,2138,710,1130,1335);
                    break;
                case 34: // Soft Landing. Brake a high-speed traverse over a dangerous return lane.
                    Room(2540,1910,153,1255,538,0,view:1220);
                    Deck(246,1255,492);Lane(1015,1313,994,225,0);
                    Foam(1956,1188,536,635,5.6f);
                    Deck(1970,800,380,Belly);Deck(1157,845,426,Belly);
                    Wheel(730,601,207,-4.2f);Drum(1556,506,220);
                    Unit(Glass,1196,255,59,414);
                    Jet(313,770,271,880,0,17);
                    Trampoline(2251,22,435,4,5.2f);
                    Unit(Gate,1507,132,50,264,period:2.5f);
                    Seal(1998,800,180);Seal(1138,803,179,Vector2.down);
                    Seal(2540,360,183,Vector2.left);
                    Power=Pad(323,1255,157);Shield=Pad(1098,845);Beacon=Pad(280,0);
                    Lasers=new[]{Pad(822,0,224),Pad(1770,0,202)};
                    Gems(1193,1323,2354,936,492,539);
                    break;
                case 35: // Double Take. One bank sends you across the room, another back to the ceiling.
                    Room(2630,1980,2424,705,664,1980,view:1230);
                    Deck(2394,705,472,Belly);Roll(1953,705,410,-3.6f);
                    Unit(Gate,1692,918,52,426,period:2.5f);Unit(Slick,1692,1351,52,440);
                    Trampoline(1364,22,480,4,5.15f);
                    Trampoline(478,22,425,-5,5.1f);
                    Unit(Bounce,858,679,56,610,-14);
                    Wheel(1309,1184,257,4.1f);
                    Deck(307,987,366,Belly);Deck(2078,1411,372);
                    Jet(646,1321,245,1038,0,17);
                    Unit(Slick,2035,242,64,378);
                    Seal(2324,663,171,Vector2.down);Seal(2630,1162,165,Vector2.left);
                    Seal(0,531,183,Vector2.right);
                    Power=Pad(2257,705,113);Shield=Pad(2032,1411);Beacon=Pad(312,987);
                    Lasers=new[]{Pad(1752,0,220),Pad(822,0,193)};
                    Bugs=new[]{V(2578,888)};Pills=new[]{V(1088,1267)};
                    Gems(2000,751,1310,788,400,624);
                    break;
                case 36: // Tidal Bore. Coast through the pressure lock. The air pocket is a counter-current refuge.
                    Room(2710,1740,166,604,2710,1108,485,1240);
                    Deck(224,604,448);Deck(1038,701,420,Belly);
                    Unit(Slick,636,423,65,718);
                    Lane(1153,125,884,232,0,4.9f);
                    Unit(Gate,1752,216,61,432,period:2.5f);
                    Unit(Glass,1752,708,61,552);
                    Current(2220,130,811,226,-8,1);
                    Eddy(2339,453,589,21,4);Jet(2456,1052,315,956,0,19);
                    Deck(2046,1280,324);Wheel(1543,1407,222,-3.6f);
                    Foam(1048,1129,491,393);
                    Jet(335,1106,270,796,1,18);
                    Seal(1066,659,176,Vector2.down);Seal(2020,0,176);
                    Seal(0,1380,179,Vector2.right);
                    Power=Pad(341,604,135);Air=Pad(65,604,118);Shield=Pad(1117,701,134);
                    Beacon=Pad(2046,1280);Lasers=new[]{Pad(922,701,144)};
                    Bubbles=new[]{Pad(838,0,197),1};
                    Fishes=new[]{V(2422,161)};Bugs=new[]{V(2671,751)};Pills=new[]{V(2271,897)};
                    Gems(669,33,1474,101,1556,1211);
                    break;
                case 37: // Switchback. Shuttle rail reverses while a shutter cycles at a different rate.
                    Room(2710,1940,2538,0,0,391,view:1200);
                    Deck(2347,707,428,Belly);Deck(1390,646,389);Deck(350,798,435,Belly);
                    Unit(Gate,1660,206,53,412,period:2.5f);
                    Unit(Slick,1660,537,53,250);
                    Lane(1473,132,1368,250,0,4.8f,3.6f,-1.4f);
                    Wheel(698,373,225,-3.9f);
                    Trampoline(308,27,404,0,4.8f);
                    Unit(Brittle,1051,1014,50,560);
                    Unit(Slick,1051,392,50,684);
                    Jet(775,1234,286,1157,0,17);
                    Lane(1607,1559,954,244,-12,4.9f);
                    Well(2310,1191,620,-22,3.6f);
                    Seal(1390,646,167);Seal(2710,1355,167,Vector2.left);
                    Seal(365,756,162,Vector2.down);
                    Power=Pad(2336,0,146);Shield=Pad(2336,707);Beacon=Pad(307,798);
                    Lasers=new[]{Pad(1270,0,166),Pad(1951,0,178)};
                    Bugs=new[]{V(615,43),V(2077,41)};Pills=new[]{V(1498,1603),V(493,1087)};
                    Gems(2143,162,771,1153,2177,1240);
                    break;
                case 38: // Cyclone. Cross the rotating drums, or climb outside and dive into the eye.
                    Room(2360,2340,168,0,1190,2340,view:1210);
                    Deck(311,716,449,Belly);Deck(2028,888,462);
                    Wheel(970,411,233,-4.2f);Wheel(1402,928,244,4.3f);
                    Wheel(935,1470,234,-4.4f);
                    Jet(1189,1212,338,2276,0,16.8f);
                    Trampoline(2005,27,484,0,4.9f);
                    Unit(Slick,608,413,54,718);
                    Unit(Bounce,1738,541,52,522,-9);
                    Deck(1841,1662,425,Belly);
                    Unit(Gate,1390,1885,548,52,period:2.5f);
                    Well(575,1660,587,24,3.4f);
                    Lane(443,1144,537,226,90,4.85f);
                    Foam(1842,2017,351,432);
                    Seal(308,674,160,Vector2.down);Seal(2360,414,184,Vector2.left);
                    Seal(1824,1620,162,Vector2.down);
                    Power=Pad(349,0,141);Shield=Pad(2056,888);Beacon=Pad(1885,1662);
                    Lasers=new[]{Pad(1208,0,272),Pad(320,716,183)};
                    Bugs=new[]{V(871,41),V(2315,1345)};Pills=new[]{V(610,1340),V(1437,2091)};
                    Gems(608,29,1186,1219,1812,2034);
                    break;
                case 39: // Deep Freeze. Two routes through the tide. Leave the fast lane before the slow pool.
                    Room(2930,2100,2663,742,0,1570,584,1250);
                    Deck(2693,742,474);Deck(1620,927,380,Belly);
                    Unit(Slick,2296,476,65,806);
                    Current(2380,148,1024,270,-6,2);Eddy(1837,505,722,-22,2);
                    Unit(Gate,1260,215,54,430,period:2.5f);
                    Unit(Glass,1260,725,54,590);
                    Lane(803,188,522,240,180,4.6f);
                    Jet(402,1127,350,1194,0,18);
                    Foam(577,1539,538,453,5.5f);
                    Deck(824,1110,352);Wheel(1137,1453,209,-3.9f);
                    Lane(1738,1724,812,215,169,4.7f);
                    Unit(Bounce,2338,1212,55,473,16);
                    Trampoline(2821,769,197,0,5.2f);
                    Seal(1680,0,163);Seal(1550,885,202,Vector2.down);
                    Seal(2930,1646,164,Vector2.left);
                    Air=Pad(2516,742,116);Power=Pad(1735,927,117);Shield=Pad(846,0,152);
                    Beacon=Pad(823,1110);Lasers=new[]{Pad(1555,927,204)};
                    Bubbles=new[]{0,Pad(559,0,218)};
                    Fishes=new[]{V(1050,295),V(2448,143)};Bugs=new[]{V(2900,1074)};Pills=new[]{V(694,1819),V(2116,1240)};
                    Gems(2324,53,873,187,1574,1776);
                    break;
                case 40: // Supernova. Collect three faces around the reactor and dive back to a floor outlet.
                    Room(3110,2200,181,651,688,0,455,1260);
                    Deck(229,651,458);Roll(712,651,508,3.5f);
                    Unit(Gate,998,846,52,390,period:2.5f);
                    Unit(Slick,998,1308,52,534);
                    Lane(1539,676,752,207,0,4.85f);
                    Deck(1543,1073,394,Belly);
                    Wheel(2070,942,224,4.2f);
                    Unit(Slick,2204,368,56,607);
                    Current(1447,115,1590,207,-7,2);
                    Unit(Brittle,1049,209,49,418);
                    Eddy(1738,362,583,23,2);
                    // An upwelling feeds the launch shaft. The second, narrower
                    // upwelling is a way to hit the stamp from the sea floor.
                    Current(2400,257,236,395,0,16);
                    Current(2800,281,261,342,0,12);
                    Deck(2853,661,514);Trampoline(2855,688,423,0,5.1f);
                    Jet(2425,1215,285,1516,0,17);
                    Well(1794,1670,791,-27,3.4f);
                    Lane(1112,1937,713,225,180,4.65f);
                    Foam(514,1554,458,618,5.1f);
                    Deck(341,1107,379);
                    Seal(2800,619,184,Vector2.down);Seal(3110,1354,164,Vector2.left);
                    Seal(0,1671,176,Vector2.right);
                    Air=Pad(71,651,126);Power=Pad(364,651,136);Shield=Pad(1577,1073,140);
                    Beacon=Pad(313,1107);
                    Lasers=new[]{Pad(1409,1073,122),Pad(2542,0,156)};
                    Bubbles=new[]{Pad(1335,0,226),Pad(2000,0,212)};
                    Fishes=new[]{V(1573,235),V(2979,250)};Bugs=new[]{V(3067,961),V(95,43)};
                    Pills=new[]{V(2594,1605),V(595,1140)};
                    Gems(1173,111,2802,1482,1626,1640);
                    break;
                default:throw new ArgumentOutOfRangeException(nameof(room));
            }
        }
    }
}
