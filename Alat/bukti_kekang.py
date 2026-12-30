"""Periksa keluaran uji berkuda, gerbang dan permukaan dari pemain Windows yang sama."""
from pathlib import Path
import re
import shutil

akar=Path(__file__).resolve().parents[1]
pemain=akar/"Hasil/Windows"
log=akar/"Gudang/kekang.log"
dokumen=akar/"Dokumentasi"


def lintasan(teks):
    if "UJI penopang 4 bagian " not in teks:
        raise ValueError("Empat tiang Myouren belum siap saat tiba")
    pola = (r"^UJI perjalanan (01|08) True (Ren|Aya) jarak ([0-9.,]+) bentang ([0-9.,]+) FPS ([0-9.,]+) "
            r"kayu (\d+) rumput (\d+) batu (\d+) lain (\d+) habis True pulih True tanah True$")
    catatan=re.findall(pola,teks,re.M)
    if [(kode,tokoh) for kode,tokoh,*_ in catatan]!=[("01","Ren"),("08","Aya")]:
        raise ValueError("Catatan pacu antarlokasi tidak lengkap")
    for kode,_,jarak,bentang,fps,*sampel in catatan:
        if float(jarak.replace(",","."))<=100 or float(bentang.replace(",","."))<=5:
            raise ValueError("Lintasan terlalu pendek "+kode)
        if not sum(map(int,sampel)) or float(fps.replace(",","."))<=0:
            raise ValueError("Tidak ada sampel gerak "+kode)
    return catatan


def periksa():
    waktu=(pemain/"Sanjuusan_Data/Managed/Assembly-CSharp.dll").stat().st_mtime_ns
    teks=log.read_text(encoding="utf8",errors="replace")
    if log.stat().st_mtime_ns<waktu or 'Exception:' in teks:
        raise ValueError("Uji kekang perlu dijalankan ulang")
    for bukti in ("UJI kekang True","UJI rute True gerbang True berkuda True batal True",
                  "UJI perlengkapan dan rute True"):
        if bukti not in teks.splitlines():
            raise ValueError(bukti)
    jarak=re.findall(r"^UJI tali (Ren|Aya) jarak terbesar ke titik telapak ([0-9.,]+) mm",teks,re.M)
    if sorted(n for n,_ in jarak)!=["Aya","Ren"] or any(float(v.replace(",","."))>=25 for _,v in jarak):
        raise ValueError("Uji jarak kekang belum lulus")
    if not re.search(r"^UJI kayu Hakurei [1-9][0-9]* dari 165 sampel",teks,re.M):
        raise ValueError("Penanda kayu tidak terdeteksi")
    if "UJI pelataran True Kage" not in teks:
        raise ValueError("Uji pijakan Kage di Myouren belum lulus")
    lintasan(teks)
    potret=[pemain/f"Tali{tokoh}{sisi}.png" for tokoh in ("Ren","Aya") for sisi in ("","Kiri")]
    potret.extend([pemain/"Pelataran.png",pemain/"DenahMyouren.png"])
    for p in potret:
        if p.stat().st_mtime_ns<waktu or p.stat().st_size<15000:
            raise ValueError(p)
    for p in potret:
        shutil.copyfile(p,dokumen/"Tangkapan"/p.name)
    bukti="\n".join(b for b in teks.splitlines() if b.startswith(("UJI ","PETA SIAP ")))
    (dokumen/"Uji-Kekang.txt").write_text(bukti+"\n",encoding="utf8")
    print(bukti)


if __name__=="__main__":
    periksa()
