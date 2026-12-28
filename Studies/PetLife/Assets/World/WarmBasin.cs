using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Telescoping porcelain bath. Both reusable batches share the room's
    // shader, light and camera. The opening always faces the inspection lens.
    internal sealed class WarmBasin : System.IDisposable
    {
        // A circular cross section keeps the same clearance at every bearing.
        internal const float BowlScale=1.09f;
        internal const float InsideRadius=137*BowlScale;
        readonly Transform shell,water;
        readonly Mesh tank,surface;
        public WarmBasin(Transform deck){
            var ring=new HabitatMesh();
            ring.Basin();
            tank=ring.Upload("Ceramic bath");
            ring.Clear();
            ring.Disk(Vector3.zero,140,4,0x4ad8e6,1,HabitatMesh.Solid,56);
            ring.Oval(new Vector3(-45,2,-22),79,1.6f,74,0x60e6ea,HabitatMesh.Solid,28);
            ring.Oval(new Vector3(72,2,-38),47,1.8f,44,0x52d8ed,HabitatMesh.Solid,24);
            surface=ring.Upload("Warm water");
            var mat=deck.GetComponent<MeshRenderer>().sharedMaterial;
            shell=Layer(tank);
            water=Layer(surface);
            Transform Layer(Mesh mesh){
                var go=new GameObject(mesh.name,typeof(MeshFilter),typeof(MeshRenderer)){layer=deck.gameObject.layer};
                go.transform.SetParent(deck,false);
                go.transform.localScale=new Vector3(BowlScale,1,BowlScale);
                go.GetComponent<MeshFilter>().sharedMesh=mesh;
                var paint=go.GetComponent<MeshRenderer>();
                paint.shadowCastingMode=ShadowCastingMode.Off;
                paint.receiveShadows=false;
                paint.sharedMaterial=mat;
                return go.transform;
            }
        }
        public void Draw(bool shown,float raised,float fill){
            if(shell.gameObject.activeSelf!=shown)shell.gameObject.SetActive(shown);
            if(!shown)fill=0;
            bool showWater=fill>.01f;
            if(water.gameObject.activeSelf!=showWater)water.gameObject.SetActive(showWater);
            if(!shown)return;
            shell.localPosition=new Vector3(0,-53*(1-raised),0);
            water.localPosition=Vector3.up*(4+57*fill);
        }
        public void Dispose(){
            Object.Destroy(tank);Object.Destroy(surface);
        }
    }

    internal sealed partial class HabitatMesh
    {
        public void Basin(){
            const int sides=64;
            const int dark=0x21405a,cream=0xf0f7ec,steel=0x93adba;
            // A continuous turned shell, with a lowered inspection lip and
            // different inner/outer normals. No solid cap across the animal.
            Band(137,-7,154,8,dark,.2f,-.6f);
            Band(154,8,156,16,steel,.92f,-.3f);
            Band(156,16,157,26,dark,1,0);
            Band(157,26,159,65,cream,1,0);
            Band(159,65,156,71,cream,.8f,.63f);
            Band(156,71,151,74,cream,.4f,.96f);
            Band(151,74,144,74,cream,0,1);
            Band(144,74,140,69,steel,-.69f,.73f);
            Band(140,69,139,62,dark,-1,0);
            Band(139,62,137,0,0x89c7d6,-1,.12f);
            Band(157.2f,19,157.6f,22,0x4bedcd,1,0,Lamp);
            for(int s=-1;s<2;s+=2){
                Tube(4,4,steel,10,new(123*s,50,-72),new(123*s,80,-72),new(133*s,92,-52),
                    new(143*s,92,-13),new(143*s,83,4),new(143*s,64,4));
                for(int n=0;n<3;n++)Housing(new Vector3(s*(84+n*12),27,-134+n*9),6,4,9,dark,1);
            }
            Housing(new Vector3(0,26,-155),75,16,10,dark,7);
            for(int k=0;k<5;k++)Housing(new Vector3(-22+11*k,26,-161),7,4,3,k<3?0x59f4e6:0xffb96b,1,Lamp);
            void Band(float r,float h,float R,float H,int paint,float radial,float up,int kind=Solid){
                int first=positions.Count;
                for(int i=0;i<sides;i++){
                    float theta=i*2*PI/sides;
                    var dir=new Vector3(Sin(theta),0,Cos(theta));
                    float lip=1-.28f*Pow(Max(0,-dir.z),3);
                    var normal=(dir*radial+Vector3.up*up).normalized;
                    Add(dir*r+Vector3.up*(h*lip),normal,paint,kind,0);
                    Add(dir*R+Vector3.up*(H*lip),normal,paint,kind,0);
                }
                for(int i=0;i<sides;i++){
                    int a=first+2*i,b=first+2*((i+1)%sides);
                    Quad(a,b,b+1,a+1);
                }
            }
        }
    }
}
