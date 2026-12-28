using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace AlienPet.Abyss
{
    internal static class PetConsent
    {
        public static int Choices(int age,bool healthy,int bits)=>
            age==3 && healthy && bits>=0 && bits<=3?bits:0;

        // A proposal on the first adult screen only. It is never used as a
        // fallback by StartSession, by restore, or to configure an SDK.
        public static int Draft(int age,bool healthy,bool first,bool measure,bool ads)=>
            Choices(age,healthy,first ? 3 : (measure?1:0)|(ads?2:0));

        public static string AllowLabel(bool measure,bool ads)=>
            measure ? (ads ? "Allow both" : "Allow analytics only") :
                      (ads ? "Allow ads only" : "Keep both off");

        // PlayerPrefs can be restored on a different phone. Only trust a
        // choice that also matches a private Android no-backup file. The
        // file name is constant, never built from user-controlled input.
        public static int Bind(string file,string pet,int bits,bool save){
            if(string.IsNullOrEmpty(file) || string.IsNullOrEmpty(pet))return 0;
            try{
                if(bits<1 || bits>3){
                    if(save && File.Exists(file))File.Delete(file);
                    return 0;
                }
                string entry=pet+"|"+bits.ToString(CultureInfo.InvariantCulture);
                if(save)File.WriteAllText(file,entry);
                return File.Exists(file) && new FileInfo(file).Length<=512 && File.ReadAllText(file)==entry?bits:0;
            }catch(IOException){return 0;}
            catch(UnauthorizedAccessException){return 0;}
        }
    }

    // Energy tickets, C01–C03 and free retries all use the same events as
    // Escape Puzzle. Run IDs and the pet identity are never analytics IDs.
    internal sealed class PetMetrics
    {
        readonly Action<string,string> emit;
        public bool Enabled {get;private set;}
        public bool Active {get;private set;}
        string campaign,id,attempt,game;
        int level,number;
        double seconds;
        bool replay;

        public PetMetrics(Action<string,string> emit){this.emit=emit;}
        public void Enable(bool enabled){
            Enabled=enabled;
            if(!enabled){Active=false;attempt=null;}
        }

        public void Begin(string catalog,string stable,int order,string title,bool cleared,int counter){
            if(!Enabled || Active || order<1 || counter<1)return;
            campaign=catalog;id=stable;level=order;game=title;replay=cleared;number=counter;
            attempt=Guid.NewGuid().ToString("N");
            Active=true;seconds=0;
            Attempt("level_start","","",false);
        }
        public void Tick(float delta,bool playing){
            if(Active && playing && delta>0 && delta<5)seconds+=delta;
        }
        public void Finish(bool won,string reason){
            if(!Active)return;
            Active=false;
            string outcome=won?"win":"lost";
            Attempt("level_end",outcome,reason,won);
            Attempt(won?"level_complete":"level_fail",outcome,reason,won);
        }
        public void Abandon(string reason){
            if(!Active)return;
            Active=false;
            Attempt("level_abandon","abandon",reason,false);
            attempt=null;
        }
        public void Retry(string reason){
            if(!Enabled || attempt==null)return;
            if(Active)Finish(false,reason);
            Attempt("level_retry","retry",reason,false);
            attempt=null;
        }
        void Attempt(string name,string outcome,string reason,bool success){
            Event(name,"level",level,"level_id",id,"level_name",id,"campaign",campaign,
                "game_name",game,"attempt",number,"attempt_id",attempt,"duration_seconds",Math.Round(seconds,2),
                "replay",replay?1:0,"outcome",outcome,"reason",reason,"success",success?1:0);
        }
        static void Quote(StringBuilder output,string value){
            output.Append('"');
            if(value!=null)for(int i=0;i<value.Length && i<100;i++){
                char c=value[i];
                if(c=='"' || c=='\\')output.Append('\\');
                if(c>=' ')output.Append(c);
            }
            output.Append('"');
        }
        // Only supplied at infrequent state transitions. No component polls,
        // event buffer, wall-clock time, free-form input or gameplay telemetry.
        public void Event(string name,params object[] fields){
            if(!Enabled || fields.Length%2!=0 || fields.Length>50)return;
            var json=new StringBuilder(256);
            json.Append('{');
            for(int i=0;i<fields.Length;i+=2){
                if(i!=0)json.Append(',');
                Quote(json,(string)fields[i]);json.Append(':');
                object v=fields[i+1];
                if(v is string value)Quote(json,value);
                else if(v is int || v is long || v is double || v is float)
                    json.Append(Convert.ToString(v,CultureInfo.InvariantCulture));
                else return;
            }
            emit(name,json.Append('}').ToString());
        }
    }

    // Pure callback gate shared by the Android receiver and regression tests.
    // No time-based, dismiss-based or click-based path can earn a reward.
    internal sealed class PetAdPlayback
    {
        int revision,serial;
        bool reward,shown,earned;
        public bool Showing=>serial>0;
        public int Serial=>serial;
        public bool Rewarded=>reward;
        public bool Begin(int generation,int ticket,bool video){
            if(Showing || ticket<=0 || generation<=0)return false;
            revision=generation;serial=ticket;reward=video;shown=earned=false;
            return true;
        }
        public void Cancel(){serial=0;}
        public bool Accept(int generation,int ticket,string message){
            if(!Showing || revision!=generation || ticket!=serial)return false;
            if(message=="shown" && !shown){shown=true;return true;}
            if(message=="earned" && reward && shown && !earned){earned=true;return true;}
            if(message=="closed"){Cancel();return true;}
            return false;
        }
    }
}
