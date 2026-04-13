using System;
using System.Drawing;
using System.Windows.Forms;

namespace EventMS.Forms
{
    // First page users see - choose between Host or Attendee
    // This determines which features they can access
    public class frmRoleSelection : Form
    {
        public frmRoleSelection()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "EventMS - Welcome";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 50);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Header with app title
            Label lblTitle = new Label
            {
                Text = "Event Management System",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                Location = new Point(150, 60),
                AutoSize = true
            };

            Label lblSubtitle = new Label
            {
                Text = "Please select your role to continue",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 14),
                Location = new Point(220, 120),
                AutoSize = true
            };

            // Host card - for people organizing events
            Panel pnlHost = CreateRoleCard(
                "HOST",
                "Create and manage events\nTrack bookings and attendees\nManage event details",
                Color.FromArgb(80, 120, 200),
                new Point(100, 200)
            );
            pnlHost.Click += (s, e) => SelectRole("Host");
            // Make all child controls clickable too
            foreach (Control ctrl in pnlHost.Controls)
                ctrl.Click += (s, e) => SelectRole("Host");

            // Attendee card - for people attending events
            Panel pnlAttendee = CreateRoleCard(
                "ATTENDEE",
                "Browse and book events\nManage your bookings\nView event details",
                Color.FromArgb(80, 180, 120),
                new Point(450, 200)
            );
            pnlAttendee.Click += (s, e) => SelectRole("Attendee");
            // Make all child controls clickable too
            foreach (Control ctrl in pnlAttendee.Controls)
                ctrl.Click += (s, e) => SelectRole("Attendee");

            this.Controls.AddRange(new Control[] { lblTitle, lblSubtitle, pnlHost, pnlAttendee });
        }

        // Creates a clickable card for each role
        private Panel CreateRoleCard(string title, string description, Color color, Point location)
        {
            Panel card = new Panel
            {
                Location = location,
                Size = new Size(250, 280),
                BackColor = color,
                Cursor = Cursors.Hand
            };

            // Add hover effect
            card.MouseEnter += (s, e) => card.BackColor = ControlPaint.Light(color, 0.2f);
            card.MouseLeave += (s, e) => card.BackColor = color;

            // Role icon (using emoji/text)
            Label lblIcon = new Label
            {
                Text = title == "HOST" ? "🎯" : "🎫",
                Font = new Font("Segoe UI", 48),
                ForeColor = Color.White,
                Location = new Point(85, 30),
                AutoSize = true
            };

            // Role title
            Label lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Location = new Point(60, 120),
                AutoSize = true
            };

            // Role description
            Label lblDescription = new Label
            {
                Text = description,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 170),
                Size = new Size(210, 80),
                TextAlign = ContentAlignment.TopCenter
            };

            card.Controls.AddRange(new Control[] { lblIcon, lblTitle, lblDescription });
            return card;
        }

        // Called when user clicks a role card
        private void SelectRole(string role)
        {
            // Show login/register options for the selected role
            this.Hide();
            frmLoginRegisterChoice choiceForm = new frmLoginRegisterChoice(role);
            choiceForm.FormClosed += (s, e) => this.Close();
            choiceForm.Show();
        }
    }
}
