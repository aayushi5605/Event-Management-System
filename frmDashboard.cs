using System;
using System.Drawing;
using System.Windows.Forms;
using EventMS.Database;
using EventMS.Models;

namespace EventMS.Forms
{
    public class frmDashboard : Form
    {
        private UserModel _currentUser;

        public frmDashboard(UserModel user)
        {
            _currentUser = user;
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "EventMS — Dashboard";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 50);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Header panel
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(60, 60, 100)
            };

            Label lblTitle = new Label
            {
                Text = "Event Management System",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Label lblUser = new Label
            {
                Text = $"Logged in: {_currentUser.FullName}  [{_currentUser.Role}]",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 10),
                Location = new Point(800, 25),
                AutoSize = true
            };

            pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblUser });

            // Side navigation panel
            Panel pnlNav = new Panel
            {
                Dock = DockStyle.Left,
                Width = 200,
                BackColor = Color.FromArgb(45, 45, 75)
            };

            // Role-based navigation menu
            // Hosts can create/manage events but cannot book
            // Attendees can browse and book but cannot create events
            string[] navItems = GetNavItemsForRole();

            int yPos = 20;
            foreach (string item in navItems)
            {
                Button btn = CreateNavButton(item, yPos);
                pnlNav.Controls.Add(btn);
                yPos += 60;
            }

            // Main content panel
            Panel pnlContent = new Panel
            {
                Name = "pnlContent",
                Location = new Point(200, 70),
                Size = new Size(880, 600),
                BackColor = Color.FromArgb(35, 35, 55)
            };

            Label lblWelcome = new Label
            {
                Text = $"Welcome back, {_currentUser.FullName}!",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(30, 30),
                AutoSize = true
            };
            pnlContent.Controls.Add(lblWelcome);

            // Show role-appropriate statistics
            if (_currentUser.Role == "Host")
            {
                // Hosts see stats about their events
                AddSummaryCard(pnlContent, "Total Events",   GetEventCount().ToString(),         Color.FromArgb(80, 120, 200), new Point(30,  90));
                AddSummaryCard(pnlContent, "My Events",      GetHostEventCount().ToString(),     Color.FromArgb(80, 180, 120), new Point(230, 90));
                AddSummaryCard(pnlContent, "Upcoming",       GetUpcomingCount().ToString(),      Color.FromArgb(200, 140, 60), new Point(430, 90));
            }
            else // Attendees see booking stats
            {
                AddSummaryCard(pnlContent, "Total Events",   GetEventCount().ToString(),         Color.FromArgb(80, 120, 200), new Point(30,  90));
                AddSummaryCard(pnlContent, "My Bookings",    GetUserBookingCount().ToString(),   Color.FromArgb(80, 180, 120), new Point(230, 90));
                AddSummaryCard(pnlContent, "Upcoming Events",GetUpcomingCount().ToString(),      Color.FromArgb(200, 140, 60), new Point(430, 90));
            }

            this.Controls.AddRange(new Control[] { pnlHeader, pnlNav, pnlContent });
        }

        private Button CreateNavButton(string text, int y)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(10, y),
                Size = new Size(180, 45),
                BackColor = Color.FromArgb(60, 60, 100),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += NavButton_Click;
            return btn;
        }

        // Returns navigation menu items based on user role
        // Host: Can create/manage events, cannot book
        // Attendee: Can browse/book events, cannot create
        // Admin: Has access to everything
        private string[] GetNavItemsForRole()
        {
            if (_currentUser.Role == "Host")
            {
                // Hosts organize events - they create, manage, and view their events
                return new string[] {
                    "All Events",
                    "Search Events",
                    "Create Event",      // Only Hosts can create
                    "My Events",         // View events they created
                    "Logout"
                };
            }
            else if (_currentUser.Role == "Attendee" || _currentUser.Role == "User")
            {
                // Attendees participate in events - they browse and book
                return new string[] {
                    "All Events",
                    "Search Events",
                    "My Bookings",
                    "New Booking",       // Only Attendees can book
                    "AI Assistant",      // AI booking assistant
                    "History",
                    "Logout"
                };
            }
            else // Admin has full access
            {
                return new string[] {
                    "All Events",
                    "Search Events",
                    "Create Event",
                    "My Events",
                    "My Bookings",
                    "New Booking",
                    "AI Assistant",
                    "History",
                    "Logout"
                };
            }
        }

        private void AddSummaryCard(Panel parent, string title, string value, Color color, Point location)
        {
            Panel card = new Panel
            {
                Location = location,
                Size = new Size(170, 100),
                BackColor = color
            };

            Label lblVal = new Label
            {
                Text = value,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };

            Label lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Location = new Point(10, 60),
                AutoSize = true
            };

            card.Controls.AddRange(new Control[] { lblVal, lblTitle });
            parent.Controls.Add(card);
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string text = btn.Text.Trim();

            if (text == "All Events")
                new frmEventList(_currentUser).ShowDialog();
            else if (text == "Search Events")
                new frmSearch(_currentUser).ShowDialog();
            else if (text == "Create Event")
            {
                // Only Hosts and Admins can create events
                if (_currentUser.Role == "Host" || _currentUser.Role == "Admin")
                    new frmCreateEvent(_currentUser).ShowDialog();
                else
                    MessageBox.Show("Only Hosts can create events.", "Access Denied", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (text == "My Events")
            {
                // Show events created by this Host
                new frmEventList(_currentUser, showOnlyUserEvents: true).ShowDialog();
            }
            else if (text == "New Booking")
            {
                // Only Attendees and Admins can book events
                if (_currentUser.Role == "Attendee" || _currentUser.Role == "User" || _currentUser.Role == "Admin")
                    new frmBooking(_currentUser).ShowDialog();
                else
                    MessageBox.Show("Hosts cannot book events. You organize events instead!", "Access Denied", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (text == "AI Assistant")
            {
                // Only Attendees and Admins can use AI booking
                if (_currentUser.Role == "Attendee" || _currentUser.Role == "User" || _currentUser.Role == "Admin")
                    new frmAIAssistant(_currentUser).ShowDialog();
                else
                    MessageBox.Show("AI Assistant is for booking events. Hosts create events instead!", "Access Denied", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (text == "My Bookings" || text == "History")
                new frmBookingHistory(_currentUser).ShowDialog();
            else if (text == "Logout")
            {
                this.Hide();
                // Return to role selection instead of direct login
                new frmRoleSelection().Show();
            }
        }

        private int GetEventCount()
        {
            try { return new EventRepository().GetAllEvents().Count; }
            catch { return 0; }
        }

        private int GetUserBookingCount()
        {
            try { return new BookingRepository().GetBookingsByUser(_currentUser.UserId).Count; }
            catch { return 0; }
        }

        private int GetUpcomingCount()
        {
            try
            {
                int count = 0;
                foreach (var ev in new EventRepository().GetAllEvents())
                    if (ev.EventDate > DateTime.Now) count++;
                return count;
            }
            catch { return 0; }
        }

        // Counts events created by this Host
        // In a full system, Events table would have a CreatedByUserId column
        // For now, this returns 0 - you'll need to add CreatedByUserId to Events table
        private int GetHostEventCount()
        {
            try
            {
                // TODO: Add CreatedByUserId column to Events table
                // Then query: SELECT COUNT(*) FROM Events WHERE CreatedByUserId = @UserId
                // For now, return 0 as placeholder
                return 0;
            }
            catch { return 0; }
        }
    }
}
