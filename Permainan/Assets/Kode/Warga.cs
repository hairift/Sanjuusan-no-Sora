using System.Collections.Generic;
using UnityEngine;

public partial class Perjalanan
{
    readonly List<(Tokoh orang, string siang, string malam)> warga = new();

    readonly System.Collections.Generic.List<Vector3> rumah=new();
    void RutinitasWarga()
    {
        if(kodeKini is not ("01" or "02" or "03" or "04" or "07" or "08") && !(diKuil && bab==Bab.Festival)) return;
        bool berteduh=musim==1 || musim==5 || jam<6 || jam>=18;
        for(int i=0;i<warga.Count;i++)
        {
            var orang=warga[i].orang;
            var posisi=orang.transform.position;
            if((posisi-Posisi).sqrMagnitude<6.25f) { orang.Main("Diam"); continue; }
            // Mio menyusuri halaman, Isamu bergerak di tepi danau. Di pesta warga tetap dekat lampion.
            float waktu=jam*1.7f+i;
            float langkah=berteduh?-.68f:.58f*Mathf.Sin(waktu);
            var tujuan=kodeKini switch
            {
                "01" => Vector3.right*(berteduh?.65f:1.12f*Mathf.Sin(waktu)),
                "03" => Vector3.right*(berteduh?-.54f:.95f*Mathf.Cos(waktu)),
                "04" => Vector3.forward*(berteduh?-.36f:.86f*Mathf.Sin(waktu)),
                "07" => Vector3.right*(berteduh?.45f:1.5f*Mathf.Cos(waktu)),
                "08" => Vector3.forward*(berteduh?.64f:1.4f*Mathf.Sin(waktu)),
                "W22" => Vector3.forward*(.22f*Mathf.Sin(waktu*2)),
                _ => Vector3.forward*langkah
            };
            var sasaran=rumah[i]+tujuan;
            if(kodeKini is "01" or "03")
            {
                var dekat=Vector3.ClampMagnitude(sasaran-wilayah.Awal,2.62f);
                sasaran=wilayah.Awal+dekat;
            }
            var arah=sasaran-posisi;
            arah.y=0;
            if(arah.sqrMagnitude<.009f) { orang.Main("Diam"); continue; }
            var target=posisi+arah.normalized*(.74f*Time.deltaTime);
            if(Physics.Raycast(target+Vector3.up*.32f,Vector3.down,out var lantai,.58f) &&
               lantai.normal.y>.72f && !Physics.CheckCapsule(lantai.point+Vector3.up*.3f,lantai.point+Vector3.up*1.3f,.24f))
            {
                orang.transform.position=lantai.point;
                orang.transform.forward=arah;
                orang.Main("Jalan");
            }
            else orang.Main("Diam");
        }
    }

    void TempatkanWarga()
    {
        foreach (var penduduk in warga) Destroy(penduduk.orang.gameObject);
        warga.Clear();
        rumah.Clear();
        if(pusatTertunda && !diKuil) return;
        void Tambah(string nama, float x, float z, string siang, string malam)
        {
            var pusatWarga = diKuil ? Vector3.zero : kodeKini is "W17" or "W12" ? pulang : wilayah.Awal;
            var titik = CariPijakan(pusatWarga + new Vector3(x,0,z));
            if (!Physics.Raycast(titik + Vector3.up*.25f,Vector3.down,out var kena,1.5f)) return;
            var orang = Tokoh.Pasang(nama, kena.point);
            var hadap = pusatWarga - kena.point;
            hadap.y = 0;
            if (hadap.sqrMagnitude>.01f) orang.transform.forward = hadap;
            warga.Add((orang, siang, malam));
            rumah.Add(kena.point);
        }

        if(lanjutan && kodeKini=="W12" && bab==Bab.Sanzu)
            for(int i=0;i<3;i++) Tambah(rombongan[i],(i-1)*1.6f,1.8f,"siapa","akhir");
        if(lanjutan && kodeKini=="W17" && bab==Bab.Mimpi)
            Tambah(rombongan[penumpang],1,1,"nada","gema");
        if(diKuil && lanjutan && bab==Bab.Bayang)
            Tambah(rombongan[sekutu],-.93f,4,"lindung","jembatan");
        if(diKuil && lanjutan && bab==Bab.Festival)
        {
            Tambah("Haru",-.89f,1.9f,"pesta","pesta");
            Tambah("Yui",.95f,3,"pesta","pesta");
            Tambah("Suzu",-.95f,5.7f,"pesta","pesta");
            Tambah("Mio",.95f,7,"pesta","pesta");
            Tambah("Isamu",-.95f,8,"pesta","pesta");
            Tambah("Kaoru",.95f,9,"pesta","pesta");
        }
        if (kodeKini=="04") Tambah("Yui",-1.45f,1.1f,"batu","batu");
        if (kodeKini=="07") Tambah("Suzu",1.55f,1.25f,"kebun","kebun");
        if (kodeKini=="08") Tambah("Mio",1.65f,1.25f,"lonceng","lonceng");
        if (kodeKini=="02")
        {
            Tambah("Suzu",-2,.6f,"siang","malam");
            Tambah("Haru",-5,-.65f,"siang","malam");
            Tambah("Yui",-9,.55f,"siang","malam");
        }
        if (kodeKini=="01")
            Tambah("Mio",1.6f,2,"siang","malam");
        if (kodeKini=="03")
            Tambah("Isamu",-1.5f,2,"siang","malam");
    }

    int WargaTerdekat()
    {
        int pilihan = -1;
        float dekat = 2.8f;
        for (int i=0; i<warga.Count; i++)
        {
            float jarakWarga = Jarak(warga[i].orang);
            if (jarakWarga >= dekat) continue;
            pilihan = i;
            dekat = jarakWarga;
        }
        return pilihan;
    }

    bool Sapa()
    {
        int pilihan = WargaTerdekat();
        if (pilihan<0) return false;
        var penduduk = warga[pilihan];
        var arah = Posisi - penduduk.orang.transform.position;
        arah.y = 0;
        if (arah.sqrMagnitude>.01f) penduduk.orang.transform.forward = arah;
        if (kodeKini is "04" or "07" or "08")
        {
            BeriPesan(KodeUcapan(penduduk.orang.name,penduduk.siang));
            return true;
        }
        if (AntarPesanan(penduduk.orang.name)) return true;
        if (Petunjuk(penduduk.orang.name)) return true;
        if(musim==1 && kodeKini=="02")
        {
            BeriPesan(KodeUcapan(penduduk.orang.name,"teduh"));
            return true;
        }
        BeriPesan(KodeUcapan(penduduk.orang.name,jam>=6 && jam<18 ? penduduk.siang : penduduk.malam));
        return true;
    }
}
