using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using stajio.Controllers;

namespace stajio.Views
{
    public partial class FrmOgrenciKayit : Form
    {
        public FrmOgrenciKayit()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string email = txtEmail.Text.Trim();
            string sifre = txtSifre.Text;
            string sifreTekrar = txtSifreTekrar.Text;

            if (adSoyad == "" || email == "" || sifre == "" || sifreTekrar == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }
            if (!email.Contains('@') || !email.Contains('.'))
            {
                MessageBox.Show("Geçerli bir e-posta adresi giriniz.");
                return;
            }
            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler eşleşmiyor.");
                return;
            }

            try
            {
                if (!DemoUserStore.Register(adSoyad, email, sifre, "Student"))
                {
                    MessageBox.Show("Bu e-posta adresi zaten kayıtlı.");
                    return;
                }
                MessageBox.Show("Kayıt başarılı. E-posta ve şifrenle giriş yapabilirsin.");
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
