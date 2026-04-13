using System;
using System.Data;
using System.Data.SqlClient;
using EventMS.Models;

namespace EventMS.Database
{
    public class UserRepository
    {
        public UserModel GetUserByEmail(string email)
        {
            string sql = "SELECT * FROM Users WHERE Email = @email AND IsActive = 1";
            SqlParameter[] p = { new SqlParameter("@email", email) };
            DataTable dt = DatabaseHelper.ExecuteReader(sql, p);
            if (dt.Rows.Count == 0) return null;
            return MapUser(dt.Rows[0]);
        }

        public UserModel GetUserById(int userId)
        {
            string sql = "SELECT * FROM Users WHERE UserId = @id";
            SqlParameter[] p = { new SqlParameter("@id", userId) };
            DataTable dt = DatabaseHelper.ExecuteReader(sql, p);
            if (dt.Rows.Count == 0) return null;
            return MapUser(dt.Rows[0]);
        }

        public int InsertUser(UserModel user)
        {
            string sql = @"
                INSERT INTO Users (FullName, Email, Phone, PasswordHash, Role)
                VALUES (@name, @email, @phone, @pw, @role);
                SELECT SCOPE_IDENTITY();";

            SqlParameter[] p = {
                new SqlParameter("@name",  user.FullName),
                new SqlParameter("@email", user.Email),
                new SqlParameter("@phone", user.Phone),
                new SqlParameter("@pw",    user.PasswordHash),
                new SqlParameter("@role",  user.Role)
            };

            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p));
        }

        public bool EmailExists(string email)
        {
            string sql = "SELECT COUNT(1) FROM Users WHERE Email = @email";
            SqlParameter[] p = { new SqlParameter("@email", email) };
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p)) > 0;
        }

        private UserModel MapUser(DataRow row)
        {
            return new UserModel
            {
                UserId         = Convert.ToInt32(row["UserId"]),
                FullName       = row["FullName"].ToString(),
                Email          = row["Email"].ToString(),
                Phone          = row["Phone"].ToString(),
                PasswordHash   = row["PasswordHash"].ToString(),
                Role           = row["Role"].ToString(),
                RegisteredDate = Convert.ToDateTime(row["RegisteredDate"])
            };
        }
    }
}
