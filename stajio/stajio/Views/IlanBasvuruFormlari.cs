using System;
using System.Drawing;
using System.Windows.Forms;
using stajio.Controllers;

namespace stajio.Views
{
    public sealed class FrmIlanEkle : Form
    {
        private readonly int companyUserId;
        private readonly string companyName;
        private readonly InternshipRepository repository = new();
        private readonly TextBox txtTitle;
        private readonly TextBox txtDescription;
        private readonly TextBox txtDepartment;
        private readonly TextBox txtCity;
        private readonly TextBox txtRequirements;
        private readonly NumericUpDown numQuota;
        private readonly DateTimePicker dateDeadline;

        public FrmIlanEkle(int userId, string username)
        {
            companyUserId = userId;
            companyName = username;
            Text = "Yeni staj ilanı";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(660, 690);
            MinimumSize = new Size(676, 729);
            BackColor = Color.FromArgb(246, 244, 249);
            Font = new Font("Segoe UI", 10F);

            Controls.Add(new Label { Text = "Yeni staj ilanı", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.Indigo, Location = new Point(24, 18), AutoSize = true });
            Controls.Add(new Label { Text = "İlan veren: " + companyName, ForeColor = Color.FromArgb(112, 106, 120), Location = new Point(27, 57), AutoSize = true });

            txtTitle = AddTextField("İlan başlığı", 96, 32);
            txtDescription = AddTextField("Görev tanımı", 153, 92, true);
            txtDepartment = AddTextField("Bölüm", 267, 32);
            txtCity = AddTextField("Şehir", 316, 32);
            txtRequirements = AddTextField("Aranan özellikler", 365, 92, true);

            Controls.Add(new Label { Text = "Kontenjan", Location = new Point(27, 478), AutoSize = true });
            numQuota = new NumericUpDown { Location = new Point(180, 474), Size = new Size(440, 30), Minimum = 1, Maximum = 1000, Value = 1 };
            Controls.Add(numQuota);
            Controls.Add(new Label { Text = "Son başvuru", Location = new Point(27, 526), AutoSize = true });
            dateDeadline = new DateTimePicker { Location = new Point(180, 522), Size = new Size(440, 30), MinDate = DateTime.Today, Value = DateTime.Today.AddDays(30), Format = DateTimePickerFormat.Short };
            Controls.Add(dateDeadline);

            var publish = new Button
            {
                Text = "İlanı yayınla", BackColor = Color.Indigo, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(476, 604), Size = new Size(144, 42),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), UseVisualStyleBackColor = false
            };
            publish.FlatAppearance.BorderSize = 0;
            publish.Click += Publish_Click;
            Controls.Add(publish);
            AcceptButton = publish;
        }

        private TextBox AddTextField(string label, int top, int height, bool multiline = false)
        {
            Controls.Add(new Label { Text = label, Location = new Point(27, top + 4), AutoSize = true });
            var textBox = new TextBox
            {
                Location = new Point(180, top),
                Size = new Size(440, height),
                Multiline = multiline,
                ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None
            };
            Controls.Add(textBox);
            return textBox;
        }

        private void Publish_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtDescription.Text) ||
                string.IsNullOrWhiteSpace(txtDepartment.Text) || string.IsNullOrWhiteSpace(txtCity.Text))
            {
                MessageBox.Show("İlan başlığı, görev tanımı, bölüm ve şehir zorunludur.");
                return;
            }
            try
            {
                repository.CreateListing(companyUserId, txtTitle.Text, txtDescription.Text, txtDepartment.Text,
                    txtCity.Text, txtRequirements.Text, (int)numQuota.Value, dateDeadline.Value.Date);
                MessageBox.Show("İlanın yayınlandı.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlan kaydedilemedi.\n" + ex.Message, "İlan ekleme hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public sealed class FrmBasvuru : Form
    {
        private readonly InternshipRepository repository = new();
        private readonly int listingId;
        private readonly int studentUserId;
        private readonly TextBox txtPhone;
        private readonly TextBox txtSchool;
        private readonly TextBox txtDepartment;
        private readonly TextBox txtClassLevel;
        private readonly TextBox txtCoverNote;

        public FrmBasvuru(int selectedListingId, int userId, string username, string title,
            string company, string description, string requirements)
        {
            listingId = selectedListingId;
            studentUserId = userId;
            Text = "Staj başvurusu";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(680, 770);
            MinimumSize = new Size(696, 809);
            BackColor = Color.FromArgb(246, 244, 249);
            Font = new Font("Segoe UI", 10F);

            Controls.Add(new Label { Text = "Staj başvurusu", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.Indigo, Location = new Point(24, 18), AutoSize = true });
            Controls.Add(new Label { Text = title + " · " + company, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(47, 43, 54), Location = new Point(27, 62), AutoSize = true, MaximumSize = new Size(620, 0) });
            Controls.Add(new Label { Text = "Başvuran: " + username, ForeColor = Color.FromArgb(112, 106, 120), Location = new Point(27, 92), AutoSize = true });
            Controls.Add(new Label { Text = description, ForeColor = Color.FromArgb(75, 70, 83), Location = new Point(27, 122), Size = new Size(620, 62), AutoEllipsis = true });
            Controls.Add(new Label { Text = "Aranan özellikler: " + (string.IsNullOrWhiteSpace(requirements) ? "Belirtilmedi" : requirements), ForeColor = Color.FromArgb(112, 106, 120), Location = new Point(27, 188), Size = new Size(620, 48), AutoEllipsis = true });

            txtPhone = AddTextField("Telefon", 252, 32);
            txtSchool = AddTextField("Okul", 301, 32);
            txtDepartment = AddTextField("Bölüm", 350, 32);
            txtClassLevel = AddTextField("Sınıf", 399, 32);
            txtCoverNote = AddTextField("Kısa başvuru notu", 448, 120, true);

            var submit = new Button
            {
                Text = "Başvuruyu gönder", BackColor = Color.Indigo, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(467, 626), Size = new Size(180, 42),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), UseVisualStyleBackColor = false
            };
            submit.FlatAppearance.BorderSize = 0;
            submit.Click += Submit_Click;
            Controls.Add(submit);
            AcceptButton = submit;
        }

        private TextBox AddTextField(string label, int top, int height, bool multiline = false)
        {
            Controls.Add(new Label { Text = label, Location = new Point(27, top + 4), AutoSize = true });
            var textBox = new TextBox
            {
                Location = new Point(190, top),
                Size = new Size(457, height),
                Multiline = multiline,
                ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None
            };
            Controls.Add(textBox);
            return textBox;
        }

        private void Submit_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text) || string.IsNullOrWhiteSpace(txtSchool.Text) ||
                string.IsNullOrWhiteSpace(txtDepartment.Text) || string.IsNullOrWhiteSpace(txtClassLevel.Text) ||
                string.IsNullOrWhiteSpace(txtCoverNote.Text))
            {
                MessageBox.Show("Telefon, okul, bölüm, sınıf ve başvuru notu alanları zorunludur.");
                return;
            }
            try
            {
                if (!repository.SubmitApplication(listingId, studentUserId, txtPhone.Text, txtSchool.Text,
                    txtDepartment.Text, txtClassLevel.Text, txtCoverNote.Text))
                {
                    MessageBox.Show("Bu ilan artık başvuruya açık değil veya kontenjanı doldu.");
                    return;
                }
                MessageBox.Show("Başvurun gönderildi.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (MySql.Data.MySqlClient.MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Bu ilana zaten başvurmuşsun.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Başvuru gönderilemedi.\n" + ex.Message, "Başvuru hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}


