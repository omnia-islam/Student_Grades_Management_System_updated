using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Student_Grades_Management_System.Data;

namespace Student_Grades_Management_System
{
    internal sealed class GradeEditorForm : Form
    {
        private readonly ComboBox cmbStudent = new();
        private readonly ComboBox cmbCourse = new();
        private readonly NumericUpDown nudScore = new();
        private readonly Button btnSave = new();
        private readonly Button btnCancel = new();
        private readonly int? gradeId;

        public int StudentId => Convert.ToInt32(cmbStudent.SelectedValue);
        public int CourseId => Convert.ToInt32(cmbCourse.SelectedValue);
        public decimal Score => nudScore.Value;

        public GradeEditorForm(int? gradeId = null, int? studentId = null,
            int? courseId = null, decimal? score = null)
        {
            this.gradeId = gradeId;
            Text = gradeId.HasValue ? "Edit Grade" : "Add Grade";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(440, 300);
            BackColor = Color.FromArgb(248, 246, 243);
            Font = new Font("Segoe UI", 9F);

            var title = new Label { Text = Text, Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 68, 92), AutoSize = true, Location = new Point(28, 20) };
            var lblStudent = MakeLabel("Student", 32, 78);
            var lblCourse = MakeLabel("Course", 32, 130);
            var lblScore = MakeLabel("Score (0–100)", 32, 182);
            cmbStudent.SetBounds(160, 74, 245, 32);
            cmbCourse.SetBounds(160, 126, 245, 32);
            nudScore.SetBounds(160, 178, 245, 32);
            cmbStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            nudScore.Minimum = 0; nudScore.Maximum = 100; nudScore.DecimalPlaces = 2;
            nudScore.Increment = 0.5M;
            btnSave.Text = "Save"; btnSave.SetBounds(220, 238, 85, 36);
            btnSave.BackColor = Color.FromArgb(120, 145, 116); btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat; btnSave.FlatAppearance.BorderSize = 0;
            btnCancel.Text = "Cancel"; btnCancel.SetBounds(320, 238, 85, 36);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnSave.Click += (_, _) => { if (ValidateSelection()) DialogResult = DialogResult.OK; };
            Controls.AddRange(new Control[] { title, lblStudent, lblCourse, lblScore,
                cmbStudent, cmbCourse, nudScore, btnSave, btnCancel });
            AcceptButton = btnSave; CancelButton = btnCancel;

            LoadReferenceData(studentId, courseId);
            if (score.HasValue) nudScore.Value = Math.Max(0, Math.Min(100, score.Value));
        }

        private static Label MakeLabel(string text, int x, int y) => new()
        { Text = text, AutoSize = true, Location = new Point(x, y + 7), ForeColor = Color.FromArgb(65, 75, 90) };

        private void LoadReferenceData(int? studentId, int? courseId)
        {
            // DataSet + SqlDataAdapter demonstrate disconnected data access for lookup data.
            using SqlConnection connection = DatabaseConnection.GetConnection();
            using var studentAdapter = new SqlDataAdapter(
                "SELECT StudentID, FullName FROM dbo.Students ORDER BY FullName;", connection);
            using var courseAdapter = new SqlDataAdapter(
                "SELECT CourseID, CourseName FROM dbo.Courses ORDER BY CourseCode;", connection);
            DataSet data = new("GradeEditorData");
            studentAdapter.Fill(data, "Students");
            courseAdapter.Fill(data, "Courses");
            cmbStudent.DisplayMember = "FullName"; cmbStudent.ValueMember = "StudentID";
            cmbStudent.DataSource = data.Tables["Students"];
            cmbCourse.DisplayMember = "CourseName"; cmbCourse.ValueMember = "CourseID";
            cmbCourse.DataSource = data.Tables["Courses"];
            if (studentId.HasValue) cmbStudent.SelectedValue = studentId.Value;
            if (courseId.HasValue) cmbCourse.SelectedValue = courseId.Value;
        }

        private bool ValidateSelection()
        {
            if (cmbStudent.SelectedValue == null || cmbCourse.SelectedValue == null)
            { MessageBox.Show("Select both a student and a course.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            return true;
        }
    }
}
