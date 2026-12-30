# Buku perjalanan

> **Paket Windows sedang diunggah.** Rilis v0.13.0 hanya memuat kode. Petunjuk bermain berlaku setelah ZIP Windows tersedia.

[Beranda](README.md) · [Kendali](#kendali-dan-simpanan) · [Senjata](#senjata) · [Misi](#dua-pengelana) · [Galeri](Galeri.md)

## Kendali dan simpanan

Jika memakai paket ZIP, ekstrak seluruh isinya terlebih dahulu. Folder `Peta` harus sejajar dengan folder `Hasil`. Memindahkan aplikasi saja akan memutus akses ke 32 wilayah tambahan.

Jalankan `Hasil\Windows\Sanjuusan.exe` dari folder kerja lokal. Biarkan folder data dan pustaka di sebelah aplikasi. Gunakan tombol panah dan Enter untuk memilih Permainan Baru. Arahkan kamera dengan tetikus.

Berjalanlah ke arah kuil. Dekati Daichi di sisi kanan jembatan, lalu tekan E. Berbalik menuju ujung selatan dan hadapi perampok. Kembali ke Daichi setelah menang. Penanda emas menunjukkan Daichi, penanda merah menunjukkan perampok.

| Kendali | Fungsi |
|---|---|
| W A S D | Bergerak |
| Shift, Spasi | Lari, lompat |
| Tetikus dan roda gulir | Arah dan jarak kamera |
| F | Memanggil, menaiki atau turun dari Kage |
| H | Gunakan jalur kuda setelah mengembalikan peta ke Yui |
| M | Buka atlas wilayah terpasang, pilih dengan panah kiri dan kanan, lalu tekan Enter |
| N | Buka atau tutup denah lokal. Klik kiri untuk menandai tempat dan klik kanan untuk menghapusnya. |
| G | Menyeberang di gerbang terdekat, ditandai lingkaran hijau pada peta |
| Home | Kembali ke pijakan awal. Di luar Torifune, wilayah dimuat ulang di titik awalnya. |
| Tab | Berganti pengelana |
| 1, 2, 3, 4 | Katana, tombak, kapak, busur |
| 5, 6, 7, 8 | Belati, palu, kapak tombak, gada |
| E | Bicara atau menyerahkan surat |
| I | Buka atau tutup bekal |
| P, U | Asah senjata di Daichi, terima pesanan Haru atau ronda Daichi |
| J, K, L | Pilih bibit, penumpang atau nada sesuai petunjuk layar |
| B, T | Beli teh di dekat Haru, minum dari bekal |
| F1 | Tampilkan atau sembunyikan bantuan kendali |
| R | Tandai rute di atlas atau berlatih di dekat Kaoru setelah misi kedua |
| Klik kiri, klik kanan | Serang, bertahan |
| Q | Serangan khusus |
| C | Menguji perubahan musim |
| Z, X | Tanya arah atau dengarkan kisah saat pilihan dialog muncul |
| V | Ulangi ucapan terakhir |
| F5 | Menyimpan progres |
| Esc | Jeda dan pengaturan |

Saat berkuda, bilah emas menunjukkan tenaga Kage. Hujan dan salju mempercepat kelelahan. Setelah tenaga habis, berjalan perlahan sampai bilah kembali terisi seperempat.

F5 menyimpan wilayah, posisi, tokoh, waktu, musim dan progres misi. Jika peta tambahan sudah tidak tersedia, permainan memuat lokasi terakhir di Torifune. Saat melanjutkan, pemain berdiri di tanah dan dapat memanggil kuda lagi. Penyimpanan menggunakan satu slot lokal. Memulai permainan baru lalu menyimpan akan mengganti progres sebelumnya. Saat ini pergantian musim merupakan simulasi singkat dengan kabut, pencahayaan dan partikel.

## Membaca denah

![Denah pelataran Myouren](Dokumentasi/Tangkapan/DenahMyouren.png)

Tekan **N** untuk membuka denah di sekitar pemain. Utara berada di atas. Gunakan roda tetikus untuk mengubah lebar tampilan dari 24 hingga 96 meter. Klik kiri pada denah untuk menandai tempat dan klik kanan untuk menghapusnya. Tanda biru kehijauan muncul pada peta kecil setelah denah ditutup. Tanda ini hilang ketika pemain tiba atau berganti wilayah. Denah menggunakan geometri yang sudah dimuat sehingga daerah di luar jangkauan bisa kosong. Tanda pribadi menunjukkan arah lurus dan tidak menjamin lokasi dapat dilewati.


Pencari rute luring (`Dokumentasi/Rute.html` dalam ZIP Windows) membaca 67 gerbang dari data Unity. Pilih dua wilayah lalu gunakan Tukar untuk memeriksa arah pulang. Dari 1.056 pasangan asal dan tujuan yang berbeda, 295 memiliki rangkaian gerbang. Untuk 761 pasangan lain, gunakan atlas dengan tombol M atau jalur khusus yang sudah terbuka. Perhitungan ini memeriksa hubungan antarwilayah dalam data. Akses fisik ke setiap gerbang masih perlu diuji.

Di dalam permainan, tekan M dan pindah tujuan dengan tombol panah. Tekan R untuk mengikuti gerbang lewat penanda emas. Tekan G saat nama wilayah muncul di dekat gerbang. Jika perjalanan dimulai sambil berkuda, pemain kembali menaiki Kage bila tersedia ruang untuk pelana. Jika langit-langit rendah, Kage menunggu di samping pemain. Buka atlas dan tekan R pada tujuan yang sama untuk melepas tanda. Enter tetap membuka perjalanan langsung.

Pencari rute dan laporan uji salinan juga tersedia dalam arsip terpisah `Buku-Perjalanan-0.13.0.zip` yang bisa dibuat ulang dengan `python Alat/buku.py`. Untuk memperbaruinya setelah membuat atlas, jalankan `python Alat/rute.py`, lalu `node Alat/uji_rute.cjs`.

## Senjata

| Tombol | Senjata | Daya | Jangkauan dalam meter | Jeda dalam detik |
|---|---|---:|---:|---:|
| 1 | Katana | 24 | 2,25 | 0,52 |
| 2 | Tombak | 26 | 3,25 | 0,68 |
| 3 | Kapak | 40 | 1,95 | 0,88 |
| 4 | Busur | 21 | 13 | 0,81 |
| 5 | Belati | 16 | 1,55 | 0,32 |
| 6 | Palu | 46 | 2 | 0,94 |
| 7 | Kapak tombak | 36 | 3 | 0,86 |
| 8 | Gada | 30 | 1,85 | 0,61 |

Busur membidik otomatis saat perampok berada dalam jangkauan. Anak panah dapat meleset jika sasaran berpindah sebelum panah tiba. Serangan khusus menggunakan 25 tenaga dan perlu empat detik untuk pulih.

## Percakapan

Sembilan tokoh memiliki 104 ucapan Jepang dengan takarir Indonesia. Di Gunung Youkai, Taman Matahari dan Kuil Myouren, dekati Yui, Suzu atau Mio lalu tekan **E**. Pilih **Z** untuk bertanya arah atau **X** untuk mendengarkan kisah mereka. Tekan **V** untuk mengulang ucapan terakhir. Pengaturan volume dialog terpisah dari musik. Takarir tetap muncul ketika suara dimatikan.

> [!WARNING]
> Panduan berikut mengungkap pilihan yang langsung tersimpan dan akhir cerita.

## Dua pengelana

| Ren | Aya |
|---|---|
| ![Ren dengan katana](Dokumentasi/Tangkapan/Ren.png) | ![Aya di Torifune](Dokumentasi/Tangkapan/Aya.png) |

Ren dan Aya berbagi persediaan dan progres cerita. Tekan Tab kapan saja di dunia untuk berganti tokoh. Pilih senjata dengan angka 1 sampai 8. Di Desa Manusia, cari Suzu, Haru dan Yui di jalan tepi kanal. Mio berjaga di Hakurei dan Isamu berada di Danau Berkabut. Dekati mereka lalu tekan E. Percakapan berubah pada pukul enam pagi dan enam sore dalam permainan.

[Daftar model 3D dan sumber](Dokumentasi/Model.md)

## Pita di Tepi Danau

Setelah lonceng Torifune berbunyi lagi, tekan M untuk melihat tujuan misi. Jika wilayahnya sudah tersedia, atlas langsung menyorotnya. Tekan Enter untuk berangkat. Kunjungi Mio di Hakurei, Isamu di Danau Berkabut lalu Suzu di Desa Manusia. Tekan E saat mendekati masing-masing tokoh. Setiap petunjuk tersimpan otomatis.

Di Hutan Bambu, dekati Kaoru. **Pilihan ini langsung tersimpan.** Tekan E untuk menyerahkan surat dan meningkatkan pemulihan tenaga dari 12 menjadi 16 per detik. Menyerang memulai duel. Kemenangan meningkatkan daya jurus dari 42 menjadi 52. Kedua akhir memulihkan darah dan tenaga. Setelah misi selesai, turun dari kuda dan tekan R di dekat Kaoru untuk berlatih tanpa mengulang cerita. Latihan berakhir ketika salah satu pihak kalah atau pemain meninggalkan wilayah.

## Kedai yang Tutup Dini

Kedua akhir kisah Kaoru membuka misi Haru. Di Desa Manusia, ikuti kanal melewati Suzu. Bicara dengan Haru, lalu cari Yui di ujung deretan kedai. Isamu menyimpan kiriman di Danau Berkabut. Bawa petinya kembali kepada Haru. Waktu beralih ke pukul 17.30 ketika kedai dibuka kembali.

Haru memberikan 12 koin dan secangkir teh. Tekan B di dekat Haru saat berjalan kaki untuk membeli teh seharga tiga koin. Bekal menampung lima cangkir. Tekan T untuk memulihkan hingga 35 darah dan mengisi tenaga. Teh tetap tersimpan ketika keduanya penuh. Setelah kedai dibuka, kemenangan latihan dengan Kaoru memberi tiga koin. Pembelian, penggunaan teh dan kemajuan cerita tersimpan otomatis.

## Peta dalam Hujan

Setelah memperoleh upah, temui Yui lagi. Tekan M dan berangkat ke Gunung Youkai. Berjalanlah sekitar empat meter menuju tangga bangunan di depan tempat tiba. Lingkaran emas di peta kecil menandai batu. Turun dari Kage dan tekan E. Saat kering, alur di batu hampir tak terlihat. Tekan C sampai musim Hujan tiba, lalu periksa lagi.

Kembali ke Desa Manusia dan serahkan salinan peta kepada Yui. Saat menunggang Kage di desa atau di Gunung Youkai, tekan H untuk berpindah ke ujung jalur lainnya. Perjalanan melewati layar muat dan Kage kembali ditunggangi saat tiba.

## Empat bab penutup

Setelah membuka jalan gunung, dekati Suzu dan pilih benih dengan J atau K. Tanam di dekat titik kedatangan Taman Matahari dengan E. Bila musim berganti, temui Suzu kembali. Benih pertama menghasilkan tiga bunga tinggi, sedangkan benih kedua menghasilkan lima bunga pendek. Kebun juga muncul di tepi kanal desa.

| Kebun yang Menunggu | Tiga Penyeberangan |
|---|---|
| ![Taman Matahari](Dokumentasi/Tangkapan/Kebun.png) | ![Penumpang Sanzu](Dokumentasi/Tangkapan/Perahu.png) |

Di Sungai Sanzu, turun dari kuda dan pilih penumpang pertama dengan J, K atau L. Susul penumpang itu di Alam Mimpi. Mainkan tiga nada sesuai petunjuk dari kiri ke kanan. Salah nada mengulang urutan. Sekutu yang menunggu di seberang akan membantu di Torifune.

| Penumpang | Bantuan saat melawan Bayang |
|---|---|
| Mio | Memulihkan 35 darah sekali saat darah tersisa 45 atau kurang |
| Isamu | Menambah enam poin daya tiap serangan |
| Suzu | Mengurangi hingga empat poin kerusakan tiap serangan lawan |

Kembali kepada Daichi lalu hadapi Bayang di selatan jembatan. Saat tanda merah muncul, menjauhlah setidaknya empat meter atau tahan tombol kanan tetikus. Setelah separuh darahnya habis, serangannya lebih cepat. Kemenangan memberi 30 koin dan membuka festival. Pemain tetap bebas menjelajah.

| Bayang | Festival Lentera |
|---|---|
| ![Bayang di selatan](Dokumentasi/Tangkapan/Bayang.png) | ![Festival di Torifune](Dokumentasi/Tangkapan/Festival.png) |

## Pesanan dan peningkatan

Setelah kedai buka, tekan U di dekat Haru dan antar teh ke Mio di Kuil Hakurei. Setiap pengantaran memberi sembilan koin. Pesanan baru tersedia pada hari berikutnya. Setelah dua pengantaran, harga teh turun menjadi dua koin. Tekan I untuk memeriksa bekal. Pilih senjata lalu tekan P di dekat Daichi untuk menambah empat poin daya serangan biasa. Tiga tingkat peningkatan menghabiskan enam, sembilan dan dua belas koin.

## Ronda Jalan Kuil

Setelah festival, turun dari Kage di dekat Daichi di Torifune. Tekan U dan ikuti tujuan atlas menuju Jalan Kuil. Dua perampok mendekat dari samping, sementara pemimpinnya bergerak lebih lambat dan memukul lebih keras. Gunakan busur dari jauh, lalu tunggu mereka mendekat sebelum memakai jurus Q. Katana, kapak dan kapak tombak juga bisa menyapu beberapa lawan di depan pemain.

Jika meninggalkan wilayah sebelum jalan aman, seluruh kelompok kembali. Setelah ketiganya tumbang, kemajuan tersimpan. Kembali ke Daichi dan tekan U untuk menerima 18 koin satu kali.

## Jika ada kendala

| Gejala | Langkah pemeriksaan |
|---|---|
| Tidak ada Sanjuusan.exe | Pastikan nama ZIP berakhir dengan Windows-x64.zip. Periksa [daftar rilis](https://github.com/hairift/Sanjuusan-no-Sora/releases) dan ekstrak seluruh isinya. |
| Hanya Torifune yang tersedia | Periksa bahwa folder `Peta` berada tepat di sebelah folder `Hasil`. Ekstrak kembali bila ada berkas yang hilang. |
| Pengelana tersangkut | Tekan **Home** untuk kembali ke pijakan awal atau gunakan **M** untuk memilih tujuan baru. |
| Gerbang belum bisa dilewati | Tunggu di dekat lingkaran hijau hingga tujuan siap. Menjauh membatalkan persiapan. |
| Dialog tidak terdengar | Periksa volume dialog di Pengaturan lalu tekan **V** setelah percakapan. |
| Perjalanan tersendat | Tunggu sampai petak sekitar selesai dimuat. Periksa [cakupan uji dan keterbatasan](Pengujian.md). |

Untuk [melaporkan masalah](https://github.com/hairift/Sanjuusan-no-Sora/issues), sertakan versi, wilayah, tindakan sebelum kendala, spesifikasi perangkat dan gambar bila tersedia.
