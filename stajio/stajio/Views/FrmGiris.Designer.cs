namespace stajio.Views
{
    partial class FrmGiris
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
            lblEmail = new Label();
            lblSifre = new Label();
            txtEmail = new TextBox();
            txtSifre = new TextBox();
            btnGiris = new Button();
            linkLabel1 = new LinkLabel();
            lnkIsletmeKayit = new LinkLabel();
            btnKapat = new Button();
            lnkOgrenciKayit = new LinkLabel();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.Indigo;
            lblBaslik.Location = new Point(179, 9);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(159, 41);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "GİRİŞ YAP";
            lblBaslik.Click += label1_Click_1;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblEmail.Location = new Point(47, 87);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(67, 23);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "E-Posta";
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblSifre.Location = new Point(47, 174);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(43, 23);
            lblSifre.TabIndex = 2;
            lblSifre.Text = "Şifre";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 12F);
            txtEmail.Location = new Point(47, 122);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(419, 34);
            txtEmail.TabIndex = 3;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // txtSifre
            // 
            txtSifre.Font = new Font("Segoe UI", 12F);
            txtSifre.Location = new Point(47, 200);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(419, 34);
            txtSifre.TabIndex = 4;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.Indigo;
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.ForeColor = Color.White;
            btnGiris.Location = new Point(47, 260);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(419, 40);
            btnGiris.TabIndex = 5;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += btnGiris_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            linkLabel1.LinkBehavior = LinkBehavior.HoverUnderline;
            linkLabel1.LinkColor = Color.Indigo;
            linkLabel1.Location = new Point(183, 315);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(146, 23);
            linkLabel1.TabIndex = 6;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Şifremi Unuttum";
            // 
            // lnkIsletmeKayit
            // 
            lnkIsletmeKayit.AutoSize = true;
            lnkIsletmeKayit.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lnkIsletmeKayit.LinkBehavior = LinkBehavior.NeverUnderline;
            lnkIsletmeKayit.LinkColor = Color.Indigo;
            lnkIsletmeKayit.Location = new Point(47, 316);
            lnkIsletmeKayit.Name = "lnkIsletmeKayit";
            lnkIsletmeKayit.Size = new Size(114, 20);
            lnkIsletmeKayit.TabIndex = 8;
            lnkIsletmeKayit.TabStop = true;
            lnkIsletmeKayit.Text = "İşletme Kayıt Ol";
            lnkIsletmeKayit.LinkClicked += linkLabel3_LinkClicked;
            // 
            // btnKapat
            // 
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.FlatStyle = FlatStyle.Flat;
            btnKapat.ForeColor = Color.Indigo;
            btnKapat.Location = new Point(478, 8);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(32, 32);
            btnKapat.TabIndex = 9;
            btnKapat.Text = "X";
            btnKapat.UseVisualStyleBackColor = false;
            btnKapat.Click += btnKapat_Click;
            // 
            // lnkOgrenciKayit
            // 
            lnkOgrenciKayit.AutoSize = true;
            lnkOgrenciKayit.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lnkOgrenciKayit.LinkBehavior = LinkBehavior.NeverUnderline;
            lnkOgrenciKayit.LinkColor = Color.Indigo;
            lnkOgrenciKayit.Location = new Point(349, 316);
            lnkOgrenciKayit.Name = "lnkOgrenciKayit";
            lnkOgrenciKayit.Size = new Size(117, 20);
            lnkOgrenciKayit.TabIndex = 10;
            lnkOgrenciKayit.TabStop = true;
            lnkOgrenciKayit.Text = "Öğrenci Kayıt Ol";
            lnkOgrenciKayit.LinkClicked += lnkOgrenciKayit_LinkClicked;
            // 
            // FrmGiris
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 243, 250);
            ClientSize = new Size(520, 400);
            Controls.Add(lnkOgrenciKayit);
            Controls.Add(btnKapat);
            Controls.Add(lnkIsletmeKayit);
            Controls.Add(linkLabel1);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(txtEmail);
            Controls.Add(lblSifre);
            Controls.Add(lblEmail);
            Controls.Add(lblBaslik);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kullanıcı Girişi 1";
            Load += FrmGiris_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblEmail;
        private Label lblSifre;
        private TextBox txtEmail;
        private TextBox txtSifre;
        private Button btnGiris;
        private LinkLabel linkLabel1;
        private LinkLabel lnkOgrenciKayit;
        private LinkLabel lnkIsletmeKayit;
        private Button btnKapat;
    }
}