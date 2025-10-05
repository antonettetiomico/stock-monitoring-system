namespace Stock_Monitoring_System
{
    partial class UserControl_Manage_User_Profiles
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
            this.cboSearchCategory = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgProfiles = new System.Windows.Forms.DataGridView();
            this.grpSecurity = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cboUserType = new System.Windows.Forms.ComboBox();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblUserType = new System.Windows.Forms.Label();
            this.grpBasicInfo = new System.Windows.Forms.GroupBox();
            this.txtDateRegistered = new System.Windows.Forms.TextBox();
            this.lblDateRegistered = new System.Windows.Forms.Label();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtGender = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.btnChangeUserType = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.dgPendingAccounts = new System.Windows.Forms.DataGridView();
            this.lblNote = new System.Windows.Forms.Label();
            this.lblPendingAccounts = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgProfiles)).BeginInit();
            this.grpSecurity.SuspendLayout();
            this.grpBasicInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgPendingAccounts)).BeginInit();
            this.SuspendLayout();
            // 
            // cboSearchCategory
            // 
            this.cboSearchCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSearchCategory.FormattingEnabled = true;
            this.cboSearchCategory.Items.AddRange(new object[] {
            "First Name",
            "Last Name",
            "User Type",
            "Department"});
            this.cboSearchCategory.Location = new System.Drawing.Point(661, 12);
            this.cboSearchCategory.Name = "cboSearchCategory";
            this.cboSearchCategory.Size = new System.Drawing.Size(158, 24);
            this.cboSearchCategory.TabIndex = 4;
            this.cboSearchCategory.SelectedIndexChanged += new System.EventHandler(this.cboSearchCategory_SelectedIndexChanged);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(14, 13);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(642, 22);
            this.txtSearch.TabIndex = 6;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // dgProfiles
            // 
            this.dgProfiles.AllowUserToAddRows = false;
            this.dgProfiles.AllowUserToDeleteRows = false;
            this.dgProfiles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgProfiles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgProfiles.Location = new System.Drawing.Point(13, 42);
            this.dgProfiles.MultiSelect = false;
            this.dgProfiles.Name = "dgProfiles";
            this.dgProfiles.ReadOnly = true;
            this.dgProfiles.RowHeadersVisible = false;
            this.dgProfiles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgProfiles.Size = new System.Drawing.Size(806, 150);
            this.dgProfiles.TabIndex = 3;
            this.dgProfiles.Click += new System.EventHandler(this.dgProfiles_Click);
            // 
            // grpSecurity
            // 
            this.grpSecurity.Controls.Add(this.label2);
            this.grpSecurity.Controls.Add(this.cboUserType);
            this.grpSecurity.Controls.Add(this.txtUsername);
            this.grpSecurity.Controls.Add(this.txtPassword);
            this.grpSecurity.Controls.Add(this.label3);
            this.grpSecurity.Controls.Add(this.lblUserType);
            this.grpSecurity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSecurity.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpSecurity.Location = new System.Drawing.Point(13, 342);
            this.grpSecurity.Name = "grpSecurity";
            this.grpSecurity.Size = new System.Drawing.Size(806, 91);
            this.grpSecurity.TabIndex = 76;
            this.grpSecurity.TabStop = false;
            this.grpSecurity.Text = "Security";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(347, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 16);
            this.label2.TabIndex = 50;
            this.label2.Text = "Password";
            this.label2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cboUserType
            // 
            this.cboUserType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.cboUserType.Enabled = false;
            this.cboUserType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboUserType.FormattingEnabled = true;
            this.cboUserType.Items.AddRange(new object[] {
            "Admin",
            "User",
            "Other"});
            this.cboUserType.Location = new System.Drawing.Point(602, 25);
            this.cboUserType.Name = "cboUserType";
            this.cboUserType.Size = new System.Drawing.Size(178, 24);
            this.cboUserType.TabIndex = 3;
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUsername.Enabled = false;
            this.txtUsername.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsername.ForeColor = System.Drawing.Color.White;
            this.txtUsername.Location = new System.Drawing.Point(49, 25);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(254, 28);
            this.txtUsername.TabIndex = 5;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Enabled = false;
            this.txtPassword.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.Location = new System.Drawing.Point(350, 25);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(178, 28);
            this.txtPassword.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(44, 56);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 16);
            this.label3.TabIndex = 49;
            this.label3.Text = "Username";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblUserType
            // 
            this.lblUserType.Location = new System.Drawing.Point(599, 52);
            this.lblUserType.Name = "lblUserType";
            this.lblUserType.Size = new System.Drawing.Size(126, 16);
            this.lblUserType.TabIndex = 51;
            this.lblUserType.Text = "User Type";
            this.lblUserType.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // grpBasicInfo
            // 
            this.grpBasicInfo.Controls.Add(this.txtDateRegistered);
            this.grpBasicInfo.Controls.Add(this.lblDateRegistered);
            this.grpBasicInfo.Controls.Add(this.txtDepartment);
            this.grpBasicInfo.Controls.Add(this.lblDepartment);
            this.grpBasicInfo.Controls.Add(this.txtFirstName);
            this.grpBasicInfo.Controls.Add(this.txtGender);
            this.grpBasicInfo.Controls.Add(this.txtLastName);
            this.grpBasicInfo.Controls.Add(this.lblGender);
            this.grpBasicInfo.Controls.Add(this.lblFirstName);
            this.grpBasicInfo.Controls.Add(this.lblLastName);
            this.grpBasicInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBasicInfo.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpBasicInfo.Location = new System.Drawing.Point(13, 197);
            this.grpBasicInfo.Name = "grpBasicInfo";
            this.grpBasicInfo.Size = new System.Drawing.Size(806, 139);
            this.grpBasicInfo.TabIndex = 75;
            this.grpBasicInfo.TabStop = false;
            this.grpBasicInfo.Text = "Basic Information";
            // 
            // txtDateRegistered
            // 
            this.txtDateRegistered.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.txtDateRegistered.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDateRegistered.Enabled = false;
            this.txtDateRegistered.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDateRegistered.ForeColor = System.Drawing.Color.White;
            this.txtDateRegistered.Location = new System.Drawing.Point(555, 81);
            this.txtDateRegistered.Name = "txtDateRegistered";
            this.txtDateRegistered.Size = new System.Drawing.Size(245, 28);
            this.txtDateRegistered.TabIndex = 56;
            // 
            // lblDateRegistered
            // 
            this.lblDateRegistered.Location = new System.Drawing.Point(552, 115);
            this.lblDateRegistered.Name = "lblDateRegistered";
            this.lblDateRegistered.Size = new System.Drawing.Size(93, 16);
            this.lblDateRegistered.TabIndex = 57;
            this.lblDateRegistered.Text = "Date Registered";
            this.lblDateRegistered.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtDepartment
            // 
            this.txtDepartment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.txtDepartment.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDepartment.Enabled = false;
            this.txtDepartment.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDepartment.ForeColor = System.Drawing.Color.White;
            this.txtDepartment.Location = new System.Drawing.Point(49, 81);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(254, 28);
            this.txtDepartment.TabIndex = 54;
            // 
            // lblDepartment
            // 
            this.lblDepartment.Location = new System.Drawing.Point(49, 115);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(89, 16);
            this.lblDepartment.TabIndex = 55;
            this.lblDepartment.Text = "Department";
            this.lblDepartment.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtFirstName
            // 
            this.txtFirstName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.txtFirstName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFirstName.Enabled = false;
            this.txtFirstName.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFirstName.ForeColor = System.Drawing.Color.White;
            this.txtFirstName.Location = new System.Drawing.Point(49, 19);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(178, 28);
            this.txtFirstName.TabIndex = 1;
            // 
            // txtGender
            // 
            this.txtGender.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.txtGender.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGender.Enabled = false;
            this.txtGender.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGender.ForeColor = System.Drawing.Color.White;
            this.txtGender.Location = new System.Drawing.Point(555, 19);
            this.txtGender.Name = "txtGender";
            this.txtGender.Size = new System.Drawing.Size(178, 28);
            this.txtGender.TabIndex = 4;
            // 
            // txtLastName
            // 
            this.txtLastName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.txtLastName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLastName.Enabled = false;
            this.txtLastName.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLastName.ForeColor = System.Drawing.Color.White;
            this.txtLastName.Location = new System.Drawing.Point(309, 19);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(178, 28);
            this.txtLastName.TabIndex = 2;
            // 
            // lblGender
            // 
            this.lblGender.Location = new System.Drawing.Point(552, 53);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(126, 16);
            this.lblGender.TabIndex = 53;
            this.lblGender.Text = "Gender";
            this.lblGender.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblFirstName
            // 
            this.lblFirstName.Location = new System.Drawing.Point(49, 53);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(89, 16);
            this.lblFirstName.TabIndex = 49;
            this.lblFirstName.Text = "First Name";
            this.lblFirstName.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblLastName
            // 
            this.lblLastName.Location = new System.Drawing.Point(306, 53);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(89, 16);
            this.lblLastName.TabIndex = 50;
            this.lblLastName.Text = "Last Name";
            this.lblLastName.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // btnChangeUserType
            // 
            this.btnChangeUserType.Enabled = false;
            this.btnChangeUserType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangeUserType.Location = new System.Drawing.Point(13, 439);
            this.btnChangeUserType.Name = "btnChangeUserType";
            this.btnChangeUserType.Size = new System.Drawing.Size(151, 32);
            this.btnChangeUserType.TabIndex = 125;
            this.btnChangeUserType.Text = "Change &User Type";
            this.btnChangeUserType.UseVisualStyleBackColor = true;
            this.btnChangeUserType.Click += new System.EventHandler(this.btnChangeUserType_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(615, 439);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(98, 32);
            this.btnCancel.TabIndex = 126;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Visible = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOK.Location = new System.Drawing.Point(719, 439);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(100, 32);
            this.btnOK.TabIndex = 127;
            this.btnOK.Text = "&Ok";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Visible = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // dgPendingAccounts
            // 
            this.dgPendingAccounts.AllowUserToAddRows = false;
            this.dgPendingAccounts.AllowUserToDeleteRows = false;
            this.dgPendingAccounts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgPendingAccounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgPendingAccounts.Location = new System.Drawing.Point(13, 495);
            this.dgPendingAccounts.MultiSelect = false;
            this.dgPendingAccounts.Name = "dgPendingAccounts";
            this.dgPendingAccounts.ReadOnly = true;
            this.dgPendingAccounts.RowHeadersVisible = false;
            this.dgPendingAccounts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgPendingAccounts.Size = new System.Drawing.Size(806, 101);
            this.dgPendingAccounts.TabIndex = 128;
            this.dgPendingAccounts.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgPendingAccounts_CellDoubleClick);
            // 
            // lblNote
            // 
            this.lblNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNote.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblNote.Location = new System.Drawing.Point(13, 599);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(209, 19);
            this.lblNote.TabIndex = 129;
            this.lblNote.Text = "Double click to confirm user.";
            this.lblNote.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblPendingAccounts
            // 
            this.lblPendingAccounts.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingAccounts.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPendingAccounts.Location = new System.Drawing.Point(318, 468);
            this.lblPendingAccounts.Name = "lblPendingAccounts";
            this.lblPendingAccounts.Size = new System.Drawing.Size(209, 30);
            this.lblPendingAccounts.TabIndex = 130;
            this.lblPendingAccounts.Text = "Pending Accounts";
            this.lblPendingAccounts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // UserControl_Manage_User_Profiles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.Controls.Add(this.dgPendingAccounts);
            this.Controls.Add(this.lblPendingAccounts);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnChangeUserType);
            this.Controls.Add(this.grpSecurity);
            this.Controls.Add(this.grpBasicInfo);
            this.Controls.Add(this.cboSearchCategory);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.dgProfiles);
            this.Name = "UserControl_Manage_User_Profiles";
            this.Size = new System.Drawing.Size(834, 634);
            this.Load += new System.EventHandler(this.UserControl_Manage_User_Profiles_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgProfiles)).EndInit();
            this.grpSecurity.ResumeLayout(false);
            this.grpSecurity.PerformLayout();
            this.grpBasicInfo.ResumeLayout(false);
            this.grpBasicInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgPendingAccounts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboSearchCategory;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgProfiles;
        private System.Windows.Forms.GroupBox grpSecurity;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox grpBasicInfo;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.ComboBox cboUserType;
        private System.Windows.Forms.TextBox txtGender;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblUserType;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Button btnChangeUserType;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.TextBox txtDateRegistered;
        private System.Windows.Forms.Label lblDateRegistered;
        private System.Windows.Forms.DataGridView dgPendingAccounts;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Label lblPendingAccounts;
    }
}
