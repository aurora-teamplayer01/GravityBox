using System;
using System.Collections;
using System.Collections.Generic;
using GravityBox.Venom;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace GravityBox.Tests
{
    public sealed class COgheSlimeBodyTests
    {
        const float Dt=1f/120;
        VenomCampaign game;
        SimulationMode simulation;
        bool persistence;
        GameObject barrier;
        [UnitySetUp] public IEnumerator Before()
        { simulation=Physics.simulationMode;persistence=VenomCampaignSave.PersistenceEnabled;Physics.simulationMode=SimulationMode.Script;VenomCampaignSave.PersistenceEnabled=false;yield return null; }
        [UnityTearDown] public IEnumerator After()
        { Physics.simulationMode=simulation;VenomCampaignSave.PersistenceEnabled=persistence;yield return null; }
        void Tick(float flow)
        {
            if(flow>=0)for(int i=0;i<32;i++)game.Matter.SetFlow(i,flow); // diagnostic material override, never an input or pose override
            game.Owner.Step(Dt);game.Owner.Rotation.Step(Dt);Physics.Simulate(Dt);
        }
        IEnumerator Load()
        {
            void Loaded(Scene s,LoadSceneMode m)
            { game=Object.FindFirstObjectByType<VenomCampaign>();game.AutoAdvance=false;game.Owner.enabled=false;game.Owner.Rotation.enabled=false; }
            SceneManager.sceneLoaded+=Loaded;
            try{yield return SceneManager.LoadSceneAsync("COgheSpatial01");}finally{SceneManager.sceneLoaded-=Loaded;}
            for(int i=0;i<120;i++)Tick(-1);
        }
        void Barrier(float height,float length)
        {
            barrier=new GameObject("Probe slit: physical ceiling and wall");barrier.transform.SetParent(game.Root,false);
            barrier.transform.localPosition=new Vector3(0,(-.30f+height+.30f)*.5f,0);
            var box=barrier.AddComponent<BoxCollider>();box.size=new Vector3(length,.60f-height,.62f);
            var surfaces=new List<VenomSurfacePatch>(game.Surfaces);
            foreach(var f in game.Surfaces)if(f.ExteriorGlass&&f.Normal.y<.9f){f.Slippery=true;f.NoSlickClimb=true;}
            for(int sign=-1;sign<=1;sign+=2)
            {
                var side=new GameObject("Probe wall face");side.transform.SetParent(barrier.transform,false);
                side.transform.localPosition=Vector3.right*(sign*length*.5f);side.transform.localRotation=Quaternion.LookRotation(Vector3.right*sign,Vector3.up);
                var patch=side.AddComponent<VenomSurfacePatch>();patch.Shape=box;patch.Size=new Vector2(.62f,.60f-height);patch.Slippery=true;patch.NoSlickClimb=true;surfaces.Add(patch);
            }
            game.Surfaces=surfaces.ToArray();Physics.SyncTransforms();game.Motion.BuildGraph(true);
        }
        IEnumerator Probe(float height,float length,float flow,int fps=0,bool roundTrip=false)
        {
            yield return Load();Barrier(height,length);
            float minY=float.PositiveInfinity,maxY=float.NegativeInfinity;
            foreach(var b in game.Matter.Bodies){minY=Mathf.Min(minY,b.position.y);maxY=Mathf.Max(maxY,b.position.y);}
            float rest=maxY-minY+2*game.Matter.Profile.ParticleRadius;
            var target=game.Root.TransformPoint(new Vector3(.26f,-.30f,-.19f));
            game.CameraRig.Frame(720,1280,0,true);game.TouchPoint(game.Owner.View.WorldToScreenPoint(target));
            Assert.NotNull(game.Motion.Get(0),"Screen tap must issue a campaign order");
            int crossed=0;float peak=0;
            for(int t=0;t<30/Dt&&!game.Owner.Lost;t++)
            {
                Tick(flow);crossed=0;
                foreach(var b in game.Matter.Bodies)
                {var p=game.Root.InverseTransformPoint(b.position);if(p.x>length*.5f+game.Matter.Profile.ParticleRadius)crossed++;if(Mathf.Abs(p.x)<length*.5f)peak=Mathf.Max(peak,p.y+.30f+game.Matter.Profile.ParticleRadius);}
                if(crossed==32)break;
                if(t%(fps>0?120/fps:240)==0)yield return null;
            }
            Debug.Log($"SLIT height={height:F3} length={length:F3} flow={flow} rest={rest:F4} crossed={crossed} peak={peak:F4} freed={game.Motion.FreedNodes} centre={game.Root.InverseTransformPoint(game.Motion.Centre(0)):F4} lost={game.Owner.Lost} reachable={game.Motion.LastMoveReachable}");
            Assert.IsFalse(game.Owner.Lost);
            Assert.AreEqual(0,game.Motion.FreedNodes,"No recovery teleport may count as squeezing");
            Assert.LessOrEqual(peak,height+.003f,"All crossing tissue stays under the ceiling");
            Assert.AreEqual(32,crossed,"Whole body must crawl through the real slit");
            if(roundTrip)
            {
                // Finish the original move before reversing; never reposition any particle.
                for(int t=0;t<4/Dt;t++){Tick(flow);if(t%(120/fps)==0)yield return null;}
                var home=game.Root.TransformPoint(new Vector3(-.26f,-.30f,-.19f));
                game.CameraRig.Frame(720,1280,0,true);game.TouchPoint(game.Owner.View.WorldToScreenPoint(home));
                Assert.NotNull(game.Motion.Get(0),"Return screen tap creates an order");
                int returned=0;
                for(int t=0;t<30/Dt;t++)
                {
                    Tick(flow);returned=0;
                    foreach(var b in game.Matter.Bodies)if(game.Root.InverseTransformPoint(b.position).x<-length*.5f-game.Matter.Profile.ParticleRadius)returned++;
                    if(returned==32)break;
                    if(t%(120/fps)==0)yield return null;
                }
                Assert.AreEqual(32,returned,"Whole body can return through the same slit");
                Assert.AreEqual(0,game.Motion.FreedNodes);Assert.IsFalse(game.Owner.Lost);
                Debug.Log($"SLIT return fps={fps} length={length} returned={returned} freed={game.Motion.FreedNodes}");
            }
        }
        IEnumerator Rebound(int fps)
        {
            float[] rise=new float[2];
            for(int variant=0;variant<2;variant++)
            {
                yield return Load();
                foreach(var f in game.Surfaces)f.Slippery=true;
                game.ResetLevel();
                // Controlled drop fixture: spawn positions were captured during Awake, so changing Spawn alone
                // does not relocate the reset body. Arrange the initial fall once, never during the trajectory.
                foreach(var b in game.Matter.Bodies)b.position+=Vector3.up*.17f;
                if(variant==1)
                {
                    var skin=game.Owner.Apparatus.gameObject.AddComponent<COgheSlimeBodyElastic>();
                    skin.InitializeMechanism(game);
                }
                float low=100;bool hit=false;
                for(int t=0;t<2/Dt;t++)
                {
                    Tick(-1);float y=game.Root.InverseTransformPoint(game.Motion.Centre(0)).y;
                    if(y<-.25f)hit=true;
                    if(hit){low=Mathf.Min(low,y);rise[variant]=Mathf.Max(rise[variant],y-low);}
                    if(t%(120/fps)==0)yield return null;
                }
                Assert.IsTrue(hit);Assert.AreEqual(0,game.Motion.FreedNodes);Assert.IsFalse(game.Owner.Lost);
            }
            Debug.Log($"REBOUND fps={fps} ordinaryRise={rise[0]:F4} elasticRise={rise[1]:F4}");
            Assert.Greater(rise[1],.025f,"Elastic body must rebound visibly without a scripted impulse");
            Assert.Greater(rise[1],rise[0]+.015f,"Restitution changes the physical result");
        }
        [UnityTest] public IEnumerator ElasticBodyRebounds60(){yield return Rebound(60);}
        [UnityTest] public IEnumerator ElasticBodyRebounds30(){yield return Rebound(30);}
        [UnityTest] public IEnumerator DraftForceDependsOnFragmentAreaAndImmersion()
        {
            yield return Load();
            var draft=game.Owner.Apparatus.gameObject.AddComponent<COgheSlimeBodyDraft>();draft.Size=Vector3.one*2;draft.InitializeMechanism(game);
            // Force-law fixture: explicit topology arrangement, not a player solve. No simulation advances here.
            foreach(var b in game.Matter.Bodies)b.linearVelocity=Vector3.zero;
            draft.StepMechanism(game,Dt);float whole=draft.AppliedForce.y;
            Assert.AreEqual(32,draft.ImmersedParticles);Assert.That(whole,Is.EqualTo(.86f).Within(.0001f));
            var half=new bool[32];for(int i=0;i<16;i++)half[i]=true;
            game.Matter.Partition(game.Matter.Groups[0],half);Assert.AreEqual(2,game.Matter.TotalFragmentCount);
            draft.StepMechanism(game,Dt);float divided=draft.AppliedForce.y;
            Assert.That(divided,Is.EqualTo(whole*Mathf.Pow(2,1f/3f)).Within(.001f));
            Assert.Less(whole/.096f,9.81f);Assert.Greater(divided/.096f,9.81f);
            draft.Size=Vector3.one*.001f;draft.StepMechanism(game,Dt);Assert.AreEqual(0,draft.ImmersedParticles);Assert.AreEqual(Vector3.zero,draft.AppliedForce);
            Debug.Log($"DRAFT full={whole:F4}N split={divided:F4}N gravity={.096f*9.81f:F4}N");
        }
        [UnityTest] public IEnumerator DraftWholeFallsAndHalvesRiseInPhysicsFixture()
        {
            float[] moved=new float[3];
            for(int variant=0;variant<3;variant++)
            {
                yield return Load();game.ResetLevel();foreach(var f in game.Surfaces)f.Slippery=true;
                var draft=game.Owner.Apparatus.gameObject.AddComponent<COgheSlimeBodyDraft>();draft.Size=new Vector3(.7f,.8f,.5f);draft.InitializeMechanism(game);
                // Controlled force fixture. Arrange separate lobes once; production Q must make them in level solves.
                if(variant>0)
                {
                    var mask=new bool[32];for(int i=0;i<16;i++)mask[i]=true;game.Matter.Partition(game.Matter.Groups[0],mask);
                    if(variant==2)
                    {for(int i=0;i<32;i++)mask[i]=i%16<8;game.Matter.Partition(game.Matter.Groups[0],mask);game.Matter.Partition(game.Matter.Groups[16],mask);}
                }
                Vector3 centre=game.Motion.Centre(0);
                for(int i=0;i<32;i++)game.Matter.Bodies[i].position=game.Matter.Bodies[i].position-centre+new Vector3(variant==2?(i%16<8?-.12f:.12f):variant==1?(i<16?-.12f:.12f):0,-.08f,variant==2?(i<16?-.10f:.10f):-.10f);
                Physics.SyncTransforms();float initial=game.Motion.Centre(0).y;
                for(int t=0;t<.6f/Dt;t++)
                {game.Owner.Step(Dt);draft.StepMechanism(game,Dt);Physics.Simulate(Dt);if(t%2==0)yield return null;}
                moved[variant]=game.Motion.Centre(0).y-initial;
                Assert.AreEqual(1<<variant,game.Matter.TotalFragmentCount);Assert.IsFalse(game.Owner.Lost);
            }
            Debug.Log($"DRAFT physical wholeDelta={moved[0]:F4} halfDelta={moved[1]:F4} quarterDelta={moved[2]:F4} over .6s");
            Assert.Less(moved[0],-.02f);Assert.Greater(moved[1],.02f);Assert.Greater(moved[2],.02f);
        }
        [UnityTest] public IEnumerator ElasticMaterialRestoresOnDisableAndReenable()
        {
            yield return Load();var shape=game.Matter.Bodies[0].GetComponent<Collider>();var original=shape.sharedMaterial;
            var skin=game.Owner.Apparatus.gameObject.AddComponent<COgheSlimeBodyElastic>();skin.InitializeMechanism(game);
            Assert.AreNotSame(original,shape.sharedMaterial);Assert.That(shape.sharedMaterial.bounciness,Is.EqualTo(.9f).Within(.001f));
            skin.enabled=false;Assert.AreSame(original,shape.sharedMaterial);
            skin.enabled=true;Assert.AreNotSame(original,shape.sharedMaterial);
            skin.enabled=false;Assert.AreSame(original,shape.sharedMaterial);
        }
        [UnityTest] public IEnumerator SlitTunnelRoundTrip30(){yield return Probe(.035f,.24f,-1,30,true);}
        [UnityTest] public IEnumerator Slit35RoundTrip60(){yield return Probe(.035f,.04f,-1,60,true);}
        [UnityTest] public IEnumerator Slit35RoundTrip30(){yield return Probe(.035f,.04f,-1,30,true);}
        [UnityTest,Explicit("Diagnostic long slit probe")] public IEnumerator ProbeTunnel35(){yield return Probe(.035f,.24f,-1,60,true);}
        [UnityTest,Explicit("Diagnostic slit probe")] public IEnumerator ProbeSlit35Baseline(){yield return Probe(.035f,.04f,-1);}
        [UnityTest,Explicit("Diagnostic slit probe")] public IEnumerator ProbeSlit35Soft(){yield return Probe(.035f,.04f,1);}
        [UnityTest,Explicit("Diagnostic slit probe")] public IEnumerator ProbeSlit50Baseline(){yield return Probe(.05f,.04f,-1);}
    }
}
