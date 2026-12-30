using UnityEngine;

public partial class Perjalanan
{
    static readonly Rect bingkaiPeta=new(50,88,840,560);
    readonly Color warnaTujuan=new(.3f,.93f,.87f);
    Texture2D denahBesar;
    Vector3? tujuanPribadi;
    float lebarDenah=60;

    void BukaDenahBesar()
    {
        Pindah(Layar.Denah);
        PotretDenah();
    }

    // Kamera kedua hanya menggambar saat peta dibuka atau skalanya berubah.
    void PotretDenah()
    {
        var kamera=new GameObject("Kamera denah").AddComponent<Camera>();
        kamera.enabled=false;
        kamera.orthographic=true;
        kamera.orthographicSize=lebarDenah/3;
        kamera.aspect=1.5f;
        kamera.clearFlags=CameraClearFlags.SolidColor;
        kamera.backgroundColor=new Color(.085f,.16f,.19f);
        kamera.transform.SetPositionAndRotation(Posisi+Vector3.up*24,Quaternion.Euler(90,0,0));
        kamera.nearClipPlane=21.3f;
        kamera.farClipPlane=55;
        kamera.allowHDR=false;
        kamera.allowMSAA=false;
        var lama=RenderTexture.active;
        var hasil=RenderTexture.GetTemporary(840,560,24);
        try
        {
            kamera.targetTexture=hasil;
            Shader.SetGlobalFloat("_TinggiPeta",Posisi.y);
            kamera.Render();
            RenderTexture.active=hasil;
            if(!denahBesar) denahBesar=new Texture2D(840,560,TextureFormat.RGB24,false);
            denahBesar.ReadPixels(new Rect(0,0,840,560),0,0);
            denahBesar.Apply(false);
        }
        finally
        {
            kamera.targetTexture=null;
            RenderTexture.active=lama;
            RenderTexture.ReleaseTemporary(hasil);
            Destroy(kamera.gameObject);
        }
    }

    Vector2 KeDenah(Vector3 titik)
    {
        var beda=titik-Posisi;
        return bingkaiPeta.center+new Vector2(beda.x,-beda.z)*(bingkaiPeta.width/lebarDenah);
    }

    void TandaiDenah(Vector2 piksel)
    {
        if(!bingkaiPeta.Contains(piksel)) return;
        var beda=(piksel-bingkaiPeta.center)*(lebarDenah/bingkaiPeta.width);
        tujuanPribadi=Posisi+new Vector3(beda.x,0,-beda.y);
        Bunyi("select_002");
    }

    void KendaliDenah()
    {
        if(Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.N))
        {
            Pindah(Layar.Dunia);
            return;
        }
        if(Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Delete)) tujuanPribadi=null;
        var gulir=Input.mouseScrollDelta.y;
        if(gulir==0) return;
        float baru=Mathf.Clamp(lebarDenah+(gulir<0?12:-12),24,96);
        if(baru==lebarDenah) return;
        lebarDenah=baru;
        PotretDenah();
    }

    void SimbolDenah(Vector3 asalTitik,Color warna,float diameter,bool diBatas=false)
    {
        var p=KeDenah(asalTitik);
        var jarak=p-bingkaiPeta.center;
        float rasio=Mathf.Max(Mathf.Abs(jarak.x)/408,Mathf.Abs(jarak.y)/268);
        if(rasio>1 && !diBatas) return;
        if(rasio>1) p=bingkaiPeta.center+jarak/rasio;
        float r=diameter*.5f;
        Gambar(new Rect(p.x-r-2,p.y-r-2,diameter+4,diameter+4),tinta,bulat);
        Gambar(new Rect(p.x-r,p.y-r,diameter,diameter),warna,bulat);
    }

    void PenandaPribadi()
    {
        if(!tujuanPribadi.HasValue) return;
        var titik=tujuanPribadi.Value;
        float jarak=Vector2.Distance(new Vector2(titik.x,titik.z),new Vector2(Posisi.x,Posisi.z));
        if(jarak<1.6f)
        {
            tujuanPribadi=null;
            return;
        }
        Penanda(titik,warnaTujuan);
        Gambar(new Rect(978,115,100,32),tinta);
        Tulis(989,117,$"{Mathf.CeilToInt(jarak)} m",17,warnaTujuan,true);
    }

    void TampilkanDenahBesar()
    {
        Gambar(new Rect(0,0,1280,720),new Color(.025f,.055f,.075f,.97f));
        Tulis(50,22,NamaWilayah(kodeKini),32,gading,true);
        Tulis(750,37,"UTARA",17,emas,true);
        for(int barisArah=0;barisArah<19;barisArah++)
        {
            var lebar=barisArah*.47f;
            Gambar(new Rect(848-lebar,37+barisArah,lebar+1,1.2f),emas);
            Gambar(new Rect(849,37+barisArah,lebar,1.2f),gading);
        }
        Gambar(new Rect(847,56,3,7),emas);
        Gambar(new Rect(48,86,844,564),emas);
        Gambar(bingkaiPeta,Color.white,denahBesar);
        if(!merekam && Event.current.type==EventType.MouseDown && Event.current.button==0)
            TandaiDenah(Event.current.mousePosition);
        for(int i=1;i<6;i++)
            Gambar(new Rect(50+140*i,88,1,560),new Color(1,1,1,.13f));
        for(int i=1;i<4;i++)
            Gambar(new Rect(50,88+140*i,840,1),new Color(1,1,1,.13f));
        foreach(var p in lintasan.pintu)
            if(Mathf.Abs(p.y-Posisi.y)<4) SimbolDenah(p,gading,5);
        foreach(var p in lintasan.gerbang) SimbolDenah(p.posisi,emas,13,true);
        foreach(var wargaKini in warga) SimbolDenah(wargaKini.orang.transform.position,Color.white,11);
        if(diKuil) SimbolDenah(penjaga.transform.position,Color.white,11);
        if(diKuil && lawan>0) SimbolDenah(musuh.transform.position,new Color(1,.27f,.19f),13);
        foreach(var musuhRonda in kawanan)
            if(musuhRonda.nyawa>0 && musuhRonda.orang)
                SimbolDenah(musuhRonda.orang.transform.position,new Color(1,.27f,.19f),13);
        if(kaoru.gameObject.activeSelf) SimbolDenah(kaoru.transform.position,Color.white,11);
        if(!berkuda) SimbolDenah(kuda.transform.position,new Color(.98f,.49f,.22f),12);
        if(tujuanPribadi.HasValue) SimbolDenah(tujuanPribadi.Value,warnaTujuan,15,true);
        SimbolDenah(Posisi,Color.white,18);
        SimbolDenah(Posisi,Color.black,9);
        SimbolDenah(Posisi+Pemain.transform.forward*lebarDenah*.015f,Color.white,5);
        Gambar(new Rect(65,594,172,42),tinta);
        Tulis(78,596,$"{lebarDenah/6:0} meter",15,gading,true);
        Gambar(new Rect(78,625,140,3),gading);
        Tulis(930,85,"Jalur keluar",25,emas,true);
        int baris=0;
        foreach(var pintu in lintasan.gerbang)
        {
            float jauh=Vector3.Distance(pintu.posisi,Posisi);
            Tulis(930,142+baris*36,NamaWilayah(pintu.tujuan),16,gading);
            Tulis(1174,142+baris*36,$"{jauh:0} m",15,emas,true);
            baris++;
        }
        if(baris==0) Tulis(930,142,"Gunakan atlas untuk berpindah",16,gading);
        Tulis(930,349,"Keterangan",18,emas,true);
        Gambar(new Rect(930,381,293,1),emas);
        void Keterangan(int y,Color warna,string judul,int ukuran)
        {
            Gambar(new Rect(933,y+13-ukuran*.5f,ukuran,ukuran),warna,bulat);
            Tulis(960,y,judul,16,gading);
        }
        Keterangan(389,emas,"Gerbang",13);
        Keterangan(422,Color.white,"Warga",11);
        Keterangan(455,gading,"Pintu terdekat",5);
        Keterangan(488,new Color(.98f,.49f,.22f),"Kage",12);
        Keterangan(521,warnaTujuan,"Tanda pribadi",15);
        Keterangan(554,new Color(1,.27f,.19f),"Lawan",13);
        if(Tombol(930,597,"Kembali")) Pindah(Layar.Dunia);
        Tulis(50,663,"Klik kiri    Tandai        Klik kanan    Hapus        Roda tetikus    Perbesar atau perkecil        N    Tutup",17,gading,true);
    }

    void UjiDenah()
    {
        var sasaran=Posisi+new Vector3(5,0,-7);
        TandaiDenah(KeDenah(sasaran));
        TandaiDenah(Vector2.zero);
        bool benar=tujuanPribadi.HasValue && Vector3.Distance(tujuanPribadi.Value,sasaran)<.01f;
        Debug.Log("UJI denah "+benar);
    }
}
