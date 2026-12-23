using System;
using System.IO;
using System.Globalization;
using UnityEngine;
using AlienPet.Abyss;

// Replay the measured centreline of the 32 particles. These tests exercise
// all pickup arrangements on actual flight samples, not the solver itself.
class PetStarRoutes
{
    static void Check(bool ok,string why){if(!ok)throw new Exception(why);}
    static float F(string x)=>float.Parse(x,CultureInfo.InvariantCulture);
    // Alternate middle star in S5. The 32-particle body can settle at
    // either edge of the short runway after sliding below the partition.
    // Sample both measured arcs, including the earlier high takeoff.
    static void NarrowPassage(){
        foreach(var launch in new[]{
            new[]{new Vector2(.3009f,-.1068f),new Vector2(.3732f,-.0333f),new Vector2(.4453f,.0154f)},
            new[]{new Vector2(.3231f,-.2442f),new Vector2(.3910f,-.1382f),new Vector2(.4527f,-.0561f)}}){
            var trail=new StarTrail(1,4,0);
            for(int i=0;i<launch.Length;i++)trail.Sample(launch[i],true,.05f*i);
            Check(trail.Mask==2,"S5 alternate star near the step");
        }
    }
    static void FreeRooms(){
        var stars=new[]{new Vector2(.11f,-.2f),new Vector2(.42f,.8f),new Vector2(-.37f,.15f)};
        for(int count=1;count<=3;count++){
            var surfaces=new Vector2[count];
            for(int a=0;a<3;a++)for(int b=0;b<3;b++){
                if(a==b)continue;
                int expected=0;
                foreach(int i in new[]{a,b,3-a-b}){
                    var t=new StarTrail(10,0,expected,surfaces,surfaces);
                    t.UseRoomStars(stars);
                    Check(t.Sample(stars[i],true,i),"free room star not collected");
                    expected|=1<<i;
                    Check(t.Mask==expected && !t.Sample(stars[i],true,i+1),"unordered / restored duplicate star");
                    if(t.Complete){t.Retry();Check(t.Mask==0 && t.At[i]==stars[i],"retry changed layout");}
                }
                Check(expected==7,"missing unordered star");
            }
        }
    }
    public static void Main(string[] args){
        NarrowPassage();
        FreeRooms();
        int[] rooms={1,5,6,13,4,11,18,16,17,20,111,112,113,114,115,116,117,118,119,120};
        int scenarios=0;
        foreach(var path in args){
            var rows=File.ReadAllLines(path);
            // Retain the original ten-room captures for pre-expansion regressions.
            int total=0;
            foreach(int length in new[]{10,20,30,40})
                if(Array.Exists(rows,x=>x.StartsWith("PET_SLIME_PASS rooms="+length+" ")))total=Math.Min(length,rooms.Length);
            Check(total>0,"incomplete capture "+path);
            bool hasFreeRooms=Array.Exists(rows,x=>x.StartsWith("ROOM_STAR "));
            for(int j=0;j<total;j++){
                Vector2[] landings=null,normals=null,authored=null;
                if(j>=10){
                    var pads=Array.FindAll(rows,x=>x.StartsWith("ROOM_PAD "+rooms[j]+" "));
                    Check(pads.Length>=1,"missing tank layout "+rooms[j]);
                    if(hasFreeRooms){
                        var stars=Array.FindAll(rows,x=>x.StartsWith("ROOM_STAR "+rooms[j]+" "));
                        Check(stars.Length==3,"missing room stars "+rooms[j]);
                        authored=new Vector2[3];
                        for(int i=0;i<3;i++){
                            var w=stars[i].Split(' ');
                            Check(int.Parse(w[2])==i,"star order");
                            authored[i]=new Vector2(F(w[3]),F(w[4]));
                        }
                    }
                    landings=new Vector2[pads.Length];
                    normals=new Vector2[pads.Length];
                    for(int i=0;i<pads.Length;i++){
                        var w=pads[i].Split(' ');
                        Check(int.Parse(w[2])==i,"pad order");
                        landings[i]=new Vector2(F(w[3]),F(w[4]));
                        normals[i]=new Vector2(F(w[5]),F(w[6]));
                    }
                }
                int expected=3;
                bool ranked=authored==null || Array.Exists(rows,x=>x.StartsWith($"PET_TRAIL S{rooms[j]} "));
                if(!ranked){
                    // A normal free solve can intentionally skip every star.
                    // Preserve the observed first-clear score instead of
                    // silently treating a speed route as a three-star run.
                    string start=$"PET_STARS C{j+1} collected=";
                    var result=Array.Find(rows,x=>x.StartsWith(start));
                    Check(result!=null,"missing free-room score "+rooms[j]);
                    expected=int.Parse(result.Substring(start.Length,1));
                    Check(expected>=0 && expected<=3,"invalid score");
                }
                for(int clears=0;clears<=11;clears++){
                    StarTrail Restore(int saved){
                        var trail=new StarTrail(j,clears,saved,landings,normals);
                        if(authored!=null)trail.UseRoomStars(authored);
                        return trail;
                    }
                    var t=Restore(0);
                    const int n=3;
                    Check(!t.Complete&&t.Count==n,"rank count");
                    Check(!t.Sample(t.At[0],false,0),"cannot collect before launch");
                    t.Retry();
                    // No cross-room sweep after a teleport or reset.
                    var p=t.At[0];
                    t.Sample(p+Vector2.up,false,0);
                    t.Retry();
                    Check(!t.Sample(p-Vector2.up,true,1),"teleport");
                    t=Restore(0);
                    string prefix="ROOM_TRACE "+rooms[j]+" ";
                    foreach(string row in rows){
                        if(!row.StartsWith(prefix,StringComparison.Ordinal))continue;
                        string[] w=row.Split(' ');
                        if(t.Sample(new Vector2(F(w[4]),F(w[5])),true,F(w[3]))){
                            var restored=Restore(t.Mask);
                            restored.Disarm();
                            Check(restored.Mask==t.Mask && restored.At[0]==t.At[0],"restore");
                        }
                        if(t.Complete)break;
                    }
                    if(ranked)
                        Check(t.Complete && t.Mask==(1<<n)-1,$"S{rooms[j]} clears {clears} mask {t.Mask} / {path}");
                    else{
                        Check(clears==0?t.Collected==expected:t.Collected<=expected,
                            $"S{rooms[j]} clears {clears} mask {t.Mask} expected {expected} / {path}");
                        // Deliberate off-route collection after a restore.
                        // This checks the save contract, not reachability.
                        t=Restore(t.Mask);
                        for(int i=n-1;i>=0;i--)if(!t.Has(i)){
                            t.Disarm();
                            Check(t.Sample(t.At[i],true,90+i),"missing optional star "+i);
                        }
                    }
                    Check(t.Complete && !t.Sample(p,true,99),"duplicate");
                    t.Retry();Check(t.Mask==0,"retry starts a fresh set");
                    scenarios++;
                }
            }
        }
        Console.WriteLine($"PET_ROUTES_PASS {scenarios} pickup layouts from {args.Length} flight logs. Saved progress, resets and duplicate catches passed.");
    }
}
