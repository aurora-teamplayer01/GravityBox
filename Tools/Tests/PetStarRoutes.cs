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
    public static void Main(string[] args){
        NarrowPassage();
        int[] rooms={1,5,6,13,4,11,18,16,17,20,111,112,113,114,115,116,117,118,119,120};
        int scenarios=0;
        foreach(var path in args){
            var rows=File.ReadAllLines(path);
            // Retain the original ten-room captures for pre-expansion regressions.
            int total=Array.Exists(rows,x=>x.StartsWith("PET_SLIME_PASS rooms=10 "))?10:rooms.Length;
            Check(Array.Exists(rows,x=>x.StartsWith("PET_SLIME_PASS rooms="+total+" ")),"incomplete capture "+path);
            for(int j=0;j<total;j++){
                Vector2[] landings=null,normals=null;
                if(j>=10){
                    var pads=Array.FindAll(rows,x=>x.StartsWith("ROOM_PAD "+rooms[j]+" "));
                    Check(pads.Length>=3,"missing tank layout "+rooms[j]);
                    landings=new Vector2[pads.Length];
                    normals=new Vector2[pads.Length];
                    for(int i=0;i<pads.Length;i++){
                        var w=pads[i].Split(' ');
                        Check(int.Parse(w[2])==i,"pad order");
                        landings[i]=new Vector2(F(w[3]),F(w[4]));
                        normals[i]=new Vector2(F(w[5]),F(w[6]));
                    }
                }
                for(int clears=0;clears<=11;clears++){
                    var t=new StarTrail(j,clears,0,landings,normals);
                    const int n=3;
                    Check(!t.Complete&&t.Count==n,"rank count");
                    Check(!t.Sample(t.At[0],false,0),"cannot collect before launch");
                    t.Retry();
                    // No cross-room sweep after a teleport or reset.
                    var p=t.At[0];
                    t.Sample(p+Vector2.up,false,0);
                    t.Retry();
                    Check(!t.Sample(p-Vector2.up,true,1),"teleport");
                    t=new StarTrail(j,clears,0,landings,normals);
                    string prefix="ROOM_TRACE "+rooms[j]+" ";
                    foreach(string row in rows){
                        if(!row.StartsWith(prefix,StringComparison.Ordinal))continue;
                        string[] w=row.Split(' ');
                        if(t.Sample(new Vector2(F(w[4]),F(w[5])),true,F(w[3]))){
                            var restored=new StarTrail(j,clears,t.Mask,landings,normals);
                            restored.Disarm();
                            Check(restored.Mask==t.Mask && restored.At[0]==t.At[0],"restore");
                        }
                        if(t.Complete)break;
                    }
                    Check(t.Complete && t.Mask==(1<<n)-1,$"S{rooms[j]} clears {clears} mask {t.Mask} / {path}");
                    Check(!t.Sample(p,true,99),"duplicate");
                    t.Retry();Check(t.Mask==0,"retry starts a fresh set");
                    scenarios++;
                }
            }
        }
        Console.WriteLine($"PET_ROUTES_PASS {scenarios} pickup layouts from {args.Length} flight logs. Saved progress, resets and duplicate catches passed.");
    }
}
