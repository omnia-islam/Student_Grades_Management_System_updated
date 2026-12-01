namespace Student_Grades_Management_System
{
    partial class GradesForm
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
            txtSearchBar = new TextBox();
            btnSearch = new Button();
            btnAddGrade = new Button();
            btnEditGrade = new Button();
            btnDeleteGrade = new Button();
            dgvGrades = new DataGridView();
            GradeID = new DataGridViewTextBoxColumn();
            StudentID = new DataGridViewTextBoxColumn();
            CourseName = new DataGridViewTextBoxColumn();
            Score = new DataGridViewTextBoxColumn();
            LetterGrade = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            lblFilterCourse = new Label();
            cmbCourseFilter = new ComboBox();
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
            ((System.ComponentModel.ISupportInitialize)dgvGrades).BeginInit();
            SuspendLayout();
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
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(202, 900);
            pnlSidebar.TabIndex = 3;
            // 
            // picLogout
            // 
            picLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            picLogout.Image = Properties.Resources.logout;
            picLogout.Location = new Point(18, 832);
            picLogout.Name = "picLogout";
            picLogout.Size = new Size(27, 27);
            picLogout.SizeMode = PictureBoxSizeMode.Zoom;
            picLogout.TabIndex = 8;
            picLogout.TabStop = false;
            // 
            // picReports
            // 
            picReports.Image = Properties.Resources.reports;
            picReports.Location = new Point(18, 557);
            picReports.Name = "picReports";
            picReports.Size = new Size(27, 27);
            picReports.SizeMode = PictureBoxSizeMode.Zoom;
            picReports.TabIndex = 9;
            picReports.TabStop = false;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnLogout.BackColor = Color.FromArgb(120, 100, 95);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9F);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(0, 825);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(202, 42);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // picGrades
            // 
            picGrades.BackColor = Color.FromArgb(205, 170, 174);
            picGrades.Image = Properties.Resources.grades__1_;
            picGrades.Location = new Point(18, 487);
            picGrades.Name = "picGrades";
            picGrades.Size = new Size(27, 27);
            picGrades.SizeMode = PictureBoxSizeMode.Zoom;
            picGrades.TabIndex = 10;
            picGrades.TabStop = false;
            // 
            // picCourses
            // 
            picCourses.Image = Properties.Resources.courses;
            picCourses.Location = new Point(18, 417);
            picCourses.Name = "picCourses";
            picCourses.Size = new Size(27, 27);
            picCourses.SizeMode = PictureBoxSizeMode.Zoom;
            picCourses.TabIndex = 11;
            picCourses.TabStop = false;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.FromArgb(120, 100, 95);
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 9F);
            btnReports.ForeColor = Color.White;
            btnReports.Location = new Point(0, 550);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(202, 42);
            btnReports.TabIndex = 5;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = false;
            // 
            // picStudents
            // 
            picStudents.BackColor = Color.FromArgb(120, 100, 95);
            picStudents.Image = Properties.Resources.students;
            picStudents.Location = new Point(18, 347);
            picStudents.Name = "picStudents";
            picStudents.Size = new Size(27, 27);
            picStudents.SizeMode = PictureBoxSizeMode.Zoom;
            picStudents.TabIndex = 12;
            picStudents.TabStop = false;
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.logo__1_;
            picLogo.Location = new Point(33, 38);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(124, 75);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // btnGrades
            // 
            btnGrades.BackColor = Color.FromArgb(205, 170, 174);
            btnGrades.FlatAppearance.BorderSize = 0;
            btnGrades.FlatStyle = FlatStyle.Flat;
            btnGrades.Font = new Font("Segoe UI", 9F);
            btnGrades.ForeColor = Color.White;
            btnGrades.Location = new Point(0, 480);
            btnGrades.Name = "btnGrades";
            btnGrades.Size = new Size(202, 42);
            btnGrades.TabIndex = 4;
            btnGrades.Text = "Grades";
            btnGrades.UseVisualStyleBackColor = false;
            // 
            // lblAppName
            // 
            lblAppName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(0, 130);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(197, 40);
            lblAppName.TabIndex = 0;
            lblAppName.Text = "Student Grades";
            lblAppName.TextAlign = ContentAlignment.MiddleCenter;
            lblAppName.Click += lblAppName_Click;
            // 
            // picDashboard
            // 
            picDashboard.BackColor = Color.FromArgb(120, 100, 95);
            picDashboard.Image = Properties.Resources.dashboard__1_;
            picDashboard.Location = new Point(18, 277);
            picDashboard.Name = "picDashboard";
            picDashboard.Size = new Size(27, 27);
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
            btnDashboard.Location = new Point(0, 270);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(202, 42);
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
            btnStudents.Location = new Point(0, 340);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new Size(199, 42);
            btnStudents.TabIndex = 2;
            btnStudents.Text = "Students";
            btnStudents.UseVisualStyleBackColor = false;
            // 
            // btnCourses
            // 
            btnCourses.BackColor = Color.FromArgb(120, 100, 95);
            btnCourses.FlatAppearance.BorderSize = 0;
            btnCourses.FlatStyle = FlatStyle.Flat;
            btnCourses.Font = new Font("Segoe UI", 9F);
            btnCourses.ForeColor = Color.White;
            btnCourses.Location = new Point(0, 410);
            btnCourses.Name = "btnCourses";
            btnCourses.Size = new Size(202, 42);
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
            pnlHeader.Location = new Point(242, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1208, 58);
            pnlHeader.TabIndex = 8;
            // 
            // picAdmin
            // 
            picAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picAdmin.Image = Properties.Resources.Gemini_Generated_Image_ysh2i4ysh2i4ysh2;
            picAdmin.Location = new Point(1160, 15);
            picAdmin.Name = "picAdmin";
            picAdmin.Size = new Size(30, 30);
            picAdmin.SizeMode = PictureBoxSizeMode.Zoom;
            picAdmin.TabIndex = 9;
            picAdmin.TabStop = false;
            // 
            // picMenu
            // 
            picMenu.Image = Properties.Resources.Gemini_Generated_Image_dy3mpfdy3mpfdy3m;
            picMenu.Location = new Point(20, 15);
            picMenu.Name = "picMenu";
            picMenu.Size = new Size(30, 30);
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
            lbltitle.Size = new Size(251, 32);
            lbltitle.TabIndex = 7;
            lbltitle.Text = "Grades Management";
            // 
            // lblAdminName
            // 
            lblAdminName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAdminName.AutoSize = true;
            lblAdminName.Font = new Font("Segoe UI", 12F);
            lblAdminName.ForeColor = Color.FromArgb(31, 45, 75);
            lblAdminName.Location = new Point(944, 13);
            lblAdminName.Name = "lblAdminName";
            lblAdminName.Size = new Size(195, 32);
            lblAdminName.TabIndex = 5;
            lblAdminName.Text = "Welcome, Admin";
            // 
            // txtSearchBar
            // 
            txtSearchBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchBar.BackColor = Color.White;
            txtSearchBar.BorderStyle = BorderStyle.FixedSingle;
            txtSearchBar.Font = new Font("Segoe UI", 9F);
            txtSearchBar.Location = new Point(944, 121);
            txtSearchBar.Name = "txtSearchBar";
            txtSearchBar.PlaceholderText = "Search Grades...";
            txtSearchBar.Size = new Size(384, 31);
            txtSearchBar.TabIndex = 9;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.BackColor = Color.FromArgb(168, 181, 160);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(1338, 115);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 42);
            btnSearch.TabIndex = 10;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnAddGrade
            // 
            btnAddGrade.BackColor = Color.FromArgb(120, 145, 116);
            btnAddGrade.FlatAppearance.BorderSize = 0;
            btnAddGrade.FlatStyle = FlatStyle.Flat;
            btnAddGrade.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnAddGrade.ForeColor = Color.White;
            btnAddGrade.Location = new Point(522, 178);
            btnAddGrade.Name = "btnAddGrade";
            btnAddGrade.Size = new Size(145, 36);
            btnAddGrade.TabIndex = 14;
            btnAddGrade.Text = "Add Grade";
            btnAddGrade.UseVisualStyleBackColor = false;
            // 
            // btnEditGrade
            // 
            btnEditGrade.BackColor = Color.FromArgb(89, 112, 145);
            btnEditGrade.FlatAppearance.BorderSize = 0;
            btnEditGrade.FlatStyle = FlatStyle.Flat;
            btnEditGrade.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnEditGrade.ForeColor = Color.White;
            btnEditGrade.Location = new Point(796, 178);
            btnEditGrade.Name = "btnEditGrade";
            btnEditGrade.Size = new Size(135, 36);
            btnEditGrade.TabIndex = 15;
            btnEditGrade.Text = "Edit Selected";
            btnEditGrade.UseVisualStyleBackColor = false;
            // 
            // btnDeleteGrade
            // 
            btnDeleteGrade.BackColor = Color.FromArgb(170, 105, 105);
            btnDeleteGrade.FlatAppearance.BorderSize = 0;
            btnDeleteGrade.FlatStyle = FlatStyle.Flat;
            btnDeleteGrade.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnDeleteGrade.ForeColor = Color.White;
            btnDeleteGrade.Location = new Point(1060, 178);
            btnDeleteGrade.Name = "btnDeleteGrade";
            btnDeleteGrade.Size = new Size(145, 36);
            btnDeleteGrade.TabIndex = 16;
            btnDeleteGrade.Text = "Delete Selected";
            btnDeleteGrade.UseVisualStyleBackColor = false;
            // 
            // dgvGrades
            // 
            dgvGrades.AllowUserToAddRows = false;
            dgvGrades.AllowUserToDeleteRows = false;
            dgvGrades.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(250, 249, 252);
            dgvGrades.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvGrades.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvGrades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGrades.BackgroundColor = Color.FromArgb(246, 243, 240);
            dgvGrades.BorderStyle = BorderStyle.None;
            dgvGrades.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvGrades.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvGrades.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvGrades.ColumnHeadersHeight = 38;
            dgvGrades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvGrades.Columns.AddRange(new DataGridViewColumn[] { GradeID, StudentID, CourseName, Score, LetterGrade, Status });
            dgvGrades.EnableHeadersVisualStyles = false;
            dgvGrades.GridColor = Color.FromArgb(220, 214, 208);
            dgvGrades.Location = new Point(242, 235);
            dgvGrades.MultiSelect = false;
            dgvGrades.Name = "dgvGrades";
            dgvGrades.ReadOnly = true;
            dgvGrades.RowHeadersVisible = false;
            dgvGrades.RowHeadersWidth = 50;
            dgvGrades.RowTemplate.Height = 34;
            dgvGrades.ScrollBars = ScrollBars.Vertical;
            dgvGrades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGrades.Size = new Size(1208, 680);
            dgvGrades.TabIndex = 11;
            // 
            // GradeID
            // 
            GradeID.DataPropertyName = "GradeID";
            GradeID.FillWeight = 12F;
            GradeID.HeaderText = "Grade ID";
            GradeID.MinimumWidth = 65;
            GradeID.Name = "GradeID";
            GradeID.ReadOnly = true;
            // 
            // StudentID
            // 
            StudentID.DataPropertyName = "StudentID";
            StudentID.FillWeight = 14F;
            StudentID.HeaderText = "Student ID";
            StudentID.MinimumWidth = 75;
            StudentID.Name = "StudentID";
            StudentID.ReadOnly = true;
            // 
            // CourseName
            // 
            CourseName.DataPropertyName = "CourseName";
            CourseName.FillWeight = 24F;
            CourseName.HeaderText = "Course Name";
            CourseName.MinimumWidth = 100;
            CourseName.Name = "CourseName";
            CourseName.ReadOnly = true;
            // 
            // Score
            // 
            Score.DataPropertyName = "Score";
            Score.FillWeight = 14F;
            Score.HeaderText = "Score";
            Score.MinimumWidth = 65;
            Score.Name = "Score";
            Score.ReadOnly = true;
            // 
            // LetterGrade
            // 
            LetterGrade.DataPropertyName = "LetterGrade";
            LetterGrade.FillWeight = 18F;
            LetterGrade.HeaderText = "Letter Grade";
            LetterGrade.MinimumWidth = 80;
            LetterGrade.Name = "LetterGrade";
            LetterGrade.ReadOnly = true;
            // 
            // Status
            // 
            Status.DataPropertyName = "Status";
            Status.FillWeight = 18F;
            Status.HeaderText = "Status";
            Status.MinimumWidth = 70;
            Status.Name = "Status";
            Status.ReadOnly = true;
            // 
            // lblFilterCourse
            // 
            lblFilterCourse.AutoSize = true;
            lblFilterCourse.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFilterCourse.ForeColor = Color.FromArgb(31, 45, 75);
            lblFilterCourse.Location = new Point(242, 121);
            lblFilterCourse.Name = "lblFilterCourse";
            lblFilterCourse.Size = new Size(85, 28);
            lblFilterCourse.TabIndex = 12;
            lblFilterCourse.Text = "Courses";
            // 
            // cmbCourseFilter
            // 
            cmbCourseFilter.BackColor = Color.White;
            cmbCourseFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCourseFilter.Font = new Font("Segoe UI", 9F);
            cmbCourseFilter.ForeColor = Color.FromArgb(75, 85, 105);
            cmbCourseFilter.FormattingEnabled = true;
            cmbCourseFilter.Location = new Point(333, 120);
            cmbCourseFilter.Name = "cmbCourseFilter";
            cmbCourseFilter.Size = new Size(459, 33);
            cmbCourseFilter.TabIndex = 13;
            // 
            // GradesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 243, 240);
            ClientSize = new Size(1475, 900);
            Controls.Add(cmbCourseFilter);
            Controls.Add(lblFilterCourse);
            Controls.Add(btnAddGrade);
            Controls.Add(btnEditGrade);
            Controls.Add(btnDeleteGrade);
            Controls.Add(dgvGrades);
            Controls.Add(btnSearch);
            Controls.Add(txtSearchBar);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1100, 700);
            Name = "GradesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Grades Management";
            Load += GradesForm_Load;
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
            ((System.ComponentModel.ISupportInitialize)dgvGrades).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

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

        private Panel pnlHeader;
        private PictureBox picAdmin;
        private PictureBox picMenu;
        private Label lbltitle;
        private Label lblAdminName;

        private TextBox txtSearchBar;
        private Button btnSearch;
        private Button btnAddGrade;
        private Button btnEditGrade;
        private Button btnDeleteGrade;

        private DataGridView dgvGrades;
        private DataGridViewTextBoxColumn GradeID;
        private DataGridViewTextBoxColumn StudentID;
        private DataGridViewTextBoxColumn CourseName;
        private DataGridViewTextBoxColumn Score;
        private DataGridViewTextBoxColumn LetterGrade;
        private DataGridViewTextBoxColumn Status;

        private Label lblFilterCourse;
        private ComboBox cmbCourseFilter;
    }
}