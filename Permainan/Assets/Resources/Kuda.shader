Shader "Sora/Kuda" {
 Properties { _MainTex("Warna",2D)="white"{} }
 SubShader {
  Pass {
   CGPROGRAM
   #pragma vertex titik
   #pragma fragment warna
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   struct Data {float4 posisi:SV_POSITION; float2 uv:TEXCOORD0; float3 n:TEXCOORD1; float4 c:COLOR;};
   Data titik(appdata_full v){
    Data o; o.c=v.color; o.posisi=UnityObjectToClipPos(v.vertex); o.uv=v.texcoord.xy;
    o.n=UnityObjectToWorldNormal(v.normal); return o;
   }
   fixed4 warna(Data i):SV_Target {
    float d=dot(normalize(i.n),normalize(float3(.55,1,-.5)));
    return fixed4(i.c.rgb*(.67+.34*smoothstep(-.08,.05,d)+.1*saturate(d)),1);
   }
   ENDCG
  }
 }
}
