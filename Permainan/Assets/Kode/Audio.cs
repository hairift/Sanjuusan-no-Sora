using System.Collections.Generic;
using UnityEngine;

public partial class Perjalanan
{
    readonly Dictionary<string,AudioClip> koleksi=new();
    readonly string[] ayunan={"swing","swing2","swing3"};
    readonly string[] permukaan={"wood","grass","gravel"};
    readonly AudioClip[,] langkahKaki=new AudioClip[3,2];
    AudioSource antarmuka, rintik, suasana, tempur;
    AudioLowPassFilter peredam;
    float bauran, akhirAncaman, puncakBauran;
    int perubahanLagu;

    void BaurkanLagu()
    {
        float volume=uji?0:pengaturMusik*pengaturMusik*tingkatMusik;
        musik.volume=volume*Mathf.Sqrt(1-bauran);
        tempur.volume=volume*.78f*Mathf.Sqrt(bauran);
    }

    void IramaPertempuran()
    {
        bool bahaya=sedangBertarung && lawan>0 && musuh && Jarak(musuh)<(bos?15:8);
        foreach(var lawanRonda in kawanan)
            if(lawanRonda.nyawa>0 && lawanRonda.orang && Jarak(lawanRonda.orang)<10) bahaya=true;
        if(bahaya) akhirAncaman=Time.time+2.4f;
        bool tegang=Time.time<akhirAncaman && tempur.clip;
        if(tegang && bauran==0)
        {
            perubahanLagu++;
            if(!uji) tempur.Play();
        }
        bauran=Mathf.MoveTowards(bauran,tegang?1:0,Time.deltaTime*(tegang?.82f:.39f));
        puncakBauran=Mathf.Max(puncakBauran,bauran);
        if(bauran==0 && tempur.isPlaying) tempur.Stop();
        BaurkanLagu();
    }
    readonly string[] derap={"mstep110","mstep111","mstep112","mstep113"};
    float kadarHujan, jedaSuasana;
    int hitunganDerap, hitunganHujan, hitunganAngin, hitunganGuntur;
    AudioSource[] ruang;
    float pengaturMusik,pengaturEfek,sisaLangkah;
    int giliranEfek,hitunganLangkah,hitunganAyun,hitunganKena;

    void SiapkanSuara()
    {
        pengaturMusik=Mathf.Sqrt(PlayerPrefs.GetFloat("Musik",.34f));
        pengaturEfek=PlayerPrefs.GetFloat("Efek",.65f);
        tempur=gameObject.AddComponent<AudioSource>();
        tempur.playOnAwake=false;
        tempur.loop=true;
        tempur.clip=Resources.Load<AudioClip>("Tempur");
        antarmuka=gameObject.AddComponent<AudioSource>();
        ruang=new AudioSource[6];
        for(int i=0;i<ruang.Length;i++)
        {
            var sumber=new GameObject("Efek ruang "+i).AddComponent<AudioSource>();
            sumber.transform.SetParent(transform);
            sumber.playOnAwake=false;
            sumber.spatialBlend=.86f;
            sumber.minDistance=5;
            sumber.maxDistance=24;
            sumber.rolloffMode=AudioRolloffMode.Linear;
            sumber.dopplerLevel=0;
            ruang[i]=sumber;
        }
        foreach(var klip in Resources.LoadAll<AudioClip>("Suara")) koleksi[klip.name]=klip;
        for(int i=0;i<permukaan.Length;i++)
            for(int j=0;j<2;j++)
                langkahKaki[i,j]=koleksi[$"default_{permukaan[i]}_footstep.{j+1}"];
        rintik=gameObject.AddComponent<AudioSource>();
        rintik.clip=koleksi["rain_12"];
        rintik.loop=true;
        rintik.playOnAwake=false;
        var lingkungan=new GameObject("Angin dan guntur");
        lingkungan.transform.SetParent(transform);
        suasana=lingkungan.AddComponent<AudioSource>();
        suasana.spatialBlend=.72f;
        suasana.minDistance=9;
        suasana.maxDistance=34;
        suasana.rolloffMode=AudioRolloffMode.Linear;
        suasana.dopplerLevel=0;
        peredam=lingkungan.AddComponent<AudioLowPassFilter>();
        peredam.cutoffFrequency=18000;
        TerapkanVolume();
    }

    void TerapkanVolume()
    {
        BaurkanLagu();
        suaraDialog.volume=uji?0:pengaturDialog*pengaturDialog;
        antarmuka.volume=uji?0:pengaturEfek*pengaturEfek;
        foreach(var sumber in ruang) sumber.volume=antarmuka.volume;
        rintik.volume=kadarHujan*antarmuka.volume*.4f;
        suasana.volume=antarmuka.volume*.38f;
    }

    void PerbaruiSuasana()
    {
        IramaPertempuran();
        peredam.cutoffFrequency=Mathf.MoveTowards(peredam.cutoffFrequency,beratap?1550:18000,Time.deltaTime*22000);
        bool basah=musim==1;
        if(basah && kadarHujan==0 && rintik.clip) hitunganHujan++;
        kadarHujan=Mathf.MoveTowards(kadarHujan,basah?(beratap?.24f:1):0,Time.deltaTime*.75f);
        rintik.volume=kadarHujan*antarmuka.volume*.4f;
        if(!uji && kadarHujan>0 && !rintik.isPlaying) rintik.Play();
        if(kadarHujan<=0 && rintik.isPlaying) rintik.Stop();
        jedaSuasana-=Time.deltaTime;
        if(jedaSuasana>0) return;
        string nama=basah?"thunder_10":musim==3 || musim==5?"windgust_11":"windleaves_10";
        if(basah) hitunganGuntur++; else hitunganAngin++;
        var klip=koleksi[nama];
        float sisi=(hitunganAngin+hitunganGuntur)%2==0?1:-1;
        suasana.transform.position=Posisi+new Vector3(7*sisi,5,4);
        if(!uji) suasana.PlayOneShot(klip);
        jedaSuasana=Random.Range(20,46);
    }

    void Efek(AudioClip klip,Vector3 titik,float kekuatan)
    {
        if(!klip || uji) return;
        var sumber=ruang[giliranEfek++%ruang.Length];
        sumber.transform.position=titik;
        sumber.Stop();
        sumber.pitch=Random.Range(.96f,1.04f);
        sumber.PlayOneShot(klip,kekuatan);
    }

    void Langkah(Vector3 awal,bool lari)
    {
        if(!tubuh.isGrounded)
        {
            sisaLangkah=0;
            return;
        }
        var selisih=Posisi-awal;
        selisih.y=0;
        sisaLangkah+=selisih.magnitude;
        if(berkuda)
        {
            float jarakDerap=lari?3.4f:1.85f;
            if(sisaLangkah<jarakDerap) return;
            sisaLangkah%=jarakDerap;
            var ketuk=koleksi[derap[hitunganDerap%derap.Length]];
            if(ketuk) hitunganDerap++;
            byte tapak=wilayah.Permukaan(Posisi);
            Efek(ketuk,Posisi,tapak==176?.30f:tapak==112?.52f:.43f);
            return;
        }
        float panjang=lari?1.35f:.96f;
        if(sisaLangkah<panjang) return;
        sisaLangkah%=panjang;
        BunyikanLangkah(wilayah.Permukaan(Posisi),Posisi);
    }

    void BunyikanLangkah(byte bahan,Vector3 posisi)
    {
        int jenis=bahan switch
        {
            112=>0, 176=>1, 224=>2,
            _=>diKuil?0:kodeKini is "05" or "06"?1:2
        };
        var suara=langkahKaki[jenis,hitunganLangkah%2];
        if(suara) hitunganLangkah++;
        // Rekaman rumput mempunyai amplitudo lebih kecil dari kayu dan batu.
        float kuat=jenis switch { 0=>.72f, 1=>1.72f, _=>.74f };
        Efek(suara,posisi,kuat);
    }

    bool memeriksaSuara;
    System.Collections.IEnumerator DengarLangkah()
    {
        memeriksaSuara=true;
        musik.mute=true;
        var pendengar=mata.gameObject.AddComponent<PengukurSuara>();
        var posisi=mata.transform.position+Vector3.forward*2;
        yield return new WaitForSecondsRealtime(1);
        bool sesuai=true;
        for(int putaran=0;putaran<2;putaran++)
        {
            musik.mute=putaran==0;
            yield return new WaitForSecondsRealtime(.4f);
            foreach(byte bahan in new byte[]{112,176,224})
            {
                pendengar.Mulai();
                for(int i=0;i<6;i++)
                {
                    BunyikanLangkah(bahan,posisi);
                    yield return new WaitForSecondsRealtime(.4f);
                }
                var puncak=pendengar.Puncak;
                Debug.Log($"UJI dengar {bahan} musik {putaran} puncak {puncak:F5}");
                sesuai &= puncak>.0001f && puncak<1;
            }
        }
        Debug.Log($"UJI keluaran {sesuai}");
        Application.Quit(sesuai?0:2);
    }

    void Ayun(bool khusus,Vector3 titik)
    {
        var klip=koleksi[khusus?"magic1":ayunan[hitunganAyun%ayunan.Length]];
        if(klip) hitunganAyun++;
        Efek(klip,titik,.65f);
    }

    void Bentur(Vector3 titik)
    {
        var klip=koleksi["metal-small1"];
        if(klip) hitunganKena++;
        Efek(klip,titik,.48f);
    }
}
