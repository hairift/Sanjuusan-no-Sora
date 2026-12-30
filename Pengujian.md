# Pengujian

Uji mandiri memeriksa data perjalanan, penolakan bukti yang tidak lengkap dan pengelompokan permukaan. Pengujian dunia dilakukan dalam instalasi lokal yang memiliki aset lengkap.

## Pemeriksaan 0.13.0

| Pemeriksaan | Hasil |
|---|---|
| Uji Python mandiri | 13 dari 13 lulus pada salinan kode tanpa aset |
| Uji alat di instalasi penuh | 41 dari 41 lulus |
| Uji Windows | 33 wilayah dikunjungi dalam satu sesi uji |
| Dialog | 104 klip Jepang dengan 108 pemicu dan 12 kombinasi pilihan |
| Perjalanan antardaerah | 67 dari 67 sampai dengan pengendali aktif dan pengendara di pelana |
| Pembatalan | Pemain tetap di wilayah awal ketika penanda tidak lagi dalam jangkauan |
| Waktu aktivasi setelah persiapan | 37,0 sampai 226,9 milidetik pada enam contoh |
| Pemeriksaan fisika interior | 1.865 dari 2.863 titik mempunyai jalur lurus atau sejajar yang lolos sapuan dua arah |
| Keluaran suara | Tiga kelompok langkah diuji di Windows dengan dan tanpa musik |

Uji interior memeriksa arah dari ambang menuju titik di dalam ruangan. Kapsul dengan jari-jari 29 cm melewati paling banyak tujuh lajur sejajar. Pada 998 titik, pendekatan ini belum menemukan akses bebas. Jalur berbelok dan tangga membutuhkan pemeriksaan terpisah. Hasil tidak membuktikan semua ruangan bisa dimasuki.

Uji gerbang memeriksa pijakan asal dan tujuan, jangkauan gerbang balik bila tersedia, dan status pengendara. Penyiapan di latar memberi kesempatan pemain untuk bergerak. Peralihan singkat masih bisa terasa setelah tujuan siap. Hasil pengukuran berasal dari satu laptop dan bukan jaminan kinerja pada semua perangkat.


## Paket Windows untuk pemain

[Sidik dan ukuran ZIP](Rilis.md) · [Cara melaporkan masalah](Panduan.md#jika-ada-kendala)

Pemeriksa mencocokkan ukuran dan CRC setiap berkas aplikasi serta peta dengan arsip acuan. Ia membaca ulang isi ZIP, memeriksa SHA-256 lalu mengekstrak ke direktori terpisah. Uji otomatis menjalankan Sanjuusan.exe dari salinan itu pada 1024 × 576 dengan Direct3D 11 dan keluaran audio dimatikan. Pemeriksaan klip dialog menguji ketersediaan data. Hasil uji dengar berasal dari sesi terpisah.

Hasil salinan ZIP pemain pada 30 Desember 2026 mencakup 33 dari 33 wilayah, kalender, 104 klip untuk sembilan tokoh, 108 pemicu tanpa kegagalan dan 12 dari 12 kombinasi pilihan. Pemeriksa juga menemukan catatan kinerja untuk setiap wilayah.

## Batas pratinjau

Gerakan jari, pakaian, ekspresi dan pose berkuda masih sederhana. Sebagian dekorasi tanpa tabrakan bisa ditembus panah. Peta lokal bergantung pada geometri yang sudah dimuat. Pergantian wilayah bisa menampilkan layar muat. Radeon Vega 8 dipakai dalam pengujian lokal. Spesifikasi minimum belum diukur di perangkat lain.
