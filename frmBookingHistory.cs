using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EventMS.Database;
using EventMS.DataStructures;
using EventMS.Models;

namespace EventMS.Forms
{
    public class frmBookingHistory : Form
    {
        private UserModel _currentUser;
        private DataGridView dgvHistory;
        private BookingBST _bookingTree = new BookingBST();

        public frmBookingHistory(UserModel user)
        {
            _currentUser = user;
            BuildUI();
            LoadHistory();
        }

        private void BuildUI()
        {
            this.Text = "Booking History";
            this.Size = new Size(900, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(35, 35, 55);

            Label lblTitle = new Label
            {
                Text = "Booking History",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Label lblNote = new Label
            {
                Text = "Retrieved from Binary Search Tree — sorted by Booking ID",
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                Location = new Point(20, 45),
                AutoSize = true
            };

            Button btnCancel = new Button
            {
                Text = "Cancel Booking",
                Location = new Point(720, 10), Size = new Size(150, 35),
                BackColor = Color.Tomato, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += BtnCancel_Click;

            Button btnPayment = new Button
            {
                Text = "Payment Details",
                Location = new Point(560, 10), Size = new Size(150, 35),
                BackColor = Color.FromArgb(80, 120, 200), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnPayment.FlatAppearance.BorderSize = 0;
            btnPayment.Click += BtnPayment_Click;

            dgvHistory = new DataGridView
            {
                Location = new Point(10, 65), Size = new Size(865, 480),
                BackgroundColor = Color.FromArgb(40, 40, 65),
                ForeColor = Color.White,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                GridColor = Color.FromArgb(60, 60, 90),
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
                    SelectionBackColor = Color.FromArgb(80, 120, 200)
                }
            };

            this.Controls.AddRange(new Control[] { lblTitle, lblNote, btnCancel, btnPayment, dgvHistory });
        }

        private void LoadHistory()
        {
            try
            {
                List<BookingModel> bookings = _currentUser.Role == "Admin"
                    ? new BookingRepository().GetAllBookings()
                    : new BookingRepository().GetBookingsByUser(_currentUser.UserId);

                _bookingTree = new BookingBST();
                foreach (var b in bookings)
                    _bookingTree.Insert(b);

                List<BookingModel> sorted = _bookingTree.GetAllBookingsSorted();

                dgvHistory.Rows.Clear();
                dgvHistory.Columns.Clear();
                dgvHistory.Columns.Add("BookingId",   "Booking ID");
                dgvHistory.Columns.Add("EventName",   "Event");
                if (_currentUser.Role == "Admin")
                    dgvHistory.Columns.Add("UserName", "User");
                dgvHistory.Columns.Add("TicketQty",   "Tickets");
                dgvHistory.Columns.Add("TotalAmount", "Total (£)");
                dgvHistory.Columns.Add("Status",      "Status");
                dgvHistory.Columns.Add("BookingDate", "Booked On");

                foreach (BookingModel b in sorted)
                {
                    int rowIdx;
                    if (_currentUser.Role == "Admin")
                        rowIdx = dgvHistory.Rows.Add(b.BookingId, b.EventName, b.UserName,
                            b.TicketQty, b.TotalAmount.ToString("F2"),
                            b.Status, b.BookingDate.ToString("dd/MM/yyyy HH:mm"));
                    else
                        rowIdx = dgvHistory.Rows.Add(b.BookingId, b.EventName,
                            b.TicketQty, b.TotalAmount.ToString("F2"),
                            b.Status, b.BookingDate.ToString("dd/MM/yyyy HH:mm"));

                    if (b.Status == "Cancelled")
                        dgvHistory.Rows[rowIdx].DefaultCellStyle.ForeColor = Color.Tomato;
                    else if (b.Status == "Confirmed")
                        dgvHistory.Rows[rowIdx].DefaultCellStyle.ForeColor = Color.LightGreen;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading history: " + ex.Message);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (dgvHistory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking to cancel.");
                return;
            }

            int bookingId = Convert.ToInt32(dgvHistory.SelectedRows[0].Cells["BookingId"].Value);
            string status = dgvHistory.SelectedRows[0].Cells["Status"].Value.ToString();

            if (status == "Cancelled")
            {
                MessageBox.Show("This booking is already cancelled.");
                return;
            }

            if (MessageBox.Show($"Cancel booking #{bookingId}?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                new BookingRepository().CancelBooking(bookingId);
                _bookingTree.Delete(bookingId);
                MessageBox.Show("Booking cancelled successfully.");
                LoadHistory();
            }
        }

        private void BtnPayment_Click(object sender, EventArgs e)
        {
            if (dgvHistory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking.");
                return;
            }

            int bookingId = Convert.ToInt32(dgvHistory.SelectedRows[0].Cells["BookingId"].Value);
            Payment payment = new PaymentRepository().GetPaymentByBooking(bookingId);

            if (payment == null)
            {
                MessageBox.Show("No payment record found for this booking.");
                return;
            }

            MessageBox.Show(
                $"Payment Summary — Booking #{bookingId}\n" +
                $"Tickets:     £{payment.TicketAmount:F2}\n" +
                $"Food:        £{payment.FoodAmount:F2}\n" +
                $"Parking:     £{payment.ParkingAmount:F2}\n" +
                $"Activities:  £{payment.ActivityAmount:F2}\n" +
                $"─────────────────────\n" +
                $"GRAND TOTAL: £{payment.GrandTotal:F2}\n\n" +
                $"Method: {payment.PaymentMethod}\n" +
                $"Status: {payment.PaymentStatus}\n" +
                $"Date:   {payment.PaymentDate:dd/MM/yyyy HH:mm}",
                "Payment Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
