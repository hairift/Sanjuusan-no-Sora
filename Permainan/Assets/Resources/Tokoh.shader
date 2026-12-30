Shader "Sora/Tokoh" {
 Properties { _Rona("Rona",Color)=(1,1,1,1)
 _MainTex("Warna",2D)="white"{} }
 SubShader {
  Pass {
   CGPROGRAM
   #pragma vertex titik
   #pragma fragment warna
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   float4 _Rona; float _Pendar; float4 _ArahSurya;
   struct Data {float4 posisi:SV_POSITION; float2 uv:TEXCOORD0; float3 n:TEXCOORD1;};
   Data titik(appdata_base v){
    Data o; o.posisi=UnityObjectToClipPos(v.vertex); o.uv=v.texcoord.xy;
    o.n=UnityObjectToWorldNormal(v.normal); return o;
   }
   fixed4 warna(Data i):SV_Target {
    float d=dot(normalize(i.n),_ArahSurya.xyz);
    float3 dasar=tex2D(_MainTex,i.uv).rgb*_Rona.rgb;
    float3 warna=lerp(float3(.63,.66,.76),float3(1.04,1.0,.95),smoothstep(-.22,.24,d));
    float3 aksen=saturate(dasar-.42)*.09;
    return fixed4((dasar*warna+aksen)*max(.6,_Pendar),1);
   }
   ENDCG
  }
  UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
}
