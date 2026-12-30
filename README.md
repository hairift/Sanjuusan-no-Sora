![Kaligrafi Sanjuusan no Sora](Dokumentasi/Logo.svg)

> **Paket Windows sedang diunggah.** Rilis v0.13.0 hanya memuat kode. Petunjuk bermain berlaku setelah ZIP Windows tersedia.

# Sanjuusan no Sora

**[Pantau rilis Windows 64 bit](https://github.com/hairift/Sanjuusan-no-Sora/releases)**　[Halaman rilis](https://github.com/hairift/Sanjuusan-no-Sora/releases)　[Panduan bermain](Panduan.md)

**Pratinjau 0.13.0**　·　RPG dunia terbuka　·　Unity 6000.7.1f1　·　Muhammad Arif Triyana

Di ujung jembatan Torifune, Daichi menunggu kabar tentang lonceng yang terdiam. Bergantianlah memainkan Ren dan Aya, tunggangi Kage ke desa di tepi kanal dan putuskan apa yang akan kamu lakukan saat bertemu Kaoru di Hutan Bambu.

[Galeri lengkap](#galeri-permainan) · [Atlas 33 wilayah](#atlas-33-wilayah) · [Cerita dan misi](Panduan.md#dua-pengelana) · [Rancangan teknis](Arsitektur.md) · [Pengujian](Pengujian.md) · [Kredit](KREDIT.md)

[![Jembatan Torifune, titik awal perjalanan](Dokumentasi/Tangkapan/Torifune.png)](Dokumentasi/Tangkapan/Torifune.png)

## Cara bermain di Windows

1. Unduh **`Sanjuusan-no-Sora-0.13.0-Windows-x64.zip`** melalui tombol di atas. Siapkan ruang kosong sekitar **8 GB** untuk ZIP dan hasil ekstraksi.
2. Klik kanan ZIP dan pilih **Ekstrak Semua**. Pertahankan folder `Hasil` dan `Peta` berdampingan.
3. Jalankan **`Hasil\Windows\Sanjuusan.exe`**. Unity Editor dan koneksi internet tidak diperlukan untuk bermain.
4. Pilih **Permainan Baru** dengan tombol panah dan Enter. Susuri jembatan dengan **W A S D**. Dekati Daichi di kanan dan tekan **E**.

> [!IMPORTANT]
> Pilih ZIP Windows di bagian **Assets**. Berkas **Source code** dan ZIP kode lama hanya untuk pengembang. Simpan dengan **F5**. Game memakai satu slot lokal sehingga menyimpan permainan baru akan mengganti perjalanan sebelumnya.

| Isi permainan | Yang bisa kamu lakukan |
|---|---|
| 33 wilayah dan 67 jalur gerbang | Jelajahi kuil, desa, hutan dan danau. Beberapa jalur hanya satu arah. |
| Delapan bab cerita | Tentukan nasib surat Kaoru, pulihkan kedai, antar pesanan harian dan ronda setelah festival. |
| Delapan senjata | Bertarung dari jauh dengan busur atau mendekat dengan katana. Asah senjata hingga tiga tingkat di Daichi. |
| Sembilan suara tokoh | Dengarkan 104 ucapan Jepang dengan takarir Indonesia. Tekan **V** untuk mendengar ulang. |
| Cuaca dan waktu | Amati perilaku warga saat hujan dan malam. Cari petunjuk pada batu ketika musim hujan tiba. |

**F1** membuka bantuan. **Esc** membuka jeda dan pengaturan. [Lihat semua tombol](Panduan.md#kendali-dan-simpanan) atau [atasi kendala](Panduan.md#jika-ada-kendala).

## Galeri permainan

Pilih gambar untuk melihat ukuran penuh. Tujuh pratinjau antarmuka dirender ke tekstur oleh Unity. Ukuran tulisan dan potongan latar bisa berbeda saat bermain. Foto perjalanan dan wilayah diambil dari kamera dunia di Windows.

### Menu dan langkah pertama

[![Menu utama Sanjuusan no Sora](Dokumentasi/Tangkapan/Judul.png)](Dokumentasi/Tangkapan/Judul.png)

| Pengaturan permainan | Darah, tenaga dan penanda tujuan |
|---|---|
| [![Pengaturan permainan](Dokumentasi/Tangkapan/Pengaturan.png)](Dokumentasi/Tangkapan/Pengaturan.png) | [![Darah, tenaga dan penanda tujuan](Dokumentasi/Tangkapan/Permainan.png)](Dokumentasi/Tangkapan/Permainan.png) |

| Percakapan dengan Daichi | Persediaan pengelana |
|---|---|
| [![Percakapan dengan Daichi](Dokumentasi/Tangkapan/Percakapan.png)](Dokumentasi/Tangkapan/Percakapan.png) | [![Persediaan pengelana](Dokumentasi/Tangkapan/Bekal.png)](Dokumentasi/Tangkapan/Bekal.png) |

### Ren, Aya dan Kage

Tekan **Tab** untuk berganti pengelana. Keduanya berbagi isi bekal dan kemajuan cerita. Tekan **F** untuk memanggil Kage, naik atau turun. Saat hujan dan salju, perhatikan bilah tenaga emas Kage.

| Ren dengan katana | Aya di Torifune |
|---|---|
| [![Ren dengan katana](Dokumentasi/Tangkapan/Ren.png)](Dokumentasi/Tangkapan/Ren.png) | [![Aya di Torifune](Dokumentasi/Tangkapan/Aya.png)](Dokumentasi/Tangkapan/Aya.png) |

[![Berkuda di jembatan Torifune](Dokumentasi/Tangkapan/Kage.png)](Dokumentasi/Tangkapan/Kage.png)

| Ren di pelana | Aya di pelana |
|---|---|
| [![Ren di pelana](Dokumentasi/Tangkapan/PelanaRen.png)](Dokumentasi/Tangkapan/PelanaRen.png) | [![Aya di pelana](Dokumentasi/Tangkapan/PelanaAya.png)](Dokumentasi/Tangkapan/PelanaAya.png) |

| Tangan kanan Ren | Tangan kanan Aya |
|---|---|
| [![Tangan kanan Ren](Dokumentasi/Tangkapan/TaliRen.png)](Dokumentasi/Tangkapan/TaliRen.png) | [![Tangan kanan Aya](Dokumentasi/Tangkapan/TaliAya.png)](Dokumentasi/Tangkapan/TaliAya.png) |

| Kekang kiri Ren | Gagang pedang Aya |
|---|---|
| [![Kekang kiri Ren](Dokumentasi/Tangkapan/TaliRenKiri.png)](Dokumentasi/Tangkapan/TaliRenKiri.png) | [![Gagang pedang Aya](Dokumentasi/Tangkapan/TaliAyaKiri.png)](Dokumentasi/Tangkapan/TaliAyaKiri.png) |

### Peta dan perjalanan

Buka atlas dengan **M**. Pilih tujuan dengan panah lalu tekan **Enter**. Untuk berjalan ke wilayah tetangga, dekati lingkaran hijau dan tekan **G**. Buka denah dengan **N** dan klik kiri untuk menandai lokasi.

| Atlas dunia | Perjalanan melalui gerbang |
|---|---|
| [![Atlas dunia](Dokumentasi/Tangkapan/Atlas.png)](Dokumentasi/Tangkapan/Atlas.png) | [![Perjalanan melalui gerbang](Dokumentasi/Tangkapan/Gerbang.png)](Dokumentasi/Tangkapan/Gerbang.png) |

| Denah sekitar pemain | Denah Kuil Myouren |
|---|---|
| [![Denah sekitar pemain](Dokumentasi/Tangkapan/Denah.png)](Dokumentasi/Tangkapan/Denah.png) | [![Denah Kuil Myouren](Dokumentasi/Tangkapan/DenahMyouren.png)](Dokumentasi/Tangkapan/DenahMyouren.png) |

[![Titik kedatangan di pelataran Myouren](Dokumentasi/Tangkapan/Pelataran.png)](Dokumentasi/Tangkapan/Pelataran.png)

### Pertarungan dan cerita

Pilih senjata dengan **1 sampai 8**, serang dengan klik kiri, tahan klik kanan untuk bertahan dan tekan **Q** untuk memakai jurus. Gambar berikut memperlihatkan bagian akhir cerita.

| Menghadapi lawan | Ronda Jalan Kuil |
|---|---|
| [![Menghadapi lawan](Dokumentasi/Tangkapan/Lawan.png)](Dokumentasi/Tangkapan/Lawan.png) | [![Ronda Jalan Kuil](Dokumentasi/Tangkapan/Patroli.png)](Dokumentasi/Tangkapan/Patroli.png) |

| Kebun yang Menunggu | Tiga Penyeberangan |
|---|---|
| [![Kebun yang Menunggu](Dokumentasi/Tangkapan/Kebun.png)](Dokumentasi/Tangkapan/Kebun.png) | [![Tiga Penyeberangan](Dokumentasi/Tangkapan/Perahu.png)](Dokumentasi/Tangkapan/Perahu.png) |

| Melawan Bayang | Festival Lentera |
|---|---|
| [![Melawan Bayang](Dokumentasi/Tangkapan/Bayang.png)](Dokumentasi/Tangkapan/Bayang.png) | [![Festival Lentera](Dokumentasi/Tangkapan/Festival.png)](Dokumentasi/Tangkapan/Festival.png) |

## Atlas 33 wilayah

Kamera merekam setiap titik kunjungan tanpa antarmuka. Objek di kejauhan dapat muncul bertahap selama perjalanan.

| 01 · Kuil Hakurei | 02 · Desa Manusia |
|---|---|
| [![01 · Kuil Hakurei](Dokumentasi/Tangkapan/Hakurei.png)](Dokumentasi/Tangkapan/Hakurei.png) | [![02 · Desa Manusia](Dokumentasi/Tangkapan/Desa.png)](Dokumentasi/Tangkapan/Desa.png) |

| 03 · Danau Berkabut | 04 · Gunung Youkai |
|---|---|
| [![03 · Danau Berkabut](Dokumentasi/Tangkapan/Danau.png)](Dokumentasi/Tangkapan/Danau.png) | [![04 · Gunung Youkai](Dokumentasi/Tangkapan/Wilayah04.png)](Dokumentasi/Tangkapan/Wilayah04.png) |

| 05 · Hutan Sihir | 06 · Hutan Bambu |
|---|---|
| [![05 · Hutan Sihir](Dokumentasi/Tangkapan/Hutan.png)](Dokumentasi/Tangkapan/Hutan.png) | [![06 · Hutan Bambu](Dokumentasi/Tangkapan/Bambu.png)](Dokumentasi/Tangkapan/Bambu.png) |

| 07 · Taman Matahari | 08 · Kuil Myouren |
|---|---|
| [![07 · Taman Matahari](Dokumentasi/Tangkapan/Wilayah07.png)](Dokumentasi/Tangkapan/Wilayah07.png) | [![08 · Kuil Myouren](Dokumentasi/Tangkapan/Wilayah08.png)](Dokumentasi/Tangkapan/Wilayah08.png) |

| 09 · Neraka Lama | 10 · Alam Arwah |
|---|---|
| [![09 · Neraka Lama](Dokumentasi/Tangkapan/Wilayah09.png)](Dokumentasi/Tangkapan/Wilayah09.png) | [![10 · Alam Arwah](Dokumentasi/Tangkapan/Wilayah10.png)](Dokumentasi/Tangkapan/Wilayah10.png) |

| 13 · Kaki Gunung Timur | 14 · Hutan Barat |
|---|---|
| [![13 · Kaki Gunung Timur](Dokumentasi/Tangkapan/Wilayah13.png)](Dokumentasi/Tangkapan/Wilayah13.png) | [![14 · Hutan Barat](Dokumentasi/Tangkapan/Wilayah14.png)](Dokumentasi/Tangkapan/Wilayah14.png) |

| 15 · Ladang Selatan | 16 · Lorong Bawah Tanah |
|---|---|
| [![15 · Ladang Selatan](Dokumentasi/Tangkapan/Wilayah15.png)](Dokumentasi/Tangkapan/Wilayah15.png) | [![16 · Lorong Bawah Tanah](Dokumentasi/Tangkapan/Wilayah16.png)](Dokumentasi/Tangkapan/Wilayah16.png) |

| 17 · Jalan Kuil | W11 · Istana Jarum |
|---|---|
| [![17 · Jalan Kuil](Dokumentasi/Tangkapan/Wilayah17.png)](Dokumentasi/Tangkapan/Wilayah17.png) | [![W11 · Istana Jarum](Dokumentasi/Tangkapan/WilayahW11.png)](Dokumentasi/Tangkapan/WilayahW11.png) |

| W12 · Sungai Sanzu | W13 · Negeri Langit |
|---|---|
| [![W12 · Sungai Sanzu](Dokumentasi/Tangkapan/WilayahW12.png)](Dokumentasi/Tangkapan/WilayahW12.png) | [![W13 · Negeri Langit](Dokumentasi/Tangkapan/WilayahW13.png)](Dokumentasi/Tangkapan/WilayahW13.png) |

| W14 · Alam Pertapa | W15 · Alam Binatang |
|---|---|
| [![W14 · Alam Pertapa](Dokumentasi/Tangkapan/WilayahW14.png)](Dokumentasi/Tangkapan/WilayahW14.png) | [![W15 · Alam Binatang](Dokumentasi/Tangkapan/WilayahW15.png)](Dokumentasi/Tangkapan/WilayahW15.png) |

| W16 · Ibu Kota Bulan | W17 · Alam Mimpi |
|---|---|
| [![W16 · Ibu Kota Bulan](Dokumentasi/Tangkapan/WilayahW16.png)](Dokumentasi/Tangkapan/WilayahW16.png) | [![W17 · Alam Mimpi](Dokumentasi/Tangkapan/WilayahW17.png)](Dokumentasi/Tangkapan/WilayahW17.png) |

| W18 · Pintu Tersembunyi | W19 · Makai dan Hokkai |
|---|---|
| [![W18 · Pintu Tersembunyi](Dokumentasi/Tangkapan/WilayahW18.png)](Dokumentasi/Tangkapan/WilayahW18.png) | [![W19 · Makai dan Hokkai](Dokumentasi/Tangkapan/WilayahW19.png)](Dokumentasi/Tangkapan/WilayahW19.png) |

| W20 · Kediaman Yakumo | W21 · Dunia Luar |
|---|---|
| [![W20 · Kediaman Yakumo](Dokumentasi/Tangkapan/WilayahW20.png)](Dokumentasi/Tangkapan/WilayahW20.png) | [![W21 · Dunia Luar](Dokumentasi/Tangkapan/WilayahW21.png)](Dokumentasi/Tangkapan/WilayahW21.png) |

| W22 · Torifune | W23 · Taman Roh |
|---|---|
| [![W22 · Torifune](Dokumentasi/Tangkapan/Torifune.png)](Dokumentasi/Tangkapan/Torifune.png) | [![W23 · Taman Roh](Dokumentasi/Tangkapan/WilayahW23.png)](Dokumentasi/Tangkapan/WilayahW23.png) |

| W24 · Alam Fantasi | W25 · Negeri Timur |
|---|---|
| [![W24 · Alam Fantasi](Dokumentasi/Tangkapan/WilayahW24.png)](Dokumentasi/Tangkapan/WilayahW24.png) | [![W25 · Negeri Timur](Dokumentasi/Tangkapan/WilayahW25.png)](Dokumentasi/Tangkapan/WilayahW25.png) |

| W26 · Pandemonium | W27 · Neraka Kuno |
|---|---|
| [![W26 · Pandemonium](Dokumentasi/Tangkapan/WilayahW26.png)](Dokumentasi/Tangkapan/WilayahW26.png) | [![W27 · Neraka Kuno](Dokumentasi/Tangkapan/WilayahW27.png)](Dokumentasi/Tangkapan/WilayahW27.png) |

**basin · Chozubachi Hutan**

[![basin · Chozubachi Hutan](Dokumentasi/Tangkapan/Wilayahbasin.png)](Dokumentasi/Tangkapan/Wilayahbasin.png)


## Dokumentasi dan hak penggunaan

| Bacaan | Isi |
|---|---|
| [Buku perjalanan](Panduan.md) | Kendali, penyimpanan, misi bercabang, nilai senjata dan bantuan |
| [Galeri 58 gambar](Galeri.md) | Antarmuka, pengelana, Kage, cerita dan semua wilayah |
| [Arsitektur dan studi pose](Arsitektur.md) | Diagram pemuatan, kode C#, gerak, suara serta tes mandiri |
| [Hasil pengujian](Pengujian.md) | Pemeriksaan paket, batas kinerja dan akses pintu |
| [Catatan versi](Rilis.md) | Perbedaan paket pemain dan kode, termasuk SHA-256 |
| [Kredit](KREDIT.md) dan [model 3D](Dokumentasi/Model.md) | Pembuat, sumber, perubahan dan lisensi |

ZIP juga memuat **MULAI.txt** dan panduan luring di **Dokumentasi**. Buka `Panduan.html` untuk belajar bermain, `Suara.html` untuk mendengar dialog, `Rute.html` untuk perjalanan dan `Sanding.html` untuk membandingkan sudut kamera.

Proyek kuliah **Muhammad Arif Triyana**. Karya penggemar independen Touhou Project dengan dunia dari Gensokyo 3D. Tidak berafiliasi dengan Team Shanghai Alice. [Hak cipta](LICENSE) berlaku atas kontribusi asli pengembang. Aset pihak ketiga mengikuti ketentuan masing-masing. Repositori berisi kode terpilih dan dokumentasi. Proyek Unity lengkap serta aset kerja tetap di komputer pengembang.
