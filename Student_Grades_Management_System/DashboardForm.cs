
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Student_Grades_Management_System.Data;

namespace Student_Grades_Management_System
{
    public partial class DashboardForm : Form
    {
        private const int SidebarWidth = 202;
        private const int MainLeft = 207;
        private const int MainRightMargin = 12;
        private const int MainTop = 71;
        private const int MainBottomMargin = 18;

        public DashboardForm()
        {
            InitializeComponent();

            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            MinimumSize = new Size(1000, 650);

            // Navigation events
            btnStudents.Click += btnStudents_Click;
            btnGrades.Click += btnGrades_Click;
            btnCourses.Click += btnCourses_Click;
            btnReports.Click += btnReports_Click;

            // Logout event
            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;

            // Responsive layout
            Resize += DashboardForm_Resize;
            ApplyResponsiveLayout();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            ApplyResponsiveLayout();
            LoadDashboardData();
        }

        // =========================
        // RESPONSIVE LAYOUT
        // =========================

        private void DashboardForm_Resize(object sender, EventArgs e)
        {
            ApplyResponsiveLayout();
        }

        private void ApplyResponsiveLayout()
        {
            if (pnlSidebar == null ||
                pnlHeader == null ||
                pnlContent == null ||
                pnlRecentGrades == null)
            {
                return;
            }

            int formWidth = ClientSize.Width;
            int formHeight = ClientSize.Height;

            int mainWidth = Math.Max(
                500,
                formWidth - MainLeft - MainRightMargin
            );

            pnlSidebar.SetBounds(
                0, 0, SidebarWidth, formHeight
            );

            pnlHeader.SetBounds(
                MainLeft - 2,
                0,
                Math.Max(500, formWidth - MainLeft + 2),
                64
            );

            int availableHeight =
                formHeight - MainTop - MainBottomMargin;

            int cardsAreaHeight = (int)(availableHeight * 0.425);

            cardsAreaHeight = Math.Max(
                250,
                Math.Min(cardsAreaHeight, availableHeight - 180)
            );

            int recentTop = MainTop + cardsAreaHeight + 18;

            int recentHeight = Math.Max(
                150,
                formHeight - recentTop - MainBottomMargin
            );

            pnlContent.SetBounds(
                MainLeft, MainTop, mainWidth, cardsAreaHeight
            );

            pnlRecentGrades.SetBounds(
                MainLeft, recentTop, mainWidth, recentHeight
            );

            int cardMargin = 18;
            int cardGap = 24;

            int cardWidth = Math.Max(
                200,
                (pnlContent.ClientSize.Width -
                 (cardMargin * 2) - cardGap) / 2
            );

            int cardHeight = Math.Max(
                100,
                (pnlContent.ClientSize.Height -
                 (cardMargin * 2) - 16) / 2
            );

            int rightCardX = cardMargin + cardWidth + cardGap;
            int secondRowY = cardMargin + cardHeight + 16;

            pnlStudentsCard.SetBounds(
                cardMargin, cardMargin, cardWidth, cardHeight
            );

            pnlCoursesCard.SetBounds(
                rightCardX, cardMargin, cardWidth, cardHeight
            );

            pnlGradesCard.SetBounds(
                cardMargin, secondRowY, cardWidth, cardHeight
            );

            pnlGPACard.SetBounds(
                rightCardX, secondRowY, cardWidth, cardHeight
            );

            LayoutCard(
                pnlStudentsCard,
                lblStudentsTitle,
                lblStudentsCount,
                lblStudentsDescription,
                picTotalStudents,
                8,
                57
            );

            LayoutCard(
                pnlCoursesCard,
                lblCoursesTitle,
                lblCoursesCount,
                lblCoursesDescription,
                picTotalCourses,
                10,
                59
            );

            LayoutCard(
                pnlGradesCard,
                lblGradesTitle,
                lblGradesCount,
                lblGradesDescription,
                picTotalGrades,
                15,
                66
            );

            LayoutCard(
                pnlGPACard,
                lblGPATitle,
                lblAverageGPA,
                lblGPADescription,
                picAverageGPA,
                17,
                66
            );

            lblRecentGrades.Location = new Point(
                Math.Max(
                    10,
                    (pnlRecentGrades.ClientSize.Width -
                     lblRecentGrades.Width) / 2
                ),
                10
            );

            dgvRecentGrades.SetBounds(
                3,
                56,
                Math.Max(100, pnlRecentGrades.ClientSize.Width - 6),
                Math.Max(80, pnlRecentGrades.ClientSize.Height - 59)
            );

            dgvRecentGrades.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            lblAdminName.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            picAdmin.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            lblAdminName.Location = new Point(
                pnlHeader.ClientSize.Width - lblAdminName.Width - 40,
                15
            );

            picAdmin.Location = new Point(
                pnlHeader.ClientSize.Width - picAdmin.Width - 4,
                17
            );

            btnDashboard.Width = SidebarWidth;
            btnStudents.Width = SidebarWidth;
            btnCourses.Width = SidebarWidth;
            btnGrades.Width = SidebarWidth - 3;
            btnReports.Width = SidebarWidth - 3;
            btnLogout.Width = SidebarWidth - 3;

            btnLogout.Location = new Point(
                3,
                pnlSidebar.ClientSize.Height - btnLogout.Height - 25
            );

            picLogout.Location = new Point(
                3,
                btnLogout.Top + (btnLogout.Height - picLogout.Height) / 2
            );

            pnlSidebar.PerformLayout();
        }

        private void LayoutCard(
            Panel card,
            Label title,
            Label count,
            Label description,
            PictureBox picture,
            int titleTop,
            int countTop)
        {
            int cardWidth = card.ClientSize.Width;
            int cardHeight = card.ClientSize.Height;

            int imageSize = Math.Max(
                65,
                Math.Min(91, cardHeight - 45)
            );

            picture.Size = new Size(imageSize, imageSize);

            picture.Location = new Point(
                18,
                Math.Max(10, (cardHeight - imageSize) / 2)
            );

            title.Location = new Point(
                Math.Max(120, cardWidth - title.Width - 36),
                titleTop
            );

            count.Location = new Point(
                Math.Max(120, cardWidth - count.Width - 78),
                countTop
            );

            description.Location = new Point(
                Math.Max(120, cardWidth - description.Width - 32),
                Math.Max(10, cardHeight - description.Height - 10)
            );
        }

        // =========================
        // NAVIGATION
        // =========================

        private void btnStudents_Click(object sender, EventArgs e)
        {
            Hide();

            using (StudentsForm studentsForm = new StudentsForm())
            {
                studentsForm.ShowDialog(this);
            }

            if (!IsDisposed)
            {
                Show();
                LoadDashboardData();
            }
        }

        private void btnGrades_Click(object sender, EventArgs e)
        {
            Hide();

            using (GradesForm gradesForm = new GradesForm())
            {
                gradesForm.ShowDialog(this);
            }

            if (!IsDisposed)
            {
                Show();
                LoadDashboardData();
            }
        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            Hide();

            using (Courses coursesForm = new Courses())
            {
                coursesForm.ShowDialog(this);
            }

            if (!IsDisposed)
            {
                Show();
                LoadDashboardData();
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            Hide();

            using (Reports reportsForm = new Reports())
            {
                reportsForm.ShowDialog(this);
            }

            if (!IsDisposed)
            {
                Show();
                LoadDashboardData();
            }
        }

        // =========================
        // LOGOUT
        // =========================

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Close();
            }
        }

        // =========================
        // LOAD DASHBOARD DATA
        // =========================

        private void LoadDashboardData()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    if (connection.Database != "StudentGradesDB")
                    {
                        MessageBox.Show(
                            "The application is connected to the wrong database: "
                            + connection.Database,
                            "Database Warning",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        return;
                    }

                    LoadStatistics(connection);
                    LoadRecentGrades(connection);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Dashboard data could not be loaded.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================
        // STATISTICS
        // =========================

        private void LoadStatistics(SqlConnection connection)
        {
            string query = @"
                SELECT
                    (SELECT COUNT(*) FROM Students) AS TotalStudents,
                    (SELECT COUNT(*) FROM Courses) AS TotalCourses,
                    (SELECT COUNT(*) FROM Grades) AS TotalGrades,
                    (
                        SELECT AVG(
                            CASE
                                WHEN Score >= 90 THEN 4.0
                                WHEN Score >= 85 THEN 3.7
                                WHEN Score >= 80 THEN 3.3
                                WHEN Score >= 75 THEN 3.0
                                WHEN Score >= 70 THEN 2.7
                                WHEN Score >= 65 THEN 2.4
                                WHEN Score >= 60 THEN 2.0
                                WHEN Score >= 50 THEN 1.0
                                ELSE 0.0
                            END
                        )
                        FROM Grades
                    ) AS AverageGPA;";

            using (SqlCommand command =
                new SqlCommand(query, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    lblStudentsCount.Text =
                        Convert.ToString(reader["TotalStudents"]);

                    lblCoursesCount.Text =
                        Convert.ToString(reader["TotalCourses"]);

                    lblGradesCount.Text =
                        Convert.ToString(reader["TotalGrades"]);

                    lblAverageGPA.Text =
                        reader["AverageGPA"] == DBNull.Value
                        ? "0.00"
                        : Convert.ToDecimal(
                            reader["AverageGPA"]
                          ).ToString("0.00");
                }
            }
        }

        // =========================
        // RECENT GRADES
        // =========================

        private void LoadRecentGrades(SqlConnection connection)
        {
            string query = @"
                SELECT TOP 10
                    S.FullName AS StudentName,
                    C.CourseName,
                    G.Score,
                    G.LetterGrade,
                    G.Status
                FROM dbo.Grades G
                INNER JOIN dbo.Students S
                    ON G.StudentID = S.StudentID
                INNER JOIN dbo.Courses C
                    ON G.CourseID = C.CourseID
                OUTER APPLY
                (
                    SELECT MAX(A.ChangedAt) AS LastChangedAt
                    FROM dbo.GradeAudit A
                    WHERE A.GradeID = G.GradeID
                ) Audit
                ORDER BY
                    Audit.LastChangedAt DESC,
                    G.GradeID DESC;";

            using (SqlDataAdapter adapter =
                new SqlDataAdapter(query, connection))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvRecentGrades.AutoGenerateColumns = false;

                string[] fieldNames =
                {
                    "StudentName",
                    "CourseName",
                    "Score",
                    "LetterGrade",
                    "Status"
                };

                int count = Math.Min(
                    dgvRecentGrades.Columns.Count,
                    fieldNames.Length
                );

                for (int i = 0; i < count; i++)
                {
                    dgvRecentGrades.Columns[i].DataPropertyName =
                        fieldNames[i];
                }

                dgvRecentGrades.DataSource = null;
                dgvRecentGrades.DataSource = table;
            }
        }

        // =========================
        // EXISTING DESIGNER EVENTS
        // =========================

        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void pictureBox5_Click(object sender, EventArgs e) { }
        private void pictureBox4_Click(object sender, EventArgs e) { }
        private void pictureBox3_Click(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void label2_Click_1(object sender, EventArgs e) { }

        private void lblStudentsTitle_Click(object sender, EventArgs e) { }
        private void pnlGPACard_Paint(object sender, PaintEventArgs e) { }

        private void lblGradesDescription_Click(object sender, EventArgs e)
        {
        }

        private void lblStudentsDescription_Click(object sender, EventArgs e)
        {
        }
    }
}
