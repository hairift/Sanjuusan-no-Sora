using UnityEngine;

// Baca amplitudo keluaran kamera pada mode uji. Tidak menyimpan percakapan atau memakai mikrofon.
public sealed class PengukurSuara : MonoBehaviour
{
    volatile float puncak;
    public float Puncak => puncak;
    public void Mulai() => puncak=0;
    void OnAudioFilterRead(float[] sampel,int kanal)
    {
        float maksimum=0;
        foreach(float nilai in sampel) maksimum=Mathf.Max(maksimum,Mathf.Abs(nilai));
        if(maksimum>puncak) puncak=maksimum;
    }
}
