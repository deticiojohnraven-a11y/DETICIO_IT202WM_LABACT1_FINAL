namespace DETICIO_IT202WM_LABACT1_FINAL
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.groupInput = new System.Windows.Forms.GroupBox();
            this.lblPlate = new System.Windows.Forms.Label();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblHours = new System.Windows.Forms.Label();
            this.txtHours = new System.Windows.Forms.TextBox();
            this.lblSlot = new System.Windows.Forms.Label();
            this.cmbSlot = new System.Windows.Forms.ComboBox();
            this.chkDiscount = new System.Windows.Forms.CheckBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.groupRates = new System.Windows.Forms.GroupBox();
            this.lblRates = new System.Windows.Forms.Label();
            this.panelRight = new System.Windows.Forms.Panel();
            this.groupReceipt = new System.Windows.Forms.GroupBox();
            this.txtReceipt = new System.Windows.Forms.RichTextBox();
            this.groupSlots = new System.Windows.Forms.GroupBox();
            this.lstSlots = new System.Windows.Forms.ListBox();
            this.btnVacate = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.groupInput.SuspendLayout();
            this.groupRates.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.groupReceipt.SuspendLayout();
            this.groupSlots.SuspendLayout();
            this.SuspendLayout();

            System.Drawing.Color darkBg = System.Drawing.Color.FromArgb(18, 18, 30);
            System.Drawing.Color panelBg = System.Drawing.Color.FromArgb(28, 28, 48);
            System.Drawing.Color accent = System.Drawing.Color.FromArgb(130, 80, 255);
            System.Drawing.Color accentHover = System.Drawing.Color.FromArgb(100, 60, 200);
            System.Drawing.Color neonGreen = System.Drawing.Color.FromArgb(57, 255, 20);
            System.Drawing.Color textColor = System.Drawing.Color.FromArgb(220, 220, 240);
            System.Drawing.Color inputBg = System.Drawing.Color.FromArgb(38, 38, 60);
            System.Drawing.Color groupBorder = System.Drawing.Color.FromArgb(90, 60, 180);

            // panelHeader
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(24, 14, 60);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblSubtitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 80;
            this.panelHeader.Padding = new System.Windows.Forms.Padding(20, 8, 0, 0);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = accent;
            this.lblTitle.Location = new System.Drawing.Point(20, 8);
            this.lblTitle.Text = "🅿  SMART PARKING MANAGEMENT SYSTEM";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(160, 140, 210);
            this.lblSubtitle.Location = new System.Drawing.Point(24, 50);
            this.lblSubtitle.Text = "Vehicle Registration  |  Fee Computation  |  Slot Monitoring";

            // panelLeft
            this.panelLeft.BackColor = panelBg;
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Width = 360;
            this.panelLeft.Padding = new System.Windows.Forms.Padding(10);
            this.panelLeft.Controls.Add(this.groupInput);
            this.panelLeft.Controls.Add(this.groupRates);

            // groupInput
            this.groupInput.Text = "  Vehicle Registration";
            this.groupInput.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.groupInput.ForeColor = accent;
            this.groupInput.BackColor = panelBg;
            this.groupInput.Location = new System.Drawing.Point(10, 10);
            this.groupInput.Size = new System.Drawing.Size(336, 370);
            this.groupInput.Controls.Add(this.lblPlate);
            this.groupInput.Controls.Add(this.txtPlate);
            this.groupInput.Controls.Add(this.lblType);
            this.groupInput.Controls.Add(this.cmbType);
            this.groupInput.Controls.Add(this.lblHours);
            this.groupInput.Controls.Add(this.txtHours);
            this.groupInput.Controls.Add(this.lblSlot);
            this.groupInput.Controls.Add(this.cmbSlot);
            this.groupInput.Controls.Add(this.chkDiscount);
            this.groupInput.Controls.Add(this.btnRegister);
            this.groupInput.Controls.Add(this.btnClear);

            int lx = 14, cx = 14, lw = 300, cw = 304;
            int ly = 32;

            // lblPlate
            this.lblPlate.Text = "Plate Number";
            this.lblPlate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPlate.ForeColor = textColor;
            this.lblPlate.Location = new System.Drawing.Point(lx, ly);
            this.lblPlate.Size = new System.Drawing.Size(lw, 18);

            // txtPlate
            this.txtPlate.Location = new System.Drawing.Point(cx, ly + 20);
            this.txtPlate.Size = new System.Drawing.Size(cw, 28);
            this.txtPlate.BackColor = inputBg;
            this.txtPlate.ForeColor = neonGreen;
            this.txtPlate.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
            this.txtPlate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPlate.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;

            ly += 58;
            // lblType
            this.lblType.Text = "Vehicle Type";
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblType.ForeColor = textColor;
            this.lblType.Location = new System.Drawing.Point(lx, ly);
            this.lblType.Size = new System.Drawing.Size(lw, 18);

            // cmbType
            this.cmbType.Location = new System.Drawing.Point(cx, ly + 20);
            this.cmbType.Size = new System.Drawing.Size(cw, 28);
            this.cmbType.BackColor = inputBg;
            this.cmbType.ForeColor = textColor;
            this.cmbType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbType.Items.AddRange(new object[] { "Car", "Motorcycle", "Van" });

            ly += 58;
            // lblHours
            this.lblHours.Text = "Hours Parked";
            this.lblHours.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHours.ForeColor = textColor;
            this.lblHours.Location = new System.Drawing.Point(lx, ly);
            this.lblHours.Size = new System.Drawing.Size(lw, 18);

            // txtHours
            this.txtHours.Location = new System.Drawing.Point(cx, ly + 20);
            this.txtHours.Size = new System.Drawing.Size(cw, 28);
            this.txtHours.BackColor = inputBg;
            this.txtHours.ForeColor = neonGreen;
            this.txtHours.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
            this.txtHours.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            ly += 58;
            // lblSlot
            this.lblSlot.Text = "Parking Slot";
            this.lblSlot.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSlot.ForeColor = textColor;
            this.lblSlot.Location = new System.Drawing.Point(lx, ly);
            this.lblSlot.Size = new System.Drawing.Size(lw, 18);

            // cmbSlot
            this.cmbSlot.Location = new System.Drawing.Point(cx, ly + 20);
            this.cmbSlot.Size = new System.Drawing.Size(cw, 28);
            this.cmbSlot.BackColor = inputBg;
            this.cmbSlot.ForeColor = textColor;
            this.cmbSlot.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSlot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSlot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            ly += 58;
            // chkDiscount
            this.chkDiscount.Text = "Senior Citizen / Employee (20% Discount)";
            this.chkDiscount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkDiscount.ForeColor = System.Drawing.Color.FromArgb(255, 210, 80);
            this.chkDiscount.BackColor = panelBg;
            this.chkDiscount.Location = new System.Drawing.Point(cx, ly);
            this.chkDiscount.Size = new System.Drawing.Size(cw, 22);

            ly += 36;
            // btnRegister
            this.btnRegister.Text = "REGISTER VEHICLE";
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRegister.BackColor = accent;
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.Location = new System.Drawing.Point(cx, ly);
            this.btnRegister.Size = new System.Drawing.Size(190, 36);
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            // btnClear
            this.btnClear.Text = "CLEAR";
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(60, 60, 80);
            this.btnClear.ForeColor = textColor;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Location = new System.Drawing.Point(cx + 198, ly);
            this.btnClear.Size = new System.Drawing.Size(106, 36);
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // groupRates
            this.groupRates.Text = "  Parking Rates";
            this.groupRates.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.groupRates.ForeColor = accent;
            this.groupRates.BackColor = panelBg;
            this.groupRates.Location = new System.Drawing.Point(10, 390);
            this.groupRates.Size = new System.Drawing.Size(336, 165);
            this.groupRates.Controls.Add(this.lblRates);

            // lblRates
            this.lblRates.Font = new System.Drawing.Font("Consolas", 9F);
            this.lblRates.ForeColor = System.Drawing.Color.FromArgb(180, 255, 180);
            this.lblRates.Location = new System.Drawing.Point(14, 26);
            this.lblRates.Size = new System.Drawing.Size(308, 130);
            this.lblRates.Text =
                "  Car           PHP 50 / hour\r\n" +
                "  Motorcycle    PHP 30 / hour\r\n" +
                "  Van           PHP 70 / hour\r\n" +
                "  ─────────────────────────\r\n" +
                "  Overtime (>8h) Car    +20/hr\r\n" +
                "  Overtime (>8h) Moto   +15/hr\r\n" +
                "  Overtime (>8h) Van    +30/hr\r\n" +
                "  ─────────────────────────\r\n" +
                "  Fixed Service Charge: PHP 20";

            // panelRight
            this.panelRight.BackColor = darkBg;
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Padding = new System.Windows.Forms.Padding(10);
            this.panelRight.Controls.Add(this.groupReceipt);
            this.panelRight.Controls.Add(this.groupSlots);

            // groupReceipt
            this.groupReceipt.Text = "  Parking Receipt";
            this.groupReceipt.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.groupReceipt.ForeColor = neonGreen;
            this.groupReceipt.BackColor = darkBg;
            this.groupReceipt.Location = new System.Drawing.Point(10, 10);
            this.groupReceipt.Size = new System.Drawing.Size(390, 350);
            this.groupReceipt.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.groupReceipt.Controls.Add(this.txtReceipt);

            // txtReceipt
            this.txtReceipt.BackColor = System.Drawing.Color.FromArgb(10, 10, 20);
            this.txtReceipt.ForeColor = neonGreen;
            this.txtReceipt.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtReceipt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReceipt.ReadOnly = true;
            this.txtReceipt.Location = new System.Drawing.Point(10, 24);
            this.txtReceipt.Size = new System.Drawing.Size(368, 316);
            this.txtReceipt.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;

            // groupSlots
            this.groupSlots.Text = "  Slot Monitoring";
            this.groupSlots.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.groupSlots.ForeColor = System.Drawing.Color.FromArgb(255, 180, 50);
            this.groupSlots.BackColor = darkBg;
            this.groupSlots.Location = new System.Drawing.Point(10, 370);
            this.groupSlots.Size = new System.Drawing.Size(390, 200);
            this.groupSlots.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            this.groupSlots.Controls.Add(this.lstSlots);
            this.groupSlots.Controls.Add(this.btnVacate);

            // lstSlots
            this.lstSlots.BackColor = System.Drawing.Color.FromArgb(15, 15, 28);
            this.lstSlots.ForeColor = System.Drawing.Color.FromArgb(200, 200, 230);
            this.lstSlots.Font = new System.Drawing.Font("Consolas", 9F);
            this.lstSlots.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstSlots.Location = new System.Drawing.Point(10, 24);
            this.lstSlots.Size = new System.Drawing.Size(368, 130);

            // btnVacate
            this.btnVacate.Text = "VACATE SLOT";
            this.btnVacate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnVacate.BackColor = System.Drawing.Color.FromArgb(200, 80, 60);
            this.btnVacate.ForeColor = System.Drawing.Color.White;
            this.btnVacate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVacate.FlatAppearance.BorderSize = 0;
            this.btnVacate.Location = new System.Drawing.Point(10, 162);
            this.btnVacate.Size = new System.Drawing.Size(368, 30);
            this.btnVacate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVacate.Click += new System.EventHandler(this.btnVacate_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = darkBg;
            this.ClientSize = new System.Drawing.Size(810, 590);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(830, 640);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Smart Parking Management System - DETICIO IT202WM";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.groupInput.ResumeLayout(false);
            this.groupRates.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.groupReceipt.ResumeLayout(false);
            this.groupSlots.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.GroupBox groupInput;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.TextBox txtHours;
        private System.Windows.Forms.Label lblSlot;
        private System.Windows.Forms.ComboBox cmbSlot;
        private System.Windows.Forms.CheckBox chkDiscount;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.GroupBox groupRates;
        private System.Windows.Forms.Label lblRates;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox groupReceipt;
        private System.Windows.Forms.RichTextBox txtReceipt;
        private System.Windows.Forms.GroupBox groupSlots;
        private System.Windows.Forms.ListBox lstSlots;
        private System.Windows.Forms.Button btnVacate;
    }
}
