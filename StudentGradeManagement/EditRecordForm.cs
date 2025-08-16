using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace StudentGradeManagement
{
    public partial class EditRecordForm : Form
    {
        private string connectionString = "Server=DEADSEC;Database=StudentGradeDB;Trusted_Connection=true; TrustServerCertificate=true";
   
      
        private bool recordFound = false;

        public EditRecordForm()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (ValidateSearchInput())
            {
                SearchForRecord();
            }
        }

        private bool ValidateSearchInput()
        {
            if (string.IsNullOrWhiteSpace(txtStudentId.Text) ||
                string.IsNullOrWhiteSpace(txtCoursePrefix.Text) ||
                string.IsNullOrWhiteSpace(txtCourseNumber.Text) ||
                string.IsNullOrWhiteSpace(txtYear.Text) ||
                string.IsNullOrWhiteSpace(txtSemester.Text))
            {
                MessageBox.Show("Please fill in all search fields.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtYear.Text, out int year) || year < 1900 || year > 2100)
            {
                MessageBox.Show("Please enter a valid year.", "Invalid Year",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void SearchForRecord()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT Grade FROM StudentGrades 
                                   WHERE StudentID = @StudentID AND CoursePrefix = @CoursePrefix 
                                   AND CourseNum = @CourseNum AND Year = @Year AND Semester = @Semester";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentID", txtStudentId.Text);
                    cmd.Parameters.AddWithValue("@CoursePrefix", txtCoursePrefix.Text);
                    cmd.Parameters.AddWithValue("@CourseNum", txtCourseNumber.Text);
                    cmd.Parameters.AddWithValue("@Year", int.Parse(txtYear.Text));
                    cmd.Parameters.AddWithValue("@Semester", txtSemester.Text);

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        lblCurrentGradeValue.Text = result.ToString();
                        txtNewGrade.Text = result.ToString();
                        panelEdit.Visible = true;
                        panelButtons.Visible = true;
                        recordFound = true;
                        this.Height = 550;
                    }
                    else
                    {
                        DialogResult dialogResult = MessageBox.Show(
                            "Record not found. Would you like to add a new record?",
                            "Record Not Found",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (dialogResult == DialogResult.Yes)
                        {
                            AddRecordForm addForm = new AddRecordForm();
                            this.Hide();
                            addForm.ShowDialog();
                            this.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching for record: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateGrade())
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"UPDATE StudentGrades SET Grade = @Grade 
                                   WHERE StudentID = @StudentID AND CoursePrefix = @CoursePrefix 
                                   AND CourseNum = @CourseNum AND Year = @Year AND Semester = @Semester";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Grade", txtNewGrade.Text.ToUpper());
                    cmd.Parameters.AddWithValue("@StudentID", txtStudentId.Text);
                    cmd.Parameters.AddWithValue("@CoursePrefix", txtCoursePrefix.Text);
                    cmd.Parameters.AddWithValue("@CourseNum", txtCourseNumber.Text);
                    cmd.Parameters.AddWithValue("@Year", int.Parse(txtYear.Text));
                    cmd.Parameters.AddWithValue("@Semester", txtSemester.Text);

                    cmd.ExecuteNonQuery();
                    GPACalculator.UpdateStudentGPA(txtStudentId.Text, conn);
                    // Update GPA
                    UpdateStudentGPA(conn);

                    MessageBox.Show("Grade updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating record: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this grade record?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        string query = @"DELETE FROM StudentGrades 
                                       WHERE StudentID = @StudentID AND CoursePrefix = @CoursePrefix 
                                       AND CourseNum = @CourseNum AND Year = @Year AND Semester = @Semester";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@StudentID", txtStudentId.Text);
                        cmd.Parameters.AddWithValue("@CoursePrefix", txtCoursePrefix.Text);
                        cmd.Parameters.AddWithValue("@CourseNum", txtCourseNumber.Text);
                        cmd.Parameters.AddWithValue("@Year", int.Parse(txtYear.Text));
                        cmd.Parameters.AddWithValue("@Semester", txtSemester.Text);

                        cmd.ExecuteNonQuery();

                        // Update GPA
                        UpdateStudentGPA(conn);

                        MessageBox.Show("Record deleted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting record: {ex.Message}", "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateGrade()
        {
            if (string.IsNullOrWhiteSpace(txtNewGrade.Text))
            {
                MessageBox.Show("Please enter a grade.", "Missing Grade",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string[] validGrades = { "A", "B", "C", "D", "F" };
            if (Array.IndexOf(validGrades, txtNewGrade.Text.ToUpper()) == -1)
            {
                MessageBox.Show("Grade must be A, B, C, D, or F.", "Invalid Grade",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private void btnDeleteRecord_Click(object sender, EventArgs e)
        {
            DeleteRecordForm deleteForm = new DeleteRecordForm();
            deleteForm.ShowDialog();
        }
        private void UpdateStudentGPA(SqlConnection conn)
        {
            decimal newGPA = Form1.CalculateGPA(txtStudentId.Text, conn);

            string updateGPAQuery = @"UPDATE StudentInfo SET OverallGPA = @GPA WHERE StudentID = @StudentID";
            SqlCommand cmd = new SqlCommand(updateGPAQuery, conn);
            cmd.Parameters.AddWithValue("@GPA", newGPA);
            cmd.Parameters.AddWithValue("@StudentID", txtStudentId.Text);
            cmd.ExecuteNonQuery();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}