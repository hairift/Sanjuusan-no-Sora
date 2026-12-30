using System.Collections;
using System.IO;
using UnityEngine;

public partial class Perjalanan
{
    enum JejakHujan { Yui, Gunung, Lapor, Terbuka }
    JejakHujan jejakHujan;
    bool diGunung => kodeKini=="04" && kedaiBuka && jejakHujan==JejakHujan.Gunung;
    Vector3 tandaBatu => wilayah.Awal+Vector3.forward*4;
    bool dekatBatu => diGunung && (Posisi-tandaBatu).sqrMagnitude<5;
    bool jalurKuda => berkuda && jejakHujan==JejakHujan.Terbuka && (kodeKini=="02" || kodeKini=="04");
    string seberang => kodeKini=="02"?"04":"02";

    string TujuanHujan() => jejakHujan switch
    {
        JejakHujan.Yui => "Tanya Yui tentang jalur lama",
        JejakHujan.Gunung when !diGunung => "Pergi ke Gunung Youkai",
        JejakHujan.Gunung when musim!=1 => "C    Pilih musim hujan",
        JejakHujan.Gunung => "Periksa tanda di depan tangga",
        JejakHujan.Lapor => "Bawa salinan peta ke Yui",
        _ => "Jalur berkuda terbuka"
    };

    bool PesanYui()
    {
        if(jejakHujan==JejakHujan.Yui)
        {
            jejakHujan=JejakHujan.Gunung;
            Simpan();
            BeriPesan("@yui_hujan");
            return true;
        }
        if(jejakHujan!=JejakHujan.Lapor) return false;
        jejakHujan=JejakHujan.Terbuka;
        Simpan();
        BeriPesan("@yui_jalan");
        return true;
    }

    bool BacaBatu()
    {
        if(!dekatBatu) return false;
        if(berkuda) BeriPesan("Turun dari Kage untuk menyalin petanya.");
        else if(musim!=1) BeriPesan("Garis pada batu menghilang saat kering.");
        else
        {
            jejakHujan=JejakHujan.Lapor;
            Simpan();
            BeriPesan("Air mengisi alur batu. Kau menyalin jalur yang menuju desa.");
        }
        return true;
    }

    IEnumerator LintasiJalur()
    {
        if(!jalurKuda) yield break;
        string tujuan=seberang;
        if(!File.Exists(Wilayah.Jalur(tujuan))) { BeriPesan("Wilayah belum tersedia"); yield break; }
        yield return Kunjungi(tujuan);
        if(kodeKini==tujuan && !berkuda) Tunggangan();
    }

    void TampilkanHujan()
    {
        if(jalurKuda) Tulis(39,582,"H    Ke "+NamaWilayah(seberang),17,emas,true);
        if(!diGunung) return;
        var p=Titik(tandaBatu);
        Gambar(new Rect(p.x-8,p.y-8,16,16),emas,bulat);
        Gambar(new Rect(p.x-5,p.y-5,10,10),tinta,bulat);
        if(dekatBatu) Tulis(508,499,"E    Periksa batu",18,emas,true);
    }
}
