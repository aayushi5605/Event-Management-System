using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EventMS.Models;

namespace EventMS.Forms
{
    public class frmActivitySelection : Form
    {
        public List<ExtraActivity> SelectedActivities { get; private set; }

        private readonly (string Name, ActivityType Type, decimal Price)[] _allActivities = {
            ("Photo Booth",        ActivityType.PhotoBooth,      10.00m),
            ("Merchandise Pack",   ActivityType.Merchandise,     25.00m),
            ("VIP Access",         ActivityType.VIPAccess,       50.00m),
            ("Workshop Session",   ActivityType.WorkshopSession, 35.00m)
        };

        private CheckBox[] _checkboxes;
        private Label lblTotal;

        public frmActivitySelection(List<ExtraActivity> existing)
        {
            SelectedActivities = new List<ExtraActivity>(existing);
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Extra Activities";
            this.Size = new Size(480, 430);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(35, 35, 55);

            Label lblTitle = new Label
            {
                Text = "Select Extra Activities",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };

            _checkboxes = new CheckBox[_allActivities.Length];
            int y = 70;

            for (int i = 0; i < _allActivities.Length; i++)
            {
                var act = _allActivities[i];

                Panel card = new Panel
                {
                    Location = new Point(20, y), Size = new Size(430, 60),
                    BackColor = Color.FromArgb(45, 45, 70)
                };

                CheckBox cb = new CheckBox
                {
                    Text = act.Name,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 11),
                    Location = new Point(10, 15), Size = new Size(280, 30),
                    Checked = SelectedActivities.Exists(a => a.Type == act.Type)
                };
                cb.CheckedChanged += (s, e) => UpdateTotal();

                Label lblPrice = new Label
                {
                    Text = $"£{act.Price:F2}",
                    ForeColor = Color.LightGreen,
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    Location = new Point(340, 18), AutoSize = true
                };

                card.Controls.AddRange(new Control[] { cb, lblPrice });
                this.Controls.Add(card);
                _checkboxes[i] = cb;
                y += 68;
            }

            lblTotal = new Label
            {
                Text = "Total: £0.00",
                ForeColor = Color.LightGreen,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, y + 10), AutoSize = true
            };

            Button btnConfirm = new Button
            {
                Text = "Confirm Activities",
                Location = new Point(290, y + 5), Size = new Size(160, 40),
                BackColor = Color.FromArgb(80, 180, 120), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Click += BtnConfirm_Click;

            this.Controls.AddRange(new Control[] { lblTitle, lblTotal, btnConfirm });
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal total = 0;
            for (int i = 0; i < _allActivities.Length; i++)
                if (_checkboxes[i].Checked)
                    total += _allActivities[i].Price;
            lblTotal.Text = $"Total: £{total:F2}";
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            SelectedActivities.Clear();
            for (int i = 0; i < _allActivities.Length; i++)
            {
                if (_checkboxes[i].Checked)
                    SelectedActivities.Add(new ExtraActivity(0, 0, _allActivities[i].Type, _allActivities[i].Price));
            }
            this.Close();
        }
    }
}
