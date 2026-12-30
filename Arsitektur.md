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
