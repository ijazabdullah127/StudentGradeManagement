# Student Grade Management System

A Windows Forms application built with C# and .NET 8.0 for managing student course records and grades. This system allows registrar offices to efficiently process faculty-submitted grade files, manage student records, and generate academic reports.

## 🎯 Purpose

This system was developed to help academic registrar offices manage student course records after receiving grades from faculty members at the end of each semester. It streamlines the process of importing Excel-based grade files, managing student data, and generating academic transcripts.

## ✨ Features

### 📊 Grade Import & Management
- **Batch Import**: Import grades from Excel files following specific naming conventions
- **Add Records**: Manually add new student grade records
- **Edit Records**: Modify existing student grades and course information
- **Delete Records**: Remove incorrect or outdated grade entries

### 📋 Academic Reporting
- **Student Transcripts**: Generate comprehensive report cards showing:
  - Student name and ID
  - Overall GPA (automatically calculated)
  - Complete course history with grades
  - Course credit hours

### 🗄️ Database Integration
- **SQL Server Database**: Robust data storage and management
- **Automatic GPA Calculation**: Real-time GPA updates based on current grades
- **Data Integrity**: Ensures consistent and accurate academic records

## 🏗️ System Architecture

### Database Schema
The system uses three main database tables:

1. **StudentInfo**
   - StudentID (Primary Key)
   - Name
   - OverallGPA

2. **StudentGrades**
   - StudentID (Foreign Key)
   - CoursePrefix
   - CourseNum
   - Grade (A, B, C, D, F)
   - Year
   - Semester

3. **CourseCreditHours**
   - CoursePrefix
   - CourseNum
   - Year
   - Semester
   - Hours

### File Naming Conventions
The system expects Excel files to follow these naming patterns:

- **Folder**: `"Grades [Year] [Semester]"`
  - Example: `"Grades 2021 Spring"`, `"Grades 2023 Fall"`
  
- **Excel Files**: `"[Course Prefix] [Number] [Year] [Semester]"`
  - Example: `"CSC 835 2021 Fall"`, `"MAT 234 2027 Spring"`

## 🛠️ Technology Stack

- **Framework**: .NET 8.0 Windows Forms
- **Language**: C# (following structured programming principles)
- **Database**: SQL Server with Trusted Connection
- **Excel Processing**: EPPlus Library
- **PDF Generation**: iTextSharp
- **Architecture**: Structured Analysis and Design (non-OOP approach with static methods)

## 📦 Dependencies

```xml
<PackageReference Include="EPPlus" Version="5.0.3" />
<PackageReference Include="iTextSharp" Version="5.5.13.4" />
<PackageReference Include="Microsoft.Data.SqlClient" Version="6.0.2" />
<PackageReference Include="Microsoft.Office.Interop.Excel" Version="15.0.4795.1001" />
```

## 🚀 Getting Started

### Prerequisites
- Windows 10/11
- .NET 8.0 Runtime
- SQL Server (LocalDB or full installation)
- Visual Studio 2022 (recommended)

### Installation
1. Clone or download the project
2. Open `StudentGradeManagement.sln` in Visual Studio
3. Restore NuGet packages
4. Update the connection string in the code to match your SQL Server instance
5. Build and run the application

### Database Setup
The application automatically creates the required database and tables on first run:
- Database: `StudentGradeDB`
- Tables: `StudentInfo`, `StudentGrades`, `CourseCreditHours`

## 📱 User Interface

The application features multiple forms for different operations:

- **Main Dashboard** (`Form1`): Central hub with navigation to all features
- **Add Record Form** (`AddRecordForm`): Interface for adding new grade records
- **Edit Record Form** (`EditRecordForm`): Modify existing student grades
- **Delete Record Form** (`DeleteRecordForm`): Remove grade records
- **Report Form** (`ReportForm`): Generate and view student transcripts

## 🔢 GPA Calculation

The system automatically calculates student GPAs using:
- **Grade Points**: A=4.0, B=3.0, C=2.0, D=1.0, F=0.0
- **Weighted Average**: Based on course credit hours
- **Real-time Updates**: GPA recalculated whenever grades are modified

## 📂 Project Structure

```
StudentGradeManagement/
├── StudentGradeManagement.sln          # Solution file
└── StudentGradeManagement/
    ├── Program.cs                       # Application entry point
    ├── Form1.cs                         # Main dashboard
    ├── AddRecordForm.cs                 # Add new records
    ├── EditRecordForm.cs                # Edit existing records
    ├── DeleteRecordForm.cs              # Delete records
    ├── ReportForm.cs                    # Generate reports
    ├── GPA_Calculation.cs               # GPA calculation logic
    ├── dashboard.png                    # UI assets
    └── Properties/                      # Application resources
```

## 🎓 Academic Use

This project demonstrates:
- **Database Design**: Proper normalization and relationships
- **Windows Forms Development**: User interface design and event handling
- **File Processing**: Excel file parsing and data extraction
- **Data Validation**: Input validation and error handling
- **Report Generation**: PDF creation and formatting
- **Structured Programming**: Following non-OOP methodology with static methods

## 🔐 Security Notes

- Uses Windows Authentication for database connections
- Server certificate validation is bypassed for development (TrustServerCertificate=true)
- EPPlus configured for non-commercial use

## 🚨 Important Notes

- This system follows structured analysis and design principles (not object-oriented)
- All methods are implemented as static functions within the main class structure
- Database connection strings should be updated for production environments
- Excel file formats must strictly follow the specified naming conventions

## 📄 License

This project is developed for educational purposes. EPPlus library usage is configured for non-commercial applications.

## 🤝 Contributing

This is an academic project. Contributions should follow the structured programming methodology and maintain the non-OOP architecture as specified in the requirements.
