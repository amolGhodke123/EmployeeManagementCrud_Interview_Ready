using EmployeeManagement.Data.Interfaces;
using EmployeeManagement.Models.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace EmployeeManagement.Data.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _conString;

        public EmployeeRepository(Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            _conString = configuration.GetConnectionString("DefaultConnection")!;

        }

        public List<Employee> GetAll()
        {
            var employeeList = new List<Employee>();
            using SqlConnection sqlConnection = new(_conString);
            using SqlCommand cmd = new("sp_GetEmployees", sqlConnection);
            cmd.CommandType = CommandType.StoredProcedure;
            sqlConnection.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                employeeList.Add(MapEmployee(reader));
            }
            return employeeList;

        }

        public Employee? GetById(int id)
        {
            using SqlConnection sqlConnection = new(_conString);
            using SqlCommand cmd = new("sp_GetEmployeeById", sqlConnection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = id;
            sqlConnection.Open();
            using SqlDataReader rdr = cmd.ExecuteReader();
            return rdr.Read() ? MapEmployee(rdr) : null;
        }

        public int Add(Employee employee)
        {
            using SqlConnection sqlConnection = new(_conString);
            using SqlCommand cmd = new("sp_InsertEmployee", sqlConnection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", employee.Name);
            cmd.Parameters.AddWithValue("@Email", employee.Email);
            cmd.Parameters.AddWithValue("@Department", employee.Department);
            cmd.Parameters.AddWithValue("@Salary", employee.Salary);
            sqlConnection.Open();
            // sp_InsertEmployee must SELECT CAST(SCOPE_IDENTITY() AS INT).
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        public bool Update(Employee employee)
        {
            using SqlConnection con = new(_conString);
            using SqlCommand cmd = new("sp_UpdateEmployee", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@EmployeeId", SqlDbType.Int)
                .Value = employee.EmployeeId;
            cmd.Parameters.AddWithValue("@Name", employee.Name);
            cmd.Parameters.AddWithValue("@Email", employee.Email);
            cmd.Parameters.AddWithValue("@Department", employee.Department);
            cmd.Parameters.AddWithValue("@Salary", employee.Salary);


            con.Open();

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool Delete(int id)
        {
            using SqlConnection con = new(_conString);
            using SqlCommand cmd = new("sp_DeleteEmployee", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = id;

            con.Open();

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
        private static Employee MapEmployee(SqlDataReader reader)
        {
            return new Employee()
            {
                EmployeeId = reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                Department = reader.GetString(reader.GetOrdinal("Department")),
                Salary = reader.GetDecimal(reader.GetOrdinal("Salary"))
            };
        }


    }
}
