/* Run this once against an existing StudentGradesDB database. Safe to re-run. */
USE StudentGradesDB;
GO
IF OBJECT_ID(N'dbo.GradeAudit', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GradeAudit
    (
        AuditID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_GradeAudit PRIMARY KEY,
        GradeID int NOT NULL,
        StudentID int NOT NULL,
        CourseID int NOT NULL,
        Score decimal(5,2) NOT NULL,
        ActionType nvarchar(10) NOT NULL,
        ChangedAt datetime2(0) NOT NULL CONSTRAINT DF_GradeAudit_ChangedAt DEFAULT SYSUTCDATETIME()
    );
END;
GO
