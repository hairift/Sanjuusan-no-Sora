"""Pastikan pemeriksaan pacu menolak bukti tidak lengkap atau jarak semu."""
from unittest import TestCase
from bukti_kekang import lintasan


class UjiPacu(TestCase):
    def setUp(self):
        self.teks="UJI penopang 4 bagian 682\n"
        for kode,tokoh in [("01","Ren"),("08","Aya")]:
            self.teks+=f"UJI perjalanan {kode} True {tokoh} jarak 150,1 bentang 23.2 FPS 28,9 kayu 0 rumput 0 batu 18 lain 6 habis True pulih True tanah True\n"

    def test_lengkap(self):
        self.assertEqual(len(lintasan(self.teks)),2)

    def test_tanpa_tiang(self):
        with self.assertRaises(ValueError):
            lintasan(self.teks.replace("penopang 4","penopang 3"))

    def test_bolak_balik_terlalu_pendek(self):
        with self.assertRaises(ValueError):
            lintasan(self.teks.replace("23.2","2,3"))

    def test_tanpa_pijakan(self):
        with self.assertRaises(ValueError):
            lintasan(self.teks.replace("batu 18 lain 6","batu 0 lain 0"))

    def test_tanpa_pemulihan(self):
        with self.assertRaises(ValueError):
            lintasan(self.teks.replace("pulih True","pulih False"))
