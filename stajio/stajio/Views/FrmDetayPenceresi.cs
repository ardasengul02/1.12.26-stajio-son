using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace stajio.Views
{
    internal static class FrmDetayPenceresi
    {
        public static void ShowListing(IWin32Window owner, DataGridViewRow row)
        {
            string Get(string name) => Convert.ToString(row.Cells[name].Value) ?? "Belirtilmedi";
            string requirements = Get("Requirements");
            if (string.IsNullOrWhiteSpace(requirements)) requirements = "İşletme özel bir koşul belirtmemiş.";

            using var dialog = new DetailDialog(
                Get("Title"), Get("CompanyName") + " · " + Get("Department") + " · " + Get("City"),
                new DetailSection("İlan bilgileri",
                    ("İşletme", Get("CompanyName")),
                    ("Bölüm / alan", Get("Department")),
                    ("Şehir", Get("City")),
                    ("Kontenjan", Get("Quota") + " öğrenci"),
                    ("Son başvuru tarihi", Get("ApplicationDeadline"))),
                new DetailSection("Görev tanımı", ("İşin kapsamı", Get("Description"))),
                new DetailSection("Aranan özellikler ve bilgiler", ("İşletmenin beklentileri", requirements)));
            dialog.ShowDialog(owner);
        }

        public static void ShowApplication(IWin32Window owner, DataGridViewRow row)
        {
            string Get(string name) => Convert.ToString(row.Cells[name].Value) ?? "Belirtilmedi";
            using var dialog = new DetailDialog(
                Get("StudentName"), Get("ListingTitle") + " ilanına başvuru",
                new DetailSection("Başvuru durumu", ("Durum", Get("StatusText")), ("Başvuru tarihi", Get("CreatedAt"))),
                new DetailSection("Öğrenci bilgileri",
                    ("E-posta", Get("StudentEmail")),
                    ("Telefon", Get("PhoneNumber")),
                    ("Okul", Get("School")),
                    ("Bölüm", Get("Department")),
                    ("Sınıf", Get("ClassLevel"))),
                new DetailSection("Öğrencinin başvuru notu", ("Kendini ve başvuru amacını anlattığı not", Get("CoverNote"))));
            dialog.ShowDialog(owner);
        }

        private sealed record DetailSection(string Title, params (string Label, string Value)[] Fields);

        private sealed class DetailDialog : Form
        {
            public DetailDialog(string title, string subtitle, params DetailSection[] sections)
            {
                Text = "Stajio · Detay";
                StartPosition = FormStartPosition.CenterParent;
                ClientSize = new Size(900, 720);
                MinimumSize = new Size(760, 600);
                BackColor = Color.FromArgb(246, 244, 249);
                Font = new Font("Segoe UI", 10F);

                var header = new Panel { Dock = DockStyle.Top, Height = 112, Padding = new Padding(28, 18, 28, 12), BackColor = Color.FromArgb(246, 244, 249) };
                header.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 48, Font = new Font("Segoe UI", 21F, FontStyle.Bold), ForeColor = Color.Indigo, AutoEllipsis = true });
                header.Controls.Add(new Label { Text = subtitle, Dock = DockStyle.Top, Height = 30, Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(112, 106, 120), AutoEllipsis = true });

                var scroll = new Panel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    BackColor = Color.FromArgb(246, 244, 249),
                    Padding = new Padding(24, 8, 24, 24)
                };
                int top = 8;
                int cardWidth = 810;
                foreach (var section in sections)
                {
                    var card = CreateSectionCard(section, cardWidth);
                    card.Location = new Point(24, top);
                    scroll.Controls.Add(card);
                    top += card.Height + 16;
                }

                var close = new Button
                {
                    Text = "Kapat", Dock = DockStyle.Bottom, Height = 46,
                    BackColor = Color.Indigo, ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    UseVisualStyleBackColor = false
                };
                close.FlatAppearance.BorderSize = 0;
                close.Click += (sender, args) => Close();
                Controls.Add(scroll);
                Controls.Add(close);
                Controls.Add(header);
            }

            private static Panel CreateSectionCard(DetailSection section, int width)
            {
                var card = new Panel
                {
                    BackColor = Color.White,
                    Width = width,
                    Padding = new Padding(18)
                };
                int currentTop = 16;
                card.Controls.Add(new Label
                {
                    Text = section.Title,
                    Location = new Point(18, currentTop),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = Color.Indigo
                });
                currentTop += 42;
                foreach (var field in section.Fields)
                {
                    string value = string.IsNullOrWhiteSpace(field.Value) ? "Belirtilmedi" : field.Value;
                    card.Controls.Add(new Label
                    {
                        Text = field.Label,
                        Location = new Point(18, currentTop),
                        AutoSize = true,
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                        ForeColor = Color.FromArgb(112, 106, 120)
                    });
                    currentTop += 22;
                    int valueWidth = width - 56;
                    var valueFont = new Font("Segoe UI", 10.5F);
                    int valueHeight = Math.Max(28, TextRenderer.MeasureText(value, valueFont,
                        new Size(valueWidth, int.MaxValue), TextFormatFlags.WordBreak).Height + 6);
                    card.Controls.Add(new Label
                    {
                        Text = value,
                        Location = new Point(18, currentTop),
                        Size = new Size(valueWidth, valueHeight),
                        AutoEllipsis = false,
                        Font = valueFont,
                        ForeColor = Color.FromArgb(47, 43, 54)
                    });
                    currentTop += valueHeight + 14;
                }
                card.Height = currentTop + 12;
                return card;
            }
        }
    }
}
