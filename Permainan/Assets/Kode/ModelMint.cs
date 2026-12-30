using System.IO;
using UnityEngine;

// Pelaku dan perlengkapan menggunakan data hasil Alat/pelaku.py.
public static class ModelMint
{
    public static Mesh Baca(string nama)
    {
        var data = Resources.Load<TextAsset>("Pelaku/" + nama);
        using var sumber = new BinaryReader(new MemoryStream(data.bytes));
        int jumlah = sumber.ReadInt32();
        int ukuran = sumber.ReadInt32();
        if (jumlah <= 0 || jumlah > 65535 || ukuran <= 0 || ukuran % 3 != 0 ||
            sumber.BaseStream.Length != 8L + jumlah * 32L + ukuran * 2L)
            throw new InvalidDataException(nama);

        var titik = new Vector3[jumlah];
        var normal = new Vector3[jumlah];
        var uv = new Vector2[jumlah];
        var indeks = new int[ukuran];
        Vector3 Vektor() => new Vector3(sumber.ReadSingle(), sumber.ReadSingle(), sumber.ReadSingle());
        for (int i = 0; i < jumlah; i++)
        {
            titik[i] = Vektor();
            normal[i] = Vektor();
            uv[i] = new Vector2(sumber.ReadSingle(), sumber.ReadSingle());
        }
        for (int i = 0; i < ukuran; i++) indeks[i] = sumber.ReadUInt16();
        return new Mesh { name = nama, vertices = titik, normals = normal, uv = uv, triangles = indeks };
    }

    public static Material Bahan(string nama)
    {
        var tekstur = Resources.Load<Texture2D>("Pelaku/" + nama);
        if (!tekstur) throw new InvalidDataException(nama);
        return new Material(Resources.Load<Shader>("Tokoh")) { mainTexture = tekstur };
    }
}
