using System;
using System.Drawing;
using System.Windows.Forms;
using EventMS.Database;
using EventMS.Models;

namespace EventMS.Forms
{
    public class frmRegister : Form
    {
        private TextBox txtName, txtEmail, txtPhone, txtPassword, txtConfirm;
        private Label lblError;
        private string _selectedRole;  // Role the user will be registered as

        // Constructor accepting role - used when coming from role selection flow
        public frmRegister(string role)
        {
            _selectedRole = role;
            BuildUI();
        }

        // Default constructor - for backward compatibility
        public frmRegister()
        {
            _selectedRole = "User";  // Default to regular user
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = $"EventMS — Register as {_selectedRole}";
            this.Size = new Size(420, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 50);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitle = new Label
            {
                Text = $"Create {_selectedRole} Account",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(80, 30),
                AutoSize = true
            };

            Panel pnlCard = new Panel
            {
                Location = new Point(30, 80),
                Size = new Size(350, 440),
                BackColor = Color.FromArgb(45, 45, 75)
            };

            int y = 15;
            txtName     = AddField(pnlCard, "Full Name", ref y);
            txtEmail    = AddField(pnlCard, "Email Address", ref y);
            txtPhone    = AddField(pnlCard, "Phone Number", ref y);
            txtPassword = AddField(pnlCard, "Password", ref y, isPassword: true);
            txtConfirm  = AddField(pnlCard, "Confirm Password", ref y, isPassword: true);

            lblError = new Label
            {
                Text = "",
                ForeColor = Color.Tomato,
                Location = new Point(15, y),
                Size = new Size(320, 20)
            };
            y += 25;

            Button btnReg = new Button
            {
                Text = "REGISTER",
                Location = new Point(15, y),
                Size = new Size(320, 45),
                BackColor = Color.FromArgb(80, 180, 120),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnReg.FlatAppearance.BorderSize = 0;
            btnReg.Click += BtnRegister_Click;

            pnlCard.Controls.AddRange(new Control[] { lblError, btnReg });
            this.Controls.AddRange(new Control[] { lblTitle, pnlCard });
        }

        private TextBox AddField(Panel parent, string label, ref int y, bool isPassword = false)
        {
            Label lbl = new Label
            {
                Text = label,
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9),
                Location = new Point(15, y),
                AutoSize = true
            };
            y += 22;

            TextBox tb = new TextBox
            {
                Location = new Point(15, y),
                Size = new Size(320, 30),
                BackColor = Color.FromArgb(60, 60, 95),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10),
                UseSystemPasswordChar = isPassword
            };
            y += 45;

            parent.Controls.Add(lbl);
            parent.Controls.Add(tb);
            return tb;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string name    = txtName.Text.Trim();
            string email   = txtEmail.Text.Trim();
            string phone   = txtPhone.Text.Trim();
            string pw      = txtPassword.Text;
            string confirm = txtConfirm.Text;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(pw))
            {
                lblError.Text = "All fields are required.";
                return;
            }

            if (pw != confirm)
            {
                lblError.Text = "Passwords do not match.";
                return;
            }

            if (pw.Length < 6)
            {
                lblError.Text = "Password must be at least 6 characters.";
                return;
            }

            try
            {
                UserRepository repo = new UserRepository();

                if (repo.EmailExists(email))
                {
                    lblError.Text = "An account with this email already exists.";
                    return;
                }

                string pwHash = HashPassword(pw);
                // Create new user with the role they selected (Host or Attendee)
                UserModel newUser = new UserModel(0, name, email, phone, pwHash, _selectedRole);
                int newId = repo.InsertUser(newUser);

                if (newId > 0)
                {
                    MessageBox.Show("Account created successfully! You can now log in.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Set DialogResult to OK to signal successful registration to parent
                    this.DialogResult = DialogResult.OK;
                    // Open the login form with the selected role
                    frmLogin loginForm = new frmLogin(_selectedRole);
                    loginForm.Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Registration failed: " + ex.Message;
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
    }
}
