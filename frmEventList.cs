using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EventMS.Database;
using EventMS.DataStructures;
using EventMS.Models;

namespace EventMS.Forms
{
    public class frmEventList : Form
    {
        private UserModel _currentUser;
        private DataGridView dgvEvents;
        private bool _showOnlyUserEvents;

        public frmEventList(UserModel user, bool showOnlyUserEvents = false)
        {
            _currentUser = user;
            _showOnlyUserEvents = showOnlyUserEvents;
            BuildUI();
            LoadEvents();
        }

        private void BuildUI()
        {
            this.Text = _showOnlyUserEvents ? "My Events" : "All Events";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(35, 35, 55);

            Label lblTitle = new Label
            {
                Text = "All Upcoming Events",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Button btnAdd = new Button
            {
                Text = "Add Event",
                Location = new Point(690, 10),
                Size = new Size(85, 35),
                BackColor = Color.FromArgb(80, 180, 120),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = (_currentUser.Role == "Admin")
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += (s, e) =>
            {
                new frmCreateEvent(_currentUser).ShowDialog();
                LoadEvents();
            };

            Button btnBook = new Button
            {
                Text = "Book Selected",
                Location = new Point(560, 10),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(80, 120, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = (_currentUser.Role != "Host")
            };
            btnBook.FlatAppearance.BorderSize = 0;
            btnBook.Click += BtnBook_Click;

            Button btnDelete = new Button
            {
                Text = "Delete",
                Location = new Point(785, 10),
                Size = new Size(70, 35),
                BackColor = Color.FromArgb(220, 80, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = (_currentUser.Role == "Admin")
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            dgvEvents = new DataGridView
            {
                Location = new Point(10, 60),
                Size = new Size(865, 490),
                BackgroundColor = Color.FromArgb(40, 40, 65),
                GridColor = Color.FromArgb(60, 60, 90),
                ForeColor = Color.White,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(60, 60, 100),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(40, 40, 65),
                    ForeColor = Color.White,
                    SelectionBackColor = Color.FromArgb(80, 120, 200),
                    SelectionForeColor = Color.White
                }
            };

            this.Controls.AddRange(new Control[] { lblTitle, btnAdd, btnBook, btnDelete, dgvEvents });
        }

        private void LoadEvents()
        {
            try
            {
                List<EventModel> events = new EventRepository().GetAllEvents();

                dgvEvents.Rows.Clear();
                dgvEvents.Columns.Clear();
                dgvEvents.Columns.Add("EventId", "ID");
                dgvEvents.Columns.Add("EventName", "Event Name");
                dgvEvents.Columns.Add("Category", "Category");
                dgvEvents.Columns.Add("EventDate", "Date");
                dgvEvents.Columns.Add("Venue", "Venue");
                dgvEvents.Columns.Add("AvailableSeats", "Seats Left");
                dgvEvents.Columns.Add("TicketPrice", "Price (£)");

                foreach (EventModel ev in events)
                {
                    dgvEvents.Rows.Add(
                        ev.EventId,
                        ev.EventName,
                        ev.Category,
                        ev.EventDate.ToString("dd MMM yyyy HH:mm"),
                        ev.Venue,
                        ev.AvailableSeats,
                        ev.TicketPrice.ToString("F2")
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading events: " + ex.Message);
            }
        }

        private void BtnBook_Click(object sender, EventArgs e)
        {
            if (_currentUser.Role == "Host")
            {
                MessageBox.Show(
                    "Hosts cannot book events. You can only create and manage events.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (dgvEvents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an event first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int eventId = Convert.ToInt32(dgvEvents.SelectedRows[0].Cells["EventId"].Value);
            EventModel selected = new EventRepository().GetEventById(eventId);

            if (selected != null)
            {
                new frmBooking(_currentUser, selected).ShowDialog();
                LoadEvents();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEvents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an event to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int eventId = Convert.ToInt32(dgvEvents.SelectedRows[0].Cells["EventId"].Value);
            string eventName = dgvEvents.SelectedRows[0].Cells["EventName"].Value.ToString();

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to permanently delete '{eventName}' and all its bookings?\n\nThis action cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                bool success = new EventRepository().DeleteEvent(eventId);
                if (success)
                {
                    MessageBox.Show($"Event '{eventName}' has been permanently deleted.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEvents();
                }
                else
                {
                    MessageBox.Show($"Failed to delete event '{eventName}'. Please try again.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
