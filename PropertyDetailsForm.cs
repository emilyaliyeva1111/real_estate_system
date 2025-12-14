namespace EvEmlak
{
    public partial class PropertyDetailsForm : Form
    {
        private Property _property;
        private PropertyManager propertyManager;

        public PropertyDetailsForm(Property property)
        {
            InitializeComponent();
            _property = property;
            propertyManager = PropertyManager.Instance;
        }

        private void PropertyDetailsForm_Load(object sender, EventArgs e)
        {
            LoadPropertyDetails();
        }

        private void LoadPropertyDetails()
        {
            lblIdValue.Text = _property.Id.ToString();
            lblTitleValue.Text = _property.Title;
            lblTypeValue.Text = _property.Type.ToString();
            lblTransactionValue.Text = _property.Transaction.ToString();
            lblPriceValue.Text = $"${_property.Price:N0}";
            lblLocationValue.Text = _property.Location;
            lblAreaValue.Text = $"{_property.Area} m²";
            lblRoomsValue.Text = _property.Rooms.ToString();
            lblBathroomsValue.Text = _property.Bathrooms.ToString();
            lblDateAddedValue.Text = _property.DateAdded.ToString("MM/dd/yyyy");
            txtDescription.Text = _property.Description;
            lblOwnerNameValue.Text = _property.OwnerName;
            lblOwnerPhoneValue.Text = _property.OwnerPhone;

            // Color code the price based on transaction type
            if (_property.Transaction == TransactionType.Sale)
            {
                lblPriceValue.ForeColor = Color.FromArgb(46, 204, 113);
            }
            else
            {
                lblPriceValue.ForeColor = Color.FromArgb(230, 126, 34);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            using (var editForm = new AddEditPropertyForm(_property))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    // Refresh the property from the manager to get updated data
                    var updatedProperty = propertyManager.GetPropertyById(_property.Id);
                    if (updatedProperty != null)
                    {
                        _property = updatedProperty;
                        LoadPropertyDetails();
                        MessageBox.Show("Property updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                    }
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Are you sure you want to delete '{_property.Title}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                propertyManager.DeleteProperty(_property.Id);
                MessageBox.Show("Property deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
