using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using EventMS.Models;

namespace EventMS.Database
{
    // Repository for food order database operations
    // Handles saving and retrieving food orders linked to bookings
    public class FoodOrderRepository
    {
        // Adds a single food order to the database
        // Used when AI assistant processes orders one item at a time
        public bool AddFoodOrder(FoodOrder order)
        {
            // SQL INSERT statement with parameter placeholders to prevent SQL injection
            string sql = @"
                INSERT INTO FoodOrders (BookingId, ItemName, Quantity, UnitPrice)
                VALUES (@bid, @item, @qty, @price)";

            // Create parameters - this is safer than string concatenation
            SqlParameter[] parameters = {
                new SqlParameter("@bid", order.BookingId),
                new SqlParameter("@item", order.ItemName),
                new SqlParameter("@qty", order.Quantity),
                new SqlParameter("@price", order.UnitPrice)
            };

            // ExecuteNonQuery returns number of rows affected (should be 1)
            // We return true if at least 1 row was inserted
            return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
        }

        // Inserts multiple food orders in a single transaction
        // Transaction ensures all-or-nothing - either all orders save or none do
        // This is important to keep data consistent
        public bool InsertFoodOrders(List<FoodOrder> orders)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                // Start a transaction - groups multiple operations together
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    // Loop through each food order and insert it
                    // All happen within the same transaction
                    foreach (FoodOrder item in orders)
                    {
                        string sql = @"
                            INSERT INTO FoodOrders (BookingId, ItemName, Quantity, UnitPrice)
                            VALUES (@bid, @item, @qty, @price)";

                        // Need to pass transaction to command so it knows to wait
                        using (SqlCommand cmd = new SqlCommand(sql, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@bid",   item.BookingId);
                            cmd.Parameters.AddWithValue("@item",  item.ItemName);
                            cmd.Parameters.AddWithValue("@qty",   item.Quantity);
                            cmd.Parameters.AddWithValue("@price", item.UnitPrice);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // If we got here, everything worked - save all changes
                    transaction.Commit();
                    return true;
                }
                catch
                {
                    // Something failed - undo all changes so database stays consistent
                    transaction.Rollback();
                    return false;
                }
            }
        }

        // Gets all food orders for a specific booking
        // Returns empty list if booking has no food orders
        public List<FoodOrder> GetFoodOrdersByBooking(int bookingId)
        {
            string sql = "SELECT * FROM FoodOrders WHERE BookingId = @bid";
            SqlParameter[] p = { new SqlParameter("@bid", bookingId) };

            // ExecuteReader returns a DataTable with all matching rows
            DataTable dt = DatabaseHelper.ExecuteReader(sql, p);

            // Convert DataTable rows to FoodOrder objects
            // This is called "mapping" - turning database rows into C# objects
            List<FoodOrder> list = new List<FoodOrder>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new FoodOrder
                {
                    FoodOrderId = Convert.ToInt32(row["FoodOrderId"]),
                    BookingId   = Convert.ToInt32(row["BookingId"]),
                    ItemName    = row["ItemName"].ToString(),
                    Quantity    = Convert.ToInt32(row["Quantity"]),
                    UnitPrice   = Convert.ToDecimal(row["UnitPrice"])
                    // Note: TotalPrice is a computed column in the database (Quantity * UnitPrice)
                    // It gets calculated automatically, we don't need to set it here
                });
            }
            return list;
        }
    }
}
