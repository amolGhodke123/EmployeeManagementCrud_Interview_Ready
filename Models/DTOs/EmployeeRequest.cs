using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.Models.DTOs
{
    public class EmployeeRequest
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Department { get; set; } = "";
        public decimal Salary { get; set; }
    }
}
