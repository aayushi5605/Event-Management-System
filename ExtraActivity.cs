namespace EventMS.Models
{
    public enum ActivityType
    {
        PhotoBooth       = 1,
        Merchandise      = 2,
        VIPAccess        = 3,
        WorkshopSession  = 4
    }

    public class ExtraActivity
    {
        public int ActivityId { get; set; }
        public int BookingId { get; set; }
        public ActivityType Type { get; set; }
        public string ActivityName { get; set; }
        public decimal Price { get; set; }
        public bool IsSelected { get; set; }

        public ExtraActivity() { }

        public ExtraActivity(int id, int bookingId, ActivityType type, decimal price)
        {
            ActivityId   = id;
            BookingId    = bookingId;
            Type         = type;
            ActivityName = type.ToString();
            Price        = price;
            IsSelected   = true;
        }
    }
}
