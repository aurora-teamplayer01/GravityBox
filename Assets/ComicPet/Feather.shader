Shader "AlienPet/Contact" {
 Properties{_Tint("Color",Color)=(.15,.04,.02,.65)}
 SubShader{
  Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-20" "RenderType"="Transparent"}
  Pass{
   ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
   float4 _Tint;
   CBUFFER_END
   struct Out{ float4 p:SV_POSITION; float2 q:TEXCOORD0; };
   Out vert(float4 p:POSITION){Out o;o.p=TransformObjectToHClip(p.xyz);o.q=p.xz;return o;}
   float4 frag(Out i):SV_Target{
     float v=saturate(1-dot(i.q,i.q));
     return float4(_Tint.rgb,_Tint.a*v*v);
   }
   ENDHLSL
  }
 }
}
