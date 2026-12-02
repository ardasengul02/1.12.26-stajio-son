using System;
using System.Windows.Forms;
using stajio.Controllers;

namespace stajio.Views
{
    public partial class FrmGiris : Form
    {
        public FrmGiris()
        {
            InitializeComponent();
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
        }
        private void linkLabel1_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            using var form = new FrmSifreSifirlama();
            form.ShowDialog(this);
        }
        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => new FrmIsletmeKayit().Show();
        private void label1_Click(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void FrmGiris_Load(object sender, EventArgs e) { }
        private void lblCizgi_Click(object sender, EventArgs e) { }
        private void txtEmail_TextChanged(object sender, EventArgs e) { }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtSifre.Text;

            // Yerel okul projesi için sabit yönetici girişi.
            if (string.Equals(email, "stajio@gmail", StringComparison.OrdinalIgnoreCase) && password == "1234")
            {
                using var adminPanel = new FrmAdminPanel();
                adminPanel.ShowDialog(this);
                txtSifre.Clear();
                return;
            }

            if (email == "" || password == "")
            {
                MessageBox.Show("E-posta ve şifrenizi giriniz.");
                return;
            }

            try
            {
                var session = new LoginController().Login(email, password);
                if (!session.HasValue)
                {
                    MessageBox.Show("E-posta veya şifre hatalı.");
                    return;
                }

                Form home = session.Value.UserType switch
                {
                    "Student" => new FrmOgrenciAnaSayfa(session.Value.UserId, session.Value.Username),
                    "Company" => new FrmIsletmeAnaSayfa(session.Value.UserId, session.Value.Username),
                    _ => throw new InvalidOperationException("Bilinmeyen kullanıcı türü.")
                };
                home.FormClosed += (s, args) => Close();
                home.Show();
                Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş sırasında bir hata oluştu.\n" + ex.Message,
                    "Giriş hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKapat_Click(object sender, EventArgs e) => Close();
        private void lnkOgrenciKayit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => new FrmOgrenciKayit().Show();
    }
}

