namespace SerialReader
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            foreverForm1 = new ReaLTaiizor.Forms.ForeverForm();
            txtLog = new TextBox();
            foreverMinimize1 = new ReaLTaiizor.Controls.ForeverMinimize();
            foreverClose1 = new ReaLTaiizor.Controls.ForeverClose();
            btnOpen = new ReaLTaiizor.Controls.ForeverButton();
            btnClose = new ReaLTaiizor.Controls.ForeverButton();
            lblStatus = new ReaLTaiizor.Controls.ForeverLabel();
            btnRefresh = new ReaLTaiizor.Controls.ForeverButton();
            cmbPorts = new ReaLTaiizor.Controls.ForeverComboBox();
            foreverForm1.SuspendLayout();
            SuspendLayout();
            // 
            // foreverForm1
            // 
            foreverForm1.BackColor = Color.White;
            foreverForm1.BaseColor = Color.FromArgb(60, 70, 73);
            foreverForm1.BorderColor = Color.Transparent;
            foreverForm1.Controls.Add(txtLog);
            foreverForm1.Controls.Add(foreverMinimize1);
            foreverForm1.Controls.Add(foreverClose1);
            foreverForm1.Controls.Add(btnOpen);
            foreverForm1.Controls.Add(btnClose);
            foreverForm1.Controls.Add(lblStatus);
            foreverForm1.Controls.Add(btnRefresh);
            foreverForm1.Controls.Add(cmbPorts);
            foreverForm1.Dock = DockStyle.Fill;
            foreverForm1.Font = new Font("Segoe UI", 12F);
            foreverForm1.ForeverColor = Color.FromArgb(35, 168, 109);
            foreverForm1.HeaderColor = Color.FromArgb(45, 47, 49);
            foreverForm1.HeaderMaximize = false;
            foreverForm1.HeaderTextFont = new Font("Segoe UI", 12F);
            foreverForm1.Image = null;
            foreverForm1.Location = new Point(0, 0);
            foreverForm1.MinimumSize = new Size(210, 50);
            foreverForm1.Name = "foreverForm1";
            foreverForm1.Padding = new Padding(1, 51, 1, 1);
            foreverForm1.Sizable = true;
            foreverForm1.Size = new Size(277, 377);
            foreverForm1.TabIndex = 0;
            foreverForm1.Text = " Serial Reader";
            foreverForm1.TextColor = Color.FromArgb(234, 234, 234);
            foreverForm1.TextLight = Color.SeaGreen;
            foreverForm1.Click += foreverForm1_Click;
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.FromArgb(45, 47, 49);
            txtLog.BorderStyle = BorderStyle.None;
            txtLog.ForeColor = SystemColors.Info;
            txtLog.Location = new Point(12, 200);
            txtLog.Margin = new Padding(0);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(256, 164);
            txtLog.TabIndex = 8;
            txtLog.TextChanged += textBox1_TextChanged;
            // 
            // foreverMinimize1
            // 
            foreverMinimize1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            foreverMinimize1.BackColor = Color.White;
            foreverMinimize1.BaseColor = Color.FromArgb(45, 47, 49);
            foreverMinimize1.DefaultLocation = true;
            foreverMinimize1.DownColor = Color.FromArgb(30, 0, 0, 0);
            foreverMinimize1.Font = new Font("Marlett", 12F);
            foreverMinimize1.Location = new Point(199, 16);
            foreverMinimize1.Name = "foreverMinimize1";
            foreverMinimize1.OverColor = Color.FromArgb(30, 255, 255, 255);
            foreverMinimize1.Size = new Size(18, 18);
            foreverMinimize1.TabIndex = 7;
            foreverMinimize1.Text = " ";
            foreverMinimize1.TextColor = Color.FromArgb(243, 243, 243);
            // 
            // foreverClose1
            // 
            foreverClose1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            foreverClose1.BackColor = Color.White;
            foreverClose1.BaseColor = Color.FromArgb(45, 47, 49);
            foreverClose1.DefaultLocation = true;
            foreverClose1.DownColor = Color.FromArgb(30, 0, 0, 0);
            foreverClose1.Font = new Font("Marlett", 10F);
            foreverClose1.Location = new Point(247, 16);
            foreverClose1.Name = "foreverClose1";
            foreverClose1.OverColor = Color.FromArgb(30, 255, 255, 255);
            foreverClose1.Size = new Size(18, 18);
            foreverClose1.TabIndex = 6;
            foreverClose1.Text = "foreverClose1";
            foreverClose1.TextColor = Color.FromArgb(243, 243, 243);
            // 
            // btnOpen
            // 
            btnOpen.BackColor = Color.Transparent;
            btnOpen.BaseColor = Color.FromArgb(35, 168, 109);
            btnOpen.Font = new Font("Segoe UI", 12F);
            btnOpen.Location = new Point(12, 108);
            btnOpen.Margin = new Padding(0);
            btnOpen.Name = "btnOpen";
            btnOpen.Rounded = false;
            btnOpen.Size = new Size(120, 28);
            btnOpen.TabIndex = 5;
            btnOpen.Text = "Abrir Porta";
            btnOpen.TextColor = Color.FromArgb(243, 243, 243);
            btnOpen.Click += btnOpen_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Transparent;
            btnClose.BaseColor = Color.FromArgb(35, 168, 109);
            btnClose.Font = new Font("Segoe UI", 12F);
            btnClose.Location = new Point(148, 108);
            btnClose.Margin = new Padding(0);
            btnClose.Name = "btnClose";
            btnClose.Rounded = false;
            btnClose.Size = new Size(120, 28);
            btnClose.TabIndex = 4;
            btnClose.Text = "Fechar Porta";
            btnClose.TextColor = Color.FromArgb(243, 243, 243);
            btnClose.Click += btnClose_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.LightGray;
            lblStatus.Location = new Point(48, 148);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(184, 37);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Desconhecido";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Transparent;
            btnRefresh.BaseColor = Color.FromArgb(35, 168, 109);
            btnRefresh.Font = new Font("Segoe UI", 12F);
            btnRefresh.Location = new Point(148, 64);
            btnRefresh.Margin = new Padding(0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Rounded = false;
            btnRefresh.Size = new Size(120, 28);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Atualizar Portas";
            btnRefresh.TextColor = Color.FromArgb(243, 243, 243);
            btnRefresh.Click += btnRefresh_Click;
            // 
            // cmbPorts
            // 
            cmbPorts.BaseColor = Color.FromArgb(25, 27, 29);
            cmbPorts.BGColor = Color.FromArgb(45, 47, 49);
            cmbPorts.DrawMode = DrawMode.OwnerDrawFixed;
            cmbPorts.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPorts.Font = new Font("Segoe UI", 8F);
            cmbPorts.ForeColor = Color.White;
            cmbPorts.FormattingEnabled = true;
            cmbPorts.HoverColor = Color.FromArgb(35, 168, 109);
            cmbPorts.HoverFontColor = Color.White;
            cmbPorts.ItemHeight = 18;
            cmbPorts.Location = new Point(12, 64);
            cmbPorts.Margin = new Padding(0);
            cmbPorts.Name = "cmbPorts";
            cmbPorts.Size = new Size(120, 24);
            cmbPorts.TabIndex = 0;
            cmbPorts.SelectedIndexChanged += foreverComboBox1_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(277, 377);
            Controls.Add(foreverForm1);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            TransparencyKey = Color.Fuchsia;
            foreverForm1.ResumeLayout(false);
            foreverForm1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Forms.ForeverForm foreverForm1;
        private ReaLTaiizor.Controls.ForeverLabel lblStatus;
        private ReaLTaiizor.Controls.ForeverButton btnRefresh;
        private ReaLTaiizor.Controls.ForeverComboBox cmbPorts;
        private ReaLTaiizor.Controls.ForeverButton btnOpen;
        private ReaLTaiizor.Controls.ForeverButton btnClose;
        private ReaLTaiizor.Controls.ForeverMinimize foreverMinimize1;
        private ReaLTaiizor.Controls.ForeverClose foreverClose1;
        private TextBox txtLog;
    }
}
