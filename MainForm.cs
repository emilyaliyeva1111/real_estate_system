namespace EvEmlak
{
    public partial class MainForm : Form
    {
        private PropertyManager propertyManager;

        public MainForm()
        {
            InitializeComponent();
            propertyManager = PropertyManager.Instance;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadProperties();
            UpdateStatistics();
        }

        private void LoadProperties()
        {
            var properties = propertyManager.GetAllProperties();
            dgvProperties.DataSource = null;
            dgvProperties.DataSource = properties;

            // Configure columns
            if (dgvProperties.Columns.Count > 0)
            {
                dgvProperties.Columns["Id"].Width = 50;
                dgvProperties.Columns["Title"].Width = 200;
                dgvProperties.Columns["Type"].Width = 100;
                dgvProperties.Columns["Transaction"].Width = 100;
                dgvProperties.Columns["Price"].Width = 120;
                dgvProperties.Columns["Price"].DefaultCellStyle.Format = "C0";
                dgvProperties.Columns["Location"].Width = 150;
                dgvProperties.Columns["Area"].Width = 80;
                dgvProperties.Columns["Rooms"].Width = 70;
                dgvProperties.Columns["Bathrooms"].Width = 90;
                dgvProperties.Columns["Description"].Visible = false;
                dgvProperties.Columns["DateAdded"].Width = 120;
                dgvProperties.Columns["DateAdded"].DefaultCellStyle.Format = "MM/dd/yyyy";
                dgvProperties.Columns["OwnerName"].Width = 120;
                dgvProperties.Columns["OwnerPhone"].Width = 120;
            }

            // Apply alternating row colors
            dgvProperties.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvProperties.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgvProperties.RowsDefaultCellStyle.SelectionForeColor = Color.White;
        }

        private void UpdateStatistics()
        {
            var properties = propertyManager.GetAllProperties();
            lblTotalProperties.Text = $"Total Properties: {properties.Count}";
            lblForSale.Text = $"For Sale: {properties.Count(p => p.Transaction == TransactionType.Sale)}";
            lblForRent.Text = $"For Rent: {properties.Count(p => p.Transaction == TransactionType.Rent)}";
        }

        private void BtnDashboard_Click(object sender, EventArgs e)
        {
            LoadProperties();
            UpdateStatistics();
        }

        private void BtnAddProperty_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddEditPropertyForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProperties();
                    UpdateStatistics();
                    MessageBox.Show("Property added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            using (var searchForm = new SearchForm())
            {
                searchForm.ShowDialog();
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void DgvProperties_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var property = (Property)dgvProperties.Rows[e.RowIndex].DataBoundItem;
                ShowPropertyDetails(property);
            }
        }

        private void DgvProperties_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hitTest = dgvProperties.HitTest(e.X, e.Y);
                if (hitTest.RowIndex >= 0)
                {
                    dgvProperties.ClearSelection();
                    dgvProperties.Rows[hitTest.RowIndex].Selected = true;

                    var contextMenu = new ContextMenuStrip();
                    contextMenu.Items.Add("View Details", null, (s, ev) =>
                    {
                        var property = (Property)dgvProperties.Rows[hitTest.RowIndex].DataBoundItem;
                        ShowPropertyDetails(property);
                    });
                    contextMenu.Items.Add("Edit", null, (s, ev) =>
                    {
                        var property = (Property)dgvProperties.Rows[hitTest.RowIndex].DataBoundItem;
                        EditProperty(property);
                    });
                    contextMenu.Items.Add(new ToolStripSeparator());
                    contextMenu.Items.Add("Delete", null, (s, ev) =>
                    {
                        var property = (Property)dgvProperties.Rows[hitTest.RowIndex].DataBoundItem;
                        DeleteProperty(property);
                    });

                    contextMenu.Show(dgvProperties, e.Location);
                }
            }
        }

        private void ShowPropertyDetails(Property property)
        {
            using (var detailsForm = new PropertyDetailsForm(property))
            {
                if (detailsForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProperties();
                    UpdateStatistics();
                }
            }
        }

        private void EditProperty(Property property)
        {
            using (var editForm = new AddEditPropertyForm(property))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProperties();
                    UpdateStatistics();
                    MessageBox.Show("Property updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void DeleteProperty(Property property)
        {
            if (MessageBox.Show($"Are you sure you want to delete '{property.Title}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                propertyManager.DeleteProperty(property.Id);
                LoadProperties();
                UpdateStatistics();
                MessageBox.Show("Property deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvProperties_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
