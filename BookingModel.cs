using System;

namespace EventMS.Models
{
    public class BookingModel
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public int EventId { get; set; }
        public int TicketQty { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public DateTime BookingDate { get; set; }

        // Navigation references (not stored separately in DB)
        public string EventName { get; set; }
        public string UserName { get; set; }

        public BookingModel() { }

        public BookingModel(int bookingId, int userId, int eventId, int qty, decimal total)
        {
            BookingId   = bookingId;
            UserId      = userId;
            EventId     = eventId;
            TicketQty   = qty;
            TotalAmount = total;
            Status      = "Confirmed";
            BookingDate = DateTime.Now;
        }
    }
}
