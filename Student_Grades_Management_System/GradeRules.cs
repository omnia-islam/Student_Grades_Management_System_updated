namespace Student_Grades_Management_System
{
    /// <summary>
    /// Central grading policy used when saving grade records.
    /// Keep the matching SQL CASE expressions in GradesForm, DashboardForm,
    /// Reports, and the database migration aligned with these thresholds.
    /// </summary>
    internal static class GradeRules
    {
        public static string GetLetterGrade(decimal score)
        {
            if (score >= 95m) return "A+";
            if (score >= 90m) return "A";
            if (score >= 85m) return "B+";
            if (score >= 80m) return "B";
            if (score >= 75m) return "C+";
            if (score >= 70m) return "C";
            if (score >= 50m) return "D";
            return "F";
        }

        public static string GetStatus(decimal score)
        {
            return score >= 50m ? "Passed" : "Failed";
        }
    }
}
