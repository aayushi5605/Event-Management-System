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
    // This form shows a pre-filled booking from the AI Assistant
    // It's like going to checkout with items already in your cart
    public class frmBookingWithCart : Form
    {
        private UserModel _currentUser;
        private EventModel _selectedEvent;

        // Using LinkedList for food orders - chosen because we can keep adding items
        // without worrying about array resizing. The list structure is perfect for
        // building up an order item by item.
        private FoodOrderLinkedList _foodOrders;

        private ParkingSlot _allocatedSlot = null;  // Will hold the parking spot we assign

        // Regular List for activities - simple and works fine for small collections
        private List<ExtraActivity> _activities;

        // These store what the user told the AI assistant they wanted
        private int _presetTicketQty;
        private bool _presetWantsParking;

        private Label lblEventName, lblDate, lblVenue, lblSeats, lblPrice;
        private NumericUpDown nudQty;
        private Label lblSubtotal, lblFoodTotal, lblParkingTotal, lblActivityTotal, lblGrandTotal;

        // Constructor - receives everything the AI assistant collected from the user
        public frmBookingWithCart(UserModel user, EventModel ev, int ticketQty, bool wantsParking, 
            FoodOrderLinkedList foodOrders, List<ExtraActivity> activities)
        {
            _currentUser = user;
            _selectedEvent = ev;
            _presetTicketQty = ticketQty;
            _presetWantsParking = wantsParking;

            // Use ?? operator to avoid null reference errors if nothing was added
            _foodOrders = foodOrders ?? new FoodOrderLinkedList();
            _activities = activities ?? new List<ExtraActivity>();

            BuildUI();
            PopulateEventDetails();

            // If they wanted parking, allocate a spot right away using priority queue algorithm
            if (_presetWantsParking)
            {
                AllocateParkingAutomatically();
            }
        }

        // Builds all the UI controls - panels, labels, buttons etc.
        private void BuildUI()
        {
            this.Text = "Complete Your Booking";
            this.Size = new Size(750, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(35, 35, 55);

            // Event info section
            Panel pnlEvent = MakePanel(new Point(10, 10), new Size(720, 140), "Event Details");
            lblEventName = MakeInfoLabel("--", new Point(20, 35), true);
            lblDate = MakeInfoLabel("Date: --", new Point(20, 60));
            lblVenue = MakeInfoLabel("Venue: --", new Point(20, 80));
            lblSeats = MakeInfoLabel("Seats: --", new Point(20, 100));
            lblPrice = MakeInfoLabel("Price: £--", new Point(400, 60));
            pnlEvent.Controls.AddRange(new Control[] { lblEventName, lblDate, lblVenue, lblSeats, lblPrice });

            // Ticket quantity selector
            Panel pnlQty = MakePanel(new Point(10, 160), new Size(720, 80), "Ticket Quantity");
            Label lblQtyLabel = new Label { Text = "Number of Tickets:", ForeColor = Color.LightGray, Location = new Point(20, 38), AutoSize = true };
            nudQty = new NumericUpDown
            {
                Location = new Point(180, 35),
                Size = new Size(80, 30),
                Minimum = 1,
                Maximum = 10,
                Value = _presetTicketQty,  // Pre-fill with what they told the AI
                BackColor = Color.FromArgb(60, 60, 95),
                ForeColor = Color.White
            };
            // Recalculate whenever they change the quantity
            nudQty.ValueChanged += (s, e) => RecalculateTotals();
            lblSubtotal = new Label { Text = "Subtotal: £0.00", ForeColor = Color.LightGreen, Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(320, 38), AutoSize = true };
            pnlQty.Controls.AddRange(new Control[] { lblQtyLabel, nudQty, lblSubtotal });

            // Show summary of food, parking, activities
            Panel pnlAddons = MakePanel(new Point(10, 250), new Size(720, 150), "Add-ons Summary");
            lblFoodTotal = MakeInfoLabel("Food: £0.00", new Point(20, 40));
            lblParkingTotal = MakeInfoLabel("Parking: £0.00", new Point(20, 70));
            lblActivityTotal = MakeInfoLabel("Activities: £0.00", new Point(20, 100));
            pnlAddons.Controls.AddRange(new Control[] { lblFoodTotal, lblParkingTotal, lblActivityTotal });

            // Big total at the bottom
            Panel pnlSummary = MakePanel(new Point(10, 410), new Size(720, 100), "Order Summary");
            lblGrandTotal = new Label
            {
                Text = "GRAND TOTAL: £0.00",
                ForeColor = Color.LightGreen,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 40),
                AutoSize = true
            };
            pnlSummary.Controls.Add(lblGrandTotal);

            // Payment method and confirm button
            Panel pnlPayment = MakePanel(new Point(10, 520), new Size(720, 100), "Payment");
            Label lblMethod = new Label { Text = "Payment Method:", ForeColor = Color.LightGray, Location = new Point(20, 40), AutoSize = true };
            ComboBox cboPayment = new ComboBox
            {
                Location = new Point(180, 37),
                Size = new Size(150, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 95),
                ForeColor = Color.White
            };
            cboPayment.Items.AddRange(new string[] { "Card", "Cash", "Online" });
            cboPayment.SelectedIndex = 0;  // Default to Card

            Button btnConfirm = new Button
            {
                Text = "Confirm Booking",
                Location = new Point(400, 32),
                Size = new Size(200, 45),
                BackColor = Color.FromArgb(80, 180, 120),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Click += (s, e) => ConfirmBooking(cboPayment.SelectedItem.ToString());

            pnlPayment.Controls.AddRange(new Control[] { lblMethod, cboPayment, btnConfirm });

            this.Controls.AddRange(new Control[] { pnlEvent, pnlQty, pnlAddons, pnlSummary, pnlPayment });
        }

        // Fills in the event information and triggers the first total calculation
        private void PopulateEventDetails()
        {
            lblEventName.Text = _selectedEvent.EventName;
            lblDate.Text = "Date: " + _selectedEvent.EventDate.ToString("MMM dd, yyyy HH:mm");
            lblVenue.Text = "Venue: " + _selectedEvent.Venue;
            lblSeats.Text = $"Available Seats: {_selectedEvent.AvailableSeats}";
            lblPrice.Text = $"Price: £{_selectedEvent.TicketPrice:F2}";
            RecalculateTotals();  // Calculate initial totals
        }

        // Automatically allocates a parking slot using the Priority Queue algorithm
        // Priority queue ensures disabled spots are allocated first, then VIP, then standard
        // Time complexity: O(log n) for extracting the min from the heap
        private void AllocateParkingAutomatically()
        {
            try
            {
                var parkingRepo = new ParkingRepository();
                var available = parkingRepo.GetAvailableSlotsByEvent(_selectedEvent.EventId);

                if (available.Count > 0)
                {
                    // SlotAllocator uses a min-heap internally - smaller priority numbers come out first
                    SlotAllocator allocator = new SlotAllocator();
                    allocator.LoadSlots(available);  // Builds the heap from available slots

                    // AllocateSlot extracts the highest priority slot (disabled=1, VIP=2, standard=3)
                    _allocatedSlot = allocator.AllocateSlot(_currentUser.UserId);

                    if (_allocatedSlot != null)
                    {
                        lblParkingTotal.Text = "Parking: £5.00 (Auto-allocated)";
                        lblParkingTotal.ForeColor = Color.LightGreen;
                    }
                }
                else
                {
                    MessageBox.Show("Sorry, no parking slots available for this event.", "Parking", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not allocate parking: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Recalculates all totals whenever ticket quantity changes
        // This gets called every time the user adjusts the NumericUpDown control
        private void RecalculateTotals()
        {
            decimal ticketTotal = _selectedEvent.TicketPrice * (int)nudQty.Value;

            // LinkedList's CalculateTotal() method walks through the entire list adding up prices
            // This is O(n) where n = number of food items, but usually only a few items
            decimal foodTotal = _foodOrders.CalculateTotal();

            decimal parkingTotal = _allocatedSlot != null ? 5.00m : 0;

            // Simple loop to add up activity prices - O(n) but n is small
            decimal activityTotal = 0;
            foreach (var a in _activities) activityTotal += a.Price;

            decimal grandTotal = ticketTotal + foodTotal + parkingTotal + activityTotal;

            // Update all the labels on screen
            lblSubtotal.Text = $"Subtotal: £{ticketTotal:F2}";
            lblFoodTotal.Text = $"Food: £{foodTotal:F2}";
            lblParkingTotal.Text = $"Parking: £{parkingTotal:F2}";
            lblActivityTotal.Text = $"Activities: £{activityTotal:F2}";
            lblGrandTotal.Text = $"GRAND TOTAL: £{grandTotal:F2}";
        }

        // Saves everything to the database when user clicks Confirm Booking
        // This happens in a specific order - booking first so we get an ID to link everything else to
        private void ConfirmBooking(string paymentMethod)
        {
            try
            {
                int qty = (int)nudQty.Value;

                // Basic validation - make sure event has enough seats
                if (qty > _selectedEvent.AvailableSeats)
                {
                    MessageBox.Show("Not enough seats available!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Calculate all the totals one more time
                decimal ticketTotal = _selectedEvent.TicketPrice * qty;
                decimal foodTotal = _foodOrders.CalculateTotal();
                decimal parkingTotal = _allocatedSlot != null ? 5.00m : 0;
                decimal activityTotal = 0;
                foreach (var a in _activities) activityTotal += a.Price;
                decimal grandTotal = ticketTotal + foodTotal + parkingTotal + activityTotal;

                // Step 1: Create the main booking record
                BookingModel booking = new BookingModel
                {
                    UserId = _currentUser.UserId,
                    EventId = _selectedEvent.EventId,
                    TicketQty = qty,
                    TotalAmount = grandTotal,
                    Status = "Confirmed",
                    BookingDate = DateTime.Now
                };

                var bookingRepo = new BookingRepository();
                int bookingId = bookingRepo.InsertBooking(booking);  // Returns the new booking ID

                // Step 2: Save food orders (if any)
                // We convert the LinkedList to a regular List for easy iteration
                if (_foodOrders.Count > 0)
                {
                    var foodRepo = new FoodOrderRepository();
                    var items = _foodOrders.ToList();  // ToList() walks the linked list and builds an array
                    foreach (var item in items)
                    {
                        item.BookingId = bookingId;  // Link this food item to the booking
                        foodRepo.AddFoodOrder(item);
                    }
                }

                // Step 3: Save parking allocation (if we allocated one)
                if (_allocatedSlot != null)
                {
                    var parkingRepo = new ParkingRepository();
                    parkingRepo.AllocateSlot(_allocatedSlot.SlotId, bookingId);
                }

                // Step 4: Save activities (if any)
                if (_activities.Count > 0)
                {
                    var actRepo = new ExtraActivityRepository();
                    foreach (var activity in _activities)
                    {
                        activity.BookingId = bookingId;
                        actRepo.AddActivity(activity);
                    }
                }

                // Step 5: Save payment record
                Payment payment = new Payment
                {
                    BookingId = bookingId,
                    TicketAmount = ticketTotal,
                    FoodAmount = foodTotal,
                    ParkingAmount = parkingTotal,
                    ActivityAmount = activityTotal,
                    PaymentMethod = paymentMethod,
                    PaymentStatus = "Paid",
                    PaymentDate = DateTime.Now
                };
                var paymentRepo = new PaymentRepository();
                paymentRepo.InsertPayment(payment);

                // Step 6: Update the event's available seats count
                new EventRepository().UpdateAvailableSeats(_selectedEvent.EventId, _selectedEvent.AvailableSeats - qty);

                // Success! Show confirmation and close the form
                MessageBox.Show(
                    $"Booking confirmed!\n\nBooking ID: {bookingId}\nTotal Paid: £{grandTotal:F2}",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Booking failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Helper method to create a panel with a title
        private Panel MakePanel(Point location, Size size, string title)
        {
            Panel pnl = new Panel { Location = location, Size = size, BackColor = Color.FromArgb(45, 45, 75) };
            Label lbl = new Label
            {
                Text = title,
                ForeColor = Color.LightBlue,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(10, 8),
                AutoSize = true
            };
            pnl.Controls.Add(lbl);
            return pnl;
        }

        // Helper method to create a label for displaying information
        private Label MakeInfoLabel(string text, Point location, bool isBold = false)
        {
            return new Label
            {
                Text = text,
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 10, isBold ? FontStyle.Bold : FontStyle.Regular),
                Location = location,
                AutoSize = true
            };
        }
    }
}
