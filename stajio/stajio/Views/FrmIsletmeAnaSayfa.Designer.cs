namespace stajio.Views
{
    partial class FrmIsletmeAnaSayfa
    {
        private System.ComponentModel.IContainer components = null;
        private Panel sidebarPanel;
        private Panel mainPanel;
        private Panel headerPanel;
        private Panel pageBody;
        private Panel emptyStatePanel;
        private Panel actionPanel;
        private DataGridView resultsGrid;
        private Button btnAddListing;
        private Button btnRefresh;
        private Button btnAccept;
        private Button btnReject;
        private Button btnApplicationDetails;
        private Label lblLogo;
        private Label lblPageTitle;
        private Label lblPageDescription;
        private Label lblEmptyHeading;
        private Label lblEmptyDescription;
        private Label lblFooter;
        private Button btnIlanlarim;
        private Button btnGelenKutusu;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            sidebarPanel = new Panel();
            lblLogo = new Label();
            btnIlanlarim = new Button();
            btnGelenKutusu = new Button();
            lblFooter = new Label();
            mainPanel = new Panel();
            pageBody = new Panel();
            emptyStatePanel = new Panel();
            lblEmptyHeading = new Label();
            lblEmptyDescription = new Label();
            resultsGrid = new DataGridView();
            actionPanel = new Panel();
            btnAddListing = new Button();
            btnRefresh = new Button();
            btnAccept = new Button();
            btnReject = new Button();
            btnApplicationDetails = new Button();
            headerPanel = new Panel();
            lblPageTitle = new Label();
            lblPageDescription = new Label();
            sidebarPanel.SuspendLayout();
            mainPanel.SuspendLayout();
            pageBody.SuspendLayout();
            emptyStatePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)resultsGrid).BeginInit();
            actionPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // sidebarPanel
            // 
            sidebarPanel.BackColor = Color.White;
            sidebarPanel.Controls.Add(lblLogo);
            sidebarPanel.Controls.Add(btnIlanlarim);
            sidebarPanel.Controls.Add(btnGelenKutusu);
            sidebarPanel.Controls.Add(lblFooter);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.Margin = new Padding(3, 2, 3, 2);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(196, 525);
            sidebarPanel.TabIndex = 1;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblLogo.ForeColor = Color.Indigo;
            lblLogo.Location = new Point(19, 17);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(98, 42);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "stajio";
            // 
            // btnIlanlarim
            // 
            btnIlanlarim.BackColor = Color.White;
            btnIlanlarim.Cursor = Cursors.Hand;
            btnIlanlarim.FlatAppearance.BorderSize = 0;
            btnIlanlarim.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 237, 247);
            btnIlanlarim.FlatStyle = FlatStyle.Flat;
            btnIlanlarim.Font = new Font("Segoe UI", 10F);
            btnIlanlarim.ForeColor = Color.FromArgb(47, 43, 54);
            btnIlanlarim.Location = new Point(10, 87);
            btnIlanlarim.Margin = new Padding(3, 2, 3, 2);
            btnIlanlarim.Name = "btnIlanlarim";
            btnIlanlarim.Padding = new Padding(12, 0, 7, 0);
            btnIlanlarim.Size = new Size(175, 32);
            btnIlanlarim.TabIndex = 2;
            btnIlanlarim.Text = "İlanlarım";
            btnIlanlarim.TextAlign = ContentAlignment.MiddleLeft;
            btnIlanlarim.UseVisualStyleBackColor = false;
            // 
            // btnGelenKutusu
            // 
            btnGelenKutusu.BackColor = Color.White;
            btnGelenKutusu.Cursor = Cursors.Hand;
            btnGelenKutusu.FlatAppearance.BorderSize = 0;
            btnGelenKutusu.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 237, 247);
            btnGelenKutusu.FlatStyle = FlatStyle.Flat;
            btnGelenKutusu.Font = new Font("Segoe UI", 10F);
            btnGelenKutusu.ForeColor = Color.FromArgb(47, 43, 54);
            btnGelenKutusu.Location = new Point(10, 124);
            btnGelenKutusu.Margin = new Padding(3, 2, 3, 2);
            btnGelenKutusu.Name = "btnGelenKutusu";
            btnGelenKutusu.Padding = new Padding(12, 0, 7, 0);
            btnGelenKutusu.Size = new Size(175, 32);
            btnGelenKutusu.TabIndex = 3;
            btnGelenKutusu.Text = "Gelen Kutusu";
            btnGelenKutusu.TextAlign = ContentAlignment.MiddleLeft;
            btnGelenKutusu.UseVisualStyleBackColor = false;
            btnGelenKutusu.Click += btnGelenKutusu_Click;
            // 
            // lblFooter
            // 
            lblFooter.Dock = DockStyle.Bottom;
            lblFooter.Font = new Font("Segoe UI", 9F);
            lblFooter.ForeColor = Color.FromArgb(112, 106, 120);
            lblFooter.Location = new Point(0, 497);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(196, 28);
            lblFooter.TabIndex = 5;
            lblFooter.Text = "İşletme hesabı";
            lblFooter.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.FromArgb(246, 244, 249);
            mainPanel.Controls.Add(pageBody);
            mainPanel.Controls.Add(headerPanel);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(196, 0);
            mainPanel.Margin = new Padding(3, 2, 3, 2);
            mainPanel.Name = "mainPanel";
            mainPanel.Padding = new Padding(28, 20, 28, 20);
            mainPanel.Size = new Size(784, 525);
            mainPanel.TabIndex = 0;
            // 
            // pageBody
            // 
            pageBody.BackColor = Color.Transparent;
            pageBody.Controls.Add(emptyStatePanel);
            pageBody.Controls.Add(resultsGrid);
            pageBody.Controls.Add(actionPanel);
            pageBody.Dock = DockStyle.Fill;
            pageBody.Location = new Point(28, 90);
            pageBody.Margin = new Padding(3, 2, 3, 2);
            pageBody.Name = "pageBody";
            pageBody.Padding = new Padding(0, 6, 0, 0);
            pageBody.Size = new Size(728, 415);
            pageBody.TabIndex = 0;
            // 
            // emptyStatePanel
            // 
            emptyStatePanel.BackColor = Color.White;
            emptyStatePanel.Controls.Add(lblEmptyHeading);
            emptyStatePanel.Controls.Add(lblEmptyDescription);
            emptyStatePanel.Dock = DockStyle.Top;
            emptyStatePanel.Location = new Point(0, 46);
            emptyStatePanel.Margin = new Padding(3, 2, 3, 2);
            emptyStatePanel.Name = "emptyStatePanel";
            emptyStatePanel.Size = new Size(728, 123);
            emptyStatePanel.TabIndex = 0;
            emptyStatePanel.Visible = false;
            // 
            // lblEmptyHeading
            // 
            lblEmptyHeading.AutoSize = true;
            lblEmptyHeading.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEmptyHeading.ForeColor = Color.FromArgb(47, 43, 54);
            lblEmptyHeading.Location = new Point(19, 18);
            lblEmptyHeading.Name = "lblEmptyHeading";
            lblEmptyHeading.Size = new Size(79, 21);
            lblEmptyHeading.TabIndex = 0;
            lblEmptyHeading.Text = "İlanlarım";
            // 
            // lblEmptyDescription
            // 
            lblEmptyDescription.AutoSize = true;
            lblEmptyDescription.Font = new Font("Segoe UI", 10F);
            lblEmptyDescription.ForeColor = Color.FromArgb(112, 106, 120);
            lblEmptyDescription.Location = new Point(21, 45);
            lblEmptyDescription.Name = "lblEmptyDescription";
            lblEmptyDescription.Size = new Size(286, 19);
            lblEmptyDescription.TabIndex = 1;
            lblEmptyDescription.Text = "Bu bölümün içerikleri burada görüntülenecek.";
            // 
            // resultsGrid
            // 
            resultsGrid.AllowUserToAddRows = false;
            resultsGrid.AllowUserToDeleteRows = false;
            resultsGrid.AllowUserToResizeRows = false;
            resultsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            resultsGrid.BackgroundColor = Color.White;
            resultsGrid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 237, 247);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.Indigo;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            resultsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            resultsGrid.Dock = DockStyle.Fill;
            resultsGrid.EnableHeadersVisualStyles = false;
            resultsGrid.Location = new Point(0, 46);
            resultsGrid.Margin = new Padding(3, 2, 3, 2);
            resultsGrid.MultiSelect = false;
            resultsGrid.Name = "resultsGrid";
            resultsGrid.ReadOnly = true;
            resultsGrid.RowHeadersVisible = false;
            resultsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            resultsGrid.Size = new Size(728, 369);
            resultsGrid.TabIndex = 1;
            // 
            // actionPanel
            // 
            actionPanel.BackColor = Color.Transparent;
            actionPanel.Controls.Add(btnAddListing);
            actionPanel.Controls.Add(btnRefresh);
            actionPanel.Controls.Add(btnAccept);
            actionPanel.Controls.Add(btnReject);
            actionPanel.Controls.Add(btnApplicationDetails);
            actionPanel.Dock = DockStyle.Top;
            actionPanel.Location = new Point(0, 6);
            actionPanel.Margin = new Padding(3, 2, 3, 2);
            actionPanel.Name = "actionPanel";
            actionPanel.Size = new Size(728, 40);
            actionPanel.TabIndex = 2;
            // 
            // btnAddListing
            // 
            btnAddListing.BackColor = Color.Indigo;
            btnAddListing.FlatAppearance.BorderSize = 0;
            btnAddListing.FlatStyle = FlatStyle.Flat;
            btnAddListing.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddListing.ForeColor = Color.White;
            btnAddListing.Location = new Point(10, 6);
            btnAddListing.Margin = new Padding(3, 2, 3, 2);
            btnAddListing.Name = "btnAddListing";
            btnAddListing.Size = new Size(127, 28);
            btnAddListing.TabIndex = 0;
            btnAddListing.Text = "Yeni ilan ekle";
            btnAddListing.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(220, 215, 228);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9.5F);
            btnRefresh.ForeColor = Color.Indigo;
            btnRefresh.Location = new Point(144, 6);
            btnRefresh.Margin = new Padding(3, 2, 3, 2);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(88, 28);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnAccept
            // 
            btnAccept.BackColor = Color.Indigo;
            btnAccept.FlatAppearance.BorderSize = 0;
            btnAccept.FlatStyle = FlatStyle.Flat;
            btnAccept.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAccept.ForeColor = Color.White;
            btnAccept.Location = new Point(245, 6);
            btnAccept.Margin = new Padding(3, 2, 3, 2);
            btnAccept.Name = "btnAccept";
            btnAccept.Size = new Size(101, 28);
            btnAccept.TabIndex = 2;
            btnAccept.Text = "Kabul et";
            btnAccept.UseVisualStyleBackColor = false;
            btnAccept.Visible = false;
            // 
            // btnReject
            // 
            btnReject.BackColor = Color.White;
            btnReject.FlatAppearance.BorderColor = Color.FromArgb(220, 215, 228);
            btnReject.FlatStyle = FlatStyle.Flat;
            btnReject.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnReject.ForeColor = Color.Indigo;
            btnReject.Location = new Point(354, 6);
            btnReject.Margin = new Padding(3, 2, 3, 2);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(101, 28);
            btnReject.TabIndex = 3;
            btnReject.Text = "Reddet";
            btnReject.UseVisualStyleBackColor = false;
            btnReject.Visible = false;
            // 
            // btnApplicationDetails
            // 
            btnApplicationDetails.BackColor = Color.White;
            btnApplicationDetails.Enabled = false;
            btnApplicationDetails.FlatAppearance.BorderColor = Color.FromArgb(220, 215, 228);
            btnApplicationDetails.FlatStyle = FlatStyle.Flat;
            btnApplicationDetails.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnApplicationDetails.ForeColor = Color.Indigo;
            btnApplicationDetails.Location = new Point(464, 6);
            btnApplicationDetails.Margin = new Padding(3, 2, 3, 2);
            btnApplicationDetails.Name = "btnApplicationDetails";
            btnApplicationDetails.Size = new Size(162, 28);
            btnApplicationDetails.TabIndex = 4;
            btnApplicationDetails.Text = "Başvuru detayını gör";
            btnApplicationDetails.UseVisualStyleBackColor = false;
            btnApplicationDetails.Visible = false;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.Transparent;
            headerPanel.Controls.Add(lblPageTitle);
            headerPanel.Controls.Add(lblPageDescription);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(28, 20);
            headerPanel.Margin = new Padding(3, 2, 3, 2);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(728, 70);
            headerPanel.TabIndex = 1;
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(47, 43, 54);
            lblPageTitle.Location = new Point(0, 0);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(134, 38);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "İlanlarım";
            // 
            // lblPageDescription
            // 
            lblPageDescription.AutoSize = true;
            lblPageDescription.Font = new Font("Segoe UI", 10F);
            lblPageDescription.ForeColor = Color.FromArgb(112, 106, 120);
            lblPageDescription.Location = new Point(2, 33);
            lblPageDescription.Name = "lblPageDescription";
            lblPageDescription.Size = new Size(221, 19);
            lblPageDescription.TabIndex = 1;
            lblPageDescription.Text = "Yayınladığın ilanları buradan yönet.";
            // 
            // FrmIsletmeAnaSayfa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 244, 249);
            ClientSize = new Size(980, 525);
            Controls.Add(mainPanel);
            Controls.Add(sidebarPanel);
            Margin = new Padding(3, 2, 3, 2);
            MinimumSize = new Size(824, 460);
            Name = "FrmIsletmeAnaSayfa";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stajio | İşletme Paneli";
            sidebarPanel.ResumeLayout(false);
            sidebarPanel.PerformLayout();
            mainPanel.ResumeLayout(false);
            pageBody.ResumeLayout(false);
            emptyStatePanel.ResumeLayout(false);
            emptyStatePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)resultsGrid).EndInit();
            actionPanel.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ResumeLayout(false);
        }

    }
}





