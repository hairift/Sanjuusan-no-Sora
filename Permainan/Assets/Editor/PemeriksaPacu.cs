using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Jalankan dari baris perintah tanpa -quit. Sesi uji tidak memakai simpanan pemain.
[InitializeOnLoad]
public static class PemeriksaPacu
{
    const string kunci="Sanjuusan.UjiPacu";
    static IEnumerator perjalanan;

    static PemeriksaPacu()
    {
        EditorApplication.playModeStateChanged+=status=>
        {
            if(!SessionState.GetBool(kunci,false)) return;
            if(status==PlayModeStateChange.EnteredPlayMode)
            {
                perjalanan=SessionState.GetBool(kunci+"Pintu",false)?PemeriksaPintu.Ukur():Ukur();
                EditorApplication.update+=Langkah;
            }
            if(status==PlayModeStateChange.EnteredEditMode)
            {
                SessionState.EraseBool(kunci);
                EditorApplication.Exit(SessionState.GetInt(kunci+"Hasil",1));
            }
        };
    }

    public static void PeriksaPintu() => Mulai(true);
    public static void Jalankan() => Mulai(false);

    static void Mulai(bool pintu)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        SessionState.SetInt(kunci+"Hasil",1);
        SessionState.SetBool(kunci+"Pintu",pintu);
        SessionState.SetBool(kunci,true);
        EditorApplication.EnterPlaymode();
    }

    static void Langkah()
    {
        try
        {
            if(perjalanan.MoveNext()) return;
            SessionState.SetInt(kunci+"Hasil",0);
        }
        catch(Exception galat)
        {
            Debug.LogException(galat);
        }
        EditorApplication.update-=Langkah;
        EditorApplication.ExitPlaymode();
    }

    static IEnumerator Ukur()
    {
        string akar=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
        var daftar=Directory.GetFiles(Path.Combine(Application.dataPath,"Resources/Galeri"),"*.jpg")
            .Select(p=>Path.GetFileNameWithoutExtension(p)).OrderBy(n=>n).ToArray();
        if(daftar.Length!=33) throw new InvalidDataException("Galeri tidak lengkap");
        using var hasil=new StreamWriter(Path.Combine(akar,"Gudang/pacu17.tsv"));
        hasil.WriteLine("Kode\tAwal\tTambahan\tDilepas\tDekat\tAntrean tertinggi\tAntrean akhir");
        foreach(var kode in daftar)
        {
            var peta=new GameObject(kode).AddComponent<Wilayah>();
            var muat=peta.Muat(kode);
            while(muat.MoveNext()) yield return null;
            // Beri waktu hingga 10 detik simulasi untuk menyiapkan halaman awal.
            for(int i=0;i<300 && peta.Menunggu>0;i++)
            {
                peta.Ikuti(peta.Awal);
                if(i%6==5) yield return null;
            }
            int awal=peta.Dimuat,tertinggi=peta.Menunggu;
            // 10 m per detik, 30 langkah simulasi per detik, empat arah pergi pulang.
            foreach(var arah in new[]{Vector3.forward,Vector3.right,Vector3.back,Vector3.left})
            {
                for(int i=1;i<=288;i++)
                {
                    float jarak=Mathf.Min(i,288-i)/3f;
                    peta.Ikuti(peta.Awal+arah*jarak,true);
                    tertinggi=Mathf.Max(tertinggi,peta.Menunggu);
                    if(i%12==0) yield return null;
                }
            }
            hasil.WriteLine($"{kode}\t{awal}\t{peta.Dimuat-awal}\t{peta.Dilepas}\t{peta.MuatDekat}\t{tertinggi}\t{peta.Menunggu}");
            hasil.Flush();
            Debug.Log($"UJI pemuatan {kode} dekat {peta.MuatDekat}");
            UnityEngine.Object.Destroy(peta.gameObject);
            yield return null;
            var lepas=Resources.UnloadUnusedAssets();
            while(!lepas.isDone) yield return null;
        }
    }
}
