using System.Collections;
using UnityEngine;

public partial class Perjalanan
{
    IEnumerator UjiGerbang()
    {
        yield return Mulai(false);
        int jumlah=0,berhasil=0,pasangan=0,menunggang=0;
        foreach(string kode in galeri)
        {
            var daftar=BacaJalur(kode).gerbang;
            for(int i=0;i<daftar.Length;i++)
            {
                if(berkuda) Tunggangan();
                var pintu=daftar[i];
                var balik=PasanganGerbang(kode,pintu);
                if(balik!=null) pasangan++;

                Pilih(jumlah%2);
                yield return Kunjungi(kode,null,pintu,true);
                yield return new WaitForSeconds(.38f);
                PeriksaJalur();
                float awal=Vector3.Distance(Posisi,pintu.posisi);
                bool siap=terdekat==pintu && tubuh.isGrounded;
                tubuh.enabled=false;
                bool ruang=RuangTubuh(tubuh.transform.position,2.58f);
                tubuh.enabled=true;
                if(ruang && !berkuda) Tunggangan();
                bool naik=berkuda;
                if(jumlah==0)
                {
                    // Simulasikan kehilangan jangkauan saat masih menyiapkan sisi lain.
                    DekatiGerbang();
                    var awalTunggu=LewatiGerbang(pintu);
                    bool masihMenunggu=awalTunggu.MoveNext() && bacaSeberang!=null;
                    terdekat=null;
                    bool batal=masihMenunggu && !awalTunggu.MoveNext() && !menantiGerbang &&
                        kodeKini==kode && layar==Layar.Dunia && tubuh.enabled;
                    Debug.Log($"UJI batal gerbang {batal}");
                    if(!batal) { Application.Quit(2); yield break; }
                    PeriksaJalur();
                }
                bool ukur=jumlah%12==0;
                if(ukur)
                {
                    float batas=Time.realtimeSinceStartup+60;
                    do
                    {
                        DekatiGerbang();
                        if(bacaSeberang==null) break;
                        yield return null;
                    } while(Time.realtimeSinceStartup<batas);
                }
                if(jumlah%12==1)
                {
                    DekatiGerbang();
                    Debug.Log($"UJI pramuat sebagian {kode} {pintu.tujuan} tersisa {bacaSeberang!=null}");
                }
                int sebelum=tibaLangsung;
                double mulai=Time.realtimeSinceStartupAsDouble;
                yield return LewatiGerbang(pintu);
                if(ukur) Debug.Log($"UJI pramuat {kode} {pintu.tujuan} langsung {tibaLangsung>sebelum} waktu {(Time.realtimeSinceStartupAsDouble-mulai)*1000:F1} ms");
                yield return new WaitForSeconds(.42f);
                PeriksaJalur();
                float akhir=balik==null?0:Vector3.Distance(Posisi,balik.posisi);
                bool tiba=kodeKini==pintu.tujuan && tubuh.isGrounded && (balik==null || terdekat==balik);
                if(naik && berkuda) menunggang++;
                if(siap && tiba) berhasil++;
                jumlah++;
                Debug.Log($"UJI lintasan {kode} {i+1} {pintu.tujuan} {pintu.balik} {Pemain.name} asal {siap} {awal:F2} tujuan {tiba} {akhir:F2} naik {naik} {berkuda}");
            }
        }
        bool lulus=tibaLangsung==67 && jumlah==67 && berhasil==jumlah && pasangan==34 && menunggang>0;
        Debug.Log($"UJI gerbang {lulus} selesai {berhasil} dari {jumlah} berpasangan {pasangan} berkuda {menunggang}");
        Application.Quit(lulus?0:2);
    }
}
