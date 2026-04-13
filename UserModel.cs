using System;

namespace EventMS.Models
{
    public class UserModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public DateTime RegisteredDate { get; set; }

        public UserModel() { }

        public UserModel(int id, string name, string email, string phone, string pwHash, string role)
        {
            UserId         = id;
            FullName       = name;
            Email          = email;
            Phone          = phone;
            PasswordHash   = pwHash;
            Role           = role;
            RegisteredDate = DateTime.Now;
        }
    }
}
