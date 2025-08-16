namespace StudentGradeManagement
{
    partial class AddRecordForm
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
            lblCoursePrefix = new Label();
            lblCourseNumber = new Label();
            lblGrade = new Label();
            lblYear = new Label();
            lblSemester = new Label();
            txtStudentId = new TextBox();
            txtCoursePrefix = new TextBox();
            txtCourseNumber = new TextBox();
            txtGrade = new TextBox();
            txtYear = new TextBox();
            txtSemester = new TextBox();
            btnSubmit = new Button();
            btnCancel = new Button();
            panelMain = new Panel();
            panelButtons = new Panel();
            panelForm = new Panel();
            panelMain.SuspendLayout();
            panelButtons.SuspendLayout();
            panelForm.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location = new Point(175, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(266, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "New Grade Record Form";
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.Font = new Font("Segoe UI", 10F);
            lblStudentId.Location = new Point(88, 84);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(78, 19);
            lblStudentId.TabIndex = 1;
            lblStudentId.Text = "Student ID:";
            // 
            // lblCoursePrefix
            // 
            lblCoursePrefix.AutoSize = true;
            lblCoursePrefix.Font = new Font("Segoe UI", 10F);
            lblCoursePrefix.Location = new Point(88, 122);
            lblCoursePrefix.Name = "lblCoursePrefix";
            lblCoursePrefix.Size = new Size(92, 19);
            lblCoursePrefix.TabIndex = 2;
            lblCoursePrefix.Text = "Course Prefix:";
            // 
            // lblCourseNumber
            // 
            lblCourseNumber.AutoSize = true;
            lblCourseNumber.Font = new Font("Segoe UI", 10F);
            lblCourseNumber.Location = new Point(88, 159);
            lblCourseNumber.Name = "lblCourseNumber";
            lblCourseNumber.Size = new Size(109, 19);
            lblCourseNumber.TabIndex = 3;
            lblCourseNumber.Text = "Course Number:";
            // 
            // lblGrade
            // 
            lblGrade.AutoSize = true;
            lblGrade.Font = new Font("Segoe UI", 10F);
            lblGrade.Location = new Point(88, 197);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(49, 19);
            lblGrade.TabIndex = 4;
            lblGrade.Text = "Grade:";
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Font = new Font("Segoe UI", 10F);
            lblYear.Location = new Point(88, 234);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(38, 19);
            lblYear.TabIndex = 5;
            lblYear.Text = "Year:";
            // 
            // lblSemester
            // 
            lblSemester.AutoSize = true;
            lblSemester.Font = new Font("Segoe UI", 10F);
            lblSemester.Location = new Point(88, 272);
            lblSemester.Name = "lblSemester";
            lblSemester.Size = new Size(68, 19);
            lblSemester.TabIndex = 6;
            lblSemester.Text = "Semester:";
            // 
            // txtStudentId
            // 
            txtStudentId.Font = new Font("Segoe UI", 10F);
            txtStudentId.Location = new Point(219, 82);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(176, 25);
            txtStudentId.TabIndex = 7;
            // 
            // txtCoursePrefix
            // 
            txtCoursePrefix.Font = new Font("Segoe UI", 10F);
            txtCoursePrefix.Location = new Point(219, 119);
            txtCoursePrefix.Name = "txtCoursePrefix";
            txtCoursePrefix.Size = new Size(176, 25);
            txtCoursePrefix.TabIndex = 8;
            // 
            // txtCourseNumber
            // 
            txtCourseNumber.Font = new Font("Segoe UI", 10F);
            txtCourseNumber.Location = new Point(219, 157);
            txtCourseNumber.Name = "txtCourseNumber";
            txtCourseNumber.Size = new Size(176, 25);
            txtCourseNumber.TabIndex = 9;
            // 
            // txtGrade
            // 
            txtGrade.Font = new Font("Segoe UI", 10F);
            txtGrade.Location = new Point(219, 194);
            txtGrade.Name = "txtGrade";
            txtGrade.Size = new Size(176, 25);
            txtGrade.TabIndex = 10;
            // 
            // txtYear
            // 
            txtYear.Font = new Font("Segoe UI", 10F);
            txtYear.Location = new Point(219, 232);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(176, 25);
            txtYear.TabIndex = 11;
            // 
            // txtSemester
            // 
            txtSemester.Font = new Font("Segoe UI", 10F);
            txtSemester.Location = new Point(219, 269);
            txtSemester.Name = "txtSemester";
            txtSemester.Size = new Size(176, 25);
            txtSemester.TabIndex = 12;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(46, 204, 113);
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(306, 19);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(88, 33);
            btnSubmit.TabIndex = 13;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(149, 165, 166);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(175, 19);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(88, 33);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(236, 240, 241);
            panelMain.Controls.Add(panelButtons);
            panelMain.Controls.Add(panelForm);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(569, 422);
            panelMain.TabIndex = 15;
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnCancel);
            panelButtons.Controls.Add(btnSubmit);
            panelButtons.Location = new Point(22, 352);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(525, 70);
            panelButtons.TabIndex = 17;
            // 
            // panelForm
            // 
            panelForm.BackColor = Color.White;
            panelForm.Controls.Add(lblTitle);
            panelForm.Controls.Add(lblStudentId);
            panelForm.Controls.Add(lblCoursePrefix);
            panelForm.Controls.Add(lblCourseNumber);
            panelForm.Controls.Add(lblGrade);
            panelForm.Controls.Add(lblYear);
            panelForm.Controls.Add(lblSemester);
            panelForm.Controls.Add(txtStudentId);
            panelForm.Controls.Add(txtCoursePrefix);
            panelForm.Controls.Add(txtCourseNumber);
            panelForm.Controls.Add(txtGrade);
            panelForm.Controls.Add(txtYear);
            panelForm.Controls.Add(txtSemester);
            panelForm.Location = new Point(22, 23);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(525, 319);
            panelForm.TabIndex = 16;
            // 
            // AddRecordForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(569, 422);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddRecordForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add New Grade Record";
            panelMain.ResumeLayout(false);
            panelButtons.ResumeLayout(false);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStudentId;
        private System.Windows.Forms.Label lblCoursePrefix;
        private System.Windows.Forms.Label lblCourseNumber;
        private System.Windows.Forms.Label lblGrade;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Label lblSemester;
        private System.Windows.Forms.TextBox txtStudentId;
        private System.Windows.Forms.TextBox txtCoursePrefix;
        private System.Windows.Forms.TextBox txtCourseNumber;
        private System.Windows.Forms.TextBox txtGrade;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.TextBox txtSemester;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Panel panelButtons;
    }
}