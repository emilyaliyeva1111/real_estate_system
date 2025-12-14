namespace EvEmlak
{
    partial class PropertyDetailsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel headerPanel;
        private Label lblFormTitle;
        private GroupBox gbPropertyInfo;
        private Label lblId;
        private Label lblIdValue;
        private Label lblTitle;
        private Label lblTitleValue;
        private Label lblType;
        private Label lblTypeValue;
        private Label lblTransaction;
        private Label lblTransactionValue;
        private Label lblPrice;
        private Label lblPriceValue;
        private Label lblLocation;
        private Label lblLocationValue;
        private Label lblArea;
        private Label lblAreaValue;
        private Label lblRooms;
        private Label lblRoomsValue;
        private Label lblBathrooms;
        private Label lblBathroomsValue;
        private Label lblDateAdded;
        private Label lblDateAddedValue;
        private GroupBox gbDescription;
        private TextBox txtDescription;
        private GroupBox gbOwnerInfo;
        private Label lblOwnerName;
        private Label lblOwnerNameValue;
        private Label lblOwnerPhone;
        private Label lblOwnerPhoneValue;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClose;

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
            this.gbPropertyInfo = new GroupBox();
            this.lblId = new Label();
            this.lblIdValue = new Label();
            this.lblTitle = new Label();
            this.lblTitleValue = new Label();
            this.lblType = new Label();
            this.lblTypeValue = new Label();
            this.lblTransaction = new Label();
            this.lblTransactionValue = new Label();
            this.lblPrice = new Label();
            this.lblPriceValue = new Label();
            this.lblLocation = new Label();
            this.lblLocationValue = new Label();
            this.lblArea = new Label();
            this.lblAreaValue = new Label();
            this.lblRooms = new Label();
            this.lblRoomsValue = new Label();
            this.lblBathrooms = new Label();
            this.lblBathroomsValue = new Label();
            this.lblDateAdded = new Label();
            this.lblDateAddedValue = new Label();
            this.gbDescription = new GroupBox();
            this.txtDescription = new TextBox();
            this.gbOwnerInfo = new GroupBox();
            this.lblOwnerName = new Label();
            this.lblOwnerNameValue = new Label();
            this.lblOwnerPhone = new Label();
            this.lblOwnerPhoneValue = new Label();
            this.btnEdit = new Button();
            this.btnDelete = new Button();
            this.btnClose = new Button();
            this.headerPanel.SuspendLayout();
            this.gbPropertyInfo.SuspendLayout();
            this.gbDescription.SuspendLayout();
            this.gbOwnerInfo.SuspendLayout();
            this.SuspendLayout();
            
            // headerPanel
            this.headerPanel.BackColor = Color.FromArgb(41, 128, 185);
            this.headerPanel.Controls.Add(this.lblFormTitle);
            this.headerPanel.Dock = DockStyle.Top;
            this.headerPanel.Location = new Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new Size(700, 60);
            this.headerPanel.TabIndex = 0;
            
            // lblFormTitle
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblFormTitle.ForeColor = Color.White;
            this.lblFormTitle.Location = new Point(20, 15);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new Size(250, 32);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Property Details";
            
            // gbPropertyInfo
            this.gbPropertyInfo.Controls.Add(this.lblDateAddedValue);
            this.gbPropertyInfo.Controls.Add(this.lblDateAdded);
            this.gbPropertyInfo.Controls.Add(this.lblBathroomsValue);
            this.gbPropertyInfo.Controls.Add(this.lblBathrooms);
            this.gbPropertyInfo.Controls.Add(this.lblRoomsValue);
            this.gbPropertyInfo.Controls.Add(this.lblRooms);
            this.gbPropertyInfo.Controls.Add(this.lblAreaValue);
            this.gbPropertyInfo.Controls.Add(this.lblArea);
            this.gbPropertyInfo.Controls.Add(this.lblLocationValue);
            this.gbPropertyInfo.Controls.Add(this.lblLocation);
            this.gbPropertyInfo.Controls.Add(this.lblPriceValue);
            this.gbPropertyInfo.Controls.Add(this.lblPrice);
            this.gbPropertyInfo.Controls.Add(this.lblTransactionValue);
            this.gbPropertyInfo.Controls.Add(this.lblTransaction);
            this.gbPropertyInfo.Controls.Add(this.lblTypeValue);
            this.gbPropertyInfo.Controls.Add(this.lblType);
            this.gbPropertyInfo.Controls.Add(this.lblTitleValue);
            this.gbPropertyInfo.Controls.Add(this.lblTitle);
            this.gbPropertyInfo.Controls.Add(this.lblIdValue);
            this.gbPropertyInfo.Controls.Add(this.lblId);
            this.gbPropertyInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.gbPropertyInfo.Location = new Point(20, 80);
            this.gbPropertyInfo.Name = "gbPropertyInfo";
            this.gbPropertyInfo.Size = new Size(660, 250);
            this.gbPropertyInfo.TabIndex = 1;
            this.gbPropertyInfo.TabStop = false;
            this.gbPropertyInfo.Text = "Property Information";
            
            // lblId
            this.lblId.AutoSize = true;
            this.lblId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblId.Location = new Point(20, 35);
            this.lblId.Name = "lblId";
            this.lblId.Size = new Size(28, 19);
            this.lblId.TabIndex = 0;
            this.lblId.Text = "ID:";
            
            // lblIdValue
            this.lblIdValue.AutoSize = true;
            this.lblIdValue.Font = new Font("Segoe UI", 10F);
            this.lblIdValue.Location = new Point(180, 35);
            this.lblIdValue.Name = "lblIdValue";
            this.lblIdValue.Size = new Size(17, 19);
            this.lblIdValue.TabIndex = 1;
            this.lblIdValue.Text = "0";
            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTitle.Location = new Point(20, 65);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(42, 19);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Title:";
            
            // lblTitleValue
            this.lblTitleValue.Font = new Font("Segoe UI", 10F);
            this.lblTitleValue.Location = new Point(180, 65);
            this.lblTitleValue.Name = "lblTitleValue";
            this.lblTitleValue.Size = new Size(450, 40);
            this.lblTitleValue.TabIndex = 3;
            this.lblTitleValue.Text = "Property Title";
            
            // lblType
            this.lblType.AutoSize = true;
            this.lblType.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblType.Location = new Point(20, 110);
            this.lblType.Name = "lblType";
            this.lblType.Size = new Size(44, 19);
            this.lblType.TabIndex = 4;
            this.lblType.Text = "Type:";
            
            // lblTypeValue
            this.lblTypeValue.AutoSize = true;
            this.lblTypeValue.Font = new Font("Segoe UI", 10F);
            this.lblTypeValue.Location = new Point(180, 110);
            this.lblTypeValue.Name = "lblTypeValue";
            this.lblTypeValue.Size = new Size(73, 19);
            this.lblTypeValue.TabIndex = 5;
            this.lblTypeValue.Text = "Apartment";
            
            // lblTransaction
            this.lblTransaction.AutoSize = true;
            this.lblTransaction.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTransaction.Location = new Point(350, 110);
            this.lblTransaction.Name = "lblTransaction";
            this.lblTransaction.Size = new Size(89, 19);
            this.lblTransaction.TabIndex = 6;
            this.lblTransaction.Text = "Transaction:";
            
            // lblTransactionValue
            this.lblTransactionValue.AutoSize = true;
            this.lblTransactionValue.Font = new Font("Segoe UI", 10F);
            this.lblTransactionValue.Location = new Point(460, 110);
            this.lblTransactionValue.Name = "lblTransactionValue";
            this.lblTransactionValue.Size = new Size(35, 19);
            this.lblTransactionValue.TabIndex = 7;
            this.lblTransactionValue.Text = "Sale";
            
            // lblPrice
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblPrice.Location = new Point(20, 145);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new Size(46, 19);
            this.lblPrice.TabIndex = 8;
            this.lblPrice.Text = "Price:";
            
            // lblPriceValue
            this.lblPriceValue.AutoSize = true;
            this.lblPriceValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblPriceValue.ForeColor = Color.FromArgb(46, 204, 113);
            this.lblPriceValue.Location = new Point(180, 145);
            this.lblPriceValue.Name = "lblPriceValue";
            this.lblPriceValue.Size = new Size(50, 21);
            this.lblPriceValue.TabIndex = 9;
            this.lblPriceValue.Text = "$0.00";
            
            // lblLocation
            this.lblLocation.AutoSize = true;
            this.lblLocation.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblLocation.Location = new Point(20, 180);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new Size(70, 19);
            this.lblLocation.TabIndex = 10;
            this.lblLocation.Text = "Location:";
            
            // lblLocationValue
            this.lblLocationValue.AutoSize = true;
            this.lblLocationValue.Font = new Font("Segoe UI", 10F);
            this.lblLocationValue.Location = new Point(180, 180);
            this.lblLocationValue.Name = "lblLocationValue";
            this.lblLocationValue.Size = new Size(62, 19);
            this.lblLocationValue.TabIndex = 11;
            this.lblLocationValue.Text = "Location";
            
            // lblArea
            this.lblArea.AutoSize = true;
            this.lblArea.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblArea.Location = new Point(20, 210);
            this.lblArea.Name = "lblArea";
            this.lblArea.Size = new Size(43, 19);
            this.lblArea.TabIndex = 12;
            this.lblArea.Text = "Area:";
            
            // lblAreaValue
            this.lblAreaValue.AutoSize = true;
            this.lblAreaValue.Font = new Font("Segoe UI", 10F);
            this.lblAreaValue.Location = new Point(180, 210);
            this.lblAreaValue.Name = "lblAreaValue";
            this.lblAreaValue.Size = new Size(51, 19);
            this.lblAreaValue.TabIndex = 13;
            this.lblAreaValue.Text = "0 m²";
            
            // lblRooms
            this.lblRooms.AutoSize = true;
            this.lblRooms.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblRooms.Location = new Point(280, 210);
            this.lblRooms.Name = "lblRooms";
            this.lblRooms.Size = new Size(59, 19);
            this.lblRooms.TabIndex = 14;
            this.lblRooms.Text = "Rooms:";
            
            // lblRoomsValue
            this.lblRoomsValue.AutoSize = true;
            this.lblRoomsValue.Font = new Font("Segoe UI", 10F);
            this.lblRoomsValue.Location = new Point(360, 210);
            this.lblRoomsValue.Name = "lblRoomsValue";
            this.lblRoomsValue.Size = new Size(17, 19);
            this.lblRoomsValue.TabIndex = 15;
            this.lblRoomsValue.Text = "0";
            
            // lblBathrooms
            this.lblBathrooms.AutoSize = true;
            this.lblBathrooms.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblBathrooms.Location = new Point(450, 210);
            this.lblBathrooms.Name = "lblBathrooms";
            this.lblBathrooms.Size = new Size(84, 19);
            this.lblBathrooms.TabIndex = 16;
            this.lblBathrooms.Text = "Bathrooms:";
            
            // lblBathroomsValue
            this.lblBathroomsValue.AutoSize = true;
            this.lblBathroomsValue.Font = new Font("Segoe UI", 10F);
            this.lblBathroomsValue.Location = new Point(550, 210);
            this.lblBathroomsValue.Name = "lblBathroomsValue";
            this.lblBathroomsValue.Size = new Size(17, 19);
            this.lblBathroomsValue.TabIndex = 17;
            this.lblBathroomsValue.Text = "0";
            
            // lblDateAdded
            this.lblDateAdded.AutoSize = true;
            this.lblDateAdded.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblDateAdded.Location = new Point(350, 145);
            this.lblDateAdded.Name = "lblDateAdded";
            this.lblDateAdded.Size = new Size(90, 19);
            this.lblDateAdded.TabIndex = 18;
            this.lblDateAdded.Text = "Date Added:";
            
            // lblDateAddedValue
            this.lblDateAddedValue.AutoSize = true;
            this.lblDateAddedValue.Font = new Font("Segoe UI", 10F);
            this.lblDateAddedValue.Location = new Point(460, 145);
            this.lblDateAddedValue.Name = "lblDateAddedValue";
            this.lblDateAddedValue.Size = new Size(80, 19);
            this.lblDateAddedValue.TabIndex = 19;
            this.lblDateAddedValue.Text = "01/01/2024";
            
            // gbDescription
            this.gbDescription.Controls.Add(this.txtDescription);
            this.gbDescription.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.gbDescription.Location = new Point(20, 350);
            this.gbDescription.Name = "gbDescription";
            this.gbDescription.Size = new Size(660, 130);
            this.gbDescription.TabIndex = 2;
            this.gbDescription.TabStop = false;
            this.gbDescription.Text = "Description";
            
            // txtDescription
            this.txtDescription.BackColor = Color.White;
            this.txtDescription.Font = new Font("Segoe UI", 10F);
            this.txtDescription.Location = new Point(20, 30);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ReadOnly = true;
            this.txtDescription.ScrollBars = ScrollBars.Vertical;
            this.txtDescription.Size = new Size(620, 80);
            this.txtDescription.TabIndex = 0;
            
            // gbOwnerInfo
            this.gbOwnerInfo.Controls.Add(this.lblOwnerPhoneValue);
            this.gbOwnerInfo.Controls.Add(this.lblOwnerPhone);
            this.gbOwnerInfo.Controls.Add(this.lblOwnerNameValue);
            this.gbOwnerInfo.Controls.Add(this.lblOwnerName);
            this.gbOwnerInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.gbOwnerInfo.Location = new Point(20, 500);
            this.gbOwnerInfo.Name = "gbOwnerInfo";
            this.gbOwnerInfo.Size = new Size(660, 100);
            this.gbOwnerInfo.TabIndex = 3;
            this.gbOwnerInfo.TabStop = false;
            this.gbOwnerInfo.Text = "Owner Information";
            
            // lblOwnerName
            this.lblOwnerName.AutoSize = true;
            this.lblOwnerName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblOwnerName.Location = new Point(20, 40);
            this.lblOwnerName.Name = "lblOwnerName";
            this.lblOwnerName.Size = new Size(96, 19);
            this.lblOwnerName.TabIndex = 0;
            this.lblOwnerName.Text = "Owner Name:";
            
            // lblOwnerNameValue
            this.lblOwnerNameValue.AutoSize = true;
            this.lblOwnerNameValue.Font = new Font("Segoe UI", 10F);
            this.lblOwnerNameValue.Location = new Point(180, 40);
            this.lblOwnerNameValue.Name = "lblOwnerNameValue";
            this.lblOwnerNameValue.Size = new Size(89, 19);
            this.lblOwnerNameValue.TabIndex = 1;
            this.lblOwnerNameValue.Text = "Owner Name";
            
            // lblOwnerPhone
            this.lblOwnerPhone.AutoSize = true;
            this.lblOwnerPhone.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblOwnerPhone.Location = new Point(350, 40);
            this.lblOwnerPhone.Name = "lblOwnerPhone";
            this.lblOwnerPhone.Size = new Size(100, 19);
            this.lblOwnerPhone.TabIndex = 2;
            this.lblOwnerPhone.Text = "Owner Phone:";
            
            // lblOwnerPhoneValue
            this.lblOwnerPhoneValue.AutoSize = true;
            this.lblOwnerPhoneValue.Font = new Font("Segoe UI", 10F);
            this.lblOwnerPhoneValue.Location = new Point(470, 40);
            this.lblOwnerPhoneValue.Name = "lblOwnerPhoneValue";
            this.lblOwnerPhoneValue.Size = new Size(93, 19);
            this.lblOwnerPhoneValue.TabIndex = 3;
            this.lblOwnerPhoneValue.Text = "Owner Phone";
            
            // btnEdit
            this.btnEdit.BackColor = Color.FromArgb(52, 152, 219);
            this.btnEdit.FlatStyle = FlatStyle.Flat;
            this.btnEdit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnEdit.ForeColor = Color.White;
            this.btnEdit.Location = new Point(200, 620);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new Size(130, 40);
            this.btnEdit.TabIndex = 4;
            this.btnEdit.Text = "✏️ Edit";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new EventHandler(this.BtnEdit_Click);
            
            // btnDelete
            this.btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.Location = new Point(350, 620);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new Size(130, 40);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "🗑️ Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new EventHandler(this.BtnDelete_Click);
            
            // btnClose
            this.btnClose.BackColor = Color.FromArgb(149, 165, 166);
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.Location = new Point(500, 620);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new Size(130, 40);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "❌ Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new EventHandler(this.BtnClose_Click);
            
            // PropertyDetailsForm
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(700, 680);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.gbOwnerInfo);
            this.Controls.Add(this.gbDescription);
            this.Controls.Add(this.gbPropertyInfo);
            this.Controls.Add(this.headerPanel);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PropertyDetailsForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Property Details";
            this.Load += new EventHandler(this.PropertyDetailsForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.gbPropertyInfo.ResumeLayout(false);
            this.gbPropertyInfo.PerformLayout();
            this.gbDescription.ResumeLayout(false);
            this.gbDescription.PerformLayout();
            this.gbOwnerInfo.ResumeLayout(false);
            this.gbOwnerInfo.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
