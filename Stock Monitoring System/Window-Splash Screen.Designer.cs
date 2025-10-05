namespace Stock_Monitoring_System
{
    partial class Window_Splash_Screen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Window_Splash_Screen));
            this.timerLoading = new System.Windows.Forms.Timer(this.components);
            this.lblLoadingMsg = new System.Windows.Forms.Label();
            this.progLoading = new System.Windows.Forms.ProgressBar();
            this.SuspendLayout();
            // 
            // timerLoading
            // 
            this.timerLoading.Enabled = true;
            this.timerLoading.Tick += new System.EventHandler(this.timerLoading_Tick);
            // 
            // lblLoadingMsg
            // 
            this.lblLoadingMsg.AutoSize = true;
            this.lblLoadingMsg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(59)))), ((int)(((byte)(57)))));
            this.lblLoadingMsg.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblLoadingMsg.Location = new System.Drawing.Point(4, 223);
            this.lblLoadingMsg.Name = "lblLoadingMsg";
            this.lblLoadingMsg.Size = new System.Drawing.Size(81, 13);
            this.lblLoadingMsg.TabIndex = 1;
            this.lblLoadingMsg.Text = "Fetching data...";
            // 
            // progLoading
            // 
            this.progLoading.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progLoading.Location = new System.Drawing.Point(0, 243);
            this.progLoading.Name = "progLoading";
            this.progLoading.Size = new System.Drawing.Size(451, 18);
            this.progLoading.TabIndex = 2;
            // 
            // Window_Splash_Screen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Stock_Monitoring_System.Properties.Resources.Splash_Screen;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(451, 261);
            this.Controls.Add(this.progLoading);
            this.Controls.Add(this.lblLoadingMsg);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Window_Splash_Screen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Window_Splash_Screen";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timerLoading;
        private System.Windows.Forms.Label lblLoadingMsg;
        private System.Windows.Forms.ProgressBar progLoading;
    }
}