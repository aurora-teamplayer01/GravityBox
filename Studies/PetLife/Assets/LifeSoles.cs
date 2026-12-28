using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Work in body space. A camera orbit is not a stride. Only a change
        // in the pet's actual horizontal position can pull a trail behind it.
        float previousX, dragX;
        Lineage lastSpecimen;
        Page previousDeck;

        // Keep the whole footprint above the care tray. Move pet and room
        // together. A single framing per form avoids zooming during a turn.
        float supportLine=516;
        void FrameWetDeck(Lineage dna,ref float deck){
            supportLine=deck;
            if(!OrbitRoom||page==Page.Toys||dna.Stage<=4||!dna.PlayCoat)return;
            bool home=page==Page.Home;
            float grown=Ramp(dna.Stage,4,9);
            float border=dna.Species switch{
                0=>home?13:15,
                4 or 5=>home?4:11,
                _=>home?0:7
            };
            if(!home){
                // Titan spreads sideways. Spectre and Hydra need extra
                // clearance above their crowns, particularly during a bath.
                float inset=dna.Species switch{0=>.16f,6=>.06f,10=>.095f,_=>0};
                factor*=1-grown*inset;
            }
            py-=grown*border;
            deck-=grown*border;
            supportLine=deck;
        }

        partial void PreviewSole();
        void PrepareSole(Lineage dna,Vector4 torso){
            if(dna.Stage<=0 || !dna.PlayCoat || signal!=null){
                pet.Wet=default;
                lastSpecimen=null;
                PreviewSole();
                return;
            }
            bool home=page==Page.Home;
            float x=home?roam.X:px;
            bool same=dna==lastSpecimen && page==previousDeck;
            if(!same)dragX=0;
            float velocity=same && dt<.12f?(x-previousX)/Max(.001f,dt):0;
            previousX=x;lastSpecimen=dna;previousDeck=page;
            dragX=Lerp(dragX,Clamp(-velocity*.00281f,-.224f,.224f),1-Exp(-dt*12));
            float lift=Max(0,torso.w);
            bool mobileDeck=false;
            // In a mini game the board, not the generic display plinth,
            // determines when the feet really touch a support.
            if(page==Page.Exercise && exercise!=null){
                lift=exercise.FootLift;mobileDeck=true;
            }else if(page==Page.Arcade && arcade!=null && !ArcadeSummary){
                lift=arcade.FootLift;mobileDeck=true;
            }else if(page==Page.Toys && toy==0)lift=Max(lift,volleyLift);
            else if(page==Page.Reveal)lift=Max(lift,RevealDeck-py);
            else if(home)lift=Max(lift,supportLine-py-PetWorld.Rise(HomeDepth));
            float contact=1-SmoothStep(0,1,InverseLerp(.05f,mobileDeck?10:20,lift));
            contact*=1-SmoothStep(0,1,InverseLerp(.01f,.41f,pet.PetGesture.w));
            var right=Quaternion.Euler(0,-petTurn-torso.z,0)*Vector3.right;
            float scale=(1.019f+.027f*dna.Stage)*factor*Max(.25f,stretch*(1+torso.y));
            float pixels=1600*Cloud.Unit*scale*Cos(11*Deg2Rad)*(home?.89f:1);
            pet.Wet=new WetContact{
                Enabled=true,Ground=contact,
                Tension=Min(.16f,lift*contact/Max(1,pixels)),
                Load=Clamp(-torso.y*4.6f,-.26f,.86f),Trail=right*(dragX*contact)
            };
            PreviewSole();
        }

        // Keep the footprint on the deck when the animal jumps.
        bool GroundShadow(float hop){
            if(hop<=.001f || !pet.Wet.Enabled || InStudio || Performing)return false;
            world.Place(pet.Root,px,py,factor*Max(.2f,1-.004f*hop),HomeDepth);
            pet.Root.position+=Vector3.up*(hop/(1600*Cos(11*Deg2Rad)*(page==Page.Home?.89f:1)));
            return true;
        }
    }
}
