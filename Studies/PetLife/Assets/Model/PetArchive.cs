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
        // Use the oldest layout that can represent this save. v19 expands
        // access to 64 bits and puts stars in each persistent room record.
        const int Version=16, EggVersion=17, RewardVersion=18, ExpandedVersion=19, TempoVersion=20, BondVersion=21, GrowthVersion=22;
        const int LegacyRooms=30, FluxRooms=40, DigestBytes=32, MaxBytes=16384;
        // Persistent Cxx IDs in display order. Never recycle an ID. The first
        // ten additionally keep their v1..v11 lesson slots as a compatibility check.
        static readonly byte[] RoomIds=new byte[PetLifeModel.CampaignLength]{
            1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,
            21,22,23,24,25,26,27,28,29,30,31,32,33,34,35,36,37,38,39,40,
            41,42,43,44,45,46,47,48,49,50
        };
        const int LegacyTrainingCost=12, LegacySunBudget=40, Hour=3600;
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
            Check(!p.Paced || (p.Opening>0 && !p.LegacyLadder));
            Check(p.Revision>0 && p.Now>=0 && p.LastCare<=p.Now && p.Born<=p.Now &&
                (uint)p.Parasites<=3 && p.ExtraMeals>=0 && p.ExtraMeals<=PetLifeModel.MaxExtraMeals &&
                p.Age>=0 && p.Age<=4 && (!p.Intro || (p.Age>0 && p.Born>=0)) &&
                p.Stage>=0 && p.Stage<=PetLifeModel.MaxStage && p.PetDay>=1 && p.Recovery>=0 && p.Recovery<=3 &&
                p.XP>=0 && p.XP<PetLifeModel.FloorXP(int.MaxValue) && p.Drops>=0 && p.Crystals>=0 &&
                p.Reserved>=0 && p.Reserved<=p.Drops && p.Wins>=0 &&
                p.Sun>=0 && p.Sun<=12 && p.Bath>=0 && p.Bath<=2 &&
                p.BathMask>=0 && p.BathMask<(p.Bath==2?3:7) &&
                p.SleepId<=p.Revision && (p.Recovery!=2 || p.Sleeping));
            long day=p.Now/(24*Hour);
            Check(p.GiftDay>=-1 && p.GiftDay<=day && (!p.GiftDoubled || p.GiftDay>=0) &&
                p.EnergyDay>=-1 && p.EnergyDay<=day);
            if(p.Incubating || p.HatchReveal){
                Check(p.Intro && !p.Guided && p.Run==null && !p.Sleeping);
                if(p.HatchReveal)Check(!p.Incubating && p.Stage>0);
                if(p.Incubating){
                    var m=p.PendingMolt;
                    Check(p.Stage<PetLifeModel.MaxStage && m.Stage==p.Stage+1 &&
                        m.Revision>p.Album[p.Stage].Revision && m.Revision<=p.Revision &&
                        m.When>=p.Album[p.Stage].When && m.When<=p.Now &&
                        p.MoltEnd>=m.When && p.MoltEnd-m.When<=PetLifeModel.IncubationTime(m.Stage) &&
                        p.MoltSkips>=0 && p.MoltSkips<=PetLifeModel.MoltLimit(m.Stage) &&
                        p.MoltCrystals>0 && p.MoltDrops==3L*p.MoltCrystals &&
                        m.Form.Echo==p.Album[p.Stage].Family && m.Dye==0 && m.Ink.SameAs(p.Ink));
                    for(int i=0;i<4;i++)Check(m.Stats[i]==p.Stats[i]);
                }
            }
            if(p.Sleeping){
                Check(p.SleepStarted>=0 && p.SleepStarted<=p.Now && p.SleepEnd>p.Now &&
                    p.SleepEnd-p.SleepStarted<=Hour && p.Recovery!=1 &&
                    (p.Recovery!=2 || p.SleepEnd-p.SleepStarted==Hour));
            }else Check(p.SleepStarted==0);
            Check(p.SunStart>=0 && p.SunStart<=p.Now+1 && p.SunUsed>=0 &&
                p.SunUsed<=Math.Max(LegacySunBudget,PetLifeModel.SunBudget) && (p.SunStart==0)==(p.SunUsed==0));
            foreach(long t in p.TrainingXPTime)Check(t>=0 && t<=p.Now+1);
            Check(p.CareSeconds>=0 && p.CareSeconds<=p.Now-p.Album[p.Stage].When);
            foreach(double area in p.CareIntegral)Check(area>=0 && area<=100.0*p.CareSeconds);
            for(int i=0;i<4;i++)Check(p.Need[i]>=0 && p.Need[i]<=100 &&
                p.Credit[i]>=0 && p.Credit[i]<30 && p.Stats[i]>=p.Album[p.Stage].Stats[i]);
            for(int i=0;i<8;i++)Check(p.Care[i]>=0 && p.XPTime[i]>=0 && p.XPTime[i]<=p.Now+1);
            for(int i=0;i<9;i++)Check((p.Toys[i]==0 || p.Toys[i]==1) && p.ToyPlays[i]>=0 &&
                p.VisitPlays[i]>=0 && p.VisitPlays[i]<=3 && p.PeriodPlays[i]>=0);
            for(int i=0;i<p.Clears.Length;i++)
                Check(p.Clears[i]>=0 && (p.Clears[i]>0)==((p.Lessons&(1<<i))!=0));
            for(int i=PetLifeModel.FirstCampaignLength;i<RoomIds.Length;i++)Check(p.CampaignClears(i)>=0);
            for(int i=0;i<p.ArcadeClears.Length;i++){
                Check(p.ArcadeClears[i]==0 || (p.ArcadeClears[i]>0 && PetLifeModel.ArcadeEligible(p,i%4,i/4)));
                Check(p.ArcadeBest[i]>=0 && (p.ArcadeBest[i]==0 || p.ArcadeClears[i]>0));
            }
            Check(p.TrainingWins>=0 && p.CampaignWins>=0 && p.LastTriple>=0 && p.LastTriple<=p.Now+1 &&
                p.LastMission>=0 && p.LastMission<=p.Now+1 && (uint)p.Rotation<PetLifeModel.CampaignLength &&
                p.LastRevisit>=-1 && p.LastRevisit<PetLifeModel.CampaignLength &&
                (ulong)p.CampaignAccess<(1UL<<PetLifeModel.CampaignLength));
            for(int i=0;i<p.AgilityClears.Length;i++){
                Check(p.AgilityClears[i]==0 || (p.AgilityClears[i]>0 &&
                    PetLifeModel.AgilityEligible(p,i/PetLifeModel.ArcadeTiers,i%PetLifeModel.ArcadeTiers)));
                Check(p.AgilityBest[i]>=0 && (p.AgilityBest[i]==0 || p.AgilityClears[i]>0));
            }
            Check(p.Opening>=0 && p.Opening<=8);
            if(p.Opening>0){
                Check(p.Intro && (!p.Guided || (p.Stage==0 && p.Run==null && p.Recovery==0 && !p.Sleeping)));
                for(int i=0;i<Math.Min(3,p.Opening-1);i++)Check(p.Clears[PetLifeModel.LessonIndex(1,i)]>0);
            }
            if(p.Run!=null){
                var r=p.Run;
                Check((uint)r.Booster<=255 && (r.Campaign || r.Booster==0));
                Check(r.SpentBugs<=7 && r.Defeat<=3 && (r.Campaign || (r.SpentBugs==0 && r.Defeat==0)) &&
                    (r.Defeat==0 || (!r.Won && r.Lesson>=(r.Defeat==3?11:15))));
                // Bit 7 identifies unordered seals. Older saves can still
                // contain a route station in these same room slots. Accept
                // it for backwards compatibility, never as a seal mask.
                Check(r.AirStop==0 || (r.Campaign && r.Lesson>=10 &&
                    ((PetLifeModel.FreeLayout(r.Lesson) && r.AirStop>=128 && r.AirStop<176) ||
                    (r.Lesson<FluxRooms && (r.Lesson>=15 || (r.Booster&32)!=0) && r.AirStop<=(r.Lesson<20?r.Lesson+5:r.Lesson<LegacyRooms?42:64)))));
                Check(!r.Revived || (r.Campaign && r.Lesson>=11));
                if(r.Legacy && r.Skill==1)Check((uint)r.Lesson<PetLifeModel.FirstCampaignLength);
                Check(r.EnergyCost==PetLifeModel.TrainingCost || r.EnergyCost==LegacyTrainingCost);
                Check(r.Lights>=0 && r.Lights<=7 && !p.Sleeping && p.Recovery==0 && r.Id!=null && r.Id.Length==32 &&
                    r.Bonus>=0 && r.Bonus<4 && r.Bonus!=r.Skill && r.CleanCost>=0 && r.CleanCost<=3);
                Check(r.ArcadeScore>=0 && (r.ArcadeScore==0 || (r.Arcade && r.Won)));
                Check(r.AgilityGame==-1 || (!r.Legacy && r.Arcade && r.Skill==1 && r.AgilityGame>=0));
                if(r.Arcade)Check(!r.Original && r.Lights==0 && (r.AgilityGame>=0?
                    PetLifeModel.AgilityEligible(p,r.AgilityGame,r.Lesson):PetLifeModel.ArcadeEligible(p,r.Skill,r.Lesson)));
                else Check(p.Level>=PetLifeModel.RequiredLevel(r.Skill,r.Lesson,p.Stage,p.Opening));
            }
        }

        // Explicit, fixed-width fields avoid reflection and platform-specific
        // handling of null objects in Unity serialization on IL2CPP.
        static void Write(BinaryWriter w,int[] a){foreach(int n in a)w.Write(n);}
        static void Write(BinaryWriter w,long[] a){foreach(long n in a)w.Write(n);}
        static void Read(BinaryReader r,int[] a){for(int i=0;i<a.Length;i++)a[i]=r.ReadInt32();}
        static void Read(BinaryReader r,long[] a){for(int i=0;i<a.Length;i++)a[i]=r.ReadInt64();}
        static void WriteMemory(BinaryWriter w,PetMemory m){
            w.Write(m.When);w.Write(m.Revision);w.Write(m.Stage);w.Write(m.Family);
            w.Write(m.Dye);w.Write(m.Toy);w.Write(m.Skill);
            Write(w,m.Stats);Write(w,m.Care);Write(w,m.ToyPlays);Write(w,m.Genes);
        }
        static PetMemory ReadMemory(BinaryReader r,PetState p,int j,int format){
            var page=new PetMemory{When=r.ReadInt64(),Revision=r.ReadInt64(),Stage=r.ReadInt32(),
                Family=r.ReadInt32(),Dye=r.ReadInt32(),Toy=r.ReadInt32(),Skill=r.ReadInt32(),
                Stats=new long[4],Care=new long[8],ToyPlays=new int[9],Genes=new int[Lineage.RecipeSize]};
            Read(r,page.Stats);Read(r,page.Care);Read(r,page.ToyPlays);Read(r,page.Genes);
            // Albums can mix original, species (v5) and care (v8) recipes.
            if(format>=5 && page.Genes[0]==2 || format>=8 && page.Genes[0]==3){
                Array.Resize(ref page.Genes,page.Genes[0]==2?Lineage.PetRecipeSize:Lineage.CareRecipeSize);
                for(int i=Lineage.RecipeSize;i<page.Genes.Length;i++)page.Genes[i]=r.ReadInt32();
            }
            Check(page.Stage==j && page.Revision<=p.Revision && page.When<=p.Now);
            page.Form=new Lineage(p.Seed,j,page.Family,page.Stats,page.Genes,j==0?null:p.Album[j-1].Form);
            if(j>0){
                var old=p.Album[j-1];
                Check(page.Form.Echo==old.Family && page.Revision>old.Revision && page.When>=old.When);
                for(int i=0;i<4;i++)Check(page.Stats[i]>=old.Stats[i]);
            }
            return page;
        }
        static bool NeedsMoreRooms(PetState p,int capacity){
            if(p.Rotation>=capacity || p.LastRevisit>=capacity || (p.CampaignAccess>>capacity)!=0 ||
                (p.Run?.Campaign==true && p.Run.Lesson>=capacity))return true;
            for(int i=capacity;i<RoomIds.Length;i++)
                if(RoomIds[i]<=capacity || p.CampaignClears(i)!=0 || p.BestStars[i]!=0)return true;
            return false;
        }
        static byte[] Encode(PetState p){
            using(var mem=new MemoryStream(1536+p.Album.Count*360))
            using(var w=new BinaryWriter(mem)){
                bool egg=p.Incubating || p.HatchReveal;
                bool expanded=p.Paced || NeedsMoreRooms(p,LegacyRooms);
                bool tempo=p.Paced || expanded && NeedsMoreRooms(p,FluxRooms);
                bool rewards=expanded || p.GiftDay>=0 || p.EnergyDay>=0 || p.Run?.Revived==true;
                int format=p.Paced?GrowthVersion:tempo?TempoVersion:expanded?ExpandedVersion:rewards?RewardVersion:egg?EggVersion:Version;
                w.Write(Magic);w.Write(format);w.Write(p.Revision);w.Write(p.Seed);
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
                foreach(var m in p.Album)WriteMemory(w,m);
                Write(w,p.Clears);
                if(run!=null){w.Write(run.Original);w.Write(run.Lights);}
                w.Write(p.LegacyLadder);
                w.Write((byte)p.Opening);
                Write(w,p.TrainingXPTime);
                w.Write(p.SunStart);w.Write(p.SunUsed);
                Write(w,p.ArcadeClears);Write(w,p.ArcadeBest);
                if(run!=null){w.Write(run.Arcade);w.Write(run.ArcadeScore);}
                w.Write(p.CareSeconds);
                foreach(double area in p.CareIntegral)w.Write(area);
                w.Write(p.PetDay);w.Write(p.SleepStarted);
                if(run!=null)w.Write(run.EnergyCost);
                w.Write(p.TrainingWins);w.Write(p.CampaignWins);w.Write(p.CampaignThisStage);
                w.Write(p.LastTriple);w.Write(p.LastMission);w.Write(p.Rotation);
                w.Write(p.LastRevisit);
                if(expanded)w.Write(p.CampaignAccess);else w.Write((int)p.CampaignAccess);
                Write(w,p.AgilityClears);Write(w,p.AgilityBest);
                if(run!=null){w.Write(run.Legacy);w.Write(run.AgilityGame);}
                WriteInk(w,p.Ink);
                foreach(var page in p.Album)WriteInk(w,page.Ink);
                w.Write((byte)p.ExtraMeals);
                // v14 uses the same 5-byte room records and optional air stop.
                w.Write((byte)p.Parasites);
                w.Write(run?.SpentBugs??(byte)0);
                w.Write(run?.Defeat??(byte)0);
                // Keep v19 until the first C41+ data. A distinct format makes a
                // v19 reader protect the newer profile instead of treating the
                // longer roster as damage and rolling back to an older slot.
                int count=tempo?RoomIds.Length:expanded?FluxRooms:LegacyRooms;
                if(!expanded){
                    ulong stars=0;
                    for(int i=0;i<count;i++)stars|=(ulong)p.BestStars[i]<<(2*(RoomIds[i]-1));
                    w.Write(stars);
                }
                w.Write((byte)(run?.Booster??0));
                w.Write((byte)count);
                for(int i=0;i<count;i++){
                    Check(p.BestStars[i]<=3);
                    w.Write(RoomIds[i]);
                    w.Write(p.CampaignClears(i));
                    if(expanded)w.Write(p.BestStars[i]);
                }
                // This fixed-width block precedes the optional checkpoint. A
                // v18 save can also hold an egg instead of a campaign ticket.
                if(rewards){
                    w.Write(p.GiftDay);w.Write(p.EnergyDay);
                    w.Write(p.GiftDoubled);w.Write(run?.Revived==true);w.Write(egg);
                }
                if(run!=null && run.AirStop>0)w.Write(run.AirStop);
                if(egg){
                    w.Write(p.HatchReveal);
                    if(p.Incubating){
                        w.Write(p.MoltEnd);w.Write(p.MoltSkips);
                        w.Write(p.MoltDrops);w.Write(p.MoltCrystals);
                        WriteMemory(w,p.PendingMolt);
                        WriteInk(w,p.PendingMolt.Ink);
                    }
                }
                w.Flush();
                using(var hash=SHA256.Create())w.Write(hash.ComputeHash(mem.GetBuffer(),0,(int)mem.Length));
                return mem.ToArray();
            }
        }
        // The paid ticket, replay cursor and unlock mask are offsets into the
        // roster as it was written. Remap them by ID along with clear counts.
        static void ReadRooms(BinaryReader r,PetState p,int format){
            const int initial=PetLifeModel.FirstCampaignLength;
            int count=format>=12?r.ReadByte():initial;
            int limit=format>=TempoVersion?RoomIds.Length:format>=ExpandedVersion?FluxRooms:format>=15?LegacyRooms:20;
            Check(count>=initial && count<=limit);
            int rotation=p.Rotation,last=p.LastRevisit;
            long access=p.CampaignAccess;
            int pending=p.Run?.Campaign==true?p.Run.Lesson:-1;
            Check((uint)rotation<count && last>=-1 && last<count && (ulong)access<(1UL<<count));
            if(p.Run?.Campaign==true)Check((uint)pending<count);
            if(format<12)return;
            long seen=0;
            p.CampaignAccess=0;
            for(int slot=0;slot<count;slot++){
                byte id=r.ReadByte();
                int room=Array.IndexOf(RoomIds,id);
                int clears=r.ReadInt32();
                Check(id<=limit && room>=0 && (seen&(1L<<room))==0 && clears>=0);
                seen|=1L<<room;
                if(format>=ExpandedVersion){
                    p.BestStars[room]=r.ReadByte();
                    Check(p.BestStars[room]<=3);
                }
                if(room<initial)Check(p.CampaignClears(room)==clears);
                else p.SetCampaignClears(room,clears);
                if(slot==rotation)p.Rotation=room;
                if(slot==last)p.LastRevisit=room;
                if(slot==pending)p.Run.Lesson=room;
                if((access&(1L<<slot))!=0)p.CampaignAccess|=1L<<room;
            }
            const int originalMask=(1<<initial)-1;
            Check((seen&originalMask)==originalMask);
        }
        // Keep exact float weights: relaunch and album replay must not
        // progressively quantize a colour. Empty designs cost just one byte.
        static void WriteInk(BinaryWriter w,PetInkMix ink){
            Check(ink!=null && ink.Valid);
            w.Write(!ink.Empty);
            if(ink.Empty)return;
            foreach(int id in ink.Inks)w.Write((byte)id);
            foreach(float value in ink.Amount)w.Write(value);
        }
        static void ReadInk(BinaryReader r,PetInkMix ink){
            byte present=r.ReadByte();
            if(present==0)return;
            Check(present==1);
            for(int i=0;i<ink.Inks.Length;i++)ink.Inks[i]=r.ReadByte();
            for(int i=0;i<ink.Amount.Length;i++)ink.Amount[i]=r.ReadSingle();
            Check(!ink.Empty && ink.Valid);
        }
        static void MigratePetDay(PetState p){
            // Convert only the time observed by the old save. The new counter
            // advances on completed sleep, never by reopening the archive.
            long observed=p.Intro && p.Born>=0 ? 1+(p.Now-p.Born)/(24*Hour) : 1;
            int next=PetLifeModel.DayForStage(Math.Min(PetLifeModel.MaxStage,p.Stage+1));
            p.PetDay=Math.Max(Math.Max(1,next),(int)Math.Min(observed,int.MaxValue));
            if(p.Sleeping)p.SleepStarted=p.SleepEnd-Hour;
            if(p.Run!=null)p.Run.EnergyCost=LegacyTrainingCost;
            // The old rolling window used a timestamp plus one (zero = unused).
            if(p.SunStart>0 && p.Now+1-p.SunStart>=24*Hour){
                Check(p.SunUsed>0 && p.SunUsed<=LegacySunBudget);
                p.SunStart=0;
                p.SunUsed=0;
            }
        }
        // v1–14 used 40 XP per level after Lv3. Preserve each already-earned
        // unlock and round progress up within the same level. No re-awards.
        static long ReadXP(BinaryReader r,int format){
            if(format>=15)return r.ReadInt64();
            int xp=r.ReadInt32();
            Check(xp>=0 && xp%(format<6?10:2)==0);
            if(xp<30)return xp;
            int level=3+(xp-30)/40;
            long start=PetLifeModel.FloorXP(level);
            return start+((xp-30)%40*(PetLifeModel.FloorXP(level+1)-start)+39)/40;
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
                if(format<1 || format>GrowthVersion)throw new NotSupportedException("A newer COghe save requires a compatible game.");
                var p=new PetState();
                p.Revision=r.ReadInt64();p.Seed=r.ReadString();
                p.Age=r.ReadInt32();p.Dye=r.ReadInt32();p.PreviousDye=r.ReadInt32();
                p.Intro=r.ReadBoolean();p.Sound=r.ReadBoolean();p.Reduced=r.ReadBoolean();
                for(int i=0;i<4;i++)p.Need[i]=r.ReadDouble();
                for(int i=0;i<4;i++)p.Credit[i]=r.ReadDouble();
                Read(r,p.Stats);Read(r,p.Care);Read(r,p.XPTime);
                p.XP=ReadXP(r,format);p.Drops=r.ReadInt32();p.Crystals=r.ReadInt32();p.Reserved=r.ReadInt32();p.Wins=r.ReadInt32();
                p.Bath=r.ReadInt32();p.BathMask=r.ReadInt32();p.BathSwirls=r.ReadInt32();p.Sun=r.ReadSingle();
                p.Recovery=r.ReadInt32();p.Soothed=r.ReadBoolean();p.Washed=r.ReadBoolean();p.Played=r.ReadBoolean();
                p.SleepEnd=r.ReadInt64();p.SleepId=r.ReadInt64();p.Now=r.ReadInt64();p.LastCare=r.ReadInt64();p.Born=r.ReadInt64();
                p.SunCredit=r.ReadDouble();p.SleepCredit=r.ReadDouble();p.LastPlay=r.ReadInt64();
                Read(r,p.Toys);Read(r,p.ToyPlays);Read(r,p.VisitPlays);Read(r,p.PeriodPlays);
                p.LastToy=r.ReadInt32();p.LastSkill=r.ReadInt32();p.Lessons=r.ReadInt32();
                if(r.ReadBoolean())p.Run=new PetRun{Id=r.ReadString(),Skill=r.ReadInt32(),Lesson=r.ReadInt32(),
                    Bonus=r.ReadInt32(),Won=r.ReadBoolean(),CleanCost=r.ReadDouble()};
                if(format<12 && p.Run?.Skill==1)Check((uint)p.Run.Lesson<PetLifeModel.FirstCampaignLength);
                int pages=r.ReadInt32();
                Check(pages>=1 && pages<=(format>=11?PetLifeModel.MaxStage+1:10));
                for(int j=0;j<pages;j++)p.Album.Add(ReadMemory(r,p,j,format));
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
                }
                if(format>=7){
                    Read(r,p.ArcadeClears);Read(r,p.ArcadeBest);
                    if(p.Run!=null){p.Run.Arcade=r.ReadBoolean();p.Run.ArcadeScore=r.ReadInt32();}
                }
                // Older saves start measuring from their last known timestamp.
                if(format>=8){
                    p.CareSeconds=r.ReadInt64();
                    for(int i=0;i<p.CareIntegral.Length;i++)p.CareIntegral[i]=r.ReadDouble();
                }
                if(format>=9){
                    p.PetDay=r.ReadInt32();p.SleepStarted=r.ReadInt64();
                    if(p.Run!=null)p.Run.EnergyCost=r.ReadInt32();
                }else MigratePetDay(p);
                if(format>=10){
                    p.TrainingWins=r.ReadInt32();p.CampaignWins=r.ReadInt32();p.CampaignThisStage=r.ReadBoolean();
                    p.LastTriple=r.ReadInt64();p.LastMission=r.ReadInt64();p.Rotation=r.ReadInt32();
                    p.LastRevisit=r.ReadInt32();
                    p.CampaignAccess=format>=ExpandedVersion?r.ReadInt64():r.ReadInt32();
                    Read(r,p.AgilityClears);Read(r,p.AgilityBest);
                    if(p.Run!=null){p.Run.Legacy=r.ReadBoolean();p.Run.AgilityGame=r.ReadInt32();}
                }else PetLifeModel.MigrateCampaign(p);
                if(format>=11){
                    ReadInk(r,p.Ink);
                    foreach(var page in p.Album)ReadInk(r,page.Ink);
                }
                if(format>=13)p.ExtraMeals=r.ReadByte();
                if(format>=14){
                    p.Parasites=r.ReadByte();
                    byte spent=r.ReadByte(),defeat=r.ReadByte();
                    if(p.Run==null)Check(spent==0 && defeat==0);
                    else{p.Run.SpentBugs=spent;p.Run.Defeat=defeat;}
                    if(format<ExpandedVersion){
                        ulong stars=r.ReadUInt64();
                        for(int i=0;i<RoomIds.Length;i++)
                            if(RoomIds[i]<=LegacyRooms)p.BestStars[i]=(byte)((stars>>(2*(RoomIds[i]-1)))&3);
                    }
                }
                if(format>=15){
                    int booster=r.ReadByte();
                    if(p.Run==null)Check(booster==0);
                    // v15 stored a single unrelated gadget. Never grant a
                    // checkpoint or shield by reinterpreting those bits.
                    else if(format>=16)p.Run.Booster=booster;
                }
                ReadRooms(r,p,format);
                bool egg=format==EggVersion;
                if(format>=RewardVersion){
                    p.GiftDay=r.ReadInt64();p.EnergyDay=r.ReadInt64();
                    p.GiftDoubled=r.ReadBoolean();
                    bool revived=r.ReadBoolean();
                    Check(!revived || p.Run!=null);
                    if(p.Run!=null)p.Run.Revived=revived;
                    egg=r.ReadBoolean();
                }
                p.Paced=format>=BondVersion;
                if(format==BondVersion){
                    // The retired v21 timer preceded both checkpoints and eggs.
                    // Only the old format missed the seven E1 training payouts.
                    double oldSeconds=r.ReadDouble();
                    Check(oldSeconds>=0 && oldSeconds<=86400);
                    if(p.Stage==1){
                        Check(p.TrainingWins>=0 && p.XP>=0);
                        p.XP+=Math.Min(p.TrainingWins,PetLifeModel.FirstDrills)*PetLifeModel.TrainingXP;
                        PetLifeModel.UnlockFreeToys(p);
                    }
                }
                // Optional checkpoint extension. Absence means start at the
                // dock, including paid tickets from earlier v12 test builds.
                if(format>=12 && p.Run?.Campaign==true && mem.Position<mem.Length){
                    p.Run.AirStop=r.ReadByte();
                    Check(p.Run.AirStop>0);
                }
                if(egg){
                    Check(p.Run==null);
                    p.HatchReveal=r.ReadBoolean();
                    if(!p.HatchReveal){
                        Check(p.Stage<PetLifeModel.MaxStage);
                        p.MoltEnd=r.ReadInt64();p.MoltSkips=r.ReadInt32();
                        p.MoltDrops=r.ReadInt32();p.MoltCrystals=r.ReadInt32();
                        p.PendingMolt=ReadMemory(r,p,p.Stage+1,format);
                        ReadInk(r,p.PendingMolt.Ink);
                    }
                }
                Check(!p.LegacyLadder || p.Stage>=2);
                Check(mem.Position==mem.Length);
                Validate(p);
                return p;
            }
        }
    }
}
