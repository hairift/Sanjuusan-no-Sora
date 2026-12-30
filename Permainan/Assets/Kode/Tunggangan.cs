using UnityEngine;

public partial class Perjalanan
{
    Tokoh kuda;
    bool berkuda;
    float langkah, dayaKage=100;
    bool lelah;
    float lereng;

    void NapasKage(bool berpacu)
    {
        float beban=musim==1 || musim==5 ? 12 : 9;
        dayaKage=Mathf.Clamp(dayaKage+Time.deltaTime*(berpacu?-beban:berkuda?6:13),0,100);
        if(dayaKage<=0) lelah=true;
        else if(dayaKage>=25) lelah=false;
    }

    void TempatkanKage(Vector3 sisi)
    {
        // Cari lantai untuk kaki depan dan belakang di sisi pemain sebelum menaruh Kage.
        var arah=Pemain.transform.forward;
        Vector3 pilihan=Posisi+sisi*1.55f;
        float nilaiTerbaik=float.NegativeInfinity;
        float kemiringan=0;
        for(int i=0;i<16;i++)
        {
            int giliran=i%2==0?i/2:-(i+1)/2;
            var pusat=Posisi+Quaternion.Euler(0,giliran*22.5f,0)*sisi*1.55f;
            if(!Physics.Raycast(pusat+Vector3.up*.85f,Vector3.down,out var tanah,2.25f)
               || tanah.normal.y<.7f) continue;
            var titik=tanah.point+Vector3.up*.025f;
            float nilai=-Mathf.Abs(giliran)*.08f-Mathf.Abs(titik.y-Posisi.y);
            if(!Physics.CheckCapsule(titik+Vector3.up*.49f,titik+Vector3.up*1.57f,.4f)) nilai+=2;
            float sudut=0;
            if(Physics.Raycast(titik+arah*.72f+Vector3.up*.55f,Vector3.down,out var depan,1.12f)
                && Physics.Raycast(titik-arah*.72f+Vector3.up*.55f,Vector3.down,out var belakang,1.12f))
            {
                float beda=depan.point.y-belakang.point.y;
                sudut=-Mathf.Atan2(beda,1.44f)*Mathf.Rad2Deg;
                nilai+=1-Mathf.Abs(beda);
            }
            if(nilai<=nilaiTerbaik) continue;
            nilaiTerbaik=nilai;
            pilihan=titik;
            kemiringan=sudut;
            if(nilai>2.86f) break;
        }
        if(float.IsNegativeInfinity(nilaiTerbaik)) pilihan=Posisi;
        kuda.transform.SetPositionAndRotation(pilihan,Pemain.transform.rotation*Quaternion.Euler(kemiringan,0,0));
    }

    void Tunggangan()
    {
        if(!berkuda && Jarak(kuda)>2.6f)
        {
            TempatkanKage(Pemain.transform.forward);
            BeriPesan("Kage sudah dekat. Tekan F untuk naik.");
            return;
        }
        sisaLangkah=0;
        berkuda=!berkuda;
        kuda.Tali.Pengendara=berkuda?Pemain:null;
        persediaan[senjata].SetActive(!berkuda);
        tubuh.height=berkuda?2.58f:1.72f;
        tubuh.center=Vector3.up*(tubuh.height*.5f+.03f);
        if(berkuda)
        {
            kuda.transform.SetParent(tubuh.transform,false);
            kuda.transform.localPosition=Vector3.zero;
            Pemain.Main("Menunggang");
            lereng=langkah=0;
        }
        else
        {
            kuda.transform.SetParent(null,true);
            kuda.transform.rotation=Pemain.transform.rotation;
            kuda.Main("Diam");
            foreach(var orang in tokoh) orang.transform.localPosition=Vector3.zero;
            Pemain.Main("Diam");
            tubuh.Move(Pemain.transform.right*.84f);
        }
    }

    void GerakKuda(bool jalan,bool lari,float jarakGerak)
    {
        var hadap=Pemain.transform.forward;
        float kemiringan=0;
        var asal=Posisi+Vector3.up*.82f;
        if(Physics.Raycast(asal+hadap*.32f,Vector3.down,out var depan,1.7f) &&
           Physics.Raycast(asal-hadap*.8f,Vector3.down,out var belakang,1.7f))
            kemiringan=Mathf.Clamp(Mathf.Atan2(depan.point.y-belakang.point.y,1.12f)*Mathf.Rad2Deg,-18,18);
        lereng=Mathf.MoveTowards(lereng,kemiringan,Time.deltaTime*48);
        kuda.transform.rotation=Pemain.transform.rotation*Quaternion.Euler(-lereng,0,0);
        kuda.Main(jalan?(lari?"Lari":"Jalan"):"Diam");
        Pemain.Main("Menunggang");
        langkah=Mathf.Repeat(langkah+jarakGerak*(2*Mathf.PI/(lari?5.4f:2.7f)),Mathf.PI*2);
        kuda.FaseKuda=langkah;
        float ayun=jalan?Mathf.Sin(langkah*2)*(lari?.03f:.018f):0;
        var pelana=kuda.transform.TransformPoint(0,1.53f+ayun,-.23f);
        Pemain.transform.position=pelana-Vector3.up*.79f;
    }
}
