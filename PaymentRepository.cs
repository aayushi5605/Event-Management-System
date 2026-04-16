using System;
using System.Data;
using System.Data.SqlClient;
using EventMS.Models;

namespace EventMS.Database
{
    public class PaymentRepository
    {
        public int InsertPayment(Payment payment)
        {
            string sql = @"
                INSERT INTO Payments (BookingId, TicketAmount, FoodAmount,
                                      ParkingAmount, ActivityAmount, PaymentMethod, PaymentStatus)
                VALUES (@bid, @ticket, @food, @parking, @activity, @method, @status);
                SELECT SCOPE_IDENTITY();";

            SqlParameter[] p = {
                new SqlParameter("@bid",      payment.BookingId),
                new SqlParameter("@ticket",   payment.TicketAmount),
                new SqlParameter("@food",     payment.FoodAmount),
                new SqlParameter("@parking",  payment.ParkingAmount),
                new SqlParameter("@activity", payment.ActivityAmount),
                new SqlParameter("@method",   payment.PaymentMethod),
                new SqlParameter("@status",   payment.PaymentStatus)
            };

            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p));
        }

        public Payment GetPaymentByBooking(int bookingId)
        {
            string sql = "SELECT * FROM Payments WHERE BookingId = @bid";
            SqlParameter[] p = { new SqlParameter("@bid", bookingId) };
            DataTable dt = DatabaseHelper.ExecuteReader(sql, p);
            if (dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];
            return new Payment
            {
                PaymentId      = Convert.ToInt32(row["PaymentId"]),
                BookingId      = Convert.ToInt32(row["BookingId"]),
                TicketAmount   = Convert.ToDecimal(row["TicketAmount"]),
                FoodAmount     = Convert.ToDecimal(row["FoodAmount"]),
                ParkingAmount  = Convert.ToDecimal(row["ParkingAmount"]),
                ActivityAmount = Convert.ToDecimal(row["ActivityAmount"]),
                PaymentMethod  = row["PaymentMethod"].ToString(),
                PaymentStatus  = row["PaymentStatus"].ToString(),
                PaymentDate    = Convert.ToDateTime(row["PaymentDate"])
            };
        }
    }
}
