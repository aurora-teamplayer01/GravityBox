// Compile with LifeBoostMap.cs and GlassWildlife.cs using the same csc and
// UnityEngine.CoreModule references as Tools/Tests/PetStarRoutes.sh.
// Pass one or more complete, unmodified campaign traces (20–40 rooms) on the CLI.
using System;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        static void Check(bool ok,string message){
            if(!ok)throw new InvalidOperationException(message);
        }
        static float Number(string s)=>float.Parse(s,CultureInfo.InvariantCulture);

        static void Replay(string file){
            int[] id={1,5,6,13,4,11,18,16,17,20};
            int[] shot={0,0,1,6,1,1,1,1,4,6};
            var hit=new bool[id.Length];
            int previous=-1,previousLaunch=-1;
            var here=Vector2.zero;
            bool complete=false;
            foreach(string line in File.ReadLines(file)){
                if(line.StartsWith("PET_SLIME_PASS rooms=20 ") || line.StartsWith("PET_SLIME_PASS rooms=30 ") || line.StartsWith("PET_SLIME_PASS rooms=40 "))complete=true;
                if(!line.StartsWith("ROOM_TRACE "))continue;
                var w=line.Split(' ');
                int room=Array.IndexOf(id,int.Parse(w[1])),launch=int.Parse(w[2]);
                var from=here;
                here=new Vector2(Number(w[4]),Number(w[5]));
                // Avoid interpreting the space between two launches as flight.
                if(room>=2 && room==previous && launch==previousLaunch && launch==shot[room])
                    hit[room]|=BoostTouch(from,here,BoostMm[room]*.001f,.04f)<=1;
                previous=room;previousLaunch=launch;
            }
            Check(complete,"incomplete flight log "+file);
            for(int i=2;i<id.Length;i++)Check(hit[i],"missed C"+(i+1)+" "+file);
        }

        static void Shoals(){
            var reef=new GlassWildlife(23,-.30f,6.9f,false);
            var a=new Vector2(-2.35f,-.16f);
            var b=new Vector2(-2.01f,-.125f);
            reef.Crossing(a,b,.272f);
            Check(reef.ShoalCount==1 && !reef.Shoals[0].Within(a) && !reef.Shoals[0].Within(b),"unsafe landing");
            for(int hz=30;hz<=60;hz+=30){
                reef.Reset();
                var player=reef.Shoals[0].Home;
                reef.Shoals[0].Quiet=.6f;
                for(int frame=0;frame<hz*.6f;frame++)
                    Check(!reef.Hunt(23,player,true,1f/hz)&&reef.Warning==0,"lure delay");
                for(int frame=0;frame<hz*2;frame++)if(reef.Hunt(23,player,true,1f/hz))break;
                Check(reef.Warning>=1,"lure made fish harmless");
                reef.Shoals[0].Quiet=1.2f;
                reef.Reset();
                Check(reef.Warning==0 && reef.Shoals[0].Quiet==0,"retry reset");
            }
        }

        static void AuthoredWildlife(){
            var shoals=new[]{new Vector2(-.46f,-.31f),new Vector2(.42f,.1f),new Vector2(.19f,.68f)};
            var bugs=new[]{new Vector2(-.976f,.3f),new Vector2(.26f,-.56f)};
            var pills=new[]{Vector2.down,Vector2.right};
            var reef=new GlassWildlife(2f,shoals,bugs,pills);
            Check(reef.BugCount==2 && reef.ShoalCount==3 && reef.PillCount==2,"free-room wildlife");
            Check(reef.Bugs[0].Axis.x==0 && reef.Bugs[1].Axis.y==0,"free-room crawler axis");
            Check(reef.Shoals[2].Within(shoals[2]) && !reef.Shoals[2].Within(shoals[1]),"free-room shoals");
            reef.Supply(Vector2.zero,true);
            Check(reef.PillCount==3 && reef.Pills[0]==pills[0],"entry pill must preserve map pills");
            reef.Supply(Vector2.zero,false);
            Check(reef.PillCount==2,"free-room pill reset");
        }

        public static void Main(string[] args){
            Check(FirstAid(1)==Aid.None && FirstAid(2)==Aid.None,"onboarding");
            for(int i=3;i<=10;i++)Check(FirstAid(i)!=Aid.None,"missing booster "+i);
            Check(BoostLayout.Length==20 && BeforeBoost.Length==10,"placement count");
            for(int i=0;i<BoostLayout.Length;i++){
                var map=BoostLayout[i];
                Check(map.Power>0 && map.Shield>0 && map.Backup>map.Power,"loadout C"+(i+21));
                ulong used=0;
                foreach(var p in new[]{map.Power,map.Shield,map.Backup,map.Refill}){
                    if(p==0)continue;
                    ulong flag=1UL<<(p-1);
                    Check((flag&(map.Lasers|used))==0,"overlapping pickup C"+(i+21));
                    used|=flag;
                }
                Check((map.Lasers>>map.Shield)!=0,"no protected laser C"+(i+21));
            }
            var a=Vector2.zero;var b=Vector2.right;
            Check(BoostTouch(a,a,b,.04f)>1 && BoostTouch(a,a,a,.04f)==0,"stationary");
            Check(BoostTouch(a,b,new Vector2(.4f,.1f),.04f)>1,"miss");
            Check(BoostTouch(a,b,b*.25f,.054f)<BoostTouch(a,b,b*.45f,.04f),"first contact");
            Check(BoostTouch(a,b,b*.25f,.04f)<BoostTouch(a,b,b*.45f,.054f),"reverse contact");
            Shoals();
            AuthoredWildlife();
            foreach(var file in args)Replay(file);
            Console.WriteLine($"BOOST_ROUTES_PASS C01–10 and C21–40 mapping, free-room wildlife, sweep order, fish 30/60 Hz, {8*args.Length} logged approaches");
        }
    }
}
