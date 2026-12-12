using EmployeeManagement.Business.Interfaces;
using EmployeeManagement.Data.Interfaces;
using EmployeeManagement.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.Business.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        public EmployeeService(IEmployeeRepository _employeeRepository)
        {
            _repository = _employeeRepository;
        }
        public List<Employee> GetAll() => _repository.GetAll();
        public Employee? GetById(int id) => _repository.GetById(id);

        public int Add(Employee employee) => _repository.Add(employee);

        public bool Update(Employee employee) => _repository.Update(employee);

        public bool Delete(int id) => _repository.Delete(id);

    }
}
