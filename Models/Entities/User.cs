using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.Models.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "Employee";
    }
}
