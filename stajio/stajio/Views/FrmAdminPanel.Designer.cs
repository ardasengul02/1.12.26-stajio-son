namespace stajio.Views
{
    partial class FrmAdminPanel
    {
        private System.ComponentModel.IContainer components = null;
        private Panel headerPanel;
        private Label lblTitle;
        private Label lblDescription;
        private Panel actionPanel;
        private DataGridView listingsGrid;
        private Button btnRefresh;
        private Button btnRemoveSelected;
        private Button btnRemoveAll;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            headerPanel = new Panel();
            lblTitle = new Label();
            lblDescription = new Label();
            actionPanel = new Panel();
            listingsGrid = new DataGridView();
            btnRefresh = new Button();
            btnRemoveSelected = new Button();
            btnRemoveAll = new Button();
            headerPanel.SuspendLayout();
            actionPanel.SuspendLayout();
            SuspendLayout();
            // headerPanel
            headerPanel.BackColor = Color.FromArgb(246, 244, 249);
            headerPanel.Controls.Add(lblDescription);
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(28, 20, 28, 8);
            headerPanel.Size = new Size(1120, 106);
            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Indigo;
            lblTitle.Location = new Point(24, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Stajio · Yönetici Paneli";
            // lblDescription
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.ForeColor = Color.FromArgb(112, 106, 120);
            lblDescription.Location = new Point(28, 63);
            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Yayınlanan ilanları görüntüle ve gerektiğinde yayından kaldır.";
            // actionPanel
            actionPanel.BackColor = Color.FromArgb(246, 244, 249);
            actionPanel.Controls.Add(btnRefresh);
            actionPanel.Controls.Add(btnRemoveSelected);
            actionPanel.Controls.Add(btnRemoveAll);
            actionPanel.Dock = DockStyle.Top;
            actionPanel.Location = new Point(0, 106);
            actionPanel.Name = "actionPanel";
            actionPanel.Padding = new Padding(24, 8, 24, 8);
            actionPanel.Size = new Size(1120, 58);
            // btnRefresh
            btnRefresh.BackColor = Color.White;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(220, 215, 228);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9.5F);
            btnRefresh.ForeColor = Color.Indigo;
            btnRefresh.Location = new Point(24, 8);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 38);
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = false;
            // btnRemoveSelected
            btnRemoveSelected.BackColor = Color.Indigo;
            btnRemoveSelected.Enabled = false;
            btnRemoveSelected.FlatAppearance.BorderSize = 0;
            btnRemoveSelected.FlatStyle = FlatStyle.Flat;
            btnRemoveSelected.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRemoveSelected.ForeColor = Color.White;
            btnRemoveSelected.Location = new Point(136, 8);
            btnRemoveSelected.Name = "btnRemoveSelected";
            btnRemoveSelected.Size = new Size(190, 38);
            btnRemoveSelected.Text = "Seçili ilanı kaldır";
            btnRemoveSelected.UseVisualStyleBackColor = false;
            // btnRemoveAll
            btnRemoveAll.BackColor = Color.White;
            btnRemoveAll.Enabled = false;
            btnRemoveAll.FlatAppearance.BorderColor = Color.Indigo;
            btnRemoveAll.FlatStyle = FlatStyle.Flat;
            btnRemoveAll.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRemoveAll.ForeColor = Color.Indigo;
            btnRemoveAll.Location = new Point(338, 8);
            btnRemoveAll.Name = "btnRemoveAll";
            btnRemoveAll.Size = new Size(190, 38);
            btnRemoveAll.Text = "Tüm ilanları kaldır";
            btnRemoveAll.UseVisualStyleBackColor = false;
            // listingsGrid
            listingsGrid.AllowUserToAddRows = false;
            listingsGrid.AllowUserToDeleteRows = false;
            listingsGrid.AllowUserToResizeRows = false;
            listingsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            listingsGrid.BackgroundColor = Color.White;
            listingsGrid.BorderStyle = BorderStyle.None;
            listingsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 237, 247);
            listingsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Indigo;
            listingsGrid.EnableHeadersVisualStyles = false;
            listingsGrid.Dock = DockStyle.Fill;
            listingsGrid.MultiSelect = false;
            listingsGrid.Name = "listingsGrid";
            listingsGrid.ReadOnly = true;
            listingsGrid.RowHeadersVisible = false;
            listingsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // FrmAdminPanel
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1120, 700);
            Controls.Add(listingsGrid);
            Controls.Add(actionPanel);
            Controls.Add(headerPanel);
            MinimumSize = new Size(940, 600);
            Name = "FrmAdminPanel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stajio | Yönetici Paneli";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            actionPanel.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
