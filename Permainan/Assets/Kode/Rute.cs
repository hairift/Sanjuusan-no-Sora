using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public partial class Perjalanan
{
    readonly Dictionary<string,Jalur> jaringan=new();
    string tujuanRute, asalHitungan, akhirHitungan;
    string[] hasilHitungan, ruteAktif;

    Jalur BacaJalur(string kode)
    {
        if(!jaringan.TryGetValue(kode,out var jalur))
        {
            var data=Resources.Load<TextAsset>("Jalur/"+kode);
            jalur=JsonUtility.FromJson<Jalur>(data.text);
            jaringan.Add(kode,jalur);
        }
        return jalur;
    }

    // Telusuri satu tingkat per giliran karena setiap gerbang dihitung satu perjalanan.
    string[] Rute(string asalWilayah,string tujuan)
    {
        if(asalHitungan==asalWilayah && akhirHitungan==tujuan) return hasilHitungan;
        asalHitungan=asalWilayah;
        akhirHitungan=tujuan;
        var antre=new Queue<string>();
        var sebelum=new Dictionary<string,string> { [asalWilayah]=null };
        antre.Enqueue(asalWilayah);
        while(antre.Count>0)
        {
            string kini=antre.Dequeue();
            if(kini==tujuan)
            {
                var urutan=new List<string>();
                for(string k=kini;k!=null;k=sebelum[k]) urutan.Add(k);
                urutan.Reverse();
                return hasilHitungan=urutan.ToArray();
            }
            foreach(var pintu in BacaJalur(kini).gerbang)
            {
                string ke=pintu.tujuan;
                if(sebelum.ContainsKey(ke) || !File.Exists(Wilayah.Jalur(ke))) continue;
                sebelum.Add(ke,kini);
                antre.Enqueue(ke);
            }
        }
        return hasilHitungan=System.Array.Empty<string>();
    }

    void PerbaruiRute()
    {
        ruteAktif=null;
        if(string.IsNullOrEmpty(tujuanRute)) return;
        var rute=Rute(kodeKini,tujuanRute);
        if(rute.Length<2) tujuanRute=null;
        else ruteAktif=rute;
    }

    void TandaiRute(string tujuan)
    {
        if(tujuan==tujuanRute || tujuan==kodeKini) tujuanRute=null;
        else if(Rute(kodeKini,tujuan).Length>1) tujuanRute=tujuan;
        else return;
        PerbaruiRute();
        Pindah(Layar.Dunia);
        if(ruteAktif!=null) BeriPesan("Ikuti tanda emas menuju "+NamaWilayah(tujuanRute));
        else BeriPesan("Penanda rute dilepas");
    }

    void PilihanRute(string kode)
    {
        var rute=Rute(kodeKini,kode);
        if(kode==kodeKini && tujuanRute==null) return;
        Gambar(new Rect(0,560,790,70),tinta,gradasi);
        if(rute.Length==0)
        {
            Tulis(48,578,"Gerbang tidak tersambung. Pilih Kunjungi untuk berpindah.",18,gading);
            return;
        }
        bool hapus=kode==tujuanRute || kode==kodeKini;
        if(Tombol(48,573,hapus?"R   Lepas tanda":"R   Tandai rute")) TandaiRute(kode);
        if(rute.Length>1)
            Tulis(264,579,$"{rute.Length-1} gerbang     Berikutnya   {NamaWilayah(rute[1])}",18,emas,true);
    }

    void ArahRute()
    {
        if(ruteAktif==null) return;
        Gerbang pilih=null;
        float jarak=float.PositiveInfinity;
        foreach(var gerbang in lintasan.gerbang)
        {
            if(gerbang.tujuan!=ruteAktif[1]) continue;
            float d=Vector3.Distance(Posisi,gerbang.posisi);
            if(d>=jarak) continue;
            pilih=gerbang;
            jarak=d;
        }
        if(pilih==null) return;
        var titik=Titik(pilih.posisi);
        Gambar(new Rect(titik.x-9,titik.y-9,18,18),tinta,bulat);
        Gambar(new Rect(titik.x-7,titik.y-7,14,14),emas,bulat);
        Gambar(new Rect(titik.x-3,titik.y-3,6,6),tinta,bulat);
        Gambar(new Rect(927,386,350,68),tinta,gradasi);
        Tulis(942,391,NamaWilayah(pilih.tujuan)+"    "+Mathf.CeilToInt(jarak)+" m",18,emas,true);
        Tulis(942,417,"Tujuan   "+NamaWilayah(tujuanRute),16,gading);
    }

    bool menantiGerbang;

    IEnumerator LewatiGerbang(Gerbang pintu)
    {
        if(menantiGerbang || layar!=Layar.Dunia) yield break;
        menantiGerbang=true;
        try
        {
            // Biarkan kendali dan kamera aktif sampai sisi tujuan aman.
            if(asalPramuat!=pintu) DekatiGerbang();
            if(bacaSeberang!=null && !uji) BeriPesan("Menyiapkan jalan. Menjauh untuk batal.");
            int bingkai=0;
            while(bacaSeberang!=null && asalPramuat==pintu)
            {
                yield return null;
                if(layar!=Layar.Dunia || terdekat!=pintu || (Posisi-pintu.posisi).sqrMagnitude>12.25f)
                    yield break;
                if(uji) DekatiGerbang();
                bingkai++;
            }
            if(asalPramuat!=pintu || !calonWilayah) yield break;
            if(uji) Debug.Log($"UJI kendali {kodeKini} {pintu.tujuan} bingkai {bingkai} aktif {tubuh.enabled && layar==Layar.Dunia}");
            yield return Seberangi(pintu);
        }
        finally { menantiGerbang=false; }
    }

    IEnumerator Seberangi(Gerbang pintu)
    {
        bool naik=berkuda;
        var ambang=PasanganGerbang(kodeKini,pintu);
        yield return Kunjungi(pintu.tujuan,null,ambang,false,pintu);
        if(!naik || kodeKini!=pintu.tujuan || berkuda) yield break;
        // Abaikan kapsul pemain sendiri ketika memeriksa ruang untuk pelana.
        tubuh.enabled=false;
        bool lapang=RuangTubuh(tubuh.transform.position,2.58f);
        tubuh.enabled=true;
        if(lapang) Tunggangan();
        else BeriPesan("Langit-langit rendah. Kage menunggu di sampingmu.");
    }
}
