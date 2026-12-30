# Sanjuusan no Sora

**RPG dunia terbuka untuk Windows · Unity 6000.7.1f1 · Versi 0.13.0**

Proyek kuliah Muhammad Arif Triyana. Ren dan Aya berkelana bersama Kage, kuda yang bisa mereka tunggangi melewati gerbang antardaerah. Percakapan menggunakan suara Jepang dengan takarir Indonesia. Pemain dapat menyelesaikan konflik lewat percakapan atau memilih bertarung.

[Arsitektur](Arsitektur.md) · [Pengujian](Pengujian.md) · [Catatan versi](Rilis.md) · [Kredit](KREDIT.md) · [Hak cipta](LICENSE)

## Isi repositori

Repositori ini berisi kode dan dokumentasi teknis. Aplikasi lengkap serta paket dunia hanya tersedia di laptop pengembang. Klon repositori tidak menyediakan seluruh bahan untuk membangun atau memainkan game.

| Lokasi | Fungsi |
|---|---|
| [Kode permainan](Permainan/Assets/Kode/Perjalanan.cs) | Siklus permainan, masukan, kamera, perpindahan tokoh dan interaksi |
| [Pemuat dunia](Permainan/Assets/Kode/Wilayah.cs) | Pembacaan geometri, pengelompokan ruang, fisika dan pemuatan bertahap |
| [Gerbang](Permainan/Assets/Kode/Atlas.cs) | Penyiapan tujuan serta penempatan pemain |
| [Gerak](Permainan/Assets/Kode/Tokoh.cs) | Pose pengelana, gerak penunggang dan pembatasan ayunan |
| [Suara](Permainan/Assets/Kode/Audio.cs) | Suasana, langkah, derap dan peralihan musik |
| [Pemeriksa pintu](Permainan/Assets/Editor/PemeriksaPintu.cs) | Pengukuran ruang gerak dari ambang menuju interior |

## Menjalankan tes mandiri

Gunakan Python 3.11 atau lebih baru dari akar repositori. Paket NumPy dibutuhkan untuk pengujian permukaan.

```powershell
python -m pip install numpy
python -m unittest discover -s Alat -p "uji_*.py"
```

## Kendali dalam versi lokal

| Tombol | Tindakan |
|---|---|
| W A S D | Berjalan |
| Tab | Berganti pengelana |
| E | Berinteraksi |
| M | Membuka atlas |
| R | Menandai rute di atlas |
| G | Menyeberang di gerbang terdekat |
| N | Membuka denah |
| F5 | Menyimpan perjalanan |

Hak atas kontribusi asli dilindungi. Lihat [ketentuan proyek](LICENSE) sebelum menggunakan ulang kode.
