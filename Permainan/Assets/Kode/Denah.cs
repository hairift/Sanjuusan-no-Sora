using UnityEngine;

public partial class Perjalanan
{
    const int lebarUbin=64, lebarPeta=96;
    const float ukuranUbin=.75f;
    struct Ubin
    {
        public int x,z, putaran;
        public float tinggi;
        public byte jenis;
    }
    readonly Ubin[] ubin=new Ubin[lebarUbin*lebarUbin];
    readonly Color32[] piksel=new Color32[lebarPeta*lebarPeta];
    Texture2D denah;
    int giliranUbin, putaranPeta;
    float nantiPeta;

    static int IndeksUbin(int x,int z) => (x&63)+(z&63)*lebarUbin;

    void MulaiDenah()
    {
        if(!denah) denah=new Texture2D(lebarPeta,lebarPeta,TextureFormat.RGBA32,false)
            {name="Denah perjalanan",wrapMode=TextureWrapMode.Clamp};
        giliranUbin=0;
        putaranPeta++;
        nantiPeta=0;
        PindaiDenah();
    }

    void PindaiDenah()
    {
        var pusat=Posisi;
        int x0=Mathf.RoundToInt(pusat.x/ukuranUbin);
        int z0=Mathf.RoundToInt(pusat.z/ukuranUbin);
        // Permutasi ganjil menyebarkan pembacaan ke seluruh denah pada setiap giliran.
        double batas=Time.realtimeSinceStartupAsDouble+.0013;
        int jumlah=giliranUbin==0?512:112;
        for(int j=0;j<jumlah;j++)
        {
            int k=(giliranUbin++*1571)&4095;
            int x=x0+(k&63)-32, z=z0+(k>>6)-32;
            if((x-x0)*(x-x0)+(z-z0)*(z-z0)>900) continue;
            int indeks=IndeksUbin(x,z);
            var lama=ubin[indeks];
            // Perbarui data lama secara berkala untuk bangunan yang baru selesai dimuat.
            if(lama.putaran==putaranPeta && lama.x==x && lama.z==z && lama.jenis!=1 &&
               ((k+(giliranUbin>>12))&3)!=0) continue;
            var atas=new Vector3(x*ukuranUbin,pusat.y+7,z*ukuranUbin);
            var petak=new Ubin{x=x,z=z,putaran=putaranPeta,jenis=1};
            if(Physics.Raycast(atas,Vector3.down,out var kena,17,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
            {
                petak.tinggi=kena.point.y;
                petak.jenis=wilayah.JenisPijakan(kena);
                if(petak.jenis==255 && kena.normal.y<.74f) petak.jenis=2;
            }
            ubin[indeks]=petak;
            if((j&7)==7 && Time.realtimeSinceStartupAsDouble>batas) break;
        }
        if(Time.unscaledTime<nantiPeta) return;
        nantiPeta=Time.unscaledTime+.085f;
        float sudut=putar*Mathf.Deg2Rad;
        float c=Mathf.Cos(sudut)*37.5f/(lebarPeta*ukuranUbin);
        float s=Mathf.Sin(sudut)*37.5f/(lebarPeta*ukuranUbin);
        float asalX=pusat.x/ukuranUbin,asalZ=pusat.z/ukuranUbin;
        for(int i=0;i<piksel.Length;i++)
        {
            float u=i%lebarPeta-47.5f, v=i/lebarPeta-47.5f;
            if(u*u+v*v>2240) { piksel[i]=default; continue; }
            int x=Mathf.RoundToInt(asalX+u*c+v*s), z=Mathf.RoundToInt(asalZ-u*s+v*c);
            var petak=ubin[IndeksUbin(x,z)];
            bool kosong=petak.putaran!=putaranPeta || petak.x!=x || petak.z!=z;
            float beda=petak.tinggi-pusat.y;
            piksel[i]=kosong?new Color32(37,46,49,244):petak.jenis switch
            {
                1=>new Color32(24,42,51,244),
                48=>new Color32(47,104,121,248),
                2=>new Color32(77,62,51,247),
                _ when beda>2.2f=>new Color32(82,72,58,244),
                _ when beda>.55f=>new Color32(127,110,78,244),
                _ when beda< -1.5f=>new Color32(43,70,69,244),
                176=>new Color32(85,111,70,244),
                112=>new Color32(159,112,66,244),
                _=>new Color32(183,155,103,244)
            };
        }
        denah.SetPixels32(piksel);
        denah.Apply(false);
    }
}
