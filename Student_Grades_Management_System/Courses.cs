
using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Student_Grades_Management_System.Data;

namespace Student_Grades_Management_System
{
    public partial class Courses : Form
    {
        private readonly BindingSource coursesBindingSource = new();

        private int selectedCourseID = -1;
        private bool isLoading = false;
        private bool isApplyingResponsiveLayout = false;

        public Courses()
        {
            InitializeComponent();

            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;

            ConfigureCoursesGrid();
            ConnectEvents();
            ConnectNavigation();

            Resize += Courses_Resize;
        }

        // =========================
        // GRID CONFIGURATION
        // =========================

        private void ConfigureCoursesGrid()
        {
            dgvCourses.AutoGenerateColumns = false;
            dgvCourses.DataSource = null;

            dgvCourses.AllowUserToAddRows = false;
            dgvCourses.AllowUserToDeleteRows = false;
            dgvCourses.AllowUserToResizeRows = false;
            dgvCourses.ReadOnly = true;
            dgvCourses.MultiSelect = false;

            dgvCourses.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCourses.RowHeadersVisible = false;
            dgvCourses.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Match the Students table appearance.
            dgvCourses.BackgroundColor = Color.White;
            dgvCourses.BorderStyle = BorderStyle.None;
            dgvCourses.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCourses.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dgvCourses.EnableHeadersVisualStyles = false;
            dgvCourses.GridColor = Color.FromArgb(235, 235, 240);

            dgvCourses.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(250, 249, 252);

            dgvCourses.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(239, 239, 247),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 45, 75),
                SelectionBackColor = Color.FromArgb(239, 239, 247),
                SelectionForeColor = Color.FromArgb(31, 45, 75),
                WrapMode = DataGridViewTriState.True
            };

            dgvCourses.DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(55, 65, 81),
                SelectionBackColor = Color.FromArgb(230, 228, 243),
                SelectionForeColor = Color.FromArgb(31, 45, 75),
                WrapMode = DataGridViewTriState.False
            };

            dgvCourses.RowTemplate.Height = 38;
            dgvCourses.ColumnHeadersHeight = 42;
            dgvCourses.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            CourseID.DataPropertyName = "CourseID";
            CourseCode.DataPropertyName = "CourseCode";
            CourseName.DataPropertyName = "CourseName";
            CreditHours.DataPropertyName = "CreditHours";
            Instructor.DataPropertyName = "Instructor";

            CourseID.FillWeight = 45F;
            CourseCode.FillWeight = 90F;
            CourseName.FillWeight = 120F;
            CreditHours.FillWeight = 75F;
            Instructor.FillWeight = 110F;

            dgvCourses.DataSource = coursesBindingSource;
        }

        // =========================
        // EVENTS
        // =========================

        private void ConnectEvents()
        {
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;

            dgvCourses.SelectionChanged +=
                dgvCourses_SelectionChanged;

            txtSearch.KeyDown += txtSearch_KeyDown;
        }

        private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadCourses(txtSearch.Text.Trim());
            }
        }

        // =========================
        // RESPONSIVE LAYOUT
        // =========================

        private void Courses_Resize(object? sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
                return;

            ApplyResponsiveLayout();
        }

        private void ApplyResponsiveLayout()
        {
            if (isApplyingResponsiveLayout ||
                IsDisposed ||
                !IsHandleCreated)
                return;

            isApplyingResponsiveLayout = true;

            try
            {
                SuspendLayout();
                pnlCourseEditor.SuspendLayout();
                panel1.SuspendLayout();

                const int sidebarWidth = 202;
                const int contentLeft = 212;
                const int rightMargin = 12;

                int contentWidth = Math.Max(
                    600,
                    ClientSize.Width - contentLeft - rightMargin
                );

                // Sidebar stays fixed in width.
                pnlSidebar.SetBounds(
                    0,
                    0,
                    sidebarWidth,
                    ClientSize.Height
                );

                // Header follows the available screen width.
                pnlHeader.SetBounds(
                    contentLeft,
                    1,
                    contentWidth,
                    58
                );

                // Course editor follows the available screen width.
                pnlCourseEditor.SetBounds(
                    contentLeft,
                    102,
                    contentWidth,
                    295
                );

                // Table panel fills the remaining vertical space.
                panel1.SetBounds(
                    contentLeft,
                    442,
                    contentWidth,
                    Math.Max(250, ClientSize.Height - 458)
                );

                // Grid fills its parent panel.
                dgvCourses.SetBounds(
                    22,
                    46,
                    Math.Max(100, panel1.ClientSize.Width - 37),
                    Math.Max(100, panel1.ClientSize.Height - 69)
                );

                // Keep logout at the bottom of the sidebar.
                int logoutY = Math.Max(200, ClientSize.Height - 119);

                btnLogout.Location = new Point(3, logoutY);
                picLogout.Location = new Point(3, logoutY);

                // Header right-side elements.
                picAdmin.Location = new Point(
                    pnlHeader.ClientSize.Width - 50,
                    15
                );

                lblAdminName.Location = new Point(
                    pnlHeader.ClientSize.Width - 271,
                    13
                );

                // Responsive two-column editor.
                int editorWidth = pnlCourseEditor.ClientSize.Width;
                int columnWidth = Math.Max(180, (editorWidth - 88) / 2);
                int leftX = 22;
                int rightX = leftX + columnWidth + 44;

                // Left column.
                lblCourseName.Location = new Point(leftX + 2, 58);
                txtCourseName.SetBounds(
                    leftX, 82, columnWidth, 34
                );

                lblCreditHours.Location = new Point(leftX + 2, 160);
                txtCreditHours.SetBounds(
                    leftX, 188, columnWidth, 34
                );

                // Right column.
                lblSearch.Location = new Point(rightX, 20);

                txtSearch.SetBounds(
                    rightX,
                    49,
                    Math.Max(80, columnWidth - 110),
                    34
                );

                btnSearch.SetBounds(
                    rightX + columnWidth - 100,
                    47,
                    100,
                    36
                );

                lblCourseCode.Location = new Point(rightX, 95);
                txtCourseCode.SetBounds(
                    rightX, 123, columnWidth, 34
                );

                lblInstructor.Location = new Point(rightX, 160);
                txtInstructor.SetBounds(
                    rightX, 188, columnWidth, 34
                );

                // Center the four action buttons.
                int buttonStart = Math.Max(
                    10,
                    (editorWidth - 656) / 2
                );

                btnAdd.Location = new Point(buttonStart, 244);
                btnUpdate.Location = new Point(buttonStart + 181, 244);
                btnDelete.Location = new Point(buttonStart + 365, 244);
                btnClear.Location = new Point(buttonStart + 556, 244);
            }
            finally
            {
                panel1.ResumeLayout(true);
                pnlCourseEditor.ResumeLayout(true);
                ResumeLayout(true);

                isApplyingResponsiveLayout = false;
            }
        }

        // =========================
        // NAVIGATION
        // =========================

        private void ConnectNavigation()
        {
            btnDashboard.Click += (sender, e) => Close();

            btnStudents.Click += (sender, e) =>
                OpenChildForm(new StudentsForm());

            btnGrades.Click += (sender, e) =>
                OpenChildForm(new GradesForm());

            btnReports.Click += (sender, e) =>
                OpenChildForm(new Reports());

            btnLogout.Click += (sender, e) =>
                Application.Exit();

            picDashboard.Click += (sender, e) => Close();

            picStudents.Click += (sender, e) =>
                OpenChildForm(new StudentsForm());

            picGrades.Click += (sender, e) =>
                OpenChildForm(new GradesForm());

            picReports.Click += (sender, e) =>
                OpenChildForm(new Reports());

            picLogout.Click += (sender, e) =>
                Application.Exit();
        }

        private void OpenChildForm(Form child)
        {
            Hide();

            using (child)
            {
                child.ShowDialog(this);
            }

            if (!IsDisposed)
            {
                Show();
                LoadCourses(txtSearch.Text.Trim());
                ApplyResponsiveLayout();
            }
        }

        // =========================
        // FORM LOAD
        // =========================

        private void Courses_Load(object? sender, EventArgs e)
        {
            ClearFields();
            LoadCourses();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            WindowState = FormWindowState.Maximized;

            ApplyResponsiveLayout();
            RefreshCoursesGrid();
        }

        // =========================
        // GRID REFRESH
        // =========================

        private void RefreshCoursesGrid()
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            dgvCourses.SuspendLayout();

            try
            {
                coursesBindingSource.ResetBindings(false);

                dgvCourses.DataSource = null;
                dgvCourses.DataSource = coursesBindingSource;

                dgvCourses.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvCourses.Refresh();
                dgvCourses.Invalidate();
                dgvCourses.Update();
            }
            finally
            {
                dgvCourses.ResumeLayout(true);
            }
        }

        // =========================
        // LOAD COURSES
        // =========================

        private void LoadCourses(string searchTerm = "")
        {
            isLoading = true;

            try
            {
                using SqlConnection connection =
                    DatabaseConnection.GetConnection();

                using SqlCommand command = new SqlCommand(
                    @"SELECT CourseID,
                             CourseCode,
                             CourseName,
                             CreditHours,
                             Instructor
                      FROM dbo.Courses
                      WHERE
                          @Search = N''
                          OR CourseCode LIKE @Pattern
                          OR CourseName LIKE @Pattern
                          OR Instructor LIKE @Pattern
                          OR CONVERT(nvarchar(20), CourseID) LIKE @Pattern
                      ORDER BY CourseID;",
                    connection);

                command.Parameters.Add(
                    "@Search", SqlDbType.NVarChar, 100).Value =
                    searchTerm;

                command.Parameters.Add(
                    "@Pattern", SqlDbType.NVarChar, 102).Value =
                    "%" + searchTerm + "%";

                DataTable table = new DataTable();

                using SqlDataAdapter adapter =
                    new SqlDataAdapter(command);

                adapter.Fill(table);

                coursesBindingSource.DataSource = table;
                coursesBindingSource.ResetBindings(false);

                dgvCourses.DataSource = coursesBindingSource;
                dgvCourses.ClearSelection();

                selectedCourseID = -1;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Database error while loading courses:\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load courses:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;
            }

            RefreshCoursesGrid();
        }

        // =========================
        // VALIDATION
        // =========================

        private bool ValidateFields(
            out string courseName,
            out string courseCode,
            out int creditHours,
            out string instructor)
        {
            courseName = txtCourseName.Text.Trim();
            courseCode = txtCourseCode.Text.Trim();
            instructor = txtInstructor.Text.Trim();
            creditHours = 0;

            if (string.IsNullOrWhiteSpace(courseName))
            {
                ShowValidationMessage(
                    "Please enter the course name.");

                txtCourseName.Focus();
                return false;
            }

            if (courseName.Length > 100)
            {
                ShowValidationMessage(
                    "Course name cannot exceed 100 characters.");

                txtCourseName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(courseCode))
            {
                ShowValidationMessage(
                    "Please enter the course code.");

                txtCourseCode.Focus();
                return false;
            }

            if (courseCode.Length > 20)
            {
                ShowValidationMessage(
                    "Course code cannot exceed 20 characters.");

                txtCourseCode.Focus();
                return false;
            }

            if (!int.TryParse(
                txtCreditHours.Text.Trim(), out creditHours)
                || creditHours <= 0)
            {
                ShowValidationMessage(
                    "Credit hours must be a positive whole number.");

                txtCreditHours.Focus();
                return false;
            }

            if (instructor.Length > 100)
            {
                ShowValidationMessage(
                    "Instructor name cannot exceed 100 characters.");

                txtInstructor.Focus();
                return false;
            }

            return true;
        }

        private void ShowValidationMessage(string message)
        {
            MessageBox.Show(
                message,
                "Validation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        // =========================
        // SQL PARAMETERS
        // =========================

        private void AddCourseParameters(
            SqlCommand command,
            string courseName,
            string courseCode,
            int creditHours,
            string instructor)
        {
            command.Parameters.Add(
                "@CourseName", SqlDbType.NVarChar, 100).Value =
                courseName;

            command.Parameters.Add(
                "@CourseCode", SqlDbType.NVarChar, 20).Value =
                courseCode;

            command.Parameters.Add(
                "@CreditHours", SqlDbType.Int).Value =
                creditHours;

            command.Parameters.Add(
                "@Instructor", SqlDbType.NVarChar, 100).Value =
                string.IsNullOrWhiteSpace(instructor)
                    ? DBNull.Value
                    : instructor;
        }

        // =========================
        // TRANSACTION ROLLBACK
        // =========================

        private void RollbackTransaction(SqlTransaction? transaction)
        {
            if (transaction == null)
                return;

            try
            {
                transaction.Rollback();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "Transaction rollback failed: " + ex.Message);
            }
        }

        // =========================
        // ADD COURSE
        // =========================

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateFields(
                out string courseName,
                out string courseCode,
                out int creditHours,
                out string instructor))
                return;

            using SqlConnection connection =
                DatabaseConnection.GetConnection();

            SqlTransaction? transaction = null;

            try
            {
                connection.Open();
                transaction = connection.BeginTransaction();

                using SqlCommand command = new SqlCommand(
                    @"INSERT INTO dbo.Courses
                        (CourseName, CourseCode, CreditHours, Instructor)
                      VALUES
                        (@CourseName, @CourseCode, @CreditHours, @Instructor);",
                    connection,
                    transaction);

                AddCourseParameters(
                    command,
                    courseName,
                    courseCode,
                    creditHours,
                    instructor);

                int affectedRows = command.ExecuteNonQuery();

                if (affectedRows == 0)
                {
                    throw new InvalidOperationException(
                        "The course was not inserted.");
                }

                transaction.Commit();

                MessageBox.Show(
                    "Course added successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtSearch.Clear();
                ClearFields();
                LoadCourses();
            }
            catch (SqlException ex)
            {
                RollbackTransaction(transaction);

                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show(
                        "This course code already exists.",
                        "Duplicate Course",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Database error:\n" + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                RollbackTransaction(transaction);

                MessageBox.Show(
                    "Unable to add course:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                transaction?.Dispose();
            }
        }

        // =========================
        // UPDATE COURSE
        // =========================

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedCourseID == -1)
            {
                ShowValidationMessage(
                    "Please select a course from the table first.");

                return;
            }

            if (!ValidateFields(
                out string courseName,
                out string courseCode,
                out int creditHours,
                out string instructor))
                return;

            using SqlConnection connection =
                DatabaseConnection.GetConnection();

            SqlTransaction? transaction = null;

            try
            {
                connection.Open();
                transaction = connection.BeginTransaction();

                using SqlCommand command = new SqlCommand(
                    @"UPDATE dbo.Courses
                      SET CourseName = @CourseName,
                          CourseCode = @CourseCode,
                          CreditHours = @CreditHours,
                          Instructor = @Instructor
                      WHERE CourseID = @CourseID;",
                    connection,
                    transaction);

                AddCourseParameters(
                    command,
                    courseName,
                    courseCode,
                    creditHours,
                    instructor);

                command.Parameters.Add(
                    "@CourseID", SqlDbType.Int).Value =
                    selectedCourseID;

                int affectedRows = command.ExecuteNonQuery();

                if (affectedRows == 0)
                {
                    throw new InvalidOperationException(
                        "The selected course no longer exists.");
                }

                transaction.Commit();

                MessageBox.Show(
                    "Course updated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtSearch.Clear();
                ClearFields();
                LoadCourses();
            }
            catch (SqlException ex)
            {
                RollbackTransaction(transaction);

                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show(
                        "Another course already uses this course code.",
                        "Duplicate Course",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Database error:\n" + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                RollbackTransaction(transaction);

                MessageBox.Show(
                    "Unable to update course:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                transaction?.Dispose();
            }
        }

        // =========================
        // DELETE COURSE
        // MULTI-COMMAND TRANSACTION
        // =========================

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedCourseID == -1)
            {
                ShowValidationMessage(
                    "Please select a course from the table first.");

                return;
            }

            int courseIDToDelete = selectedCourseID;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this course?\n\n" +
                "IMPORTANT:\n" +
                "All grades recorded for this course will also be deleted.\n\n" +
                "This action cannot be undone.",
                "Confirm Course and Grades Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            using SqlConnection connection =
                DatabaseConnection.GetConnection();

            SqlTransaction? transaction = null;

            try
            {
                connection.Open();
                transaction = connection.BeginTransaction();

                using (SqlCommand deleteGradesCommand = new SqlCommand(
                    @"DELETE FROM dbo.Grades
                      WHERE CourseID = @CourseID;",
                    connection,
                    transaction))
                {
                    deleteGradesCommand.Parameters.Add(
                        "@CourseID", SqlDbType.Int).Value =
                        courseIDToDelete;

                    deleteGradesCommand.ExecuteNonQuery();
                }

                using (SqlCommand deleteCourseCommand = new SqlCommand(
                    @"DELETE FROM dbo.Courses
                      WHERE CourseID = @CourseID;",
                    connection,
                    transaction))
                {
                    deleteCourseCommand.Parameters.Add(
                        "@CourseID", SqlDbType.Int).Value =
                        courseIDToDelete;

                    int affectedRows =
                        deleteCourseCommand.ExecuteNonQuery();

                    if (affectedRows == 0)
                    {
                        throw new InvalidOperationException(
                            "The selected course no longer exists.");
                    }
                }

                transaction.Commit();

                MessageBox.Show(
                    "The course and its related grades were deleted successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtSearch.Clear();
                ClearFields();
                LoadCourses();
            }
            catch (SqlException ex)
            {
                RollbackTransaction(transaction);

                MessageBox.Show(
                    "Database error while deleting the course.\n\n" +
                    "The transaction was rolled back, so the deletion " +
                    "was not partially applied.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                RollbackTransaction(transaction);

                MessageBox.Show(
                    "Unable to delete the course.\n\n" +
                    "The transaction was rolled back.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                transaction?.Dispose();
            }
        }

        // =========================
        // SEARCH
        // =========================

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            ClearFields();
            LoadCourses(txtSearch.Text.Trim());
        }

        // =========================
        // CLEAR
        // =========================

        private void btnClear_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            ClearFields();
            LoadCourses();
        }

        private void ClearFields()
        {
            selectedCourseID = -1;

            txtCourseName.Clear();
            txtCourseCode.Clear();
            txtCreditHours.Clear();
            txtInstructor.Clear();

            dgvCourses.ClearSelection();
        }

        // =========================
        // GRID SELECTION
        // =========================

        private void dgvCourses_SelectionChanged(
            object? sender, EventArgs e)
        {
            if (isLoading ||
                dgvCourses.CurrentRow == null ||
                dgvCourses.CurrentRow.IsNewRow)
                return;

            DataGridViewRow row = dgvCourses.CurrentRow;

            if (row.Cells["CourseID"].Value == null ||
                row.Cells["CourseID"].Value == DBNull.Value)
                return;

            if (!int.TryParse(
                row.Cells["CourseID"].Value.ToString(),
                out int courseID))
                return;

            selectedCourseID = courseID;

            txtCourseName.Text =
                Convert.ToString(row.Cells["CourseName"].Value) ?? "";

            txtCourseCode.Text =
                Convert.ToString(row.Cells["CourseCode"].Value) ?? "";

            txtCreditHours.Text =
                Convert.ToString(row.Cells["CreditHours"].Value) ?? "";

            txtInstructor.Text =
                Convert.ToString(row.Cells["Instructor"].Value) ?? "";
        }

        private void dgvCourses_CellContentClick(
            object? sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
