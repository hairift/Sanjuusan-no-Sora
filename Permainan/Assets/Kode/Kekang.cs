using UnityEngine;

// Sesudah pose semua tokoh diperbarui, termasuk ketika pengendara berganti.
[DefaultExecutionOrder(150)]
public sealed class Kekang : MonoBehaviour
{
    public Tokoh Pengendara { get; set; }
    readonly Transform[] tali=new Transform[2];
    readonly Transform[] sisiLeher=new Transform[2];
    readonly Vector3[] istirahat=new Vector3[2], turun=new Vector3[2];

    public void Pasang(Transform[] tulang,Transform leher)
    {
        for(int i=0;i<2;i++)
        {
            tali[i]=new GameObject(i==0?"Kekang kanan":"Kekang kiri").transform;
            tali[i].SetParent(leher,false);
            tali[i].position=transform.TransformPoint(i==0?.135f:-.13f,1.205f,.608f);
            istirahat[i]=tali[i].localPosition;
            tulang[10+i]=tali[i];
            sisiLeher[i]=new GameObject(i==0?"Tali leher kanan":"Tali leher kiri").transform;
            sisiLeher[i].SetParent(leher,false);
            sisiLeher[i].position=transform.TransformPoint(i==0?.107f:-.107f,1.213f,.705f);
            turun[i]=sisiLeher[i].localPosition;
            tulang[12+i]=sisiLeher[i];
        }
    }

    // Penampang tali asli di antara dada dan cincin mulut Kage, dalam meter.
    public static bool Bobot(Vector3 p,out BoneWeight hasil)
    {
        hasil=default;
        if(p.z<=.425f || p.z>=.92f) return false;
        float x=Mathf.Abs(p.x);
        if(p.z<.56f)
        {
            if(Mathf.Abs(x-(.312f-.296f*p.z))>.019f ||
               Mathf.Abs(p.y-(1.561f-.616f*p.z))>.019f) return false;
        }
        else if(x<.046f || x>.16f || p.y<1.17f || p.y>1.43f ||
                Mathf.Abs(x-(.284f-.25f*p.z))>.026f) return false;
        float tarik=Mathf.Min(Mathf.InverseLerp(.425f,.595f,p.z),Mathf.InverseLerp(.705f,.62f,p.z));
        float tepi=Mathf.Min(Mathf.InverseLerp(.62f,.705f,p.z),Mathf.InverseLerp(.92f,.705f,p.z));
        float sisa=Mathf.Max(0,1-tarik-tepi);
        float leher=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.27f,.77f,p.z))*
                    Mathf.SmoothStep(0,1,Mathf.InverseLerp(1,1.45f,p.y));
        hasil=new BoneWeight
        {
            boneIndex0=p.x>0?10:11,weight0=tarik,
            boneIndex1=p.x>0?12:13,weight1=tepi,
            boneIndex2=1,weight2=leher*sisa,
            boneIndex3=0,weight3=(1-leher)*sisa
        };
        return true;
    }

    void LateUpdate()
    {
        for(int i=0;i<2;i++)
        {
            if(!Pengendara)
            {
                tali[i].localPosition=istirahat[i];
                sisiLeher[i].localPosition=turun[i];
                continue;
            }
            int sisi=i==0?1:-1;
            tali[i].position=Pengendara.Telapak(sisi);
            // Lewatkan masing-masing tali di sisi surai walau kedua ujung dipegang satu tangan.
            var tangan=transform.InverseTransformPoint(tali[i].position);
            var tepi=new Vector3(.212f*sisi,Mathf.Lerp(1.56f,tangan.y,.29f),.475f);
            sisiLeher[i].position=transform.TransformPoint(tepi);
        }
    }
}
