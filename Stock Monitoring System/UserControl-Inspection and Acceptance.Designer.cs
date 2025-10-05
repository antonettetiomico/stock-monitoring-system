namespace Stock_Monitoring_System
{
    partial class UserControl_Inspection_and_Acceptance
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
            this.lblSupplierName = new System.Windows.Forms.Label();
            this.txtSupplierName = new System.Windows.Forms.TextBox();
            this.lblPONo = new System.Windows.Forms.Label();
            this.txtPONo = new System.Windows.Forms.TextBox();
            this.lblPODate = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.txtPODate = new System.Windows.Forms.TextBox();
            this.lblInvoiceNo = new System.Windows.Forms.Label();
            this.txtInvoiceNo = new System.Windows.Forms.TextBox();
            this.lblInvoiceDate = new System.Windows.Forms.Label();
            this.dateTimeInvoice = new System.Windows.Forms.DateTimePicker();
            this.dgItems = new System.Windows.Forms.DataGridView();
            this.lblMsg = new System.Windows.Forms.Label();
            this.btnCreateIAR = new System.Windows.Forms.Button();
            this.timerMsg = new System.Windows.Forms.Timer(this.components);
            this.lblInspectionOfficer = new System.Windows.Forms.Label();
            this.txtInspectionOfficer = new System.Windows.Forms.TextBox();
            this.lblPropertyOfficer = new System.Windows.Forms.Label();
            this.txtPropertyOfficer = new System.Windows.Forms.TextBox();
            this.progMsg = new System.Windows.Forms.ProgressBar();
            this.grpWindow = new System.Windows.Forms.GroupBox();
            this.btnClose = new System.Windows.Forms.PictureBox();
            this.btnView = new System.Windows.Forms.Button();
            this.btnCreate = new System.Windows.Forms.Button();
            this.dgGeneratedReports = new System.Windows.Forms.DataGridView();
            this.btnGeneratedIARs = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).BeginInit();
            this.grpWindow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgGeneratedReports)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSupplierName
            // 
            this.lblSupplierName.AutoSize = true;
            this.lblSupplierName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierName.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSupplierName.Location = new System.Drawing.Point(38, 41);
            this.lblSupplierName.Name = "lblSupplierName";
            this.lblSupplierName.Size = new System.Drawing.Size(61, 18);
            this.lblSupplierName.TabIndex = 227;
            this.lblSupplierName.Text = "Supplier";
            // 
            // txtSupplierName
            // 
            this.txtSupplierName.Enabled = false;
            this.txtSupplierName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierName.Location = new System.Drawing.Point(105, 38);
            this.txtSupplierName.Multiline = true;
            this.txtSupplierName.Name = "txtSupplierName";
            this.txtSupplierName.Size = new System.Drawing.Size(417, 24);
            this.txtSupplierName.TabIndex = 226;
            this.txtSupplierName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblPONo
            // 
            this.lblPONo.AutoSize = true;
            this.lblPONo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPONo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPONo.Location = new System.Drawing.Point(561, 41);
            this.lblPONo.Name = "lblPONo";
            this.lblPONo.Size = new System.Drawing.Size(66, 18);
            this.lblPONo.TabIndex = 229;
            this.lblPONo.Text = "P.O. No.";
            // 
            // txtPONo
            // 
            this.txtPONo.Enabled = false;
            this.txtPONo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPONo.Location = new System.Drawing.Point(663, 38);
            this.txtPONo.Multiline = true;
            this.txtPONo.Name = "txtPONo";
            this.txtPONo.Size = new System.Drawing.Size(128, 24);
            this.txtPONo.TabIndex = 228;
            this.txtPONo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblPODate
            // 
            this.lblPODate.AutoSize = true;
            this.lblPODate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPODate.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPODate.Location = new System.Drawing.Point(561, 71);
            this.lblPODate.Name = "lblPODate";
            this.lblPODate.Size = new System.Drawing.Size(39, 18);
            this.lblPODate.TabIndex = 231;
            this.lblPODate.Text = "Date";
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartment.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDepartment.Location = new System.Drawing.Point(38, 71);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(175, 18);
            this.lblDepartment.TabIndex = 233;
            this.lblDepartment.Text = "Requsitioning Office/Dept";
            // 
            // txtDepartment
            // 
            this.txtDepartment.Enabled = false;
            this.txtDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDepartment.Location = new System.Drawing.Point(219, 68);
            this.txtDepartment.Multiline = true;
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(303, 24);
            this.txtDepartment.TabIndex = 232;
            this.txtDepartment.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtPODate
            // 
            this.txtPODate.Enabled = false;
            this.txtPODate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPODate.Location = new System.Drawing.Point(663, 68);
            this.txtPODate.Multiline = true;
            this.txtPODate.Name = "txtPODate";
            this.txtPODate.Size = new System.Drawing.Size(128, 24);
            this.txtPODate.TabIndex = 230;
            this.txtPODate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblInvoiceNo
            // 
            this.lblInvoiceNo.AutoSize = true;
            this.lblInvoiceNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvoiceNo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblInvoiceNo.Location = new System.Drawing.Point(561, 101);
            this.lblInvoiceNo.Name = "lblInvoiceNo";
            this.lblInvoiceNo.Size = new System.Drawing.Size(82, 18);
            this.lblInvoiceNo.TabIndex = 235;
            this.lblInvoiceNo.Text = "Invoice No.";
            // 
            // txtInvoiceNo
            // 
            this.txtInvoiceNo.Enabled = false;
            this.txtInvoiceNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInvoiceNo.Location = new System.Drawing.Point(663, 98);
            this.txtInvoiceNo.Multiline = true;
            this.txtInvoiceNo.Name = "txtInvoiceNo";
            this.txtInvoiceNo.Size = new System.Drawing.Size(128, 24);
            this.txtInvoiceNo.TabIndex = 3;
            this.txtInvoiceNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInvoiceNo.TextChanged += new System.EventHandler(this.txtInvoiceNo_TextChanged);
            this.txtInvoiceNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInvoiceNo_KeyPress);
            this.txtInvoiceNo.Leave += new System.EventHandler(this.txtInvoiceNo_Leave);
            // 
            // lblInvoiceDate
            // 
            this.lblInvoiceDate.AutoSize = true;
            this.lblInvoiceDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvoiceDate.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblInvoiceDate.Location = new System.Drawing.Point(561, 133);
            this.lblInvoiceDate.Name = "lblInvoiceDate";
            this.lblInvoiceDate.Size = new System.Drawing.Size(39, 18);
            this.lblInvoiceDate.TabIndex = 237;
            this.lblInvoiceDate.Text = "Date";
            // 
            // dateTimeInvoice
            // 
            this.dateTimeInvoice.Enabled = false;
            this.dateTimeInvoice.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimeInvoice.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimeInvoice.Location = new System.Drawing.Point(663, 128);
            this.dateTimeInvoice.MinDate = new System.DateTime(2005, 12, 1, 0, 0, 0, 0);
            this.dateTimeInvoice.Name = "dateTimeInvoice";
            this.dateTimeInvoice.Size = new System.Drawing.Size(128, 24);
            this.dateTimeInvoice.TabIndex = 4;
            // 
            // dgItems
            // 
            this.dgItems.AllowUserToAddRows = false;
            this.dgItems.AllowUserToDeleteRows = false;
            this.dgItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgItems.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgItems.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgItems.Enabled = false;
            this.dgItems.Location = new System.Drawing.Point(37, 220);
            this.dgItems.Name = "dgItems";
            this.dgItems.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgItems.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgItems.Size = new System.Drawing.Size(754, 321);
            this.dgItems.TabIndex = 239;
            // 
            // lblMsg
            // 
            this.lblMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMsg.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblMsg.Location = new System.Drawing.Point(39, 584);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(369, 28);
            this.lblMsg.TabIndex = 242;
            this.lblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnCreateIAR
            // 
            this.btnCreateIAR.Enabled = false;
            this.btnCreateIAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateIAR.Location = new System.Drawing.Point(493, 583);
            this.btnCreateIAR.Name = "btnCreateIAR";
            this.btnCreateIAR.Size = new System.Drawing.Size(298, 28);
            this.btnCreateIAR.TabIndex = 5;
            this.btnCreateIAR.Text = "Create Inspection and Acceptance &Report";
            this.btnCreateIAR.UseVisualStyleBackColor = true;
            this.btnCreateIAR.Click += new System.EventHandler(this.btnCreateIAR_Click);
            // 
            // timerMsg
            // 
            this.timerMsg.Interval = 50;
            this.timerMsg.Tick += new System.EventHandler(this.timerMsg_Tick);
            // 
            // lblInspectionOfficer
            // 
            this.lblInspectionOfficer.AutoSize = true;
            this.lblInspectionOfficer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInspectionOfficer.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblInspectionOfficer.Location = new System.Drawing.Point(38, 136);
            this.lblInspectionOfficer.Name = "lblInspectionOfficer";
            this.lblInspectionOfficer.Size = new System.Drawing.Size(123, 18);
            this.lblInspectionOfficer.TabIndex = 244;
            this.lblInspectionOfficer.Text = "Inspection Officer";
            // 
            // txtInspectionOfficer
            // 
            this.txtInspectionOfficer.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtInspectionOfficer.Enabled = false;
            this.txtInspectionOfficer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInspectionOfficer.Location = new System.Drawing.Point(167, 133);
            this.txtInspectionOfficer.Multiline = true;
            this.txtInspectionOfficer.Name = "txtInspectionOfficer";
            this.txtInspectionOfficer.Size = new System.Drawing.Size(355, 24);
            this.txtInspectionOfficer.TabIndex = 1;
            this.txtInspectionOfficer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInspectionOfficer.TextChanged += new System.EventHandler(this.txtInspectionOfficer_TextChanged);
            this.txtInspectionOfficer.Leave += new System.EventHandler(this.txtInspectionOfficer_Leave);
            // 
            // lblPropertyOfficer
            // 
            this.lblPropertyOfficer.AutoSize = true;
            this.lblPropertyOfficer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPropertyOfficer.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPropertyOfficer.Location = new System.Drawing.Point(38, 166);
            this.lblPropertyOfficer.Name = "lblPropertyOfficer";
            this.lblPropertyOfficer.Size = new System.Drawing.Size(112, 18);
            this.lblPropertyOfficer.TabIndex = 246;
            this.lblPropertyOfficer.Text = "Property Officer";
            // 
            // txtPropertyOfficer
            // 
            this.txtPropertyOfficer.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPropertyOfficer.Enabled = false;
            this.txtPropertyOfficer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPropertyOfficer.Location = new System.Drawing.Point(167, 163);
            this.txtPropertyOfficer.Multiline = true;
            this.txtPropertyOfficer.Name = "txtPropertyOfficer";
            this.txtPropertyOfficer.Size = new System.Drawing.Size(355, 24);
            this.txtPropertyOfficer.TabIndex = 2;
            this.txtPropertyOfficer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPropertyOfficer.TextChanged += new System.EventHandler(this.txtPropertyOfficer_TextChanged);
            this.txtPropertyOfficer.Leave += new System.EventHandler(this.txtPropertyOfficer_Leave);
            // 
            // progMsg
            // 
            this.progMsg.Location = new System.Drawing.Point(37, 517);
            this.progMsg.Name = "progMsg";
            this.progMsg.Size = new System.Drawing.Size(754, 23);
            this.progMsg.TabIndex = 247;
            // 
            // grpWindow
            // 
            this.grpWindow.Controls.Add(this.btnClose);
            this.grpWindow.Controls.Add(this.btnView);
            this.grpWindow.Controls.Add(this.btnCreate);
            this.grpWindow.Controls.Add(this.dgGeneratedReports);
            this.grpWindow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpWindow.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpWindow.Location = new System.Drawing.Point(132, 193);
            this.grpWindow.Name = "grpWindow";
            this.grpWindow.Size = new System.Drawing.Size(581, 328);
            this.grpWindow.TabIndex = 248;
            this.grpWindow.TabStop = false;
            this.grpWindow.Text = "Pending Purchase Orders";
            // 
            // btnClose
            // 
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Image = global::Stock_Monitoring_System.Properties.Resources.Cancel_96px;
            this.btnClose.Location = new System.Drawing.Point(553, -3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(33, 28);
            this.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnClose.TabIndex = 250;
            this.btnClose.TabStop = false;
            this.btnClose.Visible = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnView
            // 
            this.btnView.Enabled = false;
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnView.ForeColor = System.Drawing.Color.Black;
            this.btnView.Location = new System.Drawing.Point(483, 290);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(80, 28);
            this.btnView.TabIndex = 17;
            this.btnView.Text = "&View";
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Visible = false;
            this.btnView.VisibleChanged += new System.EventHandler(this.btnView_VisibleChanged);
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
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
            this.btnCreate.VisibleChanged += new System.EventHandler(this.btnCreate_VisibleChanged);
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // dgGeneratedReports
            // 
            this.dgGeneratedReports.AllowUserToAddRows = false;
            this.dgGeneratedReports.AllowUserToDeleteRows = false;
            this.dgGeneratedReports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgGeneratedReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgGeneratedReports.Location = new System.Drawing.Point(17, 27);
            this.dgGeneratedReports.Name = "dgGeneratedReports";
            this.dgGeneratedReports.ReadOnly = true;
            this.dgGeneratedReports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgGeneratedReports.Size = new System.Drawing.Size(546, 257);
            this.dgGeneratedReports.TabIndex = 0;
            this.dgGeneratedReports.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgGeneratedReports_CellClick);
            // 
            // btnGeneratedIARs
            // 
            this.btnGeneratedIARs.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGeneratedIARs.Location = new System.Drawing.Point(493, 550);
            this.btnGeneratedIARs.Name = "btnGeneratedIARs";
            this.btnGeneratedIARs.Size = new System.Drawing.Size(298, 28);
            this.btnGeneratedIARs.TabIndex = 6;
            this.btnGeneratedIARs.Text = "&View Generated Reports";
            this.btnGeneratedIARs.UseVisualStyleBackColor = true;
            this.btnGeneratedIARs.Click += new System.EventHandler(this.btnGeneratedIARs_Click);
            // 
            // UserControl_Inspection_and_Acceptance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.Controls.Add(this.btnGeneratedIARs);
            this.Controls.Add(this.grpWindow);
            this.Controls.Add(this.dgItems);
            this.Controls.Add(this.progMsg);
            this.Controls.Add(this.lblPropertyOfficer);
            this.Controls.Add(this.txtPropertyOfficer);
            this.Controls.Add(this.lblInspectionOfficer);
            this.Controls.Add(this.txtInspectionOfficer);
            this.Controls.Add(this.lblMsg);
            this.Controls.Add(this.btnCreateIAR);
            this.Controls.Add(this.dateTimeInvoice);
            this.Controls.Add(this.lblInvoiceDate);
            this.Controls.Add(this.lblInvoiceNo);
            this.Controls.Add(this.txtInvoiceNo);
            this.Controls.Add(this.lblDepartment);
            this.Controls.Add(this.txtDepartment);
            this.Controls.Add(this.lblPODate);
            this.Controls.Add(this.txtPODate);
            this.Controls.Add(this.lblPONo);
            this.Controls.Add(this.txtPONo);
            this.Controls.Add(this.lblSupplierName);
            this.Controls.Add(this.txtSupplierName);
            this.Name = "UserControl_Inspection_and_Acceptance";
            this.Size = new System.Drawing.Size(834, 634);
            this.Load += new System.EventHandler(this.UserControl_Inspection_and_Acceptance_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).EndInit();
            this.grpWindow.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgGeneratedReports)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSupplierName;
        private System.Windows.Forms.TextBox txtSupplierName;
        private System.Windows.Forms.Label lblPONo;
        private System.Windows.Forms.TextBox txtPONo;
        private System.Windows.Forms.Label lblPODate;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.TextBox txtPODate;
        private System.Windows.Forms.Label lblInvoiceNo;
        private System.Windows.Forms.TextBox txtInvoiceNo;
        private System.Windows.Forms.Label lblInvoiceDate;
        private System.Windows.Forms.DateTimePicker dateTimeInvoice;
        private System.Windows.Forms.DataGridView dgItems;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.Button btnCreateIAR;
        private System.Windows.Forms.Timer timerMsg;
        private System.Windows.Forms.Label lblInspectionOfficer;
        private System.Windows.Forms.TextBox txtInspectionOfficer;
        private System.Windows.Forms.Label lblPropertyOfficer;
        private System.Windows.Forms.TextBox txtPropertyOfficer;
        private System.Windows.Forms.ProgressBar progMsg;
        private System.Windows.Forms.GroupBox grpWindow;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.DataGridView dgGeneratedReports;
        private System.Windows.Forms.Button btnGeneratedIARs;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.PictureBox btnClose;
    }
}
