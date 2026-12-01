
namespace Student_Grades_Management_System
{
    partial class StudentsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            picAdmin = new PictureBox();
            picMenu = new PictureBox();
            lbltitle = new Label();
            lblAdminName = new Label();
            pnlMain = new Panel();
            txtSearch = new TextBox();
            btnSearch = new Button();
            pnlStudentList = new Panel();
            dgvStudents = new DataGridView();
            StudentID = new DataGridViewTextBoxColumn();
            FullNameColumn = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            Phone = new DataGridViewTextBoxColumn();
            Department = new DataGridViewTextBoxColumn();
            lblStudentsList = new Label();
            pnlStudentInfo = new Panel();
            btnDelete = new Button();
            btnClear = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            cmbDepartment = new ComboBox();
            txtFullName = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtStudentID = new TextBox();
            lblDepartment = new Label();
            lblPhone = new Label();
            lblEmail = new Label();
            lblFullName = new Label();
            lblStudentID = new Label();
            lblStudentInfo = new Label();
            pnlSidebar = new Panel();
            picLogout = new PictureBox();
            picReports = new PictureBox();
            btnLogout = new Button();
            picGrades = new PictureBox();
            picCourses = new PictureBox();
            btnReports = new Button();
            picStudents = new PictureBox();
            picLogo = new PictureBox();
            btnGrades = new Button();
            lblAppName = new Label();
            picDashboard = new PictureBox();
            btnDashboard = new Button();
            btnStudents = new Button();
            btnCourses = new Button();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAdmin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picMenu).BeginInit();
            pnlMain.SuspendLayout();
            pnlStudentList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            pnlStudentInfo.SuspendLayout();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogout).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picReports).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picGrades).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCourses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picStudents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picDashboard).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(picAdmin);
            pnlHeader.Controls.Add(picMenu);
            pnlHeader.Controls.Add(lbltitle);
            pnlHeader.Controls.Add(lblAdminName);
            pnlHeader.Location = new Point(220, 1);
            pnlHeader.Margin = new Padding(4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1226, 58);
            pnlHeader.TabIndex = 7;
            // 
            // picAdmin
            // 
            picAdmin.Image = Properties.Resources.Gemini_Generated_Image_ysh2i4ysh2i4ysh2;
            picAdmin.Location = new Point(1180, 15);
            picAdmin.Margin = new Padding(4);
            picAdmin.Name = "picAdmin";
            picAdmin.Size = new Size(30, 30);
            picAdmin.SizeMode = PictureBoxSizeMode.Zoom;
            picAdmin.TabIndex = 0;
            picAdmin.TabStop = false;
            // 
            // picMenu
            // 
            picMenu.Image = Properties.Resources.Gemini_Generated_Image_dy3mpfdy3mpfdy3m;
            picMenu.Location = new Point(22, 15);
            picMenu.Margin = new Padding(4);
            picMenu.Name = "picMenu";
            picMenu.Size = new Size(38, 38);
            picMenu.SizeMode = PictureBoxSizeMode.Zoom;
            picMenu.TabIndex = 1;
            picMenu.TabStop = false;
            // 
            // lbltitle
            // 
            lbltitle.AutoSize = true;
            lbltitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lbltitle.ForeColor = Color.FromArgb(31, 45, 75);
            lbltitle.Location = new Point(62, 15);
            lbltitle.Margin = new Padding(4, 0, 4, 0);
            lbltitle.Name = "lbltitle";
            lbltitle.Size = new Size(271, 32);
            lbltitle.TabIndex = 7;
            lbltitle.Text = "Students Management";
            // 
            // lblAdminName
            // 
            lblAdminName.AutoSize = true;
            lblAdminName.Font = new Font("Segoe UI", 12F);
            lblAdminName.ForeColor = Color.FromArgb(31, 45, 75);
            lblAdminName.Location = new Point(964, 13);
            lblAdminName.Margin = new Padding(4, 0, 4, 0);
            lblAdminName.Name = "lblAdminName";
            lblAdminName.Size = new Size(195, 32);
            lblAdminName.TabIndex = 5;
            lblAdminName.Text = "Welcome, Admin";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(246, 243, 240);
            pnlMain.Controls.Add(txtSearch);
            pnlMain.Controls.Add(btnSearch);
            pnlMain.Controls.Add(pnlStudentList);
            pnlMain.Controls.Add(pnlStudentInfo);
            pnlMain.Location = new Point(208, 131);
            pnlMain.Margin = new Padding(4);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1254, 756);
            pnlMain.TabIndex = 8;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.ForeColor = Color.FromArgb(55, 65, 81);
            txtSearch.Location = new Point(425, 15);
            txtSearch.Margin = new Padding(4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by name, ID, email, phone or department";
            txtSearch.Size = new Size(659, 34);
            txtSearch.TabIndex = 6;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(168, 181, 160);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(1090, 10);
            btnSearch.Margin = new Padding(4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(144, 44);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // pnlStudentList
            // 
            pnlStudentList.BackColor = Color.White;
            pnlStudentList.Controls.Add(dgvStudents);
            pnlStudentList.Controls.Add(lblStudentsList);
            pnlStudentList.Location = new Point(425, 72);
            pnlStudentList.Margin = new Padding(4);
            pnlStudentList.Name = "pnlStudentList";
            pnlStudentList.Size = new Size(809, 680);
            pnlStudentList.TabIndex = 4;
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(250, 249, 252);
            dgvStudents.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.BackgroundColor = Color.White;
            dgvStudents.BorderStyle = BorderStyle.None;
            dgvStudents.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStudents.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(239, 239, 247);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(31, 45, 75);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(239, 239, 247);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(31, 45, 75);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvStudents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvStudents.ColumnHeadersHeight = 42;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvStudents.Columns.AddRange(new DataGridViewColumn[] { StudentID, FullNameColumn, Email, Phone, Department });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(230, 228, 243);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(31, 45, 75);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvStudents.DefaultCellStyle = dataGridViewCellStyle3;
            dgvStudents.EnableHeadersVisualStyles = false;
            dgvStudents.GridColor = Color.FromArgb(235, 235, 240);
            dgvStudents.Location = new Point(22, 81);
            dgvStudents.Margin = new Padding(4);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.RowHeadersWidth = 62;
            dgvStudents.RowTemplate.Height = 38;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(765, 574);
            dgvStudents.TabIndex = 1;
            // 
            // StudentID
            // 
            StudentID.DataPropertyName = "StudentID";
            StudentID.FillWeight = 45F;
            StudentID.HeaderText = "ID";
            StudentID.MinimumWidth = 45;
            StudentID.Name = "StudentID";
            StudentID.ReadOnly = true;
            // 
            // FullNameColumn
            // 
            FullNameColumn.DataPropertyName = "FullName";
            FullNameColumn.FillWeight = 115F;
            FullNameColumn.HeaderText = "Full Name";
            FullNameColumn.MinimumWidth = 90;
            FullNameColumn.Name = "FullNameColumn";
            FullNameColumn.ReadOnly = true;
            // 
            // Email
            // 
            Email.DataPropertyName = "Email";
            Email.FillWeight = 140F;
            Email.HeaderText = "Email";
            Email.MinimumWidth = 110;
            Email.Name = "Email";
            Email.ReadOnly = true;
            // 
            // Phone
            // 
            Phone.DataPropertyName = "Phone";
            Phone.FillWeight = 85F;
            Phone.HeaderText = "Phone";
            Phone.MinimumWidth = 80;
            Phone.Name = "Phone";
            Phone.ReadOnly = true;
            // 
            // Department
            // 
            Department.DataPropertyName = "Department";
            Department.FillWeight = 90F;
            Department.HeaderText = "Department";
            Department.MinimumWidth = 85;
            Department.Name = "Department";
            Department.ReadOnly = true;
            // 
            // lblStudentsList
            // 
            lblStudentsList.AutoSize = true;
            lblStudentsList.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblStudentsList.ForeColor = Color.FromArgb(31, 45, 75);
            lblStudentsList.Location = new Point(28, 21);
            lblStudentsList.Margin = new Padding(4, 0, 4, 0);
            lblStudentsList.Name = "lblStudentsList";
            lblStudentsList.Size = new Size(170, 36);
            lblStudentsList.TabIndex = 0;
            lblStudentsList.Text = "Students List";
            // 
            // pnlStudentInfo
            // 
            pnlStudentInfo.BackColor = Color.White;
            pnlStudentInfo.Controls.Add(btnDelete);
            pnlStudentInfo.Controls.Add(btnClear);
            pnlStudentInfo.Controls.Add(btnUpdate);
            pnlStudentInfo.Controls.Add(btnAdd);
            pnlStudentInfo.Controls.Add(cmbDepartment);
            pnlStudentInfo.Controls.Add(txtFullName);
            pnlStudentInfo.Controls.Add(txtEmail);
            pnlStudentInfo.Controls.Add(txtPhone);
            pnlStudentInfo.Controls.Add(txtStudentID);
            pnlStudentInfo.Controls.Add(lblDepartment);
            pnlStudentInfo.Controls.Add(lblPhone);
            pnlStudentInfo.Controls.Add(lblEmail);
            pnlStudentInfo.Controls.Add(lblFullName);
            pnlStudentInfo.Controls.Add(lblStudentID);
            pnlStudentInfo.Controls.Add(lblStudentInfo);
            pnlStudentInfo.Location = new Point(12, 15);
            pnlStudentInfo.Margin = new Padding(4);
            pnlStudentInfo.Name = "pnlStudentInfo";
            pnlStudentInfo.Size = new Size(388, 737);
            pnlStudentInfo.TabIndex = 3;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(247, 238, 238);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            btnDelete.ForeColor = Color.FromArgb(160, 65, 65);
            btnDelete.Location = new Point(62, 660);
            btnDelete.Margin = new Padding(4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(119, 52);
            btnDelete.TabIndex = 15;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(239, 239, 247);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(31, 45, 75);
            btnClear.Location = new Point(200, 660);
            btnClear.Margin = new Padding(4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(119, 52);
            btnClear.TabIndex = 14;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(233, 222, 214);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.FromArgb(139, 119, 112);
            btnUpdate.Location = new Point(200, 600);
            btnUpdate.Margin = new Padding(4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(119, 52);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(190, 125, 120);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(62, 600);
            btnAdd.Margin = new Padding(4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(119, 52);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // cmbDepartment
            // 
            cmbDepartment.BackColor = Color.FromArgb(250, 250, 252);
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.Font = new Font("Segoe UI", 10F);
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Location = new Point(28, 546);
            cmbDepartment.Margin = new Padding(4);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(332, 36);
            cmbDepartment.TabIndex = 11;
            // 
            // txtFullName
            // 
            txtFullName.BackColor = Color.FromArgb(250, 250, 252);
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Font = new Font("Segoe UI", 10F);
            txtFullName.Location = new Point(28, 228);
            txtFullName.Margin = new Padding(4);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(332, 34);
            txtFullName.TabIndex = 10;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(250, 250, 252);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(28, 334);
            txtEmail.Margin = new Padding(4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(332, 34);
            txtEmail.TabIndex = 9;
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.FromArgb(250, 250, 252);
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 10F);
            txtPhone.Location = new Point(28, 440);
            txtPhone.Margin = new Padding(4);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(332, 34);
            txtPhone.TabIndex = 8;
            // 
            // txtStudentID
            // 
            txtStudentID.BackColor = Color.FromArgb(245, 245, 248);
            txtStudentID.BorderStyle = BorderStyle.FixedSingle;
            txtStudentID.Font = new Font("Segoe UI", 10F);
            txtStudentID.Location = new Point(28, 121);
            txtStudentID.Margin = new Padding(4);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(332, 34);
            txtStudentID.TabIndex = 6;
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDepartment.ForeColor = Color.FromArgb(75, 85, 105);
            lblDepartment.Location = new Point(28, 512);
            lblDepartment.Margin = new Padding(4, 0, 4, 0);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(115, 25);
            lblDepartment.TabIndex = 5;
            lblDepartment.Text = "Department";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPhone.ForeColor = Color.FromArgb(75, 85, 105);
            lblPhone.Location = new Point(28, 406);
            lblPhone.Margin = new Padding(4, 0, 4, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(66, 25);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Phone";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(75, 85, 105);
            lblEmail.Location = new Point(28, 300);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(58, 25);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFullName.ForeColor = Color.FromArgb(75, 85, 105);
            lblFullName.Location = new Point(28, 194);
            lblFullName.Margin = new Padding(4, 0, 4, 0);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(97, 25);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full Name";
            // 
            // lblStudentID
            // 
            lblStudentID.AutoSize = true;
            lblStudentID.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStudentID.ForeColor = Color.FromArgb(75, 85, 105);
            lblStudentID.Location = new Point(28, 88);
            lblStudentID.Margin = new Padding(4, 0, 4, 0);
            lblStudentID.Name = "lblStudentID";
            lblStudentID.Size = new Size(103, 25);
            lblStudentID.TabIndex = 1;
            lblStudentID.Text = "Student ID";
            // 
            // lblStudentInfo
            // 
            lblStudentInfo.AutoSize = true;
            lblStudentInfo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblStudentInfo.ForeColor = Color.FromArgb(31, 45, 75);
            lblStudentInfo.Location = new Point(25, 22);
            lblStudentInfo.Margin = new Padding(4, 0, 4, 0);
            lblStudentInfo.Name = "lblStudentInfo";
            lblStudentInfo.Size = new Size(265, 36);
            lblStudentInfo.TabIndex = 0;
            lblStudentInfo.Text = "Student Information";
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(120, 100, 95);
            pnlSidebar.Controls.Add(picLogout);
            pnlSidebar.Controls.Add(picReports);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(picGrades);
            pnlSidebar.Controls.Add(picCourses);
            pnlSidebar.Controls.Add(btnReports);
            pnlSidebar.Controls.Add(picStudents);
            pnlSidebar.Controls.Add(picLogo);
            pnlSidebar.Controls.Add(btnGrades);
            pnlSidebar.Controls.Add(lblAppName);
            pnlSidebar.Controls.Add(picDashboard);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(btnStudents);
            pnlSidebar.Controls.Add(btnCourses);
            pnlSidebar.Location = new Point(-1, -2);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(202, 905);
            pnlSidebar.TabIndex = 12;
            // 
            // picLogout
            // 
            picLogout.Image = Properties.Resources.logout;
            picLogout.Location = new Point(3, 786);
            picLogout.Name = "picLogout";
            picLogout.Size = new Size(30, 30);
            picLogout.SizeMode = PictureBoxSizeMode.Zoom;
            picLogout.TabIndex = 8;
            picLogout.TabStop = false;
            // 
            // picReports
            // 
            picReports.Image = Properties.Resources.reports;
            picReports.Location = new Point(3, 556);
            picReports.Name = "picReports";
            picReports.Size = new Size(30, 30);
            picReports.SizeMode = PictureBoxSizeMode.Zoom;
            picReports.TabIndex = 9;
            picReports.TabStop = false;
            // 
            // btnLogout
            // 
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(3, 786);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(199, 37);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // picGrades
            // 
            picGrades.Image = Properties.Resources.grades__1_;
            picGrades.Location = new Point(3, 482);
            picGrades.Name = "picGrades";
            picGrades.Size = new Size(30, 30);
            picGrades.TabIndex = 10;
            picGrades.TabStop = false;
            // 
            // picCourses
            // 
            picCourses.Image = Properties.Resources.courses;
            picCourses.Location = new Point(3, 404);
            picCourses.Name = "picCourses";
            picCourses.Size = new Size(30, 30);
            picCourses.SizeMode = PictureBoxSizeMode.Zoom;
            picCourses.TabIndex = 11;
            picCourses.TabStop = false;
            // 
            // btnReports
            // 
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.ForeColor = Color.White;
            btnReports.Location = new Point(3, 552);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(199, 34);
            btnReports.TabIndex = 5;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = true;
            // 
            // picStudents
            // 
            picStudents.BackColor = Color.FromArgb(216, 191, 192);
            picStudents.Image = Properties.Resources.students;
            picStudents.Location = new Point(3, 335);
            picStudents.Name = "picStudents";
            picStudents.Size = new Size(30, 30);
            picStudents.SizeMode = PictureBoxSizeMode.Zoom;
            picStudents.TabIndex = 12;
            picStudents.TabStop = false;
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.logo__1_;
            picLogo.Location = new Point(43, 38);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(115, 68);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // btnGrades
            // 
            btnGrades.FlatAppearance.BorderSize = 0;
            btnGrades.FlatStyle = FlatStyle.Flat;
            btnGrades.ForeColor = Color.White;
            btnGrades.Location = new Point(3, 482);
            btnGrades.Name = "btnGrades";
            btnGrades.Size = new Size(199, 32);
            btnGrades.TabIndex = 4;
            btnGrades.Text = "Grades";
            btnGrades.UseVisualStyleBackColor = true;
            // 
            // lblAppName
            // 
            lblAppName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(3, 131);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(196, 38);
            lblAppName.TabIndex = 0;
            lblAppName.Text = "Student Grades";
            lblAppName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picDashboard
            // 
            picDashboard.BackColor = Color.FromArgb(120, 100, 95);
            picDashboard.Image = Properties.Resources.dashboard__1_;
            picDashboard.Location = new Point(3, 271);
            picDashboard.Name = "picDashboard";
            picDashboard.Size = new Size(30, 30);
            picDashboard.SizeMode = PictureBoxSizeMode.Zoom;
            picDashboard.TabIndex = 7;
            picDashboard.TabStop = false;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(120, 100, 95);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(0, 271);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(202, 34);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // btnStudents
            // 
            btnStudents.BackColor = Color.FromArgb(216, 191, 192);
            btnStudents.FlatAppearance.BorderSize = 0;
            btnStudents.FlatStyle = FlatStyle.Flat;
            btnStudents.ForeColor = Color.White;
            btnStudents.Location = new Point(0, 335);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new Size(202, 34);
            btnStudents.TabIndex = 2;
            btnStudents.Text = "Students";
            btnStudents.UseVisualStyleBackColor = false;
            // 
            // btnCourses
            // 
            btnCourses.FlatAppearance.BorderSize = 0;
            btnCourses.FlatStyle = FlatStyle.Flat;
            btnCourses.ForeColor = Color.White;
            btnCourses.Location = new Point(0, 400);
            btnCourses.Name = "btnCourses";
            btnCourses.Size = new Size(202, 34);
            btnCourses.TabIndex = 3;
            btnCourses.Text = "Courses";
            btnCourses.UseVisualStyleBackColor = true;
            // 
            // StudentsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 243, 240);
            ClientSize = new Size(1475, 900);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "StudentsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Students Management";
            Load += StudentsForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAdmin).EndInit();
            ((System.ComponentModel.ISupportInitialize)picMenu).EndInit();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            pnlStudentList.ResumeLayout(false);
            pnlStudentList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            pnlStudentInfo.ResumeLayout(false);
            pnlStudentInfo.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogout).EndInit();
            ((System.ComponentModel.ISupportInitialize)picReports).EndInit();
            ((System.ComponentModel.ISupportInitialize)picGrades).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCourses).EndInit();
            ((System.ComponentModel.ISupportInitialize)picStudents).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picDashboard).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private PictureBox picAdmin;
        private PictureBox picMenu;
        private Label lbltitle;
        private Label lblAdminName;

        private Panel pnlMain;
        private Panel pnlStudentList;
        private Panel pnlStudentInfo;

        private Label lblStudentInfo;
        private Label lblDepartment;
        private Label lblPhone;
        private Label lblEmail;
        private Label lblFullName;
        private Label lblStudentID;

        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtStudentID;

        private ComboBox cmbDepartment;

        private Button btnDelete;
        private Button btnClear;
        private Button btnUpdate;
        private Button btnAdd;

        private Label lblStudentsList;
        private TextBox txtSearch;
        private Button btnSearch;

        private DataGridView dgvStudents;
        private DataGridViewTextBoxColumn StudentID;
        private DataGridViewTextBoxColumn FullNameColumn;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn Phone;
        private DataGridViewTextBoxColumn Department;
        private Panel pnlSidebar;
        private PictureBox picLogout;
        private PictureBox picReports;
        private Button btnLogout;
        private PictureBox picGrades;
        private PictureBox picCourses;
        private Button btnReports;
        private PictureBox picStudents;
        private PictureBox picLogo;
        private Button btnGrades;
        private Label lblAppName;
        private PictureBox picDashboard;
        private Button btnDashboard;
        private Button btnStudents;
        private Button btnCourses;
    }
}
