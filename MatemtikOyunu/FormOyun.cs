using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace MatematikOyunu
{
    public partial class FormOyun : Form
    {
        Random rastgele = new Random();
        List<Soru> seviyeSorulari = new List<Soru>();
        List<Soru> pasGecilenSorular = new List<Soru>();
        int mevcutSoruIndex = 0;
        bool pasSorulariModu = false;
        private Oyuncu guncelOyuncu;
        private int oyunSeviyesi;
        int puan = 0;
        int dogruSayisi = 0;
        int yanlisSayisi = 0;
        int kalanSure;
        const int SORU_PER_SEVIYE = 20;

        public FormOyun(Oyuncu oyuncu, int seviye)
        {
            InitializeComponent();
            guncelOyuncu = oyuncu;
            oyunSeviyesi = seviye;
        }

        private void FormOyun_Load(object sender, EventArgs e)
        {
            var kayitliOyun = VeriYoneticisi.OyunDurumunuYukle<OyunDurumu>();
            if (kayitliOyun != null && kayitliOyun.OyuncuAdi == guncelOyuncu.Ad && kayitliOyun.Seviye == oyunSeviyesi)
            {
                var cevap = MessageBox.Show("Kaydedilmiş bir oyununuz var. Devam etmek ister misiniz?", "Kayıtlı Oyun Bulundu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (cevap == DialogResult.Yes)
                {
                    OyunuYukle(kayitliOyun);
                    return;
                }
                else
                {
                    VeriYoneticisi.KayitliOyunuSil();
                    MessageBox.Show("Kayıtlı oyun silindi. Seviye baştan başlayacak.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            OyunPanelleriniAyarla(false);
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            OyunPanelleriniAyarla(true);
            SeviyeyiBaslat(oyunSeviyesi);
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            var cevap = MessageBox.Show("Oyundan çıkmak istediğinize emin misiniz? İlerlemeniz kaydedilecek.", "Çıkış Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap == DialogResult.Yes)
            {
                OyunDurumunuKaydet();
                this.Close();
            }
        }

        private void btnCevapla_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCevap.Text, out int cevap)) return;
            Soru mevcutSoru = pasSorulariModu ? pasGecilenSorular[mevcutSoruIndex] : seviyeSorulari[mevcutSoruIndex];
            if (cevap == mevcutSoru.DogruCevap)
            {
                dogruSayisi++;
                puan += oyunSeviyesi * 10;
            }
            else { yanlisSayisi++; }
            SonrakiSoruyaGec();
        }

        private void btnPas_Click(object sender, EventArgs e)
        {
            if (pasSorulariModu) { yanlisSayisi++; }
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

        private void zamanlayici_Tick(object sender, EventArgs e)
        {
            kalanSure--;
            lblKalanSure.Text = "Süre: " + kalanSure;
            if (kalanSure <= 0) SeviyeyiBitir();
        }

        private void txtCevap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnCevapla.PerformClick();
            }
        }

        void SeviyeyiBaslat(int seviye)
        {
            oyunSeviyesi = seviye;
            dogruSayisi = 0;
            yanlisSayisi = 0;
            puan = 0;
            mevcutSoruIndex = 0;
            pasSorulariModu = false;
            seviyeSorulari.Clear();
            pasGecilenSorular.Clear();
            kalanSure = 120 + (oyunSeviyesi * 15);
            for (int i = 0; i < SORU_PER_SEVIYE; i++) seviyeSorulari.Add(SoruUret());
            EtiketleriGuncelle();
            SoruyuGoster();
            zamanlayici.Start();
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
                    if (pasGecilenSorular.Any()) { pasSorulariModu = true; mevcutSoruIndex = 0; SoruyuGoster(); }
                    else { SeviyeyiBitir(); }
                }
                else { SoruyuGoster(); }
            }
        }

        void SeviyeyiBitir()
        {
            zamanlayici.Stop();
            VeriYoneticisi.KayitliOyunuSil();
            if (dogruSayisi >= 11)
            {
                string yildizlar = (dogruSayisi <= 15) ? "★☆☆" : (dogruSayisi <= 18) ? "★★☆" : "★★★";
                if (!guncelOyuncu.SeviyeSkorlari.ContainsKey(oyunSeviyesi) || guncelOyuncu.SeviyeSkorlari[oyunSeviyesi].EnYuksekPuan < puan)
                {
                    guncelOyuncu.SeviyeSkorlari[oyunSeviyesi] = new SkorDetayi { EnYuksekPuan = puan, Yildizlar = yildizlar };
                }
                if (oyunSeviyesi >= guncelOyuncu.KilidiAcikEnYuksekSeviye)
                {
                    guncelOyuncu.KilidiAcikEnYuksekSeviye = oyunSeviyesi + 1;
                }
                VeriYoneticisi.OyuncuGuncelle(guncelOyuncu);
                MessageBox.Show($"Tebrikler, seviyeyi geçtiniz! Puanınız: {puan}, Yıldızınız: {yildizlar}");
            }
            else { MessageBox.Show($"Seviyeyi geçemediniz. {dogruSayisi} doğru yaptınız."); }
            this.Close();
        }

        Soru SoruUret()
        {
            char op = SecilenOperatoruAl();
            int s1 = 0, s2 = 0;
            switch (oyunSeviyesi)
            {
                case 1: s1 = rastgele.Next(1, 10); s2 = rastgele.Next(1, 10); if (op == '/') { s1 = s2 * rastgele.Next(1, 5); } break;
                case 2:
                    if (op == '+' || op == '-') { s1 = rastgele.Next(10, 50); s2 = rastgele.Next(10, 50); }
                    else if (op == '*') { s1 = rastgele.Next(2, 10); s2 = rastgele.Next(2, 10); }
                    else { s2 = rastgele.Next(2, 10); s1 = s2 * rastgele.Next(2, 10); }
                    break;
                case 3:
                    if (op == '+' || op == '-') { s1 = rastgele.Next(20, 100); s2 = rastgele.Next(20, 100); }
                    else if (op == '*') { s1 = rastgele.Next(10, 26); s2 = rastgele.Next(2, 10); }
                    else { s2 = rastgele.Next(2, 10); s1 = s2 * rastgele.Next(10, 20); }
                    break;
                case 4:
                    if (op == '+' || op == '-') { s1 = rastgele.Next(50, 250); s2 = rastgele.Next(50, 250); }
                    else if (op == '*') { s1 = rastgele.Next(10, 30); s2 = rastgele.Next(10, 20); }
                    else { s2 = rastgele.Next(5, 15); s1 = s2 * rastgele.Next(10, 25); }
                    break;
                default:
                    if (op == '+' || op == '-') { s1 = rastgele.Next(100, 1000); s2 = rastgele.Next(100, 1000); }
                    else if (op == '*') { s1 = rastgele.Next(20, 101); s2 = rastgele.Next(10, 51); }
                    else { s2 = rastgele.Next(10, 51); s1 = s2 * rastgele.Next(10, 31); }
                    break;
            }
            if (op == '-' && s1 < s2) { int temp = s1; s1 = s2; s2 = temp; }
            return new Soru(s1, s2, op);
        }

        char SecilenOperatoruAl()
        {
            if (radioToplama.Checked) return '+'; if (radioCikarma.Checked) return '-'; if (radioCarpma.Checked) return '*'; if (radioBolme.Checked) return '/';
            char[] ops = { '+', '-', '*', '/' }; return ops[rastgele.Next(ops.Length)];
        }

        void SoruyuGoster()
        {
            Soru gosterilecekSoru = pasSorulariModu ? pasGecilenSorular[mevcutSoruIndex] : seviyeSorulari[mevcutSoruIndex];
            lblSayi1.Text = gosterilecekSoru.Sayi1.ToString(); lblSayi2.Text = gosterilecekSoru.Sayi2.ToString(); lblOperator.Text = gosterilecekSoru.Operator.ToString();
            txtCevap.Clear(); txtCevap.Focus();
        }

        void EtiketleriGuncelle()
        {
            lblDogru.Text = "Doğru: " + dogruSayisi; lblYanlis.Text = "Yanlış: " + yanlisSayisi; lblPuan.Text = "Puan: " + puan; lblSeviye.Text = "Seviye: " + oyunSeviyesi;
        }

        void OyunPanelleriniAyarla(bool oyunBasladi)
        {
            groupBoxOperatorler.Visible = !oyunBasladi; btnBaslat.Visible = !oyunBasladi;
            lblSayi1.Visible = oyunBasladi; lblSayi2.Visible = oyunBasladi; lblOperator.Visible = oyunBasladi; labelEquals.Visible = oyunBasladi;
            txtCevap.Visible = oyunBasladi; btnCevapla.Visible = oyunBasladi; btnPas.Visible = oyunBasladi; btnCikis.Visible = oyunBasladi;
        }

        public class OyunDurumu
        {
            public string OyuncuAdi { get; set; }
            public int Seviye { get; set; }
            public int Puan { get; set; }
            public int KalanSure { get; set; }
            public int DogruSayisi { get; set; }
            public int YanlisSayisi { get; set; }
            public int MevcutSoruIndex { get; set; }
            public bool PasSorulariModu { get; set; }
            public List<Soru> SeviyeSorulari { get; set; }
            public List<Soru> PasGecilenSorular { get; set; }
        }

        private void OyunDurumunuKaydet()
        {
            var durum = new OyunDurumu { OyuncuAdi = guncelOyuncu.Ad, Seviye = oyunSeviyesi, Puan = this.puan, KalanSure = this.kalanSure, DogruSayisi = this.dogruSayisi, YanlisSayisi = this.yanlisSayisi, MevcutSoruIndex = this.mevcutSoruIndex, PasSorulariModu = this.pasSorulariModu, SeviyeSorulari = this.seviyeSorulari, PasGecilenSorular = this.pasGecilenSorular };
            VeriYoneticisi.OyunDurumunuKaydet(durum);
        }

        private void OyunuYukle(OyunDurumu durum)
        {
            this.puan = durum.Puan; this.kalanSure = durum.KalanSure; this.dogruSayisi = durum.DogruSayisi; this.yanlisSayisi = durum.YanlisSayisi; this.mevcutSoruIndex = durum.MevcutSoruIndex; this.pasSorulariModu = durum.PasSorulariModu; this.seviyeSorulari = durum.SeviyeSorulari; this.pasGecilenSorular = durum.PasGecilenSorular;
            OyunPanelleriniAyarla(true);
            EtiketleriGuncelle();
            SoruyuGoster();
            zamanlayici.Start();
        }
    }
}