using GravityBox.Venom;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class TankChamber
    {
        // A previous switch is not necessarily a rest. Respect the actual
        // fork, the current lift position and the final height of rising water.
        internal bool ReviveLanding(int i,out Vector2 ledge){
            ledge=RecoveryPoint(current,i);
            var mark=Marks[i];
            if(current.Normals[i].y<.99f || mark.Amber || Moving && mark.Car>=0)return false;
            var kind=UsedAlt(i)?AltKinds[i]:mark.Kind;
            if(kind is "timed" or "jet" or "fan" or "fish" or "brush")return false;
            if(!Flooded || !WetColumn(ledge.x) || Pocket(current,i,ledge))return true;
            float water=!current.Free && Number==20?Mathf.Max(Surface,FloodLevel(current.Pressed)):
                Rising?HighWater:Surface;
            return ledge.y>water+.01f;
        }

        internal void ReturnToLedge(VenomCampaign game,int i){
            Recover(game,current,i);
            Exhausted=false;
            GripIndex=-1;
            gripTime=heatTime=noticeTime=0;
            Rescues++;
        }
    }

    public sealed partial class LifeGame
    {
        int revivePad=-1;
        bool revivePending;
        bool CanReviveHere=>AdAudience && revivePad>=0 && !revivePending && CanRetryDive &&
            page==Page.Slime && campaign && campaign.Owner.Paused && !loading && d.Run!=null &&
            d.Run.Lesson==lesson && d.Run.Defeat==loss && m.CanRevive(d.Run.Id);

        // Search once at defeat, while the room is frozen. Never advance the
        // circuit or reward a second crossing of a switch, star or pickup.
        int FindRevivePad(){
            if(!Pool || Pool.Reprinting || campaign.Owner.Completed || campaign.Owner.Lost ||
                campaign.Matter.EscapedCount!=0)
                return -1;
            // Returning to a fork deliberately rewinds its switches. Never
            // cross that boundary while bringing a paid run back to life.
            bool onBranch=!FreePickups && Pool.HasAlt(circuit.Pressed-1);
            // Prefer the player's saved checkpoint. A free room can have C
            // lit before A and B, so check the actual bit on every fallback.
            int n=FreePickups?circuit.Free.Required:circuit.Pressed;
            for(int k=FreePickups && checkpointOn?n:n-1;k>=0;k--){
                int i=k==n?checkpointPad:k;
                if(FreePickups && k<n && (circuit.Free.Mask&(1<<i))==0)continue;
                if(onBranch && !Pool.HasAlt(i))break;
                if(LaserPad(i) || !Pool.ReviveLanding(i,out var at))continue;
                bool clear=true;
                for(int j=0;j<reef.BugCount;j++){
                    if((d.Run.SpentBugs&(1<<j))!=0)continue;
                    if((reef.Bugs[j].Home-at).sqrMagnitude<.13f*.13f){clear=false;break;}
                }
                if(clear)return i;
            }
            return -1;
        }

        bool GrantRevive(){
            if(!CanReviveHere || !m.Revive(d.Run.Id))return false;
            // Commit once at the end of playback. Resume only after the
            // player dismisses the creative, never under the close button.
            revivePending=true;
            return true;
        }

        void ResumeRevive(){
            CancelInput();
            Pool.ReturnToLedge(campaign,revivePad);
            revivePending=false;
            MetricRetry("revive");
            revivePad=laserIndex=-1;
            loss=0;defeatAge=ascent=depth=laserGap=laserSeconds=0;
            floatOffset=default;
            burnAt=-10;
            lastLane=Lane;
            lastRescue=Pool.Rescues;
            reef.Reset();
            reef.Clock=campaign.Matter.SimulationTime;
            trail?.Disarm();
            ResetBoostArt();
            glass?.ResetFollow();
            if(campaign.Owner.Paused)campaign.Owner.TogglePause();
            ReefMessage("Back on safe glass!","creature_happy");
        }
    }
}
