using System;
using System.Windows.Forms;
using stajio.Controllers;

namespace stajio.Views
{
    public partial class FrmIsletmeKayit : Form
    {
        public FrmIsletmeKayit()
        {
            InitializeComponent();
            btnKayitOl.Click += btnKayitOl_Click;
            txtIsletmeAdi.UseSystemPasswordChar = false;
            txtSifre.UseSystemPasswordChar = true;
            txtSifreTekrar.UseSystemPasswordChar = true;
        }

        private void lblEmail_Click(object sender, EventArgs e) { }

        private void btnKayitOl_Click(object? sender, EventArgs e)
        {
            string name = txtIsletmeAdi.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtSifre.Text;
            if (name == "" || email == "" || password == "" || txtSifreTekrar.Text == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }
            if (!email.Contains('@') || !email.Contains('.'))
            {
                MessageBox.Show("Geçerli bir e-posta adresi giriniz.");
                return;
            }
            if (password != txtSifreTekrar.Text)
            {
                MessageBox.Show("Şifreler eşleşmiyor.");
                return;
            }

            try
            {
                if (!DemoUserStore.Register(name, email, password, "Company"))
                {
                    MessageBox.Show("Bu e-posta adresi zaten kayıtlı.");
                    return;
                }
                MessageBox.Show("İşletme hesabı oluşturuldu. E-posta ve şifrenle giriş yapabilirsin.");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında veritabanına ulaşılamadı. Bağlantı ayarlarını kontrol et.\n" + ex.Message,
                    "Veritabanı bağlantı hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

