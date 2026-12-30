using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

public static class PemeriksaPintu
{
    [Serializable]
    sealed class Jalur
    {
        public Vector3[] pintu=Array.Empty<Vector3>();
        public Vector3[] dalam=Array.Empty<Vector3>();
        public Gerbang[] gerbang=Array.Empty<Gerbang>();
    }

    [Serializable]
    sealed class Gerbang
    {
        public Vector3 posisi=Vector3.zero,keluar=Vector3.zero;
        public string tujuan="";
    }

    // Sinar pertama mencari lantai, kemudian kapsul memeriksa ruang tubuh.
    static int Ruang(Vector3 titik,out Vector3 kaki)
    {
        kaki=titik;
        var arah=Vector3.up;
        if(!Physics.Raycast(titik+arah*.45f,-arah,out var kena,2.5f) || kena.normal.y<.65f) return 0;
        kaki=kena.point;
        return Physics.CheckCapsule(kaki+arah*.36f,kaki+arah*1.48f,.26f)?1:2;
    }

    static bool Lintasi(Vector3 pusat,Vector3 arah)
    {
        if(Ruang(pusat-arah*.75f,out var a)!=2 || Ruang(pusat+arah*.75f,out var b)!=2) return false;
        var gerak=b-a;
        if(Mathf.Abs(gerak.y)>.45f) return false;
        return !Physics.CapsuleCast(a+Vector3.up*.36f,a+Vector3.up*1.48f,.26f,gerak.normalized,gerak.magnitude);
    }

    // Ambil pijakan terdekat ke tinggi acuan apabila lantai tertutup atap atau meja.
    static bool Pijakan(Vector3 pusat,out Vector3 titik)
    {
        for(int i=0;i<3;i++)
        {
            var contoh=pusat+Vector3.up*(i==0?0:i==1?.7f:-.55f);
            if(Ruang(contoh,out titik)==2 && Mathf.Abs(titik.y-pusat.y)<1.35f &&
               !Physics.CheckCapsule(titik+Vector3.up*.36f,titik+Vector3.up*1.48f,.29f)) return true;
        }
        titik=pusat;
        return false;
    }

    // Uji pangkal, ambang, dan bagian dalam. Sapu bolak-balik agar tangga curam tidak dianggap datar.
    static bool Koridor(Vector3 luar,Vector3 dalam,out Vector3 asal,out Vector3 akhir)
    {
        asal=akhir=luar;
        if(!Pijakan(luar,out asal)) return false;
        int jumlah=Mathf.Max(1,Mathf.CeilToInt(Vector3.Distance(luar,dalam)/.3f));
        akhir=asal;
        for(int i=1;i<=jumlah;i++)
        {
            if(!Pijakan(Vector3.Lerp(luar,dalam,i/(float)jumlah),out var berikut)) return false;
            var selisih=berikut-akhir;
            if(Mathf.Abs(selisih.y)>.34f) return false;
            var a=akhir+Vector3.up*.36f;
            var b=akhir+Vector3.up*1.48f;
            if(Physics.CapsuleCast(a,b,.29f,selisih.normalized,selisih.magnitude) ||
               Physics.CapsuleCast(a+selisih,b+selisih,.29f,-selisih.normalized,selisih.magnitude)) return false;
            akhir=berikut;
        }
        return true;
    }

    static void PeriksaAkses(StreamWriter hasil,string kode,string jenis,int nomor,Vector3 pusat,Vector3 dalam)
    {
        var arah=Vector3.ProjectOnPlane(dalam-pusat,Vector3.up).normalized;
        var sisi=Vector3.Cross(Vector3.up,arah);
        var luar=pusat-arah*.9f;
        bool depan=Pijakan(luar,out _),belakang=Pijakan(dalam,out _);
        int lajur=-1;
        for(int i=0;i<7 && arah.sqrMagnitude>.5f;i++)
        {
            var geser=sisi*((i+1)/2)*(i%2==0?.3f:-.3f);
            if(!Koridor(luar+geser,dalam+geser,out _,out _)) continue;
            lajur=i;
            break;
        }
        hasil.WriteLine($"{kode}\t{jenis}\t{nomor}\t{depan}\t{belakang}\t{lajur}\t{Vector3.Distance(luar,dalam):F2}");
    }

    public static IEnumerator Ukur()
    {
        string akar=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
        using var akses=new StreamWriter(Path.Combine(akar,"Gudang/akses13.tsv"));
        akses.WriteLine("Kode\tJenis\tNomor\tLuar\tDalam\tLajur\tJarak");
        using var hasil=new StreamWriter(Path.Combine(akar,"Gudang/pintu12.tsv"));
        hasil.WriteLine("Kode\tJenis\tNomor\tTujuan\tRuang\tLintas");
        foreach(var nama in Directory.GetFiles(Path.Combine(Application.dataPath,"Resources/Jalur"),"*.json").OrderBy(n=>n))
        {
            string kode=Path.GetFileNameWithoutExtension(nama);
            var jalur=JsonUtility.FromJson<Jalur>(File.ReadAllText(nama));
            var peta=new GameObject(kode).AddComponent<Wilayah>();
            var muat=peta.Muat(kode);
            while(muat.MoveNext()) yield return null;
            var semua=jalur.pintu.Concat(jalur.gerbang.Select(g=>g.posisi)).ToArray();
            if(jalur.dalam.Length!=jalur.pintu.Length) throw new InvalidDataException(kode);
            var titik=semua.ToList();
            for(int i=0;i<jalur.pintu.Length;i++)
            {
                int n=Mathf.CeilToInt(Vector3.Distance(jalur.pintu[i],jalur.dalam[i]));
                for(int j=1;j<=n;j++) titik.Add(Vector3.Lerp(jalur.pintu[i],jalur.dalam[i],j/(float)n));
            }
            var dekat=peta.SiapkanPemeriksaan(titik.ToArray());
            while(dekat.MoveNext()) yield return null;
            Physics.SyncTransforms();
            for(int i=0;i<jalur.pintu.Length;i++)
            {
                var pusat=jalur.pintu[i];
                PeriksaAkses(akses,kode,"Pintu",i+1,pusat,jalur.dalam[i]);
                int ruang=Ruang(pusat,out _);
                bool lintas=ruang==2 && (Lintasi(pusat,Vector3.right) || Lintasi(pusat,Vector3.forward));
                hasil.WriteLine($"{kode}\tPintu\t{i+1}\t\t{ruang}\t{lintas}");
            }
            for(int i=0;i<jalur.gerbang.Length;i++)
            {
                var g=jalur.gerbang[i];
                PeriksaAkses(akses,kode,"Gerbang",i+1,g.posisi,g.posisi-g.keluar.normalized);
                int ruang=Ruang(g.posisi,out _);
                bool lintas=ruang==2 && g.keluar.sqrMagnitude>.01f && Lintasi(g.posisi,g.keluar.normalized);
                hasil.WriteLine($"{kode}\tGerbang\t{i+1}\t{g.tujuan}\t{ruang}\t{lintas}");
            }
            akses.Flush();
            hasil.Flush();
            Debug.Log($"UJI pintu {kode} jumlah {semua.Length}");
            UnityEngine.Object.Destroy(peta.gameObject);
            yield return null;
            var lepas=Resources.UnloadUnusedAssets();
            while(!lepas.isDone) yield return null;
        }
    }
}
