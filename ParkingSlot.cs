using System;

namespace EventMS.Models
{
    public class ParkingSlot : IComparable<ParkingSlot>
    {
        public int SlotId { get; set; }
        public string SlotCode { get; set; }
        public string Zone { get; set; }
        public int Priority { get; set; }      // 1=Disabled, 2=VIP, 3=Standard
        public bool IsOccupied { get; set; }
        public int? BookingId { get; set; }

        public ParkingSlot() { }

        public ParkingSlot(int id, string code, string zone, int priority)
        {
            SlotId     = id;
            SlotCode   = code;
            Zone       = zone;
            Priority   = priority;
            IsOccupied = false;
            BookingId  = null;
        }

        // Required so the PriorityQueue can compare slots by priority
        public int CompareTo(ParkingSlot other)
        {
            return this.Priority.CompareTo(other.Priority);
        }
    }
}
