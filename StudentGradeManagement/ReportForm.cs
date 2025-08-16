using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Reflection.Metadata;
using System.Windows.Forms;
using System.Xml.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace StudentGradeManagement
{
    public partial class ReportForm : Form
    {
        private string connectionString = "Server=DEADSEC;Database=StudentGradeDB;Trusted_Connection=true; TrustServerCertificate=true";
        private DataTable reportData;
        private string studentName;
        private string studentId;
        private decimal gpa;
     
        public ReportForm()
        {
            InitializeComponent();
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentId.Text))
            {
                MessageBox.Show("Please enter a Student ID.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GenerateReport();
        }

        private void GenerateReport()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    GPACalculator.UpdateAllStudentGPAs(conn);
                    // Check if student exists
                    string checkStudentQuery = "SELECT Name, OverallGPA FROM StudentInfo WHERE StudentID = @StudentID";
                    SqlCommand checkCmd = new SqlCommand(checkStudentQuery, conn);
                    checkCmd.Parameters.AddWithValue("@StudentID", txtStudentId.Text);

                    SqlDataReader reader = checkCmd.ExecuteReader();
                    if (!reader.Read())
                    {
                        reader.Close();
                        MessageBox.Show("Student ID not found.", "Student Not Found",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    studentName = reader["Name"].ToString();
                    gpa = Convert.ToDecimal(reader["OverallGPA"]);
                    studentId = txtStudentId.Text;
                    reader.Close();

                    // Get student grades
                    string gradesQuery = @"SELECT CoursePrefix, CourseNum, Grade, Year, Semester 
                                         FROM StudentGrades 
                                         WHERE StudentID = @StudentID 
                                         ORDER BY Year DESC, Semester, CoursePrefix, CourseNum";

                    SqlCommand cmd = new SqlCommand(gradesQuery, conn);
                    cmd.Parameters.AddWithValue("@StudentID", txtStudentId.Text);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    reportData = new DataTable();
                    adapter.Fill(reportData);

                    DisplayReport();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayReport()
        {
            lblStudentName.Text = $"Student: {studentName}";
            lblStudentIdValue.Text = $"Student ID: {studentId}";
            lblGPA.Text = $"Overall GPA: {gpa:F2}";

            dgvGrades.DataSource = reportData;

            if (reportData.Rows.Count > 0)
            {
                dgvGrades.Columns["CoursePrefix"].HeaderText = "Course Prefix";
                dgvGrades.Columns["CourseNum"].HeaderText = "Course Number";
                dgvGrades.Columns["Grade"].HeaderText = "Grade";
                dgvGrades.Columns["Year"].HeaderText = "Year";
                dgvGrades.Columns["Semester"].HeaderText = "Semester";
            }

            panelReport.Visible = true;
            panelButtons.Visible = true;
            this.Height = 700;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                PrintDocument printDoc = new PrintDocument();
                printDoc.PrintPage += PrintDoc_PrintPage;

                PrintDialog printDialog = new PrintDialog();
                printDialog.Document = printDoc;

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDoc.Print();
                    MessageBox.Show("Report printed successfully!", "Print Complete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error printing report: {ex.Message}", "Print Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            System.Drawing.Font titleFont = new System.Drawing.Font("Arial", 16, FontStyle.Bold);
            System.Drawing.Font headerFont = new System.Drawing.Font("Arial", 12, FontStyle.Bold);
            System.Drawing.Font bodyFont = new System.Drawing.Font("Arial", 10);

            Brush brush = Brushes.Black;
            float yPos = 50;

            // Title
            g.DrawString("STUDENT REPORT CARD", titleFont, brush, 300, yPos);
            yPos += 40;

            // Student Info
            g.DrawString($"Student Name: {studentName}", headerFont, brush, 50, yPos);
            yPos += 25;
            g.DrawString($"Student ID: {studentId}", bodyFont, brush, 50, yPos);
            yPos += 20;
            g.DrawString($"Overall GPA: {gpa:F2}", bodyFont, brush, 50, yPos);
            yPos += 40;

            // Table Header
            g.DrawString("Course Prefix", headerFont, brush, 50, yPos);
            g.DrawString("Course Number", headerFont, brush, 150, yPos);
            g.DrawString("Grade", headerFont, brush, 280, yPos);
            g.DrawString("Year", headerFont, brush, 350, yPos);
            g.DrawString("Semester", headerFont, brush, 420, yPos);
            yPos += 25;

            // Table Data
            foreach (DataRow row in reportData.Rows)
            {
                g.DrawString(row["CoursePrefix"].ToString(), bodyFont, brush, 50, yPos);
                g.DrawString(row["CourseNum"].ToString(), bodyFont, brush, 150, yPos);
                g.DrawString(row["Grade"].ToString(), bodyFont, brush, 280, yPos);
                g.DrawString(row["Year"].ToString(), bodyFont, brush, 350, yPos);
                g.DrawString(row["Semester"].ToString(), bodyFont, brush, 420, yPos);
                yPos += 20;
            }
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "PDF Files|*.pdf";
                saveDialog.Title = "Save Report as PDF";
                saveDialog.FileName = $"ReportCard_{studentId}.pdf";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToPDF(saveDialog.FileName);
                    MessageBox.Show("Report exported successfully!", "Export Complete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting to PDF: {ex.Message}", "Export Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToPDF(string fileName)
        {
            iTextSharp.text.Document document = new iTextSharp.text.Document(PageSize.A4);
            PdfWriter.GetInstance(document, new FileStream(fileName, FileMode.Create));
            document.Open();

            // Title
            iTextSharp.text.Font titleFont = FontFactory.GetFont("Arial", 18, iTextSharp.text.Font.BOLD);
            Paragraph title = new Paragraph("STUDENT REPORT CARD", titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            document.Add(title);
            document.Add(new Paragraph(" "));

            // Student Info
            iTextSharp.text.Font headerFont = FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.BOLD);
            iTextSharp.text.Font bodyFont = FontFactory.GetFont("Arial", 10);

            document.Add(new Paragraph($"Student Name: {studentName}", headerFont));
            document.Add(new Paragraph($"Student ID: {studentId}", bodyFont));
            document.Add(new Paragraph($"Overall GPA: {gpa:F2}", bodyFont));
            document.Add(new Paragraph(" "));

            // Table
            PdfPTable table = new PdfPTable(5);
            table.WidthPercentage = 100;

            // Headers
            table.AddCell(new PdfPCell(new Phrase("Course Prefix", headerFont)));
            table.AddCell(new PdfPCell(new Phrase("Course Number", headerFont)));
            table.AddCell(new PdfPCell(new Phrase("Grade", headerFont)));
            table.AddCell(new PdfPCell(new Phrase("Year", headerFont)));
            table.AddCell(new PdfPCell(new Phrase("Semester", headerFont)));

            // Data
            foreach (DataRow row in reportData.Rows)
            {
                table.AddCell(new PdfPCell(new Phrase(row["CoursePrefix"].ToString(), bodyFont)));
                table.AddCell(new PdfPCell(new Phrase(row["CourseNum"].ToString(), bodyFont)));
                table.AddCell(new PdfPCell(new Phrase(row["Grade"].ToString(), bodyFont)));
                table.AddCell(new PdfPCell(new Phrase(row["Year"].ToString(), bodyFont)));
                table.AddCell(new PdfPCell(new Phrase(row["Semester"].ToString(), bodyFont)));
            }

            document.Add(table);
            document.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}