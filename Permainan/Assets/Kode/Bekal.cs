using UnityEngine;

public partial class Perjalanan
{
    int hari, budi, hariTitipan;
    bool bawaPaket;
    int[] tingkat=new int[8];
    int Daya(int alat) => perlengkapan[alat].daya+tingkat[alat]*4;
    int biayaAsah => 6+tingkat[senjata]*3;
    int hargaKedai => budi>=2?2:hargaTeh;
    bool dekatBengkel => diKuil && kedaiBuka && !bos && !berkuda && Jarak(penjaga)<2.7f;

    void AmbilPesanan()
    {
        if(!dekatHaru || bawaPaket) return;
        if(hariTitipan==hari) { BeriPesan("@haru_besok"); return; }
        bawaPaket=true;
        Simpan();
        BeriPesan("@haru_antar");
    }

    bool AntarPesanan(string nama)
    {
        if(!bawaPaket || nama!="Mio" || kodeKini!="01") return false;
        bawaPaket=false;
        hariTitipan=hari;
        uang+=9;
        budi++;
        Simpan();
        BeriPesan(budi==2?"@mio_murah":"@mio_terima");
        return true;
    }

    void Asah()
    {
        if(!dekatBengkel) return;
        if(tingkat[senjata]>=3) { BeriPesan("@daichi_penuh"); return; }
        if(uang<biayaAsah) { BeriPesan("Koin tidak cukup untuk mengasah senjata."); return; }
        uang-=biayaAsah;
        tingkat[senjata]++;
        Simpan();
        BeriPesan("@daichi_asah");
    }

    void Bekal()
    {
        Gambar(new Rect(0,0,1280,720),new Color(.01f,.025f,.045f,.68f));
        Gambar(new Rect(185,90,910,530),tinta);
        Gambar(new Rect(185,90,910,3),emas);
        Tulis(223,116,"Bekal pengelana",32,gading,true);
        Tulis(747,127,"Hari "+hari+"      "+musimNama[musim]+"      "+uang+" koin",19,emas,true);
        for(int i=0;i<ikon.Length;i++)
        {
            int x=222+(i%4)*214, y=191+(i/4)*151;
            Gambar(new Rect(x,y,194,137),i==senjata?new Color(.26f,.25f,.18f):new Color(.085f,.145f,.18f));
            Gambar(new Rect(x+10,y+10,69,69),tinta,bulat);
            Gambar(new Rect(x+14,y+14,61,61),Color.white,ikon[i]);
            Tulis(x+89,y+19,"Daya "+Daya(i),16,gading,true);
            for(int j=0;j<3;j++) Gambar(new Rect(x+92+j*24,y+54,17,6),j<tingkat[i]?emas:tinta);
            Tulis(x+13,y+89,(i+1)+"   "+perlengkapan[i].nama,17,emas,true);
        }
        Tulis(223,506,"Teh  "+teh+" dari 5       Kiriman selesai  "+budi,19,gading,true);
        Tulis(223,552,bawaPaket?"Antar pesanan Haru ke Mio di Kuil Hakurei":kedaiBuka?"U    Pesanan di Haru       P    Asah di Daichi":"Lanjutkan cerita untuk membuka kedai",17,emas);
        Tulis(887,552,"I    Kembali",17,gading,true);
    }
}
