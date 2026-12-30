using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

public class Wilayah : MonoBehaviour
{
    bool myouren;
    public Vector3 Awal { get; private set; }
    public Material Bahan { get; private set; }
    sealed class Bagian
    {
        public long Alamat;
        public Bounds Batas;
        public Mesh Model;
        public GameObject Induk;
        public float Jarak;
        public float Jangkauan;
        public float RadiusAwal;
        public bool GerbangMyouren;
    }

    readonly List<Bagian> bagian=new();
    readonly List<Bagian> antre=new();
    // Batas tiap kelompok mencakup seluruh sudut, termasuk objek yang melintasi petak.
    sealed class Kelompok
    {
        public Bounds batas;
        public readonly List<Bagian> isi=new();
        public bool ditinjau;
    }
    readonly Dictionary<Vector2Int,Kelompok> kelompok=new();
    BinaryReader sumber;
    Vector3 pusat;
    int giliran;
    bool bertahap;
    public int Aktif {get; private set;}
    public int Dimuat {get; private set;}
    public int Dilepas {get; private set;}

    sealed class Rumpun
    {
        public Mesh model;
        public Matrix4x4[] posisi;
        public Matrix4x4[] terlihat;
        public Vector3[] tengah;
        public float[] jarakKuadrat;
        public int jumlah;
        public Vector3 asal=Vector3.positiveInfinity;

        public Rumpun(Mesh bentuk,Matrix4x4[] salinan,bool gerbang)
        {
            model=bentuk;
            posisi=salinan;
            terlihat=new Matrix4x4[posisi.Length];
            tengah=new Vector3[posisi.Length];
            jarakKuadrat=new float[posisi.Length];
            var batas=model.bounds;
            for(int i=0;i<posisi.Length;i++)
            {
                tengah[i]=posisi[i].MultiplyPoint3x4(batas.center);
                var skala=posisi[i].lossyScale;
                float radius=Vector3.Scale(batas.extents,skala).magnitude;
                float jarak=radius+Mathf.Clamp(16+radius*4,20,68);
                if(gerbang) jarak=Mathf.Max(jarak,60);
                jarakKuadrat[i]=jarak*jarak;
            }
        }

        public void Pilah(Vector3 pusat)
        {
            if((pusat-asal).sqrMagnitude<4) return;
            asal=pusat;
            jumlah=0;
            for(int i=0;i<posisi.Length;i++)
                if((tengah[i]-pusat).sqrMagnitude<=jarakKuadrat[i])
                    terlihat[jumlah++]=posisi[i];
        }
    }

    readonly List<Rumpun> rumpun = new();

    static byte[] Baca(BinaryReader sumber, int panjang)
    {
        var isi = sumber.ReadBytes(panjang);
        if (isi.Length != panjang) throw new EndOfStreamException();
        return isi;
    }

    public static string Jalur(string kode)
    {
        var bawaan=Path.Combine(Application.streamingAssetsPath,kode+".peta");
        if(File.Exists(bawaan)) return bawaan;
        var akar=Application.isEditor?"../..":"../../..";
        var folder=Path.GetFullPath(Path.Combine(Application.dataPath,akar,"Peta"));
        var petak=Path.Combine(folder,"Petak",kode+".peta");
        if(File.Exists(petak) && File.Exists(Path.ChangeExtension(petak,".ruang"))) return petak;
        return Path.Combine(folder,kode+".peta");
    }

    static bool BangunanGerbang(Bounds batas)
    {
        var pusat=batas.center;
        return Mathf.Abs(pusat.x)<10 && Mathf.Abs(pusat.z+34)<5 &&
               pusat.y>-.4f && pusat.y<18 && batas.size.sqrMagnitude>.0625f;
    }

    public int BagianGerbangSiap()
    {
        int jumlah=0;
        foreach(var blok in bagian)
            if(blok.GerbangMyouren && blok.Model) jumlah++;
        return jumlah;
    }

    bool BacaIndeks(string jalur,int jumlah,bool padat)
    {
        var lokasi=Path.ChangeExtension(jalur,".ruang");
        if(!File.Exists(lokasi)) return false;
        using var data=new BinaryReader(File.OpenRead(lokasi));
        if(data.BaseStream.Length!=16L+jumlah*32L || data.ReadUInt32()!=0x314C4553 ||
           data.ReadInt32()!=jumlah || data.ReadInt64()!=sumber.BaseStream.Length) return false;
        long panjang=sumber.BaseStream.Length;
        long sebelumnya=19;
        for(int i=0;i<jumlah;i++)
        {
            long alamat=data.ReadInt64();
            if(alamat<=sebelumnya || alamat>=panjang) throw new InvalidDataException("Alamat indeks tidak sah");
            sebelumnya=alamat;
            var bawah=new Vector3(data.ReadSingle(),data.ReadSingle(),data.ReadSingle());
            var atas=new Vector3(data.ReadSingle(),data.ReadSingle(),data.ReadSingle());
            var batas=new Bounds();
            batas.SetMinMax(bawah,atas);
            float jangkauan=Mathf.Clamp(23+2.8f*batas.size.magnitude,24,78);
            // Dahulukan pijakan, bangunan besar dan benda di dekat titik tiba.
            float radiusAwal=padat?Mathf.Clamp(jangkauan-14,12,16):Mathf.Max(12,jangkauan-14);
            // Dinding dan atap jauh dengan sedikit data menutup celah di latar.
            if(padat && i>0)
            {
                var lalu=bagian[i-1];
                if(!lalu.GerbangMyouren && alamat-lalu.Alamat<=65536 && lalu.Batas.size.sqrMagnitude>=100)
                    lalu.RadiusAwal=Mathf.Max(12,lalu.Jangkauan-14);
            }
            var blok=new Bagian{Alamat=alamat,Batas=batas,Jangkauan=jangkauan,RadiusAwal=radiusAwal};
            // Gerbang utama terdiri dari tiang, balok dan dinding terpisah.
            // Semua bagian ini memakai jarak tampil yang sama dengan atap.
            if(myouren && BangunanGerbang(batas))
            {
                blok.GerbangMyouren=true;
                blok.RadiusAwal=blok.Jangkauan=Mathf.Max(jangkauan,52);
            }
            bagian.Add(blok);
            var pusatBlok=batas.center;
            var kunci=new Vector2Int(Mathf.FloorToInt(pusatBlok.x/24),Mathf.FloorToInt(pusatBlok.z/24));
            if(!kelompok.TryGetValue(kunci,out var sel))
            {
                sel=new Kelompok { batas=batas };
                kelompok.Add(kunci,sel);
            }
            else sel.batas.Encapsulate(batas);
            sel.isi.Add(blok);
        }
        return true;
    }

    public IEnumerator Muat(string kode,Vector3? tujuan=null,bool latar=false)
    {
        myouren=kode=="08";
        BacaJejak(kode);
        double mulai=Time.realtimeSinceStartupAsDouble;
        var jalur=Jalur(kode);
        sumber=new BinaryReader(File.OpenRead(jalur));
        if(sumber.ReadUInt32()!=0x31534E53) throw new InvalidDataException("Format peta salah");
        int jumlah=sumber.ReadInt32();
        Awal=new Vector3(sumber.ReadSingle(),sumber.ReadSingle(),sumber.ReadSingle());
        // Pintu lintas wilayah sering berada di ujung geometri. Mulai dari jalan atau halaman.
        Awal=kode switch
        {
            "02"=>new Vector3(33,.15f,-20.4f),
            "03"=>new Vector3(0,6.4f,-8),
            "04"=>new Vector3(172,718.8f,2558),
            "05"=>new Vector3(0,.45f,-9),
            "06"=>new Vector3(9,.6f,-8),
            "07"=>new Vector3(0,2,-10),
            "08"=>new Vector3(0,.15f,-57),
            "09"=>new Vector3(-6,.5f,-12),
            "10"=>new Vector3(11,1,31),
            "13"=>new Vector3(2386,102,-65),
            "14"=>new Vector3(-1250,69,1405),
            "15"=>new Vector3(3,0,-105),
            "16"=>new Vector3(0,18,-180),
            "17"=>new Vector3(201,7.5f,342),
            "basin"=>new Vector3(0,.45f,-3),
            "W11"=>new Vector3(19,31,84),
            "W12"=>new Vector3(0,2.5f,298),
            "W13"=>new Vector3(-5,1,3),
            "W14"=>new Vector3(0,1,-4),
            "W15"=>new Vector3(-9,1,-67),
            "W16"=>new Vector3(-17,.5f,3),
            "W20"=>new Vector3(-5,2,13),
            "W24"=>new Vector3(0,-1,-6),
            "W26"=>new Vector3(1,0,29),
            _=>Awal
        };
        Bahan=new Material(Resources.Load<Shader>("Wilayah")) { enableInstancing=true };
        bool padat=kode is "02" or "03" or "06" or "08" or "10";
        bertahap=BacaIndeks(jalur,jumlah,padat);
        if(bertahap)
        {
            Susun(tujuan??Awal,true);
            // Pembacaan awal berurutan mengurangi perpindahan posisi berkas.
            antre.Sort((a,b)=>a.Alamat.CompareTo(b.Alamat));
        }
        double waktu=mulai;
        int banyak=bertahap?antre.Count:jumlah;
        for(int i=0;i<banyak;i++)
        {
            var blok=bertahap?antre[i]:new Bagian{Alamat=sumber.BaseStream.Position};
            if(!bertahap) bagian.Add(blok);
            Buka(blok);
            if(Time.realtimeSinceStartupAsDouble-waktu>(latar?.003:padat?.038:.016))
            {
                yield return null;
                waktu=Time.realtimeSinceStartupAsDouble;
            }
        }
        if(bertahap) Susun(tujuan??Awal);
        if(kode=="W22")
        {
            foreach(var baris in Resources.Load<TextAsset>("Lantai").text.Trim().Split('\n'))
            {
                var a=Array.ConvertAll(baris.Trim().Split(' '),x=>float.Parse(x,System.Globalization.CultureInfo.InvariantCulture));
                var lantai=gameObject.AddComponent<BoxCollider>();
                lantai.size=new Vector3(a[1]-a[0],.24f,a[3]-a[2]);
                lantai.center=new Vector3((a[0]+a[1])/2,a[4]-.12f,(a[2]+a[3])/2);
            }
        }
        Physics.SyncTransforms();
        Debug.Log($"PETA SIAP {kode} {Aktif} dari {jumlah}, waktu {Time.realtimeSinceStartupAsDouble-mulai:F2} detik, memori Unity {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576} MiB");
    }

#if UNITY_EDITOR
    // Batasi uji ruang ke blok yang bersinggungan dengan volume pemeriksaan.
    public IEnumerator SiapkanPemeriksaan(Vector3[] titik)
    {
        if(!bertahap) yield break;
        var calon=new HashSet<Bagian>();
        foreach(var posisi in titik)
        {
            var ruang=new Bounds(posisi-Vector3.up*.5f,new Vector3(5,7,5));
            foreach(var sel in kelompok.Values)
            {
                if(!sel.batas.Intersects(ruang)) continue;
                foreach(var blok in sel.isi)
                    if(!blok.Model && blok.Batas.Intersects(ruang)) calon.Add(blok);
            }
        }
        var urutan=new List<Bagian>(calon);
        urutan.Sort((a,b)=>a.Alamat.CompareTo(b.Alamat));
        int jumlah=0;
        foreach(var blok in urutan)
        {
            Buka(blok);
            if(++jumlah%128==0) yield return null;
        }
    }
#endif

    void Susun(Vector3 posisi,bool pertama=false)
    {
        pusat=posisi;
        antre.Clear();
        giliran=0;
        foreach(var sel in kelompok.Values)
        {
            // Jangkauan terjauh 78 meter ditambah 12 meter sebelum dilepas.
            bool dekat=sel.batas.SqrDistance(posisi)<=90*90;
            if(!dekat && !sel.ditinjau) continue;
            sel.ditinjau=dekat;
            foreach(var blok in sel.isi)
            {
                blok.Jarak=blok.Batas.SqrDistance(posisi);
                float masuk=pertama?blok.RadiusAwal:blok.Jangkauan;
                if(blok.Model==null)
                {
                    if(blok.Jarak<=masuk*masuk) antre.Add(blok);
                }
                else if(blok.Jarak>(masuk+12)*(masuk+12)) Lepas(blok);
            }
        }
        if(!pertama) antre.Sort((a,b)=>a.Jarak.CompareTo(b.Jarak));
    }

    public int MuatDekat { get; private set; }
    public int Menunggu => antre.Count-giliran;

    public void Ikuti(Vector3 posisi,bool berpacu=false)
    {
        if(!bertahap) return;
        double akhir=Time.realtimeSinceStartupAsDouble+.003;
        if((posisi-pusat).sqrMagnitude>=(berpacu?9:16)) Susun(posisi);
        while(giliran<antre.Count && Time.realtimeSinceStartupAsDouble<akhir)
        {
            var blok=antre[giliran++];
            if(berpacu && blok.Batas.SqrDistance(posisi)<25) MuatDekat++;
            Buka(blok);
        }
    }

    readonly Dictionary<Mesh,byte[]> lantaiBahan=new();
    readonly Dictionary<int,byte> jejak=new();

    void BacaJejak(string kode)
    {
        var tabel=Resources.Load<TextAsset>("Jejak");
        if(!tabel) return;
        foreach(var baris in tabel.text.Split('\n'))
        {
            if(!baris.StartsWith(kode+" ",StringComparison.Ordinal)) continue;
            var isi=baris.Split(' ');
            if(isi.Length==3 && int.TryParse(isi[1],out int warna) && byte.TryParse(isi[2],out byte bahan))
                jejak[warna]=bahan;
            else Debug.LogWarning("Data langkah tidak sah di "+kode);
        }
    }

    void CatatPijakan(Mesh model,Color32[] warna,int[] indeks)
    {
        // Penanda asli lebih kuat. Hanya gunakan palet bila tiga titik sewarna.
        byte[] jenis=null;
        for(int i=0;i<indeks.Length;i+=3)
        {
            var a=warna[indeks[i]];
            byte nilai=a.a;
            if(nilai==255)
            {
                var b=warna[indeks[i+1]];
                var c=warna[indeks[i+2]];
                if(a.r!=b.r || a.g!=b.g || a.b!=b.b || a.r!=c.r || a.g!=c.g || a.b!=c.b) continue;
                if(!jejak.TryGetValue(a.r+(a.g<<8)+(a.b<<16),out nilai)) continue;
            }
            if(jenis==null)
            {
                jenis=new byte[indeks.Length/3];
                Array.Fill(jenis,(byte)255);
            }
            jenis[i/3]=nilai;
        }
        if(jenis!=null) lantaiBahan.Add(model,jenis);
    }

    public byte Permukaan(Vector3 posisi)
    {
        return Physics.Raycast(posisi+Vector3.up*.25f,Vector3.down,out var kena,.95f)?JenisPijakan(kena):(byte)255;
    }

    public byte JenisPijakan(RaycastHit kena)
    {
        if(kena.collider is MeshCollider jala && jala.sharedMesh && kena.triangleIndex>=0 &&
            lantaiBahan.TryGetValue(jala.sharedMesh,out var data) && kena.triangleIndex<data.Length)
            return data[kena.triangleIndex];
        return 255;
    }

    void Lepas(Bagian blok)
    {
        if(blok.Induk) Destroy(blok.Induk);
        else rumpun.RemoveAll(grup=>grup.model==blok.Model);
        lantaiBahan.Remove(blok.Model);
        Destroy(blok.Model);
        blok.Model=null;
        Aktif--;
        Dilepas++;
    }

    // Di Myouren dua volume Blender adalah udara halaman dan kabut jauh.
    // Format SNS1 lama menyimpan geometri tanpa nama material.
    bool VolumeUdara(Mesh model,int indeks)
    {
        if(!myouren || model.vertexCount!=384 || indeks!=1728) return false;
        var ukuran=model.bounds.size;
        return (ukuran-new Vector3(2600,173,2600)).sqrMagnitude<.01f ||
               (ukuran-new Vector3(180,42,170)).sqrMagnitude<.01f;
    }

    void Buka(Bagian blok)
    {
        if(sumber.BaseStream.Position!=blok.Alamat) sumber.BaseStream.Position=blok.Alamat;
        int n=sumber.ReadInt32(),m=sumber.ReadInt32(),salinan=sumber.ReadInt32();
        if(n<1 || m<3 || salinan<1 || m%3!=0 || 16L*n+4L*m+48L*salinan>sumber.BaseStream.Length-sumber.BaseStream.Position)
            throw new InvalidDataException("Data geometri tidak lengkap");
        var model=new Mesh {indexFormat=IndexFormat.UInt32};
        blok.Model=model;
        Aktif++;
        Dimuat++;
        var mentah=new float[n*3];
        Buffer.BlockCopy(Baca(sumber,n*12),0,mentah,0,n*12);
        var titik=new Vector3[n];
        var warna=new Color32[n];
        var rgb=Baca(sumber,n*4);
        bool bertanda=false;
        for(int v=0;v<n;v++)
        {
            titik[v]=new Vector3(mentah[v*3],mentah[v*3+1],mentah[v*3+2]);
            byte tanda=rgb[v*4+3];
            if(tanda is not (48 or 112 or 176 or 224)) tanda=255;
            bertanda |= tanda!=255;
            warna[v]=new Color32(rgb[v*4],rgb[v*4+1],rgb[v*4+2],tanda);
        }
        model.vertices=titik;
        model.colors32=warna;
        int[] indeks = new int[m];
        Buffer.BlockCopy(Baca(sumber,m*4),0,indeks,0,m*4);
        model.triangles=indeks;
        if(salinan<=8 && (bertanda || jejak.Count>0)) CatatPijakan(model,warna,indeks);
        bool udara=VolumeUdara(model,m);
        model.RecalculateNormals();
        for(int s=0;s<salinan;s+=256)
        {
            var posisi=new Matrix4x4[Math.Min(256,salinan-s)];
            for(int j=0;j<posisi.Length;j++)
            {
                var matriks=Matrix4x4.identity;
                for(int baris=0;baris<3;baris++)
                    for(int kolom=0;kolom<4;kolom++) matriks[baris,kolom]=sumber.ReadSingle();
                posisi[j]=matriks;
                if(salinan>8 || udara) continue;
                var anak=new GameObject("Bagian");
                if(!blok.Induk)
                {
                    blok.Induk=salinan==1?anak:new GameObject("Kelompok");
                    blok.Induk.transform.SetParent(transform);
                }
                if(salinan>1) anak.transform.SetParent(blok.Induk.transform);
                anak.transform.SetPositionAndRotation(matriks.GetPosition(),matriks.rotation);
                anak.transform.localScale=matriks.lossyScale;
                anak.AddComponent<MeshFilter>().sharedMesh=model;
                var tampilan=anak.AddComponent<MeshRenderer>();
                tampilan.sharedMaterial=Bahan;
                tampilan.shadowCastingMode=model.bounds.size.sqrMagnitude>.36f && m<160000 ? ShadowCastingMode.On : ShadowCastingMode.Off;
                if(model.bounds.size.magnitude>0.5f)
                {
                    var tabrakan=anak.AddComponent<MeshCollider>();
                    if(model.GetIndexCount(0)>3u*2097152u)
                        tabrakan.cookingOptions &= ~MeshColliderCookingOptions.UseFastMidphase;
                    // Siapkan bentuk sekali saat memuat blok, sebelum pemain menyeberang.
                    if(!gameObject.activeInHierarchy && s==0 && j==0)
                        Physics.BakeMesh(model.GetEntityId(),false,tabrakan.cookingOptions);
                    tabrakan.sharedMesh=model;
                }
            }
            if(salinan>8) rumpun.Add(new Rumpun(model,posisi,blok.GerbangMyouren));
        }
        // MeshCollider pada wilayah nonaktif belum membaca titik untuk membangun tabrakan.
        if(!gameObject.activeInHierarchy && blok.Induk) menungguTabrakan.Add(model);
        else model.UploadMeshData(true);
    }

    readonly List<Mesh> menungguTabrakan=new();

    public void Aktifkan()
    {
        gameObject.SetActive(true);
        Physics.SyncTransforms();
        foreach(var model in menungguTabrakan) if(model) model.UploadMeshData(true);
        menungguTabrakan.Clear();
    }

    void LateUpdate()
    {
        var pengaturan=new RenderParams(Bahan){shadowCastingMode=ShadowCastingMode.Off,receiveShadows=true};
        foreach(var grup in rumpun)
        {
            grup.Pilah(pusat);
            if(grup.jumlah>0)
                Graphics.RenderMeshInstanced(pengaturan,grup.model,0,grup.terlihat,grup.jumlah);
        }
    }

    bool ditutup;
    void OnDestroy() => Tutup();

    // Objek pramuat yang belum pernah aktif tidak menerima OnDestroy dari Unity.
    public void Tutup()
    {
        if(ditutup) return;
        ditutup=true;
        sumber?.Dispose();
        foreach(var blok in bagian) if(blok.Model) Destroy(blok.Model);
        if(Bahan) Destroy(Bahan);
    }
}
