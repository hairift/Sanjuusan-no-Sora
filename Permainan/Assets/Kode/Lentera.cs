using UnityEngine;

public partial class Perjalanan
{
    enum Jejak { Mio, Isamu, Suzu, Kaoru, Duel, Damai, Menang }
    Jejak jejak;
    Tokoh perampok, kaoru;
    int nyawaPerampok = 100, nyawaKaoru = 100;

    bool latihan;
    bool tuntas => jejak==Jejak.Damai || jejak==Jejak.Menang;
    bool diBambu => kodeKini == "06";
    bool adaTantangan => diBambu && tahap == Tahap.Selesai &&
        (jejak == Jejak.Kaoru || jejak == Jejak.Duel);
    bool sedangBertarung => diKuil ? bos || tahap == Tahap.Lawan : diBambu && (latihan || (adaTantangan && jejak == Jejak.Duel));
    Tokoh musuh => diKuil ? perampok : kaoru;
    int lawan
    {
        get => diKuil ? nyawaPerampok : nyawaKaoru;
        set { if (diKuil) nyawaPerampok = value; else nyawaKaoru = value; }
    }

    string WilayahMisi() => ronda==Ronda.Jalan ? "17" : ronda==Ronda.Lapor ? "W22" : tahap != Tahap.Selesai ? "W22" : jejak switch
    {
        Jejak.Mio => "01",
        Jejak.Isamu => "03",
        Jejak.Suzu => "02",
        Jejak.Kaoru or Jejak.Duel => "06",
        _ => kiriman switch { Kiriman.Isamu => "03", Kiriman.Terbuka => jejakHujan switch
        {
            JejakHujan.Gunung => "04", JejakHujan.Terbuka => TujuanBab(), _ => "02"
        }, _ => "02" }
    };

    string TujuanLentera() => jejak switch
    {
        Jejak.Mio => "Temui Mio di Kuil Hakurei",
        Jejak.Isamu => "Cari Isamu di Danau Berkabut",
        Jejak.Suzu => "Temui Suzu di Desa Manusia",
        Jejak.Kaoru => "Temui Kaoru di Hutan Bambu",
        Jejak.Duel => "Kalahkan Kaoru",
        Jejak.Damai => "Damai   Tenaga pulih lebih cepat",
        _ => "Menang   Jurus lebih kuat"
    };

    void LanjutkanJejak(Jejak berikut, string kalimat)
    {
        jejak = berikut;
        if (jejak == Jejak.Damai || jejak == Jejak.Menang)
        {
            darah = 100;
            tenaga = 100;
            Bunyi("bong_001");
        }
        Simpan();
        BeriPesan(kalimat);
        pesanHingga = Time.time + 6;
    }

    bool Petunjuk(string nama)
    {
        if (tahap != Tahap.Selesai) return false;
        if(tuntas) return BenihSuzu(nama) || Titipan(nama);
        switch (jejak, nama)
        {
            case (Jejak.Mio, "Mio"):
                LanjutkanJejak(Jejak.Isamu, "@mio_hilang");
                return true;
            case (Jejak.Isamu, "Isamu"):
                LanjutkanJejak(Jejak.Suzu, "@isamu_pita");
                return true;
            case (Jejak.Suzu, "Suzu"):
                LanjutkanJejak(Jejak.Kaoru, "@suzu_surat");
                return true;
            default: return false;
        }
    }

    void TempatkanKaoru()
    {
        latihan=false;
        kaoru.gameObject.SetActive(adaTantangan || (diBambu && tuntas));
        if (!kaoru.gameObject.activeSelf) return;
        var titik = CariPijakan(wilayah.Awal + Vector3.forward * 2.25f);
        kaoru.transform.position = titik - Vector3.up*.1f;
        kaoru.transform.forward = Vector3.back;
        kaoru.Main("Diam");
        balas = Time.time + 1;
    }

    void MulaiLatihan()
    {
        if(!diBambu || !tuntas || latihan || berkuda || Jarak(kaoru)>2.8f) return;
        nyawaKaoru=100;
        latihan=true;
        kaoru.Main("Diam");
        balas=Time.time+1;
        BeriPesan("@kaoru_latihan");
    }

    void AkhiriLatihan(bool menang)
    {
        latihan=false;
        darah=100;
        nyawaKaoru=100;
        kaoru.Main("Diam");
        if(menang && kedaiBuka)
        {
            uang+=3;
            Simpan();
            BeriPesan("@kaoru_menang");
            return;
        }
        BeriPesan(menang?"@kaoru_kalah":"@kaoru_rehat");
    }

    bool BerikanSurat()
    {
        if (!diBambu || !kaoru.gameObject.activeSelf || Jarak(kaoru)>2.8f) return false;
        if (jejak == Jejak.Kaoru)
            LanjutkanJejak(Jejak.Damai, "@kaoru_damai");
        else if (tuntas && !latihan) BeriPesan("@kaoru_jumpa");
        else return false;
        return true;
    }
}
