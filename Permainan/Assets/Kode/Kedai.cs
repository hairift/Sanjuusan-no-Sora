using UnityEngine;

public partial class Perjalanan
{
    enum Kiriman { Haru, Yui, Isamu, Pulang, Terbuka }
    Kiriman kiriman;
    int uang, teh;
    const int hargaTeh=3, batasTeh=5;
    bool kedaiBuka => kiriman==Kiriman.Terbuka;
    bool dekatHaru
    {
        get
        {
            if(kodeKini!="02" || !kedaiBuka || berkuda) return false;
            int i=WargaTerdekat();
            return i>=0 && warga[i].orang.name=="Haru";
        }
    }

    string TujuanKedai() => kiriman switch
    {
        Kiriman.Haru => "Temui Haru di Desa Manusia",
        Kiriman.Yui => "Tanya Yui di tepi kanal",
        Kiriman.Isamu => "Susul Isamu di Danau Berkabut",
        Kiriman.Pulang => "Bawa teh ke kedai Haru",
        _ => "Kedai Haru kembali buka"
    };

    bool Titipan(string nama)
    {
        if(!tuntas) return false;
        if(kedaiBuka && nama=="Yui") return PesanYui();
        string pesanKedai;
        switch(kiriman,nama)
        {
            case (Kiriman.Haru,"Haru"):
                kiriman=Kiriman.Yui;
                pesanKedai="@haru_pesanan";
                break;
            case (Kiriman.Yui,"Yui"):
                kiriman=Kiriman.Isamu;
                pesanKedai="@yui_bocor";
                break;
            case (Kiriman.Isamu,"Isamu"):
                kiriman=Kiriman.Pulang;
                pesanKedai="@isamu_peti";
                break;
            case (Kiriman.Pulang,"Haru"):
                kiriman=Kiriman.Terbuka;
                uang+=12;
                teh++;
                jam=17.5f;
                Bunyi("bong_001");
                pesanKedai="@haru_upah";
                break;
            case (Kiriman.Terbuka,"Haru"):
                BeriPesan(hargaKedai==2?"@haru_dua":"@haru_tiga");
                return true;
            default: return false;
        }
        Simpan();
        BeriPesan(pesanKedai);
        pesanHingga=Time.time+6;
        return true;
    }

    void BeliTeh()
    {
        if(!dekatHaru) return;
        if(teh>=batasTeh) { BeriPesan("Tempat teh penuh"); return; }
        if(uang<hargaKedai) { BeriPesan("Koin tidak cukup"); return; }
        uang-=hargaKedai;
        teh++;
        Simpan();
        BeriPesan("Teh hangat masuk ke bekal");
    }

    void MinumTeh()
    {
        if(!kedaiBuka) return;
        if(teh==0) { BeriPesan("Bekal teh habis"); return; }
        if(darah>=100 && tenaga>=100) { BeriPesan("Darah dan tenaga masih penuh"); return; }
        teh--;
        darah=Mathf.Min(darah+35,100);
        tenaga=100;
        Simpan();
        BeriPesan("Teh hangat memulihkan darah dan tenaga");
    }
}
