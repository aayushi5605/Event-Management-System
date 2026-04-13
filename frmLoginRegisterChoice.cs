using System;
using System.Drawing;
using System.Windows.Forms;

namespace EventMS.Forms
{
    // Second step in authentication flow - shows Login/Register options
    // User has already selected their role (Host or Attendee)
    // Now they choose if they want to log in or create a new account
    public class frmLoginRegisterChoice : Form
    {
        private string _selectedRole;  // "Host" or "Attendee"

        public frmLoginRegisterChoice(string role)
        {
            _selectedRole = role;
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = $"EventMS - {_selectedRole} Authentication";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 50);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Header showing which role they selected
            Label lblTitle = new Label
            {
                Text = $"Welcome, {_selectedRole}!",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                Location = new Point(180, 60),
                AutoSize = true
            };

            Label lblSubtitle = new Label
            {
                Text = "Please choose an option to continue",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 12),
                Location = new Point(200, 110),
                AutoSize = true
            };

            // Login button - for existing users
            Button btnLogin = new Button
            {
                Text = "LOGIN",
                Location = new Point(200, 180),
                Size = new Size(300, 60),
                BackColor = Color.FromArgb(80, 120, 200),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            // Label explaining login
            Label lblLoginDesc = new Label
            {
                Text = "I already have an account",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 10),
                Location = new Point(240, 250),
                AutoSize = true
            };

            // Register button - for new users
            Button btnRegister = new Button
            {
                Text = "REGISTER",
                Location = new Point(200, 290),
                Size = new Size(300, 60),
                BackColor = Color.FromArgb(80, 180, 120),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;

            // Label explaining register
            Label lblRegisterDesc = new Label
            {
                Text = "I need to create a new account",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 10),
                Location = new Point(230, 360),
                AutoSize = true
            };

            // Back button to return to role selection
            Button btnBack = new Button
            {
                Text = "← Back to Role Selection",
                Location = new Point(20, 420),
                Size = new Size(200, 35),
                BackColor = Color.FromArgb(60, 60, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += BtnBack_Click;

            this.Controls.AddRange(new Control[] { 
                lblTitle, lblSubtitle, 
                btnLogin, lblLoginDesc, 
                btnRegister, lblRegisterDesc,
                btnBack 
            });
        }

        // Opens login form with the selected role
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmLogin loginForm = new frmLogin(_selectedRole);
            loginForm.FormClosed += (s, args) => this.Close();
            loginForm.Show();
        }

        // Opens register form with the selected role
        private void BtnRegister_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmRegister registerForm = new frmRegister(_selectedRole);
            // Only close the parent if registration was not successful (DialogResult != OK)
            registerForm.FormClosed += (s, args) => 
            {
                if (registerForm.DialogResult != DialogResult.OK)
                {
                    this.Close();
                }
            };
            registerForm.Show();
        }

        // Goes back to role selection page
        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmRoleSelection roleForm = new frmRoleSelection();
            roleForm.FormClosed += (s, args) => this.Close();
            roleForm.Show();
        }
    }
}
