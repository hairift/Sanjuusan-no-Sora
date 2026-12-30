using UnityEngine;

public partial class Perjalanan
{
    enum Bab { Suzu, Pilih, Kebun, Sanzu, Mimpi, Daichi, Bayang, Festival }
    Bab bab;
    int bibit, musimBibit, penumpang, urutan, sekutu;
    readonly string[] rombongan={"Mio","Isamu","Suzu"};
    readonly string[] nada={"JKL","KLJ","LJK"};
    bool lanjutan => jejakHujan==JejakHujan.Terbuka;
    bool diTujuan => kodeKini==TujuanBab();
    bool bertemuSuzu
    {
        get
        {
            int i=WargaTerdekat();
            return kodeKini=="02" && i>=0 && warga[i].orang.name=="Suzu";
        }
    }
    bool memilih => lanjutan && !berkuda && diTujuan && (bab==Bab.Sanzu || bab==Bab.Mimpi || (bab==Bab.Pilih && bertemuSuzu));
    bool benihLayu => bab==Bab.Kebun && musimBibit!=musim;
    string TujuanBab() => bab switch
    {
        Bab.Suzu or Bab.Pilih => "02",
        Bab.Kebun => benihLayu?"02":"07",
        Bab.Sanzu => "W12",
        Bab.Mimpi => "W17",
        Bab.Festival => null,
        _ => "W22"
    };

    string JudulBab() => bab switch
    {
        Bab.Suzu or Bab.Pilih or Bab.Kebun => "Kebun yang Menunggu",
        Bab.Sanzu => "Tiga Penyeberangan",
        Bab.Mimpi => "Batas Mimpi",
        Bab.Festival => "Festival Lentera",
        _ => "Langit Ketiga Puluh Tiga"
    };

    string PetunjukBab() => bab switch
    {
        Bab.Suzu => "Cari Suzu di Desa Manusia",
        Bab.Pilih => "Pilih benih di dekat Suzu",
        Bab.Kebun when benihLayu => "Minta benih baru kepada Suzu",
        Bab.Kebun => diTujuan?"E    Tanam sebelum musim berganti":"Bawa benih ke Taman Matahari",
        Bab.Sanzu => diTujuan?"Pilih penumpang pertama":"Pergi ke Sungai Sanzu",
        Bab.Mimpi => diTujuan?"Ikuti urutan nada dari kiri":"Susul "+rombongan[penumpang]+" di Alam Mimpi",
        Bab.Daichi => "Temui Daichi di Torifune",
        Bab.Bayang => diKuil?"Lawan Bayang di selatan":"Kembali ke Torifune",
        _ => "Jembatan aman. Jelajahi dunia."
    };

    void LanjutBab(Bab baru,string kalimat)
    {
        bab=baru;
        Simpan();
        BeriPesan(kalimat);
        pesanHingga=Time.time+6;
    }

    bool BenihSuzu(string nama)
    {
        if(!lanjutan || nama!="Suzu" || kodeKini!="02" || !(bab==Bab.Suzu || bab==Bab.Pilih || benihLayu)) return false;
        LanjutBab(Bab.Pilih,"@suzu_benih");
        return true;
    }

    bool Tanam()
    {
        if(!lanjutan || bab!=Bab.Kebun || kodeKini!="07") return false;
        if(benihLayu) { BeriPesan("Musim berganti. Ambil benih baru di desa."); return true; }
        if(berkuda) { BeriPesan("Turun dari Kage untuk menanam."); return true; }
        if((Posisi-wilayah.Awal).sqrMagnitude>36) { BeriPesan("Kembali ke pintu masuk taman dengan Home."); return true; }
        uang+=6;
        LanjutBab(Bab.Sanzu,"Tunas tumbuh. Tiga orang di Sungai Sanzu menunggu perahu terakhir.");
        Tumbuhkan();
        return true;
    }

    void PilihanBab(int tombol)
    {
        if(!memilih || tombol<0 || tombol>2) return;
        if(bab==Bab.Pilih)
        {
            if(tombol==2) return;
            bibit=tombol;
            musimBibit=musim;
            LanjutBab(Bab.Kebun,"@suzu_biji");
        }
        else if(bab==Bab.Sanzu)
        {
            penumpang=tombol;
            urutan=0;
            LanjutBab(Bab.Mimpi,KodeUcapan(rombongan[tombol],"mimpi"));
            TempatkanWarga();
        }
        else
        {
            if(!uji)
            {
                lonceng.volume=antarmuka.volume;
                lonceng.pitch=.75f+tombol*.25f;
                lonceng.Play();
            }
            if("JKL"[tombol]!=nada[penumpang][urutan])
            {
                urutan=0;
                BeriPesan("Gema terputus. Mulai lagi dari nada pertama.");
                return;
            }
            if(++urutan<3) return;
            sekutu=penumpang;
            urutan=0;
            LanjutBab(Bab.Daichi,KodeUcapan(rombongan[sekutu],"bangun"));
        }
    }

    AudioSource lonceng;
    void KendaliBab()
    {
        if(!memilih) return;
        if(Input.GetKeyDown(KeyCode.J)) PilihanBab(0);
        else if(Input.GetKeyDown(KeyCode.K)) PilihanBab(1);
        else if(Input.GetKeyDown(KeyCode.L)) PilihanBab(2);
    }

    void PilihanLayar()
    {
        if(!memilih) return;
        int jumlah=bab==Bab.Pilih?2:3;
        for(int i=0;i<jumlah;i++)
        {
            float x=640-100*jumlah+i*200;
            bool aktif=bab==Bab.Mimpi && i<urutan;
            int k=bab==Bab.Mimpi?nada[penumpang][i]-'J':i;
            string label=bab==Bab.Pilih?(i==0?"Menjulang":"Merumpun"):bab==Bab.Sanzu?rombongan[i]:k==0?"Rendah":k==1?"Tengah":"Tinggi";
            Gambar(new Rect(x,451,188,54),tinta);
            Gambar(new Rect(x,501,188,4),aktif?Color.green:emas);
            Gambar(new Rect(x+10,461,34,34),aktif?Color.green:emas,bulat);
            Tulis(x+20,464,"JKL"[k].ToString(),18,tinta,true);
            Tulis(x+53,465,label,17,gading,true);
        }
    }
}
