using EmployeeManagement.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.Data.Interfaces
{
    public interface IUserRepository
    {
        User? GetByEmail(string email);
        int Add(User user);
    }
}
