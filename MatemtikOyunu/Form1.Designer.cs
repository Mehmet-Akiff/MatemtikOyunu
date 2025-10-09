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
            this.label4 = new System.Windows.Forms.Label();
            this.txtCevap = new System.Windows.Forms.TextBox();
            this.btnCevapla = new System.Windows.Forms.Button();
            this.lblKalanSure = new System.Windows.Forms.Label();
            this.lblSeviye = new System.Windows.Forms.Label();
            this.lblDogru = new System.Windows.Forms.Label();
            this.lblYanlis = new System.Windows.Forms.Label();
            this.zamanlayici = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lblSayi1
            // 
            this.lblSayi1.AutoSize = true;
            this.lblSayi1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold);
            this.lblSayi1.Location = new System.Drawing.Point(40, 50);
            this.lblSayi1.Name = "lblSayi1";
            this.lblSayi1.Size = new System.Drawing.Size(46, 31);
            this.lblSayi1.Text = "00";
            // 
            // lblOperator
            // 
            this.lblOperator.AutoSize = true;
            this.lblOperator.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold);
            this.lblOperator.Location = new System.Drawing.Point(100, 50);
            this.lblOperator.Name = "lblOperator";
            this.lblOperator.Size = new System.Drawing.Size(31, 31);
            this.lblOperator.Text = "+";
            // 
            // lblSayi2
            // 
            this.lblSayi2.AutoSize = true;
            this.lblSayi2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold);
            this.lblSayi2.Location = new System.Drawing.Point(145, 50);
            this.lblSayi2.Name = "lblSayi2";
            this.lblSayi2.Size = new System.Drawing.Size(46, 31);
            this.lblSayi2.Text = "00";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(205, 50);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 31);
            this.label4.Text = "=";
            // 
            // txtCevap
            // 
            this.txtCevap.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.txtCevap.Location = new System.Drawing.Point(250, 51);
            this.txtCevap.Name = "txtCevap";
            this.txtCevap.Size = new System.Drawing.Size(100, 31);
            this.txtCevap.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCevap_KeyDown);
            // 
            // btnCevapla
            // 
            this.btnCevapla.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnCevapla.Location = new System.Drawing.Point(365, 51);
            this.btnCevapla.Name = "btnCevapla";
            this.btnCevapla.Size = new System.Drawing.Size(94, 32);
            this.btnCevapla.Text = "Cevapla";
            this.btnCevapla.UseVisualStyleBackColor = true;
            this.btnCevapla.Click += new System.EventHandler(this.btnCevapla_Click);
            // 
            // lblKalanSure
            // 
            this.lblKalanSure.AutoSize = true;
            this.lblKalanSure.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblKalanSure.Location = new System.Drawing.Point(384, 9);
            this.lblKalanSure.Name = "lblKalanSure";
            this.lblKalanSure.Size = new System.Drawing.Size(75, 20);
            this.lblKalanSure.Text = "Süre: 60";
            // 
            // lblSeviye
            // 
            this.lblSeviye.AutoSize = true;
            this.lblSeviye.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblSeviye.Location = new System.Drawing.Point(12, 9);
            this.lblSeviye.Name = "lblSeviye";
            this.lblSeviye.Size = new System.Drawing.Size(73, 20);
            this.lblSeviye.Text = "Seviye: 1";
            // 
            // lblDogru
            // 
            this.lblDogru.AutoSize = true;
            this.lblDogru.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblDogru.ForeColor = System.Drawing.Color.Green;
            this.lblDogru.Location = new System.Drawing.Point(40, 110);
            this.lblDogru.Name = "lblDogru";
            this.lblDogru.Size = new System.Drawing.Size(71, 20);
            this.lblDogru.Text = "Doğru: 0";
            // 
            // lblYanlis
            // 
            this.lblYanlis.AutoSize = true;
            this.lblYanlis.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblYanlis.ForeColor = System.Drawing.Color.Red;
            this.lblYanlis.Location = new System.Drawing.Point(145, 110);
            this.lblYanlis.Name = "lblYanlis";
            this.lblYanlis.Size = new System.Drawing.Size(70, 20);
            this.lblYanlis.Text = "Yanlış: 0";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(484, 161);
            this.Controls.Add(this.lblYanlis);
            this.Controls.Add(this.lblDogru);
            this.Controls.Add(this.lblSeviye);
            this.Controls.Add(this.lblKalanSure);
            this.Controls.Add(this.btnCevapla);
            this.Controls.Add(this.txtCevap);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblSayi2);
            this.Controls.Add(this.lblOperator);
            this.Controls.Add(this.lblSayi1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Matematik Oyunu";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Label lblSayi1;
        private System.Windows.Forms.Label lblOperator;
        private System.Windows.Forms.Label lblSayi2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtCevap;
        private System.Windows.Forms.Button btnCevapla;
        private System.Windows.Forms.Label lblKalanSure;
        private System.Windows.Forms.Label lblSeviye;
        private System.Windows.Forms.Label lblDogru;
        private System.Windows.Forms.Label lblYanlis;
        private System.Windows.Forms.Timer zamanlayici;
    }
}