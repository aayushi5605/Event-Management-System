using System;
using System.Collections.Generic;
using EventMS.DataStructures;
using EventMS.Models;

namespace EventMS.Algorithms
{
    // ALGORITHM: Booking Validation and Conflict Detection

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }

        public ValidationResult(bool valid, string msg = "")
        {
            IsValid      = valid;
            ErrorMessage = msg;
        }
    }

    public class BookingValidator
    {
        private EventSearchEngine _searchEngine;
        private BookingBST _bookingTree;

        public BookingValidator(EventSearchEngine engine, BookingBST tree)
        {
            _searchEngine = engine;
            _bookingTree  = tree;
        }

        public ValidationResult Validate(int userId, int eventId, int qty)
        {
            // Step 1: Fetch event
            EventModel ev = _searchEngine.FindById(eventId);
            if (ev == null)
                return new ValidationResult(false, "Event not found.");

            // Step 2: Check event is still active
            if (!ev.IsActive)
                return new ValidationResult(false, "This event is no longer active.");

            // Step 3: Check event date hasn't passed
            if (ev.EventDate < DateTime.Now)
                return new ValidationResult(false, "This event has already occurred.");

            // Step 4: Check seat availability
            if (ev.AvailableSeats < qty)
                return new ValidationResult(false,
                    $"Only {ev.AvailableSeats} seats are available. You requested {qty}.");

            // Step 5 & 6: Check for duplicate booking (conflict detection)
            List<BookingModel> userBookings = _bookingTree.SearchByUserId(userId);
            foreach (BookingModel existing in userBookings)
            {
                if (existing.EventId == eventId && existing.Status == "Confirmed")
                    return new ValidationResult(false,
                        "You already have a confirmed booking for this event.");
            }

            // Step 7: Quantity sanity check
            if (qty <= 0 || qty > 10)
                return new ValidationResult(false, "Quantity must be between 1 and 10.");

            return new ValidationResult(true);
        }
    }
}
