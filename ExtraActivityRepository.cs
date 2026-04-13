using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using EventMS.Models;

namespace EventMS.Database
{
    // Repository for managing extra activities (VIP access, photobooth, merch, workshops)
    // Activities are optional add-ons users can purchase with their booking
    public class ExtraActivityRepository
    {
        // Adds a single activity to the database
        public bool AddActivity(ExtraActivity activity)
        {
            string sql = @"
                INSERT INTO ExtraActivities (BookingId, ActivityType, ActivityName, Price)
                VALUES (@bid, @type, @name, @price)";

            // ActivityType is an enum (1=PhotoBooth, 2=Merch, 3=VIP, 4=Workshop)
            // We cast it to int for database storage
            SqlParameter[] parameters = {
                new SqlParameter("@bid", activity.BookingId),
                new SqlParameter("@type", (int)activity.Type),  // Convert enum to int
                new SqlParameter("@name", activity.ActivityName),
                new SqlParameter("@price", activity.Price)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
        }

        // Adds multiple activities in one transaction
        // Safer than adding one at a time - all succeed or all fail
        public bool AddActivities(List<ExtraActivity> activities)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    // Insert each activity within the same transaction
                    foreach (ExtraActivity activity in activities)
                    {
                        string sql = @"
                            INSERT INTO ExtraActivities (BookingId, ActivityType, ActivityName, Price)
                            VALUES (@bid, @type, @name, @price)";

                        using (SqlCommand cmd = new SqlCommand(sql, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@bid", activity.BookingId);
                            cmd.Parameters.AddWithValue("@type", (int)activity.Type);
                            cmd.Parameters.AddWithValue("@name", activity.ActivityName);
                            cmd.Parameters.AddWithValue("@price", activity.Price);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();  // Save all changes
                    return true;
                }
                catch
                {
                    transaction.Rollback();  // Undo everything if any insert failed
                    return false;
                }
            }
        }

        // Retrieves all activities for a specific booking
        public List<ExtraActivity> GetActivitiesByBooking(int bookingId)
        {
            string sql = "SELECT * FROM ExtraActivities WHERE BookingId = @bid";
            SqlParameter[] parameters = { new SqlParameter("@bid", bookingId) };
            DataTable dt = DatabaseHelper.ExecuteReader(sql, parameters);

            // Map database rows to ExtraActivity objects
            List<ExtraActivity> list = new List<ExtraActivity>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ExtraActivity
                {
                    ActivityId = Convert.ToInt32(row["ActivityId"]),
                    BookingId = Convert.ToInt32(row["BookingId"]),

                    // Cast the int back to ActivityType enum
                    Type = (ActivityType)Convert.ToInt32(row["ActivityType"]),

                    ActivityName = row["ActivityName"].ToString(),
                    Price = Convert.ToDecimal(row["Price"])
                });
            }
            return list;
        }

        // Deletes an activity by its ID
        // Useful if user wants to remove an activity before completing booking
        public bool DeleteActivity(int activityId)
        {
            string sql = "DELETE FROM ExtraActivities WHERE ActivityId = @id";
            SqlParameter[] parameters = { new SqlParameter("@id", activityId) };
            return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
        }
    }
}
