Shader "Sora/Tinjauan" {
Properties { _MainTex("Tekstur",2D)="white"{} }
SubShader {
    Pass {
        ZWrite Off ZTest Always Cull Off Blend SrcAlpha OneMinusSrcAlpha
        CGPROGRAM
        #pragma vertex titik
        #pragma fragment warna
        #include "UnityCG.cginc"
        struct Data { float4 posisi:SV_POSITION; float2 uv:TEXCOORD0; fixed4 rona:COLOR; };
        sampler2D _MainTex;
        float _Huruf;
        Data titik(appdata_full v) {
            Data o;
            o.posisi=UnityObjectToClipPos(v.vertex);
            o.uv=v.texcoord.xy;
            o.rona=v.color;
            return o;
        }
        fixed4 warna(Data i):SV_Target {
            fixed4 p=tex2D(_MainTex,i.uv);
            return i.rona*fixed4(lerp(p.rgb,1,_Huruf),p.a);
        }
        ENDCG
    }
}
}
