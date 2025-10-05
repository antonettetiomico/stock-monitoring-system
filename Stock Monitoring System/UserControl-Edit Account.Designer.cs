namespace Stock_Monitoring_System
{
    partial class UserControl_Edit_Account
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserControl_Edit_Account));
            this.progMsg = new System.Windows.Forms.ProgressBar();
            this.lblMsg = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.PictureBox();
            this.btnSave = new System.Windows.Forms.PictureBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.grpSecurity = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSecurityQuestion = new System.Windows.Forms.TextBox();
            this.txtAnswer = new System.Windows.Forms.TextBox();
            this.lblSecurityQuestion = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnEditAccount = new Bunifu.Framework.UI.BunifuFlatButton();
            this.grpBasicInfo = new System.Windows.Forms.GroupBox();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.cboGender = new System.Windows.Forms.ComboBox();
            this.txtUserType = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblUserType = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.timerMsg = new System.Windows.Forms.Timer(this.components);
            this.lblNote = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).BeginInit();
            this.grpSecurity.SuspendLayout();
            this.grpBasicInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // progMsg
            // 
            this.progMsg.Location = new System.Drawing.Point(46, 932);
            this.progMsg.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.progMsg.Name = "progMsg";
            this.progMsg.Size = new System.Drawing.Size(734, 15);
            this.progMsg.TabIndex = 78;
            this.progMsg.Visible = false;
            // 
            // lblMsg
            // 
            this.lblMsg.ForeColor = System.Drawing.Color.Tomato;
            this.lblMsg.Location = new System.Drawing.Point(42, 797);
            this.lblMsg.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(334, 35);
            this.lblMsg.TabIndex = 77;
            this.lblMsg.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // btnCancel
            // 
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Image = ((System.Drawing.Image)(resources.GetObject("btnCancel.Image")));
            this.btnCancel.Location = new System.Drawing.Point(1162, 611);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(45, 43);
            this.btnCancel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnCancel.TabIndex = 76;
            this.btnCancel.TabStop = false;
            this.btnCancel.Visible = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.Location = new System.Drawing.Point(1110, 611);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(44, 43);
            this.btnSave.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnSave.TabIndex = 75;
            this.btnSave.TabStop = false;
            this.btnSave.Visible = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblConfirmPassword.Location = new System.Drawing.Point(42, 706);
            this.lblConfirmPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(159, 25);
            this.lblConfirmPassword.TabIndex = 73;
            this.lblConfirmPassword.Text = "Enter Old Password";
            this.lblConfirmPassword.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblConfirmPassword.Visible = false;
            // 
            // grpSecurity
            // 
            this.grpSecurity.Controls.Add(this.label1);
            this.grpSecurity.Controls.Add(this.txtSecurityQuestion);
            this.grpSecurity.Controls.Add(this.txtAnswer);
            this.grpSecurity.Controls.Add(this.lblSecurityQuestion);
            this.grpSecurity.Controls.Add(this.label2);
            this.grpSecurity.Controls.Add(this.txtUsername);
            this.grpSecurity.Controls.Add(this.txtPassword);
            this.grpSecurity.Controls.Add(this.label3);
            this.grpSecurity.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpSecurity.Location = new System.Drawing.Point(46, 382);
            this.grpSecurity.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpSecurity.Name = "grpSecurity";
            this.grpSecurity.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpSecurity.Size = new System.Drawing.Size(1161, 220);
            this.grpSecurity.TabIndex = 74;
            this.grpSecurity.TabStop = false;
            this.grpSecurity.Text = "Security";
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(387, 168);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 25);
            this.label1.TabIndex = 54;
            this.label1.Text = "Answer";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtSecurityQuestion
            // 
            this.txtSecurityQuestion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.txtSecurityQuestion.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSecurityQuestion.Enabled = false;
            this.txtSecurityQuestion.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSecurityQuestion.ForeColor = System.Drawing.Color.White;
            this.txtSecurityQuestion.Location = new System.Drawing.Point(391, 37);
            this.txtSecurityQuestion.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSecurityQuestion.Name = "txtSecurityQuestion";
            this.txtSecurityQuestion.Size = new System.Drawing.Size(580, 42);
            this.txtSecurityQuestion.TabIndex = 51;
            // 
            // txtAnswer
            // 
            this.txtAnswer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.txtAnswer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAnswer.Enabled = false;
            this.txtAnswer.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAnswer.ForeColor = System.Drawing.Color.White;
            this.txtAnswer.Location = new System.Drawing.Point(391, 125);
            this.txtAnswer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAnswer.Name = "txtAnswer";
            this.txtAnswer.Size = new System.Drawing.Size(580, 42);
            this.txtAnswer.TabIndex = 52;
            // 
            // lblSecurityQuestion
            // 
            this.lblSecurityQuestion.Location = new System.Drawing.Point(387, 80);
            this.lblSecurityQuestion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSecurityQuestion.Name = "lblSecurityQuestion";
            this.lblSecurityQuestion.Size = new System.Drawing.Size(156, 25);
            this.lblSecurityQuestion.TabIndex = 53;
            this.lblSecurityQuestion.Text = "Security Question";
            this.lblSecurityQuestion.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(72, 168);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 25);
            this.label2.TabIndex = 50;
            this.label2.Text = "Password";
            this.label2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUsername.Enabled = false;
            this.txtUsername.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsername.ForeColor = System.Drawing.Color.White;
            this.txtUsername.Location = new System.Drawing.Point(76, 37);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(267, 42);
            this.txtUsername.TabIndex = 5;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Enabled = false;
            this.txtPassword.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.Location = new System.Drawing.Point(76, 125);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '•';
            this.txtPassword.Size = new System.Drawing.Size(267, 42);
            this.txtPassword.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(72, 80);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(134, 25);
            this.label3.TabIndex = 49;
            this.label3.Text = "Username";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // btnEditAccount
            // 
            this.btnEditAccount.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.btnEditAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.btnEditAccount.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnEditAccount.BorderRadius = 0;
            this.btnEditAccount.ButtonText = "     Edit Account";
            this.btnEditAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditAccount.Iconcolor = System.Drawing.Color.Transparent;
            this.btnEditAccount.Iconimage = ((System.Drawing.Image)(resources.GetObject("btnEditAccount.Iconimage")));
            this.btnEditAccount.Iconimage_right = null;
            this.btnEditAccount.Iconimage_right_Selected = null;
            this.btnEditAccount.Iconimage_Selected = null;
            this.btnEditAccount.IconZoom = 50D;
            this.btnEditAccount.IsTab = false;
            this.btnEditAccount.Location = new System.Drawing.Point(982, 611);
            this.btnEditAccount.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.btnEditAccount.Name = "btnEditAccount";
            this.btnEditAccount.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.btnEditAccount.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            this.btnEditAccount.OnHoverTextColor = System.Drawing.Color.Black;
            this.btnEditAccount.selected = false;
            this.btnEditAccount.Size = new System.Drawing.Size(225, 45);
            this.btnEditAccount.TabIndex = 71;
            this.btnEditAccount.Textcolor = System.Drawing.Color.White;
            this.btnEditAccount.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditAccount.Click += new System.EventHandler(this.btnEditAccount_Click);
            // 
            // grpBasicInfo
            // 
            this.grpBasicInfo.Controls.Add(this.txtFirstName);
            this.grpBasicInfo.Controls.Add(this.cboGender);
            this.grpBasicInfo.Controls.Add(this.txtUserType);
            this.grpBasicInfo.Controls.Add(this.txtLastName);
            this.grpBasicInfo.Controls.Add(this.lblGender);
            this.grpBasicInfo.Controls.Add(this.lblFirstName);
            this.grpBasicInfo.Controls.Add(this.lblUserType);
            this.grpBasicInfo.Controls.Add(this.lblLastName);
            this.grpBasicInfo.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpBasicInfo.Location = new System.Drawing.Point(46, 37);
            this.grpBasicInfo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpBasicInfo.Name = "grpBasicInfo";
            this.grpBasicInfo.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpBasicInfo.Size = new System.Drawing.Size(1161, 320);
            this.grpBasicInfo.TabIndex = 72;
            this.grpBasicInfo.TabStop = false;
            this.grpBasicInfo.Text = "Basic Information";
            // 
            // txtFirstName
            // 
            this.txtFirstName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.txtFirstName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFirstName.Enabled = false;
            this.txtFirstName.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFirstName.ForeColor = System.Drawing.Color.White;
            this.txtFirstName.Location = new System.Drawing.Point(51, 45);
            this.txtFirstName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(267, 42);
            this.txtFirstName.TabIndex = 1;
            // 
            // cboGender
            // 
            this.cboGender.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.cboGender.Enabled = false;
            this.cboGender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboGender.ForeColor = System.Drawing.SystemColors.Window;
            this.cboGender.FormattingEnabled = true;
            this.cboGender.Items.AddRange(new object[] {
            "Female",
            "Male"});
            this.cboGender.Location = new System.Drawing.Point(51, 194);
            this.cboGender.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboGender.Name = "cboGender";
            this.cboGender.Size = new System.Drawing.Size(265, 28);
            this.cboGender.TabIndex = 3;
            // 
            // txtUserType
            // 
            this.txtUserType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.txtUserType.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUserType.Enabled = false;
            this.txtUserType.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserType.ForeColor = System.Drawing.Color.White;
            this.txtUserType.Location = new System.Drawing.Point(786, 45);
            this.txtUserType.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtUserType.Name = "txtUserType";
            this.txtUserType.Size = new System.Drawing.Size(267, 42);
            this.txtUserType.TabIndex = 4;
            // 
            // txtLastName
            // 
            this.txtLastName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.txtLastName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLastName.Enabled = false;
            this.txtLastName.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLastName.ForeColor = System.Drawing.Color.White;
            this.txtLastName.Location = new System.Drawing.Point(392, 45);
            this.txtLastName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(267, 42);
            this.txtLastName.TabIndex = 2;
            // 
            // lblGender
            // 
            this.lblGender.Location = new System.Drawing.Point(51, 231);
            this.lblGender.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(189, 25);
            this.lblGender.TabIndex = 53;
            this.lblGender.Text = "Gender";
            this.lblGender.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblFirstName
            // 
            this.lblFirstName.Location = new System.Drawing.Point(51, 85);
            this.lblFirstName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(134, 25);
            this.lblFirstName.TabIndex = 49;
            this.lblFirstName.Text = "First Name";
            this.lblFirstName.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblUserType
            // 
            this.lblUserType.Location = new System.Drawing.Point(782, 88);
            this.lblUserType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUserType.Name = "lblUserType";
            this.lblUserType.Size = new System.Drawing.Size(189, 25);
            this.lblUserType.TabIndex = 51;
            this.lblUserType.Text = "User Type";
            this.lblUserType.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblLastName
            // 
            this.lblLastName.Location = new System.Drawing.Point(387, 85);
            this.lblLastName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(134, 25);
            this.lblLastName.TabIndex = 50;
            this.lblLastName.Text = "Last Name";
            this.lblLastName.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.Black;
            this.txtConfirmPassword.Location = new System.Drawing.Point(46, 663);
            this.txtConfirmPassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PasswordChar = '•';
            this.txtConfirmPassword.Size = new System.Drawing.Size(267, 42);
            this.txtConfirmPassword.TabIndex = 7;
            this.txtConfirmPassword.Visible = false;
            // 
            // timerMsg
            // 
            this.timerMsg.Interval = 50;
            this.timerMsg.Tick += new System.EventHandler(this.timerMsg_Tick);
            // 
            // lblNote
            // 
            this.lblNote.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblNote.Location = new System.Drawing.Point(42, 606);
            this.lblNote.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(314, 29);
            this.lblNote.TabIndex = 79;
            this.lblNote.Text = "Note: Double click icon to change picture.";
            this.lblNote.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // UserControl_Edit_Account
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnEditAccount);
            this.Controls.Add(this.progMsg);
            this.Controls.Add(this.lblMsg);
            this.Controls.Add(this.lblConfirmPassword);
            this.Controls.Add(this.grpSecurity);
            this.Controls.Add(this.grpBasicInfo);
            this.Controls.Add(this.txtConfirmPassword);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "UserControl_Edit_Account";
            this.Size = new System.Drawing.Size(1251, 975);
            this.Load += new System.EventHandler(this.UserControl_Edit_Account_Load);
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).EndInit();
            this.grpSecurity.ResumeLayout(false);
            this.grpSecurity.PerformLayout();
            this.grpBasicInfo.ResumeLayout(false);
            this.grpBasicInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ProgressBar progMsg;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.PictureBox btnCancel;
        private System.Windows.Forms.PictureBox btnSave;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.GroupBox grpSecurity;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label3;
        private Bunifu.Framework.UI.BunifuFlatButton btnEditAccount;
        private System.Windows.Forms.GroupBox grpBasicInfo;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.ComboBox cboGender;
        private System.Windows.Forms.TextBox txtUserType;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblUserType;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSecurityQuestion;
        private System.Windows.Forms.TextBox txtAnswer;
        private System.Windows.Forms.Label lblSecurityQuestion;
        private System.Windows.Forms.Timer timerMsg;
        private System.Windows.Forms.Label lblNote;
    }
}
