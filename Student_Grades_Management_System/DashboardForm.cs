
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Student_Grades_Management_System.Data;

namespace Student_Grades_Management_System
{
    public partial class DashboardForm : Form
    {
        private bool responsiveLayoutInitialized;

        // حفظ المقاسات والإحداثيات الأصلية للعناصر داخل الكروت.
        private readonly Dictionary<Control, Rectangle> originalControlBounds =
            new Dictionary<Control, Rectangle>();

        private readonly Dictionary<Panel, int> originalCardWidths =
            new Dictionary<Panel, int>();

        public DashboardForm()
        {
            InitializeComponent();

            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1100, 700);

            CreateRecentGradesTitle();

            SaveOriginalCardLayout();

            ConfigureResponsiveLayout();

            // Navigation events.
            btnStudents.Click += btnStudents_Click;
            btnGrades.Click += btnGrades_Click;
            btnCourses.Click += btnCourses_Click;
            btnReports.Click += btnReports_Click;

            // Logout events.
            btnLogout.Click += btnLogout_Click;
            picLogout.Click += btnLogout_Click;

            Shown += DashboardForm_Shown;
        }

        // =========================
        // RECENT GRADES TITLE
        // =========================

        private void CreateRecentGradesTitle()
        {
            // إنشاء العنوان إذا لم يكن موجوداً بالفعل في Designer.
            if (lblRecentGrades == null)
            {
                lblRecentGrades = new Label();
                pnlRecentGrades.Controls.Add(lblRecentGrades);
            }

            lblRecentGrades.Name = "lblRecentGrades";
            lblRecentGrades.Text = "Recent Grades";
            lblRecentGrades.AutoSize = false;
            lblRecentGrades.Size = new Size(250, 32);
            lblRecentGrades.Location = new Point(30, 15);
            lblRecentGrades.Font = new Font(
                "Segoe UI",
                13F,
                FontStyle.Bold
            );
            lblRecentGrades.ForeColor = Color.FromArgb(31, 45, 75);
            lblRecentGrades.TextAlign = ContentAlignment.MiddleLeft;
            lblRecentGrades.BackColor = Color.Transparent;

            lblRecentGrades.BringToFront();
        }

        // =========================
        // SAVE ORIGINAL CARD LAYOUT
        // =========================

        private void SaveOriginalCardLayout()
        {
            SaveCardLayout(pnlStudentsCard);
            SaveCardLayout(pnlGradesCard);
            SaveCardLayout(pnlCoursesCard);
            SaveCardLayout(pnlGPACard);
        }

        private void SaveCardLayout(Panel card)
        {
            originalCardWidths[card] = card.Width;

            foreach (Control control in card.Controls)
            {
                originalControlBounds[control] = control.Bounds;

                // العناصر الداخلية لا تتمدد تلقائياً مع الكارت.
                control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
        }

        // =========================
        // RESPONSIVE LAYOUT
        // =========================

        private void ConfigureResponsiveLayout()
        {
            pnlSidebar.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left;

            pnlHeader.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;

            pnlContent.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;

            pnlRecentGrades.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvRecentGrades.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            lblRecentGrades.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left;

            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picAdmin.SizeMode = PictureBoxSizeMode.Zoom;

            pnlContent.Resize += pnlContent_Resize;
            pnlHeader.Resize += pnlHeader_Resize;
            pnlRecentGrades.Resize += pnlRecentGrades_Resize;

            dgvRecentGrades.Resize += dgvRecentGrades_Resize;
            dgvRecentGrades.DataBindingComplete +=
                dgvRecentGrades_DataBindingComplete;

            responsiveLayoutInitialized = true;
        }

        private void DashboardForm_Shown(object? sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;

            AdjustStatisticsCards();
            AdjustHeaderControls();
            AdjustRecentGradesGrid();
        }

        private void pnlContent_Resize(object? sender, EventArgs e)
        {
            if (responsiveLayoutInitialized)
                AdjustStatisticsCards();
        }

        private void pnlHeader_Resize(object? sender, EventArgs e)
        {
            if (responsiveLayoutInitialized)
                AdjustHeaderControls();
        }

        private void pnlRecentGrades_Resize(object? sender, EventArgs e)
        {
            if (responsiveLayoutInitialized)
                AdjustRecentGradesGrid();
        }

        private void dgvRecentGrades_Resize(object? sender, EventArgs e)
        {
            if (responsiveLayoutInitialized)
                AdjustRecentGradesRowHeights();
        }

        private void dgvRecentGrades_DataBindingComplete(
            object? sender,
            DataGridViewBindingCompleteEventArgs e)
        {
            AdjustRecentGradesRowHeights();
        }

        // =========================
        // STATISTICS CARDS
        // =========================

        private void AdjustStatisticsCards()
        {
            if (pnlContent.ClientSize.Width <= 0)
                return;

            const int leftMargin = 25;
            const int rightMargin = 31;
            const int columnGap = 39;

            int availableWidth =
                pnlContent.ClientSize.Width
                - leftMargin
                - rightMargin
                - columnGap;

            int cardWidth = availableWidth / 2;

            if (cardWidth <= 0)
                return;

            int rightColumnX =
                leftMargin + cardWidth + columnGap;

            pnlStudentsCard.SetBounds(
                leftMargin,
                pnlStudentsCard.Top,
                cardWidth,
                pnlStudentsCard.Height
            );

            pnlGradesCard.SetBounds(
                leftMargin,
                pnlGradesCard.Top,
                cardWidth,
                pnlGradesCard.Height
            );

            pnlCoursesCard.SetBounds(
                rightColumnX,
                pnlCoursesCard.Top,
                cardWidth,
                pnlCoursesCard.Height
            );

            pnlGPACard.SetBounds(
                rightColumnX,
                pnlGPACard.Top,
                cardWidth,
                pnlGPACard.Height
            );

            AdjustCardDetails(
                pnlStudentsCard,
                lblStudentsTitle,
                lblStudentsCount,
                lblStudentsDescription
            );

            AdjustCardDetails(
                pnlGradesCard,
                lblGradesTitle,
                lblGradesCount,
                lblGradesDescription
            );

            AdjustCardDetails(
                pnlCoursesCard,
                lblCoursesTitle,
                lblCoursesCount,
                lblCoursesDescription
            );

            AdjustCardDetails(
                pnlGPACard,
                lblGPATitle,
                lblAverageGPA,
                lblGPADescription
            );
        }

        private void AdjustCardDetails(
            Panel card,
            params Control[] detailControls)
        {
            if (!originalCardWidths.ContainsKey(card))
                return;

            int originalWidth = originalCardWidths[card];
            int widthDifference = card.Width - originalWidth;

            foreach (Control control in detailControls)
            {
                if (!originalControlBounds.ContainsKey(control))
                    continue;

                Rectangle originalBounds =
                    originalControlBounds[control];

                control.SetBounds(
                    originalBounds.X + widthDifference,
                    originalBounds.Y,
                    originalBounds.Width,
                    originalBounds.Height
                );
            }
        }

        // =========================
        // HEADER: ADMIN IMAGE + TEXT
        // =========================

        private void AdjustHeaderControls()
        {
            int rightPadding = 30;
            int gap = 10;

            int imageX =
                pnlHeader.ClientSize.Width
                - picAdmin.Width
                - rightPadding;

            picAdmin.Location = new Point(
                imageX,
                (pnlHeader.ClientSize.Height - picAdmin.Height) / 2
            );

            lblAdminName.AutoSize = true;

            int labelX =
                picAdmin.Left
                - lblAdminName.Width
                - gap;

            lblAdminName.Location = new Point(
                Math.Max(220, labelX),
                (pnlHeader.ClientSize.Height - lblAdminName.Height) / 2
            );
        }

        // =========================
        // RECENT GRADES GRID
        // =========================

        private void AdjustRecentGradesGrid()
        {
            int panelWidth = pnlRecentGrades.ClientSize.Width;
            int panelHeight = pnlRecentGrades.ClientSize.Height;

            if (panelWidth <= 0 || panelHeight <= 0)
                return;

            // العنوان يظهر أعلى الجدول.
            lblRecentGrades.Location = new Point(30, 15);
            lblRecentGrades.Size = new Size(250, 32);

            const int gridLeft = 30;
            const int gridTop = 60;
            const int gridRightMargin = 30;
            const int gridBottomMargin = 10;

            int gridWidth =
                panelWidth - gridLeft - gridRightMargin;

            int gridHeight =
                panelHeight - gridTop - gridBottomMargin;

            dgvRecentGrades.SetBounds(
                gridLeft,
                gridTop,
                Math.Max(100, gridWidth),
                Math.Max(100, gridHeight)
            );

            AdjustRecentGradesRowHeights();
        }

        // تمديد صفوف الجدول لملء المساحة المتاحة.
        private void AdjustRecentGradesRowHeights()
        {
            if (dgvRecentGrades == null ||
                dgvRecentGrades.Rows.Count == 0)
            {
                return;
            }

            int availableHeight =
                dgvRecentGrades.ClientSize.Height
                - dgvRecentGrades.ColumnHeadersHeight;

            if (availableHeight <= 0)
                return;

            int visibleRows = 0;

            foreach (DataGridViewRow row in dgvRecentGrades.Rows)
            {
                if (!row.IsNewRow && row.Visible)
                    visibleRows++;
            }

            if (visibleRows == 0)
                return;

            int rowHeight = availableHeight / visibleRows;

            // منع الصفوف من أن تصبح صغيرة جداً.
            rowHeight = Math.Max(25, rowHeight);

            foreach (DataGridViewRow row in dgvRecentGrades.Rows)
            {
                if (!row.IsNewRow && row.Visible)
                    row.Height = rowHeight;
            }
        }

        // =========================
        // LOAD DASHBOARD
        // =========================

        private void DashboardForm_Load(object? sender, EventArgs e)
        {
            LoadDashboardData();
        }

        // =========================
        // NAVIGATION
        // =========================

        private void btnStudents_Click(object? sender, EventArgs e)
        {
            OpenChildForm(() => new StudentsForm());
        }

        private void btnGrades_Click(object? sender, EventArgs e)
        {
            OpenChildForm(() => new GradesForm());
        }

        private void btnCourses_Click(object? sender, EventArgs e)
        {
            OpenChildForm(() => new Courses());
        }

        private void btnReports_Click(object? sender, EventArgs e)
        {
            OpenChildForm(() => new Reports());
        }

        private void OpenChildForm<T>(Func<T> createForm)
            where T : Form
        {
            Hide();

            try
            {
                using (T childForm = createForm())
                {
                    childForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The selected page could not be opened.\n\n" + ex.Message,
                    "Navigation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                if (!IsDisposed)
                {
                    Show();
                    WindowState = FormWindowState.Maximized;
                    Activate();

                    AdjustStatisticsCards();
                    AdjustHeaderControls();
                    AdjustRecentGradesGrid();

                    LoadDashboardData();
                }
            }
        }

        // =========================
        // LOGOUT
        // =========================

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
                Close();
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

                    if (!string.Equals(
                        connection.Database,
                        "StudentGradesDB",
                        StringComparison.OrdinalIgnoreCase))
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
                        Convert.ToString(reader["TotalStudents"]) ?? "0";

                    lblCoursesCount.Text =
                        Convert.ToString(reader["TotalCourses"]) ?? "0";

                    lblGradesCount.Text =
                        Convert.ToString(reader["TotalGrades"]) ?? "0";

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
        // RECENT GRADES DATA
        // =========================

        private void LoadRecentGrades(SqlConnection connection)
        {
            string query = @"
                SELECT TOP 10
                    S.FullName AS StudentName,
                    C.CourseName,
                    G.Score,
                    CASE
                            WHEN G.Score >= 95 THEN N'A+'
                            WHEN G.Score >= 90 THEN N'A'
                            WHEN G.Score >= 85 THEN N'B+'
                            WHEN G.Score >= 80 THEN N'B'
                            WHEN G.Score >= 75 THEN N'C+'
                            WHEN G.Score >= 70 THEN N'C'
                            WHEN G.Score >= 50 THEN N'D'
                            ELSE N'F'
                        END AS LetterGrade,
                    CASE WHEN G.Score >= 50 THEN N'Passed' ELSE N'Failed' END AS Status
                FROM Grades G
                INNER JOIN Students S
                    ON G.StudentID = S.StudentID
                INNER JOIN Courses C
                    ON G.CourseID = C.CourseID
                ORDER BY G.GradeID DESC;";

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

                AdjustRecentGradesRowHeights();
            }
        }

        // =========================
        // EXISTING DESIGNER EVENTS
        // =========================

        private void pictureBox1_Click(object? sender, EventArgs e) { }
        private void button2_Click(object? sender, EventArgs e) { }
        private void pictureBox5_Click(object? sender, EventArgs e) { }
        private void pictureBox4_Click(object? sender, EventArgs e) { }
        private void pictureBox3_Click(object? sender, EventArgs e) { }
        private void pictureBox2_Click(object? sender, EventArgs e) { }

        private void label1_Click(object? sender, EventArgs e) { }
        private void label2_Click(object? sender, EventArgs e) { }
        private void label1_Click_1(object? sender, EventArgs e) { }
        private void label2_Click_1(object? sender, EventArgs e) { }

        private void lblStudentsTitle_Click(object? sender, EventArgs e) { }
        private void pnlGPACard_Paint(object? sender, PaintEventArgs e) { }

        private void lblGradesDescription_Click(object? sender, EventArgs e) { }
        private void lblStudentsDescription_Click(object? sender, EventArgs e) { }
    }
}
