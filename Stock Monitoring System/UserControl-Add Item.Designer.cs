namespace Stock_Monitoring_System
{
    partial class UserControl_Add_Item
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblInstruction = new System.Windows.Forms.Label();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.txtUnitCost = new System.Windows.Forms.TextBox();
            this.txtSupplierAddress = new System.Windows.Forms.TextBox();
            this.txtPlaceOfDelivery = new System.Windows.Forms.TextBox();
            this.txtItemID = new System.Windows.Forms.TextBox();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblUnitCost = new System.Windows.Forms.Label();
            this.lblItemName = new System.Windows.Forms.Label();
            this.lblItemID = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblUnit = new System.Windows.Forms.Label();
            this.lblDateOfDelivery = new System.Windows.Forms.Label();
            this.lblPlaceOfDelivery = new System.Windows.Forms.Label();
            this.lblDateOfTransaction = new System.Windows.Forms.Label();
            this.lblSupplierAddress = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.txtSupplier = new System.Windows.Forms.TextBox();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.dgItems = new System.Windows.Forms.DataGridView();
            this.btnSave = new System.Windows.Forms.Button();
            this.timerMsg = new System.Windows.Forms.Timer(this.components);
            this.lblMsg = new System.Windows.Forms.Label();
            this.progMsg = new System.Windows.Forms.ProgressBar();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dateTimeTransaction = new System.Windows.Forms.DateTimePicker();
            this.dateTimeDelivery = new System.Windows.Forms.DateTimePicker();
            this.txtTransactionNo = new System.Windows.Forms.TextBox();
            this.lblTransactionNo = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.cboDepartment = new System.Windows.Forms.ComboBox();
            this.btnModify = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).BeginInit();
            this.SuspendLayout();
            // 
            // lblInstruction
            // 
            this.lblInstruction.AutoSize = true;
            this.lblInstruction.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstruction.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblInstruction.Location = new System.Drawing.Point(4, 39);
            this.lblInstruction.Name = "lblInstruction";
            this.lblInstruction.Size = new System.Drawing.Size(335, 13);
            this.lblInstruction.TabIndex = 126;
            this.lblInstruction.Text = "Please scan barcode or type the barcode manually then press Enter...";
            // 
            // txtQty
            // 
            this.txtQty.Enabled = false;
            this.txtQty.Location = new System.Drawing.Point(434, 123);
            this.txtQty.MaxLength = 5;
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(110, 20);
            this.txtQty.TabIndex = 6;
            this.txtQty.TextChanged += new System.EventHandler(this.txtQty_TextChanged);
            this.txtQty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQty_KeyPress);
            // 
            // txtUnit
            // 
            this.txtUnit.Enabled = false;
            this.txtUnit.Location = new System.Drawing.Point(434, 98);
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Size = new System.Drawing.Size(110, 20);
            this.txtUnit.TabIndex = 5;
            // 
            // btnDelete
            // 
            this.btnDelete.Enabled = false;
            this.btnDelete.Location = new System.Drawing.Point(407, 423);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 23);
            this.btnDelete.TabIndex = 122;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // txtAmount
            // 
            this.txtAmount.Enabled = false;
            this.txtAmount.Location = new System.Drawing.Point(434, 175);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(110, 20);
            this.txtAmount.TabIndex = 8;
            // 
            // txtUnitCost
            // 
            this.txtUnitCost.Enabled = false;
            this.txtUnitCost.Location = new System.Drawing.Point(434, 150);
            this.txtUnitCost.Name = "txtUnitCost";
            this.txtUnitCost.Size = new System.Drawing.Size(110, 20);
            this.txtUnitCost.TabIndex = 7;
            // 
            // txtSupplierAddress
            // 
            this.txtSupplierAddress.Enabled = false;
            this.txtSupplierAddress.Location = new System.Drawing.Point(160, 240);
            this.txtSupplierAddress.Multiline = true;
            this.txtSupplierAddress.Name = "txtSupplierAddress";
            this.txtSupplierAddress.Size = new System.Drawing.Size(110, 49);
            this.txtSupplierAddress.TabIndex = 10;
            this.txtSupplierAddress.TextChanged += new System.EventHandler(this.txtSupplierAddress_TextChanged);
            // 
            // txtPlaceOfDelivery
            // 
            this.txtPlaceOfDelivery.Enabled = false;
            this.txtPlaceOfDelivery.Location = new System.Drawing.Point(434, 213);
            this.txtPlaceOfDelivery.Name = "txtPlaceOfDelivery";
            this.txtPlaceOfDelivery.Size = new System.Drawing.Size(110, 20);
            this.txtPlaceOfDelivery.TabIndex = 11;
            this.txtPlaceOfDelivery.TextChanged += new System.EventHandler(this.txtPlaceOfDelivery_TextChanged);
            // 
            // txtItemID
            // 
            this.txtItemID.Enabled = false;
            this.txtItemID.Location = new System.Drawing.Point(160, 98);
            this.txtItemID.Name = "txtItemID";
            this.txtItemID.Size = new System.Drawing.Size(110, 20);
            this.txtItemID.TabIndex = 2;
            // 
            // txtItemName
            // 
            this.txtItemName.Enabled = false;
            this.txtItemName.Location = new System.Drawing.Point(160, 123);
            this.txtItemName.Multiline = true;
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Size = new System.Drawing.Size(110, 20);
            this.txtItemName.TabIndex = 3;
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmount.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblAmount.Location = new System.Drawing.Point(316, 178);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(43, 13);
            this.lblAmount.TabIndex = 112;
            this.lblAmount.Text = "Amount";
            // 
            // lblUnitCost
            // 
            this.lblUnitCost.AutoSize = true;
            this.lblUnitCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnitCost.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblUnitCost.Location = new System.Drawing.Point(316, 153);
            this.lblUnitCost.Name = "lblUnitCost";
            this.lblUnitCost.Size = new System.Drawing.Size(50, 13);
            this.lblUnitCost.TabIndex = 111;
            this.lblUnitCost.Text = "Unit Cost";
            // 
            // lblItemName
            // 
            this.lblItemName.AutoSize = true;
            this.lblItemName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemName.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblItemName.Location = new System.Drawing.Point(54, 128);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(58, 13);
            this.lblItemName.TabIndex = 110;
            this.lblItemName.Text = "Item Name";
            // 
            // lblItemID
            // 
            this.lblItemID.AutoSize = true;
            this.lblItemID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemID.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblItemID.Location = new System.Drawing.Point(54, 103);
            this.lblItemID.Name = "lblItemID";
            this.lblItemID.Size = new System.Drawing.Size(41, 13);
            this.lblItemID.TabIndex = 109;
            this.lblItemID.Text = "Item ID";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantity.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblQuantity.Location = new System.Drawing.Point(316, 126);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(46, 13);
            this.lblQuantity.TabIndex = 108;
            this.lblQuantity.Text = "Quantity";
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnit.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblUnit.Location = new System.Drawing.Point(316, 101);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(26, 13);
            this.lblUnit.TabIndex = 107;
            this.lblUnit.Text = "Unit";
            // 
            // lblDateOfDelivery
            // 
            this.lblDateOfDelivery.AutoSize = true;
            this.lblDateOfDelivery.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateOfDelivery.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDateOfDelivery.Location = new System.Drawing.Point(316, 267);
            this.lblDateOfDelivery.Name = "lblDateOfDelivery";
            this.lblDateOfDelivery.Size = new System.Drawing.Size(83, 13);
            this.lblDateOfDelivery.TabIndex = 106;
            this.lblDateOfDelivery.Text = "Date of Delivery";
            // 
            // lblPlaceOfDelivery
            // 
            this.lblPlaceOfDelivery.AutoSize = true;
            this.lblPlaceOfDelivery.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlaceOfDelivery.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPlaceOfDelivery.Location = new System.Drawing.Point(316, 217);
            this.lblPlaceOfDelivery.Name = "lblPlaceOfDelivery";
            this.lblPlaceOfDelivery.Size = new System.Drawing.Size(87, 13);
            this.lblPlaceOfDelivery.TabIndex = 105;
            this.lblPlaceOfDelivery.Text = "Place of Delivery";
            // 
            // lblDateOfTransaction
            // 
            this.lblDateOfTransaction.AutoSize = true;
            this.lblDateOfTransaction.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateOfTransaction.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDateOfTransaction.Location = new System.Drawing.Point(316, 242);
            this.lblDateOfTransaction.Name = "lblDateOfTransaction";
            this.lblDateOfTransaction.Size = new System.Drawing.Size(101, 13);
            this.lblDateOfTransaction.TabIndex = 104;
            this.lblDateOfTransaction.Text = "Date of Transaction";
            // 
            // lblSupplierAddress
            // 
            this.lblSupplierAddress.AutoSize = true;
            this.lblSupplierAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierAddress.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSupplierAddress.Location = new System.Drawing.Point(54, 245);
            this.lblSupplierAddress.Name = "lblSupplierAddress";
            this.lblSupplierAddress.Size = new System.Drawing.Size(93, 13);
            this.lblSupplierAddress.TabIndex = 103;
            this.lblSupplierAddress.Text = "Supplier\'s Address";
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplier.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSupplier.Location = new System.Drawing.Point(54, 220);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(45, 13);
            this.lblSupplier.TabIndex = 102;
            this.lblSupplier.Text = "Supplier";
            // 
            // txtSupplier
            // 
            this.txtSupplier.Enabled = false;
            this.txtSupplier.Location = new System.Drawing.Point(160, 215);
            this.txtSupplier.Name = "txtSupplier";
            this.txtSupplier.Size = new System.Drawing.Size(110, 20);
            this.txtSupplier.TabIndex = 9;
            this.txtSupplier.TextChanged += new System.EventHandler(this.txtSupplier_TextChanged);
            // 
            // txtBarcode
            // 
            this.txtBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBarcode.Location = new System.Drawing.Point(4, 55);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Size = new System.Drawing.Size(630, 29);
            this.txtBarcode.TabIndex = 1;
            this.txtBarcode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);
            // 
            // dgItems
            // 
            this.dgItems.AllowUserToAddRows = false;
            this.dgItems.AllowUserToDeleteRows = false;
            this.dgItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgItems.Enabled = false;
            this.dgItems.Location = new System.Drawing.Point(2, 297);
            this.dgItems.Name = "dgItems";
            this.dgItems.ReadOnly = true;
            this.dgItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgItems.Size = new System.Drawing.Size(631, 121);
            this.dgItems.TabIndex = 98;
            this.dgItems.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgItems_RowsAdded);
            this.dgItems.Click += new System.EventHandler(this.dgItems_Click);
            // 
            // btnSave
            // 
            this.btnSave.Enabled = false;
            this.btnSave.Location = new System.Drawing.Point(523, 423);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 23);
            this.btnSave.TabIndex = 123;
            this.btnSave.Text = "&Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // timerMsg
            // 
            this.timerMsg.Interval = 50;
            this.timerMsg.Tick += new System.EventHandler(this.timerMsg_Tick);
            // 
            // lblMsg
            // 
            this.lblMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMsg.ForeColor = System.Drawing.Color.LightCoral;
            this.lblMsg.Location = new System.Drawing.Point(3, 428);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(271, 13);
            this.lblMsg.TabIndex = 128;
            // 
            // progMsg
            // 
            this.progMsg.Location = new System.Drawing.Point(4, 395);
            this.progMsg.Name = "progMsg";
            this.progMsg.Size = new System.Drawing.Size(399, 23);
            this.progMsg.TabIndex = 127;
            // 
            // btnAdd
            // 
            this.btnAdd.Enabled = false;
            this.btnAdd.Location = new System.Drawing.Point(562, 238);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(54, 23);
            this.btnAdd.TabIndex = 14;
            this.btnAdd.Text = "&Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dateTimeTransaction
            // 
            this.dateTimeTransaction.Enabled = false;
            this.dateTimeTransaction.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimeTransaction.Location = new System.Drawing.Point(434, 237);
            this.dateTimeTransaction.MinDate = new System.DateTime(2010, 1, 1, 0, 0, 0, 0);
            this.dateTimeTransaction.Name = "dateTimeTransaction";
            this.dateTimeTransaction.Size = new System.Drawing.Size(110, 20);
            this.dateTimeTransaction.TabIndex = 12;
            // 
            // dateTimeDelivery
            // 
            this.dateTimeDelivery.Enabled = false;
            this.dateTimeDelivery.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimeDelivery.Location = new System.Drawing.Point(434, 262);
            this.dateTimeDelivery.MinDate = new System.DateTime(2010, 1, 1, 0, 0, 0, 0);
            this.dateTimeDelivery.Name = "dateTimeDelivery";
            this.dateTimeDelivery.Size = new System.Drawing.Size(110, 20);
            this.dateTimeDelivery.TabIndex = 13;
            // 
            // txtTransactionNo
            // 
            this.txtTransactionNo.Enabled = false;
            this.txtTransactionNo.Location = new System.Drawing.Point(591, 3);
            this.txtTransactionNo.Name = "txtTransactionNo";
            this.txtTransactionNo.Size = new System.Drawing.Size(43, 20);
            this.txtTransactionNo.TabIndex = 129;
            // 
            // lblTransactionNo
            // 
            this.lblTransactionNo.AutoSize = true;
            this.lblTransactionNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTransactionNo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTransactionNo.Location = new System.Drawing.Point(502, 6);
            this.lblTransactionNo.Name = "lblTransactionNo";
            this.lblTransactionNo.Size = new System.Drawing.Size(83, 13);
            this.lblTransactionNo.TabIndex = 130;
            this.lblTransactionNo.Text = "Transaction No.";
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartment.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDepartment.Location = new System.Drawing.Point(54, 157);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(62, 13);
            this.lblDepartment.TabIndex = 131;
            this.lblDepartment.Text = "Department";
            // 
            // cboDepartment
            // 
            this.cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartment.Enabled = false;
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.Location = new System.Drawing.Point(160, 149);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(110, 21);
            this.cboDepartment.TabIndex = 4;
            // 
            // btnModify
            // 
            this.btnModify.Enabled = false;
            this.btnModify.Location = new System.Drawing.Point(562, 263);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(54, 23);
            this.btnModify.TabIndex = 132;
            this.btnModify.Text = "&Modify";
            this.btnModify.UseVisualStyleBackColor = true;
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(562, 263);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(54, 23);
            this.btnUpdate.TabIndex = 133;
            this.btnUpdate.Text = "&Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Visible = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // UserControl_Add_Item
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnModify);
            this.Controls.Add(this.cboDepartment);
            this.Controls.Add(this.lblDepartment);
            this.Controls.Add(this.txtTransactionNo);
            this.Controls.Add(this.lblTransactionNo);
            this.Controls.Add(this.dateTimeDelivery);
            this.Controls.Add(this.dateTimeTransaction);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lblMsg);
            this.Controls.Add(this.lblInstruction);
            this.Controls.Add(this.txtQty);
            this.Controls.Add(this.txtUnit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.txtUnitCost);
            this.Controls.Add(this.txtSupplierAddress);
            this.Controls.Add(this.txtPlaceOfDelivery);
            this.Controls.Add(this.txtItemID);
            this.Controls.Add(this.txtItemName);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.lblUnitCost);
            this.Controls.Add(this.lblItemName);
            this.Controls.Add(this.lblItemID);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.lblUnit);
            this.Controls.Add(this.lblDateOfDelivery);
            this.Controls.Add(this.lblPlaceOfDelivery);
            this.Controls.Add(this.lblDateOfTransaction);
            this.Controls.Add(this.lblSupplierAddress);
            this.Controls.Add(this.lblSupplier);
            this.Controls.Add(this.txtSupplier);
            this.Controls.Add(this.txtBarcode);
            this.Controls.Add(this.dgItems);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.progMsg);
            this.Name = "UserControl_Add_Item";
            this.Size = new System.Drawing.Size(834, 634);
            this.Load += new System.EventHandler(this.UserControl_Add_Item_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInstruction;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.TextBox txtUnit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.TextBox txtUnitCost;
        private System.Windows.Forms.TextBox txtSupplierAddress;
        private System.Windows.Forms.TextBox txtPlaceOfDelivery;
        private System.Windows.Forms.TextBox txtItemID;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblUnitCost;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.Label lblItemID;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.Label lblDateOfDelivery;
        private System.Windows.Forms.Label lblPlaceOfDelivery;
        private System.Windows.Forms.Label lblDateOfTransaction;
        private System.Windows.Forms.Label lblSupplierAddress;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.TextBox txtSupplier;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.DataGridView dgItems;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Timer timerMsg;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.ProgressBar progMsg;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DateTimePicker dateTimeTransaction;
        private System.Windows.Forms.DateTimePicker dateTimeDelivery;
        private System.Windows.Forms.TextBox txtTransactionNo;
        private System.Windows.Forms.Label lblTransactionNo;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.ComboBox cboDepartment;
        private System.Windows.Forms.Button btnModify;
        private System.Windows.Forms.Button btnUpdate;
    }
}
