using System.Collections;
using UnityEngine;

public partial class Perjalanan
{
    bool pacuLulus;

    static int HitungTiang()
    {
        int jumlah=0;
        foreach(float x in new[]{-2.9f,2.9f})
            foreach(float z in new[]{-35.7f,-32.3f})
            {
                // Koordinat sumbu empat tiang pada model asli Kuil Myouren.
                var sinar=new Ray(new Vector3(x,2.5f,z-1),Vector3.forward);
                var sekitar=Physics.OverlapSphere(new Vector3(x,2.5f,z),.55f);
                foreach(var permukaan in sekitar)
                {
                    var ukuran=permukaan.bounds.size;
                    if(ukuran.y<4 || ukuran.x>1 || ukuran.z>1 ||
                       !permukaan.Raycast(sinar,out _,1.5f)) continue;
                    jumlah++;
                    break;
                }
            }
        return jumlah;
    }

    IEnumerator UjiLintasLadang()
    {
        if(!berkuda) Tunggangan();
        if(!berkuda) Tunggangan();
        var awal=Posisi;
        int dekat=wilayah.MuatDekat,awalBlok=wilayah.Dimuat;
        float panjang=0,bentang=0,macet=0;
        int antrean=0;
        dayaKage=100;
        lelah=false;
        pacuUji=true;
        langkahUji=Vector3.forward;
        double mulai=Time.realtimeSinceStartupAsDouble;
        int bingkai=0;
        float akhir=Time.time+32;
        while(berkuda && Time.time<akhir)
        {
            var sebelum=Posisi;
            yield return null;
            bingkai++;
            float gerak=Vector3.ProjectOnPlane(Posisi-sebelum,Vector3.up).magnitude;
            if(gerak>1.5f || Posisi.y<awal.y-18) break;
            if(tubuh.isGrounded) panjang+=gerak;
            bentang=Mathf.Max(bentang,Vector3.ProjectOnPlane(Posisi-awal,Vector3.up).magnitude);
            antrean=Mathf.Max(antrean,wilayah.Menunggu);
            macet=gerak<.01f?macet+Time.deltaTime:0;
            if(macet>.35f)
            {
                langkahUji=Quaternion.Euler(0,63,0)*langkahUji;
                macet=0;
            }
        }
        pacuUji=false;
        langkahUji=Vector3.zero;
        double laju=bingkai/(Time.realtimeSinceStartupAsDouble-mulai);
        yield return new WaitForSeconds(.7f);
        Debug.Log($"UJI ladang {kodeKini} jarak {panjang:F1} bentang {bentang:F1} FPS {laju:F1} blok {wilayah.Dimuat-awalBlok} dekat {wilayah.MuatDekat-dekat} antrean {antrean} tanah {tubuh.isGrounded}");
        if(berkuda) Tunggangan();
    }

    IEnumerator PacuLintasan(float batasBawah,float batasAtas)
    {
        if(!berkuda) Tunggangan();
        if(!berkuda) Tunggangan();
        dayaKage=100;
        lelah=false;
        langkahUji=Vector3.forward;
        pacuUji=true;
        float batas=Time.time+24;
        float diam=0,jarakTempuh=0;
        float rendah=Posisi.z,tinggi=Posisi.z;
        int kayu=0,rumput=0,batu=0,lain=0,bingkai=0;
        double mulai=Time.realtimeSinceStartupAsDouble;
        bool habis=false,pulih=false;
        while(Time.time<batas)
        {
            if(Posisi.z>=batasAtas || (diam>.35f && langkahUji.z>0)) langkahUji=Vector3.back;
            else if(Posisi.z<=batasBawah || diam>.35f) langkahUji=Vector3.forward;
            if(diam>.35f) diam=0;
            var sebelum=Posisi;
            yield return null;
            bingkai++;
            float gerak=Mathf.Abs(Posisi.z-sebelum.z);
            diam=gerak<.002f?diam+Time.deltaTime:0;
            if(gerak<1.5f) jarakTempuh+=gerak;
            rendah=Mathf.Min(rendah,Posisi.z);
            tinggi=Mathf.Max(tinggi,Posisi.z);
            if(lelah) habis=true;
            if(habis && !lelah) pulih=true;
            if(!tubuh.isGrounded || gerak<.002f) continue;
            switch(wilayah.Permukaan(Posisi))
            {
                case 112: kayu++; break;
                case 176: rumput++; break;
                case 224: batu++; break;
                default: lain++; break;
            }
        }
        double laju=bingkai/(Time.realtimeSinceStartupAsDouble-mulai);
        langkahUji=Vector3.zero;
        pacuUji=false;
        yield return new WaitForSeconds(.55f);
        float rentang=tinggi-rendah;
        pacuLulus=berkuda && tubuh.isGrounded && habis && pulih && jarakTempuh>100 && rentang>5;
        Debug.Log($"UJI perjalanan {kodeKini} {pacuLulus} {Pemain.name} jarak {jarakTempuh:F1} bentang {rentang:F1} FPS {laju:F1} kayu {kayu} rumput {rumput} batu {batu} lain {lain} habis {habis} pulih {pulih} tanah {tubuh.isGrounded}");
        if(berkuda) Tunggangan();
    }
}
