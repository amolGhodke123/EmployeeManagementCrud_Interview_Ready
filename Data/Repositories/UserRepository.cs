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
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        }

        public User? GetByEmail(string email)
        {
            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_GetUserByEmail", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email;

            con.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            return new User
            {
                UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                Role = reader.GetString(reader.GetOrdinal("Role"))
            };
        }

        public int Add(User user)
        {
            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_InsertUser", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100)
                .Value = user.Name;

            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150)
                .Value = user.Email;

            cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 500)
                .Value = user.PasswordHash;

            con.Open();

            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
