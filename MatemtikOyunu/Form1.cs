using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MatematikOyunu
{
    public partial class Form1 : Form
    {
        // Oyunun genelinde kullanılacak değişkenleri burada tanımlıyoruz.
        Random rastgele = new Random();
        int sayi1, sayi2, dogruCevap;

        int seviye = 1;
        int dogruSayisi = 0;
        int yanlisSayisi = 0;
        int kalanSure;
        int soruSayaci = 0;

        // Her seviyede 10 soru sorulacak
        const int SORU_PER_SEVIYE = 10;

        public Form1()
        {
            // Bu komut, Form1.Designer.cs dosyasındaki görsel bileşenleri oluşturan metodu çağırır.
            InitializeComponent();
        }

        // Form ilk yüklendiğinde bu fonksiyon çalışır.
        private void Form1_Load(object sender, EventArgs e)
        {
            zamanlayici.Interval = 1000;
            zamanlayici.Tick += zamanlayici_Tick;
            SeviyeyiBaslat();
        }

        void SeviyeyiBaslat()
        {
            kalanSure = 60 + (seviye * 10);
            dogruSayisi = 0;
            yanlisSayisi = 0;
            soruSayaci = 0;
            lblSeviye.Text = "Seviye: " + seviye;
            lblDogru.Text = "Doğru: 0";
            lblYanlis.Text = "Yanlış: 0";
            YeniSoruUret();
            zamanlayici.Start();
        }

        void YeniSoruUret()
        {
            if (soruSayaci >= SORU_PER_SEVIYE)
            {
                SeviyeyiBitir();
                return;
            }
            soruSayaci++;
            int minDeger = 1, maxDeger = 10;
            if (seviye == 2) { minDeger = 10; maxDeger = 50; }
            else if (seviye == 3) { minDeger = 50; maxDeger = 100; }
            else if (seviye == 4) { minDeger = 100; maxDeger = 250; }
            else if (seviye >= 5) { minDeger = 250; maxDeger = 500; }
            sayi1 = rastgele.Next(minDeger, maxDeger);
            sayi2 = rastgele.Next(minDeger, maxDeger);
            lblOperator.Text = "+";
            dogruCevap = sayi1 + sayi2;
            lblSayi1.Text = sayi1.ToString();
            lblSayi2.Text = sayi2.ToString();
            txtCevap.Clear();
            txtCevap.Focus();
        }

        void CevabiKontrolEt()
        {
            if (string.IsNullOrWhiteSpace(txtCevap.Text)) { MessageBox.Show("Lütfen bir cevap girin!"); return; }
            int kullaniciCevabi;
            if (!int.TryParse(txtCevap.Text, out kullaniciCevabi)) { MessageBox.Show("Lütfen sadece sayı girin!"); txtCevap.Clear(); return; }
            if (kullaniciCevabi == dogruCevap)
            {
                dogruSayisi++;
                lblDogru.Text = "Doğru: " + dogruSayisi;
            }
            else
            {
                yanlisSayisi++;
                lblYanlis.Text = "Yanlış: " + yanlisSayisi;
            }
            YeniSoruUret();
        }

        private void btnCevapla_Click(object sender, EventArgs e)
        {
            CevabiKontrolEt();
        }
        private void txtCevap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                CevabiKontrolEt();
            }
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
        void SeviyeyiBitir()
        {
            zamanlayici.Stop();
            if (dogruSayisi >= 6)
            {
                MessageBox.Show($"Tebrikler! {seviye}. seviyeyi {dogruSayisi} doğru ile geçtiniz!");
                seviye++;
                SeviyeyiBaslat();
            }
            else
            {
                MessageBox.Show($"Maalesef bu seviyeyi geçemediniz. Tekrar denemek için Tamam'a basın.");
                SeviyeyiBaslat();
            }
        }
    }
}