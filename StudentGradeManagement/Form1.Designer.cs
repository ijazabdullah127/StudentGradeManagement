namespace StudentGradeManagement
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblTitle = new Label();
            lblSubtitle = new Label();
            btnImportRecords = new Button();
            btnAddRecord = new Button();
            btnEditRecord = new Button();
            btnDeleteRecord = new Button();
            btnPrintReport = new Button();
            panelMain = new Panel();
            panelSidebar = new Panel();
            panelButtons = new Panel();
            panelContent = new Panel();
            pictureBox1 = new PictureBox();
            lblWelcome = new Label();
            lblStats = new Label();
            panelCard1 = new Panel();
            lblCard1Title = new Label();
            lblCard1Value = new Label();
            panelHeader = new Panel();
            panelMain.SuspendLayout();
            panelSidebar.SuspendLayout();
            panelButtons.SuspendLayout();
            panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelCard1.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(40, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(528, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Student Grade Management";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 14F);
            lblSubtitle.ForeColor = Color.FromArgb(189, 195, 199);
            lblSubtitle.Location = new Point(42, 80);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(405, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Streamline your academic record management";
            // 
            // btnImportRecords
            // 
            btnImportRecords.BackColor = Color.FromArgb(52, 152, 219);
            btnImportRecords.FlatAppearance.BorderSize = 0;
            btnImportRecords.FlatStyle = FlatStyle.Flat;
            btnImportRecords.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnImportRecords.ForeColor = Color.White;
            btnImportRecords.Location = new Point(25, 40);
            btnImportRecords.Name = "btnImportRecords";
            btnImportRecords.Size = new Size(200, 50);
            btnImportRecords.TabIndex = 1;
            btnImportRecords.Text = "📥 Import Records";
            btnImportRecords.UseVisualStyleBackColor = false;
            btnImportRecords.Click += btnImportRecords_Click;
            btnImportRecords.MouseEnter += Button_MouseEnter;
            btnImportRecords.MouseLeave += Button_MouseLeave;
            // 
            // btnAddRecord
            // 
            btnAddRecord.BackColor = Color.FromArgb(46, 204, 113);
            btnAddRecord.FlatAppearance.BorderSize = 0;
            btnAddRecord.FlatStyle = FlatStyle.Flat;
            btnAddRecord.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAddRecord.ForeColor = Color.White;
            btnAddRecord.Location = new Point(25, 110);
            btnAddRecord.Name = "btnAddRecord";
            btnAddRecord.Size = new Size(200, 50);
            btnAddRecord.TabIndex = 2;
            btnAddRecord.Text = "➕ Add Record";
            btnAddRecord.UseVisualStyleBackColor = false;
            btnAddRecord.Click += btnAddRecord_Click;
            btnAddRecord.MouseEnter += Button_MouseEnter;
            btnAddRecord.MouseLeave += Button_MouseLeave;
            // 
            // btnEditRecord
            // 
            btnEditRecord.BackColor = Color.FromArgb(241, 196, 15);
            btnEditRecord.FlatAppearance.BorderSize = 0;
            btnEditRecord.FlatStyle = FlatStyle.Flat;
            btnEditRecord.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnEditRecord.ForeColor = Color.White;
            btnEditRecord.Location = new Point(25, 180);
            btnEditRecord.Name = "btnEditRecord";
            btnEditRecord.Size = new Size(200, 50);
            btnEditRecord.TabIndex = 3;
            btnEditRecord.Text = "✏️ Edit Record";
            btnEditRecord.UseVisualStyleBackColor = false;
            btnEditRecord.Click += btnEditRecord_Click;
            btnEditRecord.MouseEnter += Button_MouseEnter;
            btnEditRecord.MouseLeave += Button_MouseLeave;
            // 
            // btnDeleteRecord
            // 
            btnDeleteRecord.BackColor = Color.FromArgb(231, 76, 60);
            btnDeleteRecord.FlatAppearance.BorderSize = 0;
            btnDeleteRecord.FlatStyle = FlatStyle.Flat;
            btnDeleteRecord.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDeleteRecord.ForeColor = Color.White;
            btnDeleteRecord.Location = new Point(25, 250);
            btnDeleteRecord.Name = "btnDeleteRecord";
            btnDeleteRecord.Size = new Size(200, 50);
            btnDeleteRecord.TabIndex = 4;
            btnDeleteRecord.Text = "🗑️ Delete Record";
            btnDeleteRecord.UseVisualStyleBackColor = false;
            btnDeleteRecord.Click += btnDeleteRecord_Click;
            btnDeleteRecord.MouseEnter += Button_MouseEnter;
            btnDeleteRecord.MouseLeave += Button_MouseLeave;
            // 
            // btnPrintReport
            // 
            btnPrintReport.BackColor = Color.FromArgb(155, 89, 182);
            btnPrintReport.FlatAppearance.BorderSize = 0;
            btnPrintReport.FlatStyle = FlatStyle.Flat;
            btnPrintReport.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnPrintReport.ForeColor = Color.White;
            btnPrintReport.Location = new Point(25, 320);
            btnPrintReport.Name = "btnPrintReport";
            btnPrintReport.Size = new Size(200, 50);
            btnPrintReport.TabIndex = 5;
            btnPrintReport.Text = "🖨️ Print Report";
            btnPrintReport.UseVisualStyleBackColor = false;
            btnPrintReport.Click += btnPrintReport_Click;
            btnPrintReport.MouseEnter += Button_MouseEnter;
            btnPrintReport.MouseLeave += Button_MouseLeave;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(248, 249, 250);
            panelMain.Controls.Add(panelSidebar);
            panelMain.Controls.Add(panelContent);
            panelMain.Controls.Add(panelHeader);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1000, 650);
            panelMain.TabIndex = 6;
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.White;
            panelSidebar.Controls.Add(panelButtons);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 120);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(250, 530);
            panelSidebar.TabIndex = 7;
            panelSidebar.Paint += Panel_Paint;
            // 
            // panelButtons
            // 
            panelButtons.BackColor = Color.Transparent;
            panelButtons.Controls.Add(btnImportRecords);
            panelButtons.Controls.Add(btnAddRecord);
            panelButtons.Controls.Add(btnEditRecord);
            panelButtons.Controls.Add(btnDeleteRecord);
            panelButtons.Controls.Add(btnPrintReport);
            panelButtons.Dock = DockStyle.Fill;
            panelButtons.Location = new Point(0, 0);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(250, 530);
            panelButtons.TabIndex = 7;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.FromArgb(248, 249, 250);
            panelContent.Controls.Add(pictureBox1);
            panelContent.Controls.Add(lblWelcome);
            panelContent.Controls.Add(lblStats);
            panelContent.Controls.Add(panelCard1);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 120);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1000, 530);
            panelContent.TabIndex = 8;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(345, 40);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(543, 518);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(44, 62, 80);
            lblWelcome.Location = new Point(438, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(318, 37);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome to Dashboard";
            // 
            // lblStats
            // 
            lblStats.AutoSize = true;
            lblStats.Font = new Font("Segoe UI", 12F);
            lblStats.ForeColor = Color.FromArgb(127, 140, 141);
            lblStats.Location = new Point(42, 75);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(183, 21);
            lblStats.TabIndex = 1;
            lblStats.Text = "Overview of your system";
            // 
            // panelCard1
            // 
            panelCard1.BackColor = Color.White;
            panelCard1.Controls.Add(lblCard1Title);
            panelCard1.Controls.Add(lblCard1Value);
            panelCard1.Location = new Point(40, 120);
            panelCard1.Name = "panelCard1";
            panelCard1.Size = new Size(200, 120);
            panelCard1.TabIndex = 2;
            panelCard1.Paint += Card_Paint;
            // 
            // lblCard1Title
            // 
            lblCard1Title.AutoSize = true;
            lblCard1Title.Font = new Font("Segoe UI", 10F);
            lblCard1Title.ForeColor = Color.FromArgb(127, 140, 141);
            lblCard1Title.Location = new Point(20, 20);
            lblCard1Title.Name = "lblCard1Title";
            lblCard1Title.Size = new Size(96, 19);
            lblCard1Title.TabIndex = 0;
            lblCard1Title.Text = "Total Students";
            // 
            // lblCard1Value
            // 
            lblCard1Value.AutoSize = true;
            lblCard1Value.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblCard1Value.ForeColor = Color.FromArgb(52, 152, 219);
            lblCard1Value.Location = new Point(20, 50);
            lblCard1Value.Name = "lblCard1Value";
            lblCard1Value.Size = new Size(74, 45);
            lblCard1Value.TabIndex = 1;
            lblCard1Value.Text = "150";
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(44, 62, 80);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1000, 120);
            panelHeader.TabIndex = 6;
            panelHeader.Paint += Panel_Paint;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1000, 650);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Grade Management System";
            panelMain.ResumeLayout(false);
            panelSidebar.ResumeLayout(false);
            panelButtons.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelCard1.ResumeLayout(false);
            panelCard1.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }

        // Add these methods to your Form1.cs code-behind for enhanced visual effects
        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = ControlPaint.Light(btn.BackColor, 0.1f);
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            // Reset to original colors
            if (btn == btnImportRecords) btn.BackColor = Color.FromArgb(52, 152, 219);
            else if (btn == btnAddRecord) btn.BackColor = Color.FromArgb(46, 204, 113);
            else if (btn == btnEditRecord) btn.BackColor = Color.FromArgb(241, 196, 15);
            else if (btn == btnDeleteRecord) btn.BackColor = Color.FromArgb(231, 76, 60);
            else if (btn == btnPrintReport) btn.BackColor = Color.FromArgb(155, 89, 182);
           
        }

        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == panelHeader)
            {
                // Add subtle gradient effect
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    panel.ClientRectangle,
                    Color.FromArgb(44, 62, 80),
                    Color.FromArgb(52, 73, 94),
                    45F))
                {
                    e.Graphics.FillRectangle(brush, panel.ClientRectangle);
                }
            }
            else if (panel == panelSidebar)
            {
                // Add shadow effect
                using (var pen = new Pen(Color.FromArgb(230, 230, 230), 1))
                {
                    e.Graphics.DrawLine(pen, panel.Width - 1, 0, panel.Width - 1, panel.Height);
                }
            }
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Panel card = sender as Panel;
            // Add rounded corners and shadow effect
            using (var pen = new Pen(Color.FromArgb(240, 240, 240), 1))
            {
                Rectangle rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnImportRecords;
        private System.Windows.Forms.Button btnAddRecord;
        private System.Windows.Forms.Button btnEditRecord;
        private System.Windows.Forms.Button btnDeleteRecord;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Panel panelCard1;
        private System.Windows.Forms.Label lblCard1Title;
        private System.Windows.Forms.Label lblCard1Value;
        private PictureBox pictureBox1;
    }
}