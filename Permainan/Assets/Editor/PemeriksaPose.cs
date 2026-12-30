using System.IO;
using System.Reflection;
using UnityEditor.SceneManagement;
using UnityEngine;

// Uji terpisah dari pemain. Kamera dan model hanya hidup di adegan editor sementara.
public static class PemeriksaPose
{
    static readonly string[] gerak={"Diam","Jalan","Lari","Tangkis","Terpukul","Tumbang","Menunggang","Jurus",
        "Katana","Tombak","Kapak","Busur","Belati","Palu","KapakTombak","Gada"};
    static readonly BindingFlags lingkup=BindingFlags.Instance|BindingFlags.NonPublic;

    static void Atur(Tokoh orang,string nama,float nilai) =>
        typeof(Tokoh).GetField(nama,lingkup).SetValue(orang,nilai);

    static void Contoh(Tokoh orang,float waktu)
    {
        Atur(orang,"waktu",waktu-Time.deltaTime);
        Atur(orang,"fase",waktu*6);
        typeof(Tokoh).GetMethod("LateUpdate",lingkup).Invoke(orang,null);
    }

    // Kamera editor dapat memakai kulit dari bingkai terdahulu saat dirender berulang kali.
    static Mesh Bekukan(Tokoh orang)
    {
        var kulit=orang.GetComponent<SkinnedMeshRenderer>();
        kulit.enabled=false;
        var gambar=new GameObject("Contoh");
        gambar.transform.SetParent(orang.transform,false);
        var bentuk=new Mesh();
        gambar.AddComponent<MeshFilter>().sharedMesh=bentuk;
        gambar.AddComponent<MeshRenderer>().sharedMaterial=kulit.sharedMaterial;
        return bentuk;
    }

    static void PeriksaLereng(Perjalanan permainan,Tokoh kuda,string tujuan)
    {
        using var sumber=new BinaryReader(File.OpenRead(Path.Combine(tujuan,"../lereng.bin")));
        int kode=sumber.ReadInt32(), alamat=sumber.ReadInt32(), salinan=sumber.ReadInt32(), nomor=sumber.ReadInt32();
        Vector3 Baca()=>new Vector3(sumber.ReadSingle(),sumber.ReadSingle(),sumber.ReadSingle());
        var a=Baca();
        var b=Baca();
        var c=Baca();
        var normal=Vector3.Cross(b-a,c-a).normalized;
        var tengah=((b-c).magnitude*a+(c-a).magnitude*b+(a-b).magnitude*c)/
            ((b-c).magnitude+(c-a).magnitude+(a-b).magnitude);
        var lantai=new GameObject("Lereng sumber").AddComponent<MeshCollider>();
        lantai.sharedMesh=new Mesh{vertices=new[]{a-tengah,b-tengah,c-tengah},triangles=new[]{0,1,2}};
        var tubuh=new GameObject("Pijakan lereng").AddComponent<CharacterController>();
        tubuh.enabled=false;
        void AturData(string nama,object nilai)=>typeof(Perjalanan).GetField(nama,lingkup).SetValue(permainan,nilai);
        AturData("tubuh",tubuh);
        AturData("kuda",kuda);
        kuda.gameObject.SetActive(true);
        kuda.transform.SetParent(tubuh.transform,false);
        kuda.transform.localPosition=Vector3.zero;
        Physics.SyncTransforms();
        using var ukur=new StreamWriter(Path.Combine(tujuan,"lereng.tsv"));
        ukur.WriteLine("Wilayah\tBlok\tSalinan\tBidang\tTokoh\tArah\tLangkah\tDerajat\tKiri cm\tKanan cm");
        var gerakkan=typeof(Perjalanan).GetMethod("GerakKuda",lingkup);
        var bentuk=new Mesh();
        foreach(string nama in new[]{"Ren","Aya"})
        {
            var orang=Tokoh.Pasang(nama,Vector3.zero);
            AturData("tokoh",new[]{orang});
            foreach(int arah in new[]{-1,1})
            {
                var maju=Vector3.ProjectOnPlane(-normal*arah,Vector3.up).normalized;
                orang.transform.forward=maju;
                // Editor tidak memajukan waktu di antara panggilan sinkron.
                // Awali pada sudut tunak dan periksa kedua raycast di setiap langkah.
                float acuan=arah*Vector3.Angle(normal,Vector3.up);
                AturData("lereng",acuan);
                for(int i=-5;i<=5;i++)
                {
                    var asal=maju*(i*.15f)+Vector3.up;
                    if(!Physics.Raycast(asal,Vector3.down,out var kena,2) || kena.collider!=lantai)
                        throw new InvalidDataException("Pijakan lereng");
                    tubuh.transform.position=kena.point+Vector3.up*.025f;
                    var titikUkur=tubuh.transform.position+Vector3.up*.82f;
                    if(!Physics.Raycast(titikUkur+maju*.32f,Vector3.down,out var depan,1.7f) ||
                       !Physics.Raycast(titikUkur-maju*.8f,Vector3.down,out var belakang,1.7f))
                        throw new InvalidDataException("Sampel kaki kuda tidak lengkap");
                    float ukurLantai=Mathf.Atan2(depan.point.y-belakang.point.y,1.12f)*Mathf.Rad2Deg;
                    if(Mathf.Abs(ukurLantai-acuan)>.1f) throw new InvalidDataException("Sudut lantai keliru");
                    gerakkan.Invoke(permainan,new object[]{true,false,.15f});
                    Contoh(orang,.28f);
                    orang.GetComponent<SkinnedMeshRenderer>().BakeMesh(bentuk);
                    float kiri=10,kanan=10;
                    foreach(var titik in bentuk.vertices)
                    {
                        var dunia=orang.transform.TransformPoint(titik);
                        float jarak=Vector3.Dot(dunia,normal);
                        if(titik.x<0) kiri=Mathf.Min(kiri,jarak);
                        else kanan=Mathf.Min(kanan,jarak);
                    }
                    float sudut=(float)typeof(Perjalanan).GetField("lereng",lingkup).GetValue(permainan);
                    if(Mathf.Abs(sudut-ukurLantai)>.1f || kiri<=0 || kanan<=0 || Mathf.Abs(kiri-kanan)>.08f)
                        throw new InvalidDataException("Pijakan penunggang "+nama);
                    ukur.WriteLine($"{kode:D2}\t{alamat}\t{salinan}\t{nomor}\t{nama}\t{arah}\t{i}\t{sudut:F2}\t{kiri*100:F1}\t{kanan*100:F1}");
                }
            }
            orang.gameObject.SetActive(false);
        }
    }

    public static void Jalankan()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        string tujuan=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Gudang/Pose"));
        Directory.CreateDirectory(tujuan);
        // Gunakan pemeriksa jarak milik permainan dengan dinding fisika khusus uji.
        var perjalanan=new GameObject("Penguji").AddComponent<Perjalanan>();
        var cek=typeof(Perjalanan).GetMethod("AdaPenghalang",lingkup);
        var dinding=new GameObject("Pembatas uji").AddComponent<BoxCollider>();
        dinding.size=new Vector3(2,3,.12f);
        dinding.transform.position=new Vector3(0,1,1);
        Physics.SyncTransforms();
        bool Terhalang(Vector3 awal,Vector3 akhir) =>
            (bool)cek.Invoke(perjalanan,new object[]{awal,akhir,Vector3.zero});
        var kamera=new GameObject("Kamera pemeriksaan").AddComponent<Camera>();
        kamera.enabled=false;
        kamera.clearFlags=CameraClearFlags.SolidColor;
        kamera.backgroundColor=new Color(.21f,.32f,.39f);
        kamera.fieldOfView=42;
        const int sisi=352;
        var sasaran=new RenderTexture(sisi,sisi,24);
        kamera.targetTexture=sasaran;
        Shader.SetGlobalFloat("_Pendar",1);
        Shader.SetGlobalVector("_ArahSurya",new Vector3(.4f,.7f,.6f).normalized);
        var lembar=new Texture2D(sisi*4,sisi*4,TextureFormat.RGB24,false);
        var alat=new GameObject[16];
        for(int i=8;i<16;i++)
        {
            var benda=alat[i]=new GameObject(gerak[i]);
            benda.AddComponent<MeshFilter>().sharedMesh=ModelMint.Baca(gerak[i]);
            benda.AddComponent<MeshRenderer>().sharedMaterial=ModelMint.Bahan(gerak[i]);
            benda.SetActive(false);
        }
        var kuda=Tokoh.Pasang("Kage",Vector3.zero);
        var tubuhKuda=Bekukan(kuda);
        using var data=new StreamWriter(Path.Combine(tujuan,"ukur.tsv"));
        using var kaki=new StreamWriter(Path.Combine(tujuan,"pelana.tsv"));
        kaki.WriteLine("Tokoh\tLereng\tKiri cm\tKanan cm\tLebar cm\tPusat cm");
        using var lintasan=new StreamWriter(Path.Combine(tujuan,"lintasan.tsv"));
        lintasan.WriteLine("Tokoh\tSenjata\tLereng\tWaktu ms\tGenggaman mm\tJarak minimal ke muka dinding mm\tTitik di balik muka dinding");
        int pemeriksaan=0,contohAlat=0;
        data.WriteLine("Tokoh\tPose\tLereng\tJarak telapak mm\tY minimum\tY maksimum");
        foreach(string nama in new[]{"Ren","Aya"})
        {
            var orang=Tokoh.Pasang(nama,Vector3.zero);
            var jala=Bekukan(orang);
            var rupa=orang.GetComponent<SkinnedMeshRenderer>();
            foreach(int sudut in new[]{0,15,-15})
            {
                for(int i=0;i<gerak.Length;i++)
                {
                    bool naik=i==6;
                    kuda.gameObject.SetActive(naik);
                    kuda.transform.rotation=Quaternion.Euler(-sudut,0,0);
                    orang.transform.position=naik?kuda.transform.TransformPoint(0,1.53f,-.23f)-Vector3.up*.79f:Vector3.zero;
                    orang.transform.rotation=naik?Quaternion.identity:Quaternion.Euler(-sudut,0,0);
                    if(naik)
                    {
                        kuda.Main("Diam",false);
                        Contoh(kuda,.28f);
                        kuda.Tali.Pengendara=orang;
                    }
                    if(i>=8)
                    {
                        alat[i].SetActive(true);
                        orang.Pegang(alat[i].transform);
                        orang.Gunakan(gerak[i],.56f);
                    }
                    else orang.Main(gerak[i],false);
                    Atur(orang,"laju",i==2?1:i==1?.63f:0);
                    float selisih=0;
                    foreach(float waktu in new[]{.04f,.14f,.28f,.42f,.54f})
                    {
                        Contoh(orang,waktu);
                        if(i<8) continue;
                        var benda=alat[i].transform;
                        float jarak=Vector3.Distance(orang.Telapak(1),benda.position);
                        selisih=Mathf.Max(selisih,jarak);
                        // Uji semua titik yang berada di dalam rentang lebar dan tinggi pembatas.
                        int lewat=0;
                        float sisa=float.PositiveInfinity;
                        foreach(var titik in alat[i].GetComponent<MeshFilter>().sharedMesh.vertices)
                        {
                            var posisi=benda.TransformPoint(titik);
                            if(Mathf.Abs(posisi.x)>1 || posisi.y<-.5f || posisi.y>2.5f) continue;
                            sisa=Mathf.Min(sisa,.94f-posisi.z);
                            if(posisi.z>.94f) lewat++;
                        }
                        if(float.IsInfinity(sisa) || float.IsNaN(sisa)) throw new InvalidDataException("Posisi alat tidak sah");
                        lintasan.WriteLine($"{nama}\t{gerak[i]}\t{sudut}\t{waktu*1000:F0}\t{jarak*1000:F2}\t{sisa*1000:F1}\t{lewat}");
                        contohAlat++;
                    }
                    Contoh(orang,i==5?.64f:.28f);
                    if(naik) typeof(Kekang).GetMethod("LateUpdate",lingkup)?.Invoke(kuda.Tali,null);
                    if(naik) kuda.GetComponent<SkinnedMeshRenderer>().BakeMesh(tubuhKuda);
                    rupa.BakeMesh(jala);
                    jala.RecalculateBounds();
                    if(i>=7)
                    {
                        var asal=orang.transform.position+Vector3.up;
                        var maju=orang.transform.forward*1.5f;
                        if(!Terhalang(asal,asal+maju) || Terhalang(asal,asal+maju*.4f))
                            throw new InvalidDataException("Halangan "+nama+" "+gerak[i]);
                        pemeriksaan++;
                    }
                    if(naik)
                    {
                        // Bandingkan titik sepatu paling bawah terhadap bidang tumpuan kuda.
                        Vector3 kiri=Vector3.up*10,kanan=kiri;
                        foreach(var titik in jala.vertices)
                        {
                            var p=kuda.transform.InverseTransformPoint(orang.transform.TransformPoint(titik));
                            if(p.x<0 && p.y<kiri.y) kiri=p;
                            if(p.x>=0 && p.y<kanan.y) kanan=p;
                        }
                        var duduk=kuda.transform.InverseTransformPoint(orang.transform.TransformPoint(Vector3.up*.79f));
                        kaki.WriteLine($"{nama}\t{sudut}\t{kiri.y*100:F1}\t{kanan.y*100:F1}\t{(kanan.x-kiri.x)*100:F1}\t{duduk.y*100:F1}");
                    }
                    if(float.IsNaN(jala.bounds.size.y) || float.IsInfinity(jala.bounds.size.y) || jala.vertexCount==0 || selisih>.02f)
                        throw new InvalidDataException(nama+" "+gerak[i]+" "+selisih);
                    data.WriteLine($"{nama}\t{gerak[i]}\t{sudut}\t{selisih*1000:F2}\t{jala.bounds.min.y:F3}\t{jala.bounds.max.y:F3}");
                    Vector3 pusat=orang.transform.TransformPoint(0,i==5?.48f:.95f,0);
                    if(naik) pusat=Vector3.up*1.24f;
                    kamera.transform.position=pusat+new Vector3(.8f,.16f,.58f)*(naik?4.15f:i>=8?3.75f:3.04f);
                    kamera.transform.LookAt(pusat);
                    kamera.Render();
                    RenderTexture.active=sasaran;
                    lembar.ReadPixels(new Rect(0,0,sisi,sisi),sisi*(i%4),sisi*(3-i/4));
                    RenderTexture.active=null;
                    if(i>=8) alat[i].SetActive(false);
                }
                lembar.Apply();
                File.WriteAllBytes(Path.Combine(tujuan,nama+sudut+".png"),lembar.EncodeToPNG());
            }
            orang.gameObject.SetActive(false);
        }
        kamera.targetTexture=null;
        sasaran.Release();
        dinding.enabled=false;
        PeriksaLereng(perjalanan,kuda,tujuan);
        if(contohAlat!=240) throw new InvalidDataException("Lintasan kurang");
        if(pemeriksaan!=54) throw new InvalidDataException("Uji dinding kurang");
        Debug.Log("UJI pose 96 selesai dan 54 pasang sinar dinding");
    }
}
