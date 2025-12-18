using Login_By_using_ADO_.NET.Model;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Login_By_using_ADO_.NET.Data_Layer_Access
{
    public interface IUserRepository
    {
        public Task<bool> AddUserAsync(User user);
        public Task<User?> GetUserByEmailAsync(string email);
        public Task<bool> UpdateUserAsync(User user);
        public Task<bool> DeleteUserAsync(int id);
        public Task<User?> GetUserByIdAsync(int id);
        public Task<List<User>> GetAllUsersAsync();

    }

    class UserRepository : IUserRepository
    {
        private readonly string conString = "Server = DELL; Database = CRUD; Trusted_Connection = True; TrustServerCertificate =True;";
        private string query = null;
        public async Task<bool> AddUserAsync(User user)
        {
            query = "insert into tblUser(Full_Name,Email,Password) values(@fn,@em,@pw)";
            SqlConnection con = new SqlConnection(conString);
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@fn", user.Full_Name);
            cmd.Parameters.AddWithValue("@em", user.Email);
            cmd.Parameters.AddWithValue("@pw", user.Password);
            await con.OpenAsync();
            var res = await cmd.ExecuteNonQueryAsync();
            await con.CloseAsync();
            return res > 0;
        }


        public async Task<bool> DeleteUserAsync(int id)
        {
            query = "delete from tblUser where Id=@id";
            SqlConnection con = new SqlConnection(conString);
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", id);
            await con.OpenAsync();
            var res = await cmd.ExecuteNonQueryAsync();
            await con.CloseAsync();
            return res > 0;

        }


        public async Task<List<User>> GetAllUsersAsync()
        {
            query = "select * from tblUser";
            SqlConnection con = new SqlConnection(conString);
            SqlCommand cmd = new SqlCommand(query, con);
            await con.OpenAsync();
            SqlDataReader reader = await cmd.ExecuteReaderAsync();
            List<User> users = new List<User>();
            while (reader.Read())
            {
                User user = new User
                {
                    Id = reader.GetInt32(0),
                    Full_Name = reader["Full_Name"].ToString(),
                    Email = reader["Email"].ToString(),
                    Password = reader["Password"].ToString()
                };
                users.Add(user);
            }
            await con.CloseAsync();
            return users;
        }


        public async Task<User?> GetUserByEmailAsync(string email)
        {
            query = "select * from tblUser where Email=@em";
            SqlConnection con = new SqlConnection(conString);
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@em", email);
            await con.OpenAsync();
            SqlDataReader reader = await cmd.ExecuteReaderAsync();
            User? user = null;
            if (reader.Read())
            {
                user = new User
                {
                    Id = reader.GetInt32(0),
                    Full_Name = reader["Full_Name"].ToString(),
                    Email = reader["Email"].ToString(),
                    Password = reader["Password"].ToString()
                };
            }
            await con.CloseAsync();
            return user;
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            query = "select * from tblUser where Id=@id";
            SqlConnection con = new SqlConnection(conString);
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", id);
            await con.OpenAsync();
            SqlDataReader reader = await cmd.ExecuteReaderAsync();
            User? user = null;
            if (reader.Read())
            {
                user = new User
                {
                    Id = reader.GetInt32(0),
                    Full_Name = reader["Full_Name"].ToString(),
                    Email = reader["Email"].ToString(),
                    Password = reader["Password"].ToString()
                };
            }
            await con.CloseAsync();
            return user;
        }


        public async Task<bool> UpdateUserAsync(User user)
        {
            query = "update tblUser set Full_Name=@fn, Email=@em, Password=@pw where Id=@id";
            SqlConnection con = new SqlConnection(conString);
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@fn", user.Full_Name);
            cmd.Parameters.AddWithValue("@em", user.Email);
            cmd.Parameters.AddWithValue("@pw", user.Password);
            cmd.Parameters.AddWithValue("@id", user.Id);
            await con.OpenAsync();
            var res = await cmd.ExecuteNonQueryAsync();
            await con.CloseAsync();
            return res > 0;
        }
    }

}
