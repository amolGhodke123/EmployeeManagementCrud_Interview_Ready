using EmployeeManagement.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.Business.Interfaces
{
    public interface IEmployeeService
    {
        List<Employee> GetAll();
        Employee? GetById(int id);
        int Add(Employee employee);
        bool Update(Employee employee);
        bool Delete(int id);
    }
}
