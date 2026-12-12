using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.Models.DTOs
{
    public class RegisterRequest
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }


    
}
