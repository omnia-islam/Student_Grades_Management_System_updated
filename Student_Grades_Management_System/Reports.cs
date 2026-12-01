
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ClosedXML.Excel;
using Student_Grades_Management_System.Data;

namespace Student_Grades_Management_System
{
    public partial class Reports : Form
    {
        private static readonly Color BackgroundColor =
            Color.FromArgb(248, 244, 240);

        private static readonly Color WhiteColor = Color.White;

        private static readonly Color MainTextColor =
            Color.FromArgb(52, 68, 92);

        private static readonly Color MutedTextColor =
            Color.FromArgb(139, 119, 112);

        private static readonly Color BeigeColor =
            Color.FromArgb(218, 220, 238);

        private static readonly Color RoseColor =
            Color.FromArgb(205, 170, 174);

        private static readonly Color SageColor =
            Color.FromArgb(168, 181, 160);

        private static readonly Color GridAlternateColor =
            Color.FromArgb(248, 244, 240);

        private DataTable coursesTable = new DataTable();

        private Dictionary<int, decimal> studentGpas =
            new Dictionary<int, decimal>();

        private class CourseStatistics
        {
            public int Total { get; set; }
            public int Passed { get; set; }
            public int Failed { get; set; }

            public double PassRate { get; set; }
            public double FailRate { get; set; }

            public decimal? AverageScore { get; set; }
            public decimal? HighestScore { get; set; }
            public decimal? LowestScore { get; set; }
        }

        public Reports()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1000, 650);

            SetupReportsLayout();

            Resize += Reports_Resize;

            ApplyResponsiveLayout();

            btnDashboard.Click += btnDashboard_Click;
            btnStudents.Click += btnStudents_Click;
            btnCourses.Click += btnCourses_Click;
            btnGrades.Click += btnGrades_Click;
            btnLogout.Click += btnLogout_Click;

            btnRefresh.Click += btnRefresh_Click;
            btnExportExcel.Click += btnExportExcel_Click;
        }

        private void Reports_Resize(object? sender, EventArgs e)
        {
            ApplyResponsiveLayout();
        }

        // =========================================================
        // RESPONSIVE MAIN FORM LAYOUT
        // =========================================================

        private void ApplyResponsiveLayout()
        {
            if (pnlSidebar == null ||
                pnlHeader == null ||
                tlpCards == null ||
                pnlReportsTable == null ||
                ClientSize.Width <= 0 ||
                ClientSize.Height <= 0)
            {
                return;
            }

            int sidebarWidth = pnlSidebar.Width;

            int contentLeft = sidebarWidth + 10;
            int rightMargin = 28;

            int contentWidth = Math.Max(
                300,
                ClientSize.Width - contentLeft - rightMargin);

            pnlSidebar.SetBounds(
                0,
                0,
                sidebarWidth,
                ClientSize.Height);

            pnlHeader.SetBounds(
                contentLeft,
                1,
                contentWidth,
                58);

            tlpCards.SetBounds(
                contentLeft,
                95,
                contentWidth,
                113);

            int tableTop = 232;
            int bottomMargin = 28;

            int tableHeight = Math.Max(
                250,
                ClientSize.Height - tableTop - bottomMargin);

            pnlReportsTable.SetBounds(
                contentLeft,
                tableTop,
                contentWidth,
                tableHeight);

            tlpCards.PerformLayout();

            LayoutStatisticsCards();

            pnlReportsTable.PerformLayout();
        }

        // =========================================================
        // REPORTS DESIGN AND COLORS
        // =========================================================

        private void SetupReportsLayout()
        {
            BackColor = BackgroundColor;

            pnlSidebar.BackColor =
                Color.FromArgb(120, 100, 95);

            pnlSidebar.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left;

            pnlHeader.BackColor = WhiteColor;

            pnlHeader.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;

            pnlReportsTable.BackColor = WhiteColor;
            pnlReportsTable.BorderStyle = BorderStyle.None;

            pnlReportsTable.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            lblReportsTitle.Text =
                "Course Performance Reports";

            lblReportsTitle.ForeColor = MainTextColor;

            btnRefresh.Text = "Refresh";
            btnRefresh.BackColor = SageColor;
            btnRefresh.ForeColor = WhiteColor;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Cursor = Cursors.Hand;

            btnExportExcel.Text = "Export Excel";
            btnExportExcel.BackColor = RoseColor;
            btnExportExcel.ForeColor = MainTextColor;
            btnExportExcel.FlatStyle = FlatStyle.Flat;
            btnExportExcel.FlatAppearance.BorderSize = 0;
            btnExportExcel.Cursor = Cursors.Hand;

            tabCourses.BackColor = WhiteColor;

            tabCourses.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            btnRefresh.BringToFront();
            btnExportExcel.BringToFront();
            lblReportsTitle.BringToFront();

            StyleStatisticsCards();
        }

        // =========================================================
        // RESPONSIVE STATISTICS CARDS
        // =========================================================

        private void StyleStatisticsCards()
        {
            Panel[] cards =
            {
                pnlStudentsCard,
                pnlCoursesCard,
                pnlGradesCard,
                pnlAverageCard
            };

            foreach (Panel card in cards)
            {
                card.BackColor = WhiteColor;
                card.Dock = DockStyle.Fill;
                card.Margin = new Padding(6, 0, 6, 0);
            }

            Label[] titles =
            {
                lblStudentTitle,
                lblCoursesTitle,
                lblGradesTitle,
                lblAverageTitle
            };

            foreach (Label label in titles)
            {
                label.ForeColor = MainTextColor;

                label.Font = new Font(
                    "Segoe UI",
                    12F,
                    FontStyle.Bold);
            }

            lblTotalStudents.ForeColor = MutedTextColor;
            lblTotalCourses.ForeColor = MutedTextColor;
            lblTotalGrades.ForeColor = MutedTextColor;
            lblAverageScore.ForeColor = MutedTextColor;

            pnlStudentsCard.Resize += (s, e) =>
                LayoutStatisticsCard(
                    pnlStudentsCard,
                    picStudentsReport,
                    lblTotalStudents,
                    lblStudentTitle);

            pnlCoursesCard.Resize += (s, e) =>
                LayoutStatisticsCard(
                    pnlCoursesCard,
                    picCoursesReport,
                    lblTotalCourses,
                    lblCoursesTitle);

            pnlGradesCard.Resize += (s, e) =>
                LayoutStatisticsCard(
                    pnlGradesCard,
                    picGradesReport,
                    lblTotalGrades,
                    lblGradesTitle);

            pnlAverageCard.Resize += (s, e) =>
                LayoutStatisticsCard(
                    pnlAverageCard,
                    picAverageReport,
                    lblAverageScore,
                    lblAverageTitle);

            LayoutStatisticsCards();
        }

        private void LayoutStatisticsCards()
        {
            LayoutStatisticsCard(
                pnlStudentsCard,
                picStudentsReport,
                lblTotalStudents,
                lblStudentTitle);

            LayoutStatisticsCard(
                pnlCoursesCard,
                picCoursesReport,
                lblTotalCourses,
                lblCoursesTitle);

            LayoutStatisticsCard(
                pnlGradesCard,
                picGradesReport,
                lblTotalGrades,
                lblGradesTitle);

            LayoutStatisticsCard(
                pnlAverageCard,
                picAverageReport,
                lblAverageScore,
                lblAverageTitle);
        }

        private void LayoutStatisticsCard(
            Panel card,
            PictureBox picture,
            Label categoryLabel,
            Label valueLabel)
        {
            if (card == null ||
                picture == null ||
                categoryLabel == null ||
                valueLabel == null ||
                card.ClientSize.Width <= 0)
            {
                return;
            }

            picture.Left = Math.Max(
                0,
                (card.ClientSize.Width - picture.Width) / 2);

            categoryLabel.Left = Math.Max(
                0,
                (card.ClientSize.Width - categoryLabel.Width) / 2);

            valueLabel.Left = Math.Max(
                0,
                (card.ClientSize.Width - valueLabel.Width) / 2);
        }

        // =========================================================
        // LOAD REPORTS
        // =========================================================

        private void Reports_Load(object? sender, EventArgs e)
        {
            LoadReportStatistics();
            LoadCourseReports();

            ApplyResponsiveLayout();
        }

        private bool LoadReportStatistics()
        {
            try
            {
                using SqlConnection connection =
                    DatabaseConnection.GetConnection();

                connection.Open();

                string query = @"
                    SELECT
                        (SELECT COUNT(*) FROM Students) AS TotalStudents,
                        (SELECT COUNT(*) FROM Courses) AS TotalCourses,
                        (SELECT COUNT(*) FROM Grades) AS TotalGrades,
                        (SELECT ISNULL(AVG(Score), 0)
                         FROM Grades) AS AverageScore;";

                using SqlCommand command =
                    new SqlCommand(query, connection);

                using SqlDataReader reader =
                    command.ExecuteReader();

                if (reader.Read())
                {
                    lblStudentTitle.Text =
                        reader["TotalStudents"].ToString() ?? "0";

                    lblCoursesTitle.Text =
                        reader["TotalCourses"].ToString() ?? "0";

                    lblGradesTitle.Text =
                        reader["TotalGrades"].ToString() ?? "0";

                    decimal averageScore =
                        Convert.ToDecimal(reader["AverageScore"]);

                    lblAverageTitle.Text =
                        averageScore.ToString("0.00");

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load statistics:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        private bool LoadCourseReports()
        {
            try
            {
                LoadStudentGpas();

                using SqlConnection connection =
                    DatabaseConnection.GetConnection();

                string query = @"
                    SELECT CourseID, CourseCode, CourseName
                    FROM Courses
                    ORDER BY CourseCode;";

                using SqlDataAdapter adapter =
                    new SqlDataAdapter(query, connection);

                DataTable loadedCourses = new DataTable();
                adapter.Fill(loadedCourses);

                coursesTable = loadedCourses;
                tabCourses.TabPages.Clear();

                foreach (DataRow course in coursesTable.Rows)
                {
                    int courseID =
                        Convert.ToInt32(course["CourseID"]);

                    string courseCode =
                        Convert.ToString(course["CourseCode"]) ?? "";

                    string courseName =
                        Convert.ToString(course["CourseName"]) ?? "";

                    TabPage page = new TabPage
                    {
                        Text = courseCode,
                        BackColor = WhiteColor,
                        ForeColor = MainTextColor,
                        Tag = courseID,
                        Padding = new Padding(3)
                    };

                    CreateCourseReport(
                        page,
                        courseID,
                        courseName);

                    tabCourses.TabPages.Add(page);
                }

                if (coursesTable.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No courses were found in the database.",
                        "Reports",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load course reports:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        // =========================================================
        // CUMULATIVE GPA CALCULATION
        // =========================================================

        private void LoadStudentGpas()
        {
            studentGpas.Clear();

            Dictionary<int, decimal> weightedPoints =
                new Dictionary<int, decimal>();

            Dictionary<int, decimal> totalCredits =
                new Dictionary<int, decimal>();

            using SqlConnection connection =
                DatabaseConnection.GetConnection();

            connection.Open();

            // Correct database column name: CreditHours
            string query = @"
                SELECT
                    G.StudentID,
                    G.Score,
                    C.CreditHours
                FROM Grades AS G
                INNER JOIN Courses AS C
                    ON G.CourseID = C.CourseID
                WHERE
                    G.Score IS NOT NULL
                    AND C.CreditHours IS NOT NULL
                    AND C.CreditHours > 0;";

            using SqlCommand command =
                new SqlCommand(query, connection);

            using SqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                if (reader["StudentID"] == DBNull.Value ||
                    reader["Score"] == DBNull.Value ||
                    reader["CreditHours"] == DBNull.Value)
                {
                    continue;
                }

                int studentID =
                    Convert.ToInt32(reader["StudentID"]);

                decimal score =
                    Convert.ToDecimal(reader["Score"]);

                decimal credits =
                    Convert.ToDecimal(reader["CreditHours"]);

                if (credits <= 0)
                    continue;

                decimal gradePoints =
                    GetGradePoints(score);

                if (!weightedPoints.ContainsKey(studentID))
                {
                    weightedPoints[studentID] = 0;
                    totalCredits[studentID] = 0;
                }

                weightedPoints[studentID] +=
                    gradePoints * credits;

                totalCredits[studentID] += credits;
            }

            foreach (KeyValuePair<int, decimal> item in weightedPoints)
            {
                int studentID = item.Key;

                decimal credits = totalCredits[studentID];

                if (credits > 0)
                {
                    studentGpas[studentID] =
                        item.Value / credits;
                }
            }
        }

        private decimal GetGradePoints(decimal score)
        {
            // Keep this mapping identical to the Dashboard GPA calculation.
            if (score >= 90) return 4.0m;
            if (score >= 85) return 3.7m;
            if (score >= 80) return 3.3m;
            if (score >= 75) return 3.0m;
            if (score >= 70) return 2.7m;
            if (score >= 65) return 2.4m;
            if (score >= 60) return 2.0m;
            if (score >= 50) return 1.0m;
            return 0.0m;
        }

        // =========================================================
        // COURSE STATISTICS
        // =========================================================

        private CourseStatistics CalculateCourseStatistics(
            DataTable grades)
        {
            CourseStatistics statistics = new CourseStatistics();

            statistics.Total = grades.Rows.Count;

            decimal totalScore = 0;
            int scoredStudents = 0;

            foreach (DataRow row in grades.Rows)
            {
                string status =
                    Convert.ToString(row["Status"]) ?? "";

                if (string.Equals(
                    status,
                    "Passed",
                    StringComparison.OrdinalIgnoreCase))
                {
                    statistics.Passed++;
                }
                else if (string.Equals(
                    status,
                    "Failed",
                    StringComparison.OrdinalIgnoreCase))
                {
                    statistics.Failed++;
                }

                if (row["Score"] != DBNull.Value)
                {
                    decimal score =
                        Convert.ToDecimal(row["Score"]);

                    totalScore += score;
                    scoredStudents++;

                    if (!statistics.HighestScore.HasValue ||
                        score > statistics.HighestScore.Value)
                    {
                        statistics.HighestScore = score;
                    }

                    if (!statistics.LowestScore.HasValue ||
                        score < statistics.LowestScore.Value)
                    {
                        statistics.LowestScore = score;
                    }
                }
            }

            if (statistics.Total > 0)
            {
                statistics.PassRate =
                    statistics.Passed * 100.0 / statistics.Total;

                statistics.FailRate =
                    statistics.Failed * 100.0 / statistics.Total;
            }

            if (scoredStudents > 0)
            {
                statistics.AverageScore =
                    totalScore / scoredStudents;
            }

            return statistics;
        }

        // =========================================================
        // CREATE COURSE REPORT
        // =========================================================

        private void CreateCourseReport(
            TabPage page,
            int courseID,
            string courseName)
        {
            DataTable grades = LoadCourseGrades(courseID);

            CourseStatistics statistics =
                CalculateCourseStatistics(grades);

            Label lblCourseName = new Label
            {
                Text = courseName,
                Location = new Point(15, 7),
                Size = new Size(740, 22),
                Font = new Font(
                    "Segoe UI",
                    9.5F,
                    FontStyle.Bold),
                ForeColor = MainTextColor,
                BackColor = WhiteColor,
                AutoEllipsis = true
            };

            Label lblPassed = CreateStatisticLabel(
                $"Passed: {statistics.Passed} ({statistics.PassRate:0.0}%)",
                Color.FromArgb(101, 125, 94));

            Label lblFailed = CreateStatisticLabel(
                $"Failed: {statistics.Failed} ({statistics.FailRate:0.0}%)",
                Color.FromArgb(169, 116, 116));

            Label lblTotal = CreateStatisticLabel(
                $"Total Students: {statistics.Total}",
                MainTextColor);

            string averageText =
                statistics.AverageScore.HasValue
                ? statistics.AverageScore.Value.ToString("0.00")
                : "N/A";

            string highestText =
                statistics.HighestScore.HasValue
                ? statistics.HighestScore.Value.ToString("0.00")
                : "N/A";

            string lowestText =
                statistics.LowestScore.HasValue
                ? statistics.LowestScore.Value.ToString("0.00")
                : "N/A";

            Label lblAverage = CreateStatisticLabel(
                $"Average: {averageText}",
                MainTextColor);

            Label lblHighest = CreateStatisticLabel(
                $"Highest: {highestText}",
                Color.FromArgb(101, 125, 94));

            Label lblLowest = CreateStatisticLabel(
                $"Lowest: {lowestText}",
                Color.FromArgb(169, 116, 116));

            Panel chartPanel = new Panel
            {
                Name = "pnlCourseChart_" + courseID,
                Location = new Point(15, 84),
                Size = new Size(735, 30),
                BackColor = WhiteColor,
                BorderStyle = BorderStyle.None,
                Padding = Padding.Empty,
                Tag = new int[]
                {
                    statistics.Passed,
                    statistics.Failed
                },
                Anchor =
                    AnchorStyles.Top |
                    AnchorStyles.Left |
                    AnchorStyles.Right
            };

            chartPanel.Paint += CourseChart_Paint;

            DataGridView grid = CreateGradesGrid();

            grid.Name = "dgvCourseGrades_" + courseID;
            grid.Location = new Point(15, 122);
            grid.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            grid.DataSource = grades;

            page.Controls.Add(lblCourseName);
            page.Controls.Add(lblPassed);
            page.Controls.Add(lblFailed);
            page.Controls.Add(lblTotal);
            page.Controls.Add(lblAverage);
            page.Controls.Add(lblHighest);
            page.Controls.Add(lblLowest);
            page.Controls.Add(chartPanel);
            page.Controls.Add(grid);

            page.Tag = new CourseReportLayout
            {
                CourseName = lblCourseName,
                Passed = lblPassed,
                Failed = lblFailed,
                Total = lblTotal,
                Average = lblAverage,
                Highest = lblHighest,
                Lowest = lblLowest,
                Chart = chartPanel,
                Grid = grid
            };

            page.Resize += CourseReportPage_Resize;

            LayoutCourseReport(page);
        }

        private class CourseReportLayout
        {
            public Label CourseName { get; set; } = null!;
            public Label Passed { get; set; } = null!;
            public Label Failed { get; set; } = null!;
            public Label Total { get; set; } = null!;
            public Label Average { get; set; } = null!;
            public Label Highest { get; set; } = null!;
            public Label Lowest { get; set; } = null!;
            public Panel Chart { get; set; } = null!;
            public DataGridView Grid { get; set; } = null!;
        }

        private Label CreateStatisticLabel(
            string text,
            Color foreColor)
        {
            return new Label
            {
                Text = text,
                Location = Point.Empty,
                Size = new Size(200, 20),
                Font = new Font(
                    "Segoe UI",
                    8F,
                    FontStyle.Bold),
                ForeColor = foreColor,
                BackColor = WhiteColor,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private void CourseReportPage_Resize(
            object? sender,
            EventArgs e)
        {
            if (sender is TabPage page)
                LayoutCourseReport(page);
        }

        private void LayoutCourseReport(TabPage page)
        {
            if (page.Tag is not CourseReportLayout layout)
                return;

            const int sideMargin = 15;
            const int columnGap = 12;

            int availableWidth =
                Math.Max(300, page.ClientSize.Width - (sideMargin * 2));

            int columnWidth =
                Math.Max(
                    80,
                    (availableWidth - (columnGap * 2)) / 3);

            int column1 = sideMargin;
            int column2 = sideMargin + columnWidth + columnGap;
            int column3 = sideMargin +
                          (columnWidth + columnGap) * 2;

            layout.CourseName.Location =
                new Point(sideMargin, 7);

            layout.CourseName.Width = availableWidth;

            layout.Passed.SetBounds(
                column1, 34, columnWidth, 20);

            layout.Failed.SetBounds(
                column2, 34, columnWidth, 20);

            layout.Total.SetBounds(
                column3, 34, columnWidth, 20);

            layout.Average.SetBounds(
                column1, 57, columnWidth, 20);

            layout.Highest.SetBounds(
                column2, 57, columnWidth, 20);

            layout.Lowest.SetBounds(
                column3, 57, columnWidth, 20);

            int chartY = 85;
            int chartHeight = 30;
            int gridY = 123;

            layout.Chart.SetBounds(
                sideMargin,
                chartY,
                availableWidth,
                chartHeight);

            layout.Grid.SetBounds(
                sideMargin,
                gridY,
                availableWidth,
                Math.Max(
                    100,
                    page.ClientSize.Height - gridY - 10));

            layout.Chart.Invalidate();
        }

        // =========================================================
        // LOAD COURSE GRADES
        // =========================================================

        private DataTable LoadCourseGrades(int courseID)
        {
            using SqlConnection connection =
                DatabaseConnection.GetConnection();

            string query = @"
                SELECT
                    S.StudentID,
                    S.FullName AS StudentName,
                    G.Score,
                    CASE
                            WHEN G.Score IS NULL THEN NULL
                            WHEN G.Score >= 95 THEN N'A+'
                            WHEN G.Score >= 90 THEN N'A'
                            WHEN G.Score >= 85 THEN N'B+'
                            WHEN G.Score >= 80 THEN N'B'
                            WHEN G.Score >= 75 THEN N'C+'
                            WHEN G.Score >= 70 THEN N'C'
                            WHEN G.Score >= 50 THEN N'D'
                            ELSE N'F'
                        END AS LetterGrade,
                    CASE WHEN G.Score IS NULL THEN NULL
                         WHEN G.Score >= 50 THEN N'Passed' ELSE N'Failed' END AS Status
                FROM Students AS S
                LEFT JOIN Grades AS G
                    ON S.StudentID = G.StudentID
                    AND G.CourseID = @CourseID
                ORDER BY S.StudentID ASC;";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@CourseID",
                SqlDbType.Int).Value = courseID;

            using SqlDataAdapter adapter =
                new SqlDataAdapter(command);

            DataTable table = new DataTable();
            adapter.Fill(table);

            DataColumn gpaColumn =
                new DataColumn("GPA", typeof(decimal));

            table.Columns.Add(gpaColumn);

            foreach (DataRow row in table.Rows)
            {
                if (row["StudentID"] == DBNull.Value)
                {
                    row["GPA"] = DBNull.Value;
                    continue;
                }

                int studentID =
                    Convert.ToInt32(row["StudentID"]);

                if (studentGpas.TryGetValue(
                    studentID,
                    out decimal gpa))
                {
                    row["GPA"] = gpa;
                }
                else
                {
                    row["GPA"] = DBNull.Value;
                }
            }

            return table;
        }

        // =========================================================
        // GRADES DATA GRID
        // =========================================================

        private DataGridView CreateGradesGrid()
        {
            DataGridView grid = new DataGridView
            {
                AutoGenerateColumns = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = WhiteColor,
                BorderStyle = BorderStyle.None,
                GridColor = BeigeColor,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 8.5F),
                RowTemplate = { Height = 25 },
                ScrollBars = ScrollBars.Vertical,
                AutoSizeRowsMode =
                    DataGridViewAutoSizeRowsMode.None
            };

            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                BeigeColor;

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                MainTextColor;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    8.5F,
                    FontStyle.Bold);

            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                BeigeColor;

            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                MainTextColor;

            grid.DefaultCellStyle.BackColor = WhiteColor;
            grid.DefaultCellStyle.ForeColor = MainTextColor;

            grid.DefaultCellStyle.SelectionBackColor =
                RoseColor;

            grid.DefaultCellStyle.SelectionForeColor =
                MainTextColor;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                GridAlternateColor;

            grid.AlternatingRowsDefaultCellStyle.ForeColor =
                MainTextColor;

            grid.RowHeadersDefaultCellStyle.BackColor =
                BackgroundColor;

            AddGridColumn(
                grid,
                "StudentID",
                "StudentID",
                "Student ID");

            AddGridColumn(
                grid,
                "StudentName",
                "StudentName",
                "Student Name");

            DataGridViewTextBoxColumn scoreColumn =
                AddGridColumn(
                    grid,
                    "Score",
                    "Score",
                    "Score");

            scoreColumn.DefaultCellStyle.Format = "0.00";
            scoreColumn.DefaultCellStyle.NullValue = "N/A";

            AddGridColumn(
                grid,
                "LetterGrade",
                "LetterGrade",
                "Letter Grade");

            AddGridColumn(
                grid,
                "Status",
                "Status",
                "Status");

            DataGridViewTextBoxColumn gpaColumn =
                AddGridColumn(
                    grid,
                    "GPA",
                    "GPA",
                    "Cumulative GPA");

            gpaColumn.DefaultCellStyle.Format = "0.00";
            gpaColumn.DefaultCellStyle.NullValue = "N/A";

            return grid;
        }

        private DataGridViewTextBoxColumn AddGridColumn(
            DataGridView grid,
            string columnName,
            string dataPropertyName,
            string headerText)
        {
            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn
                {
                    Name = columnName,
                    DataPropertyName = dataPropertyName,
                    HeaderText = headerText,
                    ReadOnly = true,
                    SortMode =
                        DataGridViewColumnSortMode.NotSortable
                };

            grid.Columns.Add(column);

            return column;
        }

        // =========================================================
        // COURSE CHART
        // =========================================================

        private void CourseChart_Paint(
            object? sender,
            PaintEventArgs e)
        {
            if (sender is not Panel panel ||
                panel.Tag is not int[] values ||
                values.Length < 2)
            {
                return;
            }

            int passed = values[0];
            int failed = values[1];
            int total = passed + failed;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = panel.ClientRectangle;

            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            g.Clear(WhiteColor);

            if (total == 0)
            {
                using Font emptyFont =
                    new Font("Segoe UI", 8F, FontStyle.Italic);

                using SolidBrush emptyBrush =
                    new SolidBrush(MutedTextColor);

                g.DrawString(
                    "No grades available",
                    emptyFont,
                    emptyBrush,
                    bounds.X + 5,
                    bounds.Y + 5);

                return;
            }

            int passedWidth = (int)Math.Round(
                bounds.Width * (passed / (double)total));

            passedWidth = Math.Max(
                0,
                Math.Min(bounds.Width, passedWidth));

            int failedWidth = bounds.Width - passedWidth;

            using SolidBrush passedBrush =
                new SolidBrush(SageColor);

            using SolidBrush failedBrush =
                new SolidBrush(RoseColor);

            if (passedWidth > 0)
            {
                g.FillRectangle(
                    passedBrush,
                    bounds.X,
                    bounds.Y,
                    passedWidth,
                    bounds.Height);
            }

            if (failedWidth > 0)
            {
                g.FillRectangle(
                    failedBrush,
                    bounds.X + passedWidth,
                    bounds.Y,
                    failedWidth,
                    bounds.Height);
            }

            using Font labelFont =
                new Font("Segoe UI", 8F, FontStyle.Bold);

            using SolidBrush passedLabelBrush =
                new SolidBrush(Color.FromArgb(65, 75, 62));

            using SolidBrush failedLabelBrush =
                new SolidBrush(Color.White);

            if (passedWidth >= 65)
            {
                g.DrawString(
                    $"Passed {passed}",
                    labelFont,
                    passedLabelBrush,
                    bounds.X + 5,
                    bounds.Y + 7);
            }

            if (failedWidth >= 65)
            {
                g.DrawString(
                    $"Failed {failed}",
                    labelFont,
                    failedLabelBrush,
                    bounds.X + passedWidth + 5,
                    bounds.Y + 7);
            }
        }

        // =========================================================
        // REFRESH
        // =========================================================

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            bool statisticsLoaded = LoadReportStatistics();
            bool coursesLoaded = LoadCourseReports();

            if (statisticsLoaded && coursesLoaded)
            {
                MessageBox.Show(
                    "All course reports have been refreshed successfully.",
                    "Refresh",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // =========================================================
        // EXPORT TO EXCEL
        // =========================================================

        private void btnExportExcel_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                if (coursesTable.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "There are no courses to export.",
                        "Export Excel",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                using SaveFileDialog dialog = new SaveFileDialog
                {
                    Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                    FileName = "Student_Grades_Report.xlsx",
                    Title = "Export Course Reports"
                };

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                LoadStudentGpas();

                using XLWorkbook workbook = new XLWorkbook();

                HashSet<string> usedNames =
                    new HashSet<string>(
                        StringComparer.OrdinalIgnoreCase);

                foreach (DataRow course in coursesTable.Rows)
                {
                    int courseID =
                        Convert.ToInt32(course["CourseID"]);

                    string courseCode =
                        Convert.ToString(course["CourseCode"]) ?? "";

                    string courseName =
                        Convert.ToString(course["CourseName"]) ?? "";

                    string sheetName =
                        GetUniqueSheetName(
                            courseCode,
                            usedNames);

                    IXLWorksheet sheet =
                        workbook.Worksheets.Add(sheetName);

                    DataTable grades =
                        LoadCourseGrades(courseID);

                    CourseStatistics statistics =
                        CalculateCourseStatistics(grades);

                    sheet.Cell(1, 1).Value = courseName;

                    sheet.Cell(2, 1).Value = "Total Students";
                    sheet.Cell(2, 2).Value = statistics.Total;

                    sheet.Cell(3, 1).Value = "Passed";
                    sheet.Cell(3, 2).Value = statistics.Passed;

                    sheet.Cell(4, 1).Value = "Failed";
                    sheet.Cell(4, 2).Value = statistics.Failed;

                    sheet.Cell(5, 1).Value = "Pass Rate";
                    sheet.Cell(5, 2).Value =
                        statistics.PassRate / 100.0;

                    sheet.Cell(5, 2).Style.NumberFormat.Format =
                        "0.0%";

                    sheet.Cell(6, 1).Value = "Fail Rate";
                    sheet.Cell(6, 2).Value =
                        statistics.FailRate / 100.0;

                    sheet.Cell(6, 2).Style.NumberFormat.Format =
                        "0.0%";

                    sheet.Cell(7, 1).Value = "Average Score";
                    sheet.Cell(7, 2).Value =
                        statistics.AverageScore.HasValue
                        ? (double)statistics.AverageScore.Value
                        : "N/A";

                    sheet.Cell(8, 1).Value = "Highest Score";
                    sheet.Cell(8, 2).Value =
                        statistics.HighestScore.HasValue
                        ? (double)statistics.HighestScore.Value
                        : "N/A";

                    sheet.Cell(9, 1).Value = "Lowest Score";
                    sheet.Cell(9, 2).Value =
                        statistics.LowestScore.HasValue
                        ? (double)statistics.LowestScore.Value
                        : "N/A";

                    sheet.Cell(11, 1).Value = "Student ID";
                    sheet.Cell(11, 2).Value = "Student Name";
                    sheet.Cell(11, 3).Value = "Score";
                    sheet.Cell(11, 4).Value = "Letter Grade";
                    sheet.Cell(11, 5).Value = "Status";
                    sheet.Cell(11, 6).Value = "Cumulative GPA";

                    for (int i = 0; i < grades.Rows.Count; i++)
                    {
                        DataRow row = grades.Rows[i];
                        int excelRow = i + 12;

                        if (row["StudentID"] == DBNull.Value)
                        {
                            sheet.Cell(excelRow, 1).Value = "N/A";
                        }
                        else
                        {
                            sheet.Cell(excelRow, 1).Value =
                                Convert.ToInt32(row["StudentID"]);
                        }

                        sheet.Cell(excelRow, 2).Value =
                            Convert.ToString(row["StudentName"]) ?? "";

                        if (row["Score"] == DBNull.Value)
                        {
                            sheet.Cell(excelRow, 3).Value = "N/A";
                        }
                        else
                        {
                            sheet.Cell(excelRow, 3).Value =
                                Convert.ToDouble(row["Score"]);
                        }

                        sheet.Cell(excelRow, 4).Value =
                            Convert.ToString(row["LetterGrade"]) ?? "";

                        sheet.Cell(excelRow, 5).Value =
                            Convert.ToString(row["Status"]) ?? "";

                        if (row["GPA"] == DBNull.Value)
                        {
                            sheet.Cell(excelRow, 6).Value = "N/A";
                        }
                        else
                        {
                            sheet.Cell(excelRow, 6).Value =
                                Convert.ToDouble(row["GPA"]);

                            sheet.Cell(excelRow, 6)
                                .Style.NumberFormat.Format = "0.00";
                        }
                    }

                    var titleRange =
                        sheet.Range(1, 1, 1, 6);

                    titleRange.Merge();
                    titleRange.Style.Font.Bold = true;
                    titleRange.Style.Font.FontSize = 14;
                    titleRange.Style.Font.FontColor =
                        XLColor.FromArgb(52, 68, 92);

                    titleRange.Style.Fill.BackgroundColor =
                        XLColor.FromArgb(218, 220, 238);

                    var summaryRange =
                        sheet.Range(2, 1, 9, 2);

                    summaryRange.Style.Font.FontSize = 10;
                    summaryRange.Style.Font.FontColor =
                        XLColor.FromArgb(52, 68, 92);

                    sheet.Range(2, 1, 9, 1)
                        .Style.Font.Bold = true;

                    sheet.Range(2, 1, 9, 2)
                        .Style.Fill.BackgroundColor =
                        XLColor.FromArgb(248, 244, 240);

                    var headerRange =
                        sheet.Range(11, 1, 11, 6);

                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Font.FontColor =
                        XLColor.FromArgb(52, 68, 92);

                    headerRange.Style.Fill.BackgroundColor =
                        XLColor.FromArgb(218, 220, 238);

                    sheet.Columns().AdjustToContents();
                    sheet.SheetView.FreezeRows(11);
                }

                workbook.SaveAs(dialog.FileName);

                MessageBox.Show(
                    "Excel report exported successfully.",
                    "Export Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Excel export failed:\n\n" + ex.Message,
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private string GetUniqueSheetName(
            string originalName,
            HashSet<string> usedNames)
        {
            string name =
                string.IsNullOrWhiteSpace(originalName)
                ? "Course"
                : originalName;

            char[] invalidCharacters =
                { ':', '\\', '/', '?', '*', '[', ']' };

            foreach (char character in invalidCharacters)
                name = name.Replace(character, '_');

            name = name.Trim();

            if (name.Length > 31)
                name = name.Substring(0, 31);

            string baseName = name;
            int counter = 1;

            while (usedNames.Contains(name))
            {
                string suffix = "_" + counter++;
                int allowedLength = 31 - suffix.Length;

                name = baseName.Substring(
                    0,
                    Math.Min(baseName.Length, allowedLength))
                    + suffix;
            }

            usedNames.Add(name);

            return name;
        }

        // =========================================================
        // NAVIGATION
        // =========================================================

        private void btnDashboard_Click(
            object? sender,
            EventArgs e)
        {
            Close();
        }

        private void btnStudents_Click(
            object? sender,
            EventArgs e)
        {
            Hide();

            using (StudentsForm form = new StudentsForm())
            {
                form.ShowDialog(this);
            }

            Show();
        }

        private void btnCourses_Click(
            object? sender,
            EventArgs e)
        {
            Hide();

            using (Courses form = new Courses())
            {
                form.ShowDialog(this);
            }

            Show();
        }

        private void btnGrades_Click(
            object? sender,
            EventArgs e)
        {
            Hide();

            using (GradesForm form = new GradesForm())
            {
                form.ShowDialog(this);
            }

            Show();
        }

        private void btnLogout_Click(
            object? sender,
            EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                Application.Exit();
        }
    }
}
