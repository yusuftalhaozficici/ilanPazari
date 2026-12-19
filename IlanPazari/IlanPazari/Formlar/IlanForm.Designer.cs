namespace IlanPazari.Formlar
{
    partial class IlanForm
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlSol = new System.Windows.Forms.Panel();
            this.lblIlanBaslik = new System.Windows.Forms.Label();
            this.txtBaslik = new System.Windows.Forms.TextBox();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.lblFiyat = new System.Windows.Forms.Label();
            this.nudFiyat = new System.Windows.Forms.NumericUpDown();
            this.lblSehir = new System.Windows.Forms.Label();
            this.txtSehir = new System.Windows.Forms.TextBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.lblKategori = new System.Windows.Forms.Label();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.lblKullanici = new System.Windows.Forms.Label();
            this.cmbKullanici = new System.Windows.Forms.ComboBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.dgvListe = new System.Windows.Forms.DataGridView();
            this.pnlFiltre = new System.Windows.Forms.Panel();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.cmbFiltreKategori = new System.Windows.Forms.ComboBox();
            this.lblMin = new System.Windows.Forms.Label();
            this.nudMin = new System.Windows.Forms.NumericUpDown();
            this.lblMax = new System.Windows.Forms.Label();
            this.nudMax = new System.Windows.Forms.NumericUpDown();
            this.cmbFiltreDurum = new System.Windows.Forms.ComboBox();
            this.btnFiltrele = new System.Windows.Forms.Button();
            this.btnFiltreTemizle = new System.Windows.Forms.Button();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.pnlUst.SuspendLayout();
            this.pnlSol.SuspendLayout();
            this.pnlIcerik.SuspendLayout();
            this.pnlFiltre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFiyat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListe)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(32, 45, 64);
            this.pnlUst.Controls.Add(this.lblAltBaslik);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1184, 72);
            this.pnlUst.TabIndex = 0;
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(255, 222, 0);
            this.lblAltBaslik.Location = new System.Drawing.Point(22, 44);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "İlan ekle, güncelle, sil";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(18, 10);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "İlanlar";
            // 
            // pnlSol
            // 
            this.pnlSol.AutoScroll = true;
            this.pnlSol.BackColor = System.Drawing.Color.White;
            this.pnlSol.Controls.Add(this.btnTemizle);
            this.pnlSol.Controls.Add(this.btnSil);
            this.pnlSol.Controls.Add(this.btnGuncelle);
            this.pnlSol.Controls.Add(this.btnEkle);
            this.pnlSol.Controls.Add(this.cmbKullanici);
            this.pnlSol.Controls.Add(this.lblKullanici);
            this.pnlSol.Controls.Add(this.cmbKategori);
            this.pnlSol.Controls.Add(this.lblKategori);
            this.pnlSol.Controls.Add(this.cmbDurum);
            this.pnlSol.Controls.Add(this.lblDurum);
            this.pnlSol.Controls.Add(this.txtSehir);
            this.pnlSol.Controls.Add(this.lblSehir);
            this.pnlSol.Controls.Add(this.nudFiyat);
            this.pnlSol.Controls.Add(this.lblFiyat);
            this.pnlSol.Controls.Add(this.txtAciklama);
            this.pnlSol.Controls.Add(this.lblAciklama);
            this.pnlSol.Controls.Add(this.txtBaslik);
            this.pnlSol.Controls.Add(this.lblIlanBaslik);
            this.pnlSol.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSol.Location = new System.Drawing.Point(0, 72);
            this.pnlSol.Name = "pnlSol";
            this.pnlSol.Size = new System.Drawing.Size(340, 589);
            this.pnlSol.TabIndex = 1;
            // 
            // lblIlanBaslik
            // 
            this.lblIlanBaslik.AutoSize = true;
            this.lblIlanBaslik.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblIlanBaslik.Location = new System.Drawing.Point(20, 20);
            this.lblIlanBaslik.Name = "lblIlanBaslik";
            this.lblIlanBaslik.TabIndex = 0;
            this.lblIlanBaslik.Text = "Başlık";
            // 
            // txtBaslik
            // 
            this.txtBaslik.MaxLength = 150;
            this.txtBaslik.Location = new System.Drawing.Point(20, 42);
            this.txtBaslik.Name = "txtBaslik";
            this.txtBaslik.Size = new System.Drawing.Size(295, 25);
            this.txtBaslik.TabIndex = 1;
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblAciklama.Location = new System.Drawing.Point(20, 83);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.TabIndex = 2;
            this.lblAciklama.Text = "Açıklama";
            // 
            // txtAciklama
            // 
            this.txtAciklama.MaxLength = 1000;
            this.txtAciklama.Multiline = true;
            this.txtAciklama.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAciklama.Location = new System.Drawing.Point(20, 105);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(295, 70);
            this.txtAciklama.TabIndex = 3;
            // 
            // lblFiyat
            // 
            this.lblFiyat.AutoSize = true;
            this.lblFiyat.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFiyat.Location = new System.Drawing.Point(20, 191);
            this.lblFiyat.Name = "lblFiyat";
            this.lblFiyat.TabIndex = 4;
            this.lblFiyat.Text = "Fiyat (TL)";
            // 
            // nudFiyat
            // 
            this.nudFiyat.DecimalPlaces = 2;
            this.nudFiyat.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.nudFiyat.ThousandsSeparator = true;
            this.nudFiyat.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudFiyat.Location = new System.Drawing.Point(20, 213);
            this.nudFiyat.Name = "nudFiyat";
            this.nudFiyat.Size = new System.Drawing.Size(295, 25);
            this.nudFiyat.TabIndex = 5;
            // 
            // lblSehir
            // 
            this.lblSehir.AutoSize = true;
            this.lblSehir.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSehir.Location = new System.Drawing.Point(20, 254);
            this.lblSehir.Name = "lblSehir";
            this.lblSehir.TabIndex = 6;
            this.lblSehir.Text = "Şehir";
            // 
            // txtSehir
            // 
            this.txtSehir.MaxLength = 50;
            this.txtSehir.Location = new System.Drawing.Point(20, 276);
            this.txtSehir.Name = "txtSehir";
            this.txtSehir.Size = new System.Drawing.Size(295, 25);
            this.txtSehir.TabIndex = 7;
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDurum.Location = new System.Drawing.Point(20, 317);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.TabIndex = 8;
            this.lblDurum.Text = "Durum";
            // 
            // cmbDurum
            // 
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.FormattingEnabled = true;
            this.cmbDurum.Items.AddRange(new object[] { "Aktif", "Satıldı", "Pasif" });
            this.cmbDurum.Location = new System.Drawing.Point(20, 339);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(295, 25);
            this.cmbDurum.TabIndex = 9;
            // 
            // lblKategori
            // 
            this.lblKategori.AutoSize = true;
            this.lblKategori.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblKategori.Location = new System.Drawing.Point(20, 380);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.TabIndex = 10;
            this.lblKategori.Text = "Kategori";
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(20, 402);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(295, 25);
            this.cmbKategori.TabIndex = 11;
            // 
            // lblKullanici
            // 
            this.lblKullanici.AutoSize = true;
            this.lblKullanici.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblKullanici.Location = new System.Drawing.Point(20, 443);
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.TabIndex = 12;
            this.lblKullanici.Text = "İlan Sahibi";
            // 
            // cmbKullanici
            // 
            this.cmbKullanici.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKullanici.FormattingEnabled = true;
            this.cmbKullanici.Location = new System.Drawing.Point(20, 465);
            this.cmbKullanici.Name = "cmbKullanici";
            this.cmbKullanici.Size = new System.Drawing.Size(295, 25);
            this.cmbKullanici.TabIndex = 13;
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(20, 516);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(140, 42);
            this.btnEkle.TabIndex = 14;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(34, 139, 84);
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(46, 168, 104);
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(175, 516);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(140, 42);
            this.btnGuncelle.TabIndex = 15;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(37, 99, 175);
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(56, 122, 205);
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(20, 568);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(140, 42);
            this.btnSil.TabIndex = 16;
            this.btnSil.Text = "Sil";
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(200, 55, 55);
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(222, 80, 80);
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.Location = new System.Drawing.Point(175, 568);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(140, 42);
            this.btnTemizle.TabIndex = 17;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(120, 128, 140);
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(145, 153, 165);
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // pnlIcerik
            // 
            this.pnlIcerik.Controls.Add(this.dgvListe);
            this.pnlIcerik.Controls.Add(this.pnlFiltre);
            this.pnlIcerik.Controls.Add(this.lblKayitSayisi);
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Location = new System.Drawing.Point(340, 72);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Padding = new System.Windows.Forms.Padding(15);
            this.pnlIcerik.Size = new System.Drawing.Size(844, 589);
            this.pnlIcerik.TabIndex = 2;
            // 
            // dgvListe
            // 
            this.dgvListe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvListe.Name = "dgvListe";
            this.dgvListe.TabIndex = 2;
            this.dgvListe.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvListe_CellClick);
            // 
            // pnlFiltre
            // 
            this.pnlFiltre.Controls.Add(this.btnFiltreTemizle);
            this.pnlFiltre.Controls.Add(this.btnFiltrele);
            this.pnlFiltre.Controls.Add(this.cmbFiltreDurum);
            this.pnlFiltre.Controls.Add(this.nudMax);
            this.pnlFiltre.Controls.Add(this.lblMax);
            this.pnlFiltre.Controls.Add(this.nudMin);
            this.pnlFiltre.Controls.Add(this.lblMin);
            this.pnlFiltre.Controls.Add(this.cmbFiltreKategori);
            this.pnlFiltre.Controls.Add(this.txtAra);
            this.pnlFiltre.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltre.Name = "pnlFiltre";
            this.pnlFiltre.Size = new System.Drawing.Size(910, 46);
            this.pnlFiltre.TabIndex = 1;
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(0, 8);
            this.txtAra.Name = "txtAra";
            this.txtAra.PlaceholderText = "Başlıkta ara...";
            this.txtAra.Size = new System.Drawing.Size(180, 25);
            this.txtAra.TabIndex = 0;
            // 
            // cmbFiltreKategori
            // 
            this.cmbFiltreKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltreKategori.Location = new System.Drawing.Point(190, 8);
            this.cmbFiltreKategori.Name = "cmbFiltreKategori";
            this.cmbFiltreKategori.Size = new System.Drawing.Size(150, 25);
            this.cmbFiltreKategori.TabIndex = 1;
            // 
            // lblMin
            // 
            this.lblMin.AutoSize = true;
            this.lblMin.Location = new System.Drawing.Point(352, 11);
            this.lblMin.Name = "lblMin";
            this.lblMin.TabIndex = 2;
            this.lblMin.Text = "Min";
            // 
            // lblMax
            // 
            this.lblMax.AutoSize = true;
            this.lblMax.Location = new System.Drawing.Point(487, 11);
            this.lblMax.Name = "lblMax";
            this.lblMax.TabIndex = 2;
            this.lblMax.Text = "Max";
            // 
            // nudMin
            // 
            this.nudMin.Location = new System.Drawing.Point(385, 8);
            this.nudMin.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.nudMin.Name = "nudMin";
            this.nudMin.Size = new System.Drawing.Size(92, 25);
            this.nudMin.TabIndex = 3;
            this.nudMin.ThousandsSeparator = true;
            // 
            // nudMax
            // 
            this.nudMax.Location = new System.Drawing.Point(522, 8);
            this.nudMax.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.nudMax.Name = "nudMax";
            this.nudMax.Size = new System.Drawing.Size(92, 25);
            this.nudMax.TabIndex = 3;
            this.nudMax.ThousandsSeparator = true;
            // 
            // cmbFiltreDurum
            // 
            this.cmbFiltreDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltreDurum.Items.AddRange(new object[] { "(Tüm durumlar)", "Aktif", "Satıldı", "Pasif" });
            this.cmbFiltreDurum.Location = new System.Drawing.Point(626, 8);
            this.cmbFiltreDurum.Name = "cmbFiltreDurum";
            this.cmbFiltreDurum.Size = new System.Drawing.Size(115, 25);
            this.cmbFiltreDurum.TabIndex = 4;
            // 
            // btnFiltrele
            // 
            this.btnFiltrele.BackColor = System.Drawing.Color.FromArgb(32, 45, 64);
            this.btnFiltrele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltrele.FlatAppearance.BorderSize = 0;
            this.btnFiltrele.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(48, 66, 92);
            this.btnFiltrele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiltrele.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnFiltrele.ForeColor = System.Drawing.Color.White;
            this.btnFiltrele.Location = new System.Drawing.Point(751, 6);
            this.btnFiltrele.Name = "btnFiltrele";
            this.btnFiltrele.Size = new System.Drawing.Size(80, 30);
            this.btnFiltrele.TabIndex = 5;
            this.btnFiltrele.Text = "Filtrele";
            this.btnFiltrele.UseVisualStyleBackColor = false;
            this.btnFiltrele.Click += new System.EventHandler(this.btnFiltrele_Click);
            // 
            // btnFiltreTemizle
            // 
            this.btnFiltreTemizle.BackColor = System.Drawing.Color.FromArgb(120, 128, 140);
            this.btnFiltreTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltreTemizle.FlatAppearance.BorderSize = 0;
            this.btnFiltreTemizle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(145, 153, 165);
            this.btnFiltreTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiltreTemizle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnFiltreTemizle.ForeColor = System.Drawing.Color.White;
            this.btnFiltreTemizle.Location = new System.Drawing.Point(836, 6);
            this.btnFiltreTemizle.Name = "btnFiltreTemizle";
            this.btnFiltreTemizle.Size = new System.Drawing.Size(70, 30);
            this.btnFiltreTemizle.TabIndex = 5;
            this.btnFiltreTemizle.Text = "Sıfırla";
            this.btnFiltreTemizle.UseVisualStyleBackColor = false;
            this.btnFiltreTemizle.Click += new System.EventHandler(this.btnFiltreTemizle_Click);
            // 
            // lblKayitSayisi
            // 
            this.lblKayitSayisi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKayitSayisi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKayitSayisi.ForeColor = System.Drawing.Color.FromArgb(32, 45, 64);
            this.lblKayitSayisi.Name = "lblKayitSayisi";
            this.lblKayitSayisi.Size = new System.Drawing.Size(814, 30);
            this.lblKayitSayisi.TabIndex = 0;
            this.lblKayitSayisi.Text = "Kayıtlar";
            // 
            // IlanForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(242, 244, 247);
            this.ClientSize = new System.Drawing.Size(1290, 712);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlSol);
            this.Controls.Add(this.pnlUst);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(950, 752);
            this.Name = "IlanForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "İlan Pazarı - İlanlar";
            this.Load += new System.EventHandler(this.IlanForm_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlSol.ResumeLayout(false);
            this.pnlSol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFiyat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListe)).EndInit();
            this.pnlFiltre.ResumeLayout(false);
            this.pnlFiltre.PerformLayout();
            this.pnlIcerik.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlSol;
        private System.Windows.Forms.Label lblIlanBaslik;
        private System.Windows.Forms.TextBox txtBaslik;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.Label lblFiyat;
        private System.Windows.Forms.NumericUpDown nudFiyat;
        private System.Windows.Forms.Label lblSehir;
        private System.Windows.Forms.TextBox txtSehir;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.ComboBox cmbKullanici;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Panel pnlIcerik;
        private System.Windows.Forms.DataGridView dgvListe;
        private System.Windows.Forms.Panel pnlFiltre;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.ComboBox cmbFiltreKategori;
        private System.Windows.Forms.Label lblMin;
        private System.Windows.Forms.NumericUpDown nudMin;
        private System.Windows.Forms.Label lblMax;
        private System.Windows.Forms.NumericUpDown nudMax;
        private System.Windows.Forms.ComboBox cmbFiltreDurum;
        private System.Windows.Forms.Button btnFiltrele;
        private System.Windows.Forms.Button btnFiltreTemizle;
        private System.Windows.Forms.Label lblKayitSayisi;
    }
}
