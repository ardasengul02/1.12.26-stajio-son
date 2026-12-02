using System;
using System.Drawing;
using System.Windows.Forms;
using stajio.Controllers;

namespace stajio.Views
{
    public sealed class FrmSifreSifirlama : Form
    {
        private readonly PasswordResetService resetService = new();
        private readonly TextBox txtEmail;
        private readonly TextBox txtCode;
        private readonly TextBox txtNewPassword;
        private readonly TextBox txtConfirmPassword;
        private readonly Button btnSendCode;
        private readonly Button btnReset;
        private readonly Label lblStatus;

        public FrmSifreSifirlama()
        {
            Text = "Şifre sıfırlama";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(540, 510);
            MinimumSize = new Size(556, 549);
            BackColor = Color.FromArgb(246, 244, 249);
            Font = new Font("Segoe UI", 10F);

            Controls.Add(new Label
            {
                Text = "Şifremi Unuttum", AutoSize = true,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.Indigo,
                Location = new Point(28, 22)
            });
            Controls.Add(new Label
            {
                Text = "E-posta adresini yaz; hesabın varsa doğrulama kodu gönderelim.",
                AutoSize = false, Size = new Size(480, 42), ForeColor = Color.FromArgb(112, 106, 120),
                Location = new Point(30, 68)
            });

            AddLabel("E-posta", 128);
            txtEmail = AddTextBox(130);
            btnSendCode = new Button
            {
                Text = "Kod gönder", BackColor = Color.Indigo, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(362, 170), Size = new Size(148, 38),
                UseVisualStyleBackColor = false
            };
            btnSendCode.FlatAppearance.BorderSize = 0;
            btnSendCode.Click += SendCode_Click;
            Controls.Add(btnSendCode);

            lblStatus = new Label
            {
                AutoSize = false, Size = new Size(480, 42), ForeColor = Color.FromArgb(82, 76, 92),
                Location = new Point(30, 218)
            };
            Controls.Add(lblStatus);

            AddLabel("E-postadaki kod", 270);
            txtCode = AddTextBox(272);
            AddLabel("Yeni şifre", 320);
            txtNewPassword = AddTextBox(322, true);
            AddLabel("Şifre tekrar", 370);
            txtConfirmPassword = AddTextBox(372, true);
            btnReset = new Button
            {
                Text = "Şifreyi değiştir", BackColor = Color.Indigo, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(350, 430), Size = new Size(160, 40),
                UseVisualStyleBackColor = false
            };
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.Click += Reset_Click;
            Controls.Add(btnReset);
            txtCode.Enabled = false;
            txtNewPassword.Enabled = false;
            txtConfirmPassword.Enabled = false;
            btnReset.Enabled = false;
            AcceptButton = btnSendCode;
        }

        private void AddLabel(string text, int top) => Controls.Add(new Label
        {
            Text = text, AutoSize = true, Location = new Point(30, top + 5), ForeColor = Color.FromArgb(47, 43, 54)
        });

        private TextBox AddTextBox(int top, bool password = false)
        {
            var textBox = new TextBox
            {
                Location = new Point(180, top), Size = new Size(330, 30),
                UseSystemPasswordChar = password
            };
            Controls.Add(textBox);
            return textBox;
        }

        private void SendCode_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains('@'))
            {
                MessageBox.Show("Geçerli bir e-posta adresi yaz.");
                return;
            }
            try
            {
                resetService.SendCode(txtEmail.Text);
                lblStatus.Text = "E-posta kayıtlıysa 10 dakika geçerli kod gönderildi. Yeni kod için 60 saniye bekle.";
                txtCode.Enabled = true;
                txtNewPassword.Enabled = true;
                txtConfirmPassword.Enabled = true;
                btnReset.Enabled = true;
                AcceptButton = btnReset;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kod gönderilemedi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Reset_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) || txtCode.Text.Trim().Length != 6)
            {
                MessageBox.Show("E-postadaki 6 haneli kodu gir.");
                return;
            }
            if (txtNewPassword.Text.Length < 8)
            {
                MessageBox.Show("Yeni şifren en az 8 karakter olmalı.");
                return;
            }
            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Şifreler eşleşmiyor.");
                return;
            }

            try
            {
                if (!resetService.ResetPassword(txtEmail.Text, txtCode.Text, txtNewPassword.Text))
                {
                    MessageBox.Show("Kod geçersiz, süresi dolmuş veya deneme sınırı aşılmış. Yeni kod iste.");
                    return;
                }
                MessageBox.Show("Şifren güncellendi. Yeni şifrenle giriş yapabilirsin.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Şifre güncellenemedi.\n" + ex.Message,
                    "Şifre sıfırlama", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

