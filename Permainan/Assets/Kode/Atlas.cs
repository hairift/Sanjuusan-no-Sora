using System.Collections;
using System.IO;
using UnityEngine;

public partial class Perjalanan
{
    string kodeKini="W22";
    Vector3 kembali;
    bool diKuil => kodeKini=="W22";

    Wilayah calonWilayah;
    Gerbang asalPramuat;
    IEnumerator bacaSeberang;
    int tibaLangsung;

    void BatalkanPramuat()
    {
        if(calonWilayah)
        {
            calonWilayah.Tutup();
            Destroy(calonWilayah.gameObject);
        }
        calonWilayah=null;
        asalPramuat=null;
        bacaSeberang=null;
    }

    void DekatiGerbang()
    {
        Gerbang pilihan=null;
        float terbaik=24*24;
        foreach(var calon in lintasan.gerbang)
        {
            float jarak=(calon.posisi-Posisi).sqrMagnitude;
            if(jarak>=terbaik) continue;
            terbaik=jarak;
            pilihan=calon;
        }
        if(pilihan==null && asalPramuat!=null && (asalPramuat.posisi-Posisi).sqrMagnitude<30*30)
            pilihan=asalPramuat;
        if(pilihan!=asalPramuat)
        {
            BatalkanPramuat();
            if(pilihan==null || !File.Exists(Wilayah.Jalur(pilihan.tujuan))) return;
            asalPramuat=pilihan;
            var tujuan=PasanganGerbang(kodeKini,pilihan);
            var ruang=new GameObject(pilihan.tujuan);
            ruang.SetActive(false);
            calonWilayah=ruang.AddComponent<Wilayah>();
            bacaSeberang=calonWilayah.Muat(pilihan.tujuan,tujuan?.posisi,true);
        }
        if(bacaSeberang!=null && !bacaSeberang.MoveNext()) bacaSeberang=null;
    }

    IEnumerator Kunjungi(string kode,Vector3? tujuan=null,Gerbang ambang=null,bool ulang=false,Gerbang lewat=null)
    {
        if(!File.Exists(Wilayah.Jalur(kode))) yield break;
        if(kode==kodeKini && !ulang){Pindah(Layar.Dunia);yield break;}
        bool pelana=berkuda;
        if(berkuda) Tunggangan();
        if(diKuil) kembali=Posisi;
        bool gunakan=lewat!=null && lewat==asalPramuat && calonWilayah;
        bool siap=gunakan && bacaSeberang==null;
        if(!siap) Pindah(Layar.Memuat);
        if(!gunakan) BatalkanPramuat();
        tubuh.enabled=false;
        penjaga.gameObject.SetActive(false);
        perampok.gameObject.SetActive(false);
        kaoru.gameObject.SetActive(false);
        wilayah.gameObject.SetActive(false);
        Destroy(wilayah.gameObject);
        if(gunakan)
        {
            // Selesaikan sisa petak bila G ditekan sebelum pintu siap.
            if(!siap)
            {
                yield return bacaSeberang;
                bacaSeberang=null;
            }
            kodeKini=kode;
            wilayah=calonWilayah;
            calonWilayah=null;
            asalPramuat=null;
            wilayah.Aktifkan();
            if(siap) tibaLangsung++;
        }
        else
        {
            yield return null;
            yield return Resources.UnloadUnusedAssets();
            kodeKini=kode;
            wilayah=new GameObject(kode).AddComponent<Wilayah>();
            yield return wilayah.Muat(kode,ambang?.posisi??tujuan);
        }
        bool dialihkan=false;
        Vector3 masuk=Vector3.zero;
        if(ambang!=null && !PijakanGerbang(ambang,out masuk,out putar))
        {
            if(siap)
            {
                tibaLangsung--;
                Pindah(Layar.Memuat);
            }
            // Jangan meninggalkan pemain di luar geometri jika pintu sumber buntu.
            Destroy(wilayah.gameObject);
            yield return null;
            yield return Resources.UnloadUnusedAssets();
            wilayah=new GameObject(kode).AddComponent<Wilayah>();
            yield return wilayah.Muat(kode);
            ambang=null;
            dialihkan=true;
        }
        if(ambang==null && !tujuan.HasValue) putar=kode=="02"?-90:kode=="07"?-35:0;
        if(diKuil) pulang=new Vector3(0,.12f,1);
        else if(ambang!=null) pulang=masuk;
        else if(tujuan.HasValue || kode is "01" or "02" or "03" or "05" or "06") pulang=CariPijakan(tujuan??wilayah.Awal);
        else pulang=CariKedatangan(wilayah.Awal,ref putar,pelana);
        bool naikLagi=ulang && pelana && ambang==null && RuangTubuh(pulang,2.58f);
        Tempatkan(ambang!=null?masuk:diKuil?kembali:pulang);
        Pemain.transform.rotation=Quaternion.Euler(0,putar,0);
        TempatkanKage(-Pemain.transform.right);
        periksaLagi=0;
        pusatTertunda=(kode is "01" or "02" or "03" or "06" or "07")
            && (Posisi-wilayah.Awal).sqrMagnitude>14*14;
        if(naikLagi) Tunggangan();
        BukaJalur();
        TempatkanWarga();
        penjaga.gameObject.SetActive(diKuil);
        perampok.gameObject.SetActive(diKuil && nyawaPerampok>0);
        TempatkanKaoru();
        AturBayang();
        Tumbuhkan();
        UbahMusim(musim);
        ArahKamera();
        Pindah(Layar.Dunia);
        if(dialihkan) BeriPesan("Gerbang terhalang. Kamu tiba di titik awal "+NamaWilayah(kode));
        else if(ambang!=null) BeriPesan(NamaWilayah(kode));
        else BeriPesan(diKuil?"Torifune":NamaWilayah(kode)+"     M untuk berpindah");
    }

    bool pusatTertunda;
    float periksaLagi;

    void PeriksaPusat()
    {
        if(!pusatTertunda || (Posisi-wilayah.Awal).sqrMagnitude>12*12) return;
        if(Time.time<periksaLagi) return;
        periksaLagi=Time.time+1;
        if(!Physics.Raycast(wilayah.Awal+Vector3.up*2,Vector3.down,10)) return;
        pusatTertunda=false;
        TempatkanWarga();
        TempatkanKaoru();
        Tumbuhkan();
        pusatTertunda=kodeKini switch
        {
            "01" or "03" => warga.Count<1,
            "02" => warga.Count<3,
            _ => false
        };
    }

    static Vector3 CariPijakan(Vector3 asal)
    {
        for(int ring=0;ring<=10;ring++)
        {
            for(int i=0;i<8;i++)
            {
                Vector3 titik=asal+Quaternion.Euler(0,i*45,0)*Vector3.forward*ring;
                if(Physics.Raycast(titik+Vector3.up*1.7f,Vector3.down,out var kena,12)
                    && kena.normal.y>.65f && !Physics.CheckCapsule(kena.point+Vector3.up*.4f,kena.point+Vector3.up*1.5f,.28f))
                    return kena.point+Vector3.up*.12f;
            }
        }
        return asal+Vector3.up*.25f;
    }
}
