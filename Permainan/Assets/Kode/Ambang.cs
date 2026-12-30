using UnityEngine;

public partial class Perjalanan
{
    Gerbang PasanganGerbang(string asalWilayah,Gerbang pintu)
    {
        // Nomor dari data jalur dimulai dari satu. Nol berarti jalur satu arah.
        if(pintu.balik==0) return null;
        var daftar=BacaJalur(pintu.tujuan).gerbang;
        int nomor=pintu.balik-1;
        if(nomor<0 || nomor>=daftar.Length || daftar[nomor].tujuan!=asalWilayah)
            throw new System.IO.InvalidDataException("Pasangan gerbang salah di "+pintu.tujuan);
        return daftar[nomor];
    }

    static bool RuangTubuh(Vector3 titik,float tinggi)
    {
        return !Physics.CheckCapsule(titik+Vector3.up*.32f,titik+Vector3.up*(tinggi-.26f),.29f,
            Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
    }

    // Prioritaskan sisi dalam pintu, ruang pelana, dan jarak yang masih terjangkau tombol G.
    static bool PijakanGerbang(Gerbang pintu,out Vector3 masuk,out float sudut)
    {
        var arah=Vector3.ProjectOnPlane(-pintu.keluar,Vector3.up);
        if(arah.sqrMagnitude<.001f) arah=Vector3.forward;
        float dasar=Mathf.Atan2(arah.x,arah.z)*Mathf.Rad2Deg;
        float terbaik=float.NegativeInfinity;
        masuk=pintu.posisi;
        sudut=dasar;
        for(int ring=0;ring<=10;ring++)
        {
            float radius=ring*.32f;
            for(int j=0;j<(ring==0?1:24);j++)
            {
                float putaran=dasar+j*15;
                var depan=Quaternion.Euler(0,putaran,0)*Vector3.forward;
                var pusat=pintu.posisi+depan*radius;
                for(int k=0;k<3;k++)
                {
                    float atas=k==0?.48f:k==1?3.5f:-.55f;
                    if(!Physics.Raycast(pusat+Vector3.up*atas,Vector3.down,out var kena,atas+3.55f) ||
                       kena.normal.y<.75f) continue;
                    var titik=kena.point+Vector3.up*.09f;
                    float jarak=Vector3.Distance(titik,pintu.posisi);
                    if(jarak>3.46f || !RuangTubuh(titik,1.72f)) continue;
                    float nilai=Vector3.Dot(depan,arah.normalized)-Mathf.Abs(radius-1.6f)-Mathf.Abs(titik.y-pintu.posisi.y);
                    if(RuangTubuh(titik,2.58f)) nilai+=5;
                    if(Physics.Raycast(titik+depan*.65f+Vector3.up*.35f,Vector3.down,out var lanjut,.8f)
                        && lanjut.normal.y>.72f && RuangTubuh(lanjut.point+Vector3.up*.09f,1.72f)) nilai+=2;
                    if(nilai<=terbaik) continue;
                    terbaik=nilai;
                    masuk=titik;
                    sudut=putaran;
                    if(nilai>7.85f) return true;
                }
            }
        }
        return !float.IsNegativeInfinity(terbaik);
    }
}
