using System.Collections;
using System.IO;
using System.Text;
using GravityBox.Venom;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace GravityBox.Tests
{
    /// <summary>Slime Trial S4–S8 physics probes (Explicit, throwaway evidence; Docs/LevelDesign/COghe/SlimeTrial/S5.md, S6.md).
    /// They add plain colliders to the S1 room at run time (no builder, no scene change) and launch through the player's
    /// pointer path: can the 32-particle body squeeze under a low slit, and does a restitutive surface rebound it in a
    /// controlled way? Reports go to Artifacts/SlimeTrial/probe-*.txt.</summary>
    public sealed partial class COgheSlimeTrialTests
    {
        private GameObject ProbeBlock(string name,Vector3 min,Vector3 max,PhysicsMaterial material=null)
        {
            var go=new GameObject(name,typeof(BoxCollider));go.transform.SetParent(game.Root,false);go.transform.localPosition=(min+max)*.5f;
            var box=go.GetComponent<BoxCollider>();box.size=max-min;if(material!=null)box.sharedMaterial=material;Physics.SyncTransforms();return go;
        }
        /// <summary>Box-local rectangle of the floor made slick (the floor patch is c.Surfaces[0]).</summary>
        private void ProbeSlickFloor(float x0,float x1)
        {
            var floor=game.Surfaces[0];Vector3 a=floor.transform.InverseTransformPoint(game.Root.TransformPoint(new Vector3(x0,-.30f,-.10f))),b=floor.transform.InverseTransformPoint(game.Root.TransformPoint(new Vector3(x1,-.30f,.10f)));
            floor.SlipRegions=new[]{Rect.MinMaxRect(Mathf.Min(a.x,b.x),Mathf.Min(a.y,b.y),Mathf.Max(a.x,b.x),Mathf.Max(a.y,b.y))};
        }
        private float BodyHeight(){float lo=9,hi=-9;foreach(var b in game.Matter.Bodies){float y=Local(b.position).y;lo=Mathf.Min(lo,y);hi=Mathf.Max(hi,y);}return hi-lo+2*game.Matter.Profile.ParticleRadius;}

        [UnityTest,Explicit,Timeout(3600000)] public IEnumerator SlimeProbeSqueeze()
        {
            var log=new StringBuilder();
            foreach(bool slick in new[]{false,true})
            foreach(float gap in new[]{.035f,.045f,.055f})
            foreach(float power in new[]{.1f,.2f,.35f,.55f,.8f,1f})
            {
                yield return Load("S1");ticksPerFrame=16;
                // a slit: a block from the ceiling down to `gap` over the floor, x .00….06, full depth; the slime starts at x −.14
                ProbeBlock("Slit roof",new Vector3(.00f,-.30f+gap,-.10f),new Vector3(.06f,.50f,.10f));
                if(slick)ProbeSlickFloor(-.04f,.10f);
                yield return Settle();float rest=BodyHeight();float minH=9,maxX=-9;
                perTick=()=>{var c=Body;if(c.x>-.02f&&c.x<.08f)minH=Mathf.Min(minH,BodyHeight());maxX=Mathf.Max(maxX,c.x);};
                yield return Shoot(new Shot(0,power),null,3);perTick=null;
                string line=$"gap {gap*100:F1} cm slickFloor={slick} power {power:P0}: rest height {rest*100:F1} cm, min height in slit {(minH<9?minH*100:0):F1} cm, max centre x {maxX:F3}, final {Body:F3} anchored={slime.Anchored} lost={game.Owner.Lost} {game.Failure} through={(Body.x>.07f)}";
                log.AppendLine(line);Debug.Log("SLIME PROBE "+line);File.WriteAllText($"{Out}/probe-squeeze.txt",log.ToString());
            }
        }

        [UnityTest,Explicit,Timeout(3600000)] public IEnumerator SlimeProbeBounce()
        {
            var log=new StringBuilder();log.AppendLine($"Physics.bounceThreshold={Physics.bounceThreshold}");
            foreach(float e in new[]{0f,.6f,.9f})
            foreach(var v in new[]{new Vector2(15,.4f),new Vector2(15,.8f),new Vector2(30,1f)})
            {
                yield return Load("S1");ticksPerFrame=4;
                var m=new PhysicsMaterial("probe bounce"){bounciness=e,bounceCombine=PhysicsMaterialCombine.Maximum,dynamicFriction=0,staticFriction=0,frictionCombine=PhysicsMaterialCombine.Minimum};
                ProbeBlock("Bounce wall",new Vector3(.05f,-.28f,-.10f),new Vector3(.08f,.50f,.10f),m);   // right face of the slime's flight, x .05
                yield return Settle();Vector3 vin=Vector3.zero,vout=Vector3.zero;bool hit=false;float tHit=0,t=0;
                perTick=()=>{t+=Dt;Vector3 vel=Vector3.zero;foreach(var b in game.Matter.Bodies)vel+=b.linearVelocity;vel/=32;vel=game.Root.InverseTransformDirection(vel);
                    if(!hit&&vel.x>0)vin=vel;if(!hit&&Body.x>-.01f&&vel.x<=0&&vin.x>0){hit=true;tHit=t;}if(hit&&t<tHit+.15f&&vel.x<vout.x)vout=vel;};
                yield return Shoot(new Shot(v.x,v.y),null,3);perTick=null;
                string line=$"e={e} shot {v}: vin {vin:F2} vout(min x within .15s) {vout:F2} ratio {(vin.x>0?-vout.x/vin.x:0):F2} final {Body:F3} anchored={slime.Anchored}";
                log.AppendLine(line);Debug.Log("SLIME PROBE "+line);File.WriteAllText($"{Out}/probe-bounce.txt",log.ToString());
                Object.Destroy(m);
            }
        }
    }
}
