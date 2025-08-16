using System;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace StudentGradeManagement
{
    public partial class AddRecordForm : Form
    {
        private string connectionString = "Server=DEADSEC;Database=StudentGradeDB;Trusted_Connection=true; TrustServerCertificate=true";
   
        public AddRecordForm()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        // Check if record already exists
                        if (RecordExists(conn))
                        {
                            DialogResult result = MessageBox.Show(
                                "The record is already in the database. Do you want to MODIFY the record?",
                                "Record Exists",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);

                            if (result == DialogResult.Yes)
                            {
                                UpdateRecord(conn);
                            }
                            else
                            {
                                return;
                            }
                        }
                        else
                        {
                            AddNewRecord(conn);
                        }

                        // Update GPA
                        UpdateStudentGPA(conn);

                        MessageBox.Show("New grade has been added successfully.",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtStudentId.Text) ||
                string.IsNullOrWhiteSpace(txtCoursePrefix.Text) ||
                string.IsNullOrWhiteSpace(txtCourseNumber.Text) ||
                string.IsNullOrWhiteSpace(txtGrade.Text) ||
                string.IsNullOrWhiteSpace(txtYear.Text) ||
                string.IsNullOrWhiteSpace(txtSemester.Text))
            {
                MessageBox.Show("There are some data missing in the form.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string[] validGrades = { "A", "B", "C", "D", "F" };
            if (Array.IndexOf(validGrades, txtGrade.Text.ToUpper()) == -1)
            {
                MessageBox.Show("Grade must be A, B, C, D, or F.",
                    "Invalid Grade", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtYear.Text, out int year) || year < 1900 || year > 2100)
            {
                MessageBox.Show("Please enter a valid year.",
                    "Invalid Year", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool RecordExists(SqlConnection conn)
        {
            string query = @"SELECT COUNT(*) FROM StudentGrades 
                           WHERE StudentID = @StudentID AND CoursePrefix = @CoursePrefix 
                           AND CourseNum = @CourseNum AND Year = @Year AND Semester = @Semester";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@StudentID", txtStudentId.Text);
            cmd.Parameters.AddWithValue("@CoursePrefix", txtCoursePrefix.Text);
            cmd.Parameters.AddWithValue("@CourseNum", txtCourseNumber.Text);
            cmd.Parameters.AddWithValue("@Year", int.Parse(txtYear.Text));
            cmd.Parameters.AddWithValue("@Semester", txtSemester.Text);

            return (int)cmd.ExecuteScalar() > 0;
        }

        private void UpdateRecord(SqlConnection conn)
        {
            string query = @"UPDATE StudentGrades SET Grade = @Grade 
                           WHERE StudentID = @StudentID AND CoursePrefix = @CoursePrefix 
                           AND CourseNum = @CourseNum AND Year = @Year AND Semester = @Semester";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Grade", txtGrade.Text.ToUpper());
            cmd.Parameters.AddWithValue("@StudentID", txtStudentId.Text);
            cmd.Parameters.AddWithValue("@CoursePrefix", txtCoursePrefix.Text);
            cmd.Parameters.AddWithValue("@CourseNum", txtCourseNumber.Text);
            cmd.Parameters.AddWithValue("@Year", int.Parse(txtYear.Text));
            cmd.Parameters.AddWithValue("@Semester", txtSemester.Text);

            cmd.ExecuteNonQuery();
        }

        private void AddNewRecord(SqlConnection conn)
        {
            // First, check if student exists in StudentInfo table
            string checkStudentQuery = "SELECT COUNT(*) FROM StudentInfo WHERE StudentID = @StudentID";
            SqlCommand checkCmd = new SqlCommand(checkStudentQuery, conn);
            checkCmd.Parameters.AddWithValue("@StudentID", txtStudentId.Text);

            int studentExists = (int)checkCmd.ExecuteScalar();

            // If student doesn't exist, prompt for student name and create student record
            if (studentExists == 0)
            {
                string studentName = Microsoft.VisualBasic.Interaction.InputBox(
                    "Student not found in database. Please enter the student's name:",
                    "New Student",
                    "");

                if (string.IsNullOrWhiteSpace(studentName))
                {
                    MessageBox.Show("Student name is required to create a new student record.",
                        "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Insert new student into StudentInfo table
                string insertStudentQuery = @"INSERT INTO StudentInfo (StudentID, Name, OverallGPA) 
                                     VALUES (@StudentID, @Name, 0.00)";
                SqlCommand insertStudentCmd = new SqlCommand(insertStudentQuery, conn);
                insertStudentCmd.Parameters.AddWithValue("@StudentID", txtStudentId.Text);
                insertStudentCmd.Parameters.AddWithValue("@Name", studentName);
                insertStudentCmd.ExecuteNonQuery();
            }

            // Now insert the grade record
            string query = @"INSERT INTO StudentGrades (StudentID, CoursePrefix, CourseNum, Grade, Year, Semester)
                   VALUES (@StudentID, @CoursePrefix, @CourseNum, @Grade, @Year, @Semester)";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@StudentID", txtStudentId.Text);
            cmd.Parameters.AddWithValue("@CoursePrefix", txtCoursePrefix.Text);
            cmd.Parameters.AddWithValue("@CourseNum", txtCourseNumber.Text);
            cmd.Parameters.AddWithValue("@Grade", txtGrade.Text.ToUpper());
            cmd.Parameters.AddWithValue("@Year", int.Parse(txtYear.Text));
            cmd.Parameters.AddWithValue("@Semester", txtSemester.Text);

            cmd.ExecuteNonQuery();
            GPACalculator.UpdateStudentGPA(txtStudentId.Text, conn);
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