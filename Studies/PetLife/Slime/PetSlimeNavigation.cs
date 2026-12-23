using UnityEngine;

namespace GravityBox.Venom
{
    // Only in the staged Pet Life player. Slime aims a launch, never a walk.
    // Contact windows, adhesion and the moving mechanisms still run every tick.
    public sealed partial class VenomCampaignMotion
    {
        bool walkingRequested;
        bool DeferWalkGraph => !walkingRequested && game.Slime != null && !game.Home;

        // A future walking command must see the current platforms even if no
        // graph was built on reset. From then on keep normal revision checks.
        void EnsureWalkGraph()
        {
            if (!DeferWalkGraph) return;
            walkingRequested = true;
            BuildGraph(true);
        }
    }
}
