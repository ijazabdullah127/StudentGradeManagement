using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace StudentGradeManagement
{
    public partial class DeleteRecordForm : Form
    {
        private string connectionString = "Server=DEADSEC;Database=StudentGradeDB;Trusted_Connection=true; TrustServerCertificate=true";
      
        public DeleteRecordForm()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentId.Text))
            {
                MessageBox.Show("Please enter a Student ID.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadStudentRecords();
        }

        private void LoadStudentRecords()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT StudentID, CoursePrefix, CourseNum, Grade, Year, Semester 
                                   FROM StudentGrades 
                                   WHERE StudentID = @StudentID 
                                   ORDER BY Year DESC, Semester";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentID", txtStudentId.Text);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        dgvRecords.DataSource = dt;
                        dgvRecords.Columns["StudentID"].HeaderText = "Student ID";
                        dgvRecords.Columns["CoursePrefix"].HeaderText = "Course Prefix";
                        dgvRecords.Columns["CourseNum"].HeaderText = "Course Number";
                        dgvRecords.Columns["Grade"].HeaderText = "Grade";
                        dgvRecords.Columns["Year"].HeaderText = "Year";
                        dgvRecords.Columns["Semester"].HeaderText = "Semester";
                    }
                    else
                    {
                        dgvRecords.DataSource = null;
                        MessageBox.Show("No records found for this student.", "No Records",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading records: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dgvRecords.SelectedRows[0];

            string studentId = selectedRow.Cells["StudentID"].Value.ToString();
            string coursePrefix = selectedRow.Cells["CoursePrefix"].Value.ToString();
            string courseNum = selectedRow.Cells["CourseNum"].Value.ToString();
            string grade = selectedRow.Cells["Grade"].Value.ToString();
            int year = Convert.ToInt32(selectedRow.Cells["Year"].Value);
            string semester = selectedRow.Cells["Semester"].Value.ToString();

            string confirmMessage = $"Are you sure you want to delete this record?\n\n" +
                                  $"Student ID: {studentId}\n" +
                                  $"Course: {coursePrefix} {courseNum}\n" +
                                  $"Grade: {grade}\n" +
                                  $"Year: {year}\n" +
                                  $"Semester: {semester}";

            DialogResult result = MessageBox.Show(confirmMessage, "Confirm Deletion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                DeleteRecord(studentId, coursePrefix, courseNum, year, semester);
            }
        }

        private void DeleteRecord(string studentId, string coursePrefix, string courseNum, int year, string semester)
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
                    cmd.Parameters.AddWithValue("@StudentID", studentId);
                    cmd.Parameters.AddWithValue("@CoursePrefix", coursePrefix);
                    cmd.Parameters.AddWithValue("@CourseNum", courseNum);
                    cmd.Parameters.AddWithValue("@Year", year);
                    cmd.Parameters.AddWithValue("@Semester", semester);

                    cmd.ExecuteNonQuery();

                    // Update GPA
                    UpdateStudentGPA(conn, studentId);

                    MessageBox.Show("Record deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);


                    GPACalculator.UpdateStudentGPA(studentId, conn);
                    LoadStudentRecords();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting record: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStudentGPA(SqlConnection conn, string studentId)
        {
            decimal newGPA = Form1.CalculateGPA(studentId, conn);

            string updateGPAQuery = @"UPDATE StudentInfo SET OverallGPA = @GPA WHERE StudentID = @StudentID";
            SqlCommand cmd = new SqlCommand(updateGPAQuery, conn);
            cmd.Parameters.AddWithValue("@GPA", newGPA);
            cmd.Parameters.AddWithValue("@StudentID", studentId);
            cmd.ExecuteNonQuery();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}