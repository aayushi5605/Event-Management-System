namespace EventMS.Models
{
    public class FoodOrder
    {
        public int FoodOrderId { get; set; }
        public int BookingId { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;

        // Pointer used internally by the LinkedList data structure
        public FoodOrder Next { get; set; }

        public FoodOrder() { }

        public FoodOrder(int id, int bookingId, string item, int qty, decimal unitPrice)
        {
            FoodOrderId = id;
            BookingId   = bookingId;
            ItemName    = item;
            Quantity    = qty;
            UnitPrice   = unitPrice;
            Next        = null;
        }
    }
}
