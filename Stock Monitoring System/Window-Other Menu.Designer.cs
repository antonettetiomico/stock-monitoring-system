namespace Stock_Monitoring_System
{
    partial class Window_Other_Menu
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

        #region Windows Form Designer generated code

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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Window_Other_Menu));
            this.panelUserControl = new System.Windows.Forms.Panel();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.panelSideBar = new System.Windows.Forms.Panel();
            this.btnCreatePurchaseRequest = new Bunifu.Framework.UI.BunifuFlatButton();
            this.picProfile = new System.Windows.Forms.PictureBox();
            this.btnHome = new System.Windows.Forms.PictureBox();
            this.btnSignOut = new System.Windows.Forms.PictureBox();
            this.btnUserProfile = new Bunifu.Framework.UI.BunifuFlatButton();
            this.panelMenuBar = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.timerDateTime = new System.Windows.Forms.Timer(this.components);
            this.timerPanelShow = new System.Windows.Forms.Timer(this.components);
            this.timerPanelHide = new System.Windows.Forms.Timer(this.components);
            this.timerUpdate = new System.Windows.Forms.Timer(this.components);
            this.lblPurchaseRequests = new System.Windows.Forms.Label();
            this.btnView = new System.Windows.Forms.Button();
            this.dgGeneratedRequests = new System.Windows.Forms.DataGridView();
            this.lblItemsAvailable = new System.Windows.Forms.Label();
            this.dgItems = new System.Windows.Forms.DataGridView();
            this.txtComments = new System.Windows.Forms.TextBox();
            this.cboFilter = new System.Windows.Forms.ComboBox();
            this.panelSideBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSignOut)).BeginInit();
            this.panelMenuBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgGeneratedRequests)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).BeginInit();
            this.SuspendLayout();
            // 
            // panelUserControl
            // 
            this.panelUserControl.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelUserControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelUserControl.Location = new System.Drawing.Point(1012, 42);
            this.panelUserControl.Name = "panelUserControl";
            this.panelUserControl.Size = new System.Drawing.Size(34, 634);
            this.panelUserControl.TabIndex = 9;
            // 
            // lblDateTime
            // 
            this.lblDateTime.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblDateTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateTime.ForeColor = System.Drawing.Color.Black;
            this.lblDateTime.Location = new System.Drawing.Point(847, 676);
            this.lblDateTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(186, 19);
            this.lblDateTime.TabIndex = 7;
            this.lblDateTime.Text = "Time and Date";
            this.lblDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // statusStrip
            // 
            this.statusStrip.Location = new System.Drawing.Point(212, 676);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(834, 22);
            this.statusStrip.TabIndex = 8;
            this.statusStrip.Text = "statusStrip1";
            // 
            // panelSideBar
            // 
            this.panelSideBar.BackColor = System.Drawing.Color.Black;
            this.panelSideBar.Controls.Add(this.btnCreatePurchaseRequest);
            this.panelSideBar.Controls.Add(this.picProfile);
            this.panelSideBar.Controls.Add(this.btnHome);
            this.panelSideBar.Controls.Add(this.btnSignOut);
            this.panelSideBar.Controls.Add(this.btnUserProfile);
            this.panelSideBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSideBar.Location = new System.Drawing.Point(0, 42);
            this.panelSideBar.Margin = new System.Windows.Forms.Padding(4);
            this.panelSideBar.Name = "panelSideBar";
            this.panelSideBar.Size = new System.Drawing.Size(212, 656);
            this.panelSideBar.TabIndex = 5;
            // 
            // btnCreatePurchaseRequest
            // 
            this.btnCreatePurchaseRequest.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.btnCreatePurchaseRequest.BackColor = System.Drawing.Color.Black;
            this.btnCreatePurchaseRequest.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnCreatePurchaseRequest.BorderRadius = 0;
            this.btnCreatePurchaseRequest.ButtonText = "     Purchase Request";
            this.btnCreatePurchaseRequest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreatePurchaseRequest.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnCreatePurchaseRequest.Iconcolor = System.Drawing.Color.Transparent;
            this.btnCreatePurchaseRequest.Iconimage = global::Stock_Monitoring_System.Properties.Resources.Request_96px;
            this.btnCreatePurchaseRequest.Iconimage_right = null;
            this.btnCreatePurchaseRequest.Iconimage_right_Selected = null;
            this.btnCreatePurchaseRequest.Iconimage_Selected = null;
            this.btnCreatePurchaseRequest.IconZoom = 40D;
            this.btnCreatePurchaseRequest.IsTab = true;
            this.btnCreatePurchaseRequest.Location = new System.Drawing.Point(0, 248);
            this.btnCreatePurchaseRequest.Margin = new System.Windows.Forms.Padding(7);
            this.btnCreatePurchaseRequest.Name = "btnCreatePurchaseRequest";
            this.btnCreatePurchaseRequest.Normalcolor = System.Drawing.Color.Black;
            this.btnCreatePurchaseRequest.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(232)))), ((int)(((byte)(220)))));
            this.btnCreatePurchaseRequest.OnHoverTextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnCreatePurchaseRequest.selected = false;
            this.btnCreatePurchaseRequest.Size = new System.Drawing.Size(221, 48);
            this.btnCreatePurchaseRequest.TabIndex = 11;
            this.btnCreatePurchaseRequest.Textcolor = System.Drawing.Color.White;
            this.btnCreatePurchaseRequest.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreatePurchaseRequest.Click += new System.EventHandler(this.btnCreatePurchaseRequest_Click);
            // 
            // picProfile
            // 
            this.picProfile.Enabled = false;
            this.picProfile.Location = new System.Drawing.Point(12, 8);
            this.picProfile.Name = "picProfile";
            this.picProfile.Size = new System.Drawing.Size(187, 177);
            this.picProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProfile.TabIndex = 10;
            this.picProfile.TabStop = false;
            this.picProfile.DoubleClick += new System.EventHandler(this.picProfile_DoubleClick);
            // 
            // btnHome
            // 
            this.btnHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHome.Image = global::Stock_Monitoring_System.Properties.Resources.Home_48px;
            this.btnHome.Location = new System.Drawing.Point(59, 599);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(34, 35);
            this.btnHome.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnHome.TabIndex = 9;
            this.btnHome.TabStop = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnSignOut
            // 
            this.btnSignOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignOut.Image = global::Stock_Monitoring_System.Properties.Resources.Shutdown_96px;
            this.btnSignOut.Location = new System.Drawing.Point(99, 599);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(38, 35);
            this.btnSignOut.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnSignOut.TabIndex = 7;
            this.btnSignOut.TabStop = false;
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            // 
            // btnUserProfile
            // 
            this.btnUserProfile.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.btnUserProfile.BackColor = System.Drawing.Color.Black;
            this.btnUserProfile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnUserProfile.BorderRadius = 0;
            this.btnUserProfile.ButtonText = "     Edit your profile";
            this.btnUserProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUserProfile.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnUserProfile.Iconcolor = System.Drawing.Color.Transparent;
            this.btnUserProfile.Iconimage = global::Stock_Monitoring_System.Properties.Resources.Gender_Neutral_User_96px;
            this.btnUserProfile.Iconimage_right = null;
            this.btnUserProfile.Iconimage_right_Selected = null;
            this.btnUserProfile.Iconimage_Selected = null;
            this.btnUserProfile.IconZoom = 40D;
            this.btnUserProfile.IsTab = true;
            this.btnUserProfile.Location = new System.Drawing.Point(0, 194);
            this.btnUserProfile.Margin = new System.Windows.Forms.Padding(7);
            this.btnUserProfile.Name = "btnUserProfile";
            this.btnUserProfile.Normalcolor = System.Drawing.Color.Black;
            this.btnUserProfile.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(232)))), ((int)(((byte)(220)))));
            this.btnUserProfile.OnHoverTextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnUserProfile.selected = false;
            this.btnUserProfile.Size = new System.Drawing.Size(221, 48);
            this.btnUserProfile.TabIndex = 5;
            this.btnUserProfile.Textcolor = System.Drawing.Color.White;
            this.btnUserProfile.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUserProfile.Click += new System.EventHandler(this.btnUserProfile_Click);
            // 
            // panelMenuBar
            // 
            this.panelMenuBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(200)))), ((int)(((byte)(55)))));
            this.panelMenuBar.Controls.Add(this.lblName);
            this.panelMenuBar.Controls.Add(this.lblTitle);
            this.panelMenuBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMenuBar.Location = new System.Drawing.Point(0, 0);
            this.panelMenuBar.Margin = new System.Windows.Forms.Padding(4);
            this.panelMenuBar.Name = "panelMenuBar";
            this.panelMenuBar.Size = new System.Drawing.Size(1046, 42);
            this.panelMenuBar.TabIndex = 6;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Garamond", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.lblName.Location = new System.Drawing.Point(11, 12);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(46, 18);
            this.lblName.TabIndex = 28;
            this.lblName.Text = "Name";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Garamond", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.lblTitle.Location = new System.Drawing.Point(511, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(280, 30);
            this.lblTitle.TabIndex = 26;
            this.lblTitle.Text = "Stock Monitoring System";
            // 
            // timerDateTime
            // 
            this.timerDateTime.Enabled = true;
            this.timerDateTime.Interval = 1000;
            this.timerDateTime.Tick += new System.EventHandler(this.timerDateTime_Tick);
            // 
            // timerPanelShow
            // 
            this.timerPanelShow.Interval = 25;
            this.timerPanelShow.Tick += new System.EventHandler(this.timerPanelShow_Tick);
            // 
            // timerPanelHide
            // 
            this.timerPanelHide.Interval = 25;
            this.timerPanelHide.Tick += new System.EventHandler(this.timerPanelHide_Tick);
            // 
            // timerUpdate
            // 
            this.timerUpdate.Enabled = true;
            this.timerUpdate.Interval = 30000;
            this.timerUpdate.Tick += new System.EventHandler(this.timerUpdate_Tick);
            // 
            // lblPurchaseRequests
            // 
            this.lblPurchaseRequests.AutoSize = true;
            this.lblPurchaseRequests.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPurchaseRequests.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblPurchaseRequests.Location = new System.Drawing.Point(237, 58);
            this.lblPurchaseRequests.Name = "lblPurchaseRequests";
            this.lblPurchaseRequests.Size = new System.Drawing.Size(138, 18);
            this.lblPurchaseRequests.TabIndex = 215;
            this.lblPurchaseRequests.Text = "Purchase Requests";
            // 
            // btnView
            // 
            this.btnView.Enabled = false;
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnView.Location = new System.Drawing.Point(939, 393);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(67, 28);
            this.btnView.TabIndex = 214;
            this.btnView.Text = "&View";
            this.btnView.UseVisualStyleBackColor = true;
            // 
            // dgGeneratedRequests
            // 
            this.dgGeneratedRequests.AllowUserToAddRows = false;
            this.dgGeneratedRequests.AllowUserToDeleteRows = false;
            this.dgGeneratedRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgGeneratedRequests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgGeneratedRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgGeneratedRequests.Location = new System.Drawing.Point(240, 86);
            this.dgGeneratedRequests.Name = "dgGeneratedRequests";
            this.dgGeneratedRequests.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgGeneratedRequests.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgGeneratedRequests.RowHeadersVisible = false;
            this.dgGeneratedRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgGeneratedRequests.Size = new System.Drawing.Size(769, 248);
            this.dgGeneratedRequests.TabIndex = 213;
            this.dgGeneratedRequests.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgGeneratedRequests_CellClick);
            // 
            // lblItemsAvailable
            // 
            this.lblItemsAvailable.AutoSize = true;
            this.lblItemsAvailable.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemsAvailable.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblItemsAvailable.Location = new System.Drawing.Point(238, 462);
            this.lblItemsAvailable.Name = "lblItemsAvailable";
            this.lblItemsAvailable.Size = new System.Drawing.Size(163, 18);
            this.lblItemsAvailable.TabIndex = 217;
            this.lblItemsAvailable.Text = "Items Available in Stock";
            // 
            // dgItems
            // 
            this.dgItems.AllowUserToAddRows = false;
            this.dgItems.AllowUserToDeleteRows = false;
            this.dgItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgItems.Location = new System.Drawing.Point(240, 484);
            this.dgItems.Name = "dgItems";
            this.dgItems.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgItems.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgItems.RowHeadersVisible = false;
            this.dgItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgItems.Size = new System.Drawing.Size(769, 189);
            this.dgItems.TabIndex = 216;
            // 
            // txtComments
            // 
            this.txtComments.Enabled = false;
            this.txtComments.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComments.Location = new System.Drawing.Point(240, 339);
            this.txtComments.Margin = new System.Windows.Forms.Padding(2);
            this.txtComments.Multiline = true;
            this.txtComments.Name = "txtComments";
            this.txtComments.Size = new System.Drawing.Size(691, 113);
            this.txtComments.TabIndex = 218;
            // 
            // cboFilter
            // 
            this.cboFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilter.FormattingEnabled = true;
            this.cboFilter.Items.AddRange(new object[] {
            "All",
            "Pending",
            "Approved",
            "Rejected",
            "Waiting for Delivery",
            "Processed"});
            this.cboFilter.Location = new System.Drawing.Point(854, 57);
            this.cboFilter.Margin = new System.Windows.Forms.Padding(2);
            this.cboFilter.Name = "cboFilter";
            this.cboFilter.Size = new System.Drawing.Size(155, 24);
            this.cboFilter.TabIndex = 219;
            this.cboFilter.SelectedIndexChanged += new System.EventHandler(this.cboFilter_SelectedIndexChanged);
            // 
            // Window_Other_Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(232)))), ((int)(((byte)(220)))));
            this.ClientSize = new System.Drawing.Size(1046, 698);
            this.Controls.Add(this.panelUserControl);
            this.Controls.Add(this.lblDateTime);
            this.Controls.Add(this.cboFilter);
            this.Controls.Add(this.txtComments);
            this.Controls.Add(this.lblItemsAvailable);
            this.Controls.Add(this.dgItems);
            this.Controls.Add(this.lblPurchaseRequests);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.dgGeneratedRequests);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.panelSideBar);
            this.Controls.Add(this.panelMenuBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Window_Other_Menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main Menu";
            this.Load += new System.EventHandler(this.Window_Other_Menu_Load);
            this.panelSideBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picProfile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSignOut)).EndInit();
            this.panelMenuBar.ResumeLayout(false);
            this.panelMenuBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgGeneratedRequests)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelUserControl;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.PictureBox btnHome;
        public System.Windows.Forms.PictureBox btnSignOut;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.Panel panelSideBar;
        private System.Windows.Forms.PictureBox picProfile;
        private Bunifu.Framework.UI.BunifuFlatButton btnUserProfile;
        private System.Windows.Forms.Panel panelMenuBar;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Timer timerDateTime;
        private System.Windows.Forms.Timer timerPanelShow;
        private System.Windows.Forms.Timer timerPanelHide;
        private System.Windows.Forms.Timer timerUpdate;
        private System.Windows.Forms.Label lblPurchaseRequests;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.DataGridView dgGeneratedRequests;
        private System.Windows.Forms.Label lblItemsAvailable;
        private System.Windows.Forms.DataGridView dgItems;
        private Bunifu.Framework.UI.BunifuFlatButton btnCreatePurchaseRequest;
        private System.Windows.Forms.TextBox txtComments;
        private System.Windows.Forms.ComboBox cboFilter;
    }
}