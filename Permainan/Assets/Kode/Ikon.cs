using UnityEngine;

public partial class Perjalanan
{
    readonly Texture2D[] potret = new Texture2D[2];
    readonly Texture2D[] ikon = new Texture2D[8];

    // Garis tepi hanya berasal dari siluet model yang direkam kamera ortografis.
    static void TerangiIkon(Texture2D gambar)
    {
        int sisi=gambar.width;
        var asal=gambar.GetPixels32();
        var hasil=(Color32[])asal.Clone();
        for(int y=2;y<sisi-2;y++)
        for(int x=2;x<sisi-2;x++)
        {
            int i=y*sisi+x;
            var warna=asal[i];
            if(warna.a>90)
            {
                hasil[i]=new Color32((byte)(148+warna.r*.41f),(byte)(116+warna.g*.52f),(byte)(79+warna.b*.66f),255);
                continue;
            }
            bool tepi=false;
            for(int a=-2;a<=2 && !tepi;a++)
            for(int b=-2;b<=2;b++)
            {
                if(a*a+b*b<=4 && asal[i+a*sisi+b].a>90) {tepi=true; break;}
            }
            if(tepi) hasil[i]=new Color32(255,228,164,245);
        }
        gambar.SetPixels32(hasil);
    }

    // Render sekali dari model asli saat permainan dimulai.
    void SiapkanIkon()
    {
        var kamera = new GameObject("Kamera ikon").AddComponent<Camera>();
        kamera.enabled = false;
        kamera.clearFlags = CameraClearFlags.SolidColor;
        kamera.backgroundColor = Color.clear;
        kamera.cullingMask = 1 << 30;
        kamera.orthographic = true;
        kamera.nearClipPlane = .05f;
        kamera.farClipPlane = 8;
        var lama = RenderTexture.active;
        var kanvas = RenderTexture.GetTemporary(128,128,24,RenderTextureFormat.ARGB32);
        kamera.targetTexture = kanvas;
        var objek = new GameObject("Peraga") { layer = 30 };
        var jala = objek.AddComponent<MeshFilter>();
        var rupa = objek.AddComponent<MeshRenderer>();

        Texture2D Rekam(Mesh bentuk, Material bahan, Vector3 pusat, float ukuran, Quaternion rotasi,bool senjata=false)
        {
            jala.sharedMesh = bentuk;
            rupa.sharedMaterial = bahan;
            kamera.orthographicSize = ukuran;
            kamera.transform.SetPositionAndRotation(pusat - rotasi*Vector3.forward*4, rotasi);
            kamera.Render();
            RenderTexture.active = kanvas;
            var gambar = new Texture2D(128,128,TextureFormat.RGBA32,false);
            gambar.ReadPixels(new Rect(0,0,128,128),0,0);
            if(senjata) TerangiIkon(gambar);
            gambar.Apply(false,true);
            return gambar;
        }

        for (int i=0; i<tokoh.Length; i++)
        {
            var orang = tokoh[i].GetComponent<SkinnedMeshRenderer>();
            potret[i] = Rekam(orang.sharedMesh,orang.sharedMaterial,Vector3.up*(i==0?1.5f:1.42f),
                .31f,Quaternion.Euler(4,163,0));
        }
        for (int i=0; i<persediaan.Length; i++)
        {
            var bentuk = persediaan[i].GetComponent<MeshFilter>().sharedMesh;
            var bahan = persediaan[i].GetComponent<MeshRenderer>().sharedMaterial;
            ikon[i] = Rekam(bentuk,bahan,bentuk.bounds.center,bentuk.bounds.size.y*.48f,
                Quaternion.Euler(0,90,42),true);
        }
        kamera.targetTexture = null;
        RenderTexture.active = lama;
        RenderTexture.ReleaseTemporary(kanvas);
        rupa.enabled = false;
        Destroy(objek);
        Destroy(kamera.gameObject);
    }

    void BilahSenjata()
    {
        for (int i=0; i<ikon.Length; i++)
        {
            int x = 40+i*52;
            Gambar(new Rect(x,558,45,45),i==senjata?emas:tinta,bulat);
            Gambar(new Rect(x+2,560,41,41),tinta,bulat);
            Gambar(new Rect(x+5,563,35,35),Color.white,ikon[i]);
            Tulis(x,588,(i+1).ToString(),13,gading,true);
        }
    }
}
