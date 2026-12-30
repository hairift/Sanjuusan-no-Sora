using UnityEngine;

public sealed class Tokoh : MonoBehaviour
{
    Mesh bentuk;
    Material kulit;
    Transform badan, lengan, lenganKiri, genggam;
    public Kekang Tali { get; private set; }
    public float FaseKuda { get; set; }
    readonly Transform[] paha = new Transform[4], lutut = new Transform[4];
    bool kuda;
    string gerak = "Diam";
    float waktu, fase, laju;

    public static Tokoh Pasang(string nama, Vector3 tempat)
    {
        var tokoh = new GameObject(nama).AddComponent<Tokoh>();
        tokoh.transform.position = tempat;
        tokoh.kuda = nama == "Kage";
        tokoh.bentuk = ModelMint.Baca(nama);
        tokoh.kulit = ModelMint.Bahan(nama);
        tokoh.PasangTulang();
        return tokoh;
    }

    Transform Tulang(string nama, Transform induk, Vector3 titik)
    {
        var hasil = new GameObject(nama).transform;
        hasil.SetParent(induk, false);
        hasil.position = transform.TransformPoint(titik);
        return hasil;
    }

    void PasangTulang()
    {
        badan = Tulang("Badan", transform, Vector3.up * .91f);
        int kaki = kuda ? 4 : 2;
        var tulang = new Transform[2 + 2 * kaki + (kuda?4:1)];
        tulang[0] = badan;
        lengan = Tulang(kuda ? "Leher" : "Bahu kanan", badan,
            kuda ? new Vector3(0,1.28f,.31f) : new Vector3(.19f,1.31f,0));
        tulang[1] = lengan;
        if(kuda)
        {
            Tali=gameObject.AddComponent<Kekang>();
            Tali.Pasang(tulang,lengan);
        }
        else
        {
            lenganKiri=Tulang("Bahu kiri",badan,new Vector3(-.19f,1.31f,0));
            tulang[6]=lenganKiri;
        }
        var pegangan=name=="Aya"?new Vector3(.263f,.837f,.052f):new Vector3(.373f,.85f,.065f);
        genggam = Tulang("Genggaman", lengan, pegangan);
        for (int i = 0; i < kaki; i++)
        {
            float x = (i%2==0?1:-1)*(kuda?.138f:.15f);
            float z = kuda ? (i < 2 ? .20f : -.73f) : 0;
            paha[i] = Tulang("Paha " + i, badan, new Vector3(x,.87f,z));
            lutut[i] = Tulang("Lutut " + i, paha[i], new Vector3(x,kuda?.46f:.43f,kuda && i>=2?-.93f:z));
            tulang[2 + i*2] = paha[i];
            tulang[3 + i*2] = lutut[i];
        }

        var ikatan = new Matrix4x4[tulang.Length];
        for (int i = 0; i < ikatan.Length; i++)
            ikatan[i] = tulang[i].worldToLocalMatrix * transform.localToWorldMatrix;
        var titik = bentuk.vertices;
        var bobot = new BoneWeight[titik.Length];
        for (int i = 0; i < titik.Length; i++) bobot[i] = Timbang(titik[i]);
        bentuk.bindposes = ikatan;
        bentuk.boneWeights = bobot;
        var rupa = gameObject.AddComponent<SkinnedMeshRenderer>();
        rupa.bones = tulang;
        rupa.rootBone = transform;
        rupa.sharedMesh = bentuk;
        rupa.sharedMaterial = kulit;
        rupa.localBounds = new Bounds(Vector3.up, Vector3.one * 4);
    }

    static float Halus(float a, float b, float nilai) =>
        Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a,b,nilai));

    BoneWeight Timbang(Vector3 p)
    {
        if(kuda && Kekang.Bobot(p,out var tali)) return tali;
        // Sarung pedang menyatu dengan model Mint. Pertahankan bentuknya di pinggang.
        if(p.x<0 && (name=="Aya" || name=="Ren"))
        {
            bool aya=name=="Aya";
            float h=p.y-(aya?.54f:.435f);
            var pusat=new Vector2(aya?-.45f+.68f*h:-.394f+.40f*h,aya?-.14f+.6f*h:-.11f+.44f*h);
            var selisih=new Vector2(p.x,p.z)-pusat;
            if(h>-.03f && h<.51f && selisih.sqrMagnitude<(aya?.0034f:.0021f))
                return new BoneWeight { boneIndex0=0,weight0=1 };
        }
        // Bagian tengah jubah Ren berbagi beban kedua paha agar lipatan tidak terbelah saat berlari.
        if(name=="Ren" && p.y>.24f && p.y<.83f && Mathf.Abs(p.x)<.14f)
        {
            float ikat=Halus(.24f,.41f,p.y)*Halus(.83f,.64f,p.y)*Halus(.14f,.035f,Mathf.Abs(p.x));
            float kanan=Halus(-.15f,.15f,p.x);
            float pinggang=Halus(.48f,.94f,p.y);
            float betis=(1-ikat)*(1-pinggang)*Halus(.56f,.31f,p.y);
            float pahaBebas=1-betis-pinggang;
            float sisiKanan=Mathf.Lerp(p.x>0?1:0,kanan,ikat);
            return new BoneWeight { boneIndex0=0,weight0=pinggang,
                boneIndex1=2,weight1=sisiKanan*pahaBebas,
                boneIndex2=4,weight2=(1-sisiKanan)*pahaBebas,
                boneIndex3=p.x>0?3:5,weight3=betis };
        }
        float atas = kuda ? Halus(.69f,1.05f,p.y) : Halus(.58f,.96f,p.y);
        float tangan = kuda ? Halus(.27f,.77f,p.z) * Halus(1,1.45f,p.y) :
            Halus(.15f,.26f,Mathf.Abs(p.x)) * Halus(.68f,.83f,p.y) * Halus(1.48f,1.23f,p.y);
        int sisi = p.x > 0 ? 0 : 1;
        if (kuda && p.z < -.26f) sisi += 2;
        int pangkal = 2 + sisi*2;
        float kaki = (1-atas)*(1-tangan);
        float bawah = kaki * Halus(.56f,.31f,p.y);
        return new BoneWeight {
            boneIndex0=0, weight0=atas*(1-tangan), boneIndex1=!kuda && p.x<0?6:1, weight1=tangan,
            boneIndex2=pangkal, weight2=kaki-bawah, boneIndex3=pangkal+1, weight3=bawah
        };
    }

    public void Main(string nama, bool ulang = true)
    {
        if (gerak == nama && ulang) return;
        waktu = 0;
        gerak = nama;
    }

    Transform senjata;
    Bounds batasSenjata;
    Quaternion sudutPegangan;
    readonly RaycastHit[] hambatan = new RaycastHit[8];

    public void Pegang(Transform alat)
    {
        senjata=alat;
        batasSenjata=alat.GetComponent<MeshFilter>().sharedMesh.bounds;
        alat.SetParent(genggam,false);
        alat.localPosition = Vector3.zero;
        sudutPegangan=Quaternion.Euler(alat.name=="Busur"?0:48,0,-8);
        alat.localRotation=sudutPegangan;
    }

    // Hitung ujung terdekat ke bidang tanpa membaca ulang seluruh jaring setiap bingkai.
    float JarakBidang(Quaternion arah, Vector3 normal, float ruang)
    {
        var sumbu=Quaternion.Inverse(arah)*normal;
        var ukuran=batasSenjata.extents;
        return ruang+Vector3.Dot(sumbu,batasSenjata.center)
            -Mathf.Abs(sumbu.x)*ukuran.x-Mathf.Abs(sumbu.y)*ukuran.y-Mathf.Abs(sumbu.z)*ukuran.z;
    }

    void BatasiAyunan()
    {
        if(!senjata || senjata.parent!=genggam || !senjata.gameObject.activeInHierarchy) return;
        senjata.localRotation=sudutPegangan;
        var awal=transform.position+Vector3.up;
        int jumlah=Physics.RaycastNonAlloc(awal,transform.forward,hambatan,3f,
            Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        int terdekat=-1;
        for(int i=0;i<jumlah;i++)
        {
            var kena=hambatan[i];
            if(kena.collider is CharacterController || Mathf.Abs(kena.normal.y)>.65f) continue;
            if(terdekat<0 || kena.distance<hambatan[terdekat].distance) terdekat=i;
        }
        if(terdekat<0) return;
        var bidang=hambatan[terdekat];
        float ruang=Vector3.Dot(bidang.normal,senjata.position-bidang.point)-.015f;
        var dasar=senjata.rotation;
        float sisa=JarakBidang(dasar,bidang.normal,ruang);
        if(sisa>=0) return;
        // Putar ke samping pada poros telapak. Ukuran alat dan posisi tangan tetap.
        var terbaik=dasar;
        for(int langkah=1;langkah<=24 && sisa<0;langkah++)
        {
            for(int sisi=-1;sisi<=1;sisi+=2)
            {
                var arah=Quaternion.AngleAxis(langkah*5*sisi,Vector3.up)*dasar;
                float jarak=JarakBidang(arah,bidang.normal,ruang);
                if(jarak<=sisa) continue;
                terbaik=arah;
                sisa=jarak;
            }
        }
        senjata.rotation=terbaik;
    }

    float durasiSerangan;

    public void Gunakan(string alat, float durasi)
    {
        string aksi=alat switch
        {
            "Busur" => "Bidik",
            "Belati" or "Tombak" => "Tusuk",
            "Kapak" or "Palu" or "Gada" => "Hantam",
            "KapakTombak" => "Sapu",
            _ => "Tebas"
        };
        Main(aksi,false);
        durasiSerangan=durasi;
    }

    void LateUpdate()
    {
        waktu += Time.deltaTime;
        bool cepat = gerak == "Lari";
        bool duduk = gerak == "Menunggang";
        laju = Mathf.MoveTowards(laju, cepat ? 1 : gerak=="Jalan" ? .63f : 0, Time.deltaTime*7);
        if(kuda) fase=FaseKuda;
        else fase += Time.deltaTime * (cepat ? 14 : 9);
        float napas = Mathf.Sin(Time.time*2.4f + transform.position.x);
        float pukul = Mathf.Sin(Mathf.PI*Mathf.Clamp01(waktu/.55f));
        float kemajuan = Mathf.Clamp01(waktu / (durasiSerangan>0 ? durasiSerangan : .55f));
        float ayunan = Mathf.Sin(kemajuan*Mathf.PI);
        float tebas = gerak=="Tebas" ? ayunan : gerak=="Jurus" ? pukul : 0;
        float tusuk = gerak=="Tusuk" ? ayunan : 0;
        float hantam = gerak=="Hantam" ? ayunan : 0;
        float sapu = gerak=="Sapu" ? ayunan : 0;
        float putaran = sapu*Mathf.Cos(kemajuan*Mathf.PI)*105;
        genggam.localRotation=Quaternion.Euler(103*tusuk+126*hantam+97*sapu+(gerak=="Bidik"?85:0),0,0);
        float jatuh = gerak=="Tumbang" ? Halus(0,.64f,waktu) : 0;
        float sakit = gerak=="Terpukul" ? pukul : 0;
        float angkat = gerak=="Bidik" ? 83 : duduk ? 46 : gerak=="Tangkis" ? 54 : tebas*95;
        angkat += 74*tusuk+125*hantam+60*sapu;
        float dorong=Mathf.Sin(fase);
        float naik = dorong*dorong*laju*(cepat?.061f:.033f) + napas*.006f;
        if(kuda) naik=Mathf.Sin(fase*2)*laju*.027f + napas*.006f;
        if(duduk) naik=napas*.003f;
        badan.localPosition = Vector3.up*(.91f+naik-.63f*jatuh);
        badan.localRotation = Quaternion.Euler((kuda?Mathf.Sin(fase)*laju*1.4f:duduk?7:laju*4)-sakit*18-87*jatuh+tusuk*11,-tebas*31+putaran,0);
        if(!kuda && !duduk && laju>0)
            badan.localRotation*=Quaternion.Euler(cepat?5*laju:0,4*dorong*laju,2*Mathf.Cos(fase)*laju);
        lengan.localRotation = kuda ? Quaternion.Euler(napas*2+naik*82,0,0) :
            Quaternion.Euler(-angkat + Mathf.Sin(fase)*laju*15,-tebas*47,0);
        float rapat=name=="Ren"?20:24;
        if(duduk) lengan.localRotation=Quaternion.Euler(-56,0,-rapat);
        if(lenganKiri) lenganKiri.localRotation=duduk?Quaternion.Euler(-56,0,rapat):
            Quaternion.Euler(-Mathf.Sin(fase)*laju*16-(gerak=="Bidik"?77:0),0,0);
        // Tangan kiri Aya sudah memegang gagang pedang pada model sumber.
        BatasiAyunan();
        if(name=="Aya") lenganKiri.localRotation=Quaternion.identity;
        for (int i = 0; i < (kuda ? 4 : 2); i++)
        {
            float sisi = i%2==0 ? 1 : -1;
            // Langkah jalan empat ketukan, pacu dengan kaki belakang mendahului kaki depan.
            float siklus=kuda ? fase+(i<2?0:cepat?2.6f:Mathf.PI*.5f)+(i%2==0?0:cepat?.84f:Mathf.PI) :
                fase+(sisi<0?Mathf.PI:0);
            float ayun=Mathf.Sin(siklus);
            float tekuk=Mathf.Max(0,Mathf.Cos(siklus));
            paha[i].localRotation = duduk ? Quaternion.Euler(-48,0,27*sisi) :
                Quaternion.Euler(ayun*laju*(kuda?24:cepat?36:29),0,0);
            lutut[i].localRotation = Quaternion.Euler(duduk?63:tekuk*laju*(kuda && i>=2?-25:!kuda && cepat?54:34),0,duduk?-20*sisi:0);
        }
    }

    public Vector3 Telapak(int sisi)
    {
        if(name=="Aya")
            return lengan.TransformPoint(new Vector3(.073f+.012f*sisi,-.473f,.052f));
        var bahu=sisi>0?lengan:lenganKiri;
        var titik=new Vector3(.373f*sisi,.85f,.065f);
        return bahu.TransformPoint(titik-new Vector3(.19f*sisi,1.31f,0));
    }

    public void Rona(Color warna) => kulit.SetColor("_Rona",warna);

    void OnDestroy()
    {
        if (kulit) Destroy(kulit);
        if (bentuk) Destroy(bentuk);
    }
}
