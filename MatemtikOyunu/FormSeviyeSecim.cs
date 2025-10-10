using System;
using System.Drawing;
using System.Windows.Forms;

namespace MatematikOyunu
{
    public partial class FormSeviyeSecim : Form
    {
        private Oyuncu guncelOyuncu;

        public FormSeviyeSecim(Oyuncu oyuncu)
        {
            InitializeComponent();
            guncelOyuncu = oyuncu;
        }

        private void FormSeviyeSecim_Load(object sender, EventArgs e)
        {
            lblOyuncuAdi.Text = $"Hoş Geldin, {guncelOyuncu.Ad}!";
            SeviyeKutulariniOlustur();
        }

        private void SeviyeKutulariniOlustur()
        {
            flowLayoutPanelSeviyeler.Controls.Clear();
            for (int i = 1; i <= 5; i++)
            {
                Button btnSeviye = new Button();
                btnSeviye.Size = new System.Drawing.Size(120, 120);
                btnSeviye.Font = new Font("Arial", 14, FontStyle.Bold);
                btnSeviye.Tag = i;
                bool kilidiAcik = i <= guncelOyuncu.KilidiAcikEnYuksekSeviye;
                btnSeviye.Enabled = kilidiAcik;
                string seviyeMetni = $"Seviye {i}\n";
                if (kilidiAcik)
                {
                    btnSeviye.BackColor = Color.LightGreen;
                    if (guncelOyuncu.SeviyeSkorlari.ContainsKey(i))
                    {
                        var skor = guncelOyuncu.SeviyeSkorlari[i];
                        seviyeMetni += $"Skor: {skor.EnYuksekPuan}\n{skor.Yildizlar}";
                    }
                }
                else
                {
                    btnSeviye.BackColor = Color.LightGray;
                    seviyeMetni += "🔒";
                }
                btnSeviye.Text = seviyeMetni;
                btnSeviye.Click += BtnSeviye_Click;
                flowLayoutPanelSeviyeler.Controls.Add(btnSeviye);
            }
        }

        private void BtnSeviye_Click(object sender, EventArgs e)
        {
            Button tiklananButon = sender as Button;
            int secilenSeviye = (int)tiklananButon.Tag;
            FormOyun oyunEkrani = new FormOyun(guncelOyuncu, secilenSeviye);
            oyunEkrani.FormClosed += (s, args) =>
            {
                var sonOyuncuHali = VeriYoneticisi.TumOyunculariYukle().Find(o => o.Ad == guncelOyuncu.Ad);
                if (sonOyuncuHali != null) this.guncelOyuncu = sonOyuncuHali;
                SeviyeKutulariniOlustur();
                this.Show();
            };
            oyunEkrani.Show();
            this.Hide();
        }
    }
}