using System.Collections;
using System.IO;
using UnityEngine;

public partial class Perjalanan
{
    IEnumerator BukaJudul()
    {
        yield return Mulai(false);
        jam=16.8f;
        CahayaHarian();
        Pindah(Layar.Menu);
        KameraJudul();
    }

    bool judulAktif => layar==Layar.Menu || ((layar==Layar.Pengaturan || layar==Layar.Kredit) && asal==Layar.Menu);

    void KameraJudul()
    {
        float ayun=Mathf.Sin(Time.unscaledTime*.14f);
        mata.transform.position=new Vector3(.64f+ayun*.27f,1.68f+ayun*.095f,-3.6f);
        mata.transform.rotation=Quaternion.Euler(5.5f,-22+ayun*2.8f,0);
    }

    RenderTexture rekam;
    bool merekam;

    IEnumerator PeriksaLayar()
    {
        yield return BukaJudul();
        yield return PotretLayar("Judul");
        yield return Mulai(false);
        if(File.Exists(Wilayah.Jalur("06"))) TandaiRute("06");
        yield return PotretLayar("Permainan");
        BukaDenahBesar();
        UjiDenah();
        yield return PotretLayar("Denah");
        tujuanPribadi=null;
        Pindah(Layar.Dunia);
        if(tujuanRute!=null) TandaiRute(tujuanRute);
        Tempatkan(new Vector3(0,.12f,4.35f));
        putar=0;
        Bicara();
        batasDialog=Time.time+8;
        yield return PotretLayar("Percakapan");
        HentikanDialog();
        Pindah(Layar.Bekal);
        yield return PotretLayar("Bekal");
        asal=Layar.Dunia;
        foto=System.Array.IndexOf(galeri,File.Exists(Wilayah.Jalur("06"))?"06":"W22");
        Pindah(Layar.Galeri);
        yield return PotretLayar("Atlas");
        asal=Layar.Menu;
        Pindah(Layar.Pengaturan);
        yield return PotretLayar("Pengaturan");
        Application.Quit(0);
    }

    IEnumerator PotretLayar(string nama)
    {
        yield return new WaitForSecondsRealtime(2.3f);
        yield return new WaitForEndOfFrame();
        rekam=RenderTexture.GetTemporary(1024,576,24);
        mata.targetTexture=rekam;
        mata.Render();
        RenderTexture.active=rekam;
        GL.PushMatrix();
        GL.LoadPixelMatrix(0,1280,720,0);
        merekam=true;
        GambarLayar();
        merekam=false;
        GL.PopMatrix();
        var gambar=new Texture2D(1024,576,TextureFormat.RGB24,false);
        gambar.ReadPixels(new Rect(0,0,1024,576),0,0);
        gambar.Apply();
        var isi=gambar.EncodeToPNG();
        Destroy(gambar);
        RenderTexture.active=null;
        mata.targetTexture=null;
        RenderTexture.ReleaseTemporary(rekam);
        File.WriteAllBytes(Path.Combine(Application.dataPath,"..",nama+".png"),isi);
        Debug.Log($"UJI tampilan {nama} 1024 x 576 pratinjau bita {isi.Length}");
    }

    // Jendela tersembunyi tidak mempunyai penyangga layar yang bisa direkam.
    // Gunakan koordinat, teks, gambar dan keadaan yang sama dengan menu interaktif.
    Material cetak;
    Font biasa;
    bool judulJepang;
    void AwalCetak(Texture tekstur,Color rona,bool teks=false)
    {
        if(!cetak) cetak=new Material(Resources.Load<Shader>("Tinjauan"));
        cetak.mainTexture=tekstur;
        cetak.SetFloat("_Huruf",teks?1:0);
        cetak.SetPass(0);
        GL.Begin(GL.QUADS);
        GL.Color(rona);
    }

    static void Sudut(float x,float y,Vector2 uv)
    {
        GL.TexCoord2(uv.x,uv.y);
        GL.Vertex3(x,y,0);
    }

    void CetakGambar(Rect r,Texture gambar,Color warna)
    {
        AwalCetak(gambar?gambar:Texture2D.whiteTexture,warna);
        Sudut(r.xMin,r.yMin,Vector2.up);
        Sudut(r.xMax,r.yMin,Vector2.one);
        Sudut(r.xMax,r.yMax,Vector2.right);
        Sudut(r.xMin,r.yMax,Vector2.zero);
        GL.End();
    }

    void CetakTeks(float x,float y,string isi,int ukuran,Color warna,bool tebal)
    {
        if(!biasa) biasa=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var font=judulJepang?kaligrafi:biasa;
        var gaya=tebal?FontStyle.Bold:FontStyle.Normal;
        font.RequestCharactersInTexture(isi,ukuran,gaya);
        for(int i=1;i>=0;i--)
        {
            float kiri=x+2+i, garis=y+ukuran*1.22f+i*2;
            AwalCetak(font.material.mainTexture,i==0?warna:new Color(0,0,0,.72f),true);
            foreach(char tanda in isi)
            {
                if(!font.GetCharacterInfo(tanda,out var hurufCetak,ukuran,gaya)) continue;
                var h=hurufCetak;
                Sudut(kiri+h.minX,garis-h.maxY,h.uvTopLeft);
                Sudut(kiri+h.maxX,garis-h.maxY,h.uvTopRight);
                Sudut(kiri+h.maxX,garis-h.minY,h.uvBottomRight);
                Sudut(kiri+h.minX,garis-h.minY,h.uvBottomLeft);
                kiri+=h.advance;
            }
            GL.End();
        }
    }
}
