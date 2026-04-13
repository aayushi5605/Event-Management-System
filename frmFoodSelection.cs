using System;
using System.Drawing;
using System.Windows.Forms;
using EventMS.DataStructures;
using EventMS.Models;

namespace EventMS.Forms
{
    public class frmFoodSelection : Form
    {
        private FoodOrderLinkedList _foodOrders;
        private ListBox lstCart;
        private Label lblTotal;

        private readonly (string Name, decimal Price)[] _menuItems = {
            ("Classic Burger", 8.50m),
            ("Veggie Wrap",    7.00m),
            ("Hot Dog",        5.50m),
            ("Pizza Slice",    6.00m),
            ("Nachos",         4.50m),
            ("Water Bottle",   2.00m),
            ("Soft Drink",     2.50m),
            ("Craft Beer",     5.00m),
            ("Ice Cream",      3.50m),
            ("Chips",          3.00m)
        };

        public frmFoodSelection(FoodOrderLinkedList orders)
        {
            _foodOrders = orders;
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Food Selection";
            this.Size = new Size(700, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(35, 35, 55);

            Label lblTitle = new Label
            {
                Text = "Select Food & Drinks",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };

            // Menu panel
            Panel pnlMenu = new Panel
            {
                Location = new Point(10, 50),
                Size = new Size(320, 390),
                BackColor = Color.FromArgb(45, 45, 70)
            };
            pnlMenu.Controls.Add(new Label { Text = "Menu", ForeColor = Color.LightBlue, Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(10, 5), AutoSize = true });

            int yPos = 30;
            foreach (var item in _menuItems)
            {
                Button btnItem = new Button
                {
                    Text = $"{item.Name}  —  £{item.Price:F2}",
                    Location = new Point(10, yPos), Size = new Size(300, 35),
                    BackColor = Color.FromArgb(60, 80, 120), ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleLeft,
                    Tag = item, Cursor = Cursors.Hand
                };
                btnItem.FlatAppearance.BorderSize = 0;
                btnItem.Click += MenuItemClick;
                pnlMenu.Controls.Add(btnItem);
                yPos += 37;
            }

            // Cart panel
            Panel pnlCart = new Panel
            {
                Location = new Point(340, 50),
                Size = new Size(340, 390),
                BackColor = Color.FromArgb(45, 45, 70)
            };
            pnlCart.Controls.Add(new Label { Text = "Your Cart", ForeColor = Color.LightGreen, Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(10, 5), AutoSize = true });

            lstCart = new ListBox
            {
                Location = new Point(10, 30), Size = new Size(320, 300),
                BackColor = Color.FromArgb(55, 55, 80), ForeColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            Button btnRemove = new Button
            {
                Text = "Remove Selected",
                Location = new Point(10, 340), Size = new Size(150, 35),
                BackColor = Color.Tomato, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.Click += BtnRemove_Click;

            lblTotal = new Label
            {
                Text = "Total: £0.00", ForeColor = Color.LightGreen,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(170, 348), AutoSize = true
            };

            pnlCart.Controls.AddRange(new Control[] { lstCart, btnRemove, lblTotal });

            Button btnDone = new Button
            {
                Text = "Done",
                Location = new Point(560, 455), Size = new Size(120, 40),
                BackColor = Color.FromArgb(80, 180, 120), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnDone.FlatAppearance.BorderSize = 0;
            btnDone.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblTitle, pnlMenu, pnlCart, btnDone });
            RefreshCart();
        }

        private void MenuItemClick(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            var item = ((string Name, decimal Price))btn.Tag;

            FoodOrder existing = _foodOrders.Search(item.Name);
            if (existing != null)
                existing.Quantity++;
            else
                _foodOrders.Append(new FoodOrder(0, 0, item.Name, 1, item.Price));

            RefreshCart();
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (lstCart.SelectedItem == null) return;
            string itemName = lstCart.SelectedItem.ToString().Split('|')[0].Trim();
            _foodOrders.Remove(itemName);
            RefreshCart();
        }

        private void RefreshCart()
        {
            lstCart.Items.Clear();
            foreach (FoodOrder item in _foodOrders.ToList())
                lstCart.Items.Add($"{item.ItemName,-20} | x{item.Quantity} | £{item.TotalPrice:F2}");
            lblTotal.Text = $"Total: £{_foodOrders.CalculateTotal():F2}";
        }
    }
}
