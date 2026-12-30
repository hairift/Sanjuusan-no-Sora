from unittest import TestCase
from bukti_gerbang import periksa_pramuat


class UjiPramuat(TestCase):
    def setUp(self):
        self.log="".join(f"UJI pramuat 0{i} 0{i+1} langsung True waktu 33,5 ms\n" for i in range(1,7))

    def test_lengkap(self):
        self.assertEqual(len(periksa_pramuat(self.log)),6)

    def test_tanpa_pijakan(self):
        with self.assertRaises(ValueError):
            periksa_pramuat(self.log+"CollisionMeshData couldn't be created")

    def test_dialihkan(self):
        with self.assertRaises(ValueError):
            periksa_pramuat(self.log.replace("True","False",1))

    def test_kurang_satu(self):
        with self.assertRaises(ValueError):
            periksa_pramuat(self.log.split("\n",1)[1])
