// Soru.cs
using System;

namespace MatematikOyunu
{
    public class Soru
    {
        public int Sayi1 { get; set; }
        public int Sayi2 { get; set; }
        public char Operator { get; set; }
        public int DogruCevap { get; set; }
        public bool PasGecildiMi { get; set; }

        public Soru(int sayi1, int sayi2, char op)
        {
            Sayi1 = sayi1;
            Sayi2 = sayi2;
            Operator = op;
            PasGecildiMi = false;

            switch (op)
            {
                case '+': DogruCevap = sayi1 + sayi2; break;
                case '-': DogruCevap = sayi1 - sayi2; break;
                case '*': DogruCevap = sayi1 * sayi2; break;
                case '/': DogruCevap = sayi1 / sayi2; break;
            }
        }
    }
}