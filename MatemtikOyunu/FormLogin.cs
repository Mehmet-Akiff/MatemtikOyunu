using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace MatematikOyunu
{
    public partial class FormLogin : Form
    {
        private List<Oyuncu> oyuncular;

        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            oyuncular = VeriYoneticisi.TumOyunculariYukle();
            listBoxOyuncular.DataSource = oyuncular.Select(o => o.Ad).ToList();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            Oyuncu secilenOyuncu = null;
            string oyuncuAdi = txtYeniOyuncuAdi.Text.Trim();

            if (!string.IsNullOrEmpty(oyuncuAdi))
            {
                secilenOyuncu = oyuncular.FirstOrDefault(o => o.Ad.Equals(oyuncuAdi, StringComparison.OrdinalIgnoreCase));
                if (secilenOyuncu == null)
                {
                    secilenOyuncu = new Oyuncu(oyuncuAdi);
                    oyuncular.Add(secilenOyuncu);
                    VeriYoneticisi.TumOyunculariKaydet(oyuncular);
                }
            }
            else if (listBoxOyuncular.SelectedItem != null)
            {
                secilenOyuncu = oyuncular.First(o => o.Ad == listBoxOyuncular.SelectedItem.ToString());
            }

            if (secilenOyuncu != null)
            {
                FormSeviyeSecim seviyeEkrani = new FormSeviyeSecim(secilenOyuncu);
                seviyeEkrani.FormClosed += (s, args) => this.Close();
                seviyeEkrani.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Lütfen bir oyuncu seçin veya yeni bir oyuncu adı girin.");
            }
        }
    }
}