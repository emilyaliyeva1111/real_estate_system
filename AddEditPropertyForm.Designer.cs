namespace EvEmlak
{
    partial class AddEditPropertyForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblType;
        private ComboBox cmbType;
        private Label lblTransaction;
        private ComboBox cmbTransaction;
        private Label lblPrice;
        private NumericUpDown nudPrice;
        private Label lblLocation;
        private TextBox txtLocation;
        private Label lblArea;
        private NumericUpDown nudArea;
        private Label lblRooms;
        private NumericUpDown nudRooms;
        private Label lblBathrooms;
        private NumericUpDown nudBathrooms;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblOwnerName;
        private TextBox txtOwnerName;
        private Label lblOwnerPhone;
        private TextBox txtOwnerPhone;
        private Button btnSave;
        private Button btnCancel;
        private Panel headerPanel;
        private Label lblFormTitle;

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
            this.lblTitle = new Label();
            this.txtTitle = new TextBox();
            this.lblType = new Label();
            this.cmbType = new ComboBox();
            this.lblTransaction = new Label();
            this.cmbTransaction = new ComboBox();
            this.lblPrice = new Label();
            this.nudPrice = new NumericUpDown();
            this.lblLocation = new Label();
            this.txtLocation = new TextBox();
            this.lblArea = new Label();
            this.nudArea = new NumericUpDown();
            this.lblRooms = new Label();
            this.nudRooms = new NumericUpDown();
            this.lblBathrooms = new Label();
            this.nudBathrooms = new NumericUpDown();
            this.lblDescription = new Label();
            this.txtDescription = new TextBox();
            this.lblOwnerName = new Label();
            this.txtOwnerName = new TextBox();
            this.lblOwnerPhone = new Label();
            this.txtOwnerPhone = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRooms)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBathrooms)).BeginInit();
            this.SuspendLayout();
            
            // headerPanel
            this.headerPanel.BackColor = Color.FromArgb(41, 128, 185);
            this.headerPanel.Controls.Add(this.lblFormTitle);
            this.headerPanel.Dock = DockStyle.Top;
            this.headerPanel.Location = new Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new Size(600, 60);
            this.headerPanel.TabIndex = 0;
            
            // lblFormTitle
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblFormTitle.ForeColor = Color.White;
            this.lblFormTitle.Location = new Point(20, 15);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new Size(200, 32);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Add Property";
            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 10F);
            this.lblTitle.Location = new Point(30, 80);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(38, 19);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Title:";
            
            // txtTitle
            this.txtTitle.Font = new Font("Segoe UI", 10F);
            this.txtTitle.Location = new Point(180, 77);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new Size(380, 25);
            this.txtTitle.TabIndex = 2;
            
            // lblType
            this.lblType.AutoSize = true;
            this.lblType.Font = new Font("Segoe UI", 10F);
            this.lblType.Location = new Point(30, 120);
            this.lblType.Name = "lblType";
            this.lblType.Size = new Size(96, 19);
            this.lblType.TabIndex = 3;
            this.lblType.Text = "Property Type:";
            
            // cmbType
            this.cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbType.Font = new Font("Segoe UI", 10F);
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Location = new Point(180, 117);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new Size(180, 25);
            this.cmbType.TabIndex = 4;
            
            // lblTransaction
            this.lblTransaction.AutoSize = true;
            this.lblTransaction.Font = new Font("Segoe UI", 10F);
            this.lblTransaction.Location = new Point(30, 160);
            this.lblTransaction.Name = "lblTransaction";
            this.lblTransaction.Size = new Size(84, 19);
            this.lblTransaction.TabIndex = 5;
            this.lblTransaction.Text = "Transaction:";
            
            // cmbTransaction
            this.cmbTransaction.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTransaction.Font = new Font("Segoe UI", 10F);
            this.cmbTransaction.FormattingEnabled = true;
            this.cmbTransaction.Location = new Point(180, 157);
            this.cmbTransaction.Name = "cmbTransaction";
            this.cmbTransaction.Size = new Size(180, 25);
            this.cmbTransaction.TabIndex = 6;
            
            // lblPrice
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new Font("Segoe UI", 10F);
            this.lblPrice.Location = new Point(30, 200);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new Size(41, 19);
            this.lblPrice.TabIndex = 7;
            this.lblPrice.Text = "Price:";
            
            // nudPrice
            this.nudPrice.DecimalPlaces = 2;
            this.nudPrice.Font = new Font("Segoe UI", 10F);
            this.nudPrice.Location = new Point(180, 197);
            this.nudPrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this.nudPrice.Name = "nudPrice";
            this.nudPrice.Size = new Size(180, 25);
            this.nudPrice.TabIndex = 8;
            this.nudPrice.ThousandsSeparator = true;
            
            // lblLocation
            this.lblLocation.AutoSize = true;
            this.lblLocation.Font = new Font("Segoe UI", 10F);
            this.lblLocation.Location = new Point(30, 240);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new Size(65, 19);
            this.lblLocation.TabIndex = 9;
            this.lblLocation.Text = "Location:";
            
            // txtLocation
            this.txtLocation.Font = new Font("Segoe UI", 10F);
            this.txtLocation.Location = new Point(180, 237);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new Size(380, 25);
            this.txtLocation.TabIndex = 10;
            
            // lblArea
            this.lblArea.AutoSize = true;
            this.lblArea.Font = new Font("Segoe UI", 10F);
            this.lblArea.Location = new Point(30, 280);
            this.lblArea.Name = "lblArea";
            this.lblArea.Size = new Size(77, 19);
            this.lblArea.TabIndex = 11;
            this.lblArea.Text = "Area (m²):";
            
            // nudArea
            this.nudArea.Font = new Font("Segoe UI", 10F);
            this.nudArea.Location = new Point(180, 277);
            this.nudArea.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudArea.Name = "nudArea";
            this.nudArea.Size = new Size(120, 25);
            this.nudArea.TabIndex = 12;
            
            // lblRooms
            this.lblRooms.AutoSize = true;
            this.lblRooms.Font = new Font("Segoe UI", 10F);
            this.lblRooms.Location = new Point(30, 320);
            this.lblRooms.Name = "lblRooms";
            this.lblRooms.Size = new Size(55, 19);
            this.lblRooms.TabIndex = 13;
            this.lblRooms.Text = "Rooms:";
            
            // nudRooms
            this.nudRooms.Font = new Font("Segoe UI", 10F);
            this.nudRooms.Location = new Point(180, 317);
            this.nudRooms.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.nudRooms.Name = "nudRooms";
            this.nudRooms.Size = new Size(120, 25);
            this.nudRooms.TabIndex = 14;
            
            // lblBathrooms
            this.lblBathrooms.AutoSize = true;
            this.lblBathrooms.Font = new Font("Segoe UI", 10F);
            this.lblBathrooms.Location = new Point(30, 360);
            this.lblBathrooms.Name = "lblBathrooms";
            this.lblBathrooms.Size = new Size(80, 19);
            this.lblBathrooms.TabIndex = 15;
            this.lblBathrooms.Text = "Bathrooms:";
            
            // nudBathrooms
            this.nudBathrooms.Font = new Font("Segoe UI", 10F);
            this.nudBathrooms.Location = new Point(180, 357);
            this.nudBathrooms.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.nudBathrooms.Name = "nudBathrooms";
            this.nudBathrooms.Size = new Size(120, 25);
            this.nudBathrooms.TabIndex = 16;
            
            // lblDescription
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new Font("Segoe UI", 10F);
            this.lblDescription.Location = new Point(30, 400);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new Size(82, 19);
            this.lblDescription.TabIndex = 17;
            this.lblDescription.Text = "Description:";
            
            // txtDescription
            this.txtDescription.Font = new Font("Segoe UI", 10F);
            this.txtDescription.Location = new Point(180, 397);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = ScrollBars.Vertical;
            this.txtDescription.Size = new Size(380, 80);
            this.txtDescription.TabIndex = 18;
            
            // lblOwnerName
            this.lblOwnerName.AutoSize = true;
            this.lblOwnerName.Font = new Font("Segoe UI", 10F);
            this.lblOwnerName.Location = new Point(30, 500);
            this.lblOwnerName.Name = "lblOwnerName";
            this.lblOwnerName.Size = new Size(92, 19);
            this.lblOwnerName.TabIndex = 19;
            this.lblOwnerName.Text = "Owner Name:";
            
            // txtOwnerName
            this.txtOwnerName.Font = new Font("Segoe UI", 10F);
            this.txtOwnerName.Location = new Point(180, 497);
            this.txtOwnerName.Name = "txtOwnerName";
            this.txtOwnerName.Size = new Size(380, 25);
            this.txtOwnerName.TabIndex = 20;
            
            // lblOwnerPhone
            this.lblOwnerPhone.AutoSize = true;
            this.lblOwnerPhone.Font = new Font("Segoe UI", 10F);
            this.lblOwnerPhone.Location = new Point(30, 540);
            this.lblOwnerPhone.Name = "lblOwnerPhone";
            this.lblOwnerPhone.Size = new Size(96, 19);
            this.lblOwnerPhone.TabIndex = 21;
            this.lblOwnerPhone.Text = "Owner Phone:";
            
            // txtOwnerPhone
            this.txtOwnerPhone.Font = new Font("Segoe UI", 10F);
            this.txtOwnerPhone.Location = new Point(180, 537);
            this.txtOwnerPhone.Name = "txtOwnerPhone";
            this.txtOwnerPhone.Size = new Size(380, 25);
            this.txtOwnerPhone.TabIndex = 22;
            
            // btnSave
            this.btnSave.BackColor = Color.FromArgb(46, 204, 113);
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.Location = new Point(320, 590);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(120, 40);
            this.btnSave.TabIndex = 23;
            this.btnSave.Text = "💾 Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new EventHandler(this.BtnSave_Click);
            
            // btnCancel
            this.btnCancel.BackColor = Color.FromArgb(149, 165, 166);
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.Location = new Point(460, 590);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(120, 40);
            this.btnCancel.TabIndex = 24;
            this.btnCancel.Text = "❌ Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new EventHandler(this.BtnCancel_Click);
            
            // AddEditPropertyForm
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(600, 650);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtOwnerPhone);
            this.Controls.Add(this.lblOwnerPhone);
            this.Controls.Add(this.txtOwnerName);
            this.Controls.Add(this.lblOwnerName);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.nudBathrooms);
            this.Controls.Add(this.lblBathrooms);
            this.Controls.Add(this.nudRooms);
            this.Controls.Add(this.lblRooms);
            this.Controls.Add(this.nudArea);
            this.Controls.Add(this.lblArea);
            this.Controls.Add(this.txtLocation);
            this.Controls.Add(this.lblLocation);
            this.Controls.Add(this.nudPrice);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.cmbTransaction);
            this.Controls.Add(this.lblTransaction);
            this.Controls.Add(this.cmbType);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.headerPanel);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddEditPropertyForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Property Form";
            this.Load += new EventHandler(this.AddEditPropertyForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRooms)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBathrooms)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
