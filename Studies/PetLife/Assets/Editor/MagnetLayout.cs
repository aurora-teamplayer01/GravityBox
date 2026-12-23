using System;
using System.Collections.Generic;
using UnityEngine;

namespace AlienPet.Abyss
{
    // Authoring only. Coordinates in lane mm from the lower left. M01
    // is the first landing, not the starting dock. A field targets one
    // crossing and never changes input, collision radii or grip time.
    static partial class TankLayout
    {
        static Plan MagnetPlan(int room){
            var p=new Plan();
            var poles=new List<TankChamber.Pole>();
            void Bay(int w,int h,int x,int y,int doorX,int doorY,int water=0,int left=0,int right=0){
                p.Width=w;p.Height=h;p.Water=water;p.MinX=left;p.MaxX=right;
                p.Spawn=new(x-w/2,y-300+47);
                p.Exit=new(doorX-w/2,doorY-300);
                p.Normal=doorY==0?Vector3.down:doorY==h?Vector3.up:doorX==0?Vector3.left:Vector3.right;
            }
            void Pad(int x,int y,string kind="rest",bool save=false,int dx=0,int dy=0,int width=206){
                p.Stops.Add(new Stop{Key=$"M{p.Stops.Count+1:D2}",X=x,Y=y,Kind=kind,
                    Save=save,DX=dx,DY=dy,Width=width});
            }
            void Fork(int y,string kind){
                var pad=p.Stops[^1];
                pad.AltX=pad.X;pad.AltY=y;pad.Other=kind;
            }
            void Field(int to,int x,int y,int radius,float peak){
                int i=to-1;
                if(i<1 || i>=p.Stops.Count || (poles.Count>0 && poles[^1].Target>i) ||
                   radius<=0 || peak==0 || Mathf.Abs(peak)>8.4f ||
                   p.Stops[i].Other!=null || p.Stops[i-1].Other!=null)
                    throw new InvalidOperationException($"Invalid field C{room} M{to}");
                poles.Add(new TankChamber.Pole{Target=i,Radius=radius*.001f,
                    Centre=new Vector2(x-p.Width/2,y-300)*.001f,Strength=peak});
            }
            switch(room){
                case 31: // Pole Position
                    Bay(5746,3520,742,170,5746,3102);
                    Pad(1087,350);
                    Pad(1432,470);
                    Pad(1827,415,"power");
                    Pad(2192,530);
                    Pad(2552,665); // M05
                    Pad(2907,520,save:true);
                    Pad(3287,355);
                    Pad(3662,255,"disc");
                    Pad(4007,375);
                    Pad(4402,490,"round"); // M10
                    Pad(4767,630);
                    Pad(5127,845,"lift",dy:100);
                    Pad(5482,1070,save:true);
                    Pad(5102,1300);
                    Pad(4727,1500); // M15
                    Pad(4382,1640);
                    Pad(3987,1470,"timed");
                    Pad(3622,1350);
                    Pad(3262,1475);
                    Pad(2907,1620,save:true); // M20
                    Pad(2527,1800,"cart",dx:-112);
                    Pad(2040,1680);
                    Pad(1695,1530);
                    Pad(1300,1590);
                    Pad(935,1770); // M25
                    Pad(575,1990,"teeth");
                    Pad(220,2220,save:true);
                    Pad(600,2450);
                    Pad(975,2640);
                    Pad(1320,2750); // M30
                    Pad(1715,2560,"key");
                    Pad(2080,2420);
                    Pad(2440,2480);
                    Pad(2795,2650,"lock");
                    Pad(3175,2790,save:true); // M35
                    Pad(3693,2880,width:202);
                    Pad(4231,2870,width:202);
                    Pad(4789,2920,width:202);
                    Pad(5367,3010,"gate",width:202);
                    Field(3,1651,744,292,4.5f);
                    Field(6,2751,894,292,4.5f);
                    Field(10,4189,450,275,3.85f);
                    Field(15,4892,1702,292,4.5f);
                    Field(19,3457,1430,275,3.85f);
                    Field(24,1475,1862,292,4.5f);
                    Field(30,1169,2997,292,4.5f);
                    Field(33,2245,2468,275,3.85f);
                    Field(36,3456,3137,292,4.5f);
                    Field(38,4532,3197,292,4.5f);
                    break;
                case 32: // Push Off
                    Bay(6228,3370,5778,240,198,3370);
                    Pad(5433,420);
                    Pad(5053,285);
                    Pad(4678,235,"power");
                    Pad(4333,380);
                    Pad(3938,505); // M05
                    Pad(3573,640,save:true);
                    Pad(3213,460,"cart",dx:-95);
                    Pad(2763,300);
                    Pad(2383,270);
                    Pad(2008,380,"timed"); // M10
                    Pad(1663,530);
                    Pad(1268,690);
                    Pad(903,910,"lift",dy:124);
                    Pad(543,1140,save:true);
                    Pad(898,1370); // M15
                    Pad(1278,1540,"wedge");
                    Pad(1653,1660);
                    Pad(1998,1510,"slot");
                    Pad(2393,1470);
                    Pad(2758,1630); // M20
                    Pad(3118,1450,"timed");
                    Pad(3473,1370,save:true);
                    Pad(3853,1410);
                    Pad(4228,1600);
                    Pad(4573,1650); // M25
                    Pad(4968,1790,"disc");
                    Pad(5333,2020);
                    Pad(5693,2250,"round");
                    Pad(5338,2480,save:true);
                    Pad(4958,2690); // M30
                    Pad(4583,2840);
                    Pad(4238,2780);
                    Pad(3843,2600,"cart",dx:-105);
                    Pad(3373,2510);
                    Pad(3013,2670); // M35
                    Pad(2658,2840,save:true);
                    Pad(2136,2890,width:202);
                    Pad(1594,2990,width:202);
                    Pad(1032,2920,width:202);
                    Pad(450,3020,"gate",width:202); // M40
                    Field(3,4880,300,288,-4.65f);
                    Field(6,3770,612,288,-4.65f);
                    Field(9,2569,635,282,-3.15f);
                    Field(12,1480,650,288,-4.65f);
                    Field(17,1469,1950,282,-3.15f);
                    Field(20,2560,1590,288,-4.65f);
                    Field(23,3667,1740,282,-3.15f);
                    Field(26,4755,1760,288,-4.65f);
                    Field(32,4406,3160,282,-3.15f);
                    Field(35,3208,2630,288,-4.65f);
                    Field(37,2412,2905,288,-4.65f);
                    Field(39,1309,3305,282,-3.15f);
                    break;
                case 33: // Crosswind
                    Bay(8660,2520,264,145,0,2155);
                    Pad(609,310);
                    Pad(969,510);
                    Pad(1324,660);
                    Pad(1704,750);
                    Pad(2079,555,"disc"); // M05
                    Pad(2424,415);
                    Pad(2819,260,"round");
                    Pad(3184,390,save:true);
                    Pad(3544,530);
                    Pad(3899,720,"crate",dx:105); // M10
                    Pad(4384,840);
                    Pad(4759,745);
                    Pad(5104,615);
                    Pad(5499,555,"timed");
                    Pad(5864,380,save:true); // M15
                    Pad(6224,230,"key");
                    Pad(6579,365);
                    Pad(6959,520,"brush");
                    Pad(7334,705);
                    Pad(7679,905,"lock"); // M20
                    Pad(8074,1125);
                    Pad(8439,1355,save:true);
                    Pad(8063,1580);
                    Pad(7692,1790,"cart",dx:-120);
                    Pad(7176,1920); // M25
                    Pad(6785,1780);
                    Pad(6424,1590);
                    Pad(6013,1430,"timed");
                    Pad(5632,1500,save:true);
                    Pad(5256,1700); // M30
                    Pad(4885,1880);
                    Pad(4489,1920,"wedge");
                    Pad(4098,1840);
                    Pad(3737,1650);
                    Pad(3326,1530,"slot"); // M35
                    Pad(2945,1680,save:true);
                    Pad(2569,1760);
                    Pad(2043,1840,width:202);
                    Pad(1497,1770,width:202);
                    Pad(931,1900,width:202); // M40
                    Pad(345,2010,"gate",width:202);
                    Field(3,1168,887,292,4.5f);
                    Field(6,2255,835,282,-3.15f);
                    Field(9,3349,500,288,-4.65f);
                    Field(12,4556,810,275,3.85f);
                    Field(15,5666,507,288,-4.65f);
                    Field(17,6423,599,292,4.5f);
                    Field(21,7898,1317,292,4.5f);
                    Field(25,7370,2205,282,-3.15f);
                    Field(27,6619,1703,275,3.85f);
                    Field(30,5459,1640,288,-4.65f);
                    Field(33,4271,2182,292,4.5f);
                    Field(36,3131,1955,282,-3.15f);
                    Field(38,2284,2102,292,4.5f);
                    Field(40,1229,1875,288,-4.65f);
                    break;
                case 34: // Coil Tower
                    Bay(5356,4900,1031,150,198,4900);
                    Pad(1376,330);
                    Pad(1771,490);
                    Pad(2136,350,"power");
                    Pad(2496,300);
                    Pad(2851,460); // M05
                    Pad(3231,545,"cart",dx:95);
                    Pad(3701,410,save:true);
                    Pad(4046,590);
                    Pad(4441,810,"lift",dy:115);
                    Pad(4806,1040); // M10
                    Pad(4446,1260,save:true);
                    Pad(4091,1480);
                    Pad(3711,1610,"key");
                    Pad(3336,1470);
                    Pad(2991,1320); // M15
                    Pad(2596,1450,"lock");
                    Pad(2231,1520,save:true);
                    Pad(1871,1620);
                    Pad(1516,1780);
                    Pad(1136,2000,"lift",dy:105); // M20
                    Pad(761,2230);
                    Pad(1106,2460,save:true);
                    Pad(1501,2640,"timed");
                    Pad(1866,2550);
                    Pad(2226,2360); // M25
                    Pad(2581,2450);
                    Pad(2961,2650,"crate",dx:104);
                    Pad(3440,2700,save:true);
                    Pad(3785,2820);
                    Pad(4180,3030); // M30
                    Pad(4545,3250,"lift",dy:126);
                    Pad(4905,3480);
                    Pad(4550,3710);
                    Pad(4170,3920,save:true);
                    Pad(3795,4080); // M35
                    Pad(3450,4170,"timed");
                    Pad(3055,4280);
                    Pad(2690,4370,save:true);
                    Pad(2160,4300,width:196);
                    Pad(1610,4390,width:196); // M40
                    Pad(1040,4470,width:196);
                    Pad(450,4550,"gate",width:196);
                    Field(3,1975,722,292,4.5f);
                    Field(5,2677,730,282,-3.15f);
                    Field(8,3858,540,288,-4.65f);
                    Field(11,4604,1452,292,4.5f);
                    Field(14,3538,1558,275,3.85f);
                    Field(17,2428,1525,288,-4.65f);
                    Field(20,1304,2192,292,4.5f);
                    Field(23,1288,2590,288,-4.65f);
                    Field(26,2407,2755,282,-3.15f);
                    Field(29,3597,2800,288,-4.65f);
                    Field(32,4747,3730,292,4.5f);
                    Field(35,3997,4040,288,-4.65f);
                    Field(37,3248,4575,282,-3.15f);
                    Field(39,2403,4637,292,4.5f);
                    Field(41,1340,4470,288,-4.65f);
                    break;
                case 35: // Split Field
                    Bay(6590,4020,6019,3130,141,0);
                    Pad(5674,3310);
                    Pad(5299,3220);
                    Pad(4954,3080);
                    Pad(4559,3170);
                    Pad(4194,3390,"key"); // M05
                    Fork(3000,"disc");
                    Pad(3834,3510,"pad");
                    Fork(2850,"rest");
                    Pad(3479,3450,"pad");
                    Fork(2880,"rest");
                    Pad(3099,3390,"lock");
                    Fork(3040,"round");
                    Pad(2724,3220);
                    Pad(2379,3160,save:true); // M10
                    Pad(1984,3280);
                    Pad(1619,3140,"timed");
                    Pad(1259,2940);
                    Pad(904,2710);
                    Pad(524,2480,save:true); // M15
                    Pad(899,2250,"cart",dx:90);
                    Pad(1334,2040);
                    Pad(1729,1940);
                    Pad(2094,1860);
                    Pad(2454,1930,save:true); // M20
                    Pad(2809,2080,"wedge");
                    Pad(3189,1940);
                    Pad(3564,1890,"brush");
                    Pad(3909,1980);
                    Pad(4304,2130,"slot"); // M25
                    Pad(4669,2160);
                    Pad(5029,2020,save:true);
                    Pad(5384,1800,"timed");
                    Pad(5764,1570);
                    Pad(6139,1340); // M30
                    Pad(5794,1110);
                    Pad(5399,895,save:true);
                    Pad(5034,720);
                    Pad(4674,540,"crate",dx:-118);
                    Pad(4201,435); // M35
                    Pad(3821,590);
                    Pad(3446,730);
                    Pad(3101,600,"teeth");
                    Pad(2706,465,save:true);
                    Pad(2172,380,width:196); // M40
                    Pad(1618,290,width:196);
                    Pad(1044,205,width:196);
                    Pad(450,180,"gate",width:196);
                    Field(3,5141,3190,288,-4.65f);
                    Field(10,2507,3503,279,4.1f);
                    Field(10,2569,3205,268,-3.45f);
                    Field(12,1816,3228,275,3.85f);
                    Field(14,1077,3175,282,-3.15f);
                    Field(18,1553,2292,292,4.5f);
                    Field(20,2236,2209,274,-3.45f);
                    Field(20,2302,1919,262,3.55f);
                    Field(22,2984,2050,288,-4.65f);
                    Field(26,4530,2458,279,4.1f);
                    Field(26,4468,2160,268,-3.45f);
                    Field(29,5578,2035,282,-3.15f);
                    Field(32,5611,1020,275,3.85f);
                    Field(35,4334,800,279,4.1f);
                    Field(35,4396,502,268,-3.45f);
                    Field(37,3611,962,292,4.5f);
                    Field(39,2941,846,274,-3.45f);
                    Field(39,2875,556,262,3.55f);
                    Field(42,1346,287,288,-4.65f);
                    break;
                case 36: // Tidal Pull
                    Bay(6132,3780,258,640,6132,3385,456,1893,4558);
                    Pad(603,820);
                    Pad(958,955);
                    Pad(1338,820,"power");
                    Pad(1713,730);
                    Pad(2058,540,"air"); // M05
                    Pad(2383,330);
                    Pad(2718,145);
                    Pad(3063,120,"air");
                    Pad(3388,140,"fish");
                    Pad(3723,160); // M10
                    Pad(4068,325,"air");
                    Pad(4393,490,"buoy",dy:115);
                    Pad(4788,670,save:true);
                    Pad(5153,860);
                    Pad(5513,1080,"timed"); // M15
                    Pad(5868,1310);
                    Pad(5488,1540,save:true);
                    Pad(5113,1770,"key");
                    Pad(4768,1880);
                    Pad(4373,1730); // M20
                    Pad(4008,1590,"lock");
                    Pad(3648,1440);
                    Pad(3293,1290,save:true);
                    Pad(2913,1370);
                    Pad(2538,1530,"cart",dx:-118); // M25
                    Pad(2075,1650);
                    Pad(1680,1840);
                    Pad(1315,2020);
                    Pad(955,2200,save:true);
                    Pad(600,2420,"lift",dy:103); // M30
                    Pad(220,2650);
                    Pad(595,2880);
                    Pad(940,3060);
                    Pad(1335,3210,"timed");
                    Pad(1700,3070,save:true); // M35
                    Pad(2060,2910);
                    Pad(2415,2770,"disc");
                    Pad(2795,2920);
                    Pad(3170,3120,"round");
                    Pad(3515,3080,save:true); // M40
                    Pad(4053,2960,width:196);
                    Pad(4611,3010,width:196);
                    Pad(5189,3160,width:196);
                    Pad(5787,3270,"gate",width:196);
                    Field(3,1170,1189,292,4.5f);
                    Field(6,2220,687,232,3.6f);
                    Field(8,2878,154,225,-3.4f);
                    Field(11,3895,494,232,3.6f);
                    Field(14,4955,805,288,-4.65f);
                    Field(18,5315,1673,275,3.85f);
                    Field(20,4526,2118,279,4.1f);
                    Field(20,4588,1820,268,-3.45f);
                    Field(23,3466,1715,282,-3.15f);
                    Field(26,2225,1892,292,4.5f);
                    Field(28,1512,1948,275,3.85f);
                    Field(31,388,2888,292,4.5f);
                    Field(34,1122,3175,288,-4.65f);
                    Field(36,1884,3340,282,-3.15f);
                    Field(38,2649,3158,279,4.1f);
                    Field(38,2587,2860,268,-3.45f);
                    Field(41,3769,3060,288,-4.65f);
                    Field(43,4922,3387,292,4.5f);
                    break;
                case 37: // Reverse Flow
                    Bay(9498,2760,1258,515,0,2322,478,2863,6868);
                    Pad(1603,695);
                    Pad(1968,815);
                    Pad(2328,735,"power");
                    Pad(2683,600);
                    Pad(3028,400,"air"); // M05
                    Pad(3353,195);
                    Pad(3688,140,"fish");
                    Pad(4033,145,"air");
                    Pad(4358,160);
                    Pad(4693,150); // M10
                    Pad(5038,180,"air");
                    Pad(5363,130,"fish");
                    Pad(5698,170);
                    Pad(6043,215,"air");
                    Pad(6368,415); // M15
                    Pad(6703,625,"buoy",dy:125);
                    Pad(7063,805,save:true);
                    Pad(7418,735,"timed");
                    Pad(7798,650);
                    Pad(8173,830); // M20
                    Pad(8518,1040,"disc");
                    Pad(8913,1260);
                    Pad(9278,1490,"round");
                    Pad(8918,1720,save:true);
                    Pad(8563,1940); // M25
                    Pad(8183,2010);
                    Pad(7808,1830,"cart",dx:-106);
                    Pad(7357,1650);
                    Pad(6962,1510);
                    Pad(6597,1620,save:true); // M30
                    Pad(6237,1800,"wedge");
                    Pad(5882,1950);
                    Pad(5502,1760,"brush");
                    Pad(5127,1620);
                    Pad(4782,1470,"slot"); // M35
                    Pad(4387,1630);
                    Pad(4022,1850,save:true);
                    Pad(3662,1990,"timed");
                    Pad(3307,2120);
                    Pad(2927,1940); // M40
                    Pad(2552,1800,save:true);
                    Pad(2010,1910,width:190);
                    Pad(1448,2080,width:190);
                    Pad(866,2170,width:190);
                    Pad(264,2250,"gate",width:190); // M45
                    Field(3,2152,1125,282,-3.15f);
                    Field(6,3178,319,225,-3.4f);
                    Field(9,4195,404,232,3.6f);
                    Field(11,4853,187,225,-3.4f);
                    Field(14,5870,444,232,3.6f);
                    Field(16,6557,822,292,4.5f);
                    Field(19,7612,1042,282,-3.15f);
                    Field(21,8330,975,288,-4.65f);
                    Field(24,9076,1907,292,4.5f);
                    Field(26,8411,2289,274,-3.45f);
                    Field(26,8345,1999,262,3.55f);
                    Field(29,7174,1598,275,3.85f);
                    Field(32,6015,2188,279,4.1f);
                    Field(32,6077,1890,268,-3.45f);
                    Field(34,5292,1992,292,4.5f);
                    Field(36,4580,1900,282,-3.15f);
                    Field(38,3857,1960,288,-4.65f);
                    Field(40,3155,2344,274,-3.45f);
                    Field(40,3089,2054,262,3.55f);
                    Field(42,2259,2157,292,4.5f);
                    Field(44,1172,2165,288,-4.65f);
                    break;
                case 38: // Hot Circuit
                    Bay(5364,4800,4285,145,5364,4358);
                    Pad(3940,325);
                    Pad(3595,440);
                    Pad(3200,265,"power");
                    Pad(2835,400);
                    Pad(2475,540); // M05
                    Pad(2120,680,"fan");
                    Pad(1740,530);
                    Pad(1365,610,"cool",save:true);
                    Pad(1020,805);
                    Pad(625,1030,"jet",dy:130); // M10
                    Pad(260,1260);
                    Pad(620,1490,save:true);
                    Pad(975,1680,"cool");
                    Pad(1355,1820);
                    Pad(1730,1650,save:true); // M15
                    Pad(2075,1430,"wedge");
                    Pad(2470,1320);
                    Pad(2835,1470,"brush");
                    Pad(3195,1600);
                    Pad(3550,1730,"slot"); // M20
                    Pad(3930,1930);
                    Pad(4305,2150,"lift",dy:113);
                    Pad(4650,2380,save:true);
                    Pad(4255,2610);
                    Pad(3890,2800); // M25
                    Pad(3530,2940,"fan");
                    Pad(3175,2780);
                    Pad(2795,2620);
                    Pad(2420,2430,"cool",save:true);
                    Pad(2075,2490); // M30
                    Pad(1680,2670);
                    Pad(1315,2840,"timed");
                    Pad(955,3050);
                    Pad(600,3270,"jet",dy:130);
                    Pad(220,3500,save:true); // M35
                    Pad(595,3730);
                    Pad(940,3950,"cool");
                    Pad(1335,4090,save:true);
                    Pad(1700,3950,"key");
                    Pad(2060,3830); // M40
                    Pad(2415,3990,"lock");
                    Pad(2795,4140,save:true);
                    Pad(3341,4230,width:190);
                    Pad(3907,4110,width:190);
                    Pad(4493,4180,width:190); // M45
                    Pad(5099,4290,"gate",width:190);
                    Field(3,3375,654,292,4.5f);
                    Field(5,2651,820,282,-3.15f);
                    Field(8,1567,610,288,-4.65f);
                    Field(11,457,1250,288,-4.65f);
                    Field(13,801,1935,282,-3.15f);
                    Field(15,1504,2049,274,-3.45f);
                    Field(15,1570,1759,262,3.55f);
                    Field(17,2294,1677,292,4.5f);
                    Field(20,3394,1967,292,4.5f);
                    Field(22,4102,2080,288,-4.65f);
                    Field(25,4028,3018,279,4.1f);
                    Field(25,4090,2720,268,-3.45f);
                    Field(28,2981,3050,282,-3.15f);
                    Field(30,2225,2762,292,4.5f);
                    Field(32,1512,2773,275,3.85f);
                    Field(35,425,3490,288,-4.65f);
                    Field(37,752,3880,288,-4.65f);
                    Field(39,1561,4333,279,4.1f);
                    Field(39,1499,4035,268,-3.45f);
                    Field(41,2222,3928,275,3.85f);
                    Field(43,3090,4487,292,4.5f);
                    Field(45,4185,4185,288,-4.65f);
                    break;
                case 39: // Twin Cores
                    Bay(6906,3820,540,650,6677,3820,512,2165,5510);
                    Pad(885,830);
                    Pad(1265,910);
                    Pad(1640,755,"power");
                    Pad(1985,635);
                    Pad(2330,420,"air"); // M05
                    Pad(2655,205,"fish");
                    Pad(2990,125);
                    Pad(3335,140,"air");
                    Pad(3660,175);
                    Pad(3995,140,"fish"); // M10
                    Pad(4340,130,"air");
                    Pad(4665,210);
                    Pad(5000,430,"air");
                    Pad(5345,620,"buoy",dy:110);
                    Pad(5700,820,save:true); // M15
                    Pad(6080,1040,"timed");
                    Pad(6455,1270);
                    Pad(6110,1500);
                    Pad(5715,1720,save:true);
                    Pad(5350,1930); // M20
                    Pad(4990,2110,"key");
                    Fork(1760,"wedge");
                    Pad(4635,2190,"pad");
                    Fork(1560,"pad");
                    Pad(4255,2100,"pad");
                    Fork(1590,"pad");
                    Pad(3880,2110,"lock");
                    Fork(1720,"slot");
                    Pad(3535,1910); // M25
                    Pad(3140,1750,save:true);
                    Pad(2775,1540);
                    Pad(2415,1670,"cart",dx:-115);
                    Pad(1945,1880);
                    Pad(1565,2020); // M30
                    Pad(1190,2200,save:true);
                    Pad(845,2420,"lift",dy:130);
                    Pad(450,2650);
                    Pad(815,2880);
                    Pad(1175,3100,"disc"); // M35
                    Pad(1530,3220,save:true);
                    Pad(1910,3060,"brush");
                    Pad(2285,2950);
                    Pad(2630,2790,"round");
                    Pad(3025,2930); // M40
                    Pad(3390,3150,"timed");
                    Pad(3750,3260,save:true);
                    Pad(4105,3200);
                    Pad(4655,3130,width:190);
                    Pad(5225,3270,width:190); // M45
                    Pad(5815,3380,width:190);
                    Pad(6425,3470,"gate",width:190);
                    Field(3,1456,1182,282,-3.15f);
                    Field(5,2142,567,288,-4.65f);
                    Field(7,2810,187,225,-3.4f);
                    Field(9,3497,409,232,3.6f);
                    Field(12,4502,422,232,3.6f);
                    Field(14,5194,827,292,4.5f);
                    Field(16,5875,970,288,-4.65f);
                    Field(19,5868,1923,279,4.1f);
                    Field(19,5930,1625,268,-3.45f);
                    Field(26,3375,2144,274,-3.45f);
                    Field(26,3309,1854,262,3.55f);
                    Field(28,2610,1645,288,-4.65f);
                    Field(30,1751,2300,282,-3.15f);
                    Field(32,973,2623,279,4.1f);
                    Field(32,1035,2325,268,-3.45f);
                    Field(34,654,3067,292,4.5f);
                    Field(36,1356,3510,282,-3.15f);
                    Field(39,2442,2910,288,-4.65f);
                    Field(41,3251,3353,279,4.1f);
                    Field(41,3189,3055,268,-3.45f);
                    Field(43,3949,3532,292,4.5f);
                    Field(45,4902,3514,274,-3.45f);
                    Field(45,4968,3224,262,3.55f);
                    Field(47,6105,3465,288,-4.65f);
                    break;
                case 40: // Magnetic Storm
                    Bay(7150,3980,820,665,6733,3980,520,2440,5785);
                    Pad(1165,845);
                    Pad(1525,920);
                    Pad(1880,775,"power");
                    Pad(2260,625);
                    Pad(2605,425,"air"); // M05
                    Pad(2930,215);
                    Pad(3265,130,"fish");
                    Pad(3610,155,"air");
                    Pad(3935,145);
                    Pad(4270,165); // M10
                    Pad(4615,120,"air");
                    Pad(4940,165,"fish");
                    Pad(5275,330,"air");
                    Pad(5620,530,"buoy",dy:130);
                    Pad(5985,750,save:true); // M15
                    Pad(6345,980,"timed");
                    Pad(6700,1210);
                    Pad(6320,1440,save:true);
                    Pad(5945,1640,"fan");
                    Pad(5600,1770); // M20
                    Pad(5205,1600,"cool");
                    Pad(4840,1510);
                    Pad(4480,1630,save:true);
                    Pad(4125,1830);
                    Pad(3745,1990,"disc"); // M25
                    Fork(1650,"key");
                    Pad(3370,2150,"pad");
                    Fork(1510,"rest");
                    Pad(3025,2290,"pad");
                    Fork(1610,"rest");
                    Pad(2630,2200,"round");
                    Fork(1810,"lock");
                    Pad(2265,2020,save:true);
                    Pad(1905,1880,"timed"); // M30
                    Pad(1550,1910);
                    Pad(1170,2100);
                    Pad(795,2320,"jet",dy:112);
                    Pad(450,2550,save:true);
                    Pad(845,2780,"cool"); // M35
                    Pad(1210,3000);
                    Pad(1570,3150);
                    Pad(1925,2980,"key");
                    Pad(2305,2790,save:true);
                    Pad(2680,2920,"brush"); // M40
                    Pad(3025,3090);
                    Pad(3420,3270,"lock");
                    Pad(3785,3360);
                    Pad(4145,3240,save:true);
                    Pad(4699,3300,width:184); // M45
                    Pad(5273,3470,width:184);
                    Pad(5867,3540,width:184);
                    Pad(6481,3630,"gate",width:184);
                    Field(3,1724,1149,292,4.5f);
                    Field(5,2436,875,282,-3.15f);
                    Field(7,3085,194,225,-3.4f);
                    Field(9,3772,402,232,3.6f);
                    Field(11,4430,164,225,-3.4f);
                    Field(13,5107,499,232,3.6f);
                    Field(15,5787,745,288,-4.65f);
                    Field(17,6544,1397,292,4.5f);
                    Field(20,5768,2055,282,-3.15f);
                    Field(22,4978,1868,279,4.1f);
                    Field(22,5040,1570,268,-3.45f);
                    Field(24,4280,2032,292,4.5f);
                    Field(30,2123,2264,274,-3.45f);
                    Field(30,2057,1974,262,3.55f);
                    Field(32,1375,2045,288,-4.65f);
                    Field(34,600,2793,292,4.5f);
                    Field(36,1071,3203,279,4.1f);
                    Field(36,1009,2905,268,-3.45f);
                    Field(38,1751,3415,282,-3.15f);
                    Field(41,2874,3307,292,4.5f);
                    Field(43,3564,3629,274,-3.45f);
                    Field(43,3630,3339,262,3.55f);
                    Field(45,4407,3310,288,-4.65f);
                    Field(46,5008,3687,292,4.5f);
                    Field(47,5574,3855,282,-3.15f);
                    Field(48,6218,3898,279,4.1f);
                    Field(48,6156,3600,268,-3.45f);
                    break;
                default:throw new ArgumentOutOfRangeException(nameof(room));
            }
            p.Fields=poles.ToArray();
            return p;
        }
    }
}
