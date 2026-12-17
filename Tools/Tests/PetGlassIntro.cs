using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using AlienPet.Abyss;

// These tests supply room-complete callbacks, never grant XP, alter needs or
// manufacture a pet's training record. Room controls are tested in the player.
static class PetGlassIntro
{
    const string seed="abcdef0123456789abcdef0123456789";
    static long now;
    static int checks;
    static void Check(bool ok,[CallerLineNumber] int line=0){
        if(!ok)throw new Exception("PetGlassIntro.cs failed at line "+line);
        checks++;
    }
    static PetLifeModel Open(string dir)=>new PetLifeModel(dir,()=>now,seed);
    static void WriteFailure(string dir,PetLifeModel m,Func<bool> action){
        var state=m.Data;
        long revision=state.Revision;
        int opening=state.Opening,coins=state.Drops,crystals=state.Crystals,xp=state.XP;
        var need=state.Need.ToArray();
        var tmp=Path.Combine(dir,"coghe-life-"+((revision+1)&1)+".sav.tmp");
        Directory.CreateDirectory(tmp);
        try{Check(!action() && m.Error!=null);}
        finally{Directory.Delete(tmp);}
        Check(m.Data.Revision==revision && m.Data.Opening==opening && m.Data.Need.SequenceEqual(need));
        Check(m.Data.Drops==coins && m.Data.Crystals==crystals && m.Data.XP==xp);
    }
    static PetLifeModel Welcome(string dir,int age){
        now=1_000_000;
        var m=Open(dir);
        Check(!m.StartGlassStory() && !m.NoticeHunger() && !m.CompleteGlassRoom(0));
        m.Data.Age=age;
        Check(m.Save());
        // Repeat each transition after an I/O failure, then leave this
        // checkpoint idle beyond the usual 72-hour exhaustion threshold.
        void Transition(int opening,Func<bool> action){
            if(dir!=null)WriteFailure(dir,m,action);
            Check(action() && m.Data.Opening==opening && m.Error==null);
            if(dir!=null){
                var expected=m.Data.Need.ToArray();
                now+=7*86400;
                m=Open(dir);
                Check(m.Error==null && m.Data.Seed==seed && m.Data.Age==age && m.Data.Intro);
                Check(m.Data.Opening==opening && m.Data.Recovery==0 && m.Data.Need.SequenceEqual(expected));
            }
            var p=m.Data;
            Check(!m.StartGlassStory() && p.Guided && !m.CanTrain && !m.Begin(0) && !m.Begin(1));
            Check(!m.Ready && !m.Evolve() && !m.Sleep() && !m.Soothe() && !m.Sunbathe(12));
            Check(!m.Play(1) && !m.Feed(1) && !m.Wash(2,0) && !m.Win() && !m.Reward());
            if(opening!=4)Check(!m.NoticeHunger());
            if(opening!=5)Check(!m.Feed(0));
            if(opening!=6)Check(!m.Wash(0,0));
            if(opening!=7)Check(!m.Play(0));
            Check(!m.CompleteGlassRoom(-1) && !m.CompleteGlassRoom(opening));
            Check(p.Run==null && !p.Sleeping && p.Recovery==0);
        }
        Transition(1,()=>m.StartGlassStory());
        for(int i=0;i<3;i++){
            int room=i;
            Transition(room+2,()=>m.CompleteGlassRoom(room));
            Check(!m.CompleteGlassRoom(room) && !m.Unlocked(1,room) && m.Clears(1,room)==1);
            Check(m.Data.Drops==(i==2?5:i+1) && m.Data.Reserved==i+1);
            Check(m.Total==(i==2?5:0) && m.Data.Wins==(i==2?1:0) && m.Data.Crystals==m.Data.Wins);
        }
        Check(m.Data.Need.SequenceEqual(new double[]{24,42,78,45}));
        Check(m.Data.Stats.SequenceEqual(new long[]{1,2,1,1}) && m.Data.XP==0);
        Transition(5,()=>m.NoticeHunger());
        Transition(6,()=>m.Feed(0));
        Check(m.Data.Need[0]==79 && m.Data.Level==2 && m.Data.XP==10);
        for(int step=0;step<3;step++){
            for(int region=0;region<(step==2?2:3);region++){
                if(step==2 && region==1)Transition(7,()=>m.Wash(2,1));
                else{
                    Check(m.Wash(step,region));
                    if(dir!=null)m=Open(dir);
                    Check(!m.Wash(step,region) && m.Data.Opening==6 && m.Data.XP==10);
                }
            }
        }
        Check(m.Data.Need[1]==100 && m.Data.XP==20);
        if(dir!=null)WriteFailure(dir,m,()=>m.Play(0));
        Check(m.Play(0));
        if(dir!=null)m=Open(dir);
        Check(!m.Data.Guided && m.Data.Opening==8 && m.Data.XP==30 && m.Data.Level==3);
        Check(m.Data.Need.SequenceEqual(new double[]{79,100,78,85}) && m.Ready);
        Check(m.CanTrain && !m.StartGlassStory() && !m.CompleteGlassRoom(2) && !m.NoticeHunger());
        for(int i=0;i<4;i++)Check(m.Unlocked(1,i) && m.Cleared(1,i)==(i<3) && m.Unlocked(i,0));
        Check(!m.Unlocked(1,4) && !m.Unlocked(0,1) && !m.Unlocked(2,1) && !m.Unlocked(3,1));
        return m;
    }
    static void EvolveFirst(PetLifeModel m){
        Check(m.Evolve() && !m.Evolve() && m.Data.Toys[1]==1);
        Check(m.Data.Drops==2 && m.Data.Crystals==0 && m.Data.Wins==0);
    }
    static void Main(string[] args){
        for(int age=1;age<=4;age++){
            string dir=Path.Combine(args[0],"age-"+age);
            var m=Welcome(dir,age);
            EvolveFirst(m);
            Check(m.Begin(1,3)); // Bank & Slide is now possible immediately after care.
            var id=m.Data.Run.Id;
            m=Open(dir);
            Check(m.Data.Run.Id==id && m.Begin(1,3) && m.Data.Need[2]==66 && m.Win(id));
            m=Open(dir);
            Check(m.Data.Run.Won && m.Reward(-1,id) && !m.Reward(-1,id));
            m=Open(dir);
            Check(m.Clears(1,3)==1 && m.Data.Wins==1 && m.Data.Drops==7 && m.Total==10);
            Check(!m.Ready && !m.Evolve() && !m.NoticeHunger());
            now+=7*86400;
            m.Tick();
            Check(m.Data.Recovery==1 && !m.CanTrain); // Normal ageing resumes.
        }
        for(int first=0;first<4;first++)for(int second=0;second<4;second++){
            var m=Welcome(null,1);
            EvolveFirst(m);
            Check(m.Play(1));
            foreach(int skill in new[]{first,second}){
                Check(m.Begin(skill) && m.Win() && m.Reward());
                Check(!m.Ready && !m.Evolve());
            }
            Check(m.Data.Need[2]==54 && m.Data.Crystals==2 && m.Data.Drops==12);
            Check(m.Sunbathe(12) && m.Evolve());
            Check(m.Data.Need.SequenceEqual(new double[]{71,94,74,100}) && m.Data.Toys[3]==1);
            Check(m.Data.Drops==6 && m.Data.Crystals==0 && m.Total==15 && m.Data.Stage==2);
        }
        // A player may choose room four before evolving. Its currency
        // carries over, but E2 still requires two genuine post-E1 wins.
        var extra=Welcome(null,4);
        Check(extra.Begin(1,3) && extra.Win() && extra.Reward() && extra.Ready);
        Check(extra.Evolve() && extra.Data.Wins==0 && extra.Data.Crystals==1);
        Check(extra.Begin(0) && extra.Win() && extra.Reward() && !extra.Ready);
        Check(extra.Begin(2) && extra.Win() && extra.Reward() && !extra.Ready);
        Check(extra.Data.Need[2]==42 && extra.Sunbathe(12) && extra.Evolve());
        Check(extra.Data.Drops==11 && extra.Data.Crystals==1 && extra.Data.Need[2]==62);
        Console.WriteLine($"PET_GLASS_INTRO_PASS {checks} checks, all 4 age groups, interrupted saves, 7-day absences, S13 before/after E1, 16 post-E1 skill pairs");
    }
}
