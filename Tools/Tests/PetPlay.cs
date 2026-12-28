using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using AlienPet.Abyss;

internal static class PetPlayTests
{
    static int checks;
    static void Check(bool ok,[CallerLineNumber]int line=0){
        checks++;
        if(!ok)throw new Exception("Pet Play check failed at line "+line);
    }

    static void Privacy(string dir){
        for(int age=-1;age<=5;age++)
        for(int bits=-4;bits<=12;bits++)
        foreach(bool valid in new[]{false,true}){
            int option=PetConsent.Choices(age,valid,bits);
            Check(option==(valid && age==3 && bits>=0 && bits<=3 ? bits:0));
            if(bits>=0 && bits<=3){
                // Only a new adult sees both suggestions on. Reopening the
                // panel always reflects the two previously saved choices.
                bool analytics=(bits&1)!=0,ads=(bits&2)!=0;
                Check(PetConsent.Draft(age,valid,true,analytics,ads)==(valid&&age==3?3:0));
                Check(PetConsent.Draft(age,valid,false,analytics,ads)==option);
                Check(PetConsent.AllowLabel(analytics,ads)==
                    new[]{"Keep both off","Allow analytics only","Allow ads only","Allow both"}[bits]);
            }
            if((option&2)!=0)Check(valid && age==3 && (bits==2 || bits==3));
            if((option&1)!=0)Check(valid && age==3 && (bits==1 || bits==3));
        }
        var file=System.IO.Path.Combine(dir,"privacy");
        Check(PetConsent.Bind(file,"pet1",3,false)==0);
        for(int i=1;i<=3;i++){
            Check(PetConsent.Bind(file,"pet1",i,true)==i);
            Check(PetConsent.Bind(file,"pet1",i,false)==i);
            Check(PetConsent.Bind(file,"pet2",i,false)==0);
            Check(PetConsent.Bind(file,"pet1",i==3?1:3,false)==0);
            Check(PetConsent.Bind(null,"pet1",i,true)==0);
        }
        System.IO.File.WriteAllText(file,"pet1|");
        Check(PetConsent.Bind(file,"pet1",3,false)==0);
        Check(PetConsent.Bind(dir,"pet1",3,true)==0);
        Check(PetConsent.Bind(file,"pet1",3,true)==3);
        Check(PetConsent.Bind(file,"pet1",0,true)==0);
        Check(!System.IO.File.Exists(file) && PetConsent.Bind(file,"pet1",3,false)==0);
    }

    static void Display(){
        var play=new PetAdPlayback();
        Check(!play.Begin(1,0,true) && !play.Begin(0,1,true));
        string[] cmds={"shown","earned","closed","tap","error"};
        for(int sample=0;sample<3125;sample++)
        foreach(bool video in new[]{true,false}){
            Check(play.Begin(7,10,video));
            Check(play.Serial==10 && play.Rewarded==video);
            Check(!play.Begin(7,11,video));
            bool shown=false,earned=false,closed=false;
            int code=sample;
            for(int i=0;i<5;i++){
                string cmd=cmds[code%5];code/=5;
                Check(!play.Accept(6,10,cmd) && !play.Accept(7,12,cmd));
                bool ok=play.Accept(7,10,cmd);
                Check(ok==(!closed && (cmd=="shown" && !shown ||
                    cmd=="earned" && video && shown && !earned || cmd=="closed")));
                if(ok){
                    if(cmd=="shown")shown=true;
                    if(cmd=="earned")earned=true;
                    if(cmd=="closed")closed=true;
                }
                Check(play.Showing==!closed);
            }
            play.Cancel();Check(!play.Showing && !play.Accept(7,10,"earned"));
        }
    }

    static void Attempts(){
        var names=new List<string>();
        var data=new List<string>();
        var m=new PetMetrics((name,json)=>{names.Add(name);data.Add(json);});
        Action start=()=>m.Begin("pet_campaign","pet_C04",4,"Right \"here\"\n",false,1);
        start();m.Finish(true,"complete");m.Event("x");Check(names.Count==0);
        m.Enable(true);start();start();Check(names.Count==1);
        m.Tick(.25f,true);m.Tick(2,false);m.Tick(float.NaN,true);m.Tick(10,true);m.Tick(-1,true);
        m.Finish(false,"laser");m.Finish(true,"duplicate");m.Retry("retry");m.Retry("retry");
        Check(string.Join(",",names)=="level_start,level_end,level_fail,level_retry");
        Check(data[1].Contains("\"duration_seconds\":0.25") && data[1].Contains("\"success\":0"));
        Check(data[2].Contains("\"outcome\":\"lost\"") && data[2].Contains("\"reason\":\"laser\""));
        Check(data[0].Contains("Right \\\"here\\\"") && !data[0].Contains("\n"));
        string id=data[0].Split(new[]{"\"attempt_id\":\""},StringSplitOptions.None)[1].Substring(0,32);
        for(int i=1;i<4;i++)Check(data[i].Contains(id));
        start();m.Finish(true,"complete");m.Abandon("leave");
        Check(names.Count==7 && names[6]=="level_complete" && data[6].Contains("\"success\":1") && !data[6].Contains(id));
        start();m.Abandon("leave");m.Abandon("again");
        Check(names.Count==9 && names[8]=="level_abandon" && !m.Active);
        start();m.Enable(false);m.Enable(true);m.Finish(true,"stale");m.Retry("stale");
        Check(names.Count==10 && !m.Active);
        m.Begin("pet_training","pet_T2_02",2,"Cut",true,2);
        Check(data[10].Contains("\"replay\":1") && data[10].Contains("\"attempt\":2"));
        m.Retry("retry");
        Check(names.Count==14 && names[12]=="level_fail" && names[13]=="level_retry");
        m.Enable(false);m.Event("ad_revenue","value",1.25);Check(names.Count==14);
    }

    static void Quotas(string dir){
        var play=new PetAdPolicy(dir,"same",true);
        var lab=new PetAdPolicy(dir,"same");
        play.Tick(1,0,3);lab.Tick(1,0,3);
        Check(lab.Purchase() && lab.ShowReward());
        Check(play.Banner && play.DayVideos==0);
        for(int i=0;i<3;i++)Check(!play.Complete("r"+i,true,i));
        Check(!play.Complete("empty",true,3,false));
        Check(!play.ShowInterstitial("empty"));
        Check(play.Complete("ok",true,4));
        // An SDK failure never consumes the break. No callback, no spend.
        Check(play.DayInterstitials==0 && play.ActiveWait==0);
        Check(play.ShowInterstitial("ok") && !play.ShowInterstitial("ok"));
        Check(play.DayInterstitials==1);
        Check(play.ShowReward() && play.DayVideos==1);
        var loaded=new PetAdPolicy(dir,"same",true);loaded.Tick(2,0,3);
        Check(loaded.Banner && loaded.DayVideos==1 && loaded.DayInterstitials==1);
        loaded.Tick(3,0,0);
        Check(!loaded.Adult && !loaded.Banner && !loaded.CanReward && !loaded.ShowReward());
    }

    public static void Main(string[] args){
        CultureInfo.CurrentCulture=new CultureInfo("vi-VN");
        Privacy(args[0]);Display();Attempts();Quotas(args[0]);
        Console.WriteLine("PET_PLAY_PASS "+checks+" checks. Age, consent, ad callbacks, caps, attempts and locales.");
    }
}
