namespace Stock_Monitoring_System
{
    partial class UserControl_Abstract_of_Canvass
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
            this.txtSupplier3Address = new System.Windows.Forms.TextBox();
            this.txtSupplier1Address = new System.Windows.Forms.TextBox();
            this.txtSupplier2Address = new System.Windows.Forms.TextBox();
            this.grpCalculator = new System.Windows.Forms.GroupBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.listValues = new System.Windows.Forms.ListBox();
            this.btnInformation = new System.Windows.Forms.PictureBox();
            this.lblSupplier1 = new System.Windows.Forms.Label();
            this.cboSupplier1 = new System.Windows.Forms.ComboBox();
            this.cboSupplier2 = new System.Windows.Forms.ComboBox();
            this.cboSupplier3 = new System.Windows.Forms.ComboBox();
            this.lblSupplier2 = new System.Windows.Forms.Label();
            this.lblSupplier3 = new System.Windows.Forms.Label();
            this.txtAmount1 = new System.Windows.Forms.TextBox();
            this.txtAmount2 = new System.Windows.Forms.TextBox();
            this.txtAmount3 = new System.Windows.Forms.TextBox();
            this.dateTimeToday = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.btnCreateAOC = new System.Windows.Forms.Button();
            this.lblMsg = new System.Windows.Forms.Label();
            this.progMsg = new System.Windows.Forms.ProgressBar();
            this.timerMsg = new System.Windows.Forms.Timer(this.components);
            this.lblInstruction = new System.Windows.Forms.Label();
            this.txtWinnerAmount = new System.Windows.Forms.TextBox();
            this.cboWinner = new System.Windows.Forms.ComboBox();
            this.txtRequestingOfficerDes = new System.Windows.Forms.TextBox();
            this.txtRequestingOfficer = new System.Windows.Forms.TextBox();
            this.lblRequestingOfficer = new System.Windows.Forms.Label();
            this.lblDesignation = new System.Windows.Forms.Label();
            this.btnPaste3 = new System.Windows.Forms.PictureBox();
            this.btnPaste1 = new System.Windows.Forms.PictureBox();
            this.btnPaste2 = new System.Windows.Forms.PictureBox();
            this.lblAmount3 = new System.Windows.Forms.Label();
            this.lblAmount2 = new System.Windows.Forms.Label();
            this.lblAmount1 = new System.Windows.Forms.Label();
            this.picInstructions = new System.Windows.Forms.PictureBox();
            this.grpCalculator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnInformation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPaste3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPaste1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPaste2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picInstructions)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSupplier3Address
            // 
            this.txtSupplier3Address.Enabled = false;
            this.txtSupplier3Address.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplier3Address.Location = new System.Drawing.Point(584, 154);
            this.txtSupplier3Address.Multiline = true;
            this.txtSupplier3Address.Name = "txtSupplier3Address";
            this.txtSupplier3Address.Size = new System.Drawing.Size(219, 24);
            this.txtSupplier3Address.TabIndex = 14;
            this.txtSupplier3Address.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtSupplier1Address
            // 
            this.txtSupplier1Address.Enabled = false;
            this.txtSupplier1Address.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplier1Address.Location = new System.Drawing.Point(45, 154);
            this.txtSupplier1Address.Multiline = true;
            this.txtSupplier1Address.Name = "txtSupplier1Address";
            this.txtSupplier1Address.Size = new System.Drawing.Size(219, 24);
            this.txtSupplier1Address.TabIndex = 10;
            this.txtSupplier1Address.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtSupplier2Address
            // 
            this.txtSupplier2Address.Enabled = false;
            this.txtSupplier2Address.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplier2Address.Location = new System.Drawing.Point(314, 154);
            this.txtSupplier2Address.Multiline = true;
            this.txtSupplier2Address.Name = "txtSupplier2Address";
            this.txtSupplier2Address.Size = new System.Drawing.Size(219, 24);
            this.txtSupplier2Address.TabIndex = 12;
            this.txtSupplier2Address.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // grpCalculator
            // 
            this.grpCalculator.Controls.Add(this.txtAmount);
            this.grpCalculator.Controls.Add(this.btnReset);
            this.grpCalculator.Controls.Add(this.btnCopy);
            this.grpCalculator.Controls.Add(this.txtTotalAmount);
            this.grpCalculator.Controls.Add(this.listValues);
            this.grpCalculator.Location = new System.Drawing.Point(645, 257);
            this.grpCalculator.Name = "grpCalculator";
            this.grpCalculator.Size = new System.Drawing.Size(158, 292);
            this.grpCalculator.TabIndex = 15;
            this.grpCalculator.TabStop = false;
            // 
            // txtAmount
            // 
            this.txtAmount.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount.Location = new System.Drawing.Point(10, 19);
            this.txtAmount.Multiline = true;
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(135, 24);
            this.txtAmount.TabIndex = 10;
            this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAmount_KeyDown);
            this.txtAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmount_KeyPress);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(78, 255);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(67, 23);
            this.btnReset.TabIndex = 13;
            this.btnReset.Text = "&Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnCopy
            // 
            this.btnCopy.Location = new System.Drawing.Point(10, 255);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(67, 23);
            this.btnCopy.TabIndex = 12;
            this.btnCopy.Text = "&Copy";
            this.btnCopy.UseVisualStyleBackColor = true;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTotalAmount.Enabled = false;
            this.txtTotalAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalAmount.Location = new System.Drawing.Point(10, 230);
            this.txtTotalAmount.Multiline = true;
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.Size = new System.Drawing.Size(135, 24);
            this.txtTotalAmount.TabIndex = 11;
            this.txtTotalAmount.Text = "0";
            this.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // listValues
            // 
            this.listValues.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listValues.FormattingEnabled = true;
            this.listValues.ItemHeight = 16;
            this.listValues.Location = new System.Drawing.Point(10, 48);
            this.listValues.Name = "listValues";
            this.listValues.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.listValues.Size = new System.Drawing.Size(135, 180);
            this.listValues.TabIndex = 0;
            this.listValues.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listValues_KeyDown);
            // 
            // btnInformation
            // 
            this.btnInformation.Image = global::Stock_Monitoring_System.Properties.Resources.Info_96px;
            this.btnInformation.Location = new System.Drawing.Point(809, 263);
            this.btnInformation.Name = "btnInformation";
            this.btnInformation.Size = new System.Drawing.Size(20, 24);
            this.btnInformation.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnInformation.TabIndex = 16;
            this.btnInformation.TabStop = false;
            this.btnInformation.MouseLeave += new System.EventHandler(this.btnInformation_MouseLeave);
            this.btnInformation.MouseHover += new System.EventHandler(this.btnInformation_MouseHover);
            // 
            // lblSupplier1
            // 
            this.lblSupplier1.AutoSize = true;
            this.lblSupplier1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplier1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSupplier1.Location = new System.Drawing.Point(42, 96);
            this.lblSupplier1.Name = "lblSupplier1";
            this.lblSupplier1.Size = new System.Drawing.Size(73, 18);
            this.lblSupplier1.TabIndex = 225;
            this.lblSupplier1.Text = "Supplier 1";
            // 
            // cboSupplier1
            // 
            this.cboSupplier1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSupplier1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSupplier1.FormattingEnabled = true;
            this.cboSupplier1.Location = new System.Drawing.Point(45, 120);
            this.cboSupplier1.Name = "cboSupplier1";
            this.cboSupplier1.Size = new System.Drawing.Size(219, 28);
            this.cboSupplier1.TabIndex = 226;
            this.cboSupplier1.SelectedIndexChanged += new System.EventHandler(this.cboSupplier1_SelectedIndexChanged);
            this.cboSupplier1.Click += new System.EventHandler(this.cboSupplier1_Click);
            // 
            // cboSupplier2
            // 
            this.cboSupplier2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSupplier2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSupplier2.FormattingEnabled = true;
            this.cboSupplier2.Location = new System.Drawing.Point(314, 120);
            this.cboSupplier2.Name = "cboSupplier2";
            this.cboSupplier2.Size = new System.Drawing.Size(219, 28);
            this.cboSupplier2.TabIndex = 227;
            this.cboSupplier2.SelectedIndexChanged += new System.EventHandler(this.cboSupplier2_SelectedIndexChanged);
            this.cboSupplier2.Click += new System.EventHandler(this.cboSupplier2_Click);
            // 
            // cboSupplier3
            // 
            this.cboSupplier3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSupplier3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSupplier3.FormattingEnabled = true;
            this.cboSupplier3.Location = new System.Drawing.Point(584, 120);
            this.cboSupplier3.Name = "cboSupplier3";
            this.cboSupplier3.Size = new System.Drawing.Size(219, 28);
            this.cboSupplier3.TabIndex = 228;
            this.cboSupplier3.SelectedIndexChanged += new System.EventHandler(this.cboSupplier3_SelectedIndexChanged);
            this.cboSupplier3.Click += new System.EventHandler(this.cboSupplier3_Click);
            // 
            // lblSupplier2
            // 
            this.lblSupplier2.AutoSize = true;
            this.lblSupplier2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplier2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSupplier2.Location = new System.Drawing.Point(311, 96);
            this.lblSupplier2.Name = "lblSupplier2";
            this.lblSupplier2.Size = new System.Drawing.Size(73, 18);
            this.lblSupplier2.TabIndex = 229;
            this.lblSupplier2.Text = "Supplier 2";
            // 
            // lblSupplier3
            // 
            this.lblSupplier3.AutoSize = true;
            this.lblSupplier3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplier3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSupplier3.Location = new System.Drawing.Point(581, 96);
            this.lblSupplier3.Name = "lblSupplier3";
            this.lblSupplier3.Size = new System.Drawing.Size(73, 18);
            this.lblSupplier3.TabIndex = 230;
            this.lblSupplier3.Text = "Supplier 3";
            // 
            // txtAmount1
            // 
            this.txtAmount1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount1.Location = new System.Drawing.Point(45, 212);
            this.txtAmount1.Multiline = true;
            this.txtAmount1.Name = "txtAmount1";
            this.txtAmount1.Size = new System.Drawing.Size(200, 24);
            this.txtAmount1.TabIndex = 231;
            this.txtAmount1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmount1.TextChanged += new System.EventHandler(this.txtAmount1_TextChanged);
            this.txtAmount1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmount1_KeyPress);
            // 
            // txtAmount2
            // 
            this.txtAmount2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount2.Location = new System.Drawing.Point(314, 212);
            this.txtAmount2.Multiline = true;
            this.txtAmount2.Name = "txtAmount2";
            this.txtAmount2.Size = new System.Drawing.Size(200, 24);
            this.txtAmount2.TabIndex = 232;
            this.txtAmount2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmount2.TextChanged += new System.EventHandler(this.txtAmount2_TextChanged);
            this.txtAmount2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmount2_KeyPress);
            // 
            // txtAmount3
            // 
            this.txtAmount3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount3.Location = new System.Drawing.Point(584, 212);
            this.txtAmount3.Multiline = true;
            this.txtAmount3.Name = "txtAmount3";
            this.txtAmount3.Size = new System.Drawing.Size(200, 24);
            this.txtAmount3.TabIndex = 233;
            this.txtAmount3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmount3.TextChanged += new System.EventHandler(this.txtAmount3_TextChanged);
            this.txtAmount3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmount3_KeyPress);
            // 
            // dateTimeToday
            // 
            this.dateTimeToday.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimeToday.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimeToday.Location = new System.Drawing.Point(679, 39);
            this.dateTimeToday.MinDate = new System.DateTime(2005, 12, 1, 0, 0, 0, 0);
            this.dateTimeToday.Name = "dateTimeToday";
            this.dateTimeToday.Size = new System.Drawing.Size(124, 24);
            this.dateTimeToday.TabIndex = 234;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDate.Location = new System.Drawing.Point(623, 44);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(39, 18);
            this.lblDate.TabIndex = 235;
            this.lblDate.Text = "Date";
            // 
            // btnCreateAOC
            // 
            this.btnCreateAOC.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateAOC.Location = new System.Drawing.Point(572, 568);
            this.btnCreateAOC.Name = "btnCreateAOC";
            this.btnCreateAOC.Size = new System.Drawing.Size(231, 28);
            this.btnCreateAOC.TabIndex = 236;
            this.btnCreateAOC.Text = "Create &Abstract of Canvass";
            this.btnCreateAOC.UseVisualStyleBackColor = true;
            this.btnCreateAOC.Click += new System.EventHandler(this.btnCreateAOC_Click);
            // 
            // lblMsg
            // 
            this.lblMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMsg.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblMsg.Location = new System.Drawing.Point(42, 568);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(369, 28);
            this.lblMsg.TabIndex = 241;
            this.lblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // progMsg
            // 
            this.progMsg.Location = new System.Drawing.Point(572, 568);
            this.progMsg.Name = "progMsg";
            this.progMsg.Size = new System.Drawing.Size(231, 23);
            this.progMsg.TabIndex = 242;
            // 
            // timerMsg
            // 
            this.timerMsg.Interval = 50;
            this.timerMsg.Tick += new System.EventHandler(this.timerMsg_Tick);
            // 
            // lblInstruction
            // 
            this.lblInstruction.AutoSize = true;
            this.lblInstruction.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstruction.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblInstruction.Location = new System.Drawing.Point(51, 378);
            this.lblInstruction.Name = "lblInstruction";
            this.lblInstruction.Size = new System.Drawing.Size(253, 18);
            this.lblInstruction.TabIndex = 243;
            this.lblInstruction.Text = "Who offered the lowest bid/quotation:";
            // 
            // txtWinnerAmount
            // 
            this.txtWinnerAmount.Enabled = false;
            this.txtWinnerAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWinnerAmount.Location = new System.Drawing.Point(201, 438);
            this.txtWinnerAmount.Multiline = true;
            this.txtWinnerAmount.Name = "txtWinnerAmount";
            this.txtWinnerAmount.Size = new System.Drawing.Size(219, 24);
            this.txtWinnerAmount.TabIndex = 245;
            // 
            // cboWinner
            // 
            this.cboWinner.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWinner.Enabled = false;
            this.cboWinner.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboWinner.FormattingEnabled = true;
            this.cboWinner.Location = new System.Drawing.Point(201, 407);
            this.cboWinner.Name = "cboWinner";
            this.cboWinner.Size = new System.Drawing.Size(219, 28);
            this.cboWinner.TabIndex = 244;
            this.cboWinner.SelectedIndexChanged += new System.EventHandler(this.cboWinner_SelectedIndexChanged);
            // 
            // txtRequestingOfficerDes
            // 
            this.txtRequestingOfficerDes.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRequestingOfficerDes.Location = new System.Drawing.Point(201, 316);
            this.txtRequestingOfficerDes.Multiline = true;
            this.txtRequestingOfficerDes.Name = "txtRequestingOfficerDes";
            this.txtRequestingOfficerDes.Size = new System.Drawing.Size(219, 24);
            this.txtRequestingOfficerDes.TabIndex = 247;
            this.txtRequestingOfficerDes.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtRequestingOfficerDes.TextChanged += new System.EventHandler(this.txtRequestingOfficerDes_TextChanged);
            this.txtRequestingOfficerDes.Leave += new System.EventHandler(this.txtRequestingOfficerDes_Leave);
            // 
            // txtRequestingOfficer
            // 
            this.txtRequestingOfficer.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRequestingOfficer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRequestingOfficer.Location = new System.Drawing.Point(201, 286);
            this.txtRequestingOfficer.Multiline = true;
            this.txtRequestingOfficer.Name = "txtRequestingOfficer";
            this.txtRequestingOfficer.Size = new System.Drawing.Size(219, 24);
            this.txtRequestingOfficer.TabIndex = 246;
            this.txtRequestingOfficer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtRequestingOfficer.TextChanged += new System.EventHandler(this.txtRequestingOfficer_TextChanged);
            // 
            // lblRequestingOfficer
            // 
            this.lblRequestingOfficer.AutoSize = true;
            this.lblRequestingOfficer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequestingOfficer.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblRequestingOfficer.Location = new System.Drawing.Point(51, 289);
            this.lblRequestingOfficer.Name = "lblRequestingOfficer";
            this.lblRequestingOfficer.Size = new System.Drawing.Size(130, 18);
            this.lblRequestingOfficer.TabIndex = 248;
            this.lblRequestingOfficer.Text = "Requesting Officer";
            // 
            // lblDesignation
            // 
            this.lblDesignation.AutoSize = true;
            this.lblDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDesignation.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDesignation.Location = new System.Drawing.Point(51, 319);
            this.lblDesignation.Name = "lblDesignation";
            this.lblDesignation.Size = new System.Drawing.Size(86, 18);
            this.lblDesignation.TabIndex = 249;
            this.lblDesignation.Text = "Designation";
            // 
            // btnPaste3
            // 
            this.btnPaste3.BackColor = System.Drawing.Color.White;
            this.btnPaste3.Image = global::Stock_Monitoring_System.Properties.Resources.Paste_96x;
            this.btnPaste3.Location = new System.Drawing.Point(783, 213);
            this.btnPaste3.Name = "btnPaste3";
            this.btnPaste3.Size = new System.Drawing.Size(20, 22);
            this.btnPaste3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnPaste3.TabIndex = 252;
            this.btnPaste3.TabStop = false;
            this.btnPaste3.Click += new System.EventHandler(this.btnPaste3_Click);
            // 
            // btnPaste1
            // 
            this.btnPaste1.BackColor = System.Drawing.Color.White;
            this.btnPaste1.Image = global::Stock_Monitoring_System.Properties.Resources.Paste_96x;
            this.btnPaste1.Location = new System.Drawing.Point(244, 213);
            this.btnPaste1.Name = "btnPaste1";
            this.btnPaste1.Size = new System.Drawing.Size(20, 22);
            this.btnPaste1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnPaste1.TabIndex = 251;
            this.btnPaste1.TabStop = false;
            this.btnPaste1.Click += new System.EventHandler(this.btnPaste1_Click);
            // 
            // btnPaste2
            // 
            this.btnPaste2.BackColor = System.Drawing.Color.White;
            this.btnPaste2.Image = global::Stock_Monitoring_System.Properties.Resources.Paste_96x;
            this.btnPaste2.Location = new System.Drawing.Point(513, 213);
            this.btnPaste2.Name = "btnPaste2";
            this.btnPaste2.Size = new System.Drawing.Size(20, 22);
            this.btnPaste2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnPaste2.TabIndex = 250;
            this.btnPaste2.TabStop = false;
            this.btnPaste2.Click += new System.EventHandler(this.btnPaste2_Click);
            // 
            // lblAmount3
            // 
            this.lblAmount3.AutoSize = true;
            this.lblAmount3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmount3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblAmount3.Location = new System.Drawing.Point(581, 188);
            this.lblAmount3.Name = "lblAmount3";
            this.lblAmount3.Size = new System.Drawing.Size(142, 18);
            this.lblAmount3.TabIndex = 255;
            this.lblAmount3.Text = "Supplier 3 Quotation";
            // 
            // lblAmount2
            // 
            this.lblAmount2.AutoSize = true;
            this.lblAmount2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmount2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblAmount2.Location = new System.Drawing.Point(311, 188);
            this.lblAmount2.Name = "lblAmount2";
            this.lblAmount2.Size = new System.Drawing.Size(142, 18);
            this.lblAmount2.TabIndex = 254;
            this.lblAmount2.Text = "Supplier 2 Quotation";
            // 
            // lblAmount1
            // 
            this.lblAmount1.AutoSize = true;
            this.lblAmount1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmount1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblAmount1.Location = new System.Drawing.Point(42, 188);
            this.lblAmount1.Name = "lblAmount1";
            this.lblAmount1.Size = new System.Drawing.Size(142, 18);
            this.lblAmount1.TabIndex = 253;
            this.lblAmount1.Text = "Supplier 1 Quotation";
            // 
            // picInstructions
            // 
            this.picInstructions.Image = global::Stock_Monitoring_System.Properties.Resources.Instructions;
            this.picInstructions.Location = new System.Drawing.Point(303, 263);
            this.picInstructions.Name = "picInstructions";
            this.picInstructions.Size = new System.Drawing.Size(500, 300);
            this.picInstructions.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picInstructions.TabIndex = 256;
            this.picInstructions.TabStop = false;
            this.picInstructions.Visible = false;
            // 
            // UserControl_Abstract_of_Canvass
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.Controls.Add(this.btnInformation);
            this.Controls.Add(this.picInstructions);
            this.Controls.Add(this.lblAmount3);
            this.Controls.Add(this.lblAmount2);
            this.Controls.Add(this.lblAmount1);
            this.Controls.Add(this.btnPaste3);
            this.Controls.Add(this.btnPaste1);
            this.Controls.Add(this.btnPaste2);
            this.Controls.Add(this.lblDesignation);
            this.Controls.Add(this.lblRequestingOfficer);
            this.Controls.Add(this.txtRequestingOfficerDes);
            this.Controls.Add(this.txtRequestingOfficer);
            this.Controls.Add(this.txtWinnerAmount);
            this.Controls.Add(this.cboWinner);
            this.Controls.Add(this.lblInstruction);
            this.Controls.Add(this.btnCreateAOC);
            this.Controls.Add(this.progMsg);
            this.Controls.Add(this.lblMsg);
            this.Controls.Add(this.dateTimeToday);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.txtAmount3);
            this.Controls.Add(this.txtAmount2);
            this.Controls.Add(this.txtAmount1);
            this.Controls.Add(this.lblSupplier3);
            this.Controls.Add(this.lblSupplier2);
            this.Controls.Add(this.cboSupplier3);
            this.Controls.Add(this.cboSupplier2);
            this.Controls.Add(this.cboSupplier1);
            this.Controls.Add(this.lblSupplier1);
            this.Controls.Add(this.grpCalculator);
            this.Controls.Add(this.txtSupplier3Address);
            this.Controls.Add(this.txtSupplier1Address);
            this.Controls.Add(this.txtSupplier2Address);
            this.Name = "UserControl_Abstract_of_Canvass";
            this.Size = new System.Drawing.Size(834, 634);
            this.Load += new System.EventHandler(this.UserControl_Abstract_of_Canvass_Load);
            this.grpCalculator.ResumeLayout(false);
            this.grpCalculator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnInformation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPaste3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPaste1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPaste2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picInstructions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSupplier3Address;
        private System.Windows.Forms.TextBox txtSupplier1Address;
        private System.Windows.Forms.TextBox txtSupplier2Address;
        private System.Windows.Forms.GroupBox grpCalculator;
        private System.Windows.Forms.ListBox listValues;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.PictureBox btnInformation;
        private System.Windows.Forms.Label lblSupplier1;
        private System.Windows.Forms.ComboBox cboSupplier1;
        private System.Windows.Forms.ComboBox cboSupplier2;
        private System.Windows.Forms.ComboBox cboSupplier3;
        private System.Windows.Forms.Label lblSupplier2;
        private System.Windows.Forms.Label lblSupplier3;
        private System.Windows.Forms.TextBox txtAmount1;
        private System.Windows.Forms.TextBox txtAmount2;
        private System.Windows.Forms.TextBox txtAmount3;
        private System.Windows.Forms.DateTimePicker dateTimeToday;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Button btnCreateAOC;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.ProgressBar progMsg;
        private System.Windows.Forms.Timer timerMsg;
        private System.Windows.Forms.Label lblInstruction;
        private System.Windows.Forms.TextBox txtWinnerAmount;
        private System.Windows.Forms.ComboBox cboWinner;
        private System.Windows.Forms.TextBox txtRequestingOfficerDes;
        private System.Windows.Forms.TextBox txtRequestingOfficer;
        private System.Windows.Forms.Label lblRequestingOfficer;
        private System.Windows.Forms.Label lblDesignation;
        private System.Windows.Forms.PictureBox btnPaste2;
        private System.Windows.Forms.PictureBox btnPaste1;
        private System.Windows.Forms.PictureBox btnPaste3;
        private System.Windows.Forms.Label lblAmount3;
        private System.Windows.Forms.Label lblAmount2;
        private System.Windows.Forms.Label lblAmount1;
        private System.Windows.Forms.PictureBox picInstructions;
    }
}
