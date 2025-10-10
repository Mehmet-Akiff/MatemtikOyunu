using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MatematikOyunu
{
    public static class VeriYoneticisi
    {
        private static string dosyaYolu = "oyuncular.json";

        public static List<Oyuncu> TumOyunculariYukle()
        {
            if (!File.Exists(dosyaYolu)) return new List<Oyuncu>();
            string json = File.ReadAllText(dosyaYolu);
            return JsonConvert.DeserializeObject<List<Oyuncu>>(json) ?? new List<Oyuncu>();
        }

        public static void TumOyunculariKaydet(List<Oyuncu> oyuncular)
        {
            string json = JsonConvert.SerializeObject(oyuncular, Formatting.Indented);
            File.WriteAllText(dosyaYolu, json);
        }

        public static void OyuncuGuncelle(Oyuncu guncelOyuncu)
        {
            var oyuncular = TumOyunculariYukle();
            var mevcutOyuncu = oyuncular.FirstOrDefault(o => o.Ad == guncelOyuncu.Ad);
            if (mevcutOyuncu != null)
            {
                mevcutOyuncu.KilidiAcikEnYuksekSeviye = guncelOyuncu.KilidiAcikEnYuksekSeviye;
                mevcutOyuncu.SeviyeSkorlari = guncelOyuncu.SeviyeSkorlari;
            }
            else
            {
                oyuncular.Add(guncelOyuncu);
            }
            TumOyunculariKaydet(oyuncular);
        }

        public static void OyunDurumunuKaydet(object oyunDurumu)
        {
            string json = JsonConvert.SerializeObject(oyunDurumu, Formatting.Indented);
            File.WriteAllText("gecici_oyun.json", json);
        }

        public static T OyunDurumunuYukle<T>() where T : class
        {
            if (!File.Exists("gecici_oyun.json")) return null;
            string json = File.ReadAllText("gecici_oyun.json");
            return JsonConvert.DeserializeObject<T>(json);
        }

        public static void KayitliOyunuSil()
        {
            if (File.Exists("gecici_oyun.json")) File.Delete("gecici_oyun.json");
        }
    }
}