namespace MatematikOyunu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblSayi1 = new System.Windows.Forms.Label();
            this.lblOperator = new System.Windows.Forms.Label();
            this.lblSayi2 = new System.Windows.Forms.Label();
            this.labelEquals = new System.Windows.Forms.Label();
            this.txtCevap = new System.Windows.Forms.TextBox();
            this.btnCevapla = new System.Windows.Forms.Button();
            this.lblKalanSure = new System.Windows.Forms.Label();
            this.lblSeviye = new System.Windows.Forms.Label();
            this.lblDogru = new System.Windows.Forms.Label();
            this.lblYanlis = new System.Windows.Forms.Label();
            this.zamanlayici = new System.Windows.Forms.Timer(this.components);
            this.btnPas = new System.Windows.Forms.Button();
            this.lblPuan = new System.Windows.Forms.Label();
            this.lblYildizlar = new System.Windows.Forms.Label();
            this.groupBoxOperatorler = new System.Windows.Forms.GroupBox();
            this.radioRastgele = new System.Windows.Forms.RadioButton();
            this.radioBolme = new System.Windows.Forms.RadioButton();
            this.radioCarpma = new System.Windows.Forms.RadioButton();
            this.radioCikarma = new System.Windows.Forms.RadioButton();
            this.radioToplama = new System.Windows.Forms.RadioButton();
            this.btnBaslat = new System.Windows.Forms.Button();
            this.groupBoxOperatorler.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblSayi1
            // 
            this.lblSayi1.AutoSize = true;
            this.lblSayi1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold);
            this.lblSayi1.Location = new System.Drawing.Point(50, 150);
            this.lblSayi1.Name = "lblSayi1";
            this.lblSayi1.Size = new System.Drawing.Size(55, 37);
            this.lblSayi1.Text = "00";
            // 
            // lblOperator
            // 
            this.lblOperator.AutoSize = true;
            this.lblOperator.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold);
            this.lblOperator.Location = new System.Drawing.Point(120, 150);
            this.lblOperator.Name = "lblOperator";
            this.lblOperator.Size = new System.Drawing.Size(37, 37);
            this.lblOperator.Text = "+";
            // 
            // lblSayi2
            // 
            this.lblSayi2.AutoSize = true;
            this.lblSayi2.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold);
            this.lblSayi2.Location = new System.Drawing.Point(170, 150);
            this.lblSayi2.Name = "lblSayi2";
            this.lblSayi2.Size = new System.Drawing.Size(55, 37);
            this.lblSayi2.Text = "00";
            // 
            // labelEquals
            // 
            this.labelEquals.AutoSize = true;
            this.labelEquals.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold);
            this.labelEquals.Location = new System.Drawing.Point(240, 150);
            this.labelEquals.Name = "labelEquals";
            this.labelEquals.Size = new System.Drawing.Size(37, 37);
            this.labelEquals.Text = "=";
            // 
            // txtCevap
            // 
            this.txtCevap.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F);
            this.txtCevap.Location = new System.Drawing.Point(290, 150);
            this.txtCevap.Name = "txtCevap";
            this.txtCevap.Size = new System.Drawing.Size(115, 38);
            this.txtCevap.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCevap_KeyDown);
            // 
            // btnCevapla
            // 
            this.btnCevapla.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnCevapla.Location = new System.Drawing.Point(420, 150);
            this.btnCevapla.Name = "btnCevapla";
            this.btnCevapla.Size = new System.Drawing.Size(94, 38);
            this.btnCevapla.Text = "Cevapla";
            this.btnCevapla.UseVisualStyleBackColor = true;
            this.btnCevapla.Click += new System.EventHandler(this.btnCevapla_Click);
            // 
            // lblKalanSure
            // 
            this.lblKalanSure.AutoSize = true;
            this.lblKalanSure.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblKalanSure.Location = new System.Drawing.Point(450, 9);
            this.lblKalanSure.Name = "lblKalanSure";
            this.lblKalanSure.Size = new System.Drawing.Size(84, 20);
            this.lblKalanSure.Text = "Süre: 120";
            // 
            // lblSeviye
            // 
            this.lblSeviye.AutoSize = true;
            this.lblSeviye.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblSeviye.Location = new System.Drawing.Point(12, 9);
            this.lblSeviye.Name = "lblSeviye";
            this.lblSeviye.Size = new System.Drawing.Size(82, 20);
            this.lblSeviye.Text = "Seviye: 1";
            // 
            // lblDogru
            // 
            this.lblDogru.AutoSize = true;
            this.lblDogru.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblDogru.ForeColor = System.Drawing.Color.Green;
            this.lblDogru.Location = new System.Drawing.Point(53, 220);
            this.lblDogru.Name = "lblDogru";
            this.lblDogru.Size = new System.Drawing.Size(71, 20);
            this.lblDogru.Text = "Doğru: 0";
            // 
            // lblYanlis
            // 
            this.lblYanlis.AutoSize = true;
            this.lblYanlis.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblYanlis.ForeColor = System.Drawing.Color.Red;
            this.lblYanlis.Location = new System.Drawing.Point(166, 220);
            this.lblYanlis.Name = "lblYanlis";
            this.lblYanlis.Size = new System.Drawing.Size(70, 20);
            this.lblYanlis.Text = "Yanlış: 0";
            // 
            // btnPas
            // 
            this.btnPas.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnPas.Location = new System.Drawing.Point(520, 150);
            this.btnPas.Name = "btnPas";
            this.btnPas.Size = new System.Drawing.Size(65, 38);
            this.btnPas.Text = "PAS";
            this.btnPas.UseVisualStyleBackColor = true;
            this.btnPas.Click += new System.EventHandler(this.btnPas_Click);
            // 
            // lblPuan
            // 
            this.lblPuan.AutoSize = true;
            this.lblPuan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblPuan.Location = new System.Drawing.Point(273, 220);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(66, 20);
            this.lblPuan.Text = "Puan: 0";
            // 
            // lblYildizlar
            // 
            this.lblYildizlar.AutoSize = true;
            this.lblYildizlar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblYildizlar.Location = new System.Drawing.Point(388, 220);
            this.lblYildizlar.Name = "lblYildizlar";
            this.lblYildizlar.Size = new System.Drawing.Size(86, 20);
            this.lblYildizlar.Text = "Yıldız: Yok";
            // 
            // groupBoxOperatorler
            // 
            this.groupBoxOperatorler.Controls.Add(this.radioRastgele);
            this.groupBoxOperatorler.Controls.Add(this.radioBolme);
            this.groupBoxOperatorler.Controls.Add(this.radioCarpma);
            this.groupBoxOperatorler.Controls.Add(this.radioCikarma);
            this.groupBoxOperatorler.Controls.Add(this.radioToplama);
            this.groupBoxOperatorler.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.groupBoxOperatorler.Location = new System.Drawing.Point(16, 40);
            this.groupBoxOperatorler.Name = "groupBoxOperatorler";
            this.groupBoxOperatorler.Size = new System.Drawing.Size(400, 50);
            this.groupBoxOperatorler.TabStop = false;
            this.groupBoxOperatorler.Text = "İşlem Türü Seçin";
            // 
            // radioRastgele
            // 
            this.radioRastgele.AutoSize = true;
            this.radioRastgele.Checked = true;
            this.radioRastgele.Location = new System.Drawing.Point(305, 20);
            this.radioRastgele.Name = "radioRastgele";
            this.radioRastgele.Size = new System.Drawing.Size(78, 20);
            this.radioRastgele.TabStop = true;
            this.radioRastgele.Text = "Rastgele";
            this.radioRastgele.UseVisualStyleBackColor = true;
            // 
            // radioBolme
            // 
            this.radioBolme.AutoSize = true;
            this.radioBolme.Location = new System.Drawing.Point(230, 20);
            this.radioBolme.Name = "radioBolme";
            this.radioBolme.Size = new System.Drawing.Size(64, 20);
            this.radioBolme.Text = "Bölme";
            this.radioBolme.UseVisualStyleBackColor = true;
            // 
            // radioCarpma
            // 
            this.radioCarpma.AutoSize = true;
            this.radioCarpma.Location = new System.Drawing.Point(145, 20);
            this.radioCarpma.Name = "radioCarpma";
            this.radioCarpma.Size = new System.Drawing.Size(72, 20);
            this.radioCarpma.Text = "Çarpma";
            this.radioCarpma.UseVisualStyleBackColor = true;
            // 
            // radioCikarma
            // 
            this.radioCikarma.AutoSize = true;
            this.radioCikarma.Location = new System.Drawing.Point(60, 20);
            this.radioCikarma.Name = "radioCikarma";
            this.radioCikarma.Size = new System.Drawing.Size(74, 20);
            this.radioCikarma.Text = "Çıkarma";
            this.radioCikarma.UseVisualStyleBackColor = true;
            // 
            // radioToplama
            // 
            this.radioToplama.AutoSize = true;
            this.radioToplama.Location = new System.Drawing.Point(7, 20);
            this.radioToplama.Name = "radioToplama";
            this.radioToplama.Size = new System.Drawing.Size(80, 20);
            this.radioToplama.Text = "Toplama";
            this.radioToplama.UseVisualStyleBackColor = true;
            // 
            // btnBaslat
            // 
            this.btnBaslat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnBaslat.Location = new System.Drawing.Point(422, 49);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(163, 41);
            this.btnBaslat.Text = "Oyunu Başlat";
            this.btnBaslat.UseVisualStyleBackColor = true;
            this.btnBaslat.Click += new System.EventHandler(this.btnBaslat_Click);
            // 
            // Form1
            // 
            this.AcceptButton = this.btnCevapla;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(604, 261);
            this.Controls.Add(this.btnBaslat);
            this.Controls.Add(this.groupBoxOperatorler);
            this.Controls.Add(this.lblYildizlar);
            this.Controls.Add(this.lblPuan);
            this.Controls.Add(this.btnPas);
            this.Controls.Add(this.lblYanlis);
            this.Controls.Add(this.lblDogru);
            this.Controls.Add(this.lblSeviye);
            this.Controls.Add(this.lblKalanSure);
            this.Controls.Add(this.btnCevapla);
            this.Controls.Add(this.txtCevap);
            this.Controls.Add(this.labelEquals);
            this.Controls.Add(this.lblSayi2);
            this.Controls.Add(this.lblOperator);
            this.Controls.Add(this.lblSayi1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Matematik Oyunu V2";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBoxOperatorler.ResumeLayout(false);
            this.groupBoxOperatorler.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblSayi1;
        private System.Windows.Forms.Label lblOperator;
        private System.Windows.Forms.Label lblSayi2;
        private System.Windows.Forms.Label labelEquals;
        private System.Windows.Forms.TextBox txtCevap;
        private System.Windows.Forms.Button btnCevapla;
        private System.Windows.Forms.Label lblKalanSure;
        private System.Windows.Forms.Label lblSeviye;
        private System.Windows.Forms.Label lblDogru;
        private System.Windows.Forms.Label lblYanlis;
        private System.Windows.Forms.Timer zamanlayici;
        private System.Windows.Forms.Button btnPas;
        private System.Windows.Forms.Label lblPuan;
        private System.Windows.Forms.Label lblYildizlar;
        private System.Windows.Forms.GroupBox groupBoxOperatorler;
        private System.Windows.Forms.RadioButton radioRastgele;
        private System.Windows.Forms.RadioButton radioBolme;
        private System.Windows.Forms.RadioButton radioCarpma;
        private System.Windows.Forms.RadioButton radioCikarma;
        private System.Windows.Forms.RadioButton radioToplama;
        private System.Windows.Forms.Button btnBaslat;
    }
}