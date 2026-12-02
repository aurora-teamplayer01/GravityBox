using System.IO;
using System.Linq;
using GravityBox.Editor;
using GravityBox.Venom;
using NUnit.Framework;
using UnityEditor;

namespace GravityBox.Tests
{
    /// <summary>Slime campaign (S1–S20) build contract, EditMode: the 20 definitions, the catalog Codex's runtime loads
    /// (Resources/COgheUI/SlimeCatalog.asset, Docs/Verification/COgheSlimeProduct) and the campaign order a build applies.</summary>
    public sealed class COgheSlimeCampaignCatalogTests
    {
        static VenomCampaignDefinition Def(string key)=>AssetDatabase.LoadAssetAtPath<VenomCampaignDefinition>($"{VenomCampaignBuilder.SlimeFolder}/Definitions/Slime{key}.asset");

        [Test] public void TwentyRoomsWithUniqueIdsAndScenes()
        {
            var keys=VenomCampaignBuilder.SlimeCampaignKeys();
            Assert.AreEqual(20,keys.Length);CollectionAssert.AreEqual(Enumerable.Range(1,20).Select(i=>"S"+i).ToArray(),keys,"S1 … S20 in play order");
            var defs=keys.Select(Def).ToArray();
            for(int i=0;i<keys.Length;i++)Assert.IsNotNull(defs[i],$"definition of {keys[i]}");
            Assert.AreEqual(20,defs.Select(d=>d.Id).Distinct().Count(),"20 unique ids");
            foreach(var p in VenomCampaignBuilder.SlimeCampaignScenePaths())
            {
                Assert.IsTrue(File.Exists(p),"scene exists: "+p);
                Assert.IsTrue(EditorBuildSettings.scenes.Any(s=>s.path==p&&s.enabled),"in EditorBuildSettings: "+p);
            }
        }
        /// <summary>The catalog is written by the build (<c>BuildSlimeCampaign</c>), not kept in the repository: Codex's product
        /// tests make a temporary one when it is missing. This test writes it the same way and removes it again if it made it.</summary>
        [Test] public void CatalogFollowsTheSceneSequence()
        {
            bool made=AssetDatabase.LoadAssetAtPath<COgheProductCatalog>(VenomCampaignBuilder.SlimeCatalogPath)==null;
            try
            {
                var catalog=VenomCampaignBuilder.WriteSlimeCatalog();
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<COgheProductCatalog>(VenomCampaignBuilder.SlimeCatalogPath),"Resources/COgheUI/SlimeCatalog.asset written");
                var keys=VenomCampaignBuilder.SlimeCampaignKeys();
                CollectionAssert.AreEqual(keys.Select(Def).ToArray(),catalog.Levels,"catalog = the 20 definitions in play order");
                var names=VenomCampaignBuilder.SlimeCampaignScenePaths().Select(Path.GetFileNameWithoutExtension).ToArray();
                CollectionAssert.AreEqual(names,catalog.Levels.Select(d=>"COgheSlime"+d.Id.Substring("coghe.slime.".Length).ToUpperInvariant()).ToArray(),"catalog order = scene sequence order");
            }
            finally{if(made)AssetDatabase.DeleteAsset(VenomCampaignBuilder.SlimeCatalogPath);}
        }
        [Test] public void CampaignOrderAppliesAndUndoes()
        {
            var keys=VenomCampaignBuilder.SlimeCampaignKeys();var defs=keys.Select(Def).ToArray();
            var before=defs.Select(d=>(d.Order,d.Title,d.ProgressKey,d.Boss,d.SceneSequence)).ToArray();
            var names=VenomCampaignBuilder.SlimeCampaignScenePaths().Select(Path.GetFileNameWithoutExtension).ToArray();
            var undo=VenomCampaignBuilder.ApplySlimeCampaignOrder();
            try
            {
                for(int i=0;i<20;i++)
                {
                    var d=defs[i];Assert.AreEqual(i+1,d.Order,keys[i]);Assert.AreEqual(COgheSlimeControl.CampaignProgressKey,d.ProgressKey,keys[i]);
                    Assert.AreEqual(keys[i]=="S10"||keys[i]=="S20",d.Boss,$"{keys[i]} boss flag");CollectionAssert.AreEqual(names,d.SceneSequence,keys[i]);
                    StringAssert.StartsWith(keys[i]+" · ",d.Title);
                }
            }
            finally{undo();}
            for(int i=0;i<20;i++)
            {
                var d=defs[i];Assert.AreEqual(before[i].Order,d.Order);Assert.AreEqual(before[i].Title,d.Title);Assert.AreEqual(before[i].ProgressKey,d.ProgressKey,"the trial key comes back");
                Assert.AreEqual(before[i].Boss,d.Boss);CollectionAssert.AreEqual(before[i].SceneSequence,d.SceneSequence);
            }
            Assert.AreEqual(COgheSlimeControl.ProgressKey,defs[0].ProgressKey,"S1 keeps the Slime Trial key in the repository");
        }
    }
}
