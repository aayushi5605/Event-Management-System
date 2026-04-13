using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EventMS.Algorithms;
using EventMS.Database;
using EventMS.Models;

namespace EventMS.Forms
{
    public class frmSearch : Form
    {
        private UserModel _currentUser;
        private TextBox txtSearch;
        private ComboBox cmbCategory;
        private ListBox lstResults;
        private Label lblResultCount;
        private EventSearchEngine _searchEngine;

        public frmSearch(UserModel user)
        {
            _currentUser   = user;
            _searchEngine  = new EventSearchEngine();
            BuildUI();
            InitSearchEngine();
        }

        private void BuildUI()
        {
            this.Text = "Search Events";
            this.Size = new Size(800, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(35, 35, 55);

            Label lblTitle = new Label
            {
                Text = "Search Events",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Label lblHint = new Label
            {
                Text = "Search by name, venue, category or description:",
                ForeColor = Color.LightGray,
                Location = new Point(20, 55),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Location = new Point(20, 80),
                Size = new Size(450, 30),
                BackColor = Color.FromArgb(60, 60, 95),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 12)
            };
            txtSearch.TextChanged += (s, e) => PerformSearch();

            Label lblCat = new Label
            {
                Text = "Filter by Category:",
                ForeColor = Color.LightGray,
                Location = new Point(490, 55),
                AutoSize = true
            };

            cmbCategory = new ComboBox
            {
                Location = new Point(490, 80),
                Size = new Size(170, 30),
                BackColor = Color.FromArgb(60, 60, 95),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCategory.Items.AddRange(new string[] { "All", "Music", "Tech", "Sport", "Art", "Food" });
            cmbCategory.SelectedIndex = 0;
            cmbCategory.SelectedIndexChanged += (s, e) => PerformSearch();

            lblResultCount = new Label
            {
                Text = "Results: 0",
                ForeColor = Color.LightBlue,
                Location = new Point(20, 120),
                AutoSize = true
            };

            lstResults = new ListBox
            {
                Location = new Point(20, 150),
                Size = new Size(750, 350),
                BackColor = Color.FromArgb(45, 45, 70),
                ForeColor = Color.White,
                Font = new Font("Consolas", 10),
                BorderStyle = BorderStyle.None,
                ItemHeight = 22
            };
            lstResults.DoubleClick += BookSelected;

            Button btnBook = new Button
            {
                Text = "Book Selected Event",
                Location = new Point(20, 515),
                Size = new Size(200, 35),
                BackColor = Color.FromArgb(80, 120, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = (_currentUser.Role != "Host")  // Hosts cannot book events
            };
            btnBook.FlatAppearance.BorderSize = 0;
            btnBook.Click += BookSelected;

            this.Controls.AddRange(new Control[] {
                lblTitle, lblHint, txtSearch, lblCat, cmbCategory,
                lblResultCount, lstResults, btnBook
            });
        }

        private void InitSearchEngine()
        {
            try
            {
                List<EventModel> events = new EventRepository().GetAllEvents();
                _searchEngine.LoadEvents(events);
                DisplayResults(events);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading events: " + ex.Message);
            }
        }

        private void PerformSearch()
        {
            string keyword  = txtSearch.Text.Trim();
            string category = cmbCategory.SelectedItem?.ToString();

            List<EventModel> results = _searchEngine.SearchByKeyword(keyword);

            if (category != "All" && !string.IsNullOrEmpty(category))
            {
                List<EventModel> filtered = new List<EventModel>();
                foreach (var ev in results)
                    if (ev.Category == category) filtered.Add(ev);
                results = filtered;
            }

            DisplayResults(results);
        }

        private void DisplayResults(List<EventModel> events)
        {
            lstResults.Items.Clear();
            foreach (EventModel ev in events)
            {
                string display = $"[{ev.EventId:D3}] {ev.EventName,-30} | " +
                                 $"{ev.EventDate:dd/MM/yy} | {ev.Venue,-25} | " +
                                 $"Seats: {ev.AvailableSeats,4} | £{ev.TicketPrice:F2}";
                lstResults.Items.Add(display);
            }
            lblResultCount.Text = $"Results: {events.Count}";
        }

        private void BookSelected(object sender, EventArgs e)
        {
            // Permission check: Hosts cannot book events
            if (_currentUser.Role == "Host")
            {
                MessageBox.Show(
                    "Hosts cannot book events. You can only create and manage events.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (lstResults.SelectedItem == null)
            {
                MessageBox.Show("Please select an event.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selected = lstResults.SelectedItem.ToString();
            int eventId = int.Parse(selected.Substring(1, 3));
            EventModel ev = new EventRepository().GetEventById(eventId);
            if (ev != null)
                new frmBooking(_currentUser, ev).ShowDialog();
        }
    }
}
