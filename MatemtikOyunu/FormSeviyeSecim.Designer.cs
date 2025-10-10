namespace MatematikOyunu
{
    partial class FormSeviyeSecim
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
            this.flowLayoutPanelSeviyeler = new System.Windows.Forms.FlowLayoutPanel();
            this.lblOyuncuAdi = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // flowLayoutPanelSeviyeler
            // 
            this.flowLayoutPanelSeviyeler.Location = new System.Drawing.Point(12, 53);
            this.flowLayoutPanelSeviyeler.Name = "flowLayoutPanelSeviyeler";
            this.flowLayoutPanelSeviyeler.Size = new System.Drawing.Size(650, 150);
            this.flowLayoutPanelSeviyeler.TabIndex = 0;
            // 
            // lblOyuncuAdi
            // 
            this.lblOyuncuAdi.AutoSize = true;
            this.lblOyuncuAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOyuncuAdi.Location = new System.Drawing.Point(12, 9);
            this.lblOyuncuAdi.Name = "lblOyuncuAdi";
            this.lblOyuncuAdi.Size = new System.Drawing.Size(120, 24);
            this.lblOyuncuAdi.TabIndex = 1;
            this.lblOyuncuAdi.Text = "Hoş Geldin,";
            // 
            // FormSeviyeSecim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(674, 221);
            this.Controls.Add(this.lblOyuncuAdi);
            this.Controls.Add(this.flowLayoutPanelSeviyeler);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormSeviyeSecim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Seviye Seç";
            this.Load += new System.EventHandler(this.FormSeviyeSecim_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelSeviyeler;
        private System.Windows.Forms.Label lblOyuncuAdi;
    }
}