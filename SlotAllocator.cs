using System;
using System.Collections.Generic;
using EventMS.DataStructures;
using EventMS.Models;

namespace EventMS.Algorithms
{
    // PARKING SLOT ALLOCATION ALGORITHM

    public class SlotAllocator
    {
        // The priority queue (min-heap) that stores available slots
        private ParkingPriorityQueue _queue;

        public SlotAllocator()
        {
            _queue = new ParkingPriorityQueue();
        }

        // Loads parking slots into the priority queue
        // Only adds slots that aren't already occupied
        // Time: O(n log n) where n = number of slots
        public void LoadSlots(List<ParkingSlot> slots)
        {
            foreach (var slot in slots)
            {
                if (!slot.IsOccupied)
                    _queue.Insert(slot);  // O(log n) per insert
            }
        }

        // Allocates a parking slot to a booking
        // If preferredZone is specified, tries to find a slot in that zone
        // Otherwise, returns the highest priority available slot
        public ParkingSlot AllocateSlot(int bookingId, string preferredZone = null)
        {
            if (_queue.IsEmpty()) return null;

            ParkingSlot allocated = null;

            if (string.IsNullOrEmpty(preferredZone))
            {
                // No zone preference - just take the highest priority slot
                // ExtractMin removes and returns the slot with lowest priority number
                allocated = _queue.ExtractMin();  // O(log n)
            }
            else
            {
                // User wants a specific zone (e.g., VIP or Disabled)
                // We need to search through the queue to find a matching slot
                // Not as efficient but still reasonable for small number of slots

                List<ParkingSlot> temp = new List<ParkingSlot>();

                // Keep extracting until we find a slot in the preferred zone
                while (!_queue.IsEmpty())
                {
                    ParkingSlot candidate = _queue.ExtractMin();

                    // Check if this slot matches the preferred zone
                    if (allocated == null &&
                        candidate.Zone.Equals(preferredZone, StringComparison.OrdinalIgnoreCase))
                    {
                        // Found it! This is the one we'll allocate
                        allocated = candidate;
                    }
                    else
                    {
                        // Not a match - save it to put back in queue later
                        temp.Add(candidate);
                    }
                }

                // Put all the non-matching slots back in the queue
                foreach (var s in temp)
                    _queue.Insert(s);  // O(log n) per insert
            }

            // Mark the slot as allocated if we found one
            if (allocated != null)
            {
                allocated.IsOccupied = true;
                allocated.BookingId  = bookingId;
            }

            return allocated;
        }

        // Returns a slot back to the available pool (e.g., booking cancelled)
        // Marks it as unoccupied and puts it back in the priority queue
        public void ReleaseSlot(ParkingSlot slot)
        {
            slot.IsOccupied = false;
            slot.BookingId  = null;
            _queue.Insert(slot);  // O(log n)
        }

        // Returns count of available slots remaining
        public int AvailableCount() => _queue.Count;
    }
}
