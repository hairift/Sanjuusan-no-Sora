# Arsitektur permainan

## Alur pemuatan

```mermaid
flowchart LR
  A[Berjalan] --> B{Gerbang dekat}
  B -->|Ya| C[Baca petak tujuan]
  B -->|Tidak| A
  C --> D[Siapkan tabrakan]
  D --> E{Pemain ingin menyeberang}
  E -->|Ya| F[Periksa pijakan]
  E -->|Menjauh| A
  F --> G[Tempatkan pengelana dan Kage]
```

Game menyiapkan satu tujuan ketika pemain mendekat dalam radius 24 meter. Jika pemain mundur, batas pelepasan 30 meter mencegah berkas dibuka ulang setiap kali pemain melewati garis awal. Pemuatan latar memberi kesempatan kepada Unity untuk menggambar bingkai berikutnya setelah sekitar tiga milidetik kerja. Satu blok besar dapat melewati anggaran ini.

Objek tujuan tetap nonaktif sampai dibutuhkan. Bentuk tabrakan disiapkan saat blok dibaca. Pemuat mempertahankan data titik hingga aktivasi selesai agar fisika dapat membaca jaring. Sebelum menempatkan tokoh, sistem memeriksa lantai, kemiringan, tinggi bebas dan jarak ke gerbang. Jalur satu arah memakai titik kedatangan wilayah.

## Permukaan dan suara

Penanda bahan pada geometri menentukan kelompok suara langkah. Bila tidak ada penanda, tiga titik yang sewarna dapat dicocokkan dengan tabel bahan per wilayah. Warna ambigu memakai bunyi bawaan. Rekaman langkah bergantian, dan derap memakai empat rekaman. Musik pertempuran muncul bertahap saat ancaman mendekat.

## Ketergantungan lokal

Proyek lengkap memerlukan adegan Unity, data navigasi, peta berindeks, model, material, ikon, fon, suara serta pengaturan impor. Kode pengujian editor bergantung pada susunan direktori dan aset tersebut. Repositori publik tidak memuat berkas itu. Pengujian Python mandiri memakai contoh kecil dan dapat dijalankan tanpa Unity.


## Komponen kode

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

## Studi pose di Unity

Enam gambar pemeriksaan pose pada tiga kemiringan. Lihat [galeri pemain](Galeri.md) untuk hasil perjalanan di dunia.

| Ren pada 0° | Aya pada 0° |
|---|---|
| [![Ren pada 0°](Dokumentasi/Pose/Ren0.png)](Dokumentasi/Pose/Ren0.png) | [![Aya pada 0°](Dokumentasi/Pose/Aya0.png)](Dokumentasi/Pose/Aya0.png) |

| Ren pada -15° | Aya pada -15° |
|---|---|
| [![Ren pada -15°](Dokumentasi/Pose/Ren-15.png)](Dokumentasi/Pose/Ren-15.png) | [![Aya pada -15°](Dokumentasi/Pose/Aya-15.png)](Dokumentasi/Pose/Aya-15.png) |

| Ren pada 15° | Aya pada 15° |
|---|---|
| [![Ren pada 15°](Dokumentasi/Pose/Ren15.png)](Dokumentasi/Pose/Ren15.png) | [![Aya pada 15°](Dokumentasi/Pose/Aya15.png)](Dokumentasi/Pose/Aya15.png) |
