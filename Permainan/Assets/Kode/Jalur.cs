using System;
using UnityEngine;

public partial class Perjalanan
{
    [Serializable]
    sealed class Gerbang
    {
        public string tujuan;
        public Vector3 posisi, keluar;
        public int balik;
    }

    [Serializable]
    sealed class Jalur
    {
        public Gerbang[] gerbang;
        public Vector3[] pintu;
    }

    Jalur lintasan;
    Gerbang terdekat;
    readonly Vector3[] pintuSekitar = new Vector3[16];
    int banyakPintu;
    Vector3 pusatPintu;

    void BukaJalur()
    {
        tujuanPribadi=null;
        lintasan=BacaJalur(kodeKini);
        PerbaruiRute();
        pusatPintu=Vector3.positiveInfinity;
        MulaiDenah();
        SiapkanRonda();
        PeriksaJalur();
    }

    void PeriksaJalur()
    {
        terdekat=null;
        float dekat=3.5f*3.5f;
        var kaki=Posisi;
        foreach(var gerbang in lintasan.gerbang)
        {
            float jarak=(gerbang.posisi-kaki).sqrMagnitude;
            if(jarak>=dekat) continue;
            terdekat=gerbang;
            dekat=jarak;
        }
        if((kaki-pusatPintu).sqrMagnitude<1) return;
        pusatPintu=kaki;
        banyakPintu=0;
        foreach(var titik in lintasan.pintu)
        {
            if(Mathf.Abs(titik.y-kaki.y)>2.5f || (titik-kaki).sqrMagnitude>15*15) continue;
            pintuSekitar[banyakPintu++]=titik;
            if(banyakPintu==pintuSekitar.Length) break;
        }
    }

    void TampilkanJalur()
    {
        for(int i=0;i<banyakPintu;i++)
        {
            var p=Titik(pintuSekitar[i]);
            Gambar(new Rect(p.x-2,p.y-2,4,4),new Color(.85f,.83f,.77f,.68f));
        }
        foreach(var gerbang in lintasan.gerbang)
        {
            if((gerbang.posisi-Posisi).sqrMagnitude>45*45) continue;
            var p=Titik(gerbang.posisi);
            Gambar(new Rect(p.x-5,p.y-5,10,10),new Color(.55f,.89f,.76f),bulat);
            Gambar(new Rect(p.x-3,p.y-3,6,6),tinta,bulat);
        }
        ArahRute();
        PenandaPribadi();
        if(terdekat!=null)
            Tulis(512,501,"G    Ke "+NamaWilayah(terdekat.tujuan),18,emas,true);
    }
}
