using System;
using System.Drawing;
using System.Windows.Forms;
using EventMS.Database;
using EventMS.Models;

namespace EventMS.Forms
{
    public class frmLogin : Form
    {
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Label lblError;
        private string _selectedRole;  // Stores the role user selected (Host/Attendee)

        // Constructor accepting role - used when coming from role selection flow
        public frmLogin(string role)
        {
            _selectedRole = role;
            BuildUI();
        }

        // Default constructor - for backward compatibility
        public frmLogin()
        {
            _selectedRole = "User";  // Default to regular user
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = $"EventMS — Login as {_selectedRole}";
            this.Size = new Size(420, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 50);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitle = new Label
            {
                Text = $"{_selectedRole} Login",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                Location = new Point(100, 40),
                AutoSize = true
            };

            Label lblSub = new Label
            {
                Text = "Sign in to continue",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 10),
                Location = new Point(135, 85),
                AutoSize = true
            };

            Panel pnlCard = new Panel
            {
                Location = new Point(40, 130),
                Size = new Size(330, 290),
                BackColor = Color.FromArgb(45, 45, 75)
            };

            Label lblEmail = MakeLabel("Email Address", new Point(15, 15));
            txtEmail = MakeTextBox(new Point(15, 38));
            // Removed default test credentials - users must enter their own

            Label lblPw = MakeLabel("Password", new Point(15, 80));
            txtPassword = MakeTextBox(new Point(15, 103));
            txtPassword.UseSystemPasswordChar = true;
            // Removed default test password

            lblError = new Label
            {
                Text = "",
                ForeColor = Color.Tomato,
                Font = new Font("Segoe UI", 9),
                Location = new Point(15, 150),
                Size = new Size(300, 20)
            };

            Button btnLogin = new Button
            {
                Text = "LOGIN",
                Location = new Point(15, 175),
                Size = new Size(300, 45),
                BackColor = Color.FromArgb(80, 120, 200),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            Button btnRegister = new Button
            {
                Text = "Create Account",
                Location = new Point(15, 230),
                Size = new Size(300, 35),
                BackColor = Color.Transparent,
                ForeColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            // Open register form with same role user selected
            btnRegister.Click += (s, e) => { new frmRegister(_selectedRole).ShowDialog(); };

            pnlCard.Controls.AddRange(new Control[] {
                lblEmail, txtEmail, lblPw, txtPassword, lblError, btnLogin, btnRegister
            });

            this.Controls.AddRange(new Control[] { lblTitle, lblSub, pnlCard });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please fill in all fields.";
                return;
            }

            try
            {
                UserRepository repo = new UserRepository();
                UserModel user = repo.GetUserByEmail(email);

                if (user == null)
                {
                    lblError.Text = "No account found with that email.";
                    return;
                }

                // Validate user has the correct role they selected
                // Admin can log in through any role path
                if (user.Role != _selectedRole && user.Role != "Admin")
                {
                    lblError.Text = $"This account is not registered as a {_selectedRole}.";
                    return;
                }

                string inputHash = HashPassword(password);
                if (user.PasswordHash != inputHash)
                {
                    lblError.Text = "Incorrect password.";
                    return;
                }

                // Successful login - go to dashboard
                this.Hide();
                new frmDashboard(user).Show();
            }
            catch (Exception ex)
            {
                lblError.Text = "Login failed: " + ex.Message;
            }
        }

        private string HashPassword(string raw)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(raw);
                byte[] hash = sha.ComputeHash(bytes);
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                foreach (byte b in hash)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private Label MakeLabel(string text, Point loc)
        {
            return new Label
            {
                Text = text,
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9),
                Location = loc,
                AutoSize = true
            };
        }

        private TextBox MakeTextBox(Point loc)
        {
            return new TextBox
            {
                Location = loc,
                Size = new Size(300, 30),
                BackColor = Color.FromArgb(60, 60, 95),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
        }
    }
}
