using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using EventMS.Database;
using EventMS.DataStructures;
using EventMS.Models;

namespace EventMS.Forms
{
    // AI Assistant - lets users book tickets by chatting instead of filling forms
    // Uses regex pattern matching to understand what they want
    public class frmAIAssistant : Form
    {
        private UserModel _currentUser;
        private RichTextBox rtbChat;
        private TextBox txtInput;
        private Button btnSend;

        // Shopping cart stored in memory - everything they've added so far
        private EventModel _selectedEvent;        // Which event they picked
        private int _ticketQuantity = 1;          // How many tickets
        private bool _wantsParking = false;       // Do they need parking?

        // LinkedList for food - I chose this because we keep adding items one by one
        // LinkedList is perfect for this - O(1) insertion at head, no array resizing needed
        private FoodOrderLinkedList _foodOrders = new FoodOrderLinkedList();

        // Regular List for activities - simple and works fine for small collections
        private List<ExtraActivity> _activities = new List<ExtraActivity>();

        public frmAIAssistant(UserModel user)
        {
            _currentUser = user;
            BuildUI();
            ShowWelcomeMessage();
        }

        // Builds the chat interface - text box at bottom, chat history at top
        private void BuildUI()
        {
            this.Text = "AI Booking Assistant";
            this.Size = new Size(800, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(35, 35, 55);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Header
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(60, 60, 100)
            };

            Label lblTitle = new Label
            {
                Text = "AI Booking Assistant",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblTitle);

            // Chat display area
            rtbChat = new RichTextBox
            {
                Location = new Point(20, 80),
                Size = new Size(740, 440),
                BackColor = Color.FromArgb(45, 45, 75),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            // Input area
            txtInput = new TextBox
            {
                Location = new Point(20, 540),
                Size = new Size(600, 30),
                BackColor = Color.FromArgb(60, 60, 95),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtInput.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)13)
                {
                    btnSend.PerformClick();
                    e.Handled = true;
                }
            };

            btnSend = new Button
            {
                Text = "Send",
                Location = new Point(630, 537),
                Size = new Size(130, 35),
                BackColor = Color.FromArgb(80, 160, 200),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.Click += BtnSend_Click;

            this.Controls.AddRange(new Control[] { pnlHeader, rtbChat, txtInput, btnSend });
        }

        // Shows the welcome message when the form first opens
        private void ShowWelcomeMessage()
        {
            AddAIMessage("Hello! I'm your AI Booking Assistant.\n\n" +
                        "I can help you with:\n" +
                        "• Find events ('Show me music events')\n" +
                        "• Book tickets ('I want 2 tickets for Summer Music Fest')\n" +
                        "• Add parking ('I need parking')\n" +
                        "• View your cart ('Show my cart')\n" +
                        "• Proceed to checkout ('Checkout' or 'Take me to cart')\n\n" +
                        "What would you like to do today?");
        }

        // Triggered when user presses Send button or hits Enter
        private void BtnSend_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(input)) return;

            AddUserMessage(input);
            txtInput.Clear();

            ProcessUserInput(input.ToLower());  // Convert to lowercase for easier matching
        }

        // Main algorithm - pattern matching with Regex to figure out what user wants
        // This is the "brain" of the AI - checks input against different patterns
        // Time complexity: O(n) where n = length of input string
        private void ProcessUserInput(string input)
        {
            // Check what they're asking for - first match wins

            if (Regex.IsMatch(input, @"(show|list|find|search).*(event|concert|festival)"))
            {
                ShowEventList(input);
            }
            else if (Regex.IsMatch(input, @"(\d+)?\s*(ticket|book|reserve)"))
            {
                HandleTicketBooking(input);
            }
            else if (input.Contains("parking"))
            {
                HandleParkingRequest(input);
            }
            else if (Regex.IsMatch(input, @"(food|meal|snack|drink)"))
            {
                HandleFoodRequest();
            }
            else if (Regex.IsMatch(input, @"(activit|workshop|photobooth|merch|vip)"))
            {
                HandleActivityRequest();
            }
            else if (Regex.IsMatch(input, @"(cart|basket|order|summary|what.*added)"))
            {
                ShowCart();
            }
            else if (Regex.IsMatch(input, @"(checkout|pay|payment|proceed|finish|confirm|take me to)"))
            {
                ProceedToCheckout();
            }
            else if (Regex.IsMatch(input, @"(help|what can|assist)"))
            {
                ShowWelcomeMessage();
            }
            else
            {
                // Didn't understand - give them some examples
                AddAIMessage("I'm not sure I understand. Try:\n" +
                            "• 'Show me events'\n" +
                            "• 'I want 2 tickets for Summer Music Fest'\n" +
                            "• 'I need parking'\n" +
                            "• 'Show my cart'\n" +
                            "• 'Checkout'");
            }
        }

        // Gets all events and optionally filters by category (music, tech, art, sport)
        // Uses List.FindAll() which is O(n) - walks through all events checking the category
        private void ShowEventList(string input)
        {
            try
            {
                var events = new EventRepository().GetAllEvents();

                // Check if they mentioned a specific category
                if (input.Contains("music")) events = events.FindAll(e => e.Category.ToLower() == "music");
                else if (input.Contains("tech")) events = events.FindAll(e => e.Category.ToLower() == "tech");
                else if (input.Contains("art")) events = events.FindAll(e => e.Category.ToLower() == "art");
                else if (input.Contains("sport")) events = events.FindAll(e => e.Category.ToLower() == "sport");

                if (events.Count == 0)
                {
                    AddAIMessage("Sorry, no events found matching your criteria.");
                    return;
                }

                // Build a nice looking list of events
                string response = "Here are the available events:\n\n";
                for (int i = 0; i < events.Count; i++)
                {
                    var ev = events[i];
                    response += $"{i + 1}. {ev.EventName}\n" +
                               $"   📅 {ev.EventDate:MMM dd, yyyy HH:mm}\n" +
                               $"   📍 {ev.Venue}\n" +
                               $"   🎫 £{ev.TicketPrice:F2} | {ev.AvailableSeats} seats left\n\n";
                }
                response += "To book tickets, say something like:\n'I want 2 tickets for Summer Music Fest'";

                AddAIMessage(response);
            }
            catch (Exception ex)
            {
                AddAIMessage($"Error loading events: {ex.Message}");
            }
        }

        // Extracts ticket quantity AND event name from user's message
        // This is the smart part - uses regex to find numbers and fuzzy matching for event names
        // Example: "I want 2 tickets for music fest" finds "2" and matches "Summer Music Fest"
        private void HandleTicketBooking(string input)
        {
            try
            {
                // Step 1: Look for a number before "ticket" or "seat"
                // Regex pattern: (\d+)\s*(ticket|seat)
                // Example: "2 tickets" captures "2" in Group 1
                Match qtyMatch = Regex.Match(input, @"(\d+)\s*(ticket|seat)");
                if (qtyMatch.Success)
                {
                    _ticketQuantity = int.Parse(qtyMatch.Groups[1].Value);
                }

                // Step 2: Figure out which event they're talking about
                var events = new EventRepository().GetAllEvents();
                EventModel matchedEvent = null;

                // Try to match event names - O(n) where n = number of events
                foreach (var ev in events)
                {
                    // First try exact match
                    if (input.Contains(ev.EventName.ToLower()))
                    {
                        matchedEvent = ev;
                        break;
                    }

                    // If no exact match, try partial - split event name into words
                    // "Summer Music Fest" becomes ["summer", "music", "fest"]
                    string[] eventWords = ev.EventName.ToLower().Split(' ');

                    // Check if any significant word appears in user's input
                    // Only match words > 3 chars to avoid matching "the", "for", etc.
                    if (eventWords.Any(word => input.Contains(word) && word.Length > 3))
                    {
                        matchedEvent = ev;
                        break;
                    }
                }

                if (matchedEvent != null)
                {
                    // Found it! Add to cart
                    _selectedEvent = matchedEvent;
                    decimal subtotal = _selectedEvent.TicketPrice * _ticketQuantity;

                    AddAIMessage($"Great! I've added {_ticketQuantity} ticket(s) for '{_selectedEvent.EventName}' to your cart.\n\n" +
                                $"📅 {_selectedEvent.EventDate:MMM dd, yyyy HH:mm}\n" +
                                $"📍 {_selectedEvent.Venue}\n" +
                                $"💰 Subtotal: £{subtotal:F2}\n\n" +
                                $"Would you like to add:\n" +
                                $"• Parking? (say 'I need parking')\n" +
                                $"• Food? (say 'Show food options')\n" +
                                $"• Activities? (say 'Show activities')\n" +
                                $"Or type 'checkout' to proceed to payment.");
                }
                else
                {
                    // Couldn't figure out which event
                    AddAIMessage("I couldn't find that event. Type 'show me events' to see all available events.");
                }
            }
            catch (Exception ex)
            {
                AddAIMessage($"Error processing booking: {ex.Message}");
            }
        }

        // Adds parking to the cart - we don't allocate the actual slot yet
        // Slot allocation happens at checkout using the Priority Queue algorithm
        private void HandleParkingRequest(string input)
        {
            if (_selectedEvent == null)
            {
                AddAIMessage("Please select an event first by saying something like:\n'I want tickets for Summer Music Fest'");
                return;
            }

            // Just set a flag - actual slot assigned at checkout
            _wantsParking = true;
            AddAIMessage($"Parking added to your cart! (£5.00)\n\n" +
                        $"Note: A specific slot will be allocated when you complete your booking.\n\n" +
                        $"Anything else? Or type 'checkout' to proceed.");
        }

        // Opens the food selection form - adds items to our LinkedList
        private void HandleFoodRequest()
        {
            if (_selectedEvent == null)
            {
                AddAIMessage("Please select an event first!");
                return;
            }

            AddAIMessage("Opening food selection... Please choose your items from the menu.");

            // Pass our LinkedList to the form so it can add items directly
            new frmFoodSelection(_foodOrders).ShowDialog();

            if (_foodOrders.Count > 0)
            {
                // LinkedList.CalculateTotal() walks through the list adding up prices
                // Time complexity: O(n) where n = number of food items
                AddAIMessage($"Food items added! Total: £{_foodOrders.CalculateTotal():F2}\n\n" +
                            $"Type 'checkout' when ready to proceed.");
            }
        }

        // Opens activities form - modifies our List<ExtraActivity>
        private void HandleActivityRequest()
        {
            if (_selectedEvent == null)
            {
                AddAIMessage("Please select an event first!");
                return;
            }

            AddAIMessage("Opening activities selection...");

            frmActivitySelection actForm = new frmActivitySelection(_activities);
            actForm.ShowDialog();
            _activities = actForm.SelectedActivities;  // Get back the updated list

            if (_activities.Count > 0)
            {
                // Use LINQ Sum() - just syntactic sugar for a foreach loop
                decimal total = _activities.Sum(a => a.Price);
                AddAIMessage($"Activities added! Total: £{total:F2}\n\n" +
                            $"Type 'checkout' when ready to proceed.");
            }
        }

        // Shows everything in the cart with totals
        private void ShowCart()
        {
            if (_selectedEvent == null)
            {
                AddAIMessage("Your cart is empty. Start by saying:\n'I want tickets for [event name]'");
                return;
            }

            // Add up everything in the cart
            decimal ticketTotal = _selectedEvent.TicketPrice * _ticketQuantity;
            decimal parkingTotal = _wantsParking ? 5.00m : 0;
            decimal foodTotal = _foodOrders.CalculateTotal();
            decimal activityTotal = _activities.Sum(a => a.Price);
            decimal grandTotal = ticketTotal + parkingTotal + foodTotal + activityTotal;

            // Build a nice summary string
            string cart = "Your Cart:\n\n";
            cart += $"Event: {_selectedEvent.EventName}\n";
            cart += $"Tickets: {_ticketQuantity} × £{_selectedEvent.TicketPrice:F2} = £{ticketTotal:F2}\n";

            if (_wantsParking)
                cart += $"Parking: £{parkingTotal:F2}\n";

            if (_foodOrders.Count > 0)
                cart += $"Food: £{foodTotal:F2}\n";

            if (_activities.Count > 0)
                cart += $"Activities: £{activityTotal:F2}\n";

            cart += $"\nGrand Total: £{grandTotal:F2}\n\n";
            cart += "Type 'checkout' to proceed to payment!";

            AddAIMessage(cart);
        }

        // Hands off everything to the booking form
        // We pass all cart data so the form can be pre-filled
        private void ProceedToCheckout()
        {
            if (_selectedEvent == null)
            {
                AddAIMessage("Your cart is empty! Please add tickets first.");
                return;
            }

            AddAIMessage("Taking you to the booking form to complete your order...");

            // Open special booking form with our cart data
            // The form will handle database saves, validation, etc.
            this.Hide();
            frmBookingWithCart bookingForm = new frmBookingWithCart(
                _currentUser, 
                _selectedEvent, 
                _ticketQuantity, 
                _wantsParking, 
                _foodOrders, 
                _activities
            );
            bookingForm.ShowDialog();
            this.Close();
        }

        // Adds user's message to chat in green
        private void AddUserMessage(string text)
        {
            rtbChat.SelectionColor = Color.LightGreen;
            rtbChat.SelectionFont = new Font("Segoe UI", 10, FontStyle.Bold);
            rtbChat.AppendText("You: ");
            rtbChat.SelectionColor = Color.White;
            rtbChat.SelectionFont = new Font("Segoe UI", 10);
            rtbChat.AppendText(text + "\n\n");
            rtbChat.ScrollToCaret();  // Scroll to bottom so new message is visible
        }

        // Adds AI's response to chat in blue
        private void AddAIMessage(string text)
        {
            rtbChat.SelectionColor = Color.LightBlue;
            rtbChat.SelectionFont = new Font("Segoe UI", 10, FontStyle.Bold);
            rtbChat.AppendText("AI: ");
            rtbChat.SelectionColor = Color.LightGray;
            rtbChat.SelectionFont = new Font("Segoe UI", 10);
            rtbChat.AppendText(text + "\n\n");
            rtbChat.ScrollToCaret();
        }
    }
}
