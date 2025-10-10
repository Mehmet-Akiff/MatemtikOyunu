using System.Collections.Generic;

namespace MatematikOyunu
{
    public class SkorDetayi
    {
        public int EnYuksekPuan { get; set; } = 0;
        public string Yildizlar { get; set; } = "";
    }

    public class Oyuncu
    {
        public string Ad { get; set; }
        public int KilidiAcikEnYuksekSeviye { get; set; } = 1;
        public Dictionary<int, SkorDetayi> SeviyeSkorlari { get; set; } = new Dictionary<int, SkorDetayi>();

        public Oyuncu(string ad)
        {
            Ad = ad;
        }
    }
}