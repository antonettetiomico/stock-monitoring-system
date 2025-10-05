namespace Stock_Monitoring_System
{
    partial class UserControl_Backup_and_Restore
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
            this.grpBackup = new System.Windows.Forms.GroupBox();
            this.btnBackup = new System.Windows.Forms.Button();
            this.btnBrowseBackup = new System.Windows.Forms.Button();
            this.lblBackupLocation = new System.Windows.Forms.Label();
            this.txtBackupLocation = new System.Windows.Forms.TextBox();
            this.grpRestore = new System.Windows.Forms.GroupBox();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnBrowseRestore = new System.Windows.Forms.Button();
            this.lblRestoreLocation = new System.Windows.Forms.Label();
            this.txtRestoreLocation = new System.Windows.Forms.TextBox();
            this.grpBackup.SuspendLayout();
            this.grpRestore.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpBackup
            // 
            this.grpBackup.Controls.Add(this.btnBackup);
            this.grpBackup.Controls.Add(this.btnBrowseBackup);
            this.grpBackup.Controls.Add(this.lblBackupLocation);
            this.grpBackup.Controls.Add(this.txtBackupLocation);
            this.grpBackup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBackup.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpBackup.Location = new System.Drawing.Point(119, 124);
            this.grpBackup.Name = "grpBackup";
            this.grpBackup.Size = new System.Drawing.Size(599, 139);
            this.grpBackup.TabIndex = 0;
            this.grpBackup.TabStop = false;
            this.grpBackup.Text = "Database Backup";
            // 
            // btnBackup
            // 
            this.btnBackup.Enabled = false;
            this.btnBackup.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnBackup.Location = new System.Drawing.Point(445, 73);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(86, 23);
            this.btnBackup.TabIndex = 257;
            this.btnBackup.Text = "&Backup";
            this.btnBackup.UseVisualStyleBackColor = true;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
            // 
            // btnBrowseBackup
            // 
            this.btnBrowseBackup.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnBrowseBackup.Location = new System.Drawing.Point(445, 44);
            this.btnBrowseBackup.Name = "btnBrowseBackup";
            this.btnBrowseBackup.Size = new System.Drawing.Size(86, 23);
            this.btnBrowseBackup.TabIndex = 256;
            this.btnBrowseBackup.Text = "Browse";
            this.btnBrowseBackup.UseVisualStyleBackColor = true;
            this.btnBrowseBackup.Click += new System.EventHandler(this.btnBrowseBackup_Click);
            // 
            // lblBackupLocation
            // 
            this.lblBackupLocation.AutoSize = true;
            this.lblBackupLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBackupLocation.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblBackupLocation.Location = new System.Drawing.Point(41, 47);
            this.lblBackupLocation.Name = "lblBackupLocation";
            this.lblBackupLocation.Size = new System.Drawing.Size(65, 18);
            this.lblBackupLocation.TabIndex = 255;
            this.lblBackupLocation.Text = "Location";
            // 
            // txtBackupLocation
            // 
            this.txtBackupLocation.Enabled = false;
            this.txtBackupLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBackupLocation.Location = new System.Drawing.Point(112, 44);
            this.txtBackupLocation.Multiline = true;
            this.txtBackupLocation.Name = "txtBackupLocation";
            this.txtBackupLocation.Size = new System.Drawing.Size(327, 24);
            this.txtBackupLocation.TabIndex = 254;
            this.txtBackupLocation.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtBackupLocation.TextChanged += new System.EventHandler(this.txtBackupLocation_TextChanged);
            // 
            // grpRestore
            // 
            this.grpRestore.Controls.Add(this.btnRestore);
            this.grpRestore.Controls.Add(this.btnBrowseRestore);
            this.grpRestore.Controls.Add(this.lblRestoreLocation);
            this.grpRestore.Controls.Add(this.txtRestoreLocation);
            this.grpRestore.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRestore.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpRestore.Location = new System.Drawing.Point(119, 297);
            this.grpRestore.Name = "grpRestore";
            this.grpRestore.Size = new System.Drawing.Size(599, 139);
            this.grpRestore.TabIndex = 258;
            this.grpRestore.TabStop = false;
            this.grpRestore.Text = "Database Restore";
            // 
            // btnRestore
            // 
            this.btnRestore.Enabled = false;
            this.btnRestore.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnRestore.Location = new System.Drawing.Point(445, 73);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(86, 23);
            this.btnRestore.TabIndex = 257;
            this.btnRestore.Text = "&Restore";
            this.btnRestore.UseVisualStyleBackColor = true;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            // 
            // btnBrowseRestore
            // 
            this.btnBrowseRestore.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnBrowseRestore.Location = new System.Drawing.Point(445, 44);
            this.btnBrowseRestore.Name = "btnBrowseRestore";
            this.btnBrowseRestore.Size = new System.Drawing.Size(86, 23);
            this.btnBrowseRestore.TabIndex = 256;
            this.btnBrowseRestore.Text = "Browse";
            this.btnBrowseRestore.UseVisualStyleBackColor = true;
            this.btnBrowseRestore.Click += new System.EventHandler(this.btnBrowseRestore_Click);
            // 
            // lblRestoreLocation
            // 
            this.lblRestoreLocation.AutoSize = true;
            this.lblRestoreLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRestoreLocation.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblRestoreLocation.Location = new System.Drawing.Point(41, 47);
            this.lblRestoreLocation.Name = "lblRestoreLocation";
            this.lblRestoreLocation.Size = new System.Drawing.Size(65, 18);
            this.lblRestoreLocation.TabIndex = 255;
            this.lblRestoreLocation.Text = "Location";
            // 
            // txtRestoreLocation
            // 
            this.txtRestoreLocation.Enabled = false;
            this.txtRestoreLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRestoreLocation.Location = new System.Drawing.Point(112, 44);
            this.txtRestoreLocation.Multiline = true;
            this.txtRestoreLocation.Name = "txtRestoreLocation";
            this.txtRestoreLocation.Size = new System.Drawing.Size(327, 24);
            this.txtRestoreLocation.TabIndex = 254;
            this.txtRestoreLocation.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtRestoreLocation.TextChanged += new System.EventHandler(this.txtRestoreLocation_TextChanged);
            // 
            // UserControl_Backup_and_Restore
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.Controls.Add(this.grpRestore);
            this.Controls.Add(this.grpBackup);
            this.Name = "UserControl_Backup_and_Restore";
            this.Size = new System.Drawing.Size(834, 634);
            this.grpBackup.ResumeLayout(false);
            this.grpBackup.PerformLayout();
            this.grpRestore.ResumeLayout(false);
            this.grpRestore.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpBackup;
        private System.Windows.Forms.Label lblBackupLocation;
        private System.Windows.Forms.TextBox txtBackupLocation;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.Button btnBrowseBackup;
        private System.Windows.Forms.GroupBox grpRestore;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Button btnBrowseRestore;
        private System.Windows.Forms.Label lblRestoreLocation;
        private System.Windows.Forms.TextBox txtRestoreLocation;
    }
}
