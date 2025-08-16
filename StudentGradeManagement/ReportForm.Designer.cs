namespace StudentGradeManagement
{
    partial class ReportForm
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
            lblTitle = new Label();
            lblStudentId = new Label();
            txtStudentId = new TextBox();
            btnGenerateReport = new Button();
            panelReport = new Panel();
            lblStudentName = new Label();
            lblStudentIdValue = new Label();
            lblGPA = new Label();
            dgvGrades = new DataGridView();
            btnPrint = new Button();
            btnExportPDF = new Button();
            btnCancel = new Button();
            panelMain = new Panel();
            panelSearch = new Panel();
            panelButtons = new Panel();
            panelReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGrades).BeginInit();
            panelMain.SuspendLayout();
            panelSearch.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location = new Point(262, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(226, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Student Report Card";
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.Font = new Font("Segoe UI", 10F);
            lblStudentId.Location = new Point(44, 28);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(78, 19);
            lblStudentId.TabIndex = 1;
            lblStudentId.Text = "Student ID:";
            // 
            // txtStudentId
            // 
            txtStudentId.Font = new Font("Segoe UI", 10F);
            txtStudentId.Location = new Point(131, 25);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(176, 25);
            txtStudentId.TabIndex = 2;
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.BackColor = Color.FromArgb(52, 152, 219);
            btnGenerateReport.FlatAppearance.BorderSize = 0;
            btnGenerateReport.FlatStyle = FlatStyle.Flat;
            btnGenerateReport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGenerateReport.ForeColor = Color.White;
            btnGenerateReport.Location = new Point(332, 23);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(114, 28);
            btnGenerateReport.TabIndex = 3;
            btnGenerateReport.Text = "Generate Report";
            btnGenerateReport.UseVisualStyleBackColor = false;
            btnGenerateReport.Click += btnGenerateReport_Click;
            // 
            // panelReport
            // 
            panelReport.BackColor = Color.White;
            panelReport.Controls.Add(lblStudentName);
            panelReport.Controls.Add(lblStudentIdValue);
            panelReport.Controls.Add(lblGPA);
            panelReport.Controls.Add(dgvGrades);
            panelReport.Location = new Point(22, 150);
            panelReport.Name = "panelReport";
            panelReport.Size = new Size(656, 375);
            panelReport.TabIndex = 4;
            panelReport.Visible = false;
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblStudentName.ForeColor = Color.FromArgb(44, 62, 80);
            lblStudentName.Location = new Point(18, 19);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(140, 25);
            lblStudentName.TabIndex = 5;
            lblStudentName.Text = "Student Name";
            // 
            // lblStudentIdValue
            // 
            lblStudentIdValue.AutoSize = true;
            lblStudentIdValue.Font = new Font("Segoe UI", 10F);
            lblStudentIdValue.Location = new Point(18, 52);
            lblStudentIdValue.Name = "lblStudentIdValue";
            lblStudentIdValue.Size = new Size(78, 19);
            lblStudentIdValue.TabIndex = 6;
            lblStudentIdValue.Text = "Student ID:";
            // 
            // lblGPA
            // 
            lblGPA.AutoSize = true;
            lblGPA.Font = new Font("Segoe UI", 10F);
            lblGPA.Location = new Point(18, 80);
            lblGPA.Name = "lblGPA";
            lblGPA.Size = new Size(85, 19);
            lblGPA.TabIndex = 7;
            lblGPA.Text = "Overall GPA:";
            // 
            // dgvGrades
            // 
            dgvGrades.AllowUserToAddRows = false;
            dgvGrades.AllowUserToDeleteRows = false;
            dgvGrades.BackgroundColor = Color.White;
            dgvGrades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGrades.Location = new Point(18, 112);
            dgvGrades.Name = "dgvGrades";
            dgvGrades.ReadOnly = true;
            dgvGrades.Size = new Size(621, 244);
            dgvGrades.TabIndex = 8;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.FromArgb(46, 204, 113);
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(219, 19);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(88, 33);
            btnPrint.TabIndex = 9;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnExportPDF
            // 
            btnExportPDF.BackColor = Color.FromArgb(155, 89, 182);
            btnExportPDF.FlatAppearance.BorderSize = 0;
            btnExportPDF.FlatStyle = FlatStyle.Flat;
            btnExportPDF.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExportPDF.ForeColor = Color.White;
            btnExportPDF.Location = new Point(378, 19);
            btnExportPDF.Name = "btnExportPDF";
            btnExportPDF.Size = new Size(88, 33);
            btnExportPDF.TabIndex = 10;
            btnExportPDF.Text = "Export PDF";
            btnExportPDF.UseVisualStyleBackColor = false;
            btnExportPDF.Click += btnExportPDF_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(149, 165, 166);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(590, 618);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(88, 33);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(236, 240, 241);
            panelMain.Controls.Add(lblTitle);
            panelMain.Controls.Add(panelSearch);
            panelMain.Controls.Add(btnCancel);
            panelMain.Controls.Add(panelReport);
            panelMain.Controls.Add(panelButtons);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(695, 663);
            panelMain.TabIndex = 12;
            // 
            // panelSearch
            // 
            panelSearch.BackColor = Color.White;
            panelSearch.Controls.Add(lblStudentId);
            panelSearch.Controls.Add(txtStudentId);
            panelSearch.Controls.Add(btnGenerateReport);
            panelSearch.Location = new Point(22, 66);
            panelSearch.Name = "panelSearch";
            panelSearch.Size = new Size(656, 75);
            panelSearch.TabIndex = 13;
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnPrint);
            panelButtons.Controls.Add(btnExportPDF);
            panelButtons.Location = new Point(22, 534);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(656, 70);
            panelButtons.TabIndex = 14;
            panelButtons.Visible = false;
            // 
            // ReportForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(695, 663);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ReportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Student Report Card";
            panelReport.ResumeLayout(false);
            panelReport.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGrades).EndInit();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStudentId;
        private System.Windows.Forms.TextBox txtStudentId;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.Panel panelReport;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.Label lblStudentIdValue;
        private System.Windows.Forms.Label lblGPA;
        private System.Windows.Forms.DataGridView dgvGrades;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnExportPDF;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.Panel panelButtons;
    }
}