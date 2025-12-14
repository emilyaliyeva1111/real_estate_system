namespace EvEmlak
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel headerPanel;
        private Label titleLabel;
        private Panel sidebarPanel;
        private Button btnDashboard;
        private Button btnAddProperty;
        private Button btnSearch;
        private Button btnExit;
        private Panel mainPanel;
        private DataGridView dgvProperties;
        private Label lblTotalProperties;
        private Label lblForSale;
        private Label lblForRent;
        private Panel statsPanel;
        private GroupBox gbStats;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            headerPanel = new Panel();
            titleLabel = new Label();
            sidebarPanel = new Panel();
            btnDashboard = new Button();
            btnAddProperty = new Button();
            btnSearch = new Button();
            btnExit = new Button();
            mainPanel = new Panel();
            statsPanel = new Panel();
            gbStats = new GroupBox();
            lblTotalProperties = new Label();
            lblForSale = new Label();
            lblForRent = new Label();
            dgvProperties = new DataGridView();
            headerPanel.SuspendLayout();
            sidebarPanel.SuspendLayout();
            mainPanel.SuspendLayout();
            statsPanel.SuspendLayout();
            gbStats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProperties).BeginInit();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(41, 128, 185);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(3, 2, 3, 2);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1644, 60);
            headerPanel.TabIndex = 0;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(18, 15);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(442, 45);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "🏠 Real Estate Management";
            // 
            // sidebarPanel
            // 
            sidebarPanel.BackColor = Color.FromArgb(52, 73, 94);
            sidebarPanel.Controls.Add(btnDashboard);
            sidebarPanel.Controls.Add(btnAddProperty);
            sidebarPanel.Controls.Add(btnSearch);
            sidebarPanel.Controls.Add(btnExit);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 60);
            sidebarPanel.Margin = new Padding(3, 2, 3, 2);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(175, 465);
            sidebarPanel.TabIndex = 1;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(52, 152, 219);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(13, 15);
            btnDashboard.Margin = new Padding(3, 2, 3, 2);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(149, 38);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "📊 Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += BtnDashboard_Click;
            // 
            // btnAddProperty
            // 
            btnAddProperty.BackColor = Color.FromArgb(46, 204, 113);
            btnAddProperty.FlatAppearance.BorderSize = 0;
            btnAddProperty.FlatStyle = FlatStyle.Flat;
            btnAddProperty.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAddProperty.ForeColor = Color.White;
            btnAddProperty.Location = new Point(13, 68);
            btnAddProperty.Margin = new Padding(3, 2, 3, 2);
            btnAddProperty.Name = "btnAddProperty";
            btnAddProperty.Size = new Size(149, 38);
            btnAddProperty.TabIndex = 1;
            btnAddProperty.Text = "➕ Add Property";
            btnAddProperty.UseVisualStyleBackColor = false;
            btnAddProperty.Click += BtnAddProperty_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(155, 89, 182);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(13, 120);
            btnSearch.Margin = new Padding(3, 2, 3, 2);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(149, 38);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "🔍 Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += BtnSearch_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(231, 76, 60);
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(13, 412);
            btnExit.Margin = new Padding(3, 2, 3, 2);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(149, 38);
            btnExit.TabIndex = 3;
            btnExit.Text = "🚪 Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += BtnExit_Click;
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.FromArgb(236, 240, 241);
            mainPanel.Controls.Add(statsPanel);
            mainPanel.Controls.Add(dgvProperties);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(175, 60);
            mainPanel.Margin = new Padding(3, 2, 3, 2);
            mainPanel.Name = "mainPanel";
            mainPanel.Padding = new Padding(18, 15, 18, 15);
            mainPanel.Size = new Size(1469, 465);
            mainPanel.TabIndex = 2;
            // 
            // statsPanel
            // 
            statsPanel.BackColor = Color.White;
            statsPanel.Controls.Add(gbStats);
            statsPanel.Dock = DockStyle.Top;
            statsPanel.Location = new Point(18, 15);
            statsPanel.Margin = new Padding(3, 2, 3, 2);
            statsPanel.Name = "statsPanel";
            statsPanel.Size = new Size(1433, 90);
            statsPanel.TabIndex = 0;
            // 
            // gbStats
            // 
            gbStats.Controls.Add(lblTotalProperties);
            gbStats.Controls.Add(lblForSale);
            gbStats.Controls.Add(lblForRent);
            gbStats.Dock = DockStyle.Fill;
            gbStats.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            gbStats.Location = new Point(0, 0);
            gbStats.Margin = new Padding(3, 2, 3, 2);
            gbStats.Name = "gbStats";
            gbStats.Padding = new Padding(3, 2, 3, 2);
            gbStats.Size = new Size(1433, 90);
            gbStats.TabIndex = 0;
            gbStats.TabStop = false;
            gbStats.Text = "Statistics";
            // 
            // lblTotalProperties
            // 
            lblTotalProperties.AutoSize = true;
            lblTotalProperties.Font = new Font("Segoe UI", 14F);
            lblTotalProperties.ForeColor = Color.FromArgb(52, 73, 94);
            lblTotalProperties.Location = new Point(26, 30);
            lblTotalProperties.Name = "lblTotalProperties";
            lblTotalProperties.Size = new Size(162, 25);
            lblTotalProperties.TabIndex = 0;
            lblTotalProperties.Text = "Total Properties: 0";
            // 
            // lblForSale
            // 
            lblForSale.AutoSize = true;
            lblForSale.Font = new Font("Segoe UI", 14F);
            lblForSale.ForeColor = Color.FromArgb(46, 204, 113);
            lblForSale.Location = new Point(306, 30);
            lblForSale.Name = "lblForSale";
            lblForSale.Size = new Size(98, 25);
            lblForSale.TabIndex = 1;
            lblForSale.Text = "For Sale: 0";
            // 
            // lblForRent
            // 
            lblForRent.AutoSize = true;
            lblForRent.Font = new Font("Segoe UI", 14F);
            lblForRent.ForeColor = Color.FromArgb(230, 126, 34);
            lblForRent.Location = new Point(569, 30);
            lblForRent.Name = "lblForRent";
            lblForRent.Size = new Size(100, 25);
            lblForRent.TabIndex = 2;
            lblForRent.Text = "For Rent: 0";
            // 
            // dgvProperties
            // 
            dgvProperties.AllowUserToAddRows = false;
            dgvProperties.AllowUserToDeleteRows = false;
            dgvProperties.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProperties.BackgroundColor = Color.White;
            dgvProperties.BorderStyle = BorderStyle.None;
            dgvProperties.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProperties.Location = new Point(21, 120);
            dgvProperties.Margin = new Padding(3, 2, 3, 2);
            dgvProperties.MultiSelect = false;
            dgvProperties.Name = "dgvProperties";
            dgvProperties.ReadOnly = true;
            dgvProperties.RowHeadersWidth = 51;
            dgvProperties.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProperties.Size = new Size(1427, 330);
            dgvProperties.TabIndex = 1;
            dgvProperties.CellContentClick += dgvProperties_CellContentClick;
            dgvProperties.CellDoubleClick += DgvProperties_CellDoubleClick;
            dgvProperties.MouseClick += DgvProperties_MouseClick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1644, 525);
            Controls.Add(mainPanel);
            Controls.Add(sidebarPanel);
            Controls.Add(headerPanel);
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Real Estate Management System";
            Load += MainForm_Load;
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            sidebarPanel.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            statsPanel.ResumeLayout(false);
            gbStats.ResumeLayout(false);
            gbStats.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProperties).EndInit();
            ResumeLayout(false);
        }
    }
}
