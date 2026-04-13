using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EventMS.Database;
using EventMS.DataStructures;
using EventMS.Models;

namespace EventMS.Forms
{
    public class frmParkingSlot : Form
    {
        private int _eventId, _userId;
        public ParkingSlot AllocatedSlot { get; private set; }

        private ParkingPriorityQueue _parkingQueue;
        private ListBox lstSlots;
        private Label lblStatus;

        public frmParkingSlot(int eventId, int userId)
        {
            _eventId      = eventId;
            _userId       = userId;
            _parkingQueue = new ParkingPriorityQueue();
            BuildUI();
            LoadSlots();
        }

        private void BuildUI()
        {
            this.Text = "Parking Slot Allocation";
            this.Size = new Size(500, 460);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(35, 35, 55);

            Label lblTitle = new Label
            {
                Text = "Available Parking Slots",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Label lblInfo = new Label
            {
                Text = "Slots are allocated by priority: Disabled > VIP > Standard\nParking fee: £5.00",
                ForeColor = Color.LightGray,
                Location = new Point(20, 50),
                Size = new Size(450, 40)
            };

            lstSlots = new ListBox
            {
                Location = new Point(20, 100), Size = new Size(450, 240),
                BackColor = Color.FromArgb(45, 45, 70), ForeColor = Color.White,
                BorderStyle = BorderStyle.None, Font = new Font("Consolas", 10)
            };

            lblStatus = new Label
            {
                Text = "", ForeColor = Color.LightGreen,
                Location = new Point(20, 355), Size = new Size(350, 25)
            };

            Button btnAllocate = new Button
            {
                Text = "Allocate Best Slot",
                Location = new Point(20, 380), Size = new Size(200, 40),
                BackColor = Color.FromArgb(80, 160, 200), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnAllocate.FlatAppearance.BorderSize = 0;
            btnAllocate.Click += BtnAllocate_Click;

            Button btnConfirm = new Button
            {
                Text = "Confirm",
                Location = new Point(360, 380), Size = new Size(110, 40),
                BackColor = Color.FromArgb(80, 180, 120), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand,
                DialogResult = DialogResult.OK
            };
            btnConfirm.FlatAppearance.BorderSize = 0;

            this.Controls.AddRange(new Control[] { lblTitle, lblInfo, lstSlots, lblStatus, btnAllocate, btnConfirm });
        }

        private void LoadSlots()
        {
            try
            {
                List<ParkingSlot> slots = new ParkingRepository().GetAvailableSlotsByEvent(_eventId);
                foreach (ParkingSlot slot in slots)
                    _parkingQueue.Insert(slot);

                RefreshSlotList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading slots: " + ex.Message);
            }
        }

        private void BtnAllocate_Click(object sender, EventArgs e)
        {
            if (_parkingQueue.IsEmpty())
            {
                lblStatus.Text = "No parking slots available.";
                lblStatus.ForeColor = Color.Tomato;
                return;
            }

            AllocatedSlot = _parkingQueue.ExtractMin();
            lblStatus.Text = $"Allocated: {AllocatedSlot.SlotCode} ({AllocatedSlot.Zone}) — £5.00";
            lblStatus.ForeColor = Color.LightGreen;
            RefreshSlotList();
        }

        private void RefreshSlotList()
        {
            lstSlots.Items.Clear();
            foreach (ParkingSlot slot in _parkingQueue.GetAllSlots())
            {
                string icon = slot.Zone == "Disabled" ? "[Disabled]" : slot.Zone == "VIP" ? "[VIP]" : "[Standard]";
                lstSlots.Items.Add($"{icon,-12} {slot.SlotCode,-8} | Priority: {slot.Priority}");
            }
        }
    }
}
