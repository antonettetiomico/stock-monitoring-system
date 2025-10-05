namespace Stock_Monitoring_System
{
    partial class UserControl_Disposal_Report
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
            this.lblDeptEquipment = new System.Windows.Forms.Label();
            this.lblDeptDamage = new System.Windows.Forms.Label();
            this.grpDamageDetails = new System.Windows.Forms.GroupBox();
            this.timeDamaged = new System.Windows.Forms.DateTimePicker();
            this.lblTimeDamaged = new System.Windows.Forms.Label();
            this.dateDamaged = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.lblReasonOfDisposal = new System.Windows.Forms.Label();
            this.grpItemDetails = new System.Windows.Forms.GroupBox();
            this.lblInstructions = new System.Windows.Forms.Label();
            this.txtYearsInService = new System.Windows.Forms.TextBox();
            this.lblYearsInService = new System.Windows.Forms.Label();
            this.txtDateAcquired = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtUnitCost = new System.Windows.Forms.TextBox();
            this.lblUnitCost = new System.Windows.Forms.Label();
            this.txtItemDescription = new System.Windows.Forms.TextBox();
            this.lblItemDescription = new System.Windows.Forms.Label();
            this.txtItemID = new System.Windows.Forms.TextBox();
            this.lblItemID = new System.Windows.Forms.Label();
            this.txtDesignation = new System.Windows.Forms.TextBox();
            this.lblDesignation = new System.Windows.Forms.Label();
            this.txtAccountableOfficer = new System.Windows.Forms.TextBox();
            this.lblAccountableOfficer = new System.Windows.Forms.Label();
            this.lblMsg = new System.Windows.Forms.Label();
            this.progMsg = new System.Windows.Forms.ProgressBar();
            this.btnViewGeneratedReports = new System.Windows.Forms.Button();
            this.btnPreview = new System.Windows.Forms.Button();
            this.btnSaveAndPrint = new System.Windows.Forms.Button();
            this.timerMsg = new System.Windows.Forms.Timer(this.components);
            this.cboDeptEquipment = new System.Windows.Forms.ComboBox();
            this.cboDeptDamage = new System.Windows.Forms.ComboBox();
            this.grpGeneratedReports = new System.Windows.Forms.GroupBox();
            this.btnView = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.PictureBox();
            this.dgGeneratedReports = new System.Windows.Forms.DataGridView();
            this.grpDamageDetails.SuspendLayout();
            this.grpItemDetails.SuspendLayout();
            this.grpGeneratedReports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgGeneratedReports)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDeptEquipment
            // 
            this.lblDeptEquipment.AutoSize = true;
            this.lblDeptEquipment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeptEquipment.Location = new System.Drawing.Point(29, 34);
            this.lblDeptEquipment.Name = "lblDeptEquipment";
            this.lblDeptEquipment.Size = new System.Drawing.Size(240, 16);
            this.lblDeptEquipment.TabIndex = 0;
            this.lblDeptEquipment.Text = "Department responsible for Equipment:";
            // 
            // lblDeptDamage
            // 
            this.lblDeptDamage.AutoSize = true;
            this.lblDeptDamage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeptDamage.Location = new System.Drawing.Point(29, 64);
            this.lblDeptDamage.Name = "lblDeptDamage";
            this.lblDeptDamage.Size = new System.Drawing.Size(229, 16);
            this.lblDeptDamage.TabIndex = 2;
            this.lblDeptDamage.Text = "Department responsible for Damage:";
            // 
            // grpDamageDetails
            // 
            this.grpDamageDetails.Controls.Add(this.timeDamaged);
            this.grpDamageDetails.Controls.Add(this.lblTimeDamaged);
            this.grpDamageDetails.Controls.Add(this.dateDamaged);
            this.grpDamageDetails.Controls.Add(this.label1);
            this.grpDamageDetails.Controls.Add(this.txtReason);
            this.grpDamageDetails.Controls.Add(this.lblReasonOfDisposal);
            this.grpDamageDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDamageDetails.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.grpDamageDetails.Location = new System.Drawing.Point(32, 102);
            this.grpDamageDetails.Name = "grpDamageDetails";
            this.grpDamageDetails.Size = new System.Drawing.Size(766, 201);
            this.grpDamageDetails.TabIndex = 4;
            this.grpDamageDetails.TabStop = false;
            this.grpDamageDetails.Text = "Details of the Damage";
            // 
            // timeDamaged
            // 
            this.timeDamaged.CustomFormat = "hh:mm:ss tt";
            this.timeDamaged.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.timeDamaged.Location = new System.Drawing.Point(280, 156);
            this.timeDamaged.Name = "timeDamaged";
            this.timeDamaged.Size = new System.Drawing.Size(180, 22);
            this.timeDamaged.TabIndex = 10;
            // 
            // lblTimeDamaged
            // 
            this.lblTimeDamaged.AutoSize = true;
            this.lblTimeDamaged.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimeDamaged.Location = new System.Drawing.Point(36, 161);
            this.lblTimeDamaged.Name = "lblTimeDamaged";
            this.lblTimeDamaged.Size = new System.Drawing.Size(175, 16);
            this.lblTimeDamaged.TabIndex = 9;
            this.lblTimeDamaged.Text = "Estimated Time of Damage:";
            // 
            // dateDamaged
            // 
            this.dateDamaged.CustomFormat = "MMMM dd, yyyy";
            this.dateDamaged.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateDamaged.Location = new System.Drawing.Point(280, 128);
            this.dateDamaged.Name = "dateDamaged";
            this.dateDamaged.Size = new System.Drawing.Size(180, 22);
            this.dateDamaged.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(36, 133);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Date Damaged:";
            // 
            // txtReason
            // 
            this.txtReason.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReason.Location = new System.Drawing.Point(280, 31);
            this.txtReason.MaxLength = 500;
            this.txtReason.Multiline = true;
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(422, 83);
            this.txtReason.TabIndex = 6;
            this.txtReason.TextChanged += new System.EventHandler(this.txtReason_TextChanged);
            // 
            // lblReasonOfDisposal
            // 
            this.lblReasonOfDisposal.AutoSize = true;
            this.lblReasonOfDisposal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReasonOfDisposal.Location = new System.Drawing.Point(36, 36);
            this.lblReasonOfDisposal.Name = "lblReasonOfDisposal";
            this.lblReasonOfDisposal.Size = new System.Drawing.Size(201, 16);
            this.lblReasonOfDisposal.TabIndex = 5;
            this.lblReasonOfDisposal.Text = "Describe the reason of disposal:";
            // 
            // grpItemDetails
            // 
            this.grpItemDetails.Controls.Add(this.lblInstructions);
            this.grpItemDetails.Controls.Add(this.txtYearsInService);
            this.grpItemDetails.Controls.Add(this.lblYearsInService);
            this.grpItemDetails.Controls.Add(this.txtDateAcquired);
            this.grpItemDetails.Controls.Add(this.label2);
            this.grpItemDetails.Controls.Add(this.txtUnitCost);
            this.grpItemDetails.Controls.Add(this.lblUnitCost);
            this.grpItemDetails.Controls.Add(this.txtItemDescription);
            this.grpItemDetails.Controls.Add(this.lblItemDescription);
            this.grpItemDetails.Controls.Add(this.txtItemID);
            this.grpItemDetails.Controls.Add(this.lblItemID);
            this.grpItemDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpItemDetails.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.grpItemDetails.Location = new System.Drawing.Point(32, 313);
            this.grpItemDetails.Name = "grpItemDetails";
            this.grpItemDetails.Size = new System.Drawing.Size(766, 201);
            this.grpItemDetails.TabIndex = 5;
            this.grpItemDetails.TabStop = false;
            this.grpItemDetails.Text = "Details of the Item";
            // 
            // lblInstructions
            // 
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.lblInstructions.Location = new System.Drawing.Point(23, 18);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(398, 16);
            this.lblInstructions.TabIndex = 12;
            this.lblInstructions.Text = "Scan or enter item ID then press Enter to display other information..";
            // 
            // txtYearsInService
            // 
            this.txtYearsInService.Enabled = false;
            this.txtYearsInService.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtYearsInService.Location = new System.Drawing.Point(569, 77);
            this.txtYearsInService.Name = "txtYearsInService";
            this.txtYearsInService.Size = new System.Drawing.Size(178, 24);
            this.txtYearsInService.TabIndex = 11;
            this.txtYearsInService.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblYearsInService
            // 
            this.lblYearsInService.AutoSize = true;
            this.lblYearsInService.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYearsInService.Location = new System.Drawing.Point(450, 74);
            this.lblYearsInService.Name = "lblYearsInService";
            this.lblYearsInService.Size = new System.Drawing.Size(85, 32);
            this.lblYearsInService.TabIndex = 10;
            this.lblYearsInService.Text = "No. of Years \r\nin Service:";
            this.lblYearsInService.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtDateAcquired
            // 
            this.txtDateAcquired.Enabled = false;
            this.txtDateAcquired.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDateAcquired.Location = new System.Drawing.Point(569, 42);
            this.txtDateAcquired.Name = "txtDateAcquired";
            this.txtDateAcquired.Size = new System.Drawing.Size(178, 24);
            this.txtDateAcquired.TabIndex = 9;
            this.txtDateAcquired.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDateAcquired.TextChanged += new System.EventHandler(this.txtDateAcquired_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(450, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "Date Acquired:";
            // 
            // txtUnitCost
            // 
            this.txtUnitCost.Enabled = false;
            this.txtUnitCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUnitCost.Location = new System.Drawing.Point(154, 151);
            this.txtUnitCost.Name = "txtUnitCost";
            this.txtUnitCost.Size = new System.Drawing.Size(266, 24);
            this.txtUnitCost.TabIndex = 7;
            this.txtUnitCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblUnitCost
            // 
            this.lblUnitCost.AutoSize = true;
            this.lblUnitCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnitCost.Location = new System.Drawing.Point(23, 156);
            this.lblUnitCost.Name = "lblUnitCost";
            this.lblUnitCost.Size = new System.Drawing.Size(64, 16);
            this.lblUnitCost.TabIndex = 6;
            this.lblUnitCost.Text = "Unit Cost:";
            // 
            // txtItemDescription
            // 
            this.txtItemDescription.Enabled = false;
            this.txtItemDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemDescription.Location = new System.Drawing.Point(154, 72);
            this.txtItemDescription.Multiline = true;
            this.txtItemDescription.Name = "txtItemDescription";
            this.txtItemDescription.Size = new System.Drawing.Size(266, 73);
            this.txtItemDescription.TabIndex = 5;
            this.txtItemDescription.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblItemDescription
            // 
            this.lblItemDescription.AutoSize = true;
            this.lblItemDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemDescription.Location = new System.Drawing.Point(23, 77);
            this.lblItemDescription.Name = "lblItemDescription";
            this.lblItemDescription.Size = new System.Drawing.Size(107, 16);
            this.lblItemDescription.TabIndex = 4;
            this.lblItemDescription.Text = "Item Description:";
            // 
            // txtItemID
            // 
            this.txtItemID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemID.Location = new System.Drawing.Point(154, 42);
            this.txtItemID.Name = "txtItemID";
            this.txtItemID.Size = new System.Drawing.Size(266, 24);
            this.txtItemID.TabIndex = 3;
            this.txtItemID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtItemID.TextChanged += new System.EventHandler(this.txtItemID_TextChanged);
            this.txtItemID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtItemID_KeyDown);
            // 
            // lblItemID
            // 
            this.lblItemID.AutoSize = true;
            this.lblItemID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemID.Location = new System.Drawing.Point(23, 47);
            this.lblItemID.Name = "lblItemID";
            this.lblItemID.Size = new System.Drawing.Size(52, 16);
            this.lblItemID.TabIndex = 2;
            this.lblItemID.Text = "Item ID:";
            // 
            // txtDesignation
            // 
            this.txtDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDesignation.Location = new System.Drawing.Point(186, 552);
            this.txtDesignation.MaxLength = 45;
            this.txtDesignation.Name = "txtDesignation";
            this.txtDesignation.Size = new System.Drawing.Size(214, 24);
            this.txtDesignation.TabIndex = 9;
            this.txtDesignation.TextChanged += new System.EventHandler(this.txtDesignation_TextChanged);
            this.txtDesignation.Leave += new System.EventHandler(this.txtDesignation_Leave);
            // 
            // lblDesignation
            // 
            this.lblDesignation.AutoSize = true;
            this.lblDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDesignation.Location = new System.Drawing.Point(29, 557);
            this.lblDesignation.Name = "lblDesignation";
            this.lblDesignation.Size = new System.Drawing.Size(83, 16);
            this.lblDesignation.TabIndex = 8;
            this.lblDesignation.Text = "Designation:";
            // 
            // txtAccountableOfficer
            // 
            this.txtAccountableOfficer.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtAccountableOfficer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountableOfficer.Location = new System.Drawing.Point(186, 522);
            this.txtAccountableOfficer.MaxLength = 45;
            this.txtAccountableOfficer.Name = "txtAccountableOfficer";
            this.txtAccountableOfficer.Size = new System.Drawing.Size(214, 24);
            this.txtAccountableOfficer.TabIndex = 7;
            this.txtAccountableOfficer.TextChanged += new System.EventHandler(this.txtAccountableOfficer_TextChanged);
            // 
            // lblAccountableOfficer
            // 
            this.lblAccountableOfficer.AutoSize = true;
            this.lblAccountableOfficer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAccountableOfficer.Location = new System.Drawing.Point(29, 527);
            this.lblAccountableOfficer.Name = "lblAccountableOfficer";
            this.lblAccountableOfficer.Size = new System.Drawing.Size(127, 16);
            this.lblAccountableOfficer.TabIndex = 6;
            this.lblAccountableOfficer.Text = "Accountable Officer:";
            // 
            // lblMsg
            // 
            this.lblMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMsg.Location = new System.Drawing.Point(32, 590);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(368, 27);
            this.lblMsg.TabIndex = 13;
            // 
            // progMsg
            // 
            this.progMsg.Location = new System.Drawing.Point(186, 523);
            this.progMsg.Name = "progMsg";
            this.progMsg.Size = new System.Drawing.Size(100, 23);
            this.progMsg.TabIndex = 14;
            this.progMsg.Visible = false;
            // 
            // btnViewGeneratedReports
            // 
            this.btnViewGeneratedReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewGeneratedReports.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnViewGeneratedReports.Location = new System.Drawing.Point(523, 591);
            this.btnViewGeneratedReports.Name = "btnViewGeneratedReports";
            this.btnViewGeneratedReports.Size = new System.Drawing.Size(275, 28);
            this.btnViewGeneratedReports.TabIndex = 225;
            this.btnViewGeneratedReports.Text = "&View Generated Reports";
            this.btnViewGeneratedReports.UseVisualStyleBackColor = true;
            this.btnViewGeneratedReports.Click += new System.EventHandler(this.btnViewGeneratedReports_Click);
            // 
            // btnPreview
            // 
            this.btnPreview.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPreview.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnPreview.Location = new System.Drawing.Point(523, 557);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(131, 28);
            this.btnPreview.TabIndex = 224;
            this.btnPreview.Text = "&Preview";
            this.btnPreview.UseVisualStyleBackColor = true;
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // btnSaveAndPrint
            // 
            this.btnSaveAndPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveAndPrint.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSaveAndPrint.Location = new System.Drawing.Point(660, 557);
            this.btnSaveAndPrint.Name = "btnSaveAndPrint";
            this.btnSaveAndPrint.Size = new System.Drawing.Size(138, 28);
            this.btnSaveAndPrint.TabIndex = 223;
            this.btnSaveAndPrint.Text = "&Save and Print";
            this.btnSaveAndPrint.UseVisualStyleBackColor = true;
            this.btnSaveAndPrint.Click += new System.EventHandler(this.btnSaveAndPrint_Click);
            // 
            // timerMsg
            // 
            this.timerMsg.Interval = 50;
            this.timerMsg.Tick += new System.EventHandler(this.timerMsg_Tick);
            // 
            // cboDeptEquipment
            // 
            this.cboDeptEquipment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDeptEquipment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDeptEquipment.FormattingEnabled = true;
            this.cboDeptEquipment.Location = new System.Drawing.Point(312, 31);
            this.cboDeptEquipment.Name = "cboDeptEquipment";
            this.cboDeptEquipment.Size = new System.Drawing.Size(226, 24);
            this.cboDeptEquipment.TabIndex = 226;
            this.cboDeptEquipment.SelectedIndexChanged += new System.EventHandler(this.cboDeptEquipment_SelectedIndexChanged);
            // 
            // cboDeptDamage
            // 
            this.cboDeptDamage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDeptDamage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDeptDamage.FormattingEnabled = true;
            this.cboDeptDamage.Location = new System.Drawing.Point(312, 61);
            this.cboDeptDamage.Name = "cboDeptDamage";
            this.cboDeptDamage.Size = new System.Drawing.Size(226, 24);
            this.cboDeptDamage.TabIndex = 227;
            this.cboDeptDamage.SelectedIndexChanged += new System.EventHandler(this.cboDeptDamage_SelectedIndexChanged);
            // 
            // grpGeneratedReports
            // 
            this.grpGeneratedReports.Controls.Add(this.btnView);
            this.grpGeneratedReports.Controls.Add(this.btnClose);
            this.grpGeneratedReports.Controls.Add(this.dgGeneratedReports);
            this.grpGeneratedReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpGeneratedReports.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpGeneratedReports.Location = new System.Drawing.Point(8, 5);
            this.grpGeneratedReports.Name = "grpGeneratedReports";
            this.grpGeneratedReports.Size = new System.Drawing.Size(819, 614);
            this.grpGeneratedReports.TabIndex = 228;
            this.grpGeneratedReports.TabStop = false;
            this.grpGeneratedReports.Text = "Generated Disposal Reports";
            this.grpGeneratedReports.Visible = false;
            // 
            // btnView
            // 
            this.btnView.Enabled = false;
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnView.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnView.Location = new System.Drawing.Point(726, 575);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(84, 28);
            this.btnView.TabIndex = 252;
            this.btnView.Text = "&View";
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnClose
            // 
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Image = global::Stock_Monitoring_System.Properties.Resources.Cancel_96px;
            this.btnClose.Location = new System.Drawing.Point(791, -3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(33, 28);
            this.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnClose.TabIndex = 251;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // dgGeneratedReports
            // 
            this.dgGeneratedReports.AllowUserToAddRows = false;
            this.dgGeneratedReports.AllowUserToDeleteRows = false;
            this.dgGeneratedReports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgGeneratedReports.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgGeneratedReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgGeneratedReports.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgGeneratedReports.Enabled = false;
            this.dgGeneratedReports.Location = new System.Drawing.Point(8, 31);
            this.dgGeneratedReports.Name = "dgGeneratedReports";
            this.dgGeneratedReports.ReadOnly = true;
            this.dgGeneratedReports.RowHeadersVisible = false;
            this.dgGeneratedReports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgGeneratedReports.Size = new System.Drawing.Size(802, 541);
            this.dgGeneratedReports.TabIndex = 182;
            this.dgGeneratedReports.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgGeneratedReports_CellClick);
            // 
            // UserControl_Disposal_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.Controls.Add(this.grpGeneratedReports);
            this.Controls.Add(this.cboDeptDamage);
            this.Controls.Add(this.cboDeptEquipment);
            this.Controls.Add(this.btnViewGeneratedReports);
            this.Controls.Add(this.btnPreview);
            this.Controls.Add(this.btnSaveAndPrint);
            this.Controls.Add(this.txtAccountableOfficer);
            this.Controls.Add(this.progMsg);
            this.Controls.Add(this.grpItemDetails);
            this.Controls.Add(this.lblMsg);
            this.Controls.Add(this.txtDesignation);
            this.Controls.Add(this.lblDesignation);
            this.Controls.Add(this.lblAccountableOfficer);
            this.Controls.Add(this.grpDamageDetails);
            this.Controls.Add(this.lblDeptDamage);
            this.Controls.Add(this.lblDeptEquipment);
            this.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Name = "UserControl_Disposal_Report";
            this.Size = new System.Drawing.Size(834, 634);
            this.Load += new System.EventHandler(this.UserControl_Disposal_Report_Load);
            this.grpDamageDetails.ResumeLayout(false);
            this.grpDamageDetails.PerformLayout();
            this.grpItemDetails.ResumeLayout(false);
            this.grpItemDetails.PerformLayout();
            this.grpGeneratedReports.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgGeneratedReports)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDeptEquipment;
        private System.Windows.Forms.Label lblDeptDamage;
        private System.Windows.Forms.GroupBox grpDamageDetails;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Label lblReasonOfDisposal;
        private System.Windows.Forms.DateTimePicker dateDamaged;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker timeDamaged;
        private System.Windows.Forms.Label lblTimeDamaged;
        private System.Windows.Forms.GroupBox grpItemDetails;
        private System.Windows.Forms.TextBox txtItemID;
        private System.Windows.Forms.Label lblItemID;
        private System.Windows.Forms.TextBox txtItemDescription;
        private System.Windows.Forms.Label lblItemDescription;
        private System.Windows.Forms.TextBox txtUnitCost;
        private System.Windows.Forms.Label lblUnitCost;
        private System.Windows.Forms.TextBox txtYearsInService;
        private System.Windows.Forms.Label lblYearsInService;
        private System.Windows.Forms.TextBox txtDateAcquired;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.TextBox txtDesignation;
        private System.Windows.Forms.Label lblDesignation;
        private System.Windows.Forms.TextBox txtAccountableOfficer;
        private System.Windows.Forms.Label lblAccountableOfficer;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.ProgressBar progMsg;
        private System.Windows.Forms.Button btnViewGeneratedReports;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Button btnSaveAndPrint;
        private System.Windows.Forms.Timer timerMsg;
        private System.Windows.Forms.ComboBox cboDeptEquipment;
        private System.Windows.Forms.ComboBox cboDeptDamage;
        private System.Windows.Forms.GroupBox grpGeneratedReports;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.PictureBox btnClose;
        private System.Windows.Forms.DataGridView dgGeneratedReports;
    }
}
