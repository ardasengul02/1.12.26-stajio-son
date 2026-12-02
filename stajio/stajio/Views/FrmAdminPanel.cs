using System;
using System.Drawing;
using System.Windows.Forms;
using stajio.Controllers;

namespace stajio.Views
{
    public partial class FrmAdminPanel : Form
    {
        private readonly InternshipRepository repository = new();

        public FrmAdminPanel()
        {
            InitializeComponent();
            btnRefresh.Click += (sender, args) => LoadListings();
            btnRemoveSelected.Click += (sender, args) => RemoveSelectedListing();
            btnRemoveAll.Click += (sender, args) => RemoveAllListings();
            listingsGrid.SelectionChanged += (sender, args) => UpdateActions();
            LoadListings();
        }

        private void LoadListings()
        {
            try
            {
                listingsGrid.DataSource = repository.GetAllListingsForAdmin();
                SetColumn("ListingID", "İlan No", false);
                SetColumn("Title", "İlan başlığı");
                SetColumn("CompanyName", "İşletme");
                SetColumn("Department", "Bölüm");
                SetColumn("City", "Şehir");
                SetColumn("Quota", "Kontenjan");
                SetColumn("ApplicationDeadline", "Son başvuru");
                SetColumn("CreatedAt", "Yayın tarihi");
                SetColumn("ListingStatus", "Durum");
                SetColumn("ApplicantCount", "Başvuru");
                UpdateActions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlanlar yüklenemedi. Veritabanı bağlantısını kontrol et.\n" + ex.Message,
                    "Admin paneli", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetColumn(string name, string header, bool visible = true)
        {
            if (!listingsGrid.Columns.Contains(name)) return;
            var column = listingsGrid.Columns[name];
            if (column == null) return;
            column.HeaderText = header;
            column.Visible = visible;
        }

        private void UpdateActions()
        {
            bool activeSelected = listingsGrid.CurrentRow != null
                && listingsGrid.Columns.Contains("ListingStatus")
                && Convert.ToString(listingsGrid.CurrentRow.Cells["ListingStatus"].Value) == "Yayında";
            btnRemoveSelected.Enabled = activeSelected;
            btnRemoveAll.Enabled = listingsGrid.Rows.Count > 0 && CountActiveRows() > 0;
        }

        private int CountActiveRows()
        {
            if (!listingsGrid.Columns.Contains("ListingStatus")) return 0;
            int count = 0;
            foreach (DataGridViewRow row in listingsGrid.Rows)
                if (Convert.ToString(row.Cells["ListingStatus"].Value) == "Yayında") count++;
            return count;
        }

        private void RemoveSelectedListing()
        {
            if (listingsGrid.CurrentRow == null || !btnRemoveSelected.Enabled) return;
            string title = Convert.ToString(listingsGrid.CurrentRow.Cells["Title"].Value) ?? "Seçili ilan";
            var answer = MessageBox.Show(
                $"‘{title}’ ilanı öğrencilerin keşfet ekranından kaldırılsın mı? Başvuru kayıtları korunur.",
                "İlanı yayından kaldır", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            try
            {
                int listingId = Convert.ToInt32(listingsGrid.CurrentRow.Cells["ListingID"].Value);
                repository.DeactivateListing(listingId);
                LoadListings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlan kaldırılamadı.\n" + ex.Message, "Admin paneli",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RemoveAllListings()
        {
            int activeCount = CountActiveRows();
            if (activeCount == 0) return;
            var answer = MessageBox.Show(
                $"Yayındaki {activeCount} ilanın tamamı öğrencilerin keşfet ekranından kaldırılsın mı? Başvuru kayıtları korunur.",
                "Tüm ilanları yayından kaldır", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            try
            {
                repository.DeactivateAllActiveListings();
                LoadListings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlanlar kaldırılamadı.\n" + ex.Message, "Admin paneli",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
