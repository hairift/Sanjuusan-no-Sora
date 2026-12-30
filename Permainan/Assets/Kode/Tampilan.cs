using System.IO;
using System.Linq;
using UnityEngine;

public partial class Perjalanan
{
    Texture2D gradasi,bulat,latar;
    GUIStyle huruf;
    Font kaligrafi;
    Vector2 penunjuk;
    int pilihan,foto;
    Layar asal=Layar.Menu;
    string[] galeri;
    readonly Color emas=new Color(1,.81f,.43f);
    readonly Color tinta=new Color(.025f,.06f,.09f,.89f);
    readonly Color gading=new Color(.97f,.95f,.86f);
    readonly string[] menu={"Lanjutkan","Permainan Baru","Galeri","Pengaturan","Kredit","Keluar"};
    readonly string[] jeda={"Kembali","Simpan","Pengaturan","Menu Utama"};
    readonly string[] tujuan={"Temui Daichi di jembatan","Kalahkan perampok di selatan","Kembali kepada Daichi","Kuil kembali aman"};

    void SiapkanTampilan()
    {
        kaligrafi=Resources.Load<Font>("Kaligrafi");
        galeri=Enumerable.Range(1,17).Where(i=>i!=11 && i!=12).Select(i=>i.ToString("00"))
            .Concat(Enumerable.Range(11,17).Select(i=>"W"+i)).Append("basin").ToArray();
        latar=Resources.Load<Texture2D>("Galeri/01");
        gradasi=new Texture2D(256,1);
        gradasi.wrapMode=TextureWrapMode.Clamp;
        for(int i=0;i<256;i++) gradasi.SetPixel(i,0,new Color(1,1,1,1-Mathf.SmoothStep(0,1,i/255f)));
        gradasi.Apply();
        bulat=new Texture2D(128,128);
        for(int y=0;y<128;y++) for(int x=0;x<128;x++)
            bulat.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(63.9f-Vector2.Distance(new Vector2(x,y),Vector2.one*63.5f))));
        bulat.Apply();
    }

    void KendaliMenu()
    {
        if(layar==Layar.Memuat) return;
        if(layar==Layar.Denah) { KendaliDenah(); return; }
        if(layar==Layar.Bekal)
        {
            if(Input.GetKeyDown(KeyCode.I)||Input.GetKeyDown(KeyCode.Escape)) Pindah(Layar.Dunia);
            return;
        }
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if(layar==Layar.Jeda) Pindah(Layar.Dunia);
            else if(layar!=Layar.Menu) Pindah(asal);
            return;
        }
        if(layar==Layar.Galeri)
        {
            if(Input.GetKeyDown(KeyCode.R) && asal==Layar.Dunia) { TandaiRute(galeri[foto]); return; }
            if(Input.GetKeyDown(KeyCode.M)&&asal==Layar.Dunia) Pindah(asal);
            if(Input.GetKeyDown(KeyCode.RightArrow)) Geser(1);
            if(Input.GetKeyDown(KeyCode.LeftArrow)) Geser(-1);
            if(Input.GetKeyDown(KeyCode.Return)&&asal==Layar.Dunia) StartCoroutine(Kunjungi(galeri[foto]));
            return;
        }
        if(layar!=Layar.Menu && layar!=Layar.Jeda) return;
        int n=layar==Layar.Jeda?jeda.Length:menu.Length;
        int arah=Input.GetKeyDown(KeyCode.UpArrow)?-1:Input.GetKeyDown(KeyCode.DownArrow)?1:0;
        pilihan=(pilihan+n+arah)%n;
        if(layar==Layar.Menu && pilihan==0 && !AdaSimpanan) pilihan=arah<0?n-1:1;
        if(arah!=0) Bunyi("select_002");
        if(Input.GetKeyDown(KeyCode.Return)) Buka(pilihan);
    }

    void Geser(int arah)
    {
        // Atlas hanya menawarkan tujuan terpasang. Galeri tetap menampilkan semua gambar.
        for(int i=0;i<galeri.Length;i++)
        {
            foto=(foto+arah+galeri.Length)%galeri.Length;
            if(asal!=Layar.Dunia || File.Exists(Wilayah.Jalur(galeri[foto]))) break;
        }
        Bunyi("select_002");
    }

    void Buka(int nomor)
    {
        asal=layar;
        if(layar==Layar.Jeda)
        {
            if(nomor==0) Pindah(Layar.Dunia);
            if(nomor==1) {Simpan();Pindah(Layar.Dunia);}
            if(nomor==2) Pindah(Layar.Pengaturan);
            if(nomor==3) {Simpan();StartCoroutine(BukaJudul());}
            return;
        }
        switch(nomor)
        {
            case 0: if(AdaSimpanan) StartCoroutine(Mulai(true));break;
            case 1: StartCoroutine(Mulai(false));break;
            case 2: Pindah(Layar.Galeri);break;
            case 3: Pindah(Layar.Pengaturan);break;
            case 4: Pindah(Layar.Kredit);break;
            case 5: Application.Quit();break;
        }
    }

    void Gambar(Rect r,Color c,Texture tekstur=null)
    {
        if(merekam) { CetakGambar(r,tekstur,c); return; }
        GUI.color=c;
        GUI.DrawTexture(r,tekstur?tekstur:Texture2D.whiteTexture);
        GUI.color=Color.white;
    }

    void Tulis(float x,float y,string teks,int ukuran,Color c,bool tebal=false)
    {
        if(merekam) { CetakTeks(x,y,teks,ukuran,c,tebal); return; }
        huruf.fontSize=ukuran;
        huruf.fontStyle=tebal?FontStyle.Bold:FontStyle.Normal;
        var kotak=new Rect(x,y,1160,ukuran*1.7f);
        huruf.normal.textColor=new Color(0,0,0,.72f);
        GUI.Label(new Rect(x+1,y+2,kotak.width,kotak.height),teks,huruf);
        huruf.normal.textColor=c;
        GUI.Label(kotak,teks,huruf);
    }

    bool Tombol(float x,float y,string isi)
    {
        if(merekam) { Tulis(x,y,isi,21,gading,true); return false; }
        var r=new Rect(x,y,184,42);
        Tulis(x,y,isi,21,r.Contains(Event.current.mousePosition)?emas:gading,true);
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }

    void OnGUI()
    {
        if(memeriksaSuara) return;
        huruf??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleLeft};
        GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));
        GambarLayar();
    }

    float Penggeser(Rect posisi,float nilai)
    {
        if(!merekam) return GUI.HorizontalSlider(posisi,nilai,0,1);
        Gambar(new Rect(posisi.x,posisi.y+5,posisi.width,5),tinta);
        Gambar(new Rect(posisi.x,posisi.y+5,posisi.width*nilai,5),emas);
        Gambar(new Rect(posisi.x+nilai*posisi.width-5,posisi.y,12,15),gading);
        return nilai;
    }

    void GambarLayar()
    {
        if(layar==Layar.Denah){TampilkanDenahBesar();return;}
        if(layar==Layar.Bekal){Bekal();return;}
        if(layar==Layar.Dunia){Hud();return;}
        if(layar==Layar.Galeri){Galeri();return;}
        float t=Time.unscaledTime;
        if(layar!=Layar.Jeda)
        {
            if(!judulAktif || !tubuh) GUI.DrawTexture(new Rect(-38+Mathf.Sin(t*.1f)*26,-18,1356,756),latar,ScaleMode.ScaleAndCrop);
            Gambar(new Rect(0,0,1280,720),new Color(.04f,.13f,.23f,.26f));
        }
        Gambar(new Rect(0,0,870,720),new Color(.016f,.045f,.082f,.99f),gradasi);
        for(int i=0;i<35;i++)
        {
            float x=(i*157+t*18+23*Mathf.Sin(t+i))%1280;
            float y=(i*257+t*(10+i%9))%720;
            Gambar(new Rect(x,y,4+i%5,3),new Color(1,.8f,.74f,.48f),bulat);
        }
        Gambar(new Rect(82,73,93,93),new Color(.84f,.19f,.12f,.93f),bulat);
        if(merekam) judulJepang=true; else huruf.font=kaligrafi;
        Tulis(89,48,"三十三の空",81,gading);
        if(merekam) judulJepang=false; else huruf.font=null;
        Tulis(87,167,"S A N J U U S A N     N O     S O R A",18,emas,true);
        Gambar(new Rect(83,211,410,2),emas,gradasi);
        if(layar==Layar.Memuat){Tulis(82,515,"Menyiapkan wilayah…",22,gading);return;}
        if(layar==Layar.Kredit)
        {
            Tulis(84,253,"Muhammad Arif Triyana",24,emas,true);
            Tulis(84,305,"Dunia     Chaotic Pendulum  ·  Gensokyo 3D",18,gading);
            Tulis(84,340,"Karya asal     ZUN  ·  Touhou Project",18,gading);
            Tulis(84,375,"Tokoh dan senjata     Mint",18,gading);
            Tulis(84,410,"Audio     PeriTune, Kenney, Mito551, artisticdude, Wildfire Games",18,gading);
            Tulis(84,445,"Kaligrafi     Yuji Syuku",18,gading);
            Tulis(84,478,"Sulih suara Jepang     VOICEVOX Nemo",18,gading);
            Tulis(84,515,"Karya penggemar independen",17,emas);
            if(Tombol(84,559,"Kembali")) Pindah(asal);
            return;
        }
        if(layar==Layar.Pengaturan)
        {
            Tulis(84,245,"Volume musik",21,gading);
            pengaturMusik=Penggeser(new Rect(85,298,290,24),pengaturMusik);
            Tulis(84,332,"Volume efek",21,gading);
            pengaturEfek=Penggeser(new Rect(85,385,290,24),pengaturEfek);
            Tulis(84,411,"Volume dialog",21,gading);
            pengaturDialog=Penggeser(new Rect(85,456,290,24),pengaturDialog);
            TerapkanVolume();
            if(Tombol(84,491,Screen.fullScreen?"Mode jendela":"Layar penuh")) Screen.fullScreen=!Screen.fullScreen;
            if(Tombol(311,491,bayangan?"Bayangan aktif":"Bayangan mati")) AturBayangan(!bayangan);
            if(Tombol(84,551,"Kembali")) Pindah(asal);
            return;
        }
        var baris=layar==Layar.Menu?menu:jeda;
        for(int i=0;i<baris.Length;i++)
        {
            int y=268+i*49;
            Rect r=new Rect(70,y,301,45);
            bool mati=layar==Layar.Menu && i==0 && !AdaSimpanan;
            if(!merekam && !mati && r.Contains(Event.current.mousePosition) && penunjuk!=Event.current.mousePosition) pilihan=i;
            bool sorot=pilihan==i&&!mati;
            if(sorot)
            {
                Gambar(r,new Color(.58f,.26f,.08f,.57f),gradasi);
                Gambar(new Rect(71,y+5,3,33),emas);
            }
            Tulis(sorot?104:85,y,baris[i],23,mati?Color.gray:sorot?emas:gading,sorot);
            if(!merekam&&!mati&&GUI.Button(r,GUIContent.none,GUIStyle.none)) {Buka(i);return;}
        }
        if(!merekam) penunjuk=Event.current.mousePosition;
        Tulis(84,652,$"TORIFUNE     {Application.version}     PRATINJAU",13,gading,true);
        Tulis(1000,652,"Enter   Pilih       Esc   Kembali",15,gading);
    }

    static string NamaWilayah(string kode) => kode switch
    {
        "01"=>"Kuil Hakurei", "02"=>"Desa Manusia", "03"=>"Danau Berkabut",
        "04"=>"Gunung Youkai", "05"=>"Hutan Sihir", "06"=>"Hutan Bambu",
        "07"=>"Taman Matahari", "08"=>"Kuil Myouren", "09"=>"Neraka Lama",
        "10"=>"Alam Arwah", "basin"=>"Chozubachi Hutan", "13"=>"Kaki Gunung Timur",
        "14"=>"Hutan Barat", "15"=>"Ladang Selatan", "16"=>"Lorong Bawah Tanah",
        "17"=>"Jalan Kuil", "W11"=>"Istana Jarum", "W12"=>"Sungai Sanzu",
        "W13"=>"Negeri Langit", "W14"=>"Alam Pertapa", "W15"=>"Alam Binatang",
        "W16"=>"Ibu Kota Bulan", "W17"=>"Alam Mimpi", "W18"=>"Pintu Tersembunyi",
        "W19"=>"Makai dan Hokkai", "W20"=>"Kediaman Yakumo", "W21"=>"Dunia Luar",
        "W22"=>"Torifune", "W23"=>"Taman Roh", "W24"=>"Alam Fantasi",
        "W25"=>"Negeri Timur", "W26"=>"Pandemonium", "W27"=>"Neraka Kuno",
        _=>"Wilayah "+kode
    };

    void Galeri()
    {
        string kode=galeri[foto];
        var gambar=Resources.Load<Texture2D>("Galeri/"+kode);
        if(merekam) Gambar(new Rect(0,0,1280,720),Color.white,gambar);
        else GUI.DrawTexture(new Rect(0,0,1280,720),gambar,ScaleMode.ScaleAndCrop);
        Gambar(new Rect(0,630,1280,90),tinta);
        string judul=kode==WilayahMisi()?"TUJUAN MISI":"ATLAS";
        Tulis(48,642,asal==Layar.Dunia?judul:"GALERI GENSOKYO 3D",13,emas,true);
        Tulis(48,661,NamaWilayah(kode),22,gading,true);
        if(asal==Layar.Dunia)
        {
            if(File.Exists(Wilayah.Jalur(kode)))
            {
                PilihanRute(kode);
                if(Tombol(390,652,kode==kodeKini?"Di sini":"Kunjungi")) StartCoroutine(Kunjungi(kode));
            }
            else Tulis(390,652,"Belum terpasang",18,emas);
        }
        if(Tombol(650,652,"Sebelumnya")) Geser(-1);
        if(Tombol(860,652,"Berikutnya")) Geser(1);
        if(Tombol(1090,652,"Kembali")) Pindah(asal);
    }
}
