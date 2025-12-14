namespace EvEmlak
{
    public partial class AddEditPropertyForm : Form
    {
        private Property? _property;
        private bool _isEditMode;
        private PropertyManager propertyManager;

        public AddEditPropertyForm(Property? property = null)
        {
            InitializeComponent();
            _property = property;
            _isEditMode = property != null;
            propertyManager = PropertyManager.Instance;
        }

        private void AddEditPropertyForm_Load(object sender, EventArgs e)
        {
            // Load Property Types
            cmbType.DataSource = Enum.GetValues(typeof(PropertyType));
            
            // Load Transaction Types
            cmbTransaction.DataSource = Enum.GetValues(typeof(TransactionType));

            if (_isEditMode && _property != null)
            {
                lblFormTitle.Text = "Edit Property";
                this.Text = "Edit Property";
                LoadPropertyData();
            }
            else
            {
                lblFormTitle.Text = "Add Property";
                this.Text = "Add Property";
                cmbType.SelectedIndex = 0;
                cmbTransaction.SelectedIndex = 0;
            }
        }

        private void LoadPropertyData()
        {
            if (_property == null) return;

            txtTitle.Text = _property.Title;
            cmbType.SelectedItem = _property.Type;
            cmbTransaction.SelectedItem = _property.Transaction;
            nudPrice.Value = _property.Price;
            txtLocation.Text = _property.Location;
            nudArea.Value = _property.Area;
            nudRooms.Value = _property.Rooms;
            nudBathrooms.Value = _property.Bathrooms;
            txtDescription.Text = _property.Description;
            txtOwnerName.Text = _property.OwnerName;
            txtOwnerPhone.Text = _property.OwnerPhone;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            if (_isEditMode && _property != null)
            {
                // Update existing property
                _property.Title = txtTitle.Text.Trim();
                _property.Type = (PropertyType)cmbType.SelectedItem;
                _property.Transaction = (TransactionType)cmbTransaction.SelectedItem;
                _property.Price = nudPrice.Value;
                _property.Location = txtLocation.Text.Trim();
                _property.Area = (int)nudArea.Value;
                _property.Rooms = (int)nudRooms.Value;
                _property.Bathrooms = (int)nudBathrooms.Value;
                _property.Description = txtDescription.Text.Trim();
                _property.OwnerName = txtOwnerName.Text.Trim();
                _property.OwnerPhone = txtOwnerPhone.Text.Trim();

                propertyManager.UpdateProperty(_property);
            }
            else
            {
                // Add new property
                var newProperty = new Property
                {
                    Title = txtTitle.Text.Trim(),
                    Type = (PropertyType)cmbType.SelectedItem,
                    Transaction = (TransactionType)cmbTransaction.SelectedItem,
                    Price = nudPrice.Value,
                    Location = txtLocation.Text.Trim(),
                    Area = (int)nudArea.Value,
                    Rooms = (int)nudRooms.Value,
                    Bathrooms = (int)nudBathrooms.Value,
                    Description = txtDescription.Text.Trim(),
                    OwnerName = txtOwnerName.Text.Trim(),
                    OwnerPhone = txtOwnerPhone.Text.Trim()
                };

                propertyManager.AddProperty(newProperty);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a title.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            if (nudPrice.Value <= 0)
            {
                MessageBox.Show("Please enter a valid price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudPrice.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Please enter a location.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLocation.Focus();
                return false;
            }

            if (nudArea.Value <= 0)
            {
                MessageBox.Show("Please enter a valid area.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudArea.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtOwnerName.Text))
            {
                MessageBox.Show("Please enter owner name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOwnerName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtOwnerPhone.Text))
            {
                MessageBox.Show("Please enter owner phone.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOwnerPhone.Focus();
                return false;
            }

            return true;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
