using GravityBox.Venom;
using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // C21–30. Contacts are committed by GlassCircuit after two independent
    // particle supports. These effects share its fixed-step time and locations.
    public sealed partial class TankChamber
    {
        public string Imprint {get;private set;}
        public bool Reprinting=>washIndex>=0;
        public float Heat=>Clamp01(heatTime/airLimit);
        internal float ToolTime {get;private set;}
        internal float StampAt {get;private set;}
        internal float WashAt {get;private set;}
        internal float BrushPhase=>Repeat(ToolTime,3.5f);
        internal float LidPhase=>Repeat(ToolTime,3.9f);
        internal bool EyeOpen=>LidPhase<2.9f;
        internal bool UsedAlt(int i)=>(altStops&(1UL<<i))!=0;
        // A fork's first landing selects a route. The remaining contacts
        // belong to that same route until the join or a return to the fork.
        bool floatReady;
        internal bool RouteOpen(int i,bool alternate){
            if(!HasAlt(i))return !alternate;
            if(alternate && Number==23 && !floatReady)return false;
            return !HasAlt(i-1) || UsedAlt(i-1)==alternate;
        }
        internal string BranchHint(int i){
            return AltKinds[i] switch{
                "wedge"=>"Print a wedge",
                "slot"=>"Fit the wedge into the notch",
                "key"=>"Print the key",
                "brush"=>"Wait until the brush retracts",
                "lock"=>"Match the key to the socket",
                "pad"=>"Press the second plate",
                "crate"=>"Shift the cargo",
                _=>"Jump to the lit ledge"
            };
        }
        ulong altStops;
        int washIndex=-1, lastCool=-1;
        float heatTime,printing;
        string washed;
        // Authored fans/brushes only. Avoid scanning every landing in every
        // particle force and preview evaluation.
        int[] vents;
        int ventCount;

        void ResetFoundry(){
            altStops=0;
            Imprint=washed=null;
            washIndex=lastCool=-1;
            StampAt=WashAt=-10;
            ToolTime=heatTime=printing=0;
            vents??=new int[Marks.Length];
            ventCount=0;
            for(int i=0;i<Marks.Length;i++)
                if(Marks[i].Kind is "fan" or "jet")vents[ventCount++]=i;
        }
        static bool Die(string kind)=>kind is "key" or "disc" or "wedge" or "float";
        string Receptacle(string kind)=>kind switch{
            "lock" or "iris"=>"key",
            "round"=>"disc",
            "slot" when Number!=29=>"wedge",
            _=>null
        };
        void RestoreFoundry(int count){
            ResetFoundry();
            // Reconstitute the stamp at a stable stop, never the contents of
            // a brush half-way through a wipe. No contact is paid a second time.
            for(int i=0;i<count;i++){
                var kind=Marks[i].Kind;
                if(Die(kind))Imprint=kind;
                else if(Receptacle(kind)!=null)Imprint=null;
                if(kind=="cool")lastCool=i;
            }
        }

        internal bool Accept(int i,bool alternate){
            if(!RouteOpen(i,alternate)){
                notice=alternate && Number==23 && !floatReady?"Float shortcut   ·   Creativity 12":"Return to the fork to change routes";
                noticeTime=.8f;
                return false;
            }
            if(washIndex>=0)return false;
            var kind=alternate?AltKinds[i]:Marks[i].Kind;
            if(kind=="iris" && !EyeOpen){
                notice="Wait for the eye to open";noticeTime=.35f;
                return false;
            }
            var need=Receptacle(kind);
            if(need!=null && Imprint!=need){
                notice=need=="wedge"?"Print a wedge first":need=="disc"?"Print a disc first":"Print a key first";
                noticeTime=.65f;
                return false;
            }
            if(alternate)altStops|=1UL<<i;
            if(Die(kind)){
                Imprint=kind;StampAt=ToolTime;
                notice=kind switch{
                    "wedge"=>"Wedge printed", "disc"=>"Disc printed",
                    "float"=>"Float ready", _=>"Key printed"
                };
                noticeTime=1.1f;
            }else if(need!=null || (alternate && Receptacle(Marks[i].Kind)!=null) ||
                     (kind=="pad" && Imprint=="float")){
                Imprint=null;
                notice="Lock released";noticeTime=.8f;
            }
            // The optional float lasts through the shortcut until the
            // receiving shore. All physical latch alternatives clear the die.
            if(HasAlt(i) && !HasAlt(i+1) && Imprint!="float")Imprint=null;
            if(kind=="cool"){
                lastCool=i;
                heatTime=0;
            }
            if(kind=="brush" && BrushPhase<1 && Imprint!=null){
                WashAt=ToolTime;
                // A die at the brush's return lip lets the player wait on
                // the same ledge to replace the impression without a reset.
                washed=Imprint;Imprint=null;
                washIndex=i;printing=0;
                notice="Hold still to reprint";noticeTime=.8f;
            }
            return true;
        }

        internal int RevisitFork(VenomCampaign game,GlassCircuit c){
            int i=c.Pressed;
            if(!HasAlt(i-1))return i;
            int fork=i-1;
            while(HasAlt(fork))fork--;
            if(fork<0 || !GlassCircuit.Supported(game,c.Points[fork],c.Normals[fork],c.Widths[fork]*.5f))return i;
            int resume=fork+1;
            // Unlike a chamber retry, the ticket, stars, and spent boosts
            // stay untouched. No effects are re-triggered while rewinding.
            washIndex=-1;washed=Imprint=null;
            altStops&=(1UL<<resume)-1;
            station=-1;
            for(int car=0;car<Cars.Length;car++){
                var at=Cars[car].Start;
                bool moved=false;
                foreach(var cue in Cues){
                    if(cue.Index!=car)continue;
                    if(cue.After<=resume)at+=cue.Delta;
                    else if(cue.After<=i)moved=true;
                }
                if(!moved)continue;
                rest[car]=Centres[car]=at;
                Cars[car].Body.position=Cars[car].Body.transform.position=game.Root.TransformPoint(at);
            }
            PositionMarks(c);
            for(int k=0;k<resume;k++){
                if(Marks[k].Air)station=k;
                if(Die(Marks[k].Kind))Imprint=Marks[k].Kind;
                if(Receptacle(Marks[k].Kind)!=null)Imprint=null;
            }
            notice="Choose either path";noticeTime=1;
            return resume;
        }

        internal float Cycle(int i){
            // Adjacent vents are half a cycle apart even when a pair of
            // intermediate rest stops gives both vents the same pad parity.
            for(int v=0;v<ventCount;v++)if(vents[v]==i)
                return Repeat(ToolTime+(v%2==0?0:1.7f),3.4f);
            return 0;
        }
        internal bool Powered(int i)=>i>=0 && i<Marks.Length && current.Pressed>=i-1 && current.Pressed<=i+1;
        public bool Heating(int i)=>Powered(i) && (Marks[i].Kind is "fan" or "jet") && Cycle(i)>=2;
        internal Vector2 SteamCentre(int i)=>current.Points[i]+Vector2.up*.12f;
        internal float PushDirection(int i){
            float dx=(i+1<Marks.Length?current.Points[i+1].x:current.Door.x)-current.Points[i].x;
            return dx<0?-1:1;
        }
        float Exposure(int i,Vector2 at){
            var q=at-SteamCentre(i);
            return Clamp01(Min(.112f-Abs(q.x),.115f-Abs(q.y))/.033f);
        }
        Vector2 SteamForce(Vector2 at,Vector2 speed){
            if(Flooded && WetColumn(at.x) && at.y<Surface+.018f)return Vector2.zero;
            for(int v=0;v<ventCount;v++){
                int i=vents[v];
                if(!Heating(i))continue;
                float strength=Exposure(i,at);
                if(strength<=0)continue;
                // A jet assists the rising arc, then vents sideways. A falling
                // pet must always be able to land on its actual control pad.
                if(Marks[i].Kind=="jet")return Vector2.up*(13*strength*Clamp01(speed.y));
                return Vector2.right*(PushDirection(i)*2.2f*strength);
            }
            return Vector2.zero;
        }
        bool StepFoundry(VenomCampaign game,GlassCircuit c,Vector2 p,float dt){
            ToolTime+=dt;
            if(washIndex>=0){
                var spot=UsedAlt(washIndex)?AltPoints[washIndex]:c.Points[washIndex];
                if(GlassCircuit.Supported(game,spot,c.Normals[washIndex],c.Widths[washIndex]*.5f)){
                    printing=Max(0,printing)+dt;
                    if(printing>=.60f){
                        Imprint=washed;StampAt=ToolTime;washed=null;washIndex=-1;
                        notice="Reprinted";noticeTime=.85f;
                    }
                }else{
                    // A rushed jump can strand the pet beyond the wiper.
                    // Bring it back to the same die after a settled miss.
                    printing=game.Slime.Anchored && !game.Slime.Pulling?Min(printing,0)-dt:0;
                    if(printing<=-1.2f){
                        Recover(game,c,washIndex);
                        Rescues++;printing=0;
                        return true;
                    }
                    notice="Return to the brush to reprint";noticeTime=.35f;
                }
            }
            if(ventCount==0)return false;
            int active=-1;
            if(!Flooded || !WetColumn(p.x) || p.y>Surface+.018f){
                for(int v=0;v<ventCount;v++){
                    int i=vents[v];
                    if(Heating(i) && Exposure(i,p)>0){active=i;break;}
                }
            }
            if(active<0)return false;
            heatTime+=dt;
            if(heatTime<airLimit || Moving)return false;
            Recover(game,c,lastCool);
            Rescues++;heatTime=0;
            notice="Too hot! Back to cool glass";noticeTime=1.45f;
            return true;
        }
    }
}
