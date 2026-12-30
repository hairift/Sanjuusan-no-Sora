"""Pertahankan warna per muka tanpa menggandakan semua titik."""
import numpy as np


def jenis(nama):
    if nama in {"水鏡", "雾之湖 • 风切水纹", "02SG | water", "PK06 · water", "W22 · water"}:
        return 48
    if any(k in nama for k in ("木床","杉板","木板","地板","拭き板","雨痕 | 廊地","船板・杉")):
        return 112
    if any(k in nama for k in ("grass_medium","草地","grassmat","芝生")):
        return 176
    if any(k in nama for k in ("砂利","石畳","石阶","石階","石板路")):
        return 224
    return 255


def pisahkan(titik, bidang, bahan, palet):
    indeks=np.minimum(bahan.ravel(),len(palet)-1)
    if len(palet)==1 or np.min(indeks)==np.max(indeks):
        return titik,bidang,np.broadcast_to(palet[indeks[0]],(len(titik),4))
    # Pasangan nomor titik dan material menjadi satu kunci. Urutan muka tetap.
    kode=bidang.astype(np.int64)*len(palet)+indeks[:,None]
    unik,baru=np.unique(kode.ravel(),return_inverse=True)
    return titik[unik//len(palet)],baru.astype('<i4').reshape(-1,3),palet[unik%len(palet)]
