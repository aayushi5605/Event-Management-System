using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using EventMS.Models;

namespace EventMS.Database
{
    // Repository for event database operations
    // Events are the main entity - concerts, conferences, exhibitions, etc.
    public class EventRepository
    {
        // Gets all active events, ordered by date
        // Only returns events where IsActive = 1 (not deleted/cancelled)
        public List<EventModel> GetAllEvents()
        {
            string sql = "SELECT * FROM Events WHERE IsActive = 1 ORDER BY EventDate";
            DataTable dt = DatabaseHelper.ExecuteReader(sql);
            return MapEvents(dt);
        }

        // Gets a single event by its ID
        // Returns null if event doesn't exist
        public EventModel GetEventById(int eventId)
        {
            string sql = "SELECT * FROM Events WHERE EventId = @id";
            SqlParameter[] p = { new SqlParameter("@id", eventId) };
            DataTable dt = DatabaseHelper.ExecuteReader(sql, p);
            List<EventModel> events = MapEvents(dt);
            return events.Count > 0 ? events[0] : null;
        }

        // Searches for events by name using partial matching
        // LIKE %keyword% means it finds events with keyword anywhere in the name
        public List<EventModel> SearchByName(string keyword)
        {
            string sql = "SELECT * FROM Events WHERE EventName LIKE @kw AND IsActive = 1";

            // Add wildcards (%) for partial matching
            SqlParameter[] p = { new SqlParameter("@kw", "%" + keyword + "%") };

            DataTable dt = DatabaseHelper.ExecuteReader(sql, p);
            return MapEvents(dt);
        }

        // Creates a new event in the database
        // Returns the new EventId after insertion
        public int InsertEvent(EventModel ev)
        {
            string sql = @"
                INSERT INTO Events (EventName, Description, EventDate, Venue, Category,
                                    TotalCapacity, AvailableSeats, TicketPrice, IsActive)
                VALUES (@name, @desc, @date, @venue, @cat, @cap, @seats, @price, 1);
                SELECT SCOPE_IDENTITY();";  // Returns the ID of the inserted row

            SqlParameter[] p = {
                new SqlParameter("@name",  ev.EventName),
                new SqlParameter("@desc",  ev.Description ?? ""),  // ?? means "use empty string if null"
                new SqlParameter("@date",  ev.EventDate),
                new SqlParameter("@venue", ev.Venue),
                new SqlParameter("@cat",   ev.Category),
                new SqlParameter("@cap",   ev.TotalCapacity),
                new SqlParameter("@seats", ev.AvailableSeats),
                new SqlParameter("@price", ev.TicketPrice)
            };

            // ExecuteScalar returns the first column of the first row (the new ID)
            object result = DatabaseHelper.ExecuteScalar(sql, p);
            return Convert.ToInt32(result);
        }

        // Updates an existing event's details
        public bool UpdateEvent(EventModel ev)
        {
            string sql = @"
                UPDATE Events
                SET EventName = @name, Description = @desc, EventDate = @date,
                    Venue = @venue, Category = @cat, TotalCapacity = @cap,
                    AvailableSeats = @seats, TicketPrice = @price
                WHERE EventId = @id";

            SqlParameter[] p = {
                new SqlParameter("@name",  ev.EventName),
                new SqlParameter("@desc",  ev.Description ?? ""),
                new SqlParameter("@date",  ev.EventDate),
                new SqlParameter("@venue", ev.Venue),
                new SqlParameter("@cat",   ev.Category),
                new SqlParameter("@cap",   ev.TotalCapacity),
                new SqlParameter("@seats", ev.AvailableSeats),
                new SqlParameter("@price", ev.TicketPrice),
                new SqlParameter("@id",    ev.EventId)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
        }

        // "Deletes" an event by marking it inactive (soft delete)
        // We don't actually delete from database to preserve booking history
        public bool DeactivateEvent(int eventId)
        {
            string sql = "UPDATE Events SET IsActive = 0 WHERE EventId = @id";
            SqlParameter[] p = { new SqlParameter("@id", eventId) };
            return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
        }

		// Updates the available seats count for an event
		// Used when bookings are made or cancelled
		// newSeatCount can be positive (refund) or negative (new booking)
		public bool UpdateAvailableSeats(int eventId, int newSeatCount)
		{
			string sql = "UPDATE Events SET AvailableSeats = @seats WHERE EventId = @id";
			SqlParameter[] p = {
				new SqlParameter("@seats", newSeatCount),
				new SqlParameter("@id",    eventId)
			};
			return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
		}

		// Deletes an event and ALL its related data (bookings, parking, food orders, etc.)
		// This permanently removes the event as if it never existed
		// Respects foreign key constraints by deleting in correct order
		public bool DeleteEvent(int eventId)
		{
			try
			{
				// Delete in order of foreign key dependencies
				try { DatabaseHelper.ExecuteNonQuery("DELETE FROM Payments WHERE BookingId IN (SELECT BookingId FROM Bookings WHERE EventId = @eventId)", new SqlParameter[] { new SqlParameter("@eventId", eventId) }); }
				catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Delete Payments error: " + ex.Message); }

				try { DatabaseHelper.ExecuteNonQuery("DELETE FROM ExtraActivities WHERE BookingId IN (SELECT BookingId FROM Bookings WHERE EventId = @eventId)", new SqlParameter[] { new SqlParameter("@eventId", eventId) }); }
				catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Delete ExtraActivities error: " + ex.Message); }

				try { DatabaseHelper.ExecuteNonQuery("DELETE FROM ParkingAllocations WHERE BookingId IN (SELECT BookingId FROM Bookings WHERE EventId = @eventId)", new SqlParameter[] { new SqlParameter("@eventId", eventId) }); }
				catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Delete ParkingAllocations error: " + ex.Message); }

				try { DatabaseHelper.ExecuteNonQuery("DELETE FROM FoodOrders WHERE BookingId IN (SELECT BookingId FROM Bookings WHERE EventId = @eventId)", new SqlParameter[] { new SqlParameter("@eventId", eventId) }); }
				catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Delete FoodOrders error: " + ex.Message); }

				try { DatabaseHelper.ExecuteNonQuery("DELETE FROM Bookings WHERE EventId = @eventId", new SqlParameter[] { new SqlParameter("@eventId", eventId) }); }
				catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Delete Bookings error: " + ex.Message); }

				try { DatabaseHelper.ExecuteNonQuery("DELETE FROM ParkingSlots WHERE EventId = @eventId", new SqlParameter[] { new SqlParameter("@eventId", eventId) }); }
				catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Delete ParkingSlots error: " + ex.Message); }

				try { DatabaseHelper.ExecuteNonQuery("DELETE FROM Events WHERE EventId = @eventId", new SqlParameter[] { new SqlParameter("@eventId", eventId) }); }
				catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Delete Events error: " + ex.Message); throw; }

				return true;
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine("FINAL DeleteEvent Error: " + ex.Message + " | " + ex.StackTrace);
				return false;
			}
		}

		// Helper method to convert DataTable rows to EventModel objects
		// This "mapping" process is used by all the Get methods above
		private List<EventModel> MapEvents(DataTable dt)
        {
            List<EventModel> list = new List<EventModel>();

            // Loop through each row in the DataTable
            foreach (DataRow row in dt.Rows)
            {
                // Create a new EventModel and populate it from the database row
                list.Add(new EventModel
                {
                    EventId        = Convert.ToInt32(row["EventId"]),
                    EventName      = row["EventName"].ToString(),
                    Description    = row["Description"].ToString(),
                    EventDate      = Convert.ToDateTime(row["EventDate"]),
                    Venue          = row["Venue"].ToString(),
                    Category       = row["Category"].ToString(),
                    TotalCapacity  = Convert.ToInt32(row["TotalCapacity"]),
                    AvailableSeats = Convert.ToInt32(row["AvailableSeats"]),
                    TicketPrice    = Convert.ToDecimal(row["TicketPrice"]),
                    IsActive       = Convert.ToBoolean(row["IsActive"])
                });
            }
            return list;
        }
    }
}
