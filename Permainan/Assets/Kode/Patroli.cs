using UnityEngine;

public partial class Perjalanan
{
    enum Ronda { Belum, Jalan, Lapor, Selesai }
    Ronda ronda;
    int benturanTambahan;
    bool tawaranRonda => dekatBengkel && lanjutan && bab==Bab.Festival && ronda!=Ronda.Selesai;

    sealed class Penyerbu
    {
        public Tokoh orang;
        public int nyawa;
        public float siap;
        public int sisi;
    }

    readonly System.Collections.Generic.List<Penyerbu> kawanan = new();

    bool MintaRonda()
    {
        if(!tawaranRonda) return false;
        if(ronda==Ronda.Lapor)
        {
            uang+=18;
            ronda=Ronda.Selesai;
            BeriPesan("@daichi_aman");
        }
        else
        {
            ronda=Ronda.Jalan;
            BeriPesan("@daichi_ronda");
        }
        Simpan();
        return true;
    }

    void SiapkanRonda()
    {
        kawanan.Clear();
        if(kodeKini!="17" || ronda!=Ronda.Jalan) return;
        for(int sisi=-1;sisi<=1;sisi++)
        {
            var asal=wilayah.Awal+new Vector3(4.4f+1.18f*sisi,0,sisi==0?6:4);
            var orang=Tokoh.Pasang("Perampok",CariPijakan(asal)-Vector3.up*.12f);
            orang.name="Penyerbu";
            orang.transform.SetParent(wilayah.transform,true);
            orang.transform.forward=Vector3.back;
            orang.Rona(sisi==0?new Color(1.35f,.68f,.53f):new Color(.67f,.87f,1.15f));
            orang.Main("Diam");
            kawanan.Add(new Penyerbu { orang=orang, sisi=sisi, nyawa=sisi==0?90:50, siap=Time.time+1 });
        }
    }

    void GerakRonda()
    {
        foreach(var anggota in kawanan)
        {
            var orang=anggota.orang;
            if(Time.time<anggota.siap) continue;
            var awal=orang.transform.position;
            var arah=Posisi-awal;
            if(arah.sqrMagnitude>196 || AdaPenghalang(awal+Vector3.up,Posisi+Vector3.up,out _))
            {
                orang.Main("Diam");
                anggota.siap=Time.time+.25f;
                continue;
            }
            bool ketua=anggota.sisi==0;
            arah.y=0;
            if(arah.sqrMagnitude>.001f) orang.transform.forward=arah;
            if(arah.magnitude>1.55f)
            {
                var langkah=arah.normalized;
                if(!ketua && arah.magnitude>2.6f)
                    langkah=(langkah+orang.transform.right*anggota.sisi*.7f).normalized;
                var tujuan=awal+langkah*(ketua?1.45f:2.3f)*Time.deltaTime;
                if(Physics.Raycast(tujuan+Vector3.up*.45f,Vector3.down,out var kena,.9f) && kena.collider!=tubuh)
                    orang.transform.position=kena.point;
                orang.Main("Jalan");
                continue;
            }
            orang.Main("Tebas",false);
            anggota.siap=Time.time+(ketua?2.4f:1.6f);
            Ayun(false,awal);
            Bentur(Posisi);
            TerimaLuka(Input.GetMouseButton(1) && tenaga>0?2:ketua?17:7);
            break;
        }
    }

    void PukulRonda(Penyerbu anggota,int daya)
    {
        if(!kawanan.Contains(anggota)) return;
        Bentur(anggota.orang.transform.position);
        anggota.nyawa-=daya;
        anggota.siap=Time.time+.55f;
        anggota.orang.Main(anggota.nyawa>0?"Terpukul":"Tumbang",false);
        if(anggota.nyawa>0) return;
        kawanan.Remove(anggota);
        Destroy(anggota.orang.gameObject,2);
        if(kawanan.Count!=0) return;
        ronda=Ronda.Lapor;
        Simpan();
        BeriPesan("Jalan Kuil aman. Temui Daichi di Torifune.");
    }

    void SerangRonda(bool khusus,bool memanah)
    {
        Penyerbu sasaran=null;
        var alat=perlengkapan[senjata];
        float batas=khusus?7:alat.jarak;
        float terdekat=batas;
        foreach(var anggota in kawanan)
        {
            float jarak=Jarak(anggota.orang);
            if(jarak>terdekat || AdaPenghalang(Posisi+Vector3.up,anggota.orang.transform.position+Vector3.up,out _)) continue;
            terdekat=jarak;
            sasaran=anggota;
        }
        if(memanah) StartCoroutine(LepasPanah(sasaran!=null,sasaran));
        if(sasaran==null) return;
        var arah=sasaran.orang.transform.position-Posisi;
        arah.y=0;
        if(arah.sqrMagnitude>.001f) Pemain.transform.forward=arah;
        if(memanah) return;
        int jumlahKena=0;
        for(int i=kawanan.Count-1;i>=0;i--)
        {
            var anggota=kawanan[i];
            var titik=anggota.orang.transform.position;
            if(Jarak(anggota.orang)>batas || AdaPenghalang(Posisi+Vector3.up,titik+Vector3.up,out _)) continue;
            if(!khusus && anggota!=sasaran)
            {
                if(alat.nama is not ("Katana" or "Kapak" or "KapakTombak")) continue;
                if(Vector3.Angle(arah,titik-Posisi)>65) continue;
            }
            if(++jumlahKena>1) benturanTambahan++;
            PukulRonda(anggota,khusus?52:Daya(senjata));
        }
    }

    void PetunjukRonda()
    {
        foreach(var anggota in kawanan) Penanda(anggota.orang.transform.position,Color.red);
        if(tawaranRonda) Tulis(471,462,ronda==Ronda.Lapor?"U    Terima 18 koin":"U    Ronda Jalan Kuil",17,emas,true);
        if(ronda==Ronda.Jalan) Tulis(942,340,kodeKini=="17"?$"Perampok tersisa   {kawanan.Count}":"Amankan Jalan Kuil",17,emas,true);
        if(ronda==Ronda.Lapor) Tulis(942,340,"Laporkan ke Daichi",17,emas,true);
    }
}
