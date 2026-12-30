"""Cocokkan seluruh hasil interaksi gerbang dengan jalur yang dibaca Unity."""
from pathlib import Path
import json
import re

akar=Path(__file__).resolve().parents[1]
dokumen=akar/"Dokumentasi"
pola=re.compile(r"^UJI lintasan (\w+) (\d+) (\w+) (\d+) (Ren|Aya) asal (True|False) ([\d,.]+) tujuan (True|False) ([\d,.]+) naik (True|False) (True|False)$",re.M)


def periksa_pramuat(teks):
    if "CollisionMeshData couldn't be created" in teks:
        raise ValueError("Pijakan tujuan gagal dibentuk")
    cepat=re.findall(r"^UJI pramuat (\w+) (\w+) langsung (True|False) waktu ([\d.,]+) ms",teks,re.M)
    if len(cepat)!=6 or any(baris[2]!="True" for baris in cepat):
        raise ValueError("Enam gerbang belum berpindah langsung")
    return cepat


def bukti(teks):
    data=akar/"Permainan/Assets/Resources/Jalur"
    semua={(p.stem,str(i)):(g["tujuan"],str(g["balik"])) for p in data.glob("*.json")
           for i,g in enumerate(json.loads(p.read_text(encoding="utf8"))["gerbang"],1)}
    hasil=pola.findall(teks)
    if len(hasil)!=67 or "Exception:" in teks or "UJI gerbang True selesai 67 dari 67 berpasangan 34" not in teks:
        raise ValueError("Uji lintasan belum lulus")
    if {r[4] for r in hasil}!={"Ren","Aya"}:
        raise ValueError("Periksa giliran pengendara")
    for asal,nomor,tujuan,balik,tokoh,siap,awal,tiba,akhir,naik,tetap in hasil:
        if semua.pop((asal,nomor),None)!=(tujuan,balik):
            raise ValueError("Jalur berubah atau diuji dua kali "+asal+" "+nomor)
        if siap!="True" or tiba!="True" or max(float(x.replace(",",".")) for x in (awal,akhir))>3.5:
            raise ValueError("Gerbang tidak terjangkau "+asal+" "+nomor)
    if semua:
        raise ValueError("Masih ada gerbang yang belum diperiksa")
    return hasil


def tulis():
    sumber=akar/"Gudang/gerbang.log"
    program=akar/"Hasil/Windows/Sanjuusan_Data/Managed/Assembly-CSharp.dll"
    if sumber.stat().st_mtime_ns<program.stat().st_mtime_ns:
        raise ValueError("Hasil berasal dari versi sebelumnya")
    teks=sumber.read_text(encoding="utf8",errors="replace")
    hasil=bukti(teks)
    bersama=sum(r[-2:]==("True","True") for r in hasil)
    baris=["# Uji gerbang di Windows","",
           f"Ren dan Aya bergiliran menguji 67 lintasan. Sebanyak 34 lintasan berakhir dekat gerbang balik dan 33 lintasan satu arah berakhir di titik awal wilayah. Pengendara tetap di pelana pada {bersama} lintasan.","",
           "Uji menempatkan pemain di sekitar penanda asal, memeriksa pijakan dan gerbang terdekat, lalu menjalankan perpindahan yang dipakai tombol G. Sesudah mendarat, uji memeriksa pijakan, wilayah tujuan serta jangkauan pintu balik jika ada. Jarak diukur dalam meter dari penanda. Tanda bintang menandai tujuan satu arah.","",
           "Uji ini belum mencakup perjalanan dari pusat wilayah ke setiap gerbang, akses semua interior, atau jaminan tanpa jeda pada semua rute. Lihat juga [pengukuran permukaan sumber](Gerbang.md).","",
           "| Asal | Pintu | Tujuan | Balik | Tokoh | Jarak asal | Jarak akhir | Kage |","|---|---:|---|---:|---|---:|---:|---|"]
    for asal,nomor,tujuan,balik,tokoh,_,awal,_,akhir,naik,tetap in hasil:
        keadaan="Tetap naik" if tetap=="True" else "Turun saat tiba" if naik=="True" else "Berjalan"
        if balik=="0":
            balik=akhir="*"
        baris.append(f"| {asal} | {nomor} | {tujuan} | {balik} | {tokoh} | {awal} | {akhir} | {keadaan} |")
    kunjungan = re.findall(r"^PETA SIAP 08 (\d+) dari \d+, waktu ([\d.,]+) detik, memori Unity (\d+) MiB", teks, re.M)
    if kunjungan:
        baris.extend(["", "## Kunjungan ke Kuil Myouren", "",
                      "Urutan di bawah mengikuti log lintasan. Titik masuk dapat berbeda. Bandingkan jumlah blok dengan [hasil atlas](Atlas.md) sebelum menilai waktu pemuatan.", "",
                      "| Kunjungan | Blok siap | Detik | MiB |", "|---:|---:|---:|---:|"])
        for nomor, (blok, waktu, memori) in enumerate(kunjungan, 1):
            baris.append(f"| {nomor} | {blok} | {waktu} | {memori} |")
    cepat=periksa_pramuat(teks)
    if cepat:
        baris.extend(["","## Tujuan siap sebelum tombol G ditekan","",
            "Uji menunggu pemuatan latar selesai sebelum melintasi gerbang. Waktu pada tabel mencakup pergantian wilayah setelah tujuan siap. Pemain yang tiba lebih cepat tetap dapat berjalan sambil menunggu.","",
            "| Asal | Tujuan | Langsung | Waktu (ms) |","|---|---|---|---:|"])
        for asal,tujuan,langsung,waktu in cepat:
            baris.append(f"| {asal} | {tujuan} | {'Ya' if langsung=='True' else 'Tidak'} | {waktu} |")
    sebagian=re.findall(r"^UJI pramuat sebagian (\w+) (\w+) tersisa (True|False)",teks,re.M)
    if len(sebagian)!=6:
        raise ValueError("Contoh penyeberangan awal belum lengkap")
    aktif=sum(x[2]=="True" for x in sebagian)
    baris.extend(["","## Saat G ditekan lebih awal","",
        f"Pada {aktif} dari enam percobaan, pemuat masih berjalan setelah satu langkah persiapan. Data yang sudah dibaca dipakai kembali saat menyeberang. Pemain dapat menjauh untuk membatalkan.","",
        "| Asal | Tujuan | Masih memuat |", "|---|---|---|"])
    for asal,tujuan,tersisa in sebagian:
        baris.append(f"| {asal} | {tujuan} | {'Ya' if tersisa=='True' else 'Tidak'} |")
    kendali=re.findall(r"^UJI kendali (\w+) (\w+) bingkai (\d+) aktif (True|False)",teks,re.M)
    if len(kendali)!=67 or any(k[3]!="True" for k in kendali) or "UJI batal gerbang True" not in teks:
        raise ValueError("Kendali pemain atau pembatalan tidak teruji")
    if [(r[0],r[1]) for r in kendali]!=[(r[0],r[2]) for r in hasil]:
        raise ValueError("Urutan gerbang berbeda")
    baris.extend(["","## Kendali selama penyiapan","",
        "Seluruh 67 lintasan mencapai aktivasi dengan pengendali pemain aktif. Uji pembatalan menyimulasikan penanda keluar dari jangkauan saat pemuat masih berjalan. Pemain tetap berada di wilayah asal. Tombol G tidak memaksa layar pemuatan saat persiapan belum tuntas. Jumlah bingkai menunjukkan waktu tunggu dengan kendali tetap tersedia. Durasi pengaktifan dan frekuensi gambar tetap bergantung pada perangkat.","",
        "| Asal | Tujuan | Bingkai menunggu |","|---|---|---:|"])
    for asal,tujuan,bingkai,_ in kendali:
        baris.append(f"| {asal} | {tujuan} | {bingkai} |")
    (dokumen/"Lintasan.md").write_text("\n".join(baris)+"\n",encoding="utf8")
    print(baris[2])


if __name__=="__main__":
    tulis()
