using UnityEngine;
using UnityEngine.InputSystem;

namespace AlienPet.Comic
{
    public sealed partial class ComicPetDemo
    {
        ParticleBody gel;
        bool showMeal=true;
        float viewScale=1;
        void FixedUpdate(){
            if(gel!=null&&!paused)gel.Step(Time.fixedDeltaTime);
        }
        Vector3 HandPoint(Vector2 screen){
            var ray=lens.ScreenPointToRay(screen);
            return ray.GetPoint(-ray.origin.z/ray.direction.z);
        }
        void LabKeys(Keyboard k){
            if(k.eKey.wasPressedThisFrame)LabAction(6);
            if(k.digit1Key.wasPressedThisFrame)Evolve(0,gel.Seed);
            if(k.digit2Key.wasPressedThisFrame)Evolve(1,gel.Seed);
            if(k.digit3Key.wasPressedThisFrame)Evolve(2,gel.Seed);
            if(k.nKey.wasPressedThisFrame)LabAction(7);
            if(k.xKey.wasPressedThisFrame)LabAction(8);
            if(k.rKey.wasPressedThisFrame)LabAction(9);
            if(k.spaceKey.wasPressedThisFrame&&mode==0&&!gel.Xray&&happy<.42f){if(showMeal)Eat();else showMeal=true;}
        }
        void Evolve(int next,int dna){
            drag=rotating=false;
            gel.Change(next,dna);
            showMeal=next==0;
        }
        void LabAction(int id){
            drag=rotating=false;gel.Release();
            switch(id){
                case 6:Evolve((gel.Stage+1)%3,gel.Seed);Sound("creature_merge");break;
                // Increment the family on each new seed. The previous seed
                // remains recoverable by starting the same sequence again.
                case 7:Evolve(Mathf.Max(1,gel.Stage),unchecked(gel.Seed+101));Sound("creature_pop");break;
                case 8:gel.Toggle();Sound("creature_ack_1");break;
                case 9:gel.Reset();SetMode(0);Sound("creature_land");break;
            }
        }
    }
}
