using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Only the optional upgrade belongs to the ad lab. The underlying
        // pickups, including the return flag, work immediately in every build.
        int sparePlates;
        int BasePlates=>shields-sparePlates;
        int aimCharges,aimLaunch;
        bool aimShown;
        Aid offerAid;
        const float PadWait=3;
        float settledFor;
        int padFrame,padNumber;
        Vector2 restCentre;
        bool offering;

        void ResetBoostWait(){
            offering=false;
            settledFor=0;
            offerAid=Aid.None;
        }

        void ResetBoostOffer(){
            ResetBoostWait();
            aimShown=false;
            sparePlates=aimCharges=aimLaunch=0;
            if(Pool)Pool.DeepTank=false;
        }

        bool UpgradeRun=>Offers && ads!=null && !d.Guided && !m.PracticeOnly &&
            d.Run?.Campaign==true && d.Run.Lesson==lesson && !d.Run.Won && BoostRoom>=4;

        void RestoreBoostUpgrade(){
            if(!UpgradeRun)return;
            int remaining=ads.Pips(d.Run.Id);
            if(remaining<=0)return;
            switch((Aid)ads.Kind(d.Run.Id)){
                case Aid.Power:
                    aimCharges=Min(5,remaining);
                    aimLaunch=campaign.Slime.Launches;
                    break;
                case Aid.Shield:
                    shields=BasePlates+Min(3,remaining);
                    sparePlates=Min(3,remaining);
                    break;
                case Aid.Oxygen:
                    if(Pool && Pool.Flooded)Pool.DeepTank=Pool.Oxygen=oxygenOn=true;
                    break;
            }
        }

        // Called only after the free charge or earned reward is saved, with
        // the same active ticket. Repeating a callback never stacks a plate.
        void ApplyBoostUpgrade(){
            if(!UpgradeRun || !campaign || ads.Pips(d.Run.Id)<=0)return;
            RestoreBoostUpgrade();
            boostAt=time;
            boostFxPoint=Lane;
            lastBoost=(Aid)ads.Kind(d.Run.Id);
            Sound("mbox_7",.4f);
        }

        // Sky shots whose preview has not met a surface, and cancelled
        // gestures, do not spend guides. Only a committed launch does.
        void TrackAimLaunch(){
            if(aimCharges==0)return;
            var s=campaign.Slime;
            if(s.Launches!=aimLaunch){
                aimLaunch=s.Launches;
                if(aimShown && d.Run!=null)ads.SetPips(d.Run.Id,--aimCharges);
                aimShown=false;
            }else if(!s.Pulling && p.Down)aimShown=false;
        }

        Aid UsefulBoost(out int pad){
            pad=0;
            if(!circuit || (!FreePickups && (circuit.ExitUnlocked || circuit.Pressed==0)))return Aid.None;
            // In a free room, the lock count is never a pad index. Only
            // offer on the exact surface where this item was collected.
            for(int i=0;i<pickupCount;i++){
                var token=pickups[i];
                if((taken&token.Bit)==0 || token.Kind==Aid.Checkpoint)continue;
                if(FreePickups?!OnBoostPad(token.Gate):token.Gate+1!=circuit.Pressed)continue;
                pad=token.Gate+1;
                if(token.Kind==Aid.Oxygen && oxygenOn && (FreePickups || circuit.Pressed<circuit.Points.Length/2))
                    return Aid.Oxygen;
                if(token.Kind==Aid.Shield && shields>0 && (FreePickups?
                    laserMask!=0 || reef.BugCount>0 || reef.ShoalCount>0:(laserMask>>circuit.Pressed)!=0))
                    return Aid.Shield;
                if(token.Kind==Aid.Power && powerOn)return Aid.Power;
            }
            return Aid.None;
        }

        bool AtBoostRest()=>AtBoostRest(padNumber);
        bool AtBoostRest(int pad){
            var s=campaign.Slime;
            if(!campaign.Owner.CanControl || campaign.Matter.EscapedCount!=0 ||
               s.Pulling || s.Flying || !s.Anchored || Recalling || DiveLost ||
               laserIndex>=0 || reef.Warning>0 || time<reefUntil)return false;
            if(Pool && (Pool.Moving || Pool.GripIndex>=0 || Pool.Breath<1 ||
                Pool.HoldingRecall || Pool.Exhausted))return false;
            if(pad==0 || !OnBoostPad(pad-1))return false;
            Vector2 at=Lane;
            for(int j=0;j<reef.BugCount;j++)
                if((d.Run.SpentBugs&(1<<j))==0 &&
                   (reef.Bugs[j].At(reef.Clock)-at).sqrMagnitude<.13f*.13f)return false;
            return true;
        }

        // The timer belongs to one uninterrupted landing. Input and safety
        // checks run before accrual, even on the final frame. Never take
        // control from a drag or start playback on the player's behalf.
        bool ReadBoostOffer(){
            if(!UpgradeRun || d.Run.Original || ads.Offered(d.Run.Id) || p.Down || p.Held ||
               p.Up || back || ui.Interrupted || (qa==null && adBackground)){
                ResetBoostWait();return false;
            }
            var next=UsefulBoost(out var pad);
            bool free=FreeBoostAvailable;
            if(next==Aid.None || (!free && !CanWatchBoost) || !AtBoostRest(pad)){
                ResetBoostWait();return false;
            }
            var centre=Lane;
            // Allow idle jiggle of the soft body, but not sliding across the
            // surface. Compare to a fixed anchor, not just the previous frame.
            if(!offering || offerAid!=next || padNumber!=pad ||
               padFrame+1!=Time.frameCount || (centre-restCentre).sqrMagnitude>.012f*.012f){
                restCentre=centre;settledFor=0;
                padNumber=pad;offerAid=next;offering=true;
            }else settledFor+=Min(dt,.1f);
            padFrame=Time.frameCount;
            if(settledFor<PadWait){
                DrawBoostChip(next,781,free);
                return true;
            }
            ResetBoostWait();
            OpenBoostOffer((int)next,next==Aid.Power?5:next==Aid.Shield?3:1,BoostName(next),BoostBenefit(next));
            return true;
        }

        static string BoostName(Aid next)=>next switch{
                Aid.Shield=>"Extra shield", Aid.Oxygen=>"Deep tank", _=>"Landing guide"
        };
        static string BoostBenefit(Aid next)=>next switch{
            Aid.Shield=>"Block 3 extra hits",
            Aid.Oxygen=>"4× total dive time",
            _=>"Preview 5 landings"
        };

        void DrawBoostChip(Aid kind,float y,bool free){
            ui.Plate(21,y-28,348,56,16,free?Mint:Gold,Navy);
            BoostToken(new Vector2(51,y),kind,18);
            ui.Text(BoostName(kind),78,y-10,16,White,true,TextAnchor.MiddleLeft);
            ui.Text(BoostBenefit(kind),78,y+11,12,Mint,false,TextAnchor.MiddleLeft);
            if(offering){
                var tint=free?Mint:Gold;
                ui.Text(free?(CanWatchBoost?"Free / Video":"Stay · Free"):"Stay · Ad offer",307,y-6,13,tint,true);
                ui.Box(256,y+10,102,6,3,Dim);
                ui.Box(256,y+10,Max(6,102*settledFor/PadWait),6,3,tint);
                ui.Arc(51,y,22,3,-PI*.5f,PI*(2*settledFor/PadWait-.5f),tint);
                ui.Text(settledFor<1?"3":settledFor<2?"2":"1",243,y,16,tint,true);
                return;
            }
            ui.Box(262,y-19,98,38,12,free?Mint:Gold);
            if(!free)ui.Tri(new(273,y-7),new(273,y+7),new(284,y),Navy);
            ui.Text(free?"Free":"Video ad",free?311:321,y,14,Navy,true);
        }
    }
}
