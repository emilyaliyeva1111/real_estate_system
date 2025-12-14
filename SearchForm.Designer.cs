namespace EvEmlak
{
    partial class SearchForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel headerPanel;
        private Label lblFormTitle;
        private GroupBox gbFilters;
        private Label lblSearchTerm;
        private TextBox txtSearchTerm;
        private Label lblType;
        private ComboBox cmbType;
        private Label lblTransaction;
        private ComboBox cmbTransaction;
        private Label lblMinPrice;
        private NumericUpDown nudMinPrice;
        private Label lblMaxPrice;
        private NumericUpDown nudMaxPrice;
        private Button btnSearch;
        private Button btnClear;
        private Button btnClose;
        private DataGridView dgvResults;
        private Label lblResultsCount;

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
            this.headerPanel = new Panel();
            this.lblFormTitle = new Label();
            this.gbFilters = new GroupBox();
            this.lblSearchTerm = new Label();
            this.txtSearchTerm = new TextBox();
            this.lblType = new Label();
            this.cmbType = new ComboBox();
            this.lblTransaction = new Label();
            this.cmbTransaction = new ComboBox();
            this.lblMinPrice = new Label();
            this.nudMinPrice = new NumericUpDown();
            this.lblMaxPrice = new Label();
            this.nudMaxPrice = new NumericUpDown();
            this.btnSearch = new Button();
            this.btnClear = new Button();
            this.btnClose = new Button();
            this.dgvResults = new DataGridView();
            this.lblResultsCount = new Label();
            this.headerPanel.SuspendLayout();
            this.gbFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.SuspendLayout();
            
            // headerPanel
            this.headerPanel.BackColor = Color.FromArgb(155, 89, 182);
            this.headerPanel.Controls.Add(this.lblFormTitle);
            this.headerPanel.Dock = DockStyle.Top;
            this.headerPanel.Location = new Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new Size(1000, 60);
            this.headerPanel.TabIndex = 0;
            
            // lblFormTitle
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblFormTitle.ForeColor = Color.White;
            this.lblFormTitle.Location = new Point(20, 15);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new Size(250, 32);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "🔍 Search Properties";
            
            // gbFilters
            this.gbFilters.Controls.Add(this.btnClose);
            this.gbFilters.Controls.Add(this.btnClear);
            this.gbFilters.Controls.Add(this.btnSearch);
            this.gbFilters.Controls.Add(this.nudMaxPrice);
            this.gbFilters.Controls.Add(this.lblMaxPrice);
            this.gbFilters.Controls.Add(this.nudMinPrice);
            this.gbFilters.Controls.Add(this.lblMinPrice);
            this.gbFilters.Controls.Add(this.cmbTransaction);
            this.gbFilters.Controls.Add(this.lblTransaction);
            this.gbFilters.Controls.Add(this.cmbType);
            this.gbFilters.Controls.Add(this.lblType);
            this.gbFilters.Controls.Add(this.txtSearchTerm);
            this.gbFilters.Controls.Add(this.lblSearchTerm);
            this.gbFilters.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.gbFilters.Location = new Point(20, 80);
            this.gbFilters.Name = "gbFilters";
            this.gbFilters.Size = new Size(960, 180);
            this.gbFilters.TabIndex = 1;
            this.gbFilters.TabStop = false;
            this.gbFilters.Text = "Search Filters";
            
            // lblSearchTerm
            this.lblSearchTerm.AutoSize = true;
            this.lblSearchTerm.Font = new Font("Segoe UI", 10F);
            this.lblSearchTerm.Location = new Point(20, 40);
            this.lblSearchTerm.Name = "lblSearchTerm";
            this.lblSearchTerm.Size = new Size(85, 19);
            this.lblSearchTerm.TabIndex = 0;
            this.lblSearchTerm.Text = "Search Term:";
            
            // txtSearchTerm
            this.txtSearchTerm.Font = new Font("Segoe UI", 10F);
            this.txtSearchTerm.Location = new Point(130, 37);
            this.txtSearchTerm.Name = "txtSearchTerm";
            this.txtSearchTerm.PlaceholderText = "Title, Location, Owner...";
            this.txtSearchTerm.Size = new Size(300, 25);
            this.txtSearchTerm.TabIndex = 1;
            
            // lblType
            this.lblType.AutoSize = true;
            this.lblType.Font = new Font("Segoe UI", 10F);
            this.lblType.Location = new Point(480, 40);
            this.lblType.Name = "lblType";
            this.lblType.Size = new Size(96, 19);
            this.lblType.TabIndex = 2;
            this.lblType.Text = "Property Type:";
            
            // cmbType
            this.cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbType.Font = new Font("Segoe UI", 10F);
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Location = new Point(590, 37);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new Size(150, 25);
            this.cmbType.TabIndex = 3;
            
            // lblTransaction
            this.lblTransaction.AutoSize = true;
            this.lblTransaction.Font = new Font("Segoe UI", 10F);
            this.lblTransaction.Location = new Point(20, 85);
            this.lblTransaction.Name = "lblTransaction";
            this.lblTransaction.Size = new Size(84, 19);
            this.lblTransaction.TabIndex = 4;
            this.lblTransaction.Text = "Transaction:";
            
            // cmbTransaction
            this.cmbTransaction.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTransaction.Font = new Font("Segoe UI", 10F);
            this.cmbTransaction.FormattingEnabled = true;
            this.cmbTransaction.Location = new Point(130, 82);
            this.cmbTransaction.Name = "cmbTransaction";
            this.cmbTransaction.Size = new Size(150, 25);
            this.cmbTransaction.TabIndex = 5;
            
            // lblMinPrice
            this.lblMinPrice.AutoSize = true;
            this.lblMinPrice.Font = new Font("Segoe UI", 10F);
            this.lblMinPrice.Location = new Point(320, 85);
            this.lblMinPrice.Name = "lblMinPrice";
            this.lblMinPrice.Size = new Size(70, 19);
            this.lblMinPrice.TabIndex = 6;
            this.lblMinPrice.Text = "Min Price:";
            
            // nudMinPrice
            this.nudMinPrice.DecimalPlaces = 2;
            this.nudMinPrice.Font = new Font("Segoe UI", 10F);
            this.nudMinPrice.Location = new Point(410, 82);
            this.nudMinPrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this.nudMinPrice.Name = "nudMinPrice";
            this.nudMinPrice.Size = new Size(150, 25);
            this.nudMinPrice.TabIndex = 7;
            this.nudMinPrice.ThousandsSeparator = true;
            
            // lblMaxPrice
            this.lblMaxPrice.AutoSize = true;
            this.lblMaxPrice.Font = new Font("Segoe UI", 10F);
            this.lblMaxPrice.Location = new Point(590, 85);
            this.lblMaxPrice.Name = "lblMaxPrice";
            this.lblMaxPrice.Size = new Size(73, 19);
            this.lblMaxPrice.TabIndex = 8;
            this.lblMaxPrice.Text = "Max Price:";
            
            // nudMaxPrice
            this.nudMaxPrice.DecimalPlaces = 2;
            this.nudMaxPrice.Font = new Font("Segoe UI", 10F);
            this.nudMaxPrice.Location = new Point(680, 82);
            this.nudMaxPrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this.nudMaxPrice.Name = "nudMaxPrice";
            this.nudMaxPrice.Size = new Size(150, 25);
            this.nudMaxPrice.TabIndex = 9;
            this.nudMaxPrice.ThousandsSeparator = true;
            
            // btnSearch
            this.btnSearch.BackColor = Color.FromArgb(52, 152, 219);
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnSearch.ForeColor = Color.White;
            this.btnSearch.Location = new Point(480, 130);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new Size(120, 35);
            this.btnSearch.TabIndex = 10;
            this.btnSearch.Text = "🔍 Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new EventHandler(this.BtnSearch_Click);
            
            // btnClear
            this.btnClear.BackColor = Color.FromArgb(230, 126, 34);
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnClear.ForeColor = Color.White;
            this.btnClear.Location = new Point(620, 130);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new Size(120, 35);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "🔄 Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new EventHandler(this.BtnClear_Click);
            
            // btnClose
            this.btnClose.BackColor = Color.FromArgb(149, 165, 166);
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.Location = new Point(760, 130);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new Size(120, 35);
            this.btnClose.TabIndex = 12;
            this.btnClose.Text = "❌ Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new EventHandler(this.BtnClose_Click);
            
            // lblResultsCount
            this.lblResultsCount.AutoSize = true;
            this.lblResultsCount.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblResultsCount.ForeColor = Color.FromArgb(52, 73, 94);
            this.lblResultsCount.Location = new Point(20, 275);
            this.lblResultsCount.Name = "lblResultsCount";
            this.lblResultsCount.Size = new Size(150, 20);
            this.lblResultsCount.TabIndex = 2;
            this.lblResultsCount.Text = "Results: 0 properties";
            
            // dgvResults
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.AllowUserToDeleteRows = false;
            this.dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResults.BackgroundColor = Color.White;
            this.dgvResults.BorderStyle = BorderStyle.None;
            this.dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResults.Location = new Point(20, 305);
            this.dgvResults.MultiSelect = false;
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.ReadOnly = true;
            this.dgvResults.RowHeadersWidth = 51;
            this.dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvResults.Size = new Size(960, 335);
            this.dgvResults.TabIndex = 3;
            this.dgvResults.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvResults_CellDoubleClick);
            
            // SearchForm
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(236, 240, 241);
            this.ClientSize = new Size(1000, 660);
            this.Controls.Add(this.dgvResults);
            this.Controls.Add(this.lblResultsCount);
            this.Controls.Add(this.gbFilters);
            this.Controls.Add(this.headerPanel);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SearchForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Search Properties";
            this.Load += new EventHandler(this.SearchForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.gbFilters.ResumeLayout(false);
            this.gbFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
