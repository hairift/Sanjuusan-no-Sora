using System.Collections;
using UnityEngine;

public partial class Perjalanan
{
    readonly (string nama, float jarak, float jeda, int daya)[] perlengkapan =
    {
        ("Katana",2.25f,.52f,24), ("Tombak",3.25f,.68f,26),
        ("Kapak",1.95f,.88f,40), ("Busur",13,.81f,21),
        ("Belati",1.55f,.32f,16), ("Palu",2,.94f,46),
        ("KapakTombak",3,.86f,36), ("Gada",1.85f,.61f,30)
    };
    GameObject panah;
    int panahKena;
    int senjata;
    GameObject[] persediaan;

    void SiapkanSenjata()
    {
        panah = new GameObject("Panah");
        panah.AddComponent<MeshFilter>().sharedMesh = ModelMint.Baca("Panah");
        panah.AddComponent<MeshRenderer>().sharedMaterial = ModelMint.Bahan("Panah");
        panah.SetActive(false);
        persediaan = new GameObject[perlengkapan.Length];
        for (int i = 0; i < persediaan.Length; i++)
        {
            string nama = perlengkapan[i].nama;
            var benda = new GameObject(nama);
            benda.AddComponent<MeshFilter>().sharedMesh = ModelMint.Baca(nama);
            benda.AddComponent<MeshRenderer>().sharedMaterial = ModelMint.Bahan(nama);
            benda.SetActive(false);
            persediaan[i] = benda;
        }
    }

    void Pakai(int indeks, bool beriTahu = true)
    {
        persediaan[senjata].SetActive(false);
        senjata = Mathf.Clamp(indeks,0,persediaan.Length-1);
        Pemain.Pegang(persediaan[senjata].transform);
        persediaan[senjata].SetActive(!berkuda);
        if (!beriTahu) return;
        Efek(koleksi["sword-unsheathe"],Posisi,.45f);
        BeriPesan(perlengkapan[senjata].nama);
    }

    void KendaliSenjata()
    {
        for (int i=0; i<persediaan.Length; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1+i)) Pakai(i);
    }

    readonly RaycastHit[] benturanPanah = new RaycastHit[16];

    bool AdaPenghalang(Vector3 dari, Vector3 ke, out Vector3 titik)
    {
        Vector3 selisih = ke-dari;
        titik = ke;
        float dekat = selisih.magnitude;
        if (dekat < .0001f) return false;
        int jumlah = Physics.RaycastNonAlloc(dari,selisih/dekat,benturanPanah,dekat,
            Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        bool tertahan = false;
        for (int i=0;i<jumlah;i++)
        {
            var kena = benturanPanah[i];
            if (kena.collider == tubuh || kena.distance>dekat) continue;
            titik = kena.point;
            dekat = kena.distance;
            tertahan = true;
        }
        return tertahan;
    }

    IEnumerator LepasPanah(bool membidik,Penyerbu anggota=null)
    {
        var awal = persediaan[senjata].transform.position;
        var tujuan=anggota?.orang ?? musuh;
        var akhir = membidik ? tujuan.transform.position+Vector3.up :
            awal+Pemain.transform.forward*perlengkapan[senjata].jarak;
        var lintasan = akhir-awal;
        float durasi = Mathf.Max(.12f,lintasan.magnitude/24);
        int kerusakan = Daya(senjata);
        panah.SetActive(true);
        panah.transform.position = awal;
        float t = 0;
        while (t<1)
        {
            if (layar!=Layar.Dunia && layar!=Layar.Jeda) {panah.SetActive(false);yield break;}
            t=Mathf.Min(1,t+Time.deltaTime/durasi);
            var titik=awal+t*lintasan+Vector3.up*(4.9f*durasi*durasi*t*(1-t));
            if (AdaPenghalang(panah.transform.position,titik,out var kena))
            {
                Bentur(kena);
                panah.SetActive(false);
                yield break;
            }
            panah.transform.position=titik;
            panah.transform.up = lintasan+Vector3.up*(4.9f*durasi*durasi*(1-2*t));
            yield return null;
        }
        panah.SetActive(false);
        if (membidik && tujuan && (anggota!=null || sedangBertarung) &&
            Vector3.Distance(akhir,tujuan.transform.position+Vector3.up)<1.25f)
        {
            panahKena++;
            if(anggota!=null) PukulRonda(anggota,kerusakan);
            else Lukai(kerusakan);
        }
    }
}
