using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

public partial class Perjalanan
{
    Mesh bunga, lampion;
    GameObject taman;

    static Mesh BacaHiasan(string nama)
    {
        using var data=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>(nama).bytes));
        int jumlah=data.ReadInt32();
        if(jumlah<=0 || data.BaseStream.Length!=4L+jumlah*39L) throw new InvalidDataException("Data hiasan tidak lengkap");
        var titik=new Vector3[jumlah*3];
        var indeks=new int[titik.Length];
        var warna=new Color32[titik.Length];
        for(int i=0;i<titik.Length;i++)
        {
            titik[i]=new Vector3(data.ReadSingle(),data.ReadSingle(),data.ReadSingle());
            indeks[i]=i;
        }
        for(int i=0;i<jumlah;i++)
        {
            var kelopak=new Color32(data.ReadByte(),data.ReadByte(),data.ReadByte(),255);
            warna[i*3]=warna[i*3+1]=warna[i*3+2]=kelopak;
        }
        var bunga=new Mesh {name=nama,indexFormat=IndexFormat.UInt32,vertices=titik,colors32=warna,triangles=indeks};
        bunga.RecalculateNormals();
        bunga.UploadMeshData(true);
        return bunga;
    }

    void OnDestroy()
    {
        BatalkanPramuat();
        if(denah) Destroy(denah);
        if(bunga) Destroy(bunga);
        if(lampion) Destroy(lampion);
    }

    void Tumbuhkan()
    {
        if(taman) Destroy(taman);
        if(!lanjutan || bab<Bab.Sanzu || (kodeKini!="02" && kodeKini!="07" && !(diKuil && bab==Bab.Festival))) return;
        taman=new GameObject("Kebun Suzu");
        taman.transform.SetParent(wilayah.transform);
        if(!bunga) bunga=BacaHiasan("Bunga");
        if(diKuil)
        {
            if(!lampion) lampion=BacaHiasan("Lampion");
            for(int i=0;i<5;i++)
            {
                var lampu=new GameObject("Lampion Sanzu");
                lampu.transform.SetParent(taman.transform);
                lampu.transform.position=new Vector3(0,.03f,-2+3*i);
                lampu.AddComponent<MeshFilter>().sharedMesh=lampion;
                lampu.AddComponent<MeshRenderer>().sharedMaterial=wilayah.Bahan;
            }
        }
        int jumlah=bibit==0?3:5;
        for(int i=0;i<jumlah;i++)
        {
            var asal=diKuil ? new Vector3(i%2==0?-1.22f:1.22f,0,2+i) :
                kodeKini=="02"?wilayah.Awal+new Vector3(-2.4f-i*.49f,0,1.36f) :
                wilayah.Awal+new Vector3((i-2)*.55f,0,2);
            var tanaman=new GameObject("Matahari");
            tanaman.transform.SetParent(taman.transform);
            tanaman.transform.position=CariPijakan(asal)-Vector3.up*.12f;
            tanaman.transform.localScale=Vector3.one*(bibit==0?1.08f:.64f);
            tanaman.transform.rotation=Quaternion.Euler(0,i*31,0);
            tanaman.AddComponent<MeshFilter>().sharedMesh=bunga;
            tanaman.AddComponent<MeshRenderer>().sharedMaterial=wilayah.Bahan;
        }
    }
}
