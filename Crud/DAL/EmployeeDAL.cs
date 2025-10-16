using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using Crud.Models;
using Microsoft.Extensions.Configuration;
namespace Crud.DAL
{
    public class EmployeeDAL
    {
        private readonly string _connectionString;

        public EmployeeDAL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");

        }

        //Get all employesss 
        public List<Employee> GetAll()
        {
            List<Employee> list = new();
            using SqlConnection con = new(_connectionString);
            SqlCommand cmd = new("Web_Employee_Getall", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new Employee
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Name = dr["Name"].ToString(),
                    Department = dr["Department"].ToString(),
                    Age = Convert.ToInt32(dr["Age"])
                });
            }

            return list;
        }

        //Get by Id

        public Employee GetById(int id)
        {
            Employee emp = new();
            using SqlConnection con = new(_connectionString);
            SqlCommand cmd = new("Web_Employee_GetbyId", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                emp.Id = Convert.ToInt32(dr["Id"]);
                emp.Name = dr["Name"].ToString();
                emp.Department = dr["Department"].ToString();
                emp.Age = Convert.ToInt32(dr["Age"]);
            }

            return emp;
        }

        //add employee
        public void Add(Employee emp)
        {
            using SqlConnection con = new(_connectionString);
            SqlCommand cmd = new("Web_Employee_Add", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", emp.Name);
            cmd.Parameters.AddWithValue("@Department", emp.Department);
            cmd.Parameters.AddWithValue("@Age", emp.Age);
            con.Open();
            cmd.ExecuteNonQuery();
        }


        //update employee

        public void Update(Employee emp)
        {
            using SqlConnection con = new(_connectionString);
            SqlCommand cmd = new("Web_Employee_Update", con);
            cmd.CommandType= CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", emp.Id);
            cmd.Parameters.AddWithValue("@Name", emp.Name);
            cmd.Parameters.AddWithValue("@Department", emp.Department);
            cmd.Parameters.AddWithValue("@Age", emp.Age);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        //delete employee
        public void Delete(int id)
        {
            using SqlConnection con = new(_connectionString);
            SqlCommand cmd = new("Web_Employee_Delete", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
