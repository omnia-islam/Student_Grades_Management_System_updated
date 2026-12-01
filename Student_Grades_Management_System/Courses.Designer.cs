
using System.Drawing;
using System.Windows.Forms;

namespace Student_Grades_Management_System
{
    partial class Courses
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
            pnlHeader = new Panel();
            picAdmin = new PictureBox();
            picMenu = new PictureBox();
            lbltitle = new Label();
            lblAdminName = new Label();
            pnlCourseEditor = new Panel();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnAdd = new Button();
            btnSearch = new Button();
            txtSearch = new TextBox();
            lblSearch = new Label();
            txtInstructor = new TextBox();
            lblInstructor = new Label();
            txtCreditHours = new TextBox();
            lblCreditHours = new Label();
            txtCourseCode = new TextBox();
            txtCourseName = new TextBox();
            lblCourseCode = new Label();
            lblCourseName = new Label();
            lblSectionTitle = new Label();
            panel1 = new Panel();
            dgvCourses = new DataGridView();
            CourseID = new DataGridViewTextBoxColumn();
            CourseCode = new DataGridViewTextBoxColumn();
            CourseName = new DataGridViewTextBoxColumn();
            CreditHours = new DataGridViewTextBoxColumn();
            Instructor = new DataGridViewTextBoxColumn();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogout).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picReports).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picGrades).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCourses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picStudents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picDashboard).BeginInit();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAdmin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picMenu).BeginInit();
            pnlCourseEditor.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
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
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(202, 900);
            pnlSidebar.TabIndex = 4;
            // 
            // picLogout
            // 
            picLogout.Image = Properties.Resources.logout;
            picLogout.Location = new Point(3, 786);
            picLogout.Name = "picLogout";
            picLogout.Size = new Size(33, 30);
            picLogout.SizeMode = PictureBoxSizeMode.Zoom;
            picLogout.TabIndex = 8;
            picLogout.TabStop = false;
            // 
            // picReports
            // 
            picReports.Image = Properties.Resources.reports;
            picReports.Location = new Point(3, 556);
            picReports.Name = "picReports";
            picReports.Size = new Size(33, 30);
            picReports.SizeMode = PictureBoxSizeMode.Zoom;
            picReports.TabIndex = 9;
            picReports.TabStop = false;
            // 
            // btnLogout
            // 
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9F);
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
            picGrades.BackColor = Color.FromArgb(120, 100, 95);
            picGrades.Image = Properties.Resources.grades__1_;
            picGrades.Location = new Point(3, 482);
            picGrades.Name = "picGrades";
            picGrades.Size = new Size(33, 30);
            picGrades.TabIndex = 10;
            picGrades.TabStop = false;
            // 
            // picCourses
            // 
            picCourses.BackColor = Color.FromArgb(216, 191, 192);
            picCourses.Image = Properties.Resources.courses;
            picCourses.Location = new Point(3, 404);
            picCourses.Name = "picCourses";
            picCourses.Size = new Size(33, 30);
            picCourses.SizeMode = PictureBoxSizeMode.Zoom;
            picCourses.TabIndex = 11;
            picCourses.TabStop = false;
            // 
            // btnReports
            // 
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 9F);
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
            picStudents.BackColor = Color.FromArgb(120, 100, 95);
            picStudents.Image = Properties.Resources.students;
            picStudents.Location = new Point(3, 335);
            picStudents.Name = "picStudents";
            picStudents.Size = new Size(33, 30);
            picStudents.SizeMode = PictureBoxSizeMode.Zoom;
            picStudents.TabIndex = 12;
            picStudents.TabStop = false;
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.logo__1_;
            picLogo.Location = new Point(34, 37);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(126, 68);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // btnGrades
            // 
            btnGrades.BackColor = Color.FromArgb(120, 100, 95);
            btnGrades.FlatAppearance.BorderSize = 0;
            btnGrades.FlatStyle = FlatStyle.Flat;
            btnGrades.Font = new Font("Segoe UI", 9F);
            btnGrades.ForeColor = Color.White;
            btnGrades.Location = new Point(3, 482);
            btnGrades.Name = "btnGrades";
            btnGrades.Size = new Size(199, 32);
            btnGrades.TabIndex = 4;
            btnGrades.Text = "Grades";
            btnGrades.UseVisualStyleBackColor = false;
            // 
            // lblAppName
            // 
            lblAppName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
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
            picDashboard.Size = new Size(33, 30);
            picDashboard.SizeMode = PictureBoxSizeMode.Zoom;
            picDashboard.TabIndex = 7;
            picDashboard.TabStop = false;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(120, 100, 95);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 9F);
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
            btnStudents.BackColor = Color.FromArgb(120, 100, 95);
            btnStudents.FlatAppearance.BorderSize = 0;
            btnStudents.FlatStyle = FlatStyle.Flat;
            btnStudents.Font = new Font("Segoe UI", 9F);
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
            btnCourses.BackColor = Color.FromArgb(216, 191, 192);
            btnCourses.FlatAppearance.BorderSize = 0;
            btnCourses.FlatStyle = FlatStyle.Flat;
            btnCourses.Font = new Font("Segoe UI", 9F);
            btnCourses.ForeColor = Color.White;
            btnCourses.Location = new Point(0, 400);
            btnCourses.Name = "btnCourses";
            btnCourses.Size = new Size(202, 34);
            btnCourses.TabIndex = 3;
            btnCourses.Text = "Courses";
            btnCourses.UseVisualStyleBackColor = false;
            // 
            // pnlHeader
            // 
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(picAdmin);
            pnlHeader.Controls.Add(picMenu);
            pnlHeader.Controls.Add(lbltitle);
            pnlHeader.Controls.Add(lblAdminName);
            pnlHeader.Location = new Point(212, 1);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1251, 58);
            pnlHeader.TabIndex = 8;
            // 
            // picAdmin
            // 
            picAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picAdmin.Image = Properties.Resources.Gemini_Generated_Image_ysh2i4ysh2i4ysh2;
            picAdmin.Location = new Point(1201, 15);
            picAdmin.Name = "picAdmin";
            picAdmin.Size = new Size(33, 30);
            picAdmin.SizeMode = PictureBoxSizeMode.Zoom;
            picAdmin.TabIndex = 9;
            picAdmin.TabStop = false;
            // 
            // picMenu
            // 
            picMenu.Image = Properties.Resources.Gemini_Generated_Image_dy3mpfdy3mpfdy3m;
            picMenu.Location = new Point(22, 15);
            picMenu.Name = "picMenu";
            picMenu.Size = new Size(33, 30);
            picMenu.SizeMode = PictureBoxSizeMode.Zoom;
            picMenu.TabIndex = 10;
            picMenu.TabStop = false;
            // 
            // lbltitle
            // 
            lbltitle.AutoSize = true;
            lbltitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lbltitle.ForeColor = Color.FromArgb(31, 45, 75);
            lbltitle.Location = new Point(62, 15);
            lbltitle.Name = "lbltitle";
            lbltitle.Size = new Size(262, 32);
            lbltitle.TabIndex = 7;
            lbltitle.Text = "Courses Management";
            // 
            // lblAdminName
            // 
            lblAdminName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAdminName.AutoSize = true;
            lblAdminName.BackColor = Color.White;
            lblAdminName.Font = new Font("Segoe UI", 12F);
            lblAdminName.ForeColor = Color.FromArgb(31, 45, 75);
            lblAdminName.Location = new Point(980, 15);
            lblAdminName.Name = "lblAdminName";
            lblAdminName.Size = new Size(195, 32);
            lblAdminName.TabIndex = 5;
            lblAdminName.Text = "Welcome, Admin";
            // 
            // pnlCourseEditor
            // 
            pnlCourseEditor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlCourseEditor.BackColor = Color.White;
            pnlCourseEditor.Controls.Add(btnUpdate);
            pnlCourseEditor.Controls.Add(btnDelete);
            pnlCourseEditor.Controls.Add(btnClear);
            pnlCourseEditor.Controls.Add(btnAdd);
            pnlCourseEditor.Controls.Add(btnSearch);
            pnlCourseEditor.Controls.Add(txtSearch);
            pnlCourseEditor.Controls.Add(lblSearch);
            pnlCourseEditor.Controls.Add(txtInstructor);
            pnlCourseEditor.Controls.Add(lblInstructor);
            pnlCourseEditor.Controls.Add(txtCreditHours);
            pnlCourseEditor.Controls.Add(lblCreditHours);
            pnlCourseEditor.Controls.Add(txtCourseCode);
            pnlCourseEditor.Controls.Add(txtCourseName);
            pnlCourseEditor.Controls.Add(lblCourseCode);
            pnlCourseEditor.Controls.Add(lblCourseName);
            pnlCourseEditor.Controls.Add(lblSectionTitle);
            pnlCourseEditor.Location = new Point(212, 102);
            pnlCourseEditor.Name = "pnlCourseEditor";
            pnlCourseEditor.Size = new Size(1251, 295);
            pnlCourseEditor.TabIndex = 10;
            // 
            // btnUpdate
            // 
            btnUpdate.Anchor = AnchorStyles.Top;
            btnUpdate.BackColor = Color.FromArgb(201, 166, 160);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(478, 244);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 36);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top;
            btnDelete.BackColor = Color.FromArgb(190, 125, 120);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(662, 244);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 36);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top;
            btnClear.BackColor = Color.FromArgb(233, 222, 214);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(139, 119, 112);
            btnClear.Location = new Point(853, 244);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 36);
            btnClear.TabIndex = 15;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top;
            btnAdd.BackColor = Color.FromArgb(168, 181, 160);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(297, 244);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 36);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.BackColor = Color.FromArgb(168, 181, 160);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(1136, 47);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 36);
            btnSearch.TabIndex = 11;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.BackColor = Color.FromArgb(245, 245, 248);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.ForeColor = Color.FromArgb(139, 119, 112);
            txtSearch.Location = new Point(686, 49);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(444, 34);
            txtSearch.TabIndex = 2;
            // 
            // lblSearch
            // 
            lblSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(75, 85, 105);
            lblSearch.Location = new Point(686, 20);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(140, 25);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search Courses";
            // 
            // txtInstructor
            // 
            txtInstructor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtInstructor.BackColor = Color.FromArgb(245, 245, 248);
            txtInstructor.BorderStyle = BorderStyle.FixedSingle;
            txtInstructor.Font = new Font("Segoe UI", 10F);
            txtInstructor.ForeColor = Color.FromArgb(139, 119, 112);
            txtInstructor.Location = new Point(686, 188);
            txtInstructor.Name = "txtInstructor";
            txtInstructor.Size = new Size(550, 34);
            txtInstructor.TabIndex = 10;
            // 
            // lblInstructor
            // 
            lblInstructor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblInstructor.AutoSize = true;
            lblInstructor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblInstructor.ForeColor = Color.FromArgb(75, 85, 105);
            lblInstructor.Location = new Point(686, 160);
            lblInstructor.Name = "lblInstructor";
            lblInstructor.Size = new Size(96, 25);
            lblInstructor.TabIndex = 9;
            lblInstructor.Text = "Instructor";
            // 
            // txtCreditHours
            // 
            txtCreditHours.BackColor = Color.FromArgb(245, 245, 248);
            txtCreditHours.BorderStyle = BorderStyle.FixedSingle;
            txtCreditHours.Font = new Font("Segoe UI", 10F);
            txtCreditHours.ForeColor = Color.FromArgb(139, 119, 112);
            txtCreditHours.Location = new Point(22, 188);
            txtCreditHours.Name = "txtCreditHours";
            txtCreditHours.Size = new Size(550, 34);
            txtCreditHours.TabIndex = 8;
            // 
            // lblCreditHours
            // 
            lblCreditHours.AutoSize = true;
            lblCreditHours.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCreditHours.ForeColor = Color.FromArgb(75, 85, 105);
            lblCreditHours.Location = new Point(24, 160);
            lblCreditHours.Name = "lblCreditHours";
            lblCreditHours.Size = new Size(119, 25);
            lblCreditHours.TabIndex = 7;
            lblCreditHours.Text = "Credit Hours";
            // 
            // txtCourseCode
            // 
            txtCourseCode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtCourseCode.BackColor = Color.FromArgb(245, 245, 248);
            txtCourseCode.BorderStyle = BorderStyle.FixedSingle;
            txtCourseCode.Font = new Font("Segoe UI", 10F);
            txtCourseCode.ForeColor = Color.FromArgb(139, 119, 112);
            txtCourseCode.Location = new Point(686, 123);
            txtCourseCode.Name = "txtCourseCode";
            txtCourseCode.Size = new Size(550, 34);
            txtCourseCode.TabIndex = 6;
            // 
            // txtCourseName
            // 
            txtCourseName.BackColor = Color.FromArgb(245, 245, 248);
            txtCourseName.BorderStyle = BorderStyle.FixedSingle;
            txtCourseName.Font = new Font("Segoe UI", 10F);
            txtCourseName.ForeColor = Color.FromArgb(139, 119, 112);
            txtCourseName.Location = new Point(22, 82);
            txtCourseName.Name = "txtCourseName";
            txtCourseName.Size = new Size(550, 34);
            txtCourseName.TabIndex = 5;
            // 
            // lblCourseCode
            // 
            lblCourseCode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCourseCode.AutoSize = true;
            lblCourseCode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCourseCode.ForeColor = Color.FromArgb(75, 85, 105);
            lblCourseCode.Location = new Point(686, 95);
            lblCourseCode.Name = "lblCourseCode";
            lblCourseCode.Size = new Size(118, 25);
            lblCourseCode.TabIndex = 4;
            lblCourseCode.Text = "Course Code";
            // 
            // lblCourseName
            // 
            lblCourseName.AutoSize = true;
            lblCourseName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCourseName.ForeColor = Color.FromArgb(75, 85, 105);
            lblCourseName.Location = new Point(24, 58);
            lblCourseName.Name = "lblCourseName";
            lblCourseName.Size = new Size(125, 25);
            lblCourseName.TabIndex = 3;
            lblCourseName.Text = "Course Name";
            // 
            // lblSectionTitle
            // 
            lblSectionTitle.AutoSize = true;
            lblSectionTitle.BackColor = Color.White;
            lblSectionTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblSectionTitle.ForeColor = Color.FromArgb(31, 45, 75);
            lblSectionTitle.Location = new Point(16, 9);
            lblSectionTitle.Name = "lblSectionTitle";
            lblSectionTitle.Size = new Size(252, 36);
            lblSectionTitle.TabIndex = 0;
            lblSectionTitle.Text = "Course Information";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.White;
            panel1.Controls.Add(dgvCourses);
            panel1.Location = new Point(212, 442);
            panel1.Name = "panel1";
            panel1.Size = new Size(1251, 424);
            panel1.TabIndex = 11;
            // 
            // dgvCourses
            // 
            dgvCourses.AllowUserToAddRows = false;
            dgvCourses.AllowUserToDeleteRows = false;
            dgvCourses.AllowUserToResizeRows = false;
            dgvCourses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCourses.BackgroundColor = Color.White;
            dgvCourses.BorderStyle = BorderStyle.None;
            dgvCourses.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCourses.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvCourses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCourses.ColumnHeadersHeight = 42;
            dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCourses.Columns.AddRange(new DataGridViewColumn[] { CourseID, CourseCode, CourseName, CreditHours, Instructor });
            dgvCourses.EnableHeadersVisualStyles = false;
            dgvCourses.GridColor = Color.FromArgb(235, 235, 240);
            dgvCourses.Location = new Point(22, 46);
            dgvCourses.MultiSelect = false;
            dgvCourses.Name = "dgvCourses";
            dgvCourses.ReadOnly = true;
            dgvCourses.RowHeadersVisible = false;
            dgvCourses.RowHeadersWidth = 62;
            dgvCourses.RowTemplate.Height = 38;
            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.Size = new Size(1214, 355);
            dgvCourses.TabIndex = 10;
            // 
            // CourseID
            // 
            CourseID.FillWeight = 45F;
            CourseID.HeaderText = "ID";
            CourseID.MinimumWidth = 60;
            CourseID.Name = "CourseID";
            CourseID.ReadOnly = true;
            // 
            // CourseCode
            // 
            CourseCode.FillWeight = 90F;
            CourseCode.HeaderText = "Course Code";
            CourseCode.MinimumWidth = 100;
            CourseCode.Name = "CourseCode";
            CourseCode.ReadOnly = true;
            // 
            // CourseName
            // 
            CourseName.FillWeight = 120F;
            CourseName.HeaderText = "Course Name";
            CourseName.MinimumWidth = 150;
            CourseName.Name = "CourseName";
            CourseName.ReadOnly = true;
            // 
            // CreditHours
            // 
            CreditHours.FillWeight = 75F;
            CreditHours.HeaderText = "Credit Hours";
            CreditHours.MinimumWidth = 100;
            CreditHours.Name = "CreditHours";
            CreditHours.ReadOnly = true;
            // 
            // Instructor
            // 
            Instructor.FillWeight = 110F;
            Instructor.HeaderText = "Instructor";
            Instructor.MinimumWidth = 120;
            Instructor.Name = "Instructor";
            Instructor.ReadOnly = true;
            // 
            // Courses
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 244, 240);
            ClientSize = new Size(1475, 900);
            Controls.Add(panel1);
            Controls.Add(pnlCourseEditor);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ForeColor = Color.White;
            MinimumSize = new Size(1180, 760);
            Name = "Courses";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Courses Management";
            Load += Courses_Load;
            pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogout).EndInit();
            ((System.ComponentModel.ISupportInitialize)picReports).EndInit();
            ((System.ComponentModel.ISupportInitialize)picGrades).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCourses).EndInit();
            ((System.ComponentModel.ISupportInitialize)picStudents).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picDashboard).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAdmin).EndInit();
            ((System.ComponentModel.ISupportInitialize)picMenu).EndInit();
            pnlCourseEditor.ResumeLayout(false);
            pnlCourseEditor.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
            ResumeLayout(false);
        }

        #endregion

        // Sidebar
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

        // Header
        private Panel pnlHeader;
        private PictureBox picAdmin;
        private PictureBox picMenu;
        private Label lbltitle;
        private Label lblAdminName;

        // Course editor
        private Panel pnlCourseEditor;
        private Label lblSectionTitle;

        private Label lblSearch;
        private TextBox txtSearch;

        private Label lblCourseName;
        private Label lblCourseCode;
        private TextBox txtCourseName;
        private TextBox txtCourseCode;

        private Label lblCreditHours;
        private TextBox txtCreditHours;

        private Label lblInstructor;
        private TextBox txtInstructor;

        // Buttons
        private Button btnSearch;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        // Courses table
        private Panel panel1;
        private DataGridView dgvCourses;
        private DataGridViewTextBoxColumn CourseID;
        private DataGridViewTextBoxColumn CourseCode;
        private DataGridViewTextBoxColumn CourseName;
        private DataGridViewTextBoxColumn CreditHours;
        private DataGridViewTextBoxColumn Instructor;
    }
}
