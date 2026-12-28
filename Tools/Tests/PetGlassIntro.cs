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
        int opening=state.Opening,coins=state.Drops,crystals=state.Crystals;long xp=state.XP;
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
            Check(m.Data.Need[2]==90-2*(room+1) && m.Data.PetDay==1);
            Check(m.Data.Drops==0 && m.Data.Reserved==0 && m.Data.XP==new[]{3,9,24}[i]);
            Check(m.Total==0 && m.Data.Wins==0 && m.Data.Crystals==m.Data.Wins);
        }
        Check(m.Data.Need.SequenceEqual(new double[]{24,42,84,45}));
        Check(m.Total==0 && m.Data.XP==24);
        Transition(5,()=>m.NoticeHunger());
        Transition(6,()=>m.Feed(0));
        Check(m.Data.Need[0]==79 && m.Data.Level==2 && m.Data.XP==26);
        for(int step=0;step<3;step++){
            for(int region=0;region<(step==2?2:3);region++){
                if(step==2 && region==1)Transition(7,()=>m.Wash(2,1));
                else{
                    Check(m.Wash(step,region));
                    if(dir!=null)m=Open(dir);
                    Check(!m.Wash(step,region) && m.Data.Opening==6 && m.Data.XP==26);
                }
            }
        }
        Check(m.Data.Need[1]==100 && m.Data.XP==28);
        if(dir!=null)WriteFailure(dir,m,()=>m.Play(0));
        Check(m.Play(0));
        if(dir!=null)m=Open(dir);
        Check(!m.Data.Guided && m.Data.Opening==8 && m.Data.XP==30 && m.Data.Level==3);
        Check(m.Data.Need.SequenceEqual(new double[]{79,100,84,85}) && m.Ready);
        Check(m.CanTrain && !m.StartGlassStory() && !m.CompleteGlassRoom(2) && !m.NoticeHunger());
        Check(m.Data.Stats.SequenceEqual(new long[]{1,2,1,1}) && m.Data.Crystals==1);
        for(int i=0;i<4;i++)Check(m.Unlocked(1,i)==(i<3) && m.Cleared(1,i)==(i<3) && m.Unlocked(i,0));
        Check(!m.Unlocked(1,4) && !m.Unlocked(0,1) && !m.Unlocked(2,1) && !m.Unlocked(3,1));
        return m;
    }
    static void EvolveFirst(PetLifeModel m){
        Check(m.Evolve() && !m.Evolve() && m.Data.Toys[1]==1);
        Check(m.Data.Drops==2 && m.Data.Crystals==0 && m.Data.Wins==0);
        Check(m.Data.Paced && m.Goal.XP==125 && m.NextMoltDay==2 && m.Goal.Fresh==8);
    }
    static void FinishSecond(PetLifeModel m){
        var d=m.Data;
        Check(!m.Ready && !m.Evolve() && d.Stage==1 && m.NeedsCampaign);
        Check(m.Cleared(1,3) && m.Unlocked(1,4) && !m.Unlocked(1,5));
        Check(m.Begin(1,4) && m.Win() && m.Reward() && m.NeedsCampaign);
        Check(m.Begin(1,5) && m.Win() && m.Reward() && !m.NeedsCampaign && !m.Unlocked(1,6));
        while(d.Wins<m.Goal.Fresh)Check(!m.Ready && m.Begin(0) && m.Win() && m.Reward());
        if(d.Need[0]<65)Check(m.Feed(0));
        Check(m.Sleep() && !m.Evolve());
        now+=m.Remaining;m.Tick();
        Check(d.PetDay==2 && d.XP>=125 && m.Ready && m.Evolve() && m.Unlocked(1,6));
        Check(d.Stage==2 && d.Toys[3]==1 && d.Crystals==0 && d.Drops==18 && m.Goal.XP==700);
    }
    static void Main(string[] args){
        for(int age=1;age<=4;age++){
            string dir=Path.Combine(args[0],"age-"+age);
            var m=Welcome(dir,age);
            EvolveFirst(m);
            Check(m.Begin(1,3)); // Bank & Slide is now possible immediately after care.
            var id=m.Data.Run.Id;
            m=Open(dir);
            Check(m.Data.Run.Id==id && m.Begin(1,3) && m.Data.Need[2]==78 && m.Win(id));
            m=Open(dir);
            Check(m.Data.Run.Won && m.Reward(-1,id) && !m.Reward(-1,id));
            m=Open(dir);
            Check(m.Clears(1,3)==1 && m.Data.Wins==0 && m.Data.Drops==2 && m.Total==5 && m.Data.XP==51);
            Check(!m.Ready && !m.Evolve() && !m.NoticeHunger());
            now+=7*86400;
            m.Tick();
            Check(m.Data.Recovery==1 && !m.CanTrain); // Normal ageing resumes.
        }
        // Check every choice twice in both orders. Two ordinary drills
        // cannot bypass the campaign, two rooms cannot replace training.
        for(int first=0;first<8;first++)for(int second=0;second<8;second++){
            var m=Welcome(null,1);
            for(int s=0;s<4;s++)Check(!m.ArcadeUnlocked(s,0) && !m.BeginArcade(s,0));
            EvolveFirst(m);
            for(int s=0;s<4;s++)Check(m.ArcadeUnlocked(s,0) && !m.ArcadeUnlocked(s,1));
            Check(m.Play(1));
            foreach(int game in new[]{first,second}){
                bool begin=game==1?m.Begin(1,3):game<4?m.Begin(game):m.BeginArcade(game-4,0);
                Check(begin && m.Win() && m.Reward());
            }
            bool mixed=(first==1)!=(second==1);
            Check(!m.Ready && !m.Evolve() && m.Data.Need[2]==72);
            if(!mixed){
                Check(!m.Evolve());
                Check((first==1?m.Begin(0):m.Begin(1,3)) && m.Win() && m.Reward());
            }else Check(m.Data.Crystals==2 && m.Data.Drops==12 && m.Total==15);
            while(m.Data.Wins<4){
                Check(!m.Evolve() && m.Begin(0) && m.Win() && m.Reward());
            }
            if(m.Data.Need[2]<60)Check(m.Sunbathe(12) && m.Feed(0));
            Check(!m.Ready && m.SunLeft==(first==1 && second==1?0:30) && m.Data.PetDay==1);
            // Three drills pay six XP. Replaying C04 adds seven plus four from food/sun.
            Check(m.Data.Toys[3]==0 && m.Data.Stage==1 && m.Data.XP==(first==1 && second==1?68:57));
            if(mixed)Check(m.Data.Drops==22 && m.Data.Crystals==4 && m.Data.Need.SequenceEqual(new double[]{63,88,60,100}));
            FinishSecond(m);
            for(int s=0;s<4;s++)Check(m.ArcadeUnlocked(s,1)==(first==s+4 || second==s+4));
        }
        // Players may sample all four new games before E2 without paying,
        // watching ads, spending the sunlight session or waiting for a nap.
        var sampler=Welcome(null,1);
        EvolveFirst(sampler);
        for(int s=0;s<4;s++){
            Check(sampler.BeginArcade(s,0) && sampler.Win() && sampler.Reward());
            Check(sampler.ArcadeClears(s,0)==1 && !sampler.ArcadeUnlocked(s,1));
        }
        Check(sampler.Data.Need.SequenceEqual(new double[]{63,88,60,85}) && sampler.Data.Wins==5);
        Check(!sampler.Ready && !sampler.Evolve() && sampler.SunLeft==30);
        Check(sampler.Begin(1,3) && sampler.Win() && sampler.Reward() && sampler.Sunbathe(12) && sampler.Feed(0) && !sampler.Evolve());
        FinishSecond(sampler);
        for(int s=0;s<4;s++)Check(sampler.ArcadeUnlocked(s,1));
        var extra=Welcome(null,4);
        Check(!extra.Begin(1,3) && extra.Ready);
        EvolveFirst(extra);
        Check(extra.Begin(1,3) && extra.Win() && extra.Reward() && extra.Data.Crystals==0);
        Check(extra.Begin(0) && extra.Win() && extra.Reward() && !extra.Ready);
        Check(extra.Data.Need[2]==72 && extra.Sunbathe(12) && !extra.Evolve());
        for(int k=0;k<2;k++)Check(extra.Begin(k+2) && extra.Win() && extra.Reward());
        Check(!extra.Evolve() && extra.Data.Drops==22 && extra.Data.Crystals==4 && extra.Data.Need[2]==88 && extra.SunLeft==0);
        FinishSecond(extra);
        Console.WriteLine($"PET_GLASS_INTRO_PASS {checks} checks, all 4 age groups, interrupted saves, 7-day absences, S13 before/after E1, 64 post-E1 classic/arcade pairs");
    }
}
