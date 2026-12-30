import unittest
import numpy as np
from permukaan import jenis, pisahkan


class UjiPermukaan(unittest.TestCase):
    def test_batas_warna(self):
        titik = np.arange(12).reshape(4,3)
        bidang = np.array([[0,1,2],[2,1,3]])
        palet = np.array([[0,0,255,48],[160,100,0,112]])
        baru, muka, warna = pisahkan(titik,bidang,np.array([1,0]),palet)
        np.testing.assert_array_equal(baru[muka],titik[bidang])
        np.testing.assert_array_equal(warna[muka],np.repeat(palet[[1,0],None],3,axis=1))
        self.assertEqual(len(baru),6)

    def test_kabut_bukan_air(self):
        self.assertEqual(jenis("水面低雾"),255)
        self.assertEqual(jenis("02SG | water"),48)

    def test_kayu_pijakan(self):
        self.assertEqual(jenis("01Q ｜ 曲木床・2"),112)
        self.assertEqual(jenis("01G ｜ 拭き板"),112)
        self.assertEqual(jenis("雨痕 | 廊地"),112)
        self.assertEqual(jenis("W22P · woodDark"),255)
        self.assertEqual(jenis("河床 · 细砾与藻褐"),255)

    def test_bahan_tunggal(self):
        titik = np.eye(3)
        bidang = np.array([[0,1,2]])
        palet = np.array([[60,170,0,176]])
        baru,muka,warna=pisahkan(titik,bidang,np.array([0]),palet)
        np.testing.assert_array_equal(warna,np.repeat(palet,3,axis=0))
        np.testing.assert_array_equal(baru[muka],titik[bidang])
