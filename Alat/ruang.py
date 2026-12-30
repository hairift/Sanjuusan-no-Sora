"""Indeks batas dunia pada berkas SNS1 tanpa mengubah geometri sumber."""
from pathlib import Path
import struct
import numpy as np

def catat(hasil, offset, titik, matriks):
    bawah, atas = titik.min(axis=0), titik.max(axis=0)
    rotasi = matriks[:, :, :3]
    pusat = rotasi @ ((atas+bawah)*.5) + matriks[:, :, 3]
    radius = np.abs(rotasi) @ ((atas-bawah)*.5)
    awal = (pusat-radius).min(axis=0)
    akhir = (pusat+radius).max(axis=0)
    if not np.isfinite([awal,akhir]).all():
        raise ValueError("Koordinat tidak sah")
    hasil.write(struct.pack("<q6f",offset,*awal,*akhir))

def indekskan(jalur):
    tujuan=jalur.with_suffix(".ruang")
    sementara=tujuan.with_suffix(".proses")
    with jalur.open("rb") as sumber, sementara.open("wb") as hasil:
        tanda,jumlah,*_ = struct.unpack("<4si3f",sumber.read(20))
        if tanda!=b"SNS1":
            raise ValueError(jalur)
        ukuran=jalur.stat().st_size
        hasil.write(struct.pack("<4siq",b"SEL1",jumlah,ukuran))
        for _ in range(jumlah):
            offset=sumber.tell()
            n,m,k=struct.unpack("<iii",sumber.read(12))
            if min(n,m,k)<=0 or m%3 or sumber.tell()+16*n+4*m+48*k>ukuran:
                raise ValueError(f"Blok rusak pada {offset}")
            titik=np.frombuffer(sumber.read(12*n),dtype="<f4").reshape(n,3)
            sumber.seek(n*4+m*4,1)
            matriks=np.frombuffer(sumber.read(48*k),dtype="<f4").reshape(k,3,4)
            catat(hasil,offset,titik,matriks)
        if sumber.tell()!=ukuran:
            raise ValueError("Panjang berkas berbeda")
    sementara.replace(tujuan)
    print(jalur.name,jumlah,"batas tersimpan")

if __name__=="__main__":
    for berkas in (Path(__file__).resolve().parents[1]/"Peta").glob("*.peta"):
        if not berkas.with_suffix(".ruang").exists():
            indekskan(berkas)
