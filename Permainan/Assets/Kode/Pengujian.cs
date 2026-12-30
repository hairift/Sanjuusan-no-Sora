using System.Collections;
using System.IO;
using UnityEngine;

public partial class Perjalanan
{
    bool pacuUji, lulusPacu;
    Vector3 langkahUji;

    IEnumerator UjiPacu()
    {
        Tempatkan(new Vector3(0,.12f,1));
        if(!berkuda) Tunggangan();
        if(!berkuda) Tunggangan();
        dayaKage=100;
        lelah=false;
        pacuUji=true;
        float batas=Time.time+14;
        int bingkai=0;
        float lintasan=0;
        var mulai=Time.realtimeSinceStartupAsDouble;
        langkahUji=Vector3.back;
        while(!lelah && Time.time<batas)
        {
            if(Posisi.z < -7) langkahUji=Vector3.forward;
            if(Posisi.z > 4) langkahUji=Vector3.back;
            var asal=Posisi;
            yield return null;
            lintasan+=Mathf.Abs(Posisi.z-asal.z);
            bingkai++;
        }
        var laju=bingkai/(Time.realtimeSinceStartupAsDouble-mulai);
        langkahUji=Vector3.zero;
        pacuUji=false;
        bool habis=lelah && dayaKage==0;
        yield return new WaitForSeconds(4.5f);
        bool pulih=!lelah && dayaKage>=25;
        Debug.Log($"UJI pacu {lintasan:F1} meter {laju:F1} FPS habis {habis} pulih {pulih} tanah {tubuh.isGrounded}");
        lulusPacu=berkuda && lintasan>75 && habis && pulih && tubuh.isGrounded;
        if(berkuda) Tunggangan();
    }
    RenderTexture sasaranUji;
    IEnumerator JalanKe(float z)
    {
        float batas=Time.realtimeSinceStartup+20;
        while(Mathf.Abs(Posisi.z-z)>.2f && Time.realtimeSinceStartup<batas)
        {
            langkahUji=Vector3.forward*Mathf.Sign(z-Posisi.z);
            yield return null;
        }
        langkahUji=Vector3.zero;
        Debug.Log("JALUR "+z+" posisi "+Posisi);
    }

    IEnumerator UkurKinerja(string kode)
    {
        double mulai=Time.realtimeSinceStartupAsDouble;
        int awal=Time.frameCount;
        double lalu=mulai,terlama=0;
        do
        {
            yield return null;
            double kini=Time.realtimeSinceStartupAsDouble;
            terlama=System.Math.Max(terlama,kini-lalu);
            lalu=kini;
        } while(lalu-mulai<2);
        long memori=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/(1024*1024);
        Debug.Log($"UJI kinerja {kode} {(Time.frameCount-awal)/(lalu-mulai):F1} FPS terlama {terlama*1000:F1} ms memori {memori} MiB");
    }

    IEnumerator Potret(string nama)
    {
        yield return new WaitForEndOfFrame();
        Debug.Log($"UJI kameraSumber {kodeKini} {nama} {mata.transform.position.ToString("F5")} {mata.transform.forward.ToString("F6")} {mata.fieldOfView:F1}");
        if(nama=="Ren" || nama=="Aya")
        {
            var pusat=Posisi+Vector3.up*1.15f;
            mata.transform.position=pusat+Pemain.transform.forward*1.77f+Pemain.transform.right*.56f+Vector3.up*.18f;
            mata.transform.LookAt(pusat);
        }
        if(nama.StartsWith("Pelana"))
        {
            mata.transform.position=Posisi+Pemain.transform.right*3.7f+Vector3.up*1.58f;
            mata.transform.LookAt(Posisi+Vector3.up*1.34f);
        }
        if(nama.StartsWith("Tali"))
        {
            var pusat=(Pemain.Telapak(-1)+Pemain.Telapak(1))*.5f;
            if(Pemain.name=="Aya") pusat-=Pemain.transform.right*.08f;
            float sisi=nama.EndsWith("Kiri")?-1:1;
            mata.transform.position=pusat+Pemain.transform.right*(1.14f*sisi)+Vector3.up*.58f+Pemain.transform.forward*.58f;
            mata.transform.LookAt(pusat-Vector3.up*.09f);
        }
        mata.Render();
        var fotoUji=new Texture2D(1024,576,TextureFormat.RGB24,false);
        RenderTexture.active=sasaranUji;
        fotoUji.ReadPixels(new Rect(0,0,1024,576),0,0);
        fotoUji.Apply();
        RenderTexture.active=null;
        File.WriteAllBytes(Path.Combine(Application.dataPath,"..",nama+".png"),fotoUji.EncodeToPNG());
        Destroy(fotoUji);
    }

    bool SapaUji(string nama)
    {
        foreach(var penduduk in warga)
        {
            if(penduduk.orang.name!=nama) continue;
            Tempatkan(penduduk.orang.transform.position+Vector3.up*.1f+penduduk.orang.transform.forward*.7f);
            return Sapa();
        }
        return false;
    }

    bool kalenderLulus;

    IEnumerator UjiKalender()
    {
        int hariAwal=hari,musimAwal=musim;
        float jamAwal=jam;
        var tempat=Posisi;
        bool siklus=true;
        for(int i=1;i<=6;i++)
        {
            jam=23.99999f;
            yield return null;
            int nilai=(musimAwal+i)%6;
            siklus &= hari==hariAwal+i && musim==nilai && jam<1;
            siklus &= Mathf.Approximately(wilayah.Bahan.GetFloat("_Basah"),nilai==1?1:0);
            siklus &= hujan.isPlaying==((nilai==1 || nilai==5) && !beratap);
        }
        UbahMusim(1);
        bool teduh=SapaUji("Haru") && terakhir=="haru_teduh";
        UbahMusim(3);
        jam=12;
        bool siang=SapaUji("Haru") && terakhir=="haru_siang";
        jam=21;
        bool malam=SapaUji("Haru") && terakhir=="haru_malam";
        kalenderLulus=siklus && teduh && siang && malam;
        Debug.Log($"UJI kalender {kalenderLulus} musim {siklus} berteduh {teduh} siang {siang} malam {malam}");
        HentikanDialog();
        hari=hariAwal;
        jam=jamAwal;
        UbahMusim(musimAwal);
        Tempatkan(tempat);
    }

    IEnumerator Pengujian()
    {
        yield return new WaitForSecondsRealtime(.5f);

        yield return Mulai(false);
        yield return new WaitForSecondsRealtime(1.5f);
        Debug.Log("UJI tanah "+Posisi+" "+tubuh.isGrounded+" musik "+musik.clip);
        yield return Potret("Torifune");
        yield return UkurKinerja("W22");
        bool aman=tubuh.isGrounded && Mathf.Abs(Posisi.y)<.3f;
        bool terhalang=AdaPenghalang(Posisi+Vector3.up,Posisi-Vector3.up,out var pijakan);
        Debug.Log($"UJI penghalang {terhalang} di {pijakan}");
        aman=aman && terhalang;
        putar=155;
        yield return new WaitForSeconds(.3f);
        yield return Potret("Ren");
        for(int i=0;i<persediaan.Length;i++)
        {
            Pakai(i);
            aman=aman && persediaan[i].activeInHierarchy;
        }
        Pakai(0);
        Debug.Log($"UJI senjata {persediaan.Length} ikon {ikon.Length} potret {potret.Length}");
        putar=0;
        Tunggangan();
        yield return JalanKe(3.5f);
        putar=25;
        yield return new WaitForSeconds(.6f);
        yield return Potret("Kage");
        yield return Potret("PelanaRen");
        Pilih(1);
        yield return new WaitForSeconds(.35f);
        yield return Potret("PelanaAya");
        Pilih(0);
        yield return null;
        aman=aman && berkuda;
        Tunggangan();
        putar=0;
        yield return JalanKe(5.3f);
        yield return new WaitForSecondsRealtime(.5f);
        Bicara();
        Pilih(1);
        Pemain.transform.forward=Vector3.back;
        putar=155;
        yield return new WaitForSeconds(.4f);
        yield return Potret("Aya");
        putar=0;
        UbahMusim(1);
        jedaSuasana=0;
        yield return new WaitForSeconds(.7f);
        yield return Potret("Penjaga");
        putar=180; yield return JalanKe(-6.4f);
        Pakai(3);
        Serang(false);
        yield return new WaitForSeconds(.9f);
        Debug.Log("UJI panah mengenai sasaran "+panahKena);
        aman=aman && panahKena==1;
        Pakai(0);
        for(int i=0;i<9 && lawan>0;i++)
        {
            Serang(i%6==0);
            yield return new WaitForSeconds(.7f);
            if(i==0) yield return Potret("Lawan");
        }
        Debug.Log("UJI lawan "+lawan+" tahap "+tahap+" tanah "+Posisi);
        putar=0; yield return JalanKe(5);
        Bicara();
        bool lulus=aman && tahap==Tahap.Selesai && musik.clip && aktif==1;
        string[] kodeUji={"01","03","02","06","05"};
        string[] namaUji={"Hakurei","Danau","Desa","Bambu","Hutan"};
        bool lengkap=System.Array.TrueForAll(new[]{"01","03","02","06"},k=>File.Exists(Wilayah.Jalur(k)));
        for(int i=0;i<kodeUji.Length;i++)
        {
            string kode=kodeUji[i];
            if(!File.Exists(Wilayah.Jalur(kode))) continue;
            yield return Kunjungi(kode);
            UbahMusim(i==0?1:0);
            double awalUkur=Time.realtimeSinceStartupAsDouble;
            int bingkaiAwal=Time.frameCount;
            yield return new WaitForSeconds(1);
            double waktuUkur=Time.realtimeSinceStartupAsDouble-awalUkur;
            Debug.Log($"UJI sampel {kode} {(Time.frameCount-bingkaiAwal)/waktuUkur:F1} FPS selama {waktuUkur:F2} detik");
            yield return Potret(namaUji[i]);
            yield return UkurKinerja(kode);
            Debug.Log($"UJI jalur {kode} ruang {lintasan.pintu.Length} gerbang {lintasan.gerbang.Length}");
            bool berpijak=tubuh.isGrounded;
            Debug.Log($"UJI {kode} {Posisi} tanah {berpijak}");
            float jarakPandang=Vector3.Distance(mata.transform.position,Posisi+Vector3.up*1.5f);
            Debug.Log($"UJI jarak kamera {kode} {jarakPandang:F2} m");
            lulus=lulus && berpijak && jarakPandang>1.5f;
            bool disapa=Sapa();
            Debug.Log($"UJI warga {kode} jumlah {warga.Count} sapa {disapa}");
            if(kode!="06" && kode!="05") lulus=lulus && warga.Count==(kode=="02"?3:1) && disapa;
            if(kode=="02")
            {
                yield return UjiKalender();
                lulus &= kalenderLulus;
            }
            if(lengkap && kode=="06")
            {
                bool siap=adaTantangan && Jarak(kaoru)<=2.8f;
                bool damai=BerikanSurat() && jejak==Jejak.Damai && BacaSimpanan().jejak==(int)Jejak.Damai;
                // Kembalikan titik pilihan pada slot otomatis untuk menguji cabang lain.
                jejak=Jejak.Kaoru;
                Pakai(1);
                for(int pukulan=0;pukulan<7 && nyawaKaoru>0;pukulan++)
                {
                    Serang(false);
                    yield return new WaitForSeconds(.73f);
                }
                bool menang=jejak==Jejak.Menang && BacaSimpanan().jejak==(int)Jejak.Menang;
                Debug.Log($"UJI lentera siap {siap} damai {damai} menang {menang}");
                lulus=lulus && siap && damai && menang;
                // Uji satu serangan per senjata saat latihan, tanpa menyentuh slot pengguna.
                float batasDekat=Time.realtimeSinceStartup+3;
                while(Jarak(kaoru)>1.3f && Time.realtimeSinceStartup<batasDekat)
                {
                    langkahUji=Vector3.ProjectOnPlane(kaoru.transform.position-Posisi,Vector3.up).normalized;
                    yield return null;
                }
                langkahUji=Vector3.zero;
                int teruji=0;
                for(int alat=0;alat<persediaan.Length;alat++)
                {
                    Pakai(alat);
                    MulaiLatihan();
                    Serang(false);
                    yield return new WaitForSeconds(perlengkapan[alat].jeda+.08f);
                    if(latihan && nyawaKaoru==100-perlengkapan[alat].daya) teruji++;
                    else Debug.Log($"UJI senjata gagal {alat} jarak {Jarak(kaoru)} nyawa {nyawaKaoru}");
                    AkhiriLatihan(true);
                }
                Debug.Log($"UJI latihan {teruji} dari {persediaan.Length} senjata");
                lulus=lulus && teruji==persediaan.Length && jejak==Jejak.Menang;
            }
            if(kode=="01")
            {
                var sebelum=Posisi;
                int sebelumnya=wilayah.Dimuat;
                yield return JalanKe(sebelum.z+21);
                yield return new WaitForSeconds(1);
                Debug.Log($"UJI jalan {Vector3.Distance(sebelum,Posisi):F1} meter, tambahan {wilayah.Dimuat-sebelumnya}, dilepas {wilayah.Dilepas}, aktif {wilayah.Aktif}");
                lulus=lulus && tubuh.isGrounded && wilayah.Dimuat>sebelumnya && wilayah.Dilepas>0;
                yield return Potret("Gerbang");
                var tersimpan=Posisi;
                Pakai(1);
                Simpan();
                Pakai(0);
                Pilih(0);
                UbahMusim(3);
                yield return Mulai(true);
                yield return new WaitForSeconds(.6f);
                bool pulih=jejak==Jejak.Isamu && senjata==1 && kodeKini==kode && aktif==1 && musim==1 && tahap==Tahap.Selesai
                    && Vector3.Distance(Posisi,tersimpan)<.55f && tubuh.isGrounded;
                Debug.Log($"UJI pulih {pulih} kode {kodeKini} posisi {Posisi} musim {musim}");
                lulus=lulus && pulih;
            }
            yield return Kunjungi("W22");
            yield return new WaitForSeconds(1);
            lulus=lulus && tubuh.isGrounded && tahap==Tahap.Selesai;
        }
        if(lengkap)
        {
            yield return Kunjungi("02");
            bool urut=SapaUji("Yui") && kiriman==Kiriman.Haru && SapaUji("Haru") &&
                kiriman==Kiriman.Yui && SapaUji("Yui") && WilayahMisi()=="03";
            yield return Kunjungi("03");
            bool peti=SapaUji("Isamu") && kiriman==Kiriman.Pulang && WilayahMisi()=="02";
            yield return Kunjungi("02");
            bool buka=SapaUji("Haru") && kedaiBuka && uang==12 && teh==1;
            SapaUji("Haru");
            for(int i=0;i<5;i++) BeliTeh();
            bool batas=uang==0 && teh==5;
            darah=40;
            tenaga=15;
            MinumTeh();
            BeliTeh();
            bool bekal=darah==75 && tenaga==100 && teh==4 && uang==0;
            yield return Mulai(true);
            bool tersimpanKedai=kedaiBuka && kodeKini=="02" && uang==0 && teh==4 && darah==75;
            Debug.Log($"UJI kedai urut {urut} peti {peti} buka {buka} batas {batas} bekal {bekal} pulih {tersimpanKedai}");
            lulus &= urut && peti && buka && batas && bekal && tersimpanKedai;
            if(File.Exists(Wilayah.Jalur("04")))
            {
                bool pesanYui=SapaUji("Yui") && WilayahMisi()=="04";
                yield return Kunjungi("04");
                UbahMusim(0);
                yield return new WaitForSeconds(.5f);
                yield return JalanKe(tandaBatu.z-.6f);
                bool kering=BacaBatu() && jejakHujan==JejakHujan.Gunung;
                UbahMusim(1);
                bool hujanTurun=BacaBatu() && WilayahMisi()=="02";
                yield return Kunjungi("02");
                bool terbuka=SapaUji("Yui") && BacaSimpanan().jejakHujan==(int)JejakHujan.Terbuka;
                Tunggangan();
                if(!berkuda) Tunggangan();
                yield return LintasiJalur();
                bool naik=berkuda && kodeKini=="04";
                yield return LintasiJalur();
                bool pulangNaik=berkuda && kodeKini=="02";
                Debug.Log($"UJI peta hujan pesan {pesanYui} kering {kering} basah {hujanTurun} buka {terbuka} naik {naik} pulang {pulangNaik}");
                lulus &= pesanYui && kering && hujanTurun && terbuka && naik && pulangNaik;
                if(berkuda) Tunggangan();
                bool kebun=SapaUji("Suzu") && bab==Bab.Pilih;
                PilihanBab(0);
                UbahMusim((musim+1)%6);
                bool layu=benihLayu && WilayahMisi()=="02" && SapaUji("Suzu");
                PilihanBab(1);
                yield return Kunjungi("07");
                yield return new WaitForSeconds(.6f);
                Bicara();
                kebun &= bab==Bab.Sanzu && taman && taman.transform.childCount==5 && uang==6;
                yield return Potret("Kebun");
                Debug.Log($"UJI kebun {kebun} layu {layu}");
                yield return Kunjungi("W12");
                yield return new WaitForSeconds(.5f);
                bool perahu=warga.Count==3;
                yield return Potret("Perahu");
                PilihanBab(1);
                perahu &= penumpang==1 && WilayahMisi()=="W17";
                yield return Kunjungi("W17");
                yield return new WaitForSeconds(.5f);
                bool mimpi=warga.Count==1 && warga[0].orang.name=="Isamu";
                PilihanBab(1);
                PilihanBab(0);
                mimpi &= urutan==0 && bab==Bab.Mimpi;
                PilihanBab(1);
                PilihanBab(2);
                PilihanBab(0);
                mimpi &= bab==Bab.Daichi && sekutu==1;
                Debug.Log($"UJI perahu {perahu} mimpi {mimpi}");
                yield return Kunjungi("W22");
                Tempatkan(new Vector3(0,.12f,5));
                Bicara();
                bool jembatan=bos && lawan==kekuatanBayang;
                Tempatkan(new Vector3(0,.12f,-5.5f));
                putar=170;
                Pemain.transform.forward=Vector3.back;
                yield return new WaitForSeconds(2.4f);
                yield return Potret("Bayang");
                Pakai(5);
                for(int pukul=0;pukul<9 && bos;pukul++)
                {
                    Serang(false);
                    yield return new WaitForSeconds(1.01f);
                }
                jembatan &= bab==Bab.Festival && uang==36 && !perampok.gameObject.activeSelf;
                yield return Mulai(true);
                yield return new WaitForSeconds(.6f);
                bool akhir=bab==Bab.Festival && sekutu==1 && bibit==1 && uang==36 && warga.Count>=4 && taman;
                Tempatkan(new Vector3(0,.12f,-1));
                putar=0;
                Pemain.transform.forward=Vector3.forward;
                yield return new WaitForSeconds(.5f);
                yield return Potret("Festival");
                Debug.Log($"UJI jembatan {jembatan} festival {akhir} warga {warga.Count} bab {bab}");
                lulus &= kebun && layu && perahu && mimpi && jembatan && akhir;
                Tempatkan(new Vector3(0,.12f,5));
                for(int i=0;i<4;i++) Asah();
                bool asah=tingkat[senjata]==3 && uang==9 && Daya(senjata)==58;
                yield return Kunjungi("02");
                SapaUji("Haru");
                AmbilPesanan();
                bool kirim=bawaPaket && taman;
                yield return Kunjungi("01");
                kirim &= SapaUji("Mio") && uang==18 && !bawaPaket && budi==1;
                var simpan=BacaSimpanan();
                bool tersimpanBekal=simpan.budi==1 && simpan.tingkat[senjata]==3;
                Debug.Log($"UJI bekal asah {asah} pesanan {kirim} simpan {tersimpanBekal}");
                lulus &= asah && kirim && tersimpanBekal;
            }
            yield return Kunjungi("W22");
            if(bab==Bab.Festival && File.Exists(Wilayah.Jalur("17")))
            {
                Tempatkan(new Vector3(0,.12f,5));
                bool tugas=MintaRonda() && WilayahMisi()=="17";
                yield return Kunjungi("17");
                Simpan();
                yield return Mulai(true);
                yield return new WaitForSeconds(.55f);
                int terlihat=0;
                foreach(var orang in wilayah.GetComponentsInChildren<Tokoh>())
                    if(orang.name=="Penyerbu") terlihat++;
                tugas &= terlihat==3 && ronda==Ronda.Jalan;
                yield return Potret("Patroli");
                int jumlah=kawanan.Count;
                Pakai(3);
                int panahAwal=panahKena;
                Serang(false);
                yield return new WaitForSeconds(.95f);
                Pakai(5);
                for(int i=0;i<10 && kawanan.Count>0;i++)
                {
                    Tempatkan(kawanan[0].orang.transform.position+Vector3.back+Vector3.up*.12f);
                    Serang(i==0);
                    yield return new WaitForSeconds(1.02f);
                }
                bool lapor=WilayahMisi()=="W22" && BacaSimpanan().ronda==(int)Ronda.Lapor;
                yield return Kunjungi("W22");
                Tempatkan(new Vector3(0,.12f,5));
                bool hadiah=MintaRonda() && uang==36 && !MintaRonda() && BacaSimpanan().ronda==(int)Ronda.Selesai;
                Debug.Log($"UJI ronda {tugas} jumlah {jumlah} panah {panahKena>panahAwal} lapor {lapor} hadiah {hadiah}");
                lulus &= tugas && jumlah==3 && lapor && hadiah && panahKena>panahAwal;
            }
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-keliling")>=0)
        {
            foreach(var kode in galeri)
            {
                if(kode=="W22" || System.Array.IndexOf(kodeUji,kode)>=0) continue;
                if(!File.Exists(Wilayah.Jalur(kode))) { lulus=false; Debug.Log("UJI hilang "+kode); continue; }
                yield return Kunjungi(kode);
                jam=9;
                UbahMusim(0);
                yield return new WaitForSeconds(.8f);
                float jarakKamera=Vector3.Distance(mata.transform.position,Posisi+Vector3.up*1.5f);
                bool tersedia=tubuh.isGrounded && jarakKamera>1.5f && kodeKini==kode && wilayah.Aktif>0;
                if(kode is "04" or "07" or "08")
                {
                    bool berhasil=warga.Count==1 && Sapa() && pencerita!=null;
                    Debug.Log($"UJI pertemuan {kode} {berhasil} {pencerita}");
                    tersedia &= berhasil;
                    HentikanDialog();
                }
                Debug.Log($"UJI atlas {kode} {tersedia} pijakan {tubuh.isGrounded} kamera {jarakKamera:F2} posisi {Posisi}");
                yield return Potret("Wilayah"+kode);
                yield return UkurKinerja(kode);
                if(kode=="15") yield return UjiLintasLadang();
                lulus &= tersedia;
            }
            yield return Kunjungi("W22");
            yield return new WaitForSeconds(.6f);
            lulus &= tubuh.isGrounded && tahap==Tahap.Selesai;
            yield return UjiPacu();
            lulus &= lulusPacu;
        }
        Debug.Log($"UJI irama {perubahanLagu} puncak {puncakBauran:F2} akhir {bauran:F2}");
        lulus &= tempur.clip && perubahanLagu>0 && puncakBauran>.8f && bauran==0;
        Debug.Log($"UJI audio {koleksi.Count} klip, {hitunganLangkah} langkah, {hitunganAyun} ayunan, {hitunganKena} benturan, {benturanTambahan} sasaran tambahan");
        Debug.Log($"UJI suasana {hitunganDerap} derap, {hitunganHujan} hujan, {hitunganAngin} angin, {hitunganGuntur} guntur");
        lulus=lulus && hitunganDerap>0 && hitunganHujan>0 && hitunganAngin>0 && hitunganGuntur>0;
        lulus=lulus && koleksi.Count>=20 && hitunganLangkah>0 && hitunganKena>0 && hitunganAyun>0 && hitunganAyun+benturanTambahan>=hitunganKena;
        PlayerPrefs.DeleteKey(Kunci);
        PlayerPrefs.Save();
        yield return UjiDialog();
        lulus &= dialogLulus;
        Debug.Log("UJI AKHIR "+lulus);
        Application.Quit(lulus?0:2);
    }
}
