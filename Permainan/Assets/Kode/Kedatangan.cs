using UnityEngine;

public partial class Perjalanan
{
    // Cari ruang berpijak dan sudut kamera bebas di sekitar acuan dari peta.
    static Vector3 CariKedatangan(Vector3 acuan, ref float sudut,bool pelana=false)
    {
        var asal = CariPijakan(acuan);
        float terbaik = -1;
        var hasil = asal;
        float arahAwal = sudut;
        for(int jarak=0; jarak<=14; jarak+=2)
        {
            int jumlah = jarak==0 ? 1 : 12;
            for(int i=0; i<jumlah; i++)
            {
                var titik = jarak==0 ? asal : acuan + Quaternion.Euler(0,i*30,0)*Vector3.forward*jarak;
                if(!Physics.Raycast(titik+Vector3.up*2,Vector3.down,out var lantai,20) &&
                   !Physics.Raycast(titik+Vector3.up*20,Vector3.down,out lantai,65)) continue;
                if(lantai.normal.y<.72f) continue;
                var pijakan=lantai.point+Vector3.up*.12f;
                if(Physics.CheckCapsule(pijakan+Vector3.up*.29f,pijakan+Vector3.up*1.43f,.28f)) continue;
                var pusat=pijakan+Vector3.up*1.38f;
                for(int j=0; j<8; j++)
                {
                    float arah=arahAwal+j*45;
                    var rotasi=Quaternion.Euler(14,arah,0);
                    var bahu=pusat+rotasi*Vector3.right*.63f;
                    if(Physics.CheckSphere(bahu,.16f)) continue;
                    float bebas=Physics.SphereCast(bahu,.16f,rotasi*Vector3.back,out var dinding,5)
                        ? dinding.distance : 5;
                    float nilai=bebas-jarak*.12f-Mathf.Min(j,8-j)*.12f;
                    if(pelana && !RuangTubuh(pijakan,2.58f)) nilai-=4;
                    if(nilai<=terbaik) continue;
                    hasil=pijakan;
                    terbaik=nilai;
                    sudut=arah;
                    if(nilai>=4.7f) return hasil;
                }
            }
            if(terbaik>=3.8f) break;
        }
        return hasil;
    }
}
