using System;
using static AlienPet.Abyss.FreeKind;

namespace AlienPet.Abyss
{
    sealed partial class FreePlan
    {
        // Every crossing has a staging face outside the moving envelope.
        // The shutters open in the same clock as the entry side, even when
        // the player chooses the other route or comes back for a seal.
        void TempoExpedition(){
            switch(Number){
                case 41: // Reach the high lip from the rail OR skim beneath it.
                    Bay(Side.Right,4600,1106,1602);
                    Shelf(248,1106,412,true);Shelf(406,548);
                    Shelf(764,894,336);Flight(1200,1368,748,24);
                    Fin(1160,62,674);Chase(1104,114,868);
                    Hot(1540,632);Iris(1810,0,446,-.2f,.78f);
                    Fin(1810,446,1166,Glass);
                    Shelf(2138,1166,446,true);Shelf(2326,505);
                    Traverse(2838,838,0,397,.26f);
                    Fin(3464,982,1720,Glass);Shelf(3260,1140);Rest(3323,529);
                    Crusher(3640,0,618);Fin(3640,618,957);
                    SpringAt(3957,0,306);Hot(3980,1156,270);
                    Vent(4407,38,1630,243);
                    Prize(1722,1544,1);Prize(3077,132);
                    Finish(4416,1720);
                    break;
                case 42: // Forked ascent, outside footholds and a timed updraft.
                    Bay(Side.Up,3290,146,486);
                    Shelf(235,719);Shelf(830,484,318,true);
                    Shelf(474,1240,385,true);Shelf(1890,587);
                    SpringAt(1280,42,428);Disc(1693,975);
                    Vent(1133,630,2732,288);
                    Shelf(700,1612,528);Hatch(1136,1591,344,.39f,.70f);
                    Shelf(1629,1612,642,true);Hot(2163,1255,293);
                    Shelf(2046,2125,377,true);Rest(779,2002);
                    Traverse(1263,2426,553,0,-.36f);
                    Shelf(289,2643);Hot(1716,2866);Shelf(966,3131);
                    Surge(2153,2490,124,1508,.41f);
                    Prize(1146,1319,1);Prize(1287,2771);Finish(2430,3048);
                    break;
                case 43: // Gravity well. Dive through the left crack or surf the spiral to the right.
                    Bay(Side.Down,3320,1572,1960);Shelf(1753,3178,758);
                    Shelf(2144,2670,481);Shelf(1297,2844,368,true);
                    Shelf(321,2759);Hot(1002,2280);Brake(593,2538,393,593);
                    Traverse(1650,2257,255,128,.36f,true);
                    Shelf(368,1862,736);Hatch(990,1841,508,.35f,.63f);
                    Shelf(1660,1862,832,true);
                    Vent(2370,425,3180,218,15);
                    Fin(1236,774,1820,Glass);Iris(1236,320,774,-.4f,.54f);Fin(1236,0,320);
                    Rest(1883,975);Shelf(1645,432);Hot(831,792);
                    Shelf(477,1335,351,true);Disc(638,320,-4);
                    SpringAt(1606,0,334);Lens(1864,1458,544,-22);
                    Prize(962,2062,1);Prize(956,521);Finish(266,0);
                    break;
                case 44: // The ceiling sprint crosses two shafts; recover below the checkerboard.
                    Bay(Side.Right,4150,1420,1928);
                    Shelf(242,1420,400);Shelf(430,652);
                    SpringAt(754,0,293);Fin(1130,62,854);
                    Shelf(1310,1123,328,true);Shelf(1322,435);
                    Flight(1286,1746,1364,0);Hot(2132,1390);
                    Traverse(2181,676,288,104,.7f,true);
                    Fin(2726,0,297,Glass);Iris(2726,297,831,.15f,.56f);
                    Fin(2726,831,1688);Shelf(3187,594);
                    Rest(3204,1296);Shelf(3731,912);Hot(3882,1707,271);
                    Surge(3631,1193,221,1637,.12f);
                    Hatch(3554,1413,334,-.13f,.54f);
                    Prize(1733,1771,1);Prize(2449,1094);Finish(4150,301);
                    break;
                case 45: // Three tempos. Take the pocket between blades or cross both from the belt.
                    Bay(Side.Left,4750,1228,1744);
                    Shelf(252,1228,420);Shelf(449,711,286,true);
                    Roll(X(731),345,616,-3.45f);Shelf(229,345,388);
                    Iris(1283,0,708,0,.58f);Fin(1283,708,1325);
                    Hot(958,1030);Shelf(1596,783,319,true);
                    Chase(1798,204,976);Iris(2343,0,554,-.27f,.50f);
                    Fin(2343,554,1092,Glass);Shelf(2020,1432);
                    Disc(2690,757,4.3f);Rest(2943,1223);
                    Shelf(3247,497,418);Traverse(3582,1177,0,323,.28f);
                    Hot(3957,855);Fin(4204,74,1340);Chase(4072,110,793);
                    Shelf(4443,591,260,true);Vent(4026,984,1792,252);
                    Prize(2028,218,1);Prize(4180,1517);Finish(4750,1477);
                    break;
                case 46: // Water to two dry shafts. Choose the pole vault or a compression slit.
                    Bay(Side.Up,3540,1980,2650,true);
                    Shelf(223,718);Shelf(846,545,308,true);
                    Fin(1208,100,801);Chase(1240,148,715);
                    Shelf(1563,801);SpringAt(2070,42,350);
                    Shelf(2398,685,345);Hot(959,1245);
                    Traverse(1706,1356,300,0,.61f);
                    Shelf(376,1816,752,true);Hatch(1026,1795,548,-.42f,.48f);
                    Shelf(1704,1816,808);Vent(1040,1260,2590,271);
                    Vent(2394,869,2308);Rest(1665,2260);
                    Shelf(516,2380,358);Hot(2196,2638);
                    Fin(1304,2206,3028,Brittle);Shelf(865,3040,392,true);
                    Flight(1845,3190,874,8);
                    Prize(1951,1007,1);Prize(1115,2676);Finish(2710,3237);
                    break;
                case 47: // Three crossings of the pendulum. A dive carries past the first gap.
                    Bay(Side.Down,3470,1454,1830);
                    Shelf(2103,2870,418,true);Shelf(1152,3070);
                    Disc(712,2865,-4.6f);Shelf(277,2473);
                    Shelf(865,2190,785);Hatch(1515,2169,515,-.38f,.55f);
                    Shelf(2250,2190,954,true);
                    Traverse(1700,2570,291,0,.51f);
                    Vent(214,269,2226,194,16);
                    Hot(896,1544);Shelf(1977,1686);Rest(1361,1166);
                    Traverse(537,1010,0,277,-.11f);
                    Fin(1658,63,949);Shelf(2068,960,378,true);
                    Chase(1645,98,1150);Iris(2297,0,508,.6f,.46f);
                    Fin(2297,508,872,Glass);Shelf(2544,1200,276);
                    SpringAt(818,0,329);Brake(1104,593,427,696);
                    Prize(1736,2344,1);Prize(1780,118);Finish(2540,0);
                    break;
                case 48: // Reverse the belt. Sprint over both pins, or wait in the low lee.
                    Bay(Side.Left,4650,1182,1862);
                    Shelf(327,1182,570);Shelf(321,688,348,true);
                    Lens(783,1096,572,17);Roll(X(953),530,650,3.7f);
                    SpringAt(1289,0,370);Shelf(1528,1128,372,true);
                    Fin(1751,64,892);Chase(1704,121,760);
                    Hot(2014,1520);Iris(2268,0,434,-.28f,.48f);
                    Fin(2268,434,1200,Glass);
                    Traverse(2839,1087,219,268,.12f,true);
                    Shelf(2528,459,358);Rest(3241,573);Shelf(3187,1673);
                    Fin(3636,510,1656);Iris(3636,0,510,.25f,.44f);
                    Hot(3961,951);Shelf(4268,1384,315,true);
                    Surge(4087,575,165,875,.5f);Vent(4454,496,2054,182);
                    Prize(2120,1725,1);Prize(3835,283);Finish(4448,2090);
                    break;
                case 49: // The deep bypass. Two bubble refuges separate the headwinds.
                    Bay(Side.Left,4550,1480,2170);
                    Shelf(283,1480,482);Shelf(567,786,370,true);
                    Hot(1065,1219);Fin(1341,412,1577);Iris(1341,0,412,.18f,.46f);
                    Swim(741,893,-6);AirRest(1030,0);AirRest(1706,0);
                    BubbleLift(1889);Vent(1889,Water,1600);
                    Shelf(2226,744);Shelf(1892,1788,364,true);Shelf(2523,1255);
                    Traverse(2924,1100,0,375,.32f);
                    Swim(2717,1154,-7);AirRest(2993,0);Rest(3298,665,324);
                    Iris(3561,0,453,-.23f,.46f);Fin(3561,453,1620,Glass);
                    Hot(4025,964);Shelf(3872,1598,288,true);
                    BubbleLift(4326);Vent(4326,Water,2072);
                    Hatch(4298,1302,418,.09f,.46f);
                    Prize(1818,838,1);Prize(3232,124);Finish(4334,2170);
                    break;
                case 50: // The crown. Finish with a full-width return over the three open shafts.
                    Bay(Side.Up,3480,2305,2996,true);Vent(687,12,883,357);
                    Shelf(194,589,293);Shelf(740,932,784,true);
                    SpringAt(1288,42,337);Iris(1648,42,523,.27f,.43f);
                    Fin(1648,523,1334,Brittle);Fin(1648,1334,1660,Glass);
                    Shelf(1968,730);Traverse(2422,758,0,238,.39f);
                    Shelf(2825,522,291,true);
                    Vent(3065,69,2283,262);Hatch(3047,1443,442,-.28f,.43f);
                    Hot(2543,1415);Shelf(2041,1660,422,true);
                    Rest(2497,2098);Disc(1618,1984,4.25f);
                    // Return across the crown after the climb, even with Power.
                    Shelf(750,2280,1500,true);
                    Shelf(818,1663,382);Shelf(227,1316,346,true);
                    Surge(691,2282,266,1428,.22f);Hatch(704,2466,676,-.37f,.40f);
                    Shelf(185,2487,361);Shelf(1337,2487,590,true);
                    Hot(2492,2812);Shelf(3024,3187,329,true);
                    Traverse(1826,3011,307,119,-.42f,true);
                    Lane(X(1131),Y(2748),1034,201,0,4.92f);
                    Lens(361,3058,541,-22);
                    Prize(3028,1754,1);Prize(978,2946);Finish(338,3480);
                    break;
                default:throw new ArgumentOutOfRangeException(nameof(Number));
            }
        }
    }
}
