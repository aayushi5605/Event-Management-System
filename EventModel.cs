using System;

namespace EventMS.Models
{
    public class EventModel
    {
        public int EventId { get; set; }
        public string EventName { get; set; }
        public string Description { get; set; }
        public DateTime EventDate { get; set; }
        public string Venue { get; set; }
        public string Category { get; set; }
        public int TotalCapacity { get; set; }
        public int AvailableSeats { get; set; }
        public decimal TicketPrice { get; set; }
        public bool IsActive { get; set; }

        public EventModel() { }

        public EventModel(int id, string name, string desc, DateTime date,
                          string venue, string category, int capacity, decimal price)
        {
            EventId        = id;
            EventName      = name;
            Description    = desc;
            EventDate      = date;
            Venue          = venue;
            Category       = category;
            TotalCapacity  = capacity;
            AvailableSeats = capacity;
            TicketPrice    = price;
            IsActive       = true;
        }

        public override string ToString()
        {
            return $"[{EventId}] {EventName} | {EventDate:dd/MM/yyyy} | {Venue} | Seats: {AvailableSeats}";
        }
    }
}
