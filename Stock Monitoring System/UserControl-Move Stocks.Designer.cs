namespace Stock_Monitoring_System
{
    partial class UserControl_Move_Stocks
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
            this.dgPendingItems = new System.Windows.Forms.DataGridView();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.timerMsg = new System.Windows.Forms.Timer(this.components);
            this.progMsg = new System.Windows.Forms.ProgressBar();
            this.lblMsg = new System.Windows.Forms.Label();
            this.grpMoveStock = new System.Windows.Forms.GroupBox();
            this.numericQty = new System.Windows.Forms.NumericUpDown();
            this.txtUnitMove = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtItemDescMove = new System.Windows.Forms.TextBox();
            this.lblItemDescMove = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtReceivedBy = new System.Windows.Forms.TextBox();
            this.lblClaimedBy = new System.Windows.Forms.Label();
            this.btnMoveStock = new System.Windows.Forms.Button();
            this.lblInstructions = new System.Windows.Forms.Label();
            this.cboDepartment = new System.Windows.Forms.ComboBox();
            this.dgItemsToMove = new System.Windows.Forms.DataGridView();
            this.lblItemsToMove = new System.Windows.Forms.Label();
            this.lblPendingItems = new System.Windows.Forms.Label();
            this.lblSelectDepartment = new System.Windows.Forms.Label();
            this.lblViewInformation = new System.Windows.Forms.Label();
            this.btnPreview = new System.Windows.Forms.Button();
            this.btnViewGeneratedReports = new System.Windows.Forms.Button();
            this.grpWindow = new System.Windows.Forms.GroupBox();
            this.btnClose = new System.Windows.Forms.PictureBox();
            this.btnView = new System.Windows.Forms.Button();
            this.dgGeneratedReports = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgPendingItems)).BeginInit();
            this.grpMoveStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgItemsToMove)).BeginInit();
            this.grpWindow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgGeneratedReports)).BeginInit();
            this.SuspendLayout();
            // 
            // dgPendingItems
            // 
            this.dgPendingItems.AllowUserToAddRows = false;
            this.dgPendingItems.AllowUserToDeleteRows = false;
            this.dgPendingItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgPendingItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgPendingItems.Enabled = false;
            this.dgPendingItems.Location = new System.Drawing.Point(34, 128);
            this.dgPendingItems.MultiSelect = false;
            this.dgPendingItems.Name = "dgPendingItems";
            this.dgPendingItems.ReadOnly = true;
            this.dgPendingItems.RowHeadersVisible = false;
            this.dgPendingItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgPendingItems.Size = new System.Drawing.Size(761, 194);
            this.dgPendingItems.TabIndex = 3;
            this.dgPendingItems.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgPendingItems_CellDoubleClick);
            // 
            // txtSearch
            // 
            this.txtSearch.Enabled = false;
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(34, 80);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(761, 24);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // timerMsg
            // 
            this.timerMsg.Tick += new System.EventHandler(this.timerMsg_Tick);
            // 
            // progMsg
            // 
            this.progMsg.Location = new System.Drawing.Point(37, 270);
            this.progMsg.Name = "progMsg";
            this.progMsg.Size = new System.Drawing.Size(633, 23);
            this.progMsg.TabIndex = 169;
            this.progMsg.Visible = false;
            // 
            // lblMsg
            // 
            this.lblMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMsg.ForeColor = System.Drawing.Color.LightCoral;
            this.lblMsg.Location = new System.Drawing.Point(34, 599);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(380, 26);
            this.lblMsg.TabIndex = 170;
            // 
            // grpMoveStock
            // 
            this.grpMoveStock.Controls.Add(this.numericQty);
            this.grpMoveStock.Controls.Add(this.txtUnitMove);
            this.grpMoveStock.Controls.Add(this.label2);
            this.grpMoveStock.Controls.Add(this.label3);
            this.grpMoveStock.Controls.Add(this.txtItemDescMove);
            this.grpMoveStock.Controls.Add(this.lblItemDescMove);
            this.grpMoveStock.Controls.Add(this.btnCancel);
            this.grpMoveStock.Controls.Add(this.btnAdd);
            this.grpMoveStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMoveStock.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.grpMoveStock.Location = new System.Drawing.Point(214, 122);
            this.grpMoveStock.Name = "grpMoveStock";
            this.grpMoveStock.Size = new System.Drawing.Size(437, 188);
            this.grpMoveStock.TabIndex = 173;
            this.grpMoveStock.TabStop = false;
            this.grpMoveStock.Visible = false;
            // 
            // numericQty
            // 
            this.numericQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericQty.Location = new System.Drawing.Point(136, 111);
            this.numericQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericQty.Name = "numericQty";
            this.numericQty.Size = new System.Drawing.Size(76, 24);
            this.numericQty.TabIndex = 187;
            this.numericQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numericQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // txtUnitMove
            // 
            this.txtUnitMove.Enabled = false;
            this.txtUnitMove.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUnitMove.Location = new System.Drawing.Point(136, 81);
            this.txtUnitMove.Name = "txtUnitMove";
            this.txtUnitMove.Size = new System.Drawing.Size(76, 24);
            this.txtUnitMove.TabIndex = 183;
            this.txtUnitMove.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(22, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 16);
            this.label2.TabIndex = 186;
            this.label2.Text = "Quantity";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(22, 86);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 16);
            this.label3.TabIndex = 185;
            this.label3.Text = "Unit";
            // 
            // txtItemDescMove
            // 
            this.txtItemDescMove.Enabled = false;
            this.txtItemDescMove.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemDescMove.Location = new System.Drawing.Point(136, 21);
            this.txtItemDescMove.Multiline = true;
            this.txtItemDescMove.Name = "txtItemDescMove";
            this.txtItemDescMove.Size = new System.Drawing.Size(268, 54);
            this.txtItemDescMove.TabIndex = 176;
            // 
            // lblItemDescMove
            // 
            this.lblItemDescMove.AutoSize = true;
            this.lblItemDescMove.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemDescMove.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblItemDescMove.Location = new System.Drawing.Point(18, 24);
            this.lblItemDescMove.Name = "lblItemDescMove";
            this.lblItemDescMove.Size = new System.Drawing.Size(104, 16);
            this.lblItemDescMove.TabIndex = 177;
            this.lblItemDescMove.Text = "Item Description";
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnCancel.Location = new System.Drawing.Point(234, 152);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(82, 23);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAdd.Location = new System.Drawing.Point(322, 152);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(82, 23);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "&Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtReceivedBy
            // 
            this.txtReceivedBy.Enabled = false;
            this.txtReceivedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReceivedBy.Location = new System.Drawing.Point(115, 565);
            this.txtReceivedBy.Multiline = true;
            this.txtReceivedBy.Name = "txtReceivedBy";
            this.txtReceivedBy.Size = new System.Drawing.Size(268, 28);
            this.txtReceivedBy.TabIndex = 4;
            this.txtReceivedBy.Leave += new System.EventHandler(this.txtReceivedBy_Leave);
            // 
            // lblClaimedBy
            // 
            this.lblClaimedBy.AutoSize = true;
            this.lblClaimedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClaimedBy.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblClaimedBy.Location = new System.Drawing.Point(32, 570);
            this.lblClaimedBy.Name = "lblClaimedBy";
            this.lblClaimedBy.Size = new System.Drawing.Size(77, 16);
            this.lblClaimedBy.TabIndex = 189;
            this.lblClaimedBy.Text = "Claimed By";
            // 
            // btnMoveStock
            // 
            this.btnMoveStock.Enabled = false;
            this.btnMoveStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMoveStock.Location = new System.Drawing.Point(689, 563);
            this.btnMoveStock.Name = "btnMoveStock";
            this.btnMoveStock.Size = new System.Drawing.Size(107, 32);
            this.btnMoveStock.TabIndex = 6;
            this.btnMoveStock.Text = "Move &Stocks";
            this.btnMoveStock.UseVisualStyleBackColor = true;
            this.btnMoveStock.Click += new System.EventHandler(this.btnMoveStock_Click);
            // 
            // lblInstructions
            // 
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblInstructions.Location = new System.Drawing.Point(31, 61);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(203, 16);
            this.lblInstructions.TabIndex = 175;
            this.lblInstructions.Text = "Enter item description to search...";
            // 
            // cboDepartment
            // 
            this.cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.Location = new System.Drawing.Point(537, 28);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(259, 24);
            this.cboDepartment.TabIndex = 1;
            this.cboDepartment.SelectedIndexChanged += new System.EventHandler(this.cboDepartment_SelectedIndexChanged);
            // 
            // dgItemsToMove
            // 
            this.dgItemsToMove.AllowUserToAddRows = false;
            this.dgItemsToMove.AllowUserToDeleteRows = false;
            this.dgItemsToMove.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgItemsToMove.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgItemsToMove.Enabled = false;
            this.dgItemsToMove.Location = new System.Drawing.Point(34, 366);
            this.dgItemsToMove.MultiSelect = false;
            this.dgItemsToMove.Name = "dgItemsToMove";
            this.dgItemsToMove.ReadOnly = true;
            this.dgItemsToMove.RowHeadersVisible = false;
            this.dgItemsToMove.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgItemsToMove.Size = new System.Drawing.Size(761, 194);
            this.dgItemsToMove.TabIndex = 190;
            // 
            // lblItemsToMove
            // 
            this.lblItemsToMove.AutoSize = true;
            this.lblItemsToMove.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemsToMove.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblItemsToMove.Location = new System.Drawing.Point(375, 347);
            this.lblItemsToMove.Name = "lblItemsToMove";
            this.lblItemsToMove.Size = new System.Drawing.Size(91, 16);
            this.lblItemsToMove.TabIndex = 191;
            this.lblItemsToMove.Text = "Items to move";
            // 
            // lblPendingItems
            // 
            this.lblPendingItems.AutoSize = true;
            this.lblPendingItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingItems.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPendingItems.Location = new System.Drawing.Point(34, 109);
            this.lblPendingItems.Name = "lblPendingItems";
            this.lblPendingItems.Size = new System.Drawing.Size(93, 16);
            this.lblPendingItems.TabIndex = 192;
            this.lblPendingItems.Text = "Pending items";
            // 
            // lblSelectDepartment
            // 
            this.lblSelectDepartment.AutoSize = true;
            this.lblSelectDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectDepartment.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSelectDepartment.Location = new System.Drawing.Point(303, 31);
            this.lblSelectDepartment.Name = "lblSelectDepartment";
            this.lblSelectDepartment.Size = new System.Drawing.Size(228, 16);
            this.lblSelectDepartment.TabIndex = 193;
            this.lblSelectDepartment.Text = "Select a department to move items to";
            // 
            // lblViewInformation
            // 
            this.lblViewInformation.AutoSize = true;
            this.lblViewInformation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblViewInformation.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblViewInformation.Location = new System.Drawing.Point(34, 325);
            this.lblViewInformation.Name = "lblViewInformation";
            this.lblViewInformation.Size = new System.Drawing.Size(167, 16);
            this.lblViewInformation.TabIndex = 194;
            this.lblViewInformation.Text = "Double click item to move..";
            // 
            // btnPreview
            // 
            this.btnPreview.Enabled = false;
            this.btnPreview.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPreview.Location = new System.Drawing.Point(576, 563);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(107, 32);
            this.btnPreview.TabIndex = 5;
            this.btnPreview.Text = "&Preview";
            this.btnPreview.UseVisualStyleBackColor = true;
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // btnViewGeneratedReports
            // 
            this.btnViewGeneratedReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewGeneratedReports.Location = new System.Drawing.Point(389, 563);
            this.btnViewGeneratedReports.Name = "btnViewGeneratedReports";
            this.btnViewGeneratedReports.Size = new System.Drawing.Size(181, 32);
            this.btnViewGeneratedReports.TabIndex = 195;
            this.btnViewGeneratedReports.Text = "&View Generated Reports";
            this.btnViewGeneratedReports.UseVisualStyleBackColor = true;
            this.btnViewGeneratedReports.Click += new System.EventHandler(this.btnViewGeneratedReports_Click);
            // 
            // grpWindow
            // 
            this.grpWindow.Controls.Add(this.btnClose);
            this.grpWindow.Controls.Add(this.btnView);
            this.grpWindow.Controls.Add(this.dgGeneratedReports);
            this.grpWindow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpWindow.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpWindow.Location = new System.Drawing.Point(3, 3);
            this.grpWindow.Name = "grpWindow";
            this.grpWindow.Size = new System.Drawing.Size(828, 622);
            this.grpWindow.TabIndex = 249;
            this.grpWindow.TabStop = false;
            this.grpWindow.Text = "Generated Reports";
            this.grpWindow.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Image = global::Stock_Monitoring_System.Properties.Resources.Cancel_96px;
            this.btnClose.Location = new System.Drawing.Point(799, -3);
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
            this.btnView.Location = new System.Drawing.Point(735, 582);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(80, 28);
            this.btnView.TabIndex = 17;
            this.btnView.Text = "&View";
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // dgGeneratedReports
            // 
            this.dgGeneratedReports.AllowUserToAddRows = false;
            this.dgGeneratedReports.AllowUserToDeleteRows = false;
            this.dgGeneratedReports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgGeneratedReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgGeneratedReports.Location = new System.Drawing.Point(17, 29);
            this.dgGeneratedReports.Name = "dgGeneratedReports";
            this.dgGeneratedReports.ReadOnly = true;
            this.dgGeneratedReports.RowHeadersVisible = false;
            this.dgGeneratedReports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgGeneratedReports.Size = new System.Drawing.Size(798, 547);
            this.dgGeneratedReports.TabIndex = 0;
            this.dgGeneratedReports.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgGeneratedReports_CellClick);
            // 
            // UserControl_Move_Stocks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.Controls.Add(this.grpWindow);
            this.Controls.Add(this.btnViewGeneratedReports);
            this.Controls.Add(this.btnPreview);
            this.Controls.Add(this.lblPendingItems);
            this.Controls.Add(this.lblViewInformation);
            this.Controls.Add(this.lblSelectDepartment);
            this.Controls.Add(this.lblItemsToMove);
            this.Controls.Add(this.dgItemsToMove);
            this.Controls.Add(this.grpMoveStock);
            this.Controls.Add(this.dgPendingItems);
            this.Controls.Add(this.txtReceivedBy);
            this.Controls.Add(this.lblClaimedBy);
            this.Controls.Add(this.cboDepartment);
            this.Controls.Add(this.lblInstructions);
            this.Controls.Add(this.btnMoveStock);
            this.Controls.Add(this.lblMsg);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.progMsg);
            this.Name = "UserControl_Move_Stocks";
            this.Size = new System.Drawing.Size(834, 634);
            this.Load += new System.EventHandler(this.UserControl_Stocks_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgPendingItems)).EndInit();
            this.grpMoveStock.ResumeLayout(false);
            this.grpMoveStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgItemsToMove)).EndInit();
            this.grpWindow.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgGeneratedReports)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgPendingItems;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Timer timerMsg;
        private System.Windows.Forms.ProgressBar progMsg;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.GroupBox grpMoveStock;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnMoveStock;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.TextBox txtUnitMove;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtItemDescMove;
        private System.Windows.Forms.Label lblItemDescMove;
        private System.Windows.Forms.NumericUpDown numericQty;
        private System.Windows.Forms.TextBox txtReceivedBy;
        private System.Windows.Forms.Label lblClaimedBy;
        private System.Windows.Forms.ComboBox cboDepartment;
        private System.Windows.Forms.DataGridView dgItemsToMove;
        private System.Windows.Forms.Label lblItemsToMove;
        private System.Windows.Forms.Label lblPendingItems;
        private System.Windows.Forms.Label lblSelectDepartment;
        private System.Windows.Forms.Label lblViewInformation;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Button btnViewGeneratedReports;
        private System.Windows.Forms.GroupBox grpWindow;
        private System.Windows.Forms.PictureBox btnClose;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.DataGridView dgGeneratedReports;
    }
}
