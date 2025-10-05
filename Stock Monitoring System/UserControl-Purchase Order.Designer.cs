namespace Stock_Monitoring_System
{
    partial class UserControl_Purchase_Order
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle24 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.txtPONo = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblPONo = new System.Windows.Forms.Label();
            this.cboMOP = new System.Windows.Forms.ComboBox();
            this.lblMOP = new System.Windows.Forms.Label();
            this.dateTimeToday = new System.Windows.Forms.DateTimePicker();
            this.txtPRNo = new System.Windows.Forms.TextBox();
            this.lblPRNo = new System.Windows.Forms.Label();
            this.dateTimeDOD = new System.Windows.Forms.DateTimePicker();
            this.txtPOD = new System.Windows.Forms.TextBox();
            this.lblDOD = new System.Windows.Forms.Label();
            this.lblPOD = new System.Windows.Forms.Label();
            this.dgItems = new System.Windows.Forms.DataGridView();
            this.btnSaveAndPrint = new System.Windows.Forms.Button();
            this.progMsg = new System.Windows.Forms.ProgressBar();
            this.timerMsg = new System.Windows.Forms.Timer(this.components);
            this.lblMsg = new System.Windows.Forms.Label();
            this.dgGeneratedReports = new System.Windows.Forms.DataGridView();
            this.btnCreate = new System.Windows.Forms.Button();
            this.grpWindow = new System.Windows.Forms.GroupBox();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.lineDivider1 = new Microsoft.VisualBasic.PowerPacks.LineShape();
            this.txtSupplierAddress = new System.Windows.Forms.TextBox();
            this.cboSupplier = new System.Windows.Forms.ComboBox();
            this.btnPreview = new System.Windows.Forms.Button();
            this.btnViewProcessedPOs = new System.Windows.Forms.Button();
            this.grpProcessedPOs = new System.Windows.Forms.GroupBox();
            this.btnView = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.PictureBox();
            this.dgProcessedPOs = new System.Windows.Forms.DataGridView();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgGeneratedReports)).BeginInit();
            this.grpWindow.SuspendLayout();
            this.grpProcessedPOs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgProcessedPOs)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblAddress.Location = new System.Drawing.Point(12, 58);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(62, 18);
            this.lblAddress.TabIndex = 114;
            this.lblAddress.Text = "Address";
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplier.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSupplier.Location = new System.Drawing.Point(11, 23);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(61, 18);
            this.lblSupplier.TabIndex = 113;
            this.lblSupplier.Text = "Supplier";
            // 
            // txtPONo
            // 
            this.txtPONo.Enabled = false;
            this.txtPONo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPONo.Location = new System.Drawing.Point(646, 19);
            this.txtPONo.Name = "txtPONo";
            this.txtPONo.Size = new System.Drawing.Size(172, 24);
            this.txtPONo.TabIndex = 115;
            this.txtPONo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(474, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 18);
            this.label1.TabIndex = 118;
            this.label1.Text = "Date";
            // 
            // lblPONo
            // 
            this.lblPONo.AutoSize = true;
            this.lblPONo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPONo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPONo.Location = new System.Drawing.Point(473, 22);
            this.lblPONo.Name = "lblPONo";
            this.lblPONo.Size = new System.Drawing.Size(66, 18);
            this.lblPONo.TabIndex = 117;
            this.lblPONo.Text = "P.O. No.";
            // 
            // cboMOP
            // 
            this.cboMOP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMOP.Enabled = false;
            this.cboMOP.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboMOP.FormattingEnabled = true;
            this.cboMOP.Location = new System.Drawing.Point(646, 79);
            this.cboMOP.Name = "cboMOP";
            this.cboMOP.Size = new System.Drawing.Size(172, 26);
            this.cboMOP.TabIndex = 3;
            this.cboMOP.SelectedIndexChanged += new System.EventHandler(this.cboMOP_SelectedIndexChanged);
            // 
            // lblMOP
            // 
            this.lblMOP.AutoSize = true;
            this.lblMOP.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMOP.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblMOP.Location = new System.Drawing.Point(474, 82);
            this.lblMOP.Name = "lblMOP";
            this.lblMOP.Size = new System.Drawing.Size(153, 18);
            this.lblMOP.TabIndex = 133;
            this.lblMOP.Text = "Mode of Procurement";
            // 
            // dateTimeToday
            // 
            this.dateTimeToday.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimeToday.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimeToday.Location = new System.Drawing.Point(646, 49);
            this.dateTimeToday.MinDate = new System.DateTime(2005, 12, 1, 0, 0, 0, 0);
            this.dateTimeToday.Name = "dateTimeToday";
            this.dateTimeToday.Size = new System.Drawing.Size(172, 24);
            this.dateTimeToday.TabIndex = 134;
            // 
            // txtPRNo
            // 
            this.txtPRNo.Enabled = false;
            this.txtPRNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPRNo.Location = new System.Drawing.Point(646, 111);
            this.txtPRNo.Name = "txtPRNo";
            this.txtPRNo.Size = new System.Drawing.Size(173, 24);
            this.txtPRNo.TabIndex = 135;
            this.txtPRNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblPRNo
            // 
            this.lblPRNo.AutoSize = true;
            this.lblPRNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPRNo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPRNo.Location = new System.Drawing.Point(474, 114);
            this.lblPRNo.Name = "lblPRNo";
            this.lblPRNo.Size = new System.Drawing.Size(65, 18);
            this.lblPRNo.TabIndex = 136;
            this.lblPRNo.Text = "P.R. No.";
            // 
            // dateTimeDOD
            // 
            this.dateTimeDOD.Enabled = false;
            this.dateTimeDOD.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimeDOD.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimeDOD.Location = new System.Drawing.Point(626, 172);
            this.dateTimeDOD.MinDate = new System.DateTime(2005, 12, 1, 0, 0, 0, 0);
            this.dateTimeDOD.Name = "dateTimeDOD";
            this.dateTimeDOD.Size = new System.Drawing.Size(191, 24);
            this.dateTimeDOD.TabIndex = 5;
            // 
            // txtPOD
            // 
            this.txtPOD.Enabled = false;
            this.txtPOD.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPOD.Location = new System.Drawing.Point(165, 174);
            this.txtPOD.Name = "txtPOD";
            this.txtPOD.Size = new System.Drawing.Size(191, 24);
            this.txtPOD.TabIndex = 4;
            this.txtPOD.TextChanged += new System.EventHandler(this.txtPOD_TextChanged);
            // 
            // lblDOD
            // 
            this.lblDOD.AutoSize = true;
            this.lblDOD.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDOD.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDOD.Location = new System.Drawing.Point(473, 177);
            this.lblDOD.Name = "lblDOD";
            this.lblDOD.Size = new System.Drawing.Size(112, 18);
            this.lblDOD.TabIndex = 139;
            this.lblDOD.Text = "Date of Delivery";
            // 
            // lblPOD
            // 
            this.lblPOD.AutoSize = true;
            this.lblPOD.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPOD.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPOD.Location = new System.Drawing.Point(22, 177);
            this.lblPOD.Name = "lblPOD";
            this.lblPOD.Size = new System.Drawing.Size(121, 18);
            this.lblPOD.TabIndex = 138;
            this.lblPOD.Text = "Place Of Delivery";
            // 
            // dgItems
            // 
            this.dgItems.AllowUserToAddRows = false;
            this.dgItems.AllowUserToDeleteRows = false;
            this.dgItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle21.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle21.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle21.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle21.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle21.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle21.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle21;
            this.dgItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgItems.Enabled = false;
            this.dgItems.Location = new System.Drawing.Point(17, 216);
            this.dgItems.Name = "dgItems";
            this.dgItems.ReadOnly = true;
            dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle22.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle22.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle22.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle22.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle22.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle22.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgItems.RowHeadersDefaultCellStyle = dataGridViewCellStyle22;
            this.dgItems.RowHeadersVisible = false;
            this.dgItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgItems.Size = new System.Drawing.Size(802, 363);
            this.dgItems.TabIndex = 158;
            // 
            // btnSaveAndPrint
            // 
            this.btnSaveAndPrint.Enabled = false;
            this.btnSaveAndPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveAndPrint.Location = new System.Drawing.Point(666, 591);
            this.btnSaveAndPrint.Name = "btnSaveAndPrint";
            this.btnSaveAndPrint.Size = new System.Drawing.Size(153, 28);
            this.btnSaveAndPrint.TabIndex = 13;
            this.btnSaveAndPrint.Text = "&Save and Print";
            this.btnSaveAndPrint.UseVisualStyleBackColor = true;
            this.btnSaveAndPrint.Click += new System.EventHandler(this.btnSaveAndPrint_Click);
            // 
            // progMsg
            // 
            this.progMsg.Location = new System.Drawing.Point(17, 393);
            this.progMsg.Name = "progMsg";
            this.progMsg.Size = new System.Drawing.Size(603, 23);
            this.progMsg.TabIndex = 163;
            // 
            // timerMsg
            // 
            this.timerMsg.Interval = 50;
            this.timerMsg.Tick += new System.EventHandler(this.timerMsg_Tick);
            // 
            // lblMsg
            // 
            this.lblMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMsg.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblMsg.Location = new System.Drawing.Point(16, 605);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(340, 28);
            this.lblMsg.TabIndex = 214;
            this.lblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgGeneratedReports
            // 
            this.dgGeneratedReports.AllowUserToAddRows = false;
            this.dgGeneratedReports.AllowUserToDeleteRows = false;
            this.dgGeneratedReports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle23.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle23.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle23.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            dataGridViewCellStyle23.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle23.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle23.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgGeneratedReports.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle23;
            this.dgGeneratedReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgGeneratedReports.Location = new System.Drawing.Point(17, 31);
            this.dgGeneratedReports.Name = "dgGeneratedReports";
            this.dgGeneratedReports.ReadOnly = true;
            dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle24.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle24.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle24.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            dataGridViewCellStyle24.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle24.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle24.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgGeneratedReports.RowHeadersDefaultCellStyle = dataGridViewCellStyle24;
            this.dgGeneratedReports.RowHeadersVisible = false;
            this.dgGeneratedReports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgGeneratedReports.Size = new System.Drawing.Size(546, 244);
            this.dgGeneratedReports.TabIndex = 0;
            this.dgGeneratedReports.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgGeneratedReports_CellClick);
            // 
            // btnCreate
            // 
            this.btnCreate.Enabled = false;
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreate.ForeColor = System.Drawing.Color.Black;
            this.btnCreate.Location = new System.Drawing.Point(483, 290);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(80, 28);
            this.btnCreate.TabIndex = 15;
            this.btnCreate.Text = "&Create";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // grpWindow
            // 
            this.grpWindow.Controls.Add(this.btnCreate);
            this.grpWindow.Controls.Add(this.dgGeneratedReports);
            this.grpWindow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpWindow.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpWindow.Location = new System.Drawing.Point(133, 210);
            this.grpWindow.Name = "grpWindow";
            this.grpWindow.Size = new System.Drawing.Size(581, 328);
            this.grpWindow.TabIndex = 210;
            this.grpWindow.TabStop = false;
            this.grpWindow.Text = "Approved Purchase Requests";
            // 
            // shapeContainer1
            // 
            this.shapeContainer1.Location = new System.Drawing.Point(0, 0);
            this.shapeContainer1.Margin = new System.Windows.Forms.Padding(0);
            this.shapeContainer1.Name = "shapeContainer1";
            this.shapeContainer1.Shapes.AddRange(new Microsoft.VisualBasic.PowerPacks.Shape[] {
            this.lineDivider1});
            this.shapeContainer1.Size = new System.Drawing.Size(834, 634);
            this.shapeContainer1.TabIndex = 141;
            this.shapeContainer1.TabStop = false;
            // 
            // lineDivider1
            // 
            this.lineDivider1.Name = "lineDivider1";
            this.lineDivider1.X1 = 10;
            this.lineDivider1.X2 = 822;
            this.lineDivider1.Y1 = 153;
            this.lineDivider1.Y2 = 153;
            // 
            // txtSupplierAddress
            // 
            this.txtSupplierAddress.Enabled = false;
            this.txtSupplierAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierAddress.Location = new System.Drawing.Point(80, 55);
            this.txtSupplierAddress.Multiline = true;
            this.txtSupplierAddress.Name = "txtSupplierAddress";
            this.txtSupplierAddress.Size = new System.Drawing.Size(379, 80);
            this.txtSupplierAddress.TabIndex = 2;
            this.txtSupplierAddress.TextChanged += new System.EventHandler(this.txtSupplierAddress_TextChanged);
            // 
            // cboSupplier
            // 
            this.cboSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSupplier.Enabled = false;
            this.cboSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSupplier.FormattingEnabled = true;
            this.cboSupplier.Location = new System.Drawing.Point(80, 19);
            this.cboSupplier.Name = "cboSupplier";
            this.cboSupplier.Size = new System.Drawing.Size(379, 28);
            this.cboSupplier.TabIndex = 217;
            this.cboSupplier.SelectedIndexChanged += new System.EventHandler(this.cboSupplier_SelectedIndexChanged);
            // 
            // btnPreview
            // 
            this.btnPreview.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPreview.Location = new System.Drawing.Point(554, 590);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(106, 28);
            this.btnPreview.TabIndex = 218;
            this.btnPreview.Text = "&Preview";
            this.btnPreview.UseVisualStyleBackColor = true;
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // btnViewProcessedPOs
            // 
            this.btnViewProcessedPOs.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewProcessedPOs.Location = new System.Drawing.Point(379, 590);
            this.btnViewProcessedPOs.Name = "btnViewProcessedPOs";
            this.btnViewProcessedPOs.Size = new System.Drawing.Size(169, 28);
            this.btnViewProcessedPOs.TabIndex = 223;
            this.btnViewProcessedPOs.Text = "&View Processed POs";
            this.btnViewProcessedPOs.UseVisualStyleBackColor = true;
            this.btnViewProcessedPOs.Click += new System.EventHandler(this.btnViewProcessedPOs_Click);
            // 
            // grpProcessedPOs
            // 
            this.grpProcessedPOs.Controls.Add(this.btnView);
            this.grpProcessedPOs.Controls.Add(this.btnClose);
            this.grpProcessedPOs.Controls.Add(this.dgProcessedPOs);
            this.grpProcessedPOs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpProcessedPOs.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpProcessedPOs.Location = new System.Drawing.Point(9, 11);
            this.grpProcessedPOs.Name = "grpProcessedPOs";
            this.grpProcessedPOs.Size = new System.Drawing.Size(819, 608);
            this.grpProcessedPOs.TabIndex = 224;
            this.grpProcessedPOs.TabStop = false;
            this.grpProcessedPOs.Text = "Processed Purchase Orders";
            this.grpProcessedPOs.Visible = false;
            // 
            // btnView
            // 
            this.btnView.Enabled = false;
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnView.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnView.Location = new System.Drawing.Point(729, 574);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(81, 28);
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
            // dgProcessedPOs
            // 
            this.dgProcessedPOs.AllowUserToAddRows = false;
            this.dgProcessedPOs.AllowUserToDeleteRows = false;
            this.dgProcessedPOs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgProcessedPOs.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgProcessedPOs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgProcessedPOs.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgProcessedPOs.Location = new System.Drawing.Point(8, 31);
            this.dgProcessedPOs.Name = "dgProcessedPOs";
            this.dgProcessedPOs.ReadOnly = true;
            this.dgProcessedPOs.RowHeadersVisible = false;
            this.dgProcessedPOs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgProcessedPOs.Size = new System.Drawing.Size(802, 541);
            this.dgProcessedPOs.TabIndex = 182;
            this.dgProcessedPOs.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgProcessedPOs_CellClick);
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAmount.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTotalAmount.Location = new System.Drawing.Point(16, 585);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(100, 18);
            this.lblTotalAmount.TabIndex = 225;
            this.lblTotalAmount.Text = "Total Amount:";
            // 
            // txtAmount
            // 
            this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtAmount.Location = new System.Drawing.Point(122, 587);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(163, 18);
            this.txtAmount.TabIndex = 226;
            // 
            // UserControl_Purchase_Order
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.Controls.Add(this.grpProcessedPOs);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.lblTotalAmount);
            this.Controls.Add(this.btnViewProcessedPOs);
            this.Controls.Add(this.btnPreview);
            this.Controls.Add(this.cboSupplier);
            this.Controls.Add(this.lblMsg);
            this.Controls.Add(this.grpWindow);
            this.Controls.Add(this.btnSaveAndPrint);
            this.Controls.Add(this.dgItems);
            this.Controls.Add(this.dateTimeDOD);
            this.Controls.Add(this.txtPOD);
            this.Controls.Add(this.lblDOD);
            this.Controls.Add(this.lblPOD);
            this.Controls.Add(this.txtPRNo);
            this.Controls.Add(this.lblPRNo);
            this.Controls.Add(this.dateTimeToday);
            this.Controls.Add(this.cboMOP);
            this.Controls.Add(this.lblMOP);
            this.Controls.Add(this.txtPONo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblPONo);
            this.Controls.Add(this.txtSupplierAddress);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.lblSupplier);
            this.Controls.Add(this.shapeContainer1);
            this.Controls.Add(this.progMsg);
            this.Name = "UserControl_Purchase_Order";
            this.Size = new System.Drawing.Size(834, 634);
            this.Load += new System.EventHandler(this.UserControl_Purchase_Order_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgGeneratedReports)).EndInit();
            this.grpWindow.ResumeLayout(false);
            this.grpProcessedPOs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgProcessedPOs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.TextBox txtPONo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPONo;
        private System.Windows.Forms.ComboBox cboMOP;
        private System.Windows.Forms.Label lblMOP;
        private System.Windows.Forms.DateTimePicker dateTimeToday;
        private System.Windows.Forms.TextBox txtPRNo;
        private System.Windows.Forms.Label lblPRNo;
        private System.Windows.Forms.DateTimePicker dateTimeDOD;
        private System.Windows.Forms.TextBox txtPOD;
        private System.Windows.Forms.Label lblDOD;
        private System.Windows.Forms.Label lblPOD;
        private System.Windows.Forms.DataGridView dgItems;
        private System.Windows.Forms.Button btnSaveAndPrint;
        private System.Windows.Forms.ProgressBar progMsg;
        private System.Windows.Forms.Timer timerMsg;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.DataGridView dgGeneratedReports;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.GroupBox grpWindow;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private Microsoft.VisualBasic.PowerPacks.LineShape lineDivider1;
        private System.Windows.Forms.TextBox txtSupplierAddress;
        private System.Windows.Forms.ComboBox cboSupplier;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Button btnViewProcessedPOs;
        private System.Windows.Forms.GroupBox grpProcessedPOs;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.PictureBox btnClose;
        private System.Windows.Forms.DataGridView dgProcessedPOs;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Label txtAmount;
    }
}
