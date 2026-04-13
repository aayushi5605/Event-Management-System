using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EventMS.Algorithms;
using EventMS.Database;
using EventMS.DataStructures;
using EventMS.Models;

namespace EventMS.Forms
{
    public class frmBooking : Form
    {
        private UserModel _currentUser;
        private EventModel _selectedEvent;

        private FoodOrderLinkedList _foodOrders = new FoodOrderLinkedList();
        private ParkingSlot _allocatedSlot = null;
        private List<ExtraActivity> _activities = new List<ExtraActivity>();

        private Label lblEventName, lblDate, lblVenue, lblSeats, lblPrice;
        private NumericUpDown nudQty;
        private Label lblSubtotal, lblFoodTotal, lblParkingTotal, lblActivityTotal, lblGrandTotal;

        public frmBooking(UserModel user, EventModel ev = null)
        {
            _currentUser   = user;
            _selectedEvent = ev;
            BuildUI();
            if (ev != null) PopulateEventDetails();
        }

        private void BuildUI()
        {
            this.Text = "New Booking";
            this.Size = new Size(750, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(35, 35, 55);

            // Event details panel
            Panel pnlEvent = MakePanel(new Point(10, 10), new Size(720, 140), "Event Details");
            lblEventName = MakeInfoLabel("--",             new Point(20, 35), true);
            lblDate      = MakeInfoLabel("Date: --",       new Point(20, 60));
            lblVenue     = MakeInfoLabel("Venue: --",      new Point(20, 80));
            lblSeats     = MakeInfoLabel("Seats: --",      new Point(20, 100));
            lblPrice     = MakeInfoLabel("Price: £--",     new Point(400, 60));
            pnlEvent.Controls.AddRange(new Control[] { lblEventName, lblDate, lblVenue, lblSeats, lblPrice });

            // Ticket quantity panel
            Panel pnlQty = MakePanel(new Point(10, 160), new Size(720, 80), "Ticket Quantity");
            Label lblQtyLabel = new Label { Text = "Number of Tickets:", ForeColor = Color.LightGray, Location = new Point(20, 38), AutoSize = true };
            nudQty = new NumericUpDown
            {
                Location = new Point(180, 35), Size = new Size(80, 30),
                Minimum = 1, Maximum = 10, Value = 1,
                BackColor = Color.FromArgb(60, 60, 95), ForeColor = Color.White
            };
            nudQty.ValueChanged += (s, e) => RecalculateTotals();
            lblSubtotal = new Label { Text = "Subtotal: £0.00", ForeColor = Color.LightGreen, Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(320, 38), AutoSize = true };
            pnlQty.Controls.AddRange(new Control[] { lblQtyLabel, nudQty, lblSubtotal });

            // Add-ons panel
            Panel pnlAddons = MakePanel(new Point(10, 250), new Size(720, 180), "Add-ons");

            Button btnFood = MakeActionButton("Select Food", new Point(20, 40), Color.FromArgb(200, 140, 60));
            btnFood.Click += (s, e) =>
            {
                new frmFoodSelection(_foodOrders).ShowDialog();
                lblFoodTotal.Text = $"Food: £{_foodOrders.CalculateTotal():F2}";
                RecalculateTotals();
            };

            Button btnParking = MakeActionButton("Book Parking", new Point(200, 40), Color.FromArgb(80, 160, 200));
            btnParking.Click += (s, e) =>
            {
                if (_selectedEvent == null) { MessageBox.Show("Select an event first."); return; }
                frmParkingSlot parkForm = new frmParkingSlot(_selectedEvent.EventId, _currentUser.UserId);
                if (parkForm.ShowDialog() == DialogResult.OK)
                {
                    _allocatedSlot = parkForm.AllocatedSlot;
                    lblParkingTotal.Text = $"Parking: £{(_allocatedSlot != null ? 5.00m : 0):F2}";
                    RecalculateTotals();
                }
            };

            Button btnActivity = MakeActionButton("Activities", new Point(380, 40), Color.FromArgb(160, 80, 200));
            btnActivity.Click += (s, e) =>
            {
                frmActivitySelection actForm = new frmActivitySelection(_activities);
                actForm.ShowDialog();
                _activities = actForm.SelectedActivities;
                decimal actTotal = 0;
                foreach (var a in _activities) actTotal += a.Price;
                lblActivityTotal.Text = $"Activities: £{actTotal:F2}";
                RecalculateTotals();
            };

            lblFoodTotal     = MakeInfoLabel("Food: £0.00",       new Point(20,  110));
            lblParkingTotal  = MakeInfoLabel("Parking: £0.00",    new Point(200, 110));
            lblActivityTotal = MakeInfoLabel("Activities: £0.00", new Point(380, 110));
            pnlAddons.Controls.AddRange(new Control[] { btnFood, btnParking, btnActivity, lblFoodTotal, lblParkingTotal, lblActivityTotal });

            // Payment panel
            Panel pnlTotal = MakePanel(new Point(10, 440), new Size(720, 120), "Payment Summary");
            lblGrandTotal = new Label
            {
                Text = "GRAND TOTAL: £0.00",
                ForeColor = Color.LightGreen,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 40),
                AutoSize = true
            };

            Button btnConfirm = new Button
            {
                Text = "CONFIRM BOOKING",
                Location = new Point(480, 35), Size = new Size(220, 50),
                BackColor = Color.FromArgb(80, 180, 120), ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Click += BtnConfirm_Click;
            pnlTotal.Controls.AddRange(new Control[] { lblGrandTotal, btnConfirm });
        }

        private void PopulateEventDetails()
        {
            lblEventName.Text = _selectedEvent.EventName;
            lblDate.Text      = $"Date: {_selectedEvent.EventDate:dd MMM yyyy, HH:mm}";
            lblVenue.Text     = $"Venue: {_selectedEvent.Venue}";
            lblSeats.Text     = $"Available Seats: {_selectedEvent.AvailableSeats}";
            lblPrice.Text     = $"Price per ticket: £{_selectedEvent.TicketPrice:F2}";
            nudQty.Maximum    = Math.Min(10, _selectedEvent.AvailableSeats);
            RecalculateTotals();
        }

        private void RecalculateTotals()
        {
            if (_selectedEvent == null) return;
            decimal ticketTotal  = _selectedEvent.TicketPrice * (int)nudQty.Value;
            decimal foodTotal    = _foodOrders.CalculateTotal();
            decimal parkingTotal = _allocatedSlot != null ? 5.00m : 0;
            decimal actTotal     = 0;
            foreach (var a in _activities) actTotal += a.Price;
            lblSubtotal.Text   = $"Subtotal: £{ticketTotal:F2}";
            lblGrandTotal.Text = $"GRAND TOTAL: £{ticketTotal + foodTotal + parkingTotal + actTotal:F2}";
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (_selectedEvent == null)
            {
                MessageBox.Show("No event selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                BookingBST tempTree = new BookingBST();
                foreach (var b in new BookingRepository().GetBookingsByUser(_currentUser.UserId))
                    tempTree.Insert(b);

                EventSearchEngine engine = new EventSearchEngine();
                engine.AddEvent(_selectedEvent);

                ValidationResult vr = new BookingValidator(engine, tempTree)
                    .Validate(_currentUser.UserId, _selectedEvent.EventId, (int)nudQty.Value);

                if (!vr.IsValid)
                {
                    MessageBox.Show(vr.ErrorMessage, "Booking Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int qty          = (int)nudQty.Value;
                decimal ticketAmt  = _selectedEvent.TicketPrice * qty;
                decimal foodAmt    = _foodOrders.CalculateTotal();
                decimal parkingAmt = _allocatedSlot != null ? 5.00m : 0;
                decimal actAmt     = 0;
                foreach (var a in _activities) actAmt += a.Price;
                decimal grandTotal = ticketAmt + foodAmt + parkingAmt + actAmt;

                BookingModel newBooking = new BookingModel(0, _currentUser.UserId, _selectedEvent.EventId, qty, grandTotal);
                int bookingId = new BookingRepository().InsertBooking(newBooking);

                new EventRepository().UpdateAvailableSeats(_selectedEvent.EventId, _selectedEvent.AvailableSeats - qty);

                if (!_foodOrders.IsEmpty())
                {
                    List<FoodOrder> foodList = _foodOrders.ToList();
                    foreach (var f in foodList) f.BookingId = bookingId;
                    new FoodOrderRepository().InsertFoodOrders(foodList);
                }

                if (_allocatedSlot != null)
                    new ParkingRepository().AllocateSlot(_allocatedSlot.SlotId, bookingId);

                new PaymentRepository().InsertPayment(
                    new Payment(0, bookingId, ticketAmt, foodAmt, parkingAmt, actAmt, "Card"));

                MessageBox.Show($"Booking confirmed!\nBooking ID: {bookingId}\nTotal: £{grandTotal:F2}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Booking failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel MakePanel(Point loc, Size size, string title)
        {
            Panel p = new Panel { Location = loc, Size = size, BackColor = Color.FromArgb(45, 45, 70) };
            p.Controls.Add(new Label
            {
                Text = title, ForeColor = Color.LightBlue,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(8, 8), AutoSize = true
            });
            this.Controls.Add(p);
            return p;
        }

        private Label MakeInfoLabel(string text, Point loc, bool bold = false)
        {
            return new Label
            {
                Text = text, ForeColor = Color.White, Location = loc, AutoSize = true,
                Font = new Font("Segoe UI", bold ? 11 : 9, bold ? FontStyle.Bold : FontStyle.Regular)
            };
        }

        private Button MakeActionButton(string text, Point loc, Color color)
        {
            Button b = new Button
            {
                Text = text, Location = loc, Size = new Size(160, 50),
                BackColor = color, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }
}
