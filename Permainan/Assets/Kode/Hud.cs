using UnityEngine;

public partial class Perjalanan
{
    bool bantuanKendali;
    float akhirBantuan;

    void PesanPerjalanan()
    {
        // Sisakan ruang terpisah untuk delapan ikon di kiri dan jurus di kanan.
        int pisah=pesan.Length>63?pesan.LastIndexOf(' ',63):-1;
        int tinggi=pisah>0?62:40;
        Gambar(new Rect(474,568,690,tinggi),tinta,gradasi);
        Gambar(new Rect(474,568,3,tinggi),emas);
        Tulis(491,574,pisah>0?pesan.Substring(0,pisah):pesan,17,gading,true);
        if(pisah>0) Tulis(491,596,pesan.Substring(pisah+1),17,gading,true);
    }

    void Hud()
    {
        Gambar(new Rect(23,25,390,86),tinta,gradasi);
        Gambar(new Rect(34,34,65,65),emas,bulat);
        Gambar(new Rect(37,37,59,59),tinta,bulat);
        Gambar(new Rect(42,38,49,58),Color.white,potret[aktif]);
        if(!berkuda && !sedangBicara) BilahSenjata();
        Gambar(new Rect(108,47,208,13),tinta);
        Gambar(new Rect(108,48,2.06f*darah,11),new Color(.85f,.18f,.14f));
        Gambar(new Rect(108,68,1.68f*tenaga,6),new Color(.4f,.84f,.62f));
        if(berkuda)
        {
            Gambar(new Rect(108,82,168,6),tinta);
            Gambar(new Rect(108,82,1.68f*dayaKage,6),lelah?Color.red:emas);
        }
        Gambar(new Rect(1086,27,156,156),emas,bulat);
        Gambar(new Rect(1089,30,150,150),tinta,bulat);
        if(denah) Gambar(new Rect(1089,30,150,150),Color.white,denah);
        if(diKuil)
        {
            for(int i=-1;i<2;i+=2) GarisPeta(new Vector3(i*1.55f,0,-18),new Vector3(i*1.55f,0,13));
            Penanda(penjaga.transform.position,emas);
            if(lawan>0) Penanda(musuh.transform.position,Color.red);
        }
        TampilkanJalur();
        PetunjukRonda();
        if(kaoru.gameObject.activeSelf) Penanda(kaoru.transform.position,sedangBertarung?Color.red:emas);
        foreach(var penduduk in warga) Penanda(penduduk.orang.transform.position,emas);
        if(!berkuda) Penanda(kuda.transform.position,Color.cyan);
        Penanda(Posisi,gading);
        Gambar(new Rect(1024,183,222,32),tinta);
        Tulis(1035,185,$"Hari {hari}",15,emas,true);
        Tulis(1112,185,$"{(int)jam:00}.{(int)(jam%1*60):00}   {musimNama[musim]}",16,gading,true);
        PilihanLayar();
        TandaBayang();
        bool lentera=tahap==Tahap.Selesai;
        Tulis(942,228,lanjutan?JudulBab():kedaiBuka?"Peta dalam Hujan":tuntas?"Kedai yang Tutup Dini":lentera?"Pita di Tepi Danau":"Lonceng yang Membisu",22,emas,true);
        Tulis(942,265,lanjutan?PetunjukBab():kedaiBuka?TujuanHujan():tuntas?TujuanKedai():lentera?TujuanLentera():diKuil?tujuan[(int)tahap]:"Kembali ke Torifune",17,gading);
        if(kedaiBuka)
        {
            TampilkanHujan();
            Gambar(new Rect(36,114,194,32),tinta,gradasi);
            Gambar(new Rect(44,123,13,13),emas,bulat);
            Tulis(65,116,$"{uang}      T   Teh  {teh}",17,gading,true);
            if(dekatHaru) Tulis(426,507,$"B    Teh   {hargaKedai} koin       U    Pesanan",17,emas,true);
            if(dekatBengkel) Tulis(471,495,tingkat[senjata]==3?"Tingkat tertinggi":$"P    Asah senjata   {biayaAsah} koin",17,emas,true);
            if(bawaPaket) Tulis(942,307,"Titipan teh untuk Mio",16,emas,true);
        }
        if(sedangBertarung && Jarak(musuh)<7)
        {
            Gambar(new Rect(533,68,214,10),tinta);
            Gambar(new Rect(535,70,210f*lawan/(bos?kekuatanBayang:100),6),Color.red);
        }
        if(sedangBicara) { TampilkanTakrir(); return; }
        if(Time.time<pesanHingga && !string.IsNullOrEmpty(pesan)) PesanPerjalanan();
        else if(diKuil && Jarak(penjaga)<2.7f) Tulis(536,536,"E    Bicara dengan Daichi",18,emas,true);
        else if(diBambu && tuntas && !latihan && !berkuda && Jarak(kaoru)<=2.8f)
            Tulis(504,536,"R    Berlatih dengan Kaoru",18,emas,true);
        else if(adaTantangan && jejak==Jejak.Kaoru && Jarak(kaoru)<=2.8f)
            Tulis(420,536,"E    Serahkan surat       Serang untuk berduel",18,emas,true);
        else if(!diKuil)
        {
            int dekat=WargaTerdekat();
            if(dekat>=0) Tulis(536,536,"E    Bicara dengan "+warga[dekat].orang.name,18,emas,true);
        }
        Tulis(39,619,berkuda?"F    Turun":Jarak(kuda)<2.6f?"F    Naik Kage":"F    Panggil Kage",16,emas);
        if(bantuanKendali || Time.time<akhirBantuan)
        {
            Gambar(new Rect(24,647,1128,36),tinta,gradasi);
            Tulis(39,650,"Tab   Tokoh     C   Musim     F5   Simpan     M   Atlas     N   Denah     I   Bekal     F1   Tutup",16,gading);
            Tulis(812,650,berkuda?"Shift    Pacu Kage":"Klik kiri    Serang      Klik kanan    Tangkis",16,gading);
        }
        else Tulis(39,649,"F1    Kendali",15,gading);
        if(berkuda) return;
        Gambar(new Rect(1165,608,66,66),Time.time<tunggu?tinta:emas,bulat);
        Tulis(1185,618,Time.time<tunggu?Mathf.CeilToInt(tunggu-Time.time).ToString():"Q",26,Time.time<tunggu?emas:tinta,true);
    }

    Vector2 Titik(Vector3 p)
    {
        var lokal=Quaternion.Euler(0,-putar,0)*(p-Posisi);
        return new Vector2(1164,105)+Vector2.ClampMagnitude(new Vector2(lokal.x,-lokal.z)*4,68);
    }

    void Penanda(Vector3 posisi,Color c)
    {
        var p=Titik(posisi);
        Gambar(new Rect(p.x-5,p.y-5,10,10),c,bulat);
    }

    void GarisPeta(Vector3 a,Vector3 b)
    {
        for(float t=0;t<1;t+=.015f)
        {
            var p=Titik(Vector3.Lerp(a,b,t));
            Gambar(new Rect(p.x,p.y,2,2),new Color(1,1,1,.5f));
        }
    }
}
