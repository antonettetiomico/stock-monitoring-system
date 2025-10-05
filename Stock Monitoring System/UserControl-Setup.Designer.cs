namespace Stock_Monitoring_System
{
    partial class UserControl_Setup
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
            this.grpUnit = new System.Windows.Forms.GroupBox();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.lblUnitExample = new System.Windows.Forms.Label();
            this.btnAddUnit = new System.Windows.Forms.Button();
            this.listUnit = new System.Windows.Forms.ListBox();
            this.grpDepartment = new System.Windows.Forms.GroupBox();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.lblDepartmentExample = new System.Windows.Forms.Label();
            this.btnAddDepartment = new System.Windows.Forms.Button();
            this.listDepartment = new System.Windows.Forms.ListBox();
            this.txtItemCategory = new System.Windows.Forms.TextBox();
            this.listItemCategory = new System.Windows.Forms.ListBox();
            this.btnAddItemCategory = new System.Windows.Forms.Button();
            this.grpItemCategory = new System.Windows.Forms.GroupBox();
            this.lblItemCategoryExample = new System.Windows.Forms.Label();
            this.lblBarcodeInstruction = new System.Windows.Forms.Label();
            this.txtInitial = new System.Windows.Forms.TextBox();
            this.progMsg = new System.Windows.Forms.ProgressBar();
            this.grpOfficers = new System.Windows.Forms.GroupBox();
            this.txtTreasurer = new System.Windows.Forms.TextBox();
            this.lblTreasurer = new System.Windows.Forms.Label();
            this.txtViceMayor = new System.Windows.Forms.TextBox();
            this.lblViceMayor = new System.Windows.Forms.Label();
            this.btnEdit = new System.Windows.Forms.LinkLabel();
            this.btnSave = new System.Windows.Forms.LinkLabel();
            this.txtMayor = new System.Windows.Forms.TextBox();
            this.lblMayor = new System.Windows.Forms.Label();
            this.lblMsg = new System.Windows.Forms.Label();
            this.timerMsg = new System.Windows.Forms.Timer(this.components);
            this.grpMOP = new System.Windows.Forms.GroupBox();
            this.txtMOP = new System.Windows.Forms.TextBox();
            this.lblMOPExample = new System.Windows.Forms.Label();
            this.listMOP = new System.Windows.Forms.ListBox();
            this.btnAddMOP = new System.Windows.Forms.Button();
            this.grpSupplier = new System.Windows.Forms.GroupBox();
            this.btnSaveSupplier = new System.Windows.Forms.Button();
            this.btnUpdateSupplier = new System.Windows.Forms.Button();
            this.txtContactPerson = new System.Windows.Forms.TextBox();
            this.txtSupplierAddress = new System.Windows.Forms.TextBox();
            this.txtSupplier = new System.Windows.Forms.TextBox();
            this.txtContactNumber2 = new System.Windows.Forms.TextBox();
            this.txtContactNumber1 = new System.Windows.Forms.TextBox();
            this.lblContactNumber = new System.Windows.Forms.Label();
            this.lblContactPerson = new System.Windows.Forms.Label();
            this.btnAddSupplier = new System.Windows.Forms.Button();
            this.lblSupplierAddress = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.listSupplier = new System.Windows.Forms.ListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtOfficer = new System.Windows.Forms.TextBox();
            this.listOfficer = new System.Windows.Forms.ListBox();
            this.btnAddOfficer = new System.Windows.Forms.Button();
            this.grpItemDescription = new System.Windows.Forms.GroupBox();
            this.btnSaveDescription = new System.Windows.Forms.Button();
            this.btnUpdateDescription = new System.Windows.Forms.Button();
            this.lblSuggestedUnitCost = new System.Windows.Forms.Label();
            this.txtUnitCost = new System.Windows.Forms.TextBox();
            this.txtItemDescription = new System.Windows.Forms.TextBox();
            this.btnAddItemDescription = new System.Windows.Forms.Button();
            this.listItemDescription = new System.Windows.Forms.ListBox();
            this.grpUnit.SuspendLayout();
            this.grpDepartment.SuspendLayout();
            this.grpItemCategory.SuspendLayout();
            this.grpOfficers.SuspendLayout();
            this.grpMOP.SuspendLayout();
            this.grpSupplier.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.grpItemDescription.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpUnit
            // 
            this.grpUnit.Controls.Add(this.txtUnit);
            this.grpUnit.Controls.Add(this.lblUnitExample);
            this.grpUnit.Controls.Add(this.btnAddUnit);
            this.grpUnit.Controls.Add(this.listUnit);
            this.grpUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpUnit.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpUnit.Location = new System.Drawing.Point(12, 31);
            this.grpUnit.Name = "grpUnit";
            this.grpUnit.Size = new System.Drawing.Size(204, 176);
            this.grpUnit.TabIndex = 1;
            this.grpUnit.TabStop = false;
            this.grpUnit.Text = "List of Units of Measurement";
            // 
            // txtUnit
            // 
            this.txtUnit.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.txtUnit.Location = new System.Drawing.Point(7, 22);
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Size = new System.Drawing.Size(187, 22);
            this.txtUnit.TabIndex = 1;
            this.txtUnit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtUnit.TextChanged += new System.EventHandler(this.txtUnit_TextChanged);
            this.txtUnit.Enter += new System.EventHandler(this.txtUnit_Enter);
            this.txtUnit.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUnit_KeyPress);
            // 
            // lblUnitExample
            // 
            this.lblUnitExample.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnitExample.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblUnitExample.Location = new System.Drawing.Point(7, 40);
            this.lblUnitExample.Name = "lblUnitExample";
            this.lblUnitExample.Size = new System.Drawing.Size(187, 17);
            this.lblUnitExample.TabIndex = 125;
            this.lblUnitExample.Text = "e.g. piece, pack, set";
            this.lblUnitExample.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnAddUnit
            // 
            this.btnAddUnit.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddUnit.Location = new System.Drawing.Point(7, 59);
            this.btnAddUnit.Name = "btnAddUnit";
            this.btnAddUnit.Size = new System.Drawing.Size(187, 23);
            this.btnAddUnit.TabIndex = 2;
            this.btnAddUnit.Text = "Add";
            this.btnAddUnit.UseVisualStyleBackColor = true;
            this.btnAddUnit.Click += new System.EventHandler(this.btnAddUnit_Click);
            // 
            // listUnit
            // 
            this.listUnit.FormattingEnabled = true;
            this.listUnit.ItemHeight = 16;
            this.listUnit.Location = new System.Drawing.Point(7, 83);
            this.listUnit.Name = "listUnit";
            this.listUnit.Size = new System.Drawing.Size(187, 84);
            this.listUnit.TabIndex = 0;
            this.listUnit.SelectedIndexChanged += new System.EventHandler(this.listUnit_SelectedIndexChanged);
            this.listUnit.Enter += new System.EventHandler(this.listUnit_Enter);
            this.listUnit.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listUnit_KeyDown);
            // 
            // grpDepartment
            // 
            this.grpDepartment.Controls.Add(this.txtDepartment);
            this.grpDepartment.Controls.Add(this.lblDepartmentExample);
            this.grpDepartment.Controls.Add(this.btnAddDepartment);
            this.grpDepartment.Controls.Add(this.listDepartment);
            this.grpDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDepartment.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpDepartment.Location = new System.Drawing.Point(12, 213);
            this.grpDepartment.Name = "grpDepartment";
            this.grpDepartment.Size = new System.Drawing.Size(205, 176);
            this.grpDepartment.TabIndex = 5;
            this.grpDepartment.TabStop = false;
            this.grpDepartment.Text = "Department List";
            // 
            // txtDepartment
            // 
            this.txtDepartment.Location = new System.Drawing.Point(6, 22);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(188, 22);
            this.txtDepartment.TabIndex = 5;
            this.txtDepartment.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDepartment.TextChanged += new System.EventHandler(this.txtDepartment_TextChanged);
            this.txtDepartment.Enter += new System.EventHandler(this.txtDepartment_Enter);
            this.txtDepartment.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDepartment_KeyPress);
            this.txtDepartment.Leave += new System.EventHandler(this.txtDepartment_Leave);
            // 
            // lblDepartmentExample
            // 
            this.lblDepartmentExample.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartmentExample.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDepartmentExample.Location = new System.Drawing.Point(3, 40);
            this.lblDepartmentExample.Name = "lblDepartmentExample";
            this.lblDepartmentExample.Size = new System.Drawing.Size(192, 19);
            this.lblDepartmentExample.TabIndex = 126;
            this.lblDepartmentExample.Text = "e.g. Human Resource, Mayor\'s Office";
            this.lblDepartmentExample.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnAddDepartment
            // 
            this.btnAddDepartment.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddDepartment.Location = new System.Drawing.Point(5, 59);
            this.btnAddDepartment.Name = "btnAddDepartment";
            this.btnAddDepartment.Size = new System.Drawing.Size(190, 23);
            this.btnAddDepartment.TabIndex = 6;
            this.btnAddDepartment.Text = "Add";
            this.btnAddDepartment.UseVisualStyleBackColor = true;
            this.btnAddDepartment.Click += new System.EventHandler(this.btnAddDepartment_Click);
            // 
            // listDepartment
            // 
            this.listDepartment.FormattingEnabled = true;
            this.listDepartment.ItemHeight = 16;
            this.listDepartment.Location = new System.Drawing.Point(6, 83);
            this.listDepartment.Name = "listDepartment";
            this.listDepartment.Size = new System.Drawing.Size(188, 84);
            this.listDepartment.TabIndex = 0;
            this.listDepartment.SelectedIndexChanged += new System.EventHandler(this.listDepartment_SelectedIndexChanged);
            this.listDepartment.Enter += new System.EventHandler(this.listDepartment_Enter);
            this.listDepartment.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listDepartment_KeyDown);
            // 
            // txtItemCategory
            // 
            this.txtItemCategory.Location = new System.Drawing.Point(6, 22);
            this.txtItemCategory.Name = "txtItemCategory";
            this.txtItemCategory.Size = new System.Drawing.Size(183, 22);
            this.txtItemCategory.TabIndex = 9;
            this.txtItemCategory.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtItemCategory.TextChanged += new System.EventHandler(this.txtItemCategory_TextChanged);
            this.txtItemCategory.Enter += new System.EventHandler(this.txtItemCategory_Enter);
            this.txtItemCategory.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtItemCategory_KeyPress);
            this.txtItemCategory.Leave += new System.EventHandler(this.txtItemCategory_Leave);
            // 
            // listItemCategory
            // 
            this.listItemCategory.FormattingEnabled = true;
            this.listItemCategory.ItemHeight = 16;
            this.listItemCategory.Location = new System.Drawing.Point(5, 136);
            this.listItemCategory.Name = "listItemCategory";
            this.listItemCategory.Size = new System.Drawing.Size(183, 212);
            this.listItemCategory.TabIndex = 0;
            this.listItemCategory.SelectedIndexChanged += new System.EventHandler(this.listItemCategory_SelectedIndexChanged);
            this.listItemCategory.Enter += new System.EventHandler(this.listItemCategory_Enter);
            this.listItemCategory.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listItemCategory_KeyDown);
            // 
            // btnAddItemCategory
            // 
            this.btnAddItemCategory.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddItemCategory.Location = new System.Drawing.Point(6, 112);
            this.btnAddItemCategory.Name = "btnAddItemCategory";
            this.btnAddItemCategory.Size = new System.Drawing.Size(183, 23);
            this.btnAddItemCategory.TabIndex = 11;
            this.btnAddItemCategory.Text = "Add";
            this.btnAddItemCategory.UseVisualStyleBackColor = true;
            this.btnAddItemCategory.Click += new System.EventHandler(this.btnAddItemCategory_Click);
            // 
            // grpItemCategory
            // 
            this.grpItemCategory.Controls.Add(this.txtItemCategory);
            this.grpItemCategory.Controls.Add(this.lblItemCategoryExample);
            this.grpItemCategory.Controls.Add(this.listItemCategory);
            this.grpItemCategory.Controls.Add(this.lblBarcodeInstruction);
            this.grpItemCategory.Controls.Add(this.txtInitial);
            this.grpItemCategory.Controls.Add(this.btnAddItemCategory);
            this.grpItemCategory.Controls.Add(this.progMsg);
            this.grpItemCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpItemCategory.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpItemCategory.Location = new System.Drawing.Point(429, 31);
            this.grpItemCategory.Name = "grpItemCategory";
            this.grpItemCategory.Size = new System.Drawing.Size(196, 358);
            this.grpItemCategory.TabIndex = 9;
            this.grpItemCategory.TabStop = false;
            this.grpItemCategory.Text = "List of Item Categories";
            // 
            // lblItemCategoryExample
            // 
            this.lblItemCategoryExample.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemCategoryExample.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblItemCategoryExample.Location = new System.Drawing.Point(5, 40);
            this.lblItemCategoryExample.Name = "lblItemCategoryExample";
            this.lblItemCategoryExample.Size = new System.Drawing.Size(185, 19);
            this.lblItemCategoryExample.TabIndex = 127;
            this.lblItemCategoryExample.Text = "e.g. Office Supplies";
            this.lblItemCategoryExample.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBarcodeInstruction
            // 
            this.lblBarcodeInstruction.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBarcodeInstruction.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblBarcodeInstruction.Location = new System.Drawing.Point(5, 82);
            this.lblBarcodeInstruction.Name = "lblBarcodeInstruction";
            this.lblBarcodeInstruction.Size = new System.Drawing.Size(183, 27);
            this.lblBarcodeInstruction.TabIndex = 124;
            this.lblBarcodeInstruction.Text = "Barcode Initial (to be used\r\nfor barcode purposes) max. 5";
            this.lblBarcodeInstruction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtInitial
            // 
            this.txtInitial.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtInitial.Location = new System.Drawing.Point(6, 61);
            this.txtInitial.MaxLength = 5;
            this.txtInitial.Name = "txtInitial";
            this.txtInitial.Size = new System.Drawing.Size(183, 22);
            this.txtInitial.TabIndex = 10;
            this.txtInitial.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInitial.TextChanged += new System.EventHandler(this.txtInitial_TextChanged);
            this.txtInitial.Enter += new System.EventHandler(this.txtInitial_Enter);
            this.txtInitial.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInitial_KeyPress);
            // 
            // progMsg
            // 
            this.progMsg.Location = new System.Drawing.Point(6, 224);
            this.progMsg.Name = "progMsg";
            this.progMsg.Size = new System.Drawing.Size(169, 23);
            this.progMsg.TabIndex = 121;
            // 
            // grpOfficers
            // 
            this.grpOfficers.Controls.Add(this.txtTreasurer);
            this.grpOfficers.Controls.Add(this.lblTreasurer);
            this.grpOfficers.Controls.Add(this.txtViceMayor);
            this.grpOfficers.Controls.Add(this.lblViceMayor);
            this.grpOfficers.Controls.Add(this.btnEdit);
            this.grpOfficers.Controls.Add(this.btnSave);
            this.grpOfficers.Controls.Add(this.txtMayor);
            this.grpOfficers.Controls.Add(this.lblMayor);
            this.grpOfficers.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpOfficers.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpOfficers.Location = new System.Drawing.Point(12, 395);
            this.grpOfficers.Name = "grpOfficers";
            this.grpOfficers.Size = new System.Drawing.Size(205, 201);
            this.grpOfficers.TabIndex = 21;
            this.grpOfficers.TabStop = false;
            // 
            // txtTreasurer
            // 
            this.txtTreasurer.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTreasurer.Enabled = false;
            this.txtTreasurer.Location = new System.Drawing.Point(16, 128);
            this.txtTreasurer.Name = "txtTreasurer";
            this.txtTreasurer.Size = new System.Drawing.Size(169, 22);
            this.txtTreasurer.TabIndex = 23;
            this.txtTreasurer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTreasurer.TextChanged += new System.EventHandler(this.txtTreasurer_TextChanged);
            // 
            // lblTreasurer
            // 
            this.lblTreasurer.AutoSize = true;
            this.lblTreasurer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTreasurer.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTreasurer.Location = new System.Drawing.Point(42, 112);
            this.lblTreasurer.Name = "lblTreasurer";
            this.lblTreasurer.Size = new System.Drawing.Size(117, 15);
            this.lblTreasurer.TabIndex = 123;
            this.lblTreasurer.Text = "Municipal Treasurer";
            // 
            // txtViceMayor
            // 
            this.txtViceMayor.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtViceMayor.Enabled = false;
            this.txtViceMayor.Location = new System.Drawing.Point(16, 80);
            this.txtViceMayor.Name = "txtViceMayor";
            this.txtViceMayor.Size = new System.Drawing.Size(169, 22);
            this.txtViceMayor.TabIndex = 22;
            this.txtViceMayor.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtViceMayor.TextChanged += new System.EventHandler(this.txtViceMayor_TextChanged);
            // 
            // lblViceMayor
            // 
            this.lblViceMayor.AutoSize = true;
            this.lblViceMayor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblViceMayor.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblViceMayor.Location = new System.Drawing.Point(42, 65);
            this.lblViceMayor.Name = "lblViceMayor";
            this.lblViceMayor.Size = new System.Drawing.Size(124, 15);
            this.lblViceMayor.TabIndex = 121;
            this.lblViceMayor.Text = "Municipal Vice Mayor";
            // 
            // btnEdit
            // 
            this.btnEdit.ActiveLinkColor = System.Drawing.SystemColors.Highlight;
            this.btnEdit.AutoSize = true;
            this.btnEdit.LinkColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnEdit.Location = new System.Drawing.Point(111, 165);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(31, 16);
            this.btnEdit.TabIndex = 33;
            this.btnEdit.TabStop = true;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.btnEdit_LinkClicked);
            // 
            // btnSave
            // 
            this.btnSave.ActiveLinkColor = System.Drawing.SystemColors.Highlight;
            this.btnSave.AutoSize = true;
            this.btnSave.LinkColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnSave.Location = new System.Drawing.Point(142, 165);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(40, 16);
            this.btnSave.TabIndex = 24;
            this.btnSave.TabStop = true;
            this.btnSave.Text = "&Save";
            this.btnSave.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.btnSave_LinkClicked);
            // 
            // txtMayor
            // 
            this.txtMayor.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMayor.Enabled = false;
            this.txtMayor.Location = new System.Drawing.Point(16, 33);
            this.txtMayor.Name = "txtMayor";
            this.txtMayor.Size = new System.Drawing.Size(169, 22);
            this.txtMayor.TabIndex = 21;
            this.txtMayor.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMayor.TextChanged += new System.EventHandler(this.txtMayor_TextChanged);
            // 
            // lblMayor
            // 
            this.lblMayor.AutoSize = true;
            this.lblMayor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMayor.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblMayor.Location = new System.Drawing.Point(51, 17);
            this.lblMayor.Name = "lblMayor";
            this.lblMayor.Size = new System.Drawing.Size(98, 15);
            this.lblMayor.TabIndex = 113;
            this.lblMayor.Text = "Municipal Mayor";
            // 
            // lblMsg
            // 
            this.lblMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMsg.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblMsg.Location = new System.Drawing.Point(9, 599);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(411, 25);
            this.lblMsg.TabIndex = 120;
            this.lblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // timerMsg
            // 
            this.timerMsg.Interval = 50;
            this.timerMsg.Tick += new System.EventHandler(this.timerMsg_Tick);
            // 
            // grpMOP
            // 
            this.grpMOP.Controls.Add(this.txtMOP);
            this.grpMOP.Controls.Add(this.lblMOPExample);
            this.grpMOP.Controls.Add(this.listMOP);
            this.grpMOP.Controls.Add(this.btnAddMOP);
            this.grpMOP.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMOP.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpMOP.Location = new System.Drawing.Point(227, 31);
            this.grpMOP.Name = "grpMOP";
            this.grpMOP.Size = new System.Drawing.Size(196, 176);
            this.grpMOP.TabIndex = 3;
            this.grpMOP.TabStop = false;
            this.grpMOP.Text = "Modes of Procurement";
            // 
            // txtMOP
            // 
            this.txtMOP.Location = new System.Drawing.Point(6, 22);
            this.txtMOP.Name = "txtMOP";
            this.txtMOP.Size = new System.Drawing.Size(183, 22);
            this.txtMOP.TabIndex = 3;
            this.txtMOP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMOP.TextChanged += new System.EventHandler(this.txtMOP_TextChanged);
            this.txtMOP.Enter += new System.EventHandler(this.txtMOP_Enter);
            this.txtMOP.Leave += new System.EventHandler(this.txtMOP_Leave);
            // 
            // lblMOPExample
            // 
            this.lblMOPExample.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMOPExample.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblMOPExample.Location = new System.Drawing.Point(5, 40);
            this.lblMOPExample.Name = "lblMOPExample";
            this.lblMOPExample.Size = new System.Drawing.Size(185, 19);
            this.lblMOPExample.TabIndex = 127;
            this.lblMOPExample.Text = "e.g. Shopping";
            this.lblMOPExample.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // listMOP
            // 
            this.listMOP.FormattingEnabled = true;
            this.listMOP.ItemHeight = 16;
            this.listMOP.Location = new System.Drawing.Point(8, 82);
            this.listMOP.Name = "listMOP";
            this.listMOP.Size = new System.Drawing.Size(181, 84);
            this.listMOP.TabIndex = 0;
            this.listMOP.SelectedIndexChanged += new System.EventHandler(this.listMOP_SelectedIndexChanged);
            this.listMOP.Enter += new System.EventHandler(this.listMOP_Enter);
            this.listMOP.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listMOP_KeyDown);
            // 
            // btnAddMOP
            // 
            this.btnAddMOP.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddMOP.Location = new System.Drawing.Point(7, 59);
            this.btnAddMOP.Name = "btnAddMOP";
            this.btnAddMOP.Size = new System.Drawing.Size(183, 23);
            this.btnAddMOP.TabIndex = 4;
            this.btnAddMOP.Text = "Add";
            this.btnAddMOP.UseVisualStyleBackColor = true;
            this.btnAddMOP.Click += new System.EventHandler(this.btnAddMOP_Click);
            // 
            // grpSupplier
            // 
            this.grpSupplier.Controls.Add(this.btnSaveSupplier);
            this.grpSupplier.Controls.Add(this.btnUpdateSupplier);
            this.grpSupplier.Controls.Add(this.txtContactPerson);
            this.grpSupplier.Controls.Add(this.txtSupplierAddress);
            this.grpSupplier.Controls.Add(this.txtSupplier);
            this.grpSupplier.Controls.Add(this.txtContactNumber2);
            this.grpSupplier.Controls.Add(this.txtContactNumber1);
            this.grpSupplier.Controls.Add(this.lblContactNumber);
            this.grpSupplier.Controls.Add(this.lblContactPerson);
            this.grpSupplier.Controls.Add(this.btnAddSupplier);
            this.grpSupplier.Controls.Add(this.lblSupplierAddress);
            this.grpSupplier.Controls.Add(this.lblSupplier);
            this.grpSupplier.Controls.Add(this.listSupplier);
            this.grpSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSupplier.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpSupplier.Location = new System.Drawing.Point(631, 31);
            this.grpSupplier.Name = "grpSupplier";
            this.grpSupplier.Size = new System.Drawing.Size(196, 565);
            this.grpSupplier.TabIndex = 12;
            this.grpSupplier.TabStop = false;
            this.grpSupplier.Text = "List of Suppliers";
            // 
            // btnSaveSupplier
            // 
            this.btnSaveSupplier.Enabled = false;
            this.btnSaveSupplier.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSaveSupplier.Location = new System.Drawing.Point(8, 244);
            this.btnSaveSupplier.Name = "btnSaveSupplier";
            this.btnSaveSupplier.Size = new System.Drawing.Size(183, 23);
            this.btnSaveSupplier.TabIndex = 138;
            this.btnSaveSupplier.Text = "Save Changes";
            this.btnSaveSupplier.UseVisualStyleBackColor = true;
            this.btnSaveSupplier.Click += new System.EventHandler(this.btnSaveChanges_Click);
            // 
            // btnUpdateSupplier
            // 
            this.btnUpdateSupplier.Enabled = false;
            this.btnUpdateSupplier.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnUpdateSupplier.Location = new System.Drawing.Point(8, 219);
            this.btnUpdateSupplier.Name = "btnUpdateSupplier";
            this.btnUpdateSupplier.Size = new System.Drawing.Size(183, 23);
            this.btnUpdateSupplier.TabIndex = 137;
            this.btnUpdateSupplier.Text = "Update";
            this.btnUpdateSupplier.UseVisualStyleBackColor = true;
            this.btnUpdateSupplier.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // txtContactPerson
            // 
            this.txtContactPerson.Location = new System.Drawing.Point(6, 109);
            this.txtContactPerson.Name = "txtContactPerson";
            this.txtContactPerson.Size = new System.Drawing.Size(183, 22);
            this.txtContactPerson.TabIndex = 14;
            this.txtContactPerson.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtContactPerson.TextChanged += new System.EventHandler(this.txtContactPerson_TextChanged);
            this.txtContactPerson.Enter += new System.EventHandler(this.txtContactPerson_Enter);
            this.txtContactPerson.Leave += new System.EventHandler(this.txtContactPerson_Leave);
            // 
            // txtSupplierAddress
            // 
            this.txtSupplierAddress.Location = new System.Drawing.Point(6, 64);
            this.txtSupplierAddress.Name = "txtSupplierAddress";
            this.txtSupplierAddress.Size = new System.Drawing.Size(183, 22);
            this.txtSupplierAddress.TabIndex = 13;
            this.txtSupplierAddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSupplierAddress.TextChanged += new System.EventHandler(this.txtSupplierAddress_TextChanged);
            this.txtSupplierAddress.Enter += new System.EventHandler(this.txtSupplierAddress_Enter);
            this.txtSupplierAddress.Leave += new System.EventHandler(this.txtSupplierAddress_Leave);
            // 
            // txtSupplier
            // 
            this.txtSupplier.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtSupplier.Location = new System.Drawing.Point(6, 21);
            this.txtSupplier.Name = "txtSupplier";
            this.txtSupplier.Size = new System.Drawing.Size(183, 22);
            this.txtSupplier.TabIndex = 12;
            this.txtSupplier.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSupplier.TextChanged += new System.EventHandler(this.txtSupplier_TextChanged);
            this.txtSupplier.Enter += new System.EventHandler(this.txtSupplier_Enter);
            // 
            // txtContactNumber2
            // 
            this.txtContactNumber2.Location = new System.Drawing.Point(8, 176);
            this.txtContactNumber2.Name = "txtContactNumber2";
            this.txtContactNumber2.Size = new System.Drawing.Size(183, 22);
            this.txtContactNumber2.TabIndex = 16;
            this.txtContactNumber2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtContactNumber2.TextChanged += new System.EventHandler(this.txtContactNumber2_TextChanged);
            this.txtContactNumber2.Enter += new System.EventHandler(this.txtContactNumber2_Enter);
            this.txtContactNumber2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtContactNumber2_KeyPress);
            // 
            // txtContactNumber1
            // 
            this.txtContactNumber1.Location = new System.Drawing.Point(8, 152);
            this.txtContactNumber1.Name = "txtContactNumber1";
            this.txtContactNumber1.Size = new System.Drawing.Size(183, 22);
            this.txtContactNumber1.TabIndex = 15;
            this.txtContactNumber1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtContactNumber1.TextChanged += new System.EventHandler(this.txtContactNumber1_TextChanged);
            this.txtContactNumber1.Enter += new System.EventHandler(this.txtContactNumber1_Enter);
            this.txtContactNumber1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtContactNumber1_KeyPress);
            // 
            // lblContactNumber
            // 
            this.lblContactNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContactNumber.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblContactNumber.Location = new System.Drawing.Point(5, 199);
            this.lblContactNumber.Name = "lblContactNumber";
            this.lblContactNumber.Size = new System.Drawing.Size(185, 19);
            this.lblContactNumber.TabIndex = 136;
            this.lblContactNumber.Text = "Contact Number/s";
            this.lblContactNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblContactPerson
            // 
            this.lblContactPerson.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContactPerson.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblContactPerson.Location = new System.Drawing.Point(5, 129);
            this.lblContactPerson.Name = "lblContactPerson";
            this.lblContactPerson.Size = new System.Drawing.Size(185, 19);
            this.lblContactPerson.TabIndex = 134;
            this.lblContactPerson.Text = "Contact Person";
            this.lblContactPerson.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnAddSupplier
            // 
            this.btnAddSupplier.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddSupplier.Location = new System.Drawing.Point(8, 269);
            this.btnAddSupplier.Name = "btnAddSupplier";
            this.btnAddSupplier.Size = new System.Drawing.Size(183, 23);
            this.btnAddSupplier.TabIndex = 17;
            this.btnAddSupplier.Text = "Add";
            this.btnAddSupplier.UseVisualStyleBackColor = true;
            this.btnAddSupplier.Click += new System.EventHandler(this.btnAddSupplier_Click);
            // 
            // lblSupplierAddress
            // 
            this.lblSupplierAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierAddress.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSupplierAddress.Location = new System.Drawing.Point(5, 85);
            this.lblSupplierAddress.Name = "lblSupplierAddress";
            this.lblSupplierAddress.Size = new System.Drawing.Size(185, 19);
            this.lblSupplierAddress.TabIndex = 132;
            this.lblSupplierAddress.Text = "Supplier\'s Address";
            this.lblSupplierAddress.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSupplier
            // 
            this.lblSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplier.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSupplier.Location = new System.Drawing.Point(4, 41);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(185, 19);
            this.lblSupplier.TabIndex = 128;
            this.lblSupplier.Text = "Name of Supplier";
            this.lblSupplier.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // listSupplier
            // 
            this.listSupplier.FormattingEnabled = true;
            this.listSupplier.ItemHeight = 16;
            this.listSupplier.Location = new System.Drawing.Point(8, 296);
            this.listSupplier.Name = "listSupplier";
            this.listSupplier.Size = new System.Drawing.Size(183, 260);
            this.listSupplier.TabIndex = 0;
            this.listSupplier.SelectedIndexChanged += new System.EventHandler(this.listSupplier_SelectedIndexChanged);
            this.listSupplier.Enter += new System.EventHandler(this.listSupplier_Enter);
            this.listSupplier.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listSupplier_KeyDown);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtOfficer);
            this.groupBox1.Controls.Add(this.listOfficer);
            this.groupBox1.Controls.Add(this.btnAddOfficer);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBox1.Location = new System.Drawing.Point(225, 213);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(196, 176);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Officer List";
            // 
            // txtOfficer
            // 
            this.txtOfficer.Location = new System.Drawing.Point(6, 22);
            this.txtOfficer.Name = "txtOfficer";
            this.txtOfficer.Size = new System.Drawing.Size(183, 22);
            this.txtOfficer.TabIndex = 7;
            this.txtOfficer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtOfficer.TextChanged += new System.EventHandler(this.txtOfficer_TextChanged);
            this.txtOfficer.Enter += new System.EventHandler(this.txtOfficer_Enter);
            this.txtOfficer.Leave += new System.EventHandler(this.txtOfficer_Leave);
            // 
            // listOfficer
            // 
            this.listOfficer.FormattingEnabled = true;
            this.listOfficer.ItemHeight = 16;
            this.listOfficer.Location = new System.Drawing.Point(6, 68);
            this.listOfficer.Name = "listOfficer";
            this.listOfficer.Size = new System.Drawing.Size(183, 100);
            this.listOfficer.TabIndex = 0;
            this.listOfficer.SelectedIndexChanged += new System.EventHandler(this.listOfficer_SelectedIndexChanged);
            this.listOfficer.Enter += new System.EventHandler(this.listOfficer_Enter);
            this.listOfficer.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listOfficer_KeyDown);
            // 
            // btnAddOfficer
            // 
            this.btnAddOfficer.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddOfficer.Location = new System.Drawing.Point(6, 45);
            this.btnAddOfficer.Name = "btnAddOfficer";
            this.btnAddOfficer.Size = new System.Drawing.Size(183, 23);
            this.btnAddOfficer.TabIndex = 8;
            this.btnAddOfficer.Text = "Add";
            this.btnAddOfficer.UseVisualStyleBackColor = true;
            this.btnAddOfficer.Click += new System.EventHandler(this.btnAddOfficer_Click);
            // 
            // grpItemDescription
            // 
            this.grpItemDescription.Controls.Add(this.btnSaveDescription);
            this.grpItemDescription.Controls.Add(this.btnUpdateDescription);
            this.grpItemDescription.Controls.Add(this.lblSuggestedUnitCost);
            this.grpItemDescription.Controls.Add(this.txtUnitCost);
            this.grpItemDescription.Controls.Add(this.txtItemDescription);
            this.grpItemDescription.Controls.Add(this.btnAddItemDescription);
            this.grpItemDescription.Controls.Add(this.listItemDescription);
            this.grpItemDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpItemDescription.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpItemDescription.Location = new System.Drawing.Point(227, 395);
            this.grpItemDescription.Name = "grpItemDescription";
            this.grpItemDescription.Size = new System.Drawing.Size(398, 201);
            this.grpItemDescription.TabIndex = 18;
            this.grpItemDescription.TabStop = false;
            this.grpItemDescription.Text = "Item Description";
            // 
            // btnSaveDescription
            // 
            this.btnSaveDescription.Enabled = false;
            this.btnSaveDescription.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSaveDescription.Location = new System.Drawing.Point(122, 85);
            this.btnSaveDescription.Name = "btnSaveDescription";
            this.btnSaveDescription.Size = new System.Drawing.Size(158, 23);
            this.btnSaveDescription.TabIndex = 130;
            this.btnSaveDescription.Text = "Save Changes";
            this.btnSaveDescription.UseVisualStyleBackColor = true;
            this.btnSaveDescription.Click += new System.EventHandler(this.btnSaveDescription_Click);
            // 
            // btnUpdateDescription
            // 
            this.btnUpdateDescription.Enabled = false;
            this.btnUpdateDescription.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnUpdateDescription.Location = new System.Drawing.Point(4, 85);
            this.btnUpdateDescription.Name = "btnUpdateDescription";
            this.btnUpdateDescription.Size = new System.Drawing.Size(111, 23);
            this.btnUpdateDescription.TabIndex = 129;
            this.btnUpdateDescription.Text = "Update";
            this.btnUpdateDescription.UseVisualStyleBackColor = true;
            this.btnUpdateDescription.Click += new System.EventHandler(this.btnUpdateDescription_Click);
            // 
            // lblSuggestedUnitCost
            // 
            this.lblSuggestedUnitCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSuggestedUnitCost.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSuggestedUnitCost.Location = new System.Drawing.Point(6, 44);
            this.lblSuggestedUnitCost.Name = "lblSuggestedUnitCost";
            this.lblSuggestedUnitCost.Size = new System.Drawing.Size(384, 19);
            this.lblSuggestedUnitCost.TabIndex = 128;
            this.lblSuggestedUnitCost.Text = "Suggested Unit Cost:";
            this.lblSuggestedUnitCost.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtUnitCost
            // 
            this.txtUnitCost.Location = new System.Drawing.Point(4, 62);
            this.txtUnitCost.Name = "txtUnitCost";
            this.txtUnitCost.Size = new System.Drawing.Size(387, 22);
            this.txtUnitCost.TabIndex = 19;
            this.txtUnitCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtUnitCost.TextChanged += new System.EventHandler(this.txtUnitCost_TextChanged);
            this.txtUnitCost.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUnitCost_KeyPress);
            // 
            // txtItemDescription
            // 
            this.txtItemDescription.Location = new System.Drawing.Point(4, 21);
            this.txtItemDescription.Name = "txtItemDescription";
            this.txtItemDescription.Size = new System.Drawing.Size(387, 22);
            this.txtItemDescription.TabIndex = 18;
            this.txtItemDescription.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtItemDescription.TextChanged += new System.EventHandler(this.txtItemDescription_TextChanged);
            this.txtItemDescription.Enter += new System.EventHandler(this.txtItemDescription_Enter);
            this.txtItemDescription.Leave += new System.EventHandler(this.txtItemDescription_Leave);
            // 
            // btnAddItemDescription
            // 
            this.btnAddItemDescription.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddItemDescription.Location = new System.Drawing.Point(287, 85);
            this.btnAddItemDescription.Name = "btnAddItemDescription";
            this.btnAddItemDescription.Size = new System.Drawing.Size(105, 23);
            this.btnAddItemDescription.TabIndex = 20;
            this.btnAddItemDescription.Text = "Add";
            this.btnAddItemDescription.UseVisualStyleBackColor = true;
            this.btnAddItemDescription.Click += new System.EventHandler(this.btnAddItemDescription_Click);
            // 
            // listItemDescription
            // 
            this.listItemDescription.FormattingEnabled = true;
            this.listItemDescription.ItemHeight = 16;
            this.listItemDescription.Location = new System.Drawing.Point(4, 109);
            this.listItemDescription.Name = "listItemDescription";
            this.listItemDescription.Size = new System.Drawing.Size(388, 84);
            this.listItemDescription.TabIndex = 0;
            this.listItemDescription.SelectedIndexChanged += new System.EventHandler(this.listItemDescription_SelectedIndexChanged);
            this.listItemDescription.Enter += new System.EventHandler(this.listItemDescription_Enter);
            this.listItemDescription.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listItemDescription_KeyDown);
            // 
            // UserControl_Setup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.Controls.Add(this.grpOfficers);
            this.Controls.Add(this.grpItemDescription);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grpSupplier);
            this.Controls.Add(this.grpMOP);
            this.Controls.Add(this.lblMsg);
            this.Controls.Add(this.grpItemCategory);
            this.Controls.Add(this.grpDepartment);
            this.Controls.Add(this.grpUnit);
            this.Name = "UserControl_Setup";
            this.Size = new System.Drawing.Size(834, 634);
            this.Load += new System.EventHandler(this.UserControl_Setup_Load);
            this.grpUnit.ResumeLayout(false);
            this.grpUnit.PerformLayout();
            this.grpDepartment.ResumeLayout(false);
            this.grpDepartment.PerformLayout();
            this.grpItemCategory.ResumeLayout(false);
            this.grpItemCategory.PerformLayout();
            this.grpOfficers.ResumeLayout(false);
            this.grpOfficers.PerformLayout();
            this.grpMOP.ResumeLayout(false);
            this.grpMOP.PerformLayout();
            this.grpSupplier.ResumeLayout(false);
            this.grpSupplier.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grpItemDescription.ResumeLayout(false);
            this.grpItemDescription.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpUnit;
        private System.Windows.Forms.GroupBox grpDepartment;
        private System.Windows.Forms.GroupBox grpItemCategory;
        private System.Windows.Forms.Button btnAddUnit;
        private System.Windows.Forms.TextBox txtUnit;
        private System.Windows.Forms.TextBox txtItemCategory;
        private System.Windows.Forms.Button btnAddItemCategory;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.Button btnAddDepartment;
        private System.Windows.Forms.TextBox txtInitial;
        private System.Windows.Forms.GroupBox grpOfficers;
        private System.Windows.Forms.Label lblMayor;
        private System.Windows.Forms.Label lblBarcodeInstruction;
        private System.Windows.Forms.LinkLabel btnSave;
        private System.Windows.Forms.LinkLabel btnEdit;
        private System.Windows.Forms.ProgressBar progMsg;
        private System.Windows.Forms.Label lblUnitExample;
        private System.Windows.Forms.Label lblDepartmentExample;
        private System.Windows.Forms.Label lblItemCategoryExample;
        private System.Windows.Forms.Label lblTreasurer;
        private System.Windows.Forms.Label lblViceMayor;
        private System.Windows.Forms.GroupBox grpMOP;
        private System.Windows.Forms.TextBox txtMOP;
        private System.Windows.Forms.Label lblMOPExample;
        private System.Windows.Forms.Button btnAddMOP;
        private System.Windows.Forms.GroupBox grpSupplier;
        private System.Windows.Forms.Button btnAddSupplier;
        private System.Windows.Forms.TextBox txtSupplierAddress;
        private System.Windows.Forms.Label lblSupplierAddress;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.TextBox txtSupplier;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtOfficer;
        private System.Windows.Forms.Button btnAddOfficer;
        private System.Windows.Forms.TextBox txtContactNumber1;
        private System.Windows.Forms.Label lblContactNumber;
        private System.Windows.Forms.TextBox txtContactPerson;
        private System.Windows.Forms.Label lblContactPerson;
        private System.Windows.Forms.TextBox txtContactNumber2;
        private System.Windows.Forms.Button btnUpdateSupplier;
        private System.Windows.Forms.Button btnSaveSupplier;
        public System.Windows.Forms.ListBox listUnit;
        public System.Windows.Forms.ListBox listItemCategory;
        public System.Windows.Forms.ListBox listDepartment;
        public System.Windows.Forms.TextBox txtMayor;
        public System.Windows.Forms.TextBox txtTreasurer;
        public System.Windows.Forms.TextBox txtViceMayor;
        public System.Windows.Forms.ListBox listMOP;
        public System.Windows.Forms.ListBox listSupplier;
        public System.Windows.Forms.ListBox listOfficer;
        public System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.GroupBox grpItemDescription;
        private System.Windows.Forms.TextBox txtItemDescription;
        public System.Windows.Forms.ListBox listItemDescription;
        private System.Windows.Forms.Button btnAddItemDescription;
        private System.Windows.Forms.TextBox txtUnitCost;
        private System.Windows.Forms.Label lblSuggestedUnitCost;
        private System.Windows.Forms.Button btnSaveDescription;
        private System.Windows.Forms.Button btnUpdateDescription;
        public System.Windows.Forms.Timer timerMsg;
    }
}
