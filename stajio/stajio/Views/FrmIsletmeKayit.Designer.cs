namespace stajio.Views
{
    partial class FrmIsletmeKayit
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblBaslik = new Label();
            lblİsletmeAdi = new Label();
            lblEmail = new Label();
            lblSifre = new Label();
            lblSifreTekrar = new Label();
            txtIsletmeAdi = new TextBox();
            txtEmail = new TextBox();
            txtSifre = new TextBox();
            txtSifreTekrar = new TextBox();
            btnKayitOl = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.Indigo;
            lblBaslik.Location = new Point(130, 27);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(235, 41);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "İŞLETME KAYDI";
            // 
            // lblİsletmeAdi
            // 
            lblİsletmeAdi.AutoSize = true;
            lblİsletmeAdi.Location = new Point(39, 104);
            lblİsletmeAdi.Name = "lblİsletmeAdi";
            lblİsletmeAdi.Size = new Size(84, 20);
            lblİsletmeAdi.TabIndex = 1;
            lblİsletmeAdi.Text = "İşletme Adı";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(39, 152);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(58, 20);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "E-Posta";
            lblEmail.Click += lblEmail_Click;
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Location = new Point(40, 191);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(39, 20);
            lblSifre.TabIndex = 3;
            lblSifre.Text = "Sifre";
            // 
            // lblSifreTekrar
            // 
            lblSifreTekrar.AutoSize = true;
            lblSifreTekrar.Location = new Point(39, 231);
            lblSifreTekrar.Name = "lblSifreTekrar";
            lblSifreTekrar.Size = new Size(83, 20);
            lblSifreTekrar.TabIndex = 4;
            lblSifreTekrar.Text = "Sifre Tekrar";
            // 
            // txtIsletmeAdi
            // 
            txtIsletmeAdi.Location = new Point(126, 97);
            txtIsletmeAdi.Name = "txtIsletmeAdi";
            txtIsletmeAdi.Size = new Size(239, 27);
            txtIsletmeAdi.TabIndex = 5;
            txtIsletmeAdi.UseSystemPasswordChar = false;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(126, 145);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(239, 27);
            txtEmail.TabIndex = 6;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(126, 184);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(239, 27);
            txtSifre.TabIndex = 7;
                        txtSifre.UseSystemPasswordChar = true;
            // 
            // txtSifreTekrar
            // 
            txtSifreTekrar.Location = new Point(126, 224);
            txtSifreTekrar.Name = "txtSifreTekrar";
            txtSifreTekrar.Size = new Size(239, 27);
            txtSifreTekrar.TabIndex = 8;
                        txtSifreTekrar.UseSystemPasswordChar = true;
            // 
            // btnKayitOl
            // 
            btnKayitOl.BackColor = Color.Indigo;
            btnKayitOl.Cursor = Cursors.IBeam;
            btnKayitOl.FlatStyle = FlatStyle.Flat;
            btnKayitOl.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKayitOl.ForeColor = Color.White;
            btnKayitOl.Location = new Point(189, 284);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(111, 29);
            btnKayitOl.TabIndex = 9;
            btnKayitOl.Text = "Kayit Ol";
            btnKayitOl.UseVisualStyleBackColor = false;
            // 
            // FrmIsletmeKayit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(502, 413);
            Controls.Add(btnKayitOl);
            Controls.Add(txtSifreTekrar);
            Controls.Add(txtSifre);
            Controls.Add(txtEmail);
            Controls.Add(txtIsletmeAdi);
            Controls.Add(lblSifreTekrar);
            Controls.Add(lblSifre);
            Controls.Add(lblEmail);
            Controls.Add(lblİsletmeAdi);
            Controls.Add(lblBaslik);
            Name = "FrmIsletmeKayit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "İşletme Kaydı";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblİsletmeAdi;
        private Label lblEmail;
        private Label lblSifre;
        private Label lblSifreTekrar;
        private TextBox txtIsletmeAdi;
        private TextBox txtEmail;
        private TextBox txtSifre;
        private TextBox txtSifreTekrar;
        private Button btnKayitOl;
    }
}

