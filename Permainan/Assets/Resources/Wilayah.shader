Shader "Sora/WarnaDunia" {
 Properties { _Basah ("Kebasahan", Range(0,1)) = 0 }
 SubShader {
  Tags { "RenderType"="Opaque" }
  Pass {
   Tags { "LightMode"="ForwardBase" }
   Cull Off
   CGPROGRAM
   #pragma target 3.0
   #pragma vertex titik
   #pragma fragment warna
   #pragma multi_compile_instancing
   #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
   #include "UnityCG.cginc"
   #include "AutoLight.cginc"
   struct Masuk { float4 vertex:POSITION; float3 n:NORMAL; fixed4 c:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
   struct Keluar { float4 pos:SV_POSITION; fixed4 c:COLOR; float3 n:TEXCOORD0; float3 dunia:TEXCOORD1; SHADOW_COORDS(2) };
   float _Basah, _Terang, _Kabut, _Pesta;
   float4 _Cakrawala, _ArahSurya, _CahayaSurya, _Tapak, _TapakKuda;
   Keluar titik(Masuk v) {
    UNITY_SETUP_INSTANCE_ID(v);
    Keluar o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.dunia=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.n=UnityObjectToWorldNormal(v.n);
    o.c=v.c;
    TRANSFER_SHADOW(o);
    return o;
   }
   float kontak(float3 dunia,float4 pusat) {
    float3 delta=(dunia-pusat.xyz)*float3(1,2.5,1);
    return saturate(1-dot(delta,delta)*pusat.w);
   }
   float _TinggiPeta;
   fixed4 denah(Keluar i) {
                float beda=i.dunia.y-_TinggiPeta;
                float3 n=normalize(i.n);
                float terang=saturate(dot(n,float3(-.55,.65,.5)));
                float3 warna=lerp(float3(.15,.29,.32),float3(.8,.66,.43),smoothstep(-3,1,beda));
                if (i.c.g>i.c.r*1.09) warna=float3(.29,.47,.36);
                if (abs(i.c.a-48./255.)<.003) warna=float3(.16,.43,.51);
                if (beda>2.8) warna=lerp(warna,float3(.40,.27,.17),.54);
                float tingkat=saturate(dot(i.c.rgb,float3(.28,.57,.15)));
                float tepi=abs(frac(beda*.5+.5)-.5);
                float garis=smoothstep(0,.045,tepi);
                float kontur=lerp(.74,1,lerp(garis,1,step(.975,n.y)));
                return float4(warna*(.48+.38*tingkat+.44*terang)*kontur,1);
            }
   fixed4 warna(Keluar i):SV_Target {
    if(unity_OrthoParams.w>.5) return denah(i);
    float3 n=normalize(i.n);
    float3 arah=_ArahSurya.xyz;
    float3 mata=normalize(_WorldSpaceCameraPos-i.dunia);
    bool air=i.c.a<.29;
    if(air) {
      float2 uv=i.dunia.xz;
      float t=_Time.y;
      float2 riak=float2(sin(dot(uv,float2(2.8,4.6))+t*1.37)+.42*sin(uv.x*12-t*2),
                        cos(dot(uv,float2(4.2,-3.6))+t*1.91)+.34*cos(uv.y*16+t*3));
      n=normalize(float3(.045*riak.x,1,.045*riak.y));
    }
    float3 sekitar=lerp(float3(.32,.26,.27),float3(.64,.72,.85),n.y*.5+.5)*_Terang;
    float bayang=SHADOW_ATTENUATION(i);
    float3 langsung=_CahayaSurya.rgb*bayang*saturate(dot(n,arah));
    float kilau=pow(saturate(dot(n,normalize(arah+mata))),38);
    float3 dasar=i.c.rgb*(sekitar+langsung)*(1-_Basah*.16)+kilau*(.035+.32*_Basah)*langsung;
    if(air) {
      float3 pantul=reflect(-mata,n);
      float tepi=pow(1-saturate(dot(n,mata)),3);
      float3 langit=lerp(_Cakrawala.rgb,float3(.28,.51,.72)*_Terang,saturate(pantul.y));
      float sorot=pow(saturate(dot(pantul,arah)),120)*bayang;
      dasar=lerp(dasar*float3(.57,.87,.95),langit,.16+.6*tepi)+sorot*_CahayaSurya.rgb;
    }
    // Terusan sinar hanya pada daun yang menghadap menjauhi matahari.
    float daun=saturate((i.c.g-max(i.c.r,i.c.b))*5);
    float tembus=saturate(-dot(n,arah))*saturate(dot(mata,-arah));
    dasar+=i.c.rgb*_CahayaSurya.rgb*float3(.78,1,.42)*tembus*daun*bayang*.58;
    if(_Pesta>.5) {
      float3 sumber=float3(abs(i.dunia.x)-1.42,i.dunia.y-.64,i.dunia.z+2);
      sumber.z-=3*clamp(round(sumber.z/3),0,4);
      float pijar=1/(1+dot(sumber,sumber)*1.9);
      dasar+=float3(1,.47,.14)*pijar*(.35+i.c.rgb*1.25);
    }
    float dekat=max(kontak(i.dunia,_Tapak),kontak(i.dunia,_TapakKuda));
    dasar*=1-.43*dekat*dekat;
    float d=distance(_WorldSpaceCameraPos,i.dunia)*_Kabut;
    return fixed4(lerp(dasar,_Cakrawala.rgb,1-exp(-d*d)),1);
   }
   ENDCG
  }
  UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
}
