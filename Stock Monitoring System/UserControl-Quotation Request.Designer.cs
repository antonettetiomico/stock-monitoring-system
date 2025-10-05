namespace Stock_Monitoring_System
{
    partial class UserControl_Quotation_Request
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtRequestedByDes = new System.Windows.Forms.TextBox();
            this.txtRequestedBy = new System.Windows.Forms.TextBox();
            this.lblRequestedBy = new System.Windows.Forms.Label();
            this.dateTimeToday = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.cboSupplier = new System.Windows.Forms.ComboBox();
            this.txtSupplierAddress = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.txtPreparedByDes = new System.Windows.Forms.TextBox();
            this.lblDesignation = new System.Windows.Forms.Label();
            this.txtPreparedBy = new System.Windows.Forms.TextBox();
            this.lblPreparedBy = new System.Windows.Forms.Label();
            this.txtApprovedByDes = new System.Windows.Forms.TextBox();
            this.txtApprovedBy = new System.Windows.Forms.TextBox();
            this.lblApprovedBy = new System.Windows.Forms.Label();
            this.dgItems = new System.Windows.Forms.DataGridView();
            this.btnCreateQR = new System.Windows.Forms.Button();
            this.timerMsg = new System.Windows.Forms.Timer(this.components);
            this.lblMsg = new System.Windows.Forms.Label();
            this.progMsg = new System.Windows.Forms.ProgressBar();
            this.grpWindow = new System.Windows.Forms.GroupBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.dgGeneratedPRs = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).BeginInit();
            this.grpWindow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgGeneratedPRs)).BeginInit();
            this.SuspendLayout();
            // 
            // txtRequestedByDes
            // 
            this.txtRequestedByDes.Enabled = false;
            this.txtRequestedByDes.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRequestedByDes.Location = new System.Drawing.Point(486, 244);
            this.txtRequestedByDes.Multiline = true;
            this.txtRequestedByDes.Name = "txtRequestedByDes";
            this.txtRequestedByDes.Size = new System.Drawing.Size(206, 24);
            this.txtRequestedByDes.TabIndex = 6;
            this.txtRequestedByDes.TextChanged += new System.EventHandler(this.txtRequestedByDes_TextChanged);
            this.txtRequestedByDes.Leave += new System.EventHandler(this.txtRequestedByDes_Leave);
            // 
            // txtRequestedBy
            // 
            this.txtRequestedBy.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRequestedBy.Enabled = false;
            this.txtRequestedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRequestedBy.Location = new System.Drawing.Point(261, 244);
            this.txtRequestedBy.Multiline = true;
            this.txtRequestedBy.Name = "txtRequestedBy";
            this.txtRequestedBy.Size = new System.Drawing.Size(219, 24);
            this.txtRequestedBy.TabIndex = 5;
            this.txtRequestedBy.TextChanged += new System.EventHandler(this.txtRequestedBy_TextChanged);
            // 
            // lblRequestedBy
            // 
            this.lblRequestedBy.AutoSize = true;
            this.lblRequestedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequestedBy.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblRequestedBy.Location = new System.Drawing.Point(149, 247);
            this.lblRequestedBy.Name = "lblRequestedBy";
            this.lblRequestedBy.Size = new System.Drawing.Size(100, 18);
            this.lblRequestedBy.TabIndex = 206;
            this.lblRequestedBy.Text = "Requested By";
            // 
            // dateTimeToday
            // 
            this.dateTimeToday.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimeToday.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimeToday.Location = new System.Drawing.Point(261, 29);
            this.dateTimeToday.MinDate = new System.DateTime(2005, 12, 1, 0, 0, 0, 0);
            this.dateTimeToday.Name = "dateTimeToday";
            this.dateTimeToday.Size = new System.Drawing.Size(124, 24);
            this.dateTimeToday.TabIndex = 1;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDate.Location = new System.Drawing.Point(149, 34);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(39, 18);
            this.lblDate.TabIndex = 204;
            this.lblDate.Text = "Date";
            // 
            // cboSupplier
            // 
            this.cboSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSupplier.Enabled = false;
            this.cboSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSupplier.FormattingEnabled = true;
            this.cboSupplier.Location = new System.Drawing.Point(261, 64);
            this.cboSupplier.Name = "cboSupplier";
            this.cboSupplier.Size = new System.Drawing.Size(431, 28);
            this.cboSupplier.TabIndex = 2;
            this.cboSupplier.SelectedIndexChanged += new System.EventHandler(this.cboSupplier_SelectedIndexChanged);
            // 
            // txtSupplierAddress
            // 
            this.txtSupplierAddress.Enabled = false;
            this.txtSupplierAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierAddress.Location = new System.Drawing.Point(261, 100);
            this.txtSupplierAddress.Multiline = true;
            this.txtSupplierAddress.Name = "txtSupplierAddress";
            this.txtSupplierAddress.Size = new System.Drawing.Size(431, 80);
            this.txtSupplierAddress.TabIndex = 218;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblAddress.Location = new System.Drawing.Point(150, 103);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(62, 18);
            this.lblAddress.TabIndex = 220;
            this.lblAddress.Text = "Address";
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplier.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSupplier.Location = new System.Drawing.Point(149, 68);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(61, 18);
            this.lblSupplier.TabIndex = 219;
            this.lblSupplier.Text = "Supplier";
            // 
            // txtPreparedByDes
            // 
            this.txtPreparedByDes.Enabled = false;
            this.txtPreparedByDes.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPreparedByDes.Location = new System.Drawing.Point(486, 213);
            this.txtPreparedByDes.Multiline = true;
            this.txtPreparedByDes.Name = "txtPreparedByDes";
            this.txtPreparedByDes.Size = new System.Drawing.Size(206, 24);
            this.txtPreparedByDes.TabIndex = 4;
            this.txtPreparedByDes.TextChanged += new System.EventHandler(this.txtPreparedByDes_TextChanged);
            this.txtPreparedByDes.Leave += new System.EventHandler(this.txtPreparedByDes_Leave);
            // 
            // lblDesignation
            // 
            this.lblDesignation.AutoSize = true;
            this.lblDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDesignation.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDesignation.Location = new System.Drawing.Point(483, 192);
            this.lblDesignation.Name = "lblDesignation";
            this.lblDesignation.Size = new System.Drawing.Size(86, 18);
            this.lblDesignation.TabIndex = 225;
            this.lblDesignation.Text = "Designation";
            // 
            // txtPreparedBy
            // 
            this.txtPreparedBy.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPreparedBy.Enabled = false;
            this.txtPreparedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPreparedBy.Location = new System.Drawing.Point(261, 213);
            this.txtPreparedBy.Multiline = true;
            this.txtPreparedBy.Name = "txtPreparedBy";
            this.txtPreparedBy.Size = new System.Drawing.Size(219, 24);
            this.txtPreparedBy.TabIndex = 3;
            this.txtPreparedBy.TextChanged += new System.EventHandler(this.txtPreparedBy_TextChanged);
            // 
            // lblPreparedBy
            // 
            this.lblPreparedBy.AutoSize = true;
            this.lblPreparedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPreparedBy.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPreparedBy.Location = new System.Drawing.Point(149, 216);
            this.lblPreparedBy.Name = "lblPreparedBy";
            this.lblPreparedBy.Size = new System.Drawing.Size(89, 18);
            this.lblPreparedBy.TabIndex = 224;
            this.lblPreparedBy.Text = "Prepared By";
            // 
            // txtApprovedByDes
            // 
            this.txtApprovedByDes.Enabled = false;
            this.txtApprovedByDes.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtApprovedByDes.Location = new System.Drawing.Point(486, 274);
            this.txtApprovedByDes.Multiline = true;
            this.txtApprovedByDes.Name = "txtApprovedByDes";
            this.txtApprovedByDes.Size = new System.Drawing.Size(206, 24);
            this.txtApprovedByDes.TabIndex = 8;
            this.txtApprovedByDes.TextChanged += new System.EventHandler(this.txtApprovedByDes_TextChanged);
            this.txtApprovedByDes.Leave += new System.EventHandler(this.txtApprovedByDes_Leave);
            // 
            // txtApprovedBy
            // 
            this.txtApprovedBy.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtApprovedBy.Enabled = false;
            this.txtApprovedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtApprovedBy.Location = new System.Drawing.Point(261, 274);
            this.txtApprovedBy.Multiline = true;
            this.txtApprovedBy.Name = "txtApprovedBy";
            this.txtApprovedBy.Size = new System.Drawing.Size(219, 24);
            this.txtApprovedBy.TabIndex = 7;
            this.txtApprovedBy.TextChanged += new System.EventHandler(this.txtApprovedBy_TextChanged);
            // 
            // lblApprovedBy
            // 
            this.lblApprovedBy.AutoSize = true;
            this.lblApprovedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApprovedBy.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblApprovedBy.Location = new System.Drawing.Point(149, 277);
            this.lblApprovedBy.Name = "lblApprovedBy";
            this.lblApprovedBy.Size = new System.Drawing.Size(91, 18);
            this.lblApprovedBy.TabIndex = 228;
            this.lblApprovedBy.Text = "Approved By";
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
            this.dgItems.Location = new System.Drawing.Point(18, 315);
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
            this.dgItems.Size = new System.Drawing.Size(802, 261);
            this.dgItems.TabIndex = 229;
            // 
            // btnCreateQR
            // 
            this.btnCreateQR.Enabled = false;
            this.btnCreateQR.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateQR.Location = new System.Drawing.Point(627, 592);
            this.btnCreateQR.Name = "btnCreateQR";
            this.btnCreateQR.Size = new System.Drawing.Size(193, 28);
            this.btnCreateQR.TabIndex = 9;
            this.btnCreateQR.Text = "Create &Quotation Request";
            this.btnCreateQR.UseVisualStyleBackColor = true;
            this.btnCreateQR.Click += new System.EventHandler(this.btnCreateQR_Click);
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
            this.lblMsg.Location = new System.Drawing.Point(14, 590);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(369, 28);
            this.lblMsg.TabIndex = 240;
            this.lblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // progMsg
            // 
            this.progMsg.Location = new System.Drawing.Point(18, 553);
            this.progMsg.Name = "progMsg";
            this.progMsg.Size = new System.Drawing.Size(802, 23);
            this.progMsg.TabIndex = 241;
            // 
            // grpWindow
            // 
            this.grpWindow.Controls.Add(this.btnCreate);
            this.grpWindow.Controls.Add(this.dgGeneratedPRs);
            this.grpWindow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpWindow.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpWindow.Location = new System.Drawing.Point(152, 186);
            this.grpWindow.Name = "grpWindow";
            this.grpWindow.Size = new System.Drawing.Size(581, 328);
            this.grpWindow.TabIndex = 242;
            this.grpWindow.TabStop = false;
            this.grpWindow.Text = "Pending Purchase Requests";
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
            // dgGeneratedPRs
            // 
            this.dgGeneratedPRs.AllowUserToAddRows = false;
            this.dgGeneratedPRs.AllowUserToDeleteRows = false;
            this.dgGeneratedPRs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgGeneratedPRs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgGeneratedPRs.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgGeneratedPRs.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgGeneratedPRs.Location = new System.Drawing.Point(17, 27);
            this.dgGeneratedPRs.Name = "dgGeneratedPRs";
            this.dgGeneratedPRs.ReadOnly = true;
            this.dgGeneratedPRs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgGeneratedPRs.Size = new System.Drawing.Size(546, 257);
            this.dgGeneratedPRs.TabIndex = 0;
            this.dgGeneratedPRs.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgGeneratedPRs_CellClick);
            // 
            // UserControl_Quotation_Request
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.Controls.Add(this.grpWindow);
            this.Controls.Add(this.dgItems);
            this.Controls.Add(this.progMsg);
            this.Controls.Add(this.lblMsg);
            this.Controls.Add(this.btnCreateQR);
            this.Controls.Add(this.txtApprovedByDes);
            this.Controls.Add(this.txtApprovedBy);
            this.Controls.Add(this.lblApprovedBy);
            this.Controls.Add(this.txtPreparedByDes);
            this.Controls.Add(this.lblDesignation);
            this.Controls.Add(this.txtPreparedBy);
            this.Controls.Add(this.lblPreparedBy);
            this.Controls.Add(this.cboSupplier);
            this.Controls.Add(this.txtSupplierAddress);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.lblSupplier);
            this.Controls.Add(this.txtRequestedByDes);
            this.Controls.Add(this.txtRequestedBy);
            this.Controls.Add(this.lblRequestedBy);
            this.Controls.Add(this.dateTimeToday);
            this.Controls.Add(this.lblDate);
            this.Name = "UserControl_Quotation_Request";
            this.Size = new System.Drawing.Size(834, 634);
            this.Load += new System.EventHandler(this.UserControl_Quotation_Request_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).EndInit();
            this.grpWindow.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgGeneratedPRs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtRequestedByDes;
        private System.Windows.Forms.TextBox txtRequestedBy;
        private System.Windows.Forms.Label lblRequestedBy;
        private System.Windows.Forms.DateTimePicker dateTimeToday;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cboSupplier;
        private System.Windows.Forms.TextBox txtSupplierAddress;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.TextBox txtPreparedByDes;
        private System.Windows.Forms.Label lblDesignation;
        private System.Windows.Forms.TextBox txtPreparedBy;
        private System.Windows.Forms.Label lblPreparedBy;
        private System.Windows.Forms.TextBox txtApprovedByDes;
        private System.Windows.Forms.TextBox txtApprovedBy;
        private System.Windows.Forms.Label lblApprovedBy;
        private System.Windows.Forms.DataGridView dgItems;
        private System.Windows.Forms.Button btnCreateQR;
        private System.Windows.Forms.Timer timerMsg;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.ProgressBar progMsg;
        private System.Windows.Forms.GroupBox grpWindow;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.DataGridView dgGeneratedPRs;
    }
}
