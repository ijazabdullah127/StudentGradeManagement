using System;
using Microsoft.Data.SqlClient;

namespace StudentGradeManagement
{
    public static class GPACalculator
    {
        private static string connectionString = "Server=DEADSEC;Database=StudentGradeDB;Trusted_Connection=true; TrustServerCertificate=true";

        /// <summary>
        /// Calculates GPA for a specific student
        /// </summary>
        /// <param name="studentId">Student ID</param>
        /// <param name="conn">Optional existing connection</param>
        /// <returns>Calculated GPA</returns>
        public static decimal CalculateGPA(string studentId, SqlConnection conn = null)
        {
            bool shouldCloseConnection = false;

            try
            {
                // Use existing connection or create new one
                if (conn == null)
                {
                    conn = new SqlConnection(connectionString);
                    conn.Open();
                    shouldCloseConnection = true;
                }

                string query = @"
                    SELECT sg.Grade, cch.Hours 
                    FROM StudentGrades sg
                    JOIN CourseCreditHours cch ON sg.CoursePrefix = cch.CoursePrefix 
                        AND sg.CourseNum = cch.CourseNum 
                        AND sg.Year = cch.Year 
                        AND sg.Semester = cch.Semester
                    WHERE sg.StudentID = @StudentID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StudentID", studentId);

                SqlDataReader reader = cmd.ExecuteReader();

                double totalPoints = 0;
                int totalHours = 0;

                while (reader.Read())
                {
                    string grade = reader["Grade"].ToString();
                    int hours = Convert.ToInt32(reader["Hours"]);

                    double gradePoints = GetGradePoints(grade);
                    totalPoints += gradePoints * hours;
                    totalHours += hours;
                }

                reader.Close();

                return totalHours > 0 ? Math.Round((decimal)(totalPoints / totalHours), 2) : 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error calculating GPA for student {studentId}: {ex.Message}");
                return 0;
            }
            finally
            {
                if (shouldCloseConnection && conn != null)
                {
                    conn.Close();
                }
            }
        }

        /// <summary>
        /// Updates GPA for a specific student in the database
        /// </summary>
        /// <param name="studentId">Student ID</param>
        /// <param name="conn">Optional existing connection</param>
        public static void UpdateStudentGPA(string studentId, SqlConnection conn = null)
        {
            bool shouldCloseConnection = false;

            try
            {
                // Use existing connection or create new one
                if (conn == null)
                {
                    conn = new SqlConnection(connectionString);
                    conn.Open();
                    shouldCloseConnection = true;
                }

                // Calculate new GPA
                decimal newGPA = CalculateGPA(studentId, conn);

                // Update in database
                string updateQuery = "UPDATE StudentInfo SET OverallGPA = @GPA WHERE StudentID = @StudentID";
                SqlCommand cmd = new SqlCommand(updateQuery, conn);
                cmd.Parameters.AddWithValue("@GPA", newGPA);
                cmd.Parameters.AddWithValue("@StudentID", studentId);
                cmd.ExecuteNonQuery();

                System.Diagnostics.Debug.WriteLine($"Updated GPA for student {studentId}: {newGPA:F2}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating GPA for student {studentId}: {ex.Message}");
                throw;
            }
            finally
            {
                if (shouldCloseConnection && conn != null)
                {
                    conn.Close();
                }
            }
        }

        /// <summary>
        /// Updates GPA for all students in the database
        /// </summary>
        /// <param name="conn">Optional existing connection</param>
        public static void UpdateAllStudentGPAs(SqlConnection conn = null)
        {
            bool shouldCloseConnection = false;

            try
            {
                // Use existing connection or create new one
                if (conn == null)
                {
                    conn = new SqlConnection(connectionString);
                    conn.Open();
                    shouldCloseConnection = true;
                }

                // Get all student IDs
                string getStudentsQuery = "SELECT StudentID FROM StudentInfo";
                SqlCommand getStudentsCmd = new SqlCommand(getStudentsQuery, conn);
                SqlDataReader reader = getStudentsCmd.ExecuteReader();

                var studentIds = new System.Collections.Generic.List<string>();
                while (reader.Read())
                {
                    studentIds.Add(reader["StudentID"].ToString());
                }
                reader.Close();

                // Update GPA for each student
                foreach (string studentId in studentIds)
                {
                    UpdateStudentGPA(studentId, conn);
                }

                System.Diagnostics.Debug.WriteLine($"Updated GPAs for {studentIds.Count} students");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating all student GPAs: {ex.Message}");
                throw;
            }
            finally
            {
                if (shouldCloseConnection && conn != null)
                {
                    conn.Close();
                }
            }
        }

        /// <summary>
        /// Converts letter grade to grade points
        /// </summary>
        /// <param name="grade">Letter grade</param>
        /// <returns>Grade points</returns>
        private static double GetGradePoints(string grade)
        {
            switch (grade.ToUpper())
            {
                case "A+":
                case "A": return 4.0;
                case "A-": return 3.7;
                case "B+": return 3.3;
                case "B": return 3.0;
                case "B-": return 2.7;
                case "C+": return 2.3;
                case "C": return 2.0;
                case "C-": return 1.7;
                case "D+": return 1.3;
                case "D": return 1.0;
                case "D-": return 0.7;
                case "F": return 0.0;
                default: return 0.0;
            }
        }
    }
}