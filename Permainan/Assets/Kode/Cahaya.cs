using UnityEngine;

public partial class Perjalanan
{
    Light surya;
    Material langit;
    bool bayangan;

    void SiapkanCahaya()
    {
        langit=new Material(Resources.Load<Shader>("Langit"));
        RenderSettings.skybox=langit;
        mata.clearFlags=CameraClearFlags.Skybox;
        surya=new GameObject("Surya").AddComponent<Light>();
        surya.type=LightType.Directional;
        surya.shadowBias=.035f;
        surya.shadowNormalBias=.28f;
        surya.shadowStrength=.78f;
        RenderSettings.sun=surya;
        QualitySettings.shadowDistance=26;
        QualitySettings.shadowResolution=ShadowResolution.Medium;
        QualitySettings.shadowCascades=0;
        AturBayangan(PlayerPrefs.GetInt("Bayangan",1)==1);
    }

    void AturBayangan(bool hidup)
    {
        bayangan=hidup;
        if(!surya) return;
        QualitySettings.shadows=hidup?ShadowQuality.HardOnly:ShadowQuality.Disable;
        surya.shadows=hidup?LightShadows.Hard:LightShadows.None;
    }

    void CahayaHarian()
    {
        float busur=(jam-6)*Mathf.PI/12;
        float tinggi=Mathf.Sin(busur);
        float siang=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.24f,.3f,tinggi));
        float senja=Mathf.Clamp01(1-Mathf.Abs(tinggi)*3);
        float mendung=musim==1?1:musim==5?.65f:0;
        var arah=new Vector3(Mathf.Cos(busur),Mathf.Max(.14f,tinggi),-.46f).normalized;
        surya.transform.rotation=Quaternion.LookRotation(-arah);
        var warna=Color.Lerp(new Color(1,.87f,.66f),new Color(1,.51f,.26f),senja);
        surya.color=warna;
        surya.intensity=Mathf.Lerp(.08f,.83f,siang)*(1-.69f*mendung);

        var cakrawala=Color.Lerp(new Color(.08f,.105f,.185f),new Color(.81f,.875f,.91f),siang);
        cakrawala=Color.Lerp(cakrawala,new Color(.99f,.62f,.39f),senja*.76f);
        var atas=Color.Lerp(new Color(.019f,.028f,.093f),new Color(.14f,.44f,.79f),siang);
        cakrawala=Color.Lerp(cakrawala,new Color(.47f,.55f,.62f)*(.38f+.62f*siang),mendung);
        atas=Color.Lerp(atas,cakrawala*.62f,mendung);
        RenderSettings.fogColor=mata.backgroundColor=cakrawala;
        RenderSettings.fogDensity=musim==1?.039f:musim==5?.044f:.019f;
        Shader.SetGlobalColor("_Cakrawala",cakrawala);
        Shader.SetGlobalColor("_PuncakLangit",atas);
        Shader.SetGlobalFloat("_MalamCerah",(1-siang)*(1-mendung));
        Shader.SetGlobalFloat("_Mendung",mendung);
        Shader.SetGlobalVector("_ArahSurya",arah);
        Shader.SetGlobalColor("_CahayaSurya",warna*surya.intensity);
        Shader.SetGlobalFloat("_Pendar",.45f+.55f*siang);
        Shader.SetGlobalFloat("_Pesta",diKuil && bab==Bab.Festival ? 1 : 0);
        var p=Posisi;
        var k=kuda.transform.position;
        Shader.SetGlobalVector("_Tapak",new Vector4(p.x,p.y,p.z,2.6f));
        Shader.SetGlobalVector("_TapakKuda",new Vector4(k.x,k.y,k.z,1.12f));
        wilayah.Bahan.SetFloat("_Kabut",RenderSettings.fogDensity);
        wilayah.Bahan.SetFloat("_Terang",.45f+.55f*siang);
    }
}
