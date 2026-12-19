namespace IlanPazari.Formlar
{
    partial class AnaForm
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
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.btnIlanlar = new System.Windows.Forms.Button();
            this.btnKullanicilar = new System.Windows.Forms.Button();
            this.btnKategoriler = new System.Windows.Forms.Button();
            this.btnFavoriler = new System.Windows.Forms.Button();
            this.btnRaporlar = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.pnlAlt = new System.Windows.Forms.Panel();
            this.lblOzet = new System.Windows.Forms.Label();
            this.pnlUst.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(255, 222, 0);
            this.pnlUst.Controls.Add(this.lblAltBaslik);
            this.pnlUst.Controls.Add(this.lblLogo);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(784, 90);
            this.pnlUst.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(32, 45, 64);
            this.lblLogo.Location = new System.Drawing.Point(24, 8);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "ilanpazarı";
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(32, 45, 64);
            this.lblAltBaslik.Location = new System.Drawing.Point(30, 58);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "İlan otomasyonu - VTYS Final Projesi";
            // 
            // btnIlanlar
            // 
            this.btnIlanlar.BackColor = System.Drawing.Color.FromArgb(37, 99, 175);
            this.btnIlanlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIlanlar.FlatAppearance.BorderSize = 0;
            this.btnIlanlar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(67, 129, 205);
            this.btnIlanlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIlanlar.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnIlanlar.ForeColor = System.Drawing.Color.White;
            this.btnIlanlar.Location = new System.Drawing.Point(40, 130);
            this.btnIlanlar.Name = "btnIlanlar";
            this.btnIlanlar.Size = new System.Drawing.Size(220, 100);
            this.btnIlanlar.TabIndex = 1;
            this.btnIlanlar.Text = "İlanlar\r\nilan ver, düzenle, ara";
            this.btnIlanlar.UseVisualStyleBackColor = false;
            this.btnIlanlar.Click += new System.EventHandler(this.btnIlanlar_Click);
            // 
            // btnKullanicilar
            // 
            this.btnKullanicilar.BackColor = System.Drawing.Color.FromArgb(37, 99, 175);
            this.btnKullanicilar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKullanicilar.FlatAppearance.BorderSize = 0;
            this.btnKullanicilar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(67, 129, 205);
            this.btnKullanicilar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKullanicilar.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnKullanicilar.ForeColor = System.Drawing.Color.White;
            this.btnKullanicilar.Location = new System.Drawing.Point(280, 130);
            this.btnKullanicilar.Name = "btnKullanicilar";
            this.btnKullanicilar.Size = new System.Drawing.Size(220, 100);
            this.btnKullanicilar.TabIndex = 2;
            this.btnKullanicilar.Text = "Kullanıcılar\r\nüye bilgileri";
            this.btnKullanicilar.UseVisualStyleBackColor = false;
            this.btnKullanicilar.Click += new System.EventHandler(this.btnKullanicilar_Click);
            // 
            // btnKategoriler
            // 
            this.btnKategoriler.BackColor = System.Drawing.Color.FromArgb(37, 99, 175);
            this.btnKategoriler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKategoriler.FlatAppearance.BorderSize = 0;
            this.btnKategoriler.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(67, 129, 205);
            this.btnKategoriler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKategoriler.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnKategoriler.ForeColor = System.Drawing.Color.White;
            this.btnKategoriler.Location = new System.Drawing.Point(520, 130);
            this.btnKategoriler.Name = "btnKategoriler";
            this.btnKategoriler.Size = new System.Drawing.Size(220, 100);
            this.btnKategoriler.TabIndex = 3;
            this.btnKategoriler.Text = "Kategoriler\r\nilan grupları";
            this.btnKategoriler.UseVisualStyleBackColor = false;
            this.btnKategoriler.Click += new System.EventHandler(this.btnKategoriler_Click);
            // 
            // btnFavoriler
            // 
            this.btnFavoriler.BackColor = System.Drawing.Color.FromArgb(37, 99, 175);
            this.btnFavoriler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFavoriler.FlatAppearance.BorderSize = 0;
            this.btnFavoriler.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(67, 129, 205);
            this.btnFavoriler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavoriler.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnFavoriler.ForeColor = System.Drawing.Color.White;
            this.btnFavoriler.Location = new System.Drawing.Point(40, 250);
            this.btnFavoriler.Name = "btnFavoriler";
            this.btnFavoriler.Size = new System.Drawing.Size(220, 100);
            this.btnFavoriler.TabIndex = 4;
            this.btnFavoriler.Text = "Favoriler\r\nbeğenilen ilanlar";
            this.btnFavoriler.UseVisualStyleBackColor = false;
            this.btnFavoriler.Click += new System.EventHandler(this.btnFavoriler_Click);
            // 
            // btnRaporlar
            // 
            this.btnRaporlar.BackColor = System.Drawing.Color.FromArgb(34, 139, 84);
            this.btnRaporlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRaporlar.FlatAppearance.BorderSize = 0;
            this.btnRaporlar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(64, 169, 114);
            this.btnRaporlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporlar.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnRaporlar.ForeColor = System.Drawing.Color.White;
            this.btnRaporlar.Location = new System.Drawing.Point(280, 250);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Size = new System.Drawing.Size(220, 100);
            this.btnRaporlar.TabIndex = 5;
            this.btnRaporlar.Text = "Raporlar\r\nözel sorgular";
            this.btnRaporlar.UseVisualStyleBackColor = false;
            this.btnRaporlar.Click += new System.EventHandler(this.btnRaporlar_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(120, 128, 140);
            this.btnCikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(150, 158, 170);
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(520, 250);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(220, 100);
            this.btnCikis.TabIndex = 6;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // pnlAlt
            // 
            this.pnlAlt.BackColor = System.Drawing.Color.FromArgb(32, 45, 64);
            this.pnlAlt.Controls.Add(this.lblOzet);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Size = new System.Drawing.Size(784, 40);
            this.pnlAlt.TabIndex = 7;
            // 
            // lblOzet
            // 
            this.lblOzet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOzet.ForeColor = System.Drawing.Color.White;
            this.lblOzet.Name = "lblOzet";
            this.lblOzet.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblOzet.TabIndex = 0;
            this.lblOzet.Text = "Özet bilgiler yükleniyor...";
            this.lblOzet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // AnaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(242, 244, 247);
            this.ClientSize = new System.Drawing.Size(784, 430);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnRaporlar);
            this.Controls.Add(this.btnFavoriler);
            this.Controls.Add(this.btnKategoriler);
            this.Controls.Add(this.btnKullanicilar);
            this.Controls.Add(this.btnIlanlar);
            this.Controls.Add(this.pnlUst);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "İlan Pazarı";
            this.Load += new System.EventHandler(this.AnaForm_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlAlt.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnIlanlar;
        private System.Windows.Forms.Button btnKullanicilar;
        private System.Windows.Forms.Button btnKategoriler;
        private System.Windows.Forms.Button btnFavoriler;
        private System.Windows.Forms.Button btnRaporlar;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Panel pnlAlt;
        private System.Windows.Forms.Label lblOzet;
    }
}
