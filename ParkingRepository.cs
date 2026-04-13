using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using EventMS.Models;

namespace EventMS.Database
{
    // Repository for parking slot operations
    // Manages parking availability and allocation for events
    public class ParkingRepository
    {
        // Gets all available (unoccupied) parking slots for an event
        // Ordered by priority: 1=Disabled, 2=VIP, 3=Standard
        // This ordering is important for the priority queue allocation algorithm
        public List<ParkingSlot> GetAvailableSlotsByEvent(int eventId)
        {
            string sql = @"
                SELECT * FROM ParkingSlots
                WHERE EventId = @eid AND IsOccupied = 0
                ORDER BY Priority";  // Lower priority number = higher importance

            SqlParameter[] p = { new SqlParameter("@eid", eventId) };
            DataTable dt = DatabaseHelper.ExecuteReader(sql, p);
            return MapSlots(dt);
        }

        // Allocates a parking slot to a booking
        // Uses a transaction to ensure both operations succeed or both fail:
        // 1. Mark slot as occupied in ParkingSlots table
        // 2. Create link in ParkingAllocations table
        public bool AllocateSlot(int slotId, int bookingId)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                // Start a transaction - both updates must succeed together
                SqlTransaction tx = conn.BeginTransaction();
                try
                {
                    // Step 1: Mark the slot as occupied
                    string updateSlot = "UPDATE ParkingSlots SET IsOccupied = 1 WHERE SlotId = @sid";
                    using (SqlCommand cmd = new SqlCommand(updateSlot, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@sid", slotId);
                        cmd.ExecuteNonQuery();
                    }

                    // Step 2: Create the allocation record linking booking to slot
                    string insertAlloc = @"
                        INSERT INTO ParkingAllocations (BookingId, SlotId)
                        VALUES (@bid, @sid)";
                    using (SqlCommand cmd = new SqlCommand(insertAlloc, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@bid", bookingId);
                        cmd.Parameters.AddWithValue("@sid", slotId);
                        cmd.ExecuteNonQuery();
                    }

                    // Both succeeded - commit the transaction
                    tx.Commit();
                    return true;
                }
                catch
                {
                    // Something failed - rollback both changes
                    tx.Rollback();
                    return false;
                }
            }
        }

        // Maps database rows to ParkingSlot objects
        private List<ParkingSlot> MapSlots(DataTable dt)
        {
            List<ParkingSlot> list = new List<ParkingSlot>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ParkingSlot
                {
                    SlotId     = Convert.ToInt32(row["SlotId"]),
                    SlotCode   = row["SlotCode"].ToString(),      // e.g., "A1", "VIP-3"
                    Zone       = row["Zone"].ToString(),          // "Disabled", "VIP", "Standard"
                    Priority   = Convert.ToInt32(row["Priority"]), // 1=highest priority
                    IsOccupied = Convert.ToBoolean(row["IsOccupied"])
                });
            }
            return list;
        }

        // Inserts a new parking slot for an event
        // Used by Hosts when creating events to set up parking infrastructure
        public int InsertSlot(int eventId, string slotCode, string zone, int priority)
        {
            string sql = @"
                INSERT INTO ParkingSlots (EventId, SlotCode, Zone, Priority, IsOccupied)
                VALUES (@eventId, @code, @zone, @priority, 0);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] parameters = {
                new SqlParameter("@eventId", eventId),
                new SqlParameter("@code", slotCode),
                new SqlParameter("@zone", zone),
                new SqlParameter("@priority", priority)
            };

            object result = DatabaseHelper.ExecuteScalar(sql, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}
