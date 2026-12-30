using UnityEngine;

public partial class Perjalanan
{
    ParticleSystem hujan;
    Material tetes;
    float jam=8;
    int musim;
    float cekAtap;
    bool beratap;
    ParticleSystemRenderer penyajiCuaca;
    readonly string[] musimNama={"Semi","Hujan","Panas","Kemarau","Gugur","Dingin"};
    void AturCuaca()
    {
        RenderSettings.fog=true;
        RenderSettings.fogMode=FogMode.ExponentialSquared;
        hujan=new GameObject("Presipitasi").AddComponent<ParticleSystem>();
        hujan.Stop();
        var utama=hujan.main;
        utama.startSpeed=0;
        utama.startLifetime=1.5f;
        utama.simulationSpace=ParticleSystemSimulationSpace.World;
        utama.maxParticles=750;
        var bentuk=hujan.shape;
        bentuk.shapeType=ParticleSystemShapeType.Box;
        bentuk.scale=new Vector3(16,.1f,16);
        penyajiCuaca=hujan.GetComponent<ParticleSystemRenderer>();
        tetes=new Material(Resources.Load<Shader>("Tetes"));
        penyajiCuaca.sharedMaterial=tetes;
        penyajiCuaca.velocityScale=.016f;
        penyajiCuaca.lengthScale=1;
        UbahMusim(0);
    }
    void UbahMusim(int nilai)
    {
        if(bab==Bab.Kebun && musimBibit!=nilai) musimBibit=-1;
        if(musim!=nilai) { suasana.Stop(); jedaSuasana=Random.Range(6,13); }
        musim=nilai;
        hujan.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        cekAtap=0;
        beratap=false;
        bool salju=musim==5;
        tetes.SetFloat("_Salju",salju?1:0);
        penyajiCuaca.renderMode=salju?ParticleSystemRenderMode.Billboard:ParticleSystemRenderMode.Stretch;
        var angin=hujan.velocityOverLifetime;
        angin.enabled=true;
        angin.space=ParticleSystemSimulationSpace.World;
        angin.x=new ParticleSystem.MinMaxCurve(salju?-.65f:-1.1f,salju?.75f:-.75f);
        angin.y=new ParticleSystem.MinMaxCurve(salju?-1.4f:-7f,salju?-.7f:-5.4f);
        angin.z=new ParticleSystem.MinMaxCurve(-.15f,.35f);
        var utama=hujan.main;
        utama.startLifetime=salju?3.6f:1.05f;
        utama.startSize=musim==5?.045f:.016f;
        utama.gravityModifier=salju?.065f:1.15f;
        var pancar=hujan.emission;
        pancar.rateOverTime=musim==5?130:420;
        if(musim==1||salju) hujan.Play();
        wilayah.Bahan.SetFloat("_Basah",musim==1?1:0);
    }
    void PeriksaAtap()
    {
        if(Time.time<cekAtap || (musim!=1 && musim!=5)) return;
        cekAtap=Time.time+.18f;
        // Ambil tiga sampel agar melewati satu ranting tidak langsung menghentikan hujan.
        int tertutup=0;
        for(int i=-1;i<=1;i++)
        {
            Vector3 asal=Posisi+Vector3.up*12+Vector3.right*(i*.78f);
            if(Physics.Raycast(asal,Vector3.down,out var atap,berkuda?9.3f:10.1f)
               && atap.normal.y>.38f) tertutup++;
        }
        bool teduh=tertutup>=2;
        if(teduh==beratap) return;
        beratap=teduh;
        if(beratap) hujan.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        else hujan.Play();
    }

    void WaktuDanCuaca()
    {
        jam+=Time.deltaTime*.04f;
        if(jam>=24)
        {
            hari++;
            jam-=24;
            UbahMusim((musim+1)%musimNama.Length);
        }
        if(Input.GetKeyDown(KeyCode.C)) UbahMusim((musim+1)%6);
        hujan.transform.position=Posisi+Vector3.up*(musim==5?5:8);
        PeriksaAtap();
        CahayaHarian();
    }
}
