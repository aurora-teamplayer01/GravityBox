using UnityEngine;

namespace AlienPet.Abyss
{
    internal sealed partial class HybridSkin
    {
        static readonly int LidId=Shader.PropertyToID("_ApexLid");
        static readonly int IrisId=Shader.PropertyToID("_ApexIris");
        static readonly int CutId=Shader.PropertyToID("_ApexCut");

        // PetBody uses growth grades 7, 8, 9 for the final three molts.
        // Rebind on a form change, including when browsing backwards in the
        // album. A preview must never leave its expression on the live pet.
        partial void SetMatureEyes(Lineage lineage){
            Vector4 lid=default,iris=default,cut=default;
            if(lineage!=null && lineage.PlayCoat && lineage.Stage>=7){
                float age=Mathf.SmoothStep(0,1,(lineage.Stage-6)/3f);
                // Lid: emergence, half width, outward cant, upper arch.
                // Iris: linear colour of the inner ring, half pupil width.
                // Cut: blunt corners, lower depth, pupil taper, diamond mix.
                switch(lineage.Species){
                    case 0: // Titan: heavy amber brow.
                        lid=new(age,.269f,.285f,.245f);
                        iris=new(1f,.255f,.013f,.50f);
                        cut=new(.87f,.88f,1.32f,0f);
                        break;
                    case 1: // Leviathan: a long, cold, vertical slit.
                        lid=new(age,.295f,.385f,.68f);
                        iris=new(.012f,.89f,.78f,.165f);
                        cut=new(.12f,.73f,1.45f,0f);
                        break;
                    case 4: // Mantis: upswept, like its forelimbs.
                        lid=new(age,.255f,.68f,.33f);
                        iris=new(.66f,1f,.023f,.345f);
                        cut=new(0f,.81f,1.21f,1f);
                        break;
                    case 10: // Hydra: ember eyes shared by all three heads.
                        lid=new(age,.26f,.50f,.46f);
                        iris=new(1f,.052f,.012f,.26f);
                        cut=new(.25f,.95f,1.65f,0f);
                        break;
                }
            }
            ink.SetVector(LidId,lid);
            ink.SetVector(IrisId,iris);
            ink.SetVector(CutId,cut);
        }
    }
}
