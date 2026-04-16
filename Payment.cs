using System;

namespace EventMS.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int BookingId { get; set; }
        public decimal TicketAmount { get; set; }
        public decimal FoodAmount { get; set; }
        public decimal ParkingAmount { get; set; }
        public decimal ActivityAmount { get; set; }
        public decimal GrandTotal => TicketAmount + FoodAmount + ParkingAmount + ActivityAmount;
        public string PaymentMethod { get; set; }   // "Card", "Cash", "Online"
        public string PaymentStatus { get; set; }   // "Paid", "Pending", "Refunded"
        public DateTime PaymentDate { get; set; }

        public Payment() { }

        public Payment(int id, int bookingId, decimal ticket, decimal food,
                       decimal parking, decimal activity, string method)
        {
            PaymentId      = id;
            BookingId      = bookingId;
            TicketAmount   = ticket;
            FoodAmount     = food;
            ParkingAmount  = parking;
            ActivityAmount = activity;
            PaymentMethod  = method;
            PaymentStatus  = "Paid";
            PaymentDate    = DateTime.Now;
        }
    }
}
