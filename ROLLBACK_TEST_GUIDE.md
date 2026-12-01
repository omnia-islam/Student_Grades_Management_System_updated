# Safe Rollback Test (use a disposable database only)

The application already contains `BeginTransaction()`, `Commit()`, and `Rollback()` in `GradesForm.SaveGrade()` and `GradesForm.DeleteGrade()`. This guide describes how to test the actual C# transaction without risking the original 104 grade rows.

## A. Make a separate test database

1. Open SQL Server Management Studio (SSMS).
2. Right-click `StudentGradesDB` > Tasks > Back Up... and create a FULL backup.
3. Right-click `Databases` > Restore Database... . Select that backup.
4. In **Destination > Database**, enter `StudentGradesDB_RollbackTest`.
5. Complete the restore. Confirm that `StudentGradesDB_RollbackTest` exists and contains the copied data.
6. Do not run tests against `StudentGradesDB`.

## B. Temporarily point the app to the test database

1. In Visual Studio, open `Data/DatabaseConnection.cs`.
2. Temporarily change:

   `private const string DatabaseName = "StudentGradesDB";`

   to:

   `private const string DatabaseName = "StudentGradesDB_RollbackTest";`

3. Save the file. This is a temporary local test change only.

## C. Force a controlled failure in SaveGrade

1. Open `GradesForm.cs` and find `private void SaveGrade(...)`.
2. Inside its `try` block, find the `transaction.Commit();` that comes AFTER the insert/update and audit SQL commands.
3. Immediately BEFORE that `transaction.Commit();`, temporarily add:

   `throw new InvalidOperationException("ROLLBACK TEST - intentional failure");`

4. Do not add this line to the DeleteGrade method for the first test.
5. Build and run the app. Add one disposable test grade. The app should show an error because the exception is intentional.

## D. Verify the database state

Before the test, run these queries in SSMS against `StudentGradesDB_RollbackTest` and record the counts:

```sql
SELECT COUNT(*) AS GradesCount FROM dbo.Grades;
SELECT COUNT(*) AS AuditCount FROM dbo.GradeAudit;
```

After the failed Add operation, run them again. Both counts should be exactly the same as before. The attempted grade and its audit row should not have been saved.

This demonstrates rollback of the Add path. To test Edit or Delete, restore a fresh copy of the backup as `StudentGradesDB_RollbackTest` again, place the same temporary exception immediately before the `Commit()` inside the relevant method, perform one test operation, and compare the affected row and audit count with the restored baseline.

## E. Remove all test changes (essential)

1. Delete the temporary `throw new InvalidOperationException(...)` line.
2. Restore `DatabaseName` to `StudentGradesDB`.
3. Save both files.
4. In Visual Studio choose **Build > Rebuild Solution**.
5. Confirm there are no errors before using/submitting the project.

Never submit the project with the intentional exception line or with the test database name.
