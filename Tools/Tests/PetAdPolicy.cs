using System;
using System.IO;
using AlienPet.Abyss;

internal static class PetAdPolicyChecks
{
    const long Epoch=1800000000;
    static long clock;
    static int checks;

    static void Check(bool condition,string context){
        if(!condition)throw new Exception(context);
        checks++;
    }
    static PetAdPolicy Open(string folder=null,string seed="lab",int age=3){
        var a=new PetAdPolicy(folder,seed);
        a.Tick(clock,0,age);
        return a;
    }
    static void Play(PetAdPolicy a,int seconds){
        for(int i=0;i<seconds;i++)a.Tick(++clock,1,3);
    }
    static void Age(){
        clock=Epoch;
        var a=new PetAdPolicy(null,"lab");
        Check(!a.Adult && !a.Banner && !a.CanReward && !a.Purchase() && !a.FreeCharge,"before first tick");
        foreach(int age in new[]{0,1,2,4,-1,99}){
            a=Open(age:age);
            Check(!a.Adult && !a.Banner && !a.CanBoost("new") && !a.ShowReward(),"ads blocked");
            Check(!a.Complete("win",true,3) && !a.ShowInterstitial("win") && !a.Invite(),"no interrupted win");
            Check(!a.Purchase() && !a.Restore(),"no store");
            Check(a.SpendFree("one",4,3) && !a.FreeCharge && a.Kind("one")==4,"free path");
            Check(!a.ShowBoost("two") && !a.EarnBoost("two",2,3),"no rewarded video");
            foreach(int lesson in new[]{3,3,4,5}){
                Check(!a.FreeCharge,"three different rooms");
                Check(!a.Complete(Guid.NewGuid().ToString("N"),true,lesson),"no interstitial");
            }
            Check(a.FreeCharge,"all ages recharge");
        }
        a=Open();
        Check(a.Complete("a",true,3),"ready");
        a.Tick(clock,0,2);
        Check(!a.ShowInterstitial("a"),"recheck before showing");
        a.Tick(clock,0,3);
        Check(!a.ShowInterstitial("a"),"no stale candidate");
    }
    static void Sequence(string folder){
        clock=Epoch;
        var a=Open(folder);
        Check(a.Adult && a.Banner,"adult");
        for(int i=0;i<3;i++)Check(!a.Complete("early"+i,true,i),"first rooms");
        Check(!a.Complete("offline",true,3,false) && a.Reason=="No fill","unavailable");
        Check(!a.ShowInterstitial("offline") && a.SessionInterstitials==0 && !a.Invite(),"no catch-up after no fill");
        Check(a.Complete("c4",true,3) && !a.Invite(),"win is not an impression");
        Check(!a.Complete("c4",true,3) && !a.ShowInterstitial("bad"),"stale duplicate");
        Check(a.ShowInterstitial("c4") && !a.ShowInterstitial("c4"),"first real impression");
        Check(a.SessionInterstitials==1 && a.DayInterstitials==1 && !a.Removed,"first count");
        Check(a.Invite() && !a.Invite(),"first popup once");
        Check(!a.Complete("training1",false,1) && a.TrainingCount==1,"first training");
        a=Open(folder);
        Check(a.TrainingCount==1 && !a.Complete("training1",false,1),"restore odd count");
        Check(a.ActiveWait==90 && a.ActionsNeeded==2,"restore shared break");
        a.Tick(clock+=600,0,3);
        a.Action();
        Play(a,60);
        Check(!a.Complete("training2",false,1) && a.TrainingCount==0 && a.ActiveWait==30,"expired opportunity");
        Play(a,30);
        Check(!a.ShowInterstitial("training2") && !a.Complete("notReady",true,4),"no catch up, one action");
        a.Action();
        Check(a.Complete("c5",true,4) && a.ShowInterstitial("c5") && !a.Invite(),"second ad, no popup");
        Play(a,90);
        a.Action();a.Action();
        Check(!a.Complete("training3",false,1) && a.Complete("training4",false,3),"cross-skill cadence");
        Check(a.ShowInterstitial("training4") && !a.Invite(),"training impression");
        Check(a.Purchase() && !a.Purchase() && a.Removed && !a.Banner,"purchase once");
        Play(a,90);a.Action();a.Action();
        Check(!a.Complete("c6",true,5) && a.CanReward && a.ShowReward(),"rewarded still optional");
        a=Open(folder);
        Check(!a.Banner && a.Removed && a.Restore(),"local restore");
        Check(!Open(folder,"separate").Restore(),"profile isolation");
        a.Reset();
        a=Open(folder);
        Check(a.Banner && !a.Restore() && a.FreeCharge && a.DayVideos==0 && a.ActiveWait==0,"reset lab");
        var minorFolder=Path.Combine(folder,"minor");
        a=Open(minorFolder,age:1);
        a.Complete("win",true,4);a.Complete("lesson",false,1);a.Flush();
        Check(!Directory.Exists(minorFolder),"no minor ad records");
        Check(a.SpendFree("boost",1,3),"minor free");
        a.Complete("boost",true,8);
        a=Open(minorFolder,age:1);
        Check(!a.FreeCharge && !a.Offered("boost"),"minor saves only free-charge progress after win");
        a.Complete("next",true,9);a.Complete("another",true,10);
        Check(Open(minorFolder,age:1).FreeCharge,"minor recharge persists");
    }
    static void InterstitialLimits(){
        clock=Epoch;
        var a=Open();
        for(int i=0;i<10;i++){
            if(i==4 || i==8){
                Check(!a.Complete("cap"+i,true,5),"session cap");
                a.Tick(clock+=1799,0,3);
                Check(a.SessionInterstitials==4,"absence under a half hour");
                a.Tick(clock+=1800,0,3);
                Check(a.SessionInterstitials==0 && a.DayInterstitials==i,"new session");
            }
            Check(a.Complete("c"+i,true,29) && a.ShowInterstitial("c"+i),"C30 replay");
            Play(a,90);a.Action();a.Action();
        }
        Check(!a.Complete("c10",true,29) && a.DayInterstitials==10,"daily cap");
        a.Tick(Epoch+86399,0,3);
        Check(a.DayInterstitials==10,"rolling day");
        a.Tick(Epoch+86400,0,3);
        Check(a.DayInterstitials==9,"first expires");
        a.Tick(Epoch,0,3);
        Check(a.DayInterstitials==9 && a.Complete("new",true,4),"wall clock rollback");
    }
    static void Upgrades(string folder){
        clock=Epoch;
        var a=Open(folder,"upgrades");
        var alternate=Open();
        Check(alternate.Complete("prior",true,6) && alternate.ShowInterstitial("prior"),"prior interstitial");
        Check(alternate.FreeCharge && alternate.CanBoost("r8") && alternate.ShowBoost("r8"),"voluntary first pad");
        Check(alternate.EarnBoost("r8",1,5) && alternate.FreeCharge && !alternate.CanBoost("r9"),"reserve and rest");
        var rescue=Open();
        Check(!rescue.Complete("saved",true,11,true,true) && !rescue.ShowInterstitial("saved"),"revive blocks interstitial");
        Check(!a.CanBoost(null) && !a.ShowBoost(null),"valid ticket required");
        Check(a.SpendFree("c4",1,2) && a.Offered("c4") && !a.SpendFree("c4",1,2),"one free charge");
        Check(a.Kind("c5")==0 && a.Pips("c5")==0,"bound to ticket");
        a.SetPips("c4",1);
        a.SetPips("c4",2);
        a=Open(folder,"upgrades");
        Check(a.Kind("c4")==1 && a.Pips("c4")==1 && !a.CanBoost("c4"),"retry pips");
        Check(a.Complete("c4",true,3) && a.Pips("c4")==0,"free upgrade permits interstitial");
        a.Decline("declined");
        Check(!a.ShowBoost("declined") && a.DayVideos==0,"decline");
        Check(a.ShowBoost("c5") && !a.ShowBoost("c5") && !a.Invite(),"early exit impression");
        a=Open(folder,"upgrades");
        Play(a,90);a.Action();a.Action();
        Check(a.Kind("c5")==0 && !a.Complete("c5",true,4),"early exit blocks end ad");
        Check(!a.EarnBoost("c5",2,1),"late grant after win");
        Check(a.ShowBoost("c6") && !a.EarnBoost("c5",3,3) && a.EarnBoost("c6",2,3),"only matching grant");
        Check(!a.EarnBoost("c6",2,3),"no duplicate grant");
        a.SetPips("c6",0);
        a=Open(folder,"upgrades");
        Check(a.Kind("c6")==2 && a.Pips("c6")==0 && !a.EarnBoost("c6",2,3),"used up stays used");
        Check(!a.Complete("c6",true,5) && a.FreeCharge,"third distinct refill");
        Check(a.SpendFree("c7",3,1) && !a.CanBoost("c8"),"still on break");
        a.EndTicket("c7");
        Check(a.Kind("c7")==0 && !a.FreeCharge,"abandon");
        Play(a,90);
        Check(a.ShowBoost("c8"),"third impression");
        a.EndTicket("c8");
        Check(!a.EarnBoost("c8",2,3),"late grant after abandon");
        Play(a,90);
        Check(!a.CanBoost("c9") && a.SessionBoosts==3 && a.DayBoosts==3,"boost session cap");
        a.Tick(clock+=1800,0,3);
        for(int i=0;i<3;i++){
            Check(a.ShowBoost("second"+i),"second session");
            Play(a,90);
        }
        a.Tick(clock+=1800,0,3);
        Check(!a.CanBoost("beyond") && a.DayBoosts==6,"boost daily cap");
        Check(a.ShowReward() && a.ShowReward() && !a.CanReward && a.DayVideos==8,"shared reward cap");
        a=Open(folder,"upgrades");
        Check(!a.CanReward && !a.CanBoost("new") && a.DayVideos==8,"restore video caps");
        a.Tick(clock+=86400,0,3);
        Check(a.CanReward && a.DayBoosts==0 && a.DayVideos==0 && a.ActiveWait==90,"no active time offline");
    }
    static void ExpandedRecharge(string folder){
        clock=Epoch;
        var a=Open(folder);
        Check(a.SpendFree("eight",1,2) && a.Complete("eight",true,7),"C08 spent charge");
        // Synthesize a PAD1 generation with a pending recharge, no live ticket.
        foreach(string path in Directory.GetFiles(folder,"*.sav")){
            byte[] raw=File.ReadAllBytes(path);
            int upper=raw.Length-32-10-4; // SHA-256, blank ticket and boost fields, upper wins
            if(BitConverter.ToInt64(raw,4)==1){File.Delete(path);continue;}
            Check(BitConverter.ToUInt64(raw,upper-4)==(1UL<<7),"legacy win mask");
            raw[3]=(byte)'1';
            Array.Copy(raw,upper+4,raw,upper,10);
            Array.Resize(ref raw,raw.Length-4);
            using(var hash=System.Security.Cryptography.SHA256.Create())
                hash.ComputeHash(raw,0,raw.Length-32).CopyTo(raw,raw.Length-32);
            File.WriteAllBytes(path,raw);
        }
        a=Open(folder);
        Check(a.Adult && !a.FreeCharge,"legacy pending charge restored");
        Check(a.Complete("forty",true,39) && !a.FreeCharge,"C40 is distinct from C08");
        a=Open(folder);
        Check(a.Complete("repeat",true,39) && !a.FreeCharge,"C40 repeat still counts once");
        Check(a.Complete("thirtythree",true,32) && Open(folder).FreeCharge,"C33 is third distinct win");
    }
    static void Recovery(string folder){
        clock=Epoch;
        var a=Open(folder);
        Check(a.Purchase(),"new entitlement");
        a.Flush();
        var files=Directory.GetFiles(folder,"*.sav");
        Check(files.Length==2,"two separate snapshots");
        File.WriteAllText(files[0],"incomplete");
        Check(Open(folder).Restore(),"recover previous valid snapshot");
        File.WriteAllText(files[1],"incomplete");
        a=Open(folder);
        Check(!a.Banner && !a.CanReward && !a.Purchase() && !a.Complete("c4",true,3),"fail closed");
        a.Reset();
        Check(Open(folder).Banner,"explicit lab reset");
        a=Open(files[0]);
        Check(!a.Purchase() && !a.Banner && !a.Removed,"cannot simulate purchase if unwritable");
    }
    public static void Main(string[] args){
        Age();
        Sequence(Path.Combine(args[0],"sequence"));
        InterstitialLimits();
        Upgrades(Path.Combine(args[0],"boosts"));
        ExpandedRecharge(Path.Combine(args[0],"expanded"));
        Recovery(Path.Combine(args[0],"recovery"));
        Console.WriteLine("PET_AD_POLICY_PASS "+checks+" checks, demo only");
    }
}
