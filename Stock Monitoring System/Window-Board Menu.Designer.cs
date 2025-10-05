namespace Stock_Monitoring_System
{
    partial class Window_Board_Menu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Window_Board_Menu));
            this.timerDateTime = new System.Windows.Forms.Timer(this.components);
            this.timerPanelHide = new System.Windows.Forms.Timer(this.components);
            this.timerPanelShow = new System.Windows.Forms.Timer(this.components);
            this.timerUpdate = new System.Windows.Forms.Timer(this.components);
            this.panelUserControl = new System.Windows.Forms.Panel();
            this.lblPurchaseOrder = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnViewPurchaseOrder = new System.Windows.Forms.Button();
            this.dgPurchaseOrder = new System.Windows.Forms.DataGridView();
            this.lblPurchaseRequests = new System.Windows.Forms.Label();
            this.btnApprovePurchaseRequest = new System.Windows.Forms.Button();
            this.btnViewPurchaseRequest = new System.Windows.Forms.Button();
            this.dgPurchaseRequest = new System.Windows.Forms.DataGridView();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.panelSideBar = new System.Windows.Forms.Panel();
            this.picProfile = new System.Windows.Forms.PictureBox();
            this.btnHome = new System.Windows.Forms.PictureBox();
            this.btnSignOut = new System.Windows.Forms.PictureBox();
            this.btnUserProfile = new Bunifu.Framework.UI.BunifuFlatButton();
            this.panelMenuBar = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnRejectPurchaseRequest = new System.Windows.Forms.Button();
            this.txtPRComment = new System.Windows.Forms.TextBox();
            this.lblPurchaseRequestComment = new System.Windows.Forms.Label();
            this.lblDateTime = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgPurchaseOrder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgPurchaseRequest)).BeginInit();
            this.panelSideBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSignOut)).BeginInit();
            this.panelMenuBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerDateTime
            // 
            this.timerDateTime.Enabled = true;
            this.timerDateTime.Interval = 1000;
            this.timerDateTime.Tick += new System.EventHandler(this.timerDateTime_Tick);
            // 
            // timerPanelHide
            // 
            this.timerPanelHide.Interval = 25;
            this.timerPanelHide.Tick += new System.EventHandler(this.timerPanelHide_Tick);
            // 
            // timerPanelShow
            // 
            this.timerPanelShow.Interval = 25;
            this.timerPanelShow.Tick += new System.EventHandler(this.timerPanelShow_Tick);
            // 
            // timerUpdate
            // 
            this.timerUpdate.Enabled = true;
            this.timerUpdate.Interval = 30000;
            this.timerUpdate.Tick += new System.EventHandler(this.timerUpdate_Tick);
            // 
            // panelUserControl
            // 
            this.panelUserControl.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelUserControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelUserControl.Location = new System.Drawing.Point(1012, 42);
            this.panelUserControl.Name = "panelUserControl";
            this.panelUserControl.Size = new System.Drawing.Size(34, 634);
            this.panelUserControl.TabIndex = 213;
            // 
            // lblPurchaseOrder
            // 
            this.lblPurchaseOrder.AutoSize = true;
            this.lblPurchaseOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPurchaseOrder.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblPurchaseOrder.Location = new System.Drawing.Point(236, 362);
            this.lblPurchaseOrder.Name = "lblPurchaseOrder";
            this.lblPurchaseOrder.Size = new System.Drawing.Size(261, 18);
            this.lblPurchaseOrder.TabIndex = 221;
            this.lblPurchaseOrder.Text = "Purchase Orders Pending for Approval";
            // 
            // btnOK
            // 
            this.btnOK.Enabled = false;
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOK.Location = new System.Drawing.Point(862, 637);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 28);
            this.btnOK.TabIndex = 220;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnViewPurchaseOrder
            // 
            this.btnViewPurchaseOrder.Enabled = false;
            this.btnViewPurchaseOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewPurchaseOrder.Location = new System.Drawing.Point(943, 637);
            this.btnViewPurchaseOrder.Name = "btnViewPurchaseOrder";
            this.btnViewPurchaseOrder.Size = new System.Drawing.Size(67, 28);
            this.btnViewPurchaseOrder.TabIndex = 219;
            this.btnViewPurchaseOrder.Text = "View";
            this.btnViewPurchaseOrder.UseVisualStyleBackColor = true;
            this.btnViewPurchaseOrder.Click += new System.EventHandler(this.btnViewPurchaseOrder_Click);
            // 
            // dgPurchaseOrder
            // 
            this.dgPurchaseOrder.AllowUserToAddRows = false;
            this.dgPurchaseOrder.AllowUserToDeleteRows = false;
            this.dgPurchaseOrder.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgPurchaseOrder.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgPurchaseOrder.Location = new System.Drawing.Point(239, 383);
            this.dgPurchaseOrder.Name = "dgPurchaseOrder";
            this.dgPurchaseOrder.ReadOnly = true;
            this.dgPurchaseOrder.RowHeadersVisible = false;
            this.dgPurchaseOrder.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgPurchaseOrder.Size = new System.Drawing.Size(771, 252);
            this.dgPurchaseOrder.TabIndex = 218;
            this.dgPurchaseOrder.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgPurchaseOrder_CellClick);
            // 
            // lblPurchaseRequests
            // 
            this.lblPurchaseRequests.AutoSize = true;
            this.lblPurchaseRequests.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPurchaseRequests.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblPurchaseRequests.Location = new System.Drawing.Point(240, 78);
            this.lblPurchaseRequests.Name = "lblPurchaseRequests";
            this.lblPurchaseRequests.Size = new System.Drawing.Size(278, 18);
            this.lblPurchaseRequests.TabIndex = 217;
            this.lblPurchaseRequests.Text = "Purchase Requests Pending for Approval";
            // 
            // btnApprovePurchaseRequest
            // 
            this.btnApprovePurchaseRequest.Enabled = false;
            this.btnApprovePurchaseRequest.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApprovePurchaseRequest.Location = new System.Drawing.Point(782, 97);
            this.btnApprovePurchaseRequest.Name = "btnApprovePurchaseRequest";
            this.btnApprovePurchaseRequest.Size = new System.Drawing.Size(75, 28);
            this.btnApprovePurchaseRequest.TabIndex = 216;
            this.btnApprovePurchaseRequest.Text = "Approve";
            this.btnApprovePurchaseRequest.UseVisualStyleBackColor = true;
            this.btnApprovePurchaseRequest.Click += new System.EventHandler(this.btnApprovePurchaseRequest_Click);
            // 
            // btnViewPurchaseRequest
            // 
            this.btnViewPurchaseRequest.Enabled = false;
            this.btnViewPurchaseRequest.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewPurchaseRequest.Location = new System.Drawing.Point(942, 97);
            this.btnViewPurchaseRequest.Name = "btnViewPurchaseRequest";
            this.btnViewPurchaseRequest.Size = new System.Drawing.Size(67, 28);
            this.btnViewPurchaseRequest.TabIndex = 215;
            this.btnViewPurchaseRequest.Text = "View";
            this.btnViewPurchaseRequest.UseVisualStyleBackColor = true;
            this.btnViewPurchaseRequest.Click += new System.EventHandler(this.btnViewPurchaseRequest_Click);
            // 
            // dgPurchaseRequest
            // 
            this.dgPurchaseRequest.AllowUserToAddRows = false;
            this.dgPurchaseRequest.AllowUserToDeleteRows = false;
            this.dgPurchaseRequest.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgPurchaseRequest.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgPurchaseRequest.Location = new System.Drawing.Point(239, 99);
            this.dgPurchaseRequest.Name = "dgPurchaseRequest";
            this.dgPurchaseRequest.ReadOnly = true;
            this.dgPurchaseRequest.RowHeadersVisible = false;
            this.dgPurchaseRequest.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgPurchaseRequest.Size = new System.Drawing.Size(538, 252);
            this.dgPurchaseRequest.TabIndex = 214;
            this.dgPurchaseRequest.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgPurchaseRequest_CellClick);
            // 
            // statusStrip
            // 
            this.statusStrip.Location = new System.Drawing.Point(212, 676);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(834, 22);
            this.statusStrip.TabIndex = 212;
            this.statusStrip.Text = "statusStrip1";
            // 
            // panelSideBar
            // 
            this.panelSideBar.BackColor = System.Drawing.Color.Black;
            this.panelSideBar.Controls.Add(this.picProfile);
            this.panelSideBar.Controls.Add(this.btnHome);
            this.panelSideBar.Controls.Add(this.btnSignOut);
            this.panelSideBar.Controls.Add(this.btnUserProfile);
            this.panelSideBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSideBar.Location = new System.Drawing.Point(0, 42);
            this.panelSideBar.Margin = new System.Windows.Forms.Padding(4);
            this.panelSideBar.Name = "panelSideBar";
            this.panelSideBar.Size = new System.Drawing.Size(212, 656);
            this.panelSideBar.TabIndex = 210;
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
            this.panelMenuBar.TabIndex = 211;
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
            // btnRejectPurchaseRequest
            // 
            this.btnRejectPurchaseRequest.Enabled = false;
            this.btnRejectPurchaseRequest.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRejectPurchaseRequest.Location = new System.Drawing.Point(862, 97);
            this.btnRejectPurchaseRequest.Name = "btnRejectPurchaseRequest";
            this.btnRejectPurchaseRequest.Size = new System.Drawing.Size(75, 28);
            this.btnRejectPurchaseRequest.TabIndex = 222;
            this.btnRejectPurchaseRequest.Text = "Reject";
            this.btnRejectPurchaseRequest.UseVisualStyleBackColor = true;
            this.btnRejectPurchaseRequest.Click += new System.EventHandler(this.btnRejectPurchaseRequest_Click);
            // 
            // txtPRComment
            // 
            this.txtPRComment.Enabled = false;
            this.txtPRComment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPRComment.Location = new System.Drawing.Point(782, 157);
            this.txtPRComment.Margin = new System.Windows.Forms.Padding(2);
            this.txtPRComment.Multiline = true;
            this.txtPRComment.Name = "txtPRComment";
            this.txtPRComment.Size = new System.Drawing.Size(228, 194);
            this.txtPRComment.TabIndex = 223;
            this.txtPRComment.TextChanged += new System.EventHandler(this.txtPRComment_TextChanged);
            // 
            // lblPurchaseRequestComment
            // 
            this.lblPurchaseRequestComment.AutoSize = true;
            this.lblPurchaseRequestComment.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPurchaseRequestComment.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblPurchaseRequestComment.Location = new System.Drawing.Point(807, 136);
            this.lblPurchaseRequestComment.Name = "lblPurchaseRequestComment";
            this.lblPurchaseRequestComment.Size = new System.Drawing.Size(168, 18);
            this.lblPurchaseRequestComment.TabIndex = 224;
            this.lblPurchaseRequestComment.Text = "Comments/Suggestions";
            // 
            // lblDateTime
            // 
            this.lblDateTime.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblDateTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateTime.ForeColor = System.Drawing.Color.Black;
            this.lblDateTime.Location = new System.Drawing.Point(847, 678);
            this.lblDateTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(186, 19);
            this.lblDateTime.TabIndex = 225;
            this.lblDateTime.Text = "Time and Date";
            this.lblDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Window_Board_Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(232)))), ((int)(((byte)(220)))));
            this.ClientSize = new System.Drawing.Size(1046, 698);
            this.Controls.Add(this.lblDateTime);
            this.Controls.Add(this.panelUserControl);
            this.Controls.Add(this.lblPurchaseRequestComment);
            this.Controls.Add(this.txtPRComment);
            this.Controls.Add(this.btnRejectPurchaseRequest);
            this.Controls.Add(this.lblPurchaseOrder);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnViewPurchaseOrder);
            this.Controls.Add(this.dgPurchaseOrder);
            this.Controls.Add(this.lblPurchaseRequests);
            this.Controls.Add(this.btnApprovePurchaseRequest);
            this.Controls.Add(this.btnViewPurchaseRequest);
            this.Controls.Add(this.dgPurchaseRequest);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.panelSideBar);
            this.Controls.Add(this.panelMenuBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Window_Board_Menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Window_Board_Menu";
            this.Load += new System.EventHandler(this.Window_Board_Menu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgPurchaseOrder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgPurchaseRequest)).EndInit();
            this.panelSideBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picProfile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSignOut)).EndInit();
            this.panelMenuBar.ResumeLayout(false);
            this.panelMenuBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timerDateTime;
        private System.Windows.Forms.Timer timerPanelHide;
        private System.Windows.Forms.Timer timerPanelShow;
        private System.Windows.Forms.Timer timerUpdate;
        private System.Windows.Forms.Panel panelUserControl;
        private System.Windows.Forms.Label lblPurchaseOrder;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnViewPurchaseOrder;
        private System.Windows.Forms.DataGridView dgPurchaseOrder;
        private System.Windows.Forms.Label lblPurchaseRequests;
        private System.Windows.Forms.Button btnApprovePurchaseRequest;
        private System.Windows.Forms.Button btnViewPurchaseRequest;
        private System.Windows.Forms.DataGridView dgPurchaseRequest;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.Panel panelSideBar;
        private System.Windows.Forms.PictureBox picProfile;
        private System.Windows.Forms.PictureBox btnHome;
        public System.Windows.Forms.PictureBox btnSignOut;
        private Bunifu.Framework.UI.BunifuFlatButton btnUserProfile;
        private System.Windows.Forms.Panel panelMenuBar;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnRejectPurchaseRequest;
        private System.Windows.Forms.TextBox txtPRComment;
        private System.Windows.Forms.Label lblPurchaseRequestComment;
        private System.Windows.Forms.Label lblDateTime;
    }
}