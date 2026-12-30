Shader "Sora/Tetes" {
 SubShader {
  Tags { "Queue"="Transparent" }
  Pass {
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite Off
   Cull Off
   CGPROGRAM
  #pragma vertex Titik
  #pragma fragment Warnai
  #include "UnityCG.cginc"
  float _Salju;
  struct Data { float4 posisi : SV_POSITION; float2 uv : TEXCOORD0; };
  Data Titik(float4 lokasi : POSITION, float2 uv : TEXCOORD0)
  {
      Data keluaran;
      keluaran.posisi=UnityObjectToClipPos(lokasi);
      keluaran.uv=uv*2-1;
      return keluaran;
  }
  fixed4 Warnai(Data masukan) : SV_Target
  {
      float2 p=masukan.uv;
      float pinggir=1-smoothstep(.22,1,dot(p,p));
      return fixed4(lerp(float3(.65,.84,1),float3(.96,.98,1),_Salju),pinggir*lerp(.54,.89,_Salju));
  }
  ENDCG
  }
 }
}
