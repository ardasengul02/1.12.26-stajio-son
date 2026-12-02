namespace stajio.Views
{
    partial class FrmOgrenciKayit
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
            lblAdSoyad = new Label();
            lblEmail = new Label();
            lblSifre = new Label();
            lblSifreTekrar = new Label();
            txtSifreTekrar = new TextBox();
            txtEmail = new TextBox();
            txtSifre = new TextBox();
            txtAdSoyad = new TextBox();
            btnKayitOl = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.Indigo;
            lblBaslik.Location = new Point(126, 29);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(247, 41);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "ÖĞRENCİ KAYDI";
            lblBaslik.Click += label1_Click;
            // 
            // lblAdSoyad
            // 
            lblAdSoyad.AutoSize = true;
            lblAdSoyad.Location = new Point(39, 104);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Size = new Size(73, 20);
            lblAdSoyad.TabIndex = 1;
            lblAdSoyad.Text = "Ad Soyad";
            lblAdSoyad.Click += label2_Click;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(39, 152);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(58, 20);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "E-Posta";
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Location = new Point(40, 191);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(39, 20);
            lblSifre.TabIndex = 3;
            lblSifre.Text = "Şifre";
            // 
            // lblSifreTekrar
            // 
            lblSifreTekrar.AutoSize = true;
            lblSifreTekrar.Location = new Point(39, 231);
            lblSifreTekrar.Name = "lblSifreTekrar";
            lblSifreTekrar.Size = new Size(83, 20);
            lblSifreTekrar.TabIndex = 4;
            lblSifreTekrar.Text = "Şifre Tekrar";
            // 
            // txtSifreTekrar
            // 
            txtSifreTekrar.Location = new Point(126, 224);
            txtSifreTekrar.Name = "txtSifreTekrar";
            txtSifreTekrar.Size = new Size(239, 27);
            txtSifreTekrar.TabIndex = 6;
            txtSifreTekrar.UseSystemPasswordChar = true;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(126, 145);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(239, 27);
            txtEmail.TabIndex = 7;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(126, 184);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(239, 27);
            txtSifre.TabIndex = 8;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(126, 97);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(239, 27);
            txtAdSoyad.TabIndex = 9;
            // 
            // btnKayitOl
            // 
            btnKayitOl.BackColor = Color.Indigo;
            btnKayitOl.FlatStyle = FlatStyle.Flat;
            btnKayitOl.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKayitOl.ForeColor = Color.White;
            btnKayitOl.Location = new Point(188, 285);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(111, 29);
            btnKayitOl.TabIndex = 10;
            btnKayitOl.Text = "Kayıt Ol";
            btnKayitOl.UseVisualStyleBackColor = false;
            btnKayitOl.Click += btnKayitOl_Click;
            // 
            // FrmOgrenciKayit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(502, 413);
            Controls.Add(btnKayitOl);
            Controls.Add(txtAdSoyad);
            Controls.Add(txtSifre);
            Controls.Add(txtEmail);
            Controls.Add(txtSifreTekrar);
            Controls.Add(lblSifreTekrar);
            Controls.Add(lblSifre);
            Controls.Add(lblEmail);
            Controls.Add(lblAdSoyad);
            Controls.Add(lblBaslik);
            Name = "FrmOgrenciKayit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Öğrenci Kaydı";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAdSoyad;
        private Label lblEmail;
        private Label lblSifre;
        private Label lblSifreTekrar;
        private TextBox txtSifre;
        private TextBox txtSifreTekrar;
        private TextBox txtEmail;
        private TextBox txtAdSoyad;
        private Button btnKayitOl;
    }
}