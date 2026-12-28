using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace AlienPet.Abyss
{
    // Shared pacing ledger. This file holds neither store receipts nor consent. The
    // caller opts in each session and gates screens, tutorials and practice runs.
    internal sealed class PetAdPolicy
    {
        const int SessionGap=1800, Day=86400, Break=90, Actions=2;
        const int SessionInterLimit=4, SessionBoostLimit=3;
        const int LegacyMagic=0x31444150, Magic=0x32444150; // PAD1: 32-bit wins, PAD2: 64-bit wins
        readonly string path;
        bool initialized,failed,adult,inviteOnClose;
        string candidate;
        Ledger state=new Ledger();

        // A pet can only have one live run. Keep its recharge on retry, never
        // restore a spent pip, and reject duplicate notifications of recent wins.
        sealed class Ledger
        {
            public long Revision,Now;
            public double Wait;
            public int Needed,SessionInter,SessionBoost,Training;
            public readonly long[] Inter=new long[10],Videos=new long[8],Boosts=new long[6];
            public readonly string[] Closed=new string[8];
            public bool Purchased,Invited,Free=true;
            public ulong Wins;
            public string Ticket;
            public bool Video;
            public int Kind,Pips;
        }

        public PetAdPolicy(string directory,string seed,bool play=false){
            if(directory==null)return; // QA without a filesystem
            if(string.IsNullOrEmpty(seed)){failed=true;return;}
            // The game seed never becomes a path component or leaves the device.
            using(var sha=SHA256.Create()){
                string key=BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(seed)),0,12).Replace("-","");
                path=Path.Combine(directory,(play?"pet-ad-play-":"pet-ad-demo-")+key+"-");
            }
            Load();
        }

        public bool Adult=>initialized && !failed && adult;
        public bool Removed=>state.Purchased;
        public bool Banner=>Adult && !Removed;
        public int TrainingCount=>state.Training;
        public int SessionInterstitials=>state.SessionInter;
        public int SessionBoosts=>state.SessionBoost;
        public int DayVideos=>Count(state.Videos);
        public int DayInterstitials=>Count(state.Inter);
        public int DayBoosts=>Count(state.Boosts);
        public int ActiveWait=>(int)Math.Ceiling(state.Wait);
        public int ActionsNeeded=>state.Needed;
        public string Reason{get;private set;}="Waiting for a win";
        public bool FreeCharge=>initialized && !failed && state.Free;

        // Unix time defines rolling caps. Only foreground gameplay advances the
        // shared break. The caller passes zero during videos, menus or pauses.
        public void Tick(long nowSeconds,float activeDelta,int age){
            initialized=true;
            adult=age==3;
            if(!adult){candidate=null;inviteOnClose=false;}
            if(nowSeconds>state.Now){
                if(nowSeconds-state.Now>=SessionGap){
                    state.SessionInter=state.SessionBoost=0;
                    candidate=null;
                }
                state.Now=nowSeconds;
            }
            if(Adult && state.Wait>0 && activeDelta>0 && activeDelta<=2)
                state.Wait=Math.Max(0,state.Wait-activeDelta);
        }

        public void Action(){if(Adult && state.Needed>0)state.Needed--;}
        int Count(long[] dates){
            int count=0;
            foreach(long stamp in dates)if(stamp>0 && state.Now-stamp+1<Day)count++;
            return count;
        }
        void Record(long[] dates){
            Array.Copy(dates,1,dates,0,dates.Length-1);
            dates[dates.Length-1]=state.Now+1; // reserve 0 for an empty slot
        }
        static bool Valid(string id)=>!string.IsNullOrEmpty(id) && id.Length<=64;
        bool Closed(string id)=>Array.IndexOf(state.Closed,id)>=0;
        string Block(){
            if(!Adult)return "Demo unavailable";
            if(Removed)return "Ads removed";
            if(state.Wait>0)return "90 s break";
            if(state.Needed>0)return "More actions needed";
            if(state.SessionInter>=SessionInterLimit)return "Session limit";
            if(DayInterstitials>=state.Inter.Length)return "24 h limit";
            return null;
        }

        // Called exactly after the game has committed a real, eligible reward.
        // A skipped opportunity is never deferred to the next result.
        public bool Complete(string ticket,bool campaign,int lesson,bool available=true,bool revived=false){
            if(!initialized || failed || !Valid(ticket) || Closed(ticket) || lesson<0)return false;
            candidate=null;
            if(campaign && lesson<3){Reason="First three rooms";return false;}
            // Non-ad profiles have a free gameplay path, but no ad history.
            // With no upgrade in use, only uncharged campaign wins matter.
            if(!Adult && state.Ticket==null && (!campaign || state.Free))return false;
            if(campaign && !state.Free && lesson<64){
                state.Wins|=1UL<<lesson;
                // Drop the lowest set bit twice to detect three distinct rooms.
                ulong rest=state.Wins&(state.Wins-1);
                if(rest!=0 && (rest&(rest-1))!=0){state.Wins=0;state.Free=true;}
            }
            bool watched=revived || state.Ticket==ticket && state.Video;
            ClearBoost();
            if(!Adult){Save();return false;}
            Array.Copy(state.Closed,1,state.Closed,0,state.Closed.Length-1);
            state.Closed[state.Closed.Length-1]=ticket;
            if(!campaign)state.Training^=1;
            string skip=watched?"Video this run":
                !campaign && state.Training!=0?"Waiting for a second lesson":Block();
            if(skip==null && !available)skip="No fill";
            if(!Save())return false;
            Reason=skip??"Ready";
            if(skip==null)candidate=ticket;
            return candidate!=null;
        }

        void Fullscreen(){
            candidate=null;
            inviteOnClose=false;
            state.Needed=Actions;
            state.Wait=Break;
        }
        public bool ShowInterstitial(string ticket){
            if(candidate==null || candidate!=ticket)return false;
            candidate=null;
            string skip=Block();
            if(skip!=null){Reason=skip;return false;}
            Fullscreen();
            state.SessionInter++;
            Record(state.Inter);
            if(!Save())return false;
            inviteOnClose=!state.Invited;
            Reason="Interstitial shown";
            return true;
        }
        public bool Invite(){
            if(!inviteOnClose || !Banner)return false;
            inviteOnClose=false;
            state.Invited=true;
            return Save();
        }
        public bool Purchase(){
            if(!Banner)return false;
            state.Purchased=true;
            candidate=null;
            inviteOnClose=false;
            if(Save())return true;
            state.Purchased=false;
            return false;
        }
        public bool Restore()=>Adult && Removed;

        // All optional videos share the rolling cap, including early exits.
        // A placement validates its own run, sleep, day or egg before payout.
        public bool CanReward=>Adult && DayVideos<state.Videos.Length;
        public bool ShowReward(){
            if(!CanReward)return false;
            Fullscreen();
            Record(state.Videos);
            return Save();
        }
        public bool Offered(string ticket)=>!Valid(ticket) || ticket==state.Ticket || Closed(ticket);
        // The first voluntary pad video in 24h is available even if a
        // previous ad break is counting down. Later pad videos respect it.
        // Watching instead of using a free charge never spends that charge.
        public bool CanBoost(string ticket)=>CanReward && (state.Wait<=0 || DayBoosts==0) &&
            state.SessionBoost<SessionBoostLimit && DayBoosts<state.Boosts.Length && !Offered(ticket);
        public bool ShowBoost(string ticket){
            if(!CanBoost(ticket))return false;
            Fullscreen();
            ClearBoost();
            state.Ticket=ticket;
            state.Video=true;
            state.SessionBoost++;
            Record(state.Videos);
            Record(state.Boosts);
            return Save();
        }
        void ClearBoost(){
            state.Ticket=null;
            state.Video=false;
            state.Kind=state.Pips=0;
        }
        public void Decline(string ticket){
            if(!initialized || failed || Offered(ticket))return;
            ClearBoost();
            state.Ticket=ticket;
            Save();
        }
        public void EndTicket(string ticket){
            if(!initialized || failed || !Valid(ticket) || state.Ticket!=ticket)return;
            ClearBoost();
            Save();
        }
        static bool ValidUpgrade(int kind,int pips)=>kind>0 && pips>=0 && pips<=ushort.MaxValue;
        public bool SpendFree(string ticket,int kind,int pips){
            if(!FreeCharge || Offered(ticket) || !ValidUpgrade(kind,pips))return false;
            ClearBoost();
            state.Ticket=ticket;
            state.Free=false;
            state.Kind=kind;
            state.Pips=pips;
            return Save();
        }
        public bool EarnBoost(string ticket,int kind,int pips){
            if(!Adult || ticket!=state.Ticket || !state.Video || state.Kind!=0 || !ValidUpgrade(kind,pips))return false;
            state.Kind=kind;
            state.Pips=pips;
            return Save();
        }
        public int Kind(string ticket)=>!failed && ticket==state.Ticket?state.Kind:0;
        public int Pips(string ticket)=>!failed && ticket==state.Ticket?state.Pips:0;
        public void SetPips(string ticket,int pips){
            if(!initialized || failed || ticket!=state.Ticket || pips<0 || pips>=state.Pips)return;
            state.Pips=pips;
            Save();
        }

        // Storage is independent of the pet archive. No file access in Tick or
        // Action. A crash must not replay a pending ad or purchase invitation.
        public void Flush(){if(Adult)Save();}
        public void Reset(){
            if(!initialized)return;
            state=new Ledger{Now=state.Now,Revision=state.Revision};
            candidate=null;
            inviteOnClose=false;
            Reason="Waiting for a win";
            if(path!=null)failed=false;
            if(!failed)Save();
        }
        static void Write(BinaryWriter w,long[] array){foreach(long t in array)w.Write(t);}
        static void Read(BinaryReader r,long[] array){for(int i=0;i<array.Length;i++)array[i]=r.ReadInt64();}
        byte[] Encode(){
            using(var stream=new MemoryStream(768))
            using(var w=new BinaryWriter(stream))
            using(var sha=SHA256.Create()){
                w.Write(Magic);
                w.Write(state.Revision);w.Write(state.Now);w.Write(state.Wait);w.Write(state.Needed);
                w.Write(state.SessionInter);w.Write(state.SessionBoost);w.Write(state.Training);
                Write(w,state.Inter);Write(w,state.Videos);Write(w,state.Boosts);
                foreach(string id in state.Closed)w.Write(id??"");
                w.Write(state.Purchased);w.Write(state.Invited);w.Write(state.Free);w.Write(state.Wins);
                w.Write(state.Ticket??"");w.Write(state.Video);w.Write(state.Kind);w.Write(state.Pips);
                w.Write(sha.ComputeHash(stream.GetBuffer(),0,(int)stream.Length));
                return stream.ToArray();
            }
        }
        static Ledger Decode(byte[] raw){
            int size=raw.Length-32;
            if(size<=0)return null;
            using(var sha=SHA256.Create()){
                byte[] hash=sha.ComputeHash(raw,0,size);
                for(int i=0;i<hash.Length;i++)if(raw[size+i]!=hash[i])return null;
            }
            using(var r=new BinaryReader(new MemoryStream(raw,0,size))){
                int format=r.ReadInt32();
                if(format!=Magic && format!=LegacyMagic)return null;
                var s=new Ledger();
                s.Revision=r.ReadInt64();s.Now=r.ReadInt64();s.Wait=r.ReadDouble();s.Needed=r.ReadInt32();
                s.SessionInter=r.ReadInt32();s.SessionBoost=r.ReadInt32();s.Training=r.ReadInt32();
                Read(r,s.Inter);Read(r,s.Videos);Read(r,s.Boosts);
                for(int i=0;i<s.Closed.Length;i++)s.Closed[i]=r.ReadString();
                s.Purchased=r.ReadBoolean();s.Invited=r.ReadBoolean();s.Free=r.ReadBoolean();
                s.Wins=format==Magic?r.ReadUInt64():r.ReadUInt32();
                s.Ticket=r.ReadString();s.Video=r.ReadBoolean();s.Kind=r.ReadInt32();s.Pips=r.ReadInt32();
                return r.BaseStream.Position==size?s:null;
            }
        }
        string Slot(int index)=>path+index+".sav";
        void Load(){
            bool found=false;
            for(int index=0;index<2;index++){
                try{
                    string file=Slot(index);
                    if(!File.Exists(file))continue;
                    found=true;
                    if(new FileInfo(file).Length>4096)continue;
                    Ledger item=Decode(File.ReadAllBytes(file));
                    if(item!=null && item.Revision>state.Revision && (item.Revision&1)==index)state=item;
                }catch(Exception e) when(e is IOException || e is UnauthorizedAccessException ||
                    e is ArgumentException || e is FormatException){found=true;}
            }
            if(found && state.Revision==0)Fail();
        }
        void Fail(){
            failed=true;
            Reason="Local demo save unavailable";
        }
        bool Save(){
            if(path==null)return !failed;
            try{
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                state.Revision++;
                byte[] raw=Encode();
                string file=Slot((int)(state.Revision&1)),tmp=file+".tmp";
                using(var f=new FileStream(tmp,FileMode.Create,FileAccess.Write,FileShare.None)){
                    f.Write(raw,0,raw.Length);
                    f.Flush(true);
                }
                // Alternate generations, preserving the last durable record.
                if(File.Exists(file))File.Delete(file);
                File.Move(tmp,file);
                return true;
            }catch(Exception e) when(e is IOException || e is UnauthorizedAccessException ||
                e is ArgumentException || e is NotSupportedException){Fail();return false;}
        }
    }
}
