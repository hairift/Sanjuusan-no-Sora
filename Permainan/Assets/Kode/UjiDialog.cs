using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class Perjalanan
{
    bool dialogLulus;

    IEnumerator UjiDialog()
    {
        var tokoh=new HashSet<string>();
        int lengkap=0;
        foreach(var pasangan in naskah)
        {
            tokoh.Add(pasangan.Value.tokoh);
            var klip=Resources.Load<AudioClip>("SulihSuara/"+pasangan.Key);
            if(klip && klip.channels==1 && klip.length>.35f) lengkap++;
            if(lengkap%12==0) yield return null;
        }
        Pindah(Layar.Dunia);
        Pilih(0);
        pengaturDialog=1;
        tingkatMusik=1;
        BeriPesan("@daichi_selatan");
        yield return new WaitForSeconds(.2f);
        bool redup=tingkatMusik<.8f;
        Pindah(Layar.Jeda);
        float waktu=Time.time;
        yield return new WaitForSecondsRealtime(.14f);
        bool jeda=sedangBicara && terakhir=="daichi_selatan" && Mathf.Approximately(waktu,Time.time);
        Pindah(Layar.Dunia);
        batasDialog=Time.time-1;
        PerbaruiDialog();
        bool ren=terakhir=="ren_jawab";
        Pilih(1);
        BeriPesan("@mio_hilang");
        batasDialog=Time.time-1;
        PerbaruiDialog();
        bool aya=terakhir=="aya_janji";
        HentikanDialog();
        yield return new WaitForSeconds(.6f);
        int cabang=0;
        foreach(var pembuka in new[]{"yui_batu","suzu_kebun","mio_lonceng"})
        for(int pemain=0;pemain<2;pemain++)
        foreach(bool arah in new[]{true,false})
        {
            Pilih(pemain);
            Ucapkan(pembuka);
            string bagian=arah?"_arah":"_asal";
            string jawaban=pencerita+bagian;
            PilihKisah(arah);
            bool sesuai=terakhir==(pemain==0?"ren":"aya")+bagian;
            foreach(string baris in new[]{jawaban,jawaban+"2",null})
            {
                batasDialog=Time.time-1;
                PerbaruiDialog();
                sesuai &= baris==null?!sedangBicara:terakhir==baris;
            }
            if(sesuai) cabang++;
        }
        Debug.Log($"UJI pilihan {cabang} dari 12");
        yield return new WaitForSeconds(.6f);
        dialogLulus=cabang==12 && lengkap==naskah.Count && lengkap==104 && tokoh.Count==9 && gagalDialog==0
            && redup && jeda && ren && aya && !sedangBicara && tingkatMusik==1;
        Debug.Log($"UJI dialog {dialogLulus} klip {lengkap} tokoh {tokoh.Count} jeda {jeda} redup {redup} Ren {ren} Aya {aya} ucapan {jumlahDialog} gagal {gagalDialog}");
    }
}
