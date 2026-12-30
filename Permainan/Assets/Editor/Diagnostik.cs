using UnityEditor;
using UnityEngine;
using System.IO;

public static class Diagnostik
{
    public static void Ukur()
    {
        var kamera=new GameObject().AddComponent<Camera>();
        kamera.transform.position=new Vector3(0,1,-4);
        kamera.clearFlags=CameraClearFlags.SolidColor;
        kamera.backgroundColor=Color.gray;
        var tujuan=new RenderTexture(640,360,24);
        kamera.targetTexture=tujuan;
        var tokoh=Tokoh.Pasang("Rogue",Vector3.zero);
        var gerak=tokoh.GetComponentInChildren<Animation>();
        gerak.Play("Idle");
        gerak.Sample();
        foreach(var skala in new[]{.008f,.8f,1f})
        {
            gerak.transform.localScale=Vector3.one*skala;
            var r=tokoh.GetComponentInChildren<SkinnedMeshRenderer>();
            var hasil=new Mesh();
            r.BakeMesh(hasil,false);
            Debug.Log("BATAS "+skala+" "+r.name+" "+r.bounds+" "+r.transform.TransformPoint(hasil.bounds.center)+" "+r.transform.TransformVector(hasil.bounds.size)+" "+r.transform.lossyScale+" "+r.bones[0].position);
            kamera.Render();
            var gambar=new Texture2D(640,360);
            RenderTexture.active=tujuan;
            gambar.ReadPixels(new Rect(0,0,640,360),0,0);
            gambar.Apply();
            File.WriteAllBytes("../Gudang/hasil"+(int)(skala*1000)+".png",gambar.EncodeToPNG());
        }
    }
}
