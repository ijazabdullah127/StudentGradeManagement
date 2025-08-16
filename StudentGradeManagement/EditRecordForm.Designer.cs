namespace StudentGradeManagement
{
    partial class EditRecordForm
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
            lblSearchSection = new Label();
            lblStudentId = new Label();
            lblCoursePrefix = new Label();
            lblCourseNumber = new Label();
            lblYear = new Label();
            lblSemester = new Label();
            txtStudentId = new TextBox();
            txtCoursePrefix = new TextBox();
            txtCourseNumber = new TextBox();
            txtYear = new TextBox();
            txtSemester = new TextBox();
            btnSearch = new Button();
            lblCurrentGrade = new Label();
            lblCurrentGradeValue = new Label();
            lblNewGrade = new Label();
            txtNewGrade = new TextBox();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnCancel = new Button();
            panelMain = new Panel();
            panelSearch = new Panel();
            panelEdit = new Panel();
            panelButtons = new Panel();
            panelMain.SuspendLayout();
            panelSearch.SuspendLayout();
            panelEdit.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location = new Point(175, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(201, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Edit Grade Record";
            // 
            // lblSearchSection
            // 
            lblSearchSection.AutoSize = true;
            lblSearchSection.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSearchSection.ForeColor = Color.FromArgb(44, 62, 80);
            lblSearchSection.Location = new Point(18, 19);
            lblSearchSection.Name = "lblSearchSection";
            lblSearchSection.Size = new Size(144, 21);
            lblSearchSection.TabIndex = 1;
            lblSearchSection.Text = "Search for Record";
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.Font = new Font("Segoe UI", 10F);
            lblStudentId.Location = new Point(18, 56);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(78, 19);
            lblStudentId.TabIndex = 2;
            lblStudentId.Text = "Student ID:";
            // 
            // lblCoursePrefix
            // 
            lblCoursePrefix.AutoSize = true;
            lblCoursePrefix.Font = new Font("Segoe UI", 10F);
            lblCoursePrefix.Location = new Point(18, 94);
            lblCoursePrefix.Name = "lblCoursePrefix";
            lblCoursePrefix.Size = new Size(92, 19);
            lblCoursePrefix.TabIndex = 3;
            lblCoursePrefix.Text = "Course Prefix:";
            // 
            // lblCourseNumber
            // 
            lblCourseNumber.AutoSize = true;
            lblCourseNumber.Font = new Font("Segoe UI", 10F);
            lblCourseNumber.Location = new Point(17, 131);
            lblCourseNumber.Name = "lblCourseNumber";
            lblCourseNumber.Size = new Size(109, 19);
            lblCourseNumber.TabIndex = 4;
            lblCourseNumber.Text = "Course Number:";
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Font = new Font("Segoe UI", 10F);
            lblYear.Location = new Point(280, 56);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(38, 19);
            lblYear.TabIndex = 5;
            lblYear.Text = "Year:";
            // 
            // lblSemester
            // 
            lblSemester.AutoSize = true;
            lblSemester.Font = new Font("Segoe UI", 10F);
            lblSemester.Location = new Point(280, 94);
            lblSemester.Name = "lblSemester";
            lblSemester.Size = new Size(68, 19);
            lblSemester.TabIndex = 6;
            lblSemester.Text = "Semester:";
            // 
            // txtStudentId
            // 
            txtStudentId.Font = new Font("Segoe UI", 10F);
            txtStudentId.Location = new Point(127, 53);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(132, 25);
            txtStudentId.TabIndex = 7;
            // 
            // txtCoursePrefix
            // 
            txtCoursePrefix.Font = new Font("Segoe UI", 10F);
            txtCoursePrefix.Location = new Point(128, 91);
            txtCoursePrefix.Name = "txtCoursePrefix";
            txtCoursePrefix.Size = new Size(132, 25);
            txtCoursePrefix.TabIndex = 8;
            // 
            // txtCourseNumber
            // 
            txtCourseNumber.Font = new Font("Segoe UI", 10F);
            txtCourseNumber.Location = new Point(125, 128);
            txtCourseNumber.Name = "txtCourseNumber";
            txtCourseNumber.Size = new Size(137, 25);
            txtCourseNumber.TabIndex = 9;
            // 
            // txtYear
            // 
            txtYear.Font = new Font("Segoe UI", 10F);
            txtYear.Location = new Point(350, 53);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(88, 25);
            txtYear.TabIndex = 10;
            // 
            // txtSemester
            // 
            txtSemester.Font = new Font("Segoe UI", 10F);
            txtSemester.Location = new Point(350, 91);
            txtSemester.Name = "txtSemester";
            txtSemester.Size = new Size(88, 25);
            txtSemester.TabIndex = 11;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(52, 152, 219);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(350, 127);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(88, 33);
            btnSearch.TabIndex = 12;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblCurrentGrade
            // 
            lblCurrentGrade.AutoSize = true;
            lblCurrentGrade.Font = new Font("Segoe UI", 10F);
            lblCurrentGrade.Location = new Point(18, 28);
            lblCurrentGrade.Name = "lblCurrentGrade";
            lblCurrentGrade.Size = new Size(100, 19);
            lblCurrentGrade.TabIndex = 13;
            lblCurrentGrade.Text = "Current Grade:";
            // 
            // lblCurrentGradeValue
            // 
            lblCurrentGradeValue.AutoSize = true;
            lblCurrentGradeValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCurrentGradeValue.ForeColor = Color.FromArgb(44, 62, 80);
            lblCurrentGradeValue.Location = new Point(122, 28);
            lblCurrentGradeValue.Name = "lblCurrentGradeValue";
            lblCurrentGradeValue.Size = new Size(15, 19);
            lblCurrentGradeValue.TabIndex = 14;
            lblCurrentGradeValue.Text = "-";
            // 
            // lblNewGrade
            // 
            lblNewGrade.AutoSize = true;
            lblNewGrade.Font = new Font("Segoe UI", 10F);
            lblNewGrade.Location = new Point(18, 66);
            lblNewGrade.Name = "lblNewGrade";
            lblNewGrade.Size = new Size(80, 19);
            lblNewGrade.TabIndex = 15;
            lblNewGrade.Text = "New Grade:";
            // 
            // txtNewGrade
            // 
            txtNewGrade.Font = new Font("Segoe UI", 10F);
            txtNewGrade.Location = new Point(122, 63);
            txtNewGrade.Name = "txtNewGrade";
            txtNewGrade.Size = new Size(88, 25);
            txtNewGrade.TabIndex = 16;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(46, 204, 113);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(153, 19);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(88, 33);
            btnUpdate.TabIndex = 17;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(266, 19);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(88, 33);
            btnDelete.TabIndex = 18;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(149, 165, 166);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(459, 475);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(88, 33);
            btnCancel.TabIndex = 19;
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
            panelMain.Controls.Add(panelEdit);
            panelMain.Controls.Add(panelButtons);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(568, 520);
            panelMain.TabIndex = 20;
            // 
            // panelSearch
            // 
            panelSearch.BackColor = Color.White;
            panelSearch.Controls.Add(lblSearchSection);
            panelSearch.Controls.Add(lblStudentId);
            panelSearch.Controls.Add(lblCoursePrefix);
            panelSearch.Controls.Add(lblCourseNumber);
            panelSearch.Controls.Add(lblYear);
            panelSearch.Controls.Add(lblSemester);
            panelSearch.Controls.Add(txtStudentId);
            panelSearch.Controls.Add(txtCoursePrefix);
            panelSearch.Controls.Add(txtCourseNumber);
            panelSearch.Controls.Add(txtYear);
            panelSearch.Controls.Add(txtSemester);
            panelSearch.Controls.Add(btnSearch);
            panelSearch.Location = new Point(22, 66);
            panelSearch.Name = "panelSearch";
            panelSearch.Size = new Size(525, 188);
            panelSearch.TabIndex = 21;
            // 
            // panelEdit
            // 
            panelEdit.BackColor = Color.White;
            panelEdit.Controls.Add(lblCurrentGrade);
            panelEdit.Controls.Add(lblCurrentGradeValue);
            panelEdit.Controls.Add(lblNewGrade);
            panelEdit.Controls.Add(txtNewGrade);
            panelEdit.Location = new Point(22, 272);
            panelEdit.Name = "panelEdit";
            panelEdit.Size = new Size(525, 112);
            panelEdit.TabIndex = 22;
            panelEdit.Visible = false;
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnUpdate);
            panelButtons.Controls.Add(btnDelete);
            panelButtons.Location = new Point(22, 394);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(525, 70);
            panelButtons.TabIndex = 23;
            panelButtons.Visible = false;
            // 
            // EditRecordForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(568, 520);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EditRecordForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit Grade Record";
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            panelEdit.ResumeLayout(false);
            panelEdit.PerformLayout();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSearchSection;
        private System.Windows.Forms.Label lblStudentId;
        private System.Windows.Forms.Label lblCoursePrefix;
        private System.Windows.Forms.Label lblCourseNumber;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Label lblSemester;
        private System.Windows.Forms.TextBox txtStudentId;
        private System.Windows.Forms.TextBox txtCoursePrefix;
        private System.Windows.Forms.TextBox txtCourseNumber;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.TextBox txtSemester;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblCurrentGrade;
        private System.Windows.Forms.Label lblCurrentGradeValue;
        private System.Windows.Forms.Label lblNewGrade;
        private System.Windows.Forms.TextBox txtNewGrade;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.Panel panelEdit;
        private System.Windows.Forms.Panel panelButtons;
    }
}