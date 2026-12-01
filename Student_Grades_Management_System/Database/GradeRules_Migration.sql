/*
    Normalize existing grade labels to the grading policy used by the app.
    IMPORTANT:
      1. Back up StudentGradesDB before running this script.
      2. This script does NOT insert/delete grades or change GradeID, StudentID,
         CourseID, or Score. It only recalculates LetterGrade and Status from Score.
      3. The policy is: A+ >=95, A >=90, B+ >=85, B >=80, C+ >=75,
         C >=70, D >=50, otherwise F. Passing threshold is 50.
*/
USE StudentGradesDB;
GO

IF OBJECT_ID(N'dbo.Grades', N'U') IS NULL
BEGIN
    ;THROW 50001, 'dbo.Grades was not found. Select the correct database first.', 1;
END;
GO

-- Preview how many rows currently have labels inconsistent with their Score.
SELECT COUNT(*) AS RowsNeedingCorrection
FROM dbo.Grades
WHERE
    ISNULL(LetterGrade, N'') <> CASE
        WHEN Score >= 95 THEN N'A+'
        WHEN Score >= 90 THEN N'A'
        WHEN Score >= 85 THEN N'B+'
        WHEN Score >= 80 THEN N'B'
        WHEN Score >= 75 THEN N'C+'
        WHEN Score >= 70 THEN N'C'
        WHEN Score >= 50 THEN N'D'
        ELSE N'F'
    END
    OR ISNULL(Status, N'') <> CASE WHEN Score >= 50 THEN N'Passed' ELSE N'Failed' END;
GO

SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    UPDATE dbo.Grades
    SET
        LetterGrade = CASE
            WHEN Score >= 95 THEN N'A+'
            WHEN Score >= 90 THEN N'A'
            WHEN Score >= 85 THEN N'B+'
            WHEN Score >= 80 THEN N'B'
            WHEN Score >= 75 THEN N'C+'
            WHEN Score >= 70 THEN N'C'
            WHEN Score >= 50 THEN N'D'
            ELSE N'F'
        END,
        Status = CASE WHEN Score >= 50 THEN N'Passed' ELSE N'Failed' END
    WHERE
        ISNULL(LetterGrade, N'') <> CASE
            WHEN Score >= 95 THEN N'A+'
            WHEN Score >= 90 THEN N'A'
            WHEN Score >= 85 THEN N'B+'
            WHEN Score >= 80 THEN N'B'
            WHEN Score >= 75 THEN N'C+'
            WHEN Score >= 70 THEN N'C'
            WHEN Score >= 50 THEN N'D'
            ELSE N'F'
        END
        OR ISNULL(Status, N'') <> CASE WHEN Score >= 50 THEN N'Passed' ELSE N'Failed' END;

    DECLARE @CorrectedRows int = @@ROWCOUNT;
    COMMIT TRANSACTION;

    SELECT @CorrectedRows AS CorrectedRows;
    SELECT COUNT(*) AS RemainingInconsistentRows
    FROM dbo.Grades
    WHERE
        ISNULL(LetterGrade, N'') <> CASE
            WHEN Score >= 95 THEN N'A+'
            WHEN Score >= 90 THEN N'A'
            WHEN Score >= 85 THEN N'B+'
            WHEN Score >= 80 THEN N'B'
            WHEN Score >= 75 THEN N'C+'
            WHEN Score >= 70 THEN N'C'
            WHEN Score >= 50 THEN N'D'
            ELSE N'F'
        END
        OR ISNULL(Status, N'') <> CASE WHEN Score >= 50 THEN N'Passed' ELSE N'Failed' END;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
