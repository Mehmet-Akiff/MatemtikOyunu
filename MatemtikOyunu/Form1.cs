// Form1.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MatematikOyunu
{
    public partial class Form1 : Form
    {
        // Oyun Değişkenleri
        Random rastgele = new Random();
        List<Soru> seviyeSorulari = new List<Soru>();
        List<Soru> pasGecilenSorular = new List<Soru>();
        int mevcutSoruIndex = 0;
        bool pasSorulariModu = false;

        // Oyuncu İstatistikleri
        int seviye = 1;
        int puan = 0;
        int dogruSayisi = 0;
        int yanlisSayisi = 0;
        int kalanSure;

        const int SORU_PER_SEVIYE = 20;
        string kayitDosyasiYolu = "kayit.txt";
        string skorDosyasiYolu = "skorlar.txt";

        public Form1(int baslangicSeviyesi = 1)
        {
            InitializeComponent();
            seviye = baslangicSeviyesi;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SeviyeOku();
            OyunPanelleriniAyarla(false);
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            OyunPanelleriniAyarla(true);
            SeviyeyiBaslat();
        }

        void SeviyeyiBaslat()
        {
            dogruSayisi = 0;
            yanlisSayisi = 0;
            mevcutSoruIndex = 0;
            pasSorulariModu = false;
            seviyeSorulari.Clear();
            pasGecilenSorular.Clear();
            kalanSure = 120 + (seviye * 15);

            for (int i = 0; i < SORU_PER_SEVIYE; i++)
            {
                seviyeSorulari.Add(SoruUret());
            }

            EtiketleriGuncelle();
            SoruyuGoster();
            zamanlayici.Start();
        }

        Soru SoruUret()
        {
            char op = SecilenOperatoruAl();
            int s1 = 0, s2 = 0;

            // Seviyeye ve işlem türüne göre özel zorluk ataması yapıyoruz.
            switch (seviye)
            {
                case 1: // En basit seviye: Tek basamaklı sayılar
                    s1 = rastgele.Next(1, 10);
                    s2 = rastgele.Next(1, 10);
                    if (op == '/') { s1 = s2 * rastgele.Next(1, 5); } // Tam bölünsün
                    break;

                case 2: // Toplama/çıkarma iki basamaklı, çarpma/bölme tek basamaklı
                    if (op == '+' || op == '-')
                    {
                        s1 = rastgele.Next(10, 50);
                        s2 = rastgele.Next(10, 50);
                    }
                    else if (op == '*')
                    {
                        s1 = rastgele.Next(2, 10); // Tek basamaklı
                        s2 = rastgele.Next(2, 10); // Tek basamaklı
                    }
                    else // Bölme
                    {
                        s2 = rastgele.Next(2, 10); // Bölen tek basamaklı
                        s1 = s2 * rastgele.Next(2, 10); // Sonuç tek basamaklı
                    }
                    break;

                case 3: // Çarpmaya iki basamaklı x tek basamaklı geliyor
                    if (op == '+' || op == '-')
                    {
                        s1 = rastgele.Next(20, 100);
                        s2 = rastgele.Next(20, 100);
                    }
                    else if (op == '*')
                    {
                        s1 = rastgele.Next(10, 26); // İki basamaklı (küçük)
                        s2 = rastgele.Next(2, 10);  // Tek basamaklı
                    }
                    else // Bölme
                    {
                        s2 = rastgele.Next(2, 10);  // Bölen tek basamaklı
                        s1 = s2 * rastgele.Next(10, 20); // Sonuç iki basamaklı
                    }
                    break;

                case 4: // Çarpma iki basamaklı x iki basamaklı (kolay)
                    if (op == '+' || op == '-')
                    {
                        s1 = rastgele.Next(50, 250);
                        s2 = rastgele.Next(50, 250);
                    }
                    else if (op == '*')
                    {
                        s1 = rastgele.Next(10, 30); // İki basamaklı
                        s2 = rastgele.Next(10, 20); // İki basamaklı (küçük)
                    }
                    else // Bölme
                    {
                        s2 = rastgele.Next(5, 15); // Bölen
                        s1 = s2 * rastgele.Next(10, 25);
                    }
                    break;

                default: // Seviye 5 ve sonrası
                    if (op == '+' || op == '-')
                    {
                        s1 = rastgele.Next(100, 1000);
                        s2 = rastgele.Next(100, 1000);
                    }
                    else if (op == '*')
                    {
                        s1 = rastgele.Next(20, 101); // Zor iki basamaklı
                        s2 = rastgele.Next(10, 51); // Zor iki basamaklı
                    }
                    else // Bölme
                    {
                        s2 = rastgele.Next(10, 51);
                        s1 = s2 * rastgele.Next(10, 31);
                    }
                    break;
            }

            // Çıkarma işleminde sonucun negatif olmasını engelle
            if (op == '-' && s1 < s2)
            {
                int temp = s1;
                s1 = s2;
                s2 = temp;
            }

            return new Soru(s1, s2, op);
        }

        char SecilenOperatoruAl()
        {
            if (radioToplama.Checked) return '+';
            if (radioCikarma.Checked) return '-';
            if (radioCarpma.Checked) return '*';
            if (radioBolme.Checked) return '/';

            char[] ops = { '+', '-', '*', '/' };
            return ops[rastgele.Next(ops.Length)];
        }

        void SoruyuGoster()
        {
            Soru gosterilecekSoru = pasSorulariModu ? pasGecilenSorular[mevcutSoruIndex] : seviyeSorulari[mevcutSoruIndex];
            lblSayi1.Text = gosterilecekSoru.Sayi1.ToString();
            lblSayi2.Text = gosterilecekSoru.Sayi2.ToString();
            lblOperator.Text = gosterilecekSoru.Operator.ToString();
            txtCevap.Clear();
            txtCevap.Focus();
        }

        private void btnCevapla_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCevap.Text, out int cevap)) return;
            Soru mevcutSoru = pasSorulariModu ? pasGecilenSorular[mevcutSoruIndex] : seviyeSorulari[mevcutSoruIndex];
            if (cevap == mevcutSoru.DogruCevap)
            {
                dogruSayisi++;
                puan += seviye * 10;
            }
            else
            {
                yanlisSayisi++;
            }
            SonrakiSoruyaGec();
        }

        private void btnPas_Click(object sender, EventArgs e)
        {
            if (pasSorulariModu)
            {
                yanlisSayisi++;
            }
            else
            {
                Soru mevcutSoru = seviyeSorulari[mevcutSoruIndex];
                if (!mevcutSoru.PasGecildiMi)
                {
                    mevcutSoru.PasGecildiMi = true;
                    pasGecilenSorular.Add(mevcutSoru);
                }
            }
            SonrakiSoruyaGec();
        }

        void SonrakiSoruyaGec()
        {
            mevcutSoruIndex++;
            EtiketleriGuncelle();
            if (pasSorulariModu)
            {
                if (mevcutSoruIndex >= pasGecilenSorular.Count) SeviyeyiBitir();
                else SoruyuGoster();
            }
            else
            {
                if (mevcutSoruIndex >= seviyeSorulari.Count)
                {
                    if (pasGecilenSorular.Any())
                    {
                        pasSorulariModu = true;
                        mevcutSoruIndex = 0;
                        SoruyuGoster();
                    }
                    else
                    {
                        SeviyeyiBitir();
                    }
                }
                else
                {
                    SoruyuGoster();
                }
            }
        }

        void SeviyeyiBitir()
        {
            zamanlayici.Stop();
            if (dogruSayisi >= 11)
            {
                string yildizlar = "";
                if (dogruSayisi <= 15) yildizlar = "★☆☆";
                else if (dogruSayisi <= 18) yildizlar = "★★☆";
                else yildizlar = "★★★";
                lblYildizlar.Text = "Yıldız: " + yildizlar;
                MessageBox.Show($"Tebrikler, {seviye}. seviyeyi geçtiniz! Puanınız: {puan}, Yıldızınız: {yildizlar}");
                seviye++;
                SeviyeKaydet();
                SkorKaydet();
            }
            else
            {
                MessageBox.Show($"Seviyeyi geçemediniz. {dogruSayisi} doğru yaptınız. Tekrar deneyin.");
            }
            OyunPanelleriniAyarla(false);
        }

        void EtiketleriGuncelle()
        {
            lblDogru.Text = "Doğru: " + dogruSayisi;
            lblYanlis.Text = "Yanlış: " + yanlisSayisi;
            lblPuan.Text = "Puan: " + puan;
            lblSeviye.Text = "Seviye: " + seviye;
        }

        private void zamanlayici_Tick(object sender, EventArgs e)
        {
            kalanSure--;
            lblKalanSure.Text = "Süre: " + kalanSure;
            if (kalanSure <= 0)
            {
                SeviyeyiBitir();
            }
        }

        void SeviyeKaydet()
        {
            File.WriteAllText(kayitDosyasiYolu, seviye.ToString());
        }

        void SeviyeOku()
        {
            if (File.Exists(kayitDosyasiYolu))
            {
                seviye = Convert.ToInt32(File.ReadAllText(kayitDosyasiYolu));
            }
            lblSeviye.Text = "Seviye: " + seviye;
        }

        void SkorKaydet()
        {
            File.AppendAllText(skorDosyasiYolu, $"Seviye {seviye - 1} Puan: {puan} - {DateTime.Now}\n");
        }

        void OyunPanelleriniAyarla(bool oyunBasladi)
        {
            groupBoxOperatorler.Visible = !oyunBasladi;
            btnBaslat.Visible = !oyunBasladi;
            lblSayi1.Visible = oyunBasladi;
            lblSayi2.Visible = oyunBasladi;
            lblOperator.Visible = oyunBasladi;
            labelEquals.Visible = oyunBasladi;
            txtCevap.Visible = oyunBasladi;
            btnCevapla.Visible = oyunBasladi;
            btnPas.Visible = oyunBasladi;
        }

        private void txtCevap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnCevapla.PerformClick();
            }
        }
    }
}