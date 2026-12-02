using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using stajio.Controllers;

namespace stajio.Views
{
    public partial class FrmOgrenciAnaSayfa : Form
    {
        private readonly InternshipRepository repository = new();
        private readonly int studentUserId;
        private readonly string studentName;
        private Button? selectedButton;
        private string currentPage = "İlanları Keşfet";

        public FrmOgrenciAnaSayfa() : this(0, string.Empty) { }

        public FrmOgrenciAnaSayfa(int userId, string username)
        {
            InitializeComponent();
            studentUserId = userId;
            studentName = username;
            if (!string.IsNullOrWhiteSpace(username)) lblFooter.Text = username;

            BindMenu(btnBasvurularim, "Başvurularım", "Gönderdiğin staj başvurularını buradan takip et.");
            BindMenu(btnGelenKutusu, "Gelen Kutusu", "Başvuru sonuçları ve bildirimlerin burada görünür.");
            BindMenu(btnIlanlariKesfet, "İlanları Keşfet", "Sana uygun staj fırsatlarına göz at.");
            BindMenu(btnAyarlar, "Ayarlar", "Hesap tercihlerini düzenle.");
            btnApply.Click += btnApply_Click;
            btnListingDetails.Click += (sender, args) => ShowSelectedListingDetails();
            btnRefresh.Click += btnRefresh_Click;
            resultsGrid.SelectionChanged += (sender, args) => UpdateListingDetailsButton();
            resultsGrid.CellDoubleClick += (sender, args) =>
            {
                if (currentPage == "İlanları Keşfet" && args.RowIndex >= 0)
                    FrmDetayPenceresi.ShowListing(this, resultsGrid.Rows[args.RowIndex]);
            };
            ShowPage("İlanları Keşfet", "Sana uygun staj fırsatlarına göz at.", btnIlanlariKesfet);
        }

        private void BindMenu(Button button, string title, string description)
        {
            button.Click += (sender, args) => ShowPage(title, description, button);
        }

        private void ShowPage(string title, string description, Button button)
        {
            if (selectedButton != null)
            {
                selectedButton.BackColor = Color.White;
                selectedButton.ForeColor = Color.FromArgb(47, 43, 54);
                selectedButton.Font = new Font("Segoe UI", 10F);
            }
            selectedButton = button;
            selectedButton.BackColor = Color.FromArgb(241, 237, 247);
            selectedButton.ForeColor = Color.Indigo;
            selectedButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            currentPage = title;
            lblPageTitle.Text = title;
            lblPageDescription.Text = description;
            lblEmptyHeading.Text = title;
            bool hasDataPage = title == "İlanları Keşfet" || title == "Başvurularım" || title == "Gelen Kutusu";
            emptyStatePanel.Visible = !hasDataPage;
            resultsGrid.Visible = hasDataPage;
            actionPanel.Visible = hasDataPage;
            btnApply.Visible = title == "İlanları Keşfet";
            btnListingDetails.Visible = title == "İlanları Keşfet";
            btnListingDetails.Enabled = false;
            btnRefresh.Visible = hasDataPage;

            if (title == "İlanları Keşfet" && studentUserId > 0) LoadOpenListings();
            else if (title == "Başvurularım" && studentUserId > 0) LoadApplications();
            else if (title == "Gelen Kutusu" && studentUserId > 0) LoadNotifications();
            else if (!hasDataPage) lblEmptyDescription.Text = "Bu bölüm için içerikler hazırlanıyor.";
        }

        private void LoadOpenListings()
        {
            try
            {
                resultsGrid.DataSource = repository.GetOpenListings(studentUserId);
                SetColumn("ListingID", "İlanID", false);
                SetColumn("CompanyName", "İşletme");
                SetColumn("Title", "İlan");
                SetColumn("Department", "Bölüm");
                SetColumn("City", "Şehir");
                SetColumn("Quota", "Kontenjan");
                SetColumn("ApplicationDeadline", "Son başvuru");
                SetColumn("Description", "Açıklama", false);
                SetColumn("Requirements", "Aranan özellikler", false);
                SetColumn("HasApplied", "Başvuruldu", false);
                UpdateListingDetailsButton();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlanlar yüklenirken hata oluştu.\n" + ex.Message,
                    "İlanlar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadApplications()
        {
            try
            {
                resultsGrid.DataSource = repository.GetStudentApplications(studentUserId);
                SetColumn("ApplicationID", "BaşvuruID", false);
                SetColumn("Title", "İlan");
                SetColumn("CompanyName", "İşletme");
                SetColumn("Department", "Bölüm");
                SetColumn("StatusText", "Durum");
                SetColumn("CreatedAt", "Başvuru tarihi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Başvurular yüklenirken hata oluştu.\n" + ex.Message,
                    "Başvurularım", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNotifications()
        {
            try
            {
                resultsGrid.DataSource = repository.GetStudentNotifications(studentUserId);
                SetColumn("NotificationID", "BildirimID", false);
                SetColumn("Message", "Bildirim");
                SetColumn("CreatedAt", "Tarih");
                SetColumn("IsRead", "Okundu", false);
                resultsGrid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                resultsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                if (resultsGrid.Rows.Count == 0)
                {
                    lblEmptyHeading.Text = "Henüz bildirim yok";
                    lblEmptyDescription.Text = "Başvuru sonuçlandığında işletmenin kararı burada görünecek.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bildirimler yüklenirken hata oluştu.\n" + ex.Message,
                    "Gelen Kutusu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetColumn(string name, string header, bool visible = true)
        {
            if (!resultsGrid.Columns.Contains(name)) return;
            resultsGrid.Columns[name].HeaderText = header;
            resultsGrid.Columns[name].Visible = visible;
        }

        private void UpdateListingDetailsButton()
        {
            btnListingDetails.Enabled = currentPage == "İlanları Keşfet"
                && resultsGrid.CurrentRow != null
                && resultsGrid.Columns.Contains("ListingID");
        }

        private void ShowSelectedListingDetails()
        {
            if (resultsGrid.CurrentRow == null || !resultsGrid.Columns.Contains("ListingID")) return;
            FrmDetayPenceresi.ShowListing(this, resultsGrid.CurrentRow);
        }

        private void btnApply_Click(object? sender, EventArgs e)
        {
            if (resultsGrid.CurrentRow == null || studentUserId <= 0)
            {
                MessageBox.Show("Başvurmak için listeden bir ilan seç.");
                return;
            }

            var row = resultsGrid.CurrentRow;
            if (Convert.ToBoolean(row.Cells["HasApplied"].Value))
            {
                MessageBox.Show("Bu ilana zaten başvurdun.");
                return;
            }

            int listingId = Convert.ToInt32(row.Cells["ListingID"].Value);
            string title = Convert.ToString(row.Cells["Title"].Value) ?? string.Empty;
            string company = Convert.ToString(row.Cells["CompanyName"].Value) ?? string.Empty;
            string description = Convert.ToString(row.Cells["Description"].Value) ?? string.Empty;
            string requirements = Convert.ToString(row.Cells["Requirements"].Value) ?? string.Empty;
            using var form = new FrmBasvuru(listingId, studentUserId, studentName, title, company, description, requirements);
            if (form.ShowDialog(this) == DialogResult.OK) LoadOpenListings();
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            if (currentPage == "İlanları Keşfet") LoadOpenListings();
            else if (currentPage == "Başvurularım") LoadApplications();
            else if (currentPage == "Gelen Kutusu") LoadNotifications();
        }

        private void btnBasvurularim_Click(object sender, EventArgs e)
        {

        }
    }
}


