using System;
using UnityEngine;
using static AlienPet.Abyss.FreeKind;

namespace AlienPet.Abyss
{
    // The approach, its three independently addressable seals and the new
    // crossing share one continuous glass shell. No warp or second load.
    // New coordinates use a local ruler in mm, increasing away from the seam.
    sealed partial class FreePlan
    {
        int ox,oy,dir;
        enum Side { Right, Left, Up, Down }
        int X(int x)=>ox+dir*x;
        int Y(int y)=>oy+y;
        void Bay(Side side,int length,int low,int high,bool reverse=false){
            int w=Width,h=Height;
            bool horizontal=side==Side.Left || side==Side.Right;
            int dx=side==Side.Left?length:0,dy=side==Side.Down?length:0;
            if(horizontal)Width+=length;else Height+=length;
            if(dy>0 && Water!=0)throw new InvalidOperationException("Do not raise a tank floor");
            var shift=new Vector2((dx+w/2-Width/2)*.001f,dy*.001f);
            Start+=shift;
            foreach(var u in Units)u.Centre+=shift;
            for(int i=0;i<Flows.Count;i++){var row=Flows[i];row.Centre+=shift;Flows[i]=row;}
            for(int i=0;i<Pads.Count;i++){var row=Pads[i];row.x+=dx;row.y+=dy;Pads[i]=row;}
            void Shift(Vector2[] a){for(int i=0;i<a.Length;i++)a[i]+=shift;}
            Shift(Bugs);Shift(Fishes);Shift(Stars);Shift(Pills);
            dir=(side==Side.Left || reverse)?-1:1;
            ox=side==Side.Left?length:side==Side.Right?w:reverse?w:0;
            oy=side==Side.Up?h:0;
            if(horizontal){
                if(low>0)Unit(Glass,X(21),low/2,42,low);
                if(high<h)Unit(Glass,X(21),(h+high)/2,42,h-high);
            }else{
                int seam=side==Side.Up?h+42:length;
                Deck(low/2,seam,low,Belly);Deck((w+high)/2,seam,w-high,Belly);
            }
        }
        void Finish(int x,int y){
            int a=X(x),b=Y(y);
            if(a!=0 && a!=Width && b!=0 && b!=Height)throw new InvalidOperationException("Internal outlet");
            Exit=V(a,b);
            Normal=a==0?Vector2.left:a==Width?Vector2.right:b==0?Vector2.down:Vector2.up;
        }
        void Shelf(int x,int y,int width=302,bool cling=false)=>Deck(X(x),Y(y),width,cling?Belly:Glass);
        void Rest(int x,int y,int width=344){
            Shelf(x,y,width,true);
            var pad=Pads[Beacon];pad.x=X(x);pad.y=Y(y);pad.width=158;Pads[Beacon]=pad;
        }
        void Hot(int x,int y,int width=294){
            Shelf(x,y,width);
            Array.Resize(ref Lasers,Lasers.Length+1);
            Lasers[^1]=Pad(X(x),Y(y),Math.Min(180,width-48));
        }
        void AirRest(int x,int y){
            Array.Resize(ref Bubbles,Bubbles.Length+1);
            Bubbles[^1]=Pad(X(x),Y(y),214);
        }
        void Prize(int x,int y,int index=2)=>Stars[index]=V(X(x),Y(y));
        void Fin(int x,int bottom,int top,FreeKind kind=Slick)=>Unit(kind,X(x),Y((bottom+top)/2),48,top-bottom);
        void Iris(int x,int bottom,int top,float phase,float window=.70f)=>
            Beat(X(x),Y((bottom+top)/2),48,top-bottom,window,phase);
        void Hatch(int x,int y,int width,float phase,float window=.68f)=>Beat(X(x),Y(y),width,42,window,phase);
        void Vent(int x,int bottom,int top,int width=245,float force=17)=>Jet(X(x),Y((bottom+top)/2),width,top-bottom,0,force);
        void Chase(int x,int y,int distance,int speed=5)=>Lane(X(x),Y(y),distance,186,dir==1?0:180,speed);
        void Flight(int x,int y,int length,int angle)=>Lane(X(x),Y(y),length,236,dir==1?angle:180-angle,4.75f);
        void Disc(int x,int y,float spin=4)=>Wheel(X(x),Y(y),204,spin*dir);
        void Traverse(int x,int y,int dx,int dy,float phase=0,bool loop=false)=>
            Puck(X(x),Y(y),184,dx*dir,dy,2.5f,phase,loop);
        void Surge(int x,int y,int dx,int length,float phase)=>
            Fan(X(x),Y(y),280,length,dx*dir,0,0,18,2.5f,phase);
        void SpringAt(int x,int y,int width=328,float tilt=0)=>Trampoline(X(x),Y(y+27),width,tilt*dir,5.1f);
        void Crusher(int x,int y,int height)=>Fin(x,y,y+height,Brittle);
        void Brake(int x,int y,int w,int h)=>Foam(X(x),Y(y),w,h);
        void Lens(int x,int y,int size,float push)=>Well(X(x),Y(y),size,push);
        void Swim(int x,int w,float current,int y=144)=>Current(X(x),Y(y),w,270,current*dir,0);
        void BubbleLift(int x)=>Current(X(x),Water/2,246,Water,0,17);
        void Expedition(){
            switch(Number){
                // Storm Core. Slide along the new roof under two blades or
                // climb the hanging plate to bank through the high opening.
                case 30:
                    Bay(Side.Up,810,400,840);
                    Shelf(184,330,284);Shelf(668,584,325,true);
                    Fin(1090,106,460);Chase(1498,124,1130);
                    Hot(1368,587,350);Iris(1740,42,452,-.18f);
                    Rest(2078,425);Vent(2528,48,742,275);
                    Prize(1850,181);Finish(1965,810);
                    break;
                // Moon Bounce. Jump from the incoming column onto the short
                // shelves or cross with one extended pull above the stack.
                case 31:
                    Bay(Side.Up,1810,1604,2116,true);
                    Shelf(147,490,244);SpringAt(472,742,258);
                    Shelf(472,742,290);Shelf(820,1166,272,true);
                    Fin(1096,42,764,Brittle);Fin(1096,764,975,Glass);
                    Rest(1448,502);Hot(1570,1370);Disc(1650,904,-3.7f);
                    Vent(2090,42,1645,270);Shelf(1328,988,346,true);
                    Prize(983,1290);Finish(2070,1810);
                    break;
                // Spin Cycle. Two landing heights feed either the wheel or
                // the sliding lane. The right approach becomes the left wing.
                case 32:
                    Bay(Side.Left,2200,1188,1708);
                    Shelf(259,1188,434,true);Shelf(509,693,324);
                    Disc(845,966);SpringAt(275,0,364);Fin(1106,62,790);
                    Roll(X(788),356,500,-3.5f);Shelf(377,356,322);
                    Fin(1106,790,1334,Brittle);Chase(895,92,916);
                    Rest(1473,520);Shelf(1500,1440,386,true);Hot(1920,935);
                    Vent(1503,56,1270);Prize(1301,1110);Finish(2200,304);
                    break;
                // Sky Rail. Leave the express drop early to catch the upper
                // runway. A mistimed run falls into the soft catch basin.
                case 33:
                    Bay(Side.Right,2300,1212,1702);
                    Shelf(246,1212,408);Shelf(281,628,365,true);
                    Brake(538,303,420,550);Shelf(681,965,304);
                    Iris(1004,0,435,.29f);Fin(1004,435,1190,Glass);
                    Flight(1302,1410,920,-12);Shelf(1290,716,306,true);
                    SpringAt(1546,0,400);Hot(1750,976,316);Rest(2058,516);
                    Vent(2116,30,1640,216);Prize(1598,1352);Finish(2076,1740);
                    break;
                // Soft Landing. Leave the return current to land on the
                // centre island. A precision dive cuts underneath the island.
                case 34:
                    Bay(Side.Down,1610,308,784);
                    Vent(334,38,1566,155,16);Shelf(183,737,262);Shelf(709,1076,312,true);
                    Brake(729,677,355,600);Disc(1054,875,4.2f);Hot(1090,382);
                    Shelf(1500,1276,377);Fin(1369,60,1000);Chase(1228,96,748);
                    Rest(1807,550);Iris(2019,0,458,.37f,.65f);Shelf(2072,989,362,true);
                    Prize(1220,1251);Finish(2258,0);
                    break;
                // Double Take. Break the thin pane or use the pin to clear
                // the high shoulder. Lower lane discharges at the spring.
                case 35:
                    Bay(Side.Up,1490,260,916);
                    Shelf(205,497,306);Shelf(696,1038,312,true);Fin(1162,42,686,Brittle);
                    Fin(1162,686,980,Glass);Shelf(1388,980,404,true);
                    Drum(X(890),Y(595),185);Iris(1690,42,440,-.14f,.61f);
                    Hot(1960,763,280);Rest(1495,428,302);
                    SpringAt(2273,42,407);Lens(2142,1107,464,-16);
                    Shelf(2472,467,246);Prize(1704,1160);Finish(2630,1276);
                    break;
                case 36:
                    Bay(Side.Right,2690,854,1380);
                    Shelf(235,854,386);AirRest(528,0);Swim(1028,1120,-5);
                    Fin(1056,0,374,Glass);Iris(1056,374,856,-.37f,.62f);Fin(1056,856,1230);
                    Shelf(675,1240,344,true);Shelf(729,586,341);
                    Shelf(1412,918,411);Disc(1514,1362,-4);Hot(1840,578);
                    Rest(2143,1064);AirRest(1652,0);BubbleLift(2424);Vent(2424,Water,1630);
                    Prize(1266,380);Finish(2456,1740);
                    break;
                case 37:
                    Bay(Side.Left,2340,172,628);
                    Shelf(236,809,331);Shelf(582,1352,315,true);
                    SpringAt(517,0,328);Fin(899,65,754);
                    Hot(1167,768,393);Disc(1064,1255);Shelf(1490,1540,292,true);
                    Iris(1602,0,506,-.46f,.57f);Fin(1602,506,1086,Glass);
                    Rest(1274,378);Shelf(1890,780,332);Vent(2096,53,1815);
                    Flight(1172,1723,617,-14);Prize(1703,1316);Finish(2340,1360);
                    break;
                case 38:
                    Bay(Side.Up,1960,935,1451);
                    Shelf(194,561,292);SpringAt(519,42,308);Shelf(526,1158,318,true);
                    Disc(960,911);Shelf(999,1485,265);
                    Iris(1505,42,561,.44f,.56f);Fin(1505,561,1339);
                    Rest(1778,604);Hot(1994,1366);
                    Shelf(1176,427,331,true);Vent(2180,42,1860,222);
                    Prize(1476,1658);Finish(2164,1960);
                    break;
                case 39:
                    Bay(Side.Left,2160,1292,1820);
                    Shelf(236,1292,386);Shelf(412,706,294,true);
                    Brake(571,1020,340,445);Hot(945,1515);
                    Fin(1066,60,783);Crusher(1066,783,520);
                    Swim(884,900,-6);AirRest(688,0);AirRest(1345,0);
                    Rest(1405,729);Shelf(1351,1880,320);Shelf(1619,1248,344,true);
                    BubbleLift(1927);Vent(1927,Water,2046,228);
                    Hatch(1919,1596,383,-.21f,.55f);Prize(1370,1322);Finish(2160,1906);
                    break;
                case 40:
                    Bay(Side.Left,2200,0,393);
                    Swim(720,1100,-4);BubbleLift(520);AirRest(381,0);AirRest(1356,0);
                    Shelf(204,788,310);Shelf(724,1186,300,true);Hot(401,1630);
                    Iris(971,0,413,.17f,.56f);Fin(971,413,1004);Fin(971,1004,1366,Glass);
                    Drum(X(1212),Y(1660),204);Rest(1423,657);
                    Shelf(1373,1914,288,true);Shelf(1567,1196,290);
                    BubbleLift(1986);Vent(1986,Water,2112,280);
                    Hatch(1968,1477,448,.28f,.52f);
                    Prize(1055,1390);Finish(1988,2200);
                    break;
                default:TempoExpedition();break;
            }
        }
    }
}
