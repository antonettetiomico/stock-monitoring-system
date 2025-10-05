namespace Stock_Monitoring_System
{
    partial class UserControl_View_Items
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblSearchInstructions = new System.Windows.Forms.Label();
            this.grpItemInformation = new System.Windows.Forms.GroupBox();
            this.btnReprint = new System.Windows.Forms.Button();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.txtReceivedBy = new System.Windows.Forms.TextBox();
            this.lblReceivedBy = new System.Windows.Forms.Label();
            this.txtMovedBy = new System.Windows.Forms.TextBox();
            this.lblMovedBy = new System.Windows.Forms.Label();
            this.txtDateMoved = new System.Windows.Forms.TextBox();
            this.lblDateMoved = new System.Windows.Forms.Label();
            this.txtPrintStatus = new System.Windows.Forms.TextBox();
            this.lblPrintStatus = new System.Windows.Forms.Label();
            this.txtDateReceived = new System.Windows.Forms.TextBox();
            this.lblDateReceived = new System.Windows.Forms.Label();
            this.txtSupplier = new System.Windows.Forms.TextBox();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.txtSupplierAddress = new System.Windows.Forms.TextBox();
            this.lblSupplierAddress = new System.Windows.Forms.Label();
            this.txtPONo = new System.Windows.Forms.TextBox();
            this.lblPONo = new System.Windows.Forms.Label();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.txtItemID = new System.Windows.Forms.TextBox();
            this.lblItemID = new System.Windows.Forms.Label();
            this.txtUnitCost = new System.Windows.Forms.TextBox();
            this.lblUnitCost = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.PictureBox();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtItemDescription = new System.Windows.Forms.TextBox();
            this.lblItemDescription = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgItems = new System.Windows.Forms.DataGridView();
            this.cboSearchCategory = new System.Windows.Forms.ComboBox();
            this.lblSearchCategory = new System.Windows.Forms.Label();
            this.lblInstructions = new System.Windows.Forms.Label();
            this.timerMsg = new System.Windows.Forms.Timer(this.components);
            this.progMsg = new System.Windows.Forms.ProgressBar();
            this.grpSummaryReport = new System.Windows.Forms.GroupBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.lblTo = new System.Windows.Forms.Label();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dateTimeTo = new System.Windows.Forms.DateTimePicker();
            this.dateTimeFrom = new System.Windows.Forms.DateTimePicker();
            this.lblDepartmentSummary = new System.Windows.Forms.Label();
            this.cboDepartment = new System.Windows.Forms.ComboBox();
            this.grpItemInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).BeginInit();
            this.grpSummaryReport.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblSearchInstructions
            // 
            this.lblSearchInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchInstructions.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSearchInstructions.Location = new System.Drawing.Point(35, 45);
            this.lblSearchInstructions.Name = "lblSearchInstructions";
            this.lblSearchInstructions.Size = new System.Drawing.Size(572, 16);
            this.lblSearchInstructions.TabIndex = 179;
            // 
            // grpItemInformation
            // 
            this.grpItemInformation.Controls.Add(this.btnReprint);
            this.grpItemInformation.Controls.Add(this.txtStatus);
            this.grpItemInformation.Controls.Add(this.txtReceivedBy);
            this.grpItemInformation.Controls.Add(this.lblReceivedBy);
            this.grpItemInformation.Controls.Add(this.txtMovedBy);
            this.grpItemInformation.Controls.Add(this.lblMovedBy);
            this.grpItemInformation.Controls.Add(this.txtDateMoved);
            this.grpItemInformation.Controls.Add(this.lblDateMoved);
            this.grpItemInformation.Controls.Add(this.txtPrintStatus);
            this.grpItemInformation.Controls.Add(this.lblPrintStatus);
            this.grpItemInformation.Controls.Add(this.txtDateReceived);
            this.grpItemInformation.Controls.Add(this.lblDateReceived);
            this.grpItemInformation.Controls.Add(this.txtSupplier);
            this.grpItemInformation.Controls.Add(this.lblSupplier);
            this.grpItemInformation.Controls.Add(this.txtSupplierAddress);
            this.grpItemInformation.Controls.Add(this.lblSupplierAddress);
            this.grpItemInformation.Controls.Add(this.txtPONo);
            this.grpItemInformation.Controls.Add(this.lblPONo);
            this.grpItemInformation.Controls.Add(this.txtDepartment);
            this.grpItemInformation.Controls.Add(this.lblDepartment);
            this.grpItemInformation.Controls.Add(this.txtItemID);
            this.grpItemInformation.Controls.Add(this.lblItemID);
            this.grpItemInformation.Controls.Add(this.txtUnitCost);
            this.grpItemInformation.Controls.Add(this.lblUnitCost);
            this.grpItemInformation.Controls.Add(this.btnClose);
            this.grpItemInformation.Controls.Add(this.txtUnit);
            this.grpItemInformation.Controls.Add(this.label3);
            this.grpItemInformation.Controls.Add(this.txtItemDescription);
            this.grpItemInformation.Controls.Add(this.lblItemDescription);
            this.grpItemInformation.Controls.Add(this.lblStatus);
            this.grpItemInformation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpItemInformation.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.grpItemInformation.Location = new System.Drawing.Point(38, 139);
            this.grpItemInformation.Name = "grpItemInformation";
            this.grpItemInformation.Size = new System.Drawing.Size(761, 284);
            this.grpItemInformation.TabIndex = 178;
            this.grpItemInformation.TabStop = false;
            this.grpItemInformation.Visible = false;
            // 
            // btnReprint
            // 
            this.btnReprint.Enabled = false;
            this.btnReprint.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnReprint.Location = new System.Drawing.Point(303, 236);
            this.btnReprint.Name = "btnReprint";
            this.btnReprint.Size = new System.Drawing.Size(75, 23);
            this.btnReprint.TabIndex = 215;
            this.btnReprint.Text = "&Reprint";
            this.btnReprint.UseVisualStyleBackColor = true;
            this.btnReprint.Click += new System.EventHandler(this.btnReprint_Click);
            // 
            // txtStatus
            // 
            this.txtStatus.Enabled = false;
            this.txtStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStatus.Location = new System.Drawing.Point(142, 204);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.Size = new System.Drawing.Size(155, 24);
            this.txtStatus.TabIndex = 214;
            this.txtStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtReceivedBy
            // 
            this.txtReceivedBy.Enabled = false;
            this.txtReceivedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReceivedBy.Location = new System.Drawing.Point(519, 234);
            this.txtReceivedBy.Name = "txtReceivedBy";
            this.txtReceivedBy.Size = new System.Drawing.Size(223, 24);
            this.txtReceivedBy.TabIndex = 213;
            this.txtReceivedBy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblReceivedBy
            // 
            this.lblReceivedBy.AutoSize = true;
            this.lblReceivedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceivedBy.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblReceivedBy.Location = new System.Drawing.Point(393, 239);
            this.lblReceivedBy.Name = "lblReceivedBy";
            this.lblReceivedBy.Size = new System.Drawing.Size(86, 16);
            this.lblReceivedBy.TabIndex = 212;
            this.lblReceivedBy.Text = "Received By";
            // 
            // txtMovedBy
            // 
            this.txtMovedBy.Enabled = false;
            this.txtMovedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMovedBy.Location = new System.Drawing.Point(519, 203);
            this.txtMovedBy.Name = "txtMovedBy";
            this.txtMovedBy.Size = new System.Drawing.Size(223, 24);
            this.txtMovedBy.TabIndex = 209;
            this.txtMovedBy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblMovedBy
            // 
            this.lblMovedBy.AutoSize = true;
            this.lblMovedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMovedBy.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblMovedBy.Location = new System.Drawing.Point(393, 208);
            this.lblMovedBy.Name = "lblMovedBy";
            this.lblMovedBy.Size = new System.Drawing.Size(69, 16);
            this.lblMovedBy.TabIndex = 208;
            this.lblMovedBy.Text = "Moved By";
            // 
            // txtDateMoved
            // 
            this.txtDateMoved.Enabled = false;
            this.txtDateMoved.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDateMoved.Location = new System.Drawing.Point(519, 171);
            this.txtDateMoved.Name = "txtDateMoved";
            this.txtDateMoved.Size = new System.Drawing.Size(155, 24);
            this.txtDateMoved.TabIndex = 207;
            this.txtDateMoved.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblDateMoved
            // 
            this.lblDateMoved.AutoSize = true;
            this.lblDateMoved.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateMoved.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDateMoved.Location = new System.Drawing.Point(393, 176);
            this.lblDateMoved.Name = "lblDateMoved";
            this.lblDateMoved.Size = new System.Drawing.Size(82, 16);
            this.lblDateMoved.TabIndex = 206;
            this.lblDateMoved.Text = "Date Moved";
            // 
            // txtPrintStatus
            // 
            this.txtPrintStatus.Enabled = false;
            this.txtPrintStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrintStatus.Location = new System.Drawing.Point(142, 234);
            this.txtPrintStatus.Name = "txtPrintStatus";
            this.txtPrintStatus.Size = new System.Drawing.Size(155, 24);
            this.txtPrintStatus.TabIndex = 205;
            this.txtPrintStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblPrintStatus
            // 
            this.lblPrintStatus.AutoSize = true;
            this.lblPrintStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrintStatus.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPrintStatus.Location = new System.Drawing.Point(16, 239);
            this.lblPrintStatus.Name = "lblPrintStatus";
            this.lblPrintStatus.Size = new System.Drawing.Size(74, 16);
            this.lblPrintStatus.TabIndex = 204;
            this.lblPrintStatus.Text = "Print Status";
            // 
            // txtDateReceived
            // 
            this.txtDateReceived.Enabled = false;
            this.txtDateReceived.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDateReceived.Location = new System.Drawing.Point(519, 141);
            this.txtDateReceived.Name = "txtDateReceived";
            this.txtDateReceived.Size = new System.Drawing.Size(155, 24);
            this.txtDateReceived.TabIndex = 203;
            this.txtDateReceived.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblDateReceived
            // 
            this.lblDateReceived.AutoSize = true;
            this.lblDateReceived.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateReceived.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDateReceived.Location = new System.Drawing.Point(393, 146);
            this.lblDateReceived.Name = "lblDateReceived";
            this.lblDateReceived.Size = new System.Drawing.Size(99, 16);
            this.lblDateReceived.TabIndex = 202;
            this.lblDateReceived.Text = "Date Received";
            // 
            // txtSupplier
            // 
            this.txtSupplier.Enabled = false;
            this.txtSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplier.Location = new System.Drawing.Point(519, 51);
            this.txtSupplier.Name = "txtSupplier";
            this.txtSupplier.Size = new System.Drawing.Size(223, 24);
            this.txtSupplier.TabIndex = 201;
            this.txtSupplier.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplier.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSupplier.Location = new System.Drawing.Point(393, 56);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(98, 16);
            this.lblSupplier.TabIndex = 200;
            this.lblSupplier.Text = "Supplier Name";
            // 
            // txtSupplierAddress
            // 
            this.txtSupplierAddress.Enabled = false;
            this.txtSupplierAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierAddress.Location = new System.Drawing.Point(519, 81);
            this.txtSupplierAddress.Multiline = true;
            this.txtSupplierAddress.Name = "txtSupplierAddress";
            this.txtSupplierAddress.Size = new System.Drawing.Size(223, 54);
            this.txtSupplierAddress.TabIndex = 198;
            // 
            // lblSupplierAddress
            // 
            this.lblSupplierAddress.AutoSize = true;
            this.lblSupplierAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierAddress.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSupplierAddress.Location = new System.Drawing.Point(393, 86);
            this.lblSupplierAddress.Name = "lblSupplierAddress";
            this.lblSupplierAddress.Size = new System.Drawing.Size(112, 16);
            this.lblSupplierAddress.TabIndex = 199;
            this.lblSupplierAddress.Text = "Supplier Address";
            // 
            // txtPONo
            // 
            this.txtPONo.Enabled = false;
            this.txtPONo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPONo.Location = new System.Drawing.Point(519, 21);
            this.txtPONo.Name = "txtPONo";
            this.txtPONo.Size = new System.Drawing.Size(76, 24);
            this.txtPONo.TabIndex = 196;
            this.txtPONo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblPONo
            // 
            this.lblPONo.AutoSize = true;
            this.lblPONo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPONo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPONo.Location = new System.Drawing.Point(393, 26);
            this.lblPONo.Name = "lblPONo";
            this.lblPONo.Size = new System.Drawing.Size(57, 16);
            this.lblPONo.TabIndex = 197;
            this.lblPONo.Text = "P.O. No.";
            // 
            // txtDepartment
            // 
            this.txtDepartment.Enabled = false;
            this.txtDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDepartment.Location = new System.Drawing.Point(142, 51);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(223, 24);
            this.txtDepartment.TabIndex = 195;
            this.txtDepartment.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartment.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDepartment.Location = new System.Drawing.Point(16, 56);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(78, 16);
            this.lblDepartment.TabIndex = 194;
            this.lblDepartment.Text = "Department";
            // 
            // txtItemID
            // 
            this.txtItemID.Enabled = false;
            this.txtItemID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemID.Location = new System.Drawing.Point(142, 21);
            this.txtItemID.Name = "txtItemID";
            this.txtItemID.Size = new System.Drawing.Size(155, 24);
            this.txtItemID.TabIndex = 193;
            this.txtItemID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblItemID
            // 
            this.lblItemID.AutoSize = true;
            this.lblItemID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemID.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblItemID.Location = new System.Drawing.Point(16, 26);
            this.lblItemID.Name = "lblItemID";
            this.lblItemID.Size = new System.Drawing.Size(49, 16);
            this.lblItemID.TabIndex = 192;
            this.lblItemID.Text = "Item ID";
            // 
            // txtUnitCost
            // 
            this.txtUnitCost.Enabled = false;
            this.txtUnitCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUnitCost.Location = new System.Drawing.Point(142, 171);
            this.txtUnitCost.Name = "txtUnitCost";
            this.txtUnitCost.Size = new System.Drawing.Size(76, 24);
            this.txtUnitCost.TabIndex = 189;
            this.txtUnitCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblUnitCost
            // 
            this.lblUnitCost.AutoSize = true;
            this.lblUnitCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnitCost.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblUnitCost.Location = new System.Drawing.Point(16, 176);
            this.lblUnitCost.Name = "lblUnitCost";
            this.lblUnitCost.Size = new System.Drawing.Size(61, 16);
            this.lblUnitCost.TabIndex = 190;
            this.lblUnitCost.Text = "Unit Cost";
            // 
            // btnClose
            // 
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Image = global::Stock_Monitoring_System.Properties.Resources.Cancel_96px;
            this.btnClose.Location = new System.Drawing.Point(733, -2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(33, 28);
            this.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnClose.TabIndex = 188;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // txtUnit
            // 
            this.txtUnit.Enabled = false;
            this.txtUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUnit.Location = new System.Drawing.Point(142, 141);
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Size = new System.Drawing.Size(76, 24);
            this.txtUnit.TabIndex = 183;
            this.txtUnit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(16, 146);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 16);
            this.label3.TabIndex = 185;
            this.label3.Text = "Unit";
            // 
            // txtItemDescription
            // 
            this.txtItemDescription.Enabled = false;
            this.txtItemDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemDescription.Location = new System.Drawing.Point(142, 81);
            this.txtItemDescription.Multiline = true;
            this.txtItemDescription.Name = "txtItemDescription";
            this.txtItemDescription.Size = new System.Drawing.Size(223, 54);
            this.txtItemDescription.TabIndex = 176;
            // 
            // lblItemDescription
            // 
            this.lblItemDescription.AutoSize = true;
            this.lblItemDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemDescription.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblItemDescription.Location = new System.Drawing.Point(16, 86);
            this.lblItemDescription.Name = "lblItemDescription";
            this.lblItemDescription.Size = new System.Drawing.Size(104, 16);
            this.lblItemDescription.TabIndex = 177;
            this.lblItemDescription.Text = "Item Description";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblStatus.Location = new System.Drawing.Point(16, 207);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(45, 16);
            this.lblStatus.TabIndex = 178;
            this.lblStatus.Text = "Status";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(38, 64);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(572, 24);
            this.txtSearch.TabIndex = 176;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.Enter += new System.EventHandler(this.txtSearch_Enter);
            // 
            // dgItems
            // 
            this.dgItems.AllowUserToAddRows = false;
            this.dgItems.AllowUserToDeleteRows = false;
            this.dgItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgItems.Location = new System.Drawing.Point(38, 95);
            this.dgItems.MultiSelect = false;
            this.dgItems.Name = "dgItems";
            this.dgItems.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgItems.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgItems.RowHeadersVisible = false;
            this.dgItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgItems.Size = new System.Drawing.Size(761, 388);
            this.dgItems.TabIndex = 177;
            this.dgItems.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgItems_CellDoubleClick);
            // 
            // cboSearchCategory
            // 
            this.cboSearchCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSearchCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSearchCategory.FormattingEnabled = true;
            this.cboSearchCategory.Items.AddRange(new object[] {
            "Department",
            "Item ID",
            "Item Description",
            "Status"});
            this.cboSearchCategory.Location = new System.Drawing.Point(616, 63);
            this.cboSearchCategory.Name = "cboSearchCategory";
            this.cboSearchCategory.Size = new System.Drawing.Size(183, 26);
            this.cboSearchCategory.TabIndex = 188;
            this.cboSearchCategory.SelectedIndexChanged += new System.EventHandler(this.cboSearchCategory_SelectedIndexChanged);
            // 
            // lblSearchCategory
            // 
            this.lblSearchCategory.AutoSize = true;
            this.lblSearchCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchCategory.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSearchCategory.Location = new System.Drawing.Point(613, 45);
            this.lblSearchCategory.Name = "lblSearchCategory";
            this.lblSearchCategory.Size = new System.Drawing.Size(109, 16);
            this.lblSearchCategory.TabIndex = 189;
            this.lblSearchCategory.Text = "Search Category";
            // 
            // lblInstructions
            // 
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblInstructions.Location = new System.Drawing.Point(35, 486);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(322, 16);
            this.lblInstructions.TabIndex = 190;
            this.lblInstructions.Text = "Double click item to view a more detailed information.";
            // 
            // timerMsg
            // 
            this.timerMsg.Interval = 50;
            // 
            // progMsg
            // 
            this.progMsg.Location = new System.Drawing.Point(38, 460);
            this.progMsg.Name = "progMsg";
            this.progMsg.Size = new System.Drawing.Size(751, 23);
            this.progMsg.TabIndex = 191;
            this.progMsg.Visible = false;
            // 
            // grpSummaryReport
            // 
            this.grpSummaryReport.Controls.Add(this.btnCreate);
            this.grpSummaryReport.Controls.Add(this.lblTo);
            this.grpSummaryReport.Controls.Add(this.lblFrom);
            this.grpSummaryReport.Controls.Add(this.dateTimeTo);
            this.grpSummaryReport.Controls.Add(this.dateTimeFrom);
            this.grpSummaryReport.Controls.Add(this.lblDepartmentSummary);
            this.grpSummaryReport.Controls.Add(this.cboDepartment);
            this.grpSummaryReport.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpSummaryReport.Location = new System.Drawing.Point(38, 520);
            this.grpSummaryReport.Name = "grpSummaryReport";
            this.grpSummaryReport.Size = new System.Drawing.Size(761, 100);
            this.grpSummaryReport.TabIndex = 192;
            this.grpSummaryReport.TabStop = false;
            this.grpSummaryReport.Text = "Create a Summary Report";
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreate.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnCreate.Location = new System.Drawing.Point(618, 45);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(99, 25);
            this.btnCreate.TabIndex = 199;
            this.btnCreate.Text = "&Create";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTo.Location = new System.Drawing.Point(352, 62);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(25, 16);
            this.lblTo.TabIndex = 198;
            this.lblTo.Text = "To";
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrom.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblFrom.Location = new System.Drawing.Point(352, 30);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(39, 16);
            this.lblFrom.TabIndex = 197;
            this.lblFrom.Text = "From";
            // 
            // dateTimeTo
            // 
            this.dateTimeTo.CustomFormat = "MMMM dd, yyyy";
            this.dateTimeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimeTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimeTo.Location = new System.Drawing.Point(397, 60);
            this.dateTimeTo.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dateTimeTo.Name = "dateTimeTo";
            this.dateTimeTo.Size = new System.Drawing.Size(172, 22);
            this.dateTimeTo.TabIndex = 196;
            // 
            // dateTimeFrom
            // 
            this.dateTimeFrom.CustomFormat = "MMMM dd, yyyy";
            this.dateTimeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimeFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimeFrom.Location = new System.Drawing.Point(397, 25);
            this.dateTimeFrom.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dateTimeFrom.Name = "dateTimeFrom";
            this.dateTimeFrom.Size = new System.Drawing.Size(172, 22);
            this.dateTimeFrom.TabIndex = 195;
            // 
            // lblDepartmentSummary
            // 
            this.lblDepartmentSummary.AutoSize = true;
            this.lblDepartmentSummary.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartmentSummary.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDepartmentSummary.Location = new System.Drawing.Point(46, 50);
            this.lblDepartmentSummary.Name = "lblDepartmentSummary";
            this.lblDepartmentSummary.Size = new System.Drawing.Size(78, 16);
            this.lblDepartmentSummary.TabIndex = 194;
            this.lblDepartmentSummary.Text = "Department";
            // 
            // cboDepartment
            // 
            this.cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.Location = new System.Drawing.Point(142, 45);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(161, 26);
            this.cboDepartment.TabIndex = 193;
            // 
            // UserControl_View_Items
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.Controls.Add(this.grpSummaryReport);
            this.Controls.Add(this.grpItemInformation);
            this.Controls.Add(this.dgItems);
            this.Controls.Add(this.progMsg);
            this.Controls.Add(this.lblInstructions);
            this.Controls.Add(this.lblSearchCategory);
            this.Controls.Add(this.cboSearchCategory);
            this.Controls.Add(this.lblSearchInstructions);
            this.Controls.Add(this.txtSearch);
            this.Name = "UserControl_View_Items";
            this.Size = new System.Drawing.Size(834, 634);
            this.Load += new System.EventHandler(this.UserControl_View_Items_Load);
            this.grpItemInformation.ResumeLayout(false);
            this.grpItemInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).EndInit();
            this.grpSummaryReport.ResumeLayout(false);
            this.grpSummaryReport.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSearchInstructions;
        private System.Windows.Forms.GroupBox grpItemInformation;
        private System.Windows.Forms.TextBox txtUnit;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtItemDescription;
        private System.Windows.Forms.Label lblItemDescription;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgItems;
        private System.Windows.Forms.ComboBox cboSearchCategory;
        private System.Windows.Forms.Label lblSearchCategory;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.PictureBox btnClose;
        private System.Windows.Forms.TextBox txtUnitCost;
        private System.Windows.Forms.Label lblUnitCost;
        private System.Windows.Forms.TextBox txtItemID;
        private System.Windows.Forms.Label lblItemID;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.TextBox txtPONo;
        private System.Windows.Forms.Label lblPONo;
        private System.Windows.Forms.TextBox txtSupplier;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.TextBox txtSupplierAddress;
        private System.Windows.Forms.Label lblSupplierAddress;
        private System.Windows.Forms.TextBox txtDateReceived;
        private System.Windows.Forms.Label lblDateReceived;
        private System.Windows.Forms.TextBox txtPrintStatus;
        private System.Windows.Forms.Label lblPrintStatus;
        private System.Windows.Forms.TextBox txtMovedBy;
        private System.Windows.Forms.Label lblMovedBy;
        private System.Windows.Forms.TextBox txtDateMoved;
        private System.Windows.Forms.Label lblDateMoved;
        private System.Windows.Forms.Timer timerMsg;
        private System.Windows.Forms.ProgressBar progMsg;
        private System.Windows.Forms.TextBox txtReceivedBy;
        private System.Windows.Forms.Label lblReceivedBy;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.GroupBox grpSummaryReport;
        private System.Windows.Forms.Label lblDepartmentSummary;
        private System.Windows.Forms.ComboBox cboDepartment;
        private System.Windows.Forms.DateTimePicker dateTimeFrom;
        private System.Windows.Forms.DateTimePicker dateTimeTo;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnReprint;
    }
}
