namespace Stock_Monitoring_System
{
    partial class UserControl_Purchase_Request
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cboUnit = new System.Windows.Forms.ComboBox();
            this.lblMsg = new System.Windows.Forms.Label();
            this.btnSaveAndPrint = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dgItems = new System.Windows.Forms.DataGridView();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblUnitCost = new System.Windows.Forms.Label();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblUnit = new System.Windows.Forms.Label();
            this.lblItemNo = new System.Windows.Forms.Label();
            this.progMsg = new System.Windows.Forms.ProgressBar();
            this.dateTimeToday = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.lblRequestedBy = new System.Windows.Forms.Label();
            this.txtRqstdByDesignation = new System.Windows.Forms.TextBox();
            this.lblRqstdByDesignation = new System.Windows.Forms.Label();
            this.lblPurpose = new System.Windows.Forms.Label();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.lineShape1 = new Microsoft.VisualBasic.PowerPacks.LineShape();
            this.txtPurpose = new System.Windows.Forms.TextBox();
            this.timerMsg = new System.Windows.Forms.Timer(this.components);
            this.cboApprovedBy = new System.Windows.Forms.ComboBox();
            this.lblApprovedBy = new System.Windows.Forms.Label();
            this.lblItemCategory = new System.Windows.Forms.Label();
            this.cboItemCategory = new System.Windows.Forms.ComboBox();
            this.txtRequestedBy = new System.Windows.Forms.TextBox();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.cboDescription = new System.Windows.Forms.ComboBox();
            this.txtUnitCost = new System.Windows.Forms.TextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnPreview = new System.Windows.Forms.Button();
            this.lblPRNo = new System.Windows.Forms.Label();
            this.btnViewProcessedPRs = new System.Windows.Forms.Button();
            this.grpProcessedPRs = new System.Windows.Forms.GroupBox();
            this.btnModify = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.PictureBox();
            this.dgProcessedPRs = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).BeginInit();
            this.grpProcessedPRs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgProcessedPRs)).BeginInit();
            this.SuspendLayout();
            // 
            // cboUnit
            // 
            this.cboUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboUnit.FormattingEnabled = true;
            this.cboUnit.Location = new System.Drawing.Point(268, 257);
            this.cboUnit.Name = "cboUnit";
            this.cboUnit.Size = new System.Drawing.Size(147, 26);
            this.cboUnit.TabIndex = 9;
            this.cboUnit.SelectedIndexChanged += new System.EventHandler(this.cboUnit_SelectedIndexChanged);
            // 
            // lblMsg
            // 
            this.lblMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMsg.ForeColor = System.Drawing.Color.LightCoral;
            this.lblMsg.Location = new System.Drawing.Point(14, 591);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(271, 28);
            this.lblMsg.TabIndex = 182;
            // 
            // btnSaveAndPrint
            // 
            this.btnSaveAndPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveAndPrint.Location = new System.Drawing.Point(681, 590);
            this.btnSaveAndPrint.Name = "btnSaveAndPrint";
            this.btnSaveAndPrint.Size = new System.Drawing.Size(138, 28);
            this.btnSaveAndPrint.TabIndex = 13;
            this.btnSaveAndPrint.Text = "&Save and Print";
            this.btnSaveAndPrint.UseVisualStyleBackColor = true;
            this.btnSaveAndPrint.Click += new System.EventHandler(this.btnSaveAndPrint_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(753, 330);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(67, 28);
            this.btnAdd.TabIndex = 12;
            this.btnAdd.Text = "&Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dgItems
            // 
            this.dgItems.AllowUserToAddRows = false;
            this.dgItems.AllowUserToDeleteRows = false;
            this.dgItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgItems.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgItems.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgItems.Enabled = false;
            this.dgItems.Location = new System.Drawing.Point(18, 359);
            this.dgItems.Name = "dgItems";
            this.dgItems.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgItems.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgItems.RowHeadersVisible = false;
            this.dgItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgItems.Size = new System.Drawing.Size(802, 225);
            this.dgItems.TabIndex = 181;
            this.dgItems.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgItems_CellClick);
            this.dgItems.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgItems_RowsAdded);
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDescription.Location = new System.Drawing.Point(22, 228);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(83, 18);
            this.lblDescription.TabIndex = 180;
            this.lblDescription.Text = "Description";
            // 
            // txtAmount
            // 
            this.txtAmount.Enabled = false;
            this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount.Location = new System.Drawing.Point(589, 287);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(147, 24);
            this.txtAmount.TabIndex = 178;
            this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmount.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblAmount.Location = new System.Drawing.Point(494, 293);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(59, 18);
            this.lblAmount.TabIndex = 179;
            this.lblAmount.Text = "Amount";
            // 
            // lblUnitCost
            // 
            this.lblUnitCost.AutoSize = true;
            this.lblUnitCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnitCost.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblUnitCost.Location = new System.Drawing.Point(494, 260);
            this.lblUnitCost.Name = "lblUnitCost";
            this.lblUnitCost.Size = new System.Drawing.Size(70, 18);
            this.lblUnitCost.TabIndex = 177;
            this.lblUnitCost.Text = "Unit Cost";
            // 
            // txtQty
            // 
            this.txtQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQty.Location = new System.Drawing.Point(268, 289);
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(147, 24);
            this.txtQty.TabIndex = 10;
            this.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtQty.TextChanged += new System.EventHandler(this.txtQty_TextChanged);
            this.txtQty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQty_KeyPress);
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantity.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblQuantity.Location = new System.Drawing.Point(187, 290);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(62, 18);
            this.lblQuantity.TabIndex = 176;
            this.lblQuantity.Text = "Quantity";
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnit.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblUnit.Location = new System.Drawing.Point(187, 260);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(34, 18);
            this.lblUnit.TabIndex = 175;
            this.lblUnit.Text = "Unit";
            // 
            // lblItemNo
            // 
            this.lblItemNo.AutoSize = true;
            this.lblItemNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemNo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblItemNo.Location = new System.Drawing.Point(15, 334);
            this.lblItemNo.Name = "lblItemNo";
            this.lblItemNo.Size = new System.Drawing.Size(131, 18);
            this.lblItemNo.TabIndex = 174;
            this.lblItemNo.Text = "Total no. of items: ";
            // 
            // progMsg
            // 
            this.progMsg.Location = new System.Drawing.Point(18, 399);
            this.progMsg.Name = "progMsg";
            this.progMsg.Size = new System.Drawing.Size(603, 23);
            this.progMsg.TabIndex = 183;
            // 
            // dateTimeToday
            // 
            this.dateTimeToday.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimeToday.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimeToday.Location = new System.Drawing.Point(114, 64);
            this.dateTimeToday.MinDate = new System.DateTime(2005, 12, 1, 0, 0, 0, 0);
            this.dateTimeToday.Name = "dateTimeToday";
            this.dateTimeToday.Size = new System.Drawing.Size(175, 24);
            this.dateTimeToday.TabIndex = 2;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDate.Location = new System.Drawing.Point(23, 69);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(39, 18);
            this.lblDate.TabIndex = 193;
            this.lblDate.Text = "Date";
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartment.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDepartment.Location = new System.Drawing.Point(23, 37);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(85, 18);
            this.lblDepartment.TabIndex = 189;
            this.lblDepartment.Text = "Department";
            // 
            // lblRequestedBy
            // 
            this.lblRequestedBy.AutoSize = true;
            this.lblRequestedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequestedBy.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblRequestedBy.Location = new System.Drawing.Point(346, 34);
            this.lblRequestedBy.Name = "lblRequestedBy";
            this.lblRequestedBy.Size = new System.Drawing.Size(100, 18);
            this.lblRequestedBy.TabIndex = 199;
            this.lblRequestedBy.Text = "Requested By";
            // 
            // txtRqstdByDesignation
            // 
            this.txtRqstdByDesignation.Enabled = false;
            this.txtRqstdByDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRqstdByDesignation.Location = new System.Drawing.Point(452, 60);
            this.txtRqstdByDesignation.Multiline = true;
            this.txtRqstdByDesignation.Name = "txtRqstdByDesignation";
            this.txtRqstdByDesignation.Size = new System.Drawing.Size(356, 24);
            this.txtRqstdByDesignation.TabIndex = 4;
            this.txtRqstdByDesignation.Leave += new System.EventHandler(this.txtRqstdByDesignation_Leave);
            // 
            // lblRqstdByDesignation
            // 
            this.lblRqstdByDesignation.AutoSize = true;
            this.lblRqstdByDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRqstdByDesignation.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblRqstdByDesignation.Location = new System.Drawing.Point(346, 64);
            this.lblRqstdByDesignation.Name = "lblRqstdByDesignation";
            this.lblRqstdByDesignation.Size = new System.Drawing.Size(86, 18);
            this.lblRqstdByDesignation.TabIndex = 201;
            this.lblRqstdByDesignation.Text = "Designation";
            // 
            // lblPurpose
            // 
            this.lblPurpose.AutoSize = true;
            this.lblPurpose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPurpose.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPurpose.Location = new System.Drawing.Point(22, 109);
            this.lblPurpose.Name = "lblPurpose";
            this.lblPurpose.Size = new System.Drawing.Size(64, 18);
            this.lblPurpose.TabIndex = 206;
            this.lblPurpose.Text = "Purpose";
            // 
            // shapeContainer1
            // 
            this.shapeContainer1.Location = new System.Drawing.Point(0, 0);
            this.shapeContainer1.Margin = new System.Windows.Forms.Padding(0);
            this.shapeContainer1.Name = "shapeContainer1";
            this.shapeContainer1.Shapes.AddRange(new Microsoft.VisualBasic.PowerPacks.Shape[] {
            this.lineShape1});
            this.shapeContainer1.Size = new System.Drawing.Size(834, 634);
            this.shapeContainer1.TabIndex = 208;
            this.shapeContainer1.TabStop = false;
            // 
            // lineShape1
            // 
            this.lineShape1.Name = "lineShape1";
            this.lineShape1.X1 = 12;
            this.lineShape1.X2 = 823;
            this.lineShape1.Y1 = 202;
            this.lineShape1.Y2 = 202;
            // 
            // txtPurpose
            // 
            this.txtPurpose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPurpose.Location = new System.Drawing.Point(114, 101);
            this.txtPurpose.Multiline = true;
            this.txtPurpose.Name = "txtPurpose";
            this.txtPurpose.Size = new System.Drawing.Size(332, 76);
            this.txtPurpose.TabIndex = 5;
            this.txtPurpose.TextChanged += new System.EventHandler(this.txtPurpose_TextChanged);
            // 
            // timerMsg
            // 
            this.timerMsg.Interval = 50;
            this.timerMsg.Tick += new System.EventHandler(this.timerMsg_Tick);
            // 
            // cboApprovedBy
            // 
            this.cboApprovedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboApprovedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboApprovedBy.FormattingEnabled = true;
            this.cboApprovedBy.Location = new System.Drawing.Point(594, 112);
            this.cboApprovedBy.Name = "cboApprovedBy";
            this.cboApprovedBy.Size = new System.Drawing.Size(214, 26);
            this.cboApprovedBy.TabIndex = 6;
            // 
            // lblApprovedBy
            // 
            this.lblApprovedBy.AutoSize = true;
            this.lblApprovedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApprovedBy.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblApprovedBy.Location = new System.Drawing.Point(458, 115);
            this.lblApprovedBy.Name = "lblApprovedBy";
            this.lblApprovedBy.Size = new System.Drawing.Size(130, 18);
            this.lblApprovedBy.TabIndex = 210;
            this.lblApprovedBy.Text = "To be approved by";
            // 
            // lblItemCategory
            // 
            this.lblItemCategory.AutoSize = true;
            this.lblItemCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemCategory.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblItemCategory.Location = new System.Drawing.Point(458, 149);
            this.lblItemCategory.Name = "lblItemCategory";
            this.lblItemCategory.Size = new System.Drawing.Size(100, 18);
            this.lblItemCategory.TabIndex = 212;
            this.lblItemCategory.Text = "Item Category";
            this.lblItemCategory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboItemCategory
            // 
            this.cboItemCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboItemCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboItemCategory.FormattingEnabled = true;
            this.cboItemCategory.Location = new System.Drawing.Point(594, 146);
            this.cboItemCategory.Name = "cboItemCategory";
            this.cboItemCategory.Size = new System.Drawing.Size(214, 26);
            this.cboItemCategory.TabIndex = 7;
            // 
            // txtRequestedBy
            // 
            this.txtRequestedBy.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRequestedBy.Enabled = false;
            this.txtRequestedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRequestedBy.Location = new System.Drawing.Point(452, 31);
            this.txtRequestedBy.Multiline = true;
            this.txtRequestedBy.Name = "txtRequestedBy";
            this.txtRequestedBy.Size = new System.Drawing.Size(356, 24);
            this.txtRequestedBy.TabIndex = 3;
            // 
            // txtDepartment
            // 
            this.txtDepartment.Enabled = false;
            this.txtDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDepartment.Location = new System.Drawing.Point(114, 34);
            this.txtDepartment.Multiline = true;
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(175, 24);
            this.txtDepartment.TabIndex = 1;
            // 
            // cboDescription
            // 
            this.cboDescription.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboDescription.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDescription.FormattingEnabled = true;
            this.cboDescription.IntegralHeight = false;
            this.cboDescription.Location = new System.Drawing.Point(142, 226);
            this.cboDescription.Name = "cboDescription";
            this.cboDescription.Size = new System.Drawing.Size(666, 26);
            this.cboDescription.TabIndex = 8;
            this.cboDescription.SelectedIndexChanged += new System.EventHandler(this.cboDescription_SelectedIndexChanged);
            // 
            // txtUnitCost
            // 
            this.txtUnitCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUnitCost.Location = new System.Drawing.Point(589, 257);
            this.txtUnitCost.Name = "txtUnitCost";
            this.txtUnitCost.Size = new System.Drawing.Size(147, 24);
            this.txtUnitCost.TabIndex = 11;
            this.txtUnitCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtUnitCost.TextChanged += new System.EventHandler(this.txtUnitCost_TextChanged);
            this.txtUnitCost.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUnitCost_KeyPress);
            // 
            // btnDelete
            // 
            this.btnDelete.Enabled = false;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(609, 330);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(67, 28);
            this.btnDelete.TabIndex = 217;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnOK
            // 
            this.btnOK.Enabled = false;
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOK.Location = new System.Drawing.Point(682, 330);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(67, 28);
            this.btnOK.TabIndex = 219;
            this.btnOK.Text = "&OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnPreview
            // 
            this.btnPreview.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPreview.Location = new System.Drawing.Point(555, 590);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(121, 28);
            this.btnPreview.TabIndex = 220;
            this.btnPreview.Text = "&Preview";
            this.btnPreview.UseVisualStyleBackColor = true;
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // lblPRNo
            // 
            this.lblPRNo.Location = new System.Drawing.Point(111, 8);
            this.lblPRNo.Name = "lblPRNo";
            this.lblPRNo.Size = new System.Drawing.Size(100, 23);
            this.lblPRNo.TabIndex = 221;
            this.lblPRNo.Visible = false;
            // 
            // btnViewProcessedPRs
            // 
            this.btnViewProcessedPRs.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewProcessedPRs.Location = new System.Drawing.Point(291, 590);
            this.btnViewProcessedPRs.Name = "btnViewProcessedPRs";
            this.btnViewProcessedPRs.Size = new System.Drawing.Size(258, 28);
            this.btnViewProcessedPRs.TabIndex = 222;
            this.btnViewProcessedPRs.Text = "&View Processed and Rejected PRs";
            this.btnViewProcessedPRs.UseVisualStyleBackColor = true;
            this.btnViewProcessedPRs.Click += new System.EventHandler(this.btnViewProcessedPRs_Click);
            // 
            // grpProcessedPRs
            // 
            this.grpProcessedPRs.Controls.Add(this.btnModify);
            this.grpProcessedPRs.Controls.Add(this.btnView);
            this.grpProcessedPRs.Controls.Add(this.btnClose);
            this.grpProcessedPRs.Controls.Add(this.dgProcessedPRs);
            this.grpProcessedPRs.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpProcessedPRs.Location = new System.Drawing.Point(5, 7);
            this.grpProcessedPRs.Name = "grpProcessedPRs";
            this.grpProcessedPRs.Size = new System.Drawing.Size(819, 612);
            this.grpProcessedPRs.TabIndex = 223;
            this.grpProcessedPRs.TabStop = false;
            this.grpProcessedPRs.Text = "Processed Purchase Requests";
            this.grpProcessedPRs.Visible = false;
            // 
            // btnModify
            // 
            this.btnModify.Enabled = false;
            this.btnModify.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModify.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnModify.Location = new System.Drawing.Point(726, 576);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(84, 28);
            this.btnModify.TabIndex = 253;
            this.btnModify.Text = "&Modify";
            this.btnModify.UseVisualStyleBackColor = true;
            this.btnModify.Visible = false;
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);
            // 
            // btnView
            // 
            this.btnView.Enabled = false;
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnView.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnView.Location = new System.Drawing.Point(726, 576);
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
            // dgProcessedPRs
            // 
            this.dgProcessedPRs.AllowUserToAddRows = false;
            this.dgProcessedPRs.AllowUserToDeleteRows = false;
            this.dgProcessedPRs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgProcessedPRs.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgProcessedPRs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgProcessedPRs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgProcessedPRs.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgProcessedPRs.Location = new System.Drawing.Point(8, 31);
            this.dgProcessedPRs.Name = "dgProcessedPRs";
            this.dgProcessedPRs.ReadOnly = true;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgProcessedPRs.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgProcessedPRs.RowHeadersVisible = false;
            this.dgProcessedPRs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgProcessedPRs.Size = new System.Drawing.Size(802, 541);
            this.dgProcessedPRs.TabIndex = 182;
            this.dgProcessedPRs.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgProcessedPRs_CellClick);
            // 
            // UserControl_Purchase_Request
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.Controls.Add(this.grpProcessedPRs);
            this.Controls.Add(this.btnViewProcessedPRs);
            this.Controls.Add(this.lblPRNo);
            this.Controls.Add(this.btnPreview);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.txtUnitCost);
            this.Controls.Add(this.cboDescription);
            this.Controls.Add(this.txtDepartment);
            this.Controls.Add(this.txtRequestedBy);
            this.Controls.Add(this.cboItemCategory);
            this.Controls.Add(this.lblItemCategory);
            this.Controls.Add(this.cboApprovedBy);
            this.Controls.Add(this.lblApprovedBy);
            this.Controls.Add(this.dgItems);
            this.Controls.Add(this.txtPurpose);
            this.Controls.Add(this.lblPurpose);
            this.Controls.Add(this.txtRqstdByDesignation);
            this.Controls.Add(this.lblRqstdByDesignation);
            this.Controls.Add(this.lblRequestedBy);
            this.Controls.Add(this.dateTimeToday);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblDepartment);
            this.Controls.Add(this.cboUnit);
            this.Controls.Add(this.lblMsg);
            this.Controls.Add(this.btnSaveAndPrint);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.lblUnitCost);
            this.Controls.Add(this.txtQty);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.lblUnit);
            this.Controls.Add(this.lblItemNo);
            this.Controls.Add(this.shapeContainer1);
            this.Controls.Add(this.progMsg);
            this.Name = "UserControl_Purchase_Request";
            this.Size = new System.Drawing.Size(834, 634);
            this.Load += new System.EventHandler(this.UserControl_Purchase_Request_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).EndInit();
            this.grpProcessedPRs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgProcessedPRs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboUnit;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.Button btnSaveAndPrint;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dgItems;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblUnitCost;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.Label lblItemNo;
        private System.Windows.Forms.ProgressBar progMsg;
        private System.Windows.Forms.DateTimePicker dateTimeToday;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label lblRequestedBy;
        private System.Windows.Forms.TextBox txtRqstdByDesignation;
        private System.Windows.Forms.Label lblRqstdByDesignation;
        private System.Windows.Forms.Label lblPurpose;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private Microsoft.VisualBasic.PowerPacks.LineShape lineShape1;
        private System.Windows.Forms.TextBox txtPurpose;
        private System.Windows.Forms.Timer timerMsg;
        private System.Windows.Forms.ComboBox cboApprovedBy;
        private System.Windows.Forms.Label lblApprovedBy;
        private System.Windows.Forms.Label lblItemCategory;
        private System.Windows.Forms.ComboBox cboItemCategory;
        private System.Windows.Forms.TextBox txtRequestedBy;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.ComboBox cboDescription;
        private System.Windows.Forms.TextBox txtUnitCost;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Label lblPRNo;
        private System.Windows.Forms.Button btnViewProcessedPRs;
        private System.Windows.Forms.GroupBox grpProcessedPRs;
        private System.Windows.Forms.DataGridView dgProcessedPRs;
        private System.Windows.Forms.PictureBox btnClose;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnModify;
    }
}
