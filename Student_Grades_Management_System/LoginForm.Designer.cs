
namespace Student_Grades_Management_System
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlLoginCard = new Panel();
            chkShowPassword = new CheckBox();
            txtUsername = new TextBox();
            btnLogin = new Button();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblLogo = new Label();
            lblUsername = new Label();
            lblWelcome = new Label();

            pnlLoginCard.SuspendLayout();
            SuspendLayout();

            // pnlLoginCard
            pnlLoginCard.BackColor = Color.FromArgb(250, 242, 228);
            pnlLoginCard.BorderStyle = BorderStyle.FixedSingle;
            pnlLoginCard.Controls.Add(chkShowPassword);
            pnlLoginCard.Controls.Add(txtUsername);
            pnlLoginCard.Controls.Add(btnLogin);
            pnlLoginCard.Controls.Add(lblPassword);
            pnlLoginCard.Controls.Add(txtPassword);
            pnlLoginCard.Controls.Add(lblLogo);
            pnlLoginCard.Controls.Add(lblUsername);
            pnlLoginCard.Controls.Add(lblWelcome);
            pnlLoginCard.Font = new Font("Segoe UI", 24F);
            pnlLoginCard.Location = new Point(251, 182);
            pnlLoginCard.Name = "pnlLoginCard";
            pnlLoginCard.Size = new Size(1023, 592);
            pnlLoginCard.TabIndex = 0;

            // chkShowPassword
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 10F);
            chkShowPassword.ForeColor = Color.Navy;
            chkShowPassword.Location = new Point(32, 354);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(172, 32);
            chkShowPassword.TabIndex = 8;
            chkShowPassword.Text = "Show Password";
            chkShowPassword.UseVisualStyleBackColor = true;

            // txtUsername
            txtUsername.Font = new Font("Segoe UI", 9F);
            txtUsername.Location = new Point(24, 194);
            txtUsername.Multiline = true;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(964, 42);
            txtUsername.TabIndex = 7;

            // btnLogin
            btnLogin.BackColor = Color.FromArgb(216, 191, 192);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnLogin.ForeColor = Color.OldLace;
            btnLogin.Location = new Point(435, 489);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(166, 55);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;

            // lblPassword
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.ForeColor = Color.Navy;
            lblPassword.Location = new Point(24, 255);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(157, 32);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Password";

            // txtPassword
            txtPassword.Font = new Font(
                "Segoe UI",
                9F,
                FontStyle.Regular,
                GraphicsUnit.Point,
                0);
            txtPassword.Location = new Point(24, 290);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(964, 42);
            txtPassword.TabIndex = 4;

            // lblLogo
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font(
                "Arial Narrow",
                9F,
                FontStyle.Regular,
                GraphicsUnit.Point,
                0);
            lblLogo.ForeColor = Color.Navy;
            lblLogo.Location = new Point(386, 59);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(250, 22);
            lblLogo.TabIndex = 2;
            lblLogo.Text = "Student Grades Management System";

            // lblUsername
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.ForeColor = Color.Navy;
            lblUsername.Location = new Point(24, 159);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(157, 32);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username";

            // lblWelcome
            lblWelcome.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(120, 100, 95);
            lblWelcome.Location = new Point(324, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(380, 59);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome Back!";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            lblWelcome.Click += lblWelcome_Click;

            // LoginForm
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(120, 100, 95);
            ClientSize = new Size(1475, 900);

            Controls.Add(pnlLoginCard);

            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;

            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Login";
            Load += LoginForm_Load;

            pnlLoginCard.ResumeLayout(false);
            pnlLoginCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLoginCard;
        private Label lblWelcome;
        private Label lblUsername;
        private Label lblLogo;
        private TextBox txtPassword;
        private Label lblPassword;
        private Button btnLogin;
        private TextBox txtUsername;
        private CheckBox chkShowPassword;
    }
}
