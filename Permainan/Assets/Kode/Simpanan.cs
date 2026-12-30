using System;
using UnityEngine;

public partial class Perjalanan
{
    [Serializable]
    sealed class Rekaman
    {
        public string kode="W22", tujuanRute;
        public Vector3 titik, titikKuil;
        public int ronda, hari, hariTitipan, budi;
        public int[] tingkat;
        public bool bawaPaket;
        public int bab, bibit, musimBibit, penumpang, sekutu;
        public int jejakHujan, kiriman, uang, teh;
        public int jejak, nyawaKaoru, senjata, tokoh, musim, tahap, darah=100, lawan=100;
        public float dayaKage=100, jam=8, putar, tenaga=100;
    }

    static bool UjiJendela => System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-uji-jendela")>=0;
    string Kunci => uji?"Perjalanan.Uji.Otomatis":UjiJendela?"Perjalanan.Uji.Jendela":"Perjalanan.V2";
    bool AdaSimpanan => PlayerPrefs.HasKey(Kunci) || (!uji && !UjiJendela && PlayerPrefs.HasKey("Tahap"));

    void Simpan()
    {
        var isi=new Rekaman
        {
            kode=kodeKini, tujuanRute=tujuanRute, titik=Posisi, titikKuil=diKuil?Posisi:kembali,
            senjata=senjata, tokoh=aktif, musim=musim, tahap=(int)tahap, darah=darah, lawan=nyawaPerampok,
            ronda=(int)ronda, hari=hari, hariTitipan=hariTitipan, budi=budi, tingkat=tingkat, bawaPaket=bawaPaket,
            bab=(int)bab, bibit=bibit, musimBibit=musimBibit, penumpang=penumpang, sekutu=sekutu,
            jejakHujan=(int)jejakHujan, kiriman=(int)kiriman, uang=uang, teh=teh,
            jejak=(int)jejak, nyawaKaoru=nyawaKaoru,
            dayaKage=dayaKage, jam=jam, putar=putar, tenaga=tenaga
        };
        PlayerPrefs.SetString(Kunci,JsonUtility.ToJson(isi));
        PlayerPrefs.Save();
        Bunyi("confirmation_001");
        BeriPesan("Perjalanan tersimpan");
    }

    Rekaman BacaSimpanan()
    {
        if(PlayerPrefs.HasKey(Kunci))
        {
            var rekaman=JsonUtility.FromJson<Rekaman>(PlayerPrefs.GetString(Kunci));
            if(rekaman!=null && Array.IndexOf(galeri,rekaman.kode)>=0 &&
               rekaman.tokoh>=0 && rekaman.tokoh<tokoh.Length &&
               rekaman.musim>=0 && rekaman.musim<musimNama.Length &&
               rekaman.tahap>=0 && rekaman.tahap<tujuan.Length)
                return rekaman;
            return null;
        }
        if(uji || !PlayerPrefs.HasKey("Tahap")) return null;
        // Simpanan pratinjau pertama selalu berada di Torifune.
        var titik=new Vector3(PlayerPrefs.GetFloat("X"),PlayerPrefs.GetFloat("Y"),PlayerPrefs.GetFloat("Z"));
        return new Rekaman
        {
            titik=titik, titikKuil=titik, tokoh=PlayerPrefs.GetInt("Tokoh"),
            tahap=PlayerPrefs.GetInt("Tahap"), darah=PlayerPrefs.GetInt("Darah",100),
            lawan=PlayerPrefs.GetInt("Musuh",100)
        };
    }
}
