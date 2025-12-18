using Login_By_using_ADO_.NET.Data_Layer_Access;
using Login_By_using_ADO_.NET.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Login_By_using_ADO_.NET.BLL
{
    public interface IUserService
    {
        Task <User> GetUser(int id);
        Task <List<User>> GetAllUsers();
        Task<bool> Login(string username, string password);
        Task<bool> Register(User u);
        Task<bool> UpdateUser(int id,User u);
        Task<bool> DeleteUser(int id);


    }

    public class UserService : IUserService
    {
        //here we are create tightly coupling and also upcasting
        private readonly IUserRepository repo = new UserRepository(); 
        
        public async Task<bool> DeleteUser(int id)
        {
            if (id <= 0) return false;
            return await repo.DeleteUserAsync(id);
        }
        public async Task<List<User>> GetAllUsers()
        {
            var users = await repo.GetAllUsersAsync();
            if(users == null || users.Count == 0)
            {
                return new List<User>();
            }
            return users;

        }
        public async Task<User> GetUser(int id)
        {
            
            if (id < 0)
            {
                return null;
            }
            return await repo.GetUserByIdAsync(id);


        }
        public async Task<bool> Login(string username, string password)
        {
            if(string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || !username.Contains("@"))
            {
                return false;
            }
            User u = await repo.GetUserByEmailAsync(username);
            if (u == null)
            {
                Console.WriteLine("Email is Invalid So Please Enter Correct Email..");
                return false;
            }
          bool res =  BCrypt.Net.BCrypt.Verify(password, u.Password);

            if (!res)
            {
                Console.WriteLine("Password is Incorrect so please enter correct password..");
                return false;
            }
            return res;
        }
        public async Task<bool> Register(User u)
        {
            if (u == null || string.IsNullOrEmpty(u.Email) || !u.Email.Contains("@") || string.IsNullOrEmpty(u.Password))
            {
                return false;
            }
            User user = await repo.GetUserByEmailAsync(u.Email);
            if(user != null)
            {
                return false;
            }

         string passhash=   BCrypt.Net.BCrypt.HashPassword(u.Password);
            u.Password = passhash;
            return await repo.AddUserAsync(u);
            
        }
        public async Task<bool> UpdateUser(int id, User u)
        {
            if (id <= 0 || u == null)
                return false;

            
            User existing = await repo.GetUserByIdAsync(id);
            if (existing == null)
                return false;

           

           
            if (!string.IsNullOrWhiteSpace(u.Full_Name))
                existing.Full_Name = u.Full_Name;

           
            if (!string.IsNullOrWhiteSpace(u.Email))
                existing.Email = u.Email;

            
            if (!string.IsNullOrWhiteSpace(u.Password))
                existing.Password = BCrypt.Net.BCrypt.HashPassword(u.Password);

           
            return await repo.UpdateUserAsync(existing);
        }
    }


    }


