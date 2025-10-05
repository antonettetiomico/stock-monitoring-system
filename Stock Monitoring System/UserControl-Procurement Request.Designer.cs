namespace Stock_Monitoring_System
{
    partial class UserControl_Procurement_Request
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblPendingRequests = new System.Windows.Forms.Label();
            this.btnViewPendingRequests = new System.Windows.Forms.Button();
            this.dgPendingRequests = new System.Windows.Forms.DataGridView();
            this.lblProcessedRequests = new System.Windows.Forms.Label();
            this.btnViewProcessedRequests = new System.Windows.Forms.Button();
            this.dgProcessedRequests = new System.Windows.Forms.DataGridView();
            this.btnProcess = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgPendingRequests)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgProcessedRequests)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPendingRequests
            // 
            this.lblPendingRequests.AutoSize = true;
            this.lblPendingRequests.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingRequests.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPendingRequests.Location = new System.Drawing.Point(14, 15);
            this.lblPendingRequests.Name = "lblPendingRequests";
            this.lblPendingRequests.Size = new System.Drawing.Size(128, 18);
            this.lblPendingRequests.TabIndex = 215;
            this.lblPendingRequests.Text = "Pending Requests";
            // 
            // btnViewPendingRequests
            // 
            this.btnViewPendingRequests.Enabled = false;
            this.btnViewPendingRequests.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewPendingRequests.Location = new System.Drawing.Point(746, 295);
            this.btnViewPendingRequests.Name = "btnViewPendingRequests";
            this.btnViewPendingRequests.Size = new System.Drawing.Size(67, 28);
            this.btnViewPendingRequests.TabIndex = 214;
            this.btnViewPendingRequests.Text = "View";
            this.btnViewPendingRequests.UseVisualStyleBackColor = true;
            this.btnViewPendingRequests.Click += new System.EventHandler(this.btnViewPendingRequests_Click);
            // 
            // dgPendingRequests
            // 
            this.dgPendingRequests.AllowUserToAddRows = false;
            this.dgPendingRequests.AllowUserToDeleteRows = false;
            this.dgPendingRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgPendingRequests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgPendingRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgPendingRequests.Location = new System.Drawing.Point(17, 36);
            this.dgPendingRequests.Name = "dgPendingRequests";
            this.dgPendingRequests.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgPendingRequests.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgPendingRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgPendingRequests.Size = new System.Drawing.Size(796, 253);
            this.dgPendingRequests.TabIndex = 213;
            this.dgPendingRequests.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgPendingRequests_CellClick);
            // 
            // lblProcessedRequests
            // 
            this.lblProcessedRequests.AutoSize = true;
            this.lblProcessedRequests.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProcessedRequests.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblProcessedRequests.Location = new System.Drawing.Point(14, 315);
            this.lblProcessedRequests.Name = "lblProcessedRequests";
            this.lblProcessedRequests.Size = new System.Drawing.Size(147, 18);
            this.lblProcessedRequests.TabIndex = 218;
            this.lblProcessedRequests.Text = "Processed Requests";
            // 
            // btnViewProcessedRequests
            // 
            this.btnViewProcessedRequests.Enabled = false;
            this.btnViewProcessedRequests.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewProcessedRequests.Location = new System.Drawing.Point(746, 595);
            this.btnViewProcessedRequests.Name = "btnViewProcessedRequests";
            this.btnViewProcessedRequests.Size = new System.Drawing.Size(67, 28);
            this.btnViewProcessedRequests.TabIndex = 217;
            this.btnViewProcessedRequests.Text = "View";
            this.btnViewProcessedRequests.UseVisualStyleBackColor = true;
            this.btnViewProcessedRequests.Click += new System.EventHandler(this.btnViewProcessedRequests_Click);
            // 
            // dgProcessedRequests
            // 
            this.dgProcessedRequests.AllowUserToAddRows = false;
            this.dgProcessedRequests.AllowUserToDeleteRows = false;
            this.dgProcessedRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgProcessedRequests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgProcessedRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgProcessedRequests.Location = new System.Drawing.Point(17, 336);
            this.dgProcessedRequests.Name = "dgProcessedRequests";
            this.dgProcessedRequests.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgProcessedRequests.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgProcessedRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgProcessedRequests.Size = new System.Drawing.Size(796, 253);
            this.dgProcessedRequests.TabIndex = 216;
            this.dgProcessedRequests.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgProcessedRequests_CellClick);
            // 
            // btnProcess
            // 
            this.btnProcess.Enabled = false;
            this.btnProcess.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProcess.Location = new System.Drawing.Point(658, 295);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(82, 28);
            this.btnProcess.TabIndex = 219;
            this.btnProcess.Text = "Process";
            this.btnProcess.UseVisualStyleBackColor = true;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // UserControl_Procurement_Request
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.Controls.Add(this.btnProcess);
            this.Controls.Add(this.lblProcessedRequests);
            this.Controls.Add(this.btnViewProcessedRequests);
            this.Controls.Add(this.dgProcessedRequests);
            this.Controls.Add(this.lblPendingRequests);
            this.Controls.Add(this.btnViewPendingRequests);
            this.Controls.Add(this.dgPendingRequests);
            this.Name = "UserControl_Procurement_Request";
            this.Size = new System.Drawing.Size(834, 634);
            this.Load += new System.EventHandler(this.UserControl_Procurement_Request_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgPendingRequests)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgProcessedRequests)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPendingRequests;
        private System.Windows.Forms.Button btnViewPendingRequests;
        private System.Windows.Forms.DataGridView dgPendingRequests;
        private System.Windows.Forms.Label lblProcessedRequests;
        private System.Windows.Forms.Button btnViewProcessedRequests;
        private System.Windows.Forms.DataGridView dgProcessedRequests;
        private System.Windows.Forms.Button btnProcess;
    }
}
