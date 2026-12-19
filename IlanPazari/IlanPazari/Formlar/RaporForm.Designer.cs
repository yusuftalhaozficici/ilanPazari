namespace IlanPazari.Formlar
{
    partial class RaporForm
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlSecim = new System.Windows.Forms.Panel();
            this.btnGoster = new System.Windows.Forms.Button();
            this.cmbRapor = new System.Windows.Forms.ComboBox();
            this.lblRapor = new System.Windows.Forms.Label();
            this.dgvRapor = new System.Windows.Forms.DataGridView();
            this.pnlUst.SuspendLayout();
            this.pnlSecim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(32, 45, 64);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(984, 60);
            this.pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(18, 14);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Raporlar";
            // 
            // pnlSecim
            // 
            this.pnlSecim.Controls.Add(this.btnGoster);
            this.pnlSecim.Controls.Add(this.cmbRapor);
            this.pnlSecim.Controls.Add(this.lblRapor);
            this.pnlSecim.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSecim.Name = "pnlSecim";
            this.pnlSecim.Size = new System.Drawing.Size(984, 60);
            this.pnlSecim.TabIndex = 1;
            // 
            // lblRapor
            // 
            this.lblRapor.AutoSize = true;
            this.lblRapor.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblRapor.Location = new System.Drawing.Point(18, 20);
            this.lblRapor.Name = "lblRapor";
            this.lblRapor.TabIndex = 0;
            this.lblRapor.Text = "Rapor:";
            // 
            // cmbRapor
            // 
            this.cmbRapor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRapor.FormattingEnabled = true;
            this.cmbRapor.Items.AddRange(new object[] { "En pahalı 10 ilan", "En çok ilan veren kullanıcılar", "En çok ürün satan kullanıcılar", "Kategori istatistikleri", "En çok favorilenen ilanlar" });
            this.cmbRapor.Location = new System.Drawing.Point(80, 17);
            this.cmbRapor.Name = "cmbRapor";
            this.cmbRapor.Size = new System.Drawing.Size(320, 25);
            this.cmbRapor.TabIndex = 1;
            // 
            // btnGoster
            // 
            this.btnGoster.BackColor = System.Drawing.Color.FromArgb(34, 139, 84);
            this.btnGoster.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGoster.FlatAppearance.BorderSize = 0;
            this.btnGoster.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(46, 168, 104);
            this.btnGoster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoster.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnGoster.ForeColor = System.Drawing.Color.White;
            this.btnGoster.Location = new System.Drawing.Point(415, 13);
            this.btnGoster.Name = "btnGoster";
            this.btnGoster.Size = new System.Drawing.Size(120, 34);
            this.btnGoster.TabIndex = 2;
            this.btnGoster.Text = "Göster";
            this.btnGoster.UseVisualStyleBackColor = false;
            this.btnGoster.Click += new System.EventHandler(this.btnGoster_Click);
            // 
            // dgvRapor
            // 
            this.dgvRapor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRapor.Name = "dgvRapor";
            this.dgvRapor.TabIndex = 2;
            // 
            // RaporForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.dgvRapor);
            this.Controls.Add(this.pnlSecim);
            this.Controls.Add(this.pnlUst);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "RaporForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "İlan Pazarı - Raporlar";
            this.Load += new System.EventHandler(this.RaporForm_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlSecim.ResumeLayout(false);
            this.pnlSecim.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlSecim;
        private System.Windows.Forms.Button btnGoster;
        private System.Windows.Forms.ComboBox cmbRapor;
        private System.Windows.Forms.Label lblRapor;
        private System.Windows.Forms.DataGridView dgvRapor;
    }
}
