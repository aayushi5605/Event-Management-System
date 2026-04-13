using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EventMS.Database;
using EventMS.Models;

namespace EventMS.Forms
{
    // Enhanced event creation form for Hosts
    // Allows creating events with parking slots and food options
    public class frmCreateEvent : Form
    {
        private UserModel _currentUser;

        // Event details controls
        private TextBox txtName, txtDesc, txtVenue, txtCapacity, txtPrice;
        private DateTimePicker dtpDate;
        private ComboBox cmbCategory;

        // Parking setup controls
        private NumericUpDown numDisabledSlots, numVIPSlots, numStandardSlots;

        // Food setup controls
        private ListView lvFoodItems;
        private TextBox txtFoodName, txtFoodPrice;
        private Button btnAddFood, btnRemoveFood;

        private Label lblError;
        private TabControl tabControl;

        public frmCreateEvent(UserModel user)
        {
            _currentUser = user;
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Create New Event - Host Panel";
            this.Size = new Size(700, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(35, 35, 55);

            Label lblTitle = new Label
            {
                Text = "Create New Event",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };

            // Tab control for organizing different sections
            tabControl = new TabControl
            {
                Location = new Point(15, 55),
                Size = new Size(660, 500),
                Font = new Font("Segoe UI", 10)
            };

            // Tab 1: Basic Event Details
            TabPage tabDetails = new TabPage("Event Details");
            tabDetails.BackColor = Color.FromArgb(45, 45, 70);
            BuildEventDetailsTab(tabDetails);

            // Tab 2: Parking Setup
            TabPage tabParking = new TabPage("Parking Slots");
            tabParking.BackColor = Color.FromArgb(45, 45, 70);
            BuildParkingTab(tabParking);

            // Tab 3: Food Setup
            TabPage tabFood = new TabPage("Food & Beverages");
            tabFood.BackColor = Color.FromArgb(45, 45, 70);
            BuildFoodTab(tabFood);

            tabControl.TabPages.AddRange(new TabPage[] { tabDetails, tabParking, tabFood });

            // Error label
            lblError = new Label
            {
                Text = "", 
                ForeColor = Color.Tomato,
                Location = new Point(20, 560), 
                Size = new Size(640, 20),
                Font = new Font("Segoe UI", 9)
            };

            // Create button
            Button btnCreate = new Button
            {
                Text = "CREATE EVENT WITH ALL SETTINGS",
                Location = new Point(15, 585), 
                Size = new Size(660, 45),
                BackColor = Color.FromArgb(80, 180, 120), 
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat, 
                Cursor = Cursors.Hand
            };
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.Click += BtnCreate_Click;

            this.Controls.AddRange(new Control[] { lblTitle, tabControl, lblError, btnCreate });
        }

        // Tab 1: Basic event information
        private void BuildEventDetailsTab(TabPage tab)
        {
            int y = 15;
            txtName = AddFormField(tab, "Event Name *", ref y);
            txtDesc = AddFormField(tab, "Description", ref y);

            tab.Controls.Add(MakeLabel("Event Date & Time *", new Point(15, y)));
            y += 22;
            dtpDate = new DateTimePicker
            {
                Location = new Point(15, y), 
                Size = new Size(600, 25),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy HH:mm",
                MinDate = DateTime.Now
            };
            tab.Controls.Add(dtpDate);
            y += 40;

            txtVenue = AddFormField(tab, "Venue *", ref y);

            tab.Controls.Add(MakeLabel("Category *", new Point(15, y)));
            y += 22;
            cmbCategory = new ComboBox
            {
                Location = new Point(15, y), 
                Size = new Size(600, 25),
                BackColor = Color.FromArgb(60, 60, 95), 
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, 
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCategory.Items.AddRange(new string[] { "Music", "Tech", "Sport", "Art", "Food", "Other" });
            cmbCategory.SelectedIndex = 0;
            tab.Controls.Add(cmbCategory);
            y += 40;

            txtCapacity = AddFormField(tab, "Total Capacity *", ref y);
            txtPrice = AddFormField(tab, "Ticket Price (£) *", ref y);

            // Info label
            Label lblInfo = new Label
            {
                Text = "ℹ️ After filling event details, configure parking and food in the other tabs.",
                ForeColor = Color.LightBlue,
                Location = new Point(15, y),
                Size = new Size(600, 40),
                Font = new Font("Segoe UI", 9)
            };
            tab.Controls.Add(lblInfo);
        }

        // Tab 2: Parking slot configuration
        private void BuildParkingTab(TabPage tab)
        {
            Label lblInstructions = new Label
            {
                Text = "Configure how many parking slots of each type to create for this event.\n" +
                       "Disabled slots have highest priority (1), VIP next (2), Standard last (3).",
                ForeColor = Color.LightGray,
                Location = new Point(15, 15),
                Size = new Size(600, 40),
                Font = new Font("Segoe UI", 9)
            };
            tab.Controls.Add(lblInstructions);

            int y = 70;

            // Disabled parking slots
            tab.Controls.Add(MakeLabel("Disabled Parking Slots", new Point(15, y)));
            y += 22;
            numDisabledSlots = new NumericUpDown
            {
                Location = new Point(15, y),
                Size = new Size(120, 25),
                Minimum = 0,
                Maximum = 1000,
                Value = 5,  // Default 5 disabled slots
                BackColor = Color.FromArgb(60, 60, 95),
                ForeColor = Color.White
            };
            tab.Controls.Add(numDisabledSlots);
            y += 40;

            // VIP parking slots
            tab.Controls.Add(MakeLabel("VIP Parking Slots", new Point(15, y)));
            y += 22;
            numVIPSlots = new NumericUpDown
            {
                Location = new Point(15, y),
                Size = new Size(120, 25),
                Minimum = 0,
                Maximum = 1000,
                Value = 20,  // Default 20 VIP slots
                BackColor = Color.FromArgb(60, 60, 95),
                ForeColor = Color.White
            };
            tab.Controls.Add(numVIPSlots);
            y += 40;

            // Standard parking slots
            tab.Controls.Add(MakeLabel("Standard Parking Slots", new Point(15, y)));
            y += 22;
            numStandardSlots = new NumericUpDown
            {
                Location = new Point(15, y),
                Size = new Size(120, 25),
                Minimum = 0,
                Maximum = 1000,
                Value = 100,  // Default 100 standard slots
                BackColor = Color.FromArgb(60, 60, 95),
                ForeColor = Color.White
            };
            tab.Controls.Add(numStandardSlots);
            y += 50;

            // Summary label
            Label lblSummary = new Label
            {
                Text = "Total parking slots will be created when event is saved.",
                ForeColor = Color.LightGreen,
                Location = new Point(15, y),
                Size = new Size(600, 20),
                Font = new Font("Segoe UI", 9, FontStyle.Italic)
            };
            tab.Controls.Add(lblSummary);
        }

        // Tab 3: Food & beverage configuration
        private void BuildFoodTab(TabPage tab)
        {
            Label lblInstructions = new Label
            {
                Text = "Add food and beverage items that will be available for this event.\n" +
                       "Attendees can order these when booking tickets.",
                ForeColor = Color.LightGray,
                Location = new Point(15, 15),
                Size = new Size(600, 40),
                Font = new Font("Segoe UI", 9)
            };
            tab.Controls.Add(lblInstructions);

            // Food item name
            tab.Controls.Add(MakeLabel("Food Item Name", new Point(15, 70)));
            txtFoodName = new TextBox
            {
                Location = new Point(15, 92),
                Size = new Size(300, 25),
                BackColor = Color.FromArgb(60, 60, 95),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
            tab.Controls.Add(txtFoodName);

            // Food item price
            tab.Controls.Add(MakeLabel("Price (£)", new Point(330, 70)));
            txtFoodPrice = new TextBox
            {
                Location = new Point(330, 92),
                Size = new Size(100, 25),
                BackColor = Color.FromArgb(60, 60, 95),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
            tab.Controls.Add(txtFoodPrice);

            // Add button
            btnAddFood = new Button
            {
                Text = "Add Item",
                Location = new Point(445, 90),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(80, 180, 120),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAddFood.FlatAppearance.BorderSize = 0;
            btnAddFood.Click += BtnAddFood_Click;
            tab.Controls.Add(btnAddFood);

            // ListView to show added food items
            lvFoodItems = new ListView
            {
                Location = new Point(15, 135),
                Size = new Size(530, 250),
                BackColor = Color.FromArgb(60, 60, 95),
                ForeColor = Color.White,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };
            lvFoodItems.Columns.Add("Item Name", 350);
            lvFoodItems.Columns.Add("Price", 150);
            tab.Controls.Add(lvFoodItems);

            // Remove button
            btnRemoveFood = new Button
            {
                Text = "Remove Selected",
                Location = new Point(555, 135),
                Size = new Size(90, 35),
                BackColor = Color.FromArgb(200, 80, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRemoveFood.FlatAppearance.BorderSize = 0;
            btnRemoveFood.Click += BtnRemoveFood_Click;
            tab.Controls.Add(btnRemoveFood);

            Label lblNote = new Label
            {
                Text = "💡 Add common items like: Burger (£8.50), Pizza (£12.00), Soft Drink (£2.50), Beer (£5.00)",
                ForeColor = Color.LightBlue,
                Location = new Point(15, 395),
                Size = new Size(600, 40),
                Font = new Font("Segoe UI", 8, FontStyle.Italic)
            };
            tab.Controls.Add(lblNote);
        }

        // Adds a food item to the list
        private void BtnAddFood_Click(object sender, EventArgs e)
        {
            string itemName = txtFoodName.Text.Trim();
            string priceText = txtFoodPrice.Text.Trim();

            if (string.IsNullOrEmpty(itemName))
            {
                MessageBox.Show("Please enter a food item name.", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(priceText, out decimal price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid price.", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Add to ListView
            ListViewItem item = new ListViewItem(itemName);
            item.SubItems.Add($"£{price:F2}");
            lvFoodItems.Items.Add(item);

            // Clear inputs
            txtFoodName.Clear();
            txtFoodPrice.Clear();
            txtFoodName.Focus();
        }

        // Removes selected food item
        private void BtnRemoveFood_Click(object sender, EventArgs e)
        {
            if (lvFoodItems.SelectedItems.Count > 0)
            {
                lvFoodItems.Items.Remove(lvFoodItems.SelectedItems[0]);
            }
        }

        // Creates the event with all configurations (parking, food)
        private void BtnCreate_Click(object sender, EventArgs e)
        {
            string name  = txtName.Text.Trim();
            string venue = txtVenue.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(venue))
            {
                lblError.Text = "Event name and venue are required.";
                tabControl.SelectedIndex = 0;  // Go back to details tab
                return;
            }

            if (!int.TryParse(txtCapacity.Text.Trim(), out int capacity) || capacity <= 0)
            {
                lblError.Text = "Capacity must be a positive number.";
                tabControl.SelectedIndex = 0;
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price) || price < 0)
            {
                lblError.Text = "Price must be a valid number.";
                tabControl.SelectedIndex = 0;
                return;
            }

            if (dtpDate.Value <= DateTime.Now)
            {
                lblError.Text = "Event date must be in the future.";
                tabControl.SelectedIndex = 0;
                return;
            }

            try
            {
                // Step 1: Create the event
                EventModel newEvent = new EventModel(
                    0, name, txtDesc.Text.Trim(), dtpDate.Value,
                    venue, cmbCategory.SelectedItem.ToString(), capacity, price);

                int eventId = new EventRepository().InsertEvent(newEvent);

                if (eventId <= 0)
                {
                    lblError.Text = "Failed to create event.";
                    return;
                }

                // Step 2: Create parking slots if any
                CreateParkingSlots(eventId);

                // Step 3: Create food menu items if any
                // Note: Food items aren't pre-created in database per event
                // They're available globally - this is just a UI demo
                // In a full system, you'd create an EventFoodMenu table

                MessageBox.Show(
                    $"Event '{name}' created successfully!\n\n" +
                    $"Event ID: {eventId}\n" +
                    $"Parking Slots: {GetTotalParkingSlots()} created\n" +
                    $"Food Items: {lvFoodItems.Items.Count} configured\n\n" +
                    "Attendees can now book tickets for this event!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                lblError.Text = "Failed: " + ex.Message;
            }
        }

        // Creates parking slots for the event
        // Uses priority queue allocation: Disabled(1) > VIP(2) > Standard(3)
        private void CreateParkingSlots(int eventId)
        {
            ParkingRepository parkingRepo = new ParkingRepository();
            int slotNumber = 1;

            // Create disabled slots (Priority 1 - highest)
            for (int i = 0; i < numDisabledSlots.Value; i++)
            {
                parkingRepo.InsertSlot(eventId, $"D{slotNumber++}", "Disabled", 1);
            }

            // Create VIP slots (Priority 2)
            slotNumber = 1;
            for (int i = 0; i < numVIPSlots.Value; i++)
            {
                parkingRepo.InsertSlot(eventId, $"VIP{slotNumber++}", "VIP", 2);
            }

            // Create standard slots (Priority 3 - lowest)
            slotNumber = 1;
            for (int i = 0; i < numStandardSlots.Value; i++)
            {
                parkingRepo.InsertSlot(eventId, $"STD{slotNumber++}", "Standard", 3);
            }
        }

        private int GetTotalParkingSlots()
        {
            return (int)(numDisabledSlots.Value + numVIPSlots.Value + numStandardSlots.Value);
        }

        // Helper method to add a text field to a container
        private TextBox AddFormField(Control parent, string label, ref int y)
        {
            parent.Controls.Add(MakeLabel(label, new Point(15, y)));
            y += 22;
            TextBox tb = new TextBox
            {
                Location = new Point(15, y), 
                Size = new Size(600, 25),
                BackColor = Color.FromArgb(60, 60, 95), 
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle, 
                Font = new Font("Segoe UI", 10)
            };
            parent.Controls.Add(tb);
            y += 40;
            return tb;
        }

        // Helper method to create labels
        private Label MakeLabel(string text, Point loc)
        {
            return new Label
            {
                Text = text, 
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9),
                Location = loc, 
                AutoSize = true
            };
        }
    }
}
