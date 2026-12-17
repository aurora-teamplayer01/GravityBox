using System;
using System.IO;
using System.Security.Cryptography;

namespace AlienPet.Abyss
{
    // Two independent generations. A durable rename commits a single transaction,
    // including the wallet, pending shot, care window and any new album page.
    // A torn temp file has no authority. A digest detects corruption, not cheats.
    internal sealed class PetArchive
    {
        const int Magic=0x464c4743; // CGLF
        const int Version=6, DigestBytes=32, MaxBytes=16384;
        readonly string directory;
        public byte[] Previous {get;private set;}

        public PetArchive(string directory){this.directory=directory;}
        string Slot(int i)=>Path.Combine(directory,"coghe-life-"+i+".sav");

        public PetState Read(){
            PetState best=null;
            bool found=false;
            for(int i=0;i<2;i++){
                string path=Slot(i);
                if(!File.Exists(path))continue;
                found=true;
                try {
                    Check(new FileInfo(path).Length<=MaxBytes);
                    var raw=File.ReadAllBytes(path);
                    var p=Decode(raw);
                    Check((p.Revision&1)==i);
                    if(best==null || best.Revision<p.Revision){best=p;Previous=raw;}
                }
                catch(InvalidDataException){}
                catch(EndOfStreamException){}
                catch(FormatException){}
                catch(ArgumentException){}
            }
            if(found && best==null)throw new InvalidDataException("Save could not be loaded. Your files have been preserved.");
            return best;
        }

        public void Write(PetState p){
            Validate(p);
            byte[] raw=Encode(p);
            Directory.CreateDirectory(directory);
            string path=Slot((int)(p.Revision&1)), temp=path+".tmp";
            using(var f=new FileStream(temp,FileMode.Create,FileAccess.Write,FileShare.None)){
                f.Write(raw,0,raw.Length);
                f.Flush(true);
            }
            // Only discard the *older* slot. Even platforms lacking atomic
            // File.Replace keep the previous valid generation across a power cut.
            if(File.Exists(path))File.Delete(path);
            File.Move(temp,path);
            Previous=raw;
        }

        static void Check(bool valid){
            if(!valid)throw new InvalidDataException("Invalid COghe save.");
        }
        static void Validate(PetState p){
            Check(p.Revision>0 && p.Now>=0 && p.LastCare<=p.Now && p.Born<=p.Now &&
                p.Age>=0 && p.Age<=4 && (!p.Intro || (p.Age>0 && p.Born>=0)) &&
                p.Stage>=0 && p.Stage<=9 && p.Recovery>=0 && p.Recovery<=3 &&
                p.XP>=0 && p.XP%2==0 && p.Drops>=0 && p.Crystals>=0 &&
                p.Reserved>=0 && p.Reserved<=p.Drops && p.Wins>=0 &&
                p.Sun>=0 && p.Sun<=12 && p.Bath>=0 && p.Bath<=2 &&
                p.BathMask>=0 && p.BathMask<(p.Bath==2?3:7) &&
                p.SleepId<=p.Revision && (p.Recovery!=2 || p.Sleeping) &&
                (!p.Sleeping || (p.SleepEnd>p.Now && p.SleepEnd-p.Now<=3600 &&
                                   (p.Recovery==0 || p.Recovery==2 || p.Recovery==3))));
            Check(p.SunStart>=0 && p.SunStart<=p.Now+1 && p.SunUsed>=0 &&
                p.SunUsed<=PetLifeModel.SunBudget && (p.SunStart==0)==(p.SunUsed==0));
            foreach(long t in p.TrainingXPTime)Check(t>=0 && t<=p.Now+1);
            for(int i=0;i<4;i++)Check(p.Need[i]>=0 && p.Need[i]<=100 &&
                p.Credit[i]>=0 && p.Credit[i]<30 && p.Stats[i]>=p.Album[p.Stage].Stats[i]);
            for(int i=0;i<8;i++)Check(p.Care[i]>=0 && p.XPTime[i]>=0 && p.XPTime[i]<=p.Now+1);
            for(int i=0;i<9;i++)Check((p.Toys[i]==0 || p.Toys[i]==1) && p.ToyPlays[i]>=0 &&
                p.VisitPlays[i]>=0 && p.VisitPlays[i]<=3 && p.PeriodPlays[i]>=0);
            for(int i=0;i<p.Clears.Length;i++)
                Check(p.Clears[i]>=0 && (p.Clears[i]>0)==((p.Lessons&(1<<i))!=0));
            Check(p.Opening>=0 && p.Opening<=8);
            if(p.Opening>0){
                Check(p.Intro && (!p.Guided || (p.Stage==0 && p.Run==null && p.Recovery==0 && !p.Sleeping)));
                for(int i=0;i<Math.Min(3,p.Opening-1);i++)Check(p.Clears[PetLifeModel.LessonIndex(1,i)]>0);
            }
            if(p.Run!=null){
                var r=p.Run;
                Check(r.Lights>=0 && r.Lights<=7 && !p.Sleeping && p.Recovery==0 && r.Id!=null && r.Id.Length==32 &&
                    p.Level>=PetLifeModel.RequiredLevel(r.Skill,r.Lesson,p.Stage,p.Opening) && r.Bonus>=0 &&
                    r.Bonus<4 && r.Bonus!=r.Skill && r.CleanCost>=0 && r.CleanCost<=3);
            }
        }

        // Explicit, fixed-width fields avoid reflection and platform-specific
        // handling of null objects in Unity serialization on IL2CPP.
        static void Write(BinaryWriter w,int[] a){foreach(int n in a)w.Write(n);}
        static void Write(BinaryWriter w,long[] a){foreach(long n in a)w.Write(n);}
        static void Read(BinaryReader r,int[] a){for(int i=0;i<a.Length;i++)a[i]=r.ReadInt32();}
        static void Read(BinaryReader r,long[] a){for(int i=0;i<a.Length;i++)a[i]=r.ReadInt64();}
        static byte[] Encode(PetState p){
            using(var mem=new MemoryStream(1536+p.Album.Count*360))
            using(var w=new BinaryWriter(mem)){
                w.Write(Magic);w.Write(Version);w.Write(p.Revision);w.Write(p.Seed);
                w.Write(p.Age);w.Write(p.Dye);w.Write(p.PreviousDye);
                w.Write(p.Intro);w.Write(p.Sound);w.Write(p.Reduced);
                foreach(double n in p.Need)w.Write(n);
                foreach(double n in p.Credit)w.Write(n);
                Write(w,p.Stats);Write(w,p.Care);Write(w,p.XPTime);
                w.Write(p.XP);w.Write(p.Drops);w.Write(p.Crystals);w.Write(p.Reserved);w.Write(p.Wins);
                w.Write(p.Bath);w.Write(p.BathMask);w.Write(p.BathSwirls);w.Write(p.Sun);
                w.Write(p.Recovery);w.Write(p.Soothed);w.Write(p.Washed);w.Write(p.Played);
                w.Write(p.SleepEnd);w.Write(p.SleepId);w.Write(p.Now);w.Write(p.LastCare);w.Write(p.Born);
                w.Write(p.SunCredit);w.Write(p.SleepCredit);w.Write(p.LastPlay);
                Write(w,p.Toys);Write(w,p.ToyPlays);Write(w,p.VisitPlays);Write(w,p.PeriodPlays);
                w.Write(p.LastToy);w.Write(p.LastSkill);w.Write(p.Lessons);
                var run=p.Run;
                w.Write(run!=null);
                if(run!=null){
                    w.Write(run.Id);w.Write(run.Skill);w.Write(run.Lesson);w.Write(run.Bonus);
                    w.Write(run.Won);w.Write(run.CleanCost);
                }
                w.Write(p.Album.Count);
                foreach(var m in p.Album){
                    w.Write(m.When);w.Write(m.Revision);w.Write(m.Stage);w.Write(m.Family);
                    w.Write(m.Dye);w.Write(m.Toy);w.Write(m.Skill);
                    Write(w,m.Stats);Write(w,m.Care);Write(w,m.ToyPlays);Write(w,m.Genes);
                }
                Write(w,p.Clears);
                if(run!=null){w.Write(run.Original);w.Write(run.Lights);}
                w.Write(p.LegacyLadder);
                w.Write((byte)p.Opening);
                Write(w,p.TrainingXPTime);
                w.Write(p.SunStart);w.Write(p.SunUsed);
                w.Flush();
                using(var hash=SHA256.Create())w.Write(hash.ComputeHash(mem.GetBuffer(),0,(int)mem.Length));
                return mem.ToArray();
            }
        }
        public static PetState Decode(byte[] raw){
            int n=raw.Length-DigestBytes;
            Check(n>=8 && raw.Length<=MaxBytes);
            using(var hash=SHA256.Create()){
                var digest=hash.ComputeHash(raw,0,n);
                for(int i=0;i<DigestBytes;i++)Check(raw[n+i]==digest[i]);
            }
            using(var mem=new MemoryStream(raw,0,n,false))
            using(var r=new BinaryReader(mem)){
                Check(r.ReadInt32()==Magic);
                int format=r.ReadInt32();
                if(format<1 || format>Version)throw new NotSupportedException("A newer COghe save requires a compatible game.");
                var p=new PetState();
                p.Revision=r.ReadInt64();p.Seed=r.ReadString();
                p.Age=r.ReadInt32();p.Dye=r.ReadInt32();p.PreviousDye=r.ReadInt32();
                p.Intro=r.ReadBoolean();p.Sound=r.ReadBoolean();p.Reduced=r.ReadBoolean();
                for(int i=0;i<4;i++)p.Need[i]=r.ReadDouble();
                for(int i=0;i<4;i++)p.Credit[i]=r.ReadDouble();
                Read(r,p.Stats);Read(r,p.Care);Read(r,p.XPTime);
                p.XP=r.ReadInt32();p.Drops=r.ReadInt32();p.Crystals=r.ReadInt32();p.Reserved=r.ReadInt32();p.Wins=r.ReadInt32();
                p.Bath=r.ReadInt32();p.BathMask=r.ReadInt32();p.BathSwirls=r.ReadInt32();p.Sun=r.ReadSingle();
                p.Recovery=r.ReadInt32();p.Soothed=r.ReadBoolean();p.Washed=r.ReadBoolean();p.Played=r.ReadBoolean();
                p.SleepEnd=r.ReadInt64();p.SleepId=r.ReadInt64();p.Now=r.ReadInt64();p.LastCare=r.ReadInt64();p.Born=r.ReadInt64();
                p.SunCredit=r.ReadDouble();p.SleepCredit=r.ReadDouble();p.LastPlay=r.ReadInt64();
                Read(r,p.Toys);Read(r,p.ToyPlays);Read(r,p.VisitPlays);Read(r,p.PeriodPlays);
                p.LastToy=r.ReadInt32();p.LastSkill=r.ReadInt32();p.Lessons=r.ReadInt32();
                if(r.ReadBoolean())p.Run=new PetRun{Id=r.ReadString(),Skill=r.ReadInt32(),Lesson=r.ReadInt32(),
                    Bonus=r.ReadInt32(),Won=r.ReadBoolean(),CleanCost=r.ReadDouble()};
                int pages=r.ReadInt32();
                Check(pages>=1 && pages<=10);
                for(int j=0;j<pages;j++){
                    var page=new PetMemory{When=r.ReadInt64(),Revision=r.ReadInt64(),Stage=r.ReadInt32(),
                        Family=r.ReadInt32(),Dye=r.ReadInt32(),Toy=r.ReadInt32(),Skill=r.ReadInt32(),
                        Stats=new long[4],Care=new long[8],ToyPlays=new int[9],Genes=new int[Lineage.RecipeSize]};
                    Read(r,page.Stats);Read(r,page.Care);Read(r,page.ToyPlays);Read(r,page.Genes);
                    // v5 albums can mix frozen legacy pages with new molts.
                    if(format>=5 && page.Genes[0]==2){
                        Array.Resize(ref page.Genes,Lineage.PetRecipeSize);
                        for(int i=Lineage.RecipeSize;i<page.Genes.Length;i++)page.Genes[i]=r.ReadInt32();
                    }
                    Check(page.Stage==j && page.Revision<=p.Revision && page.When<=p.Now);
                    page.Form=new Lineage(p.Seed,j,page.Family,page.Stats,page.Genes,j==0?null:p.Album[j-1].Form);
                    if(j>0){
                        var old=p.Album[j-1];
                        Check(page.Form.Echo==old.Family && page.Revision>old.Revision && page.When>=old.When);
                        for(int i=0;i<4;i++)Check(page.Stats[i]>=old.Stats[i]);
                    }
                    p.Album.Add(page);
                }
                if(format==1){
                    // Only first completion is provable in the v1 bitmask.
                    // Preserve the original objective for an in-progress replay.
                    for(int i=0;i<p.Clears.Length;i++)p.Clears[i]=(p.Lessons>>i)&1;
                    if(p.Run!=null && PetLifeModel.LessonLevel(p.Run.Skill,p.Run.Lesson)!=int.MaxValue)
                        p.Run.Original=p.Clears[PetLifeModel.LessonIndex(p.Run.Skill,p.Run.Lesson)]!=0;
                }else{
                    Read(r,p.Clears);
                    if(p.Run!=null){p.Run.Original=r.ReadBoolean();p.Run.Lights=r.ReadInt32();}
                }
                p.LegacyLadder=format<3 ? p.Stage>=2 : r.ReadBoolean();
                if(format>=4)p.Opening=r.ReadByte();
                if(format>=6){
                    Read(r,p.TrainingXPTime);
                    p.SunStart=r.ReadInt64();p.SunUsed=r.ReadDouble();
                }else Check(p.XP%10==0);
                Check(!p.LegacyLadder || p.Stage>=2);
                Check(mem.Position==mem.Length);
                Validate(p);
                return p;
            }
        }
    }
}
