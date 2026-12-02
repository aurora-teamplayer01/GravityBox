#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using GravityBox.Venom;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace GravityBox.Tests
{
    public sealed class COgheSlimeProductTests
    {
        const string CatalogPath="Assets/_Game/Venom/Resources/COgheUI/SlimeCatalog.asset";
        VenomCampaignDefinition definition;
        string originalKey;
        bool persistence, seen, temporaryCatalog;
        VenomCampaign game;
        [UnitySetUp] public IEnumerator Before()
        {
            persistence=VenomCampaignSave.PersistenceEnabled;seen=COgheIntro.Seen;
            VenomCampaignSave.PersistenceEnabled=false;COgheIntro.Seen=true;
            COgheProductMode.OverrideForTests=true;
            COgheShop.ResetForTests(new COgheShop.State{Migrated=true,Agility=10,Intelligence=10,Emotion=0});
            COgheAds.ResetForTests();COgheEntitlements.ResetForTests();COgheEconomy.ResetForTests();
            definition=AssetDatabase.LoadAssetAtPath<VenomCampaignDefinition>("Assets/_Game/Venom/SlimeTrial/Definitions/SlimeS1.asset");
            Assert.IsNotNull(definition);
            originalKey=definition.ProgressKey;definition.ProgressKey=COgheSlimeControl.CampaignProgressKey;
            temporaryCatalog=AssetDatabase.LoadAssetAtPath<COgheProductCatalog>(CatalogPath)==null;
            if(temporaryCatalog)
            {
                var catalog=ScriptableObject.CreateInstance<COgheProductCatalog>();catalog.Levels=new[]{definition};
                AssetDatabase.CreateAsset(catalog,CatalogPath);
            }
            yield return SceneManager.LoadSceneAsync("COgheSlimeS1");yield return null;
            game=Object.FindFirstObjectByType<VenomCampaign>();
            Assert.IsNotNull(game.ProductUI);game.ProductUI.Play();yield return null;
        }
        [UnityTearDown] public IEnumerator After()
        {
            if(definition!=null)definition.ProgressKey=originalKey;
            COgheProductMode.OverrideForTests=false;
            yield return SceneManager.LoadSceneAsync("COgheSlimeS1");
            COgheProductMode.OverrideForTests=null;VenomCampaignSave.PersistenceEnabled=persistence;COgheIntro.Seen=seen;
            if(temporaryCatalog)AssetDatabase.DeleteAsset(CatalogPath);
            Time.timeScale=1;
        }
        [UnityTest] public IEnumerator HomeUsesOriginalCareAndReturnsToDirectControlWithoutAbilities()
        {
            Assert.IsNotNull(game.Personality);Assert.IsNull(game.Intelligence);
            Assert.AreEqual(1,game.Motion.SpeedScale);Assert.IsFalse(game.ProductUI.AbilitiesEnabled);
            game.Progress.HomeUnlocked=true;game.ProductUI.OpenHome();game.ProductUI.Confirm();yield return null;
            Assert.IsTrue(game.Home);Assert.IsNotNull(game.HomeRoom);Assert.IsNotNull(game.HomeFeedBalls);
            Assert.IsFalse(game.CameraRig.Following);
            Assert.IsFalse(game.ProductUI.GetComponentsInChildren<Button>().Any(b=>b.name=="Ability"));
            game.FeedHome();yield return null;Assert.IsTrue(game.HomeFeeding);
            var p=new Vector2(Screen.width*.5f,Screen.height*.5f);
            float yaw=game.ProductUI.HomeYaw;
            game.BeginPointer(p);game.MovePointer(p+new Vector2(70,0));game.EndPointer(p+new Vector2(70,0));
            Assert.AreEqual(0,game.Slime.Launches);Assert.IsFalse(game.Slime.Pulling);
            Assert.AreNotEqual(yaw,game.ProductUI.HomeYaw,"Home retains its 3D orbit gesture");
            yield return new WaitForSeconds(.4f);Assert.IsFalse(game.Owner.Lost,"Home must not run Slime room bounds checks");
            game.ProductUI.Play();yield return null;
            Assert.IsFalse(game.Home);Assert.AreEqual(COgheProductPage.Game,game.ProductUI.Page);
            Assert.IsNull(game.Intelligence);Assert.AreEqual(1,game.Motion.SpeedScale);
            Assert.AreEqual(0,game.Slime.Launches);Assert.IsFalse(game.Slime.Pulling);
        }
        [UnityTest] public IEnumerator RealLaunchPlaysVoiceAndWinRecordsStableIdOnce()
        {
            var simulation=Physics.simulationMode;
            bool effects=COgheAudio.EffectsOn;
            game.AutoAdvance=false;game.Owner.enabled=false;game.Owner.Rotation.enabled=false;
            Physics.simulationMode=SimulationMode.Script;COgheAudio.EffectsOn=true;
            const float dt=1f/120;
            void Tick(){game.Owner.Step(dt);game.Owner.Rotation.Step(dt);Physics.Simulate(dt);COgheAudio.Instance.Observe();}
            try
            {
                for(int i=0;i<120;i++){Tick();if(i%2==1)yield return null;}
                Assert.IsTrue(game.Slime.Anchored);
                var audio=COgheAudio.Instance;
                int before=audio.Played.TryGetValue("creature_whoosh",out var n)?n:0;
                Vector3 a=game.Root.TransformPoint(new Vector3(0,.10f,0));
                Vector3 b=a+game.Root.TransformDirection(COgheSlimeTrialTests.PullFor(65,.95f));
                game.BeginPointer(game.Owner.View.WorldToScreenPoint(a));
                for(int i=1;i<=8;i++)
                {Tick();Tick();game.MovePointer(game.Owner.View.WorldToScreenPoint(Vector3.Lerp(a,b,i/8f)));yield return null;}
                game.EndPointer(game.Owner.View.WorldToScreenPoint(b));
                for(int i=0;i<1200&&!game.Owner.Completed&&!game.Owner.Lost;i++){Tick();if(i%2==1)yield return null;}
                Assert.AreEqual(1,game.Slime.Launches);
                Assert.Greater(audio.Played["creature_whoosh"],before);
                Assert.IsTrue(game.Owner.Completed,game.Failure);
                Assert.AreEqual(32,game.Matter.EscapedCount);
                Assert.AreEqual(1,game.Progress.Completed.Count(id=>id==definition.Id));
                Assert.IsTrue(COgheHomeRoom.Reached(game,1),"New campaign IDs unlock Home content");
                Assert.IsTrue(game.Owner.Celebration.Active);
                yield return null;
                int drops=COgheShop.Drops;
                game.ProductUI.ShowVictoryForTests(definition.Id,definition.Order);
                Assert.AreEqual(drops,COgheShop.Drops,"Reopening victory cannot award the same level twice");
            }
            finally{Physics.simulationMode=simulation;COgheAudio.EffectsOn=effects;}
        }
        [UnityTest] public IEnumerator PauseCancelsPullAndPendingLaunch()
        {
            yield return new WaitForSeconds(.6f);
            Vector2 p=game.Owner.View.WorldToScreenPoint(game.Motion.Centre(0)+Vector3.up*.15f);
            game.BeginPointer(p);Assert.IsTrue(game.Slime.Pulling);
            game.MovePointer(p+new Vector2(-70,-70));game.EndPointer(p+new Vector2(-70,-70));
            game.ProductUI.ShowPopup(COgheProductPopup.Pause);
            Assert.IsFalse(game.Slime.Pulling);game.ProductUI.Resume();
            yield return new WaitForSeconds(.15f);Assert.AreEqual(0,game.Slime.Launches);
        }
        [UnityTest] public IEnumerator DirectInputInterruptsIdleAnimationAndAudioBinds()
        {
            game.Personality.Force(COgheAct.Wave);
            Vector2 p=game.Owner.View.WorldToScreenPoint(game.Motion.Centre(0)+Vector3.up*.15f);
            game.BeginPointer(p);
            Assert.AreEqual(COgheAct.None,game.Personality.Act);Assert.IsTrue(game.Slime.Pulling);
            game.CancelPointer();yield return null;
            Assert.IsNotNull(COgheAudio.Instance);Assert.AreSame(game,COgheAudio.Instance.Game);
        }
    }
}
#endif
