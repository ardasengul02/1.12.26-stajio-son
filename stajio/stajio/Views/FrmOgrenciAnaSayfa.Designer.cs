namespace stajio.Views
{
    partial class FrmOgrenciAnaSayfa
    {
        private System.ComponentModel.IContainer components = null;
        private Panel sidebarPanel;
        private Panel mainPanel;
        private Panel headerPanel;
        private Panel pageBody;
        private Panel emptyStatePanel;
        private Panel actionPanel;
        private DataGridView resultsGrid;
        private Button btnApply;
        private Button btnRefresh;
        private Button btnListingDetails;
        private Label lblLogo;
        private Label lblPageTitle;
        private Label lblPageDescription;
        private Label lblEmptyHeading;
        private Label lblEmptyDescription;
        private Label lblFooter;
        private Button btnBasvurularim;
        private Button btnGelenKutusu;
        private Button btnIlanlariKesfet;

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
            btnBasvurularim = new Button();
            btnGelenKutusu = new Button();
            btnIlanlariKesfet = new Button();
            btnAyarlar = new Button();
            lblFooter = new Label();
            mainPanel = new Panel();
            pageBody = new Panel();
            emptyStatePanel = new Panel();
            lblEmptyHeading = new Label();
            lblEmptyDescription = new Label();
            resultsGrid = new DataGridView();
            actionPanel = new Panel();
            btnApply = new Button();
            btnRefresh = new Button();
            btnListingDetails = new Button();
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
            sidebarPanel.Controls.Add(btnBasvurularim);
            sidebarPanel.Controls.Add(btnGelenKutusu);
            sidebarPanel.Controls.Add(btnIlanlariKesfet);
            sidebarPanel.Controls.Add(btnAyarlar);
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
            // btnBasvurularim
            // 
            btnBasvurularim.BackColor = Color.White;
            btnBasvurularim.Cursor = Cursors.Hand;
            btnBasvurularim.FlatAppearance.BorderSize = 0;
            btnBasvurularim.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 237, 247);
            btnBasvurularim.FlatStyle = FlatStyle.Flat;
            btnBasvurularim.Font = new Font("Segoe UI", 10F);
            btnBasvurularim.ForeColor = Color.FromArgb(47, 43, 54);
            btnBasvurularim.Location = new Point(10, 87);
            btnBasvurularim.Margin = new Padding(3, 2, 3, 2);
            btnBasvurularim.Name = "btnBasvurularim";
            btnBasvurularim.Padding = new Padding(12, 0, 7, 0);
            btnBasvurularim.Size = new Size(175, 32);
            btnBasvurularim.TabIndex = 2;
            btnBasvurularim.Text = "Başvurularım";
            btnBasvurularim.TextAlign = ContentAlignment.MiddleLeft;
            btnBasvurularim.UseVisualStyleBackColor = false;
            btnBasvurularim.Click += btnBasvurularim_Click;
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
            // 
            // btnIlanlariKesfet
            // 
            btnIlanlariKesfet.BackColor = Color.White;
            btnIlanlariKesfet.Cursor = Cursors.Hand;
            btnIlanlariKesfet.FlatAppearance.BorderSize = 0;
            btnIlanlariKesfet.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 237, 247);
            btnIlanlariKesfet.FlatStyle = FlatStyle.Flat;
            btnIlanlariKesfet.Font = new Font("Segoe UI", 10F);
            btnIlanlariKesfet.ForeColor = Color.FromArgb(47, 43, 54);
            btnIlanlariKesfet.Location = new Point(10, 162);
            btnIlanlariKesfet.Margin = new Padding(3, 2, 3, 2);
            btnIlanlariKesfet.Name = "btnIlanlariKesfet";
            btnIlanlariKesfet.Padding = new Padding(12, 0, 7, 0);
            btnIlanlariKesfet.Size = new Size(175, 32);
            btnIlanlariKesfet.TabIndex = 4;
            btnIlanlariKesfet.Text = "İlanları Keşfet";
            btnIlanlariKesfet.TextAlign = ContentAlignment.MiddleLeft;
            btnIlanlariKesfet.UseVisualStyleBackColor = false;
            // 
            // btnAyarlar
            // 
            btnAyarlar.BackColor = Color.White;
            btnAyarlar.Cursor = Cursors.Hand;
            btnAyarlar.FlatAppearance.BorderSize = 0;
            btnAyarlar.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 237, 247);
            btnAyarlar.FlatStyle = FlatStyle.Flat;
            btnAyarlar.Font = new Font("Segoe UI", 10F);
            btnAyarlar.ForeColor = Color.FromArgb(47, 43, 54);
            btnAyarlar.Location = new Point(10, 200);
            btnAyarlar.Margin = new Padding(3, 2, 3, 2);
            btnAyarlar.Name = "btnAyarlar";
            btnAyarlar.Padding = new Padding(12, 0, 7, 0);
            btnAyarlar.Size = new Size(175, 32);
            btnAyarlar.TabIndex = 5;
            btnAyarlar.Text = "Ayarlar";
            btnAyarlar.TextAlign = ContentAlignment.MiddleLeft;
            btnAyarlar.UseVisualStyleBackColor = false;
            // 
            // lblFooter
            // 
            lblFooter.Dock = DockStyle.Bottom;
            lblFooter.Font = new Font("Segoe UI", 9F);
            lblFooter.ForeColor = Color.FromArgb(112, 106, 120);
            lblFooter.Location = new Point(0, 497);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(196, 28);
            lblFooter.TabIndex = 6;
            lblFooter.Text = "Öğrenci hesabı";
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
            lblEmptyHeading.Size = new Size(115, 21);
            lblEmptyHeading.TabIndex = 0;
            lblEmptyHeading.Text = "İlanları Keşfet";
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
            actionPanel.Controls.Add(btnApply);
            actionPanel.Controls.Add(btnRefresh);
            actionPanel.Controls.Add(btnListingDetails);
            actionPanel.Dock = DockStyle.Top;
            actionPanel.Location = new Point(0, 6);
            actionPanel.Margin = new Padding(3, 2, 3, 2);
            actionPanel.Name = "actionPanel";
            actionPanel.Size = new Size(728, 40);
            actionPanel.TabIndex = 2;
            // 
            // btnApply
            // 
            btnApply.BackColor = Color.Indigo;
            btnApply.FlatAppearance.BorderSize = 0;
            btnApply.FlatStyle = FlatStyle.Flat;
            btnApply.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnApply.ForeColor = Color.White;
            btnApply.Location = new Point(158, 6);
            btnApply.Margin = new Padding(3, 2, 3, 2);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(127, 28);
            btnApply.TabIndex = 0;
            btnApply.Text = "İlana başvur";
            btnApply.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(220, 215, 228);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9.5F);
            btnRefresh.ForeColor = Color.Indigo;
            btnRefresh.Location = new Point(293, 6);
            btnRefresh.Margin = new Padding(3, 2, 3, 2);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(88, 28);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnListingDetails
            // 
            btnListingDetails.BackColor = Color.White;
            btnListingDetails.Enabled = false;
            btnListingDetails.FlatAppearance.BorderColor = Color.FromArgb(220, 215, 228);
            btnListingDetails.FlatStyle = FlatStyle.Flat;
            btnListingDetails.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnListingDetails.ForeColor = Color.Indigo;
            btnListingDetails.Location = new Point(10, 6);
            btnListingDetails.Margin = new Padding(3, 2, 3, 2);
            btnListingDetails.Name = "btnListingDetails";
            btnListingDetails.Size = new Size(136, 28);
            btnListingDetails.TabIndex = 2;
            btnListingDetails.Text = "İlan detayını gör";
            btnListingDetails.UseVisualStyleBackColor = false;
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
            lblPageTitle.Size = new Size(198, 38);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "İlanları Keşfet";
            // 
            // lblPageDescription
            // 
            lblPageDescription.AutoSize = true;
            lblPageDescription.Font = new Font("Segoe UI", 10F);
            lblPageDescription.ForeColor = Color.FromArgb(112, 106, 120);
            lblPageDescription.Location = new Point(2, 33);
            lblPageDescription.Name = "lblPageDescription";
            lblPageDescription.Size = new Size(218, 19);
            lblPageDescription.TabIndex = 1;
            lblPageDescription.Text = "Sana uygun staj fırsatlarına göz at.";
            // 
            // FrmOgrenciAnaSayfa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 244, 249);
            ClientSize = new Size(980, 525);
            Controls.Add(mainPanel);
            Controls.Add(sidebarPanel);
            Margin = new Padding(3, 2, 3, 2);
            MinimumSize = new Size(824, 460);
            Name = "FrmOgrenciAnaSayfa";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stajio | Öğrenci Paneli";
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

        private Button btnAyarlar;
    }
}






