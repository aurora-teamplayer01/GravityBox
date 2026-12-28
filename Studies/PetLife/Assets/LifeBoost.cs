using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Stable slot bits in the paid attempt. The top two bits are shield
        // durability. Slots never migrate when a second chance is hidden.
        const int PowerSlot=1, ShieldSlot=2, AirSlot=4, SparePower=8, SpareShield=16, BeaconSlot=32;
        struct Pickup {
            public Aid Kind;
            public Vector2 Spot;
            public int Gate,Bit;
        }
        readonly Pickup[] pickups=new Pickup[6];
        // Lane metres. Only the catch strip grows. The drawn centre, the
        // checkpoint destination, the seals and the laser contacts stay put.
        const float PadReach=.055f, FlightReach=.070f, TankReach=.125f;
        readonly Vector2[] boostMargins=new Vector2[64];
        int pickupCount,taken,shields,checkpointPad;
        bool powerOn,oxygenOn,checkpointOn;
        int BoostRoom=>lesson+1;
        bool FreePickups=>circuit && circuit.Free;
        float MaxJumpBonus=>powerOn?.5f:PetCampaignTrial.ExtraSpeed(lesson,d.Stats[1]);
        float shieldBreak,boostAt,shieldStart;
        Vector2 breakPoint,boostFxPoint;
        Aid lastBoost;

        bool Taken(int i){
            var slot=pickups[i];
            return (taken&slot.Bit)!=0 || slot.Kind==Aid.Power && powerOn || slot.Kind==Aid.Shield && BasePlates==3;
        }
        void ForgetBoostSweep(){sampledAt=0;ResetBoostWait();}
        void Place(Aid kind,Vector2 spot,int gate,int bit){
            pickups[pickupCount++]=new Pickup{Kind=kind,Spot=spot,Gate=gate,Bit=bit};
        }
        void OnLedge(int number,Aid kind,int bit){
            if(number==0)return;
            int i=number-1;
            if(FreePickups)boostMargins[i]=CatchMargins(circuit,i);
            Place(kind,(Offers || FreePickups)?PadSpot(i):Pool.Landing(circuit,i)+circuit.Normals[i]*.091f,i,bit);
        }
        // Free-room pads are fixed. Divide unused glass on each side once
        // at setup, leaving a body margin between adjacent pads (C46, C50).
        // Never shorten an authored strip even if two original edges touch.
        static Vector2 CatchMargins(GlassCircuit c,int i){
            Vector2 extra=new(PadReach,PadReach);
            for(int j=0;j<c.Points.Length;j++){
                if(i==j || c.Normals[j].y<.99f)continue;
                var delta=c.Points[j]-c.Points[i];
                if(Abs(delta.y)>.02f)continue;
                float gap=Abs(delta.x)-.5f*(c.Widths[i]+c.Widths[j]);
                float share=Max(0,(gap-.044f)*.5f);
                if(delta.x<0)extra.x=Min(extra.x,share);
                else extra.y=Min(extra.y,share);
            }
            return extra;
        }
        // Cargo's third switch is on a wall. The horizontal glass directly
        // beyond it is the landing and must have real upper-face contacts.
        static readonly Vector2 CargoRest=new(.61f,.29f);
        bool CargoLedge(int i)=>BoostRoom==9 && i==2;
        Vector2 PadSpot(int i)=>(CargoLedge(i)?CargoRest:circuit.Points[i])+Vector2.up*.081f;
        bool OnBoostPad(int i){
            if(CargoLedge(i))return GlassCircuit.Supported(campaign,CargoRest,Vector2.up,.17f+PadReach);
            if(circuit.Normals[i].y<.99f)return false;
            var extra=FreePickups?boostMargins[i]:new Vector2(PadReach,PadReach);
            var centre=circuit.Points[i];
            centre.x+=(extra.y-extra.x)*.5f;
            float half=(circuit.Widths[i]+extra.x+extra.y)*.5f;
            return GlassCircuit.Supported(campaign,centre,circuit.Normals[i],half);
        }
        Pickup CurrentPickup(int i){
            var item=pickups[i];
            if(Offers || FreePickups)item.Spot=PadSpot(item.Gate);
            return item;
        }
        void SetupBoost(){
            ResetRecall();
            ResetBoostOffer();
            pickupCount=taken=shields=0;
            powerOn=oxygenOn=checkpointOn=false;
            shieldBreak=boostAt=burnAt=-10;
            lastBoost=Aid.None;
            checkpointPad=laserIndex=-1;
            fieldDirtyAt=-1;
            laserSeconds=laserGap=0;
            laserMask=0;
            ResetBoostArt();
            int room=BoostRoom;
            if(d.Opening==4 || room<3)return;
            if(FreePickups){
                foreach(int i in circuit.Free.LaserPads)laserMask|=1UL<<i;
            }else if(Pool)laserMask=BoostLayout[room-21].Lasers;
#if UNITY_STANDALONE
            // Zero pickups, identical hazards, currents, physics and exits.
            if(qa?.Contains("bare-")==true)return;
#endif
            if(FreePickups){
                var field=circuit.Free;
                OnLedge(field.PowerPad+1,Aid.Power,PowerSlot);
                OnLedge(field.ShieldPad+1,Aid.Shield,ShieldSlot);
                if(Pool.Flooded)OnLedge(field.OxygenPad+1,Aid.Oxygen,AirSlot);
                checkpointPad=RecallPad();
                if(checkpointPad>=0)OnLedge(checkpointPad+1,Aid.Checkpoint,BeaconSlot);
            }else if(!Pool && Offers){
                var pads=EarlyPads[lesson];
                OnLedge(pads.Power,Aid.Power,PowerSlot);
                OnLedge(pads.Shield,Aid.Shield,ShieldSlot);
            }else if(!Pool){
                var aid=FirstAid(room);
                var spot=BoostMm[lesson]*.001f;
                if(room==5 && d.Parasites>0)spot=new Vector2(.008f,-.127f);
                Place(aid,spot,BeforeBoost[lesson],aid==Aid.Power?PowerSlot:ShieldSlot);
            }else{
                var sockets=BoostLayout[room-21];
                if(Pool.Flooded && Offers){
                    // Put oxygen on the first safe air stop. Keep the other
                    // tokens on distinct pads and in their original save bits.
                    OnLedge(1,Aid.Oxygen,AirSlot);
                }else if(Pool.Flooded){
                    // The cylinder belongs to the original entry, never to
                    // the saved position when resuming midway through a dive.
                    var p=(Vector2)campaign.Root.InverseTransformPoint(campaign.Owner.Spawn.position);
                    // On the first arc, clear of the body and the entry pill
                    // even when a player arrived carrying a parasite.
                    var offset=room switch{
                        23=>new Vector2(.14f,.245f),
                        29=>new Vector2(.206f,.03f),
                        >=30=>new Vector2(.14f,.191f),
                        _=>new Vector2(.201f,0)
                    };
                    Place(Aid.Oxygen,p+offset,0,AirSlot);
                }
                OnLedge(sockets.Power,Aid.Power,PowerSlot);
                OnLedge(sockets.Shield,Aid.Shield,ShieldSlot);
                OnLedge(sockets.Backup,Aid.Power,SparePower);
                OnLedge(sockets.Refill,Aid.Shield,SpareShield);
                checkpointPad=RecallPad();
                if(checkpointPad>=0)OnLedge(checkpointPad+1,Aid.Checkpoint,BeaconSlot);
            }
            int saved=d.Run?.Booster??0;
            taken=saved&63;
            shields=saved>>6;
            powerOn=(taken&(PowerSlot|SparePower))!=0;
            RestoreBoostUpgrade();
            if(!Pool)return;
            Pool.Oxygen=oxygenOn=Pool.DeepTank || (taken&AirSlot)!=0;
            if(Pool.DeepTank)taken|=AirSlot;
            checkpointOn=checkpointPad>=0 && (taken&BeaconSlot)!=0 &&
                (FreePickups?(d.Run.AirStop&0x88)==0x88:circuit.Pressed>checkpointPad);
            if(checkpointOn)Pool.ActivateRecall(checkpointPad);
            else taken&=~BeaconSlot;
        }
        // Stand-alone pickups can be earned without advancing a lock.
        // Snapshot mask and beacon before synchronous damage saves, then
        // coalesce other changes into the normal end-of-frame room save.
        long fieldDirtyAt=-1;
        void StageFieldSave(){
            if(!FreePickups || d.Run==null || !d.Run.Campaign)return;
            d.Run.AirStop=Pool.AirStop;
            fieldDirtyAt=d.Revision;
        }
        void StoreBoost(){
            // Earned plates have their own ticket ledger. The game save
            // still fits the original byte, even when showing six plates.
            if(d.Run==null || !d.Run.Campaign)return;
            d.Run.Booster=taken|(BasePlates<<6);
            StageFieldSave();
        }
        void Collect(Pickup item,float fraction){
            taken|=item.Bit;
            lastBoost=item.Kind;boostAt=time;boostFxPoint=item.Spot;
            switch(item.Kind){
                case Aid.Power:powerOn=true;break;
                case Aid.Shield:
                    if(shields==0)shieldStart=fraction;
                    shields=3+sparePlates;break;
                case Aid.Oxygen:Pool.Oxygen=oxygenOn=true;break;
                case Aid.Checkpoint:
                    checkpointOn=true;
                    Pool.ActivateRecall(checkpointPad);
                    break;
            }
            StoreBoost();
#if UNITY_STANDALONE
            if(qa!=null)Debug.Log($"PET_BOOST_PICKUP C{BoostRoom:00} {item.Kind} launch={campaign.Slime.Launches} pad={item.Gate+1} shield={shields} at={item.Spot:F3}");
#endif
            Sound(item.Kind==Aid.Checkpoint?"mbox_7":"creature_gulp",.36f);
        }
        void ReadBoost(Vector2 from,Vector2 here,bool continuous){
            shieldStart=0;
            TrackAimLaunch();
            StepBoostArt(here,continuous);
            if(!continuous || campaign.Slime.Launches==0 || !(d.Guided || d.Run?.Campaign==true))return;
            for(int i=0;i<pickupCount;i++){
                var item=CurrentPickup(i);
                if(Taken(i) || (circuit && !FreePickups && circuit.Pressed<item.Gate))continue;
                if(item.Kind==Aid.Checkpoint){
                    // Do not register a return target by skimming the space
                    // above it, or by flying across it on a different branch.
                    if((FreePickups || circuit.Pressed>checkpointPad) && OnBoostPad(checkpointPad))Collect(item,0);
                    continue;
                }
                if(Offers || FreePickups){
                    // Two actual upper-face contacts are still necessary.
                    if((FreePickups || circuit.Pressed==item.Gate+1) && OnBoostPad(item.Gate))Collect(item,1);
                    continue;
                }
                float fraction=BoostTouch(from,here,item.Spot,Pool?TankReach:FlightReach);
                if(fraction<=1)Collect(item,fraction);
                else if(BoostRoom==3 && d.Guided && circuit.Pressed>=1 && campaign.Slime.Anchored)Collect(item,1);
            }
        }
        bool OnSupport(int i)=>GlassCircuit.Supported(campaign,circuit.Points[i],circuit.Normals[i],circuit.Widths[i]*.5f);
        void BreakShield(){
            if(sparePlates>0)ads.SetPips(d.Run.Id,--sparePlates);
            shields--;shieldBreak=time;breakPoint=Lane;
            StoreBoost();
            Sound("mbox_4",.38f);
#if UNITY_STANDALONE
            if(qa!=null)Debug.Log($"PET_SHIELD C{BoostRoom:00} remaining={shields}");
#endif
        }
        bool SoftenBite(){
            if(shields<=0 || reef.Threat<0)return false;
            BreakShield();
            ref var bay=ref reef.Shoals[reef.Threat];
            bay.Quiet=1.2f;bay.Target=bay.Focus=bay.Home;
            bay.Chase=bay.Approach=reef.Warning=0;reef.Threat=-1;
            ReefMessage("Shield saved you!   ·   Swim away","creature_gulp");
            return true;
        }

        ulong laserMask;
        int laserIndex;
        float laserSeconds,laserGap,burnAt;
        Vector2 burnPoint;
        const float LaserDelay=3;
        bool LaserPad(int i)=>i>=0 && i<64 && (laserMask&(1UL<<i))!=0;
        bool StepLaser(Vector2 here,float step){
            if(laserMask==0)return false;
            int pad=-1;
            // Test only real upper-face contacts. No timer on a near miss,
            // a hit on the underside, or a stationary creature below the deck.
            for(int i=0;i<circuit.Points.Length;i++){
                if(!LaserPad(i))continue;
                float reach=FreePickups?circuit.Widths[i]*.5f+.09f:.2f;
                if((here-circuit.Points[i]).sqrMagnitude>reach*reach)continue;
                if(OnSupport(i)){pad=i;break;}
            }
            // A deforming contact can miss a frame. Never reset the clock
            // during the pull, or take three charges for the same discharge.
            if(pad<0 && laserIndex>=0 && (laserGap+=step)<.095f && !campaign.Slime.Flying)return false;
            laserGap=0;
            if(pad!=laserIndex){laserIndex=pad;laserSeconds=0;return false;}
            if(pad<0 || laserSeconds>=LaserDelay)return false;
            float before=laserSeconds;
            laserSeconds=Min(LaserDelay,laserSeconds+step);
            if((int)laserSeconds>(int)before && laserSeconds<LaserDelay)Sound("mbox_4",.21f);
            if(laserSeconds<LaserDelay)return false;
            burnPoint=here;
            burnAt=time;
            if(shields>0){BreakShield();return false;}
            EndDive(3);return true;
        }
    }
}
