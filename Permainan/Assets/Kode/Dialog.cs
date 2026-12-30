using System.Collections.Generic;
using UnityEngine;

public partial class Perjalanan
{
    sealed class Ucapan
    {
        public string tokoh, terjemahan;
    }

    readonly Dictionary<string,Ucapan> naskah=new();
    AudioSource suaraDialog;
    float pengaturDialog, batasDialog, tingkatMusik=1;
    string terakhir, balasan, takrir;
    bool sedangBicara => takrir!=null;
    int jumlahDialog, gagalDialog;

    static string KodeUcapan(string nama,string bagian) =>
        "@"+nama.ToLowerInvariant()+"_"+bagian;

    void SiapkanDialog()
    {
        suaraDialog=gameObject.AddComponent<AudioSource>();
        suaraDialog.playOnAwake=false;
        suaraDialog.spatialBlend=0;
        suaraDialog.priority=16;
        pengaturDialog=PlayerPrefs.GetFloat("Dialog",.95f);
        foreach(var baris in Resources.Load<TextAsset>("Percakapan").text.Split('\n'))
        {
            if(string.IsNullOrWhiteSpace(baris)) continue;
            var data=baris.Trim().Split('|');
            if(data.Length!=4) throw new System.FormatException("Baris dialog tidak lengkap "+data[0]);
            naskah.Add(data[0],new Ucapan {tokoh=data[1],terjemahan=data[2]});
        }
    }

    readonly Queue<string> lanjutanKisah=new();
    string pencerita => terakhir switch
    {
        "yui_batu" => "yui",
        "suzu_kebun" => "suzu",
        "mio_lonceng" => "mio",
        _ => null
    };

    void PilihKisah(bool arah)
    {
        if(!sedangBicara || pencerita==null) return;
        string bagian=arah?"_arah":"_asal";
        string jawaban=pencerita+bagian;
        Ucapkan((aktif==0?"ren":"aya")+bagian);
        lanjutanKisah.Enqueue(jawaban);
        lanjutanKisah.Enqueue(jawaban+"2");
    }

    void Ucapkan(string kode,bool sambung=true)
    {
        if(sambung) lanjutanKisah.Clear();
        if(!naskah.TryGetValue(kode,out var kalimat))
        {
            gagalDialog++;
            Debug.LogError("Ucapan belum terdaftar "+kode);
            return;
        }
        suaraDialog.Stop();
        suaraDialog.clip=Resources.Load<AudioClip>("SulihSuara/"+kode);
        if(!suaraDialog.clip)
        {
            gagalDialog++;
            Debug.LogError("Suara belum tersedia "+kode);
        }
        terakhir=kode;
        takrir=kalimat.terjemahan;
        if(kode=="daichi_asah") takrir+="   "+perlengkapan[senjata].nama+"   "+Daya(senjata);
        balasan=sambung ? kode switch
        {
            "daichi_selatan" => aktif==0?"ren_jawab":"aya_jawab",
            "mio_hilang" => aktif==0?"ren_janji":"aya_janji",
            _ => null
        } : null;
        float durasi=suaraDialog.clip?suaraDialog.clip.length:0;
        batasDialog=Time.time+Mathf.Max(durasi+.22f,2.4f,takrir.Length/17f);
        if(pencerita!=null) batasDialog+=5;
        pesan="";
        pesanHingga=0;
        jumlahDialog++;
        if(!uji && suaraDialog.clip) suaraDialog.Play();
    }

    void HentikanDialog()
    {
        suaraDialog.Stop();
        suaraDialog.clip=null;
        takrir=balasan=null;
        lanjutanKisah.Clear();
    }

    void AlihDialog(Layar baru)
    {
        if(baru==Layar.Menu || baru==Layar.Memuat)
        {
            HentikanDialog();
            terakhir=null;
            tingkatMusik=1;
            akhirAncaman=bauran=0;
            tempur.Stop();
            BaurkanLagu();
        }
        else if(baru==Layar.Dunia && sedangBicara && !uji) suaraDialog.UnPause();
        else if(layar==Layar.Dunia && baru!=Layar.Dunia) suaraDialog.Pause();
    }

    void PerbaruiDialog()
    {
        if(sedangBicara && Time.time>=batasDialog && (uji || !suaraDialog.isPlaying))
        {
            if(balasan!=null) Ucapkan(balasan,false);
            else if(lanjutanKisah.Count>0) Ucapkan(lanjutanKisah.Dequeue(),false);
            else HentikanDialog();
        }
        bool terdengar=sedangBicara && pengaturDialog>.01f;
        tingkatMusik=Mathf.MoveTowards(tingkatMusik,terdengar?.38f:1,Time.deltaTime*(terdengar?5:1.4f));
        BaurkanLagu();
    }

    void BarisTakrir(string isi,int y,int ukuran,Color warna,bool tebal)
    {
        if(!biasa) biasa=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var gaya=tebal?FontStyle.Bold:FontStyle.Normal;
        biasa.RequestCharactersInTexture(isi,ukuran,gaya);
        int lebar=0;
        foreach(char hurufTeks in isi)
            if(biasa.GetCharacterInfo(hurufTeks,out var rincian,ukuran,gaya)) lebar+=rincian.advance;
        Tulis(638-lebar*.5f,y,isi,ukuran,warna,tebal);
    }

    void TampilkanTakrir()
    {
        int pisah=takrir.Length>62?takrir.LastIndexOf(' ',takrir.Length/2+5):-1;
        int atas=pisah>0?554:580;
        Gambar(new Rect(151,atas,978,674-atas),new Color(.025f,.042f,.065f,.88f));
        Gambar(new Rect(563,atas,154,2),emas);
        BarisTakrir(naskah[terakhir].tokoh,atas+7,18,emas,true);
        BarisTakrir(pisah>0?takrir.Substring(0,pisah):takrir,atas+36,23,gading,false);
        if(pisah>0) BarisTakrir(takrir.Substring(pisah+1),atas+64,23,gading,false);
        if(pencerita!=null)
        {
            Gambar(new Rect(420,atas-40,440,36),new Color(.04f,.09f,.11f,.94f));
            Tulis(448,atas-34,"Z   Tanya arah",18,emas,true);
            Tulis(635,atas-34,"X   Dengarkan kisah",18,gading,true);
        }
        if(terakhir=="haru_dua" || terakhir=="haru_tiga") Tulis(976,atas+7,"B   Beli teh",15,emas,true);
    }
}
