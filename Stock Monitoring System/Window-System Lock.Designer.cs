namespace Stock_Monitoring_System
{
    partial class Window_System_Lock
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Window_System_Lock));
            this.lblErrorMsg = new System.Windows.Forms.Label();
            this.btnUnlock = new System.Windows.Forms.Button();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.progErrorMsg = new System.Windows.Forms.ProgressBar();
            this.timerErrorMsg = new System.Windows.Forms.Timer(this.components);
            this.picPassword = new System.Windows.Forms.PictureBox();
            this.picUsername = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblErrorMsg
            // 
            this.lblErrorMsg.ForeColor = System.Drawing.Color.IndianRed;
            this.lblErrorMsg.Location = new System.Drawing.Point(20, 194);
            this.lblErrorMsg.Name = "lblErrorMsg";
            this.lblErrorMsg.Size = new System.Drawing.Size(259, 23);
            this.lblErrorMsg.TabIndex = 21;
            // 
            // btnUnlock
            // 
            this.btnUnlock.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnUnlock.Location = new System.Drawing.Point(111, 168);
            this.btnUnlock.Name = "btnUnlock";
            this.btnUnlock.Size = new System.Drawing.Size(75, 23);
            this.btnUnlock.TabIndex = 20;
            this.btnUnlock.Text = "&Unlock";
            this.btnUnlock.UseVisualStyleBackColor = true;
            this.btnUnlock.Click += new System.EventHandler(this.btnUnlock_Click);
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(79, 123);
            this.txtPassword.Multiline = true;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '•';
            this.txtPassword.Size = new System.Drawing.Size(176, 37);
            this.txtPassword.TabIndex = 19;
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(79, 80);
            this.txtUsername.Multiline = true;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(176, 37);
            this.txtUsername.TabIndex = 17;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Garamond", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(59, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(235, 63);
            this.label1.TabIndex = 14;
            this.label1.Text = "System locked because of 3 failed login attempts! Please input the administrator " +
    "details to unlock.";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // progErrorMsg
            // 
            this.progErrorMsg.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progErrorMsg.Location = new System.Drawing.Point(0, 199);
            this.progErrorMsg.Name = "progErrorMsg";
            this.progErrorMsg.Size = new System.Drawing.Size(298, 23);
            this.progErrorMsg.TabIndex = 22;
            this.progErrorMsg.Visible = false;
            // 
            // timerErrorMsg
            // 
            this.timerErrorMsg.Tick += new System.EventHandler(this.timerErrorMsg_Tick);
            // 
            // picPassword
            // 
            this.picPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(196)))), ((int)(((byte)(190)))));
            this.picPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPassword.Image = global::Stock_Monitoring_System.Properties.Resources.Lock_Black_48px;
            this.picPassword.Location = new System.Drawing.Point(41, 123);
            this.picPassword.Name = "picPassword";
            this.picPassword.Size = new System.Drawing.Size(41, 37);
            this.picPassword.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPassword.TabIndex = 18;
            this.picPassword.TabStop = false;
            // 
            // picUsername
            // 
            this.picUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(196)))), ((int)(((byte)(190)))));
            this.picUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picUsername.Image = global::Stock_Monitoring_System.Properties.Resources.User_Black_48px;
            this.picUsername.Location = new System.Drawing.Point(41, 80);
            this.picUsername.Name = "picUsername";
            this.picUsername.Size = new System.Drawing.Size(41, 37);
            this.picUsername.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picUsername.TabIndex = 16;
            this.picUsername.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(2, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(54, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            // 
            // Window_System_Lock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(232)))), ((int)(((byte)(220)))));
            this.ClientSize = new System.Drawing.Size(298, 222);
            this.Controls.Add(this.lblErrorMsg);
            this.Controls.Add(this.btnUnlock);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.picPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.picUsername);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.progErrorMsg);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Window_System_Lock";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Notice!";
            ((System.ComponentModel.ISupportInitialize)(this.picPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picUsername)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblErrorMsg;
        private System.Windows.Forms.Button btnUnlock;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.PictureBox picPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.PictureBox picUsername;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ProgressBar progErrorMsg;
        private System.Windows.Forms.Timer timerErrorMsg;
    }
}