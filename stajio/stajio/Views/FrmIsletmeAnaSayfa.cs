using System;
using System.Drawing;
using System.Windows.Forms;
using stajio.Controllers;

namespace stajio.Views
{
    public partial class FrmIsletmeAnaSayfa : Form
    {
        private readonly InternshipRepository repository = new();
        private readonly int companyUserId;
        private readonly string companyName;
        private Button? selectedButton;
        private string currentPage = "İlanlarım";

        public FrmIsletmeAnaSayfa() : this(0, string.Empty) { }

        public FrmIsletmeAnaSayfa(int userId, string username)
        {
            InitializeComponent();
            companyUserId = userId;
            companyName = username;
            if (!string.IsNullOrWhiteSpace(username)) lblFooter.Text = username;

            BindMenu(btnIlanlarim, "İlanlarım", "Yayınladığın ilanları buradan yönet.");
            BindMenu(btnGelenKutusu, "Gelen Kutusu", "İlanlarına yapılan öğrenci başvuruları burada görünür.");
            btnAddListing.Click += btnAddListing_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnAccept.Click += (sender, args) => DecideSelectedApplication(true);
            btnReject.Click += (sender, args) => DecideSelectedApplication(false);
            btnApplicationDetails.Click += (sender, args) => ShowSelectedApplicationDetails();
            resultsGrid.SelectionChanged += (sender, args) => UpdateDecisionButtons();
            resultsGrid.CellDoubleClick += (sender, args) =>
            {
                if (currentPage == "Gelen Kutusu" && args.RowIndex >= 0)
                    FrmDetayPenceresi.ShowApplication(this, resultsGrid.Rows[args.RowIndex]);
            };
            ShowPage("İlanlarım", "Yayınladığın ilanları buradan yönet.", btnIlanlarim);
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
            button.BackColor = Color.FromArgb(241, 237, 247);
            button.ForeColor = Color.Indigo;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            currentPage = title;
            lblPageTitle.Text = title;
            lblPageDescription.Text = description;
            lblEmptyHeading.Text = title;
            emptyStatePanel.Dock = DockStyle.Fill;

            bool isListingsPage = title == "İlanlarım";
            bool isInboxPage = title == "Gelen Kutusu";
            bool hasGridPage = isListingsPage || isInboxPage;
            resultsGrid.Visible = hasGridPage;
            actionPanel.Visible = hasGridPage;
            emptyStatePanel.Visible = !hasGridPage;
            btnAddListing.Visible = isListingsPage;
            btnRefresh.Visible = hasGridPage;
            btnAccept.Visible = isInboxPage;
            btnReject.Visible = isInboxPage;
            btnApplicationDetails.Visible = isInboxPage;
            if (!isInboxPage)
            {
                btnAccept.Enabled = false;
                btnReject.Enabled = false;
            }

            if (isListingsPage && companyUserId > 0) LoadCompanyListings();
            else if (isInboxPage && companyUserId > 0) LoadCompanyApplications();
            else if (!hasGridPage) lblEmptyDescription.Text = "Bu bölüm için içerikler hazırlanıyor.";
        }

        private void LoadCompanyListings()
        {
            try
            {
                resultsGrid.DataSource = repository.GetCompanyListings(companyUserId);
                resultsGrid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
                resultsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                SetColumn("ListingID", "İlanID", false);
                SetColumn("Title", "İlan");
                SetColumn("Department", "Bölüm");
                SetColumn("City", "Şehir");
                SetColumn("Quota", "Kontenjan");
                SetColumn("ApplicationDeadline", "Son başvuru");
                SetColumn("ApplicantCount", "Başvuru sayısı");
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlanların yüklenirken hata oluştu.\n" + ex.Message,
                    "İlanlarım", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCompanyApplications()
        {
            try
            {
                var applications = repository.GetCompanyApplications(companyUserId);
                if (applications.Rows.Count == 0)
                {
                    resultsGrid.DataSource = null;
                    resultsGrid.Visible = false;
                    actionPanel.Visible = false;
                    emptyStatePanel.Dock = DockStyle.Fill;
                    emptyStatePanel.Visible = true;
                    lblEmptyHeading.Text = "Henüz başvuru yok";
                    lblEmptyDescription.Text = "İlanlarına yapılan öğrenci başvuruları burada görünecek.";
                    return;
                }

                resultsGrid.DataSource = applications;
                resultsGrid.Visible = true;
                actionPanel.Visible = true;
                emptyStatePanel.Visible = false;
                resultsGrid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                resultsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                SetColumn("ApplicationID", "BaşvuruID", false);
                SetColumn("RawStatus", "Status", false);
                SetColumn("ListingTitle", "İlan");
                SetColumn("StudentName", "Öğrenci");
                SetColumn("StudentEmail", "E-posta");
                SetColumn("PhoneNumber", "Telefon", false);
                SetColumn("School", "Okul", false);
                SetColumn("Department", "Bölüm", false);
                SetColumn("ClassLevel", "Sınıf", false);
                SetColumn("CoverNote", "Başvuru notu", false);
                SetColumn("StatusText", "Durum");
                SetColumn("CreatedAt", "Başvuru tarihi");
                UpdateDecisionButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Başvurular gelen kutusuna yüklenirken hata oluştu.\n" + ex.Message,
                    "Gelen Kutusu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetColumn(string name, string header, bool visible = true)
        {
            if (!resultsGrid.Columns.Contains(name)) return;
            var column = resultsGrid.Columns[name];
            if (column == null) return;
            column.HeaderText = header;
            column.Visible = visible;
        }

        private void UpdateDecisionButtons()
        {
            bool hasSelectedApplication = resultsGrid.CurrentRow != null
                && resultsGrid.Columns.Contains("ApplicationID");
            btnApplicationDetails.Enabled = currentPage == "Gelen Kutusu" && hasSelectedApplication;
            bool canDecide = resultsGrid.CurrentRow != null
                && resultsGrid.Columns.Contains("RawStatus")
                && resultsGrid.CurrentRow.Cells["RawStatus"].Value is not null
                && (Convert.ToString(resultsGrid.CurrentRow.Cells["RawStatus"].Value) == "Pending"
                    || Convert.ToString(resultsGrid.CurrentRow.Cells["RawStatus"].Value) == "Reviewed");
            btnAccept.Enabled = canDecide;
            btnReject.Enabled = canDecide;
        }

        private void ShowSelectedApplicationDetails()
        {
            if (resultsGrid.CurrentRow == null || !resultsGrid.Columns.Contains("ApplicationID")) return;
            FrmDetayPenceresi.ShowApplication(this, resultsGrid.CurrentRow);
        }

        private void DecideSelectedApplication(bool accept)
        {
            if (resultsGrid.CurrentRow == null || !resultsGrid.Columns.Contains("ApplicationID")) return;
            if (!btnAccept.Enabled || !btnReject.Enabled)
            {
                MessageBox.Show("Bu başvuru daha önce sonuçlandırılmış.", "Başvuru durumu",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string decision = accept ? "kabul" : "red";
            var confirmation = MessageBox.Show($"Seçili başvuruya {decision} vermek istiyor musun?",
                "Başvuru kararı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmation != DialogResult.Yes) return;

            try
            {
                int applicationId = Convert.ToInt32(resultsGrid.CurrentRow.Cells["ApplicationID"].Value);
                if (!repository.DecideApplication(applicationId, companyUserId, accept))
                {
                    MessageBox.Show("Başvuru güncellenemedi. Sayfayı yenileyip tekrar dene.");
                    LoadCompanyApplications();
                    return;
                }
                MessageBox.Show($"Başvuru {decision} edildi. Öğrenciye bildirim gönderildi.",
                    "İşlem tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCompanyApplications();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Başvuru kararı kaydedilemedi.\n" + ex.Message,
                    "Başvuru hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddListing_Click(object? sender, EventArgs e)
        {
            if (companyUserId <= 0)
            {
                MessageBox.Show("İlan eklemek için işletme hesabınla giriş yapmalısın.");
                return;
            }
            using var form = new FrmIlanEkle(companyUserId, companyName);
            if (form.ShowDialog(this) == DialogResult.OK) LoadCompanyListings();
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            if (currentPage == "İlanlarım") LoadCompanyListings();
            else if (currentPage == "Gelen Kutusu") LoadCompanyApplications();
        }

        private void btnGelenKutusu_Click(object sender, EventArgs e)
        {

        }
    }
}
