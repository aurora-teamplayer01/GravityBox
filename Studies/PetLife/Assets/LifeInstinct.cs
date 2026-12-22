using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // The new body tries a gesture on landing. The same gesture becomes
        // its greeting, and a softer answer to the player's touch. Use only
        // the currently displayed snapshot, including during album replay.
        void Instinct(ref Pose q,Lineage dna,float age,float side,ref float fan,ref float reach){
            float u,weight;
            if(Performing){
                u=(clock-LandAt-.19f)/1.36f;
                weight=1;
            }else if(page==Page.Toys && span>0 && toy==dna.MemoryToy){
                // Leave the toy's own choreography and gaze in charge.
                u=Phase;weight=.39f;
                q.Beam(.49f*Wave(u,.17f,.75f,1));
                fan=Max(fan,.63f*Wave(u,.02f,.31f,.68f));
            }else if((page==Page.Home||page==Page.Album||page==Page.Portrait)&&
                     (acting==Act.Poke||acting==Act.Cuddle)&&age<2.31f){
                if(page==Page.Home&&d.Recovery!=0)return;
                if(Abs(contact)>.08f)side=Sign(contact);
                u=(age-.64f)/1.62f;
                weight=acting==Act.Cuddle?.57f:.88f;
            }else if(page==Page.Home&&!Attention&&!roam.Walking&&d.Recovery==0){
                float energy=Ramp((float)d.Need[2],17,40);
                float mood=Ramp((float)d.Need[3],29,48);
                weight=Min(energy,mood);
                if(weight<=0)return;
                if(Abs(roam.X)>1)side=-Sign(roam.X);
                switch(roam.Act){
                    case PauseAct.Welcome:
                        // A stroke resets the roam clock. Don't answer twice.
                        if(acting==Act.Poke||acting==Act.Cuddle)return;
                        u=roam.Time/1.23f;
                        break;
                    case PauseAct.Groom:
                        // The shoulder inspection is over. Try out the parts
                        // we just shook dry, then settle before walking away.
                        u=(roam.Time-2.21f)/1.58f;weight*=.71f;
                        break;
                    case PauseAct.Listen when dna.MemoryToy>=0:
                        // Answer the familiar sound with a remembered trick.
                        EchoToy(ref q,dna.MemoryToy,(roam.Time-1.91f)/1.63f,side,weight,ref fan);
                        return;
                    default:return;
                }
            }else return;
            if(u<=0||u>=1)return;
            weight*=.69f+.31f*dna.Stage/9;
            float gather=weight*Wave(u,0,.21f,.42f);
            float open=weight*Wave(u,.17f,.5f,.83f);
            float flick=weight*Wave(u,.56f,.73f,1);
            float hold=weight*HoldPose(u,0,.3f,.64f,1);
            float arc=side*(gather-flick);
            float yaw=0,lean=0,stretchBy=0,hop=0;
            float lookX=q.gaze,lookY=q.up;
            // The body winds up before the eyes or fins lead the return.
            switch(dna.Species){
                case 0: // Titan tests its weight with a stomp, then puffs up.
                    hop=10*gather;stretchBy=.06f*gather-.16f*open+.055f*flick;
                    q.nod+=10*(flick-open);q.swell+=.8f*flick;
                    fan=Max(fan,open);q.flare+=flick;
                    break;
                case 1: // Leviathan swims an S with the neck ahead of the foot.
                    yaw=25*arc;lean=-7*arc;q.roll+=12*arc;
                    q.tip+=.14f*side*(open-flick);q.rise+=.09f*open;
                    reach+=.16f*open;fan=Max(fan,flick);
                    break;
                case 2: // Eclipse contracts into a quiet dot, then radiates.
                    q.lids=Max(q.lids,gather);q.rise-=.086f*gather;
                    stretchBy=.13f*(open-gather);q.flare+=hold;
                    q.up+=.87f*open;q.gape+=.42f*open;hop=13*open;
                    break;
                case 3: // Kraken catches sight of a tentacle and curls around it.
                    q.up-=.93f*hold;q.gaze+=side*open;q.roll+=side*11*open;
                    yaw=-side*29*open;lean=side*6*flick;fan=Max(fan,hold);
                    q.tip+=side*.105f*flick;reach+=.117f*flick;
                    break;
                case 4: // Mantis stalks, darts, then snaps back in surprise.
                    float dart=weight*Wave(u,.35f,.48f,.64f);
                    q.focus+=hold;q.tip-=side*.075f*gather;
                    stretchBy=-.12f*gather+.09f*dart;reach+=.23f*dart-.06f*gather;
                    q.gape+=.59f*dart;q.flare+=dart;q.nod+=11*flick;
                    break;
                case 5: // Behemoth rocks back and blows out both cheeks.
                    q.cheeks+=hold;q.purse+=gather;q.swell+=.67f*open;
                    lean=side*7*open;q.roll-=side*8*open;
                    stretchBy=-.111f*flick;q.gape+=.36f*flick;reach+=.14f*flick;
                    break;
                case 6: // Spectre floats up and hangs for a moment.
                    hop=18*hold;q.rise+=.088f*open;lean=side*6*hold;
                    q.roll-=side*11*flick;q.lids=Max(q.lids,.74f*hold);
                    q.flare+=hold;stretchBy=.077f*hold;
                    break;
                case 7: // Stag dips the crown, then poses in profile.
                    q.nod+=12*(open-gather);yaw=side*38*open;
                    q.roll-=side*8*flick;q.up+=.75f*open;
                    stretchBy=-.087f*gather;q.flare+=flick;
                    break;
                case 8: // Watcher scans both sides, then locks onto the owner.
                    float scan=side*weight*(HoldPose(u,0,.10f,.24f,.35f)-HoldPose(u,.32f,.42f,.51f,.62f));
                    q.gaze+=scan;q.roll-=8*scan;yaw=16*arc;
                    q.focus+=flick;q.rise+=.055f*flick;reach+=.17f*flick;
                    break;
                case 9: // Manta takes two strokes and glides back down.
                    float wing=gather+flick;
                    fan=Max(fan,wing);q.flare+=wing;lean=9*arc;
                    hop=15*open;stretchBy=.065f*open-.076f*wing;q.nod+=8*open;
                    break;
                case 10: // Hydra answers one side with a second playful snap.
                    yaw=33*arc;q.tip+=.117f*arc;
                    q.gape+=.57f*(gather+flick);q.up+=.68f*open;
                    reach+=.14f*(gather+flick);q.focus+=hold;
                    break;
                case 11: // Swarm tracks a tiny orbit around its head.
                    float orbit=side*hold*Sin(2*PI*u);
                    q.up-=hold*Cos(2*PI*u);q.gaze+=orbit;
                    q.tip+=.097f*orbit;lean=-9*orbit;
                    q.roll+=11*orbit;fan=Max(fan,hold);q.flare+=flick;
                    break;
            }
            // No further than the existing poke. Keep an instrument at the
            // mouth while the pet is blowing, and don't break a ball catch.
            if(page==Page.Toys){
                q.gaze=lookX;q.up=lookY;
                if(toy==0||toy==2||toy==3)reach=0;
                hop=0;
            }
            reach=Clamp(reach,-.1f,.285f);
            if(Performing){
                // The ceremony owns the root transform, not the normal Follow
                // springs. Offsets vanish before Skip or the reward panel.
                petTurn+=yaw;turn+=lean;stretch+=stretchBy;py-=hop;
            }else{
                q.twist+=yaw;q.lean+=lean;q.squash+=stretchBy;q.jump+=hop;
            }
        }

        static void EchoToy(ref Pose q,int toy,float u,float side,float w,ref float fan){
            if(u<=0||u>=1)return;
            float a=w*Wave(u,0,.56f,1), rhythm=a*Sin(6*PI*u);
            if(toy!=5)q.Beam(.56f*a); // Music box squeezes its eyes shut, which also smiles.
            switch(toy){
                case 0:q.up+=a;q.nod+=8*a;q.jump+=10*a;break;
                case 1:q.nod-=11*Abs(rhythm);q.roll+=7*rhythm;break;
                case 2:q.cheeks+=a;q.purse+=a;q.nod+=9*a;break;
                case 3:q.gape+=.36f*a;q.purse+=a;q.up+=a;q.swell+=a;break;
                case 4:q.twist+=side*34*a;q.lean+=side*8*a;break;
                case 5:q.Squeeze(.82f*a);q.roll+=10*a*Sin(2*PI*u);break;
                case 6:q.up+=a;q.gaze+=side*rhythm;q.flare+=a;break;
                case 7:q.tip+=.105f*rhythm;q.up-=a;q.focus+=.76f*a;break;
                case 8:q.gape+=.41f*a;q.lean+=7*rhythm;fan=Max(fan,Abs(rhythm));break;
            }
        }
    }
}
