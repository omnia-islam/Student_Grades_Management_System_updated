
using System;
using System.Data;
using System.Drawing;
using System.Net.Mail;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Student_Grades_Management_System.Data;

namespace Student_Grades_Management_System
{
    public partial class StudentsForm : Form
    {
        private bool isLoading = false;

        private const int SidebarWidth = 202;
        private const int MainLeft = 208;
        private const int MainTop = 131;
        private const int MainRightMargin = 13;
        private const int MainBottomMargin = 13;

        private const int HeaderLeft = 220;
        private const int HeaderTop = 1;
        private const int HeaderHeight = 58;
        private const int HeaderRightMargin = 29;

        private int infoLeft;
        private int infoTop;
        private int infoWidth;
        private int infoBottomMargin;

        private int listLeft;
        private int listTop;
        private int listRightMargin;
        private int listBottomMargin;

        private int searchButtonWidth;
        private int searchControlsGap;
        private const int SearchTextMinimumWidth = 100;

        private int adminNameRightMargin;
        private int adminPictureRightMargin;

        private bool layoutInitialized;
        private bool isApplyingLayout;

        public StudentsForm()
        {
            InitializeComponent();

            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;

            dgvStudents.AllowUserToAddRows = false;

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;

            dgvStudents.SelectionChanged += dgvStudents_SelectionChanged;

            btnDashboard.Click += btnDashboard_Click;
            btnGrades.Click += btnGrades_Click;
            btnCourses.Click += btnCourses_Click;
            btnReports.Click += btnReports_Click;
            btnLogout.Click += btnLogout_Click;

            txtStudentID.ReadOnly = true;

            // Save original Designer dimensions and margins.
            infoLeft = pnlStudentInfo.Left;
            infoTop = pnlStudentInfo.Top;
            infoWidth = pnlStudentInfo.Width;

            infoBottomMargin =
                pnlMain.ClientSize.Height - pnlStudentInfo.Bottom;

            listLeft = pnlStudentList.Left;
            listTop = pnlStudentList.Top;

            listRightMargin =
                pnlMain.ClientSize.Width - pnlStudentList.Right;

            listBottomMargin =
                pnlMain.ClientSize.Height - pnlStudentList.Bottom;

            // Preserve original Search button width and spacing.
            searchButtonWidth = btnSearch.Width;

            searchControlsGap =
                btnSearch.Left - txtSearch.Right;

            // Preserve original Admin controls margins.
            adminNameRightMargin =
                pnlHeader.ClientSize.Width - lblAdminName.Right;

            adminPictureRightMargin =
                pnlHeader.ClientSize.Width - picAdmin.Right;

            layoutInitialized = true;

            Resize += StudentsForm_Resize;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            WindowState = FormWindowState.Maximized;

            ApplyResponsiveLayout();

            LoadDepartments();
            LoadStudents();
            ClearFields();
        }

        private void StudentsForm_Resize(object sender, EventArgs e)
        {
            if (!layoutInitialized ||
                isApplyingLayout ||
                WindowState == FormWindowState.Minimized)
            {
                return;
            }

            ApplyResponsiveLayout();
        }

        private void ApplyResponsiveLayout()
        {
            if (!layoutInitialized ||
                isApplyingLayout ||
                IsDisposed ||
                !IsHandleCreated)
            {
                return;
            }

            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;

            isApplyingLayout = true;

            SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();

            try
            {
                // 1. Sidebar: fixed width, full form height.
                pnlSidebar.SetBounds(
                    0,
                    0,
                    SidebarWidth,
                    ClientSize.Height
                );

                // 2. Header: expands horizontally.
                int headerLeft = Math.Max(
                    HeaderLeft,
                    pnlSidebar.Right + 18
                );

                int headerWidth = Math.Max(
                    100,
                    ClientSize.Width - headerLeft - HeaderRightMargin
                );

                pnlHeader.SetBounds(
                    headerLeft,
                    HeaderTop,
                    headerWidth,
                    HeaderHeight
                );

                // Move Admin name to the right with the Header.
                lblAdminName.Left =
                    pnlHeader.ClientSize.Width -
                    adminNameRightMargin -
                    lblAdminName.Width;

                // Move Admin picture to the right with the Header.
                picAdmin.Left =
                    pnlHeader.ClientSize.Width -
                    adminPictureRightMargin -
                    picAdmin.Width;

                // 3. Main content: expands with the form.
                int mainWidth = Math.Max(
                    500,
                    ClientSize.Width - MainLeft - MainRightMargin
                );

                int mainHeight = Math.Max(
                    400,
                    ClientSize.Height - MainTop - MainBottomMargin
                );

                pnlMain.SetBounds(
                    MainLeft,
                    MainTop,
                    mainWidth,
                    mainHeight
                );

                // 4. Student Information:
                // Keep its original width and align its bottom
                // with the Students List panel.
                int infoHeight = Math.Max(
                    200,
                    pnlMain.ClientSize.Height -
                    infoTop -
                    infoBottomMargin
                );

                pnlStudentInfo.SetBounds(
                    infoLeft,
                    infoTop,
                    infoWidth,
                    infoHeight
                );

                // 5. Students List: expand horizontally and vertically.
                int listWidth = Math.Max(
                    300,
                    pnlMain.ClientSize.Width -
                    listLeft -
                    listRightMargin
                );

                int listHeight = Math.Max(
                    200,
                    pnlMain.ClientSize.Height -
                    listTop -
                    listBottomMargin
                );

                pnlStudentList.SetBounds(
                    listLeft,
                    listTop,
                    listWidth,
                    listHeight
                );

                // 6. Search bar:
                // Align its left and right edges exactly
                // with the Students List panel.

                int searchTextLeft = pnlStudentList.Left;

                int searchButtonLeft =
                    pnlStudentList.Right - searchButtonWidth;

                int searchTextWidth =
                    searchButtonLeft -
                    searchTextLeft -
                    searchControlsGap;

                // Keep Search button original size and vertical position.
                btnSearch.SetBounds(
                    searchButtonLeft,
                    btnSearch.Top,
                    searchButtonWidth,
                    btnSearch.Height
                );

                // Stretch TextBox to fill the available space.
                txtSearch.SetBounds(
                    searchTextLeft,
                    txtSearch.Top,
                    Math.Max(SearchTextMinimumWidth, searchTextWidth),
                    txtSearch.Height
                );

                // 7. Keep DataGridView filling its panel.
                dgvStudents.Anchor =
                    AnchorStyles.Top |
                    AnchorStyles.Bottom |
                    AnchorStyles.Left |
                    AnchorStyles.Right;
            }
            finally
            {
                pnlMain.ResumeLayout(true);
                pnlHeader.ResumeLayout(true);
                pnlSidebar.ResumeLayout(true);
                ResumeLayout(true);

                isApplyingLayout = false;
            }
        }

        private void LoadDepartments()
        {
            cmbDepartment.Items.Clear();

            cmbDepartment.Items.Add("Computer Science");
            cmbDepartment.Items.Add("Information Systems");
            cmbDepartment.Items.Add("Information Technology");

            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.SelectedIndex = -1;
        }

        private int LoadStudents(string searchText = "")
        {
            try
            {
                isLoading = true;

                string query = @"
                    SELECT
                        StudentID,
                        FullName,
                        Email,
                        Phone,
                        Department
                    FROM dbo.Students
                    WHERE FullName LIKE @Search
                       OR Email LIKE @Search
                       OR Phone LIKE @Search
                       OR Department LIKE @Search
                       OR CONVERT(NVARCHAR(20), StudentID) LIKE @Search
                    ORDER BY StudentID ASC;";

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.Add(
                        "@Search",
                        SqlDbType.NVarChar,
                        100
                    ).Value = "%" + searchText.Trim() + "%";

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    dgvStudents.AutoGenerateColumns = false;

                    dgvStudents.Columns["StudentID"].DataPropertyName = "StudentID";
                    dgvStudents.Columns["FullNameColumn"].DataPropertyName = "FullName";
                    dgvStudents.Columns["Email"].DataPropertyName = "Email";
                    dgvStudents.Columns["Phone"].DataPropertyName = "Phone";
                    dgvStudents.Columns["Department"].DataPropertyName = "Department";

                    dgvStudents.DataSource = table;
                    dgvStudents.ClearSelection();

                    return table.Rows.Count;
                }
            }
            catch (SqlException ex)
            {
                ShowDatabaseError("load students", ex);
                return -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load students:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return -1;
            }
            finally
            {
                isLoading = false;
            }
        }

        private void dgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (isLoading || dgvStudents.CurrentRow == null)
                return;

            DataGridViewRow row = dgvStudents.CurrentRow;

            if (row.IsNewRow ||
                row.Cells["StudentID"].Value == null ||
                row.Cells["StudentID"].Value == DBNull.Value)
            {
                return;
            }

            txtStudentID.Text =
                Convert.ToString(row.Cells["StudentID"].Value) ?? "";

            txtFullName.Text =
                Convert.ToString(row.Cells["FullNameColumn"].Value) ?? "";

            txtEmail.Text =
                Convert.ToString(row.Cells["Email"].Value) ?? "";

            txtPhone.Text =
                Convert.ToString(row.Cells["Phone"].Value) ?? "";

            string department =
                Convert.ToString(row.Cells["Department"].Value) ?? "";

            if (!string.IsNullOrWhiteSpace(department) &&
                !cmbDepartment.Items.Contains(department))
            {
                cmbDepartment.Items.Add(department);
            }

            cmbDepartment.SelectedItem = department;
        }

        private bool ValidateFields()
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) ||
                cmbDepartment.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please fill in all student information.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (fullName.Length > 100)
            {
                MessageBox.Show(
                    "Student name cannot exceed 100 characters.",
                    "Invalid Name",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtFullName.Focus();
                return false;
            }

            if (email.Length > 100)
            {
                MessageBox.Show(
                    "Email cannot exceed 100 characters.",
                    "Invalid Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtEmail.Focus();
                return false;
            }

            try
            {
                MailAddress address = new MailAddress(email);

                if (address.Address != email)
                    throw new FormatException();
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Please enter a valid email address.",
                    "Invalid Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtEmail.Focus();
                return false;
            }

            bool hasPlus = phone.StartsWith("+");
            string phoneDigits = hasPlus ? phone.Substring(1) : phone;

            if (phone.Length > 20 ||
                phoneDigits.Length < 7 ||
                phoneDigits.Length > 15)
            {
                MessageBox.Show(
                    "Phone number must contain between 7 and 15 digits.",
                    "Invalid Phone",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPhone.Focus();
                return false;
            }

            foreach (char character in phoneDigits)
            {
                if (!char.IsDigit(character))
                {
                    MessageBox.Show(
                        "Phone number must contain only digits and an optional leading + sign.",
                        "Invalid Phone",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtPhone.Focus();
                    return false;
                }
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            try
            {
                string query = @"
                    INSERT INTO dbo.Students
                    (
                        FullName,
                        Email,
                        Phone,
                        Department
                    )
                    VALUES
                    (
                        @FullName,
                        @Email,
                        @Phone,
                        @Department
                    );";

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@FullName", SqlDbType.NVarChar, 100
                    ).Value = txtFullName.Text.Trim();

                    command.Parameters.Add(
                        "@Email", SqlDbType.NVarChar, 100
                    ).Value = txtEmail.Text.Trim();

                    command.Parameters.Add(
                        "@Phone", SqlDbType.NVarChar, 20
                    ).Value = txtPhone.Text.Trim();

                    command.Parameters.Add(
                        "@Department", SqlDbType.NVarChar, 100
                    ).Value = cmbDepartment.Text;

                    connection.Open();

                    int affectedRows = command.ExecuteNonQuery();

                    if (affectedRows > 0)
                    {
                        MessageBox.Show(
                            "Student added successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        LoadStudents();
                        ClearFields();
                    }
                }
            }
            catch (SqlException ex)
            {
                ShowDatabaseError("add student", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not add student:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtStudentID.Text, out int studentID))
            {
                MessageBox.Show(
                    "Please select a student first.",
                    "No Student Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!ValidateFields())
                return;

            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to update this student's information?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                string query = @"
                    UPDATE dbo.Students
                    SET FullName = @FullName,
                        Email = @Email,
                        Phone = @Phone,
                        Department = @Department
                    WHERE StudentID = @StudentID;";

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@FullName", SqlDbType.NVarChar, 100
                    ).Value = txtFullName.Text.Trim();

                    command.Parameters.Add(
                        "@Email", SqlDbType.NVarChar, 100
                    ).Value = txtEmail.Text.Trim();

                    command.Parameters.Add(
                        "@Phone", SqlDbType.NVarChar, 20
                    ).Value = txtPhone.Text.Trim();

                    command.Parameters.Add(
                        "@Department", SqlDbType.NVarChar, 100
                    ).Value = cmbDepartment.Text;

                    command.Parameters.Add(
                        "@StudentID", SqlDbType.Int
                    ).Value = studentID;

                    connection.Open();

                    int affectedRows = command.ExecuteNonQuery();

                    if (affectedRows > 0)
                    {
                        MessageBox.Show(
                            "Student updated successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        LoadStudents();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show(
                            "The selected student could not be found.",
                            "Update Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }
            }
            catch (SqlException ex)
            {
                ShowDatabaseError("update student", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not update student:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtStudentID.Text, out int studentID))
            {
                MessageBox.Show(
                    "Please select a student first.",
                    "No Student Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                string query = @"
                    DELETE FROM dbo.Students
                    WHERE StudentID = @StudentID;";

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@StudentID", SqlDbType.Int
                    ).Value = studentID;

                    connection.Open();

                    int affectedRows = command.ExecuteNonQuery();

                    if (affectedRows > 0)
                    {
                        MessageBox.Show(
                            "Student deleted successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        LoadStudents();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show(
                            "The selected student could not be found.",
                            "Delete Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }
            }
            catch (SqlException ex)
            {
                ShowDatabaseError("delete student", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not delete student:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            ClearFields();

            int resultCount = LoadStudents(searchText);

            if (resultCount == 0)
            {
                MessageBox.Show(
                    "No matching students found.",
                    "Search Results",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvStudents.ClearSelection();
        }

        private void ClearFields()
        {
            txtStudentID.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();

            cmbDepartment.SelectedIndex = -1;
        }

        private void ShowDatabaseError(string operation, SqlException ex)
        {
            string message;

            if (ex.Number == 547 && operation == "delete student")
            {
                message =
                    "This student cannot be deleted because they have grades linked to their account.";
            }
            else if (ex.Number == 2627 || ex.Number == 2601)
            {
                message =
                    "A record with the same unique value already exists.";
            }
            else
            {
                message =
                    "Could not " + operation + ".\n\nDatabase details: " + ex.Message;
            }

            MessageBox.Show(
                message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnGrades_Click(object sender, EventArgs e)
        {
            Hide();

            using (GradesForm form = new GradesForm())
            {
                form.ShowDialog(this);
            }

            if (!IsDisposed)
                Show();
        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            Hide();

            using (Courses form = new Courses())
            {
                form.ShowDialog(this);
            }

            if (!IsDisposed)
                Show();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            Hide();

            using (Reports form = new Reports())
            {
                form.ShowDialog(this);
            }

            if (!IsDisposed)
                Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void StudentsForm_Load(object sender, EventArgs e)
        {
            // The form loads its data in OnShown.
        }
    }
}
