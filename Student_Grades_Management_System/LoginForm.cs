
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Student_Grades_Management_System.Data;

namespace Student_Grades_Management_System
{
    public partial class LoginForm : Form
    {
        private class ControlLayout
        {
            public Rectangle OriginalBounds { get; set; }
            public Size OriginalParentSize { get; set; }
            public Font OriginalFont { get; set; } = null!;
            public Font? AppliedFont { get; set; }
        }

        private readonly Dictionary<Control, ControlLayout> originalLayouts =
            new Dictionary<Control, ControlLayout>();

        private bool layoutCaptured;
        private bool isApplyingLayout;

        public LoginForm()
        {
            InitializeComponent();

            // Connect events
            btnLogin.Click += btnLogin_Click;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            // Password settings
            txtUsername.UseSystemPasswordChar = false;
            txtPassword.UseSystemPasswordChar = false;
            txtPassword.PasswordChar = '*';

            AcceptButton = btnLogin;

            // Allow resizing and maximizing
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;

            // Capture the original layout of the form controls.
            // This includes pnlLoginCard, so it will exist in the dictionary.
            originalLayouts.Clear();
            CaptureOriginalLayout(this);

            layoutCaptured = true;

            Resize += LoginForm_Resize;
        }

        private void CaptureOriginalLayout(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                originalLayouts[control] = new ControlLayout
                {
                    OriginalBounds = control.Bounds,
                    OriginalParentSize = parent.ClientSize,
                    OriginalFont = control.Font,
                    AppliedFont = null
                };

                CaptureOriginalLayout(control);
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            WindowState = FormWindowState.Maximized;

            ApplyResponsiveLayout();

            txtUsername.Focus();
        }

        private void LoginForm_Resize(object? sender, EventArgs e)
        {
            ApplyResponsiveLayout();
        }

        private void ApplyResponsiveLayout()
        {
            if (!layoutCaptured ||
                isApplyingLayout ||
                pnlLoginCard == null ||
                !originalLayouts.ContainsKey(pnlLoginCard))
            {
                return;
            }

            isApplyingLayout = true;

            try
            {
                ControlLayout cardLayout = originalLayouts[pnlLoginCard];

                int originalWidth = cardLayout.OriginalBounds.Width;
                int originalHeight = cardLayout.OriginalBounds.Height;

                if (originalWidth <= 0 || originalHeight <= 0)
                    return;

                // Keep a small margin around the login card.
                int availableWidth = Math.Max(1, ClientSize.Width - 80);
                int availableHeight = Math.Max(1, ClientSize.Height - 80);

                // Do not enlarge the card beyond its original size.
                // Only shrink it when the screen is smaller.
                float scaleX = (float)availableWidth / originalWidth;
                float scaleY = (float)availableHeight / originalHeight;

                float scale = Math.Min(1f, Math.Min(scaleX, scaleY));

                int cardWidth = Math.Max(1, (int)(originalWidth * scale));
                int cardHeight = Math.Max(1, (int)(originalHeight * scale));

                // Center the card inside the form.
                int cardX = (ClientSize.Width - cardWidth) / 2;
                int cardY = (ClientSize.Height - cardHeight) / 2;

                pnlLoginCard.SuspendLayout();

                pnlLoginCard.SetBounds(
                    cardX,
                    cardY,
                    cardWidth,
                    cardHeight
                );

                // Resize and reposition everything inside the card.
                ResizeControlsRecursively(pnlLoginCard, scale);

                pnlLoginCard.ResumeLayout(true);
            }
            finally
            {
                isApplyingLayout = false;
            }
        }

        private void ResizeControlsRecursively(Control parent, float scale)
        {
            foreach (Control control in parent.Controls)
            {
                if (!originalLayouts.TryGetValue(control, out ControlLayout? layout))
                    continue;

                Rectangle original = layout.OriginalBounds;

                int x = (int)(original.X * scale);
                int y = (int)(original.Y * scale);
                int width = Math.Max(1, (int)(original.Width * scale));
                int height = Math.Max(1, (int)(original.Height * scale));

                control.SetBounds(x, y, width, height);

                // Scale the font while preserving its original font family and style.
                float newFontSize = Math.Max(
                    6f,
                    layout.OriginalFont.Size * scale
                );

                if (layout.AppliedFont != null)
                {
                    control.Font = layout.OriginalFont;

                    layout.AppliedFont.Dispose();
                    layout.AppliedFont = null;
                }

                if (Math.Abs(newFontSize - layout.OriginalFont.Size) > 0.1f)
                {
                    Font scaledFont = new Font(
                        layout.OriginalFont.FontFamily,
                        newFontSize,
                        layout.OriginalFont.Style,
                        layout.OriginalFont.Unit
                    );

                    layout.AppliedFont = scaledFont;
                    control.Font = scaledFont;
                }
                else
                {
                    control.Font = layout.OriginalFont;
                }

                // Apply the same scaling to nested controls.
                ResizeControlsRecursively(control, scale);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            foreach (ControlLayout layout in originalLayouts.Values)
            {
                if (layout.AppliedFont != null)
                {
                    layout.AppliedFont.Dispose();
                    layout.AppliedFont = null;
                }
            }

            base.OnFormClosed(e);
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Keep this method for the existing Designer Load event.
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter both username and password.",
                    "Login Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                if (!ValidateCredentials(username, password))
                {
                    MessageBox.Show(
                        "Invalid username or password.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    txtPassword.Clear();
                    txtPassword.Focus();

                    return;
                }

                DashboardForm dashboard = new DashboardForm();

                dashboard.WindowState = FormWindowState.Maximized;

                dashboard.FormClosed += (s, args) =>
                {
                    Show();
                    WindowState = FormWindowState.Maximized;
                    txtPassword.Clear();
                    txtUsername.Focus();
                };

                Hide();
                dashboard.Show();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Database connection error:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An unexpected error occurred:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private bool ValidateCredentials(string username, string password)
        {
            const string query =
                "SELECT PasswordHash FROM dbo.Admins WHERE Username = @Username;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Username", System.Data.SqlDbType.NVarChar, 50)
                    .Value = username;

                connection.Open();

                object? result = command.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    return false;

                string storedHash = Convert.ToString(result) ?? string.Empty;

                string enteredHash = Convert.ToHexString(
                    SHA256.HashData(Encoding.UTF8.GetBytes(password))
                );

                return string.Equals(
                    storedHash,
                    enteredHash,
                    StringComparison.OrdinalIgnoreCase
                );
            }
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {
            // Keep this method for the existing Designer Click event.
        }
    }
}
