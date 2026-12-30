Shader "Sora/Langit" {
 SubShader {
  Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
  Cull Off ZWrite Off
  Pass {
   CGPROGRAM
   #pragma vertex titik
   #pragma fragment warna
   #include "UnityCG.cginc"
   float4 _Cakrawala, _PuncakLangit, _ArahSurya, _CahayaSurya;
   float _MalamCerah, _Mendung;
   struct Data { float4 pos:SV_POSITION; float3 arah:TEXCOORD0; };
   Data titik(float4 vertex:POSITION) {
     Data o;
     o.pos=UnityObjectToClipPos(vertex);
     o.arah=vertex.xyz;
     return o;
   }
   float acak(float2 sel) {
     float3 p=frac(sel.xyx*float3(.1031,.103,.0973));
     p+=dot(p,p.yzx+33.33);
     return frac((p.x+p.y)*p.z);
   }
   float derau(float2 titik) {
     float2 sel=floor(titik);
     float2 t=frac(titik);
     t=t*t*(3-2*t);
     return lerp(lerp(acak(sel),acak(sel+float2(1,0)),t.x),
                 lerp(acak(sel+float2(0,1)),acak(sel+1),t.x),t.y);
   }
   fixed4 warna(Data i):SV_Target {
     float3 arah=normalize(i.arah);
     float tinggi=saturate(arah.y);
     float3 dasar=lerp(_Cakrawala.rgb,_PuncakLangit.rgb,pow(tinggi,.52));
     float matahari=saturate(dot(arah,_ArahSurya.xyz));
     float2 bidang=arah.xz*2.7/(.12+tinggi)+float2(_Time.y*.013,0);
     float selimut=derau(bidang)*.57+derau(bidang*2.25)*.28+derau(bidang*5.5)*.15;
     float awan=smoothstep(.5,.74,selimut)*smoothstep(.015,.22,tinggi);
     // Bintang tetap pada kubah langit, terpisah dari awan yang bergerak.
     if(_MalamCerah>.005 && tinggi>.015) {
       float2 kisi=arah.xz/(1+tinggi)*260;
       float biji=acak(floor(kisi));
       float2 jarak=frac(kisi)-.5;
       float bintang=step(.984,biji)*(1-smoothstep(.002,.041,dot(jarak,jarak)));
       float bulan=saturate(dot(arah,normalize(float3(-.62,.48,.71))));
       float cahaya=bintang*(.56+.16*sin(_Time.y*1.6+biji*6300));
       cahaya+=.28*pow(bulan,85)+.92*smoothstep(.99915,.9994,bulan);
       dasar+=float3(.73,.85,1)*_MalamCerah*cahaya*smoothstep(.015,.19,tinggi);
     }
     float tepi=smoothstep(.46,.58,selimut)*(1-smoothstep(.57,.73,selimut));
     float3 ronaAwan=_Cakrawala.rgb*(1.16-.29*_Mendung);
     ronaAwan+=_CahayaSurya.rgb*tepi*pow(matahari,6)*.43;
     dasar=lerp(dasar,ronaAwan,awan*.88);
     dasar+=_CahayaSurya.rgb*(pow(matahari,28)*.24+smoothstep(.99925,.99965,matahari))*(1-awan*.85);
     return fixed4(dasar,1);
   }
   ENDCG
  }
 }
}
