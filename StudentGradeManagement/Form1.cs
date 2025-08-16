using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.IO;
using OfficeOpenXml; // EPPlus library - more reliable than Interop
using LicenseContext = OfficeOpenXml.LicenseContext;
namespace StudentGradeManagement
{
    public partial class Form1 : Form
    {
        private string connectionString = "Server=DEADSEC;Database=StudentGradeDB;Trusted_Connection=true; TrustServerCertificate=true";

        public Form1()
        {
            InitializeComponent();
            InitializeDatabase();

            // Set EPPlus license context (required for EPPlus 5.0+)
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        private void InitializeDatabase()
        {
            try
            {
                // First, create the database if it doesn't exist
                CreateDatabaseIfNotExists();

                // Then create tables
                CreateTablesIfNotExist();

                // Insert sample data if tables are empty
                InsertSampleData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateDatabaseIfNotExists()
        {
            // Connection string to master database (without specifying our target database)
            string masterConnectionString = "Server=DEADSEC;Database=master;Trusted_Connection=true;TrustServerCertificate=true";

            try
            {
                using (SqlConnection conn = new SqlConnection(masterConnectionString))
                {
                    conn.Open();

                    // Check if database exists
                    string checkDbQuery = "SELECT COUNT(*) FROM sys.databases WHERE name = 'StudentGradeDB'";
                    SqlCommand checkCmd = new SqlCommand(checkDbQuery, conn);
                    int dbCount = (int)checkCmd.ExecuteScalar();

                    if (dbCount == 0)
                    {
                        // Create the database (simplified version without explicit file paths)
                        string createDbQuery = "CREATE DATABASE StudentGradeDB";

                        SqlCommand createCmd = new SqlCommand(createDbQuery, conn);
                        createCmd.ExecuteNonQuery();

                        MessageBox.Show("Database 'StudentGradeDB' created successfully!", "Database Created",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to create database: {ex.Message}");
            }
        }

        private void CreateTablesIfNotExist()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string createTablesQuery = @"
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='StudentInfo' AND xtype='U')
            CREATE TABLE StudentInfo (
                StudentID NVARCHAR(50) PRIMARY KEY,
                Name NVARCHAR(100),
                OverallGPA DECIMAL(3,2)
            );

            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='StudentGrades' AND xtype='U')
            CREATE TABLE StudentGrades (
                StudentID NVARCHAR(50),
                CoursePrefix NVARCHAR(10),
                CourseNum NVARCHAR(10),
                Grade NVARCHAR(2),
                Year INT,
                Semester NVARCHAR(20),
                PRIMARY KEY (StudentID, CoursePrefix, CourseNum, Year, Semester)
            );

            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='CourseCreditHours' AND xtype='U')
            CREATE TABLE CourseCreditHours (
                CoursePrefix NVARCHAR(10),
                CourseNum NVARCHAR(10),
                Year INT,
                Semester NVARCHAR(20),
                Hours INT,
                PRIMARY KEY (CoursePrefix, CourseNum, Year, Semester)
            );";

                SqlCommand cmd = new SqlCommand(createTablesQuery, conn);
                cmd.ExecuteNonQuery();
            }
        }

        private void InsertSampleData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Check if data already exists
                string checkDataQuery = "SELECT COUNT(*) FROM StudentInfo";
                SqlCommand checkCmd = new SqlCommand(checkDataQuery, conn);
                int recordCount = (int)checkCmd.ExecuteScalar();

                if (recordCount == 0) // Only insert if tables are empty
                {
                    // Insert sample data for StudentInfo
                    string insertStudentInfo = @"
                INSERT INTO StudentInfo (StudentID, Name, OverallGPA) VALUES
                ('1111', 'Alex Hunter', 3.24),
                ('2222', 'Jacob Anderson', 2.78),
                ('3333', 'Mary Handerson', 3.55),
                ('4444', 'George Alan', 1.85),
                ('5555', 'Sarah Johnson', 3.89),
                ('6666', 'Michael Brown', 3.12),
                ('7777', 'Emily Davis', 2.95),
                ('8888', 'David Wilson', 3.67),
                ('9999', 'Jessica Miller', 2.44),
                ('1010', 'Ryan Taylor', 3.78),
                ('1212', 'Amanda White', 3.33),
                ('1313', 'Christopher Lee', 2.88),
                ('1414', 'Ashley Garcia', 3.56),
                ('1515', 'Matthew Martinez', 2.12),
                ('1616', 'Stephanie Clark', 3.91),
                ('1717', 'Andrew Rodriguez', 3.45),
                ('1818', 'Nicole Lewis', 2.67),
                ('1919', 'Joshua Walker', 3.23),
                ('2020', 'Lauren Hall', 3.78),
                ('2121', 'Brandon Allen', 2.91)";

                    SqlCommand cmd1 = new SqlCommand(insertStudentInfo, conn);
                    cmd1.ExecuteNonQuery();

                    // Insert sample data for CourseCreditHours
                    string insertCreditHours = @"
                INSERT INTO CourseCreditHours (CoursePrefix, CourseNum, Year, Semester, Hours) VALUES
                ('CSC', '191', 2021, 'Spring', 3),
                ('CSC', '192', 2021, 'Fall', 3),
                ('MAT', '234', 2021, 'Spring', 4),
                ('MAT', '235', 2021, 'Fall', 4),
                ('MUS', '290', 2019, 'Fall', 2),
                ('ENG', '101', 2020, 'Spring', 3),
                ('ENG', '102', 2020, 'Fall', 3),
                ('PHY', '201', 2021, 'Spring', 4),
                ('CHE', '101', 2020, 'Fall', 3),
                ('BIO', '150', 2020, 'Spring', 4),
                ('HIS', '101', 2019, 'Fall', 3),
                ('PSY', '101', 2020, 'Spring', 3),
                ('SOC', '201', 2021, 'Fall', 3),
                ('ART', '101', 2019, 'Spring', 2),
                ('PE', '100', 2020, 'Fall', 1),
                ('CSC', '270', 2021, 'Fall', 3),
                ('MAT', '340', 2022, 'Spring', 4),
                ('ENG', '201', 2021, 'Spring', 3),
                ('PHY', '202', 2021, 'Fall', 4),
                ('CHE', '201', 2021, 'Spring', 4)";

                    SqlCommand cmd2 = new SqlCommand(insertCreditHours, conn);
                    cmd2.ExecuteNonQuery();

                    // Insert sample data for StudentGrades
                    string insertGrades = @"
                INSERT INTO StudentGrades (StudentID, CoursePrefix, CourseNum, Grade, Year, Semester) VALUES
                ('1111', 'CSC', '191', 'A', 2021, 'Spring'),
                ('2222', 'CSC', '191', 'C', 2021, 'Spring'),
                ('3333', 'CSC', '191', 'B', 2021, 'Spring'),
                ('4444', 'CSC', '191', 'F', 2021, 'Spring'),
                ('5555', 'CSC', '191', 'A', 2021, 'Spring'),
                ('1111', 'MUS', '290', 'A', 2019, 'Fall'),
                ('2222', 'MAT', '234', 'B', 2021, 'Spring'),
                ('3333', 'ENG', '101', 'A', 2020, 'Spring'),
                ('4444', 'PHY', '201', 'D', 2021, 'Spring'),
                ('5555', 'CHE', '101', 'B', 2020, 'Fall'),
                ('6666', 'CSC', '191', 'B', 2021, 'Spring'),
                ('7777', 'MAT', '234', 'C', 2021, 'Spring'),
                ('8888', 'ENG', '101', 'A', 2020, 'Spring'),
                ('9999', 'BIO', '150', 'C', 2020, 'Spring'),
                ('1010', 'HIS', '101', 'A', 2019, 'Fall'),
                ('1111', 'MAT', '234', 'B', 2021, 'Spring'),
                ('2222', 'ENG', '101', 'B', 2020, 'Spring'),
                ('3333', 'PHY', '201', 'A', 2021, 'Spring'),
                ('4444', 'CHE', '101', 'F', 2020, 'Fall'),
                ('5555', 'PSY', '101', 'A', 2020, 'Spring'),
                ('6666', 'MAT', '234', 'A', 2021, 'Spring'),
                ('7777', 'ENG', '101', 'C', 2020, 'Spring'),
                ('8888', 'CSC', '191', 'A', 2021, 'Spring'),
                ('9999', 'MAT', '234', 'D', 2021, 'Spring'),
                ('1010', 'PHY', '201', 'B', 2021, 'Spring')";

                    SqlCommand cmd3 = new SqlCommand(insertGrades, conn);
                    cmd3.ExecuteNonQuery();

                    GPACalculator.UpdateAllStudentGPAs(conn);

                    MessageBox.Show("Sample data inserted successfully!", "Data Inserted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnImportRecords_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog folderDialog = new FolderBrowserDialog();
                folderDialog.Description = "Select folder containing Excel files with grades";

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    ImportGradesFromFolder(folderDialog.SelectedPath);
                }
            }
            catch (Exception ex)
            {
                ShowErrorDialog("Import Error", ex.Message);
            }
        }

        private void ImportGradesFromFolder(string folderPath)
        {
            try
            {
                string[] excelFiles = Directory.GetFiles(folderPath, "*.xlsx");
                if (excelFiles.Length == 0)
                {
                    MessageBox.Show("No Excel files found in the selected folder.", "No Files Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int successCount = 0;
                int errorCount = 0;
                StringBuilder errorLog = new StringBuilder();

                foreach (string file in excelFiles)
                {
                    try
                    {
                        if (ProcessExcelFileWithEPPlus(file))
                            successCount++;
                        else
                            errorCount++;
                    }
                    catch (Exception ex)
                    {
                        errorCount++;
                        errorLog.AppendLine($"Error processing {Path.GetFileName(file)}: {ex.Message}");
                    }
                }

                string summary = $"Import completed!\nSuccessful: {successCount}\nErrors: {errorCount}";
                if (errorLog.Length > 0)
                {
                    summary += "\n\nErrors:\n" + errorLog.ToString();
                }

                MessageBox.Show(summary, "Import Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowErrorDialog("Import Error", ex.Message);
            }
        }

        private bool ProcessExcelFileWithEPPlus(string filePath)
        {
            try
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath);
                string[] parts = fileName.Split(' ');

                if (parts.Length < 4)
                {
                    MessageBox.Show($"Invalid file name format: {fileName}. Expected format: 'CoursePrefix CourseNum Year Semester'",
                        "File Name Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                string coursePrefix = parts[0];
                string courseNum = parts[1];

                if (!int.TryParse(parts[2], out int year))
                {
                    MessageBox.Show($"Invalid year in file name: {parts[2]}", "File Name Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                string semester = parts[3];

                // Check if course exists in CourseCreditHours table, if not, prompt user to add it
                if (!CourseExists(coursePrefix, courseNum, year, semester))
                {
                    DialogResult result = MessageBox.Show(
                        $"Course {coursePrefix} {courseNum} for {semester} {year} not found in CourseCreditHours table.\n" +
                        "Would you like to add it with default 3 credit hours?",
                        "Course Not Found", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        AddCourseToDatabase(coursePrefix, courseNum, year, semester, 3);
                    }
                    else
                    {
                        return false;
                    }
                }

                // Read Excel file using EPPlus
                FileInfo fileInfo = new FileInfo(filePath);
                using (ExcelPackage package = new ExcelPackage(fileInfo))
                {
                    if (package.Workbook.Worksheets.Count == 0)
                    {
                        MessageBox.Show($"No worksheets found in {fileName}", "Excel Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0]; // First worksheet
                    int rowCount = worksheet.Dimension?.Rows ?? 0;

                    if (rowCount < 2) // No data rows (assuming row 1 is header)
                    {
                        MessageBox.Show($"No data found in {fileName}", "Excel Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        int processedRecords = 0;
                        int updatedRecords = 0;

                        // Process each row (starting from row 2 to skip headers)
                        for (int row = 2; row <= rowCount; row++)
                        {
                            try
                            {
                                // Read cell values (EPPlus uses 1-based indexing)
                                string studentName = worksheet.Cells[row, 1].Value?.ToString()?.Trim();
                                string studentId = worksheet.Cells[row, 2].Value?.ToString()?.Trim();
                                string grade = worksheet.Cells[row, 3].Value?.ToString()?.Trim();

                                // Skip empty rows
                                if (string.IsNullOrEmpty(studentName) || string.IsNullOrEmpty(studentId) || string.IsNullOrEmpty(grade))
                                    continue;

                                // Validate grade before processing
                                if (!IsValidGrade(grade))
                                {
                                    System.Diagnostics.Debug.WriteLine($"Invalid grade '{grade}' for student {studentName} in row {row}");
                                    continue;
                                }

                                // Check if record already exists
                                bool recordExists = CheckRecordExists(conn, studentId, coursePrefix, courseNum, year, semester);

                                if (recordExists)
                                {
                                    // According to requirements, prompt user for Update or Skip
                                    DialogResult updateResult = MessageBox.Show(
                                        $"Grade record already exists for Student {studentId} in {coursePrefix} {courseNum} {semester} {year}.\n" +
                                        $"Current student: {studentName}\n" +
                                        $"New grade: {grade}\n\n" +
                                        "Do you want to update this record?",
                                        "Duplicate Record Found",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Question);

                                    if (updateResult == DialogResult.No)
                                        continue; // Skip this record

                                    updatedRecords++;
                                }

                                // Insert or update student info
                                string insertStudentQuery = @"
                    IF NOT EXISTS (SELECT 1 FROM StudentInfo WHERE StudentID = @StudentID)
                        INSERT INTO StudentInfo (StudentID, Name, OverallGPA) VALUES (@StudentID, @Name, 0.00)
                    ELSE
                        UPDATE StudentInfo SET Name = @Name WHERE StudentID = @StudentID";

                                using (SqlCommand studentCmd = new SqlCommand(insertStudentQuery, conn))
                                {
                                    studentCmd.Parameters.AddWithValue("@StudentID", studentId);
                                    studentCmd.Parameters.AddWithValue("@Name", studentName);
                                    studentCmd.ExecuteNonQuery();
                                }

                                // Insert or update grade
                                string insertGradeQuery = @"
                    IF EXISTS (SELECT 1 FROM StudentGrades WHERE StudentID = @StudentID AND CoursePrefix = @CoursePrefix AND CourseNum = @CourseNum AND Year = @Year AND Semester = @Semester)
                        UPDATE StudentGrades SET Grade = @Grade WHERE StudentID = @StudentID AND CoursePrefix = @CoursePrefix AND CourseNum = @CourseNum AND Year = @Year AND Semester = @Semester
                    ELSE
                        INSERT INTO StudentGrades (StudentID, CoursePrefix, CourseNum, Grade, Year, Semester) VALUES (@StudentID, @CoursePrefix, @CourseNum, @Grade, @Year, @Semester)";

                                using (SqlCommand gradeCmd = new SqlCommand(insertGradeQuery, conn))
                                {
                                    gradeCmd.Parameters.AddWithValue("@StudentID", studentId);
                                    gradeCmd.Parameters.AddWithValue("@CoursePrefix", coursePrefix);
                                    gradeCmd.Parameters.AddWithValue("@CourseNum", courseNum);
                                    gradeCmd.Parameters.AddWithValue("@Grade", grade);
                                    gradeCmd.Parameters.AddWithValue("@Year", year);
                                    gradeCmd.Parameters.AddWithValue("@Semester", semester);
                                    gradeCmd.ExecuteNonQuery();
                                }

                                // Update student's GPA
                                decimal newGPA = CalculateGPA(studentId, conn);
                                string updateGPAQuery = "UPDATE StudentInfo SET OverallGPA = @GPA WHERE StudentID = @StudentID";
                                using (SqlCommand gpaCmd = new SqlCommand(updateGPAQuery, conn))
                                {
                                    gpaCmd.Parameters.AddWithValue("@GPA", newGPA);
                                    gpaCmd.Parameters.AddWithValue("@StudentID", studentId);
                                    gpaCmd.ExecuteNonQuery();
                                }

                                processedRecords++;
                            }
                            catch (Exception rowEx)
                            {
                                // Log row-specific errors but continue processing
                                System.Diagnostics.Debug.WriteLine($"Error processing row {row}: {rowEx.Message}");
                            }
                        }

                        MessageBox.Show($"File {Path.GetFileName(filePath)} processed successfully!\n" +
                                      $"Records processed: {processedRecords}\n" +
                                      $"Records updated: {updatedRecords}",
                                      "File Processed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing Excel file {Path.GetFileName(filePath)}: {ex.Message}",
                    "Excel Processing Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool CourseExists(string coursePrefix, string courseNum, int year, string semester)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM CourseCreditHours WHERE CoursePrefix = @CoursePrefix AND CourseNum = @CourseNum AND Year = @Year AND Semester = @Semester";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CoursePrefix", coursePrefix);
                    cmd.Parameters.AddWithValue("@CourseNum", courseNum);
                    cmd.Parameters.AddWithValue("@Year", year);
                    cmd.Parameters.AddWithValue("@Semester", semester);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        private void AddCourseToDatabase(string coursePrefix, string courseNum, int year, string semester, int creditHours)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO CourseCreditHours (CoursePrefix, CourseNum, Year, Semester, Hours) VALUES (@CoursePrefix, @CourseNum, @Year, @Semester, @Hours)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CoursePrefix", coursePrefix);
                    cmd.Parameters.AddWithValue("@CourseNum", courseNum);
                    cmd.Parameters.AddWithValue("@Year", year);
                    cmd.Parameters.AddWithValue("@Semester", semester);
                    cmd.Parameters.AddWithValue("@Hours", creditHours);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private bool CheckRecordExists(SqlConnection conn, string studentId, string coursePrefix, string courseNum, int year, string semester)
        {
            string query = "SELECT COUNT(*) FROM StudentGrades WHERE StudentID = @StudentID AND CoursePrefix = @CoursePrefix AND CourseNum = @CourseNum AND Year = @Year AND Semester = @Semester";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@StudentID", studentId);
                cmd.Parameters.AddWithValue("@CoursePrefix", coursePrefix);
                cmd.Parameters.AddWithValue("@CourseNum", courseNum);
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@Semester", semester);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        private bool IsValidGrade(string grade)
        {
            if (string.IsNullOrEmpty(grade)) return false;

            string[] validGrades = { "A", "B", "C", "D", "F", "A+", "A-", "B+", "B-", "C+", "C-", "D+", "D-" };
            return validGrades.Contains(grade.ToUpper());
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            AddRecordForm addForm = new AddRecordForm();
            addForm.ShowDialog();
        }

        private void btnEditRecord_Click(object sender, EventArgs e)
        {
            EditRecordForm editForm = new EditRecordForm();
            editForm.ShowDialog();
        }

        private void btnDeleteRecord_Click(object sender, EventArgs e)
        {
            DeleteRecordForm deleteForm = new DeleteRecordForm();
            deleteForm.ShowDialog();
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            ReportForm reportForm = new ReportForm();
            reportForm.ShowDialog();
        }

        private void ShowErrorDialog(string title, string message)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static decimal CalculateGPA(string studentId, SqlConnection conn)
        {
            try
            {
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

                return totalHours > 0 ? (decimal)(totalPoints / totalHours) : 0;
            }
            catch
            {
                return 0;
            }
        }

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