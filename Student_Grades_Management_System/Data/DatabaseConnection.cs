
using System;
using Microsoft.Data.SqlClient;

namespace Student_Grades_Management_System.Data
{
    public static class DatabaseConnection
    {
        private const string DefaultServer =
            @"DESKTOP-86VJV2K\SQLEXPRESS01";

        private const string DatabaseName =
            "StudentGradesDB";

        private static string GetConnectionString()
        {
            string server =
                Environment.GetEnvironmentVariable(
                    "STUDENT_GRADES_SQL_SERVER"
                );

            if (string.IsNullOrWhiteSpace(server))
            {
                server = DefaultServer;
            }

            SqlConnectionStringBuilder builder =
                new SqlConnectionStringBuilder
                {
                    DataSource = server,
                    InitialCatalog = DatabaseName,
                    IntegratedSecurity = true,
                    TrustServerCertificate = true,
                    ConnectTimeout = 15
                };

            return builder.ConnectionString;
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(GetConnectionString());
        }
    }
}
