using UnityEngine;

public partial class Perjalanan
{
    const int kekuatanBayang=260;
    bool bos => lanjutan && bab==Bab.Bayang && diKuil;
    float hantam, ancaman;
    bool bantuan;
    bool murka => nyawaPerampok<=kekuatanBayang/2;

    void AturBayang()
    {
        hantam=0;
        ancaman=Time.time+2;
        bantuan=false;
        perampok.transform.localScale=Vector3.one*(bos?1.32f:1);
        perampok.Rona(bos?new Color(.65f,.49f,1.35f):Color.white);
        if(!bos) return;
        perampok.transform.position=new Vector3(0,.05f,-7);
        perampok.gameObject.SetActive(true);
        perampok.Main("Diam");
        balas=Time.time+1;
    }

    bool JagaJembatan()
    {
        if(!lanjutan) return false;
        if(bab==Bab.Festival)
        {
            BeriPesan("@daichi_lampion_"+rombongan[sekutu].ToLowerInvariant());
            return true;
        }
        if(bab!=Bab.Daichi) return false;
        nyawaPerampok=kekuatanBayang;
        darah=100;
        tenaga=100;
        LanjutBab(Bab.Bayang,"@daichi_bayang");
        AturBayang();
        TempatkanWarga();
        return true;
    }

    void Festival()
    {
        hantam=0;
        jam=17.85f;
        UbahMusim(0);
        uang+=30;
        darah=100;
        tenaga=100;
        perampok.gameObject.SetActive(false);
        LanjutBab(Bab.Festival,KodeUcapan(rombongan[sekutu],"langit"));
        TempatkanWarga();
        Tumbuhkan();
        Bunyi("bong_001");
    }

    bool SeranganBayang()
    {
        if(!bos) return false;
        if(!bantuan && darah<=45 && sekutu==0)
        {
            bantuan=true;
            darah+=35;
            BeriPesan("@mio_tolong");
        }
        if(hantam>0)
        {
            if(Time.time<hantam) return true;
            hantam=0;
            ancaman=Time.time+(murka?2.9f:4.5f);
            musuh.Main("Tebas",false);
            Ayun(true,musuh.transform.position);
            if(Jarak(musuh)<3.8f)
            {
                Bentur(Posisi);
                TerimaLuka(Input.GetMouseButton(1) && tenaga>0?6:murka?36:26);
            }
            balas=Time.time+.8f;
            return true;
        }
        if(Time.time<ancaman || Jarak(musuh)>4.2f) return false;
        hantam=Time.time+(murka?.92f:1.32f);
        musuh.Main("Jurus",false);
        return true;
    }

    void TerimaLuka(int nilai)
    {
        darah-=bos && sekutu==2?Mathf.Max(1,nilai-4):nilai;
        if(darah>0) return;
        if(latihan) { AkhiriLatihan(false); return; }
        darah=100;
        Tempatkan(pulang);
        if(bos)
        {
            nyawaPerampok=kekuatanBayang;
            AturBayang();
        }
        balas=Time.time+2;
        BeriPesan("Kamu tersadar di "+NamaWilayah(kodeKini));
    }

    void TandaBayang()
    {
        if(!bos) return;
        Tulis(516,33,murka?"BAYANG    Amarah":"BAYANG",20,emas,true);
        if(hantam<=0) return;
        float luas=280*Mathf.Clamp01((hantam-Time.time)/(murka?.92f:1.32f));
        Gambar(new Rect(500,427,280,7),tinta);
        Gambar(new Rect(640-luas*.5f,427,luas,7),new Color(1,.23f,.16f));
        Tulis(514,384,"Menjauh atau tangkis!",21,gading,true);
    }
}
