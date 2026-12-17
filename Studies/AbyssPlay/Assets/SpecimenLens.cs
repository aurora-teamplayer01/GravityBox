using System;
using UnityEngine;
using Object=UnityEngine.Object;

namespace AlienPet.Abyss
{
    // Orthographic inspection camera for the same field that plays the level.
    internal sealed class SpecimenLens : IDisposable
    {
        public const int PlateLayer=27;
        public readonly Camera lens;
        public readonly RenderTexture surface;
        readonly Mesh plane;
        readonly Material mat;

        public SpecimenLens(Transform parent,Shader shader,int pixels){
            lens=new GameObject("Field guide",typeof(Camera)).GetComponent<Camera>();
            lens.transform.SetParent(parent,false);
            lens.enabled=false;
            lens.orthographic=true;
            lens.nearClipPlane=.01f;
            lens.farClipPlane=.8f;
            lens.cullingMask=(1<<GameSkin.LiquidLayer)|(1<<PlateLayer);
            lens.allowHDR=false;
            lens.clearFlags=CameraClearFlags.SolidColor;
            lens.backgroundColor=Color.black;
            lens.depth=-11;
            lens.orthographicSize=.108f;
            surface=new RenderTexture(pixels,pixels,24,RenderTextureFormat.ARGB32){
                antiAliasing=pixels>128 && (!AbyssBudget.Economy || AbyssBudget.InspectTopology)?2:1,
                name="Specimen • portrait"
            };
            lens.targetTexture=surface;
            lens.aspect=1;
            var plate=new GameObject("Specimen pool",typeof(MeshFilter),typeof(MeshRenderer));
            plate.layer=PlateLayer;
            plate.transform.SetParent(lens.transform,false);
            plate.transform.localPosition=Vector3.forward*.65f;
            plate.transform.localScale=Vector3.one*(lens.orthographicSize*2.01f);
            plane=new Mesh{name="Pool"};
            plane.vertices=new[]{new Vector3(-.5f,-.5f),new Vector3(-.5f,.5f),new Vector3(.5f,.5f),new Vector3(.5f,-.5f)};
            plane.triangles=new[]{0,1,2,0,2,3};
            plate.GetComponent<MeshFilter>().sharedMesh=plane;
            mat=new Material(shader);
            plate.GetComponent<MeshRenderer>().sharedMaterial=mat;
        }

        public void Aim(HybridSkin pet,float yaw){
            var root=pet.Root;
            var q=root.rotation*Quaternion.Euler(7,yaw,0);
            var at=root.position+root.up*(lens.orthographicSize*.70f);
            lens.transform.SetPositionAndRotation(at-q*Vector3.forward*.37f,q);
        }

        public void Dispose(){
            if(lens){lens.enabled=false;lens.targetTexture=null;}
            surface.Release();
            Object.Destroy(surface);
            Object.Destroy(plane);Object.Destroy(mat);
            if(lens)Object.Destroy(lens.gameObject);
        }
    }
}
