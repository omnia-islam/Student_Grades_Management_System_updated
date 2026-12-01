
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Student_Grades_Management_System.Data;

namespace Student_Grades_Management_System
{
    public partial class GradesForm : Form
    {
        private bool isLoadingCourses = false;
        private readonly Dictionary<int, Color> courseColors =
            new Dictionary<int, Color>();

        private readonly Color[] coursePalette =
        {
            Color.FromArgb(242, 228, 228),
            Color.FromArgb(230, 237, 230),
            Color.FromArgb(241, 233, 223),
            Color.FromArgb(232, 234, 240),
            Color.FromArgb(238, 231, 239),
            Color.FromArgb(244, 235, 221),
            Color.FromArgb(232, 236, 232),
            Color.FromArgb(239, 231, 225)
        };

        private readonly Color navyColor = Color.FromArgb(52, 68, 92);
        private readonly Color headerColor = Color.FromArgb(222, 222, 239);
        private readonly Color selectedRowColor = Color.FromArgb(205, 170, 174);
        private readonly Color selectedTextColor = Color.FromArgb(52, 55, 65);

        // Responsive layout: the Designer is the source of the original
        // positions and sizes. Controls are scaled from those saved bounds.
        private Size designerClientSize;
        private int designerSidebarWidth;
        private readonly Dictionary<Control, Rectangle> designerBounds =
            new Dictionary<Control, Rectangle>();

        public GradesForm()
        {
            InitializeComponent();

            // Save the exact sizes and positions created in View > Designer
            // BEFORE maximizing the form. These become the layout reference.
            CaptureDesignerLayout();

            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1100, 700);

            ConfigureGradesGrid();
            ConfigureResponsiveLayout();

            cmbCourseFilter.SelectedIndexChanged += cmbCourseFilter_SelectedIndexChanged;
            btnSearch.Click += btnSearch_Click;

            btnAddGrade.Click += (_, _) => AddGrade();
            btnEditGrade.Click += (_, _) => EditGrade();
            btnDeleteGrade.Click += (_, _) => DeleteGrade();

            btnDashboard.Click += btnDashboard_Click;
            btnStudents.Click += btnStudents_Click;
            btnCourses.Click += btnCourses_Click;
            btnReports.Click += btnReports_Click;
            btnLogout.Click += btnLogout_Click;

            Resize += GradesForm_Resize;

            // Start maximized, but preserve the proportions of the Designer.
            WindowState = FormWindowState.Maximized;
            ApplyResponsiveLayout();
        }

        private int? SelectedGradeId()
        {
            if (dgvGrades.CurrentRow?.Cells["GradeID"].Value == null) return null;
            return Convert.ToInt32(dgvGrades.CurrentRow.Cells["GradeID"].Value);
        }

        private void AddGrade()
        {
            try
            {
                using var editor = new GradeEditorForm();
                if (editor.ShowDialog(this) != DialogResult.OK) return;
                SaveGrade(editor.StudentId, editor.CourseId, editor.Score, null);
                LoadGrades(txtSearchBar.Text);
            }
            catch (SqlException ex) { ShowGradeDatabaseError("load grade editor", ex); }
            catch (Exception ex) { MessageBox.Show("Could not add grade: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void EditGrade()
        {
            int? id = SelectedGradeId();
            if (!id.HasValue) { MessageBox.Show("Select a grade first.", "Edit Grade", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            try
            {
                int studentId;
                int courseId;
                decimal score;
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                using (SqlCommand command = new("SELECT StudentID, CourseID, Score FROM dbo.Grades WHERE GradeID=@ID;", connection))
                {
                    command.Parameters.Add("@ID", SqlDbType.Int).Value = id.Value;
                    connection.Open();
                    using SqlDataReader reader = command.ExecuteReader();
                    if (!reader.Read()) { MessageBox.Show("The selected grade no longer exists."); LoadGrades(txtSearchBar.Text); return; }
                    studentId = reader.GetInt32(0);
                    courseId = reader.GetInt32(1);
                    score = reader.GetDecimal(2);
                }
                using var editor = new GradeEditorForm(id, studentId, courseId, score);
                if (editor.ShowDialog(this) != DialogResult.OK) return;
                SaveGrade(editor.StudentId, editor.CourseId, editor.Score, id.Value);
                LoadGrades(txtSearchBar.Text);
            }
            catch (SqlException ex) { ShowGradeDatabaseError("load grade", ex); }
            catch (Exception ex) { MessageBox.Show("Could not edit grade: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DeleteGrade()
        {
            int? id = SelectedGradeId();
            if (!id.HasValue) { MessageBox.Show("Select a grade first.", "Delete Grade", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show("Delete the selected grade? This cannot be undone.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                using SqlConnection connection = DatabaseConnection.GetConnection();
                connection.Open();
                using SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    using (SqlCommand audit = new(@"INSERT dbo.GradeAudit(GradeID, StudentID, CourseID, Score, ActionType)
                        SELECT GradeID, StudentID, CourseID, Score, N'DELETE' FROM dbo.Grades WHERE GradeID=@ID;", connection, transaction))
                    {
                        audit.Parameters.Add("@ID", SqlDbType.Int).Value = id.Value;
                        if (audit.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("The audit record could not be created. Delete was cancelled.");
                    }
                    using (SqlCommand delete = new("DELETE dbo.Grades WHERE GradeID=@ID;", connection, transaction))
                    { delete.Parameters.Add("@ID", SqlDbType.Int).Value = id.Value; if (delete.ExecuteNonQuery() != 1) throw new InvalidOperationException("The grade was not deleted."); }
                    transaction.Commit();
                }
                catch
                {
                    try { transaction.Rollback(); }
                    catch (Exception rollbackEx) { System.Diagnostics.Debug.WriteLine(rollbackEx); }
                    throw;
                }
                LoadGrades(txtSearchBar.Text);
            }
            catch (SqlException ex) { ShowGradeDatabaseError("delete grade", ex); }
            catch (Exception ex) { MessageBox.Show("Could not delete grade: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void SaveGrade(int studentId, int courseId, decimal score, int? gradeId)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            using SqlTransaction transaction = connection.BeginTransaction();
            try
            {
                string letter = GradeRules.GetLetterGrade(score);
                string status = GradeRules.GetStatus(score);
                int affected;
                if (gradeId.HasValue)
                {
                    using SqlCommand audit = new(@"INSERT dbo.GradeAudit(GradeID, StudentID, CourseID, Score, ActionType)
                        SELECT GradeID, StudentID, CourseID, Score, N'UPDATE' FROM dbo.Grades WHERE GradeID=@ID;", connection, transaction);
                    audit.Parameters.Add("@ID", SqlDbType.Int).Value = gradeId.Value;
                    if (audit.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("The audit record could not be created. Update was cancelled.");
                    using SqlCommand update = new(@"UPDATE dbo.Grades SET StudentID=@StudentID, CourseID=@CourseID,
                        Score=@Score, LetterGrade=@LetterGrade, Status=@Status WHERE GradeID=@ID;", connection, transaction);
                    AddGradeParameters(update, studentId, courseId, score, letter, status);
                    update.Parameters.Add("@ID", SqlDbType.Int).Value = gradeId.Value;
                    affected = update.ExecuteNonQuery();
                    if (affected != 1)
                        throw new InvalidOperationException("The grade was not updated.");
                }
                else
                {
                    using SqlCommand insert = new(@"INSERT dbo.Grades(StudentID, CourseID, Score, LetterGrade, Status)
                        VALUES(@StudentID, @CourseID, @Score, @LetterGrade, @Status);
                        DECLARE @NewID int = CONVERT(int, SCOPE_IDENTITY());
                        INSERT dbo.GradeAudit(GradeID, StudentID, CourseID, Score, ActionType)
                        VALUES(@NewID, @StudentID, @CourseID, @Score, N'INSERT');", connection, transaction);
                    AddGradeParameters(insert, studentId, courseId, score, letter, status);
                    affected = insert.ExecuteNonQuery();
                }
                if (!gradeId.HasValue && affected < 1)
                    throw new InvalidOperationException("The grade and its audit record were not inserted.");
                transaction.Commit();
            }
            catch
            {
                try { transaction.Rollback(); }
                catch (Exception rollbackEx) { System.Diagnostics.Debug.WriteLine(rollbackEx); }
                throw;
            }
        }

        private static void AddGradeParameters(SqlCommand command, int studentId, int courseId,
            decimal score, string letter, string status)
        {
            command.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentId;
            command.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseId;
            var scoreParameter = command.Parameters.Add("@Score", SqlDbType.Decimal);
            scoreParameter.Precision = 5; scoreParameter.Scale = 2; scoreParameter.Value = score;
            command.Parameters.Add("@LetterGrade", SqlDbType.NVarChar, 2).Value = letter;
            command.Parameters.Add("@Status", SqlDbType.NVarChar, 10).Value = status;
        }

        private static void ShowGradeDatabaseError(string operation, SqlException ex)
        {
            string message = ex.Number switch
            {
                2627 or 2601 => "A grade already exists for this student and course. Choose a different combination.",
                547 => "This operation conflicts with a related database record.",
                -1 or 2 or 53 or 4060 => "Cannot connect to StudentGradesDB. Check the SQL Server instance and database setup.",
                _ => ex.Message
            };
            MessageBox.Show($"Database error while trying to {operation}:\n\n{message}",
                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ==========================================
        // RESPONSIVE LAYOUT
        // ==========================================

        private void CaptureDesignerLayout()
        {
            designerClientSize = ClientSize;
            designerSidebarWidth = pnlSidebar.Width;
            designerBounds.Clear();

            // Save every control placed directly on the form, except the
            // sidebar. This includes the filter, search box, CRUD buttons,
            // header and grades table, exactly as positioned in Designer.
            foreach (Control control in Controls)
            {
                if (control == pnlSidebar)
                    continue;

                designerBounds[control] = control.Bounds;
            }
        }

        private void ConfigureResponsiveLayout()
        {
            // Keep the sidebar width and its internal Designer layout.
            pnlSidebar.Dock = DockStyle.Left;

            // The main-area controls are positioned by our proportional
            // layout method, so disable competing Anchor/Dock adjustments.
            foreach (Control control in designerBounds.Keys)
            {
                control.Dock = DockStyle.None;
                control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }

            ApplyResponsiveLayout();
        }

        private void GradesForm_Resize(object? sender, EventArgs e)
        {
            ApplyResponsiveLayout();
        }

        private void ApplyResponsiveLayout()
        {
            if (pnlSidebar == null ||
                designerClientSize.Width <= 0 ||
                designerClientSize.Height <= 0 ||
                ClientSize.Width <= 0 ||
                ClientSize.Height <= 0 ||
                designerBounds.Count == 0)
            {
                return;
            }

            // Sidebar stays at its Designer width. Everything to its right
            // scales proportionally within the available main-content area.
            int currentSidebarWidth = pnlSidebar.Width;
            int originalMainWidth = Math.Max(1,
                designerClientSize.Width - designerSidebarWidth);
            int currentMainWidth = Math.Max(1,
                ClientSize.Width - currentSidebarWidth);

            float scaleX = (float)currentMainWidth / originalMainWidth;
            float scaleY = (float)ClientSize.Height / designerClientSize.Height;

            foreach (KeyValuePair<Control, Rectangle> item in designerBounds)
            {
                Control control = item.Key;
                Rectangle original = item.Value;

                if (control.IsDisposed)
                    continue;

                int left = currentSidebarWidth + (int)Math.Round(
                    (original.Left - designerSidebarWidth) * scaleX);
                int top = (int)Math.Round(original.Top * scaleY);
                int width = Math.Max(1, (int)Math.Round(original.Width * scaleX));
                int height = Math.Max(1, (int)Math.Round(original.Height * scaleY));

                control.SetBounds(left, top, width, height);
            }
        }

        // ==========================================
        // GRID DESIGN
        // ==========================================

        private void ConfigureGradesGrid()
        {
            dgvGrades.AutoGenerateColumns = false;
            dgvGrades.EnableHeadersVisualStyles = false;

            dgvGrades.BackgroundColor = Color.FromArgb(246, 243, 240);
            dgvGrades.BorderStyle = BorderStyle.None;
            dgvGrades.GridColor = Color.FromArgb(220, 214, 208);
            dgvGrades.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvGrades.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dgvGrades.ColumnHeadersDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    BackColor = headerColor,
                    ForeColor = navyColor,
                    SelectionBackColor = headerColor,
                    SelectionForeColor = navyColor,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    WrapMode = DataGridViewTriState.True
                };

            dgvGrades.ColumnHeadersHeight = 38;

            dgvGrades.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvGrades.DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    BackColor = Color.White,
                    ForeColor = navyColor,
                    SelectionBackColor = selectedRowColor,
                    SelectionForeColor = selectedTextColor,
                    Font = new Font("Segoe UI", 8.5F),
                    Padding = new Padding(4, 2, 4, 2),
                    WrapMode = DataGridViewTriState.False
                };

            dgvGrades.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(250, 249, 252);

            dgvGrades.RowTemplate.Height = 34;

            dgvGrades.AllowUserToAddRows = false;
            dgvGrades.AllowUserToDeleteRows = false;
            dgvGrades.AllowUserToResizeRows = false;

            dgvGrades.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvGrades.MultiSelect = false;
            dgvGrades.ReadOnly = true;
            dgvGrades.RowHeadersVisible = false;
            dgvGrades.ScrollBars = ScrollBars.Vertical;

            dgvGrades.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            SetColumnStyle("GradeID", 12F, 65);
            SetColumnStyle("StudentID", 14F, 75);
            SetColumnStyle("CourseName", 24F, 100);
            SetColumnStyle("Score", 14F, 65);
            SetColumnStyle("LetterGrade", 18F, 80);
            SetColumnStyle("Status", 18F, 70);
        }

        private void SetColumnStyle(
            string columnName,
            float fillWeight,
            int minimumWidth)
        {
            if (!dgvGrades.Columns.Contains(columnName))
                return;

            DataGridViewColumn column = dgvGrades.Columns[columnName]!;
            column.FillWeight = fillWeight;
            column.MinimumWidth = minimumWidth;
        }

        // ==========================================
        // FORM LOAD
        // ==========================================

        private void GradesForm_Load(object? sender, EventArgs e)
        {
            LoadCourses();
            LoadGrades();
        }

        // ==========================================
        // LOAD COURSES
        // ==========================================

        private void LoadCourses()
        {
            try
            {
                isLoadingCourses = true;

                using SqlConnection connection =
                    DatabaseConnection.GetConnection();

                const string query = @"
                    SELECT CourseID, CourseName
                    FROM dbo.Courses
                    ORDER BY CourseCode;";

                using SqlDataAdapter adapter =
                    new SqlDataAdapter(query, connection);

                DataTable table = new DataTable();
                adapter.Fill(table);

                courseColors.Clear();

                int colorIndex = 0;

                foreach (DataRow courseRow in table.Rows)
                {
                    int courseID =
                        Convert.ToInt32(courseRow["CourseID"]);

                    courseColors[courseID] =
                        coursePalette[colorIndex % coursePalette.Length];

                    colorIndex++;
                }

                DataRow allCoursesRow = table.NewRow();
                allCoursesRow["CourseID"] = 0;
                allCoursesRow["CourseName"] = "All Courses";

                table.Rows.InsertAt(allCoursesRow, 0);

                cmbCourseFilter.DataSource = null;
                cmbCourseFilter.DisplayMember = "CourseName";
                cmbCourseFilter.ValueMember = "CourseID";
                cmbCourseFilter.DataSource = table;
                cmbCourseFilter.SelectedIndex = 0;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Database error while loading courses:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load courses:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoadingCourses = false;
            }
        }

        private int? GetSelectedCourseID()
        {
            if (cmbCourseFilter.SelectedValue == null)
                return null;

            if (int.TryParse(
                cmbCourseFilter.SelectedValue.ToString(),
                out int courseID))
            {
                return courseID == 0 ? null : courseID;
            }

            return null;
        }

        // ==========================================
        // LOAD GRADES
        // ==========================================

        private void LoadGrades(string searchText = "")
        {
            try
            {
                const string query = @"
                    SELECT
                        G.GradeID,
                        G.StudentID,
                        G.CourseID,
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
                    FROM dbo.Grades AS G
                    INNER JOIN dbo.Students AS S
                        ON G.StudentID = S.StudentID
                    INNER JOIN dbo.Courses AS C
                        ON G.CourseID = C.CourseID
                    WHERE
                        (@CourseID IS NULL OR G.CourseID = @CourseID)
                        AND
                        (
                            CAST(G.GradeID AS NVARCHAR(20)) LIKE @Search
                            OR CAST(G.StudentID AS NVARCHAR(20)) LIKE @Search
                            OR S.FullName LIKE @Search
                            OR C.CourseName LIKE @Search
                            OR (CASE
                            WHEN G.Score >= 95 THEN N'A+'
                            WHEN G.Score >= 90 THEN N'A'
                            WHEN G.Score >= 85 THEN N'B+'
                            WHEN G.Score >= 80 THEN N'B'
                            WHEN G.Score >= 75 THEN N'C+'
                            WHEN G.Score >= 70 THEN N'C'
                            WHEN G.Score >= 50 THEN N'D'
                            ELSE N'F'
                        END) LIKE @Search
                            OR (CASE WHEN G.Score >= 50 THEN N'Passed' ELSE N'Failed' END) LIKE @Search
                            OR CAST(G.Score AS NVARCHAR(20)) LIKE @Search
                        )
                    ORDER BY C.CourseCode, G.GradeID;";

                using SqlConnection connection =
                    DatabaseConnection.GetConnection();

                using SqlCommand command =
                    new SqlCommand(query, connection);

                int? courseID = GetSelectedCourseID();

                command.Parameters.Add("@CourseID", SqlDbType.Int).Value =
                    courseID.HasValue
                        ? courseID.Value
                        : DBNull.Value;

                command.Parameters.Add(
                    "@Search",
                    SqlDbType.NVarChar,
                    100).Value = "%" + searchText.Trim() + "%";

                using SqlDataAdapter adapter =
                    new SqlDataAdapter(command);

                DataTable table = new DataTable();
                adapter.Fill(table);

                SetColumnBinding("GradeID", "GradeID", "Grade ID");
                SetColumnBinding("StudentID", "StudentID", "Student ID");
                SetColumnBinding("CourseName", "CourseName", "Course Name");
                SetColumnBinding("Score", "Score", "Score");
                SetColumnBinding("LetterGrade", "LetterGrade", "Letter Grade");
                SetColumnBinding("Status", "Status", "Status");

                dgvGrades.DataSource = null;
                dgvGrades.DataSource = table;

                if (dgvGrades.Columns.Contains("Score"))
                {
                    dgvGrades.Columns["Score"]!.DefaultCellStyle.Format =
                        "0.00";
                }

                ApplyCourseSectionColors();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Database error while loading grades:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load grades:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // COURSE SECTION COLORS
        // ==========================================

        private void ApplyCourseSectionColors()
        {
            int? previousCourseID = null;
            DataGridViewRow? previousRow = null;

            foreach (DataGridViewRow row in dgvGrades.Rows)
            {
                if (row.DataBoundItem is not DataRowView dataRow)
                    continue;

                int currentCourseID =
                    Convert.ToInt32(dataRow["CourseID"]);

                if (courseColors.TryGetValue(
                    currentCourseID,
                    out Color courseColor))
                {
                    row.DefaultCellStyle.BackColor = courseColor;
                }

                row.DefaultCellStyle.ForeColor = navyColor;
                row.DefaultCellStyle.SelectionBackColor = selectedRowColor;
                row.DefaultCellStyle.SelectionForeColor = selectedTextColor;

                if (dgvGrades.Columns.Contains("CourseName"))
                {
                    row.Cells["CourseName"].Style.Font =
                        new Font("Segoe UI", 8.5F, FontStyle.Bold);
                }

                if (previousCourseID.HasValue &&
                    previousCourseID.Value != currentCourseID &&
                    previousRow != null)
                {
                    previousRow.DividerHeight = 3;
                }

                previousCourseID = currentCourseID;
                previousRow = row;
            }
        }

        // ==========================================
        // COLUMN BINDING
        // ==========================================

        private void SetColumnBinding(
            string columnName,
            string propertyName,
            string headerText)
        {
            if (!dgvGrades.Columns.Contains(columnName))
                return;

            DataGridViewColumn column = dgvGrades.Columns[columnName]!;
            column.DataPropertyName = propertyName;
            column.HeaderText = headerText;
        }

        // ==========================================
        // SEARCH
        // ==========================================

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            LoadGrades(txtSearchBar.Text);
        }

        // ==========================================
        // COURSE FILTER
        // ==========================================

        private void cmbCourseFilter_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            if (!isLoadingCourses && IsHandleCreated)
                LoadGrades(txtSearchBar.Text);
        }

        // ==========================================
        // NAVIGATION
        // ==========================================

        private void btnDashboard_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void btnStudents_Click(object? sender, EventArgs e)
        {
            Hide();

            using (StudentsForm form = new StudentsForm())
            {
                form.ShowDialog(this);
            }

            if (!IsDisposed)
            {
                Show();
                LoadGrades(txtSearchBar.Text);
            }
        }

        private void btnCourses_Click(object? sender, EventArgs e)
        {
            Hide();

            using (Courses form = new Courses())
            {
                form.ShowDialog(this);
            }

            if (!IsDisposed)
            {
                Show();
                LoadCourses();
                LoadGrades(txtSearchBar.Text);
            }
        }

        private void btnReports_Click(object? sender, EventArgs e)
        {
            Hide();

            using (Reports form = new Reports())
            {
                form.ShowDialog(this);
            }

            if (!IsDisposed)
            {
                Show();
                LoadGrades(txtSearchBar.Text);
            }
        }

        // ==========================================
        // LOGOUT
        // ==========================================

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                Application.Exit();
        }

        private void lblAppName_Click(object sender, EventArgs e)
        {

        }
    }
}
