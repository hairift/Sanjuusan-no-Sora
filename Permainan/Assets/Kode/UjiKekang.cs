using System.Collections;
using UnityEngine;

public partial class Perjalanan
{
    IEnumerator UjiKekang()
    {
        yield return Mulai(false);
        yield return new WaitForSeconds(.6f);
        Tunggangan();
        bool aman=berkuda;
        var jala=new Mesh();
        var rupa=kuda.GetComponent<SkinnedMeshRenderer>();
        var bobot=rupa.sharedMesh.boneWeights;
        for(int i=0;i<2;i++)
        {
            Pilih(i);
            yield return new WaitForSeconds(.32f);
            yield return Potret("Pelana"+Pemain.name);
            yield return Potret("Tali"+Pemain.name);
            yield return Potret("Tali"+Pemain.name+"Kiri");
            pacuUji=true;
            langkahUji=Vector3.back;
            float terbesar=0;
            for(int j=0;j<18;j++)
            {
                yield return new WaitForEndOfFrame();
                if(Posisi.z< -5) langkahUji=Vector3.forward;
                if(Posisi.z>3) langkahUji=Vector3.back;
                rupa.BakeMesh(jala);
                var titik=jala.vertices;
                for(int sisi=0;sisi<2;sisi++)
                {
                    float dekat=float.PositiveInfinity;
                    var tangan=kuda.transform.InverseTransformPoint(Pemain.Telapak(sisi==0?1:-1));
                    for(int v=0;v<titik.Length;v++)
                        if(bobot[v].boneIndex0==10+sisi && bobot[v].weight0>.99f)
                            dekat=Mathf.Min(dekat,Vector3.Distance(titik[v],tangan));
                    terbesar=Mathf.Max(terbesar,dekat);
                }
            }
            aman &= terbesar<.025f && kuda.Tali.Pengendara==Pemain && !persediaan[senjata].activeSelf;
            Debug.Log($"UJI tali {Pemain.name} jarak terbesar ke titik telapak {terbesar*1000:F1} mm");
            pacuUji=false;
            langkahUji=Vector3.zero;
        }
        Destroy(jala);
        Tunggangan();
        yield return new WaitForSeconds(.3f);
        yield return Potret("LepasKekang");
        aman &= !berkuda && kuda.Tali.Pengendara==null && persediaan[senjata].activeSelf;
        Debug.Log("UJI kekang "+aman);
        if(System.IO.File.Exists(Wilayah.Jalur("W21")))
        {
            TandaiRute("06");
            Simpan();
            bool arah=ruteAktif?.Length==5 && ruteAktif[1]=="W21" && BacaSimpanan().tujuanRute=="06";
            if(!berkuda) Tunggangan();
            if(!berkuda) Tunggangan();
            Tempatkan(new Vector3(0,.12f,9));
            yield return new WaitForSeconds(.5f);
            PeriksaJalur();
            bool gerbang=terdekat!=null && terdekat.tujuan=="W21";
            if(gerbang) yield return LewatiGerbang(terdekat);
            yield return new WaitForSeconds(.5f);
            bool lanjut=kodeKini=="W21" && berkuda && ruteAktif?.Length==4 && ruteAktif[1]=="01";
            TandaiRute("06");
            bool lepas=ruteAktif==null && Rute("06","W22").Length==0;
            Debug.Log($"UJI rute {arah} gerbang {gerbang} berkuda {lanjut} batal {lepas}");
            aman &= arah && gerbang && lanjut && lepas;
            yield return Kunjungi("01",new Vector3(0,2.2f,0));
            yield return new WaitForSeconds(.8f);
            int kayu=0;
            for(int x=-7;x<=7;x++)
                for(int z=-1;z<=9;z++)
                    if(wilayah.Permukaan(new Vector3(x,2.2f,z))==112) kayu++;
            Debug.Log($"UJI kayu Hakurei {kayu} dari 165 sampel");
            aman &= kayu>0;
            Pilih(0);
            yield return Kunjungi("01",ulang:true);
            yield return new WaitForSeconds(.8f);
            yield return PacuLintasan(-41,-22);
            aman &= pacuLulus;
            if(System.IO.File.Exists(Wilayah.Jalur("08")))
            {
                yield return Kunjungi("08");
                int bagianGerbang=wilayah.BagianGerbangSiap();
                int tiang=HitungTiang();
                Debug.Log($"UJI penopang {tiang} bagian {bagianGerbang}");
                aman &= tiang==4 && bagianGerbang>0;
                Pilih(1);
                yield return new WaitForSeconds(.65f);
                var acuan=kuda.transform.position;
                bool lantai=Physics.Raycast(acuan+Vector3.up*.25f,Vector3.down,out var kena,.5f);
                float selisih=lantai?Mathf.Abs(acuan.y-kena.point.y):99;
                bool jalan=tubuh.isGrounded && Mathf.Abs(Posisi.x)<2 && selisih<.1f;
                Debug.Log($"UJI pelataran {jalan} Kage {selisih:F3} meter posisi {Posisi}");
                aman &= jalan;
                yield return Potret("Pelataran");
                BukaDenahBesar();
                yield return PotretLayar("DenahMyouren");
                mata.targetTexture=sasaranUji;
                Pindah(Layar.Dunia);
                yield return PacuLintasan(-70,-29);
                aman &= pacuLulus;
            }
        }
        PlayerPrefs.DeleteKey(Kunci);
        PlayerPrefs.Save();
        Debug.Log("UJI perlengkapan dan rute "+aman);
        Application.Quit(aman?0:2);
    }
}
