namespace Stock_Monitoring_System
{
    partial class Window_Main_Menu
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Window_Main_Menu));
            this.panelSideBar = new System.Windows.Forms.Panel();
            this.btnLogs = new Bunifu.Framework.UI.BunifuFlatButton();
            this.btnBackupAndRestore = new Bunifu.Framework.UI.BunifuFlatButton();
            this.btnInspection = new Bunifu.Framework.UI.BunifuFlatButton();
            this.btnDisposal = new Bunifu.Framework.UI.BunifuFlatButton();
            this.picConfirmationWarning = new System.Windows.Forms.PictureBox();
            this.btnSettings = new Bunifu.Framework.UI.BunifuFlatButton();
            this.picProfile = new System.Windows.Forms.PictureBox();
            this.btnHome = new System.Windows.Forms.PictureBox();
            this.btnSignOut = new System.Windows.Forms.PictureBox();
            this.btnOtherUsers = new Bunifu.Framework.UI.BunifuFlatButton();
            this.btnUserProfile = new Bunifu.Framework.UI.BunifuFlatButton();
            this.lblName = new System.Windows.Forms.Label();
            this.panelMenuBar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.timerDateTime = new System.Windows.Forms.Timer(this.components);
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.panelUserControl = new System.Windows.Forms.Panel();
            this.timerPanelShow = new System.Windows.Forms.Timer(this.components);
            this.timerPanelHide = new System.Windows.Forms.Timer(this.components);
            this.lblMoveStocks = new System.Windows.Forms.Label();
            this.lblViewItems = new System.Windows.Forms.Label();
            this.lblPrintBarcode = new System.Windows.Forms.Label();
            this.timerUpdate = new System.Windows.Forms.Timer(this.components);
            this.dgApprovedPOs = new System.Windows.Forms.DataGridView();
            this.dgApprovedPRs = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnPurchaseOrder = new System.Windows.Forms.PictureBox();
            this.btnPurchaseRequest = new System.Windows.Forms.PictureBox();
            this.btnPrintBarcode = new System.Windows.Forms.PictureBox();
            this.btnViewItems = new System.Windows.Forms.PictureBox();
            this.btnMoveStocks = new System.Windows.Forms.PictureBox();
            this.lblApprovedPurchaseRequests = new System.Windows.Forms.Label();
            this.lblApprovedPurchaseOrders = new System.Windows.Forms.Label();
            this.lblProcurementPRs = new System.Windows.Forms.Label();
            this.dgProcurementPRs = new System.Windows.Forms.DataGridView();
            this.txtComments = new System.Windows.Forms.TextBox();
            this.panelSideBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picConfirmationWarning)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProfile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSignOut)).BeginInit();
            this.panelMenuBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgApprovedPOs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgApprovedPRs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPurchaseOrder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPurchaseRequest)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPrintBarcode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnViewItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMoveStocks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgProcurementPRs)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSideBar
            // 
            this.panelSideBar.BackColor = System.Drawing.Color.Black;
            this.panelSideBar.Controls.Add(this.btnLogs);
            this.panelSideBar.Controls.Add(this.btnBackupAndRestore);
            this.panelSideBar.Controls.Add(this.btnInspection);
            this.panelSideBar.Controls.Add(this.btnDisposal);
            this.panelSideBar.Controls.Add(this.picConfirmationWarning);
            this.panelSideBar.Controls.Add(this.btnSettings);
            this.panelSideBar.Controls.Add(this.picProfile);
            this.panelSideBar.Controls.Add(this.btnHome);
            this.panelSideBar.Controls.Add(this.btnSignOut);
            this.panelSideBar.Controls.Add(this.btnOtherUsers);
            this.panelSideBar.Controls.Add(this.btnUserProfile);
            this.panelSideBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSideBar.Location = new System.Drawing.Point(0, 42);
            this.panelSideBar.Margin = new System.Windows.Forms.Padding(4);
            this.panelSideBar.Name = "panelSideBar";
            this.panelSideBar.Size = new System.Drawing.Size(212, 656);
            this.panelSideBar.TabIndex = 0;
            // 
            // btnLogs
            // 
            this.btnLogs.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.btnLogs.BackColor = System.Drawing.Color.Black;
            this.btnLogs.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnLogs.BorderRadius = 0;
            this.btnLogs.ButtonText = "     Logs";
            this.btnLogs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogs.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnLogs.Iconcolor = System.Drawing.Color.Transparent;
            this.btnLogs.Iconimage = global::Stock_Monitoring_System.Properties.Resources.Logs_96px;
            this.btnLogs.Iconimage_right = null;
            this.btnLogs.Iconimage_right_Selected = null;
            this.btnLogs.Iconimage_Selected = null;
            this.btnLogs.IconZoom = 40D;
            this.btnLogs.IsTab = true;
            this.btnLogs.Location = new System.Drawing.Point(0, 478);
            this.btnLogs.Margin = new System.Windows.Forms.Padding(21);
            this.btnLogs.Name = "btnLogs";
            this.btnLogs.Normalcolor = System.Drawing.Color.Black;
            this.btnLogs.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(232)))), ((int)(((byte)(220)))));
            this.btnLogs.OnHoverTextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnLogs.selected = false;
            this.btnLogs.Size = new System.Drawing.Size(221, 48);
            this.btnLogs.TabIndex = 64;
            this.btnLogs.Textcolor = System.Drawing.Color.White;
            this.btnLogs.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogs.Click += new System.EventHandler(this.btnLogs_Click);
            // 
            // btnBackupAndRestore
            // 
            this.btnBackupAndRestore.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.btnBackupAndRestore.BackColor = System.Drawing.Color.Black;
            this.btnBackupAndRestore.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnBackupAndRestore.BorderRadius = 0;
            this.btnBackupAndRestore.ButtonText = "     Backup and Restore";
            this.btnBackupAndRestore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackupAndRestore.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnBackupAndRestore.Iconcolor = System.Drawing.Color.Transparent;
            this.btnBackupAndRestore.Iconimage = global::Stock_Monitoring_System.Properties.Resources.Backup_and_Restore;
            this.btnBackupAndRestore.Iconimage_right = null;
            this.btnBackupAndRestore.Iconimage_right_Selected = null;
            this.btnBackupAndRestore.Iconimage_Selected = null;
            this.btnBackupAndRestore.IconZoom = 40D;
            this.btnBackupAndRestore.IsTab = true;
            this.btnBackupAndRestore.Location = new System.Drawing.Point(0, 427);
            this.btnBackupAndRestore.Margin = new System.Windows.Forms.Padding(16);
            this.btnBackupAndRestore.Name = "btnBackupAndRestore";
            this.btnBackupAndRestore.Normalcolor = System.Drawing.Color.Black;
            this.btnBackupAndRestore.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(232)))), ((int)(((byte)(220)))));
            this.btnBackupAndRestore.OnHoverTextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnBackupAndRestore.selected = false;
            this.btnBackupAndRestore.Size = new System.Drawing.Size(221, 48);
            this.btnBackupAndRestore.TabIndex = 63;
            this.btnBackupAndRestore.Textcolor = System.Drawing.Color.White;
            this.btnBackupAndRestore.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackupAndRestore.Click += new System.EventHandler(this.btnBackupAndRestore_Click);
            // 
            // btnInspection
            // 
            this.btnInspection.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.btnInspection.BackColor = System.Drawing.Color.Black;
            this.btnInspection.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnInspection.BorderRadius = 0;
            this.btnInspection.ButtonText = "     Inspection Report";
            this.btnInspection.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInspection.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnInspection.Iconcolor = System.Drawing.Color.Transparent;
            this.btnInspection.Iconimage = global::Stock_Monitoring_System.Properties.Resources.Inspection_96px;
            this.btnInspection.Iconimage_right = null;
            this.btnInspection.Iconimage_right_Selected = null;
            this.btnInspection.Iconimage_Selected = null;
            this.btnInspection.IconZoom = 40D;
            this.btnInspection.IsTab = true;
            this.btnInspection.Location = new System.Drawing.Point(0, 274);
            this.btnInspection.Margin = new System.Windows.Forms.Padding(16);
            this.btnInspection.Name = "btnInspection";
            this.btnInspection.Normalcolor = System.Drawing.Color.Black;
            this.btnInspection.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(232)))), ((int)(((byte)(220)))));
            this.btnInspection.OnHoverTextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnInspection.selected = false;
            this.btnInspection.Size = new System.Drawing.Size(221, 48);
            this.btnInspection.TabIndex = 62;
            this.btnInspection.Textcolor = System.Drawing.Color.White;
            this.btnInspection.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInspection.Click += new System.EventHandler(this.btnInspection_Click);
            // 
            // btnDisposal
            // 
            this.btnDisposal.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.btnDisposal.BackColor = System.Drawing.Color.Black;
            this.btnDisposal.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDisposal.BorderRadius = 0;
            this.btnDisposal.ButtonText = "     Disposal Report";
            this.btnDisposal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDisposal.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDisposal.Iconcolor = System.Drawing.Color.Transparent;
            this.btnDisposal.Iconimage = global::Stock_Monitoring_System.Properties.Resources.Disposal_96px;
            this.btnDisposal.Iconimage_right = null;
            this.btnDisposal.Iconimage_right_Selected = null;
            this.btnDisposal.Iconimage_Selected = null;
            this.btnDisposal.IconZoom = 40D;
            this.btnDisposal.IsTab = true;
            this.btnDisposal.Location = new System.Drawing.Point(0, 223);
            this.btnDisposal.Margin = new System.Windows.Forms.Padding(9);
            this.btnDisposal.Name = "btnDisposal";
            this.btnDisposal.Normalcolor = System.Drawing.Color.Black;
            this.btnDisposal.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(232)))), ((int)(((byte)(220)))));
            this.btnDisposal.OnHoverTextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnDisposal.selected = false;
            this.btnDisposal.Size = new System.Drawing.Size(221, 48);
            this.btnDisposal.TabIndex = 60;
            this.btnDisposal.Textcolor = System.Drawing.Color.White;
            this.btnDisposal.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDisposal.Click += new System.EventHandler(this.btnDisposal_Click);
            // 
            // picConfirmationWarning
            // 
            this.picConfirmationWarning.BackColor = System.Drawing.Color.Transparent;
            this.picConfirmationWarning.Image = global::Stock_Monitoring_System.Properties.Resources.High_Importance_96px;
            this.picConfirmationWarning.Location = new System.Drawing.Point(186, 346);
            this.picConfirmationWarning.Name = "picConfirmationWarning";
            this.picConfirmationWarning.Size = new System.Drawing.Size(21, 22);
            this.picConfirmationWarning.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picConfirmationWarning.TabIndex = 59;
            this.picConfirmationWarning.TabStop = false;
            this.picConfirmationWarning.Visible = false;
            // 
            // btnSettings
            // 
            this.btnSettings.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.btnSettings.BackColor = System.Drawing.Color.Black;
            this.btnSettings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSettings.BorderRadius = 0;
            this.btnSettings.ButtonText = "     Settings";
            this.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSettings.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSettings.Iconcolor = System.Drawing.Color.Transparent;
            this.btnSettings.Iconimage = global::Stock_Monitoring_System.Properties.Resources.Settings_96px;
            this.btnSettings.Iconimage_right = null;
            this.btnSettings.Iconimage_right_Selected = null;
            this.btnSettings.Iconimage_Selected = null;
            this.btnSettings.IconZoom = 40D;
            this.btnSettings.IsTab = true;
            this.btnSettings.Location = new System.Drawing.Point(0, 376);
            this.btnSettings.Margin = new System.Windows.Forms.Padding(12);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Normalcolor = System.Drawing.Color.Black;
            this.btnSettings.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(232)))), ((int)(((byte)(220)))));
            this.btnSettings.OnHoverTextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSettings.selected = false;
            this.btnSettings.Size = new System.Drawing.Size(221, 48);
            this.btnSettings.TabIndex = 12;
            this.btnSettings.Textcolor = System.Drawing.Color.White;
            this.btnSettings.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // picProfile
            // 
            this.picProfile.Enabled = false;
            this.picProfile.Location = new System.Drawing.Point(32, 13);
            this.picProfile.Name = "picProfile";
            this.picProfile.Size = new System.Drawing.Size(156, 145);
            this.picProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProfile.TabIndex = 10;
            this.picProfile.TabStop = false;
            this.picProfile.DoubleClick += new System.EventHandler(this.picProfile_DoubleClick);
            // 
            // btnHome
            // 
            this.btnHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHome.Image = global::Stock_Monitoring_System.Properties.Resources.Home_48px;
            this.btnHome.Location = new System.Drawing.Point(65, 599);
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
            this.btnSignOut.Location = new System.Drawing.Point(105, 599);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(38, 35);
            this.btnSignOut.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnSignOut.TabIndex = 7;
            this.btnSignOut.TabStop = false;
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            // 
            // btnOtherUsers
            // 
            this.btnOtherUsers.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.btnOtherUsers.BackColor = System.Drawing.Color.Black;
            this.btnOtherUsers.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnOtherUsers.BorderRadius = 0;
            this.btnOtherUsers.ButtonText = "     Manage other users";
            this.btnOtherUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOtherUsers.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnOtherUsers.Iconcolor = System.Drawing.Color.Transparent;
            this.btnOtherUsers.Iconimage = global::Stock_Monitoring_System.Properties.Resources.Conference_Foreground_Selected_96px;
            this.btnOtherUsers.Iconimage_right = null;
            this.btnOtherUsers.Iconimage_right_Selected = null;
            this.btnOtherUsers.Iconimage_Selected = null;
            this.btnOtherUsers.IconZoom = 40D;
            this.btnOtherUsers.IsTab = true;
            this.btnOtherUsers.Location = new System.Drawing.Point(0, 325);
            this.btnOtherUsers.Margin = new System.Windows.Forms.Padding(9);
            this.btnOtherUsers.Name = "btnOtherUsers";
            this.btnOtherUsers.Normalcolor = System.Drawing.Color.Black;
            this.btnOtherUsers.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(232)))), ((int)(((byte)(220)))));
            this.btnOtherUsers.OnHoverTextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnOtherUsers.selected = false;
            this.btnOtherUsers.Size = new System.Drawing.Size(221, 48);
            this.btnOtherUsers.TabIndex = 11;
            this.btnOtherUsers.Textcolor = System.Drawing.Color.White;
            this.btnOtherUsers.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOtherUsers.Click += new System.EventHandler(this.btnOtherUsers_Click);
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
            this.btnUserProfile.Location = new System.Drawing.Point(0, 172);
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
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Garamond", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.lblName.Location = new System.Drawing.Point(11, 15);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(46, 18);
            this.lblName.TabIndex = 28;
            this.lblName.Text = "Name";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.panelMenuBar.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Garamond", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.lblTitle.Location = new System.Drawing.Point(212, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(803, 30);
            this.lblTitle.TabIndex = 26;
            this.lblTitle.Text = "Stock Monitoring System";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDateTime
            // 
            this.lblDateTime.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblDateTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateTime.ForeColor = System.Drawing.Color.Black;
            this.lblDateTime.Location = new System.Drawing.Point(847, 680);
            this.lblDateTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(186, 22);
            this.lblDateTime.TabIndex = 1;
            this.lblDateTime.Text = "Time and Date";
            this.lblDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // timerDateTime
            // 
            this.timerDateTime.Enabled = true;
            this.timerDateTime.Interval = 1000;
            this.timerDateTime.Tick += new System.EventHandler(this.timerDateTime_Tick);
            // 
            // statusStrip
            // 
            this.statusStrip.Location = new System.Drawing.Point(212, 676);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(834, 22);
            this.statusStrip.TabIndex = 3;
            this.statusStrip.Text = "statusStrip1";
            // 
            // panelUserControl
            // 
            this.panelUserControl.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelUserControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelUserControl.Location = new System.Drawing.Point(1012, 42);
            this.panelUserControl.Name = "panelUserControl";
            this.panelUserControl.Size = new System.Drawing.Size(34, 634);
            this.panelUserControl.TabIndex = 4;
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
            // lblMoveStocks
            // 
            this.lblMoveStocks.AutoSize = true;
            this.lblMoveStocks.Font = new System.Drawing.Font("Garamond", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoveStocks.Location = new System.Drawing.Point(880, 645);
            this.lblMoveStocks.Name = "lblMoveStocks";
            this.lblMoveStocks.Size = new System.Drawing.Size(107, 21);
            this.lblMoveStocks.TabIndex = 39;
            this.lblMoveStocks.Text = "Move Stocks";
            // 
            // lblViewItems
            // 
            this.lblViewItems.AutoSize = true;
            this.lblViewItems.Font = new System.Drawing.Font("Garamond", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblViewItems.Location = new System.Drawing.Point(580, 645);
            this.lblViewItems.Name = "lblViewItems";
            this.lblViewItems.Size = new System.Drawing.Size(96, 21);
            this.lblViewItems.TabIndex = 54;
            this.lblViewItems.Text = "View Items";
            // 
            // lblPrintBarcode
            // 
            this.lblPrintBarcode.AutoSize = true;
            this.lblPrintBarcode.Font = new System.Drawing.Font("Garamond", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrintBarcode.Location = new System.Drawing.Point(723, 645);
            this.lblPrintBarcode.Name = "lblPrintBarcode";
            this.lblPrintBarcode.Size = new System.Drawing.Size(121, 21);
            this.lblPrintBarcode.TabIndex = 56;
            this.lblPrintBarcode.Text = "Print Barcodes";
            // 
            // timerUpdate
            // 
            this.timerUpdate.Enabled = true;
            this.timerUpdate.Interval = 30000;
            this.timerUpdate.Tick += new System.EventHandler(this.timerUpdate_Tick);
            // 
            // dgApprovedPOs
            // 
            this.dgApprovedPOs.AllowUserToAddRows = false;
            this.dgApprovedPOs.AllowUserToDeleteRows = false;
            this.dgApprovedPOs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Garamond", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgApprovedPOs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgApprovedPOs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgApprovedPOs.Location = new System.Drawing.Point(638, 96);
            this.dgApprovedPOs.Name = "dgApprovedPOs";
            this.dgApprovedPOs.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Garamond", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgApprovedPOs.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgApprovedPOs.RowHeadersVisible = false;
            this.dgApprovedPOs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgApprovedPOs.Size = new System.Drawing.Size(368, 156);
            this.dgApprovedPOs.TabIndex = 218;
            // 
            // dgApprovedPRs
            // 
            this.dgApprovedPRs.AllowUserToAddRows = false;
            this.dgApprovedPRs.AllowUserToDeleteRows = false;
            this.dgApprovedPRs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Garamond", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgApprovedPRs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgApprovedPRs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgApprovedPRs.Location = new System.Drawing.Point(231, 96);
            this.dgApprovedPRs.Name = "dgApprovedPRs";
            this.dgApprovedPRs.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Garamond", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgApprovedPRs.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgApprovedPRs.RowHeadersVisible = false;
            this.dgApprovedPRs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgApprovedPRs.Size = new System.Drawing.Size(368, 156);
            this.dgApprovedPRs.TabIndex = 217;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Garamond", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(409, 645);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 21);
            this.label1.TabIndex = 222;
            this.label1.Text = "Purchase Order";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Garamond", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(247, 645);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(141, 21);
            this.label2.TabIndex = 220;
            this.label2.Text = "Purchase Request";
            // 
            // btnPurchaseOrder
            // 
            this.btnPurchaseOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPurchaseOrder.Image = global::Stock_Monitoring_System.Properties.Resources.Order_96px;
            this.btnPurchaseOrder.Location = new System.Drawing.Point(417, 533);
            this.btnPurchaseOrder.Name = "btnPurchaseOrder";
            this.btnPurchaseOrder.Size = new System.Drawing.Size(110, 109);
            this.btnPurchaseOrder.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.btnPurchaseOrder.TabIndex = 221;
            this.btnPurchaseOrder.TabStop = false;
            this.btnPurchaseOrder.Click += new System.EventHandler(this.btnPurchaseOrder_Click);
            // 
            // btnPurchaseRequest
            // 
            this.btnPurchaseRequest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPurchaseRequest.Image = global::Stock_Monitoring_System.Properties.Resources.Request_96px;
            this.btnPurchaseRequest.Location = new System.Drawing.Point(261, 533);
            this.btnPurchaseRequest.Name = "btnPurchaseRequest";
            this.btnPurchaseRequest.Size = new System.Drawing.Size(110, 109);
            this.btnPurchaseRequest.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.btnPurchaseRequest.TabIndex = 219;
            this.btnPurchaseRequest.TabStop = false;
            this.btnPurchaseRequest.Click += new System.EventHandler(this.btnPurchaseRequest_Click);
            // 
            // btnPrintBarcode
            // 
            this.btnPrintBarcode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintBarcode.Image = global::Stock_Monitoring_System.Properties.Resources.Print_96px;
            this.btnPrintBarcode.Location = new System.Drawing.Point(728, 533);
            this.btnPrintBarcode.Name = "btnPrintBarcode";
            this.btnPrintBarcode.Size = new System.Drawing.Size(110, 109);
            this.btnPrintBarcode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.btnPrintBarcode.TabIndex = 55;
            this.btnPrintBarcode.TabStop = false;
            this.btnPrintBarcode.Click += new System.EventHandler(this.btnPrintBarcode_Click);
            // 
            // btnViewItems
            // 
            this.btnViewItems.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewItems.Image = global::Stock_Monitoring_System.Properties.Resources.View_96x;
            this.btnViewItems.Location = new System.Drawing.Point(571, 533);
            this.btnViewItems.Name = "btnViewItems";
            this.btnViewItems.Size = new System.Drawing.Size(110, 109);
            this.btnViewItems.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.btnViewItems.TabIndex = 53;
            this.btnViewItems.TabStop = false;
            this.btnViewItems.Click += new System.EventHandler(this.btnViewItems_Click);
            // 
            // btnMoveStocks
            // 
            this.btnMoveStocks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMoveStocks.Image = global::Stock_Monitoring_System.Properties.Resources.Stocks_96px;
            this.btnMoveStocks.Location = new System.Drawing.Point(877, 533);
            this.btnMoveStocks.Name = "btnMoveStocks";
            this.btnMoveStocks.Size = new System.Drawing.Size(110, 109);
            this.btnMoveStocks.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.btnMoveStocks.TabIndex = 34;
            this.btnMoveStocks.TabStop = false;
            this.btnMoveStocks.Click += new System.EventHandler(this.btnStocks_Click);
            // 
            // lblApprovedPurchaseRequests
            // 
            this.lblApprovedPurchaseRequests.AutoSize = true;
            this.lblApprovedPurchaseRequests.Font = new System.Drawing.Font("Garamond", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApprovedPurchaseRequests.Location = new System.Drawing.Point(230, 72);
            this.lblApprovedPurchaseRequests.Name = "lblApprovedPurchaseRequests";
            this.lblApprovedPurchaseRequests.Size = new System.Drawing.Size(229, 21);
            this.lblApprovedPurchaseRequests.TabIndex = 223;
            this.lblApprovedPurchaseRequests.Text = "Approved Purchase Requests";
            // 
            // lblApprovedPurchaseOrders
            // 
            this.lblApprovedPurchaseOrders.AutoSize = true;
            this.lblApprovedPurchaseOrders.Font = new System.Drawing.Font("Garamond", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApprovedPurchaseOrders.Location = new System.Drawing.Point(634, 72);
            this.lblApprovedPurchaseOrders.Name = "lblApprovedPurchaseOrders";
            this.lblApprovedPurchaseOrders.Size = new System.Drawing.Size(215, 21);
            this.lblApprovedPurchaseOrders.TabIndex = 224;
            this.lblApprovedPurchaseOrders.Text = "Approved Purchase Orders";
            // 
            // lblProcurementPRs
            // 
            this.lblProcurementPRs.AutoSize = true;
            this.lblProcurementPRs.Font = new System.Drawing.Font("Garamond", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProcurementPRs.Location = new System.Drawing.Point(230, 260);
            this.lblProcurementPRs.Name = "lblProcurementPRs";
            this.lblProcurementPRs.Size = new System.Drawing.Size(288, 21);
            this.lblProcurementPRs.TabIndex = 226;
            this.lblProcurementPRs.Text = "Procurement Unit Purchase Requests";
            // 
            // dgProcurementPRs
            // 
            this.dgProcurementPRs.AllowUserToAddRows = false;
            this.dgProcurementPRs.AllowUserToDeleteRows = false;
            this.dgProcurementPRs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Garamond", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgProcurementPRs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgProcurementPRs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgProcurementPRs.Location = new System.Drawing.Point(231, 284);
            this.dgProcurementPRs.Name = "dgProcurementPRs";
            this.dgProcurementPRs.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Garamond", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgProcurementPRs.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgProcurementPRs.RowHeadersVisible = false;
            this.dgProcurementPRs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgProcurementPRs.Size = new System.Drawing.Size(775, 156);
            this.dgProcurementPRs.TabIndex = 225;
            this.dgProcurementPRs.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgProcurementPRs_CellClick);
            // 
            // txtComments
            // 
            this.txtComments.Enabled = false;
            this.txtComments.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComments.Location = new System.Drawing.Point(231, 445);
            this.txtComments.Margin = new System.Windows.Forms.Padding(2);
            this.txtComments.Multiline = true;
            this.txtComments.Name = "txtComments";
            this.txtComments.Size = new System.Drawing.Size(775, 58);
            this.txtComments.TabIndex = 227;
            // 
            // Window_Main_Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(232)))), ((int)(((byte)(220)))));
            this.ClientSize = new System.Drawing.Size(1046, 698);
            this.Controls.Add(this.panelUserControl);
            this.Controls.Add(this.txtComments);
            this.Controls.Add(this.lblProcurementPRs);
            this.Controls.Add(this.dgProcurementPRs);
            this.Controls.Add(this.lblApprovedPurchaseOrders);
            this.Controls.Add(this.lblApprovedPurchaseRequests);
            this.Controls.Add(this.btnPurchaseOrder);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnPurchaseRequest);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgApprovedPOs);
            this.Controls.Add(this.dgApprovedPRs);
            this.Controls.Add(this.btnPrintBarcode);
            this.Controls.Add(this.lblPrintBarcode);
            this.Controls.Add(this.btnViewItems);
            this.Controls.Add(this.lblViewItems);
            this.Controls.Add(this.lblDateTime);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.panelSideBar);
            this.Controls.Add(this.btnMoveStocks);
            this.Controls.Add(this.lblMoveStocks);
            this.Controls.Add(this.panelMenuBar);
            this.Font = new System.Drawing.Font("Garamond", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Window_Main_Menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "purchase";
            this.Load += new System.EventHandler(this.Window_Main_Menu_Load);
            this.panelSideBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picConfirmationWarning)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProfile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSignOut)).EndInit();
            this.panelMenuBar.ResumeLayout(false);
            this.panelMenuBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgApprovedPOs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgApprovedPRs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPurchaseOrder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPurchaseRequest)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPrintBarcode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnViewItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMoveStocks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgProcurementPRs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelSideBar;
        private System.Windows.Forms.Panel panelMenuBar;
        private System.Windows.Forms.Label lblDateTime;
        private Bunifu.Framework.UI.BunifuFlatButton btnUserProfile;
        private System.Windows.Forms.Timer timerDateTime;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.Panel panelUserControl;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Timer timerPanelShow;
        private System.Windows.Forms.PictureBox btnHome;
        private System.Windows.Forms.PictureBox picProfile;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.PictureBox btnMoveStocks;
        private Bunifu.Framework.UI.BunifuFlatButton btnOtherUsers;
        private System.Windows.Forms.Label lblMoveStocks;
        private Bunifu.Framework.UI.BunifuFlatButton btnSettings;
        public System.Windows.Forms.PictureBox btnSignOut;
        private System.Windows.Forms.PictureBox btnViewItems;
        private System.Windows.Forms.Label lblViewItems;
        private System.Windows.Forms.PictureBox btnPrintBarcode;
        private System.Windows.Forms.Label lblPrintBarcode;
        private System.Windows.Forms.PictureBox picConfirmationWarning;
        private System.Windows.Forms.Timer timerUpdate;
        public System.Windows.Forms.Timer timerPanelHide;
        private Bunifu.Framework.UI.BunifuFlatButton btnDisposal;
        private Bunifu.Framework.UI.BunifuFlatButton btnInspection;
        private Bunifu.Framework.UI.BunifuFlatButton btnBackupAndRestore;
        private Bunifu.Framework.UI.BunifuFlatButton btnLogs;
        private System.Windows.Forms.DataGridView dgApprovedPOs;
        private System.Windows.Forms.DataGridView dgApprovedPRs;
        private System.Windows.Forms.PictureBox btnPurchaseOrder;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox btnPurchaseRequest;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblApprovedPurchaseRequests;
        private System.Windows.Forms.Label lblApprovedPurchaseOrders;
        private System.Windows.Forms.Label lblProcurementPRs;
        private System.Windows.Forms.DataGridView dgProcurementPRs;
        private System.Windows.Forms.TextBox txtComments;
    }
}