# Student Grades Management System

A Windows Forms desktop application built with C# and .NET 9, using SQL Server.

## Requirements

- Windows
- Visual Studio with the **.NET desktop development** workload
- .NET 9 SDK
- SQL Server and SQL Server Management Studio (SSMS)

## Project setup

1. Clone or download this repository.
2. Open the solution file (`.slnx`) in Visual Studio.
3. In SQL Server Management Studio, open and execute:
   `Student_Grades_Management_System/Database/StudentGradesDB_Setup.sql`
   (The exact relative path may differ if the project folder structure changes.)
4. Configure the SQL Server instance for your computer:
   - Set the Windows environment variable `STUDENT_GRADES_SQL_SERVER` to your SQL Server instance name.
   - For example, a common local instance name is `localhost\SQLEXPRESS`.
   - Restart Visual Studio after setting the variable.
5. In Visual Studio, right-click the solution and select **Restore NuGet Packages**.
6. Select **Build > Rebuild Solution**.
7. Press **F5** to run the application.

## Demo login

See [`LOGIN_CREDENTIALS.txt`](LOGIN_CREDENTIALS.txt) for the demo login.

These credentials are for demonstration only. Do not use them for a real system.

## Troubleshooting

- If Visual Studio reports that `project.assets.json` is missing, restore NuGet packages and rebuild.
- If the application cannot connect to SQL Server, verify that SQL Server is installed and that `STUDENT_GRADES_SQL_SERVER` contains the correct instance name.
- Make sure the SQL setup script completed successfully before launching the application.

## Repository notes

Build output and local Visual Studio files such as `bin`, `obj`, `.vs`, and `*.user` should not be committed.



## Database setup and portability

### New database
1. Open `Student_Grades_Management_System/Database/StudentGradesDB_Setup.sql` in SQL Server Management Studio and execute it. It creates the database, tables, sample records, and the grade audit table. The script intentionally stops if project tables already exist.

### Existing database
If `StudentGradesDB` already exists, do **not** rerun the setup script. Run `Student_Grades_Management_System/Database/GradeAudit_Migration.sql` once to add the audit table without deleting existing records.

### Run the application
1. The app uses Windows Integrated Security. By default it connects to `DESKTOP-86VJV2K\SQLEXPRESS01`. On another computer, set the Windows environment variable `STUDENT_GRADES_SQL_SERVER` to the local SQL Server instance name (for example `localhost\SQLEXPRESS`) before launching Visual Studio.
2. Open `Student_Grades_Management_System.slnx` in Visual Studio 2022 with the .NET 9 Windows Desktop workload. Restore NuGet packages, build, and run.
3. The Grades page supports Add, Edit, Delete, search, and course filtering. Grade writes use parameterized commands and an audit insert in the same SQL transaction; a failed operation rolls back the related changes. Student and course lookup lists in the grade editor use a disconnected `DataSet` filled by `SqlDataAdapter`.

### Final verification checklist
- Verify that the SQL Server instance name is correct and that `StudentGradesDB` exists.
- Test adding a grade, then confirm it appears in the grid and remains after restarting the app.
- Edit a grade and confirm the score, letter grade, and pass/fail status refresh.
- Delete a grade and confirm it disappears while its audit entry remains in `dbo.GradeAudit`.
- Try adding a second grade for the same student/course pair; the unique constraint should reject it with a clear error.
- Test course filtering and search together.
- Test a student/course selection and a score at both ends of the allowed range (0 and 100).
- Test transaction rollback by inducing a controlled database error in a test database only; do not experiment on production data.

## Grading policy used by this project

The project uses one consistent default grading scale because no institution-specific scale was supplied:

| Score | Letter grade | Result |
|---|---|---|
| 95–100 | A+ | Passed |
| 90–94.99 | A | Passed |
| 85–89.99 | B+ | Passed |
| 80–84.99 | B | Passed |
| 75–79.99 | C+ | Passed |
| 70–74.99 | C | Passed |
| 50–69.99 | D | Passed |
| Below 50 | F | Failed |

The pass threshold is 50, matching the existing sample-data pass/fail convention and the Dashboard GPA conversion. GPA point conversion is: 90+=4.0, 85+=3.7, 80+=3.3, 75+=3.0, 70+=2.7, 65+=2.4, 60+=2.0, 50+=1.0, below 50=0.0. This is a project default, not a claim about a university's official grading regulations.

The application calculates the displayed letter grade and pass/fail status from each score, so older stored labels do not cause inconsistent screens or reports. The setup script normalizes labels only when creating a fresh database; it does not update an existing database.

## Grading policy and existing database

The application uses one letter-grade/pass-status policy: A+ (95-100), A (90-<95), B+ (85-<90), B (80-<85), C+ (75-<80), C (70-<75), D (50-<70), and F (<50). A score of 50 or higher is Passed; below 50 is Failed. The SQL setup script normalizes its 104 sample rows from Score using this same policy.

If `StudentGradesDB` already exists, back it up first, then run `Student_Grades_Management_System/Database/GradeRules_Migration.sql` in SSMS to recalculate only `LetterGrade` and `Status` from each existing `Score`. It does not insert/delete grade records or change GradeID, StudentID, CourseID, or Score. Do not run the fresh database setup script against an existing database.

For a safe test of the actual C# transaction rollback, follow [ROLLBACK_TEST_GUIDE.md](ROLLBACK_TEST_GUIDE.md). The test requires a disposable restored database; never force failures against the original database.
