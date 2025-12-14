namespace EvEmlak
{
    public partial class SearchForm : Form
    {
        private PropertyManager propertyManager;

        public SearchForm()
        {
            InitializeComponent();
            propertyManager = PropertyManager.Instance;
        }

        private void SearchForm_Load(object sender, EventArgs e)
        {
            // Load Property Types with "All" option
            var typeList = new List<string> { "All" };
            typeList.AddRange(Enum.GetNames(typeof(PropertyType)));
            cmbType.DataSource = typeList;
            cmbType.SelectedIndex = 0;

            // Load Transaction Types with "All" option
            var transactionList = new List<string> { "All" };
            transactionList.AddRange(Enum.GetNames(typeof(TransactionType)));
            cmbTransaction.DataSource = transactionList;
            cmbTransaction.SelectedIndex = 0;

            // Load all properties by default
            PerformSearch();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void PerformSearch()
        {
            string searchTerm = txtSearchTerm.Text.Trim();
            PropertyType? selectedType = cmbType.SelectedIndex > 0 
                ? (PropertyType)Enum.Parse(typeof(PropertyType), cmbType.SelectedItem.ToString()!) 
                : null;
            TransactionType? selectedTransaction = cmbTransaction.SelectedIndex > 0 
                ? (TransactionType)Enum.Parse(typeof(TransactionType), cmbTransaction.SelectedItem.ToString()!) 
                : null;
            decimal? minPrice = nudMinPrice.Value > 0 ? nudMinPrice.Value : null;
            decimal? maxPrice = nudMaxPrice.Value > 0 ? nudMaxPrice.Value : null;

            var results = propertyManager.SearchProperties(searchTerm, selectedType, selectedTransaction, minPrice, maxPrice);

            dgvResults.DataSource = null;
            dgvResults.DataSource = results;

            // Configure columns
            if (dgvResults.Columns.Count > 0)
            {
                dgvResults.Columns["Id"].Width = 50;
                dgvResults.Columns["Title"].Width = 200;
                dgvResults.Columns["Type"].Width = 100;
                dgvResults.Columns["Transaction"].Width = 100;
                dgvResults.Columns["Price"].Width = 120;
                dgvResults.Columns["Price"].DefaultCellStyle.Format = "C0";
                dgvResults.Columns["Location"].Width = 150;
                dgvResults.Columns["Area"].Width = 80;
                dgvResults.Columns["Rooms"].Width = 70;
                dgvResults.Columns["Bathrooms"].Width = 90;
                dgvResults.Columns["Description"].Visible = false;
                dgvResults.Columns["DateAdded"].Visible = false;
                dgvResults.Columns["OwnerName"].Width = 120;
                dgvResults.Columns["OwnerPhone"].Width = 120;
            }

            // Apply alternating row colors
            dgvResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvResults.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(155, 89, 182);
            dgvResults.RowsDefaultCellStyle.SelectionForeColor = Color.White;

            lblResultsCount.Text = $"Results: {results.Count} properties found";
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtSearchTerm.Clear();
            cmbType.SelectedIndex = 0;
            cmbTransaction.SelectedIndex = 0;
            nudMinPrice.Value = 0;
            nudMaxPrice.Value = 0;
            PerformSearch();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DgvResults_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var property = (Property)dgvResults.Rows[e.RowIndex].DataBoundItem;
                using (var detailsForm = new PropertyDetailsForm(property))
                {
                    detailsForm.ShowDialog();
                }
            }
        }
    }
}
