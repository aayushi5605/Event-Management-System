using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using EventMS.Models;

namespace EventMS.Database
{
    // Repository for booking operations
    // Bookings link users to events and track ticket purchases
    public class BookingRepository
    {
        // Creates a new booking and returns its ID
        // This is the starting point for any ticket purchase
        public int InsertBooking(BookingModel booking)
        {
            string sql = @"
                INSERT INTO Bookings (UserId, EventId, TicketQty, TotalAmount, Status)
                VALUES (@uid, @eid, @qty, @total, @status);
                SELECT SCOPE_IDENTITY();";  // Get the new booking ID

            SqlParameter[] p = {
                new SqlParameter("@uid",    booking.UserId),
                new SqlParameter("@eid",    booking.EventId),
                new SqlParameter("@qty",    booking.TicketQty),
                new SqlParameter("@total",  booking.TotalAmount),
                new SqlParameter("@status", booking.Status)
            };

            // Return the ID so we can link food, parking, activities to it
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p));
        }

        // Gets all bookings for a specific user
        // Uses JOIN to include event name in results (saves us extra queries)
        public List<BookingModel> GetBookingsByUser(int userId)
        {
            string sql = @"
                SELECT b.*, e.EventName
                FROM Bookings b
                JOIN Events e ON b.EventId = e.EventId
                WHERE b.UserId = @uid
                ORDER BY b.BookingDate DESC";  // Most recent first

            SqlParameter[] p = { new SqlParameter("@uid", userId) };
            DataTable dt = DatabaseHelper.ExecuteReader(sql, p);
            return MapBookings(dt);
        }

        // Gets ALL bookings (admin function)
        // Joins with both Events and Users tables for complete information
        public List<BookingModel> GetAllBookings()
        {
            string sql = @"
                SELECT b.*, e.EventName, u.FullName AS UserName
                FROM Bookings b
                JOIN Events e ON b.EventId = e.EventId
                JOIN Users u ON b.UserId = u.UserId
                ORDER BY b.BookingDate DESC";

            DataTable dt = DatabaseHelper.ExecuteReader(sql);
            return MapBookings(dt);
        }

        // Cancels a booking by changing its status
        // We don't delete bookings - just mark them cancelled for record keeping
        public bool CancelBooking(int bookingId)
        {
            string sql = "UPDATE Bookings SET Status = 'Cancelled' WHERE BookingId = @id";
            SqlParameter[] p = { new SqlParameter("@id", bookingId) };
            return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
        }

        // Maps DataTable rows to BookingModel objects
        private List<BookingModel> MapBookings(DataTable dt)
        {
            List<BookingModel> list = new List<BookingModel>();
            foreach (DataRow row in dt.Rows)
            {
                BookingModel b = new BookingModel
                {
                    BookingId   = Convert.ToInt32(row["BookingId"]),
                    UserId      = Convert.ToInt32(row["UserId"]),
                    EventId     = Convert.ToInt32(row["EventId"]),
                    TicketQty   = Convert.ToInt32(row["TicketQty"]),
                    TotalAmount = Convert.ToDecimal(row["TotalAmount"]),
                    Status      = row["Status"].ToString(),
                    BookingDate = Convert.ToDateTime(row["BookingDate"])
                };

                // EventName and UserName are only in some queries (with JOIN)
                // Check if column exists before trying to read it
                if (dt.Columns.Contains("EventName"))
                    b.EventName = row["EventName"].ToString();
                if (dt.Columns.Contains("UserName"))
                    b.UserName = row["UserName"].ToString();

                list.Add(b);
            }
            return list;
        }
    }
}
