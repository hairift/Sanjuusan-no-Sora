using System.Collections;
using System.IO;
using UnityEngine;

public partial class Perjalanan : MonoBehaviour
{
    enum Layar { Menu, Memuat, Dunia, Jeda, Galeri, Pengaturan, Kredit, Bekal, Denah }
    enum Tahap { Temui, Lawan, Kembali, Selesai }
    Layar layar;
    Tahap tahap;
    Wilayah wilayah;
    Camera mata;
    CharacterController tubuh;
    Tokoh[] tokoh;
    Tokoh penjaga;
    AudioSource musik;
    int aktif, darah=100;
    float tenaga=100, putar, miring=10, jatuh, jarak=4.8f, serang, balas, tunggu, pesanHingga;
    string pesan="";
    bool uji;
    Vector3 pulang,pijakanTerakhir;
    Tokoh Pemain => tokoh[aktif];
    Vector3 Posisi => tubuh.transform.position;
    float Jarak(Tokoh sasaran) => Vector3.Distance(Posisi,sasaran.transform.position);

    void Awake()
    {
        uji=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-uji")>=0;
        Time.maximumDeltaTime=.08f; QualitySettings.vSyncCount=0;
        Application.targetFrameRate=30;
        mata=new GameObject("Kamera").AddComponent<Camera>();
        mata.clearFlags=CameraClearFlags.SolidColor;
        mata.backgroundColor=new Color(.45f,.62f,.67f);
        mata.nearClipPlane=.04f;
        mata.farClipPlane=175;
        mata.fieldOfView=58;
        mata.gameObject.AddComponent<AudioListener>();
        musik=gameObject.AddComponent<AudioSource>();
        musik.clip=Resources.Load<AudioClip>("Otogi4");
        musik.loop=true;
        SiapkanDialog();
        SiapkanSuara();
        lonceng=gameObject.AddComponent<AudioSource>();
        lonceng.clip=Resources.Load<AudioClip>("bong_001");
        if(musik.clip) musik.Play();
        SiapkanTampilan();
        SiapkanCahaya();
        bool layarSaja=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-uji-layar")>=0;
        uji|=layarSaja;
        bool dengar=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-uji-dengar")>=0;
        Application.runInBackground=uji || dengar;
        if(dengar)
        {
            StartCoroutine(DengarLangkah());
            return;
        }
        Debug.Log("Mulai, uji="+uji);
        if(layarSaja) StartCoroutine(PeriksaLayar());
        else if(uji)
        {
            sasaranUji=new RenderTexture(1024,576,24);
            mata.targetTexture=sasaranUji;
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-uji-gerbang")>=0)
                StartCoroutine(UjiGerbang());
            else if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-uji-kekang")>=0)
                StartCoroutine(UjiKekang());
            else StartCoroutine(Pengujian());
        }
        else StartCoroutine(BukaJudul());
    }

    void Bunyi(string nama)
    {
        if(uji) return;
        var efek=Resources.Load<AudioClip>(nama);
        if(efek) antarmuka.PlayOneShot(efek,.65f);
    }

    void Pindah(Layar baru)
    {
        if(layar==Layar.Pengaturan && !uji && !UjiJendela)
        {
            PlayerPrefs.SetFloat("Musik",pengaturMusik*pengaturMusik);
            PlayerPrefs.SetFloat("Dialog",pengaturDialog);
            PlayerPrefs.SetFloat("Efek",pengaturEfek);
            PlayerPrefs.SetInt("Bayangan",bayangan?1:0);
            PlayerPrefs.Save();
        }
        Bunyi("click_003");
        if(layar==Layar.Dunia && baru!=Layar.Dunia)
        {
            rintik.Stop();
            suasana.Stop();
        }
        AlihDialog(baru);
        layar=baru;
        bool bermain=baru==Layar.Dunia;
        Cursor.lockState=bermain&&!uji?CursorLockMode.Locked:CursorLockMode.None;
        Cursor.visible=!bermain;
        Time.timeScale=bermain||baru==Layar.Memuat?1:0;
        pilihan=0;
    }

    IEnumerator Mulai(bool lanjut)
    {
        BatalkanPramuat();
        Pindah(Layar.Memuat);
        if(wilayah && !diKuil) yield return Kunjungi("W22");
        if(!wilayah)
        {
            wilayah=new GameObject("Torifune").AddComponent<Wilayah>();
            yield return wilayah.Muat("W22");
            tubuh=new GameObject("Pengelana").AddComponent<CharacterController>();
            tubuh.radius=.29f;
            tubuh.height=1.72f;
            tubuh.center=Vector3.up*.89f;
            tubuh.stepOffset=.34f;
            tokoh=new[]{Tokoh.Pasang("Ren",Vector3.zero),Tokoh.Pasang("Aya",Vector3.zero)};
            foreach(var anak in tokoh) anak.transform.SetParent(tubuh.transform,false);
            penjaga=Tokoh.Pasang("Daichi",new Vector3(.87f,.03f,6));
            penjaga.transform.rotation=Quaternion.Euler(0,180,0);
            kaoru=Tokoh.Pasang("Kaoru",Vector3.zero);
            kaoru.gameObject.SetActive(false);
            perampok=Tokoh.Pasang("Perampok",new Vector3(0,.03f,-9));
            kuda=Tokoh.Pasang("Kage",Vector3.zero);
            SiapkanSenjata();
            SiapkanIkon();
            AturCuaca();
        }
        if(berkuda) Tunggangan();
        kuda.transform.position=new Vector3(-.95f,.03f,-.72f);
        pulang=new Vector3(0,.12f,1);
        var rekaman=lanjut?BacaSimpanan():null;
        bantuanKendali=false;
        akhirBantuan=Time.time+12;
        tujuanRute=rekaman?.tujuanRute;
        tahap=(Tahap)(rekaman?.tahap??0);
        nyawaPerampok=rekaman?.lawan??100;
        jejak=(Jejak)Mathf.Clamp(rekaman?.jejak??0,0,(int)Jejak.Menang);
        kiriman=tuntas?(Kiriman)Mathf.Clamp(rekaman.kiriman,0,(int)Kiriman.Terbuka):Kiriman.Haru;
        jejakHujan=kedaiBuka?(JejakHujan)Mathf.Clamp(rekaman.jejakHujan,0,(int)JejakHujan.Terbuka):JejakHujan.Yui;
        bab=lanjutan?(Bab)Mathf.Clamp(rekaman.bab,0,(int)Bab.Festival):Bab.Suzu;
        bibit=Mathf.Clamp(rekaman?.bibit??0,0,1);
        musimBibit=rekaman?.musimBibit??0;
        penumpang=Mathf.Clamp(rekaman?.penumpang??0,0,2);
        sekutu=Mathf.Clamp(rekaman?.sekutu??0,0,2);
        urutan=0;
        hari=Mathf.Max(1,rekaman?.hari??1);
        ronda=bab==Bab.Festival?(Ronda)Mathf.Clamp(rekaman?.ronda??0,0,(int)Ronda.Selesai):Ronda.Belum;
        hariTitipan=rekaman?.hariTitipan??0;
        budi=rekaman?.budi??0;
        bawaPaket=rekaman?.bawaPaket??false;
        tingkat=rekaman?.tingkat?.Length==8?rekaman.tingkat:new int[8];
        for(int i=0;i<tingkat.Length;i++) tingkat[i]=Mathf.Clamp(tingkat[i],0,3);
        uang=kedaiBuka?Mathf.Max(0,rekaman.uang):0;
        teh=kedaiBuka?Mathf.Clamp(rekaman.teh,0,batasTeh):0;
        nyawaKaoru=jejak==Jejak.Duel ? Mathf.Clamp(rekaman.nyawaKaoru,1,100) : 100;
        darah=rekaman?.darah??100;
        tenaga=rekaman?.tenaga??100;
        dayaKage=Mathf.Clamp(rekaman?.dayaKage??100,0,100);
        lelah=dayaKage<=0;
        jam=rekaman?.jam??8;
        UbahMusim(rekaman?.musim??0);
        musuh.gameObject.SetActive(lawan>0);
        musuh.transform.position=new Vector3(0,.03f,-9);
        musuh.Main("Diam");
        Pilih(rekaman?.tokoh??0);
        Pakai(rekaman?.senjata??0,false);
        Tempatkan(rekaman?.titikKuil??pulang);
        putar=rekaman?.putar??0;
        miring=14;
        serang=balas=tunggu=pesanHingga=0;
        if(rekaman!=null && rekaman.kode!="W22")
        {
            if(File.Exists(Wilayah.Jalur(rekaman.kode))) yield return Kunjungi(rekaman.kode,rekaman.titik);
            else BeriPesan("Wilayah belum tersedia. Kamu kembali ke Torifune.");
        }
        if(diKuil)
        {
            pusatTertunda=false;
            AturBayang();
            TempatkanWarga();
            Tumbuhkan();
            BukaJalur();
        }
        Pindah(Layar.Dunia);
        ArahKamera();
    }

    void Tempatkan(Vector3 titik)
    {
        tubuh.enabled=false;
        tubuh.transform.position=titik;
        pijakanTerakhir=titik;
        tubuh.enabled=true;
        jatuh=-1;
    }

    void Pilih(int indeks)
    {
        Bunyi("switch_002"); aktif=indeks;
        for(int i=0;i<tokoh.Length;i++) tokoh[i].gameObject.SetActive(i==aktif);
        Pemain.Main(berkuda?"Menunggang":"Diam");
        if(berkuda) kuda.Tali.Pengendara=Pemain;
        Pakai(senjata,false);
    }

    void BeriPesan(string isi)
    {
        if(isi.StartsWith("@",System.StringComparison.Ordinal))
        {
            Ucapkan(isi.Substring(1));
            return;
        }
        pesan=isi;
        pesanHingga=Time.time+4;
    }

    void Update()
    {
        if(memeriksaSuara) return;
        if(judulAktif && tubuh) KameraJudul();
        if(layar!=Layar.Dunia) { KendaliMenu(); return; }
        PerbaruiDialog();
        if(pencerita!=null && (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.X)))
            PilihKisah(Input.GetKeyDown(KeyCode.Z));
        if(Input.GetKeyDown(KeyCode.V) && terakhir!=null) Ucapkan(terakhir,false);
        if(Input.GetKeyDown(KeyCode.F1))
        {
            bantuanKendali=!(bantuanKendali || Time.time<akhirBantuan);
            akhirBantuan=0;
        }
        if(Input.GetKeyDown(KeyCode.N)) { BukaDenahBesar(); return; }
        if(Input.GetKeyDown(KeyCode.I)) { asal=layar; Pindah(Layar.Bekal); return; }
        if(Input.GetKeyDown(KeyCode.U) && !MintaRonda()) AmbilPesanan();
        if(Input.GetKeyDown(KeyCode.P)) Asah();
        if(Input.GetKeyDown(KeyCode.Escape)) {Pindah(Layar.Jeda);return;}
        PeriksaJalur();
        if(!uji) DekatiGerbang();
        PindaiDenah();
        if(jalurKuda && Input.GetKeyDown(KeyCode.H)) { StartCoroutine(LintasiJalur()); return; }
        if(terdekat!=null && Input.GetKeyDown(KeyCode.G))
        {
            if(File.Exists(Wilayah.Jalur(terdekat.tujuan))) StartCoroutine(LewatiGerbang(terdekat));
            else BeriPesan("Wilayah belum terpasang");
            return;
        }
        if(Input.GetKeyDown(KeyCode.M))
        {
            asal=Layar.Dunia;
            var sasaran=tujuanRute??WilayahMisi();
            bool terpasang=sasaran!=null && File.Exists(Wilayah.Jalur(sasaran));
            foto=System.Array.IndexOf(galeri,terpasang?sasaran:kodeKini);
            Pindah(Layar.Galeri);
            return;
        }
        KendaliBab();
        KendaliSenjata();
        if(Input.GetKeyDown(KeyCode.F5)) Simpan();
        if(Input.GetKeyDown(KeyCode.Tab)) Pilih(1-aktif);
        if(!uji)
        {
            putar+=Input.GetAxis("Mouse X")*3;
            miring=Mathf.Clamp(miring-Input.GetAxis("Mouse Y")*2,-22,62);
            jarak=Mathf.Clamp(jarak-Input.mouseScrollDelta.y,.8f,6);
        }
        if(Input.GetKeyDown(KeyCode.Home))
        {
            if(diKuil) Tempatkan(pulang);
            else StartCoroutine(Kunjungi(kodeKini,ulang:true));
            return;
        }
        if(Input.GetKeyDown(KeyCode.F)) Tunggangan();
        wilayah.Ikuti(Posisi,berkuda);
        PeriksaPusat();
        Gerak();
        if(Input.GetKeyDown(KeyCode.E)) Bicara();
        if(Input.GetKeyDown(KeyCode.B)) BeliTeh();
        if(Input.GetKeyDown(KeyCode.T)) MinumTeh();
        if(Input.GetKeyDown(KeyCode.R)) MulaiLatihan();
        if(Input.GetMouseButtonDown(0)) Serang(false);
        if(Input.GetKeyDown(KeyCode.Q)) Serang(true);
        PerbaruiMusuh();
        GerakRonda();
        WaktuDanCuaca();
        RutinitasWarga();
        PerbaruiSuasana();
        ArahKamera();
    }

    void Gerak()
    {
        Vector3 masukan=Vector3.ClampMagnitude(new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical")),1);
        var arah=uji?langkahUji:Quaternion.Euler(0,putar,0)*masukan;
        bool jalan=arah.sqrMagnitude>.01f;
        bool lari=jalan && (uji?pacuUji:Input.GetKey(KeyCode.LeftShift)) && (berkuda?!lelah:tenaga>1);
        NapasKage(berkuda && lari);
        bool jaga=!berkuda && Input.GetMouseButton(1) && tenaga>0;
        float pemulihan=jejak==Jejak.Damai?16:12;
        tenaga=Mathf.Clamp(tenaga+Time.deltaTime*(lari && !berkuda?-14:jaga?-4:pemulihan),0,100);
        if(jalan) Pemain.transform.forward=arah;
        if(tubuh.isGrounded)
        {
            // Turun gunung secara bertahap tidak dianggap jatuh dari tebing.
            if((Posisi-pijakanTerakhir).sqrMagnitude>2.25f)
                pijakanTerakhir=Posisi+Vector3.up*.08f;
            jatuh=Input.GetKeyDown(KeyCode.Space)?5:-1;
        }
        jatuh-=17*Time.deltaTime;
        var awal=Posisi;
        tubuh.Move((arah*(berkuda?(lari?10:4):jaga?1:lari?5.7f:2.7f)+Vector3.up*jatuh)*Time.deltaTime);
        Langkah(awal,lari);
        if(Posisi.y < pijakanTerakhir.y-(diKuil?4:60))
            Tempatkan(diKuil?pulang:pijakanTerakhir);
        if(berkuda)
        {
            float gerak=Vector3.ProjectOnPlane(Posisi-awal,Vector3.up).magnitude;
            GerakKuda(jalan && gerak>.001f,lari,gerak);
            return;
        }
        if(Time.time>=serang) Pemain.Main(jaga?"Tangkis":jalan?(lari?"Lari":"Jalan"):"Diam");
    }

    void ArahKamera()
    {
        Vector3 fokus=Posisi+Vector3.up*(berkuda?1.97f:1.38f);
        var rotasi=Quaternion.Euler(miring,putar,0);
        var sisi=rotasi*Vector3.right;
        if(!Physics.SphereCast(fokus,.13f,sisi,out _,.65f)) fokus+=sisi*.63f;
        var belakang=rotasi*Vector3.back;
        float jangkauan=berkuda?jarak+1.8f:jarak;
        float jauh=Physics.SphereCast(fokus,.14f,belakang,out var kena,jangkauan)?Mathf.Max(.22f,kena.distance-.1f):jangkauan;
        mata.transform.SetPositionAndRotation(fokus+belakang*jauh,rotasi);
    }

    void Bicara()
    {
        if(Tanam()) return;
        if(!diKuil) { if(!BacaBatu() && !BerikanSurat()) Sapa(); return; }
        if(Jarak(penjaga)>2.7f) { Sapa(); return; }
        if(JagaJembatan()) return;
        if(tahap==Tahap.Kembali)
        {
            tahap=Tahap.Selesai; Bunyi("bong_001");
            darah=100;
            Simpan();
            BeriPesan("@daichi_pulang");
        }
        else if(tahap!=Tahap.Selesai)
        {
            if(tahap==Tahap.Temui) Efek(koleksi["sword-unsheathe"],Posisi,.6f);
            tahap=Tahap.Lawan;
            BeriPesan("@daichi_selatan");
        }
    }

    void Serang(bool khusus)
    {
        if(berkuda){BeriPesan("Turun dari Kage untuk bertarung");return;}
        if(Time.time<serang || (khusus && (Time.time<tunggu || tenaga<25))) return;
        if(khusus) { tenaga-=25; tunggu=Time.time+4; }
        bool memanah=!khusus && perlengkapan[senjata].nama=="Busur";
        if(khusus) Pemain.Main("Jurus",false);
        else Pemain.Gunakan(perlengkapan[senjata].nama,perlengkapan[senjata].jeda);
        Ayun(khusus,Posisi);
        serang=Time.time+(khusus?.58f:perlengkapan[senjata].jeda);
        if(kawanan.Count>0) { SerangRonda(khusus,memanah); return; }
        bool dekat=(sedangBertarung || adaTantangan) &&
            Jarak(musuh)<=(khusus?7:perlengkapan[senjata].jarak);
        if(dekat && adaTantangan && jejak==Jejak.Kaoru)
        {
            LanjutkanJejak(Jejak.Duel,"@kaoru_duel");
            balas=Time.time+.65f;
        }
        if(dekat && !memanah && AdaPenghalang(Posisi+Vector3.up,musuh.transform.position+Vector3.up,out _)) return;
        if(memanah) StartCoroutine(LepasPanah(dekat));
        if(!dekat) return;
        var hadap=musuh.transform.position-Posisi;
        hadap.y=0;
        if(hadap.sqrMagnitude>.01f) Pemain.transform.forward=hadap;
        int kekuatanJurus=jejak==Jejak.Menang?52:42;
        if(!memanah) Lukai(khusus?kekuatanJurus:Daya(senjata));
    }

    void Lukai(int kerusakan)
    {
        Bentur(musuh.transform.position);
        if(bos && sekutu==1) kerusakan+=6;
        lawan=Mathf.Max(0,lawan-kerusakan);
        musuh.Main(lawan==0?"Tumbang":"Terpukul",false);
        if(!bos) balas=Time.time+.55f;
        if(lawan>0) return;
        if(bos) { Festival(); return; }
        if(latihan) { AkhiriLatihan(true); return; }
        if(diBambu)
        {
            musuh.Main("Diam");
            LanjutkanJejak(Jejak.Menang,"Kaoru menyerah. Lentera kembali ke desa.");
        }
        else { tahap=Tahap.Kembali; BeriPesan("Perampok dikalahkan"); }
    }

    void PerbaruiMusuh()
    {
        if(!sedangBertarung || Time.time<balas) return;
        if(SeranganBayang()) return;
        if(Jarak(musuh)>(bos?14:6)) {musuh.Main("Diam"); return;}
        var arah=Posisi-musuh.transform.position;
        arah.y=0;
        if(arah.sqrMagnitude>.01f) musuh.transform.forward=arah;
        if(arah.magnitude>1.4f)
        {
            var tujuan=musuh.transform.position+arah.normalized*(1.8f*Time.deltaTime);
            if(Physics.Raycast(tujuan+Vector3.up*.45f,Vector3.down,out var kena,.8f))
                musuh.transform.position=kena.point;
            musuh.Main("Jalan");
            return;
        }
        musuh.Main("Tebas",false);
        balas=Time.time+1.5f;
        Ayun(false,musuh.transform.position);
        Bentur(Posisi);
        TerimaLuka(Input.GetMouseButton(1)&&tenaga>0?2:14);
    }
}
